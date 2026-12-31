using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>Verfassung, Schreck, Schock, Panik und Trauer gegen die Tabellen und Proben im Konzept (P54, P129).</summary>
public static class GemuetTests
{
    internal static readonly Lazy<Gemuetsregeln> Regeln = new(() => new Gemuetsregeln(JahrTests.Daten["verfassung"]));
    private static Gemuetsregeln G => Regeln.Value;
    private static readonly DateTime Jetzt = new(1966, 7, 20, 14, 0, 0);
    private static Koerper Neu(int nerven = 5, double kopf = 100, double energie = 100) { var k = KoerperHilfe.Mensch(5); k[Faehigkeit.Nerven] = nerven; return KoerperHilfe.Neu(k, ("kopf", kopf), ("energie", energie)); }

    [Pruefung]
    public static void Vier_Wochen_allein_im_Basislager()
    {
        // Probe 1: zweimal eine Woche im Sturm fest, Start bei 90
        foreach (var (w, soll) in new (Wesen, int[])[] { (Wesen.Keines, new[] { 46, 74, 98 }), (Wesen.Gesellig, new[] { 0, 38, 76 }), (Wesen.Gesellig | Wesen.Geduldig, new[] { 20, 55, 87 }), (Wesen.Verschlossen, new[] { 96, 100, 100 }), (Wesen.Unabhaengig, new[] { 100, 100, 100 }) })
            for (int i = 0; i < 3; i++)
            {
                var k = Neu(new[] { 4, 6, 8 }[i], 90); var g = new Gemuet();
                for (int t = 0; t < 28; t++) G.Tag(k, g, w, allein: true, festImSturm: t / 7 is 1 or 3, ruhetagBasislager: true);
                KoerperHilfe.Nah(soll[i], k.Verfassung, 2.5, $"{w} mit Nerven {new[] { 4, 6, 8 }[i]}");
            }
    }

    [Pruefung]
    public static void Jemand_stirbt_neben_einem()
    {
        // Probe 2: Nerven 6, Energie 60
        double V(Wesen w, Naehe n) => G.Verlust(Erlebnis.TodDaneben, w, 6, 60, naehe: n);
        foreach (var (w, fremd, eng) in new[] { (Wesen.Keines, 20, 38), (Wesen.Abgebrueht, 5, 23), (Wesen.Mitfuehlend, 30, 58) }) { KoerperHilfe.Nah(fremd, V(w, Naehe.Fremder), .6, $"{w}, Fremder"); KoerperHilfe.Nah(eng, V(w, Naehe.Eng), .6, $"{w}, enger Freund"); }
        KoerperHilfe.Nah(V(Wesen.Keines, Naehe.Eng) * .55, G.Verlust(Erlebnis.TodDaneben, 0, 6, 60, naehe: Naehe.Eng, fuehrungDesLeiters: 10), 1e-9, "ein guter Leiter nimmt höchstens 45 %");
        // Trauer hält die Verfassung unten: die meisten brauchen 4 Monate, der Verschlossene 3, der Ehrgeizige zuhause 8, mit einem großen Projekt etwa 3
        double Monate(Wesen w, bool projekt = false)
        {
            var k = Neu(6, 100, 60); var g = new Gemuet(); G.Erlebt(k, g, w | Wesen.RuhigUnterDruck, Erlebnis.TodDaneben, Jetzt, new Zufall(1), naehe: Naehe.Eng); Ist.Wahr(Math.Abs(k.Verfassung - (100 - g.Trauer)) < 1e-9 && g.Trauer > 37, "Verfassung und Trauer");
            int t = 0; while (g.Trauer > 0) { G.TrauerSinkt(g, w, 1, inRuhe: true); t++; if (projekt && t == 60) G.NachTour(g, w, true); } return t / 30.0;
        }
        KoerperHilfe.Nah(4, Monate(Wesen.Keines), .3, "die meisten"); KoerperHilfe.Nah(3, Monate(Wesen.Verschlossen), .5, "verschlossen"); KoerperHilfe.Nah(8, Monate(Wesen.Ehrgeizig), .5, "ehrgeizig zuhause"); KoerperHilfe.Nah(3, Monate(Wesen.Ehrgeizig, true), .5, "mit großem Projekt");
        // Solange er trauert, hilft auch Ruhe nicht darüber hinaus
        var a = Neu(6, 100); var b = new Gemuet(); G.Erlebt(a, b, 0, Erlebnis.TodDaneben, Jetzt, new Zufall(2), naehe: Naehe.Eng); for (int t = 0; t < 10; t++) G.Tag(a, b, 0, false, false, ruhetagBasislager: true); Ist.Wahr(a.Verfassung <= 100 - b.Trauer + 1e-9, "nicht über 100 minus Trauer");
    }

