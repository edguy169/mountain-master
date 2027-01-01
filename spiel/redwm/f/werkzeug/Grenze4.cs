using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Grenze4(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string tor, string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{tor}\t{name}\tsoll {soll}\tist {ist}"); }
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        var w = Welt.Neu(saat, 200); var k = w.K;
        var asm = typeof(Karrierewelt).Assembly;
        var gefunden = new Dictionary<string, object>(); var gesehen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        void Suche(object o, int tiefe) { if (o is null || !gesehen.Add(o)) return; var t = o.GetType(); gefunden.TryAdd(t.Name, o); if (tiefe > 3) return; for (var b = t; b is not null && b != typeof(object); b = b.BaseType) foreach (var f in b.GetFields(F | BindingFlags.DeclaredOnly)) if (!f.IsStatic && f.FieldType.Assembly == asm && !f.FieldType.IsValueType && f.GetValue(o) is { } v) Suche(v, tiefe + 1); }
        foreach (var n in new[] { "Geld", "Beziehungen", "Expeditionen", "Planung", "Zeit", "Ruhm", "Leute", "Fern" }) Suche(Thema(k, n), 0);
        Suche(k, 0); Suche(k.Regeln, 0);
        object Regel(string typ) => gefunden.TryGetValue(typ, out var o) ? o : throw new Exception("keine Instanz von " + typ);
        object? Rufe(object o, string name, params object?[] a)
        {
            var m = o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length >= a.Length && m.GetParameters().Skip(a.Length).All(p => p.HasDefaultValue));
            var werte = m.GetParameters().Select((p, i) => i < a.Length ? (a[i] is not null && p.ParameterType.IsEnum && a[i] is string s ? Enum.Parse(p.ParameterType, s) : a[i]) : p.DefaultValue).ToArray(); return m.Invoke(o, werte);
        }
        double D(object o, string n) => Convert.ToDouble(Feld(o, n)); int I(object o, string n) => Convert.ToInt32(Feld(o, n));
        var zuege = (IDictionary?)null;

        Versuch("Förderer nach Jahr", () =>
        {
            var geber = ((IEnumerable)Feld(Regel("Geldregeln"), "Geber")!).Cast<object>().ToList(); int n = 0, f = 0;
            foreach (var g in geber) { int ab = I(g, "Ab"), bis = I(g, "Bis"); foreach (var (j, soll) in new[] { (ab - 1, false), (ab, true), (bis, true), (bis + 1, false) }) { if (j is int.MinValue or int.MaxValue) continue; n++; if ((bool)Rufe(g, "Gibt", j)! != soll) f++; } }
            P("Gibt(jahr)", $"{geber.Count} Förderer, {n} Randjahre", 0, f);
        });

        Versuch("Schulferien", () =>
        {
            var r = Regel("Geldregeln");
            foreach (bool sued in new[] { false, true })
            {
                var t = (ValueTuple<DateOnly, DateOnly>)Rufe(r, "Ferien", 1980, sued)!; var (von, bis) = (t.Item1, t.Item2);
                bool S(DateOnly x) => (bool)Rufe(r, "SindFerien", x, sued)!;
                P("SindFerien", $"{(sued ? "Süden" : "Norden")} {von:dd.MM.}-{bis:dd.MM.}: Tag davor, erster, letzter, Tag danach", "False True True False", $"{S(von.AddDays(-1))} {S(von)} {S(bis)} {S(bis.AddDays(1))}");
                var nach = (DateOnly)Rufe(r, "NachDenFerien", bis, sued)!; P("NachDenFerien", $"am letzten Ferientag ({(sued ? "Süden" : "Norden")})", bis.AddDays(1), nach);
            }
        });

        Versuch("Noch ein Versuch", () =>
        {
            var r = Regel("Planungsregeln"); var z = gefunden.Values.FirstOrDefault(o => o.GetType().GetMethod("NochEinVersuch", F) is { } m && m.GetParameters().Length == 9) ?? r;
            int ruhe = I(z, "_ruhetage"), verletzt = I(z, "_verletztHoechstens"), schwer = I(z, "_zuSchwerAb"); double vt = D(z, "_verfassungTraining"), vs = D(z, "_verfassungSonst"), en = D(z, "_energieAb");
            var ziel = z.GetType().GetMethod("NochEinVersuch", F)!.GetParameters()[7].ParameterType; object Normal = Enum.Parse(ziel, "Normal"), Training = Enum.Parse(ziel, "Training");
            string V(double verf, double ener, int verl, double zu, int uebrig, object g) => Rufe(z, "NochEinVersuch", verf, ener, verl, zu, uebrig, 5, 3, g, false)!.ToString()!;
            int genug = ruhe + 5 + 3;
            P("NochEinVersuch", "Tage genau genug / einer zu wenig", "Ja KeineZeit", $"{V(vs, en, verletzt, schwer - 1, genug, Normal)} {V(vs, en, verletzt, schwer - 1, genug - 1, Normal)}");
            P("NochEinVersuch", "Verfassung genau / knapp darunter", "Ja WillNichtMehr", $"{V(vs, en, verletzt, schwer - 1, genug, Normal)} {V(vs - 0.01, en, verletzt, schwer - 1, genug, Normal)}");
            P("NochEinVersuch", "Training: Verfassung genau / knapp darunter", "Ja WillNichtMehr", $"{V(vt, en, verletzt, schwer - 1, genug, Training)} {V(vt - 0.01, en, verletzt, schwer - 1, genug, Training)}");
            P("NochEinVersuch", "Energie genau / knapp darunter", "Ja KannNichtMehr", $"{V(vs, en, verletzt, schwer - 1, genug, Normal)} {V(vs, en - 0.01, verletzt, schwer - 1, genug, Normal)}");
            P("NochEinVersuch", "Verletzung höchstens / eins drüber", "Ja KannNichtMehr", $"{V(vs, en, verletzt, schwer - 1, genug, Normal)} {V(vs, en, verletzt + 1, schwer - 1, genug, Normal)}");
            P("NochEinVersuch", "Schwere genau auf Grenze", "ZuSchwer", V(vs, en, verletzt, schwer, genug, Normal));
            double heim = D(z, "_heimUnter"); P("HeimMitVerfassung", "genau / knapp darunter", "False True", $"{Rufe(z, "HeimMitVerfassung", heim)} {Rufe(z, "HeimMitVerfassung", heim - 0.01)}");
        });

        Versuch("Trotzdem, Angebot, Traum", () =>
        {
            var z = gefunden.Values.FirstOrDefault(o => o.GetType().GetMethod("FaehrtTrotzdem", F) is not null && o.GetType().GetField("_abMonatslohn", F) is not null)!;
            double a1 = D(z, "_abMonatslohn"), a12 = D(z, "_abJahreslohn"); int ab = I(z, "_trotzdemAb");
            string T(double m, bool traum) => Rufe(z, "FaehrtTrotzdem", m * 1000, 1000d, UInt128.Zero, traum)!.ToString()!;
            P("FaehrtTrotzdem", $"Verlust knapp unter {a1} Monatslöhnen, auch mit Lebenstraum", "False", T(a1 - 0.01, true));
            P("FaehrtTrotzdem", $"Verlust genau {a1} Monatslöhne, ohne Zug", ab <= 1 ? "True" : "False", T(a1, false));
            P("FaehrtTrotzdem", $"Verlust knapp über {a12} Monatslöhnen, ohne Zug", ab <= 2 ? "True" : "False", T(a12 + 0.01, false));
            var ziel = z.GetType().GetMethod("Angebot", F)!.GetParameters()[0].ParameterType; object Normal = Enum.Parse(ziel, "Normal"), Gross = Enum.Parse(ziel, "Gross");
            double h = D(z, "_verlustGross");
            string A(object alt, object neu, double verlust, double kosten, double darf) => Rufe(z, "Angebot", alt, neu, false, verlust, 1000d, kosten, darf, false, UInt128.Zero)!.ToString()!;
            P("Angebot", "Verlust genau erlaubt", "Wechselt", A(Normal, Gross, h * 1000, 500, 500));
            P("Angebot", "Verlust knapp drüber", "BleibtZuTeuer", A(Normal, Gross, h * 1000 + 0.01, 500, 500));
            P("Angebot", "Kosten knapp über dem, was er ausgeben darf", "BleibtZuTeuer", A(Normal, Gross, h * 1000, 500.01, 500));
            P("Angebot", "nicht größer", "BleibtNichtGroesser", A(Gross, Gross, 0, 0, 500));
        });

        Versuch("Traumschritte", () =>
        {
            var r = gefunden.Values.First(o => o.GetType().GetMethod("AlsTraum", F) is not null); int von = I(r, "TraumVon"), bis = I(r, "TraumBis");
            P("AlsTraum", $"{von - 1} {von} {bis} {bis + 1}", "False True True False", $"{Rufe(r, "AlsTraum", von - 1, UInt128.Zero)} {Rufe(r, "AlsTraum", von, UInt128.Zero)} {Rufe(r, "AlsTraum", bis, UInt128.Zero)} {Rufe(r, "AlsTraum", bis + 1, UInt128.Zero)}");
        });

        Versuch("Saisonarbeit nach Jahr", () =>
        {
            var r = Regel("Geldregeln"); var orte = (IDictionary)Feld(r, "_saisonOrt")!; int n = 0, f = 0;
            foreach (DictionaryEntry e in orte) { var ski = (int?)e.Value!.GetType().GetFields()[0].GetValue(e.Value); if (ski is > 1900 and < 2100) { n++; if ((bool)Rufe(r, "GibtArbeit", e.Key, MountainMaster.Kern.Karriere.Geld.Berufe.Ski, ski.Value - 1)!) f++; if (!(bool)Rufe(r, "GibtArbeit", e.Key, MountainMaster.Kern.Karriere.Geld.Berufe.Ski, ski.Value)!) f++; } }
            P("GibtArbeit", $"{n} Orte mit Startjahr: Jahr davor nein, ab Startjahr ja", 0, f); Console.WriteLine($"info\tOrte geprüft {n} von {orte.Count}");
        });

        Versuch("Ostblock nach Jahr", () =>
        {
            var r = gefunden.Values.First(o => o.GetType().GetMethod("Ostblock", F) is not null && o.GetType().GetField("_ostblockBis", F) is not null); int bis = I(r, "_ostblockBis"); var land = ((IEnumerable)Feld(r, "_ostblock")!).Cast<string>().First();
            P("Ostblock", $"{land} im letzten Jahr {bis} / danach", "True False", $"{Rufe(r, "Ostblock", land, bis)} {Rufe(r, "Ostblock", land, bis + 1)}");
        });

        Versuch("Passfrage", () =>
        {
            var r = Feld(Regel("Expeditionsregeln"), "Staat") is System.Text.Json.JsonElement j ? j : default; int bis = r.GetProperty("pass").GetProperty("bis").GetInt32();
            int wer = k.Bestand.Lebende.First().Nummer; var ziel = "OBJ_HIMALAYA_EVEREST";
            P("PassKlappt", $"Jahr nach {bis}: immer", true, Rufe(Thema(k, "Expeditionen"), "PassKlappt", wer, wer, ziel, new DateOnly(bis + 1, 1, 1))!);
        });

        Versuch("Flaschen nach Jahr", () =>
        {
            var r = gefunden.Values.FirstOrDefault(o => o.GetType().GetMethod("MitFlaschen", F) is not null);
            if (r is null) { var t = asm.GetTypes().First(t => t.GetMethod("MitFlaschen", F) is not null); r = t.GetFields(F).Where(f => f.IsStatic && f.FieldType == t).Select(f => f.GetValue(null)).FirstOrDefault(); }
            if (r is null) { Console.WriteLine("info\tkeine Instanz Fernregeln"); return; }
            var m = r.GetType().GetMethod("MitFlaschen", F)!; double fl = Convert.ToDouble(Feld(r, "Flaschen")), neu = Convert.ToDouble(Feld(r, "FlaschenSeit78"));
            var arr = Array.CreateInstance(m.GetParameters()[2].ParameterType.GetGenericArguments()[0], 0);
            bool M(double g, int j) => (bool)m.Invoke(r, new object[] { g, j, arr })!;
            P("MitFlaschen", $"1977: {fl - 1} / {fl}", "False True", $"{M(fl - 1, 1977)} {M(fl, 1977)}");
            var stark = k.Bestand.Lebende.Select(p => p.Kletterer).OrderByDescending(x => x[MountainMaster.Kern.Faehigkeit.Hoehe]).Take(4).ToArray();
            P("MitFlaschen", $"ab 1978 mit den vier höhenstärksten Leuten: {neu - 1} / {neu}", "False True", $"{m.Invoke(r, new object[] { neu - 1, 1978, stark })} {m.Invoke(r, new object[] { neu, 1978, stark })}");
            P("MitFlaschen", "1978 ohne Leute an 8600: Flaschen (gewollter Ersatzwert)", true, M(8600, 1978));
        });
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }

}
