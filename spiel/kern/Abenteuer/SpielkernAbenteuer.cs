using System.Text.Json.Nodes;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern zu den Abenteuern ohne Klettern hält (S8.1).</summary>
public sealed partial class Spielkern
{
    private Abenteuerregeln? _abenteuerregeln; private Abenteuerumfeld? _abenteuerumfeld; private Datenbestand? _abenteuerAus; private IReadOnlyList<(string Ziel, string Name, string Pfad)>? _abenteuerliste; private Abenteuerbuch? _abenteuerbuch; private Abenteuerkarte? _abenteuerkarte; private long _abenteuerSaat;
    private const string AbenteuerImStand = "abenteuer";

    private void LadeAbenteuerregeln()
    {
        var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (_abenteuerregeln is not null && ReferenceEquals(d, _abenteuerAus)) return; var r = new Abenteuerregeln(d["abenteuer"], d["entscheiden_am_berg"]); double[] jahre = Jahreswerte.Zahlen(d["werte_nach_jahr"].GetProperty("jahre")), funk = Jahreswerte.Zahlen(d["werte_nach_jahr"].GetProperty("in_stufen").GetProperty("funkstation_kg"));
        _abenteuerumfeld = new(d["wetter"]) { R = r, K = Koerperregeln, G = Gemuetsregeln, E = Entscheidung, L = Leiterregeln, Bw = new Bewegungsregeln(d["bewegung"], d["entscheiden_am_berg"]), Gefahr = new Gefahrenregeln(d["gefahren"]), Wissen = new Wissensregeln(d["wissen_und_wege"], d["wissen_lernen"]), Lager = Lagerregeln, Planer = Lagerplaner, Not = Notfallregeln, Markt = new Ausruestung(d["ausruestung"]), MutMachen = Basislagerregeln.MutMachen, FunkKg = j => Jahreswerte.InStufen(jahre.Select(x => (int)x).ToArray(), funk, j) };
        _abenteuerregeln = r; _abenteuerAus = d; _abenteuerliste = null; _abenteuerbuch = null; _abenteuerkarte = null;
    }
    public Abenteuerregeln Abenteuerregeln { get { LadeAbenteuerregeln(); return _abenteuerregeln!; } }
    public Abenteuerumfeld Abenteuerumfeld { get { LadeAbenteuerregeln(); return _abenteuerumfeld!; } }
    /// <summary>Was auf welchem Abenteuer schon geschafft ist.</summary>
    public Abenteuerbuch Abenteuerbuch { get { LadeAbenteuerregeln(); return _abenteuerbuch ??= new(_abenteuerregeln!); } }

    /// <summary>Alle Abenteuer, deren Karte da ist. Beim ersten Mal wird dafür nachgesehen, was in den Kartenordnern liegt.</summary>
    public IReadOnlyList<(string Ziel, string Name, string Pfad)> Abenteuerliste { get { LadeAbenteuerregeln(); return _abenteuerliste ??= Kern.Abenteuer.Abenteuerkarte.Liste(Karten.Ordner(Wurzel), _abenteuerregeln!, Bericht); } }
    /// <summary>Liest die Karte eines Abenteuers. Die zuletzt gelesene bleibt da.</summary>
    public Abenteuerkarte Abenteuerkarte(string ziel)
    {
        LadeAbenteuerregeln(); if (_abenteuerkarte?.Ziel == ziel) return _abenteuerkarte; string pfad = Abenteuerliste.FirstOrDefault(x => x.Ziel == ziel).Pfad is { } da ? da : throw new ArgumentException("Von diesem Abenteuer gibt es keine Karte: " + ziel, nameof(ziel)); return _abenteuerkarte = Kern.Abenteuer.Abenteuerkarte.Lade(pfad, _abenteuerregeln!);
    }

    /// <summary>Die Karte, die zuletzt gelesen wurde, leer wenn noch keine.</summary>
    public string Abenteuerordner => _abenteuerkarte?.Ordner ?? "";

    /// <summary>Was die Leute auf dem Abenteuer des Spielers lernen. Es bleibt da, bis er heimfährt (F31).</summary>
    internal Karriere.Fern.Abenteuerlernen? Abenteuerlernbuch { get; set; }
    /// <summary>Das Abenteuer, das gerade läuft, null zuhause.</summary>
    public Abenteuer.Abenteuer? Abenteuer { get; private set; }

