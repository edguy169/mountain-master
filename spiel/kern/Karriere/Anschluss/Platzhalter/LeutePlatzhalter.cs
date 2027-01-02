using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 2. Die vorgefertigten Figuren mit ihren Werten, dazu Gewürfelte wie im Prototyp. Niemand lernt oder verlernt etwas, gestorben wird am Berg und im Alter (P299).</summary>
public class LeutePlatzhalter : Thema, ILeute
{
    public override string Kennung => "leute";

    private sealed class Krank { public DateOnly Bis; }
    private sealed class Lernstand { public double[] Tage = new double[Begriffe.AnzahlFaehigkeiten]; }
    private Angaben<Krank> _krank = null!;
    private Angaben<Lernstand> _gelernt = null!;
    private (int Alter, double Chance)[] _sterben = Array.Empty<(int, double)>();
    private double _frauenMal = 1;

    protected override void Verbinde()
    {
        _krank = NeueAngaben("krank", (Krank k) => k.Bis.DayNumber, n => new Krank { Bis = DateOnly.FromDayNumber(n.GetValue<int>()) });
        _gelernt = NeueAngaben("gelernt", (Lernstand l) => new JsonArray(l.Tage.Select(t => (JsonNode?)t).ToArray()), n => new Lernstand { Tage = n.AsArray().Select(t => t!.GetValue<double>()).ToArray() });
        var a = K.Regeln.Daten["altern"];
        _sterben = a.GetProperty("chance_im_jahr").EnumerateObject().Select(p => (int.Parse(p.Name, CultureInfo.InvariantCulture), p.Value.GetDouble())).OrderBy(p => p.Item1).ToArray();
        _frauenMal = a.GetProperty("frauen_mal").GetDouble();
        Auf<Geburtstag>(m =>
        {
            if (Fest("alter", m.Wer, K.Heute) < SterbeChance(m.Wer, m.Alter)) Merke(K.Heute.AddDays((int)Wuerfel.RandRange(360)), "leute/tod", m.Wer);
            if (m.Alter == 60) Nachwuchs();     // wer aufhört, macht Platz für Neue
        });
        Auf<Gestorben>(m => { if (K.Bestand.Alter(m.Wer) < 60) Nachwuchs(); _krank.Entferne(m.Wer); _gelernt.Entferne(m.Wer); });
        Faellig("leute/tod", v => Stirbt(v.Wer, Todesart.Alter));
        Faellig("leute/neu", _ => K.Bestand.Nimm(Wuerfle()));
        Faellig("leute/gesund", v =>
        {
            if (_krank.Finde(v.Wer) is not { } k || k.Bis != K.Heute) return;      // inzwischen liegt er länger
            _krank.Entferne(v.Wer);
            Melde(new Genesen(v.Wer));
            if (v.Wer == K.Spieler) K.Halte(Anhaltegrund.VerletzungVerheilt, v.Wer);
        });
        K.Kalender.Biete("training", t => Trainiert(t.Wer, Array.IndexOf(Begriffe.FaehigkeitCodes.ToArray(), t.Angabe) is >= 0 and var f ? (Faehigkeit)f : Faehigkeit.Ausdauer, t.Anteil));
        K.Kalender.Biete("erholung", t => Erholt(t.Wer, t.Anteil));
    }

    /// <summary>Die Welt ist schon voll, neu anfangen heißt hier nur, dass noch niemand krank ist.</summary>
    protected override void Nachtragen() { }

    // ---- Wer in der Welt ist ---------------------------------------------------------------------------------------------------

    public virtual void FuelleWelt(int zahl)
    {
        foreach (var (name, f) in K.Regeln.Figuren)
        {
            if (K.Kern.Kartei.Namen.Contains(name)) continue;
            bool klettert = !Codes(f, "hard_aversions_or_constraints").Contains("NO_CLIMBING");
            K.Bestand.Nimm(Figur(name, f), klettert ? Personenart.Kletterer : Personenart.Organisator);
        }
        while (K.Bestand.AnzahlLebende < zahl) K.Bestand.Nimm(Wuerfle());
    }

    private Kletterer Wuerfle() => NeuerKletterer.Gewuerfelt(K.Kern.Anlage, K.Kern.Kartei, Wuerfel, K.Heute.Year, wieAndere: true).Fertig(K.Kern.Kartei, Wuerfel);

    private static IEnumerable<string> Codes(JsonElement f, string feld) => f.GetProperty(feld).EnumerateArray().Select(x => x.GetString()!);

