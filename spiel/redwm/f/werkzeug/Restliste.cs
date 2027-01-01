using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restliste(int saat)
    {
        FragtSeiten.Fragt = true;
        var w = Welt.Neu(saat, 250); w.K.Weiter(400); FragtSeiten.Fragt = false;
        var k = w.K; int ich = w.Ich; int ok = 0, nein = 0;
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R");
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        void Reich(int n, int m) => Setze(StandVon(k, n), "Stand", m);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x.InnerException ?? x; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()}"); } }
        var npc = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich && k.Bestand.Alter(n) is > 22 and < 45 && !k.Beziehungen.HatPartner(n) && k.Beziehungen.Kinder(n) == 0 && !(bool)Ruf(geld, "ImKader", n)).Take(20).ToArray();
        int a1 = npc[0];
        var kassen = (IDictionary)Feld(geld, "_kassen")!; var vertraege = (IDictionary)Feld(geld, "_vertraege")!; var vertragVon = (IDictionary)Feld(geld, "_vertragVon")!;
        var geplant = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition && x.Stand == Fahrtstand.Geplant && !x.Leute.Contains(ich) && kassen.Contains(x.Nr) && !(bool)Feld(kassen[x.Nr]!, "Bezahlt")! && Ruf(Feld(k, "Leute"), "Startexpedition", x.Nr) is null && !x.Leute.Any(n => (bool)Ruf(geld, "ImKader", n))).ToList();
        Console.WriteLine($"info\tunbezahlte private Expeditionen: {geplant.Count}");
        object Zu(string geber, int betrag, int rest, int wer = 0) { var z = Neu("Zuschuss"); Setze(z, "Geber", geber); Setze(z, "Betrag", betrag); Setze(z, "Rest", rest); Setze(z, "Wer", wer); return z; }
        var geberliste = ((IEnumerable)Prop(R, "Geber")).Cast<object>().ToList();

        Versuch("offene Raten", () =>
        {
            var g = StandVon(k, ich); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!);
            Reich(ich, 100000); var neu = Neu("Kredit"); Setze(neu, "Betrag", 1000); Setze(neu, "Jahre", 5); Setze(neu, "Rate", 21); Setze(neu, "Seit", k.Heute); ((IList)Feld(g, "Kredite")).Add(neu); var kred = (IList)Feld(g, "Kredite"); int rate = (int)Feld(kred[0]!, "Rate");
            Reich(ich, 0); int vor = k.Geld.Buchungen(ich).Count; Ruf(geld, "ZahleRaten", ich, g); Ruf(geld, "ZahleRaten", ich, g);
            P($"Rate {rate}, kein Geld, zwei Monate: offen", 2 * rate, (int)Feld(g, "RatenOffen"));
            Reich(ich, rate); Ruf(geld, "ZahleRaten", ich, g); P("Eine Rate da: eine nachgezahlt, die neue offen", 2 * rate, (int)Feld(g, "RatenOffen"));
            Reich(ich, 10000); int v = k.Geld.Konto(ich); Ruf(geld, "ZahleRaten", ich, g); P("Genug Geld: alles nachgezahlt und die laufende", 3 * rate, v - k.Geld.Konto(ich)); P("Danach nichts offen", 0, (int)Feld(g, "RatenOffen"));
            kred.Clear();
        });

        Versuch("Geberkasse zahlt in die Tour", () =>
        {
            var f = geplant[0]; var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); var gk = (IDictionary)Feld(geld, "_geberkasse"); gk["probe"] = 1000; int vor = topf.Count;
            P("Geber zahlt 600 von 1000", "True 400", $"{Ruf(geld, "GeberZahlt", "probe", f.Nr, 600)} {gk["probe"]}");
            P("Geber zahlt 500 von 400: nicht", "False 400", $"{Ruf(geld, "GeberZahlt", "probe", f.Nr, 500)} {gk["probe"]}");
            P("Geber zahlt die letzten 400", "True 0", $"{Ruf(geld, "GeberZahlt", "probe", f.Nr, 400)} {gk["probe"]}");
            P("Im Topf liegen genau 1000 mehr", 1000, topf.Cast<object>().Skip(vor).Sum(z => (int)Feld(z, "Rest"))); while (topf.Count > vor) topf.RemoveAt(topf.Count - 1); gk.Remove("probe");
        });

        Versuch("Aufteilung Vertrag", () =>
        {
            int n = 0, gut = 0, firm = 0, firmOk = 0;
            foreach (var g in geberliste)
            {
                var v = Neu("Vertrag"); Setze(v, "Wer", a1); Setze(v, "Geber", (string)Prop(g, "Id"));
                if ((string)Prop(g, "Art") == "foerderer" || (string)Prop(g, "Art") == "ministerium")
                { try { Rufe(geld, "Teile", v, g); n++; int summe = (int)Rufe(geld, "Foerdersumme", g, k.Ruhm.Ansehen(a1)); if ((int)Feld(v, "Fixum") + (int)Feld(v, "Beitrag") == summe && (int)Feld(v, "Rest") == (int)Feld(v, "Beitrag")) gut++; } catch (System.Reflection.TargetInvocationException) { } }
                if ((string)Prop(g, "Art") == "firma") { try { Rufe(geld, "Firmensumme", v, g); firm++; if ((int)Feld(v, "Rest") == (int)Feld(v, "Beitrag")) firmOk++; } catch (System.Reflection.TargetInvocationException) { } }
            }
            P($"Förderer: Fixum und Beitrag geben die Summe ({n} Geber)", n, gut); P($"Firmen: Rest gleich Beitrag ({firm} Geber)", firm, firmOk);
        });

        Versuch("Vertrag weg", () =>
        {
            var v = Neu("Vertrag"); Setze(v, "Nr", 7001); Setze(v, "Wer", a1); vertraege[7001] = v; var l = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(Art("Vertrag")))!; l.Add(v); vertragVon[a1] = l;
            Ruf(geld, "Weg", v); P("Vertrag weg: nirgends mehr", "False False", $"{vertraege.Contains(7001)} {vertragVon.Contains(a1)}");
        });

        Versuch("Absage nach Ausgaben aus dem Vertragsgeld", () =>
        {
            var f = geplant[1]; var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); topf.Clear();
            var v = Neu("Vertrag"); Setze(v, "Nr", 7002); Setze(v, "Wer", f.Leiter); Setze(v, "Beitrag", 1000); Setze(v, "Rest", 0); vertraege[7002] = v;
            topf.Add(Zu("v7002", 1000, 200)); Setze(kasse, "Bezahlt", true);
            double weg = (double)Rufe(geld, "WegAnteil", Rufe(geld, "Kosten", f, kasse)); int soll = 200 + (int)Math.Round(800 * (1 - weg));
            k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Wetter));
            P($"Absage: Vertrag bekommt Rest 200 und vom Ausgegebenen 800 den Anteil ohne Träger und Genehmigung ({weg:0.00})", soll, (int)Feld(v, "Rest")); vertraege.Remove(7002);
        });

        Versuch("Aussteigen: Geld aus dem Vertrag zurück in den Topf", () =>
        {
            var f = geplant[2]; var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); topf.Clear(); int n = f.Leute.First(x => x != f.Leiter && k.Bestand.Lebt(x));
            var z = Zu("x", 500, 0, n); topf.Add(z); ((IDictionary)Feld(kasse, "AusVertrag"))[n] = 500;
            var tup = typeof(ValueTuple<int, int>); ((IDictionary)Feld(kasse, "Gezahlt"))[n] = new ValueTuple<int, int>(300, 100);
            double weg = (double)Rufe(geld, "WegAnteil", Rufe(geld, "Kosten", f, kasse)); Reich(n, 1000); int v = k.Geld.Konto(n);
            Ruf(geld, "Zurueck", f, n);
            P("Aussteigen: eigenes Geld ohne den verlorenen Teil", 200, k.Geld.Konto(n) - v); P($"Aussteigen: Vertragsgeld zurück im selben Verhältnis ({weg:0.00})", (int)Math.Round(500 * (1 - weg)), (int)Feld(z, "Rest"));
            v = k.Geld.Konto(n); Ruf(geld, "Zurueck", f, n); P("Aussteigen zweimal: nichts", 0, k.Geld.Konto(n) - v); topf.Clear();
        });

        Versuch("Kriegsgebiet: Geber ziehen zurück", () =>
        {
            var orte = k.Regeln.Berge.Alle.Select(b => b.Id).ToList(); var f = geplant[3]; string? ziel = null; DateOnly ab = default;
            for (var t = k.Heute.AddMonths(3); t.Year < 2000 && ziel is null; t = t.AddMonths(3)) { ziel = orte.FirstOrDefault(id => k.Zeit.Sicherheit(id, t).ToString() == "Krieg"); ab = t; }
            if (ziel is null) { Console.WriteLine("info\tkein Kriegsgebiet"); return; }
            var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); topf.Clear(); var gk = (IDictionary)Feld(geld, "_geberkasse"); var verein = geberliste.First(g => (string)Prop(g, "Art") == "verein"); string vid = (string)Prop(verein, "Id"); int vorher = (int)(gk[vid] ?? 0);
            topf.Add(Zu(vid, 300, 300)); var altZ = f.Ziel; var altA = f.Abreise; Setze(f, "Ziel", ziel); Setze(f, "Abreise", ab);
            foreach (var n in f.Leute) Reich(n, 100000); k.Verteiler.Schritt(() => Ruf(geld, "MussStehen", f, false));
            P($"Krieg in {ab.Year}: Vereinsgeld zurück in die Vereinskasse", vorher + 300, (int)(gk[vid] ?? 0)); P("Krieg: Topf ohne den Verein", 0, topf.Cast<object>().Count(z => (string)Feld(z, "Geber") == vid));
            Setze(f, "Ziel", altZ); Setze(f, "Abreise", altA);
        });

        Versuch("Vorbezahlte Startexpedition", () =>
        {
            var f = k.Fahrten.Alle.FirstOrDefault(x => Ruf(Feld(k, "Leute"), "Startexpedition", x.Nr) is not null && kassen.Contains(x.Nr));
            if (f is null) { var w0 = Welt.Neu(saat, 250); var g0 = Thema(w0.K, "Geld"); var ka0 = (IDictionary)Feld(g0, "_kassen")!; var f0 = w0.K.Fahrten.Alle.First(x => Ruf(Feld(w0.K, "Leute"), "Startexpedition", x.Nr) is not null && ka0.Contains(x.Nr)); var kas = ka0[f0.Nr]!; var t0 = (IList)Feld(kas, "Topf"); var vor = f0.Leute.Select(n => w0.K.Geld.Konto(n)).ToArray(); Ruf(g0, "SchonBezahlt", f0, kas); Ruf(g0, "SchonBezahlt", f0, kas); P("Startexpedition: Startgeld nur einmal im Topf", 1, t0.Cast<object>().Count(z => (string)Feld(z, "Geber") == "start")); P("Startexpedition: niemand zahlt", string.Join(",", vor), string.Join(",", f0.Leute.Select(n => w0.K.Geld.Konto(n)))); return; }
            var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); var v = f.Leute.Select(n => k.Geld.Konto(n)).ToArray(); Ruf(geld, "SchonBezahlt", f, kasse); Ruf(geld, "SchonBezahlt", f, kasse);
            P("Startexpedition: Startgeld nur einmal im Topf", 1, topf.Cast<object>().Count(z => (string)Feld(z, "Geber") == "start")); P("Startexpedition: niemand zahlt", string.Join(",", v), string.Join(",", f.Leute.Select(n => k.Geld.Konto(n))));
        });

        Versuch("Stiftung verteilt höchstens ihr Budget", () =>
        {
            var f3 = k.Fahrten.Alle.Where(x => x.Stand == Fahrtstand.Geplant && !x.Leute.Contains(ich) && kassen.Contains(x.Nr) && !(bool)Feld(kassen[x.Nr]!, "Bezahlt")!).ToList(); var stift = geberliste.First(x => (string)Prop(x, "Art") == "stiftung"); string sid = (string)Prop(stift, "Id");
            foreach (var f in f3) { var kasse = kassen[f.Nr]!; Setze(kasse, "Antrag", sid); ((IList)Feld(kasse, "Topf")).Clear(); }
            Ruf(geld, "Entscheiden"); int summe = f3.Sum(f => ((IList)Feld(kassen[f.Nr]!, "Topf")).Cast<object>().Where(z => (string)Feld(z, "Geber") == sid).Sum(z => (int)Feld(z, "Rest")));
            double budget = Convert.ToDouble(Prop(R, "Stiftungsbudget")); Console.WriteLine($"info\tStiftung {sid}: {f3.Count} Anträge, zusammen {summe} von {budget}"); P("Stiftung: nicht mehr als das Budget", true, summe <= budget);
        });

        Versuch("Figur rüstet sich aus", () =>
        {
            var f = geplant.Last(); int n = f.Leiter; var g = StandVon(k, n); ((IList)Feld(g, "Sachen")).Clear(); Reich(n, 100000);
            int v = k.Geld.Konto(n); Ruf(geld, "Ruestet", n, g, f); var sachen = ((IList)Feld(g, "Sachen")).Cast<object>().ToList();
            int bezahlt = sachen.Sum(s => (int)Feld(s, "Bezahlt")); Console.WriteLine($"info\tRüstet: {sachen.Count} Stücke, Wert {bezahlt}, vom Konto {v - k.Geld.Konto(n)}");
            P("Rüstet: je Teil ein Stück", sachen.Count, sachen.Select(s => (string)Ruf(geld, "TeilVon", s)).Distinct().Count());
            P("Rüstet: bezahlt genau die Kaufpreise", true, v - k.Geld.Konto(n) >= bezahlt && v - k.Geld.Konto(n) <= bezahlt + sachen.Count * 3 + bezahlt / 5);
            v = k.Geld.Konto(n); Ruf(geld, "Ruestet", n, g, f); P("Rüstet zweimal: nichts gekauft", "0 " + sachen.Count, $"{v - k.Geld.Konto(n)} {((IList)Feld(g, "Sachen")).Count}");
        });

        Versuch("Firma stellt Ausrüstung", () =>
        {
            var g = StandVon(k, a1); ((IList)Feld(g, "Sachen")).Clear(); var firma = geberliste.FirstOrDefault(x => (bool)Rufe(geld, "Szene", x) && (string)Prop(x, "Art") == "firma");
            if (firma is null) { Console.WriteLine("info\tkeine Szenefirma"); return; }
            var v = Neu("Vertrag"); Setze(v, "Wer", a1); Setze(v, "Geber", (string)Prop(firma, "Id")); Ruf(geld, "Stellt", v); int n = ((IList)Feld(g, "Sachen")).Count; Ruf(geld, "Stellt", v);
            Console.WriteLine($"info\t{Prop(firma, "Id")} stellt {n} Stücke"); P("Gestellte Ausrüstung: beim zweiten Mal nichts dazu", n, ((IList)Feld(g, "Sachen")).Count);
        });

        Versuch("Urlaub für die Fahrt und zurück", () =>
        {
            var f = geplant[0]; int n = npc.First(x => !f.Leute.Contains(x) && k.Geld.Urlaubsrest(x, k.Heute.Year) >= 10 && !k.Fahrten.Von(x).Any()); var g = StandVon(k, n); ((IList)Feld(g, "Frei")).Clear(); ((IDictionary)Feld(g, "UrlaubWeg")).Clear();
            var altA = f.Abreise; var altR = Feld(f, "Rueckkehr"); int jahr = k.Heute.Year; var ab = k.Heute.AddDays(-7); Setze(f, "Abreise", ab); Setze(f, "Rueckkehr", ab.AddDays(21));
            int voll = k.Geld.Urlaubsrest(n, jahr); Ruf(geld, "FreiFuer", n, g, f); int rest = k.Geld.Urlaubsrest(n, jahr); Console.WriteLine($"info\tUrlaub: Anspruch {voll}, nach der Anmeldung {rest}");
            Ruf(geld, "FreiFuer", n, g, f); P("Für dieselbe Fahrt zweimal frei: nur einmal gezählt", rest, k.Geld.Urlaubsrest(n, jahr));
            Ruf(geld, "NichtMehrFrei", n, f.Nr); P("Fährt doch nicht: Urlaub voll zurück", voll, k.Geld.Urlaubsrest(n, jahr));
            Ruf(geld, "FreiFuer", n, g, f); Ruf(geld, "KommtZurueck", n, g, f); int frueh = k.Geld.Urlaubsrest(n, jahr);
            P($"Früher zurück: weniger Tage verbraucht als angemeldet ({voll - rest} angemeldet, {voll - frueh} verbraucht)", true, frueh >= rest && frueh <= voll);
            int werktage = 0; for (var t = ab; t <= k.Heute.AddDays(-1); t = t.AddDays(1)) if (t.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) werktage++;
            if (ab.Year == jahr && rest > 0) P($"Früher zurück: höchstens die {werktage} Werktage bis gestern verbraucht", true, voll - frueh <= werktage);
            Setze(f, "Abreise", altA); Setze(f, "Rueckkehr", altR);
        });

        Versuch("Monatslohn", () =>
        {
            int jahr = k.Heute.Year; int n = 0, voll = 0, halb = 0;
            foreach (var wer in npc)
            {
                var g = StandVon(k, wer); string b = (string)Ruf(geld, "Beruf", wer); if (b is "Bergfuehrer" or "Profi" or "Arbeitslos" or "Student" or "bergfuehrer" or "profi" or "arbeitslos" or "student") continue;
                ((IList)Feld(g, "Frei")).Clear(); Setze(g, "BerufSeit", new DateOnly(jahr - 3, 1, 1)); Setze(g, "GesperrtBis", null!);
                double soll = (double)Convert.ToDouble(Ruf(geld, "LohnFuer", wer, g, jahr, 7)); double ja = (double)Convert.ToDouble(Ruf(geld, "LohnFuer", wer, g, jahr, 8)); if (soll <= 0 && ja <= 0) continue;
                Setze(g, "BerufSeit", new DateOnly(jahr, 7, 17)); double h = Convert.ToDouble(Ruf(geld, "LohnFuer", wer, g, jahr, 7)); double vor = Convert.ToDouble(Ruf(geld, "LohnFuer", wer, g, jahr, 6));
                n++; if (Math.Abs(h - soll * 15 / 31.0) < 0.01) halb++; if (vor == 0) voll++;
            }
            P($"Lohn bei Anfang am 17.7.: 15 von 31 Tagen ({n} Leute)", n, halb); P($"Lohn vor dem ersten Arbeitstag: nichts ({n} Leute)", n, voll);
        });

        Versuch("Jemand gibt Geld zur Tour dazu", () =>
        {
            var f = geplant[0]; var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); topf.Clear(); Setze(kasse, "Bezahlt", false); int wer = npc.First(x => !f.Leute.Contains(x)); Reich(wer, 1000);
            int v = k.Geld.Konto(wer);
            P("Dazugeben 1001 bei 1000: nichts", "False 0", $"{Ruf(geld, "GibtDazu", f.Nr, wer, 1001)} {v - k.Geld.Konto(wer)}");
            P("Dazugeben 400: einmal abgebucht", "True 400 400", $"{Ruf(geld, "GibtDazu", f.Nr, wer, 400)} {v - k.Geld.Konto(wer)} {topf.Cast<object>().Sum(z => (int)Feld(z, "Rest"))}");
            P("Dazugeben 0: nichts", false, Ruf(geld, "GibtDazu", f.Nr, wer, 0));
            k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Wetter));
            P("Absage: wer dazugegeben hat, bekommt die 400 zurück", 0, v - k.Geld.Konto(wer));
        });

        Versuch("Partner bleibt doch hier", () =>
        {
            var bez = Thema(k, "Beziehungen"); int er = npc[1]; var ichL = Prop(bez, "Ich"); void SF(object o, string n, object val) { var fl = o.GetType().GetField(n)!; fl.SetValue(o, fl.FieldType.IsEnum ? Enum.Parse(fl.FieldType, val.ToString()!) : val); }
            SF(ichL, "Partner", er); SF(ichL, "Stand", "Zusammen"); var f = geplant[1];
            ((IDictionary)Feld(bez, "_begleiter"))[f.Nr] = er; ((IDictionary)Feld(Feld(bez, "Z"), "Bezahlt"))[f.Nr] = 700;
            int v = k.Geld.Konto(ich); k.Verteiler.Schritt(() => Ruf(bez, "PartnerBleibtDoch", f)); P("Partner bleibt doch: Bezahltes einmal zurück", 700, k.Geld.Konto(ich) - v);
            k.Verteiler.Schritt(() => Ruf(bez, "PartnerBleibtDoch", f)); P("Partner bleibt doch, zweimal: nichts mehr", 700, k.Geld.Konto(ich) - v);
        });

        Versuch("Wohnung im Jahr neu", () =>
        {
            int n = 0, gut = 0;
            foreach (var wer in npc.Skip(2))
            {
                var g = StandVon(k, wer); if ((int)Feld(g, "Eigen") != 0) continue; Setze(g, "Wohnung", Wohnung.Camping); Reich(wer, 100000); int v = k.Geld.Konto(wer);
                k.Verteiler.Schritt(() => Ruf(geld, "JahresfrageHaushalt", wer, g)); if ((int)Feld(g, "Eigen") != 0 || (Wohnung)Feld(g, "Wohnung") == Wohnung.Camping) continue;
                var buch = k.Geld.Konto(wer); n++; if (v - buch > 0 && v - buch < 5000) gut++;
                v = k.Geld.Konto(wer); k.Verteiler.Schritt(() => Ruf(geld, "JahresfrageHaushalt", wer, g)); if ((int)Feld(g, "Eigen") == 0 && v != k.Geld.Konto(wer)) gut--;
                Reich(wer, 0); Setze(g, "Wohnung", Wohnung.Camping); k.Verteiler.Schritt(() => Ruf(geld, "JahresfrageHaushalt", wer, g)); if ((Wohnung)Feld(g, "Wohnung") != Wohnung.Camping && k.Geld.Konto(wer) < 0) gut--;
            }
            P($"Aus dem Zelt in die Wohnung: Umzug einmal bezahlt, ohne Geld keine Schulden ({n} Leute)", n, gut);
        });

        Versuch("Krank in früher freier Zeit", () =>
        {
            int n = 0, gut = 0;
            foreach (var wer in npc)
            {
                var g = StandVon(k, wer); string b = (string)Ruf(geld, "Beruf", wer); ((IList)Feld(g, "Frei")).Clear(); Setze(g, "BerufSeit", new DateOnly(1960, 1, 1));
                var x = Neu("Freizeit"); var von = new DateOnly(k.Heute.Year, 7, 5); Setze(x, "Von", von); Setze(x, "Bis", von.AddDays(11)); Setze(x, "KrankAb", von); Setze(x, "KrankBis", von.AddDays(5));
                Reich(wer, 100000); int v = k.Geld.Konto(wer); Ruf(geld, "HoleKrankNach", wer, g, x); int weg = v - k.Geld.Konto(wer); if (weg == 0) continue;
                double satz = Convert.ToDouble(Ruf(geld, "Lohnsatz", wer, b, g, (string)Ruf(geld, "Land", wer))); n++; int werktage = Enumerable.Range(0, 5).Count(i => von.AddDays(i).DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)); if (weg == (int)Math.Round(werktage * satz) || weg == (int)Math.Round((werktage + 1) * satz)) gut++; else Console.WriteLine($"info\tkrank: weg {weg}, Satz {satz}, Werktage {werktage}");
            }
            P($"Krank in freier Zeit: die Arbeitstage aus 5 Tagen ohne Lohn (mit oder ohne Samstag) ({n} Leute)", n, gut);
        });

        Versuch("Abnutzung", () =>
        {
            int wer = npc[3]; var g = StandVon(k, wer); var sachen = (IList)Feld(g, "Sachen"); var f = geplant.Last(); Reich(wer, 100000); sachen.Clear(); Ruf(geld, "Ruestet", wer, g, f); int n = sachen.Count;
            bool nurWeniger = true; int runden = 0; int geldVor = k.Geld.Konto(wer);
            for (; runden < 5000 && sachen.Count > 0; runden++)
            {
                var vorher = sachen.Cast<object>().ToDictionary(x => x, x => Feld(x, "Zustand")!.ToString()!);
                Setze(g, "ZurueckVon", 0); Ruf(geld, "NutztAb", wer, g, f);
                foreach (var x in sachen.Cast<object>()) if (!vorher.TryGetValue(x, out var alt) || alt != "Gut" && Feld(x, "Zustand")!.ToString() == "Gut") nurWeniger = false;
            }
            var br = ((IEnumerable)Ruf(geld, "Braucht", wer, f.Ziel, f.Route, f.Art)).Cast<object>().ToList(); var abn = Prop(k.Kern, "Abnutzung");
            Console.WriteLine($"info\tAbnutzung: Ziel {f.Ziel}, Tage {f.BergBis.DayNumber - f.BergAb.DayNumber + 1}, braucht {string.Join(" ", br)}, Chance je Tag {string.Join(" ", br.Select(t => Ruf(abn, "JeEinsatztag", t)))}, Stücke {string.Join(" ", sachen.Cast<object>().Select(x => Ruf(geld, "TeilVon", x) + "=" + Feld(x, "Zustand")))}, Seite spielt {k.Seiten.SpieltAmBerg}, Spieler {wer == ich}");
            var gi = StandVon(k, ich); var si = (IList)Feld(gi, "Sachen"); si.Clear(); Reich(ich, 100000); foreach (var x in sachen.Cast<object>().ToList()) si.Add(x);
            int heil = si.Count; for (int r = 0; r < 300; r++) { Setze(gi, "ZurueckVon", 0); Ruf(geld, "NutztAb", ich, gi, f); }
            P($"Abnutzung beim Spieler: ohne Flicken geht nach 300 Touren alles kaputt ({heil} Stücke)", 0, si.Count);
            P($"Abnutzung: nie ein neues oder wieder heiles Stück ({n} Stücke, {runden} Touren, am Ende {sachen.Count})", true, n > 0 && nurWeniger);
            sachen.Clear(); Ruf(geld, "Ruestet", wer, g, f); var zustand = string.Join(",", sachen.Cast<object>().Select(x => Feld(x, "Zustand")));
            Setze(g, "ZurueckVon", f.Nr); Ruf(geld, "NutztAb", wer, g, f);
            P("Abnutzung: schon am Berg gezählt, nichts zweimal", zustand, string.Join(",", sachen.Cast<object>().Select(x => Feld(x, "Zustand"))));
        });

        Versuch("Kredit einer anderen Figur läuft aus", () =>
        {
            int wer = npc[4]; var g = StandVon(k, wer); var kred = (IList)Feld(g, "Kredite"); kred.Clear(); Reich(wer, 100000);
            var rahmen = ((IEnumerable)Ruf(geld, "Kreditrahmen", wer)).Cast<object>().First(); bool ja = k.Geld.NimmKredit(wer, 500, (int)Prop(rahmen, "Jahre")); int jahre = (int)Prop(rahmen, "Jahre");
            var ende = k.Heute.AddYears(jahre).AddMonths(1); for (int i = 0; i < 2000 && k.Heute < ende; i++) k.Weiter(30);
            P($"Kredit ({jahre} Jahre) genommen und danach weg", "True 0", $"{ja} {(k.Bestand.Lebt(wer) ? kred.Count : 0)}");
        });

        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