    private Geher AbenteuerGeher(int nummer, Ausstattung a) => new Geher(Kartei[nummer], Koerper(nummer), a).NachCharakter(Blick.Von(Kartei[nummer], Eigenschaften).Zuege, Abenteuerumfeld.Bw);
    /// <summary>Jemand aus der Kartei, der mitgeht. Eine Welt am Berg braucht es dafür nicht.</summary>
    /// <param name="ziel">Wie wichtig es ihm ist, danach richtet sich, wie viel er in Kauf nimmt (P183).</param>
    public Mitglied AbenteuerMitglied(int nummer, bool spieler = false, Zielgewicht ziel = Zielgewicht.Gross, double familie = 1)
    {
        var g = AbenteuerGeher(nummer, new Ausstattung()); return new Mitglied(g, Wesenszuege.Von(g.Wer, Eigenschaften)) { Blick = Blick.Von(g.Wer, Eigenschaften), Spieler = spieler, Ziel = ziel, Familie = familie, Vertraut = zu => Beziehungen.Vertrauen(nummer, zu), Mag = zu => Beziehungen.Sympathie(nummer, zu) };
    }

    /// <summary>Kommt man in diesem Jahr überhaupt an den Start? null heißt ja, sonst ab welchem Jahr.</summary>
    public int? AbenteuerAb(string ziel, int jahr) => Abenteuerkarte(ziel).AnreiseAb is { } ab && jahr < ab ? ab : null;

