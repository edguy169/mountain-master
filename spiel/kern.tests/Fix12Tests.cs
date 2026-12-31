using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;
using MountainMaster.Kern.Welt;
namespace MountainMaster.Tests;
public static class Fix12Tests
{
    /// <summary>Der Preis für eine große Wand ohne Seil braucht die Wand (Merkliste 30).</summary>
    [Pruefung]
    public static void Nur_das_Stueck_in_der_Wand_zaehlt_als_Wand_ohne_Seil()
    {
        const string el = "El Capitan"; var b = new Wert.TourwertungTests.Buehne(Ort.Yosemite, 1963); int[] eins = { 1 }; int gipfel = b.G.Orte[b.Ort(el)].Feld;
        double Preis(params int[][] wege)
        {
            var s = new Wert.TourwertungTests.Schreiber(b, new(1963, 7, 20), false, el, null, (1, Kern.Leiten.Tourrolle.Teilnehmer)); foreach (var w in wege) s.Klettere(w, eins, anders: x => x with { Seil = Kern.Bewegung.Seilart.OhneSeil, Abwaerts = b.G.Z[w[^1]] < b.G.Z[w[0]] }); s.Oben(el, eins);
            var l = b.W.Rechne(s.V).Leute[0].Leistungen.Single(); Ist.Gleich(6, l.Rang, "allein ohne Seil"); return l.Preise.Where(p => p.Name.StartsWith("wand_ohne_seil")).Sum(p => p.Wert);
        }
        var frei = b.G.Routen.First(r => r.Name == "Freerider").Felder; var baender = b.G.Routen.First(r => r.Name == "East Ledges").Felder; if (b.G.Z[baender[^1]] < b.G.Z[baender[0]]) baender = baender.Reverse().ToArray();
        Ist.Wahr(Preis(frei) > 0, "Freerider zählt"); Ist.Gleich(0.0, Preis(baender), "über die East Ledges nicht");
        int halb = frei.Length / 2; Ist.Gleich(0.0, Preis(frei[..halb], frei[..halb].Reverse().ToArray(), baender), "auch nicht, wenn er vorher in der Wand war und umgekehrt ist");
    }