    [Pruefung]
    public static void Wer_erschrickt_und_wer_in_Panik_geraet()
    {
        Reaktion R(Erlebnis e, Wesen w = 0, Naehe n = Naehe.Fremder, int s = 0) => G.Reagiert(e, w, s, n);
        Ist.Gleich(Reaktion.Schreck, R(Erlebnis.BeinaheAbgestuerzt), "fast abgestürzt"); Ist.Gleich(Reaktion.Nichts, R(Erlebnis.BeinaheAbgestuerzt, Wesen.Furchtlos), "furchtlos"); Ist.Gleich(Reaktion.Schreck, R(Erlebnis.SelbstVerletzt, s: 3), "schwer verletzt"); Ist.Gleich(Reaktion.Nichts, R(Erlebnis.SelbstVerletzt, s: 1), "leicht verletzt");
        Ist.Gleich(Reaktion.Schreck, R(Erlebnis.TodDaneben), "Fremder stirbt"); Ist.Gleich(Reaktion.Schock, R(Erlebnis.TodDaneben, Wesen.Mitfuehlend), "mitfühlend"); Ist.Gleich(Reaktion.Nichts, R(Erlebnis.TodDaneben, Wesen.Abgebrueht), "abgebrüht"); Ist.Gleich(Reaktion.Schock, R(Erlebnis.TodDaneben, 0, Naehe.Freund), "Freund stirbt"); Ist.Gleich(Reaktion.Schreck, R(Erlebnis.TodDaneben, Wesen.Gefuehlskalt, Naehe.Eng), "gefühlskalt");
        (double, Stufe) P(Reaktion r, double v, Wesen w = 0) => G.PanikChance(r, w, v);
        Ist.Gleich((0.0, Stufe.Leicht), P(Reaktion.Schreck, 60), "über 40 nach Schreck keine"); Ist.Gleich((.05, Stufe.Leicht), P(Reaktion.Schock, 60), "nach Schock 5 %"); Ist.Gleich((.15, Stufe.Leicht), P(Reaktion.Schreck, 30), "20 bis 39"); Ist.Gleich((.3, Stufe.Mittel), P(Reaktion.Schock, 12), "10 bis 19"); Ist.Gleich((.5, Stufe.Schwer), P(Reaktion.Schreck, 5), "unter 10");
        Ist.Gleich((.05, Stufe.Leicht), P(Reaktion.Schreck, 60, Wesen.NeigtZuPanik), "eine Zeile tiefer"); Ist.Gleich((.3, Stufe.Mittel), P(Reaktion.Schreck, 30, Wesen.NeigtZuPanik), "auch weiter unten"); Ist.Gleich(0.0, P(Reaktion.Schock, 5, Wesen.RuhigUnterDruck).Item1, "ruhig unter Druck nie");
        // Gewürfelt kommt dasselbe heraus
        int n = 0; for (int i = 0; i < 4000; i++) { var k = Neu(5, 14); if (G.Erlebt(k, new Gemuet(), 0, Erlebnis.SelbstVerletzt, Jetzt, new Zufall(i), 3).Panik == Stufe.Schwer) n++; } KoerperHilfe.Nah(.5, n / 4000.0, .03, "nach einer schweren Verletzung mit 14 fällt er unter 10, dann gerät jeder Zweite in schwere Panik");
    }

