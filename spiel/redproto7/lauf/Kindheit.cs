using MountainMaster.Kern;
using MountainMaster.Tests;

namespace Red5F;

/// <summary>Ganze Kindheit über die Brücke, mit Haltepunkt nach jeder gezeigten Szene und jedem Bild am Berg.</summary>
public static class Kindheit
{
    private sealed class Horcher(Action jetzt) : TextWriter
    {
        public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;
        public override void WriteLine(string value) => jetzt();
        public override void WriteLine() { }
    }
    private static readonly string[] Regionen = { "Bayern", "Österreich", "Schweiz", "Norditalien", "Französische Alpen", "Rockies", "Kalifornien" };

    public static void Lauf(int nr, Action<Spielkern, string> halt)
    {
        GanzeKindheit g = null; bool halten = false; Exception abbruch = null;
        var horcher = new Horcher(() => { if (halten || g is null) return; halten = true; try { halt(g.Kern, "kindheit:" + (g.Drueber ?? g.Seite)); } catch (OperationCanceledException e) { abbruch = e; throw; } finally { halten = false; } });
        g = new GanzeKindheit(nr, nr % 3 != 2, horcher, "en") { Stark = nr % 4 == 1, EigeneHoechstens = nr % 5 == 0 ? 2 : 0 };
        try { g.Spiele(Regionen[nr % 7], 0, true, "", nr / 7 % 2); }
        catch (Exception e) when (abbruch is not null && e is not OperationCanceledException) { throw abbruch; }
        finally { g.Dispose(); }
    }
}
