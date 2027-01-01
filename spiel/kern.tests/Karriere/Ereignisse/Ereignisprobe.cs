using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>Sammelt, was der Spieler zuhause erfährt: jede Frage mit ihren Antworten, jede Zeile im Tagebuch, die Post, die Zeitung, den Rückblick und die Gründe zum Anhalten.</summary>
public sealed class Mitschrift
{
    public sealed class Eintrag { public string Weg = ""; public int Zahl; public SortedSet<string> Werte { get; } = new(StringComparer.Ordinal); public SortedDictionary<string, int> Antworten { get; } = new(StringComparer.Ordinal); public SortedSet<int> Karrieren { get; } = new(); }
    public SortedDictionary<string, Eintrag> Alles { get; } = new(StringComparer.Ordinal);
    public int Karriere;
    private readonly HashSet<object> _schon = new(ReferenceEqualityComparer.Instance); private Karrierewelt _k = null!;

    public void Horche(Karrierewelt k)
    {
        _k = k; k.Verteiler.Hoere<PostDa>("pruefung", m => { if (k.Ruhm.Post.FirstOrDefault(p => p.Nr == m.Nr) is { } p) Nimm("post", p.Text); });
        k.Verteiler.Hoere<ZeitungDa>("pruefung", m => { foreach (var x in k.Ruhm.Zeitung.Last(z => z.Jahr == m.Jahr && z.Monat == m.Monat).Meldungen) Nimm("zeitung", x.Text); });
    }
    public Eintrag Nimm(string weg, TextRef t)
    {
        if (!Alles.TryGetValue(t.Schluessel, out var e)) Alles[t.Schluessel] = e = new Eintrag { Weg = weg }; e.Zahl++; e.Karrieren.Add(Karriere); foreach (string w in t.Werte.Keys) e.Werte.Add(w); return e;
    }
    /// <summary>Nach jedem Tag: Was ist dazugekommen?</summary>
    public void Schau(IReadOnlyList<Halt>? halte = null)
    {
        var ab = _k.Heute.AddDays(-2); foreach (var z in _k.Beziehungen.Tagebuch.Reverse().TakeWhile(z => z.Tag >= ab)) if (_schon.Add(z)) Nimm("tagebuch", z.Text);
        foreach (var z in _k.Rueckblick.Zeilen) Nimm("rueckblick", z.Text); if (_k.Rueckblick.Zeilen.Count > 0) _k.Rueckblick.Gelesen(); if (_schon.Count > 4000) _schon.Clear();
        foreach (var h in halte ?? Array.Empty<Halt>()) if (h.Text is { } t && !_k.Fragen.Offen.Any(f => ReferenceEquals(f.Text, t))) Nimm("halt", t);
    }
    /// <summary>Wer hier alles einmal durchprobiert, hat nie lange einen Partner. Deshalb sagt er meistens, was seine Figur sagen würde.</summary>
    private static readonly HashSet<string> Haengt = new() { "beziehungen/paar", "beziehungen/wiedersehen", "beziehungen/trennung", "beziehungen/zusammenziehen", "beziehungen/antrag", "beziehungen/umzug" };
    /// <summary>Beantwortet eine Frage mit der Antwort, die bisher am seltensten kam. Kam jede schon zweimal, sagt er, was seine Figur sagen würde.</summary>
    public void Beantworte(Karrierefrage f, Random z)
    {
        var e = Nimm("frage", f.Text); foreach (var a in f.Antworten) e.Antworten.TryAdd(a.Schluessel, 0); int wahl = Enumerable.Range(0, f.Antworten.Count).OrderBy(i => e.Antworten[f.Antworten[i].Schluessel]).ThenBy(_ => z.Next()).First(); if (Karriere > 0 && Karriere != 4 && e.Antworten[f.Antworten[wahl].Schluessel] >= 2 || Haengt.Contains(f.Art) && z.Next(4) > 0) wahl = f.Vorschlag; e.Antworten[f.Antworten[wahl].Schluessel]++; _k.Fragen.Beantworte(f.Nr, wahl);
    }
    public JsonObject Als() { var o = new JsonObject(); foreach (var (k, e) in Alles) o[k] = new JsonObject { ["weg"] = e.Weg, ["zahl"] = e.Zahl, ["karrieren"] = e.Karrieren.Count, ["werte"] = new JsonArray(e.Werte.Select(x => (JsonNode?)x).ToArray()), ["antworten"] = new JsonObject(e.Antworten.Select(a => KeyValuePair.Create(a.Key, (JsonNode?)a.Value))) }; return o; }
}

