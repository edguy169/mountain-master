using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Linien;
using MountainMaster.Tests.Bewegung;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>FIX-13 Teil A: ein Abstieg für alle (Funde 3, 21, 54, Merkliste 50) und was als Gipfel zählt (Funde 14, 15).</summary>
public static class Fix13WegeTests
{
    private static (Weg Auf, Weg Ab) Wege(Spielkern k, Linie l, bool seil = true) => ((Weg, Weg))Karriere.Fix11.Innen.Rufe(k, "Wege", l, seil)!;
    private static Spielkern Karte(string karte, int jahr) { var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(karte).Ok, karte); k.BaueWelt(jahr, 1); return k; }

    [Pruefung]
    public static void Vom_El_Capitan_geht_es_zu_Fuss_hinunter()
    {
        using var k = Karte("massiv_09_yosemite", 1990); var g = k.Gelaende!;
        foreach (string id in new[] { "ROUTE_EL_CAPITAN_THE_NOSE", "ROUTE_EL_CAPITAN_SALATH_WALL" })
        {
            var (auf, ab) = Wege(k, Linie.Aus(g.Route(id)!)); int ende = ab.Stellen[^1].FeldBis; double hoch = g.Z[auf.Stellen[^1].FeldBis] - (double)g.Z[ende], seil = ab.Stellen.Where(s => s.Klettern && s.Hoehenmeter < 0).Sum(s => -s.Hoehenmeter);
            Ist.Wahr(seil < hoch / 3, $"{id}: nur {seil:0} von {hoch:0} m am Seil"); Ist.Wahr(Abstiegssuche.Talorte(g).Contains(ende), "sie enden im Tal"); Ist.Wahr(Abstiegsprobe.Stunden(ab, true) < Abstiegsprobe.Stunden(auf.Hinunter(), true), "schneller als durch die Wand");
        }
    }

    [Pruefung]
    public static void Eiger_Abstieg_fuehrt_nie_ohne_Grund_hinauf()
    {
        using var k = Karte("massiv_06_eiger_moench_jungfrau", 1990); var g = k.Gelaende!; int zahl = 0, kurz = 0;
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 12 && r.Ziel.EndsWith("_EIGER") && k.Welt!.Jahr.Kennt(r.Nr)))
            foreach (double teil in new[] { 1, .7 })
            {
                var l = teil == 1 ? Linie.Aus(r) : Linie.Neu(g, "linie|kurz", Linienart.Gezeichnet, r.Felder.Take((int)(r.Felder.Length * teil)).ToArray()); var (auf, ab) = Wege(k, l); if (Wandende.Von(g, l.Ziel, k.Linienplaner.Regeln) == Linienende.InDerWand) { kurz++; continue; } zahl++;
                int ende = ab.Stellen[^1].FeldBis; Ist.Wahr(ende == l.Start || Abstiegssuche.Talorte(g).Contains(ende), $"{r.Id} {teil}: endet im Tal oder am Start");
                double hin = Abstiegsprobe.Hinauf(g, ab), eigen = Abstiegsprobe.Hinauf(g, auf.Hinunter()); Ist.Wahr(hin <= eigen + 100 || Am(ab) < Am(auf.Hinunter()) * .7, $"{r.Id} {teil}: {hin:0} m wieder hinauf, und am Seil sind es nicht viel weniger als durch die Wand zurück");
            }
        double Am(Weg w) => w.Stellen.Where(s => s.Klettern).Sum(s => Math.Abs(s.Hoehenmeter));
        Ist.Wahr(zahl > 20, $"{zahl} Linien geprüft, {kurz} enden in der Wand");
    }

    [Pruefung]
    public static void Andere_Teams_gehen_denselben_Weg_hinunter_wie_der_Spieler()
    {
        using var k = Karte("massiv_06_eiger_moench_jungfrau", 1990); var g = k.Gelaende!; int[] F(Weg w) => w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray();
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 12 && r.Ziel.EndsWith("_EIGER") && k.Welt!.Jahr.Kennt(r.Nr)).Take(12)) { var spieler = Wege(k, Linie.Aus(r)); var andere = k.BisOben(Weg.Auf(g, r, k.Unterwegs.Regeln)); var ab = (Weg)Karriere.Fix11.Innen.Rufe(k, "Abstieg", r, andere, true)!; if (Wandende.Von(g, r.Felder[^1], k.Linienplaner.Regeln) != Linienende.InDerWand) Ist.Wahr(F(spieler.Ab).SequenceEqual(F(ab)), r.Id); }
    }

    /// <summary>Eine Tour über die ganze Route, ohne dass etwas gewürfelt wird: jede Stelle ist geschafft.</summary>
    private static Kern.Wert.Tourergebnis Geschafft(Spielkern k, string route, out Kern.Leiten.Tourverlauf v)
    {
        var g = k.Gelaende!; var r = g.Route(route)!; var (auf, _) = Wege(k, Linie.Aus(r)); int ort = k.GipfelVon(auf), feld = auf.Stellen[^1].FeldBis; var tag = new DateOnly(k.Welt!.Jahr.Jahr, 7, 20);
        v = new Kern.Leiten.Tourverlauf { Gegend = g.Ordner, Beginn = tag, BeginnUhr = 5, Ausgangspunkt = auf.Stellen[0].FeldVon, Ziellinie = r.Id, Zielgipfel = ort < 0 ? null : ort }; v.Teilnehmer.Add(new(1, Kern.Leiten.Tourrolle.Teilnehmer)); double uhr = 5;
        foreach (var s in auf.Stellen) { double h = s.Minuten / 60; var t = tag.AddDays((int)(uhr / 24)); v.Stuecke.Add(new Kern.Leiten.Tourstueck { Tag = t, Uhr = uhr % 24, Stunden = h, Leute = new[] { 1 }, Felder = s.Glieder.Select(x => x.Feld).ToArray(), Wert = s.Wert, Art = s.Klettern ? Kern.Leiten.Fortbewegung.Frei : Kern.Leiten.Fortbewegung.Gehen, Geschafft = true, Linie = s.Linie, HoechsterPunkt = s.Glieder.Max(x => g.Z[x.Feld]) }); uhr += h; }
        if (ort >= 0) v.Gipfel.Add(new(ort, feld, tag.AddDays((int)(uhr / 24)), uhr % 24, new[] { 1 }, 1)); return k.TourwertungFuer(_ => false).Rechne(v);
    }

    [Pruefung]
    public static void Weit_unter_dem_Gipfel_zaehlt_die_Route_und_nicht_der_Gipfel()
    {
        using var k = Karte("massiv_06_eiger_moench_jungfrau", 2010); var g = k.Gelaende!; var weit = g.Routen.Where(r => r.Felder.Length > 12 && r.Ziel.EndsWith("_EIGER") && !r.Versuch && k.Tourwertung.Buch.GipfelZu(r.Ziel).All(o => g.Z[g.Orte[o].Feld] - g.Z[r.Felder[^1]] > 250)).ToArray(); Ist.Wahr(weit.Length > 0, "es gibt solche Routen");
        foreach (var r in weit.Take(6)) { var (auf, _) = Wege(k, Linie.Aus(r)); Ist.Gleich(-1, k.GipfelVon(auf), r.Id); var e = Geschafft(k, r.Id, out _); Ist.Wahr(e.Beste is { } b && b.Gipfel.All(x => x.Ort < 0) && b.Wert(k.Wertregeln) > 0, $"{r.Id}: die Route zählt, der Gipfel nicht"); }
    }

    [Pruefung]
    public static void Knapp_neben_dem_Gipfel_war_man_oben_und_bekommt_Ansehen()
    {
        foreach (var (karte, teil) in new[] { ("devils_tower", "DEVILS_TOWER"), ("massiv_47_saechsische_schweiz", "TEUFELSTURM"), ("massiv_139_castleton_tower", "CASTLETON"), ("massiv_64_lake_district", "PILLAR_ROCK") })
        {
            string? ordner = Karten.Ordner(Ort.Wurzel()).SelectMany(Directory.GetDirectories).Select(x => Path.GetFileName(x)!).FirstOrDefault(x => x.Contains(karte)); Ist.Wahr(ordner is not null, karte); using var k = Karte(ordner!, 2010); var g = k.Gelaende!; int oben = 0, zahl = 0;
            foreach (var r in g.Routen.Where(r => r.Felder.Length > 1 && !r.Versuch && r.Ziel.Contains(teil)).Take(10)) { zahl++; var e = Geschafft(k, r.Id, out var v); if (v.Gipfel.Count > 0) oben++; Ist.Wahr(e.Beste is { } b && b.Wert(k.Wertregeln) > 0, $"{r.Id}: Ansehen"); }
            Ist.Wahr(oben * 2 > zahl, $"{karte}: bei {oben} von {zahl} Routen war man oben");
        }
    }

    [Pruefung]
    public static void Das_Stueck_zum_Gipfel_uebersteht_den_Spielstand()
    {
        using var k = Karte("massiv_06_eiger_moench_jungfrau", 1990); var g = k.Gelaende!; int zahl = 0; int[] F(Weg w) => w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray();
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 4))
        {
            var auf = k.BisOben(Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht)); if (auf.Dazu.Length == 0) continue; zahl++; var ab = Weg.Auf(g, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht).Und(auf.Dazu.Reverse().ToArray(), true); Ist.Gleich(auf.Stellen[^1].FeldBis, ab.Stellen[0].FeldVon, r.Id);
            var f = F(auf); Ist.Wahr(f.Zip(f.Skip(1)).All(p => p.First != p.Second), "kein Feld doppelt"); Ist.Wahr(auf.Hinunter().Stellen.Count > 0, "zurück geht es auch"); Ist.Wahr(Math.Abs(auf.Stellen.Sum(s => s.LaengeM) - auf.LaengeM) < .01, "Länge");
        }
        Ist.Wahr(zahl > 3, zahl + " Routen mit einem Stück");
    }
}
