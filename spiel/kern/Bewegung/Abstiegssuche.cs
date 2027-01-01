using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>
/// Der eine Weg hinunter für alle (FIX-13, Funde 3, 21 und 54, Merkliste 50): bekannte, neue, gemalte und gekürzte Routen, der Spieler und alle anderen Teams.
/// Gesucht wird vom Ausstieg aus über alles, was man wirklich gehen kann: der eigene Weg zurück, jede bekannte Route und dazwischen alles, wo man zu Fuß hinkommt. Es gewinnt, was nach Zeit, Schwierigkeit und Gefahr am leichtesten ist.
/// Zu Ende ist er im Tal, an Straße, Bahn oder Ort (<see cref="Talorte"/>) oder dort, wo sie losgingen, je nachdem, was leichter zu erreichen ist.
/// </summary>
public static class Abstiegssuche
{
    private static readonly ConditionalWeakTable<Gelaende, ConcurrentDictionary<string, int[]?>> Bekannt = new();
    private static readonly ConditionalWeakTable<Gelaende, HashSet<int>> Taeler = new();

    /// <summary>
    /// Wo man ankommt und weiterfahren kann: Orte, Parkplätze und Stationen auf der Karte, Wege im Talgrund und der Fuß jeder leichtesten Route, wenn dort kein Eis liegt, keine Hütte steht und nicht geklettert wird.
    /// ANNAHME: Straßen sind auf der Karte dasselbe wie Wege. Im Talgrund liegt ein Weg, wenn es im Umkreis von 2 km höchstens 150 m tiefer hinuntergeht und es keine Hochfläche ist, also kein mehr als 500 m tieferes Tal im Umkreis von 6 km liegt oder ringsum höhere Berge stehen. Wo es keine Wege gibt, beginnt die leichteste Route dort, wo man hinkommt. Beginnt sie hoch über einem Tal, das weniger als 2 km entfernt und mehr als 500 m tiefer liegt, wie der Wanderweg oben am El Capitan, ist man dort noch nicht unten. Dasselbe gilt für benannte Orte, und sie zählen nur an einem Weg.
    /// </summary>
    public static IReadOnlySet<int> Talorte(Gelaende g) => Taeler.GetValue(g.Feldgrund, _ =>
    {
        var l = new HashSet<int>(); if (g.Schutz is { } blatt) { for (int i = 0; i < blatt.Length; i++) if ((blatt[i] & Gelaende.TalortImBlatt) != 0) l.Add(i); if (l.Count > 0) return l; }
        var fuss = new List<int>(); foreach (var o in g.Orte) if (o.Feld >= 0 && g.Gletscher[o.Feld] == 0) { if (o.Art is "parkplatz" or "station") l.Add(o.Feld); else if (o.Art is "ort" or "startort" && Wert(g, o.Feld) < 3 && AmWeg(o.Feld)) fuss.Add(o.Feld); }
        // Benannt sind auch Bänder und Biwakplätze am Berg. Ein Ort zum Ankommen liegt an einem Weg
        bool AmWeg(int f) { if (g.Art[f] == Gelaende.Wanderweg) return true; foreach (int n in g.Nachbarn(f)) if (g.Art[n] == Gelaende.Wanderweg) return true; return false; }
        bool Oben(int f) { foreach (int o in g.OrteAmFeld(f)) if (g.Orte[o].Art is "huette" or "biwak" or "lager") return true; return false; }
        foreach (var r in g.Routen) if (r.LeichtesterWeg && r.Felder.Length > 1 && r.Felder[0] is var f && g.Gletscher[f] == 0 && Wert(g, f) < 3 && !Oben(f)) fuss.Add(f); l.UnionWith(Talgrund(g, fuss)); return l;
    });

