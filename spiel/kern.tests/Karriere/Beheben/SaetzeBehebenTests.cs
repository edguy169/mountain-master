using System.Collections;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Beziehungen;
using MountainMaster.Kern.Karriere.Ruhm;

using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Ereignisse;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>REDWM 66 bis 81: Jeder Satz, den der Spieler zuhause liest, ist in beiden Sprachen richtig geschrieben.</summary>
public static class SaetzeBehebenTests
{
    private const string Zahlwort = @"(?<![\d.,:])1 ";
    private static readonly (string Was, Regex Wie)[] Deutsch =
    {
        ("Lücke", new(@"\{|\}|\[karriere|OBJ_|@karriere")), ("Datum", new(@"\d{4}-\d\d-\d\d|\d/\d\d/\d{4}")), ("Einzahl", new(Zahlwort + "(Jahre|Jahren|Tage|Tagen|Monate|Monaten|Freunde|Freunden|Wochen|Stunden|Kinder|Kindern|Leute|Leuten|Touren|Plätze|Abende|Abenden|Male|Interviews|Vorträge|Nächte|Personen)\b")),
        ("nichts", new(@"(?<![\d.,])0 M\b")), ("Monat", new(@"\b(January|February|March|June|July|October|December)\b")), ("Komma", new(@"\d\.\d(?!\d\d)")), ("Fürwort", new("hat sein Wort")),
    };
    private static readonly (string Was, Regex Wie)[] Englisch =
    {
        ("Lücke", new(@"\{|\}|\[karriere|OBJ_|@karriere")), ("Datum", new(@"\d{4}-\d\d-\d\d")), ("Einzahl", new(Zahlwort + @"(years|days|months|friends|weeks|hours|children|people|trips|places|evenings|times|interviews|talks|nights)\b", RegexOptions.IgnoreCase)),
        ("nichts", new(@"(?<![\d.,])0 M\b")), ("Monat", new(@"\b(Januar|Februar|März|Mai|Juni|Juli|Oktober|Dezember)\b")), ("Land", new(@"\b(Schweiz|Sowjetunion|Österreich|Deutschland|Italien|Frankreich|Spanien|Polen|Großbritannien|Jugoslawien|Tschechoslowakei|Kaukasus)\b")),
    };

    private sealed class Leser
    {
        private readonly Karrierewelt _k; private readonly HashSet<object> _schon = new(ReferenceEqualityComparer.Instance); public readonly SortedDictionary<string, string> Falsch = new(StringComparer.Ordinal); public int Zahl; public readonly HashSet<string> Schluessel = new();
        /// <summary>In einer Abrechnung oder einer Zeile mit dem Preis ist 0 M eine Auskunft und kein falscher Satz.</summary>
        private static readonly HashSet<string> Aufstellung = new() { "karriere_rueckblick.geld", "karriere_rueckblick.schulden", "karriere_planung.vorschlag_mit", "karriere_planung.vorschlag" };
        public Leser(Karrierewelt k)
        {
            _k = k; k.Verteiler.Hoere<PostDa>("pruefung", m => { if (k.Ruhm.Post.FirstOrDefault(p => p.Nr == m.Nr) is { } p) Lies(p.Text); }); k.Verteiler.Hoere<ZeitungDa>("pruefung", m => { foreach (var x in k.Ruhm.Zeitung.Last(z => z.Jahr == m.Jahr && z.Monat == m.Monat).Meldungen) Lies(x.Text); });
        }
        public void Lies(TextRef t)
        {
            if (t.Schluessel.StartsWith("berg.", StringComparison.Ordinal)) return; Zahl++; Schluessel.Add(t.Schluessel); var x = _k.Kern.Texte; var alt = x.Sprache;
            foreach (var (sprache, regeln) in new[] { ("de", Deutsch), ("en", Englisch) }) { x.WaehleSprache(sprache); string satz = Satz(t); foreach (var (was, wie) in regeln) if (wie.IsMatch(satz) && !(was == "nichts" && Aufstellung.Contains(t.Schluessel))) Falsch.TryAdd(sprache + " " + was + " " + t.Schluessel, satz); } x.WaehleSprache(alt);
        }
        private string Satz(TextRef t) => Ruhmtexte.Satz(_k.Kern.Texte, t);
        public void Tag(Random z)
        {
            var v = _k.Weiter(1); foreach (var h in v.Halte) if (h.Text is { } t) Lies(t); foreach (var f in _k.Fragen.Offen.ToArray()) if (_k.SpielerLebt && _k.Fragen.Finde(f.Nr) is not null) { Lies(f.Text); foreach (var a in f.Antworten) Lies(a); _k.Fragen.Beantworte(f.Nr, z.Next(3) == 0 ? z.Next(f.Antworten.Count) : f.Vorschlag); }
            if (_k.SpielerLebt && _k.Lage == Lebenslage.Zuhause && z.Next(8) == 0) Ereignisprobe.Druecke(_k, z); var ab = _k.Heute.AddDays(-2); foreach (var e in _k.Beziehungen.Tagebuch.Reverse().TakeWhile(e => e.Tag >= ab)) if (_schon.Add(e)) Lies(e.Text); foreach (var r in _k.Rueckblick.Zeilen) Lies(r.Text); if (_k.Rueckblick.Zeilen.Count > 0) _k.Rueckblick.Gelesen();
        }
    }