/// <summary>Zehn Karrieren über dreißig Jahre (ereignisse --saat 1 --jahre 30 --leute 300 --nach datei). Ein Testspieler drückt die Knöpfe, die es zuhause gibt, und gibt reihum jede Antwort.</summary>
public static class Ereignisprobe
{
    public static void Lauf(int saat, int jahre, int leute, string nach, TextWriter aus, string proben = "")
    {
        _proben = proben; _aus = aus; var m = new Mitschrift { Karriere = saat }; var z = new Random(saat); var uhr = System.Diagnostics.Stopwatch.StartNew(); int figuren = 1; var k = Anfang(saat, leute); Richte(k, z); m.Horche(k); var ende = new DateOnly(1963 + jahre, 1, 1); int jahr = 1963; Speichere();
        while (k.Heute < ende) try { Tag(); } catch (Exception e) when (e is not PruefungFehlt) { aus.WriteLine($"{k.Heute}: " + e); throw; }
        void Tag()
        {
            if (Star > 0 && k.SpielerLebt) { var n = Innen.Rufe(k.Ruhm, "Aktuell", k.Spieler)!; foreach (string f in new[] { "Ruhm", "Ruhmeswerk" }) Innen.Setze(n, f, Star / 5.0); foreach (string f in new[] { "Ansehen", "Lebenswerk" }) Innen.Setze(n, f, (double)Star); }
            var v = k.Weiter(1); m.Schau(v.Halte);
            if (!k.SpielerLebt) { if (k.Heute < ende) { k = Weiterspielen.MitNeuem(k.Kern, NeuerKletterer.Gewuerfelt(k.Kern.Anlage, k.Kern.Kartei, k.Kern.Wuerfel, k.Heute.Year).Fertig(k.Kern.Kartei, k.Kern.Wuerfel)); Richte(k, z); m.Horche(k); figuren++; } return; }
            foreach (var f in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(f.Nr) is not null) { Pruefe(k, f); if (Star > 0 && f.Art is "geld/vertrag" or "geld/verlaengern" or "geld/auftritt") { k.Fragen.Beantworte(f.Nr, 0); continue; } m.Beantworte(f, z); }
            if (k.SpielerLebt && k.Lage == Lebenslage.Zuhause && z.Next(10) == 0) Druecke(k, z); m.Schau();
            if (k.Heute.Year != jahr) { jahr = k.Heute.Year; Speichere(); aus.WriteLine($"{jahr}: {uhr.Elapsed.TotalSeconds:0} s, Figur {figuren}, {k.Bestand.Alter(k.Spieler)} Jahre, Konto {k.Geld.Konto(k.Spieler)}, {m.Alles.Count} Texte, {Firmenstand(k)}"); aus.Flush(); }
        }
        Speichere(); return; void Speichere() { if (nach.Length > 0) File.WriteAllText(nach, m.Als().ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })); }
    }
    /// <summary>So viel Ansehen hat der Spieler immer, 0 heißt, so viel er sich verdient. Damit lässt sich ein ganzes Leben als Star ansehen. Verträge mit Firmen nimmt er an und hält er ein.</summary>
    internal static int Star = int.TryParse(Environment.GetEnvironmentVariable("MM_STAR"), out int star) ? star : 0;
    /// <summary>Wie bekannt der Spieler ist, bei welcher Firma er steht und was die zählen, die gerade eine haben.</summary>
    private static string Firmenstand(Karrierewelt k)
    {
        if (!k.SpielerLebt) return "tot"; int ich = k.Spieler; string Hat(int w) => string.Join("+", k.Geld.Vertraege(w).Where(v => v.Art == Geberart.Firma).Select(v => $"{v.Geber} bis {v.Bis?.Year}")); bool Passt(string id) => (bool)Innen.Rufe(k.Geld, "PasstZurFirma", ich, ((Kern.Karriere.Geld.Geldthema)k.Geld).R.Geber.Single(g => g.Id == id))!; var drin = k.Bestand.Lebende.Where(p => p.Nummer != ich && Hat(p.Nummer).Length > 0).Select(p => $"{k.Ruhm.Ansehen(p.Nummer):0}/{k.Ruhm.Ruhm(p.Nummer):0} {Hat(p.Nummer)}");
        return $"Ansehen {k.Ruhm.Ansehen(ich):0}, Ruhm {k.Ruhm.Ruhm(ich):0}, Platz {1 + k.Bestand.Lebende.Count(p => k.Ruhm.Ansehen(p.Nummer) > k.Ruhm.Ansehen(ich))}, Firma [{Hat(ich)}]{(Passt("firma_04") ? "" : " war nie in Schnee und Eis")}, andere [{string.Join("; ", drin)}]";
    }
    /// <summary>Zehn verschiedene Leben: ein gewöhnliches, gerade 18 mit Abitur, 17 in der Lehre, ein Profi im Zelt, verheiratet und häuslich, eine Frau mit Mann, ein Star, ein Leiter mit Schützling, ein Paar von Kletterern, jemand mit 45.</summary>
    internal static Karrierewelt Anfang(int saat, int leute)
    {
        var kern = KletterHilfe.Neu(saat); var x = kern.NeuerKletterer().Fertig(kern.Kartei, kern.Wuerfel); void Alter(int j) => x.Geburtstag = new DateOnly(1962 - j, 3, 15); void Ort(string land, string ort) => (x.Land, x.Heimat) = (land, ort);
        switch ((saat - 1) % 10) { case 1: Alter(18); Ort("GERMAN", "München"); break; case 2: Alter(17); Ort("GERMAN", "München"); break; case 3: Alter(24); Ort("AMERICAN", "Denver"); break; case 4: Alter(27); Ort("GERMAN", "München"); x.Frau = false; break; case 5: Alter(26); Ort("AUSTRIAN", "Innsbruck"); x.Frau = true; break; case 6: Alter(30); break; case 7: Alter(33); break; case 8: Alter(25); Ort("GERMAN", "Garmisch"); break; case 9: Alter(45); break; }
        var k = kern.BeginneKarriere(new Karriereangaben(leute, x.Nummer, saat, WeiterspielenTests.MitFragen)); int ich = k.Spieler; var g = (Kern.Karriere.Geld.Geldthema)k.Geld; int Einer(bool frau, bool klettert, int alter) => k.Bestand.Lebende.Where(p => p.Nummer != ich && p.Kletterer.Frau == frau && p.Art == Personenart.Kletterer && !k.Beziehungen.HatPartner(p.Nummer)).OrderBy(p => Math.Abs(k.Bestand.Alter(p.Nummer) - alter)).First().Nummer;
        void Zusammen(bool klettert) { int p = Einer(!x.Frau, klettert, k.Bestand.Alter(ich)); if (!klettert) k.Bestand.Wechsle(p, Personenart.Angehoeriger); k.Paar(ich, p); k.Setze(p, ich, 80, 90); k.Setze(ich, p, 80, 90); }
        switch ((saat - 1) % 10)
        {
            case 1: g.BeginneMit(ich, Kern.Karriere.Geld.Berufe.Student, 300); break; case 2: g.BeginneMit(ich, Kern.Karriere.Geld.Berufe.Lehre, 300); break;
            case 3: g.BeginneMit(ich, Kern.Karriere.Geld.Berufe.Profi, 4000); k.Geld.MieteWohnung(ich, Wohnung.Camping); Zusammen(false); break; case 4: g.BeginneMit(ich, "ENGINEER", 9000); Zusammen(false); break; case 5: g.BeginneMit(ich, "TEACHER", 5000); Zusammen(false); break;
            case 6: g.BeginneMit(ich, Kern.Karriere.Geld.Berufe.Profi, 20000); { var n = Innen.Rufe(k.Ruhm, "Aktuell", ich)!; foreach (string f in new[] { "Ruhm", "Ruhmeswerk" }) Innen.Setze(n, f, 1500.0); foreach (string f in new[] { "Ansehen", "Lebenswerk" }) Innen.Setze(n, f, 2500.0); } break;
            case 7: g.BeginneMit(ich, "WEALTHY", 80000); foreach (int s in Enumerable.Range(0, 2).Select(i => Einer(i == 0, true, 20)).Distinct()) { k.Setze(ich, s, 80, 85); k.Setze(s, ich, 80, 85); Innen.Tue(k, k.Beziehungen, "Nimm", ich, s); } break; case 8: g.BeginneMit(ich, "TRADESPERSON", 9000); Zusammen(true); break;
        }
        return k;
    }
    /// <summary>Jung, gut genug für große Berge, und jede dritte Figur hat Geld.</summary>
    private static void Richte(Karrierewelt k, Random z) { var x = k.Bestand[k.Spieler].Kletterer; for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)Math.Max(x.Koennen[i], 4 + z.Next(4)); if (z.Next(3) == 0) k.Geld.Bekomme(k.Spieler, 30000, Einnahme.Sonstiges); Woche(k, z); }
    private static readonly string[] Tut = { "training", "klettergarten", "freunde", "familie", "erholung", "schreiben", "vortrag", "interviews", "treffen", "arbeit" };
    private static void Woche(Karrierewelt k, Random z) { foreach (var t in Enum.GetValues<DayOfWeek>()) { string was = Tut[z.Next(Tut.Length)]; k.Kalender.SetzeWochentag(t, new Tagesplan(new Kern.Karriere.Tat(was), was == "freunde" ? null : new Kern.Karriere.Tat("freunde"))); }; }

    internal static string _proben = ""; internal static TextWriter _aus = Console.Out;
    /// <summary>
    /// Kommt eine Frage in allen Karrieren zum ersten Mal, wird sie ganz durchprobiert: Die Welt wird mit der offenen Frage gespeichert und je Antwort neu geladen. Jede Antwort muss am Ende etwas anderes bewirken, sofort oder spätestens nach drei Wochen.
    /// Und eine Welt, die mit der offenen Frage zweimal gespeichert und geladen wurde, geht genauso weiter wie die, die nur einmal geladen wurde.
    /// </summary>
    internal static void Pruefe(Karrierewelt k, Karrierefrage f)
    {
        if (_proben.Length == 0) return; string datei = Path.Combine(_proben, f.Text.Schluessel + ".txt"); try { using var neu = new FileStream(datei, FileMode.CreateNew); } catch (IOException) { return; }
        var aus = new List<string>(); string Danach(int wahl, int tage, bool zweimal) { var w = Kopie(k); if (zweimal) w = Kopie(w); w.Fragen.Beantworte(f.Nr, wahl); Ruhig(w, tage); return Weltprobe.Stand(w); }
        var gleich = Enumerable.Range(0, f.Antworten.Count).Select(i => Danach(i, 0, false)).ToArray(); if (gleich.Distinct().Count() < gleich.Length) gleich = Enumerable.Range(0, f.Antworten.Count).Select(i => Danach(i, 21, false)).ToArray();
        for (int i = 0; i < gleich.Length; i++) for (int j = i + 1; j < gleich.Length; j++) if (gleich[i] == gleich[j]) aus.Add($"GLEICH {f.Antworten[i].Schluessel} und {f.Antworten[j].Schluessel} ({f.Angabe}; {string.Join(", ", f.Antworten[i].Werte.Values)} | {string.Join(", ", f.Antworten[j].Werte.Values)})");
        if (Danach(f.Vorschlag, 8, false) != Danach(f.Vorschlag, 8, true)) aus.Add("LADEN geht anders weiter"); File.WriteAllText(datei, aus.Count == 0 ? "gut, " + f.Antworten.Count + " Antworten\n" : string.Join('\n', aus) + "\n"); if (aus.Count > 0) { _aus.WriteLine($"{k.Heute} {f.Text.Schluessel}: " + string.Join(", ", aus)); _aus.Flush(); }
    }
    /// <summary>Eine zweite Welt mit eigenem Kern, die von hier aus weitergeht.</summary>
    public static Karrierewelt Kopie(Karrierewelt k) => Weltprobe.NeuGeladen(Weltprobe.NachDemLaden(k), WeiterspielenTests.MitFragen);
    private static void Ruhig(Karrierewelt w, int tage) { for (int i = 0; i < tage; i++) { w.Weiter(1); foreach (var q in w.Fragen.Offen.ToArray()) if (w.SpielerLebt && w.Fragen.Finde(q.Nr) is not null) w.Fragen.Beantworte(q.Nr, q.Vorschlag); } }
    
    /// <summary>Ein Knopf, wie ihn der Spieler zuhause hätte.</summary>
    public static void Druecke(Karrierewelt k, Random z)
    {
        int ich = k.Spieler; var bekannt = k.Beziehungen.Bekannte(ich); int einer = bekannt.Count > 0 ? bekannt[z.Next(bekannt.Count)] : 0; var h = k.Geld.Haushalt(ich); k.Verteiler.Schritt(() =>
        {
            switch (z.Next(26))
            {
                case 0: Woche(k, z); break;
                case 1: k.Beziehungen.Frage(new[] { Privatfrage.Zusammenziehen, Privatfrage.Heiraten, Privatfrage.WirWollenEinKind }[z.Next(3)]); break;
                case 2: if (z.Next(25) == 0) k.Beziehungen.Frage(Privatfrage.Trennen); else k.Beziehungen.Frage(new[] { Privatfrage.MutterArbeitetWieder, Privatfrage.VaterBleibtZuhause, Privatfrage.MutterBleibtZuhause }[z.Next(3)]); break;
                case 3: case 4: if (einer > 0 && !k.Beziehungen.HatPartner(ich)) k.Beziehungen.FragtNachTreffen(einer); break;
                case 5: k.Beziehungen.FahrtZusammenWeg(k.Heute.AddDays(5 + z.Next(60)), 7 + z.Next(10)); break;
                case 6: if (bekannt.Where(b => !k.Beziehungen.Mentoren(ich).Contains(b)).OrderByDescending(b => k.Leute.Koennen(b, Faehigkeit.Fels)).Skip(z.Next(3)).FirstOrDefault() is > 0 and var bester) k.Beziehungen.FragtMentor(bester); break;
                case 7: k.Beziehungen.NimmtGemeinsamesGeld(ich, (Geldstufe)(1 + z.Next(5)), false, z.Next(2) == 0); break;
                case 8: k.Geld.FragtBank(2000 + z.Next(30000), 3 + z.Next(3) * 2); break;
                case 9: if (z.Next(3) == 0) k.Geld.MieteWohnung(ich, (Wohnung)z.Next(4)); break;
                case 10: k.Geld.KaufeFahrzeug(ich, (Fahrzeug)(1 + z.Next(3))); break;
                case 11: case 12: foreach (var f in k.Fahrten.Von(ich).Where(f => f.Leiter == ich && f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition).ToArray()) foreach (var g in k.Geld.AlleGeber(k.Heute.Year).Where(g => g.Art == Geberart.Stiftung).ToArray()) k.Geld.StelleAntrag(f.Nr, g.Kennung); break;
                case 13: case 14: foreach (var f in k.Fahrten.Von(ich).Where(f => f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition).ToArray()) k.Geld.VerkaufeVorab(ich, f.Nr, (Medium)z.Next(3)); break;
                case 15: if (z.Next(4) == 0) { var orte = k.Kern.Anlage.Namen.Orte(k.Bestand[ich].Kletterer.Land).ToArray(); if (orte.Length > 0) k.Leute.PlaneUmzug(ich, orte[z.Next(orte.Length)]); } break;
                case 16: if (z.Next(3) == 0) k.Geld.WechsleBeruf(ich, new[] { Kern.Karriere.Geld.Berufe.Profi, "MOUNTAIN_GUIDE", "TRADESPERSON", "OFFICE_ADMIN", "TEACHER" }[z.Next(5)]); break;
                case 17: if (einer > 0) k.Beziehungen.FragtNachPlan(ich, einer); break;
                case 18: if (einer > 0 && k.Planung.Ziele(ich).FirstOrDefault(v => v.Berg.Length > 0) is { } v0) k.Beziehungen.FragtNachBerg(ich, einer, v0.Berg, "", z.Next(2) == 0); break;
                case 19: if (einer > 0) k.Beziehungen.Entschuldige(ich, einer); break;
                case 20: for (int i = 1; i < 4; i++) k.Leute.KindMitnehmen(ich, i); break;
                case 21: if (k.Planung.Ziele(ich).FirstOrDefault(v => v.Berg.Length > 0) is { } v1) { if (z.Next(2) == 0) k.Geld.BestelleBuch(ich, v1.Berg); else if (einer > 0) k.Geld.BitteUmBild(ich, einer, v1.Berg, new[] { "nord", "ost", "sued", "west" }[z.Next(4)]); else k.Geld.BestelleBild(ich, v1.Berg, "nord"); } break;
                case 22: if (k.Geld.Bestellbar(ich, z.Next(2) == 0) is { Count: > 0 } l) k.Geld.Kaufe(ich, l[z.Next(l.Count)]); break;
                case 23: foreach (var f in k.Fahrten.Von(ich).Where(f => f.Leiter == ich && f.Stand == Fahrtstand.Geplant).Take(1).ToArray()) if (k.Beziehungen.PartnerNummer(ich) == 0 && z.Next(4) == 0) k.Fahrten.SageAb(f, Platzgrund.Abgesagt); break;
                default: k.Planung.SchlagVor(ich); break;
            }
        });
    }
}
