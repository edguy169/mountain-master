using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Leiten;

/// <summary>Beobachten, zuschauen, erkunden, weitererzählen (P104, P168, P171, P221) und nachrechnen, ob die Zeit reicht (P342).</summary>
public static class SpaehenTests
{
    private static void Gleich<T>(T soll, T ist) => Ist.Gleich(soll, ist, typeof(T).Name);
    /// <summary>Der ausgedachte Berg, von dem man noch nicht genug weiß.</summary>
    private sealed class Unbekannterberg : IExpeditionsberg
    {
        private readonly IExpeditionsberg _b; public Unbekannterberg(IExpeditionsberg b) { _b = b; }
        public double Grau = .8; public double NachFernglas = .4, NachErkundung = .1; public int Geschaut, Vom; public readonly Dictionary<(int, int), int> Tage = new(); public bool Gefaehrlich;
        public Phase Wetter(DateOnly t) => _b.Wetter(t); public IReadOnlyList<Phase> Vorhersage(DateOnly h, int t, double r) => _b.Vorhersage(h, t, r); public Umgebung Luft(double h, DateOnly t, double s) => _b.Luft(h, t, s);
        public Etappenblick Etappe(int von, DateOnly tag, bool f) => _b.Etappe(von, tag, f) is var e && Gefaehrlich && von == 0 ? e with { Chance = .2 } : e;
        public IEnumerable<int> Zerstoert(DateOnly t, IReadOnlyList<Expeditionslager> l, Zufall w) => _b.Zerstoert(t, l, w);
        public int Fernglas(Mitglied wer, int lager, DateOnly tag) { if (Wetter(tag) != Phase.Gut) return 0; Geschaut++; Grau = Math.Min(Grau, NachFernglas); return 100; }
        public int Zuschauen(Mitglied wer, int lager, DateOnly tag) => Tage[(wer.Nummer, lager)] = Zugeschaut(wer, lager) + 1;
        public int Zugeschaut(Mitglied wer, int lager) => Tage.GetValueOrDefault((wer.Nummer, lager));
        public (double Grau, double Hoechstens) Unbekannt(Mitglied wer, int bis) => (bis == 1 ? Grau : 0, .15);
        public IReadOnlyList<Aussichtsplatz> Aussicht(Mitglied wer, DateOnly tag) => Grau > .15 ? new[] { new Aussichtsplatz(77, 40, 50, 5, 3) } : Array.Empty<Aussichtsplatz>();
        public bool SchauVon(Mitglied wer, int feld, DateOnly tag) { if (Wetter(tag) != Phase.Gut) return false; Vom++; Grau = NachErkundung; return true; }
        public double Hoehe(int feld) => 5700;
    }
    private static (Expedition E, Unbekannterberg B) Neu(int nr, int leute = 12, int traeger = 20, int spieler = -1, int koennen = 6)
    {
        var (e, b, _) = ExpeditionTests.Baue(nr, leute, traeger, koennen: koennen, spieler: spieler); var u = new Unbekannterberg(b); typeof(Expedition).GetProperty(nameof(Expedition.Berg))!.SetValue(e, u); e.Umplanen = KletterHilfe.Kern.Umplanen; return (e, u);
    }

