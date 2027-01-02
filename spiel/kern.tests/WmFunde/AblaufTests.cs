using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.WmFunde;

/// <summary>Was die Prüfer im World Mode fanden, Teil 1: Ablauf, Tod, Berg (AUFTRAG_WM_FUNDE).</summary>
public static class AblaufTests
{
    internal static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    internal static JsonNode? Knopf(GanzeTour t, string id) => t.Werte["bloecke"]!.AsArray().SelectMany(b => b!["knoepfe"]!.AsArray().Concat(b["zeilen"]!.AsArray().SelectMany(z => z!["knoepfe"]!.AsArray()))).FirstOrDefault(x => x!["id"]!.GetValue<string>() == id);
    internal static void Druecke(GanzeTour t, string id) { for (int i = 0; i < 20 && t.Drueber == Karriereseitennamen.Frage; i++) t.Klick("schliessen"); t.Klick("knopf", ("id", Knopf(t, id) is null ? throw new PruefungFehlt($"{t.Seite}: kein Knopf {id}, nur {t.Werte["bloecke"]!.ToJsonString()}") : id)); }

    /// <summary>Vom Ende der Straße bis an den Fuß des Bergs, gepackt und losgegangen.</summary>
    internal static GanzeTour ZuZweitAmFuss() { var t = AmFuss(1, "tour_zweit"); Ist.Gleich(2, t.Kern.Karrierewelt!.SpielerAmBerg!.Leute.Count, "zu zweit am Fuß"); return t; }
    internal static GanzeTour AmFuss(int nr, string was, bool los = true)
    {
        var t = new GanzeTour(nr, k => Karrierestart.Bringe(k, was)); t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1)); Druecke(t, "zum_berg");
        for (int i = 0; i < 300 && t.Seite == Karriereseitennamen.Reise; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } Druecke(t, new[] { "wahl0", "da", "packen", "bis_da", "tag_gehen", "ein_tag" }.First(id => Knopf(t, id) is not null)); }
        Ist.Gleich(Seitennamen.Packliste, t.Seite, "erst wird gepackt"); if (los) { t.Klick("los"); if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); Ist.Gleich(Seitennamen.Expedition, Hier(t), "am Fuß des Bergs"); } return t;
    }

    /// <summary>S F36: Steigt die eigene Figur heute auf, hält jeder Zeitknopf an und fragt.</summary>
    [Pruefung]
    public static void Ein_Tag_mit_eigenem_Aufstieg_vergeht_nie_still()
    {
        foreach (string wie in new[] { "tag", "woche", "ereignis" })
        {
            using var t = AmFuss(4, "expedition"); t.FragtAmEigenenTag = true; var x = t.Kern.Expedition!; int ich = t.Kern.Karrierewelt!.Spieler, gefragt = 0, selbst = 0;
            for (int i = 0; i < 400 && gefragt < 5 && Hier(t) != Seitennamen.Bericht; i++)
            {
                if (Hier(t) == Seitennamen.Expedition) { int vorher = x.Leute.First(l => l.Nummer == ich).Wo; var tag = x.Heute; t.Klick("vorspulen", ("wie", wie)); int jetzt = x.Leute.First(l => l.Nummer == ich).Wo; if (x.Heute > tag) Ist.Wahr(jetzt <= vorher, $"{wie}, {tag}: ohne Frage von Lager {vorher} nach {jetzt}"); continue; }
                if (Hier(t) == Seitennamen.AmBerg) { t.Klick("spielweise", ("nr", 2)); continue; } if (Hier(t) != Seitennamen.Frage) { t.Klick("antwort", ("nr", 0)); continue; } if (!t.Kern.Werte.FrageNachEigenemTag) { t.Klick("antwort", ("nr", 0)); continue; }
                Ist.Gleich(3, t.Werte["antworten"]!.AsArray().Count, "drei Antworten"); var heute = x.Heute; switch (gefragt++ % 4)
                {
                    case 3: t.Klick("antwort", ("nr", 0)); Ist.Wahr(Hier(t) is Seitennamen.AmBerg or Seitennamen.Frage, "selbst gehen"); selbst++; break;
                    case 1: t.Klick("antwort", ("nr", 1)); Ist.Gleich(heute, x.Heute, "heute bleiben, der Tag ist noch da"); Ist.Wahr(!t.Kern.Werte.FrageNachEigenemTag, "die Frage ist weg"); break;
                    case 0: t.Klick("antwort", ("nr", 2)); Ist.Gleich(heute.AddDays(1), x.Heute < heute.AddDays(1) ? x.Heute : heute.AddDays(1), "der Tag ist vorbei"); break;
                    case 2: t.Klick("schliessen"); Ist.Gleich(heute, x.Heute, "ohne Antwort vergeht nichts"); break;
                }
            }
            System.Console.WriteLine($"  {wie}: {gefragt} mal gefragt, {selbst} mal selbst gegangen, {x.Heute}"); Ist.Wahr(gefragt >= 3, "es fragt");
        }
    }

    /// <summary>Strom weg: Was nicht schon in der Datei steht, ist verloren. Danach lädt ein neues Spiel.</summary>
    private static (SeitenTests.Spieler S, string Seite) Hart(GanzeTour t) { var s = new SeitenTests.Spieler(t.Ordner, 7); s.Sende("start", "laden"); return (s, s.Kern.Ablauf.Seite); }

    /// <summary>S F1: Mit endgültigem Tod steht der Tod schon in der Datei, egal wann das Spiel hart endet, und ein Toter steht nie wieder am Berg.</summary>
    [Pruefung]
    public static void Nach_dem_Tod_lebt_niemand_wieder()
    {
        foreach (string was in new[] { "tour", "expedition" })
        {
            using var t = AmFuss(4, was); var k = t.Kern.Karrierewelt!; ((Seitenthema)k.Seiten).Endgueltig = true; Karriere.Fix11.Innen.Setze(t.Kern.Koerper(k.Spieler), "<Ursache>k__BackingField", Todesursache.Sturz); t.Klick("vorspulen", ("wie", "tag")); string nr = was; Ist.Gleich(Seitennamen.Bericht, Hier(t), "der Bericht kommt");
            var (s, seite) = Hart(t); using (s) { System.Console.WriteLine($"  {nr}: beim Bericht hart beendet, danach {seite}"); Ist.Wahr(seite is Seitennamen.Bericht or Karriereseitennamen.Ende, "nach dem Laden der Bericht oder das Ende"); if (seite == Seitennamen.Bericht) s.Sende("bericht", "neue_tour"); Ist.Gleich(Karriereseitennamen.Ende, s.Kern.Ablauf.Seite, "dann das Ende"); Ist.Wahr(!s.Kern.Karrierewelt!.SpielerLebt, "tot"); }
            t.Klick("neue_tour"); Ist.Gleich(Karriereseitennamen.Ende, Hier(t), "der Rückblick"); var (u, danach) = Hart(t); using (u) { System.Console.WriteLine($"  {nr}: beim Rückblick hart beendet, danach {danach}"); Ist.Wahr(!u.Kern.Karrierewelt!.SpielerLebt, "auch nach dem Weiter tot"); Ist.Gleich(Karriereseitennamen.Ende, danach, "der Rückblick"); }
        }
    }

    /// <summary>O F18: Wer am Fuß des Bergs absagt, kommt in der Karriere nach Hause, und was geschehen ist, gilt.</summary>
    [Pruefung]
    public static void Absagen_am_Fuss_fuehrt_nach_Hause_und_Tote_bleiben_tot()
    {
        using var t = ZuZweitAmFuss(); var k = t.Kern.Karrierewelt!; int ich = k.Spieler, anderer = k.SpielerAmBerg!.Leute.First(w => w != ich); var x = t.Kern.Koerper(anderer); Karriere.Fix11.Innen.Setze(x, "<Ursache>k__BackingField", Todesursache.Sturz); t.Kern.Koerperregeln.Verletze(t.Kern.Koerper(ich), Zustandsart.Knie, Stufe.Mittel);
        t.Klick("seite", ("id", Seitennamen.Planung)); t.Klick("absagen"); t.Klick("antwort", ("nr", 0)); System.Console.WriteLine($"  nach dem Absagen: {Hier(t)}"); if (Hier(t) == Seitennamen.Bericht) t.Klick("neue_tour"); Ist.Wahr(Hier(t).StartsWith("karriere_", System.StringComparison.Ordinal), "in der Karriere");
        for (int i = 0; i < 60 && k.Lage != Lebenslage.Zuhause; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } if (Knopf(t, "ankommen") is not null) Druecke(t, "ankommen"); else t.Klick("weiter", ("tage", 1)); } Ist.Gleich(Lebenslage.Zuhause, k.Lage, "zuhause"); Ist.Wahr(!k.Bestand.Lebt(anderer), "der Tote bleibt tot"); Ist.Wahr(k.Leute.KrankBis(ich) is not null, "das Knie ist noch verletzt");
    }

    /// <summary>S F2: Wer aus dem Basislager freiwillig heimgeht, liest seinen Bericht und kommt nach Hause, auch wenn die anderen weitermachen.</summary>
    [Pruefung]
    public static void Aus_dem_Basislager_heimgehen()
    {
        using var t = AmFuss(4, "expedition_mit OBJ_ANDES_ECUADORIAN_ANDES_CHIMBORAZO"); var k = t.Kern.Karrierewelt!; for (int i = 0; i < 60 && !t.Werte.ToJsonString().Contains("Go home"); i++) { if (Hier(t) == Seitennamen.Bericht) break; if (Hier(t) != Seitennamen.Expedition) t.Klick("antwort", ("nr", 0)); else t.Klick("vorspulen", ("wie", "tag")); }
        var x = t.Werte["jetzt"]!.AsArray().First(j => j!["knoepfe"]!.AsArray().Any(b => b!.GetValue<string>() == "Go home")); t.Klick("jetzt", ("nr", x!["nr"]!.DeepClone()), ("knopf", 0)); t.Klick("antwort", ("nr", 0)); Ist.Gleich(Seitennamen.Bericht, Hier(t), "der Bericht"); string b = t.Werte["zeilen"]!.ToJsonString(); System.Console.WriteLine("  " + b); Ist.Wahr(!b.Contains("No way to go on"), "er ging freiwillig");
        t.Klick("neue_tour"); for (int i = 0; i < 100 && k.Lage != Lebenslage.Zuhause; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } if (Knopf(t, "ankommen") is not null) Druecke(t, "ankommen"); else t.Klick("weiter", ("tage", 1)); } Ist.Gleich(Lebenslage.Zuhause, k.Lage, "zuhause");
    }

    /// <summary>O F1: So viele Tage, wie angekündigt sind, geht man auch.</summary>
    [Pruefung]
    public static void Der_Anmarsch_dauert_so_lang_wie_angekuendigt()
    {
        foreach (string was in new[] { "expedition", "expedition OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST" })
        {
            using var t = new GanzeTour(4, k => Karrierestart.Bringe(k, was)); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; double sagt = k.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage; t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1)); Druecke(t, "zum_berg"); double geht = t.Kern.Marsch?.Weg.Gehtage ?? 0; System.Console.WriteLine($"  {f.Ziel}: angekündigt {sagt:0.0}, gegangen ab {t.Kern.Marsch?.Weg.Start} {geht:0.0}"); Ist.Wahr(System.Math.Abs(sagt - geht) < 1, "gleich viele Tage");
        }
    }
}
