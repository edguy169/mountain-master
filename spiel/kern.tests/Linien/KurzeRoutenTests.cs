using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using MountainMaster.Tests.Wert;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Linien;

/// <summary>Die Suche schlägt Routen vor, die in der Wand enden (S4.5b, P340).</summary>
public static class KurzeRoutenTests
{
    private sealed record Lage(TourwertungTests.Buehne B, Linienplaner Plan, int Netz, int[] Fuss, int[] Oben, EigeneKarte Karte);

    private static Lage Am(string gegend, string route, int jahr)
    {
        var b = new TourwertungTests.Buehne(gegend, jahr); var g = b.G; var plan = new Linienplaner(b.U.Welt, BewegungHilfe.Regeln, new Linienregeln(JahrTests.Daten["linien"]), b.Linien); var r = g.Route(route)!;
        int netz = r.Felder.Where(f => g.Wand[f] > 0).GroupBy(f => g.Wand[f] - 1).OrderByDescending(x => x.Count()).First().Key; var karte = new EigeneKarte(g.Berg, "kurz", b.U.Welt.Szene); karte.Lerne(g.Wandnetze[netz].FeldJePunkt.Where(f => f >= 0).Distinct(), 3);
        return new(b, plan, netz, plan.Rand(netz).Unten, new[] { r.Felder[^1] }, karte);
    }
    private static readonly Plankopf Anfaenger = new(new Blick(5, 4, 5, 6), 5), Koenner = new(new Blick(9, 7, 8, 8), 9, true);
    private static void Passt(Lage l, IReadOnlyList<Vorschlag> kurze)
    {
        foreach (var v in kurze)
        {
            Ist.Wahr(v.Meinung.Ende == Linienende.InDerWand && v.Meinung.KannAbseilen && v.Meinung.Zutrauen != Zutrauen.ZuSchwer && v.Meinung.Unbekannt == 0, "endet in der Wand, zum Abseilen hält etwas, und er traut es sich zu");
            Ist.Wahr(v.Meinung.Saetze.Any(s => s.Schluessel == "linie.kein_gipfel"), "er sagt, dass es keinen Gipfel gibt und dass man abseilt"); Ist.Wahr(v.Neu || v.Route is not null, "neu oder eine bekannte kurze Route");
        }
        for (int i = 1; i < kurze.Count; i++) Ist.Wahr(Neuheit.Neu(kurze[i].Linie.Felder.ToHashSet(), kurze[i - 1].Linie.Felder.ToHashSet()) >= .3, "jede ist anders");
    }