    /// <summary>Weiß der Leiter zu wenig, baut noch keiner am Weg: Erst schaut einer mit dem Fernglas, dann gehen zwei für höchstens drei Tage zum Aussichtsplatz, die sich noch anpassen müssen, zuerst.</summary>
    [Pruefung]
    public static void Erst_schauen_dann_bauen()
    {
        int ohne = 0;
        for (int nr = 1; nr <= 8; nr++)
        {
            var (e, b) = Neu(nr); var weg = new Dictionary<int, int>(); int losgebaut = -1;
            while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 30)
            {
                var a = e.Vorschlag(); Ist.Wahr(a.SequenceEqual(e.Vorschlag()), "der Vorschlag würfelt nicht"); bool wussteGenug = b.Grau <= .15; bool offen = e.Da.Any(x => x.Erkundet is not null) || b.Geschaut == 0; if (a.Any(x => x.Was == Tagwerk.WegVorbereiten)) { if (losgebaut < 0) losgebaut = e.TagNr; Ist.Wahr(wussteGenug || !offen, "gebaut wird erst, wenn nichts mehr herauszufinden ist"); }
                e.Tag(); foreach (var x in e.Da) weg[x.Nummer] = x.Erkundet is null ? 0 : weg.GetValueOrDefault(x.Nummer) + 1; Ist.Wahr(weg.Values.All(t => t <= 2), "am dritten Tag sind sie wieder da"); Ist.Wahr(e.Da.Count(x => x.Erkundet is not null) is 0 or 2, "sie gehen zu zweit");
            }
            if (b.Vom == 0) ohne++; Ist.Wahr(b.Geschaut > 0 && b.Vom is 0 or >= 2, $"Lauf {nr}: Fernglas {b.Geschaut}, vom Aussichtsplatz {b.Vom}"); Ist.Wahr(losgebaut >= 0, "danach geht es los"); Console.WriteLine($"       Lauf {nr}: am Weg gebaut wird ab Tag {losgebaut}, Fernglas {b.Geschaut} Mal");
            Ist.Wahr(e.Ereignisse.Any(x => x.Kennung == "berg.erkundung_zurueck"), "die Rückkehr wird erzählt");
        }
        Ist.Wahr(ohne <= 3, $"{ohne} Mal war drei Tage lang nichts zu sehen");
    }

    /// <summary>Ist der Weg zu gefährlich, schaut einer höchstens 14 Tage zu, immer derselbe, bis nichts Neues mehr kommt (P221).</summary>
    [Pruefung]
    public static void Hoechstens_vierzehn_Tage()
    {
        var (e, b) = Neu(3); b.Grau = b.NachErkundung = .1; b.Gefaehrlich = true; while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 60) e.Tag();
        int m = b.Tage.Values.DefaultIfEmpty(0).Max(); Ist.Wahr(m is > 2 and <= 14, $"{m} Tage zugeschaut"); var (f, c) = Neu(4, spieler: 3); var ich = f.Da.First(x => x.M.Spieler); c.Grau = .1; Gleich(14, f.ZuschauenBis);
        while (f.Berg.Wetter(f.Heute) != Phase.Gut) f.Tag(); Gleich(Lagergrund.Geht, f.KannHeute(ich.Nummer, Tagwerk.Zuschauen)); c.Tage[(ich.Nummer, ich.Wo)] = 14; Gleich(Lagergrund.NichtsNeues, f.KannHeute(ich.Nummer, Tagwerk.Zuschauen)); Gleich(Lagergrund.NichtsNeues, f.KannHeute(ich.Nummer, Tagwerk.Erkunden));
        Console.WriteLine($"       zugeschaut {m} Tage, Ende {e.Stand} an Tag {e.TagNr}");
    }

    /// <summary>Der Spieler geht selbst auf Erkundung, einer kommt mit, und nach dem Laden sind sie noch unterwegs.</summary>
    [Pruefung]
    public static void Der_Spieler_erkundet()
    {
        var (e, b) = Neu(5, spieler: 2); var ich = e.Da.First(x => x.M.Spieler); b.NachFernglas = .8; while (e.KannHeute(ich.Nummer, Tagwerk.Erkunden) != Lagergrund.Geht) e.Tag(); double hoch = ich.M.Koerper.Anpassung;
        var a = e.Vorschlag().Where(x => x.Was != Tagwerk.Erkunden).Select(x => x.Wer == ich.Nummer ? new Tagesauftrag(ich.Nummer, Tagwerk.Erkunden, 0, 0, Frei: true) : x).ToArray(); e.Tag(a); Ist.Wahr(ich.Erkundet is { Dort: true }, "er ist unterwegs"); Gleich(2, e.Da.Count(x => x.Erkundet is not null)); Gleich(Lagergrund.Unterwegs, e.KannHeute(ich.Nummer, Tagwerk.Reden));
        var o = e.Speichern(_ => new System.Text.Json.Nodes.JsonObject()); var l = o["leute"]!.AsArray().Count(x => x!["erkundet"] is not null); Ist.Gleich(2, l, "im Spielstand"); int t = 1; while (ich.Erkundet is not null) { e.Tag(); t++; } Ist.Wahr(t <= Expedition.ErkundenBis, $"{t} Tage"); Ist.Wahr(ich.M.Koerper.Anpassung > hoch, "die Höhe zählt zum Anpassen");
    }

    /// <summary>Alle zwei Wochen rechnet der Leiter nach (P342). Reicht es nicht, ist Schluss oder es gibt ein kleineres Ziel. Leitet der Spieler, hält „Weiter“ an, und er entscheidet.</summary>
    [Pruefung]
    public static void Alle_zwei_Wochen_nachrechnen()
    {
        int zu = 0; for (int nr = 1; nr <= 10; nr++) { var e = ExpeditionTests.Neu(nr, 4, 0, koennen: 8); while (e.Stand == Expeditionsstand.Laeuft) e.Tag(); if (e.Stand == Expeditionsstand.ZeitReichtNicht) { zu++; Ist.Gleich(0, e.Nachgerechnet!.Value.Tag % 14, "nur alle zwei Wochen"); Ist.Wahr(e.Nachgerechnet is { Reicht: false }, "er hat es ausgerechnet"); } }
        Ist.Wahr(zu >= 5, $"zu viert am Everest merken es {zu} von 10"); var ziel = new Zweitesziel("Kleiner Gipfel", 5, new[] { 1, 5 }, 2, new[] { 1, 2 }); Expedition k; int saat = 0; do { k = ExpeditionTests.Neu(++saat, 4, 0, koennen: 8); k.KleineresZiel = _ => ziel; while (k.Stand == Expeditionsstand.Laeuft) k.Tag(); } while (saat < 8 && k.Stand != Expeditionsstand.KleineresZiel);
        Gleich(Expeditionsstand.KleineresZiel, k.Stand); Ist.Wahr(ReferenceEquals(ziel, k.Neuesziel) && k.Ereignisse.Any(x => x.Kennung == "berg.anderes_ziel"), "das neue Ziel steht fest");
        for (int nr = 1; nr <= 10; nr++) { var s = ExpeditionTests.Neu(nr, 4, 0, koennen: 8, spieler: 1); if (!s.Chef.M.Spieler) throw new PruefungFehlt("der Spieler leitet"); while (s.Stand == Expeditionsstand.Laeuft && s.TagNr < 60) { var (g, _) = s.Weiter(true); if (!g.Contains(Haltegrund.ZeitReichtNicht)) continue; Ist.Gleich(Expeditionsstand.Laeuft, s.Stand, "er entscheidet selbst"); s.GibAuf(null); while (s.ZiehtAb) s.Tag(); Gleich(Expeditionsstand.ZeitReichtNicht, s.Stand); return; } }
        throw new PruefungFehlt("der Spieler wurde nie gefragt");
    }

    // ---- Auf einer Tour, echte Karte -------------------------------------------------------------------------------------------------------------------

    private static readonly DateOnly Tag = new(1966, 7, 10);
    private static Spielkern Am(long saat = 1) { var k = KletterHilfe.Neu(saat); if (!k.Betrete(Ort.Eiger).Ok) throw new InvalidOperationException("Gegend"); k.BaueWelt(1966, saat); return k; }
    private static List<Mitglied> Leute(Spielkern k, Route r, int zahl, int spieler = -1)
    {
        var l = new List<Mitglied>(); foreach (var kl in k.Zufallsteam(r.Id, zahl, 1966, Vorlagenstufe.SehrGut)) { k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, Tag, 2300); var m = Mitglied.Von(k.Geher(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6), k.Eigenschaften, k.Welt); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = l.Count == spieler, Rationen = 3 }); }
        return l;
    }
    private static Berggruppe Gruppe(Spielkern k, Weg auf, Weg ab, List<Mitglied> leute) { var g = new Berggruppe { Auf = auf, Ab = ab, Beginn = Tag.ToDateTime(new TimeOnly(4, 0)), Zelt = true }; g.Leute.AddRange(leute); return g; }

    /// <summary>Vor dem Losgehen: Fernglas und Zuschauen kosten Tage, das Gesehene steht auf der eigenen Karte, und nach 14 Tagen bringt es nichts mehr.</summary>
    [Pruefung("test")]
    public static void Auf_einer_Tour()
    {
        using var k = Am(); var g = k.Gelaende!; var r = g.Routen.First(x => x.Name.Contains("Westflanke") || x.Name.Contains("West Flank")); var leute = Leute(k, r, 2, 0); var t = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = Tag, BeginnUhr = 4, Ausgangspunkt = r.Felder[0] });
        var gr = Gruppe(k, Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht), Weg.Auf(g, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), leute); t.Beginne(gr); var karte = leute[0].Karte!; int vorher = Bekannt(karte), feld = gr.Feld;
        Gleich(Spaehgrund.Geht, t.KannSpaehen(gr)); int klar = 0, tage = 0; while (klar == 0 && tage < 10) { var (n, c) = t.Spaehe(gr); tage += n; klar += c; } Ist.Wahr(klar > 0, "einmal ist es klar"); int nachher = Bekannt(karte); Ist.Wahr(nachher > vorher, $"{vorher} auf {nachher} Felder"); Gleich(DateOnly.FromDateTime(gr.Jetzt), Tag.AddDays(tage)); Ist.Wahr(leute.All(l => l.Rationen == 3), "unten isst er nicht aus dem Rucksack");
        var (n2, _) = t.Spaehe(gr, Spaehart.Zuschauen, 40); Ist.Wahr(karte.Zugeschaut(feld) <= 14 && n2 <= 14, $"{n2} Tage, davon zählen {karte.Zugeschaut(feld)}"); for (int i = 0; i < 5 && t.KannSpaehen(gr, Spaehart.Zuschauen) == Spaehgrund.Geht; i++) t.Spaehe(gr, Spaehart.Zuschauen, 14); Gleich(14, karte.Zugeschaut(feld)); Gleich(Spaehgrund.NichtsNeues, t.KannSpaehen(gr, Spaehart.Zuschauen));
        // Mitten in der Wand, ohne Platz zum Schlafen oder ohne Essen, bleibt keiner tagelang
        foreach (var l in leute) l.Rationen = 1; bool gefragt = false; for (int i = 0; i < 4000 && !t.Fertig; i++) { if (t.Frage is { } q) t.Antworte(q.Rat.Nr); else t.Schritt(); if (!t.Fertig && gr.Stelle > 0) { gefragt = true; Ist.Wahr(t.KannSpaehen(gr) is Spaehgrund.KeinEssen or Spaehgrund.NichtUnterwegs, "ohne Essen geht es weiter"); break; } } Ist.Wahr(gefragt, "sie sind losgegangen");
        Console.WriteLine($"       bekannt {vorher}, nach {tage} Tagen mit Fernglas {nachher}, zugeschaut {karte.Zugeschaut(feld)} Tage");
    }
    private static int Bekannt(EigeneKarte k) { int n = 0; for (int f = 0; f < k.Berg.N; f++) if (!k.Grau(f)) n++; return n; }

    /// <summary>Eine Linie, die kaum einer kennt: Aussichtsplätze, die Tour dorthin mit einem Tag Schauen, erzählen, und eine Gruppe ohne den Spieler erkundet von selbst.</summary>
    [Pruefung("test")]
    public static void Erkunden_und_erzaehlen()
    {
        using var k = Am(2); var g = k.Gelaende!; var nord = g.Routen.Where(x => !k.Welt!.Jahr.Kennt(x.Nr)).OrderByDescending(x => x.Felder.Length).First(); var linie = Linie.Aus(nord); var leute = Leute(k, g.Routen[0], 2); var ich = leute[0]; int grau = linie.Unbekannte(ich.Karte!); Ist.Wahr(grau > 0, "die Linie ist noch unbekannt");
        var platz = k.Aussicht(ich, linie, linie.Start, Tag); Console.WriteLine($"       {nord.Name}: {grau} von {linie.Anzahl} Feldern unbekannt, " + string.Join(", ", platz.Select(p => $"{g.Z[p.Feld]:0} m sieht {p.Sieht} in {p.Tage} Tagen"))); Ist.Wahr(platz.Count > 0 && platz.All(p => p.Tage <= 3), "höchstens drei Tage");
        var t = k.BeginneErkundung(leute, platz[0], linie.Start, Tag.ToDateTime(new TimeOnly(6, 0)))!; t.Laufe(); var gr = t.Gruppen[0]; Ist.Wahr(t.Fertig && gr.WarOben, $"sie waren dort: {gr.Stand}"); int danach = linie.Unbekannte(ich.Karte!); bool klar = t.Ereignisse.Any(x => x.Kennung == "berg.fernglas"); Ist.Wahr(!klar || danach < grau, $"danach noch {danach}"); Ist.Wahr((gr.Jetzt - gr.Beginn).TotalDays >= .9, "sie schauen einen Tag");
        // Erzählt ist eine Stufe schlechter
        var neu = Leute(k, g.Routen[0], 2)[1]; int f = Enumerable.Range(0, g.N).First(x => ich.Karte!.Schwierigkeit(x) == Wissensstufe.ZiemlichSicher && neu.Karte!.Grau(x)); k.Beziehungen.Setze(ich.Nummer, neu.Nummer, 90, 90); var wer = k.Mitglied(ich.Nummer, ich.Geher.Ausstattung); var viel = k.Erzaehle(new Mitglied(wer.Geher, wer.Wesen) { Blick = wer.Blick, Karte = ich.Karte, Vertraut = wer.Vertraut, Mag = wer.Mag }, neu, Tag.ToDateTime(new TimeOnly(20, 0)));
        Console.WriteLine($"       danach noch {danach} unbekannt nach {(gr.Jetzt - gr.Beginn).TotalDays:0.0} Tagen, er erzählt {viel}"); Gleich(viel == Erzaehlt.Alles ? Wissensstufe.Unsicher : Wissensstufe.Grau, neu.Karte!.Schwierigkeit(f)); k.BeendeTour();
        // Andere Kletterer tun es von selbst
        var andere = Leute(k, g.Routen[0], 2); var t2 = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = Tag, BeginnUhr = 4, Ausgangspunkt = linie.Start }); var g2 = Gruppe(k, linie.Weg(g, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht), linie.Weg(g, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), andere); int davor = linie.Unbekannte(andere[0].Karte!); t2.Beginne(g2);
        int jetzt = andere.Min(a => linie.Unbekannte(a.Karte!)); Ist.Wahr(jetzt < davor, $"{davor} auf {jetzt}"); double n = (g2.Jetzt - g2.Beginn).TotalDays; Ist.Wahr(n is >= .5 and <= 7, $"{n:0.0} Tage"); Console.WriteLine($"       andere: {davor} auf {jetzt} unbekannt, {n:0.0} Tage später gehen sie los");
    }
}
