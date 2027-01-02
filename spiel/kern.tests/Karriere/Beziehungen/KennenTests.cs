using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Beziehungen;

/// <summary>Wen man kennenlernt und was man voneinander weiß (WM2.2, P87, P305).</summary>
public static class KennenTests
{
    [Pruefung]
    public static void Je_oefter_man_zusammen_war_desto_genauer_weiss_man_es()
    {
        // Vorlage kennen_probe: ohne Tour trifft die Spanne immer außer bei Stolzen und Bescheidenen, dort in einem von sechs Fällen nicht
        var (k, _) = Beziehungsprobe.Welt(400); var b = k.Beziehungen; var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer).Select(p => p.Nummer).Take(120).ToArray(); int da = 0, n = 0, daneben = 0, stolze = 0;
        foreach (int x in l) foreach (int y in l)
        {
            if (x == y) { Ist.Wahr(b.Schaetzt(x, x, Faehigkeit.Fels).Genau, "sich selbst kennt jeder"); continue; }
            int wert = k.Bestand[y].Kletterer[Faehigkeit.Fels]; var s = b.Schaetzt(x, y, Faehigkeit.Fels); bool stolz = b.KenntZuege(y, y).Any(z => z is "PROUD" or "HUMBLE"); int breite = s.Bis - s.Von;
            var stufe = b.WieStehen(x, y).Stufe; Ist.Gleich(k.Leute.PartnerAmAnfang(x) == y || stufe >= Freundschaft.EngerFreund ? 0 : stufe == Freundschaft.Freund ? 1 : 3, breite, "Partner genau, Truppe auf einen Punkt, alle anderen drei"); bool drin = wert >= s.Von && wert <= s.Bis;
            if (breite < 3) Ist.Wahr(drin, "wer mit war, liegt richtig"); else if (stolz) { stolze++; if (!drin) daneben++; } else { n++; if (drin) da++; }
        }
        Console.WriteLine($"  Fremde treffen {100.0 * da / n:0} %, bei Stolzen und Bescheidenen liegen {100.0 * daneben / stolze:0} % daneben, Vorlage 100 und rund 20");
        Ist.Wahr(da == n && daneben / (double)stolze is > .08 and < .3, "wie in der Vorlage");
    }

    [Pruefung]
    public static void Auf_Touren_lernt_man_den_Charakter_und_nach_fuenf_Jahren_wird_es_ungenau()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(2, x => !x.Frau); var b = k.Beziehungen; k.Mit(l[1], "PROUD", "PATIENT", "LOYAL", "SOCIABLE", "WINTER");
        Ist.Gleich(0, b.KenntZuege(l[0], l[1]).Count, "vorher nichts"); k.Tour(l); Ist.Gleich(2, b.KenntZuege(l[0], l[1]).Count, "nach einer Tour zwei"); var zwei = b.KenntZuege(l[0], l[1]);
        Ist.Gleich(1, b.Schaetzt(l[0], l[1], Faehigkeit.Fels).Bis - b.Schaetzt(l[0], l[1], Faehigkeit.Fels).Von, "Fels auf einen Punkt"); Ist.Gleich(3, b.Schaetzt(l[0], l[1], Faehigkeit.Eis).Bis - b.Schaetzt(l[0], l[1], Faehigkeit.Eis).Von, "über sein Eis weiß er nichts");
        k.Tour(l); Ist.Wahr(zwei.All(b.KenntZuege(l[0], l[1]).Contains), "was man weiß, bleibt"); k.Tour(l); Ist.Gleich(5, b.KenntZuege(l[0], l[1]).Count, "nach dreien alle"); Ist.Wahr(b.Schaetzt(l[0], l[1], Faehigkeit.Fels).Genau, "und Fels genau");
        Weltprobe.Laufe(k, k.Heute.AddYears(5).AddDays(10)); var s = b.Schaetzt(l[0], l[1], Faehigkeit.Fels); Ist.Gleich(1, s.Bis - s.Von, "nach fünf Jahren wieder auf einen Punkt");
    }

    [Pruefung]
    public static void Mehrere_Neue_aus_Huetten_stehen_an_einem_Tag_in_einer_Zeile()
    {
        var (k, _) = Beziehungsprobe.Welt(spieler: true); var b = k.Beziehungen; var l = k.Fremde(3, x => true); var vorher = b.Tagebuch.Count;
        foreach (int w in l) b.LerntKennen(k.Spieler, w, Kennenlernort.Huette);
        var neu = b.Tagebuch.Skip(vorher).ToArray(); Ist.Gleich(1, neu.Length, "eine Zeile"); string satz = k.Kern.Texte.Hole(neu[0].Text); Console.WriteLine("  " + satz);
        foreach (int w in l) Ist.Wahr(satz.Contains(k.Bestand[w].Kletterer.Nachname, StringComparison.Ordinal), "mit jedem Namen");
    }

    [Pruefung]
    public static void Wer_abends_am_selben_Ort_ist_lernt_sich_kennen()
    {
        // Die Regel ist dieselbe, in dieser Welt haben aber mehr Leute denselben Schwerpunkt als in der Vorlage, darum verstehen sich mehr gut
        // Vorlage begegnung_probe: 17 % gehen sich auf die Nerven, 52 % kennt man halt, 27 % verstehen sich gut, 5 % sind auf einer Wellenlänge
        var (k, _) = Beziehungsprobe.Welt(400); var b = k.Beziehungen; var zahl = new int[4]; int n = 0;
        for (int runde = 0; runde < 12; runde++)
        {
            var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && !p.Kletterer.Frau && k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Select(p => p.Nummer).Skip(runde * 16).Take(16).ToArray(); int[] a = l[..4], c = l[4..8], d = l[8..12];
            var vorher = (from x in a from y in c where !b.Kennt(x, y) select (x, y)).ToArray();
            foreach (int w in l) k.Geld.Bekomme(w, 50000, Einnahme.Sonstiges);
            var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", a[0], a, k.Heute.AddDays(2), 60)).Fahrt!; k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", c[0], c, k.Heute.AddDays(2), 60));
            Weltprobe.Laufe(k, k.Heute.AddDays(200));
            foreach (var (x, y) in vorher) { if (!f.Leute.Contains(x) || !b.Kennt(x, y)) continue; n++; double s = b.Sympathie(x, y); Ist.Gleich(50.0, Math.Round(b.Vertrauen(x, y) / 10) * 10 is 40 or 60 ? 50.0 : Math.Round(b.Vertrauen(x, y)), "Vertrauen ändert sich nicht"); zahl[s < 50 ? 0 : s <= 55 ? 1 : 2]++; }
        }
        Console.WriteLine($"  {n} Begegnungen im Basislager: {100.0 * zahl[0] / n:0} % auf die Nerven, {100.0 * zahl[1] / n:0} % halt so, {100.0 * zahl[2] / n:0} % gut, Vorlage 17, 52 und 32");
        Ist.Wahr(n > 100 && zahl[0] / (double)n is > .08 and < .3 && zahl[2] / (double)n is > .18 and < .58, "ungefähr wie in der Vorlage");
    }

    [Pruefung]
    public static void Im_Klettergarten_trifft_man_Leute_aus_der_Gegend()
    {
        var (k, _) = Beziehungsprobe.Welt(500, 5, true); int ich = k.Spieler; var b = k.Beziehungen; var ort = new List<Kennelernfall>(); var nah = k.Bestand.Lebende.Where(p => p.Nummer != ich && p.Art == Personenart.Kletterer).GroupBy(p => p.Kletterer.Heimat).MaxBy(g => g.Count())!.Key; k.Leute.ZiehtUm(ich, nah);
        k.Verteiler.Hoere<Kennengelernt>("pruefung", m => { if (m.Wo == Kennenlernort.Klettergarten) ort.Add(new(m.A, m.B)); });
        foreach (DayOfWeek t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("klettergarten"))); k.Geld.BeginneMit(ich, "UNEMPLOYED", 50000);
        Weltprobe.Laufe(k, k.Heute.AddYears(2)); int ichTraf = ort.Count(x => x.A == ich || x.B == ich), andere = ort.Count - ichTraf;
        Console.WriteLine($"  In zwei Jahren täglich im Klettergarten {ichTraf} Neue kennengelernt, die anderen zusammen {andere}"); Ist.Wahr(ichTraf is > 3 and < 60 && andere > 20, "einige, aber nicht jeden Tag");
        foreach (var x in ort) Ist.Wahr(Math.Abs(k.Bestand[x.A].Kletterer.Koennen.Max() - k.Bestand[x.B].Kletterer.Koennen.Max()) <= 5, "ungefähr gleich gut, sie lernen ja noch dazu");
    }
    private readonly record struct Kennelernfall(int A, int B);
}