    [Pruefung]
    public static void Schreck_Schock_und_Panik_im_Ablauf()
    {
        // Schock: eine Stunde sitzen, bis zum Morgen Abzüge wie bei mittlerer Panik, am Morgen ist es vorbei
        var k = Neu(8); var g = new Gemuet(); G.Erlebt(k, g, Wesen.RuhigUnterDruck, Erlebnis.TodDaneben, Jetzt, new Zufall(1), naehe: Naehe.Freund);
        Ist.Wahr(g.MussStehen(Jetzt.AddMinutes(59)) && !g.MussStehen(Jetzt.AddMinutes(61)), "eine Stunde"); Ist.Wahr(g.ImSchock(new DateTime(1966, 7, 21, 5, 0, 0)) && !g.ImSchock(new DateTime(1966, 7, 21, 6, 0, 0)), "bis zum nächsten Morgen"); Ist.Gleich(2.0, k.Abzug(Faehigkeit.Nerven), "zwei Punkte Nerven"); Ist.Wahr(Person.Von(k, 0, g, jetzt: Jetzt).Schock, "steht in der Momentaufnahme");
        G.Wirkt(k, g, new DateTime(1966, 7, 21, 6, 0, 0)); Ist.Gleich(0.0, k.Abzug(Faehigkeit.Nerven), "am Morgen vorbei"); Ist.Wahr(g.SchockBis is null, "aufgeräumt");
        // Erst helfen, dann zittern
        k = Neu(8); g = new Gemuet(); G.Erlebt(k, g, Wesen.RuhigUnterDruck, Erlebnis.TodDaneben, Jetzt, new Zufall(1), naehe: Naehe.Freund, dringend: true); Ist.Wahr(!g.ImSchock(Jetzt) && k.Abzug(Faehigkeit.Nerven) == 0, "beim Helfen keine Abzüge"); Ist.Gleich(Reaktion.Schock, G.Nachholen(k, g, Jetzt.AddHours(2)), "danach kommt er"); Ist.Wahr(g.ImSchock(Jetzt.AddHours(3)), "im Schock");
        // Panik: schwer drei Stunden, beruhigt die Hälfte, von einem guten Führer ein Viertel, im Zelt sofort vorbei
        (Koerper, Gemuet) InPanik() { for (int i = 0; ; i++) { var a = Neu(5, 5); var b = new Gemuet(); if (G.Erlebt(a, b, 0, Erlebnis.BeinaheAbgestuerzt, Jetzt, new Zufall(i)).Panik == Stufe.Schwer) return (a, b); } }
        (k, g) = InPanik(); Ist.Gleich(Stufe.Schwer, g.InPanik(Jetzt.AddHours(2.9)), "drei Stunden"); Ist.Gleich(4.0, k.Abzug(Faehigkeit.Nerven), "vier Punkte"); G.Beruhigt(k, g, 6, Jetzt); Ist.Gleich(Jetzt.AddHours(1.5), g.PanikBis!.Value, "halb so lang"); (k, g) = InPanik(); G.Beruhigt(k, g, 7, Jetzt); Ist.Gleich(Jetzt.AddHours(.75), g.PanikBis!.Value, "ein Viertel");
        // Speichern und laden
        var o = JsonNode.Parse(g.Speichern().ToJsonString())!.AsObject(); var n = Gemuet.Laden(o); Ist.Gleich(g.Speichern().ToJsonString(), n.Speichern().ToJsonString(), "Spielstand"); G.InSicherheit(k, g, Jetzt); Ist.Wahr(g.InPanik(Jetzt) == Stufe.Keine && k.Abzug(Faehigkeit.Nerven) == 0, "im Zelt vorbei"); Ist.Wahr(new Gemuet().Leer && new Gemuet().Speichern().Count == 0, "wer nichts erlebt hat, braucht keinen Platz");
        // Gefährliche Stelle: dem Furchtlosen tut sie gut
        Ist.Wahr(G.Verlust(Erlebnis.GefaehrlicheStelle, Wesen.Furchtlos, 5, 100) < 0, "furchtlos"); Ist.Gleich(2.0, G.Verlust(Erlebnis.GefaehrlicheStelle, Wesen.Aengstlich, 5, 100), "ängstlich doppelt"); Ist.Gleich(1.0, G.Verlust(Erlebnis.GefaehrlicheStelle, 0, 5, 100), "sonst eins"); Ist.Gleich(-1.5, G.Verlust(Erlebnis.VollesLager, Wesen.Gesellig, 5, 100), "Gesellige mögen volle Lager");
    }
}
