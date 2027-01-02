using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-LÜCKEN, Teil A: Was beim Spieler nicht ankam. Die Nummern sind die aus BERICHT_REDWM_K1.md und K2.</summary>
public static class LueckenATests
{
    private static LeuteseitenTests.Klicker Auf(Karrierewelt k, string seite) { var s = new LeuteseitenTests.Klicker(k.Kern); s.Oeffne(seite); return s; }
    private static IEnumerable<JsonNode> Bloecke(LeuteseitenTests.Klicker s) => s.Werte["bloecke"]!.AsArray().Select(b => b!);
    private static IEnumerable<JsonNode> Zeilen(LeuteseitenTests.Klicker s, string block) => Bloecke(s).Where(b => (string)b["id"]! == block).SelectMany(b => b["zeilen"]!.AsArray().Select(z => z!));
    private static void Druecke(LeuteseitenTests.Klicker s, string id) => s.Tu("knopf", new() { ["id"] = id });

    [Pruefung]
    public static void F15_vor_dem_Kauf_waehlt_er_wie_viel_er_leiht_und_sieht_was_bleibt()
    {
        var k = Griffe.Welt(15); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 60_000); var s = Auf(k, Karriereseitennamen.Wohnung);
        Druecke(s, "kauf_Klein"); Ist.Wahr(!k.Geld.Haushalt(ich).Eigen, "Ansehen kauft noch nichts"); var z = Zeilen(s, "kauf").ToArray(); Ist.Wahr(z.Length >= 5, "er sieht Preis, Umzug, Kredit, Rest im Monat und was auf dem Konto bleibt");
        var kredit = z.First(x => (string)x["id"]! == "kredit"); Ist.Wahr(kredit["liste"]!.AsArray().Count > 2, "er kann wählen, wie viel"); Ist.Wahr((int)kredit["stelle"]! == kredit["liste"]!.AsArray().Count - 1, "vorgeschlagen ist, was die Bank höchstens gibt");
        s.Tu("zeile_waehlen", new() { ["zeile"] = "kredit", ["nr"] = 0 }); Druecke(s, "kaufen"); Druecke(s, "kaufen");
        Ist.Wahr(k.Geld.Haushalt(ich).Eigen, "gekauft"); Ist.Gleich(0, k.Kredite(ich).Count, "ohne Kredit gekauft heißt ohne Kredit");
    }

    [Pruefung]
    public static void F15_auch_wenn_der_Partner_den_Kauf_anregt_waehlt_er_den_Kredit()
    {
        var k = Griffe.Welt(16); int ich = k.Spieler, sie = k.Passend(ich); k.Allein(ich, sie); k.Sauber(ich, 80_000); k.Sauber(sie, 0); k.Paar(ich, sie);
        var w = k.Geld.KannKaufen(ich); Ist.Wahr(w is not null, "er kann kaufen"); var privat = k.Beziehungen; Rufe(privat, "FragtNachKauf", w!.Value);
        var q = k.Fragen.Offen.Last(f => f.Art == "beziehungen/kaufen"); k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 0)); Ist.Wahr(!k.Geld.Haushalt(ich).Eigen, "mit dem Ja allein ist noch nichts unterschrieben");
        var zwei = k.Fragen.Offen.Last(f => f.Art == "beziehungen/kredit"); Ist.Wahr(zwei.Antworten.Count >= 3, "voll, ohne und doch nicht"); k.Verteiler.Schritt(() => k.Fragen.Beantworte(zwei.Nr, zwei.Antworten.Count - 2));
        Ist.Wahr(k.Geld.Haushalt(ich).Eigen && k.Kredite(ich).Count == 0, "ohne Kredit gekauft");
    }
}
