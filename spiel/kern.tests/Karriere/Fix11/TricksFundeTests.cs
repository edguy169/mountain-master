using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Was RED 4 bei Tricks, Lügen und beim Abschied gefunden hat.</summary>
public static class TricksFundeTests
{
    [Pruefung]
    public static void Nach_dem_Gestaendnis_ist_der_Unschuldige_seinen_schlechten_Ruf_los()       // C-F10
    {
        var (k, _) = Beziehungsprobe.Welt(240, 3, true, true); int ich = k.Spieler; var l = k.Fremde(2); foreach (int w in l.Append(ich)) k.Mit(w, "EASYGOING"); k.Beide(ich, l[0], 60, 60); int Ruf() => Innen.Feld<List<int>>(Innen.Rufe(k.Beziehungen, "RufVon", l[0])!, "Egoistisch").Count;
        Innen.Tue(k, k.Beziehungen, "Beschuldige", ich, l[0], 0); Ist.Gleich(1, Ruf(), "er steht schlecht da"); k.Bis("nie", 20); foreach (var g in Innen.Feld<System.Collections.IList>(k.Beziehungen, "_geheim").Cast<object>().ToArray()) Innen.Tue(k, k.Beziehungen, "FliegtAuf", g);
        var f = k.Offen("beziehungen/zur_rede")!; k.Fragen.Beantworte(f.Nr, 0); Ist.Gleich(0, Ruf(), "nach dem Geständnis nicht mehr"); Ist.Gleich(1, Innen.Feld<List<int>>(Innen.Rufe(k.Beziehungen, "RufVon", ich)!, "Egoistisch").Count, "dafür der Spieler");
    }

    [Pruefung]
    public static void Glaubt_man_dem_Leugnen_ist_die_Sache_mit_diesem_Mitwisser_erledigt()       // C-F11
    {
        var (k, _) = Beziehungsprobe.Welt(240, 3, true, true); int ich = k.Spieler; var l = k.Fremde(3, x => x.Alter(new DateOnly(1970, 1, 1)) < 59 && !x.Frau); foreach (int w in l.Append(ich)) k.Mit(w, "EASYGOING"); k.Beide(ich, l[0], 90, 90); k.Setze(l[1], ich, 5, 5); k.Setze(l[2], ich, 60, 60); k.Beziehungen.MerkeTrick(ich, l[0], Trick.GegenDieAbsprache, new[] { l[1], l[2] });
        bool boese = false; int mal = 0; void Jahre(int n) { for (int i = 0; i < 366 * n && k.SpielerLebt; i++) { k.Weiter(1); if (k.Heute.DayOfYear % 20 == 0) { k.Setze(l[0], ich, 90, 90); k.Setze(l[1], ich, 5, 5); if (boese) k.Setze(l[2], ich, 5, 5); } foreach (var f in k.Fragen.Offen.ToArray()) { if (f.Art == "beziehungen/zur_rede") { mal++; k.Setze(l[0], ich, 90, 90); k.Fragen.Beantworte(f.Nr, 1); } else k.Fragen.Beantworte(f.Nr, f.OhneAntwort); } } }
        Jahre(4); Ist.Gleich(1, mal, "nur einmal zur Rede gestellt"); if (!k.Bestand.Lebt(l[2]) || !k.SpielerLebt || !k.Bestand.Lebt(l[0])) return; boese = true; Jahre(1); Ist.Gleich(1, mal - (mal > 1 ? 1 : 0), "höchstens der andere kommt noch dazu"); Ist.Gleich(2, mal, "wer noch geschwiegen hat, kann es später verraten");
    }

    [Pruefung]
    public static void Ein_falsches_Ziel_nennen_ist_gelogen_nicht_verschwiegen()       // C-F14
    {
        // Wer beim Lebenstraum ausweicht, aber nie lügt, dem geht das falsche Ziel gegen die Art
        var (k, plan) = Beziehungsprobe.Welt(240, 3, true, true); int ich = k.Spieler, er = k.Fremde(1)[0]; k.Mit(ich, "EASYGOING"); plan.Traum[ich] = Beziehungsprobe.Everest; k.Beide(ich, er, 50, 50); Ist.Wahr(k.Beziehungen.WuerdeTricksen(ich, Trick.PlanVerheimlichen, er, true) && !k.Beziehungen.WuerdeTricksen(ich, Trick.FalschesErzaehlen, er, true), "er würde schweigen, aber nicht lügen");
        double Danach(int wahl) { double vor = k.Leute.Verfassung(ich); k.Fragen.Stelle("beziehungen/was_vor", TextRef.Von("x"), new[] { TextRef.Von("a"), TextRef.Von("b"), TextRef.Von("c") }, 0, 1, k.Heute.AddDays(5), er, 0, Beziehungsprobe.Everest); k.Fragen.Beantworte(k.Offen("beziehungen/was_vor")!.Nr, wahl); return k.Leute.Verfassung(ich) - vor; }
        Ist.Gleich(0.0, Danach(1), "ausweichen kostet nichts"); Ist.Wahr(Danach(2) < -5, "lügen schon");
    }

