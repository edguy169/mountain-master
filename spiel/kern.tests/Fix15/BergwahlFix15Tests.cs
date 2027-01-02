using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil A, Gruppe "Wahl am Berg": Was der Kern kann, muss man auch drücken können. Alles über die Brücke, wie die Oberfläche es tut.</summary>
public static class BergwahlFix15Tests
{
    /// <summary>Eine Einzeltour bis zum ersten Bild im Lager oder am Berg.</summary>
    private static GanzeTour Los(int nr, string gebiet = "massiv_09_yosemite")
    {
        var g = new GanzeTour(nr); g.Klick("neue_tour"); while (g.Kern.Werte.Berg3D!.Gegend != gebiet) g.Klick("zeile_aendern", ("zeile", "gebiet"), ("richtung", 1)); g.Klick("weiter"); g.Klick("team_wuerfeln"); g.Klick("weiter"); g.Klick("los"); for (int i = 0; i < 4 && g.Werte.ContainsKey("antworten"); i++) g.Klick("antwort", ("nr", 0));
        return g;
    }
    /// <summary>Vom Lager bis zum ersten Bild am Berg.</summary>
    private static void Hinauf(GanzeTour g)
    {
        for (int i = 0; i < 40 && g.Seite != Seitennamen.AmBerg; i++)
            if (g.Seite == Seitennamen.Frage) g.Klick("antwort", ("nr", 0));
            else if (g.Seite == Seitennamen.Morgen) g.Klick("fertig");
            else if (g.Werte["jetzt"]!.AsArray().FirstOrDefault(x => x!["knoepfe"]!.AsArray().Count > 0) is { } j) g.Klick("jetzt", ("nr", j["nr"]!.GetValue<int>()), ("knopf", 0));
            else g.Klick("vorspulen", ("wie", "tag"));
        Ist.Gleich(Seitennamen.AmBerg, g.Seite, "am Berg");
    }

    /// <summary>F01: Die eigene Figur kann selbst eine Tablette nehmen, im Lager und am Berg.</summary>
    [Pruefung] public static void Man_kann_selbst_eine_Tablette_nehmen()
    {
        using var g = Los(1);
        JsonArray Knoepfe() => g.Werte["tabletten"]!.AsArray();
        void Nimm(Func<int> vorrat, string wo)
        {
            Ist.Gleich(2, Knoepfe().Count, "zwei Knöpfe " + wo); int vorher = vorrat(); g.Klick("tablette", ("id", "schmerz"));
            Ist.Gleich(vorher - 1, vorrat(), "eine weniger " + wo); if (vorher > 1) Ist.Wahr(Knoepfe()[0]!["warnung"]!.GetValue<string>().Length > 0, "die zweite warnt " + wo);
        }
        if (g.Seite == Seitennamen.Expedition) { Nimm(() => g.Kern.Expedition?.Lager[0].Medizin ?? g.Kern.Bergtour!.Tablettenvorrat, "im Lager"); Hinauf(g); }
        Nimm(() => g.Kern.Bergtour!.Tablettenvorrat, "am Berg");
    }

    /// <summary>F10: Vorsichtig, normal oder schnell für die eigene Seilschaft, und die Rechnung nimmt es.</summary>
    [Pruefung] public static void Man_kann_das_Tempo_waehlen()
    {
        using var g = Los(1); if (g.Seite == Seitennamen.Expedition) Hinauf(g);
        var t = g.Kern.Bergtour!; var gr = t.Gruppen.First(x => x.Leute.Any(l => l.Spieler)); var st = gr.Auf.Stellen.First(s => !s.Klettern);
        var gang = () => g.Kern.Vorausschau.Stelle(gr.Leute, st, MountainMaster.Kern.Entscheiden.Technik.Ueblich, gr.Jetzt)!.Wie.Gangart;
        Ist.Gleich(MountainMaster.Kern.Bewegung.Gangart.Normal, gang(), "ohne Wahl wie gewohnt");
        Ist.Gleich(3, g.Werte["tempo"]!.AsArray().Count, "drei Knöpfe am Berg");
        g.Klick("tempo", ("nr", 2)); Ist.Gleich(MountainMaster.Kern.Bewegung.Gangart.Schnell, gang(), "schnell");
        if (g.Seite == Seitennamen.AmBerg) { g.Klick("tempo", ("nr", 1)); Ist.Gleich(MountainMaster.Kern.Bewegung.Gangart.Vorsichtig, gang(), "vorsichtig"); }
    }

    private const System.Reflection.BindingFlags Innen = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
    private static object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethod(name, Innen)!.Invoke(o, a);
    private static object? Feld(object o, string name) => o.GetType().GetField(name, Innen)!.GetValue(o);

