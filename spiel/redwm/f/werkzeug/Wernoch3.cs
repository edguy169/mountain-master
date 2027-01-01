using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Wernoch3(int saat, int jahre, int monate)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich; for (int i = 0; i < 4000 && k.Heute.Year < 1963 + jahre && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); } FragtSeiten.Fragt = true;
        var ruhm = Thema(k, "Ruhm");
        var wechsle = ruhm.GetType().GetMethods(F).First(m => m.Name == "Wechsle" && m.GetParameters().Length == 2);
        var geplant = k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant).OrderBy(f => f.Nr).ToList();
        var aufFahrt = geplant.SelectMany(f => f.Leute).Where(x => x != ich).Distinct().ToList();
        var rente = aufFahrt.Where((x, i) => i % 4 == 0).Take(25).Concat(k.Expeditionen.Vereine.Select(v => v.Organisator).Where(x => x != ich).Take(3)).Concat(k.Beziehungen.Freunde(ich).Take(3)).Distinct().Where(x => k.Bestand.Lebt(x)).ToList();
        var umzug = aufFahrt.Where((x, i) => i % 4 == 2).Take(25).Where(x => !rente.Contains(x) && k.Bestand.Lebt(x)).ToList();
        var absagen = geplant.Where((f, i) => i % 3 == 0).Take(15).ToList();
        Console.WriteLine($"info\tHeute {k.Heute:yyyy-MM-dd}, geplant {geplant.Count}, Rente {rente.Count}, Umzug {umzug.Count}, Absagen {absagen.Count}");
        foreach (var x in rente) k.Verteiler.Schritt(() => wechsle.Invoke(ruhm, new object[] { x, Karrierestand.Rente }));
        foreach (var x in umzug) { var neu = k.Bestand.Lebende.Select(p => p.Kletterer).First(p => p.Land != k.Bestand[x].Kletterer.Land && p.Heimat != k.Bestand[x].Kletterer.Heimat).Heimat; k.Verteiler.Schritt(() => k.Leute.ZiehtUm(x, neu)); }
        var abgesagt = new HashSet<int>();
        foreach (var f in absagen.Where(f => f.Stand == Fahrtstand.Geplant)) { k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Wetter)); abgesagt.Add(f.Nr); }
        var funde = new SortedDictionary<string, (int n, string bsp)>();
        void Fd(string was, string bsp) { funde[was] = funde.TryGetValue(was, out var v) ? (v.n + 1, v.bsp) : (1, bsp); }
        int runden = 0, ansehen = 0; int letzteFahrt = k.Fahrten.Alle.Max(f => f.Nr);
        var namen = rente.ToDictionary(x => x, x => k.Bestand[x].Kletterer.Name);
        void Pruefe(string wann)
        {
            runden++;
            var wegen = abgesagt.Concat(k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplatzt).Select(f => f.Nr)).ToHashSet();
            foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant))
            {
                ansehen++;
                foreach (var x in f.Leute.Where(x => x != ich && k.Ruhm.Stand(x) == Karrierestand.Rente)) Fd(f.Nr > letzteFahrt ? "neu geplante Fahrt mit Rentner" : "alte geplante Fahrt: Rentner steht noch drauf", $"{wann}: Fahrt {f.Nr} {f.Art} Person {x}{(f.Leiter == x ? " (Leiter)" : "")}");
            }
            foreach (var f in k.Fahrten.Alle.Where(f => wegen.Contains(f.Nr) && f.Stand != Fahrtstand.Geplatzt)) Fd("abgesagte Fahrt lebt wieder", $"{wann}: {f.Nr} {f.Stand}");
            foreach (var p in k.Bestand.Lebende)
            {
                foreach (var v in k.Planung.Jahresplan(p.Nummer)) if (v.FahrtNr > 0 && wegen.Contains(v.FahrtNr)) Fd("Jahresplan zeigt abgesagte Fahrt", $"{wann}: {p.Nummer} Fahrt {v.FahrtNr} {v.Art}");
                if (p.Nummer != ich && k.Ruhm.Stand(p.Nummer) == Karrierestand.Rente) foreach (var v in k.Planung.Jahresplan(p.Nummer).Where(v => v.Ab >= k.Heute).Take(1)) Fd("Rentner hat noch Vorhaben im Jahresplan", $"{wann}: {p.Nummer} {v.Art} {v.Ziel} {v.Ab:yyyy-MM-dd} Fahrt {v.FahrtNr}");
            }
            foreach (var q in k.Fragen.Offen) if (wegen.Contains((int)q.Zahl) && (q.Art.StartsWith("expeditionen/") || q.Art.StartsWith("geld/"))) Fd($"offene Frage zu abgesagter Fahrt: {q.Art}", $"{wann}: Fahrt {q.Zahl} {q.Text.Schluessel}");
            foreach (var v in k.Expeditionen.Vereine)
            {
                if (v.FahrtNr > 0 && wegen.Contains(v.FahrtNr)) Fd("Vereinsziel zeigt abgesagte Fahrt", $"{wann}: {v.Kennung} {v.FahrtNr}");
                if (v.Organisator != ich && k.Ruhm.Stand(v.Organisator) == Karrierestand.Rente && v.FahrtNr > 0 && !wegen.Contains(v.FahrtNr) && k.Fahrten.Finde(v.FahrtNr) is { Stand: Fahrtstand.Geplant }) Fd("Vereinsfahrt von einem Rentner geführt", $"{wann}: {v.Kennung} {v.Organisator}");
            }
            if (k.SpielerLebt)
            {
                foreach (var ziel in new[] { "OBJ_HIMALAYA_EVEREST", "OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES" })
                {
                    var von = k.Heute.AddDays(200);
                    foreach (var m in k.Planung.WerKaemeMit(ich, ziel, "", von, von.AddDays(20))) if (m.Ja && k.Ruhm.Stand(m.Wer) == Karrierestand.Rente) Fd("wer käme mit: Rentner sagt ja", $"{wann}: {m.Wer}");
                }
                foreach (var v in k.Planung.Vorschlaege(ich, 5)) foreach (var y in v.Mit.Where(y => k.Ruhm.Stand(y) == Karrierestand.Rente)) Fd("Tourvorschlag mit Rentner", $"{wann}: {y} {v.Ziel}");
                foreach (var f in k.Fahrten.Von(ich).Where(f => wegen.Contains(f.Nr))) foreach (var fr in k.Expeditionen.Fristen(f.Nr).Where(fr => !fr.Erledigt && fr.Bis >= k.Heute)) Fd("Fristen einer abgesagten Fahrt als offen angezeigt", $"{wann}: Fahrt {f.Nr} {fr.Art} {fr.Bis:yyyy-MM-dd}");
            }
        }
        Pruefe("gleich");
        for (int m = 1; m <= monate && k.SpielerLebt; m++)
        {
            var bis = k.Heute.AddDays(30);
            for (int i = 0; i < 40 && k.Heute < bis && k.SpielerLebt; i++)
            {
                foreach (var q in k.Fragen.Offen.ToArray()) k.Verteiler.Schritt(() => { if (k.Fragen.Offen.Any(x => x.Nr == q.Nr)) k.Fragen.Beantworte(q.Nr, q.Vorschlag); });
                if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter((bis.DayNumber - k.Heute.DayNumber) is var r && r > 0 ? r : 1);
            }
            Pruefe($"Monat {m}");
        }
        Console.WriteLine($"info\tHeute {k.Heute:yyyy-MM-dd}, Prüfrunden {runden}, geplante Fahrten angesehen {ansehen}");
        foreach (var (was, v) in funde) Console.WriteLine($"fund\t{was}\t{v.n}\t{v.bsp}");
    }
}
