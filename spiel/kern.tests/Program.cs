using System.Text;
using MountainMaster.Kern;
using MountainMaster.Tests;

Console.OutputEncoding = Encoding.UTF8;

Environment.SetEnvironmentVariable("MM_DEUTSCH", "1");      // geprüft wird weiter in beiden Sprachen, auch wenn das Spiel Deutsch noch nicht anbietet
string befehl = args.Length > 0 && !args[0].StartsWith("--") ? args[0] : "tests";
string? Option(string name) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }

try
{
    switch (befehl)
    {
        case "tests": return Option("--stueck") is { } stk ? Tests(null, Stuecke.Stueck(int.Parse(stk))) : Tests(Option("--filter"), Option("--klasse")?.Split(','));
        case "stuecke": Stuecke.Zeige(Console.Out); return 0;   // in welchen Stücken der ganze Lauf geht, STABIL
        case "proben": return Proben();
        case "alles": { int a = Tests(null); int b = Proben(); return a | b; }
        case "bruecke-stdio": return BrueckeStdio();
        case "dateien": { string w = Ort.Wurzel(Option("--repo")); using var ds = new Dateiserver(w, Karten.Nebenan(w)); ds.Fehlt += was => Console.Error.WriteLine("fehlt " + was); Console.WriteLine(ds.Adresse); Console.In.ReadToEnd(); return 0; }   // derselbe Dateiserver wie im Fenster, für die Proben der Oberfläche
        case "gleich": GleicheTouren.Lauf(int.Parse(Option("--zahl") ?? "20"), Console.Out); return 0;   // TEXTWERTE: endet dieselbe Tour gleich
        case "textwerte": Textwertliste.Lauf(int.Parse(Option("--zahl") ?? "1000"), int.Parse(Option("--fahrten") ?? "20"), Option("--nach") ?? Path.Combine(Ort.Wurzel(), "spiel", "TEXTWERTE.md"), Console.Out); return 0;   // was die Texte benutzen dürfen
        case "bergnamen":   // so heißen Routen und Stellen im Spiel. Je Zeile ein Name, nach einem Tabulator die Erstbegeher
            using (var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(args[1]))) { var b = new MountainMaster.Kern.Szenen.Bergnamen(d.RootElement); foreach (string z in File.ReadLines(args[2])) { var t = z.Split('\t'); Console.WriteLine(b.Menschen(t[0]) + "\t" + (t.Length > 1 ? b.Menschen(t[0], t[1]) : "")); } }
            return 0;
        case "titel": foreach (string z in File.ReadLines(args[1])) Console.WriteLine(MountainMaster.Kern.Seiten.Spiel.Titel.Englisch(z)); return 0;   // so heißen die Routen auf Englisch
        case "rueckzug": MountainMaster.Tests.Eichen.Bergmessung.Rueckzug(Option("--nur") ?? "nordwand7", int.Parse(Option("--zahl") ?? "1000"), Console.Out); return 0;   // umkehren oder weiter, FIX-13 Fund 49
        case "fix13": MountainMaster.Tests.Fix13KnoepfeTests.Zeige(Console.Out); return 0;   // FIX-13 über die Knöpfe
        case "tafel": MountainMaster.Tests.Eichen.Bergmessung.Setze = MountainMaster.Tests.Eichen.Flicken.Setze(Option("--setze"), Option("--ohne_flicken")); MountainMaster.Tests.Eichen.Bergmessung.Tafel(Option("--nur") ?? "", int.Parse(Option("--zahl") ?? "100"), Option("--welche") ?? "", Console.Out); return 0;   // nach Können und Charakter, EICHEN-D
        case "kartengefahr": MountainMaster.Tests.Eichen.Bergmessung.Setze = MountainMaster.Tests.Eichen.Flicken.Setze(Option("--setze"), Option("--ohne_flicken")); MountainMaster.Tests.Eichen.Kartengefahr.Zeige(Option("--nur") ?? "", Console.Out); return 0;
        case "wemgehoert": return MountainMaster.Tests.Eichen.Traegermischung.Zaehle(args[1], int.Parse(Option("--bis") ?? "2025"), double.Parse(Option("--minuten") ?? "15", System.Globalization.CultureInfo.InvariantCulture), long.Parse(Option("--saat") ?? "1"), Console.Out);   // EICHEN-Q: wem die Fahrten an Achttausendern in der Welt gehören
        case "berge": MountainMaster.Tests.Eichen.Bergmessung.OhneTeil = Option("--ohneteil") ?? MountainMaster.Tests.Eichen.Bergmessung.OhneTeil; MountainMaster.Tests.Eichen.Bergmessung.Mischung = args.Contains("--mischung"); MountainMaster.Tests.Eichen.Bergmessung.ImJahr = int.Parse(Option("--jahr") ?? "0"); MountainMaster.Tests.Eichen.Bergmessung.Spieler = Option("--spieler") ?? ""; MountainMaster.Tests.Eichen.Bergmessung.Setze = MountainMaster.Tests.Eichen.Flicken.Setze(Option("--setze"), Option("--ohne_flicken")); MountainMaster.Tests.Eichen.Bergmessung.OhneSauerstoff = args.Contains("--ohne"); MountainMaster.Tests.Eichen.Bergmessung.Gemischt = args.Contains("--gemischt"); MountainMaster.Tests.Eichen.Bergmessung.Wem = Enum.Parse<MountainMaster.Kern.Leiten.Traegerschaft>(Option("--wem") ?? "Freunde", true); MountainMaster.Tests.Eichen.Bergmessung.Lauf(Option("--nur") ?? "", int.Parse(Option("--zahl") ?? "1000"), int.Parse(Option("--expeditionen") ?? "20"), args.Contains("--genau"), Console.Out, int.Parse(Option("--ab") ?? "0")); if (Option("--spieler") is not null) Console.WriteLine($"     Spieler: {MountainMaster.Tests.Eichen.Bergmessung.Alleinfragen} mal gefragt, ob er allein weitergeht, {MountainMaster.Tests.Eichen.Bergmessung.AlleinObwohlAndere} mal davon waren andere noch dabei, {MountainMaster.Tests.Eichen.Bergmessung.StehtStill} mal stand die Gipfelgruppe fünf gute Tage still"); return 0;   // viele Touren je Berg mit einer Ursache je Tour, EICHEN-B
        case "schnell": MountainMaster.Tests.Eichen.Bergmessung.Schnellmessung(Option("--nur")!, double.Parse(Option("--hoehe") ?? "0"), int.Parse(Option("--jahr") ?? "0"), int.Parse(Option("--leute") ?? "2"), Console.Out); return 0;   // Punkt 21
        case "schaetzung": foreach (var berg in Option("--nur")!.Split(',')) MountainMaster.Tests.Eichen.Bergmessung.Schaetzung(berg, Console.Out); return 0;   // Punkt 20
        case "bergzeit": MountainMaster.Tests.Eichen.Bergmessung.Setze = MountainMaster.Tests.Eichen.Flicken.Setze(Option("--setze"), Option("--ohne_flicken")); MountainMaster.Tests.Eichen.Bergmessung.Zeiten(Option("--nur")!, Console.Out); return 0;   // Stelle für Stelle
        case "bergplan": MountainMaster.Tests.Eichen.Bergmessung.Setze = MountainMaster.Tests.Eichen.Flicken.Setze(Option("--setze"), Option("--ohne_flicken")); MountainMaster.Tests.Eichen.Bergmessung.Plan(Option("--nur")!, Console.Out); return 0;   // Lagerplätze, wie der Leiter sie sieht
        case "bergspur": MountainMaster.Tests.Eichen.Bergmessung.Gemischt = args.Contains("--gemischt"); MountainMaster.Tests.Eichen.Bergmessung.Mischung = args.Contains("--mischung"); MountainMaster.Tests.Eichen.Bergmessung.Setze = MountainMaster.Tests.Eichen.Flicken.Setze(Option("--setze"), Option("--ohne_flicken")); MountainMaster.Tests.Eichen.Bergmessung.Spur(Option("--nur")!, int.Parse(Option("--nr") ?? "0"), Option("--suche") ?? "", int.Parse(Option("--anzahl") ?? "1"), Console.Out); return 0;   // einzelne Touren Schritt für Schritt
        case "bergliste": MountainMaster.Tests.Eichen.Bergliste.Zeige(Option("--karte") ?? "", Option("--route") ?? "", Console.Out); return 0;   // was es zu messen gibt, EICHEN-B
        case "ganze-karten": return MountainMaster.Tests.GanzeTour.AlleKarten(int.Parse(Option("--ab") ?? "0"), int.Parse(Option("--zahl") ?? "1000"), Option("--nur"), Console.Out) == 0 ? 0 : 1;   // auf jeder Karte eine Tour
        case "ganze": MountainMaster.Tests.GanzeTour.Halt = Option("--halt"); MountainMaster.Tests.GanzeTour.LadeJe = int.Parse(Option("--laden-je") ?? "60"); return MountainMaster.Tests.GanzeTour.Lauf(int.Parse(Option("--ab") ?? "0"), int.Parse(Option("--zahl") ?? "10"), Option("--gebiet") is string ge ? int.Parse(ge) : null, Console.Out, Option("--nach")) == 0 ? 0 : 1;   // ganze Touren über die Brücke, S6.4
        case "protokoll-absturz": return ProtokollTests.StuerzeAb(Option("--pfad")!);   // Hilfe für ProtokollTests, stürzt mit Absicht ab
        case "tour": foreach (var t in MountainMaster.Tests.Bewegung.Probetouren.Alle) if (t.Name.Contains(args[1])) { var e = MountainMaster.Tests.Bewegung.Probetouren.Lauf(t, int.Parse(Option("--nr") ?? "0"), !args.Contains("--ruhig"), null, true, Console.Out); Console.WriteLine($"{e.Ende} {e.Gesamt:0.0} h"); } return 0;
        case "blick": foreach (var t in MountainMaster.Tests.Bewegung.Probetouren.Alle) if (args.Length > 1 && t.Name.Contains(args[1])) MountainMaster.Tests.Bewegung.Probetouren.Blick(t, Console.Out); return 0;
        case "abenteuerwelt": MountainMaster.Tests.Karriere.AbenteuerWeltTests.Dreissig_Jahre(int.Parse(Option("--leute") ?? "400"), int.Parse(Option("--bis") ?? "1993")); return 0;   // wer in der Karriere von selbst Abenteuer unternimmt (F31)
        case "touren": MountainMaster.Tests.Bewegung.Probetouren.Tabelle(int.Parse(Option("--zahl") ?? "1000"), !args.Contains("--ruhig"), Console.Out, Option("--stufe") is string st ? (Vorlagenstufe)int.Parse(st) : null, Option("--nur") ?? "", !args.Contains("--leer")); return 0;   // Vergleich aus dem Auftrag S3
        case "umkehr": MountainMaster.Tests.Entscheiden.Umkehrtouren.ErstAnders = !args.Contains("--ohne-erst"); MountainMaster.Tests.Entscheiden.Umkehrtouren.OhneRettung = args.Contains("--ohne-rettung"); if (Option("--nr") is string un) { foreach (var f in MountainMaster.Tests.Entscheiden.Umkehrtouren.Alle) if (f.Tour.Name.Contains(Option("--nur") ?? "")) { var e = MountainMaster.Tests.Entscheiden.Umkehrtouren.Lauf(f, int.Parse(un), int.Parse(Option("--stufe") ?? f.Passend.ToString()), Console.Out); Console.WriteLine($"{e.Stand} {e.Stunden:0.0} h"); } } else MountainMaster.Tests.Entscheiden.Umkehrtouren.Tabelle(int.Parse(Option("--zahl") ?? "1000"), Console.Out, Option("--nur") ?? "", Option("--stufe") is string us ? int.Parse(us) : null); return 0;   // mit Umkehren, Auftrag S4.1
        case "everest": if (args.Contains("--kraft")) { MountainMaster.Tests.Leiten.EverestProfil.Kraft(Console.Out, int.Parse(Option("--nr") ?? "0"), int.Parse(Option("--tag") ?? "35")); return 0; } if (args.Contains("--unten")) { MountainMaster.Tests.Leiten.EverestProfil.Unten(Console.Out, int.Parse(Option("--nr") ?? "0")); return 0; } if (args.Contains("--warum")) { MountainMaster.Tests.Leiten.EverestProfil.Warum(Console.Out); return 0; } if (args.Contains("--plaetze")) { MountainMaster.Tests.Leiten.EverestProfil.Plaetze(Console.Out); return 0; } if (args.Contains("--profil")) { MountainMaster.Tests.Leiten.EverestProfil.Zeige(Console.Out); return 0; } MountainMaster.Tests.Leiten.EverestKarte.Tabelle(int.Parse(Option("--zahl") ?? "10"), Console.Out, int.Parse(Option("--leute") ?? "0"), int.Parse(Option("--koennen") ?? "0"), args.Contains("--lang"), int.Parse(Option("--ab") ?? "0"), args.Contains("--nachrechnen")); return 0;   // Expeditionen auf der echten Karte, S4e
        case "schneemenge": MountainMaster.Tests.Welt.Schneemenge.Tabelle(Console.Out); if (Option("--welten") is string sw) MountainMaster.Tests.Welt.Schneemenge.Zonen(int.Parse(sw), Console.Out); return 0;   // LAWINEN L2
        case "kleine": MountainMaster.Tests.Gefahren.KleineLawinenTests.Zaehle(Option("--karte") ?? "massiv_03_broad_peak", Option("--route") ?? "BROAD_PEAK_LEICHTESTER", int.Parse(Option("--jahr") ?? "1985"), int.Parse(Option("--von") ?? "6"), int.Parse(Option("--bis") ?? "8"), Console.Out); return 0;   // LAWINEN L4
        case "begleiter": MountainMaster.Tests.Gefahren.LawinenflaecheTests.Begleiter(int.Parse(Option("--zahl") ?? "2000"), Console.Out); return 0;   // LAWINEN L5
        case "lawinenlage": MountainMaster.Tests.Eichen.Lawinenlage.Lauf(Option("--nur") ?? "everest,k2,broadpeak,annapurna,nordwand7,montblanc", int.Parse(Option("--welten") ?? "10"), Console.Out); return 0;   // LAWINEN
        case "abstieg": MountainMaster.Tests.Bewegung.Abstiegszeiger.Zeige(args[1], args[2], Console.Out); return 0;
        case "enden-alle": MountainMaster.Tests.Bewegung.Abstiegszeiger.Enden(Console.Out); return 0;
        case "neue-linien": MountainMaster.Tests.Bewegung.Linienprobe.Lauf(int.Parse(Option("--berge") ?? "30"), int.Parse(Option("--je") ?? "11"), Console.Out); return 0;
        case "ohne-ort": MountainMaster.Tests.Bewegung.Abstiegszeiger.OhneOrt(Console.Out); return 0;
        case "abstiege-blatt": foreach (string bk in Option("--nur") is "alle" ? Directory.GetFiles(Path.Combine(MountainMaster.Tests.Ort.Wurzel(), "daten", "etappen"), "*.mmeb").Select(x => Path.GetFileNameWithoutExtension(x)!).Order(StringComparer.Ordinal).ToArray() : (Option("--nur") ?? "massiv_06_eiger_moench_jungfrau").Split(',')) MountainMaster.Tests.Bewegung.Abstiegsprobe.Blatt(bk, int.Parse(Option("--jahr") ?? "2020"), Console.Out); return 0;   // Karte gegen Etappenblatt
        case "abstiege": MountainMaster.Tests.Bewegung.Abstiegsprobe.Lauf(Option("--nur") ?? "", int.Parse(Option("--jahr") ?? "2020"), Console.Out); return 0;   // der Weg hinunter für jede Route, FIX-13
        case "stufen": MountainMaster.Tests.Entscheiden.Umkehrtouren.Stufen(Console.Out, Option("--nur") ?? ""); return 0;   // P334, Auftrag S4.1
        case "linien": MountainMaster.Tests.Linien.Linienversuch.Zeige(args[1], Console.Out); return 0;   // zum Ansehen, S4.3
        case "enden": MountainMaster.Tests.Linien.Linienversuch.Enden(args[1], Console.Out); return 0;   // zum Ansehen, S4.5b
        case "kurze": MountainMaster.Tests.Linien.Linienversuch.Kurze(args[1], args[2], int.Parse(args[3]), Console.Out); return 0;   // zum Ansehen, S4.5b
        case "solo": { var e = MountainMaster.Tests.Fix12Tests.Solo(Option("--route") ?? "Freerider", int.Parse(Option("--fels") ?? "10"), int.Parse(Option("--nerven") ?? "8"), 0, int.Parse(Option("--zahl") ?? "1"), Console.Out, null, int.Parse(Option("--jahr") ?? "2010"), args.Contains("--seil"), !args.Contains("--wie-frueher")); Console.WriteLine($"tot {e.Tot}, oben {e.Oben}, vorher geglaubt {e.Geglaubt:0.00}, gewarnt {e.Zu} von {e.Fragen}, schwer verletzt {MountainMaster.Tests.Fix12Tests.Schwer}, {string.Join(", ", MountainMaster.Tests.Fix12Tests.Woran)}"); return 0; }
        case "stellen": foreach (var x in MountainMaster.Tests.Fix12Tests.Stellen(Option("--route") ?? "Freerider", int.Parse(Option("--fels") ?? "10"), int.Parse(Option("--nerven") ?? "8"), int.Parse(Option("--zahl") ?? "20000"), args.Contains("--seil"))) Console.WriteLine($"Stelle {x.Nr} Wert {x.Wert}: vorher {x.Vorher:0.00000}, wirklich {x.Wirklich:0.00000} ± {x.Fehler:0.00000}"); return 0;
        case "freerider": MountainMaster.Tests.Fix12Tests.Freerider(Console.Out, args.Skip(1).Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).DefaultIfEmpty(0).ToArray()); return 0;
        case "wert": MountainMaster.Tests.Wert.TourwertungTests.Tabelle(args[1], int.Parse(args[2]), Console.Out); return 0;   // zum Ansehen, S4.5
        case "lesen": MountainMaster.Tests.Lesezeug.Lesen.Lauf(Option("--nur") ?? "everest", int.Parse(Option("--saat") ?? "1"), Option("--sprache") ?? "en", Console.Out); return 0;   // ganze Expedition oder ganzes Abenteuer lesen, TEXTE 2
        case "szenen": MountainMaster.Tests.Szenen.Szenentouren.Zeige(Option("--nur") ?? "", long.Parse(Option("--saat") ?? "1"), (MountainMaster.Kern.Entscheiden.Spielweise)int.Parse(Option("--weise") ?? "0"), Console.Out, Option("--stufe") is string sst ? int.Parse(sst) : null, int.Parse(Option("--leute") ?? "2"), Option("--sprache") ?? "en", Option("--bricht") is string sbr ? int.Parse(sbr) : null, args.Contains("--andere")); return 0;   // zum Ansehen, S5.1
        case "abenteuer": if (args.Contains("--klima")) return MountainMaster.Tests.Abenteuer.Abenteuerlauf.Klima(Console.Out); if (args.Contains("--saetze")) return MountainMaster.Tests.Abenteuer.Abenteuerlauf.Saetze(Console.Out, int.Parse(Option("--zahl") ?? "20")); return MountainMaster.Tests.Abenteuer.Abenteuerlauf.Befehl(Console.Out, Option("--nur") ?? "", int.Parse(Option("--zahl") ?? "200"), int.Parse(Option("--koennen") ?? "0"), Option("--saat") is string abs ? int.Parse(abs) : null, args.Contains("--text"), args.Contains("--genau"));   // S8.1
        case "ganze-abenteuer": return MountainMaster.Tests.GanzeTour.Abenteuer(int.Parse(Option("--ab") ?? "0"), int.Parse(Option("--zahl") ?? "20"), Option("--nur"), Console.Out) == 0 ? 0 : 1;   // ganze Abenteuer über die Brücke, S8.2
        case "relief": return MountainMaster.Tests.Abenteuer.Reliefprobe.Lauf(args[1], Console.Out);   // Reliefkarten der Abenteuer, S8.2
        case "etappen": return MountainMaster.Tests.Karriere.Fern.Blattschreiber.Lauf(args.Length > 1 && !args[1].StartsWith("--") ? args[1] : "alle", Option("--nach"), args.Contains("--ohne-linien"), Console.Out, args.Contains("--neue"), args.Contains("--blicke"), args.Contains("--wege"), args.Contains("--stand"), args.Contains("--richtung"));   // Etappenblätter schreiben, WM-E
        case "blatt": MountainMaster.Tests.Karriere.Fern.Blattschreiber.Zeige(args[1], Console.Out); return 0;
        case "fern": if (args.Contains("--wetter")) { MountainMaster.Tests.Karriere.Fern.Fernwelt.Wettertage(Console.Out); return 0; }
            if (args.Contains("--aufschlagen")) { MountainMaster.Tests.Karriere.Fern.Fernwelt.Aufschlagen(Console.Out); return 0; }
            if (args.Contains("--welt")) { MountainMaster.Tests.Karriere.Fern.Fernwelt.Zeige(int.Parse(Option("--leute") ?? "1000"), int.Parse(Option("--zahl") ?? "300"), int.Parse(Option("--wochen") ?? "3"), args.Contains("--linien"), Console.Out, double.Parse(Option("--bis") ?? "9000")); return 0; }
            if (args.Contains("--expedition")) { MountainMaster.Tests.Karriere.Fern.Vergleich.Expeditionen(int.Parse(Option("--zahl") ?? "3"), int.Parse(Option("--leute") ?? "8"), int.Parse(Option("--traeger") ?? "8"), Console.Out); return 0; } if (Option("--paare") is { } gegend) { MountainMaster.Tests.Karriere.Fern.Vergleich.ZeigePaare(gegend, int.Parse(Option("--zahl") ?? "100"), double.Parse(Option("--bis") ?? "6500"), Console.Out); return 0; } if (args.Contains("--woche")) { MountainMaster.Tests.Karriere.Fern.Vergleich.Woche(Option("--nach") ?? Path.Combine(Ort.Wurzel(), "daten", "etappen"), int.Parse(Option("--zahl") ?? "300"), Console.Out, int.Parse(Option("--runden") ?? "3")); return 0; } if (args.Contains("--takt")) { MountainMaster.Tests.Karriere.Fern.Vergleich.Takt(Option("--nur") ?? "", Console.Out); return 0; } if (args.Contains("--blicke")) { MountainMaster.Tests.Karriere.Fern.Vergleich.Blicke(Option("--nur") ?? "", int.Parse(Option("--zahl") ?? "10"), Console.Out, double.Parse(Option("--grenze") ?? "1e-6", System.Globalization.CultureInfo.InvariantCulture)); return 0; } MountainMaster.Tests.Karriere.Fern.Vergleich.Zeige(Option("--nur") ?? "", int.Parse(Option("--zahl") ?? "100"), Console.Out); return 0;   // nah und fern vergleichen, WM-E
        case "leute": MountainMaster.Tests.Karriere.Leute.Leuteprobe.Lauf(int.Parse(Option("--jahre") ?? "50"), int.Parse(Option("--leute") ?? "843"), long.Parse(Option("--saat") ?? "1"), Console.Out); return 0;   // fünfzig Jahre ohne Spieler, WM-LEUTE
        case "beziehungen": MountainMaster.Tests.Karriere.Beziehungen.Laengsprobe.Lauf(int.Parse(Option("--jahre") ?? "50"), int.Parse(Option("--leute") ?? "843"), long.Parse(Option("--saat") ?? "1"), Console.Out); return 0;   // fünfzig Jahre ohne Spieler, WM-BEZIEHUNGEN
        case "alter": MountainMaster.Tests.Altersprobe.Lauf(int.Parse(Option("--touren") ?? "40"), Option("--welt") is { } aw ? int.Parse(aw) : 0, long.Parse(Option("--saat") ?? "1"), args.Contains("--verschleiss"), Console.Out); return 0;   // was das Alter kostet, Auftrag ALTER
        case "ereignisse" when Option("--gezielt") is not null: MountainMaster.Tests.Karriere.Ereignisse.Zielprobe.Lauf(Option("--gezielt")!, Option("--nach") ?? "", Console.Out, Option("--proben") ?? ""); return 0;
        case "ereignisse": MountainMaster.Tests.Karriere.Ereignisse.Ereignisprobe.Lauf(int.Parse(Option("--saat") ?? "1"), int.Parse(Option("--jahre") ?? "30"), int.Parse(Option("--leute") ?? "300"), Option("--nach") ?? "", Console.Out, Option("--proben") ?? ""); return 0;   // was der Spieler zuhause erlebt, WM-EREIGNISSE
        case "netze":   // wie steil und hoch die Wandnetze einer Karte sind (SPIELTEST-2, Punkt 15)
        { using var nk = new Spielkern(MountainMaster.Tests.Ort.Wurzel(), 1); nk.Starte(); nk.Betrete(args[1]); var ng = nk.Gelaende!; foreach (var nw in ng.Wandnetze) { var nf = nw.FeldJePunkt.Where(f => f >= 0 && ng.Wand[f] == nw.Nr + 1).Distinct().ToArray(); if (nf.Length < 40) continue; Console.WriteLine($"{nw.Nr} {nw.Name}: {nf.Length} Felder, {nf.Max(f => ng.ZMax[f]) - nf.Min(f => ng.ZMin[f]):0} m, {100.0 * nf.Count(f => ng.Steil[f] >= 60) / nf.Length:0} % ab 60 Grad, Mitte {nf.Average(f => (double)ng.Steil[f]):0} Grad, Routen {ng.Routen.Count(r => r.Felder.Count(f => ng.Wand[f] == nw.Nr + 1) * 2 > r.Felder.Length)}"); } return 0; }
        case "spieltest": MountainMaster.Tests.Spieltest.Stufe = Option("--stufe"); return MountainMaster.Tests.Spieltest.Lauf(args[1], int.Parse(Option("--ab") ?? "0"), int.Parse(Option("--zahl") ?? "1"), Console.Out) == 0 ? 0 : 1;   // die Tour des Auftraggebers, SPIELTEST-1
        case "ganze-kindheit": return MountainMaster.Tests.GanzeKindheit.Lauf(int.Parse(Option("--ab") ?? "0"), int.Parse(Option("--zahl") ?? "7"), Option("--region"), !args.Contains("--wild"), int.Parse(Option("--laden") ?? "0"), args.Contains("--zeigen"), Option("--bis") ?? "", Console.Out, Option("--nur") ?? "", int.Parse(Option("--wahl") ?? "-1"), args.Contains("--stark"), int.Parse(Option("--eigene") ?? "0")) == 0 ? 0 : 1;   // die Kindheit über die Brücke, WM-KIND
        case "kinderkoepfe": Console.WriteLine(MountainMaster.Tests.Karriere.Leute.Kinderprobe.Koepfe(4, 7, 9, 11, 13, 15, 17, 18, 30).ToJsonString()); return 0;   // dasselbe Gesicht in jedem Alter, P313
        case "kinderwege": MountainMaster.Tests.Karriere.Leute.Kinderprobe.Zeige(args[1], Console.Out); return 0;   // feste Touren der Kindheit, WM-KIND
        case "wm-leute-stand": return MountainMaster.Tests.Karriere.Leuteseitenstand.Schreibe(args[1], int.Parse(Option("--leute") ?? "300"), int.Parse(Option("--jahre") ?? "4"), long.Parse(Option("--saat") ?? "5"));   // Spielstände für probe_wm_leute.py
        case "zeit": return args.Contains("--tempo") ? MountainMaster.Tests.Karriere.Zeit.Zeitprobe.Tempo((Option("--jahre") ?? "1963,2013").Split(',').Select(int.Parse).ToArray(), int.Parse(Option("--leute") ?? "1000"), int.Parse(Option("--dazu") ?? "300"), Console.Out) : MountainMaster.Tests.Karriere.Zeit.Zeitprobe.Welt(int.Parse(Option("--von") ?? "1963"), int.Parse(Option("--bis") ?? "1973"), int.Parse(Option("--leute") ?? "1000"), long.Parse(Option("--saat") ?? "1"), Console.Out);   // Welt ohne Spieler und Tempo, WM-ZEIT
        case "planung": if (Option("--gleich") is string gl) return MountainMaster.Tests.Karriere.Planung.Planungsprobe.Gleich(int.Parse(Option("--leute") ?? "160"), DateOnly.Parse(gl), DateOnly.Parse(Option("--ende") ?? "1965-01-01"), Console.Out); return args.Contains("--blaetter") ? MountainMaster.Tests.Karriere.Planung.Planungsprobe.Blaetter(Console.Out) : MountainMaster.Tests.Karriere.Planung.Planungsprobe.Welt(int.Parse(Option("--bis") ?? "2012"), int.Parse(Option("--leute") ?? "1000"), long.Parse(Option("--saat") ?? "1"), Console.Out);   // wohin die Leute fahren und was platzt, WM-PLANUNG
        case "zufall": return MountainMaster.Tests.Suchlauf.Zufallslauf.Lauf(args.Length > 1 && !args[1].StartsWith("--") ? args[1] : "expedition", int.Parse(Option("--nr") ?? Option("--ab") ?? "0"), Option("--nr") is null ? int.Parse(Option("--zahl") ?? "200") : 1, Console.Out, args.Contains("--spur"));   // sucht Abstürze, FIX-6
        case "blindprobe": MountainMaster.Tests.Linien.Blindprobe.Lauf(Console.Out, Option("--schreib")); return 0;   // P136, Auftrag S4
        case "bruecke-liste": Console.Write(new Spielkern(Ort.Wurzel(Option("--repo")), 1).Bruecke.Beschreibung()); return 0;
        default:
            Console.WriteLine("Befehle: tests [--filter TEXT] | proben [--filter TEXT] [--python PFAD] | alles | touren [--zahl N] [--ruhig] [--stufe 4 bis 8] | bruecke-stdio | bruecke-liste   (dazu --repo PFAD)");
            return 2;
    }
}
catch (Exception e)
{
    Console.WriteLine("FEHLER: " + e.Message); if (args.Contains("--spur")) Console.WriteLine(e);
    return 2;
}

