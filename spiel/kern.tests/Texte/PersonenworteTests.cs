using System.Text.Json;
using MountainMaster.Kern;
using System.Text.RegularExpressions;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Tests.Lesezeug;

/// <summary>Wörter, die für Frauen und Männer verschieden sind, und die Ablage der Namen am Berg (TEXTE 3).</summary>
public static class PersonenworteTests
{
    [Pruefung]
    public static void Berufe_und_Rollen_passen_zur_Person()
    {
        var t = Texte.Lade(Path.Combine(Ort.Wurzel(), "spiel", "texte"), new LadeBericht()); bool ich = false, leiter = false; t.WaehleSprache("de");
        t.IstFrau = (was, name) => name ? was == "Anna Berger" : was == "leiter" ? leiter : ich;
        Ist.Gleich("Lehrerin", t.Hole(Geldtexte.Beruf("TEACHER", true)), "eine Frau"); Ist.Gleich("Lehrer", t.Hole(Geldtexte.Beruf("TEACHER", false)), "ein Mann"); Ist.Gleich("Lehrer", t.Hole(Geldtexte.Beruf("TEACHER")), "der Spieler");
        ich = true; Ist.Gleich("Lehrerin", t.Hole(Geldtexte.Beruf("TEACHER")), "die Spielerin"); Ist.Gleich("Lehrer", t.Hole(Geldtexte.Beruf("TEACHER", false)), "ein anderer bleibt ein Mann");
        Ist.Gleich("Du könntest die Arbeit wechseln (Ärztin) und würdest 900 M im Monat verdienen.", t.Hole("karriere_geld.stelle_lohn", ("job", "@karriere_geld.beruf_doctor"), ("lohn", 900)), "auch in einem anderen Satz");
        Ist.Gleich("Als Erste auf einem Achttausender", t.Hole(Planungstexte.Ziel(24)), "das eigene Ziel"); Ist.Gleich("Als Erster auf einem Achttausender", t.Hole(Planungstexte.Ziel(24, false)), "das Ziel eines anderen");
        Ist.Gleich("Anna Berger ist schon deine Mentorin.", t.Hole("karriere_beziehungen.geht_nicht_ist_mentor", ("wer", "Anna Berger")), "nach dem Namen"); Ist.Gleich("Karl Huber ist schon dein Mentor.", t.Hole("karriere_beziehungen.geht_nicht_ist_mentor", ("wer", "Karl Huber")), "nach dem Namen");
        Ist.Gleich("Dem Leiter sagen", t.Hole("seite.krank_sagen"), "der Leiter"); leiter = true; Ist.Gleich("Der Leiterin sagen", t.Hole("seite.krank_sagen"), "die Leiterin");
        t.WaehleSprache("en"); Ist.Gleich("Teacher", t.Hole(Geldtexte.Beruf("TEACHER", true)), "Englisch bleibt gleich");
    }

    [Pruefung]
    public static void Woerter_fuer_Personen_haben_immer_jemanden_dazu()
    {
        var falsch = new List<string>();
        foreach (string f in Directory.GetFiles(Path.Combine(Ort.Wurzel(), "spiel", "texte"), "*.json"))
        {
            using var d = JsonDocument.Parse(File.ReadAllText(f)); if (d.RootElement.ValueKind != JsonValueKind.Object) continue;
            foreach (var p in d.RootElement.EnumerateObject()) if (p.Value.ValueKind == JsonValueKind.String)
                foreach (Match m in Regex.Matches(p.Value.GetString()!, @"\{([a-z_]+):([^{}]*)\}"))
                    if (m.Groups[2].Value.Split('|').Length != 2 || m.Groups[1].Value is not ("ich" or "frau" or "leiter") && !p.Value.GetString()!.Contains("{" + m.Groups[1].Value + "}")) falsch.Add(p.Name);
        }
        Ist.Wahr(falsch.Count == 0, string.Join(", ", falsch));
    }

    [Pruefung]
    public static void Bei_den_Namen_am_Berg_steht_kein_echter_daneben()
    {
        using var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(Ort.Wurzel(), "daten", "namen_am_berg.json"))); var m = d.RootElement.GetProperty("menschen");
        Ist.Wahr(m.EnumerateObject().Select(x => x.Name).All(x => x is "_" or "namen" or "stellen"), "nur die Liste mit Kennzeichen"); var n = m.GetProperty("namen").EnumerateObject().ToArray();
        Ist.Wahr(n.Length >= 1374, "alle Namen sind da"); Ist.Wahr(n.All(x => Regex.IsMatch(x.Name, "^[0-9a-f]{12}$")), "jeder Schlüssel ist ein Kennzeichen");
    }
}
