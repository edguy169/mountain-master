using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Grenze3(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string tor, string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{tor}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        FragtSeiten.Fragt = true; var w = Welt.Neu(saat, 300); w.K.Weiter(300); FragtSeiten.Fragt = false; var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var bez = Thema(k, "Beziehungen"); var exp = Thema(k, "Expeditionen");
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Summe", 0); Setze(g, "Stand", m); }
        void Alt(int n, int jahre, int tage) => Setze(k.Bestand[n].Kletterer, "Geburtstag", k.Heute.AddYears(-jahre).AddDays(-tage));
        void Leeren() { foreach (var f in k.Fragen.Offen.ToArray()) try { k.Verteiler.Schritt(() => k.Fragen.Beantworte(f.Nr, f.OhneAntwort)); } catch { } }

        Versuch("Antrag ohne Chance", () =>
        {
            var f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant); for (int i = 0; i < 100 && f is null; i++) { k.Weiter(5); f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant); }
            var typ = exp.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Expeditionen.Erlaubnisregel") ?? exp.GetType().Assembly.GetTypes().First(t => t.Name == "Erlaubnisregel");
            var bau = typ.GetConstructors().First(c => c.GetParameters().Length == 8);
            object Regel(int vorlauf, int hoechstens) => bau.Invoke(new object[] { "NEPAL", Genehmigungsstand.Noetig, vorlauf, 0, Enum.GetValues(bau.GetParameters()[4].ParameterType).GetValue(0)!, false, hoechstens, false });
            int jahre = (int)Feld(Feld(exp, "R"), "AntragJahre")!; int n = f!.Leute.Count;
            bool Keine(object r, DateOnly ab) => (bool)Rufe(exp, "KeineChance", f, r, ab)!;
            var basis = Keine(Regel(2, n), k.Heute.AddMonths(6)); if (basis) { Console.WriteLine("info\tschon der Normalfall ist ohne Chance (Sperre oder Platz)"); return; }
            P("KeineChance", "Abreise genau Vorlauf entfernt", false, Keine(Regel(3, n), k.Heute.AddMonths(3)));
            P("KeineChance", "einen Tag zu spät", true, Keine(Regel(3, n), k.Heute.AddMonths(3).AddDays(-1)));
            P("KeineChance", $"genau {jahre} Jahre im Voraus", false, Keine(Regel(3, n), k.Heute.AddYears(jahre)));
            P("KeineChance", $"{jahre} Jahre und 1 Tag", true, Keine(Regel(3, n), k.Heute.AddYears(jahre).AddDays(1)));
            P("KeineChance", $"genau so viele Leute wie erlaubt ({n})", false, Keine(Regel(3, n), k.Heute.AddMonths(6)));
            P("KeineChance", "einer zu viel", true, Keine(Regel(3, n - 1), k.Heute.AddMonths(6)));
        });

        Versuch("Lagermiete", () =>
        {
            var lager = (IDictionary)Feld(exp, "_lager")!; var typ = lager.GetType().GetGenericArguments()[1]; var gutTyp = typ.GetGenericArguments()[0];
            var ziel = "OBJ_HIMALAYA_EVEREST"; if (k.Regeln.Berge.Finde(ziel) is null) ziel = k.Regeln.Berge.Alle.First(b => b.Hoehe > 7000).Id;
            foreach (int dazu in new[] { -1, 0 })
            {
                var l = (IList)Activator.CreateInstance(typ)!; var g = Activator.CreateInstance(gutTyp, true)!; Setze(g, "Start", "X"); Setze(g, "Ziel", ziel); Setze(g, "Kg", 50d); Setze(g, "Bis", k.Heute.DayNumber); l.Add(g); lager[ich] = l;
                int m = (int)Math.Ceiling((double)Rufe(exp, "Miete", ziel, 50d)! * 12); FragtSeiten.Fragt = true; Konto(ich, m + dazu); k.Verteiler.Schritt(() => Rufe(exp, "MieteFaellig", ich, "X"));
                if (dazu < 0) P("Lagermiete", $"eine Mark unter {m}: Ware weg, Geld bleibt", $"0 {m - 1}", $"{(lager.Contains(ich) ? ((IList)lager[ich]!).Count : 0)} {k.Geld.Konto(ich)}");
                else P("Lagermiete", $"genau {m}: bezahlt", "1 0", $"{(lager.Contains(ich) ? ((IList)lager[ich]!).Count : 0)} {k.Geld.Konto(ich)}");
            }
            lager.Remove(ich);
        });

        Versuch("Fahrzeug", () =>
        {
            int preis = (int)Rufe(R, "Fahrzeugpreis", Fahrzeug.KleinesAuto)!; var g = StandVon(k, ich); Setze(g, "Fahrzeug", Fahrzeug.Keins);
            Konto(ich, preis - 1); P("KaufeFahrzeug", $"eine Mark unter {preis}", false, k.Geld.KaufeFahrzeug(ich, Fahrzeug.KleinesAuto));
            Konto(ich, preis); bool ja = false; k.Verteiler.Schritt(() => ja = k.Geld.KaufeFahrzeug(ich, Fahrzeug.KleinesAuto)); P("KaufeFahrzeug", "genau genug", "True 0", $"{ja} {k.Geld.Konto(ich)}");
            Konto(ich, 100000); P("KaufeFahrzeug", "zweites Auto", false, k.Geld.KaufeFahrzeug(ich, Fahrzeug.KleinesAuto));
        });

        var ichSeite = Prop(bez, "Ich"); var Z = Feld(bez, "Z"); var D = Feld(bez, "D");
        int partner = k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != ich && k.Bestand.Alter(x) is > 22 and < 35 && !k.Beziehungen.HatPartner(x) && k.Beziehungen.Kinder(x) == 0);

        Versuch("Hochzeitsfest", () =>
        {
            Leeren(); var freunde = (ICollection)(IEnumerable<int>)k.Beziehungen.Freunde(ich).ToList(); if (freunde.Count == 0) { Console.WriteLine("info\tkeine Freunde"); return; }
            FragtSeiten.Fragt = true; Setze(ichSeite, "Partner", partner); Setze(ichSeite, "Stand", Enum.Parse(ichSeite.GetType().GetField("Stand", F)!.FieldType, "Verheiratet"));
            var urlaub = D.GetType().GetProperty("Urlaub", F)!.GetValue(D)!; double jeTag = Convert.ToDouble(urlaub.GetType().GetField("Item3")!.GetValue(urlaub));
            var t = urlaub.GetType().GetField("Item1")!; int geldNoetig = (int)Math.Round((freunde.Count + 2) * jeTag);
            Konto(ich, geldNoetig - 1); k.Verteiler.Schritt(() => Rufe(bez, "FragtNachFest")); P("Hochzeitsfest", $"eine Mark unter {geldNoetig}: keine Wahl", false, k.Fragen.Offen.Any(f => f.Art.EndsWith("hochzeit")));
            Leeren(); Konto(ich, geldNoetig); k.Verteiler.Schritt(() => Rufe(bez, "FragtNachFest")); var q = k.Fragen.Offen.FirstOrDefault(f => f.Art.EndsWith("hochzeit")); Console.WriteLine($"info\tKonto {k.Geld.Konto(ich)}, Freunde {k.Beziehungen.Freunde(ich).Count}, Fragen {string.Join(",", k.Fragen.Offen.Select(f => f.Art))}"); P("Hochzeitsfest", "genau genug: Wahl kommt", true, q is not null);
            if (q is not null) { k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 0)); P("Hochzeitsfest", "groß feiern mit genau genug: Konto danach", 0, k.Geld.Konto(ich)); }
        });

        Versuch("Zusammenziehen und Heiraten", () =>
        {
            Leeren(); var heirat = Feld(D, "Heirat"); int monate = (int)heirat.GetType().GetField("Item2")!.GetValue(heirat)!;
            Setze(ichSeite, "Partner", partner); Setze(ichSeite, "Stand", Enum.Parse(ichSeite.GetType().GetField("Stand", F)!.FieldType, "Zusammen")); Setze(ichSeite, "WohntMit", false); Setze(ichSeite, "Heirat", 0); Setze(Z, "NeinZusammen", 0);
            int grenze = (int)Math.Ceiling(monate * 30.44); int heute = k.Heute.DayNumber;
            Setze(ichSeite, "Seit", heute - grenze + 1); P("Zusammenziehen", $"{grenze - 1} Tage zusammen", "GehtNicht", k.Beziehungen.Frage(Privatfrage.Zusammenziehen).ToString());
            Setze(ichSeite, "Seit", heute - grenze); P("Zusammenziehen", $"{grenze} Tage zusammen: eine Antwort kommt", false, k.Beziehungen.Frage(Privatfrage.Zusammenziehen).ToString() == "GehtNicht");
            Setze(ichSeite, "WohntMit", false); Setze(Z, "NeinZusammen", heute - 364); P("Zusammenziehen", "Nein vor 364 Tagen", "GehtNicht", k.Beziehungen.Frage(Privatfrage.Zusammenziehen).ToString());
            Setze(ichSeite, "WohntMit", false); Setze(Z, "NeinZusammen", heute - 365); P("Zusammenziehen", "Nein vor genau 365 Tagen", false, k.Beziehungen.Frage(Privatfrage.Zusammenziehen).ToString() == "GehtNicht");
            Setze(ichSeite, "Heirat", heute - 10); P("Heiraten", "schon verheiratet", "GehtNicht", k.Beziehungen.Frage(Privatfrage.Heiraten).ToString());
        });

        Versuch("Wartezeit nach einem Nein", () =>
        {
            Leeren(); Setze(ichSeite, "Partner", 0); Setze(ichSeite, "Stand", Enum.Parse(ichSeite.GetType().GetField("Stand", F)!.FieldType, "Allein")); Setze(Z, "Schwarm", 0);
            var treffen = Feld(D, "Treffen"); var nm = treffen.GetType().GetFields().ElementAt(0); var tv = treffen.GetType(); 
            int monate = (int)typeof(ValueTuple<,,,,,,,>).GetFields().Length; var prop = D.GetType().GetProperty("Treffen", F)!; var namen = ((System.Runtime.CompilerServices.TupleElementNamesAttribute)prop.GetCustomAttributes(typeof(System.Runtime.CompilerServices.TupleElementNamesAttribute), false)[0]).TransformNames;
            int idx = namen.ToList().IndexOf("NachMonaten"); object wert = treffen; int i = idx; while (i >= 7) { wert = wert.GetType().GetField("Rest")!.GetValue(wert)!; i -= 7; } monate = (int)wert.GetType().GetField("Item" + (i + 1))!.GetValue(wert)!;
            var wen = k.Beziehungen.Bekannte(ich).Where(x => k.Bestand.Lebt(x) && k.Bestand.Alter(x) >= 18 && !k.Beziehungen.HatPartner(x)).FirstOrDefault(x => (string)Rufe(bez, "Stufe", ich, x)!.ToString()! is "Freund" or "EngerFreund");
            if (wen == 0) { wen = k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != ich && k.Bestand.Alter(x) is > 22 and < 35 && !k.Beziehungen.HatPartner(x) && x != partner); var paare = (IDictionary)Feld(bez, "_paare")!; var schl = Rufe(bez, "Zwei", ich, wen)!; var neu = Activator.CreateInstance(paare.GetType().GetGenericArguments()[1], true)!; Setze(neu, "Stufe", Enum.Parse(neu.GetType().GetField("Stufe", F)!.FieldType, "Freund")); paare[schl] = neu; }
            var nein = (IDictionary)Feld(Z, "Nein")!; int grenze = (int)Math.Ceiling(monate * 30.44); int heute = k.Heute.DayNumber;
            nein[wen] = heute - grenze + 1; P("FragtNachTreffen", $"{grenze - 1} Tage nach dem Nein", "GehtNicht", k.Beziehungen.FragtNachTreffen(wen).ToString());
            nein[wen] = heute - grenze; P("FragtNachTreffen", $"{grenze} Tage nach dem Nein: wieder möglich", false, k.Beziehungen.FragtNachTreffen(wen).ToString() == "GehtNicht");
        });

        Versuch("Kind mitnehmen", () =>
        {
            var leute = Thema(k, "Leute"); var stufen = (int[])Feld(leute, "Stufen")!;
            var eltern = k.Bestand.Lebende.Select(p => p.Nummer).FirstOrDefault(x => Rufe(leute, "Findekind", x, 0) is not null);
            if (eltern == 0) { eltern = ich; k.Verteiler.Schritt(() => Rufe(leute, "MerkeKind", eltern, 0, k.Heute, 0)); if (Rufe(leute, "Findekind", eltern, 0) is null) { Console.WriteLine("info\tniemand hat ein Kind"); return; } }
            var kind = Rufe(leute, "Findekind", eltern, 0)!; var geb = Feld(kind, "Geboren");
            void Jahre(int j, int tage) { var d = k.Heute.AddYears(-j).AddDays(-tage); Setze(kind, "Geboren", geb is int ? d.DayNumber : (object)d); }
            Jahre(stufen[0], -1); P("KindMitnehmen", $"ein Tag vor {stufen[0]}", false, k.Leute.KindMitnehmen(eltern, 0, true));
            Jahre(stufen[0], 0); bool ja = false; k.Verteiler.Schritt(() => ja = k.Leute.KindMitnehmen(eltern, 0, true)); P("KindMitnehmen", $"genau {stufen[0]}", true, ja);
            Jahre(18, 0); P("KindMitnehmen", "genau 18", false, k.Leute.KindMitnehmen(eltern, 0, true));
        });

        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
