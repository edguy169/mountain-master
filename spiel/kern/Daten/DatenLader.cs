using System.Diagnostics;
using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Liest beim Start alle JSON aus daten/ und die ausgewählte Gegend aus massive/. Fehlende oder kaputte Dateien werden klar gemeldet (S0.4, P313, P324).</summary>
public static class DatenLader
{
    /// <summary>daten/ und, wenn eine ausgewählt ist, eine Gegend (Ordner in massive/). Ohne Auswahl wird keine geladen.</summary>
    public static (Datenbestand Daten, Massiv? Massiv, LadeBericht Bericht) LadeGegend(string wurzel, string? massivOrdner = null)
    {
        var uhr = Stopwatch.StartNew();
        var bericht = new LadeBericht();
        var daten = LadeDaten(wurzel, bericht);
        var massiv = massivOrdner is null ? null : LadeMassiv(wurzel, massivOrdner, bericht);
        uhr.Stop();
        bericht.Sekunden = uhr.Elapsed.TotalSeconds;
        return (daten, massiv, bericht);
    }

    /// <summary>Lädt die ausgewählte Gegend. Die Auswahl entscheidet, nicht die Reihenfolge in massive/index.json.</summary>
    public static Massiv? LadeMassiv(string wurzel, string massivOrdner, LadeBericht bericht) => Massiv.Lade(Karten.Pfad(wurzel, massivOrdner), bericht);

    /// <summary>Welche Gegenden es gibt (massive/index.json). Fehlt der Ordner einer Gegend auf diesem Rechner, ist sie nur nicht auswählbar.</summary>
    public static IReadOnlyList<Gegend> LadeGegenden(string wurzel, LadeBericht bericht)
    {
        const string anzeige = "massive/index.json";
        var liste = new List<Gegend>();
        if (!File.Exists(Path.Combine(wurzel, "massive", "index.json"))) { bericht.Fehler(anzeige, "laden.index_fehlt"); return liste; }
        LiesIndex(wurzel, Path.Combine(wurzel, "massive", "index.json"), anzeige, liste, bericht);
        // Was nur im Kartenprojekt liegt, kommt dazu
        foreach (string o in Karten.Ordner(wurzel).Skip(1)) if (File.Exists(Path.Combine(o, "index.json"))) { var mehr = new List<Gegend>(); LiesIndex(wurzel, Path.Combine(o, "index.json"), Path.GetFileName(o) + "/index.json", mehr, bericht); liste.AddRange(mehr.Where(g => liste.All(x => x.Ordner != g.Ordner))); }
        return liste;
    }

    private static void LiesIndex(string wurzel, string datei, string anzeige, List<Gegend> liste, LadeBericht bericht)
    {
        try
        {
            using var doc = JsonDocument.Parse(Dateizugriff.LiesAlles(datei));
            bericht.DateienGelesen++;
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0) { bericht.Fehler(anzeige, "laden.index_leer"); return; }
            foreach (var e in doc.RootElement.EnumerateArray())
            {
                string T(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
                int Z(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int i) ? i : 0;
                if (e.ValueKind != JsonValueKind.Object || T("ordner").Length == 0) { bericht.Fehler(anzeige, "laden.index_ohne_ordner"); continue; }
                if (T("art") == "Abenteuer") continue;      // eigene Kartenart (FORMAT.md, Abenteuer), sie lädt Abenteuer/Abenteuerkarte.cs
                liste.Add(new Gegend(Z("nr"), T("ordner"), T("name"), T("art"), Z("felder"), Z("routen"), Z("version"), Directory.Exists(Karten.Pfad(wurzel, T("ordner")))));
            }
        }
        catch (JsonException e) { Kaputt(bericht, anzeige, e); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { bericht.Fehler(anzeige, "laden.nicht_lesbar", ("grund", e.Message)); }
    }

    public static Datenbestand LadeDaten(string wurzel, LadeBericht bericht)
    {
        var bestand = new Datenbestand();
        string ordner = Path.Combine(wurzel, "daten");
        if (!Directory.Exists(ordner))
        {
            bericht.Fehler("daten", "laden.ordner_fehlt", ("ordner", ordner));
            return bestand;
        }
        var pflicht = Datenbestand.Pflicht();
        foreach (var (name, istListe) in pflicht)
            LadeEine(bestand, bericht, ordner, name, istListe);
        var bekannt = pflicht.Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        foreach (string f in Directory.EnumerateFiles(ordner, "*.json").OrderBy(x => x, StringComparer.Ordinal))
        {
            string name = Path.GetFileNameWithoutExtension(f);
            if (bekannt.Contains(name)) continue;
            bericht.Hinweis($"daten/{name}.json", "laden.nicht_in_pflichtliste");
            LadeEine(bestand, bericht, ordner, name, null);
        }
        return bestand;
    }

    private static void LadeEine(Datenbestand bestand, LadeBericht bericht, string ordner, string name, bool? istListe)
    {
        string anzeige = $"daten/{name}.json";
        string pfad = Path.Combine(ordner, name + ".json");
        if (!File.Exists(pfad)) { bericht.Fehler(anzeige, "laden.fehlt"); return; }
        byte[] roh;
        try { roh = Dateizugriff.LiesAlles(pfad); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { bericht.Fehler(anzeige, "laden.nicht_lesbar", ("grund", e.Message)); return; }
        bericht.BytesGelesen += roh.Length;
        if (roh.Length == 0) { bericht.Fehler(anzeige, "laden.leer"); return; }
        JsonDocument doc;
        try { doc = JsonDocument.Parse(roh); }
        catch (JsonException e) { Kaputt(bericht, anzeige, e); return; }
        var art = doc.RootElement.ValueKind;
        if (istListe is bool soll && ((soll && art != JsonValueKind.Array) || (!soll && art != JsonValueKind.Object)))
        {
            bericht.Fehler(anzeige, soll ? "laden.falsche_form_liste" : "laden.falsche_form_objekt");
            doc.Dispose();
            return;
        }
        bericht.DateienGelesen++; Datenform.Pruefe(name, roh, doc.RootElement, bericht);
        bestand.Fuege(name, doc);
    }

    /// <summary>Meldet eine kaputte JSON-Datei, mit Zeile und Stelle, wenn sie bekannt sind.</summary>
    internal static void Kaputt(LadeBericht bericht, string datei, JsonException e)
    {
        var (schluessel, werte) = Texte.KaputtArt("laden.kaputt", "laden.kaputt_stelle", e);
        bericht.Fehler(datei, schluessel, werte);
    }
}
