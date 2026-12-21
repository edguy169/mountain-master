using System.Diagnostics;
using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Liest beim Start alle JSON aus daten/ und ein Massiv aus massive/. Fehlende oder kaputte Dateien werden klar gemeldet (S0.4, P313, P324).</summary>
public static class DatenLader
{
    /// <summary>Alles, was der Start braucht: daten/ und ein Massiv (Nummer in massive/index.json, null heißt das erste der Liste).</summary>
    public static (Datenbestand Daten, Massiv? Massiv, LadeBericht Bericht) LadeGegend(string wurzel, string? massivOrdner = null)
    {
        var uhr = Stopwatch.StartNew();
        var bericht = new LadeBericht();
        var daten = LadeDaten(wurzel, bericht);
        Massiv? massiv = null;
        string? ordner = massivOrdner ?? ErstesMassiv(wurzel, bericht);
        if (ordner is not null) massiv = Massiv.Lade(Path.Combine(wurzel, "massive", ordner), bericht);
        uhr.Stop();
        bericht.Sekunden = uhr.Elapsed.TotalSeconds;
        return (daten, massiv, bericht);
    }

    private static string? ErstesMassiv(string wurzel, LadeBericht bericht)
    {
        string datei = Path.Combine(wurzel, "massive", "index.json");
        if (!File.Exists(datei)) { bericht.Fehler("massive/index.json", "laden.index_fehlt"); return null; }
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(datei));
            bericht.DateienGelesen++;
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            { bericht.Fehler("massive/index.json", "laden.index_leer"); return null; }
            var erstes = doc.RootElement[0];
            if (!erstes.TryGetProperty("ordner", out var o) || o.ValueKind != JsonValueKind.String)
            { bericht.Fehler("massive/index.json", "laden.index_ohne_ordner"); return null; }
            return o.GetString();
        }
        catch (JsonException e)
        {
            Kaputt(bericht, "massive/index.json", e);
            return null;
        }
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
        try { roh = File.ReadAllBytes(pfad); }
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
        bericht.DateienGelesen++;
        bestand.Fuege(name, doc);
    }

    /// <summary>Meldet eine kaputte JSON-Datei, mit Zeile und Stelle, wenn sie bekannt sind.</summary>
    internal static void Kaputt(LadeBericht bericht, string datei, JsonException e)
    {
        var (schluessel, werte) = Texte.KaputtArt("laden.kaputt", "laden.kaputt_stelle", e);
        bericht.Fehler(datei, schluessel, werte);
    }
}
