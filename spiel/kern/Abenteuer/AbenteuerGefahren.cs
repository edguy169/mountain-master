using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

// Die elf Gefahren, für die das Konzept keine Zahlen nennt (S8.1b, Frage 1). Wie oft etwas kommt, steht in daten/abenteuer.json, was es anrichtet, kommt vom Berg.
public sealed partial class Abenteuer
{
    private Gefahrregeln Gr => U.R.Gefahr;

    /// <summary>So viel verhindert der Beste von ihnen, weil er es vorher merkt. Bei schlechter Sicht die Hälfte (P104).</summary>
    private double Merkt(Abenteuergruppe g, Faehigkeit f, bool schlechteSicht) { double k = 0; foreach (var l in Geher(g)) if (l.Koerper.EntscheidetMit) k = Math.Max(k, l.Koerper.Koennen(f)); return k <= 0 ? 0 : Gr.Vermieden * U.Wissen.Erkennt(k) * (schlechteSicht ? U.Gefahr.SchlechteSicht : 1); }
    private bool Wuerfelt(double je, double km) => je > 0 && _w.Random() < 1 - Math.Exp(-je * km);

    /// <summary>Was auf diesem Stück passiert. Falsch heißt, für heute ist hier Schluss, oder sie stehen vor Wasser und müssen entscheiden.</summary>
    private bool WasPassiert(Abenteuergruppe g, Abschnitt a, double km, Tageswetter w, ref double uhr, ref double uebrig)
    {
        if (km <= 0) return true;
        foreach (var x in a.Gefahren)
        {
            if (Gr.Treffer(x.Art) is { } t) { if (!EinTreffer(g, a, x, t, km, w, ref uhr)) return false; }
            else if (x.Art is "tiere" or "menschen") { if (!Begegnung(g, x, km, w, uhr)) return false; }
            else if (g.AmWasser is null && Gr.Wasser(x.Art) is { } n && FuehrtWasser(g, n) && Wuerfelt(Gefahrregeln.Je(n.Je100Km, x.Stufe) / 100, km))
            {
                // Wer sich zurechtfindet, sucht eine Furt, eine Brücke oder eine feste Stelle
                if (_w.Random() < Gr.GuteStelle / Gr.Vermieden * Merkt(g, Faehigkeit.Orientierung, w.SchlechteSicht)) { double h = Math.Min(uebrig, 1); Koste(g, a, g.Km, g.Km, h, uhr, w); uhr += h; uebrig -= h; g.HeuteStunden += h; if (Neu(g, "abenteuer.furt/" + x.Art)) Melde(g, x.Art == "offenes_wasser" ? "abenteuer.feste_stelle" : "abenteuer.furt", null, null, uhr % 24); }
                else { g.AmWasser = x.Art; g.WasserStufe = x.Stufe; Melde(g, Wasserwort(x.Art), null, null, uhr % 24); return false; }
            }
        }
        return g.Lebende.Any();
    }
    /// <summary>Ein Fluss führt immer Wasser, eine Sturzflut nur an Regentagen und kurz danach (Fund 53).</summary>
    private bool FuehrtWasser(Abenteuergruppe g, Wasserregel n) { for (int i = 0; i < n.RegenTage; i++) if (WetterAn(g, Heute.AddDays(-i)).Schritte.Any(s => s.RegenMm > 0)) return true; return n.RegenTage == 0; }
    private static string Wasserwort(string art) => art switch { "fluesse" or "sturzflut" => "abenteuer.fluss", "wildwasser" => "abenteuer.wildwasser", _ => "abenteuer.rinne" };

    // ---- Was trifft oder rutscht -----------------------------------------------------------------------------------------------------------------------------

    private bool Neuschnee(Abenteuergruppe g) { double cm = 0; for (int i = 0; i < Gr.NeuschneeTage; i++) foreach (var s in Wetter.Am(Heute.AddDays(-i), Karte.Hoehe(g.Km)).Schritte) cm += s.SchneeCm; return cm >= Gr.NeuschneeCm; }
    /// <summary>Wie oft es hier auf einem Kilometer jemanden erwischt, ohne das, was sie vorher merken.</summary>
    private double JeKm(Abenteuergruppe g, Abschnitt a, Abschnittsgefahr x, Trefferregel t, Tageswetter w)
    {
        double je = Gefahrregeln.Je(t.Je10Km, x.Stufe) / 10; if (t.BisGrad is { } grad && w.GradMax > grad) return 0; if (x.Art == "steinschlag" && w.GradMax < 0) return je * U.Gefahr.SteinGefroren;
        if (x.Art == "lawinen") { bool neu = Neuschnee(g); var b = _boden[a.Nr]; if (!neu && !b.Eis && b.Schnee == Schneestufe.Keiner) return 0; if (neu) je *= Gr.NeuschneeMal; } return je;
    }

