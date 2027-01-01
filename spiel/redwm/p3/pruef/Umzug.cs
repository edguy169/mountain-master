using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Nach dem Umzug: rechnet eine geplante Fahrt noch mit dem Weg vom alten Wohnort?
public static class Umzug
{
    public static void Lauf()
    {
        int faelle = 0, alt = 0, verschieden = 0;
        for (long saat = 1; saat <= Start.Zahl("--zahl", 10); saat++)
        {
            var k = Bau.Neu(saat, 100, "profi"); int ich = k.Spieler;
            foreach (var x in k.Fahrten.Von(ich).ToArray()) if (x.Stand == Fahrtstand.Geplant) k.Fahrten.Heraus(x, ich, Ausfallgrund.Abgesagt);
            var ziel = k.Regeln.Berge.Alle.First(b => b.Name.Contains("Half Dome")).Id;
            var pl = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ich, new[] { ich }, k.Heute.AddDays(400), 10));
            if (pl.Fahrt is null) continue; var f = pl.Fahrt; k.Weiter(1);
            string von = k.Bestand[ich].Kletterer.Heimat; int hin0 = f.BergAb.DayNumber - f.Abreise.DayNumber;
            var ziele = k.Leute.Wohnorte.Where(o => o != von).OrderBy(o => o.Contains("Francisco") ? 0 : 1).ToArray();
            if (ziele.Length == 0 || !k.Leute.PlaneUmzug(ich, ziele[0])) continue;
            for (int t = 0; t < 300 && k.Bestand[ich].Kletterer.Heimat == von; t++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Vorschlag); k.Weiter(1); }
            if (k.Bestand[ich].Kletterer.Heimat == von || k.Fahrten.Finde(f.Nr) is not { Stand: Fahrtstand.Geplant } || f.Leiter != ich) continue;
            var neu = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ich, new[] { ich }, f.Abreise.AddDays(100), 10));
            if (neu.Fahrt is null) continue; faelle++; int hin1 = neu.Fahrt.BergAb.DayNumber - neu.Fahrt.Abreise.DayNumber; int jetzt = f.BergAb.DayNumber - f.Abreise.DayNumber;
            if (hin1 != hin0) verschieden++; if (hin1 != jetzt) alt++;
            if (saat <= 4) Console.WriteLine($"  saat {saat} {von} -> {k.Bestand[ich].Kletterer.Heimat}: Anreise vorher {hin0} Tage, geplante Fahrt jetzt {jetzt}, neu geplant {hin1}");
        }
        Console.WriteLine($"faelle {faelle} neuer Weg anders {verschieden} alte Fahrt rechnet noch falsch {alt}");
    }
}
