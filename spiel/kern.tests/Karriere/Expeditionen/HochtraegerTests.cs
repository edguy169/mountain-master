using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Hochträger werden Bergsteiger (P18, P163, P165).</summary>
public static class HochtraegerTests
{
    private const string ChoOyu = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_CHO_OYU";
    private static Fahrt Dort(Karrierewelt k, int leiter, int[] leute) { var f = Plane(k, leiter, leute, k.Regeln.Berge.Alle.First(b => b.Name == "Cho Oyu").Id, Expeditionsart.Belagerung, 15); Innen.Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg); Raeume(k); return f; }

    [Pruefung]
    public static void So_oft_wie_im_Konzept_faellt_einer_auf()
    {
        var (k, _, l, fr) = Lage(60000, 6); var f = Dort(k, l, fr.Append(l).ToArray()); var x = Eintrag(k, f); Innen.Tue(k, k.Expeditionen, "Stelle", f.Nr, k.Expeditionen.Von(f.Nr)!); x.GetType().GetProperty("Plan")!.SetValue(x, k.Expeditionen.Von(f.Nr)! with { Hochtraeger = new[] { 6, 6, 6, 2 } }); foreach (var (fuehrung, von, bis) in new[] { (4, 0.0, 0.0), (7, .02, .042), (9, .06, .09) })
        {
            k.Bestand[l].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = (byte)fuehrung; int n = 6000, mal = 0; for (int i = 0; i < n; i++) { long vor = k.Vormerkliste.Anzahl; Innen.Tue(k, k.Expeditionen, "FaelltEinerAuf", f, x); if (k.Vormerkliste.Anzahl > vor) mal++; } double teil = mal / (double)n; Console.WriteLine($"  Führung {fuehrung}: eine von {(mal == 0 ? 0 : 1 / teil):0}"); Ist.Wahr(teil >= von && teil <= bis, $"Führung {fuehrung}: {teil:P1}");
        }
    }
    private static object Eintrag(Karrierewelt k, Fahrt f) => ((System.Collections.IDictionary)Innen.Feld<object>(k.Expeditionen, "_exp"))[f.Nr]!;

    [Pruefung]
    public static void Andere_nehmen_ihn_auf_und_er_klettert_ab_jetzt_selbst()
    {
        foreach (bool legende in new[] { true, false })
        {
            var (k, _, l, fr) = Lage(60000, 6); var f = Dort(k, l, fr.Append(l).ToArray()); int neu = 0; k.Verteiler.Hoere<HochtraegerAufgestiegen>("pruefung", m => neu = m.Wer); k.Verteiler.Schritt(() => k.Vormerkliste.Merke(k.Heute.AddDays(1), "expeditionen/hochtraeger", 0, f.Nr, legende ? "legende" : "talent")); k.Weiter(1); Ist.Wahr(neu > 0, "es gibt einen Neuen"); var x = k.Bestand[neu]; int punkte = x.Kletterer.Koennen.Sum(p => Startregeln.Kosten(p)); Console.WriteLine($"  {x.Name} aus {x.Kletterer.Heimat}, {punkte} Punkte, Talent {x.Kletterer.Talent}, {k.Geld.Beruf(neu)}");
            Ist.Wahr(legende ? punkte == 100 && x.Kletterer.Land == "NEPALESE" : punkte >= 50 && x.Kletterer.Talent == Talentstufe.Aussergewoehnlich, "eine Legende oder ein großes Talent"); Ist.Gleich(Personenart.Hochtraeger, x.Art, "er bleibt in der Welt"); Ist.Wahr(x.Kletterer.Hochtraeger is null && k.Leute.KannKlettern(neu), "und klettert wie jeder andere"); Ist.Gleich(Kern.Karriere.Geld.Berufe.Bergfuehrer, k.Geld.Beruf(neu), "Bergführer"); Ist.Wahr(k.Beziehungen.Kennt(neu, l) && k.Beziehungen.Sympathie(neu, l) >= 60, "er versteht sich mit dem Team"); Ist.Wahr(k.Planung.Landsleute(k.Regeln.LandDeutsch(x.Kletterer.Land)).Contains(neu), "die Planung kennt ihn"); var h = Weltprobe.NachDemLaden(k); Ist.Gleich(x.Name, h.Bestand[neu].Name, "auch nach dem Laden");
        }
    }

    [Pruefung]
    public static void Leitet_der_Spieler_wird_er_gefragt()
    {
        foreach (string wie in new[] { "hochtraeger_ja", "hochtraeger_nein" })
        {
            var (k, ich, l, fr) = Lage(60000, 6); var f = Dort(k, ich, fr.Append(ich).ToArray()); int neu = 0, zahl = k.Bestand.Anzahl; k.Verteiler.Hoere<HochtraegerAufgestiegen>("pruefung", m => neu = m.Wer); k.Verteiler.Schritt(() => k.Vormerkliste.Merke(k.Heute.AddDays(1), "expeditionen/hochtraeger", 0, f.Nr, "legende")); for (int i = 0; i < 5 && k.Offen("expeditionen/hochtraeger") is null; i++) k.Weiter(1); var q = Offen(k, "hochtraeger"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich(0, neu, "erst fragen"); k = Weltprobe.NachDemLaden(k); k.Verteiler.Hoere<HochtraegerAufgestiegen>("pruefung", m => neu = m.Wer); int kartei = k.Kern.Kartei.Anzahl; Antworte(k, Offen(k, "hochtraeger"), wie); Ist.Gleich(wie == "hochtraeger_ja", neu > 0, "nur wenn er will"); if (neu > 0) Ist.Wahr(k.Beziehungen.Kennt(ich, neu), "er kennt ihn"); else Ist.Gleich(kartei - 1, k.Kern.Kartei.Anzahl, "sonst ist er weg");
        }
        // Am Berg selbst zählt nur, wer wirklich dabei war
        var (w, ich2, _, fr2) = Lage(60000, 6); w.Bestand[ich2].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = 10; var g = Dort(w, ich2, fr2.Append(ich2).ToArray()); var gut = w.Kern.Hochtraegerregeln.Wuerfle(w.Kern.Anlage, w.Kern.Kartei, w.Kern.Wuerfel, Hochtraegerstufe.Spitze, "Himalaya", "Nepal", 1964, 100); var normal = w.Kern.Hochtraegerregeln.Wuerfle(w.Kern.Anlage, w.Kern.Kartei, w.Kern.Wuerfel, Hochtraegerstufe.Solide, "Himalaya", "Nepal", 1964); for (int i = 0; i < 20 && w.Offen("expeditionen/hochtraeger") is null; i++) w.Verteiler.Schritt(() => w.Expeditionen.HochtraegerAmBerg(g, new[] { normal, gut })); Ist.Wahr(w.Kern.Texte.Hole(Offen(w, "hochtraeger").Text).Contains(gut.Name), "der Beste fällt auf");
    }
}
