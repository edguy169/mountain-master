using System.Collections;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: die letzten offenen Stellen bei Geld und Verboten
    public static void Grenze40(int saat)
    {
        var p = new Pr(saat, 10); var k = p.K; int ich = p.Ich;
        var ruhm = p.T("Ruhm"); var leu = p.T("Leute"); var bez = p.T("Beziehungen"); var fern = p.T("Fern"); var zeit = p.T("Zeit"); var asm = k.GetType().Assembly;
        Type Typ(string n) => asm.GetTypes().First(t => t.Name == n);
        var zahl = new SortedDictionary<string, int>(); void Zz(string s) { zahl[s] = zahl.GetValueOrDefault(s) + 1; }
        object Leer(Type t) => RuntimeHelpers.GetUninitializedObject(t);
        object Neu(Type t, params object?[] a) => t.GetConstructors(Pr.F).First(c => c.GetParameters().Length == a.Length).Invoke(a);

        // Ferne Fahrten mitschreiben, solange sie neu sind
        var gefangen = new Dictionary<int, (JsonObject Stand, double Gehtage, bool Exp)>();
        var fahrten = (IDictionary)Pr.E(fern, "_fahrten")!;
        for (int w = 0; w < 300; w++)
        {
            p.W.K.Weiter(1);
            foreach (var x in fahrten.Values.Cast<object>().ToList())
            {
                int nr = (int)Pr.E(x, "Nr")!; if (gefangen.ContainsKey(nr)) continue;
                bool exp = (bool)Pr.E(x, "Expedition")!; if (gefangen.Values.Count(v => v.Exp == exp) >= 12) continue;
                gefangen[nr] = ((JsonObject)Pr.M(x, "Speichern")!, ((DateOnly)Pr.E(x, "Ab")!).DayNumber - k.Heute.DayNumber, exp);
            }
        }
        p.Info($"ferne Fahrten gefangen: {gefangen.Count}, davon Expeditionen {gefangen.Values.Count(v => v.Exp)}");
        var fahrtT = Typ("Fernfahrt"); var regal = Pr.E(fern, "_regal");
        object Laden((JsonObject Stand, double Gehtage, bool Exp) g) { var x = fahrtT.GetMethods(Pr.F).First(m => m.Name == "Laden").Invoke(null, new object[] { g.Stand.DeepClone().AsObject() })!; Pr.S(x, "Aus", null); return x; }
        object LaufFuer(object x)
        {
            var ge = Pr.M(fern, "Gegend", (string)Pr.E(x, "Karte")!)!; Pr.M(ge, "HoleSeileNach", k, regal);
            var kern = Pr.M(ge, "Eigener", k, regal)!; var lauf = Pr.M(fern, "Lauf", x, true)!; Pr.M(lauf, "Auf", kern); return lauf;
        }
        DateOnly Ende(object a) => (DateOnly)Pr.E(a, "Ende")!;

        p.Versuch("Expedition mit festem Schlusstag", () =>
        {
            int fertig = 0;
            foreach (var g in gefangen.Values.Where(v => v.Exp))
            {
                if (fertig >= 4) break;
                var x0 = Laden(g); var ab = (DateOnly)Pr.E(x0, "Ab")!; Pr.S(x0, "Schluss", null);
                var a0 = Pr.M(LaufFuer(x0), "Expedition", g.Gehtage); if (a0 is null) { Zz("157 ohne Lagerplan"); continue; }
                var n = Ende(a0); if (n <= ab.AddDays(3)) { Zz("157 zu kurz"); continue; }
                fertig++;
                foreach (var (wie, s) in new[] { ("einen Tag vor Abreise", ab.AddDays(-1)), ("am Abreisetag", ab), ("einen Tag danach", ab.AddDays(1)), ("einen Tag vor dem eigenen Ende", n.AddDays(-1)), ("am eigenen Ende", n), ("einen Tag nach dem Ende", n.AddDays(1)) })
                {
                    var x = Laden(g); Pr.S(x, "Schluss", (DateOnly?)s);
                    var a = Pr.M(LaufFuer(x), "Expedition", g.Gehtage)!;
                    var soll = s >= n ? n : s > ab ? s : ab;
                    p.P("Fernlauf 157 die Expedition hört am festen Schlusstag auf", $"Fahrt {Pr.E(x, "Nr")}, Abreise {ab}, von selbst zu Ende {n}, Schluss {wie}", soll, Ende(a)); Zz("157 " + wie);
                }
            }
        });

        p.Versuch("Tour bis zu einem Tag", () =>
        {
            int fertig = 0; var schrittT = Typ("Bergtour");
            var lauflaeuft = schrittT.Assembly.GetTypes().First(t => t.Name == "Fernlauf");
            var laufeBis = lauflaeuft.GetMethods(Pr.F).First(m => m.Name == "LaufeBis");
            foreach (var g in gefangen.Values.OrderBy(v => v.Exp ? 1 : 0))
            {
                if (fertig >= 6) break;
                var x0 = Laden(g); var ab = (DateOnly)Pr.E(x0, "Ab")!; Pr.S(x0, "Schluss", null);
                var l0 = LaufFuer(x0); var a0 = Pr.M(l0, "Tour", new object?[] { null }); if (a0 is null) { Zz("63 kein Ergebnis"); continue; }
                fertig++; var n = Ende(a0); int versuche = Convert.ToInt32(Pr.E(a0, "Versuche"));
                // bis vor dem Losgehen und weit danach
                var l1 = LaufFuer(Laden(g) is var x1 && Set(x1) ? x1 : x1); var a1 = Pr.M(l1, "Tour", (DateTime?)ab.ToDateTime(TimeOnly.MinValue));
                if (versuche == 0) Zz("63 kein Losgehtag, Ergebnis auch mit Grenze"); else p.P("Fernlauf 63 bis zum Abreisetag um null Uhr geht noch niemand los", $"Fahrt {Pr.E(x0, "Nr")}", "kein Ergebnis, keine Tour", $"{(a1 is null ? "kein Ergebnis" : "Ergebnis")}, {(Pr.E(l1, "Offen") is null ? "keine Tour" : "Tour läuft")}"); Zz("63 vor dem Losgehen");
                var x2 = Laden(g); Set(x2); var l2 = LaufFuer(x2); var a2 = Pr.M(l2, "Tour", (DateTime?)ab.AddDays(400).ToDateTime(TimeOnly.MinValue));
                p.P("Fernlauf 63 weit nach dem Ende kommt dasselbe Ergebnis wie ohne Grenze", $"Fahrt {Pr.E(x0, "Nr")}, Ende {n}", $"{n} {Pr.E(a0, "Geschafft")} {Pr.E(a0, "Versuche")}", a2 is null ? "kein Ergebnis" : $"{Ende(a2)} {Pr.E(a2, "Geschafft")} {Pr.E(a2, "Versuche")}"); Zz("63 weit danach");
                int laufend = 0; p.Info($"63 Fahrt {Pr.E(x0, "Nr")} Tage {n.DayNumber - ab.DayNumber} Versuche {versuche}");
                foreach (int stunden in Enumerable.Range(1, (n.DayNumber - ab.DayNumber + 2) * 12).Select(i => i * 2))
                {
                    var bis = ab.ToDateTime(TimeOnly.MinValue).AddHours(stunden);
                    var x = Laden(g); Set(x); var l = LaufFuer(x); var a = Pr.M(l, "Tour", (DateTime?)bis); var t = Pr.E(l, "Offen");
                    if (a is not null) { Zz("63 in der Mitte schon fertig"); break; } if (t is null) { Zz("63 in der Mitte noch nicht los"); continue; } if (laufend++ >= 5) break;
                    var gruppen = ((IEnumerable)Pr.E(t, "Gruppen")!).Cast<object>().ToList();
                    bool zuFrueh = gruppen.Any(q => Pr.E(q, "Stand")!.ToString() == "Unterwegs" && (DateTime)Pr.E(q, "Jetzt")! < bis);
                    p.P("Fernlauf 63 die laufende Tour steht mindestens an der Grenze", $"Fahrt {Pr.E(x0, "Nr")}, Grenze {bis:s}", "niemand zurück", zuFrueh && !(bool)Pr.E(t, "Fertig")! ? "noch jemand davor" : "niemand zurück"); Zz("63 in der Mitte");
                    if (laufend % 2 == 0 && !(bool)Pr.E(t, "Fertig")!) { laufeBis.Invoke(null, new object?[] { t, null }); p.P("Fernlauf 71 ohne Grenze läuft die Tour zu Ende", $"Fahrt {Pr.E(x0, "Nr")}, direkt aus der laufenden Tour", true, Pr.E(t, "Fertig")); Zz("71 ohne Grenze, vorher nicht fertig"); continue; }
                    var tag = DateOnly.FromDateTime(bis).AddDays(1); laufeBis.Invoke(null, new object?[] { t, (DateOnly?)tag });
                    var grenze = tag.ToDateTime(TimeOnly.MinValue); gruppen = ((IEnumerable)Pr.E(t, "Gruppen")!).Cast<object>().ToList();
                    bool davor = gruppen.Any(q => Pr.E(q, "Stand")!.ToString() is "Unterwegs" or "BeiAnderen" && (DateTime)Pr.E(q, "Jetzt")! < grenze);
                    p.P("Fernlauf 71 mit Grenze läuft die Tour bis zu diesem Tag", $"Fahrt {Pr.E(x0, "Nr")}, Tag {tag}", "niemand zurück", davor && !(bool)Pr.E(t, "Fertig")! ? "noch jemand davor" : "niemand zurück"); Zz("71 mit Grenze");
                    bool vorherFertig = (bool)Pr.E(t, "Fertig")!;
                    laufeBis.Invoke(null, new object?[] { t, null });
                    p.P("Fernlauf 71 ohne Grenze läuft die Tour zu Ende", $"Fahrt {Pr.E(x0, "Nr")}, vorher fertig {vorherFertig}", true, Pr.E(t, "Fertig")); Zz($"71 ohne Grenze, vorher fertig {vorherFertig}");
                }
            }
            bool Set(object x) { Pr.S(x, "Schluss", null); return true; }
        });

        var irgend = gefangen.Values.First();
        p.Versuch("Gerettet", () =>
        {
            var x = Laden(irgend); var lauf = LaufFuer(x); var kern = Pr.E(k, "Kern")!; Pr.S(lauf, "_k", kern);
            var anlaesse = (IList)Pr.E(kern, "Berganlaesse")!; var einsaetze = (IList)Pr.E(kern, "Einsaetze")!;
            var anlassT = Typ("Berganlass"); var artT = Typ("Berganlassart"); var einsatzT = Typ("Rettungseinsatz"); var stufeT = Typ("Rettungsstufe");
            const int G = 1_000_000;
            foreach (var (wem, von) in new[] { (0, 0), (1, 2), (G - 1, G - 1), (G, 2), (G + 1, 2), (2, G), (2, G + 1), (G - 1, 0), (G, G) })
            foreach (double kosten in new[] { 0.0, 1, 1.4, 1.6, 2999 })
            foreach (int anzahl in new[] { 0, 1, 2 })
            {
                anlaesse.Clear(); einsaetze.Clear();
                for (int i = 0; i < anzahl; i++) anlaesse.Add(Neu(anlassT, wem, von, Enum.ToObject(artT, 0)));
                var fuer = new List<int> { G - 1, 3, G, 1, G + 5 };
                for (int i = 0; i < anzahl; i++) einsaetze.Add(Neu(einsatzT, k.Heute, "x", Enum.ToObject(stufeT, 0), 1, kosten, fuer, true, 0));
                var a = Leer(Typ("Fernausgang")); var an = Activator.CreateInstance(Typ("Fernausgang"), true)!;
                Pr.M(lauf, "Gerettet", an);
                int zaehlt = anzahl > 0 && wem < G && von < G ? 1 : 0;
                var ist = (IList)Pr.E(an, "Anlaesse")!; var rett = ((IEnumerable)Pr.E(an, "Rettung")!).Cast<object>().Select(r => $"{((ValueTuple<int, int[]>)r).Item1}:{string.Join("+", ((ValueTuple<int, int[]>)r).Item2)}").ToList();
                string soll = string.Join(",", Enumerable.Repeat($"{(int)Math.Round(kosten)}:1+3+{G - 1}", anzahl));
                p.P("Fernlauf 79 nur echte Leute, jeder Anlass einmal, Kosten und Gerettete je Einsatz", $"wem {wem}, von {von}, {anzahl} mal, Kosten {kosten}", $"{zaehlt} Anlässe, {soll}, leer 0 0", $"{ist.Count} Anlässe, {string.Join(",", rett)}, leer {anlaesse.Count} {einsaetze.Count}"); Zz($"79 {anzahl}");
            }
        });

        p.Versuch("Körperlich", () =>
        {
            var x = Laden(irgend); var lauf = LaufFuer(x);
            var koerperT = Typ("Koerper"); var leidenT = Typ("Leiden"); var artT = Typ("Zustandsart"); var stufeT = Typ("Stufe"); var mitgliedT = Typ("Mitglied"); var geherT = Typ("Geher");
            var wer = k.Bestand.Lebende.First(q => q.Nummer != ich).Nummer; var kletterer = k.Bestand[wer].Kletterer;
            var kern = Pr.E(k, "Kern")!;
            var arten = Enum.GetValues(artT).Cast<object>().ToList(); var stufen = Enum.GetValues(stufeT).Cast<object>().ToList();
            var kMap = (IDictionary)Pr.E(x, "Koerper")!;
            foreach (var art in arten)
            foreach (var (heil, rest) in new[] { (0.0, 1.0), (1.0, 1.0), (2.0, 1.0), (2.01, 1.0), (3.0, 1.0), (4.0, 0.5), (4.1, 0.5), (100.0, 0.0), (100.0, 0.02), (100.0, 0.021), (400.0, 1.0) })
            foreach (var stufe in stufen)
            foreach (string schon in new[] { "nichts", "gleich", "tiefer", "höher", "andere Art", "andere Person" })
            {
                int st = Convert.ToInt32(stufe);
                kMap.Clear();
                if (schon != "nichts")
                {
                    int alt = schon == "tiefer" ? st - 1 : schon == "höher" ? st + 1 : st;
                    string altArt = schon == "andere Art" ? arten.First(q => !q.Equals(art)).ToString()! : art.ToString()!;
                    kMap[schon == "andere Person" ? wer + 1 : wer] = new JsonObject { ["leiden"] = new JsonArray(new JsonArray(altArt, alt, 1.0, 10.0)) };
                }
                var koerper = Pr.M(kern, "Koerper", wer)!; var liste = (IList)Pr.E(koerper, "_leiden")!; liste.Clear();
                var le = Leer(leidenT); Pr.S(le, "Art", art); Pr.S(le, "Stufe", stufe); Pr.S(le, "Rest", rest); Pr.S(le, "Heiltage", Convert.ChangeType(heil, leidenT.GetProperty("Heiltage")!.PropertyType)); liste.Add(le);
                var m = Leer(mitgliedT); Pr.S(m, "Geher", Neu(geherT, kletterer, koerper, null));
                var a = Activator.CreateInstance(Typ("Fernausgang"), true)!;
                Pr.M(lauf, "Koerperlich", a, m, k.Heute);
                double h = Convert.ToDouble(Pr.E(le, "Heiltage")); int tage = (int)Math.Ceiling(h * rest);
                bool hatte = schon is "gleich" or "höher";
                string soll = !hatte && tage >= 3 ? $"1 {wer} Verletzt {(int)Convert.ToInt32(art) * 10 + st} {tage}" : "0";
                var erg = ((IEnumerable)Pr.E(a, "Ereignisse")!).Cast<object>().Select(e => $"1 {Pr.E(e, "Wer")} {Pr.E(e, "Art")} {Pr.E(e, "Zahl")} {Pr.E(e, "Tage")}").ToList();
                p.P("Fernlauf 35 gemeldet wird nur, was neu oder schlimmer ist und drei Tage oder länger dauert", $"{art} {stufe}, Heiltage {h}, Rest {rest}, vorher {schon}", soll, erg.Count == 0 ? "0" : string.Join(";", erg)); Zz($"35 {schon} {(tage < 3 ? "kurz" : tage == 3 ? "drei" : "lang")}");
                liste.Clear();
            }
            kMap.Clear();
        });

        p.Versuch("Sammellisten", () =>
        {
            var W = Pr.E(ruhm, "W")!; var R = Pr.E(ruhm, "R")!;
            var listen = ((IEnumerable)Pr.E(R, "Listen")!).Cast<object>().ToList();
            var faktoren = (double[])Pr.E(R, "SammelFaktor")!; double jeBerg = (double)Pr.E(R, "SammelJeBerg")!, hoechstens = (double)Pr.E(R, "SammelHoechstens")!, preisRuhm = Convert.ToDouble(Pr.E(W, "RuhmPreise")), schlag = Convert.ToDouble(Pr.E(W, "NurSchlagzeile"));
            var voll = (IDictionary)Pr.E(ruhm, "_listenVoll")!; var zeiten = (IDictionary)Pr.E(ruhm, "_listenZeit")!;
            var id = Pr.E(ruhm, "_id")!; int Id(string s) => (int)id.GetType().GetProperty("Item", new[] { typeof(string) })!.GetValue(id, new object[] { s })!;
            var namen = Pr.E(ruhm, "_name")!; var tourT = Typ("Sammeltour");
            var personen = p.Alle.Where(w => k.Bestand.Lebt(w)).ToList(); int naechste = 0;
            double Rund(double v) => Convert.ToDouble(Pr.M(ruhm.GetType(), "Rund", v));
            p.Info($"Listen {listen.Count}, Faktoren {string.Join(" ", faktoren)}, je Berg {jeBerg}, höchstens {hoechstens}");
            foreach (var l in listen)
            {
                var ziele = ((IEnumerable)Pr.E(l, "Ziele")!).Cast<object>().Select(z => (string)((System.Runtime.CompilerServices.ITuple)z)[0]!).ToList();
                var preise = ((IEnumerable)Pr.E(l, "Preise")!).Cast<double>().ToList(); int schonVor = (int)Pr.E(l, "SchonVor1963")!; string lid = (string)Pr.E(l, "Id")!;
                var bishers = new[] { schonVor, schonVor + 1, schonVor + 2, schonVor + 3, preise.Count - 1, preise.Count, preise.Count + 1 }.Where(b => b >= schonVor).Distinct().OrderBy(b => b).ToList();
                foreach (int bisher in bishers) foreach (bool erstes in new[] { true, false }) foreach (bool fehlt in new[] { false, true }) foreach (double w in new[] { 1.0, 7.5 })
                {
                    int wer = personen[naechste++ % personen.Count];
                    var n = namen.GetType().GetProperty("Item", new[] { typeof(int) })!.GetValue(namen, new object[] { wer })!;
                    var voller = Pr.E(n, "Voll")!; var sammelt = (IDictionary)Pr.E(n, "Sammelt")!; var taten = (IList)Pr.E(n, "Taten")!;
                    Pr.M(voller, "Clear"); sammelt.Clear(); taten.Clear(); zeiten.Clear(); voll.Clear(); voll[lid] = bisher - schonVor;
                    for (int i = fehlt ? 1 : 0; i < ziele.Count; i++) sammelt[Id(lid + "|" + ziele[i])] = Neu(tourT, w, 0, p.Tag);
                    if (!erstes) Pr.M(voller, "Add", Id("voll|" + lid));
                    p.Schritt(() => Pr.M(ruhm, "PruefeListe", wer, n, l, 1));
                    var tat = taten.Cast<object>().FirstOrDefault(t => (int)Pr.E(t, "Was")! == Id("liste|" + lid));
                    double faktor = erstes ? faktoren[Math.Min(2, bisher)] : 1, preis = erstes && bisher < preise.Count ? preise[bisher] : 0;
                    double wert = w * ziele.Count * Math.Min(hoechstens, jeBerg * ziele.Count);
                    double basis = faktor > 1 ? ziele.Sum(z => { var ang = Pr.M(W, "AngabeZu", z); return ang is null ? 0 : Convert.ToDouble(Pr.E(ang, "Ruhm")); }) * faktor + preis * preisRuhm : 0;
                    string soll = fehlt ? "nichts" : $"{Rund(wert * faktor + preis)} {(Rund(basis) * schlag > 0 ? Rund(basis) : 0)} {(erstes ? 1 : 0)}";
                    string ist = tat is null ? "nichts" : $"{Convert.ToDouble(Pr.E(tat, "Wert"))} {Convert.ToDouble(Pr.E(tat, "Basis"))} {(voll[lid] is int z2 ? z2 - (bisher - schonVor) : -1)}";
                    p.P("RuhmTouren 159 Faktor und Preis nach Platz in der Reihe, 166 Wert und Ruhm der vollen Liste", $"{lid}, vorher schon {bisher}, erstes Mal {erstes}, ein Berg fehlt {fehlt}, Wert je Berg {w}", soll, ist); Zz($"159 platz {Math.Min(bisher, 3)}{(bisher >= preise.Count ? " ohne Preis" : "")} {erstes} {fehlt}");
                }
            }
        });

        p.Versuch("Beste Zeit", () =>
        {
            var gipfelT = Typ("Gipfel"); var ergT = Typ("Bergergebnis"); var tourT = Typ("Tourergebnis"); var pwT = Typ("Personenwert"); var leistT = Typ("Leistung"); var glT = Typ("Gipfelleistung"); var preisT = Typ("Preis"); var fahrtKl = Typ("Fahrt");
            var werte = Pr.E(Pr.E(k, "Kern")!, "Wertregeln")!;
            var ziele = k.Regeln.Berge.Alle.Select(b => b.Id).Where(z => Pr.M(werte, "AngabeZu", z) is { } b && !(bool)Pr.E(b, "Hauptgipfel8000")!).Take(3).ToList();
            IList Liste(Type t, params object?[] a) { var l = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(t))!; foreach (var x in a) l.Add(x); return l; }
            int nr = 0;
            foreach (var ziel in ziele) foreach (int gipfel in new[] { 0, 1, 2, 3 }) foreach (double stunden in new[] { -1.0, 0, 0.001, 0.01, 1, 12.34 })
            {
                string weg = "probeweg" + (++nr);
                var gl = Enumerable.Range(0, gipfel).Select(i => Neu(glT, null, 0, i == 0 ? weg : weg + "b" + i, false, false, null, Liste(Typ("Rekord")))).ToArray();
                var le = Neu(leistT, Liste(glT, gl), 1, 1.0, 1.0, null, Liste(preisT), stunden);
                var pw = Neu(pwT, ich, Enum.ToObject(Typ("Rolle"), 0), 1.0, Liste(leistT, le), 0.0, 0.0, false);
                var tour = Neu(tourT, Liste(pwT, pw), null);
                var erg = Neu(ergT, Array.Empty<int>(), null, "", false, false, tour);
                var f = Leer(fahrtKl); Pr.S(f, "Ziel", ziel);
                var m = Neu(gipfelT, f, erg);
                p.Schritt(() => Pr.M(zeit, "MerkeErfolg", m));
                double ist = (double)Pr.M(fern, "Bestzeit", weg)!;
                double soll = gipfel == 1 && stunden > 0 ? Math.Max(1, Math.Round(stunden * 100)) / 100.0 : 0;
                p.P("ZeitthemaGeschichte 25 eine Zeit wird nur für einen einzelnen Gipfel und über null gemerkt", $"{ziel}, {gipfel} Gipfel, {stunden} Stunden", soll, ist); Zz($"25 gipfel {gipfel} {(stunden > 0 ? "über null" : "nicht")}");
            }
        });

        p.Versuch("Nachfolger", () =>
        {
            var kinder = (IList)Pr.E(ruhm, "_kinder")!; var kindT = kinder.GetType().GetGenericArguments()[0];
            var namen = Pr.E(ruhm, "_name")!; var n = namen.GetType().GetProperty("Item", new[] { typeof(int) })!.GetValue(namen, new object[] { ich })!;
            var lebende = p.Alle.Where(w => k.Bestand.Lebt(w)).ToList(); var tote = Enumerable.Range(1, lebende.Max()).Where(w => k.Bestand.Finde(w) is not null && !k.Bestand.Lebt(w)).ToList();
            p.Info($"Tote im Bestand {tote.Count}");
            var standAlt = Pr.E(n, "Stand")!; var alt = kinder.Cast<object>().ToList();
            foreach (string stand in new[] { "Aktiv", "Halbrente", "Rente" })
            foreach (int jahre in new[] { 17, 18, 19 }) foreach (int tage in new[] { -1, 0, 1 }) foreach (string wer in new[] { "nicht angelegt", "lebt", "tot" })
            {
                if (wer == "tot" && tote.Count == 0) continue;
                Pr.S(n, "Stand", Enum.Parse(Typ("Karrierestand"), stand)); kinder.Clear();
                var geb = k.Heute.AddYears(-jahre).AddDays(tage); int nummer = wer == "lebt" ? lebende[0] : wer == "tot" ? tote[0] : 0;
                var kd = Leer(kindT); Pr.S(kd, "Nummer", 900); Pr.S(kd, "Geboren", geb.DayNumber); Pr.S(kd, "Wer", nummer); kinder.Add(kd);
                int alter = k.Heute.Year - geb.Year - ((k.Heute.Month, k.Heute.Day).CompareTo((geb.Month, geb.Day)) < 0 ? 1 : 0);
                int soll = stand == "Rente" && alter >= 18 && wer != "tot" ? 1 : 0;
                var ist = ((ICollection)Pr.E(ruhm, "Nachfolger")!).Count;
                p.P("RuhmRueckblick 44 Nachfolger ist nur ein erwachsenes Kind, das lebt, und erst nach dem Ende der Karriere", $"Stand {stand}, geboren vor {jahre} Jahren und {tage} Tagen, Kind {wer}", soll, ist); Zz($"44 {stand} {(alter < 18 ? "unter" : alter == 18 ? "genau" : "über")} {wer}");
            }
            Pr.S(n, "Stand", standAlt); kinder.Clear(); foreach (var a in alt) kinder.Add(a);
        });

        p.Versuch("Nachruf Familie", () =>
        {
            var leben = Pr.E(bez, "_leben")!; var standT = Typ("Familienstand");
            var lebende = p.Alle.Where(w => k.Bestand.Lebt(w) && w != ich).ToList();
            var tote = Enumerable.Range(1, lebende.Max()).Where(w => k.Bestand.Finde(w) is not null && !k.Bestand.Lebt(w)).ToList();
            foreach (int wer in lebende.Take(5))
            foreach (var stand in Enum.GetValues(standT)) foreach (string partner in new[] { "keiner", "lebt", "tot" }) foreach (var kinderAlter in new[] { new int[0], new[] { -1 }, new[] { 0 }, new[] { 1 }, new[] { 1, 1 }, new[] { 1, 1, 1 }, new[] { 1, -1 } })
            {
                if (partner == "tot" && tote.Count == 0) continue;
                var l = Pr.M(leben, "Finde", wer); if (l is null) continue;
                int pn = partner == "lebt" ? lebende.Last() : partner == "tot" ? tote[0] : 0;
                Pr.S(l, "Stand", stand); Pr.S(l, "Partner", pn);
                var kd = (IList)Pr.E(l, "Kinder")!; kd.Clear(); foreach (int d in kinderAlter) kd.Add(k.Heute.AddYears(-18).AddDays(d).DayNumber);
                string s = stand.ToString()!; bool allein = s is "Allein" or "Getrennt";
                int nummer = allein ? 0 : pn; int unter = kinderAlter.Count(d => d > 0);
                bool name = nummer > 0 && k.Bestand.Lebt(nummer);
                string soll = (name, unter) switch { (true, 0) => "nachruf_partner", (true, 1) => "nachruf_partner_kind", (true, _) => "nachruf_partner_kinder", (false, 1) => "nachruf_kind", (false, > 1) => "nachruf_kinder", _ => nummer == 0 && s == "Verheiratet" ? "nachruf_zuhause" : "" };
                string ist = (string)Pr.M(ruhm, "Familie", wer)!;
                var teile = System.Text.RegularExpressions.Regex.Matches(ist, "nachruf_[a-z_]+").Select(q => q.Value).ToList();
                p.P("RuhmPrivat 40 welcher Satz über Partner und Kinder im Nachruf steht", $"Person {wer}, Stand {s}, Partner {partner}, Kinder {string.Join(",", kinderAlter)}", soll, ist.Length == 0 ? "" : teile.Count == 1 ? teile[0] : "unklar: " + ist); Zz($"40 {s} {partner} {unter}");
            }
        });

        p.Versuch("Rechte Geld", () =>
        {
            var namen = Pr.E(ruhm, "_name")!; var lebende = p.Alle.Where(w => k.Bestand.Lebt(w) && w != ich).ToList();
            var tote = Enumerable.Range(1, lebende.Max()).Where(w => k.Bestand.Finde(w) is not null && !k.Bestand.Lebt(w)).ToList();
            var tT = Typ("GegenRechteVeroeffentlicht"); int nr = 500000; FragtSeiten.Fragt = true;
            p.Info($"108 Spieler {k.Spieler} ich {ich} anderer {lebende[20]} lebt {k.SpielerLebt}, Fragen offen {k.Fragen.Offen.Count}");
            foreach (string leiter in new[] { "Spieler", "anderer" }) foreach (int betrag in new[] { -1, 0, 1, 2, 100000 }) foreach (string wer in new[] { "lebt", "tot" }) foreach (bool schonNein in new[] { false })
            {
                if (wer == "tot" && tote.Count == 0) continue;
                int w = wer == "lebt" ? lebende[nr % 7] : tote[0]; int lt = leiter == "Spieler" ? ich : lebende[20];
                int vorher = k.Fragen.Offen.Count(q => q.Art == "ruhm/rechte_geld");
                var m = Neu(tT, w, lt, ++nr, betrag);
                p.Schritt(() => Pr.M(ruhm, "GegenDieRechte", m));
                int soll = leiter == "Spieler" && betrag > 0 && wer == "lebt" ? 1 : 0;
                var neu = k.Fragen.Offen.Where(q => q.Art == "ruhm/rechte_geld").ToList();
                if (soll == 1 && neu.Count == vorher) p.P("RuhmEreignisse 108 nach Geld gefragt wird nur der Leiter, bei einem Betrag über null und solange der andere lebt", $"Leiter {leiter}, Betrag {betrag}, er {wer}", soll, neu.Count - vorher); Zz($"108 {leiter} {(betrag < 0 ? -1 : betrag == 0 ? 0 : 1)} {wer}");
                foreach (var q in neu) k.Fragen.NimmZurueck(q.Nr);
            }
        });

        p.Versuch("Ehrung", () =>
        {
            var namen = Pr.E(ruhm, "_name")!; object N(int w) => namen.GetType().GetProperty("Item", new[] { typeof(int) })!.GetValue(namen, new object[] { w })!;
            var lebende = p.Alle.Where(w => k.Bestand.Lebt(w) && w != ich).ToList(); int naechste = 30;
            var tote = Enumerable.Range(1, lebende.Max()).Where(w => k.Bestand.Finde(w) is not null && !k.Bestand.Lebt(w) && Pr.M(namen, "Finde", w) is not null).ToList();
            int grenzAlter = ((System.Text.Json.JsonElement)Pr.E(ruhm, "Ehren")!).GetProperty("alter").GetInt32(); double preisAb = Convert.ToDouble(Pr.E(ruhm, "_preisAb")), halleAb = Convert.ToDouble(Pr.E(ruhm, "_halleAb"));
            p.Info($"Ehrung ab {grenzAlter} Jahren, Preis ab {preisAb}, Halle ab {halleAb}, Tote {tote.Count}");
            foreach (string stand in new[] { "Aktiv", "Halbrente", "Rente" }) foreach (int jahre in new[] { grenzAlter - 1, grenzAlter, grenzAlter + 1 }) foreach (int tage in new[] { -1, 0, 1 }) foreach (double werk in new[] { preisAb - 1, preisAb, halleAb - 1, halleAb })
            {
                int w = lebende[naechste++]; var n = N(w);
                Pr.S(n, "Stand", Enum.Parse(Typ("Karrierestand"), stand)); Pr.S(n, "Ehrung", 0); Pr.S(n, "Lebenswerk", werk);
                p.Geb(w, k.Heute.AddYears(-jahre).AddDays(tage));
                p.Schritt(() => Pr.M(ruhm, "PruefeEhrung", w));
                bool darf = stand != "Aktiv" || k.Bestand.Alter(w) >= grenzAlter;
                int soll = !darf ? 0 : werk >= halleAb ? 2 : werk >= preisAb ? 1 : 0;
                // Gegenprobe zum Alter: selbst gerechnet
                var g = k.Heute.AddYears(-jahre).AddDays(tage); int alter = k.Heute.Year - g.Year - ((k.Heute.Month, k.Heute.Day).CompareTo((g.Month, g.Day)) < 0 ? 1 : 0);
                if (alter != k.Bestand.Alter(w)) Zz("27 Alter anders gerechnet");
                p.P("RuhmEhrung 27 geehrt wird, wer nicht mehr voll dabei ist oder alt genug", $"Stand {stand}, geboren vor {jahre} Jahren und {tage} Tagen, Werk {werk}", soll, (int)Pr.E(n, "Ehrung")!); Zz($"27 {stand} {(alter < grenzAlter ? "jünger" : alter == grenzAlter ? "genau" : "älter")} {soll}");
            }
            foreach (int w in tote.Take(6))
            {
                var n = N(w); Pr.S(n, "Ehrung", 0); Pr.S(n, "Lebenswerk", halleAb);
                p.Schritt(() => Pr.M(ruhm, "PruefeEhrung", w));
                p.P("RuhmEhrung 27 geehrt wird, wer nicht mehr voll dabei ist oder alt genug", $"Toter {w}", 2, (int)Pr.E(n, "Ehrung")!); Zz("27 tot");
            }
        });

        p.Versuch("Lernen am Berg", () =>
        {
            var R = Pr.E(leu, "R")!; var faehT = Typ("Faehigkeit"); var alle = Enum.GetValues(faehT).Cast<object>().ToList();
            var je = alle.Select(f => (double)Pr.M(R, "PunkteJeBergtag", f)!).ToList();
            p.Info("Punkte je Bergtag " + string.Join(", ", alle.Select((f, i) => f + " " + je[i].ToString("0.###"))));
            var person = Pr.E(leu, "_person")!; var lern = Pr.E(leu, "_lern")!;
            var kraft = Convert.ToInt32(Enum.Parse(faehT, "Kraft"));
            int geprueft = 0;
            foreach (int w in p.Alle.Where(w => k.Bestand.Lebt(w) && w != ich))
            {
                if (geprueft >= 40) break;
                if (Pr.M(person, "Finde", w) is not { } ps || Pr.M(lern, "Finde", w) is not { } ls || !(bool)Pr.M(leu, "Klettert", w)!) continue;
                if (Pr.M(leu, "KrankBis", w) is not null || k.Fahrten.Laufende(w) is not null || k.Bestand[w].Art != Personenart.Kletterer) continue;
                var kl = k.Bestand[w].Kletterer; var rest = (double[])Pr.E(ls, "Rest")!;
                var arbeit = new HashSet<int>(); var beruf0 = ((IEnumerable)Pr.M(leu, "Arbeitstage", w, 365)!).Cast<object>().ToList();
                foreach (var t in beruf0) foreach (var q in (IEnumerable)Pr.M(R, "Arbeit", (string)(t.GetType().GetProperty("Key") is { } kk ? kk.GetValue(t)! : ((ITuple)t)[0]!))!) arbeit.Add(Convert.ToInt32(((ITuple)q)[0]));
                var indexer = kl.GetType().GetProperty("Item", new[] { faehT })!;
                foreach (var f in alle) { indexer.SetValue(kl, Convert.ChangeType(3, indexer.PropertyType), new[] { f }); rest[Convert.ToInt32(f)] = 0; }
                Pr.S(ps, "Unterwegs", Convert.ChangeType(0, Pr.E(ps, "Unterwegs")!.GetType())); Pr.S(ps, "Gerechnet", p.Tag - 365);
                p.Schritt(() => Pr.M(leu, "HoleNach", w));
                geprueft++;
                for (int i = kraft + 1; i < alle.Count; i++)
                {
                    if (arbeit.Contains(i)) { Zz("123 auch aus der Arbeit"); continue; }
                    bool gestiegen = Convert.ToDouble(indexer.GetValue(kl, new[] { alle[i] })) + rest[i] > 3;
                    p.P("LeuteLernen 123 am Berg lernt er nur das, wofür es Punkte je Bergtag gibt", $"Person {w}, {alle[i]}, Punkte je Bergtag {je[i]:0.###}", je[i] > 0, gestiegen); Zz($"123 {(je[i] > 0 ? "mit Punkten" : "ohne Punkte")}");
                }
            }
        });

        foreach (var z in zahl) p.Info($"{z.Key}: {z.Value}");
        p.Ende();
    }
}
