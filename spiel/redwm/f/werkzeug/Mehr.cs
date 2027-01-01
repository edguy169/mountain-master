using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace Redwm;
public static partial class Befehle
{
    static bool Mehr(string[] a)
    {
        if (a[0] == "rettfund") { Rettfund(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "grenze40") { Grenze40(int.Parse(a[1])); return true; }
        if (a[0] == "grenze39") { Grenze39(int.Parse(a[1])); return true; }
        if (a[0] == "grenze38") { Grenze38(int.Parse(a[1])); return true; }
        if (a[0] == "grenze37") { Grenze37(int.Parse(a[1])); return true; }
        if (a[0] == "grenze36") { Grenze36(int.Parse(a[1])); return true; }
        if (a[0] == "grenze35") { Grenze35(int.Parse(a[1])); return true; }
        if (a[0] == "grenze34") { Grenze34(int.Parse(a[1])); return true; }
        if (a[0] == "grenze33") { Grenze33(int.Parse(a[1])); return true; }
        if (a[0] == "grenze32") { Grenze32(int.Parse(a[1])); return true; }
        if (a[0] == "grenze31") { Grenze31(int.Parse(a[1])); return true; }
        if (a[0] == "grenze30") { Grenze30(int.Parse(a[1])); return true; }
        if (a[0] == "grenze29") { Grenze29(int.Parse(a[1])); return true; }
        if (a[0] == "grenze28") { Grenze28(int.Parse(a[1])); return true; }
        if (a[0] == "grenze27") { Grenze27(int.Parse(a[1])); return true; }
        if (a[0] == "grenze26b") { Grenze26b(int.Parse(a[1])); return true; }
        if (a[0] == "grenze26") { Grenze26(int.Parse(a[1])); return true; }
        if (a[0] == "grenze25") { Grenze25(int.Parse(a[1])); return true; }
        if (a[0] == "grenze24") { Grenze24(int.Parse(a[1])); return true; }
        if (a[0] == "grenze23") { Grenze23(int.Parse(a[1])); return true; }
        if (a[0] == "grenze22") { Grenze22(int.Parse(a[1])); return true; }
        if (a[0] == "grenze21") { Grenze21(int.Parse(a[1])); return true; }
        if (a[0] == "grenze20") { Grenze20(int.Parse(a[1])); return true; }
        if (a[0] == "grenze19") { Grenze19(int.Parse(a[1])); return true; }
        if (a[0] == "grenze18") { Grenze18(int.Parse(a[1])); return true; }
        if (a[0] == "grenze17") { Grenze17(int.Parse(a[1])); return true; }
        if (a[0] == "grenze16") { Grenze16(int.Parse(a[1])); return true; }
        if (a[0] == "grenze15") { Grenze15(int.Parse(a[1])); return true; }
        if (a[0] == "grenze14") { Grenze14(int.Parse(a[1])); return true; }
        if (a[0] == "grenze13") { Grenze13(int.Parse(a[1])); return true; }
        if (a[0] == "grenze12") { Grenze12(int.Parse(a[1])); return true; }
        if (a[0] == "grenze11") { Grenze11(int.Parse(a[1])); return true; }
        if (a[0] == "grenze10") { Grenze10(int.Parse(a[1])); return true; }
        if (a[0] == "grenze9") { Grenze9(int.Parse(a[1])); return true; }
        if (a[0] == "grenze8") { Grenze8(int.Parse(a[1])); return true; }
        if (a[0] == "grenze7") { Grenze7(int.Parse(a[1])); return true; }
        if (a[0] == "grenze6") { Grenze6(int.Parse(a[1])); return true; }
        if (a[0] == "gezielt2") { Gezielt2(int.Parse(a[1])); return true; }
        if (a[0] == "exbasis") { Exbasis(int.Parse(a[1])); return true; }
        if (a[0] == "gezielt") { Gezielt(int.Parse(a[1])); return true; }
        if (a[0] == "exfamilie") { Exfamilie(int.Parse(a[1])); return true; }
        if (a[0] == "listen") { Listen(int.Parse(a[1])); return true; }
        if (a[0] == "inventar") { Inventar(); return true; }
        if (a[0] == "rentner2") { Rentner2(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "rentner") { Rentner(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "wernoch3") { Wernoch3(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3])); return true; }
        if (a[0] == "wernoch2") { Wernoch2(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3])); return true; }
        if (a[0] == "wernoch") { Wernoch(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "grenze5") { Grenze5(int.Parse(a[1])); return true; }
        if (a[0] == "grenze4") { Grenze4(int.Parse(a[1])); return true; }
        if (a[0] == "grenze3") { Grenze3(int.Parse(a[1])); return true; }
        if (a[0] == "grenze2") { Grenze2(int.Parse(a[1])); return true; }
        if (a[0] == "grenze") { Grenze(int.Parse(a[1])); return true; }
        if (a[0] == "letzte2") { Letzte2(int.Parse(a[1])); return true; }
        if (a[0] == "nahgross") { Nahgross(int.Parse(a[1])); return true; }
        if (a[0] == "restplaetze") { Restplaetze(int.Parse(a[1])); return true; }
        if (a[0] == "restliste") { Restliste(int.Parse(a[1])); return true; }
        if (a[0] == "sprung") { Sprung(int.Parse(a[1])); return true; }
        if (a[0] == "restgeld5") { Restgeld5(int.Parse(a[1])); return true; }
        if (a[0] == "restgeld4") { Restgeld4(int.Parse(a[1])); return true; }
        if (a[0] == "restgeld3") { Restgeld3(int.Parse(a[1])); return true; }
        if (a[0] == "restgeld2") { Restgeld2(int.Parse(a[1])); return true; }
        if (a[0] == "restgeld") { Restgeld(int.Parse(a[1])); return true; }
        if (a[0] == "namen") { Namensfund(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "plaetze") { Plaetze(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "buchrest") { Buchrest(int.Parse(a[1])); return true; }
        if (a[0] == "begleitung") { Begleitung(int.Parse(a[1])); return true; }
        if (a[0] == "lagern") { Lagern(int.Parse(a[1])); return true; }
        if (a[0] == "ausstellen") { Ausstellen(int.Parse(a[1])); return true; }
        if (a[0] == "vertragstellen") { Vertragstellen(int.Parse(a[1])); return true; }
        if (a[0] == "urlaubstellen") { Urlaubstellen(int.Parse(a[1])); return true; }
        if (a[0] == "geldzwei") { Geldzwei(int.Parse(a[1])); return true; }
        if (a[0] == "weiter") { Weiterfund(int.Parse(a[1])); return true; }
        if (a[0] == "geldstellen") { Geldstellen(int.Parse(a[1])); return true; }
        if (a[0] == "frist") { Fristfund(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "schieb") { Schiebfund(int.Parse(a[1])); return true; }
        if (a[0] == "hand2") { Hand2(int.Parse(a[1])); return true; }
        if (a[0] == "bilanz") { Bilanz(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "trenn") { Trennfund(int.Parse(a[1])); return true; }
        if (a[0] == "urlaub") { Urlaubfund(int.Parse(a[1])); return true; }
        if (a[0] == "topf") { Topffund(int.Parse(a[1]), a.Length > 2); return true; }
        if (a[0] == "kredit") { Kreditfund(int.Parse(a[1])); return true; }
        if (a[0] == "ausgang") { Ausgang(); return true; }
        if (a[0] == "bergstand") { Bergstand(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "hand") { Hand(int.Parse(a[1])); return true; }
        if (a[0] == "kindlauf") { Kindlauf(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3])); return true; }
        if (a[0] == "stilfund") { Stilfund(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "fernsonde") { Fernsonde(int.Parse(a[1]), int.Parse(a[2])); return true; }
        if (a[0] == "verstelle") { Verstellen(a[1], int.Parse(a[2]), int.Parse(a[3])); return true; }
        return false;
    }

    static readonly HashSet<string> _nur = Environment.GetEnvironmentVariable("NUR") is { } n ? File.ReadAllLines(n).ToHashSet() : null;
    static readonly FieldInfo _wahl = typeof(Spielkern).GetField("_naechsteWahl", BindingFlags.NonPublic | BindingFlags.Instance);

    /// <summary>Liste 1, Teil b: jedes veränderliche Feld der Karriere auf einen ungewöhnlichen Wert setzen, speichern, laden, vergleichen.</summary>
    static void Verstellen(string datei, int ab, int sekunden)
    {
        var erg = new SortedDictionary<string, Verstelle.Ergebnis>(StringComparer.Ordinal); var gesehen = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var uhr = Stopwatch.StartNew(); var ziel = Welt.NeuerKern(999); Graph.Grenze = 4000; int punkte = 0;
        string Stand(Spielkern k) => JsonSerializer.Serialize(k.Speicherstand());
        for (int s = ab; uhr.Elapsed.TotalSeconds < sekunden; s++)
        {
            FragtSeiten.AmBerg = s % 3 == 0;
            var w = Welt.Neu(s, 120, s % 2 == 0, 18 + s % 6);
            for (int runde = 0; runde < 14 && uhr.Elapsed.TotalSeconds < sekunden; runde++)
            {
                try { for (int i = 8 + runde * 4; i > 0; i--) { if (!w.K.SpielerLebt && !w.Weiterspielen()) break; w.Schritt(); } } catch { break; }
                if (!w.K.SpielerLebt && !w.Weiterspielen()) break;
                punkte++;
                var k = w.Kern;
                var schon = new HashSet<object>(ReferenceEqualityComparer.Instance); var schlange = new Queue<Verstelle.Knoten>();
                schlange.Enqueue(new Verstelle.Knoten { Ding = k.Karrierewelt, Pfad = "welt", Schritt = p => ((Spielkern)p).Karrierewelt });
                schlange.Enqueue(new Verstelle.Knoten { Ding = k.Kartei, Pfad = "kartei", Schritt = p => ((Spielkern)p).Kartei });
                var zuTun = new List<(Verstelle.Knoten k, FieldInfo f, string name)>(); var jeTyp = new HashSet<string>();
                while (schlange.Count > 0 && schon.Count < 300000)
                {
                    var x = schlange.Dequeue(); var o = x.Ding; if (o is null || Graph.Blatt(o.GetType()) || o is System.Text.Json.Nodes.JsonNode || Graph.Ueberspringen(o) || o is Spielkern) continue;
                    if (!o.GetType().IsValueType && !schon.Add(o)) continue;
                    if (o is IDictionary d) { int z = 0; foreach (var key in d.Keys) { if (++z > 12) break; var t = Graph.Zeichen(key, 2); schlange.Enqueue(new Verstelle.Knoten { Ding = d[key], Eltern = x, Pfad = x.Pfad + "[]", Schritt = p => { var pd = (IDictionary)p; foreach (var q in pd.Keys) if (Graph.Zeichen(q, 2) == t) return pd[q]; return null; } }); } continue; }
                    if (o is IEnumerable en) { if (o is IList l && !(o is Array { Rank: > 1 })) { int m = Math.Min(l.Count, 12); for (int q = 0; q < m; q++) { int idx = q < 6 ? q : l.Count - (m - q); schlange.Enqueue(new Verstelle.Knoten { Ding = l[idx], Eltern = x, Pfad = x.Pfad + "[" + idx + "]", Schritt = p => p is IList pl && idx < pl.Count ? pl[idx] : null }); } } continue; }
                    bool wert = o.GetType().IsValueType;
                    foreach (var f in Graph.Felder(o.GetType()))
                    {
                        var v = f.GetValue(o); var name = Graph.Feldname(f);
                        if (f.DeclaringType.Assembly == Graph.Kern && !wert && (f.DeclaringType.Namespace ?? "").StartsWith("MountainMaster.Kern.Karriere"))
                        {
                            if (!gesehen.ContainsKey(name)) gesehen[name] = x.Pfad;
                            erg.TryGetValue(name, out var e0);
                            if ((e0?.Versuche ?? 0) < 2 && (_nur is null || _nur.Contains(name)) && jeTyp.Add(name)) zuTun.Add((x, f, name));
                        }
                        var kind = f;
                        schlange.Enqueue(new Verstelle.Knoten { Ding = v, Eltern = x, Pfad = x.Pfad + "." + name.Split('.').Last(), Schritt = p => p is null ? null : kind.DeclaringType.IsInstanceOfType(p) ? kind.GetValue(p) : null });
                    }
                }
                if (zuTun.Count == 0) continue;
                string j0 = Stand(k); bool fest = j0 == Stand(k);
                if (!fest) Console.WriteLine("Speichern zweimal nacheinander gibt Verschiedenes");
                foreach (var (kn, f, name) in zuTun)
                {
                    if (uhr.Elapsed.TotalSeconds > sekunden) break;
                    if (!erg.TryGetValue(name, out var e)) erg[name] = e = new Verstelle.Ergebnis();
                    var o = kn.Ding; var alt = f.GetValue(o);
                    var wege = new List<Func<Action>>();
                    bool behaelter = alt != null && !(alt is Array) && (alt is IDictionary || alt is IList || Graph.IstMenge(alt.GetType()));
                    if (behaelter) wege.AddRange(Verstelle.Inhalt(alt));
                    else
                    {
                        foreach (var neu in Verstelle.Andere(f.FieldType, alt).Take(3)) { var nn = neu; wege.Add(() => { f.SetValue(o, nn); return () => f.SetValue(o, alt); }); }
                        if (wege.Count == 0 && alt != null && !f.FieldType.IsValueType) wege.Add(() => { f.SetValue(o, null); return () => f.SetValue(o, alt); });
                    }
                    if (wege.Count == 0) { e.NichtVerstellbar++; continue; }
                    bool gezaehlt = false; string letzter = "";
                    foreach (var weg in wege.Take(2))
                    {
                        Action zurueck = null;
                        try
                        {
                            string s0 = Graph.Zeichen(f.GetValue(o), 5); zurueck = weg(); string s1 = Graph.Zeichen(f.GetValue(o), 5); if (s0 == s1) continue;
                            string j1; try { j1 = Stand(k); } catch (Exception ex) { letzter = "Speichern: " + ex.GetType().Name + " " + Graph.Kurz(ex.Message, 200); continue; }
                            if (fest && j1 == j0) { e.Versuche++; e.Fehlt++; gezaehlt = true; if (e.Beispiel == "") { e.Beispiel = $"{kn.Pfad}: auf {Graph.Kurz(s1, 100)} gesetzt, vorher {Graph.Kurz(s0, 60)}, im Speicherstand steht dasselbe wie vorher"; e.Wo = $"Saat {s} {w.K.Heute}"; } break; }
                            try { _wahl.SetValue(ziel, Welt.Wahl); ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(j1)); }
                            catch (Exception ex) { letzter = "Laden: " + Graph.Kurz((ex.InnerException ?? ex).Message, 200); ziel = Welt.NeuerKern(999); continue; }
                            var kette = new List<Verstelle.Knoten>(); for (var q = kn; q != null; q = q.Eltern) kette.Add(q); kette.Reverse(); object p = ziel; foreach (var q in kette) { if (p is null) break; try { p = q.Schritt(p); } catch { p = null; } }
                            e.Versuche++; gezaehlt = true;
                            if (p is null || !f.DeclaringType.IsInstanceOfType(p)) { e.WegWeg++; if (e.Beispiel == "") { e.Beispiel = $"{kn.Pfad}: Objekt nach dem Laden nicht wiedergefunden"; e.Wo = $"Saat {s} {w.K.Heute}"; } break; }
                            string s2 = Graph.Zeichen(f.GetValue(p), 5);
                            if (s2 == s1) e.Erhalten++; else { if (s2 == s0) e.AltWert++; else e.Anders++; if (e.Beispiel == "" || e.Erhalten == 0) { e.Beispiel = $"{kn.Pfad}: gesetzt {Graph.Kurz(s1, 100)}, nach Laden {Graph.Kurz(s2, 100)}, vorher {Graph.Kurz(s0, 60)}"; e.Wo = $"Saat {s} {w.K.Heute}"; } }
                            break;
                        }
                        catch (Exception ex) { letzter = "Werkzeug: " + ex.GetType().Name + " " + Graph.Kurz(ex.Message, 200); }
                        finally { try { zurueck?.Invoke(); } catch { } }
                    }
                    if (!gezaehlt && letzter != "") { if (letzter.StartsWith("Laden")) e.LadenScheitert++; else e.SpeichernScheitert++; e.Fehlertext = letzter; e.Versuche++; }
                }
                Schreibe();
                Console.WriteLine($"Saat {s} Runde {runde} {w.K.Heute}: {zuTun.Count} Felder, {uhr.Elapsed.TotalSeconds:0} s");
            }
        }
        void Schreibe()
        {
            using var wr = new StreamWriter(datei);
            foreach (var (name, pfad) in gesehen)
            {
                erg.TryGetValue(name, out var e); e ??= new Verstelle.Ergebnis();
                wr.WriteLine(string.Join("\t", name, e.Versuche, e.Erhalten, e.Fehlt, e.AltWert, e.Anders, e.WegWeg, e.LadenScheitert, e.SpeichernScheitert, e.NichtVerstellbar, e.Wo, e.Beispiel.Replace('\n', ' ').Replace('\t', ' '), e.Fehlertext.Replace('\n', ' ').Replace('\t', ' '), pfad));
            }
        }
        Schreibe();
    }
}
