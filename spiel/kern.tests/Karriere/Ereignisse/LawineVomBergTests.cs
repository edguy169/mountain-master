using System.Reflection;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Beziehungen;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>Was der Berg über eine Lawine weiß, kommt in der Karriere an (LAWINEN L5 Punkt 8, Anfrage 80).</summary>
public static class LawineVomBergTests
{
    [Pruefung]
    public static void Die_Karriere_erfaehrt_wer_vorn_ging_und_wen_sie_erfasste()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(5); var gemeldet = new List<LawineAmBerg>(); int fremd = 999_999;
        k.Tour(new[] { l[0], l[1], l[2] }, f =>
        {
            var tag = k.Heute; Tourlawine Neu(int vorn, int loest, int[] erfasst, int[] daneben, int[] gewarnt, Abstand gang, bool seil) => new(tag, 9, new Lawinenhergang(Lawinenstufe.Gross, 7, 3, vorn, loest, erfasst, daneben, gang, seil), gewarnt);
            k.Kern.Berglawinen.Add(Neu(l[0], l[1], new[] { l[1], l[2] }, new[] { l[0] }, new[] { l[2] }, Abstand.Zusammen, true)); k.Kern.Berglawinen.Add(Neu(fremd, fremd, new[] { fremd }, Array.Empty<int>(), Array.Empty<int>(), Abstand.Zusammen, false));
            gemeldet.AddRange((LawineAmBerg[])typeof(Zeitthema).GetMethod("Lawinen", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object[] { f, k.Kern.Berglawinen, new[] { Neu(-1, -1, new[] { l[0] }, Array.Empty<int>(), Array.Empty<int>(), Abstand.Einzeln, false) } })!);
        });
        Ist.Gleich(2, gemeldet.Count, "zwei Lawinen, die der Fremden geht sie nichts an"); Ist.Gleich(1, k.Kern.Berglawinen.Count, "die eigene ist eingetragen und weg, die fremde wartet noch"); var fern = gemeldet[0]; var hier = gemeldet[1];
        Ist.Gleich(0, fern.Vorn, "niemand ging vorn"); Ist.Gleich(0, fern.Ausgeloest, "sie kam von selbst"); Ist.Gleich("einzeln", fern.Gang, "einzeln"); Ist.Gleich(l[0], hier.Vorn, "wer vorn ging"); Ist.Gleich(l[1], hier.Ausgeloest, "wer sie auslöste"); Ist.Folge(new[] { l[1], l[2] }, hier.Erfasst, "wen sie erfasste"); Ist.Folge(new[] { l[0] }, hier.Darueber, "wer darüber stand"); Ist.Folge(new[] { l[2] }, hier.Gewarnt, "wer gewarnt hat"); Ist.Gleich("seil", hier.Gang, "am Seil"); Ist.Gleich(2, hier.Stufe, "die Stufe");
    }
}
