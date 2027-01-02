using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Zeit;
namespace Pruef;

public static class Reisep
{
    public static void Lauf()
    {
        var k = Bau.Neu(1, 0, "jung"); var r = k.Regeln; var reisen = new Reiseregeln(r.Daten);
        var orte = r.Daten["orte"].GetProperty("wohnorte").EnumerateArray().Select(o => o.GetProperty("name").GetString()!).ToList();
        var ziele = Start.Opt("--ziele", "Matterhorn,Everest,Denali,El Capitan,Aconcagua,Kilimandscharo,Mount Vinson,Fitz Roy").Split(',');
        if (Start.Opt("--alle") != null)
        {
            int n = 0; var z1 = new Dictionary<string, (int N, string Bsp)>(); void Z(string art, string bsp) { z1.TryGetValue(art, out var x); z1[art] = (x.N + 1, x.Bsp ?? bsp); }
            foreach (var o in orte) foreach (var b in r.Berge.Alle.Where(b => b.Routen > 0))
            {
                var h = reisen.Heimat(o); var ziel = new Reisepunkt(b.Name, b.Laender[0], b.Breite, b.Laenge); double km = Reiseregeln.Luftlinie(h, ziel); n++;
                var a = reisen.Angebote(h, ziel, new DateOnly(1963, 3, 1), Fahrzeug.KleinesAuto);
                if (a.Count == 0) Z("keine Verbindung", $"{o} -> {b.Name}");
                foreach (var x in a)
                {
                    string bsp = $"{o} -> {b.Name} ({km:0} km) {x.Art} {x.Preis} M {x.Tage} T {x.Hafen} {x.Zielhafen}";
                    if (x.Art == Reiseart.Schiff && km < 800) Z("Schiff unter 800 km", bsp);
                    if (x.Art == Reiseart.Bahn && reisen.Landmasse(h) != reisen.Landmasse(ziel) && (reisen.Landmasse(h) + reisen.Landmasse(ziel)).Contains("Südamerika")) Z("Bahn zwischen Nord- und Südamerika", bsp);
                    if (x.Art == Reiseart.Bahn && km > 3000 && b.Breite > 58 && b.Laenge < -130) Z("Bahn nach Alaska", bsp);
                    if (x.Art == Reiseart.Schiff && x.Tage > 60) Z("Schiff über 60 Tage", bsp);
                    if (x.Preis < 0 || x.Tage < 0 || x.Art != Reiseart.Trampen && x.Preis == 0) Z("Preis 0 oder negativ " + x.Art, bsp);
                    if (x.Art == Reiseart.Flugzeug && x.Tage == 0) Z("Flug 0 Tage", bsp);
                }
            }
            Console.WriteLine($"{orte.Count} Wohnorte, {n} Paare"); foreach (var e in z1) Console.WriteLine($"{e.Key}: {e.Value.N}  z.B. {e.Value.Bsp}"); return;
        }
        var von = Start.Opt("--von", "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (von.Length == 0) { Console.WriteLine(string.Join(" | ", orte)); return; }
        foreach (var o in von) foreach (var z in ziele)
        {
            var b = r.Berge.Alle.FirstOrDefault(x => x.Name.StartsWith(z, StringComparison.Ordinal)); var h = reisen.Heimat(o);
            if (b is null || h is null) { Console.WriteLine($"fehlt: {o} / {z}"); continue; }
            foreach (int jahr in new[] { 1963, 1969, 1976, 1995 })
            {
                var a = reisen.Angebote(h, new Reisepunkt(b.Name, b.Laender[0], b.Breite, b.Laenge), new DateOnly(jahr, 3, 1), Fahrzeug.KleinesAuto);
                Console.WriteLine($"{o} -> {b.Name} {jahr} ({Reiseregeln.Luftlinie(h.Breite, h.Laenge, b.Breite, b.Laenge):0} km): " + string.Join("; ", a.Select(x => $"{x.Art} {x.Preis} M {x.Tage} T")));
            }
        }
    }
}
