using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Red5;

/// <summary>Die eigene Figur stirbt, neue Tour: erben die neuen Leute Nummern und damit Bekanntschaften der alten?</summary>
public static class Erbe
{
    public static void Lauf(int ab, int zahl)
    {
        var st = typeof(Koerperregeln).GetMethod("Stirbt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var art = st.GetParameters()[1].ParameterType;
        int proben = 0, seil = 0, bez = 0, tote = 0, rot = 0;
        for (int nr = ab; nr < ab + zahl; nr++)
        {
            using var t = new Zwilling(nr, false); bool gestorben = false; int wahlen = 0;
            try
            {
                string Z(string n) => t.Zustand[n]?.ToJsonString().Trim('"');
                t.Aufbau = () =>
                {
                    t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_07_matterhorn"), ("berg", ""));
                    for (int i = 0; i < 6 && Z("Stil") != "3"; i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                    t.Klick("weiter"); t.Klick("team_wuerfeln");
                };
                t.Nach = z =>
                {
                    if (gestorben || z.Kern.Bergtour is not { Fertig: false } bt || z.Seitenname != "berg" || !(z.Spur.LastOrDefault().Klick ?? "").StartsWith("berg/wahl") || ++wahlen < 4) return;
                    var ich = bt.Gruppen.SelectMany(g => g.Leute).FirstOrDefault(m => m.Spieler && m.Lebt); if (ich is null) return;
                    st.Invoke(null, new object[] { ich.Koerper, Enum.GetValues(art).GetValue(1), bt.Meldungen }); gestorben = true;
                };
                t.Spiele(); if (!gestorben) continue;
                t.Nach = null; t.Klick("weiter"); t.Klick("team_wuerfeln");
                var s = JsonNode.Parse(JsonSerializer.Serialize(t.Kern.Speicherstand()))["stand"];
                var neu = t.Zustand["Teams"][0]["Leute"].AsArray().Select(x => x.GetValue<int>()).ToHashSet();
                proben++;
                int a = s["seilpartner"]?.AsArray().Count(p => neu.Contains(p[0].GetValue<int>()) && neu.Contains(p[1].GetValue<int>())) ?? 0;
                int b = s["beziehungen"]?["liste"]?.AsArray().Count(p => neu.Contains(p[0].GetValue<int>()) && neu.Contains(p[1].GetValue<int>())) ?? 0;
                if (a > 0) seil++; if (b > 0) bez++; if (s["notfall"]?["tote"]?.AsArray().Any(x => neu.Contains(x["nr"].GetValue<int>())) == true) tote++;
                if (proben <= 2) Console.WriteLine($"Saat {nr}: neue Gruppe {string.Join(",", neu)}; seilpartner={s["seilpartner"]?.ToJsonString()?[..Math.Min(160, s["seilpartner"].ToJsonString().Length)]} beziehungen={s["beziehungen"]?.ToJsonString()?[..Math.Min(160, s["beziehungen"].ToJsonString().Length)]}");
            }
            catch (Exception e) { rot++; Console.WriteLine($"ROT {nr}: {e.GetType().Name} {(e.Message.Length > 200 ? e.Message[..200] : e.Message)}"); }
        }
        Console.WriteLine($"{proben} neue Gruppen nach eigenem Tod: {seil} mit geerbten Seilpartnern, {bez} mit geerbten Beziehungen, {tote} mit einer Nummer, die als Toter am Berg liegt, {rot} mit Fehler");
    }
}