int Tests(string? filter, IEnumerable<string>? klassen = null)
{
    Ort.Wurzel(Option("--repo"));
    if (Option("--repo") is string r) Directory.SetCurrentDirectory(r);
    Console.WriteLine($"Prüfungen des Kerns ({Environment.OSVersion.Platform}, .NET {Environment.Version})");
    var genau = klassen?.ToHashSet(StringComparer.Ordinal);
    var (gruen, rot, faelltAus, tempo) = PruefungLauf.Alle(genau is not null ? n => genau.Contains(n[..n.IndexOf('.')]) : filter is null ? null : n => n.Contains(filter, StringComparison.OrdinalIgnoreCase));
    Console.WriteLine();
    Console.WriteLine($"{gruen} in Ordnung, {rot} ROT, {faelltAus} fällt aus");
    return rot == 0 ? 0 : 1;
}

int Proben()
{
    string wurzel = Ort.Wurzel(Option("--repo"));
    var tempo = new Tempo();
    Console.WriteLine("Probenvergleich Python gegen C#");
    var erg = Probenvergleich.Alle(wurzel, Option("--python"), Console.Out, tempo, Option("--filter"));
    Console.WriteLine();
    Console.WriteLine("Zeiten");
    foreach (var m in tempo.Messungen) Console.WriteLine("  " + m);
    bool alleGruen = erg.All(e => e.Gruen);
    Console.WriteLine(alleGruen ? "Alle Proben gleich und schnell genug." : "ROT: mindestens eine Probe ist verschieden oder zu langsam.");
    return alleGruen ? 0 : 1;
}

// Hilfe für den Test der Oberfläche unter Linux: liest je Zeile eine Nachricht von stdin und schreibt jede Antwort als eine Zeile nach stdout.
int BrueckeStdio()
{
    using var kern = new Spielkern(Ort.Wurzel(Option("--repo")), long.Parse(Option("--saat") ?? "1"), null, Option("--einstellungen"));
    kern.Starte(Option("--gegend") ?? Ort.Yosemite);
    kern.Bruecke.AnOberflaeche += t => Console.Out.WriteLine(t);
    string? zeile;
    while ((zeile = Console.In.ReadLine()) is not null)
    {
        if (zeile.StartsWith("!not ")) { Console.Error.WriteLine("     Notlage " + zeile[5..] + ": " + MountainMaster.Tests.Rettung.Notprobe.Tu(kern, zeile[5..])); continue; }          // nur für probe_rettung.py
        if (zeile.StartsWith("!karriere ")) { MountainMaster.Tests.Seiten.Karrierestart.Zeige(kern, zeile[10..]); Console.Out.Flush(); continue; }   // der Startweg in den World Mode, nur für die Proben
        kern.Bruecke.VonOberflaeche(zeile);
        Console.Out.Flush();
    }
    return 0;
}
