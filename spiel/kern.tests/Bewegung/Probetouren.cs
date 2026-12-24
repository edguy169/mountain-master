using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Bewegung;

/// <summary>
/// Der Vergleich mit der Wirklichkeit aus dem Auftrag S3: je 1.000 Touren ohne Umkehren an The Nose 1975, an der Eiger-Nordwand 1966 und an der Westflanke.
/// Entscheiden kommt erst in S4. Hier gilt nur eine einfache Regel: an jeder Stelle die schnellste Art, bei der ein Sturz selten schlimm endet, bei Nacht, Sturm oder leerer Energie ein Biwak.
/// Jede Tour hat ihre eigene Welt, also eigenes Wetter und eigene Steine. An den Zahlen wird nichts gedreht.
/// </summary>
public static class Probetouren
{
    public sealed record Tour(string Name, string Gegend, string Auf, string Ab, int Jahr, Schwerpunkt Wer, Vorlagenstufe Stufe, (int Von, int Bis) Monate, double Start, double StundenAmTag, bool Wand);

    public static readonly Tour[] Alle =
    {
        new("The Nose 1975 zu zweit", Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", "MM_NEU_EL_CAPITAN_EAST_LEDGES", 1975, Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut, (5, 9), 6, 10, true),
        new("Eiger-Nordwand 1966 zu zweit", Ort.Eiger, "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", "MM_NEU_EIGER_ABSTIEG", 1966, Schwerpunkt.EisMixed, Vorlagenstufe.SehrGut, (7, 8), 3, 24, false),
        new("Eiger-Westflanke 1966 zu zweit", Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", "MM_NEU_EIGER_ABSTIEG", 1966, Schwerpunkt.EisMixed, Vorlagenstufe.Amateur, (7, 8), 4, 24, false),
        new("The Nose 1963 zu zweit", Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", "MM_NEU_EL_CAPITAN_EAST_LEDGES", 1963, Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut, (5, 9), 6, 10, true),
    };

    public sealed class Ergebnis_
    {
        public bool Oben, Fertig; public double Auf, Ab, Reine, Biwaks, Gesamt; public int Pausen, Fehlversuche, Stuerze, Tote, Schwer, Leicht, Haken; public string Ende = ""; public readonly Dictionary<string, int> Todesursache = new();
        public readonly Dictionary<Seilart, double> Arten = new(); public double HakenStunden;
    }

    /// <summary>Alle Gefahren von außen aus, es bleiben eigene Fehler, Stürze und ausbrechende Griffe (Vergleich nach S3.1).</summary>
    public static Gefahrenregeln OhneGefahren => new(Ruhig.Value);
    private static readonly Lazy<JsonElement> Ruhig = new(() =>
    {
        var o = JsonNode.Parse(JahrTests.Daten["gefahren"].GetRawText())!;
        o["stein"]!["karte_mal"] = 0; o["lawine"]!["ausgeloest_je_querung"] = new JsonArray(0, 0, 0, 0); o["lawine"]!["von_selbst_je_tag"] = new JsonArray(0, 0, 0, 0);
        o["spalten"]!["je_100_m"] = new JsonArray(0, 0, 0); o["wechten"]!["je_100_m"] = new JsonArray(0, 0, 0); o["wechten"]!["von_selbst_je_tag"] = new JsonArray(0, 0, 0, 0);
        return JsonSerializer.SerializeToElement(o);
    });

    public static Ergebnis_ Lauf(Tour t, int nr, bool gefahren, Vorlagenstufe? stufe = null, bool haken = true, TextWriter? spur = null, bool steckende = true, Unterwegs? gemeinsam = null, DateOnly? abTag = null, double hoechstens = double.PositiveInfinity)
    {
        var welt = gemeinsam?.Welt ?? BewegungHilfe.Welt(t.Gegend, t.Jahr, 7000 + nr); var r = BewegungHilfe.Regeln; var w = new Zufall($"tour|{t.Name}|{nr}|{gefahren}");
        var rechnung = gemeinsam?.Rechnung ?? (steckende ? Unterwegs.Rechne(JahrTests.Daten, welt, r) : new Stellenrechnung(r, new Verhaeltnisse(welt, r, JahrTests.Daten["wetter"])));
        var u = gemeinsam ?? new Unterwegs(new Gefahrenlage(rechnung, gefahren ? BewegungHilfe.Gefahren : new Gefahrenregeln(Ruhig.Value)), rechnung, JahrTests.Daten["entscheiden_am_berg"]);
        var g = welt.Gelaende; var k = KoerperHilfe.Regeln;
        var werte = new Vorlage(t.Wer, stufe ?? t.Stufe).Werte();
        var teile = BewegungHilfe.Alles.Where(x => x is not (Teil.Suchgeraet) && (t.Wand || x is not (Teil.Nachzug or Teil.Trittleitern or Teil.Steigklemmen)) && (t.Gegend == Ort.Eiger || x is not (Teil.Steigeisen or Teil.Pickel or Teil.Eisgeraete))).ToArray();
        var leute = Enumerable.Range(1, 2).Select(i =>
        {
            var x = new Kletterer { Nummer = nr * 2 + i, Vorname = "T" + i, Geburtstag = new DateOnly(t.Jahr - 28, 1, 1), Koennen = (byte[])werte.Clone() };
            var ko = new Koerper(x, k); k.BeginneTour(ko, w);
            return new Geher(x, ko, Ausstattung.Neueste(welt.Jahr, teile)) { KenntWeg = true, LastKg = t.Wand ? 11 : 7.5 };        // Gewicht aus der Tabelle bei P140: 22 kg und 15 kg zu zweit
        }).ToArray();

        // Los geht es an einem zufälligen Tag, an dem das Wetter gut ist
        var tag = new DateOnly(t.Jahr, t.Monate.Von, 1).AddDays((int)(w.Random() * (new DateOnly(t.Jahr, t.Monate.Bis, 28).DayNumber - new DateOnly(t.Jahr, t.Monate.Von, 1).DayNumber)));
        var ziel = g.Route(t.Auf)!; double hoch = g.Z[ziel.Felder[^1]];
        if (abTag is { } fest) tag = fest; else while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, hoch, tag))) tag = tag.AddDays(1);
        var e = new Ergebnis_(); double uhr = t.Start, beginn = uhr, heute = 0; int start = tag.DayNumber;

        void Nimm(Stueck s)
        {
            var l = leute[s.Kletterer - nr * 2 - 1]; bool lebte = !l.Koerper.Tot;
            k.Bewege(l.Koerper, s, Umgebung.Aus(welt.Wetter, welt.Zone, s.HoeheVon, s.Tag, s.Uhr), w, null, l.Ausstattung.Hat(Teil.Helm));
            e.Fehlversuche += s.Fehlversuche;
            foreach (var f in s.Unfaelle) { if (f.Ursache == Unfallursache.Sturz) e.Stuerze++; if (f.Folge == Unfallfolge.Leicht) e.Leicht++; if (f.Folge == Unfallfolge.Schwer) e.Schwer++; }
            Tot(l, lebte);
        }
        void Tot(Geher l, bool lebte) { if (lebte && l.Koerper.Tot) { e.Tote++; string c = l.Koerper.Ursache.ToString()!; e.Todesursache[c] = e.Todesursache.GetValueOrDefault(c) + 1; } }
        void Vor(double h) { uhr += h; while (uhr >= 24) { uhr -= 24; tag = tag.AddDays(1); } }

        // Dauert eine Stelle länger als der Tag oder die Kraft, hängen sie mittendrin ein Biwak ein (Annahme, das Konzept sagt dazu nichts)
        void Trage(Kern.Bewegung.Ergebnis x, int feld)
        {
            if (!e.Oben) e.Reine += x.Stunden;
            double rest = x.Stunden, ganz = x.Stunden;
            while (true)
            {
                double teil = rest;
                if (ganz > 2 && x.Ausgang == Ausgang.Geschafft)
                {
                    double frei = t.Wand ? t.StundenAmTag - heute : uhr < 3 ? 1 : 21 - uhr;
                    foreach (var l in leute) { double je = x.Stuecke.Where(s => s.Kletterer == l.Wer.Nummer).Sum(s => k.Kosten(l.Koerper, s)) / ganz; if (je > 0) frei = Math.Min(frei, (l.Koerper.Energie - 8) / je); }
                    if (rest > frei + .75) teil = Math.Max(1, frei);
                }
                bool ende = teil >= rest;
                foreach (var s in x.Stuecke) Nimm(teil >= ganz ? s : s with { Tag = tag, Uhr = uhr, Stunden = s.Stunden * teil / ganz, StehtStunden = s.StehtStunden * teil / ganz, Fehlversuche = ende ? s.Fehlversuche : 0, Unfaelle = ende ? s.Unfaelle : Array.Empty<Unfall>() });
                Vor(teil); heute += teil; rest -= teil;
                if (ende || !Weiter() || e.Biwaks > 40) return;
                Biwak(feld);
            }
        }
        bool Weiter() => leute.All(l => !l.Koerper.Tot && l.Koerper.Klettern.Kann == Kann.Selbst && l.Koerper.Gehen.Kann == Kann.Selbst);

        bool Sitzen(int f) => g.Lager[f] >= 1 || g.Steil[f] < 60;       // ab 60 Grad hängt man (P123)
        void Biwak(int feld)
        {
            // Am Tag rasten, in der Nacht schlafen, bis es hell ist. Am Morgen geht es weiter
            spur?.WriteLine($"{tag:dd.MM.} {uhr,5:0.0} {g.Z[feld],5:0} m Biwak {(Sitzen(feld) ? "sitzend" : "hängend")}, Energie {leute.Min(l => l.Koerper.Energie):0}"); e.Biwaks++;
            var platz = new Rastplatz(Sitzen(feld) ? Platzart.OhneSchutz : t.Wand ? Platzart.Haengematte : Platzart.ImSeil, true);
            if (uhr is >= 4.5 and < 20.5) Ruhe(20.5 - uhr, false);
            Ruhe(uhr > 12 ? 24 - uhr + (t.Wand ? 6 : 4.5) : Math.Max(3, 4.5 - uhr), true);
            heute = 0;
            void Ruhe(double h, bool schlaf) => Ruhen(feld, platz, h, schlaf);
        }
        void Ruhen(int feld, Rastplatz platz, double h, bool schlaf)
        {
            foreach (var s in u.Warte(leute, feld, tag, uhr, h, w).Stuecke)
            {
                var l = leute[s.Kletterer - nr * 2 - 1]; bool lebte = !l.Koerper.Tot; var o = Umgebung.Aus(welt.Wetter, welt.Zone, g.Z[feld], tag, uhr);
                foreach (var f in s.Unfaelle) { k.Verunglueckt(l.Koerper, f, w, null, l.Ausstattung.Hat(Teil.Helm)); if (f.Folge == Unfallfolge.Schwer) e.Schwer++; if (f.Folge == Unfallfolge.Leicht) e.Leicht++; }
                if (schlaf) { k.Schlafe(l.Koerper, h, platz, o, w); k.Tagesende(l.Koerper, new Tageslage(tag, g.Z[feld], Bergtag: true), w); } else k.Raste(l.Koerper, h, platz, o, w);
                Tot(l, lebte);
            }
            Vor(h);
        }

        double Zeit() => (tag.DayNumber - start) * 24 + uhr - beginn;
        bool Strecke(Weg weg, bool ab)
        {
            double boden = 0;
            for (int nr2 = 0; nr2 < weg.Stellen.Count; nr2++)
            {
                var st = weg.Stellen[nr2];
                if (st.Klettern) { } else boden = 0;
                var lauf = new Stellenlauf { UeberBoden = boden }; int runde = 0; bool gerastet = false;
                while (true)
                {
                    if (Zeit() >= hoechstens) { e.Ende = "Tag um"; return false; }
                    if (!Weiter()) { e.Ende = leute.Any(l => l.Koerper.Tot) ? "tot" : leute.Any(l => l.Koerper.Energie <= 0) ? "Kraft leer" : "schwer verletzt"; spur?.WriteLine("kann nicht mehr: " + string.Join("/", leute.Select(l => $"{l.Koerper.Energie:0} {l.Koerper.Klettern.Kann} {l.Koerper.Gehen.Kann}")) + $" nach {Zeit():0.0} h, Biwaks {e.Biwaks}"); return false; }
                    var lage = rechnung.V.Um(st.FeldVon, tag, uhr); double en = leute.Min(l => l.Koerper.Energie);
                    if (lage.Dunkel && uhr > 12 || uhr < 3 || lage.Schlimm || en < 10 || t.Wand && heute >= t.StundenAmTag || !t.Wand && Halten(weg, nr2, en, ab)) { Biwak(st.FeldVon); if (e.Biwaks > 40) { e.Ende = "zu lange"; return false; } continue; }
                    // Wer müde ist, macht vor der Stelle eine Stunde Pause
                    if (en < 45 && !gerastet) { gerastet = true; e.Pausen++; Ruhen(st.FeldVon, new Rastplatz(Sitzen(st.FeldVon) ? Platzart.OhneSchutz : Platzart.ImSeil, true), 1, false); continue; }
                    gerastet = false;
                    Kern.Bewegung.Ergebnis x;
                    if (!st.Klettern) x = u.Versuche(leute, st, new Vorgehen { Abwaerts = ab }, tag, uhr, w, lauf, weg.Stellen.Count);
                    else if (ab && st.Wert >= 5 || st.Abseilen) x = u.SeileAb(leute, st, tag, uhr, w);
                    else
                    {
                        var wie = Waehle(st, ab, lauf);
                        if (wie is null) { e.Ende = "geht nicht"; return false; }
                        x = u.Versuche(leute, st, wie, tag, uhr, w, lauf);
                        if (wie.MitHaken) { e.HakenStunden += x.Stunden; e.Haken++; }
                        e.Arten[wie.Seil] = e.Arten.GetValueOrDefault(wie.Seil) + (x.Ausgang == Ausgang.Geschafft ? st.LaengeM : 0);
                    }
                    if (x.Ausgang == Ausgang.NichtMoeglich) { e.Ende = "geht nicht " + x.Hindernis; return false; }
                    spur?.WriteLine($"{tag:dd.MM.} {uhr,5:0.0} {g.Z[st.FeldVon],5:0} m Wert {st.Wert} {(st.Klettern ? "klettern" : "gehen"),-9} {st.LaengeM,4:0} m {x.Ausgang,-11} {x.Stunden,5:0.0} h {(x.Stuecke.Any(s => s.MitHaken) ? "Haken" : x.Stuecke.Any(s => s.Gesichert) ? "gesichert" : "")} Energie {en:0}");
                    Trage(x, st.FeldVon);
                    if (leute.Any(l => l.Koerper.Tot)) { e.Ende = "tot"; return false; }
                    if (x.Ausgang == Ausgang.Geschafft) break;
                    if (++runde > 60) { e.Ende = "Stelle zu schwer"; return false; }
                }
                if (st.Klettern) boden += Math.Abs(st.Hoehenmeter);
            }
            return true;
        }
        // An einem Platz zum Sitzen bleiben sie, wenn sie den nächsten nicht mehr bei Tag und mit genug Kraft erreichen
        bool Halten(Weg weg, int i, double en, bool ab)
        {
            var st = weg.Stellen[i]; if (!Sitzen(st.FeldVon) || uhr < 15 && en > 20) return false;
            double h = 0;
            for (int j = i; j < weg.Stellen.Count; j++)
            {
                var q = weg.Stellen[j]; if (j > i && Sitzen(q.FeldVon)) break;
                h += q.Klettern && !(ab && q.Wert >= 5) && Waehle(q, ab, new Stellenlauf()) is { } wie ? u.Frage(leute, q, wie, tag, uhr, null).Stunden : q.Minuten / 60;
                if (h > 12) break;
            }
            return uhr + h > 21 || en - h * 5 < 5;
        }
        Vorgehen? Waehle(Stelle st, bool ab, Stellenlauf lauf)
        {
            Vorgehen? b = null; double zeit = double.PositiveInfinity, risiko = double.PositiveInfinity;
            var frei = rechnung.Summe(leute[0], st, tag, uhr, ab);
            bool technisch = haken && !ab && rechnung.HakenMoeglich(leute, st) && rechnung.HakenErlaubt(frei);
            foreach (var (art, mitHaken) in new[] { (Seilart.OhneSeil, false), (Seilart.Gleichzeitig, false), (Seilart.Gesichert, false), (Seilart.Gesichert, true) })
            {
                if (mitHaken && !technisch) continue;
                var wie = new Vorgehen { Seil = art, Abwaerts = ab, MitHaken = mitHaken, Nachziehen = t.Wand };
                var a = u.Frage(leute, st, wie, tag, uhr, lauf);
                if (a.Hindernis != Hindernis.Keins) continue;
                double s = a.JeKletterer.Max(q => q.Sturz);
                bool gut = s < .0005, bisher = risiko < .0005;       // ab hier spürt er es (P170)
                if (gut && (!bisher || a.Stunden < zeit) || !gut && !bisher && s < risiko) (b, zeit, risiko) = (wie, a.Stunden, s);
            }
            return b;
        }

        if (Strecke(Weg.Auf(g, ziel, r), false))
        {
            e.Oben = true; e.Auf = Zeit(); double oben = e.Auf;
            if (Strecke(Weg.Auf(g, g.Route(t.Ab)!, r, true), true)) { e.Fertig = true; e.Ende = "unten"; }
            e.Ab = Zeit() - oben;
        }
        e.Gesamt = Zeit();
        return e;
    }

