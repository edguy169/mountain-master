using System.Collections;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Preise, Kinder, Touren im Hintergrund, Ruhm und Rest
    public static void Grenze39(int saat)
    {
        var p = new Pr(saat); var k = p.K; var g = new G(p); int ich = p.Ich;
        var ruhm = p.T("Ruhm"); var leu = p.T("Leute"); var bez = p.T("Beziehungen"); var fern = p.T("Fern"); var zeit = p.T("Zeit"); var asm = k.GetType().Assembly;
        Type Typ(string n) => asm.GetTypes().First(t => t.Name == n);
        var zahl = new SortedDictionary<string, int>(); void Zz(string s) { zahl[s] = zahl.GetValueOrDefault(s) + 1; }
        FragtSeiten.Fragt = true;

        p.Versuch("Große Preise", () =>
        {
            var W = Pr.E(ruhm, "W")!; var R = Pr.E(ruhm, "R")!;
            var achter = ((IEnumerable)Pr.E(R, "Achttausender")!).Cast<string>().ToList();
            var preisWeg = (SortedSet<string>)Pr.E(ruhm, "_preisWeg")!; var grenze = (SortedDictionary<string, int>)Pr.E(ruhm, "_grenze")!;
            var bergT = Typ("Bergangabe"); var stufeT = Typ("Stufenrechnung"); var gipfelT = Typ("Gipfelleistung"); var leistT = Typ("Leistung"); var rekordT = Typ("Rekord"); var preisT = Typ("Preis");
            object Neu(Type t, params object?[] a) => t.GetConstructors().First(c => c.GetParameters().Length == a.Length).Invoke(a);
            double Preis(string name, string? berg = null) => Convert.ToDouble(Pr.E((berg is null ? Pr.M(W, "Preis", name) : Pr.M(W, "Preis", name, berg)) ?? Pr.M(W, "Preis", name, "")!, "Preis"));
            List<(string N, double P)> Lauf(string id, double bergRuhm, int rang, bool winter, bool inWand = false, int ort = 0, double hoehe = -1, bool mitWand = false, int stelle = 1, bool frei = false, int stufen = 0, double wandM = -1)
            {
                var echt = Pr.M(W, "AngabeZu", id)!;
                var berg = Neu(bergT, id, Pr.E(echt, "Name"), hoehe < 0 ? Pr.E(echt, "Hoehe") : hoehe, bergRuhm, Pr.E(echt, "Szene"), Pr.E(echt, "Hauptgipfel8000"), Pr.E(echt, "Nebengipfel"), Pr.E(echt, "Erschlossen"), Pr.E(echt, "Breite"));
                var rechnung = Neu(stufeT, stelle, stufen, 0, 0.0, 0, 0, 0);
                var gipfel = Neu(gipfelT, berg, ort, "", false, frei, rechnung, Array.CreateInstance(rekordT, 0));
                var gt = gipfelT.GetProperties().Where(x => x.Name is "InDerWand" or "Hoehenmeter" or "WandM"); foreach (var pr in gt) if (pr.Name == "InDerWand") Pr.S(gipfel, "InDerWand", inWand); else if (pr.Name == "WandM") Pr.S(gipfel, "WandM", Convert.ChangeType(wandM, pr.PropertyType)); 
                var liste = Array.CreateInstance(gipfelT, 1); liste.SetValue(gipfel, 0);
                var pl = Array.CreateInstance(preisT, mitWand ? 1 : 0); if (mitWand) pl.SetValue(Neu(preisT, "wand_ohne_seil|x", 1.0), 0);
                var leistung = Neu(leistT, liste, rang, 1.0, 1.0, null, pl, 0.0);
                return ((IEnumerable)Pr.M(ruhm, "Preise", leistung, winter, true)!).Cast<object>().Select(x => ((string)Pr.E(x, "Name")!, Convert.ToDouble(Pr.E(x, "Wert")))).ToList();
            }
            string everest = achter.First(a => (string)Pr.E(Pr.M(W, "AngabeZu", a)!, "Name")! == "Mount Everest");
            var altWeg = preisWeg.ToList(); var altGrenze = grenze.ToDictionary(x => x.Key, x => x.Value);
            foreach (var id in achter) foreach (int rang in new[] { 0, 1, 4, 5, 6 }) foreach (var (inWand, ort) in new[] { (false, 0), (true, 0), (false, -1) })
            {
                preisWeg.Clear(); var name = (string)Pr.E(Pr.M(W, "AngabeZu", id)!, "Name")!;
                var r = Lauf(id, 10, rang, false, inWand, ort);
                bool oben = !inWand && ort != -1;
                p.P("RuhmWertung 106 erster allein auf einem Achttausender ab Rang 5", $"{name}, Rang {rang}, in der Wand {inWand}, Ort {ort}", $"{oben && rang >= 5} {oben && rang >= 5 && name == "Mount Everest"}", $"{r.Any(x => x.N == "achttausender_allein")} {r.Any(x => x.N == "everest_allein")}"); Zz($"106 rang{Math.Sign(rang - 5)} oben{oben}");
            }
            var berge = (IDictionary)Pr.E(ruhm, "_berg")!;
            foreach (var id in achter) Pr.M(ruhm, "AmBerg", id);
            var winterAlt = achter.ToDictionary(a => a, a => Convert.ToInt32(Pr.E(berge[a]!, "Winter")));
            foreach (var id in achter) foreach (bool winter in new[] { false, true }) foreach (int schon in new[] { 0, 1, 2 }) foreach (int offen in new[] { 0, 1, 2 })
            {
                preisWeg.Clear(); var name = (string)Pr.E(Pr.M(W, "AngabeZu", id)!, "Name")!;
                var andere = achter.Where(a => a != id).ToList();
                foreach (var a in andere) Pr.S(berge[a]!, "Winter", 1); for (int i = 0; i < offen; i++) Pr.S(berge[andere[(i * 5) % andere.Count]]!, "Winter", 0);
                Pr.S(berge[id]!, "Winter", schon);
                var r = Lauf(id, 10, 1, winter).Where(x => x.N.StartsWith("achttausender_winter")).ToList();
                string soll = winter && schon == 0 ? $"{(offen == 0 ? Preis("letzter_achttausender_winter") : Preis("achttausender_winter", name)):0.####}" : "nichts";
                p.P("RuhmWertung 108 Winterpreis nur als Erster, der letzte Achttausender zählt mehr", $"{name}, Winter {winter}, schon {schon} Winterbesteigungen, noch {offen} andere ohne", soll, r.Count == 0 ? "nichts" : $"{r[0].P:0.####}"); Zz($"108 winter{winter} schon{schon} offen{offen}");
            }
            foreach (var a in achter) Pr.S(berge[a]!, "Winter", winterAlt[a]);
            var alle = g.Berge.Select(g.Id).Where(id => Pr.M(W, "AngabeZu", id) is not null && !achter.Contains(id)).Take(25).ToList();
            foreach (var id in alle)
            {
                var name = (string)Pr.E(Pr.M(W, "AngabeZu", id)!, "Name")!;
                foreach (double br in new[] { 24.99, 25, 25.01, 99.99, 100, 100.01, 0, 1 }) foreach (bool mit in new[] { false, true }) foreach (var weg in new[] { "nichts", "erste", "berg", "beides" })
                {
                    preisWeg.Clear(); grenze.Clear(); foreach (var st in new[] { "allein_winter", "allein", "frei" }) grenze[st] = 1000;
                    if (weg is "erste" or "beides") preisWeg.Add("wand_ohne_seil_erste"); if (weg is "berg" or "beides") preisWeg.Add("wand_ohne_seil|" + name);
                    var r = Lauf(id, br, 1, false, mitWand: mit).Where(x => x.N.StartsWith("wand_ohne_seil|")).ToList();
                    bool wand = mit && br >= 25 && weg is not ("berg" or "beides");
                    string soll = !wand ? "nichts" : $"{(br < 100 ? Preis("wand_ohne_seil") : Preis(weg == "erste" ? "wand_ohne_seil_weltberuehmt" : "wand_ohne_seil_erste")):0.####}";
                    p.P("RuhmWertung 111 und 114 Wand ohne Seil zählt ab Bergwert 25, ab 100 mehr, je Berg einmal", $"{name}, Bergwert {br}, Wand {mit}, vergeben {weg}", soll, r.Count == 0 ? "nichts" : $"{r[0].P:0.####}"); Zz($"111 w25 {Math.Sign(br - 25)} w100 {Math.Sign(br - 100)} {mit} {weg}");
                }
                int ab = Convert.ToInt32(Pr.E(W, "WeltgrenzeAb")); double unter = Convert.ToDouble(Pr.E(W, "WeltgrenzeUnterM")), wert = Convert.ToDouble(Pr.E(W, "WeltgrenzeBergwert"));
                foreach (var stil in new[] { "allein_winter", "allein", "frei" }) foreach (bool leer in new[] { false, true }) foreach (int stand in new[] { ab - 2, ab, ab + 3 }) foreach (int s in new[] { ab - 1, ab, stand, stand + 1 })
                {
                    preisWeg.Clear(); grenze.Clear(); foreach (var st in new[] { "allein_winter", "allein", "frei" }) grenze[st] = 1000;
                    if (leer) grenze.Remove(stil); else grenze[stil] = stand;
                    int vorher = leer ? Convert.ToInt32(Pr.M(W, "Weltgrenze", stil, Startregeln.ErstesJahr)) : stand; int stufe = leer ? (s == stand ? vorher : s == stand + 1 ? vorher + 1 : s) : s;
                    var r = Lauf(id, wert, stil == "frei" ? 1 : 5, stil == "allein_winter", hoehe: unter - 1, stelle: stufe, frei: stil == "frei").Where(x => x.N.StartsWith("weltgrenze")).ToList();
                    bool soll = stufe >= ab && stufe > vorher;
                    p.P("RuhmWertung 118 neue Weltgrenze nur ab der Mindeststufe und schwerer als bisher", $"{name}, {stil}, Stufe {stufe}, bisher {vorher}, ohne eigenen Eintrag {leer}", soll, r.Any(x => x.N == $"weltgrenze|{stil}|{stufe}")); Zz($"118 ab{Math.Sign(stufe - ab)} vorher{Math.Sign(stufe - vorher)} leer{leer}");
                }
            }
            preisWeg.Clear(); foreach (var x in altWeg) preisWeg.Add(x); grenze.Clear(); foreach (var x in altGrenze) grenze[x.Key] = x.Value;
        });

        p.Versuch("Kind mitnehmen", () =>
        {
            var liste = (IList)Pr.E(leu, "_kinder")!; var kt = liste.GetType().GetGenericArguments()[0];
            var klettern = (System.Text.Json.JsonElement)Pr.E(leu, "Klettern")!; var ab = ((IEnumerable)Pr.E(leu, "Stufen")!).Cast<int>().ToArray();
            p.Info($"Kinder ab {string.Join(",", ab)}");
            object Kind(int eltern, int nr, int alter, int stufen, int weitere)
            {
                var x = Activator.CreateInstance(kt, true)!; Pr.S(x, "Mutter", eltern); Pr.S(x, "Eltern", eltern); Pr.S(x, "Nummer", nr); Pr.S(x, "Geboren", k.Heute.AddYears(-alter).AddDays(-3).DayNumber); Pr.S(x, "Stufen", stufen); Pr.S(x, "Weitere", weitere); liste.Add(x); return x;
            }
            for (int st = 0; st <= ab.Length; st++)
            {
                int bisAb = st < ab.Length ? ab[st] : ab[^1];
                foreach (int alter in new[] { ab[0] - 1, ab[0], bisAb - 1, bisAb, bisAb + 1, 17, 18 })
                {
                    var x = Kind(ich, 900, alter, st, 2); bool ok = (bool)Pr.M(leu, "KindMitnehmen", ich, 900, true)!;
                    bool darf = alter >= ab[0] && alter < 18; bool steigt = darf && st < ab.Length && alter >= ab[st];
                    p.P("LeuteKinder 90 die nächste Stufe erst im richtigen Alter", $"Alter {alter}, Stufen {st}", $"{darf} {(steigt ? st + 1 : st)} {(darf && !steigt ? 3 : 2)}", $"{ok} {Pr.E(x, "Stufen")} {Pr.E(x, "Weitere")}"); Zz($"90 st{st} {(st < ab.Length ? Math.Sign(alter - ab[st]).ToString() : "voll")} darf{darf}"); liste.Remove(x);
                }
            }
        });

        p.Versuch("Mit achtzehn", () =>
        {
            var liste = (IList)Pr.E(leu, "_kinder")!; var kt = liste.GetType().GetGenericArguments()[0];
            var klettern = (System.Text.Json.JsonElement)Pr.E(leu, "Klettern")!; var c = klettern.GetProperty("chance_mit_18");
            var ab = ((IEnumerable)Pr.E(leu, "Stufen")!).Cast<int>().ToArray(); double gez = c.GetProperty("gezwungen_je_tour").GetDouble(), nie = c.GetProperty("nie_mitgenommen").GetDouble();
            var talentT = kt.GetProperty("Talent", Pr.F)?.PropertyType ?? kt.GetField("Talent", Pr.F)!.FieldType; var feldT = kt.GetProperty("Feld", Pr.F)?.PropertyType ?? kt.GetField("Feld", Pr.F)!.FieldType;
            var eltern = p.Alle.Where(w => k.Bestand.Lebt(w) && Startregeln.Aufnahme(k.Bestand[w].Kletterer.Land, k.Heute.Year) && k.Beziehungen.Bekannte(w).Count > 3).Take(6).ToList();
            var jugend = Typ("Jugend"); var reg = Pr.E(leu, "R")!; var kindheit = k.Regeln.Daten["kindheit"];
            var ju = jugend.GetConstructors().First(x => x.GetParameters().Length == 2).Invoke(new object[] { kindheit, reg });
            int nr = 1000, neu = 0;
            double JeStufe(object x) => Convert.ToDouble(Pr.M(leu, "JeStufe", x));
            foreach (int e in eltern) foreach (var talent in Enum.GetValues(talentT).Cast<object>()) foreach (var (st, weitere, zwang) in new[] { (0, 0, 0), (1, 0, 0), (2, 0, 0), (3, 0, 0), (ab.Length, 14, 0), (ab.Length, 15, 0), (ab.Length, 16, 1), (2, 20, 3), (ab.Length - 1, 15, 0) })
            {
                var seeds = new List<long> { p.Saat(r => r < .02), p.Saat(r => r > .05 && r < .3), p.Saat(r => r > .45 && r < .55), p.Saat(r => r > .97) };
                {
                    var y = Activator.CreateInstance(kt, true)!; Pr.S(y, "Stufen", st); Pr.S(y, "Weitere", weitere); Pr.S(y, "Gezwungen", zwang); Pr.S(y, "Talent", talent);
                    double ch = JeStufe(y) == 0 ? 0 : st == 0 ? nie : JeStufe(y) * st + gez * zwang;
                    if (ch > .001 && ch < .999) { seeds.Add(p.Saat(r => r < ch && r > ch - .0005)); seeds.Add(p.Saat(r => r >= ch && r < ch + .0005)); }
                }
                foreach (long seed in seeds)
                {
                    var x = Activator.CreateInstance(kt, true)!; Pr.S(x, "Mutter", e); Pr.S(x, "Eltern", e); Pr.S(x, "Nummer", ++nr); Pr.S(x, "Geboren", k.Heute.AddYears(-18).DayNumber); Pr.S(x, "Stufen", st); Pr.S(x, "Weitere", weitere); Pr.S(x, "Gezwungen", zwang); Pr.S(x, "Talent", talent); Pr.S(x, "Feld", Enum.ToObject(feldT, 1)); Pr.S(x, "Sympathie", 70.0); liste.Add(x);
                    double chance = JeStufe(x) == 0 ? 0 : st == 0 ? nie : JeStufe(x) * st + gez * zwang;
                    double wurf = new Zufall(seed).Random(); Pr.S(leu, "_wuerfel", new Zufall(seed));
                    var vorher = k.Bestand.Lebende.Select(q => q.Nummer).ToHashSet();
                    var freunde = k.Beziehungen.Bekannte(e).ToList();
                    p.Schritt(() => Pr.M(leu, "Wird18", e, nr, 0));
                    var dazu = k.Bestand.Lebende.Where(q => !vorher.Contains(q.Nummer)).ToList();
                    var kinder = dazu.Where(q => k.Leute.Eltern(q.Nummer).Contains(e)).ToList();
                    bool soll = !(wurf >= chance) && talent.ToString() != "Niedrig";
                    p.P("LeuteKinder 107 wer mit 18 klettert, hängt an Wurf, Chance und Talent", $"Eltern {e}, Talent {talent}, Stufen {st}+{weitere}, gezwungen {zwang}, Wurf {wurf:0.000}, Chance {chance:0.000}", soll, kinder.Count == 1); Zz($"107 {(wurf >= chance ? "drüber" : "drunter")} {talent}");
                    liste.Remove(x);
                    if (!soll || kinder.Count != 1) continue; neu++;
                    var kind = kinder[0].Kletterer;
                    string art = st < 3 ? "wenig" : st >= ab.Length && weitere >= 15 ? "alles" : "normal";
                    var echte = (byte[])Pr.M(ju, "Beispiel", art, talent, Enum.ToObject(feldT, 1))!;
                    var ist = (byte[])Pr.E(kind, "Koennen")!;
                    var anders = new[] { "wenig", "normal", "alles" }.Where(a => a != art && ((byte[])Pr.M(ju, "Beispiel", a, talent, Enum.ToObject(feldT, 1))!).SequenceEqual(ist)).ToList();
                    p.P("LeuteKinder 112 und 114 Können richtet sich danach, wie oft es mit war", $"Stufen {st}+{weitere}, Talent {talent}, erwartet {art}", st > 0, st > 0 && echte.SequenceEqual(ist) || st == 0 && echte.SequenceEqual(ist)); Zz($"114 {(st == 0 ? "nie" : art)} st{st} w{weitere}");
                    var bekannt = k.Beziehungen.Bekannte(kind.Nummer).ToHashSet();
                    var regel = Convert.ToDouble(Pr.E(reg, "TrauertAb")); int hoechstens = Convert.ToInt32(Pr.E(reg, "BekannteHoechstens"));
                    var erwartet = freunde.Where(f => f != kind.Nummer && k.Beziehungen.Sympathie(e, f) >= regel).Take(hoechstens).ToList();
                    p.P("LeuteKinder 125 Freunde der Eltern kennt das Kind von Anfang an", $"Eltern {e}, {freunde.Count} Bekannte, erwartet {erwartet.Count}", true, erwartet.All(bekannt.Contains)); Zz($"125 {Math.Sign(erwartet.Count - hoechstens)} {Math.Sign(erwartet.Count)}");
                }
            }
            p.Info($"neue Kinder {neu}");
            // 125 genau an der Schwelle und an der Höchstzahl
            double schwelle = Convert.ToDouble(Pr.E(reg, "TrauertAb")); int max = Convert.ToInt32(Pr.E(reg, "BekannteHoechstens"));
            foreach (int e in eltern) foreach (int anzahl in new[] { 1, max - 1, max, max + 1, max + 5 }) foreach (double d in new[] { -1.0, -0.001, 0, 0.001 })
            {
                var b = Pr.M(Pr.E(bez, "_kennt")!, "Finde", e)!; ((IList)Pr.E(b, "Leute")!).Clear();
                var freunde = p.Alle.Where(w => w != e && k.Bestand.Lebt(w) && p.GebVon(w) < k.Heute.AddYears(-(20 + Convert.ToInt32(Pr.E(reg, "AlterAbstand"))))).Take(anzahl + 1).ToList(); if (freunde.Count < anzahl + 1) { Zz("125x zu wenige Alte"); continue; }
                foreach (int f in freunde) { p.Schritt(() => Pr.M(bez, "Trage", e, f)); var s1 = Pr.M(bez, "Suche", e, f)!; Pr.S(s1, "Sympathie", schwelle + 10); Pr.S(s1, "Am", p.Tag); }
                int pruef = freunde[0]; var cp = Pr.M(bez, "Suche", e, pruef)!; Pr.S(cp, "Sympathie", schwelle + d);
                for (int i = anzahl; i < freunde.Count; i++) { var s2 = Pr.M(bez, "Suche", e, freunde[i])!; Pr.S(s2, "Sympathie", schwelle - 5); }
                var x = Activator.CreateInstance(kt, true)!; Pr.S(x, "Mutter", e); Pr.S(x, "Eltern", e); Pr.S(x, "Nummer", ++nr); Pr.S(x, "Geboren", k.Heute.AddYears(-18).DayNumber); Pr.S(x, "Stufen", ab.Length); Pr.S(x, "Weitere", 30); Pr.S(x, "Gezwungen", 0); Pr.S(x, "Talent", Enum.Parse(talentT, "Gut")); Pr.S(x, "Feld", Enum.ToObject(feldT, 1)); Pr.S(x, "Sympathie", 70.0); liste.Add(x);
                Pr.S(leu, "_wuerfel", new Zufall(p.Saat(r => r < .001)));
                var vorher = k.Bestand.Lebende.Select(q => q.Nummer).ToHashSet();
                var reihe = k.Beziehungen.Bekannte(e).ToList();
                p.Schritt(() => Pr.M(leu, "Wird18", e, nr, 0));
                var kinder = k.Bestand.Lebende.Where(q => !vorher.Contains(q.Nummer) && k.Leute.Eltern(q.Nummer).Contains(e)).ToList(); liste.Remove(x);
                if (kinder.Count != 1) continue;
                var eltK = k.Leute.Eltern(kinder[0].Nummer).ToList(); if (freunde.Any(eltK.Contains)) { if (d == -1 && anzahl == max && e == 5) p.Info($"125 anderes Elternteil unter den Freunden: Eltern {e}, pruef {pruef}, Eltern des Kindes {string.Join(",", eltK)}"); Zz("125x anderes Elternteil"); continue; }
                var darf = reihe.Where(f => f != kinder[0].Nummer && k.Beziehungen.Sympathie(e, f) >= schwelle).ToList(); var soll = darf.Take(max).ToList();
                var bekannt = k.Beziehungen.Bekannte(kinder[0].Nummer).Where(reihe.Contains).ToHashSet();

                p.P("LeuteKinder 125 genau ab der Sympathie und höchstens so viele wie erlaubt", $"Eltern {e}, {anzahl} gute Freunde, Grenzfall {d:+0.###;-0.###;0} um {schwelle}, erlaubt {max}", $"{soll.Count} {soll.Contains(pruef)}", $"{bekannt.Count(f => k.Beziehungen.Sympathie(e, f) >= schwelle)} {bekannt.Contains(pruef)}"); if (bekannt.Any(f => k.Beziehungen.Sympathie(e, f) < schwelle && f != pruef)) Zz("125x zufaellig dazu, unter der Schwelle"); Zz($"125x {Math.Sign(anzahl - max)} {Math.Sign(d)}");
            }
        });

        foreach (var x in zahl) p.Info($"{x.Key}: {x.Value}");
        p.Ende();
    }
}
