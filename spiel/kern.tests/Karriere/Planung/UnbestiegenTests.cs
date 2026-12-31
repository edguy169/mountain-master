using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Planung;

/// <summary>Wer auf einen Berg will, auf dem noch niemand war, weiß über den Weg nichts. Dann gelten P222 und P225 wie bei jeder neuen Linie.</summary>
public static class UnbestiegenTests
{
    private const string Turm = "OBJ_KARAKORAM_BALTORO_MUZTAGH_NAMELESS_TOWER";
    private static int Dazu(Karrierewelt k, int geld, params string[] wesen) { var x = Geldprobe.Mensch(k.Kern, "GERMAN", "München", 32, wesen); for (int i = 0; i < 10; i++) x.Koennen[i] = 9; k.Bestand.Nimm(x); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(x.Nummer, "WEALTHY", geld); k.Weiter(1); return x.Nummer; }
    private static object? Tu(object o, string name, params object?[] a) => o.GetType().GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).First(m => m.Name == name && m.GetParameters().Length == a.Length).Invoke(o, a);

    [Pruefung]
    public static void Auf_einen_unbestiegenen_Berg_faehrt_man_nicht_als_kenne_man_den_Weg()       // P222, P225
    {
        var k = Weltprobe.Neu(200); string ziel = Turm; Ist.Wahr(!k.Ruhm.SchonGeschafft(ziel), "noch niemand oben");
        bool Faehrt(int wer) { var x = Tu(k.Planung, "BesteRoute", wer, ziel, Zielgewicht.Traum, null, 0, true); Ist.Wahr(x is not null, "er sieht eine Linie"); Ist.Wahr(Innen.Feld<double>(x!, "Unbekannt") > .3, "und kennt sie kaum"); Ist.Wahr(Tu(k.Planung, "PlanB", wer, ziel, Tu(k.Planung, "Wesen", wer)) is null, "ein anderer Weg ist nicht bekannt"); var a = new object?[] { wer, Innen.Feld<System.Collections.IDictionary>(k.Planung, "_kopf")[wer], Tu(k.Planung, "Wesen", wer), x, Zielgewicht.Traum, false }; bool ja = (bool)Tu(k.Planung, "Vorbereitet", a)!; Ist.Wahr(!(bool)a[5]!, "zum Erkunden gibt es dort nichts"); return ja; }
        Ist.Wahr(!Faehrt(Dazu(k, 500000, "vorsichtig")), "ein Vorsichtiger fährt nicht extra hin"); Ist.Wahr(!Faehrt(Dazu(k, 1000)), "mit wenig Erspartem fährt keiner hin"); Ist.Wahr(Faehrt(Dazu(k, 500000, "abenteuerlustig")), "ein Abenteuerlustiger mit genug Geld schon");
    }

    [Pruefung]
    public static void Wer_dort_schon_umgekehrt_ist_kennt_den_Weg_deshalb_noch_nicht()       // P222, P225
    {
        var k = Weltprobe.Neu(200); string route = k.Fern.Routen(Turm).First(r => r.Id.Contains("BRITISH", StringComparison.Ordinal)).Id; bool Nochmal(string wesen, int geld)
        {
            int wer = Dazu(k, geld, wesen); var kopf = Innen.Feld<System.Collections.IDictionary>(k.Planung, "_kopf")[wer]!; k.Planung.MerkeLinie(wer, Turm, route); var x = Tu(k.Planung, "BesteRoute", wer, Turm, Zielgewicht.Traum, null, 0, true)!; Ist.Gleich(route, Innen.Feld<string>(x, "Route"), "die gemerkte Linie"); return (bool)Tu(k.Planung, "TrautSichHin", wer, kopf, Tu(k.Planung, "Wesen", wer), x, false)!;
        }
        Ist.Wahr(Nochmal("abenteuerlustig", 500000), "ein Abenteuerlustiger mit genug Geld versucht es noch einmal"); Ist.Wahr(!Nochmal("abenteuerlustig", 1000), "ohne Geld nicht"); Ist.Wahr(!Nochmal("vorsichtig", 500000), "ein Vorsichtiger nicht");
    }
}