    public static string Tabelle(int zahl, bool gefahren, TextWriter aus, Vorlagenstufe? stufe = null, string nur = "", bool steckende = true)
    {
        foreach (var t in Alle.Where(t => t.Name.Contains(nur)))
        {
            var uhr = Stopwatch.StartNew(); var l = new Ergebnis_[zahl];
            Parallel.For(0, zahl, i => l[i] = Lauf(t, i, gefahren, stufe, true, null, steckende));
            var oben = l.Where(e => e.Oben).ToArray();
            double M(Func<Ergebnis_, double> f, IEnumerable<Ergebnis_>? von = null) { var x = (von ?? oben).Select(f).OrderBy(y => y).ToArray(); return x.Length == 0 ? 0 : x[x.Length / 2]; }
            aus.WriteLine($"{t.Name} ({(int)(stufe ?? t.Stufe)}, {(gefahren ? "mit" : "ohne")} Gefahren von außen{(steckende ? "" : ", nichts steckt")}), {zahl} Touren in {uhr.Elapsed.TotalSeconds:0} s");
            aus.WriteLine($"   oben {oben.Length}, wieder unten {l.Count(e => e.Fertig)}, Tote {l.Sum(e => e.Tote)} in {l.Count(e => e.Tote > 0)} Touren, schwer verletzt {l.Sum(e => e.Schwer)}, leicht {l.Sum(e => e.Leicht)}");
            aus.WriteLine($"   hinauf {M(e => e.Auf):0.0} h samt Biwaks, reine Zeit unterwegs {M(e => e.Reine):0.0} h (Mitte), 10 bis 90 %: {oben.OrderBy(e => e.Auf).ElementAtOrDefault(oben.Length / 10)?.Auf:0.0} bis {oben.OrderBy(e => e.Auf).ElementAtOrDefault(oben.Length * 9 / 10)?.Auf:0.0} h, Biwaks auf dem ganzen Weg {M(e => e.Biwaks)}, Pausen {M(e => e.Pausen)}, hinunter {M(e => e.Ab, l.Where(e => e.Fertig)):0.0} h, mit Haken {M(e => e.HakenStunden):0.0} h");
            aus.WriteLine($"   Fehlversuche je Tour {l.Average(e => e.Fehlversuche):0.0}, Stürze je Tour {l.Average(e => e.Stuerze):0.00}, Meter ohne Seil {M(e => e.Arten.GetValueOrDefault(Seilart.OhneSeil)):0}, gleichzeitig {M(e => e.Arten.GetValueOrDefault(Seilart.Gleichzeitig)):0}, gesichert {M(e => e.Arten.GetValueOrDefault(Seilart.Gesichert)):0}");
            aus.WriteLine("   Ende: " + string.Join(", ", l.GroupBy(e => e.Ende).OrderByDescending(x => x.Count()).Select(x => $"{x.Key} {x.Count()}")) + ". Woran: " + string.Join(", ", l.SelectMany(e => e.Todesursache).GroupBy(x => x.Key).OrderByDescending(x => x.Sum(y => y.Value)).Select(x => $"{x.Key} {x.Sum(y => y.Value)}")));
        }
        return "";
    }