    private bool EinTreffer(Abenteuergruppe g, Abschnitt a, Abschnittsgefahr x, Trefferregel t, double km, Tageswetter w, ref double uhr)
    {
        double je = JeKm(g, a, x, t, w), merkt = Merkt(g, Faehigkeit.Risiko, w.SchlechteSicht); if (je <= 0) return true; var da = Geher(g).ToArray(); if (da.Length == 0) return true;
        if (!Wuerfelt(je * (1 - merkt), km))
        {
            // Meistens geht es gut. Entweder sieht es einer vorher, oder es kommt etwas herunter und trifft niemanden
            if (Wuerfelt(je * Gr.BeinaheMal, km) && Neu(g, x.Art)) { var kluger = da.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Risiko))!; bool sieht = _w.Random() < merkt; switch (x.Art) { case "steil": Melde(g, "abenteuer.steil", null, null, uhr % 24); break; case "eis_am_weg": Melde(g, "abenteuer.eis_am_weg", null, null, uhr % 24); break; default: var (voraus, daneben) = x.Art switch { "lawinen" => ("berg.lawinenhang_voraus", "berg.lawine"), "steinschlag" => ("berg.steinschlag_voraus", "berg.steinschlag"), _ => ("berg.serac_voraus", "berg.eisschlag") }; if (sieht) Melde(g, voraus, new[] { kluger.Nummer }, null, uhr % 24); else Melde(g, daneben, null, null, uhr % 24); break; } }
            return true;
        }
        if (x.Art == "lawinen") uhr += Lawine(g, da, uhr);
        else
        {
            var m = da[(int)(_w.Random() * da.Length)]; var (tot, schwer, leicht) = t.Folge is { } f ? (f[0], f[1], f[2]) : x.Art == "steinschlag" ? U.Treffer.Stein() : U.Treffer.Serac(0); var folge = Kern.Gefahren.Treffer.Wirf(tot, schwer, leicht, _w);
            Trifft(g, m, x.Art switch { "steinschlag" => Unfallursache.Steinschlag, "eisbruch" => Unfallursache.Eisschlag, _ => Unfallursache.Sturz }, folge, uhr, x.Art switch { "steinschlag" => "berg.stein_trifft", "eisbruch" => "berg.eis_trifft", "steil" => "abenteuer.abgerutscht", _ => "abenteuer.ausgerutscht" });
        }
        return g.Lebende.Any() && g.Lebende.All(KannGehen);
    }

    private void Trifft(Abenteuergruppe g, Mitglied m, Unfallursache ursache, Unfallfolge folge, double uhr, string ereignis, object[]? werte = null)
    {
        Melde(g, ereignis, new[] { m.Nummer }, werte, uhr % 24).Mit(("folge", folge)); if (folge == Unfallfolge.Heil) return; U.K.Verunglueckt(m.Koerper, new Unfall(ursache, folge, 0, false, uhr % 24), _w, Meldungen); if (!m.Lebt) { Gestorben(g, m, uhr); return; } Verletzt(g, m, folge >= Unfallfolge.Schwer ? 3 : 1, uhr);
    }

    /// <summary>Eine Lawine erfasst einige von ihnen. Verschüttet, ausgraben und überleben wie am Berg (P72, P101). Gibt, wie viele Stunden das Graben dauert.</summary>
    private double Lawine(Abenteuergruppe g, Mitglied[] da, double uhr)
    {
        var wen = da.Where(_ => _w.Random() < Gr.LawineJeden).ToList(); if (wen.Count == 0) wen.Add(da[(int)(_w.Random() * da.Length)]); var folge = wen.Select(m => (M: m, L: U.Treffer.WirfLawine(false, _w))).ToArray(); var helfer = da.Where(m => folge.All(x => x.M != m || x.L.Lage <= Verschuettung.Teilweise && x.L.Folge < Unfallfolge.Schwer)).ToList(); double minuten = 0;
        foreach (var (m, l) in folge.OrderBy(x => x.L.Lage))
        {
            var f = l.Folge; Mitglied? retter = null; bool begraben = l.Lage >= Verschuettung.Flach && f != Unfallfolge.Tot; Melde(g, "berg.lawine_trifft", new[] { m.Nummer }, null, uhr % 24).Mit(("lage", l.Lage), ("folge", l.Folge), ("verschuettete", folge.Count(x => x.L.Lage >= Verschuettung.Flach)));
            if (begraben) { Melde(g, "berg.verschuettet", new[] { m.Nummer }, null, uhr % 24).Mit(("lage", l.Lage)); if (_w.Random() >= U.Treffer.Ueberlebt(l.Lage, helfer.Count, null, minuten)) f = Unfallfolge.Tot; if (helfer.Count > 0) { minuten += U.Gefahr.Graben(null, helfer.Count, l.Lage == Verschuettung.Tief); retter = helfer.MaxBy(h => h.Koerper.Koennen(Faehigkeit.Ueberleben)); } }
            if (f > Unfallfolge.Heil) U.K.Verunglueckt(m.Koerper, new Unfall(Unfallursache.Lawine, f, 0, false, uhr % 24, Lage: l.Lage, Retter: retter?.Nummer), _w, Meldungen); if (!m.Lebt) { Gestorben(g, m, uhr); continue; }
            if (begraben && retter is not null) { Melde(g, "berg.ausgegraben", new[] { retter.Nummer, m.Nummer }, null, uhr % 24).Mit(("minuten", Math.Max(1, (int)Math.Round(minuten))), ("folge", f), ("verletzung", Bergtour.Schlimmstes(m)), ("kann", m.Koerper.Gehen.Kann)); Trage(retter.Nummer, m.Nummer, Folgeart.Geholfen, 1); } Verletzt(g, m, f >= Unfallfolge.Schwer ? 3 : f == Unfallfolge.Leicht ? 1 : 0, uhr);
        }
        return minuten / 60;
    }

    // ---- Tiere und Menschen -------------------------------------------------------------------------------------------------------------------------------------

    private bool Begegnung(Abenteuergruppe g, Abschnittsgefahr x, double km, Tageswetter w, double uhr)
    {
        bool tier = x.Art == "tiere"; var r = tier ? Gr.Tiere : Gr.Menschen; if (!Wuerfelt(Gefahrregeln.Je(r.Je100Km, x.Stufe) / 100, km)) return true; string wer = Gr.Wer(x.Text); var da = Geher(g).ToArray(); if (da.Length == 0) return true;
        if (Gr.Harmlos(wer) || _w.Random() >= r.Ernst * (1 - Merkt(g, Faehigkeit.Ueberleben, w.SchlechteSicht))) { if (wer == Raeuber) g.Zuletzt[Raeuber] = Heute.DayNumber; if (Neu(g, x.Art)) Melde(g, tier ? "abenteuer.tier" : "abenteuer.menschen", null, new object[] { wer }, uhr % 24); return true; }
        var m = da[(int)(_w.Random() * da.Length)]; var folge = Kern.Gefahren.Treffer.Wirf(r.Folge[0], r.Folge[1], r.Folge[2], _w); if (tier) { Trifft(g, m, Unfallursache.Angriff, folge, uhr, "abenteuer.tier_greift_an", new object[] { wer }); return g.Lebende.Any() && g.Lebende.All(KannGehen); }
        // Sie nehmen einen Teil von allem, was etwas wert ist
        Melde(g, "abenteuer.ueberfall", null, new object[] { wer }, uhr % 24); g.Rationen *= 1 - r.Nehmen; g.Wasser *= 1 - r.Nehmen; g.Medizin = (int)Math.Round(g.Medizin * (1 - r.Nehmen)); g.Kamele -= (int)Math.Round(g.Kamele * r.Nehmen); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung); if (_w.Random() < r.Verletzt) Trifft(g, m, Unfallursache.Angriff, folge, uhr, "abenteuer.angegriffen"); return g.Lebende.Any() && g.Lebende.All(KannGehen);
    }

    // ---- Wasser im Weg --------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Chance, dass es ihn erwischt, wenn er jetzt hindurchgeht.</summary>
    private double Erwischt(Abenteuergruppe g, Mitglied m, Wasserregel n, Tageswetter w) => Math.Min(1, Gefahrregeln.Je(n.Erwischt, g.WasserStufe) * (n.Nass && w.Schritte[1].RegenMm > 0 ? Gr.RegenMal : 1) * (1 - Gr.Vermieden * U.Wissen.Erkennt(Math.Max(0, m.Koerper.Koennen(Faehigkeit.Ueberleben)))));

    /// <summary>Hindurch oder außen herum? Sie einigen sich wie sonst (P170). Falsch heißt, der Spieler ist gefragt.</summary>
    private bool AmWasser(Abenteuergruppe g, Abenteuertat? wunsch, bool antwort)
    {
        var n = Gr.Wasser(g.AmWasser!)!; var w = Heutiges(g); var leute = g.Lebende.Where(l => l.Koerper.EntscheidetMit).ToList(); bool hindurch = false; if (leute.Count > 0)
        {
            var ps = leute.Select(l => l.Jetzt(Morgen)).ToArray(); var hin = Reicht(g, !g.GibtAuf, g.AufgebenBis ?? Karte.LaengeKm); double weg = Math.Max(.01, 1 - n.UmwegStunden / U.R.GehenStunden / Math.Max(1, Math.Min(EssenTage(g) + Fehlen(g), WasserTage(g)))), stunden = hin.Tage * 24; var grob = w.Sturm ? Bergwetter.Gut : w.Grob; double sonst = Risiko(g, 20, Geher(g).Count()); bool keine = !Dienst.Hubschrauber;      // was danach kommt, kommt auf beiden Wegen
            var ms = leute.Select(l => (IReadOnlyList<Moeglichkeit>)new[] { new Moeglichkeit(Was.Weiter) { Stunden = stunden, Chance = 1 - (1 - sonst) * (1 - Erwischt(g, l, n, w) * (n.Folge[0] + n.Folge[1])), Wetter = grob, Rueckweg = hin.Rueckweg, VorratKnapp = hin.Knapp, KeineRettung = keine }, new Moeglichkeit(Was.Umweg) { Stunden = stunden + n.UmwegStunden * 3, Chance = sonst, Wetter = grob, KeineRettung = keine, Rueckweg = hin.Rueckweg * weg, VorratKnapp = hin.Knapp } }).ToArray();
            var grenzen = leute.Select((l, i) => U.E.Grenze(ps[i], new Zielumstand(l.Ziel, Neuland, g.Km > Karte.LaengeKm / 2, false, false, l.Familie, l.NachScheitern))).ToArray(); int sp = leute.FindIndex(l => l.Spieler), wahl = antwort && sp >= 0 ? wunsch switch { Abenteuertat.Hindurch => 0, Abenteuertat.Umweg => 1, _ => -1 } : sp >= 0 && Wasserwahl != Wasserwahl.Fragen ? Wasserwahl == Wasserwahl.Hindurch ? 0 : 1 : -1;
            if (sp >= 0 && wahl < 0) { var rat = U.E.Will(ps[sp], ms[sp], grenzen[sp], ps); var ge = ms[sp].Select(m => U.E.Gefahr(ps[sp], m, ps)).ToArray(); var sagt = Meinungen(ps[sp], ms[sp], ge, grenzen[sp]); Frage = new Abenteuerfrage(g.Nr, Lagenart.GefahrVoraus, 0, new[] { new Abenteuerwahl(Abenteuertat.Hindurch, ge[0], hin.Tage) { Meinung = sagt[0] }, new Abenteuerwahl(Abenteuertat.Umweg, ge[1], hin.Tage + n.UmwegStunden / U.R.GehenStunden) { Meinung = sagt[1] } }, rat.Nr) { Worum = Wasserwort(g.AmWasser!) }; return false; }
            var chef = Array.Find(ps, p => p.Nummer == g.Leiter); var b = U.E.Einigen(ps, ms, grenzen, Lagenart.GefahrVoraus, chef, spieler: wahl >= 0 ? (ps[sp], wahl) : null); hindurch = b.Plan == 0 && b.Haltungen.All(h => h != Haltung.WeigertSich);
        }
        bool eis = g.AmWasser == "offenes_wasser"; g.AmWasser = null; var a = Karte.AbschnittBei(g.Km); double uhr = g.RestUhr; if (!hindurch) { g.UmwegStunden = n.UmwegStunden; Melde(g, eis ? "abenteuer.rinne_umweg" : "abenteuer.fluss_umweg", null, null, uhr % 24); return true; }
        // Hindurch dauert eine Stunde. Im Fluss werden alle nass, auf dünnem Eis nur, wer einbricht
        double h = Math.Min(g.RestStunden, Gr.HindurchStunden); g.RestStunden -= h; g.RestUhr += h; g.HeuteStunden += h; var gefallen = Geher(g).Where(m => _w.Random() < Erwischt(g, m, n, w)).ToList(); Koste(g, a, g.Km, g.Km, h, uhr, w); foreach (var m in g.Lebende.ToArray()) if (n.Nass || gefallen.Contains(m)) { U.K.Raste(m.Koerper, .25, new Rastplatz(Platzart.OhneSchutz), w.Luft[1] with { Nass = true }, _w, Meldungen); if (!m.Lebt) Gestorben(g, m, uhr); }
        if (gefallen.Count == 0) Melde(g, eis ? "abenteuer.rinne_drueber" : "abenteuer.fluss_durch", null, null, uhr % 24); foreach (var m in gefallen) if (m.Lebt) Trifft(g, m, Unfallursache.Wasser, Kern.Gefahren.Treffer.Wirf(n.Folge[0], n.Folge[1], n.Folge[2], _w), uhr, eis ? "abenteuer.eingebrochen" : "abenteuer.mitgerissen"); return true;
    }

    // ---- In der Nacht ---------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Das Packeis treibt, während sie schlafen (P331, Gefahren je Abschnitt).</summary>
    private void Treibt(Abenteuergruppe g)
    {
        var a = Karte.AbschnittBei(g.Km); foreach (var x in a.Gefahren) if (x.Art == "drift") { var (von, bis) = Gr.Drift(x.Stufe); double neu = Math.Clamp(g.Km + _w.Uniform(von, bis), a.Von, Math.Min(a.Bis, Karte.LaengeKm - .1)), km = neu - g.Km; g.Km = neu; string k = km < 0 ? "abenteuer.drift_zurueck" : "abenteuer.drift_vor"; if (Math.Abs(km) >= 1.5 && Neu(g, k)) Melde(g, k, null, new object[] { Math.Round(Math.Abs(km)) }, 5); return; }
    }

    /// <summary>Kamele halten ohne Wasser rund zehn Tage durch (Frage 4).</summary>
    private void KameleDursten(Abenteuergruppe g) { if (g.Kamele <= 0) return; g.KameleOhne++; if (g.KameleOhne <= Gr.KamelOhneWasser) return; int tot = 0; for (int i = 0; i < g.Kamele; i++) if (_w.Random() < Gr.KamelStirbt) tot++; if (tot == 0) return; g.Kamele -= tot; Melde(g, "abenteuer.kamel_tot", null, new object[] { tot }, 19); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung); }
    /// <summary>
    /// Fehlen Kamele oder Leute zum Tragen, lassen sie Essen zurück, statt alles mehrmals zu holen. Aber nur so viel, dass der Rest noch bis zum nächsten Ort reicht, von dem man wegkommt. ANNAHME
    /// </summary>
    private void Erleichtere(Abenteuergruppe g)
    {
        var a = Karte.AbschnittBei(g.Km); double hoehe = Karte.Hoehe(g.Km), an = Anteil(g, a, hoehe); if (Gaenge(an).Male <= 1 || g.Rationen <= 0) return; double kann = LastKg(g) / an, zuviel = LastKg(g) - kann * U.Bw.LastHoechstens, vorher = g.Rationen; g.Rationen = Math.Max(0, vorher - zuviel / U.Lager.RationKg); double braucht = g.Lebende.Count() * Ausgang(g).Tage; if (zuviel / U.Lager.RationKg > vorher || g.Rationen < braucht) { g.Rationen = vorher; return; }
        Melde(g, "abenteuer.essen_zurueck", null, new object[] { Math.Round(vorher - g.Rationen) }); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung);
    }
    /// <summary>So viele Verletzte sitzen auf einem Kamel statt der 150 kg (Frage 3).</summary>
    private static int AufKamelen(Abenteuergruppe g) => Math.Min(g.Kamele, g.Mitgenommen.Count);

    // ---- Wie gefährlich ihnen das vorkommt ------------------------------------------------------------------------------------------------------------------------

    /// <summary>So viel gefährlicher muss etwas sein, dass man es merkt: ein Grund mehr aus P170 (der kleinste zählt 5), oder einmal in 10.000 Fällen mehr schwer verletzt oder tot. Die Stufen fangen erst bei 1 in 2.000 an, ein Fluss liegt oft knapp darunter.</summary>
    private const double Merklich = 4.9, MerklicheChance = .0001;
    private static bool Heikler(Moeglichkeit a, double ga, Moeglichkeit b, double gb) => ga - gb >= Merklich || ga >= gb && a.Chance - b.Chance >= MerklicheChance;
    /// <summary>
    /// Was er zu jeder Möglichkeit sagt, gerechnet und gesagt wie am Berg. ANNAHME (Nachtrag zu S8.2): Kommt bei zweien derselbe Satz heraus, dann ist ihm die merklich gefährlichere eine Stufe weniger geheuer. Hilfe holen und dableiben zählt nicht als Vergleich.
    /// </summary>
    private string[] Meinungen(Person p, IReadOnlyList<Moeglichkeit> alle, IReadOnlyList<double> gefahr, double grenze)
    {
        var aus = alle.Select((m, i) => Entscheidungstexte.Meinung(U.E, p, m, gefahr[i], grenze)).ToArray(); var je = (string[])aus.Clone();
        for (int i = 0; i < aus.Length; i++) for (int k = 0; k < aus.Length; k++) if (alle[k].Art != Was.Warten && je[i] == je[k] && Heikler(alle[i], gefahr[i], alle[k], gefahr[k])) aus[i] = Entscheidungstexte.Bedenklicher(je[i]);
        return aus;
    }

    /// <summary>Chance, dass es einen auf den nächsten Kilometern schwer erwischt, mit Spalten und allem, was in der Karte steht.</summary>
    private double Risiko(Abenteuergruppe g, double km, int leute)
    {
        double heil = 1 - SpaltenChance(g, km, leute); var w = Heutiges(g); double merkt = Merkt(g, Faehigkeit.Risiko, false), ueber = Merkt(g, Faehigkeit.Ueberleben, false); int n = Math.Max(1, leute); double von = g.Richtung > 0 ? g.Km : g.Km - km, bis = von + km;
        foreach (var a in Karte.Abschnitte)
        {
            double l = Math.Min(bis, a.Bis) - Math.Max(von, a.Von); if (l <= 0) continue; foreach (var x in a.Gefahren)
            {
                double c = 0; if (Gr.Treffer(x.Art) is { } t) { var (tot, schwer, _) = t.Folge is { } f ? (f[0], f[1], 0.0) : x.Art == "steinschlag" ? U.Treffer.Stein() : x.Art == "eisbruch" ? U.Treffer.Serac(0) : (U.Treffer.LawineTot(false, n - 1, null), U.Gefahr.Mitgerissen.Schwer, 0.0); c = JeKm(g, a, x, t, w) * l * (1 - merkt) * (tot + schwer) * (x.Art == "lawinen" ? Gr.LawineJeden : 1.0 / n); }
                else if (Gr.Wasser(x.Art) is { } r) c = !FuehrtWasser(g, r) ? 0 : Gefahrregeln.Je(r.Je100Km, x.Stufe) / 100 * l * Gefahrregeln.Je(r.Erwischt, x.Stufe) * (1 - ueber) * (r.Folge[0] + r.Folge[1]); else if (x.Art is "tiere" or "menschen") { var b = x.Art == "tiere" ? Gr.Tiere : Gr.Menschen; if (!Gr.Harmlos(Gr.Wer(x.Text))) c = Gefahrregeln.Je(b.Je100Km, x.Stufe) / 100 * l * b.Ernst * (1 - ueber) * b.Verletzt * (b.Folge[0] + b.Folge[1]) / n; } heil *= 1 - Math.Clamp(c, 0, 1);
            }
        }
        return 1 - heil;
    }
}
