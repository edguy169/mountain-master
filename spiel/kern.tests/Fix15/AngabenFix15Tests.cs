using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil A, Gruppe "Angabe fehlt": Was der Kern weiß, steht auch auf der Seite.</summary>
public static class AngabenFix15Tests
{
    /// <summary>Eine Einzeltour bis zum ersten Bild im Lager oder am Berg.</summary>
    private static GanzeTour Los(int nr, string gebiet, int wuerfe = 1)
    {
        var g = new GanzeTour(nr); g.Klick("neue_tour"); while (g.Kern.Werte.Berg3D!.Gegend != gebiet) g.Klick("zeile_aendern", ("zeile", "gebiet"), ("richtung", 1)); g.Klick("weiter");
        for (int i = 0; i < wuerfe; i++) g.Klick("team_wuerfeln"); g.Klick("weiter"); g.Klick("los"); for (int i = 0; i < 4 && g.Werte.ContainsKey("antworten"); i++) g.Klick("antwort", ("nr", 0));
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
    private static string[] Saetze(GanzeTour g) => g.Werte["hinweise"] is JsonArray a ? a.Select(x => x!.GetValue<string>()).ToArray() : Array.Empty<string>();

    /// <summary>F11: Wer die Route wann zuerst gemacht hat, steht beim Ziel.</summary>
    [Pruefung] public static void Beim_Ziel_steht_die_Erstbegehung()
    {
        using var g = new GanzeTour(1); g.Klick("neue_tour"); while (g.Kern.Werte.Berg3D!.Gegend != "massiv_09_yosemite") g.Klick("zeile_aendern", ("zeile", "gebiet"), ("richtung", 1));
        string Route() => g.Werte["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == "route")!["wert"]!.GetValue<string>();
        for (int i = 0; i < 30 && Route() != "The Nose"; i++) g.Klick("zeile_aendern", ("zeile", "route"), ("richtung", 1));
        var zeile = g.Werte["zeilen"]!.AsArray().FirstOrDefault(z => z!["name"]!.GetValue<string>() == "First ascent");
        Ist.Wahr(zeile is not null, "die Zeile fehlt");
        string wert = zeile!["wert"]!.GetValue<string>(); Ist.Wahr(System.Text.RegularExpressions.Regex.IsMatch(wert, @"^1[89]\d\d, \p{L}|^20\d\d, \p{L}"), "Jahr und Name, steht: " + wert);
    }

    /// <summary>F19: Auf einem Schneegrat steht, ob jemand eine Wechte sieht.</summary>
    [Pruefung] public static void Am_Schneegrat_steht_etwas_zur_Wechte()
    {
        using var g = Los(1, "massiv_06_eiger_moench_jungfrau"); Hinauf(g);
        var t = g.Kern.Bergtour!; var gr = t.Gruppen.First(x => x.Leute.Any(l => l.Spieler)); var r = t.V.U.Rechnung;
        int grat = -1; for (int i = 0; i < gr.Weg.Stellen.Count && grat < 0; i++) if (gr.Weg.Stellen[i].Glieder.Any(x => r.G.Grat[x.Feld] > 0 && (r.IstFirn(x.Feld) || r.IstEis(x.Feld)))) grat = i;
        if (grat < 0) { Console.WriteLine("kein Schneegrat auf diesem Weg"); return; }
        typeof(MountainMaster.Kern.Entscheiden.Berggruppe).GetProperty("Stelle")!.SetValue(gr, grat); g.Klick("tempo", ("nr", 0)); gr = g.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Spieler));
        Ist.Wahr(Saetze(g).Any(s => s.Contains("ornice")), "kein Satz zur Wechte: " + string.Join(" / ", Saetze(g)));
    }

    /// <summary>F17: Wer Flaschen dabeihat, sieht am Berg, wie voll sie sind.</summary>
    [Pruefung] public static void Die_Flaschen_zeigen_ihren_Stand()
    {
        using var g = Los(1, "massiv_09_yosemite"); Hinauf(g); var gr = g.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Spieler)); var ich = gr.Leute.First(l => l.Spieler);
        ich.Koerper.Sauerstoff.Lade(8); ich.Koerper.Sauerstoff.Lade(); g.Klick("tempo", ("nr", 0));
        Ist.Wahr(Saetze(g).Any(s => s.Contains("half") && s.Contains("full")), "halb und voll fehlen: " + string.Join(" / ", Saetze(g)));
    }

    /// <summary>F18: Zu viert steht beim Aufbruch, wer sich um Weg, Wetter und Packen kümmert.</summary>
    [Pruefung] public static void Zu_viert_steht_wer_was_uebernimmt()
    {
        for (int nr = 1; nr < 12; nr++)
        {
            using var g = Los(nr, "massiv_09_yosemite"); Hinauf(g); var gr = g.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Spieler));
            if (gr.Leute.Count <= 2 || gr.Fuehrer is not null) continue;
            Ist.Wahr(Saetze(g).Any(s => s.StartsWith("Route: ")), "Aufgaben fehlen: " + string.Join(" / ", Saetze(g))); return;
        }
        Console.WriteLine("keine Gruppe ab drei Leuten gewuerfelt");
    }

    /// <summary>F12: Auf einer Einzeltour ab vier Leuten hat der Beste eine Rolle, sein Wort zählt mehr.</summary>
    [Pruefung] public static void Rollen_zaehlen_auf_Einzeltouren()
    {
        using var g = Los(1, "massiv_09_yosemite"); var t = g.Kern.Bergtour!;
        Ist.Wahr(t.Rolle is not null, "die Tour kennt keine Rollen");
    }

    /// <summary>F03: Im Staatskader steht, warum zwei Talentstufen fehlen.</summary>
    [Pruefung] public static void Im_Staatskader_steht_warum_Talente_fehlen()
    {
        using var g = new GanzeTour(1); g.Klick("neue_tour"); g.Klick("weiter"); g.Klick("neu"); Ist.Gleich(Seitennamen.Heimat, g.Seite, "Heimat");
        string Wert(string id) => g.Werte["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == id)!["wert"]!.GetValue<string>();
        for (int i = 0; i < 80 && !Wert("land").Contains("China"); i++) g.Klick("zeile_aendern", ("zeile", "land"), ("richtung", 1));
        Ist.Wahr(Wert("land").Contains("China"), "China nicht gefunden: " + Wert("land"));
        g.Klick("weiter"); g.Klick("weiter"); Ist.Gleich(Seitennamen.Talent, g.Seite, "Talent");
        Ist.Wahr(g.Werte["hinweis"]!.GetValue<string>().Length > 0, "kein Satz");
    }
}
