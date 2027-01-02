using System.Reflection;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-15 Teil C, was die Messung ändert: Vorräte verwehen und verderben (F9), Ausbessern kostet Kraft (F16), Unglücke merkt man sich befristet und nur, wer davon weiß (F30).</summary>
public static class Fix15ExpeditionTests
{
    private const BindingFlags Alle = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static void Setze(object o, string name, object wert) => o.GetType().GetProperty(name, Alle)!.GetSetMethod(true)!.Invoke(o, new[] { wert });

    [Pruefung]
    public static void Vorraete_verwehen_und_verderben()
    {
        var (e, berg, _) = ExpeditionTests.Baue(1, 8, 0); var l = e.Lager[e.Letztes]; Setze(l, "Rationen", 100.0); Setze(l, "MaterialKg", 50.0); berg.Weht = .1; e.Tag();
        Ist.Wahr(l.Rationen < 91 && l.MaterialKg < 46, $"was ohne Zelt liegt, holt der Sturm zum Teil: {l.Rationen:0.#} Rationen, {l.MaterialKg:0.#} kg");
        berg.Weht = 0; berg.Haelt = 3; for (int i = 0; i < 5; i++) e.Tag(); Ist.Wahr(l.Rationen < 1e-9, $"nach drei Tagen ist das Essen dort verdorben: {l.Rationen:0.#}");
    }

    [Pruefung]
    public static void Ausbessern_kostet_Kraft()
    {
        double Kraft(double stunden)
        {
            var (e, berg, _) = ExpeditionTests.Baue(1, 8, 0); for (int i = 0; i < 30 && (!e.Lager[1].Steht || berg.Wetter(e.Heute) == Phase.Sturm); i++) e.Tag(); /* bei Sturm geht keiner hinauf */ Ist.Wahr(e.Lager[1].Steht, "Lager 1 steht"); berg.SeilStunden = stunden;
            var wer = e.Da.Where(x => x.Wo == 0).Take(2).ToArray(); Ist.Gleich(2, wer.Length, "zwei sind unten"); // Nur die Arbeit, ohne die Nacht danach, die alles wieder auffüllt
            double vorher = wer.Sum(x => x.M.Koerper.Energie); typeof(Expedition).GetMethod("Mach", Alle)!.Invoke(e, new object[] { wer.ToList(), new Tagesauftrag(wer[0].Nummer, Tagwerk.SeilePruefen, 0, 1) }); return vorher - wer.Sum(x => x.M.Koerper.Energie);
        }
        double ohne = Kraft(0), mit = Kraft(4); Ist.Wahr(mit > ohne + 1, $"ausbessern strengt an: ohne {ohne:0.#}, mit {mit:0.#}");
    }

    [Pruefung]
    public static void Ein_Unglueck_merkt_sich_nur_wer_davon_weiss_und_nicht_ewig()
    {
        var (e, berg, _) = ExpeditionTests.Baue(1, 3, 0); Ist.Wahr(!e.Funk, "drei haben kein Funk"); var leute = e.Da.ToArray(); berg.Merkt = 3;
        typeof(Expedition).GetMethod("MerkeBahn", Alle)!.Invoke(e, new object[] { leute[0], Unfallursache.Lawine, new[] { leute[1] } });
        var dort = berg.Etappe(0, e.Heute, false) with { AbStelle = 0, BisStelle = 5 }; double Gemerkt(int nr) => (double)typeof(Expedition).GetMethod("Gemerkt", Alle)!.Invoke(e, new object[] { dort, nr })!;
        Ist.Wahr(Gemerkt(leute[1].Nummer) > 1, "wer dabei war, merkt es sich"); Ist.Gleich(1.0, Gemerkt(leute[2].Nummer), "wer nichts davon weiß, nicht");
        Setze(e, "Heute", e.Heute.AddDays(4)); Ist.Gleich(1.0, Gemerkt(leute[1].Nummer), "nach der Zeit für Lawinen ist es wie vorher");
    }

    /// <summary>Am echten Berg: Ein angeschlagenes Seil auszubessern braucht Zeit, halb so lang wie neu legen.</summary>
    [Pruefung]
    public static void Am_Everest_kostet_ein_Seilschaden_Zeit()
    {
        using var t = new GanzeTour(3); Spieltest.Stufe = "Elite"; try { Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Monat = 4, Leute = 6, Stil = "Siege" }); } finally { Spieltest.Stufe = "4"; }
        t.Klick("los"); var x = t.Kern.Expedition!; var ka = (Expeditionskarte)x.Berg; var leute = x.Da.Take(2).Select(q => q.M).ToArray(); var tag = x.Heute; int lager = 1;
        ka.Vorbereitet(lager, tag); var fix = t.Kern.Unterwegs.Fixseile; var stuecke = Enumerable.Range(ka.Lager[lager - 1], ka.Lager[lager] - ka.Lager[lager - 1]).Where(i => ka.Hinauf.Stellen[i].Klettern).SelectMany(i => fix.An(ka.Hinauf.Stellen[i], tag)).Take(3).ToArray();
        Ist.Wahr(stuecke.Length > 0, "auf der ersten Etappe hängen Seile"); foreach (var s in stuecke) { Setze(s, "Zustand", Geraetezustand.Angeschlagen); Setze(s, "SchadenSichtbar", true); }
        var (schaeden, _, stunden, _) = ka.PruefeSeile(leute, lager, tag); Console.WriteLine($"       {stuecke.Length} angeschlagen, {schaeden} gefunden und ausgebessert, {stunden:0.##} h");
        Ist.Wahr(schaeden > 0 && stunden > 0 && stunden < 12, "das kostet Zeit, aber keinen ganzen Tag");
        double weht = Enumerable.Range(0, 60).Count(d => ka.Verweht(x.Lager[x.Letztes].Feld, tag.AddDays(d)) > 0); Console.WriteLine($"       ganz oben weht es an {weht} von 60 Tagen");
    }
}