    private Kletterer Figur(string name, JsonElement f)
    {
        var anlage = K.Kern.Anlage;
        string land = f.GetProperty("modern_origin_id").GetString()!, ort = f.GetProperty("home_subregion_id").GetString()!;
        bool frau = f.GetProperty("representation_gender_id").GetString() == "WOMAN";
        var geboren = DateOnly.ParseExact(f.GetProperty("birth_date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var n = new NeuerKletterer(anlage, K.Kern.Kartei, K.Heute.Year) { Frau = frau, Alter = K.Heute.Year - geboren.Year };
        n.SetzeHeimat(land, anlage.Namen.GibtOrt(land, ort) ? ort : anlage.Namen.Orte(land).First());
        n.WuerfleAussehen(Wuerfel);
        int trenn = name.IndexOf(' ');
        var eig = new[] { "physical_trait_ids", "personality_trait_ids", "hard_aversions_or_constraints", "positive_preference_ids", "region_interest_ids" }.SelectMany(x => Codes(f, x))
            .Select(c => anlage.Eigenschaften.Finde(c)).OfType<Eigenschaft>().Distinct().ToList();
        long zahl = anlage.Gesicht(n.Aussehen.Typ, frau, n.Aussehen.Gesicht).Zahl;
        return K.Kern.Kartei.Nimm(new Kletterer
        {
            Vorname = trenn < 0 ? name : name[..trenn], Nachname = trenn < 0 ? "" : name[(trenn + 1)..], Frau = frau, Geburtstag = geboren, Land = land, Heimat = n.Heimat, Namensliste = n.Namensliste,
            Talent = Begriffe.Talent(f.GetProperty("talent_level_id").GetString()!) ?? Talentstufe.Normal, Schwerpunkt = Begriffe.SchwerpunktVon(f.GetProperty("talent_template_id").GetString()!) ?? Schwerpunkt.Allrounder,
            Koennen = Begriffe.FaehigkeitCodes.Select(c => (byte)f.GetProperty("skills").GetProperty(c).GetInt32()).ToArray(), Eigenschaften = eig.Select(e => e.Nr).ToList(),
            Zahl = zahl, Wahl = n.Aussehen, Entstanden = K.Heute.Year, Miene = anlage.Gesichter.Miene(zahl, eig.Select(e => e.Code).ToList(), Gesichter.Jahrzehnt(K.Heute.Year)),
        });
    }

    private void Nachwuchs() => Merke(K.Heute.AddDays(1 + (int)Wuerfel.RandRange(365)), "leute/neu");

    // ---- Wie es ihm geht -------------------------------------------------------------------------------------------------------

    public virtual double Koennen(int wer, Faehigkeit f) => K.Bestand[wer].Kletterer[f];
    public virtual double FehltForm(int wer, Faehigkeit f) => 0;
    public virtual DateOnly? KrankBis(int wer) => _krank.Finde(wer) is { } k && k.Bis > K.Heute ? k.Bis : null;
    public virtual bool KannKlettern(int wer) => K.Bestand.Finde(wer) is { Lebt: true, Art: Personenart.Kletterer or Personenart.Hochtraeger } && KrankBis(wer) is null && K.Bestand.Alter(wer) is >= 14 and <= 70;

    public virtual void Trainiert(int wer, Faehigkeit f, double tage)
    {
        if (_gelernt.Finde(wer) is not { } l) _gelernt[wer] = l = new Lernstand();
        l.Tage[(int)f] += tage;
    }

    /// <summary>Wie viele Trainingstage jemand schon hat, für Prüfungen des Gerüsts.</summary>
    public double Trainingstage(int wer, Faehigkeit f) => _gelernt.Finde(wer)?.Tage[(int)f] ?? 0;

    public virtual void Erholt(int wer, double tage) { }

    /// <summary>Der Platzhalter kennt keine Wunden, er gibt jedem einen frischen Körper. Seit dem Krankenhaus (WM-FUNDE 1) fragt die Zeit danach.</summary>
    public virtual Koerper KoerperFuerTour(int wer) => new(K.Bestand[wer].Kletterer, K.Kern.Koerperregeln);

    public virtual void Verletze(int wer, DateOnly bis, int schwere)
    {
        if (!K.Bestand.Lebt(wer) || bis <= K.Heute || KrankBis(wer) >= bis) return;
        _krank[wer] = new Krank { Bis = bis };
        Merke(bis, "leute/gesund", wer);
        Melde(new Verletzt(wer, bis, schwere));
        if (wer != K.Spieler && K.SpielerLebt && K.Beziehungen.Kennt(K.Spieler, wer)) K.Halte(Anhaltegrund.UnfallBeiFreunden, wer);
    }

    public virtual void VomBerg(int wer, Koerper koerper, string ziel = "", double trauer = 0)
    {
        var l = koerper.Leiden.Where(x => x.Stufe >= Stufe.Mittel).ToArray();
        if (l.Length > 0) Verletze(wer, K.Heute.AddDays(l.Max(x => (int)Math.Ceiling(x.Heiltage * x.Rest))), (int)l.Max(x => x.Stufe));
    }

    public virtual void Stirbt(int wer, Todesart art, string ziel = "", Todesursache ursache = Todesursache.Keine, DateOnly? am = null)
    {
        if (!K.Bestand.IstGestorben(wer, am)) return;
        Melde(new Gestorben(wer, art, ziel, ursache));
        if (K.SpielerLebt && K.Beziehungen.Kennt(K.Spieler, wer)) K.Halte(Anhaltegrund.UnfallBeiFreunden, wer);
    }

    public virtual void ZiehtUm(int wer, string heimat)
    {
        var k = K.Bestand[wer].Kletterer;
        string von = k.Heimat;
        if (von == heimat) return;
        k.Heimat = heimat;
        Melde(new Umgezogen(wer, von, heimat));
    }

    private double SterbeChance(int wer, int alter)
    {
        if (alter < _sterben[0].Alter) return 0;
        int i = Array.FindLastIndex(_sterben, s => s.Alter <= alter);
        double c = i == _sterben.Length - 1 ? _sterben[i].Chance : _sterben[i].Chance + (_sterben[i + 1].Chance - _sterben[i].Chance) * (alter - _sterben[i].Alter) / (_sterben[i + 1].Alter - _sterben[i].Alter);
        return K.Bestand[wer].Kletterer.Frau ? c * _frauenMal : c;
    }
}
