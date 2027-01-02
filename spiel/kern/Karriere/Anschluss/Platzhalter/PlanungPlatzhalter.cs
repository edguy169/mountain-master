using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 4. Jeder plant alle halbe Jahre eine Fahrt in die nächste gute Zeit, meistens im eigenen Land, manchmal zu einem hohen Berg, mit Bekannten oder Leuten von dort.</summary>
public class PlanungPlatzhalter : Thema, IPlanung
{
    public bool FragtSeilpartner(int x) => true;
    public override string Kennung => "planung";

    private sealed class Plan { public long Naechste; }
    private Angaben<Plan> _plan = null!;
    private readonly Dictionary<string, List<int>> _jeLand = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _traeume = new(StringComparer.Ordinal);
    private List<Berginfo> _hohe = new();

    protected override void Verbinde()
    {
        _plan = NeueAngaben("plan", (Plan p) => p.Naechste, n => new Plan { Naechste = n.GetValue<long>() });
        _hohe = K.Regeln.Berge.Alle.Where(b => b.Hoehe >= 6500 || b.Routen > 0 && K.Regeln.IstExpedition(b.Id)).ToList();
        foreach (var l in K.Regeln.Daten["lebenstraum_1963"].GetProperty("leute").EnumerateArray()) if (l.GetProperty("nr").ValueKind == System.Text.Json.JsonValueKind.Number) _traeume[l.GetProperty("name").GetString()!] = l.GetProperty("nr").GetInt32();
        Faellig("planung/planen", v => { DenktNach(v.Wer, 183); Plane(v.Wer); });
        Auf<Gestorben>(m => { _plan.Entferne(m.Wer); _jeLand[K.Bestand[m.Wer].Kletterer.Land].Remove(m.Wer); });
        K.Fragen.BeiAntwort("planung/mitkommen", (f, wahl) => Antworte(K.Spieler, f.Von, f.Angabe.Split('|')[0], f.Angabe.Split('|')[1], f.Zahl, new Zusage(wahl == 0, wahl == 0 ? Neingrund.Keiner : Neingrund.AnderePlaene)));
    }

    protected override void Kommt(Mensch p) { ZuLand(p); DenktNach(p.Nummer, 1 + (int)Wuerfel.RandRange(183)); }
    protected override void Lies(JsonObject teil) { foreach (var p in K.Bestand.Lebende) ZuLand(p); }
    private void ZuLand(Mensch p) { if (!_jeLand.TryGetValue(p.Kletterer.Land, out var l)) _jeLand[p.Kletterer.Land] = l = new(); l.Add(p.Nummer); }

    private void DenktNach(int wer, int tage)
    {
        if (_plan.Finde(wer) is not { } p) _plan[wer] = p = new Plan();
        K.Vormerkliste.Streiche(p.Naechste);
        p.Naechste = Merke(K.Heute.AddDays(tage), "planung/planen", wer);
    }

    private void Plane(int wer)
    {
        if (wer == K.Spieler && K.Seiten.FragtSpieler) return;      // der Spieler plant selbst
        if (!K.Leute.KannKlettern(wer) || K.Fahrten.Naechste(wer) is not null) return;
        var land = K.Regeln.Berge.In(K.Regeln.LandDeutsch(K.Bestand[wer].Kletterer.Land));
        bool gross = land.Count == 0 || K.Leute.Koennen(wer, Faehigkeit.Hoehe) >= 5 && Wuerfel.Random() < .25;
        var berg = Wuerfel.Choice(gross ? _hohe : land);
        var ab = Abreise(berg);
        if (K.Expeditionen.Genehmigung(berg.Id, ab, 1).Stand == Genehmigungsstand.Gesperrt) return;
        var art = K.Regeln.Fahrtart(berg.Id);
        int bergtage = K.Zeit.Bergtage(berg.Id, art);
        var bis = ab.AddDays(bergtage + K.Zeit.Reise(wer, berg.Id, ab).TageZurueck + 30);
        if (!K.Fahrten.Frei(wer, ab, bis)) return;
        var team = new List<int> { wer };
        var freunde = K.Beziehungen.Bekannte(wer);
        var nachbarn = _jeLand[K.Bestand[wer].Kletterer.Land];
        int soll = art == Fahrtart.Expedition ? 6 : 2;
        for (int versuch = 0; versuch < soll * 4 && team.Count < soll; versuch++)
        {
            int w = freunde.Count > 0 && versuch % 2 == 0 ? Wuerfel.Choice(freunde.ToList()) : Wuerfel.Choice(nachbarn);
            if (!team.Contains(w) && K.Leute.KannKlettern(w) && !(w == K.Spieler && K.Seiten.FragtSpieler) && KaemeMit(w, wer, berg.Id, ab, bis).Ja) team.Add(w);
        }
        if (team.Count < 2) return;
        K.Fahrten.Plane(new Fahrtplan(Kennung, art, berg.Id, "", wer, team, ab, bergtage));
    }