    /// <summary>Stelle für Stelle: was die Karte hergibt, wie die Chancen stehen und was dort droht. Zum Nachsehen, warum eine Tour so ausgeht.</summary>
    public static void Blick(Tour t, TextWriter aus)
    {
        var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 1); var r = BewegungHilfe.Regeln; var g = welt.Gelaende;
        var u = BewegungHilfe.Unterwegs(t.Gegend, t.Jahr); var rechnung = u.Rechnung; int koennen = (int)t.Stufe;
        var weg = Weg.Auf(g, g.Route(t.Auf)!, r); var tag = new DateOnly(t.Jahr, 8, 1); while (!Wetter.GuterTag(u.Welt.Wetter.Tag(welt.Zone, g.Z[weg.Stellen[^1].FeldBis], tag))) tag = tag.AddDays(1);
        var werte = new Vorlage(t.Wer, t.Stufe).Werte();
        foreach (var st in weg.Stellen)
        {
            var l = Enumerable.Range(1, 2).Select(i => { var m = BewegungHilfe.Mensch(koennen, welt.Jahr); m.Wer.Koennen = (byte[])werte.Clone(); m.LastKg = t.Wand ? 11 : 7.5; return m; }).ToArray();
            string Zeile(Seilart a, bool haken) { var x = u.Frage(l, st, new Vorgehen { Seil = a, MitHaken = haken, Nachziehen = t.Wand }, tag, 9); return x.Hindernis != Hindernis.Keins ? "geht nicht" : $"{x.Klappt:0.00} in {x.Stunden:0.0} h, schlimm {x.JeKletterer.Max(q => q.Sturz) * 1000:0.00} je 1.000"; }
            double stein = st.Glieder.Max(x => u.Gefahren.Echt(x.Feld, tag, 9).Stein), eis = st.Glieder.Max(x => u.Gefahren.Echt(x.Feld, tag, 9) is var q ? q.Serac + q.WechteGross + q.WechteMittel : 0), serac = st.Glieder.Max(x => u.Gefahren.Echt(x.Feld, tag, 9).Serac);
            aus.WriteLine($"{st.Nr,2} Wert {st.Wert} {g.Z[st.FeldVon]:0} m, {st.LaengeM,4:0} m, Fels {string.Join("", st.Glieder.Select(x => g.Fels[x.Feld]))} Eis {string.Join("", st.Glieder.Select(x => g.Eis[x.Feld]))} Risse {string.Join("", st.Glieder.Select(x => rechnung.Risse(x.Feld)))}, " + (st.Klettern ? $"gleichzeitig {Zeile(Seilart.Gleichzeitig, false)}, gesichert {Zeile(Seilart.Gesichert, false)}{(t.Wand ? ", Haken " + Zeile(Seilart.Gesichert, true) : "")}" : "gehen") + $", Stein {stein * 100:0.000} % und Eis {eis * 100:0.000} % je Stunde, davon Serac {serac * 100:0.000}");
        }
    }
}