    /// <summary>Acht Leben, jedes zwei Jahre. Jeder Satz wird auf Deutsch und auf Englisch gelesen, egal, in welcher Sprache er entstand.</summary>
    [Pruefung]
    public static void Jeder_Satz_ist_in_beiden_Sprachen_richtig()
    {
        int jahre = int.TryParse(Environment.GetEnvironmentVariable("MM_JAHRE"), out int j) ? j : 2; var falsch = new SortedDictionary<string, string>(StringComparer.Ordinal); int zahl = 0; var da = new HashSet<string>();
        for (int saat = 1; saat <= 8; saat++) { var k = Ereignisprobe.Anfang(saat, 80); k.Kern.Texte.WaehleSprache(saat % 2 == 0 ? "de" : "en"); var l = new Leser(k); var z = new Random(saat); while (k.SpielerLebt && k.Heute.Year < 1963 + jahre) l.Tag(z); zahl += l.Zahl; da.UnionWith(l.Schluessel); foreach (var (a, b) in l.Falsch) falsch.TryAdd(a, b); }
        Console.WriteLine($"  {zahl} Sätze, {da.Count} verschiedene"); if (jahre > 2) foreach (var (a, b) in falsch) Console.WriteLine("  " + a + ": " + b); Ist.Wahr(falsch.Count == 0, falsch.Count + ": " + string.Join(" / ", falsch.Take(12).Select(x => x.Key + ": " + x.Value)));
    }

    private static string Hole(Karrierewelt k, TextRef t) => Ruhmtexte.Satz(k.Kern.Texte, t);

