using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;

namespace Red5F;

/// <summary>Alter Fund 61: Kommt eine sichtbare Verletzung bis in die Suche (Bergtour und Expedition)?</summary>
public static class Such
{
    private const BindingFlags I = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    private static object Lies(object o, string n) { var f = o.GetType().GetField(n, I); return f is not null ? f.GetValue(o) : o.GetType().GetProperty(n, I)!.GetValue(o); }
    public static void Lauf(int bis)
    {
        int tour = 0, tourOk = 0, exp = 0, expOk = 0;
        for (int nr = 0; nr < bis; nr++)
        {
            bool t1 = false, e1 = false; var r = new Zufall(nr + 1);
            void Halt(Spielkern k, string wo)
            {
                if (!t1 && k.Bergtour is { } t && k.Expedition is null)
                {
                    var g = t.Gruppen.FirstOrDefault(x => x.Lebende.Count() >= 2); var o = g?.Leute.FirstOrDefault(l => l.Lebt && !l.Spieler); if (o is null) return; t1 = true;
                    k.Koerperregeln.Verunglueckt(o.Koerper, new Unfall(Unfallursache.Sturz, Unfallfolge.Schwer, 100, false), r);
                    var m = t.GetType().GetMethod("Gesehen", I)!; m.Invoke(m.IsStatic ? null : t, new object[] { g }); tour++; if ((int)Lies(g, "GesehenVerletzt") > 0) tourOk++;
                }
                if (!e1 && k.Expedition is { } e)
                {
                    var da = ((System.Collections.IEnumerable)Lies(e, "Da")).Cast<object>().ToArray(); var x = da.FirstOrDefault(y => !((MountainMaster.Kern.Entscheiden.Mitglied)Lies(y, "M")).Spieler && ((MountainMaster.Kern.Entscheiden.Mitglied)Lies(y, "M")).Lebt); if (x is null || Lies(x, "Vermisst") is not null) return; e1 = true;
                    var mg = (MountainMaster.Kern.Entscheiden.Mitglied)Lies(x, "M"); k.Koerperregeln.Verunglueckt(mg.Koerper, new Unfall(Unfallursache.Sturz, Unfallfolge.Schwer, 100, false), r);
                    e.GetType().GetMethod("MerkeZustand", I)!.Invoke(e, null); var v = e.GetType().GetMethod("Fehlt", I, new[] { x.GetType(), typeof(int) })!.Invoke(e, new object[] { x, 0 }); exp++; if ((int)Lies(v, "Verletzt") > 0) expOk++;
                }
            }
            try { if (nr % 2 == 0) Laeufe.Knoepfe(nr, nr % 3, Halt); else Laeufe.Expedition(nr, Halt); } catch (Exception ex) { Console.WriteLine($"Spiel {nr}: {ex.GetType().Name} {ex.Message}"); }
        }
        Console.WriteLine($"Bergtour: {tourOk} von {tour} schwer Verletzten beim Sichten als verletzt gemerkt. Expedition: {expOk} von {exp} schwer Verletzten gehen als verletzt in die Suche.");
    }
}
