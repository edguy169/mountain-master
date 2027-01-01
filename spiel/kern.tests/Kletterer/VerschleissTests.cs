using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests;

/// <summary>Auftrag ALTER: Fähigkeiten lassen anteilig nach, und ab 50 bleibt Verschleiß an Knie, Rücken oder Fingern.</summary>
public static class VerschleissTests
{
    private static readonly Zustandsart[] Teile = { Zustandsart.Knie, Zustandsart.Ruecken, Zustandsart.Hand };

    [Pruefung]
    public static void So_viele_haben_mit_60_70_und_80_etwas()
    {
        using var k = KletterHilfe.Neu(1); var v = k.Anlage.Verschleiss; const int Leute = 20000; var zahl = new Dictionary<int, int>(); var je = new int[3]; int mittel = 0, schwer = 0, knieVorher = 0;
        foreach (int alter in new[] { 50, 60, 70, 80 }) for (int i = 0; i < Leute; i++) { var l = v.FuerNeue(i + 1, alter); if (l.Count > 0) zahl[alter] = zahl.GetValueOrDefault(alter) + 1; if (alter != 80) continue; foreach (var d in l) { je[Array.IndexOf(Teile, d.Art)]++; if (d.Stufe == Stufe.Mittel) mittel++; Ist.Wahr(d.Stufe is Stufe.Leicht or Stufe.Mittel, "mehr als mittel wird es nicht"); } Ist.Gleich(l.Count, l.Select(d => d.Art).Distinct().Count(), "je Körperteil ein Eintrag"); }
        Console.WriteLine($"  von 100 haben etwas: mit 60 {zahl[60] * 100.0 / Leute:0}, mit 70 {zahl[70] * 100.0 / Leute:0}, mit 80 {zahl[80] * 100.0 / Leute:0}, Knie {je[0]}, Rücken {je[1]}, Finger {je[2]}, mittel {mittel}");
        Ist.Wahr(!zahl.ContainsKey(50), "mit 50 fängt es erst an"); foreach (var (alter, soll) in new[] { (60, 14.0), (70, 39.8), (80, 70.9) }) Ist.Wahr(Math.Abs(zahl[alter] * 100.0 / Leute - soll) < 1.5, $"mit {alter} rund {soll} von 100"); Ist.Wahr(je.Max() - je.Min() < je.Max() * .06 && mittel > 500, "alle drei gleich oft");
        // Dasselbe Leben geht nur weiter, was einmal da ist, bleibt
        for (int i = 1; i < 500; i++) { var frueh = v.FuerNeue(i, 65); var spaet = v.FuerNeue(i, 78); Ist.Wahr(frueh.All(d => spaet.Any(x => x.Art == d.Art && x.Stufe >= d.Stufe)), "mit den Jahren kommt nur etwas dazu"); }
        // Ein Knie, das schon einmal schwer verletzt war, trifft es doppelt so oft
        for (int i = 0; i < Leute; i++) { var a = new Kletterer(); v.MerkeVerletzung(a, Zustandsart.Beinbruch, Stufe.Schwer); v.MerkeVerletzung(a, Zustandsart.Hand, Stufe.Mittel); v.BisHeute(a, 60, new FesterWurf("knie|" + i)); if (a.Verschleiss.Any(d => d.Art == Zustandsart.Knie)) schwer++; if (a.Verschleiss.Any(d => d.Art == Zustandsart.Hand)) knieVorher++; }
        Ist.Wahr(schwer > knieVorher * 1.75 && schwer < knieVorher * 2.2, $"doppelt so oft: {schwer} gegen {knieVorher}");
    }