    /// <summary>Bis zu einem Bild am Berg mit Knöpfen. Danach ruft die Prüfung auf, was sonst mitten im Tun geschieht, und drückt weiter.</summary>
    private static (GanzeTour, MountainMaster.Kern.Entscheiden.Berggruppe) Mitten()
    {
        var g = Los(1); if (g.Seite == Seitennamen.Expedition) Hinauf(g);
        return (g, g.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Spieler)));
    }
    private static string[] Namen(GanzeTour g) => g.Werte["wahl"]!.AsArray().Select(w => w!["name"]!.GetValue<string>()).ToArray();
    private static void BisZurFrage(GanzeTour g, string name)
    {
        for (int i = 0; i < 6 && !Namen(g).Contains(name); i++) g.Klick("wahl", ("nr", 0));
        Ist.Wahr(Namen(g).Contains(name), "die Frage kommt nicht: " + string.Join(", ", Namen(g)));
    }

    /// <summary>F14: Klemmt das Seil, fragt das Spiel: noch einmal hinauf oder abschneiden. Die Frage übersteht das Laden.</summary>
    [Pruefung] public static void Beim_klemmenden_Seil_wird_gefragt()
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (g, gr) = Mitten(); using var _ = g; var t = g.Kern.Bergtour!; var st = gr.Auf.Stellen.First(s => s.Klettern);
            Rufe(t, "SeilKlemmt", gr, st, gr.Leute.ToArray());
            BisZurFrage(g, "Cut the rope"); Ist.Gleich(2, Namen(g).Length, "zwei Antworten");
            g.Lade(); gr = g.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Spieler)); Ist.Wahr(Namen(g).Contains("Cut the rope"), "nach dem Laden ist die Frage weg");
            g.Klick("wahl", ("nr", wahl)); Ist.Wahr(Feld(gr, "Klein") is null, "die Frage ist erledigt");
            var seil = MountainMaster.Kern.Bewegung.Ausstattung.Beste(gr.Leute.Select(l => l.Geher).ToArray(), MountainMaster.Kern.Bewegung.Teil.Seil); Ist.Wahr((seil is { Halb: true }) == (wahl == 1), "gekappt nur, wenn man kappt");
        }
    }

    /// <summary>F15: Vor der Nacht ohne Dach fragt das Spiel, ob man eine Schneehöhle gräbt.</summary>
    [Pruefung] public static void Bei_der_Schneehoehle_wird_gefragt()
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (g, gr) = Mitten(); using var _ = g; var t = g.Kern.Bergtour!;
            var art = t.GetType().Assembly.GetType("MountainMaster.Kern.Entscheiden.Kleinfrage")!;
            gr.GetType().GetField("Klein", Innen)!.SetValue(gr, Activator.CreateInstance(art, false, 0, 0, 10.0));
            BisZurFrage(g, "Dig a snow cave"); var vorher = gr.Jetzt; int feld = gr.Feld;
            g.Klick("wahl", ("nr", wahl)); Ist.Wahr(Feld(gr, "Klein") is null, "die Frage ist erledigt"); Ist.Wahr(gr.Jetzt > vorher, "die Nacht ist nicht vergangen");
            Ist.Wahr(((int?)gr.GetType().GetProperty("HoehleMisslang", Innen)?.GetValue(gr) ?? (int?)gr.GetType().GetField("HoehleMisslang", Innen)?.GetValue(gr)) == feld == (wahl == 1) || wahl == 0, "ohne Höhle merkt er sich das");
        }
    }

    /// <summary>F16: Wann spätestens umgekehrt wird, wählt man selbst, beim Zielwählen und unterwegs beim Plan. Ohne Wahl bleibt alles wie bisher.</summary>
    [Pruefung] public static void Man_kann_die_Umkehrzeit_waehlen()
    {
        int? Zeit(GanzeTour g) => g.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Spieler)).Umkehrzeit?.Hour;
        var g = new GanzeTour(1); using var _ = g; g.Klick("neue_tour"); while (g.Kern.Werte.Berg3D!.Gegend != "massiv_09_yosemite") g.Klick("zeile_aendern", ("zeile", "gebiet"), ("richtung", 1));
        Ist.Wahr(g.Werte["zeilen"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "umkehr"), "keine Zeile beim Ziel");
        for (int i = 0; i < 13; i++) g.Klick("zeile_aendern", ("zeile", "umkehr"), ("richtung", 1));
        g.Klick("weiter"); g.Klick("team_wuerfeln"); g.Klick("weiter"); g.Klick("los"); for (int i = 0; i < 4 && g.Werte.ContainsKey("antworten"); i++) g.Klick("antwort", ("nr", 0));
        Ist.Gleich(12, Zeit(g), "die gewählte Zeit gilt");
        g.Zeig(Seitennamen.Planung); g.Klick("aendern", ("id", "umkehr")); Ist.Gleich(13, Zeit(g), "unterwegs geändert");
    }
}