    private static readonly Lazy<Datenbestand> EigeneDaten = new(() => DatenLader.LadeDaten(Ort.Wurzel(), new LadeBericht()));         // hier darf eine Prüfung etwas einschalten, ohne dass andere es merken
    private static bool NochSteil(Berggruppe g, Gelaende l) => l.StufeStein[g.Feld] > 0 || l.StufeLawine[g.Feld] > 0 || l.Steil[g.Feld] >= 60;
    public static int KamSpaeter, NieGekommen, Gehalten; public static readonly List<(Sturzgrund, Sturzhalt)> Gruende = new();
    public static bool MitKarte = true; public static int Schwer; public static readonly SortedDictionary<string, int> Woran = new();
    /// <summary>Allein ohne Seil eine Route hinauf, ohne je umzukehren. Vergleicht, was er vorher glaubt, mit dem, was herauskommt.</summary>
    public static (int Tot, int Oben, double Geglaubt, int Zu, int Fragen) Solo(string route, int fels, int nerven, int ab, int zahl, TextWriter? spur = null, Action<Unterwegs>? vorher = null, int jahr = 2010, bool seil = false, bool benutztEs = true)
    {
        int tot = 0, oben = 0, zu = 0, fragen = 0; double glaubt = 0; var probe = Probetouren.Alle[0] with { Gegend = Ort.Yosemite, Jahr = jahr, Wand = false }; var fall = new Umkehrtouren.Fall(probe, Zielgewicht.Gross, 8, 8, 4);
        for (int nr = ab; nr < ab + zahl; nr++)
        {
            var welt = BewegungHilfe.Welt(Ort.Yosemite, jahr, 7000 + nr); var w = new Zufall($"solo|{route}|{nr}"); var u = Unterwegs.Baue(vorher is null ? JahrTests.Daten : EigeneDaten.Value, welt); vorher?.Invoke(u); var g = welt.Gelaende; var r = g.Routen.First(x => x.Name == route);
            var m = Umkehrtouren.Leute(fall, welt, 8, w, 1)[0]; var k = m.Wer; for (int i = 0; i < k.Koennen.Length; i++) k.Koennen[i] = 8; k.Koennen[(int)Faehigkeit.Fels] = (byte)fels; k.Koennen[(int)Faehigkeit.Nerven] = (byte)nerven;
            var geher = new Geher(k, m.Koerper, Ausstattung.Neueste(welt.Jahr, seil ? new[] { Teil.Helm, Teil.Seil, Teil.Felssicherung } : new[] { Teil.Helm })) { KenntWeg = true, LastKg = 0, NurFrei = true }; m = Mitglied.Von(geher, KletterHilfe.Kern.Eigenschaften, welt);
            m = new Mitglied(geher, Wesen.Keines) { Spieler = true, Karte = MitKarte ? m.Karte : null, Blick = m.Blick, Ziel = Zielgewicht.Gross, Rationen = 3 };
            var tag = new DateOnly(jahr, 9, 1).AddDays(nr % 25); while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[r.Felder[^1]], tag))) tag = tag.AddDays(1); Func<int, bool> steht = welt.Jahr.Steht;
            var v = new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(JahrTests.Daten["lager"]), new Entscheidungsregeln(JahrTests.Daten["entscheiden_am_berg"])); var e = Umkehrtouren.E.Value;
            var t = new Bergtour(v, e, Umkehrtouren.G.Value, Umkehrtouren.L.Value, new Tourverlauf { Gegend = Ort.Yosemite, Beginn = tag, BeginnUhr = 6, Ausgangspunkt = r.Felder[0], FreiGeplant = true, Geplant = seil && !benutztEs ? Expeditionsart.AlleinOhneSeil : Expeditionsart.Allein }, w) { Spielweise = Spielweise.Selbst };
            var auf = Weg.Auf(g, r, BewegungHilfe.Regeln, false, steht); var gr = new Berggruppe { Auf = auf, Ab = auf.Hinunter(), Beginn = tag.ToDateTime(new TimeOnly(6, 0)), Frei = true }; gr.Leute.Add(m); t.Beginne(gr);
            for (int i = 0; i < 4000 && m.Lebt && !gr.WarOben && !t.Fertig; i++)
            {
                bool wartet = m.Gemuet.Wartend != Reaktion.Nichts; int sorgen = t.Ereignisse.Count(x => x.Kennung is "berg.schreck" or "berg.schock"); bool weiter = t.Schritt(); if (wartet && m.Lebt && m.Gemuet.Wartend == Reaktion.Nichts && t.Ereignisse.Count(x => x.Kennung is "berg.schreck" or "berg.schock") > sorgen) KamSpaeter++;
                if (weiter) continue; if (t.Frage is not { } f) break; int wahl = Enumerable.Range(0, f.Moeglich.Count).FirstOrDefault(j => f.Moeglich[j].Art == Was.Weiter, f.Rat.Nr); var x = f.Moeglich[wahl]; fragen++; if (x.Art == Was.Weiter) { glaubt += x.Chance; if (f.Gefahr[wahl] > f.Grenze - e.Abstand(m.Jetzt(gr.Jetzt))) zu++; }
                if (spur is not null && nr == ab) spur.WriteLine($"  {gr.Jetzt:HH:mm} Stelle {gr.Stelle}/{auf.Stellen.Count} Wert {(gr.Stelle < auf.Stellen.Count ? auf.Stellen[gr.Stelle].Wert : 0)} {x.Art} Chance {x.Chance:0.00000} Summe {x.Summe:0.0} Gefahr {f.Gefahr[wahl]:0.0} Grenze {f.Grenze:0.0} Energie {m.Koerper.Energie:0} Rückweg {x.Rueckweg:0.0} Wetter {x.Wetter} Nacht {x.Nacht} reicht nicht {x.ReichtNicht}");
                t.Antworte(wahl);
            }
            Schwer += m.Lebt && t.Verlauf.Vorfaelle.Any(x => x.Art is Vorfallart.Schwer or Vorfallart.SehrSchwer) ? 1 : 0;
            if (gr.WarOben && m.Gemuet.Wartend != Reaktion.Nichts && !NochSteil(gr, g)) NieGekommen++; if (m.Lebt) Gehalten += t.Ereignisse.Count(x => x.Kennung == "berg.fuss_rutscht"); else foreach (var x in t.Verlauf.Vorfaelle.Where(x => x.Art == Vorfallart.Tot)) Gruende.Add((x.Grund, x.Halt));
            if (!m.Lebt) { tot++; Woran[m.Koerper.Ursache.ToString()] = Woran.GetValueOrDefault(m.Koerper.Ursache.ToString()) + 1; } else if (gr.WarOben) oben++; if (spur is not null && nr == ab) foreach (var x in t.Ereignisse) spur.WriteLine($"    {x.Uhr:0.0} {x.Kennung}");
        }
        return (tot, oben, glaubt, zu, fragen);
    }

    /// <summary>Eine Stelle sehr oft: Was die Warnung sagt, gegen das, was beim Würfeln herauskommt.</summary>
    public static IEnumerable<(int Nr, int Wert, double Vorher, double Wirklich, double Fehler)> Stellen(string route, int fels, int nerven, int zahl, bool seil = false, Action<Unterwegs>? vorher = null)
    {
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 2010, 7001); var w = new Zufall("stellen"); var u = Unterwegs.Baue(vorher is null ? JahrTests.Daten : EigeneDaten.Value, welt); vorher?.Invoke(u); var g = welt.Gelaende; var r = g.Routen.First(x => x.Name == route); var auf = Weg.Auf(g, r, BewegungHilfe.Regeln, false, welt.Jahr.Steht);
        var fall = new Umkehrtouren.Fall(Probetouren.Alle[0] with { Gegend = Ort.Yosemite, Jahr = 2010, Wand = false }, Zielgewicht.Gross, 8, 8, 4); var tag = new DateOnly(2010, 9, 5); while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[r.Felder[^1]], tag))) tag = tag.AddDays(1);
        foreach (var st in auf.Stellen.Where(x => x.Klettern))
        {
            double vor = 0; int schlimm = 0;
            for (int i = 0; i < zahl; i++)
            {
                var k = Kletterer_(fels, nerven); var ko = new Kern.Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, w); var ge = new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, seil ? new[] { Teil.Helm, Teil.Seil, Teil.Felssicherung } : new[] { Teil.Helm })) { KenntWeg = true, LastKg = 0 }; var lauf = new Stellenlauf(); var wie = new Vorgehen { Seil = seil ? Seilart.Gesichert : Seilart.OhneSeil };
                if (i == 0) vor = u.Frage(new[] { ge }, st, wie, tag, 10).JeKletterer[0].Schlimm;
                for (int v = 0; v < 5; v++) { var e = u.Versuche(new[] { ge }, st, wie, tag, 10, w, lauf, 0); if (e.Stuecke.Any(x => x.Unfaelle.Any(y => y.Folge >= Unfallfolge.Schwer))) { schlimm++; break; } if (e.Ausgang is Ausgang.Geschafft or Ausgang.Unfall) break; }
            }
            double p = (double)schlimm / zahl; yield return (st.Nr, st.Wert, vor, p, Math.Sqrt(Math.Max(p, 1.0 / zahl) / zahl));
        }
    }
    private static Kletterer Kletterer_(int fels, int nerven) { var k = new Kletterer { Nummer = 1, Geburtstag = new DateOnly(1980, 1, 1), Koennen = Enumerable.Repeat((byte)8, 10).ToArray() }; k.Koennen[(int)Faehigkeit.Fels] = (byte)fels; k.Koennen[(int)Faehigkeit.Nerven] = (byte)nerven; return k; }

    /// <summary>
    /// Die Tabelle Freerider aus P71 im echten Gelände: Wie viele sterben ohne Seil, ausgeruht, bei gutem Wetter und nach dem, was das Spiel vorher rechnet. Die Punkte fürs Einüben gelten wie im Konzept.
    /// </summary>
    public static void Freerider(TextWriter aus, double[] jeHundert, string route = "Freerider")
    {
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 2010, 7001); var u = Unterwegs.Baue(EigeneDaten.Value, welt); var g = welt.Gelaende; var r = g.Routen.First(x => x.Name == route); var auf = Weg.Auf(g, r, BewegungHilfe.Regeln, false, welt.Jahr.Steht);
        var tag = new DateOnly(2010, 10, 1); while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[r.Felder[^1]], tag))) tag = tag.AddDays(1); double[] geuebt = { 0, .25, .5, 1, 1.5, 2, 2.5 }; aus.WriteLine($"Kletterstellen {auf.Stellen.Count(x => x.Klettern)}, zusammen {auf.Stellen.Where(x => x.Klettern).Sum(x => x.LaengeM):0} m");
        foreach (double je in jeHundert)
        {
            u.Regeln.RutschtJe100 = je; aus.WriteLine($"kleine Fehler je 100 m: {je:0.0##%}");
            foreach (var (f, n) in new[] { (8, 5), (8, 8), (9, 9), (9, 10), (10, 8), (10, 10) })
            {
                var z = new List<string>();
                foreach (double ge in geuebt)
                {
                    double heil = 1; foreach (var st in auf.Stellen.Where(x => x.Klettern)) { var k = Kletterer_(f, n); for (int i = 0; i < 10; i++) if (i != (int)Faehigkeit.Nerven) k.Koennen[i] = (byte)f; var ko = new Kern.Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, new Zufall(1)); var x = new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, new[] { Teil.Helm })) { KenntWeg = true, LastKg = 0, Eingeuebt = ge }; heil *= 1 - u.Frage(new[] { x }, st, new Vorgehen { Seil = Seilart.OhneSeil }, tag, 10).JeKletterer[0].Tot; }
                    z.Add($"{(1 - heil) * 100,6:0.0} %");
                }
                aus.WriteLine($"  Fels {f}, Nerven {n}: {string.Join(" ", z)}");
            }
        }
        u.Regeln.RutschtJe100 = 0;
    }

    /// <summary>Kleine Fehler (Merkliste 38): mit und ohne Seil gleich oft, ausgeschaltet nie. Und bei jedem Absturz steht dabei, womit er anfing und warum ihn nichts hielt (Merkliste 36). Ein Schreck in der Wand kommt später (P129).</summary>
    [Pruefung]
    public static void Kleine_Fehler_und_die_Ursache_jedes_Absturzes()
    {
        Solo("Freerider", 10, 10, 0, 12); Ist.Gleich(0, Gehalten, "ausgeschaltet rutscht keiner"); Gruende.Clear(); (KamSpaeter, NieGekommen) = (0, 0);
        var (tot, oben, _, _, _) = Solo("Freerider", 9, 9, 100, 40, null, u => u.Regeln.RutschtJe100 = .5); Ist.Wahr(tot > 0 && oben > 0 && Gehalten > 20, $"eingeschaltet rutschen viele und halten sich, {tot} tot, {oben} oben, {Gehalten} gehalten");
        Ist.Gleich(tot, Gruende.Count, "jeder Tote hat eine Ursache"); Ist.Wahr(Gruende.All(x => x is { Item1: Sturzgrund.ZuSchwer or Sturzgrund.GriffBricht or Sturzgrund.Ausgerutscht or Sturzgrund.Getroffen, Item2: Sturzhalt.OhneSeil }), "ohne Seil: " + string.Join(", ", Gruende.Distinct())); Ist.Wahr(Gruende.Any(x => x.Item1 == Sturzgrund.Ausgerutscht), "auch durch Ausrutschen");
        Ist.Wahr(KamSpaeter > 0, "der Schreck kommt später"); Ist.Gleich(0, NieGekommen, "und nie gar nicht");
        // Gleich oft mit und ohne Seil
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 2010, 7001); var u = Unterwegs.Baue(EigeneDaten.Value, welt); var g = welt.Gelaende; var st = Weg.Auf(g, g.Routen.First(x => x.Name == "Freerider"), BewegungHilfe.Regeln, false, welt.Jahr.Steht).Stellen.First(x => x.Klettern && x.Wert == 7); var w = new Zufall("rutscht"); int[] mal = new int[2]; double[] zeit = new double[2]; const int Oft = 1500;
        foreach (bool seil in new[] { false, true }) for (int i = 0; i < Oft; i++)
        {
            var k = Kletterer_(10, 10); k = new Kletterer { Nummer = i + 1, Geburtstag = k.Geburtstag, Koennen = k.Koennen }; var ko = new Kern.Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, w); var ge = new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, new[] { Teil.Helm, Teil.Seil, Teil.Felssicherung })) { KenntWeg = true };
            var e = u.Versuche(new[] { ge }, st, new Vorgehen { Seil = seil ? Seilart.Gesichert : Seilart.OhneSeil }, new DateOnly(2010, 9, 5), 10, w, new Stellenlauf()); if (e.Ausgang != Ausgang.Geschafft) continue; mal[seil ? 1 : 0] += e.Ausgerutscht.Count; if (seil && e.Ausgerutscht.Count > 0) { zeit[0] += e.Stunden; zeit[1]++; Ist.Wahr(e.Stuecke[0].Ausgerutscht > 0, "es kostet Kraft"); }
        }
        double soll = u.Regeln.Rutscht(st.LaengeM); foreach (int m in mal) Ist.Wahr(Math.Abs(m / (double)Oft - soll) < .06, $"gleich oft, {mal[0]} und {mal[1]} von {Oft}, erwartet {soll:0.00}");
    }

    /// <summary>Die Warnung rechnet wie die Stelle selbst (Merkliste 21). Vorher fehlte darin, dass der Kletterer dem ausweicht, was er erkennt.</summary>
    [Pruefung]
    public static void Die_Warnung_stimmt_mit_der_Stelle_ueberein()
    {
        double vor = 0, wirklich = 0, fehler = 0; foreach (var x in Stellen("Freerider", 8, 8, 1500)) { vor += x.Vorher; wirklich += x.Wirklich; fehler += x.Fehler * x.Fehler; } fehler = Math.Sqrt(fehler);
        Ist.Wahr(Math.Abs(vor - wirklich) < 4 * fehler, $"vorher {vor:0.000}, wirklich {wirklich:0.000} ± {fehler:0.000}");
        // Wer Absturzstellen besser erkennt, stürzt seltener, und das steht auch in der Warnung
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 2010, 7001); var u = Unterwegs.Baue(JahrTests.Daten, welt); var g = welt.Gelaende; var st = Weg.Auf(g, g.Routen.First(x => x.Name == "Freerider"), BewegungHilfe.Regeln, false, welt.Jahr.Steht).Stellen.First(x => x.Klettern && x.Wert == 7);
        double Sturz(int risiko) { var k = Kletterer_(8, 8); k.Koennen[(int)Faehigkeit.Risiko] = (byte)risiko; var ko = new Kern.Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, new Zufall(1)); return u.FrageNurKlettern(new[] { new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, new[] { Teil.Helm })) { KenntWeg = true } }, st, new Vorgehen { Seil = Seilart.OhneSeil }, new DateOnly(2010, 9, 5), 10, null).JeKletterer[0].Sturz; }
        double soll = u.Gefahren.Augen(Kern.Gefahren.Gefahrensorte.Sturz, 10) / u.Gefahren.Augen(Kern.Gefahren.Gefahrensorte.Sturz, 1); BewegungHilfe.Nahe(soll, Sturz(10) / Sturz(1), .02, "so viel seltener wie beim Würfeln"); Ist.Wahr(soll < .9, "das macht einen Unterschied");
        Console.WriteLine($"       Vorher zu viel oder zu wenig gewarnt: " + string.Join(", ", new[] { 3, 5, 8, 10 }.Select(r => $"Einschätzung {r}: Sturz {1 / u.Gefahren.Augen(Kern.Gefahren.Gefahrensorte.Sturz, r) - 1:+0%;-0%;0%}, Stein {1 / u.Gefahren.Augen(Kern.Gefahren.Gefahrensorte.Stein, r) - 1:+0%;-0%;0%}")));
    }

    /// <summary>Wer allein ist und ein Seil dabeihat, sichert sich selbst (P140). Wer ohne Seil gehen will, nimmt es nur zum Abseilen.</summary>
    [Pruefung]
    public static void Allein_mit_Seil_sichert_er_sich_selbst()
    {
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 1963, 7001); var u = Unterwegs.Baue(JahrTests.Daten, welt); var g = welt.Gelaende; var tag = new DateOnly(1963, 9, 5); var v = new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(JahrTests.Daten["lager"]), new Entscheidungsregeln(JahrTests.Daten["entscheiden_am_berg"]));
        var st = Weg.Auf(g, g.Routen.First(x => x.Name == "Freerider"), BewegungHilfe.Regeln, false, welt.Jahr.Steht).Stellen.First(x => x.Klettern && x.Wert == 7);
        Seilart Wie(bool ohneSeil, params string[] teile) { var k = Kletterer_(7, 7); var ko = new Kern.Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, new Zufall(1)); var m = new Mitglied(new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, teile)) { KenntWeg = true, NurFrei = true, NurOhneSeil = ohneSeil }, Wesen.Keines); return v.Stelle(new[] { m }, st, Technik.Ueblich, tag.ToDateTime(new TimeOnly(10, 0)))!.Wie.Seil; }
        Ist.Gleich(Seilart.Gesichert, Wie(false, Teil.Seil, Teil.Felssicherung), "mit Seil und Haken"); Ist.Gleich(Seilart.OhneSeil, Wie(false), "ohne beides geht es nur so"); Ist.Gleich(Seilart.OhneSeil, Wie(true, Teil.Seil, Teil.Felssicherung), "wer ohne Seil gehen will, bleibt dabei");
    }

    /// <summary>Gesetzte Bohrhaken stehen im Verlauf der Tour, sonst zählt jede gebohrte Linie als Direttissima (P193). Gewöhnliche Haken zählen extra.</summary>
    [Pruefung]
    public static void Bohrhaken_stehen_im_Verlauf()
    {
        // 1963 war hier noch keiner, und glatte Stellen gehen nur mit Bohrhaken
        double bohr = 0, haken = 0; int gemeldet = 0; foreach (var neu in BewegungHilfe.Welt(Ort.Yosemite, 1963, 1).Gelaende.Routen.Where(r => r.Jahr > 1970 && r.Felder.Length > 1 && r.Ziel.EndsWith("EL_CAPITAN", StringComparison.Ordinal))) for (int nr = 0; nr < 3 && bohr <= 0; nr++) { var a = Umkehrtouren.Lauf(new Umkehrtouren.Fall(Probetouren.Alle[3] with { Auf = neu.Id }, Zielgewicht.Gross, 7, 7, 8), nr, 7); bohr += a.Tour.Verlauf.Stuecke.Sum(s => s.Bohrhaken); haken += a.Tour.Verlauf.Stuecke.Sum(s => s.Haken); gemeldet += a.Tour.Ereignisse.Count(e => e.Kennung == "berg.bohrhaken"); }
        Ist.Wahr(bohr > 0 && haken > 0, $"{bohr:0.0} Bohrhaken, {haken:0.0} andere, {gemeldet} mal gemeldet");
    }

    /// <summary>Festsitzen in Stücken kostet dasselbe wie am Stück (P61).</summary>
    [Pruefung]
    public static void Festsitzen_zaehlt_nach_Stunden()
    {
        double Rest(params double[] stunden) { var ko = new Kern.Koerper(Kletterer_(6, 6), KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, new Zufall(1)); foreach (double h in stunden) KoerperHilfe.Regeln.SitzeFest(ko, new Rastplatz(Platzart.Zelt), new Umgebung(new DateOnly(1990, 5, 10), 7900, -15, -15), new Zufall(1), null, h); return ko.Energie; }
        double ganz = Rest(24), stuecke = Rest(8, 8, 8); BewegungHilfe.Nahe(ganz, stuecke, .3, "drei Stücke wie ein Tag"); Ist.Wahr(ganz < 99, $"es kostet Kraft, {ganz:0.0}");
    }
}
