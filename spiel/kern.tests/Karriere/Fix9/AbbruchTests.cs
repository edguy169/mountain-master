using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Karriere.Zeit;

namespace MountainMaster.Tests.Karriere.Fix9;

/// <summary>FIX-9, Punkt 3: Wer entführt oder heimgeschickt wird, war bis dahin wirklich unterwegs.</summary>
public static class AbbruchTests
{
    private static Karrierewelt Geladen(Karrierewelt k)
    {
        var s = k.Kern.Speicherstand(); var kern = KletterHilfe.Neu(99); string pfad = Path.GetTempFileName(); try { SpielstandDatei.Speichern(pfad, s); kern.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } finally { File.Delete(pfad); }
        return Karrierewelt.Laden(kern, System.Text.Json.Nodes.JsonNode.Parse(s.Stand["karriere"]!.ToJsonString())!.AsObject(), Probe9.Themen().Und(() => new Probe9.Ohr()));
    }

    [Pruefung]
    public static void Was_vor_der_Entfuehrung_geschah_gilt()
    {
        var (k, o) = Probe9.Neu(1000, 3, false); string ziel = ReisenTests.Finde("_KOH_E_BANDAKA"); k.BisZu(new DateOnly(1979, 5, 1)); var frei = Probe9.Freie(k, 700); Probe9.Stark(k, frei);
        for (int i = 0; i + 1 < frei.Length; i += 2) k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", frei[i], new[] { frei[i], frei[i + 1] }, k.Heute.AddDays(i % 30), 28)); k.Weiter(40); var h = Geladen(k); k.Weiter(260); h.Weiter(260); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), "nach dem Laden geht alles gleich weiter");
        var weg = o.Von<Zwischenfall>().Where(z => z.Art != Zwischenfallart.Raub).ToDictionary(z => z.Fahrt.Nr); var vorbei = o.Von<FerneTourVorbei>().Where(x => weg.ContainsKey(x.Fahrt.Nr)).ToArray(); var oben = o.Von<Gipfel>().Where(g => weg.ContainsKey(g.Fahrt.Nr)).ToArray();
        Console.WriteLine($"       {weg.Count} Fahrten hören wegen eines Zwischenfalls auf, {oben.Length} davon waren vorher schon oben, {vorbei.Count(x => x.Hoechster > 0 && x.Stunden == 0)} mitten in der Tour, {o.Von<FerneTourVorbei>().Count()} Fahrten insgesamt");
        Ist.Wahr(vorbei.Length == weg.Count && oben.Length > 0, "ihre Tour zählt bis zu diesem Tag"); foreach (var g in oben) Ist.Wahr(g.Ergebnis.Gipfeltag < k.Heute, "der Gipfeltag steht dabei"); Ist.Gleich(0, k.Fahrten.Alle.Count, "niemand bleibt am Berg stehen");
    }

    [Pruefung]
    public static void Auch_wer_auf_der_Karte_des_Spielers_klettert_wird_mitten_heraus_geholt()
    {
        Holer? h = null; var k = Weltprobe.Neu(300, 5, Probe9.Themen().Und(() => h = new Holer()).Statt("seiten", () => new Probe9.Selbst()), true); k.BisZu(new DateOnly(1963, 7, 1)); Probe9.SpielerHin(k, Probe9.Eiger, "", 40); var l = Probe9.Freie(k, 24); Probe9.Stark(k, l); var f = Enumerable.Range(0, 12).Select(i => Probe9.Schicke(k, Probe9.Eiger, "", new[] { l[2 * i], l[2 * i + 1] }, 1, 20).Nr).ToHashSet(); int mitten = 0;
        for (int t = 0; t < 25; t++)
        {
            k.FolgeDemBerg(k.Heute.AddDays(1)); foreach (var x in k.Zeit.InDerNaehe().Where(x => x.AufDerKarte && f.Contains(x.Fahrt.Nr))) { mitten++; f.Remove(x.Fahrt.Nr); k.Verteiler.Schritt(() => h!.Holt(x.Fahrt.Nr)); }
        }
        Console.WriteLine($"       {mitten} Teams mitten in der Tour geholt"); Ist.Wahr(mitten > 0, "eines war gerade unterwegs"); k.FolgeDemBerg(k.Heute.AddDays(1)); foreach (var z in h!.Weg) { Ist.Wahr(z.Stand != Fahrtstand.AmBerg, "sie sind weg vom Berg"); Ist.Wahr(k.Kern.Gemeinschaft!.Teams.All(t => t.Tour is not { Fertig: false } || t.Leute.All(m => !z.Leute.Contains(m.Nummer))), "und stehen nicht mehr auf der Karte"); }
        k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(k.SpielerAmBerg!, Bergergebnis.Umgekehrt)); k.Weiter(60); Ist.Gleich(0, k.Fahrten.Alle.Count, "alle kommen heim");
    }
    [Pruefung]
    public static void Lawinen_holen_auch_fern_Seile_und_die_Karte_zeigt_dasselbe()
    {
        if (Ort.Karte(Ort.Everest) is null) throw new PruefungFaelltAus("die Karte vom Everest ist hier nicht da"); var seile = new List<int[]>(); int vorher = 0, fern = 0;
        foreach (bool nochEineTour in new[] { false, true })
        {
            var (k, _) = Probe9.Neu(300, 9, true); k.Geld.Bekomme(k.Spieler, 20000, Einnahme.Sonstiges); var l = Probe9.Freie(k, 6); var zwei = Probe9.Freie(k, 2, 40); Probe9.Stark(k, l); Probe9.Stark(k, zwei); foreach (int w in l) k.Geld.Bekomme(w, 20000, Einnahme.Sonstiges); int Seil() => k.Speichern()["themen"]!["fern"]!["berge"]!["massiv_01_everest"]?["seile"]?["stuecke"]!.AsArray().Count ?? 0;
            k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, ReisenTests.Everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", l[0], l, new DateOnly(1963, 2, 1), 100)); k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, ReisenTests.Everest, "", k.Spieler, new[] { k.Spieler }, new DateOnly(1963, 9, 15), 90)); k.BisZu(new DateOnly(1963, 8, 1)); vorher = Seil();
            if (nochEineTour) k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ReisenTests.Finde("_LOBUCHE_EAST"), "", zwei[0], zwei, new DateOnly(1963, 8, 5), 40)); while (k.SpielerAmBerg is null) k.Weiter(20); if (nochEineTour) fern = Seil(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "die Karte ist da"); seile.Add(k.Kern.Unterwegs.Fixseile.Stuecke.Select(s => s.Feld).Order().ToArray());
        }
        Console.WriteLine($"       im August {vorher} Stück Seil, nach der fernen Tour {fern}, bei der Ankunft {seile[1].Length}"); Ist.Wahr(vorher > 0 && fern < vorher, "etwas ist weg"); Ist.Wahr(seile[0].SequenceEqual(seile[1]), "ob dazwischen jemand dort war, ändert daran nichts");
    }
    private sealed class Holer : Thema
    {
        public override string Kennung => "holer"; public readonly List<Fahrt> Weg = new(); protected override void Verbinde() => Auf<Zwischenfall>(z => Weg.Add(z.Fahrt)); public void Holt(int nr) => Merke(K.Heute.AddDays(1), "zeit/zwischenfall", 0, nr, nameof(Zwischenfallart.Festgehalten));
    }
}
