using System.Collections;
using System.Linq;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace Redwm;
public static partial class Befehle
{
    /// <summary>Ein Team ist am Berg fertig (Anlässe werden gemeldet), kommt aber erst Tage später heim. Dazwischen speichern und laden.</summary>
    public static void Rettfund(int ab, int wieviele)
    {
        int gezeigt = 0;
        for (int s = ab; s < ab + 60 && gezeigt < wieviele; s++)
        {
            var w = Welt.Neu(s, 300); var k = w.K;
            var regal = Feld(Thema(k, "Fern"), "_regal"); var ziele = ((IDictionary)Feld(regal, "_karteVon")).Keys.Cast<string>().Where(z => z.StartsWith("OBJ_ALPS", StringComparison.Ordinal)).OrderBy(z => z, StringComparer.Ordinal).ToArray();
            var ziel = ziele[(s * 7) % ziele.Length];
            var andere = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != w.Ich && k.Leute.KannKlettern(n) && k.Fahrten.Laufende(n) is null && k.Bestand.Alter(n) is > 20 and < 45).ToArray();
            Fahrt f = null;
            for (int i = 0; i + 2 < andere.Length && f is null; i += 3) f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", andere[i], new[] { andere[i], andere[i + 1], andere[i + 2] }, k.Heute.AddDays(1), 14)).Fahrt;
            if (f is null || f.Leute.Count < 3) continue;
            for (int i = 0; i < 20 && f.Stand is Fahrtstand.Geplant or Fahrtstand.Hinreise; i++) k.Weiter(1);
            if (f.Stand != Fahrtstand.AmBerg) continue;
            var l = f.Leute.ToArray();
            var anlaesse = new[] { new MountainMaster.Kern.Notfall.Berganlass(l[1], l[0], MountainMaster.Kern.Notfall.Berganlassart.Gerettet), new MountainMaster.Kern.Notfall.Berganlass(l[2], l[1], MountainMaster.Kern.Notfall.Berganlassart.Zurueckgelassen) };
            var zeit = Thema(k, "Zeit");
            k.Verteiler.Schritt(() => Ruf(zeit, "Anlaesse", f, anlaesse));
            k.Verteiler.Schritt(() => k.Verteiler.Melde(new FerneTourVorbei(f, 3000, 0, 1, true, 2)));
            var geladen = Welt.Geladen(w.Kern, s); var g = geladen.Karrierewelt;
            var f2 = g.Fahrten.Finde(f.Nr);
            string Merk(Karrierewelt x) => $"gemerkter Ausgang der Expedition {((IDictionary)Feld(Thema(x, "Ruhm"), "_fern")).Count}, gemerkte Rettung {((IDictionary)Feld(Thema(x, "Ruhm"), "_rettung")).Count}, gemerkt 'zurückgelassen' {Wert(Feld(Thema(x, "Beziehungen"), "_liessZurueck"))}";
            var vor = (Merk(k), Merk(g));
            for (int i = 0; i < 60 && f.Stand != Fahrtstand.Vorbei && f.Stand != Fahrtstand.Geplatzt; i++) k.Weiter(1);
            for (int i = 0; i < 60 && f2.Stand != Fahrtstand.Vorbei && f2.Stand != Fahrtstand.Geplatzt; i++) g.Weiter(1);
            string Ende(Karrierewelt x, Fahrt y)
            {
                var touren = ((IEnumerable)Feld(Thema(x, "Ruhm"), "_touren")).Cast<object>().Where(t => (string)Feld(t, "Ziel") == ziel).ToArray();
                string t = touren.Length == 0 ? "kein Tageseintrag" : $"Chronik: Gerettet {Wert(Feld(touren[^1], "Gerettet"))} Retter {Wert(Feld(touren[^1], "Retter"))}";
                var ruf = Ruf(Thema(x, "Beziehungen"), "RufVon", l[1]);
                return $"{y.Stand} {x.Heute:yyyy-MM-dd}, {t}, Ruf von {l[1]} 'zurückgelassen' {Wert(Feld(ruf, "Zurueckgelassen"))}";
            }
            gezeigt++;
            Console.WriteLine($"Saat {s} {ziel} Fahrt {f.Nr}, Leute {string.Join(",", l)}: {l[0]} rettet {l[1]}, {l[1]} lässt {l[2]} zurück");
            Console.WriteLine($"   vor dem Speichern:  {vor.Item1}\n   nach dem Laden:     {vor.Item2}");
            Console.WriteLine($"   ohne Laden am Ende: {Ende(k, f)}\n   nach Laden am Ende: {Ende(g, f2)}");
        }
        Console.WriteLine($"Fälle gezeigt: {gezeigt}");
    }
}
