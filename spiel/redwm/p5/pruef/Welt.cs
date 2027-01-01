using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Tests;
using MountainMaster.Tests.Karriere;
namespace Pruef;

// Seiten, die den Spieler fragen. Am Berg rechnet die Welt (ferne Rechnung).
public sealed class FragSeiten : SeitenPlatzhalter
{
    public override bool FragtSpieler => true;
    public override bool SpieltAmBerg => false;
}

public static class Bau
{
    public static Themenwahl Wahl = Themenwahl.Echt.Statt("seiten", () => new FragSeiten());
    public static readonly string[] Leben = { "jung", "profi", "alt", "frau", "familie", "leiter", "zufall", "reich" };
    public static Karrierewelt Neu(long saat, int leute, string leben, bool fragt = true)
    {
        var kern = KletterHilfe.Neu(saat);
        var n = NeuerKletterer.Gewuerfelt(kern.Anlage, kern.Kartei, kern.Wuerfel, 1963);
        try
        {
            if (leben == "jung") n.Alter = n.AlterWahl.Min();
            if (leben == "alt") n.Alter = n.AlterWahl.OrderBy(x => Math.Abs(x - 45)).First();
            if (leben == "familie") n.Alter = n.AlterWahl.OrderBy(x => Math.Abs(x - 28)).First();
            if (leben == "frau") { n.Frau = true; n.Aussehen = n.Aussehen with { Frisur = kern.Anlage.Frisuren(true, 1963)[0], Bart = "", Gesicht = n.Aussehen.Gesicht }; }
            n.WuerfleName(kern.Wuerfel); n.VerteilePunkte(kern.Wuerfel);
        }
        catch (Exception e) { Console.WriteLine("Erstellung: " + e.Message); }
        if (!n.PunkteWahl.Contains(n.Punkte)) n.Punkte = n.PunkteWahl.OrderBy(x => Math.Abs(x - n.Punkte)).First();
        if (n.Pruefe().Count > 0) n.Talent = Talentstufe.Gut;
        n.VerteilePunkte(kern.Wuerfel);
        var ich = n.Fertig(kern.Kartei, kern.Wuerfel);
        return kern.BeginneKarriere(new Karriereangaben(leute, ich.Nummer, saat, fragt ? Wahl : Themenwahl.Echt));
    }

    /// <summary>Speichern, in einem frischen Kern laden, mit derselben Wahl der Themen.</summary>
    public static Karrierewelt NachDemLaden(Karrierewelt k, bool fragt = true)
    {
        string pfad = Path.Combine(Path.GetTempPath(), "p5_" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            SpielstandDatei.Speichern(pfad, k.Kern.Speicherstand());
            var neu = KletterHilfe.Neu(99);
            if (fragt) typeof(Spielkern).GetField("_naechsteWahl", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(neu, Wahl);
            neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            return neu.Karrierewelt ?? throw new Exception("nach dem Laden keine Karriere");
        }
        finally { File.Delete(pfad); }
    }

    public static void Schritt(Karrierewelt k, Action a) =>
        typeof(Verteiler).GetMethod("Schritt", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)!.Invoke(k.Verteiler, new object[] { a });
}

