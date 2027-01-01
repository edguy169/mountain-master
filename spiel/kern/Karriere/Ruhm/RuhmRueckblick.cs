using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Der Rückblick auf eine Karriere und wer danach kommt (P22, P199)
public sealed partial class Ruhmthema
{
    /// <summary>Ein Kind des Spielers. Wer ist 0, solange es nicht selbst klettert.</summary>
    private sealed record Kind(int Nummer, int Geboren, int Wer);
    private readonly List<Kind> _kinder = new(); private int _gerettet, _geholfen, _schwer, _fuerWen; private DateOnly _seit; private int[] _rivalen = Array.Empty<int>(), _mentoren = Array.Empty<int>();

    private void VerbindeRueckblick()
    {
        Auf<Verletzt>(m => { if (m.Wer == K.Spieler && m.Schwere >= 3) _schwer++; });
        Auf<KindKlettert>(m => { if (m.Elternteil != K.Spieler) return; int i = _kinder.FindIndex(k => k.Wer == 0 && DateOnly.FromDayNumber(k.Geboren).AddYears(18) is var t && Math.Abs(t.DayNumber - K.Heute.DayNumber) <= 2); if (i >= 0) _kinder[i] = _kinder[i] with { Wer = m.Wer }; });
        Auf<Gestorben>(m => { if (m.Wer == K.Spieler) (_rivalen, _mentoren) = (K.Beziehungen.Rivalen(m.Wer).ToArray(), K.Beziehungen.Mentoren(m.Wer).ToArray()); if (m.Wer == K.Spieler) Melde(new KarriereVorbei(m.Wer)); });
    }

    /// <summary>Was der Spieler am Berg an Rettungen erlebt hat, steht im Tourverlauf des Kerns, solange seine Tour noch da ist.</summary>
    private void ZaehleRettungen(Fahrt f)
    {
        if (K.Spieler == 0 || !f.Leute.Contains(K.Spieler) || !K.Seiten.SpieltAmBerg || K.Kern.Bergtour?.Verlauf is not { } v) return;
        if (v.Vorfaelle.Any(x => x.Kletterer == K.Spieler && x.Art == Leiten.Vorfallart.Gerettet)) _gerettet++; if (v.Geholfen.Contains(K.Spieler)) _geholfen++;
    }

    public Karriererueckblick? Rueckblick(int wer)
    {
        if (K.Bestand.Finde(wer) is not { } p || _name.Finde(wer) is not { } n) return null; var touren = TourenVon(wer); var chronik = ChronikVon(wer); double werk = Lebenswerk(wer);
        var partner = touren.SelectMany(t => t.Oben.Concat(t.Dabei)).Where(w => w != wer).GroupBy(w => w).Select(g => (g.Key, g.Count())).OrderByDescending(x => x.Item2).ThenBy(x => x.Key).Take(5).ToArray();
        // Mit wem er sich maß, und wer ihn gefördert hat. Beides führt das Thema Beziehungen, Tote vergisst es, deshalb hält Ruhm es für den Spieler fest
        var rivalen = K.Bestand.Lebt(wer) ? K.Beziehungen.Rivalen(wer) : wer == _fuerWen ? _rivalen : Array.Empty<int>(); var mentoren = K.Bestand.Lebt(wer) ? K.Beziehungen.Mentoren(wer) : wer == _fuerWen ? _mentoren : Array.Empty<int>();
        int platz = 1 + K.Bestand.Alle.Count(x => x.Nummer != wer && Lebenswerk(x.Nummer) > werk) + R.Start.Values.Count(s => s.GetProperty("gestorben").ValueKind == System.Text.Json.JsonValueKind.Number && s.GetProperty("lebenswerk").GetDouble() > werk); bool ich = wer == _fuerWen;
        return new Karriererueckblick(wer, ich ? _seit : p.Seit, p.Todestag ?? K.Heute, touren.Count, touren.Count(t => t.Oben.Contains(wer)), Leistungen(wer).Where(l => l.Art is not Leistungsart.Ehrung).Take(10).ToArray(), chronik, partner, rivalen, ich ? _gerettet : 0, ich ? _geholfen : 0, ich ? _schwer : 0,
            Ansehen(wer), Ruhm(wer), werk, Ehrung(wer), platz, chronik.Where(e => e.Art == Chronikart.NeueRoute).Select(e => Routenname(e.Ziel, e.Route)).Where(r => r.Length > 0).Distinct().ToArray(), NachIhmBenannt(wer), mentoren);
    }