    [Pruefung]
    public static void Jeder_verliert_denselben_Anteil_und_Verschleiss_kommt_dazu()
    {
        using var k = KletterHilfe.Neu(1); var r = k.Koerperregeln; var tag = new DateOnly(1963, 6, 1); Kletterer M(int wert, int alter, params Dauerschaden[] v) => new() { Nummer = 1, Geburtstag = new DateOnly(1963 - alter, 1, 1), Koennen = Enumerable.Repeat((byte)wert, 10).ToArray(), Verschleiss = v }; void Nah(double soll, double ist, string was) => Ist.Wahr(Math.Abs(soll - ist) < 1e-9, $"{was}: {soll} gegen {ist}");
        foreach (int wert in new[] { 3, 6, 10 }) { Nah(wert * .76, r.MitAlter(M(wert, 80), Faehigkeit.Kraft, tag), "Kraft mit 80"); Nah(wert * .84, r.MitAlter(M(wert, 80), Faehigkeit.Ausdauer, tag), "Ausdauer mit 80"); Nah(wert, r.MitAlter(M(wert, 80), Faehigkeit.Nerven, tag), "Nerven altern nicht"); Nah(wert, r.MitAlter(M(wert, 30), Faehigkeit.Kraft, tag), "mit 30 noch alles"); }
        Nah(4.14, r.MitAlter(M(6, 80), Faehigkeit.Fels, tag), "Fels 6 in steiler Wand"); Nah(6, r.MitAlter(M(6, 80), Faehigkeit.Fels, tag, 4), "auf einer Stelle mit 4 zählt es nicht"); Nah(4, r.MitAlter(M(4, 80), Faehigkeit.Fels, tag), "wer nur 4 klettert, klettert nicht steil");
        // Leichter Verschleiß im Knie kostet eine halbe Ausdauer und macht den Körper 0,3 Jahre älter, sonst nichts
        var knie = new Dauerschaden(Zustandsart.Knie, Stufe.Leicht); var alt = M(8, 70, knie); double jahr = r.Altersanteil(Faehigkeit.Ausdauer, 70.3)!.Value; Nah(8 * jahr - .5, r.MitAlter(alt, Faehigkeit.Ausdauer, tag), "Ausdauer mit Knie"); Nah(8 * r.Altersanteil(Faehigkeit.Kraft, 70.3)!.Value, r.MitAlter(alt, Faehigkeit.Kraft, tag), "die Kraft bleibt");
        // Am Berg kommt dasselbe heraus wie beim Planen
        k.Kartei.Nimm(alt); var b = new Koerper(alt, r); r.BeginneTour(b, new Zufall(1), tag, 1000); foreach (var f in new[] { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Kraft, Faehigkeit.Ausdauer }) { Nah(r.MitAlter(alt, f, tag), b.Koennen(f), f + " am Berg"); Nah(b.MitAlter(f), b.Koennen(f), f + " am Körper"); } Ist.Gleich(8, alt[Faehigkeit.Ausdauer], "gelernt bleibt gelernt");
        // Wie er auf die Wand schaut: steil mit dem, was er noch kann, leichte Stellen wie früher
        var m = MountainMaster.Kern.Entscheiden.Mitglied.Von(new MountainMaster.Kern.Bewegung.Geher(alt, b, new MountainMaster.Kern.Bewegung.Ausstattung()), k.Eigenschaften); Nah(r.MitAlter(alt, Faehigkeit.Fels, tag), m.Blick.Fuer(false, 7), "schwere Stelle"); Nah(8, m.Blick.Fuer(false, 4), "leichte Stelle"); Nah(r.MitAlter(alt, Faehigkeit.Ausdauer, tag), MountainMaster.Kern.Linien.Plankopf.Von(m).Ausdauer, "Ausdauer beim Planen"); var zwei = new MountainMaster.Kern.Entscheiden.Mitglied(m.Geher, m.Wesen) { Blick = m.Blick }; Nah(m.Blick.Fels, zwei.Blick.Fels, "weitergereicht zählt das Alter nicht doppelt");
    }