    /// <summary>Ein Tag im nächsten guten Monat, frühestens in zwei Wochen.</summary>
    private DateOnly Abreise(Berginfo berg)
    {
        var gut = K.Zeit.GuteMonate(berg.Id);
        var m = K.Heute.AddDays(14);
        while (!gut.Contains(m.Month)) m = new DateOnly(m.Year, m.Month, 1).AddMonths(1);
        return m.AddDays((int)Wuerfel.RandRange(DateTime.DaysInMonth(m.Year, m.Month) - m.Day + 1));
    }

    public virtual Bedeutung Bedeutung(int wer) => _traeume.ContainsKey(K.Bestand[wer].Name) || Fest("bedeutung", wer) < .1 ? Karriere.Bedeutung.Lebensinhalt : Fest("bedeutung", wer) < .4 ? Karriere.Bedeutung.SehrWichtig : Karriere.Bedeutung.Hobby;
    public virtual Vorsatz? Lebenstraum(int wer) => _traeume.TryGetValue(K.Bestand[wer].Name, out int nr) ? new Vorsatz(nr, "") : null;
    public virtual IReadOnlyList<Vorsatz> Ziele(int wer) => Lebenstraum(wer) is { } t ? new[] { t } : Array.Empty<Vorsatz>();

    public virtual Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis) =>
        !K.Leute.KannKlettern(wer) ? new(false, Neingrund.Verletzt) : !K.Fahrten.Frei(wer, von, bis) ? new(false, Neingrund.KeineZeit) :
        K.Beziehungen.Sympathie(wer, fragt) < 40 ? new(false, Neingrund.MagIhnNicht) : new(true, Neingrund.Keiner);

    public virtual void Frage(int wer, int fragt, string ziel, DateOnly von, DateOnly bis, string antwort, long zahl)
    {
        var z = KaemeMit(wer, fragt, ziel, von, bis);
        if (wer != K.Spieler || z.Grund is Neingrund.Verletzt or Neingrund.KeineZeit) { Antworte(wer, fragt, ziel, antwort, zahl, z); return; }
        var letzter = K.Heute.AddDays(Math.Clamp(von.DayNumber - K.Heute.DayNumber - 1, 0, 14));
        K.Fragen.Stelle("planung/mitkommen", TextRef.Von("karriere_planung.frage_mitkommen", ("wer", K.Bestand[fragt].Name), ("ziel", K.Regeln.Berge[ziel].Name)),
            new[] { TextRef.Von("karriere_planung.antwort_ja"), TextRef.Von("karriere_planung.antwort_nein") }, z.Ja ? 0 : 1, 1, letzter, fragt, zahl, ziel + "|" + antwort, Anhaltegrund.Einladung);
    }

    private void Antworte(int wer, int fragt, string ziel, string antwort, long zahl, Zusage z)
    {
        K.Vormerkliste.Merke(K.Heute, antwort, wer, zahl, z.Ja ? "ja" : "nein");
        Melde(z.Ja ? new Zugesagt(wer, fragt, ziel) : new Abgesagt(wer, fragt, ziel, z.Grund));
    }

    public virtual void PlaneNeu(int wer) { if (K.Bestand.Lebt(wer)) DenktNach(wer, 1 + (int)Wuerfel.RandRange(7)); }

    public virtual int? FaehrtTrotzdem(Fahrt f, int ausgefallen) =>
        f.Art == Fahrtart.Expedition && f.Leute.Count < 3 ? null : f.Leute.Contains(f.Leiter) ? f.Leiter : f.Leute.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First();

    /// <summary>Ohne echte Planung wollen zwei Teams an einem freien Gipfel beide die Ersten sein, wie vor WM-LÜCKEN C. Sonst träfen sie sich nie.</summary>
    public virtual AndereTeams.Zielart WasWillTeam(Fahrt f) => K.Ruhm.SchonGeschafft(f.Ziel) ? AndereTeams.Zielart.Hinauf : AndereTeams.Zielart.AlsErster;
}