    public bool HoereAuf()
    {
        if (!K.SpielerLebt || Stand(K.Spieler) == Karrierestand.Rente || K.Fahrten.Laufende(K.Spieler) is not null) return false;
        foreach (var f in K.Fahrten.Von(K.Spieler).ToArray()) K.Fahrten.Heraus(f, K.Spieler, Ausfallgrund.Abgesagt); K.Verteiler.Schritt(() => { Wechsle(K.Spieler, Karrierestand.Rente); Melde(new KarriereVorbei(K.Spieler)); }); K.Fragen.KlettertNichtMehr(); return true;
    }

    public IReadOnlyList<Nachfolger> Nachfolger => K.Spieler == 0 || K.SpielerLebt && Stand(K.Spieler) != Karrierestand.Rente ? Array.Empty<Nachfolger>()
        : _kinder.Select(k => (K: k, Alter: Kindalter(k))).Where(x => x.Alter >= 18 && (x.K.Wer == 0 || K.Bestand.Lebt(x.K.Wer))).Select(x => new Nachfolger(x.K.Nummer, x.K.Wer, x.Alter, x.K.Wer > 0 ? K.Bestand[x.K.Wer].Kletterer.Frau : Fest("tochter", K.Spieler * 50 + x.K.Nummer) < .5)).ToArray();
    private int Kindalter(Kind k) { var g = DateOnly.FromDayNumber(k.Geboren); return K.Heute.Year - g.Year - ((K.Heute.Month, K.Heute.Day).CompareTo((g.Month, g.Day)) < 0 ? 1 : 0); }
    internal DateOnly? Geboren(int kind) => _kinder.FirstOrDefault(k => k.Nummer == kind) is { } k ? DateOnly.FromDayNumber(k.Geboren) : null;

    private void SchreibeRueckblick(JsonObject teil) { teil["ich"] = new JsonArray(K.Spieler, _seit.DayNumber, _gerettet, _geholfen, _schwer); if (_rivalen.Length + _mentoren.Length > 0) (teil["rivalen"], teil["mentoren"]) = (Zahlen(_rivalen), Zahlen(_mentoren)); teil["kinder"] = Zahlen(_kinder.SelectMany(k => new[] { k.Nummer, k.Geboren, k.Wer })); }
    private void LiesRueckblick(JsonObject teil)
    {
        var a = Zahlen(teil["ich"]); foreach (var p in K.Bestand.Alle) if (_name.Finde(p.Nummer) is { Stand: Karrierestand.Halbrente } && p.Lebt) _halbrente.Add(p.Nummer);
        if (a[0] == K.Spieler) { (_fuerWen, _seit, _gerettet, _geholfen, _schwer) = (a[0], DateOnly.FromDayNumber(a[1]), a[2], a[3], a[4]); (_rivalen, _mentoren) = (Zahlen(teil["rivalen"]), Zahlen(teil["mentoren"])); var k = Zahlen(teil["kinder"]); for (int i = 0; i < k.Length; i += 3) _kinder.Add(new(k[i], k[i + 1], k[i + 2])); return; }
        // Jemand anderes spielt ab jetzt weiter: Briefe und Fragen des alten Spielers gehen ihn nichts an, die Zeitung bleibt
        (_fuerWen, _seit, _fuer) = (K.Spieler, K.Heute, 0); _post.Clear(); _unterwegs.Clear(); _imKasten.Clear(); _freundeVon.Clear();
    }
}

/// <summary>Nach dem Tod oder dem Aufhören geht es in derselben Welt weiter (P22, P199): mit einem neuen Kletterer oder mit dem eigenen Kind. Dafür wird die Welt gespeichert und mit dem neuen Spieler wieder geladen.</summary>
public static class Weiterspielen
{
    /// <summary>Darf jetzt jemand anderes übernehmen?</summary>
    public static bool Geht(Spielkern kern) => kern.Karrierewelt is { Spieler: not 0 } k && (!k.SpielerLebt || k.Ruhm.Stand(k.Spieler) == Karrierestand.Rente);

    /// <summary>Mit einem neu erstellten Kletterer, er muss schon in der Kartei stehen. Der alte lebt in der Welt weiter, wenn er nur aufgehört hat.</summary>
    public static Karrierewelt MitNeuem(Spielkern kern, Kletterer neu) { Welt(kern); return Uebergib(kern, neu.Nummer); }

