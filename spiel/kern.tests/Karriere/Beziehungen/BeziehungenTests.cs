using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Beziehungen;

/// <summary>Vertrauen und Sympathie über Jahre, Freunde, Rivalen und Ruf (WM2.1, P48 bis P53, P130).</summary>
public static class BeziehungenTests
{
    private static bool Ungefaehr(double a, double b, double um = .06) => Math.Abs(a - b) <= um;

    [Pruefung]
    public static void Aerger_vergeht_Vertrauen_nicht()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(4); var b = k.Beziehungen;
        k.Mit(l[0]); k.Mit(l[1], "EASYGOING"); k.Mit(l[2], "PROUD");
        for (int i = 0; i < 3; i++) k.Setze(l[i], l[3], 30, 20);
        var tag = k.Heute.AddDays(365); Weltprobe.Laufe(k, tag);
        Ist.Wahr(Ungefaehr(35, b.Sympathie(l[0], l[3])), $"von 20 nach einem Jahr auf 35, hier {b.Sympathie(l[0], l[3])}");
        Ist.Wahr(Ungefaehr(42.5, b.Sympathie(l[1], l[3])), $"Gelassene doppelt so schnell, hier {b.Sympathie(l[1], l[3])}");
        Ist.Wahr(Ungefaehr(50 - 30 * Math.Pow(.5, .5), b.Sympathie(l[2], l[3])), $"Stolze halb so schnell, hier {b.Sympathie(l[2], l[3])}");
        Ist.Gleich(30.0, b.Vertrauen(l[0], l[3]), "Vertrauen kommt nicht von selbst wieder");
        b.Aendere(l[0], l[3], 60, 0);
        Ist.Wahr(Ungefaehr(b.Sympathie(l[0], l[3]) + 30, b.Vertrauen(l[0], l[3])), "höchstens 30 über der Sympathie");
    }

    [Pruefung]
    public static void Wer_sich_1963_kennt_ist_gleich_befreundet()
    {
        var (k, _) = Beziehungsprobe.Welt(400); var b = k.Beziehungen; int partner = 0, enge = 0, truppe = 0, freunde = 0, fremdeNamen = 0;
        foreach (var p in k.Bestand.Lebende)
        {
            foreach (int w in b.Bekannte(p.Nummer))
            {
                double v = (b.Vertrauen(p.Nummer, w) + b.Vertrauen(w, p.Nummer)) / 2, s = (b.Sympathie(p.Nummer, w) + b.Sympathie(w, p.Nummer)) / 2; var x = b.WieStehen(p.Nummer, w);
                var soll = v >= 77 && s >= 78 ? Freundschaft.BesterFreund : v >= 67 && s >= 68 ? Freundschaft.EngerFreund : v >= 57 && s >= 58 ? Freundschaft.Freund : Freundschaft.Bekannter;
                Ist.Gleich(soll, x.Stufe, $"{p.Name} und {k.Bestand[w].Name} mit {v:0.#} und {s:0.#}");
                Ist.Gleich(x.Stufe, b.WieStehen(w, p.Nummer).Stufe, "beide Seiten sagen dasselbe");
                if (x.Stufe == Freundschaft.Freund) freunde++;
            }
            if (k.Leute.PartnerAmAnfang(p.Nummer) is var z and > 0) { partner++; if (b.WieStehen(p.Nummer, z) is { Stufe: >= Freundschaft.EngerFreund, FesterSeilpartner: true }) enge++; }
            truppe += b.Freunde(p.Nummer).Count; if (b.Bekannte(p.Nummer).Count == 0) fremdeNamen++;
        }
        int nr(string n) => k.Bestand.Lebende.First(p => p.Name == n).Nummer;
        Ist.Gleich(partner, enge, "jeder feste Partner ist ein enger Freund und feste Seilschaft");
        Ist.Wahr(b.WieStehen(nr("Reinhold Falkner"), nr("Günther Falkner")) is { Familie: true, Stufe: Freundschaft.BesterFreund }, "Brüder und beste Freunde");
        Ist.Wahr(b.Rivalen(nr("Roy Robson")).Contains(nr("Warren Hardwick")) && b.Rivalen(nr("Warren Hardwick")).Contains(nr("Roy Robson")), "Freunde und Rivalen");
        Console.WriteLine($"  Freunde im Schnitt {truppe / (double)k.Bestand.Lebende.Count:0.0}, ohne Bekannte {fremdeNamen}");
        Ist.Gleich(k.Teil(), k.Geladen().Teil(), "nach dem Laden gleich");
    }

    [Pruefung]
    public static void Freunde_wird_man_nur_auf_Touren_und_verliert_sie_wieder()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(2); var b = k.Beziehungen; var geaendert = new List<Freundschaft>(); int zerstritten = 0;
        k.Verteiler.Hoere<FreundschaftGeaendert>("pruefung", m => geaendert.Add(m.Neu)); k.Verteiler.Hoere<Zerstritten>("pruefung", _ => zerstritten++);
        k.Mit(l[0]); k.Mit(l[1]);
        void Gut(Fahrt f) { b.Aendere(l[0], l[1], 9, 11); b.Aendere(l[1], l[0], 9, 11); }
        k.Tour(l, Gut); Ist.Gleich(Freundschaft.Freund, b.WieStehen(l[0], l[1]).Stufe, "nach einer richtig guten Tour Freunde");
        k.Tour(l, Gut); Ist.Gleich(Freundschaft.Freund, b.WieStehen(l[0], l[1]).Stufe, "nach der zweiten noch nicht enger"); k.Tour(l, Gut); Ist.Gleich(Freundschaft.EngerFreund, b.WieStehen(l[0], l[1]).Stufe, "nach der dritten eng befreundet");
        for (int i = 0; i < 2; i++) k.Tour(l, Gut);
        Ist.Gleich(Freundschaft.EngerFreund, b.WieStehen(l[0], l[1]).Stufe, "beste Freunde erst nach zwei Jahren"); Ist.Wahr(b.WieStehen(l[0], l[1]).FesterSeilpartner, "nach drei Touren feste Seilschaft");
        Weltprobe.Laufe(k, k.Heute.AddYears(2)); k.Tour(l, Gut);
        Ist.Wahr(b.WieStehen(l[0], l[1]) is { Stufe: Freundschaft.BesterFreund, Teamkollege: true, Touren: 6 }, "jetzt beste Freunde und lange zusammen unterwegs: " + b.WieStehen(l[0], l[1]));
        b.Aendere(l[0], l[1], -50, -50); b.Aendere(l[1], l[0], -50, -50);
        Ist.Gleich(Freundschaft.EngerFreund, b.WieStehen(l[0], l[1]).Stufe, "es kühlt ab"); b.Aendere(l[0], l[1], -40, -50); b.Aendere(l[1], l[0], -40, -50);
        Ist.Gleich(Freundschaft.Bekannter, b.WieStehen(l[0], l[1]).Stufe, "vorbei"); Ist.Wahr(zerstritten > 0, "es wird gemeldet");
        Ist.Folge(new[] { Freundschaft.Freund, Freundschaft.EngerFreund, Freundschaft.BesterFreund, Freundschaft.EngerFreund, Freundschaft.Bekannter }, geaendert, "der Reihe nach");
    }

    [Pruefung]
    public static void Enge_Freunde_hoeren_davon_und_Tote_bleiben_haengen()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(5); var b = k.Beziehungen; foreach (int w in l) k.Mit(w, "RESERVED");       // sonst bringt er seinen Freund einfach mit
        // 3 ist mit 0 eng befreundet und kennt 1, 4 auch, vertraut 1 aber mehr
        k.Tour(new[] { l[0], l[3] }, _ => { }); k.Tour(new[] { l[0], l[3] }, _ => { }); k.Tour(new[] { l[0], l[4] }, _ => { }); k.Tour(new[] { l[0], l[4] }, _ => { });
        foreach (int x in new[] { l[3], l[4] }) { for (int i = 0; i < 3; i++) { b.Aendere(l[0], x, 4, 5); b.Aendere(x, l[0], 4, 5); } k.Beide(l[0], x, 75, 78); b.LerntKennen(x, l[1], Kennenlernort.Huette); }
        Ist.Gleich(Freundschaft.EngerFreund, b.WieStehen(l[0], l[3]).Stufe, "eng"); k.Setze(l[4], l[1], 90, 80);
        k.Tour(new[] { l[1], l[0], l[2] }, f => { k.Leute.Stirbt(l[2], Todesart.AmBerg, f.Ziel); b.Aendere(l[0], l[1], -28, -27); });
        Ist.Wahr(Ungefaehr(50 - 28 * .3, b.Vertrauen(l[3], l[1])) && Ungefaehr(50 - 27 * .3, b.Sympathie(l[3], l[1]), .3), $"der Freund reagiert mit 30 %, hier {b.Vertrauen(l[3], l[1])} und {b.Sympathie(l[3], l[1])}");
        Ist.Gleich(90.0, b.Vertrauen(l[4], l[1]), "wer dem anderen mehr glaubt, ändert nichts");
        Weltprobe.Laufe(k, k.Heute.AddYears(14));
        Ist.Wahr(b.Sympathie(l[0], l[1]) is > 36 and < 37 or > 42, $"die Hälfte bleibt für immer oder er hat sich entschuldigt, hier {b.Sympathie(l[0], l[1])}");
    }

    [Pruefung]
    public static void Rivale_nach_vier_fairen_oder_zwei_unfairen_Niederlagen()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(3); var b = k.Beziehungen; int gemeldet = 0; k.Verteiler.Hoere<RivaleGeworden>("pruefung", _ => gemeldet++);
        b.LerntKennen(l[0], l[1], Kennenlernort.Tour); double vorher = b.Sympathie(l[0], l[1]);
        for (int i = 1; i <= 4; i++) { b.VerliertGegen(l[0], l[1], Verlorenart.Fair); Ist.Gleich(i == 4, b.Rivalen(l[0]).Contains(l[1]), $"nach {i} fairen"); Weltprobe.Laufe(k, k.Heute.AddDays(90)); }
        Ist.Gleich(vorher, b.Sympathie(l[0], l[1]), "wer fair verliert, mag ihn nicht weniger"); Ist.Wahr(!b.WieStehen(l[1], l[0]).Rivale, "nur aus seiner Sicht");
        b.VerliertGegen(l[2], l[1], Verlorenart.Unfair); Ist.Wahr(b.Rivalen(l[2]).Count == 0 && b.Sympathie(l[2], l[1]) == 40, "einmal unfair ist noch kein Rivale, aber er mag ihn weniger"); b.VerliertGegen(l[2], l[1], Verlorenart.Unfair);
        Ist.Wahr(b.WieStehen(l[2], l[1]).Rivale, "nach zwei unfairen"); Ist.Gleich(2, gemeldet, "zweimal gemeldet");
        Weltprobe.Laufe(k, k.Heute.AddYears(10).AddDays(5)); Ist.Gleich(0, b.Rivalen(l[2]).Count, "nach zehn Jahren vergessen");
    }

    [Pruefung]
    public static void Der_Ruf_kommt_von_den_Touren_und_Fremde_kennen_ihn()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(4); var b = k.Beziehungen; foreach (int w in l) k.Mit(w);
        for (int i = 0; i < 5; i++) k.Tour(new[] { l[0], l[1] }); Ist.Gleich(Partnerruf.GuterLeiter, b.Ruf(l[0]), "fünf geleitete Touren"); Ist.Gleich(Partnerruf.Keiner, b.Ruf(l[1]), "fünf reichen sonst nicht");
        for (int i = 0; i < 5; i++) k.Tour(new[] { l[0], l[1] }); Ist.Gleich(Partnerruf.Zuverlaessig, b.Ruf(l[1]), "zehn gute Touren ");
        Ist.Gleich(50.0, b.Vertrauen(l[2], l[1]), "wer niemanden kennt, der dabei war, weiß nichts"); b.LerntKennen(l[2], l[0], Kennenlernort.Huette); Ist.Gleich(60.0, b.Vertrauen(l[2], l[1]), "jetzt hat er davon gehört");
        for (int i = 0; i < 3; i++) b.HaeltWort(l[1], l[0], false); Ist.Gleich(Partnerruf.Egoistisch, b.Ruf(l[1]), "dreimal das Wort gebrochen"); Ist.Gleich(40.0, b.Vertrauen(l[2], l[1]), "Fremde fangen mit 40 an");
        Weltprobe.Laufe(k, k.Heute.AddYears(10).AddDays(3)); Ist.Wahr(b.Ruf(l[1]) != Partnerruf.Egoistisch, "nach zehn Jahren zählt es nicht mehr");
    }

    [Pruefung]
    public static void Zu_zweit_leitet_man_niemanden()       // FIX-11 Punkt 1
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(10); var b = k.Beziehungen; foreach (int w in l) k.Mit(w); int paare = 0;
        for (int p = 0; p < 10; p += 2) if (Enumerable.Range(0, 5).Count(_ => k.Tour(new[] { l[p], l[p + 1] }).Leute.Count == 2) is > 0 and var zuZweit) { paare++; Ist.Gleich(Partnerruf.Keiner, b.Ruf(l[p]), $"{zuZweit} von fünf Touren zu zweit"); while (b.Ruf(l[p]) != Partnerruf.GuterLeiter && zuZweit-- > 0) for (int i = 0; i < 1;) if (k.Tour(new[] { l[p], l[p + 1], l[(p + 2) % 10] }).Leute.Count > 2) i++; Ist.Gleich(Partnerruf.GuterLeiter, b.Ruf(l[p]), "fünf Touren mit zwei anderen"); }
        Ist.Wahr(paare > 0, "ein Paar war zu zweit unterwegs");
    }

    [Pruefung]
    public static void Entschuldigen_geht_ab_Vertrauen_vierzig()
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(4); var b = k.Beziehungen; foreach (int w in l) k.Mit(w);
        k.Setze(l[0], l[1], 45, 36); Ist.Wahr(b.Entschuldige(l[1], l[0]) && b.Vertrauen(l[0], l[1]) == 47 && b.Sympathie(l[0], l[1]) == 44, "angenommen"); k.Setze(l[2], l[3], 30, 30); Ist.Wahr(!b.Entschuldige(l[3], l[2]), "so nicht");
        // Zuhause geht es genauso wie am Berg: Nach einer Tour mit Streit meldet er sich nach einer Woche
        k.Mit(l[1]); k.Mit(l[3], "PROUD"); k.Setze(l[2], l[0], 50, 50); k.Setze(l[2], l[3], 50, 50);
        k.Tour(new[] { l[0], l[2], l[3] }, _ => { b.Aendere(l[2], l[0], -7, -14); b.Aendere(l[2], l[3], -7, -14); }); k.Weiter(20);
        Ist.Wahr(b.Sympathie(l[2], l[0]) >= 44, $"er hat sich entschuldigt, {b.Sympathie(l[2], l[0])}"); Ist.Wahr(b.Sympathie(l[2], l[3]) < 38, $"der Stolze nicht, {b.Sympathie(l[2], l[3])}");
    }

    [Pruefung]
    public static void Der_Spieler_wird_gefragt_und_liest_es_im_Tagebuch()
    {
        var (k, _) = Beziehungsprobe.Welt(240, 3, true, true); int ich = k.Spieler, a = k.Fremde(1, x => !x.Frau && !k.Beziehungen.Kennt(k.Spieler, x.Nummer))[0]; var b = k.Beziehungen; k.Mit(a); foreach (int w in new[] { ich, a }) k.Geld.Bekomme(w, 50000, Einnahme.Sonstiges);
        k.Tour(new[] { ich, a }, _ => b.Aendere(a, ich, -7, -14)); k.Weiter(10);
        var f = k.Fragen.Offen.First(x => x.Art == "beziehungen/entschuldigen"); k = k.Geladen(true); b = k.Beziehungen;
        double s = b.Sympathie(a, ich); k.Fragen.Beantworte(f.Nr, 0); Ist.Wahr(b.Sympathie(a, ich) >= s + 7.9, "Schwamm drüber");
        Ist.Wahr(b.Tagebuch.Count >= 2 && b.Tagebuch.Any(z => z.Wer == a), "kennengelernt und versöhnt steht im Tagebuch"); foreach (var z in b.Tagebuch) Ist.Wahr(k.Kern.Texte.Gibt(z.Text.Schluessel), z.Text.Schluessel);
        var worte = b.InWorten(ich, a); Ist.Wahr(worte.Count >= 3 && worte.All(t => k.Kern.Texte.Gibt(t.Schluessel)), "in Worten: " + string.Join(", ", worte));
    }
}