    private const double Umkreis = 2000, TieferHoechstens = 150, FussTieferHoechstens = 500, Kachel = 500, WeitUm = 6000, WeitTiefer = 500, Drumherum = 400;
    /// <param name="orte">Benannte Stellen, manche davon liegen oben am Berg, wie der Ausstieg der Nose.</param>
    private static IEnumerable<int> Talgrund(Gelaende g, IReadOnlyList<int> orte)
    {
        var tief = new Dictionary<(int, int), double>(); var hoch = new Dictionary<(int, int), double>(); (int X, int Y) K(int f) => ((int)Math.Floor(g.X[f] / Kachel), (int)Math.Floor(g.Y[f] / Kachel));
        for (int f = 0; f < g.N; f++) { var k = K(f); double z = g.Z[f]; if (!tief.TryGetValue(k, out double t) || z < t) tief[k] = z; if (!hoch.TryGetValue(k, out double h) || z > h) hoch[k] = z; }
        double Tiefstes((int X, int Y) k, double um) { int n = (int)(um / Kachel); double m = double.PositiveInfinity; for (int x = -n; x <= n; x++) for (int y = -n; y <= n; y++) if (x * x + y * y <= n * n && tief.TryGetValue((k.X + x, k.Y + y), out double z)) m = Math.Min(m, z); return m; }
        var nah = new Dictionary<(int, int), double>(); var weit = new Dictionary<(int, int), double>(); double Nah(int f) { var k = K(f); return nah.TryGetValue(k, out double m) ? m : nah[k] = Tiefstes(k, Umkreis); } double Weit(int f) { var k = K(f); return weit.TryGetValue(k, out double m) ? m : weit[k] = Tiefstes(k, WeitUm); }
        // Geht es ringsum hinauf? In mindestens vier von acht Richtungen steht mindestens 400 m höheres Gelände
        bool Unten(int f)
        {
            var k = K(f); int seiten = 0, n = (int)(Umkreis / Kachel); double ab = g.Z[f] + Drumherum;
            for (int r = 0; r < 8; r++) for (int i = 1; i <= n; i++) if (hoch.TryGetValue((k.X + (int)Math.Round(i * Math.Sin(r * Math.PI / 4)), k.Y + (int)Math.Round(i * Math.Cos(r * Math.PI / 4))), out double z) && z >= ab) { seiten++; break; }
            return seiten >= 4;
        }
        bool Hochflaeche(int f) => g.Z[f] - Weit(f) > WeitTiefer && !Unten(f);
        for (int f = 0; f < g.N; f++) if (g.Art[f] == Gelaende.Wanderweg && g.Gletscher[f] == 0 && Wert(g, f) < 3 && g.Z[f] - Nah(f) <= TieferHoechstens && !Hochflaeche(f)) yield return f;
        foreach (int f in orte) if (g.Z[f] - Nah(f) <= FussTieferHoechstens) yield return f;
    }

    private static int Wert(Gelaende g, int f) => Math.Max(g.Fels[f], g.Eis[f]);

    /// <summary>Die Felder vom Ausstieg bis hinunter. Leer, wenn sie schon unten sind, null, wenn es auf dieser Karte keinen Weg gibt.</summary>
    /// <param name="auf">Der Weg hinauf, Feld für Feld.</param>
    /// <param name="kennt">Kennt man diese Route in diesem Jahr?</param>
    /// <param name="seil">Haben sie ein Seil zum Abseilen dabei?</param>
    public static int[]? Suche(Gelaende g, IReadOnlyList<int> auf, Func<Route, bool> kennt, Bewegungsregeln regeln, bool seil = true)
    {
        var routen = g.Routen.Where(r => r.Felder.Length > 1 && kennt(r)).ToArray(); var h = new HashCode(); foreach (int f in auf) h.Add(f); var h2 = new HashCode(); foreach (var r in routen) h2.Add(r.Nr);
        return Bekannt.GetOrCreateValue(g.Feldgrund).GetOrAdd($"{auf[0]}|{auf[^1]}|{h.ToHashCode()}|{auf.Count}|{h2.ToHashCode()}|{seil}", _ => Rechne(g, auf, routen, regeln, seil));
    }

    /// <summary>ANNAHME: Wo weder ein Weg noch eine Route ist, geht man nur hin, wenn man damit mehr als die halbe Zeit spart, und in unbekanntes Gelände, in dem man die Hände braucht, fast nie.</summary>
    private const double OhneWeg = 2;

    /// <summary>Wer einer Route folgt, zählt so viel weniger, und ab dieser Steilheit rutscht das Seil (wie <see cref="Stelle.ZumAbseilen"/>).</summary>
    private const double Folgen = .8, Steil = .45;
    /// <summary>ANNAHME: Kostet es höchstens ein Viertel mehr, gehen sie dorthin zurück, wo sie losgingen.</summary>
    private const double Vorbei = 1.25;

