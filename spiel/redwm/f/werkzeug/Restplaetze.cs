using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restplaetze(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i]) || p.ParameterType.IsEnum).All(b => b)).Invoke(o, a);
        (Welt w, Karrierewelt k, int ich) Neue() { FragtSeiten.Fragt = true; var w = Welt.Neu(saat, 250); w.K.Weiter(200); FragtSeiten.Fragt = false; return (w, w.K, w.Ich); }
        void SF(object o, string n, object v) { var f = o.GetType().GetField(n, F)!; f.SetValue(o, f.FieldType.IsEnum ? Enum.Parse(f.FieldType, v.ToString()!) : Convert.ChangeType(v, f.FieldType)); }
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        string Team(Fahrt f) => string.Join(",", f.Leute.OrderBy(x => x));
        bool Sauber(Karrierewelt k, Fahrt f) => f.Leute.Distinct().Count() == f.Leute.Count && f.Leute.All(k.Bestand.Lebt);
        List<int> Freie(Karrierewelt k, int ich, int n, Func<int, bool>? extra = null) => k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 22 and < 40 && k.Leute.KannKlettern(x) && !k.Fahrten.Von(x).Any() && (extra?.Invoke(x) ?? true)).Take(n).ToList();
        Fahrt? Tour(Karrierewelt k, List<int> leute, int inTagen, string? ziel = null, Fahrtart art = Fahrtart.Tour, int tage = 5)
        {
            foreach (var z in ziel is not null ? new[] { ziel } : k.Regeln.Berge.Alle.Where(b => b.Hoehe < 4500).Select(b => b.Id).Take(30).ToArray())
                if (k.Fahrten.Plane(new Fahrtplan("planung", art, z, "", leute[0], leute, k.Heute.AddDays(inTagen), tage)).Fahrt is { } f) return f;
            return null;
        }
        object Frage(long zahl) { var t = Art("Karrierefrage"); var q = RuntimeHelpers.GetUninitializedObject(t); t.GetField("<Zahl>k__BackingField", F)!.SetValue(q, zahl); return q; }

        foreach (string wahl in new[] { "verschieben", "anders", "absagen" })
            Versuch("Beben " + wahl, () =>
            {
                var (w, k, ich) = Neue(); var exp = Thema(k, "Expeditionen"); foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));
                var m = Freie(k, ich, 2); var leiter = wahl == "absagen" ? new List<int> { m[0], m[1], ich } : new List<int> { ich, m[0], m[1] };
                var f = Tour(k, leiter, 60); if (f is null) { Console.WriteLine("info\tkeine Tour planbar"); return; }
                var team = Team(f); var ab = f.Abreise;
                k.Verteiler.Schritt(() => Rufe(exp, "NachBeben", Frage(f.Nr), wahl));
                if (wahl == "verschieben") { if (f.Stand == Fahrtstand.Geplant) { P("Beben verschieben: gleiches Team, ein Jahr später", $"{team} {ab.AddYears(1):yyyy-MM-dd}", $"{Team(f)} {f.Abreise:yyyy-MM-dd}"); } else P("Beben verschieben nicht möglich: abgesagt", Fahrtstand.Geplatzt, f.Stand); }
                if (wahl == "anders") P("Beben anderes Ziel: alte Fahrt abgesagt, Spieler nicht mehr dabei", "Geplatzt False", $"{f.Stand} {k.Fahrten.Von(ich).Contains(f)}");
                if (wahl == "absagen") { P("Beben absagen als Mitfahrer: nur der Spieler geht", $"Geplant {Math.Min(m[0], m[1])},{Math.Max(m[0], m[1])}", $"{f.Stand} {Team(f)}"); P("Beben absagen: Spieler hat die Fahrt nicht mehr", false, k.Fahrten.Von(ich).Contains(f)); }
            });

        Versuch("Aufhören", () =>
        {
            var (w, k, ich) = Neue(); var m = Freie(k, ich, 4); var eigene = Tour(k, new List<int> { ich, m[0] }, 60); var fremde = Tour(k, new List<int> { m[1], ich }, 120);
            var ruhm = Thema(k, "Ruhm"); var namen = $"{eigene is not null} {fremde is not null}"; Console.WriteLine($"info\teigene und fremde Fahrt geplant: {namen}");
            P("Aufhören geht", true, Rufe(ruhm, "HoereAuf"));
            P("Aufhören: Spieler in keiner geplanten Fahrt", 0, k.Fahrten.Alle.Count(x => x.Stand == Fahrtstand.Geplant && x.Leute.Contains(ich)));
            if (fremde is not null) Console.WriteLine($"info\tfremde Fahrt: Stand {fremde.Stand}, Team {Team(fremde)}, Leiter {fremde.Leiter}, anderer {m[1]}, Spieler {ich}, Art {fremde.Art}, Ziel {fremde.Ziel}");
            if (fremde is not null) P("Aufhören: die Fahrt des anderen bleibt mit ihm", true, fremde.Stand == Fahrtstand.Geplant ? fremde.Leute.Contains(m[1]) && !fremde.Leute.Contains(ich) && Sauber(k, fremde) : fremde.Stand == Fahrtstand.Geplatzt && fremde.Leute.Count == 1);
            if (eigene is not null) P("Aufhören: eigene Fahrt abgesagt oder ohne ihn", true, eigene.Stand == Fahrtstand.Geplatzt || !eigene.Leute.Contains(ich) && Sauber(k, eigene));
            P("Aufhören zweimal: nichts", false, Rufe(ruhm, "HoereAuf"));
        });

        Versuch("Geld lassen", () =>
        {
            var (w, k, ich) = Neue(); var bez = Thema(k, "Beziehungen"); var m = Freie(k, ich, 2); foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));
            var f = Tour(k, new List<int> { m[0], ich }, 60)!; var p = Freie(k, ich, 10).First(x => !m.Contains(x) && !k.Beziehungen.HatPartner(x)); SF(Prop(bez, "Ich"), "Partner", p); SF(Prop(bez, "Ich"), "Stand", "Zusammen"); k.Verteiler.Schritt(() => Rufe(bez, "GeldFuerDenBerg", "geld_lassen", f.Nr, "0;0;0"));
            P("Geld lassen: Spieler fährt nicht mit, der andere bleibt", $"{m[0]}", Team(f));
        });

        Versuch("Partner auf den Berg", () =>
        {
            var (w, k, ich) = Neue(); var bez = Thema(k, "Beziehungen"); foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));
            var er = Freie(k, ich, 1, x => !k.Beziehungen.HatPartner(x))[0]; var m = Freie(k, ich, 3).First(x => x != er);
            var ichL = Prop(bez, "Ich"); SF(ichL, "Partner", er); SF(ichL, "Stand", "Zusammen");
            var f = Tour(k, new List<int> { ich, m }, 60)!; k.Beziehungen.Aendere(er, ich, 5, 5); k.Beziehungen.Aendere(ich, er, 5, 5);
            k.Verteiler.Schritt(() => Rufe(bez, "NimmtPartnerMit", f.Nr, "auf_den_berg")); int einmal = f.Leute.Count(x => x == er);
            k.Verteiler.Schritt(() => Rufe(bez, "NimmtPartnerMit", f.Nr, "auf_den_berg"));
            Console.WriteLine($"info\tPartner danach im Team: {einmal}");
            P("Partner mitnehmen zweimal: höchstens einmal im Team, Team sauber", true, f.Leute.Count(x => x == er) <= 1 && Sauber(k, f));
        });

        foreach (var was in new[] { "Zusammenziehen", "Heiraten" })
            Versuch(was, () =>
            {
                var (w, k, ich) = Neue(); var bez = Thema(k, "Beziehungen");
                var ichL = Prop(bez, "Ich"); var t = Art("Privatfrage"); var frage = Enum.Parse(t, was); string a = "", nach = ""; int versucht = 0;
                foreach (var er in Freie(k, ich, 25, x => !k.Beziehungen.HatPartner(x) && k.Bestand[x].Kletterer.Heimat != k.Bestand[ich].Kletterer.Heimat))
                {
                    var erL = Rufe(Feld(bez, "_leben"), "get_Item", er)!; versucht++;
                    foreach (var (l, p) in new[] { (ichL, er), (erL, ich) }) { SF(l, "Partner", p); SF(l, "Stand", "Zusammen"); SF(l, "Seit", -20000); SF(l, "WohntMit", false); SF(l, "Heirat", 0); }
                    var z = Feld(bez, "Z"); SF(z, "NeinZusammen", 0);
                    k.Beziehungen.Aendere(er, ich, 100, 100); k.Beziehungen.Aendere(ich, er, 100, 100);
                    a = Rufe(bez, "Frage", frage)!.ToString()!; nach = $"{k.Bestand[er].Kletterer.Heimat == k.Bestand[ich].Kletterer.Heimat}";
                    if (a == "Ja") break;
                }
                Console.WriteLine($"info\t{was}: Antwort {a} nach {versucht} Versuchen, danach gleicher Ort: {nach}");
                if (a == "Ja") { P(was + " mit Ja: beide am selben Ort", "True", nach); P(was + " ein zweites Mal: geht nicht", "GehtNicht", Rufe(bez, "Frage", frage)!.ToString()!); }
                else P(was + " ohne Ja: er bleibt, wo er war", "False", nach);
            });

        Versuch("Umziehen zwischen zwei Figuren", () =>
        {
            var (w, k, ich) = Neue(); var bez = Thema(k, "Beziehungen"); var leben = Feld(bez, "_leben");
            var ledig = Freie(k, ich, 6, x => !k.Beziehungen.HatPartner(x)); int a = ledig[0], b = ledig.First(x => x != a);
            var la = Rufe(leben, "get_Item", a)!; var lb = Rufe(leben, "get_Item", b)!; SF(la, "Partner", b); SF(la, "Stand", "Zusammen"); SF(la, "WohntMit", true); SF(lb, "Partner", a); SF(lb, "Stand", "Zusammen"); SF(lb, "WohntMit", true);
            string ziel = k.Bestand.Lebende.Select(p => p.Kletterer.Heimat).First(h => h != k.Bestand[a].Kletterer.Heimat && h != k.Bestand[b].Kletterer.Heimat);
            k.Verteiler.Schritt(() => k.Leute.ZiehtUm(a, ziel));
            P("Zwei Figuren als Paar: zieht einer, ziehen beide", $"{ziel} {ziel}", $"{k.Bestand[a].Kletterer.Heimat} {k.Bestand[b].Kletterer.Heimat}");
        });

        Versuch("Firma am Berg", () =>
        {
            var (w, k, ich) = Neue(); var exp = Thema(k, "Expeditionen"); int fertig = 0, gut = 0, tot = 0;
            var ziele = k.Regeln.Berge.Alle.Where(b => b.Hoehe > 7000).Select(b => b.Id).ToArray();
            var leute = Freie(k, ich, 60);
            foreach (var wer in leute)
            {
                var z = ziele[wer % ziele.Length]; var route = k.Kern.Karrierewelt.Fern.Routen(z).FirstOrDefault()?.Id ?? "";
                int vor = k.Fahrten.Alle.Count; bool ja = false; k.Verteiler.Schritt(() => ja = (bool)Rufe(exp, "FuehrtFirma", wer, z, route, k.Heute.AddDays(30))!); if (!ja) continue;
                var f = k.Fahrten.Alle.Last(x => x.Leiter == wer); Setze(f, "Stand", Fahrtstand.AmBerg);
                k.Verteiler.Schritt(() => Rufe(exp, "FirmaFertig", f.Nr)); fertig++;
                bool lebt = k.Bestand.Lebt(wer); if (!lebt) tot++;
                for (int i = 0, ende = 0; i < 400 && ende == 0; i++) { k.Weiter(5); if (k.Fahrten.Laufende(wer) != f && f.Stand != Fahrtstand.AmBerg) ende = 1; } if (f.Stand != Fahrtstand.AmBerg && k.Fahrten.Laufende(wer) != f) gut++; else Console.WriteLine($"info\tnoch offen nach 150 Tagen: Fahrt {f.Nr} Stand {f.Stand}, ab {f.Abreise:yyyy-MM-dd} bis {f.Rueckkehr:yyyy-MM-dd}, heute {k.Heute:yyyy-MM-dd}, Führer lebt {k.Bestand.Lebt(wer)}, läuft {k.Fahrten.Laufende(wer)?.Nr}");
                if (fertig == 12) break;
            }
            Console.WriteLine($"info\tFirmenfahrten zu Ende gerechnet: {fertig}, davon Führer tot: {tot}");
            P("Firmenfahrt fertig: Fahrt zu, Führer hat sie nicht mehr offen", fertig, gut);
        });
        Versuch("Neue Route mit dem Mentor", () =>
        {
            var (w, k, ich) = Neue(); var leute = Thema(k, "Leute"); foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));
            var mentor = Freie(k, ich, 1)[0]; var z = "OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES"; var route = k.Kern.Karrierewelt.Fern.Routen(z).First().Id;
            int vor = k.Fahrten.Von(ich).Count(); k.Verteiler.Schritt(() => Rufe(leute, "GeheNeueRoute", mentor, z + "\t" + route)); var f = k.Fahrten.Von(ich).Where(x => x.Leiter == mentor).ToArray();
            P("Neue Route: genau eine Fahrt mit Mentor und Spieler", true, f.Length == 1 && f[0].Leute.Count(x => x == ich) == 1 && f[0].Leute.Count(x => x == mentor) == 1 && Sauber(k, f[0]));
        });

        Versuch("Auftrag vom Verein", () =>
        {
            var (w, k, ich) = Neue(); var exp = Thema(k, "Expeditionen"); foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));
            var vereine = ((IDictionary)Feld(exp, "_vereine")).Values.Cast<object>().ToList(); int gemacht = 0, gut = 0;
            foreach (var v in vereine)
            {
                var g = Rufe(exp, "Geber", (string)Feld(v, "Id")); if (g is null) continue; if ((string)Feld(v, "Ziel") == "") { var z = "OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES"; SF(v, "Ziel", z); SF(v, "Route", k.Kern.Karrierewelt.Fern.Routen(z).First().Id); }
                var vorher = k.Fahrten.Von(ich).Select(x => x.Nr).ToHashSet(); k.Verteiler.Schritt(() => Rufe(exp, "NimmtAuftrag", v, g, k.Heute.AddDays(40))); var neu = k.Fahrten.Von(ich).Where(x => !vorher.Contains(x.Nr)).ToArray();
                if (neu.Length == 0) continue; gemacht++; if (neu.Length == 1 && neu[0].Leute.Count(x => x == ich) == 1 && Sauber(k, neu[0]) && (int)Feld(v, "Fahrt") == neu[0].Nr) gut++;
                k.Verteiler.Schritt(() => k.Fahrten.SageAb(neu[0], Platzgrund.Wetter));
                if (gemacht == 5) break;
            }
            P($"Auftrag vom Verein: eine Fahrt, Spieler einmal, beim Verein vermerkt ({gemacht} Vereine)", true, gemacht > 0 && gut == gemacht);
        });

        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
