using MountainMaster.Kern.Seiten;

namespace Red5;

/// <summary>Einzeltour: am Ausgangspunkt auf eine andere Route und zurück (geklickt). Was wandert mit?</summary>
public static class Einzel
{
    private sealed class Fertig : Exception { }
    public static void Lauf(int ab, int zahl)
    {
        int proben = 0, uhrZurueck = 0, anderes = 0; string b = null; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int saat = ab; saat < ab + zahl && uhr.Elapsed.TotalSeconds < 450; saat++)
        {
            using var t = new Zwilling(saat, false); bool drin = false; int warten = new Random(saat).Next(1, 6), n = 0;
            t.Nach = z =>
            {
                var k = z.Kern; if (drin || z.Seite != Seitennamen.Expedition || k.Expedition is not null || !k.Werte.KannWechseln || ++n < warten) return; drin = true;
                (DateTime Uhr, string Leute, string Essen, string Vorher) Stand() { var g = k.Bergtour!.Gruppen[0]; return (g.Jetzt, string.Join("/", k.Bergtour.Gruppen.SelectMany(q => q.Leute).Select(m => m.Nummer).Order()), string.Join("/", k.Bergtour.Gruppen.SelectMany(q => q.Leute).OrderBy(m => m.Nummer).Select(m => m.Rationen.ToString("0.0"))), k.Bergtour.Verlauf.Unten(DateOnly.FromDateTime(g.Jetzt)).ToString()); }
                bool Geh(string id)
                {
                    z.Klick("seite", ("id", Seitennamen.Planung)); z.Klick("aendern", ("id", "route"));
                    if (z.Seite != Seitennamen.Route || !z.Werte["routen"]!.AsArray().Any(r => r!["id"]!.GetValue<string>() == id)) return false;
                    z.Klick("waehlen", ("id", id)); z.Klick("planen"); if (z.Seite == Seitennamen.Packliste) z.Klick("los"); return k.Werte.GeplanteRoute == id;
                }
                var vor = Stand(); string alt = k.Werte.GeplanteRoute;
                z.Klick("seite", ("id", Seitennamen.Planung)); z.Klick("aendern", ("id", "route"));
                var neu = z.Seite == Seitennamen.Route ? z.Werte["routen"]!.AsArray().Select(r => r!["id"]!.GetValue<string>()).FirstOrDefault(i => i != alt) : null; z.Klick("zurueck");
                if (neu is null || alt.Length == 0 || !Geh(neu)) throw new Fertig(); var mitte = Stand(); if (!Geh(alt)) throw new Fertig();
                var nach = Stand(); proben++;
                if (nach.Uhr < vor.Uhr) { uhrZurueck++; string s1 = $"Saat {saat} {alt} -> {neu} -> zurück: Uhr {vor.Uhr:dd.MM. HH:mm} -> {mitte.Uhr:dd.MM. HH:mm} -> {nach.Uhr:dd.MM. HH:mm}, gewartet/erkundet {vor.Vorher} -> {nach.Vorher}"; Console.WriteLine(s1); }
                if (vor.Leute != nach.Leute || vor.Vorher != nach.Vorher || vor.Essen != nach.Essen) { anderes++; b ??= $"Saat {saat} {alt} -> {neu} -> zurück: Uhr {vor.Uhr:dd.MM. HH:mm} -> {nach.Uhr:dd.MM. HH:mm}, Leute {vor.Leute} -> {nach.Leute}, gewartet/erkundet {vor.Vorher} -> {nach.Vorher}, Essen {vor.Essen} -> {nach.Essen}"; }
                throw new Fertig();
            };
            try { t.Spiele(); } catch (Fertig) { } catch (Exception ex) { Console.WriteLine($"Saat {saat}: {ex.GetType().Name} {ex.Message.Split('\n')[0]}"); }
        }
        Console.WriteLine($"{proben} Einzeltouren hin und zurück gewechselt: Uhr zurück {uhrZurueck}, Leute/Wartetage/Essen anders {anderes}, {uhr.Elapsed.TotalSeconds:0} s"); Console.WriteLine(b);
    }
}