    /// <summary>Anlegen über dieselben Knöpfe wie im Spiel: Alter wählen, Verschleiß sehen, neu würfeln, weglassen, fertig, wieder bearbeiten, laden.</summary>
    [Pruefung]
    public static void Einen_Aelteren_ueber_die_Knoepfe_anlegen()
    {
        string ordner = SeitenTests.NeuerOrdner(); try
        {
            using var s = new SeitenTests.Spieler(ordner, 3); JsonObject? Zeile(JsonObject w, string id) => w["zeilen"]!.AsArray().FirstOrDefault(z => z!["id"]!.GetValue<string>() == id)?.AsObject(); string Wert(JsonObject w, string id) => Zeile(w, id)!["wert"]!.GetValue<string>(); string Kann(JsonObject w, string id) => w["faehigkeiten"]!.AsArray().First(f => f!["id"]!.GetValue<string>() == id)!["wert"]!.GetValue<string>(); void Druecke(string seite, string zeile) => s.Sende(seite, "zeile_aendern", new JsonObject { ["zeile"] = zeile, ["richtung"] = 1 });
            s.Sende("start", "neue_tour"); s.Sende("ziel", "weiter"); s.Sende("team", "neu"); void Alter(int a) { var l = Zeile(s.Werte("heimat"), "alter")!["liste"]!.AsArray().Select(x => x!.GetValue<string>()).ToList(); s.Sende("heimat", "zeile_waehlen", new JsonObject { ["zeile"] = "alter", ["nr"] = l.IndexOf(a.ToString()) }); s.Sende("heimat", "weiter"); s.Sende("aussehen", "weiter"); }
            Alter(50); Ist.Wahr(Zeile(s.Werte("talent"), "verschleiss") is null, "mit 50 noch nichts"); s.Sende("talent", "zurueck"); s.Sende("aussehen", "zurueck"); Alter(78);
            var w = s.Werte("talent"); string nichts = s.Kern.Texte.Hole("seite.talent_verschleiss_nichts"); Ist.Wahr(Zeile(w, "verschleiss") is not null && Zeile(w, "verschleiss_neu") is not null, "über 50 stehen beide Zeilen da"); var gesehen = new HashSet<string>(); for (int i = 0; i < 40; i++) { gesehen.Add(Wert(s.Werte("talent"), "verschleiss_neu")); Druecke("talent", "verschleiss_neu"); } Ist.Wahr(gesehen.Contains(nichts) && gesehen.Count > 4, "neu würfeln gibt Verschiedenes: " + string.Join(" / ", gesehen));
            string knie = s.Kern.Texte.Hole("seite.verschleiss_knie_leicht"); for (int i = 0; i < 400 && Wert(s.Werte("talent"), "verschleiss_neu") != knie; i++) Druecke("talent", "verschleiss_neu"); Ist.Gleich(knie, Wert(s.Werte("talent"), "verschleiss_neu"), "nur das Knie"); string mit = Kann(s.Werte("talent"), "endurance"); Druecke("talent", "verschleiss"); w = s.Werte("talent"); Ist.Gleich(s.Kern.Texte.Hole("seite.talent_verschleiss_ohne"), Wert(w, "verschleiss"), "ohne"); Ist.Wahr(Zeile(w, "verschleiss_neu") is null && Kann(w, "endurance") != mit, "ohne steht mehr Ausdauer da: " + mit + " / " + Kann(w, "endurance"));
            // Ohne bleibt ohne, auch wenn man das Talent neu würfelt. Danach wieder mit
            s.Sende("talent", "wuerfeln"); Ist.Wahr(Zeile(s.Werte("talent"), "verschleiss_neu") is null, "bleibt ohne"); Druecke("talent", "verschleiss"); for (int i = 0; i < 400 && Wert(s.Werte("talent"), "verschleiss_neu") != knie; i++) Druecke("talent", "verschleiss_neu");
            s.Sende("talent", "weiter"); for (int i = 0; i < 20 && !s.Werte("charakter")["kann_weiter"]!.GetValue<bool>(); i++) s.Sende("charakter", "wuerfeln"); s.Sende("charakter", "weiter"); var wer = s.Kern.Kartei.Alle.Single(x => x.Verschleiss.Count > 0); Ist.Wahr(wer.Verschleiss.Single() == new Dauerschaden(Zustandsart.Knie, Stufe.Leicht) && wer.Alter(new DateOnly(s.Kern.Werte.Stand()["vorher"]!["Jahr"]!.GetValue<int>(), 1, 1)) == 78, "so steht er in der Kartei"); 
            // Wieder bearbeiten zeigt dasselbe
            int nr = wer.Nummer; s.Sende("team", "profil", new JsonObject { ["nr"] = nr }); Ist.Wahr(s.Werte("profil")["angaben"]!.AsArray().Any(a => a!["wert"]!.GetValue<string>() == knie), "im Profil sieht man es"); s.Sende("profil", "aendern"); s.Sende("heimat", "weiter"); s.Sende("aussehen", "weiter"); Ist.Gleich(knie, Wert(s.Werte("talent"), "verschleiss_neu"), "beim Bearbeiten noch dasselbe"); Ist.Wahr(s.Kern.Speichere(), "gespeichert");
            using var n = new SeitenTests.Spieler(ordner, 4); Ist.Wahr(n.Kern.Lade(), "geladen"); Ist.Gleich(knie, Wert(n.Werte("talent"), "verschleiss_neu"), "auch nach dem Laden"); Ist.Wahr(n.Kern.Kartei[nr].Verschleiss.SequenceEqual(wer.Verschleiss), "und an der Person");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void In_der_Welt_bekommen_ihn_alle_nach_derselben_Regel()
    {
        var k = Weltprobe.Neu(1200, 1, Themenwahl.Nur("leute")); int[] Alle(int von, int bis) => k.Bestand.Lebende.Where(p => p.Kletterer.Alter(k.Heute) is var a && a > von && a <= bis).Select(p => p.Nummer).ToArray(); var alte = Alle(50, 120); int hat = alte.Count(w => k.Bestand[w].Kletterer.Verschleiss.Count > 0); double soll = alte.Sum(w => { double keiner = 1; for (int a = 50; a < k.Bestand[w].Kletterer.Alter(k.Heute); a++) keiner *= 1 - k.Kern.Anlage.Verschleiss.Chance(a); return 1 - keiner; });
        Console.WriteLine($"  am 1.1.1963 sind {alte.Length} über 50, {hat} haben Verschleiß, zu erwarten {soll:0.0}"); Ist.Wahr(alte.Length > 10 && Math.Abs(hat - soll) < 3 * Math.Sqrt(soll) + 1, "nach derselben Regel"); foreach (int w in alte) { var nach = new Kletterer(); k.Kern.Anlage.Verschleiss.BisHeute(nach, k.Bestand[w].Kletterer.Alter(k.Heute), new FesterWurf($"{k.Saat}|verschleiss|{w}")); Ist.Wahr(nach.Verschleiss.SequenceEqual(k.Bestand[w].Kletterer.Verschleiss), "jeder genau das, was bis zu seinem Alter zusammenkam"); } Ist.Wahr(hat > 0, "und manche haben etwas"); Ist.Wahr(Alle(0, 50).All(w => k.Bestand[w].Kletterer.Verschleiss.Count == 0), "unter 50 niemand");
        int kam = 0; k.Verteiler.Hoere<SchadenGeblieben>("pruefung", m => { if (k.Bestand[m.Wer].Kletterer.Verschleiss.Any(d => d.Art == m.Art && d.Stufe == m.Stufe)) kam++; }); Weltprobe.Laufe(k, new DateOnly(1970, 1, 2)); Ist.Wahr(kam > 0, "in sieben Jahren kommt etwas dazu"); Console.WriteLine($"  bis 1970 kam es {kam} mal dazu");
    }

    [Pruefung]
    public static void Der_Spieler_erfaehrt_es_im_Tagebuch()
    {
        var (k, ich, _, _) = FamilieFundeTests.Welt(); var w = new FesterWurf($"{k.Saat}|verschleiss|{ich}"); int alter = Enumerable.Range(60, 80).First(a => w[a] < k.Kern.Anlage.Verschleiss.Chance(a)); k.Bestand[ich].Kletterer.Geburtstag = k.Heute.AddYears(-alter);
        double vorher = k.Kern.Koerperregeln.MitAlter(k.Bestand[ich].Kletterer, Faehigkeit.Ausdauer, k.Heute, 9) + k.Leute.MitAlter(ich, Faehigkeit.Fels) + k.Leute.MitAlter(ich, Faehigkeit.Kraft); Innen.Tue(k, k.Leute, "Verschleisst", ich, alter);
        for (int i = 0; i < 366 && k.SpielerLebt && k.Bestand[ich].Kletterer.Verschleiss.Count == 0; i++) { k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort); }
        Ist.Wahr(k.SpielerLebt && k.Bestand[ich].Kletterer.Verschleiss.Count == 1, $"mit {alter} trifft es ihn in diesem Jahr"); var z = k.Beziehungen.Tagebuch.Where(t => t.Text.Schluessel.StartsWith("karriere_leute.verschleiss_", StringComparison.Ordinal)).ToArray(); Ist.Gleich(1, z.Length, "einmal im Tagebuch"); Console.WriteLine("  " + k.Kern.Texte.Hole(z[0].Text.Schluessel)); Ist.Gleich(1, k.Leute.Dauerschaeden(ich).Count, "er zählt als bleibender Schaden");
        k.Kern.Anlage.Verschleiss.MerkeVerletzung(k.Bestand[ich].Kletterer, Zustandsart.Knie, Stufe.Schwer); int freund = k.Bestand.Lebende.First(p => p.Nummer != ich && k.Beziehungen.Kennt(p.Nummer, ich)).Nummer; for (int f = 0; f < 10; f++) k.Bestand[ich].Kletterer.Koennen[f] = 9; Ist.Wahr(k.Beziehungen.Schaetzt(ich, ich, Faehigkeit.Kraft).Mitte < 8, "er weiß, was er noch kann"); Ist.Wahr(k.Beziehungen.Schaetzt(freund, ich, Faehigkeit.Kraft).Von < 9 && k.Beziehungen.Schaetzt(ich, ich, Faehigkeit.Nerven).Mitte == 9, "und ein Freund auch");
        var n = Weltprobe.NachDemLaden(k); Ist.Gleich(k.Kern.Kartei.Speichern(k.Kern.Eigenschaften).ToJsonString(), n.Kern.Kartei.Speichern(n.Kern.Eigenschaften).ToJsonString(), "alle Leute gespeichert und geladen"); Ist.Wahr(n.Bestand[ich].Kletterer.Verschleiss.SequenceEqual(k.Bestand[ich].Kletterer.Verschleiss), "und nach dem Laden noch da");
    }
}