    private static int[]? Rechne(Gelaende g, IReadOnlyList<int> auf, Route[] routen, Bewegungsregeln regeln, bool seil)
    {
        int start = auf[0], oben = auf[^1]; if (oben == start) return Array.Empty<int>(); var taeler = Talorte(g);
        // Wo eine bekannte Route geht, weiß man, dass man durchkommt. Überall sonst wird nur gegangen, nie geklettert
        var weg = new byte[g.N]; foreach (var r in routen) foreach (int f in r.Felder) weg[f] = 1; foreach (int f in auf) weg[f] = 2; double jeMeter = regeln.Abseilen.StundenZuZweit / regeln.Sichern.SeillaengeM;
        // Die Schritte des eigenen Wegs und der Routen, die auf der Karte keine Nachbarn sind (Pendel, Sprünge an Wandrändern)
        var sprung = new Dictionary<int, List<int>>(); void Merke(IReadOnlyList<int> l) { for (int i = 1; i < l.Count; i++) if (l[i] != l[i - 1] && g.Berg.Schritt(l[i], l[i - 1]) < 0) { if (!sprung.TryGetValue(l[i], out var x)) sprung[l[i]] = x = new(); x.Add(l[i - 1]); } } if (auf.Count > 2) Merke(auf); foreach (var r in routen) Merke(r.Felder);
        // Wer einem Weg folgt, bleibt auf ihm und kürzt nicht an jeder Kehre ab
        var folgt = new HashSet<(int, int)>(); foreach (var r in routen) for (int i = 1; i < r.Felder.Length; i++) folgt.Add((r.Felder[i], r.Felder[i - 1])); for (int i = 1; i < auf.Count; i++) folgt.Add((auf[i], auf[i - 1]));
        double Schritt(int von, int nach, double stunden, double laenge)
        {
            int w = Wert(g, nach); double droht = Math.Max(g.StufeLawine[nach], Math.Max(g.StufeStein[nach], g.StufeSerac[nach])) / 2.0; double tiefer = g.Z[von] - (double)g.Z[nach];
            if (g.Art[nach] == Gelaende.Wasser) return stunden * 100; if (w < 3) return stunden * (weg[nach] != 0 || g.Art[nach] == Gelaende.Wanderweg ? 1 : OhneWeg * (w <= 0 ? 1 : 3 * w)) * (1 + droht + (g.Gletscher[nach] != 0 && weg[nach] != 2 ? 2 : 0)); if (weg[nach] == 0) return stunden * 100 * w;
            // Hinunter wird abgeseilt, ohne Seil oder wo es flacher ist abgeklettert. ANNAHME: Je schwerer und gefährlicher, desto ungerner, jede Stufe der Gefahr zählt wie die Hälfte mehr Zeit, Klettern bei Wert 3 anderthalbmal, bei 6 dreimal so viel wie Gehen
            bool abseilen = seil && tiefer >= Steil * Math.Sqrt(laenge * laenge + tiefer * tiefer); double dauer = abseilen ? tiefer * jeMeter : Weg.KletterStunden(laenge, w); return dauer * (1 + droht) * w / 2 * (seil ? 1 : w);
        }
        // Ein Lauf von einem Feld aus, bis alles gefunden ist, was gesucht wird
        var b = g.Berg; (double[] Weit, int[] Vor, int Tal) Von(int von, int auch)
        {
            var weit = new double[g.N]; Array.Fill(weit, double.PositiveInfinity); weit[von] = 0; var vor = new int[g.N]; vor[von] = -1; var fertig = new bool[g.N]; var offen = new PriorityQueue<int, double>(); offen.Enqueue(von, 0); int tal = -1;
            while (offen.TryDequeue(out int f, out _))
            {
                if (fertig[f]) continue; fertig[f] = true; if (tal < 0 && f != oben && taeler.Contains(f)) tal = f; if (tal >= 0 && (auch < 0 || fertig[auch])) break;
                for (int s = b.NachbarVon[f]; s < b.NachbarVon[f + 1]; s++) Zu(b.Nachbar[s], b.Stunden[s], b.Laenge[s]);
                if (sprung.TryGetValue(f, out var auchDort)) foreach (int n in auchDort) { double x = (double)g.X[f] - g.X[n], y = (double)g.Y[f] - g.Y[n], quer = Math.Sqrt(x * x + y * y); Zu(n, quer / 1000 + Math.Abs((double)g.Z[f] - g.Z[n]) * jeMeter, quer); }
                void Zu(int n, double stunden, double laenge) { if (fertig[n]) return; double neu = weit[f] + Schritt(f, n, stunden, laenge) * (folgt.Contains((f, n)) ? Folgen : 1); if (neu < weit[n]) { weit[n] = neu; vor[n] = f; offen.Enqueue(n, neu); } }
            }
            return (weit, vor, tal);
        }
        int[] Weg_(int[] vor, int nach) { var l = new List<int>(); for (int x = nach; x >= 0; x = vor[x]) l.Add(x); l.Reverse(); return l.ToArray(); }
        var o = Von(oben, start); bool heim = double.IsFinite(o.Weit[start]); return heim && (o.Tal < 0 || o.Weit[start] <= Vorbei * o.Weit[o.Tal]) ? Weg_(o.Vor, start) : o.Tal < 0 ? null : Weg_(o.Vor, o.Tal);
    }

    /// <summary>
    /// Derselbe Weg, eingeteilt in Stellen. Ist es genau der eigene Weg zurück oder genau eine bekannte Route, gilt deren eigene Einteilung mit ihren Abseilstellen und Pendeln.
    /// </summary>
    /// <param name="eigen">Der eigene Weg hinunter.</param>
    public static Weg Baue(Gelaende g, IReadOnlyList<int> auf, Func<Weg> eigen, Func<Route, bool> kennt, Bewegungsregeln regeln, Func<int, bool>? steht, bool seil = true)
    {
        if (Suche(g, auf, kennt, regeln, seil) is not { Length: > 1 } w || w.Length == auf.Count && w.Reverse().SequenceEqual(auf)) return eigen();
        foreach (var r in g.Routen) if (r.Felder.Length == w.Length && r.Felder[^1] == w[0] && kennt(r) && w.Reverse().SequenceEqual(r.Felder)) return Weg.Auf(g, r, regeln, true, steht); return Weg.Ueber(g, w, regeln, steht, "abstieg");
    }
}