    /// <summary>
    /// Ein Abenteuer beginnt (P46, P344), mit oder ohne Spieler. Danach geht es mit <see cref="AbenteuerTag"/> oder <see cref="AbenteuerBisEtwasPassiert"/> weiter.
    /// </summary>
    /// <param name="leiter">null ist, wer am besten führt.</param>
    /// <param name="nachschub">Orte aus <see cref="Kern.Abenteuer.Abenteuer.Bestellbar"/>, wohin sie Nachschub bestellen. null bestellt überall, wo es geht.</param>
    /// <param name="saat">Für das Wetter, ohne Angabe wird sie ausgewürfelt.</param>
    public Abenteuer.Abenteuer BeginneAbenteuer(string ziel, DateOnly los, IReadOnlyList<Mitglied> leute, int? leiter = null, IReadOnlyList<int>? nachschub = null, int? kamele = null, double? rationen = null, bool funk = true, long? saat = null, bool schlitten = true, Wasserwahl wasser = Wasserwahl.Fragen)
    {
        var karte = Abenteuerkarte(ziel); _abenteuerSaat = saat ?? Wuerfel.RandInt(1, int.MaxValue); var stand = Abenteuerbuch.Von(ziel); var t = new Abenteuer.Abenteuer(karte, Abenteuerumfeld, new(new Wetter(Daten!["wetter"], _abenteuerSaat), Wetterzone(ziel)), AbenteuerRettung(karte, los.Year), los, stand.Begangen == 0, Wuerfel, Beziehungen) { Bezahlt = Einsaetze.Add, Schlitten = schlitten, Wasserwahl = wasser };
        t.Beginne(leute, leiter ?? leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Fuehrung))!.Nummer, nachschub ?? Kern.Abenteuer.Abenteuer.Bestellbar(karte, los.Year).Select(o => o.Nr).ToArray(), kamele, rationen, funk); Abenteuer = t; if (Karrierewelt?.SpielerAmBerg is { } fahrt && fahrt.Ziel == ziel) { t.EssenMehr = t.Gruppen[0].Rationen - leute.Count * (fahrt.BergBis.DayNumber - fahrt.BergAb.DayNumber + 1); FluegeZahlen(fahrt, t.Gruppen[0].Nachschub.Count); } KaufeKamele(t); if (Karrierewelt?.SpielerAmBerg is not null) (Abenteuerlernbuch = new(new(Karriereregeln.Daten["fern"]))).Haenge(t); return t;
    }
    /// <summary>In der Karriere kaufen sie ihre Kamele vorher (P349). ANNAHME: Alle teilen sich den Preis und am Ende das Geld zurück. Bei einem einzelnen Abenteuer kostet nichts.</summary>
    private void KaufeKamele(Abenteuer.Abenteuer t)
    {
        var wer = t.Gruppen.SelectMany(g => g.Leute).Select(l => l.Nummer).ToArray(); KameleKaufen(t.Gruppen.Sum(g => g.Kamele) - (Karrierewelt?.SpielerAmBerg?.Ziel == t.Karte.Ziel ? Abenteuerplan(t.Karte.Ziel, t.Beginn.Year, wer.Length).Kamele : 0), wer);
    }
    /// <summary>Beim Packen kann man sich bei den Flügen noch umentscheiden. Bezahlt wird nur der Unterschied zu dem, was die Kasse schon bezahlt hat (NACHSCHUB).</summary>
    private void FluegeZahlen(Karriere.Fahrt f, int bestellt) { if (NachschubFliegt(f.Ziel)) Karrierewelt!.Geld.TeileUnterwegs(f.Leute, (bestellt - (Karrierewelt.Geld.BezahlteFluege(f.Nr) ?? bestellt)) * (double)Karrierewelt.Geld.Flugpreis, Karriere.Zahlgrund.Nachschub, Karriere.Einnahme.Zurueck); }
    /// <summary>Für jedes Kamel, das noch lebt, bekommen sie die Hälfte zurück. ANNAHME: Wer geholt wird, lässt seine Kamele zurück.</summary>
    private void VerkaufeKamele(Abenteuer.Abenteuer t)
    {
        KameleVerkaufen(KameleUebrig(t), t.Gruppen.SelectMany(g => g.Lebende).Select(l => l.Nummer).Distinct().ToArray());
    }
    /// <summary>Wer von außen kommt (P151). An den Polen kommt selten jemand, sobald es dort Flüge gibt (S8.1, Frage 18).</summary>
    public Rettungsdienst AbenteuerRettung(Abenteuerkarte karte, int jahr) { var d = Notfallregeln.Dienst(Notfallregeln.Region(karte.Nr), jahr); return d.Stufe == Rettungsstufe.Niemand && Abenteuerregeln.Gefahr.RettungAb(karte.Ziel) is { } ab && jahr >= ab ? d with { Stufe = Rettungsstufe.Selten } : d; }
    private string Wetterzone(string ziel) => new Wetter(Daten!["wetter"], 1).ZoneAmBerg(ziel) ?? throw new InvalidDataException("Wetterzone " + ziel);

    /// <summary>Was diese Leute einpacken würden (S8.2). Es wird nichts gewürfelt, und es läuft danach auch kein Abenteuer.</summary>
    public (Abenteuer.Abenteuer Tour, Abenteuergruppe Gruppe) AbenteuerVorschlag(string ziel, DateOnly los, IReadOnlyList<int> leute, IReadOnlyList<int> nachschub, int? kamele, bool funk, bool schlitten)
    {
        var karte = Abenteuerkarte(ziel); var t = new Abenteuer.Abenteuer(karte, Abenteuerumfeld, new(_vorschlagWetter ??= new Wetter(Daten!["wetter"], 1), Wetterzone(ziel)), AbenteuerRettung(karte, los.Year), los, false, new Zufall(1)) { Schlitten = schlitten };
        var m = leute.Select(n => new Mitglied(new Geher(Kartei[n], Karrierewelt is null ? new Koerper(Kartei[n], Koerperregeln) : Kern.Koerper.Laden(Koerper(n).Speichern(), Kartei[n], Koerperregeln) /* in der Karriere so, wie es ihnen heute geht */, new Ausstattung()).NachCharakter(Blick.Von(Kartei[n], Eigenschaften).Zuege, Abenteuerumfeld.Bw), Wesenszuege.Von(Kartei[n], Eigenschaften)) { Blick = Blick.Von(Kartei[n], Eigenschaften) }).ToArray();
        return (t, t.Packvorschlag(m, m.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Fuehrung))!.Nummer, nachschub, kamele, null, funk));
    }
    private Wetter? _vorschlagWetter;
    /// <summary>Was man am Himmel über dem laufenden Abenteuer sieht.</summary>
    public Vorhersage AbenteuerVorhersage { get { if (Abenteuer is not { } t) throw new InvalidOperationException("Es läuft kein Abenteuer"); if (_abenteuerVorhersage is not { } v || !ReferenceEquals(v.Fuer, t.Wetter.W)) _abenteuerVorhersage = v = (t.Wetter.W, new Vorhersage(t.Wetter.W, Daten!["werte_nach_jahr"])); return v.Himmel; } }
    private (Wetter Fuer, Vorhersage Himmel)? _abenteuerVorhersage;
    /// <summary>Das laufende Abenteuer ist weg, ohne dass etwas gezählt wird.</summary>
    internal void VergissAbenteuer() => Abenteuer = null;

    /// <summary>Ein Tag, danach wird gespeichert.</summary>
    public void AbenteuerTag(Abenteuertat? wunsch = null) { (Abenteuer ?? throw new InvalidOperationException("Es läuft kein Abenteuer")).Tag(wunsch); NachEntscheidung(); }
    public void BeantworteAbenteuer(int wahl) { (Abenteuer ?? throw new InvalidOperationException("Es läuft kein Abenteuer")).Antworte(wahl); NachEntscheidung(); }
    public IReadOnlyList<Abenteuerereignis> AbenteuerBisEtwasPassiert() { var r = (Abenteuer ?? throw new InvalidOperationException("Es läuft kein Abenteuer")).BisEtwasPassiert(); NachEntscheidung(); return r; }

    /// <summary>Das Abenteuer ist vorbei: Es kommt ins Buch, und jeder, der am Ziel ist, bekommt seinen Wert.</summary>
    public IReadOnlyList<Personenwert> BeendeAbenteuer()
    {
        var t = Abenteuer ?? throw new InvalidOperationException("Es läuft kein Abenteuer"); if (!t.Fertig) throw new InvalidOperationException("Es sind noch Leute unterwegs"); var wert = Abenteuerwert.Alle(t, Abenteuerbuch, Wertregeln); if (Karrierewelt?.SpielerAmBerg is null) Abenteuerwert.Trage(t, Abenteuerbuch, Wertregeln); /* in der Karriere zählt es, wenn die Welt davon erfährt */ VerkaufeKamele(t); if (t.EssenMehr is { } essen) EssenAbrechnen(t.Karte.Ziel, essen, t.Gruppen.SelectMany(g => g.Lebende).Select(l => l.Nummer).Distinct().ToArray()); if (Karrierewelt is not null) Berganlaesse.AddRange(Karriere.Fern.Fernthema.Anlaesse(t)); Abenteuer = null; NachEntscheidung(); return wert;
    }

    private void SpeichereAbenteuer(JsonObject stand)
    {
        var buch = _abenteuerbuch?.Speichern(); if (Abenteuer is null && Abenteuerlernbuch is null && buch is not { Count: > 0 }) return; var o = new JsonObject(); if (buch is { Count: > 0 }) o["buch"] = buch; if (Abenteuer is { } t) { o["saat"] = _abenteuerSaat; o["lauf"] = t.Speichern(); } if (Abenteuerlernbuch is { } lb) o["lernt"] = lb.Speichern(); stand[AbenteuerImStand] = o;
    }
    private void LadeAbenteuer(JsonObject stand, Zufall wuerfel)
    {
        Abenteuer = null; Abenteuerlernbuch = null; _abenteuerbuch = null; if (stand[AbenteuerImStand] is not JsonObject o) return;
        try
        {
            _abenteuerbuch = Kern.Abenteuer.Abenteuerbuch.Laden(o["buch"] as JsonObject, Abenteuerregeln); if (o["lernt"] is JsonObject lb) Abenteuerlernbuch = Karriere.Fern.Abenteuerlernen.Laden(lb, new(Karriereregeln.Daten["fern"])); if (o["lauf"] is not JsonObject l) return; _abenteuerSaat = o["saat"]!.GetValue<long>(); string ziel = l["ziel"]!.GetValue<string>(); var karte = Abenteuerkarte(ziel); int jahr = DateOnly.FromDayNumber(l["beginn"]!.GetValue<int>()).Year;
            Abenteuer = Kern.Abenteuer.Abenteuer.Laden(l, karte, Abenteuerumfeld, new(new Wetter(Daten!["wetter"], _abenteuerSaat), Wetterzone(ziel)), AbenteuerRettung(karte, jahr), wuerfel, m => { var x = Entscheiden.Bergtour.LadeMitglied(m, AbenteuerGeher, Eigenschaften, null, Abenteuerumfeld.Markt); int nr = x.Nummer; x.Vertraut = zu => Beziehungen.Vertrauen(nr, zu); x.Mag = zu => Beziehungen.Sympathie(nr, zu); return x; }, Beziehungen); Abenteuer.Bezahlt = Einsaetze.Add; Abenteuerlernbuch?.Haenge(Abenteuer);
        }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException or System.Text.Json.JsonException) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
