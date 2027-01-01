using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Grenze2(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string tor, string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{tor}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        FragtSeiten.Fragt = true; var w = Welt.Neu(saat, 300); w.K.Weiter(300); FragtSeiten.Fragt = false; var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var bez = Thema(k, "Beziehungen"); var ruhm = Thema(k, "Ruhm"); var exp = Thema(k, "Expeditionen");
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Summe", 0); Setze(g, "Stand", m); }
        void Alt(int n, int jahre, int tage) => Setze(k.Bestand[n].Kletterer, "Geburtstag", k.Heute.AddYears(-jahre).AddDays(-tage));

        Versuch("Förderkasse", () =>
        {
            var kassen = (IDictionary)Feld(geld, "_geberkasse")!; var id = kassen.Keys.Cast<string>().First(); kassen[id] = 300;
            P("GeberGibt", "-1", false, k.Geld.GeberGibt(id, -1)); P("GeberGibt", "301 von 300", false, k.Geld.GeberGibt(id, 301));
            P("GeberGibt", "genau 300", "True 0", $"{k.Geld.GeberGibt(id, 300)} {kassen[id]}"); P("GeberGibt", "1 bei 0", false, k.Geld.GeberGibt(id, 1));
            var fk = (IDictionary)Feld(geld, "_kassen")!; Fahrt? f = null; for (int i = 0; i < 300 && (f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && fk.Contains(x.Nr) && !(bool)Feld(fk[x.Nr]!, "Bezahlt")!)) is null; i++) k.Weiter(5);
            if (f is null) { Console.WriteLine("info\tkeine unbezahlte Fahrt"); return; }
            kassen[id] = 300; P("GeberZahlt", "301 von 300", false, k.Geld.GeberZahlt(id, f.Nr, 301)); P("GeberZahlt", "genau 300", "True 0", $"{k.Geld.GeberZahlt(id, f.Nr, 300)} {kassen[id]}"); P("GeberZahlt", "1 bei 0", false, k.Geld.GeberZahlt(id, f.Nr, 1));
            string minus; try { k.Geld.GeberZahlt(id, f.Nr, -1); minus = "angenommen"; } catch (ArgumentOutOfRangeException) { minus = "abgewiesen"; } P("GeberZahlt", "-1", "abgewiesen", minus);
        });

        Versuch("Kreditrahmen", () =>
        {
            var g = StandVon(k, ich); Setze(g, "RatenSeit", null!); Konto(ich, 500);
            var rahmen = k.Geld.Kreditrahmen(ich).ToList(); if (rahmen.Count == 0) { Console.WriteLine("info\tkein Rahmen"); return; }
            var a = rahmen.OrderByDescending(x => x.Hoechstens).First(); if (a.Hoechstens <= 0) { Console.WriteLine($"info\tRahmen 0 ({k.Geld.Beruf(ich)})"); return; }
            P("NimmKredit", "0", false, k.Geld.NimmKredit(ich, 0, a.Jahre)); P("NimmKredit", $"ein Mark über {a.Hoechstens}", false, k.Geld.NimmKredit(ich, a.Hoechstens + 1, a.Jahre));
            P("NimmKredit", "Laufzeit, die es nicht gibt", false, k.Geld.NimmKredit(ich, 1, 99));
            int v = k.Geld.Konto(ich); bool ja = false; k.Verteiler.Schritt(() => ja = k.Geld.NimmKredit(ich, a.Hoechstens, a.Jahre)); P("NimmKredit", "genau der Höchstbetrag", $"True {a.Hoechstens}", $"{ja} {k.Geld.Konto(ich) - v}");
        });

        Versuch("Raten", () =>
        {
            var g = StandVon(k, ich); var liste = (IList)Feld(g, "Kredite")!; if (liste.Count == 0) { var neu = Activator.CreateInstance(liste.GetType().GetGenericArguments()[0], true)!; Setze(neu, "Betrag", 1200); Setze(neu, "Jahre", 5); Setze(neu, "Rate", 24); Setze(neu, "Seit", k.Heute); liste.Add(neu); }
            while (liste.Count > 1) liste.RemoveAt(1); var kr = liste[0]!; int rate = (int)Feld(kr, "Rate")!, jahre = (int)Feld(kr, "Jahre")!;
            void Lauf() => k.Verteiler.Schritt(() => Rufe(geld, "ZahleRaten", ich, g));
            Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!);
            Konto(ich, rate); Lauf(); P("Rate", $"Konto genau {rate}", "0 offen 0", $"{k.Geld.Konto(ich)} offen {Feld(g, "RatenOffen")}");
            Konto(ich, rate - 1); Lauf(); P("Rate", "Konto eins zu wenig", $"{rate - 1} offen {rate}", $"{k.Geld.Konto(ich)} offen {Feld(g, "RatenOffen")}");
            Konto(ich, 0); Lauf(); P("Rate", "Konto null", $"0 offen {2 * rate}", $"{k.Geld.Konto(ich)} offen {Feld(g, "RatenOffen")}");
            Setze(kr, "Bezahlt", 12 * jahre - 2); Konto(ich, 1_000_000); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!); Lauf(); P("Rate", "vorletzte Rate, Kredit bleibt", 1, liste.Count); Lauf(); P("Rate", "letzte Rate, Kredit weg", 0, liste.Count);
        });

        Versuch("Pfändung", () =>
        {
            var g = StandVon(k, ich); int monate = ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("kredit").GetProperty("pfaenden_nach_monaten").GetInt32();
            var liste = (IList)Feld(g, "Kredite")!; liste.Clear();
            void Lauf() => k.Verteiler.Schritt(() => Rufe(geld, "ZahleRaten", ich, g));
            Setze(g, "Eigen", 0); Setze(g, "Fahrzeug", Fahrzeug.KleinesAuto); Setze(g, "RatenOffen", 100); Konto(ich, 0);
            Setze(g, "RatenSeit", (DateOnly?)k.Heute.AddMonths(-monate).AddDays(1)!); Lauf(); P("Pfändung", $"{monate} Monate minus 1 Tag offen", Fahrzeug.KleinesAuto, (Fahrzeug)Feld(g, "Fahrzeug")!);
            Setze(g, "RatenSeit", (DateOnly?)k.Heute.AddMonths(-monate)!); Lauf(); P("Pfändung", $"genau {monate} Monate offen", Fahrzeug.Keins, (Fahrzeug)Feld(g, "Fahrzeug")!);
        });

        Versuch("Entschuldigen", () =>
        {
            var daten = Feld(bez, "D"); var e = (ValueTuple<double, int, double, int>)Feld(daten, "Entschuldigung")!; (double ab, int wieder) = (e.Item1, e.Item2);
            var ab2 = (IDictionary)Feld(bez, "_abgelehnt")!; int heute = k.Heute.DayNumber;
            var bekannte = k.Beziehungen.Bekannte(ich).Where(x => k.Bestand.Lebt(x)).ToList(); int a = bekannte.First(); var paar = Rufe(bez, "Suche", a, ich); if (paar is null) { Console.WriteLine("info\tkein Paar"); return; }
            Setze(paar, "Vertrauen", ab - 1); ab2.Clear(); P("Entschuldige", "Vertrauen eins unter der Schwelle", false, k.Beziehungen.Entschuldige(ich, a));
            Setze(paar, "Vertrauen", ab);
            ab2[(ich, a)] = heute - wieder + 1; P("Entschuldige", $"{wieder - 1} Tage nach der Abfuhr", false, k.Beziehungen.Entschuldige(ich, a));
            ab2[(ich, a)] = heute - wieder; bool ja = false; k.Verteiler.Schritt(() => ja = k.Beziehungen.Entschuldige(ich, a)); P("Entschuldige", $"genau {wieder} Tage und Vertrauen genau auf der Schwelle", true, ja);
        });

        Versuch("Strafe", () =>
        {
            var sperren = (IDictionary)Feld(exp, "_sperre")!; var typ = sperren.GetType().GetGenericArguments()[1]; var l = (IList)Activator.CreateInstance(typ)!; var s = Activator.CreateInstance(typ.GetGenericArguments()[0], true)!; Setze(s, "Land", "NEPAL"); Setze(s, "Offen", 100); Setze(s, "Bis", k.Heute.Year + 3); l.Add(s); sperren[ich] = l;
            foreach (var f in k.Fragen.Offen.ToArray()) k.Verteiler.Schritt(() => k.Fragen.Beantworte(f.Nr, f.OhneAntwort));
            FragtSeiten.Fragt = true; Konto(ich, 99); k.Verteiler.Schritt(() => Rufe(exp, "ZahltStrafen")); P("Strafe", "Januar, eine Mark zu wenig: keine Frage", false, k.Fragen.Offen.Any(f => f.Art == "expeditionen/strafe"));
            Konto(ich, 100); k.Verteiler.Schritt(() => Rufe(exp, "ZahltStrafen")); var q = k.Fragen.Offen.FirstOrDefault(f => f.Art == "expeditionen/strafe"); Console.WriteLine($"info\tSelbstDran {Rufe(exp, "SelbstDran", ich)}, Konto {k.Geld.Konto(ich)}, offen {Feld(s, "Offen")}, Fragen {string.Join(",", k.Fragen.Offen.Select(f => f.Art))}"); P("Strafe", "Januar, genau genug: Frage", true, q is not null);
            if (q is not null) { k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 0)); P("Strafe", "zahlen mit genau genug", "0 offen 0", $"{k.Geld.Konto(ich)} offen {Feld(s, "Offen")}"); }
            Setze(s, "Offen", 100); Konto(ich, 100); k.Verteiler.Schritt(() => Rufe(exp, "ZahltStrafen")); q = k.Fragen.Offen.FirstOrDefault(f => f.Art == "expeditionen/strafe"); if (q is not null) { Konto(ich, 99); k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 0)); P("Strafe", "zahlen gewählt, inzwischen eine Mark zu wenig", "99 offen 100", $"{k.Geld.Konto(ich)} offen {Feld(s, "Offen")}"); }
        });

        Versuch("Ehrung", () =>
        {
            double halle = (double)Feld(ruhm, "_halleAb")!, preis = (double)Feld(ruhm, "_preisAb")!;
            var wer = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && Rufe(Feld(ruhm, "_name"), "Finde", x) is not null).Take(6).ToList();
            if (wer.Count < 4) { Console.WriteLine($"info\tzu wenige Leute mit Namen ({wer.Count})"); return; }
            var soll = new (double, int)[] { (preis - 0.001, 0), (preis, 1), (halle - 0.001, 1), (halle, 2) };
            for (int i = 0; i < 4; i++)
            {
                var n = Rufe(Feld(ruhm, "_name"), "Finde", wer[i])!; Setze(n, "Ehrung", 0); Setze(n, "Lebenswerk", soll[i].Item1); Alt(wer[i], 90, 0);
                k.Verteiler.Schritt(() => Rufe(ruhm, "PruefeEhrung", wer[i])); P("Ehrung", $"Lebenswerk {soll[i].Item1:0.###} (Preis ab {preis}, Halle ab {halle})", soll[i].Item2, (int)Feld(n, "Ehrung")!);
            }
        });

        Versuch("Verein nimmt", () =>
        {
            int gepr = 0; var geber = ((IEnumerable)Feld(R, "Geber")!).Cast<object>().Where(g => (string)Feld(g, "Art")! == "verein").ToList(); var d = ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("verein");
            var wer = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => Rufe(Feld(ruhm, "_name"), "Finde", x) is not null && !(bool)Rufe(geld, "ImKader", x)!).ToList();
            foreach (var g in geber)
            {
                int n = wer.FirstOrDefault(x => (string)Feld(g, "Land")! == (string)Rufe(geld, "Land", x)!); if (n == 0) continue; var st = Rufe(Feld(ruhm, "_name"), "Finde", n)!;
                foreach (bool hima in new[] { false, true })
                {
                    string groesse = (string)Feld(g, "Groesse")!; int ab = d.GetProperty(groesse).GetProperty(hima && groesse == "groß" ? "himalaya_ab_ansehen" : "ab_ansehen").GetInt32(); string id = (string)Feld(g, "Id")!;
                    Setze(st, "Jahr", k.Heute.Year); Setze(st, "Lebenswerk", 0d);
                    Setze(st, "Ansehen", (double)ab); P("VereinNimmt", $"{id} genau {ab}", true, k.Geld.VereinNimmt(id, n, hima));
                    if (ab > 0) { Setze(st, "Ansehen", ab - 0.001); P("VereinNimmt", $"{id} knapp unter {ab}", false, k.Geld.VereinNimmt(id, n, hima)); }
                }
                if (++gepr == 4) break;
            }
        });
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