    [Pruefung]
    public static void Nr24_wer_zuhause_krank_wird_erfaehrt_was_ihm_fehlt()
    {
        foreach (var art in new[] { Zustandsart.Herzinfarkt, Zustandsart.Schlaganfall, Zustandsart.Rippen })
        {
            var k = Griffe.Welt(40); k.Kern.Texte.WaehleSprache("de"); int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Leute.Erkrankt(k.Spieler, art, Stufe.Schwer)); if (!k.SpielerLebt) continue;
            var neu = k.Beziehungen.Tagebuch.Skip(ab).Where(z => z.Text.Schluessel.StartsWith("karriere_leute.krank", StringComparison.Ordinal)).ToArray(); Ist.Wahr(neu.Length > 0, art + " steht nirgends"); string satz = Hole(k, neu[0].Text); Console.WriteLine("  " + satz); Ist.Wahr(Regex.IsMatch(satz, @"\b19\d\d\b"), "bis wann: " + satz);
        }
    }

    [Pruefung]
    public static void Nr52_ein_Kriegsgebiet_klingt_zuhause_gefaehrlich()
    {
        var k = Griffe.Welt(41); int besser = 0, gleich = 0; foreach (var b in k.Regeln.Berge.Alle)
            for (int jahr = 1963; jahr < 2000; jahr++)
            {
                var ab = new DateOnly(jahr, 7, 1); if (k.Zeit.Sicherheit(b.Id, ab) != Unsicherheit.Krieg) continue; DateOnly? ruhig = Enumerable.Range(1963, 37).Select(j => new DateOnly(j, 7, 1)).Cast<DateOnly?>().FirstOrDefault(t => k.Zeit.Sicherheit(b.Id, t!.Value) is not (Unsicherheit.Krieg)); if (ruhig is null) continue;
                int Klingt(DateOnly t) => (int)Rufe(k.Beziehungen, "Klingt", b.Id, "", t, t.AddDays(14), 3)!; if (Klingt(ab) > Klingt(ruhig.Value)) besser++; else gleich++; break;
            }
        Ist.Wahr(besser > 0, $"an {besser} Bergen klingt der Krieg gefährlicher, an {gleich} nicht");
    }

    [Pruefung]
    public static void Nr56_ein_gescheiterter_Versuch_aendert_das_Verhaeltnis()
    {
        var k = Griffe.Welt(42); var l = k.Freie(3); foreach (int a in l) foreach (int b in l) if (a != b) k.Beziehungen.LerntKennen(a, b, Kennenlernort.Tour); var f = k.Fahrt(k.Regeln.Berge.Alle.First(b => b.Hoehe is > 3500 and < 4500 && k.Fern.Routen(b.Id).Any(r => r.Bekannt)).Id, 30, 2, Fahrtart.Tour, l[0], l);
        double V(int a, int b) => k.Beziehungen.Vertrauen(a, b); if (k.Beziehungen.GetType().GetMethod("Gescheitert") is not { } m) throw new PruefungFehlt("ein gescheiterter Versuch ändert nichts"); double zuLeiter = V(l[1], l[0]), unter = V(l[1], l[2]);
        k.Verteiler.Schritt(() => m.Invoke(k.Beziehungen, new object[] { f, Enum.Parse(m.GetParameters()[1].ParameterType, "ZuSpaet") })); Ist.Wahr(V(l[1], l[0]) < zuLeiter, "wer zu spät losgegangen ist, hat es verbockt"); Ist.Gleich(unter, V(l[1], l[2]), "die anderen können nichts dafür");
    }

    [Pruefung]
    public static void Nr66_die_Bank_spricht_vom_Rueckstand()
    {
        var k = Griffe.Welt(43); k.Kern.Texte.WaehleSprache("de"); Ist.Wahr(k.Kern.Texte.Hole("karriere_geld.er_bank_nein_raten", ("offen", 200)).Contains("Rückstand"), "es sind nur die Raten, die fehlen");
    }

    [Pruefung]
    public static void Nr73_ein_Student_kuendigt_nicht()
    {
        var k = Griffe.Welt(44); k.Kern.Texte.WaehleSprache("de"); int w = k.Freie(1)[0]; k.Beziehungen.LerntKennen(k.Spieler, w, Kennenlernort.Tour); k.Setze(k.Spieler, w, 80, 85); k.Setze(w, k.Spieler, 80, 85); Setze(Rufe(k.Beziehungen, "NimmPaar", k.Spieler, w)!, "Stufe", Freundschaft.Freund);
        ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(w, Kern.Karriere.Geld.Berufe.Student, 500); int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Verteiler.Melde(new BerufGewechselt(w, Kern.Karriere.Geld.Berufe.Student, Kern.Karriere.Geld.Berufe.Profi))); var z = k.Beziehungen.Tagebuch.Skip(ab).FirstOrDefault(z => z.Text.Schluessel.Contains("bekannte_profi")); Ist.Wahr(z is not null, "davon hört man");
        string satz = Hole(k, z!.Text); Console.WriteLine("  " + satz); Ist.Wahr(!satz.Contains("gekündigt"), satz);
    }

    [Pruefung]
    public static void Nr76_nach_einem_Unfall_hat_man_es_nicht_selbst_entschieden()
    {
        foreach (bool ich in new[] { true, false })
        {
            var kern = KletterHilfe.Neu(4); var n = KletterHilfe.Neu(7); var probe = n.NeuerKletterer().Fertig(n.Kartei, n.Wuerfel); string region = Kern.Karriere.Leute.Kindheit.Regionen(kern).Keys.First(); var j = kern.BeginneKindheit(new(region, Kern.Karriere.Leute.Kindheit.Regionen(kern)[region][0], "Max", "Muster", KletterHilfe.Neu(7).NeuerKletterer().Aussehen, Talentstufe.Gut, Schwerpunkt.FelsBigWall, probe.Eigenschaften.Select(e => kern.Eigenschaften[e].Code).ToArray(), 3)); while (j.Jetzt is { } jetzt && !(j.Alter is >= 15 and <= 17)) j.Antworte(jetzt.Vorschlag); Rufe(j, "NachEigenerTour", Array.Empty<Kern.Karriere.Fern.Lernstoff>(), 1.0, 2, 1.0, false, ich, false, !ich); Ist.Wahr(!Feld<string>(j, "_folge").Contains("eigene_nicht"), ich ? "man war verletzt" : "der Freund ist tot");
        }
    }

    [Pruefung]
    public static void Nr77_nach_dem_Sprachwechsel_steht_alles_in_der_neuen_Sprache()
    {
        var k = Griffe.Welt(45); var x = k.Kern.Texte; x.WaehleSprache("en"); int ich = k.Spieler; var l = k.Freie(1); k.Beziehungen.LerntKennen(ich, l[0], Kennenlernort.Tour); string ziel = k.Regeln.Berge.Alle.First(b => b.Hoehe > 6500 && k.Fern.Routen(b.Id).Any(r => r.Bekannt)).Id;
        var f = k.Fahrt(ziel, 200, 30, Fahrtart.Expedition, l[0], l[0]); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, ich)); var q = k.Fragen.Offen.First(a => a.Art is "expeditionen/einladung" or "planung/einladung" || a.Text.Schluessel.Contains("einladung") || a.Text.Schluessel.Contains("satz")); string englisch = Hole(k, q.Text); x.WaehleSprache("de"); string deutsch = Hole(k, q.Text); Console.WriteLine("  " + englisch + "\n  " + deutsch);
        Ist.Wahr(englisch != deutsch, "übersetzt"); Ist.Wahr(!Regex.IsMatch(deutsch, @"\b(January|February|March|May|June|July|October|December|and|the|asks|you)\b"), deutsch); foreach (var a in q.Antworten) Ist.Wahr(!Regex.IsMatch(Hole(k, a), @"\b(I|cannot|can't|the|you)\b"), Hole(k, a));
    }

    [Pruefung]
    public static void Nr81_man_erfaehrt_was_einem_vorgeworfen_wird_und_dass_er_es_glaubt()
    {
        foreach (var was in new[] { Trick.PlanVerheimlichen, Trick.FalschesErzaehlen, Trick.GegenDieAbsprache, Trick.OpferBeschuldigen })
        {
            var k = Griffe.Welt(46); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler, mann = k.Freie(1)[0]; k.Beziehungen.LerntKennen(mann, ich, Kennenlernort.Tour); k.Beziehungen.Aendere(mann, ich, 50, 50); string angabe = $"{mann}|{(int)was}|0|1|0|||{k.Heute.DayNumber}"; int ab = k.Merkposten();
            k.Sag("beziehungen/zur_rede", 1, mann, 0, angabe); var neu = k.Beziehungen.Tagebuch.Skip(ab).Select(z => Hole(k, z.Text)).ToArray(); Ist.Wahr(neu.Length > 0, was + ": nach dem Abstreiten kommt keine Antwort"); string frage = Hole(k, TextRef.Von("karriere_beziehungen.frage_zur_rede_" + was.ToString().ToLowerInvariant(), ("wer", "Hans"))); Ist.Wahr(!frage.Contains('[') && !frage.Contains('{'), frage);
        }
    }

    /// <summary>Wer mit dem erwachsenen Kind weiterspielt, verliert dessen Partner, wenn er nur ein Name war. Die Seite sagt es vorher und fragt.</summary>
    [Pruefung]
    public static void Vor_dem_Uebernehmen_steht_da_dass_das_Privatleben_neu_beginnt()
    {
        foreach (bool mitPartner in new[] { true, false })
        {
            var k = Griffe.Welt(47); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler, kind = k.Freie(1)[0]; k.Allein(kind); if (mitPartner) Setze(k.Leben(kind), "Stand", Familienstand.Verheiratet); var l = Feld<IList>(k.Ruhm, "_kinder"); l.Add(Activator.CreateInstance(l.GetType().GetGenericArguments()[0], 1, k.Bestand[kind].Kletterer.Geburtstag.DayNumber, kind)); k.Leute.Stirbt(ich, Todesart.Unfall);
            var s = new LeuteseitenTests.Klicker(k.Kern); s.Oeffne(Karriereseitennamen.Ende); s.Tu("kind", new() { ["nr"] = 1 }); if (!mitPartner) { Ist.Gleich(Karriereseitennamen.Zuhause, s.Seite, "nichts zu verlieren, es geht weiter"); continue; }
            Ist.Gleich(Karriereseitennamen.Ende, s.Seite, "erst die Nachfrage"); string satz = s.Werte["weiter"]!["kind"]!["satz"]!.GetValue<string>(); Console.WriteLine("  " + satz); Ist.Wahr(satz.Contains(k.Bestand[kind].Name) && satz.Contains("Privatleben"), satz);
            s.Tu("doch_nicht"); Ist.Wahr(s.Werte["weiter"]!["kind"] is null && k.Kern.Karrierewelt == k, "abgelehnt"); s.Tu("kind", new() { ["nr"] = 1 }); s.Tu("kind", new() { ["nr"] = 1 }); Ist.Gleich(Karriereseitennamen.Zuhause, s.Seite, "mit Ja geht es weiter"); Ist.Gleich(kind, k.Kern.Karrierewelt!.Spieler, "als das Kind");
        }
    }
}