    [Pruefung]
    public static void Fuer_eine_kleine_Tour_verheimlicht_kaum_jemand_seinen_Plan()       // K-F14, Probe: 66 % beim großen Projekt, rund 11 % ohne
    {
        var (k, _) = Beziehungsprobe.Welt(1200, 5); int gross = 0, klein = 0, n = 0; var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer).Select(p => p.Nummer).ToArray(); int wen = l[0]; k.Mit(wen, "EASYGOING");
        // Ohne eigenes Thema Planung ist jedes Ziel ein gewöhnliches
        foreach (int w in l.Skip(1).Take(800)) { k.Setze(w, wen, 40, 40); n++; if (k.Beziehungen.WuerdeTricksen(w, Trick.PlanVerheimlichen, wen, false)) gross++; if ((bool)Innen.Rufe(k.Beziehungen, "WuerdeWegen", w, Trick.PlanVerheimlichen, wen, Beziehungsprobe.Eiger, true)!) klein++; }
        Console.WriteLine($"  Plan verheimlichen: großes Projekt {100.0 * gross / n:0} %, gewöhnliche Tour {100.0 * klein / n:0} %"); Ist.Wahr(100.0 * gross / n is > 50 and < 80, "beim großen Projekt zwei Drittel"); Ist.Wahr(100.0 * klein / n < 25, "sonst kaum jemand");
    }

    [Pruefung]
    public static void Wahrheit_erkennen_wie_in_der_Tabelle()       // K-F20
    {
        var (k, _) = Beziehungsprobe.Welt(); int w = k.Fremde(1)[0]; foreach (var (kann, soll) in new[] { (1, .2), (3, .5), (5, .6667), (8, .89), (10, 1.0) }) { k.Bestand[w].Kletterer.Koennen[(int)Faehigkeit.Risiko] = (byte)kann; double p = (double)Innen.Rufe(k.Beziehungen, "Erkennt", w)!; Ist.Wahr(Math.Abs(p - soll) < .001, $"mit {kann}: soll {soll:0.00}, ist {p:0.00}"); }
    }

    [Pruefung]
    public static void Auch_die_anderen_fragen_sich_nach_ihren_Plaenen_und_luegen_dabei()       // K-F4
    {
        var k = Weltprobe.Neu(400, 1); int erzaehlt = 0, aufgeflogen = 0; k.Verteiler.Hoere<PlanVerraten>("pruefung", _ => erzaehlt++); k.Verteiler.Hoere<TrickAufgeflogen>("pruefung", m => { if (m.Was == Trick.FalschesErzaehlen) aufgeflogen++; }); foreach (int w in k.Bestand.Lebende.Select(p => p.Nummer).ToArray()) if (w % 2 == 0) MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe.Zuege(k, w, "Egoistisch", "Ehrgeizig", "Verantwortungslos");      // sonst lügt nur einer von tausend, und die Prüfung hinge am Zufall
        Weltprobe.Laufe(k, new DateOnly(1965, 1, 1)); Console.WriteLine($"  In zwei Jahren {erzaehlt} Mal vom Plan erzählt, {aufgeflogen} Lügen aufgeflogen"); Ist.Wahr(erzaehlt > 20, "sie fragen sich"); Ist.Wahr(aufgeflogen + Innen.Feld<System.Collections.IList>(k.Beziehungen, "_geheim").Count > 0, "und mancher lügt");
    }

    [Pruefung]
    public static void Wer_zur_Beerdigung_geht_steht_den_Freunden_danach_naeher()       // C-F6
    {
        var (k, _) = Beziehungsprobe.Welt(240, 3, true, true); int ich = k.Spieler; k = WeltMitRuhm(k); var l = k.Fremde(3); foreach (int a in l.Append(ich)) foreach (int b in l.Append(ich)) if (a != b) k.Setze(a, b, 50, 50); int tot = l[0]; double vorher = 0;
        k.Tour(new[] { ich, l[2], tot }.ToArray(), f => { k.Leute.Stirbt(tot, Todesart.AmBerg, f.Ziel, Todesursache.Sturz); }, Beziehungsprobe.Eiger, Fahrtart.Tour, 6); var q = k.Bis("ruhm/abschied", 5); Ist.Wahr(q is not null, "gefragt wird nach der Tour"); Ist.Wahr(!k.Beziehungen.Kennt(l[1], tot), "da haben ihn die anderen schon vergessen"); string s = Weltprobe.Stand(k); vorher = k.Beziehungen.Sympathie(l[1], ich); k.Fragen.Beantworte(q!.Nr, 0); Ist.Wahr(k.Beziehungen.Sympathie(l[1], ich) > vorher + 1, $"vorher {vorher}, danach {k.Beziehungen.Sympathie(l[1], ich)}"); Ist.Wahr(s.Length > 0, "");
    }
    /// <summary>Dieselbe ruhige Welt, nur mit echtem Ruhm dazu.</summary>
    private static Karrierewelt WeltMitRuhm(Karrierewelt _)
    {
        var plan = new Beziehungsprobe.Ruhig(); return Weltprobe.Neu(240, 3, Themenwahl.Nur("beziehungen", "leute", "geld", "ruhm").Statt("planung", () => plan).Statt("fern", () => new Beziehungsprobe.Heil()).Statt("seiten", () => new Beziehungsprobe.Fragend()), true);
    }

    [Pruefung]
    public static void Beim_Kind_zaehlt_der_beruehmtere_Elternteil()       // C-F17
    {
        var k = Weltprobe.Neu(120, 3); var alle = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer).Select(p => p.Nummer).ToArray(); int vater = alle.MaxBy(k.Ruhm.Lebenswerk), mutter = alle.Where(w => k.Bestand[w].Kletterer.Frau || true).MinBy(k.Ruhm.Lebenswerk); Ist.Wahr(k.Ruhm.Lebenswerk(vater) > 1000, "der Vater ist eine Legende"); var neue = new List<int>(); k.Verteiler.Hoere<KindKlettert>("pruefung", m => neue.Add(m.Wer)); k.Bestand[mutter].Kletterer.Frau = true; k.Allein(mutter, vater); k.Bestand[vater].Kletterer.Frau = false; k.Paar(mutter, vater); k.Kind(mutter);
        var v = k.Vormerkliste.Fuer(mutter).First(x => x.Art == "leute/kind" && x.Tag.Year == k.Heute.Year + 18); for (int i = 0; i < 400 && neue.Count == 0; i++) { var wird = k.Leute.GetType().GetMethod("Wird18", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; var args = wird.GetParameters().Length == 3 ? new object[] { mutter, (int)v.Zahl, int.Parse("0" + v.Angabe) } : new object[] { mutter, (int)v.Zahl }; k.Verteiler.Schritt(() => wird.Invoke(k.Leute, args)); } Ist.Wahr(neue.Count > 0, "es klettert"); double soll = k.Ruhm.Lebenswerk(vater); Ist.Wahr(k.Ruhm.Gehoer(neue[0]) >= soll - 1, $"man hört auf das Kind wie auf den Vater: {k.Ruhm.Gehoer(neue[0]):0} statt {soll:0}");
    }

    [Pruefung]
    public static void Der_eigene_Weg_ist_der_Winter_wenn_keine_neue_Route_mehr_geht()       // C-F12
    {
        var k = Weltprobe.Neu(60, 3, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 1;
        k.Planung.SetzeTraum(ich, new Vorsatz(1, Beziehungsprobe.Everest)); k.Fragen.Stelle("planung/schneller", TextRef.Von("x"), new[] { TextRef.Von("a"), TextRef.Von("b"), TextRef.Von("c") }, 0, 0, k.Heute.AddDays(5)); k.Fragen.Beantworte(k.Offen("planung/schneller")!.Nr, 1);
        var kopf = Innen.Feld<System.Collections.IDictionary>(k.Planung, "_kopf")[ich]!; Ist.Gleich(2, Innen.Feld<int>(Innen.Feld<object>(kopf, "Traum"), "EigeneArt"), "wer keine neue Route am Everest kann, will es im Winter");
    }
}
