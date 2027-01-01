using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Nachstellen: welchen Grund nennt ein Gesunder, der nicht klettern darf (Rente, Babypause)
    public static void Grenze26b(int saat)
    {
        var p = new Pr(saat, 500, 700); var k = p.K; var bez = p.T("Beziehungen"); var ruhm = p.T("Ruhm");
        var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First(); var von = new DateOnly(k.Heute.Year + 3, 7, 1);
        var frauen = p.Alle.Where(w => k.Leute.KannKlettern(w) && (bool)Pr.E(Pr.M(bez, "Wer", w)!, "Frau")! && k.Bestand.Alter(w) is > 22 and < 38).ToList();
        int fragt = p.Alle.First(w => k.Leute.KannKlettern(w));
        string Sagt(int w) => k.Planung.WasSagtEr(w, fragt, ziel, "", von, von.AddDays(4)).Nein.ToString();
        var namen = Pr.E(ruhm, "_name")!; object Name(int w) => namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { w })!;
        var leben = Pr.E(bez, "_leben")!;
        p.Versuch("Rente und Babypause", () =>
        {
            foreach (var w in frauen.Where(x => x != fragt).Take(3))
            {
                var name = Pr.M(namen, "Finde", w); var l = Pr.M(leben, "Finde", w); p.Info($"Person {w} {k.Bestand[w].Name}: vorher {Sagt(w)}, krank bis {k.Leute.KrankBis(w)?.ToString() ?? "nicht"}");
                if (name is not null) { var st = Pr.E(name, "Stand")!; Pr.S(name, "Stand", Enum.ToObject(st.GetType(), (int)Karrierestand.Rente)); p.Info($"  in Rente: kann klettern {k.Leute.KannKlettern(w)}, krank bis {k.Leute.KrankBis(w)?.ToString() ?? "nicht"}, Antwort {Sagt(w)}"); Pr.S(name, "Stand", st); }
                if (l is not null) { Pr.S(l, "Pause", k.Heute.DayNumber + 200); p.Info($"  Babypause bis {k.Beziehungen.Babypause(w)}: krank bis {k.Leute.KrankBis(w)?.ToString() ?? "nicht"}, Antwort {Sagt(w)}"); Pr.S(l, "Pause", 0); }
            }
        });
        p.Ende();
    }
}
