using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Karriere.Ruhm;

namespace MountainMaster.Tests;

/// <summary>EICHEN-P: Auch weit weg und im World Mode geht jeder für sich mit oder ohne Flasche, und wer ohne oben war, bekommt es allein angerechnet.</summary>
public static class FlaschenWelt15Tests
{
    /// <summary>Plant nichts von selbst. Ohne Flasche wollen nur die mit 10 in der Höhe.</summary>
    private sealed class Ruhe : Kern.Karriere.Platzhalter.PlanungPlatzhalter, IPlanung
    {
        protected override void Verbinde() { } protected override void Kommt(Mensch p) { } protected override void NeueWelt() { }
        Ansicht IPlanung.WasDenktEr(int wer, Kopfblock block, double hoehe, int leiter) => block == Kopfblock.OhneFlasche && K.Leute.Koennen(wer, Faehigkeit.Hoehe) >= 10 ? Ansicht.WillEs : Ansicht.GehtNicht;
    }

    [Pruefung("test")]
    public static void Ferne_Expedition_mit_gemischtem_Team_auch_nach_dem_Laden()
    {
        Fernwelt.Ohr? o = null; var themen = Themenwahl.Nur("fern", "expeditionen").Statt("planung", () => new Ruhe()).Und(() => o = new Fernwelt.Ohr()); var k = Weltprobe.Neu(200, 2, themen); var ohr = o!; k.BisZu(new DateOnly(1985, 2, 20)); var l = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Take(8).Select(p => p.Nummer).ToArray();
        for (int i = 0; i < l.Length; i++) for (int f = 0; f < 10; f++) k.Bestand[l[i]].Kletterer.Koennen[f] = (byte)(i % 2 == 0 ? 8 : 10); foreach (int i in new[] { 0, 2, 4, 6 }) k.Bestand[l[i]].Kletterer.Koennen[(int)Faehigkeit.Hoehe] = 7;
        var ohne = k.Expeditionen.WerOhneGeht(l[0], l, Ruhmprobe.Everest); Console.WriteLine($"       ohne {string.Join(",", ohne.Select(n => Array.IndexOf(l, n)))} von 8"); Ist.Wahr(ohne.Count is > 0 and < 8 && ohne.All(n => Array.IndexOf(l, n) % 2 == 1), "mit 7 geht keiner ohne, von den Stärksten einige");
        var fahrt = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, Ruhmprobe.Everest, Ruhmprobe.Suedsattel, l[0], l, k.Heute, 100)).Fahrt!; k.Expeditionen.Stelle(fahrt.Nr, k.Expeditionen.Stelle(Expeditionsart.Belagerung, l[0], Ruhmprobe.Everest, k.Heute, 8)!); k.Weiter(60); string mitten = Weltprobe.Stand(k); k.Weiter(150); var e = ohr.Alles.OfType<VomBergZurueck>().Single(m => m.Fahrt.Leiter == l[0]).Ergebnis;
        Console.WriteLine($"       oben {string.Join(",", e.Oben.Select(n => Array.IndexOf(l, n) + (e.OhneFlasche(n) ? " ohne" : " mit")))}"); Ist.Wahr(e.Flaschen && e.Ohne.Count > 0, "gemischt"); Ist.Wahr(l.Where(n => Array.IndexOf(l, n) % 2 == 0).All(n => !e.OhneFlasche(n)), "wer eine nahm, war nicht ohne oben"); Ist.Wahr(l.Where(n => !ohne.Contains(n)).All(n => !e.OhneFlasche(n)), "nur die, die ohne gingen");
        var g = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(mitten)!.AsObject(), themen); g.Weiter(150); Ist.Gleich(k.Speichern()["themen"]!["fern"]!.ToJsonString(), g.Speichern()["themen"]!["fern"]!.ToJsonString(), "nach dem Laden dasselbe");
    }

    [Pruefung]
    public static void Ohne_Flasche_zaehlt_nur_fuer_den_der_ohne_ging()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(2); p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 8800, 0, 1, true, 0));
        p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, l, f => new Bergergebnis(f.Leute.ToArray(), new DateOnly(1963, 5, 20), f.Route, false, true) { Ohne = new[] { l[1] } }, Fahrtart.Expedition, 60); double mit = p.R.Leistungen(l[0])[0].Ansehen, ohne = p.R.Leistungen(l[1])[0].Ansehen; Console.WriteLine($"  mit Flasche {mit:0}, ohne {ohne:0}");
        Ist.Wahr(ohne > 10000 && mit < ohne / 5, $"der Ruhm gehört dem ohne, {mit:0} und {ohne:0}"); Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Everest).Single(e => e.Art == Chronikart.ErsteOhneFlasche).Wer.SequenceEqual(new[] { l[1] }), "in der Chronik steht nur er");
    }
}