    [Pruefung]
    public static void Ist_ihm_die_ganze_Wand_zu_schwer_schlaegt_er_kurze_Routen_vor()
    {
        var l = Am(Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", 1966);
        var nie = l.Plan.Vorschlaege(l.Karte, Anfaenger, l.Fuss, l.Oben); Ist.Wahr(nie.All(v => v.Meinung.Ende != Linienende.InDerWand), "ohne den Wunsch sucht er nur bis oben");
        var v = l.Plan.Vorschlaege(l.Karte, Anfaenger, l.Fuss, l.Oben, kurz: Kurz.WennZuSchwer); var kurze = v.Where(x => x.Meinung.Ende == Linienende.InDerWand).ToArray(); Ist.Wahr(v.Count is >= 1 and <= 3 && kurze.Length >= 1, $"mindestens eine kurze ({kurze.Length} von {v.Count})"); Passt(l, kurze);
        Ist.Wahr(l.Plan.Vorschlaege(l.Karte, Koenner, l.Fuss, l.Oben, kurz: Kurz.WennZuSchwer).All(x => x.Meinung.Ende != Linienende.InDerWand), "wer die ganze Wand schafft, bekommt keine");
        // Was er vorschlägt, zählt dann auch, wenn er es klettert
        var linie = l.B.Linien.Merke(kurze[0].Linie); var t = new TourwertungTests.Schreiber(l.B, new(1966, 7, 1), false, "El Capitan", linie.Id, (1, Tourrolle.Teilnehmer), (2, Tourrolle.Teilnehmer)).Klettere(linie.Felder, new[] { 1, 2 }, linie: linie.Id);
        Ist.Wahr(l.B.W.Rechne(t.V).Leute[0].Leistungen.Single().Gipfel.Single() is { InDerWand: true, NeueRoute: true }, "geklettert ist es eine neue Route"); Ist.Wahr(l.B.W.Schaetze(linie, l.Plan.Bild.Lies(l.Karte, Anfaenger), Expeditionsart.Alpinstil, true, false, new(1966, 7, 1), l.B.Ort("El Capitan"))!.Gipfel[0] is { InDerWand: true, NeueRoute: true, Laenge: > 0 }, "und beim Planen steht der Wert dabei");
    }

    [Pruefung]
    public static void Hat_er_nur_einen_Tag_schlaegt_er_kurze_Routen_vor()
    {
        var l = Am(Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", 1966); double tag = l.Plan.Regeln.StundenAmTag;
        var v = l.Plan.Vorschlaege(l.Karte, Koenner, l.Fuss, l.Oben, kurz: Kurz.NurEinTag); Ist.Wahr(v.Any(x => x.Meinung.Ende == Linienende.InDerWand), "auch der Könner bekommt eine kurze"); Passt(l, v.Where(x => x.Meinung.Ende == Linienende.InDerWand).ToArray());
        foreach (var x in v) { double ab = x.Meinung.Ende == Linienende.InDerWand ? x.Meinung.AufstiegM / 50 / 3 : 0; Ist.Wahr(x.Meinung.Stunden + ab <= tag + .5, $"hinauf und abgeseilt an einem Tag ({x.Meinung.Stunden:0.0} und {ab:0.0} Stunden)"); }
    }

    [Pruefung]
    public static void Eine_gemalte_Linie_darf_in_der_Wand_enden_und_er_sagt_was_er_davon_haelt()
    {
        var l = Am(Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", 1966); var g = l.B.G; var r = g.Route("ROUTE_EL_CAPITAN_SEA_OF_DREAMS")!;
        bool Haelt(int f) => l.B.U.Rechnung.Risse(f) <= 2 || g.RoutenAmFeld(f).Any(l.B.U.Welt.Jahr.Kennt); var mitten = Enumerable.Range(3, r.Felder.Length - 4).Where(i => Wandende.Von(g, r.Felder[i], l.Plan.Regeln) == Linienende.InDerWand).ToArray();
        Linie Mal(int i) => l.Plan.AusStrich(r.Felder[..(i + 1)], l.Karte, Koenner)!;
        var gut = Mal(mitten.First(i => Haelt(r.Felder[i]))); Ist.Gleich((Linienende.InDerWand, true), l.Plan.Ende(gut, l.Karte, Koenner), "dort hält ein Haken"); Ist.Wahr(l.Plan.Beurteile(gut, l.Karte, Koenner).Saetze.Any(s => s.Schluessel == "linie.kein_gipfel"), "kein Gipfel, und man seilt ab");
        if (mitten.Where(i => !Haelt(r.Felder[i])).Cast<int?>().FirstOrDefault() is int n) { var schlecht = Mal(n); Ist.Gleich((Linienende.InDerWand, false), l.Plan.Ende(schlecht, l.Karte, Koenner), "dort hält keiner"); Ist.Wahr(l.Plan.Beurteile(schlecht, l.Karte, Koenner).Saetze.Any(s => s.Schluessel == "linie.kein_stand"), "das sagt er auch"); Ist.Wahr(l.Plan.Ende(schlecht, l.Karte, Koenner with { Bohrzeug = true }).Geht, "mit Bohrzeug geht es"); }
        else throw new PruefungFehlt("an Sea of Dreams gibt es keine Stelle ohne Risse mehr, bitte eine andere Route nehmen");
        Ist.Wahr(l.Plan.Ende(Linie.Aus(r), l.Karte, Koenner) is { Wo: Linienende.Oben, Geht: true }, "bis zum oberen Rand ist die Wand zu Ende");
    }

    [Pruefung]
    public static void Auch_kurze_Routen_findet_er_in_einer_Sekunde()
    {
        var l = Am(Ort.Eiger, "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", 1966); double laengste = 0; int zahl = 0;
        foreach (var kopf in new[] { Anfaenger, Koenner }) foreach (var kurz in new[] { Kurz.WennZuSchwer, Kurz.NurEinTag })
            { l.Plan.Bild.Lies(l.Karte, kopf); long vorher = Dateizugriff.Gelesen; var uhr = Stopwatch.StartNew(); var v = l.Plan.Vorschlaege(l.Karte, kopf, l.Fuss, l.Oben, kurz: kurz); laengste = Math.Max(laengste, uhr.Elapsed.TotalSeconds); Ist.Gleich(vorher, Dateizugriff.Gelesen, "keine Datei"); var k = v.Where(x => x.Meinung.Ende == Linienende.InDerWand).ToArray(); zahl += k.Length; Passt(l, k); }
        Ist.Wahr(zahl > 0, "auch in der Eiger-Nordwand findet er welche"); Ist.Wahr(laengste <= 1, $"höchstens eine Sekunde ({laengste:0.00})");
    }

    [Pruefung]
    public static void Andere_Kletterer_bekommen_kurze_Routen_mit_derselben_Suche()
    {
        using var k = KletterHilfe.Neu(4); Ist.Wahr(k.Betrete(Ort.Yosemite).Ok, "Gegend"); k.BaueWelt(1975, 4); var g = k.Gelaende!; var plan = k.Linienplaner;
        int cap = plan.WandVon(g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Ziel), mitte = plan.WandVon(g.Route("ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY")!.Ziel);
        Ist.Gleich(plan.WandDer(g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!), cap, "die Wand der Nose"); Ist.Gleich(plan.WandDer(g.Route("ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY")!), mitte, "die Wand von Central Pillar of Frenzy");
        MountainMaster.Kern.Entscheiden.Mitglied Wer(int fels, int wand)
        {
            var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut), 1975).Fertig(k.Kartei, k.Wuerfel); p[Faehigkeit.Fels] = fels; p.Eigenschaften.Clear();
            var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Felssicherung), 5); m.Karte!.Lerne(g.Wandnetze[wand].FeldJePunkt.Where(f => f >= 0).Distinct(), 3); return m;
        }
        var schwach = Wer(4, cap); var uhr = Stopwatch.StartNew(); var neue = k.KurzeRoutenFuer(schwach, cap); double s = uhr.Elapsed.TotalSeconds; Ist.Wahr(s <= 1, $"höchstens eine Sekunde ({s:0.00})");
        Ist.Wahr(neue.Count > 0 && neue.All(v => v.Neu), "wem El Capitan zu schwer ist, der sucht sich etwas Neues darin"); Ist.Wahr(k.KurzeRoutenFuer(Wer(5, cap), cap, true).Count > 0, "wer nur einen Tag hat, auch"); Ist.Gleich(0, k.KurzeRoutenFuer(Wer(9, cap), cap).Count, "wer die Wand schafft und Zeit hat, sucht nichts Kurzes");
        var bekannt = k.KurzeRoutenFuer(Wer(9, mitte), mitte); Ist.Wahr(bekannt.Any(v => v.Route?.Id == "ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY") && bekannt.All(v => v.Route is not null && !v.Neu), "bekannte kurze Routen kommen für jeden infrage");
        foreach (var v in neue.Concat(bekannt)) Ist.Wahr(v.Meinung.Ende == Linienende.InDerWand && v.Meinung.Zutrauen != Zutrauen.ZuSchwer && v.Meinung.Saetze.Any(x => x.Schluessel == "linie.kein_gipfel"), "endet in der Wand, ist nicht zu schwer, und er weiß, dass es keinen Gipfel gibt");
        Ist.Wahr(k.KurzeRoutenFuer(schwach, cap).Select(v => string.Join(',', v.Linie.Felder)).SequenceEqual(neue.Select(v => string.Join(',', v.Linie.Felder))), "zweimal gefragt, dieselbe Antwort");
        k.BaueWelt(1970, 4); Ist.Wahr(k.KurzeRoutenFuer(Wer(9, mitte), mitte).All(v => v.Route is null), "vor 1973 kennt sie noch keiner");
    }
}
