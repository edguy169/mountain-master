using System.Collections;
using System.Linq;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace Redwm;
public static partial class Befehle
{
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static object FernEintrag(Karrierewelt k, int nr)
    {
        var thema = typeof(Karrierewelt).GetProperty("Fern", Alles).GetValue(k);
        var d = (IDictionary)thema.GetType().GetField("_fahrten", Alles).GetValue(thema);
        return d.Contains(nr) ? d[nr] : null;
    }

    private static string Zeige(object x)
    {
        if (x is null) return "kein Eintrag";
        var t = x.GetType(); var aus = t.GetField("Aus").GetValue(x);
        return $"Stil {t.GetProperty("Stil").GetValue(x)}, schon gerechnet {(aus is not null || t.GetProperty("Rechnet").GetValue(x) is not null)}";
    }

    private static string Ausgang(object x)
    {
        var aus = x?.GetType().GetField("Aus").GetValue(x);
        if (aus is null) return "noch offen";
        var t = aus.GetType();
        return string.Join(", ", t.GetProperties().Where(p => p.PropertyType.IsValueType || p.PropertyType == typeof(string)).Select(p => p.Name + " " + p.GetValue(aus)))
             + " " + string.Join(", ", t.GetFields().Where(p => p.FieldType.IsValueType || p.FieldType == typeof(string)).Select(p => p.Name + " " + p.GetValue(aus)));
    }

    /// <summary>Echter Weg: Spieler am Berg, ein zweites Team reist auf dieselbe Karte, der Spieler kehrt um, bevor sie losgehen. Dann speichern und laden.</summary>
    public static void Stilfund(int ab, int wieviele)
    {
        int gefunden = 0;
        for (int s = ab; gefunden < wieviele && s < ab + 200; s++)
        {
            var w = Welt.Neu(s, 300); FragtSeiten.AmBerg = true;
            var regal = typeof(Karrierewelt).GetProperty("Fern", Alles).GetValue(w.K);
            var rg = regal.GetType().GetField("_regal", Alles).GetValue(regal);
            var karteVon = (IDictionary)rg.GetType().GetField("_karteVon", Alles).GetValue(rg);
            var moegliche = karteVon.Keys.Cast<string>().Where(z => z.StartsWith("OBJ_ALP", StringComparison.Ordinal) && w.Kern.GetType() != null).OrderBy(z => z, StringComparer.Ordinal).ToArray();
            if (moegliche.Length == 0) moegliche = karteVon.Keys.Cast<string>().OrderBy(z => z, StringComparer.Ordinal).ToArray();
            if (moegliche.Length == 0) { Console.WriteLine("keine Ziele mit Karte"); return; }
            if (s == ab) Console.WriteLine("Beispielziele: " + string.Join(", ", karteVon.Keys.Cast<string>().OrderBy(z => z, StringComparer.Ordinal).Take(12)));
            string ziel = moegliche[s % moegliche.Length];
            var ich = w.Ich;
            var andere = w.K.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich && w.K.Leute.KannKlettern(n) && w.K.Fahrten.Laufende(n) is null).Take(40).ToArray();
            var start = w.K.Heute.AddDays(1);
            var meine = w.K.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ich, new[] { ich }, start, 60));
            if (meine.Fahrt is null) { Console.WriteLine($"Saat {s}: eigene Fahrt abgelehnt"); continue; }
            Console.WriteLine($"Saat {s}: Ziel {ziel} ({moegliche.Length} Ziele mit Karte), eigene Fahrt geplant"); Console.Out.Flush();
            Fahrt deren = null;
            foreach (var a in andere)
            {
                deren = w.K.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", a, new[] { a }, start.AddDays(10), 30) { Stil = Environment.GetEnvironmentVariable("STIL") == "ueblich" ? Kletterstil.Ueblich : Kletterstil.OhneSeil }).Fahrt;
                if (deren is not null) break;
            }
            if (deren is null) { Console.WriteLine("   zweite Fahrt abgelehnt"); continue; }
            for (int i = 0; i < 60 && w.K.SpielerAmBerg is null && w.K.SpielerLebt && meine.Fahrt.Stand != Fahrtstand.Geplatzt; i++) w.K.Weiter(1);
            if (w.K.SpielerAmBerg is null) { Console.WriteLine($"   nie am Berg angekommen, {w.K.Heute:yyyy-MM-dd}, Fahrt {meine.Fahrt.Stand}"); continue; }
            if (!w.Kern.KarriereBetrittBerg()) { Console.WriteLine("   Karte nicht betreten"); continue; }
            Console.WriteLine($"   Karte betreten {w.K.Heute:yyyy-MM-dd}, anderes Team {deren.Stand} ab {deren.BergAb}"); Console.Out.Flush();
            for (int i = 0; i < 40 && deren.Stand is Fahrtstand.Geplant or Fahrtstand.Hinreise && w.K.SpielerAmBerg is not null; i++) w.K.FolgeDemBerg(w.K.Heute.AddDays(1));
            if (deren.Stand != Fahrtstand.AmBerg || w.K.SpielerAmBerg is null || FernEintrag(w.K, deren.Nr) is not null) { Console.WriteLine($"   passt nicht: {deren.Stand}, Spieler am Berg {w.K.SpielerAmBerg is not null}, fern {FernEintrag(w.K, deren.Nr) is not null}"); continue; }
            w.Kern.KarriereVomBerg(Bergergebnis.Umgekehrt);
            if (deren.Stand != Fahrtstand.AmBerg || FernEintrag(w.K, deren.Nr) is null) continue;
            gefunden++;
            var geladen = Welt.Geladen(w.Kern, s);
            var g = geladen.Karrierewelt;
            Console.WriteLine($"Saat {s} Ziel {ziel} Tag {w.K.Heute:yyyy-MM-dd} Fahrt {deren.Nr} (geplant mit Stil {deren.Stil})");
            Console.WriteLine($"   vor dem Speichern: {Zeige(FernEintrag(w.K, deren.Nr))}");
            Console.WriteLine($"   nach dem Laden:    {Zeige(FernEintrag(g, deren.Nr))}, an der Fahrt steht {g.Fahrten.Finde(deren.Nr)?.Stil}");
            var x1 = FernEintrag(w.K, deren.Nr); var x2 = FernEintrag(g, deren.Nr);
            for (int i = 0; i < 8; i++) { w.K.Weiter(1); g.Weiter(1); if (x1.GetType().GetField("Aus").GetValue(x1) is not null && x2.GetType().GetField("Aus").GetValue(x2) is not null) break; }
            Console.WriteLine($"   Stand danach {w.K.Heute:yyyy-MM-dd} / {g.Heute:yyyy-MM-dd}");
            foreach (var x in new[] { x1, x2 })
            {
                var t = x.GetType(); var rechnet = t.GetProperty("Rechnet").GetValue(x) as System.Threading.Tasks.Task; rechnet?.Wait();
            }
            Console.WriteLine($"   ohne Laden gerechnet: {Ausgang(x1)}");
            Console.WriteLine($"   nach Laden gerechnet: {Ausgang(x2)}");
        }
        Console.WriteLine($"Fälle gezeigt: {gefunden}");
    }
}