    /// <summary>Mit dem Sohn oder der Tochter. Klettert das Kind noch nicht, fängt es jetzt an, die Kindheit spielt man nicht noch einmal.</summary>
    public static Karrierewelt MitKind(Spielkern kern, int nummer)
    {
        var k = Welt(kern); var kind = k.Ruhm.Nachfolger.FirstOrDefault(n => n.Nummer == nummer) ?? throw new ArgumentException("Dieses Kind gibt es nicht oder es ist noch zu jung", nameof(nummer)); int wer = kind.Wer, alt = k.Spieler; var freunde = Array.Empty<int>();
        if (wer == 0)
        {
            var e = k.Bestand[alt].Kletterer; var geboren = ((Ruhmthema)k.Ruhm).Geboren(nummer)!.Value; var a = kern.Anlage; var r = kern.Wuerfel;
            // China nimmt von 1966 an ein paar Jahre niemanden in den Kader auf. Das eigene Kind klettert trotzdem, gewürfelt wird es wie im letzten Jahr davor
            int jahr = Math.Clamp(k.Heute.Year, Welt_Jahr0, Welt_Jahr1); while (jahr > Welt_Jahr0 && !Startregeln.Aufnahme(e.Land, jahr)) jahr--;
            var n = NeuerKletterer.Gewuerfelt(a, kern.Kartei, r, jahr, true); n.Frau = kind.Tochter; if (a.Namen.GibtOrt(e.Land, e.Heimat)) n.SetzeHeimat(e.Land, e.Heimat); n.Alter = n.AlterWahl.OrderBy(x => Math.Abs(x - kind.Alter)).First();
            // Talent wird normal gewürfelt, der Schwerpunkt ist in drei von vier Fällen wie beim Elternteil (P197)
            string region = Startregeln.TalentRegion(e.Land, e.Namensliste); var talent = r.Choices(Enum.GetValues<Talentstufe>(), new double[] { 40, 30, 20, 9, 1 })[0]; n.Talent = talent;
            if (!n.PunkteWahl.Contains(n.Punkte)) n.Punkte = n.PunkteWahl.OrderBy(x => Math.Abs(x - n.Punkte)).First();      // gewürfelt waren sie für ein anderes Alter
            if (n.Pruefe().Count > 0) n.Talent = Talentstufe.Gut;      // im Staatskader nimmt man nur Talentierte, das Kind klettert auch ohne ihn
            n.Schwerpunkt = r.Random() < k.Regeln.Daten["familie_npc"].GetProperty("kind_klettert").GetProperty("schwerpunkt_wie_eltern").GetDouble() ? e.Schwerpunkt : a.Eigenschaften.WuerfleSchwerpunkt(r, region);
            n.WuerfleName(r); if (e.Nachname.Length > 0) n.Nachname = e.Nachname; n.WuerfleAussehen(r); n.VerteilePunkte(r); n.WuerfleCharakter(r); var neu = n.Fertig(kern.Kartei, r);
            (neu.Talent, neu.Geburtstag, neu.Land, neu.Heimat, neu.Namensliste) = (talent, geboren, e.Land, e.Heimat, e.Namensliste); if (k.Leute.Kind(alt, nummer) is { Name.Length: > 0 } heisst) neu.Vorname = heisst.Name; wer = neu.Nummer; freunde = Freunde(k, alt);
        }
        // Den Elternteil kennt es natürlich, er kann ihm als Mentor helfen
        bool neuDa = kind.Wer == 0; k = Uebergib(kern, wer); if (neuDa) { k.Leute.IstKindVon(wer, alt); k.Beziehungen.SindVerwandt(wer, alt); k.Verteiler.Schritt(() => k.Geld.NimmErbe(wer, alt, k.Bestand[wer].Kletterer.Geburtstag)); }
        foreach (int f in freunde) k.Beziehungen.LerntKennen(wer, f, Kennenlernort.VonFrueher); if (k.Bestand.Lebt(alt)) k.Beziehungen.LerntKennen(wer, alt, Kennenlernort.VonFrueher); return k;
    }
    private const int Welt_Jahr0 = Startregeln.ErstesJahr, Welt_Jahr1 = Kern.Welt.Weltjahr.Letztes;
    private static int[] Freunde(Karrierewelt k, int alt) => (k.Bestand.Lebt(alt) ? k.Beziehungen.Bekannte(alt).Where(w => k.Beziehungen.Sympathie(alt, w) >= 58) : k.Ruhm.TourenVon(alt).SelectMany(t => t.Oben.Concat(t.Dabei)).Where(w => w != alt && k.Bestand.Lebt(w)).Distinct()).Take(12).ToArray();

    private static Karrierewelt Welt(Spielkern kern) => Geht(kern) ? kern.Karrierewelt! : throw new InvalidOperationException("Der Spieler klettert noch");
    private static Karrierewelt Uebergib(Spielkern kern, int neu)
    {
        if (kern.Karrierewelt is { SpielerLebt: true, Ruhm: Ruhmthema r }) r.GibtAb(); return kern.SpielerWechselt(neu);
    }
}
