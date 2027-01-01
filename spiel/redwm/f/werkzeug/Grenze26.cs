using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Wer mitkommt und wann trotzdem gefahren wird
    public static void Grenze26(int saat)
    {
        var p = new Pr(saat, 500, 700); var k = p.K;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var bez = p.T("Beziehungen"); var leu = p.T("Leute"); var geld = p.T("Geld");
        var kopf = (IDictionary)Pr.E(pl, "_kopf")!; object Kopf(int w) => kopf[w]!; IList Plaene(int w) => (IList)Pr.E(Kopf(w), "Plaene")!;
        int Heute() => k.Heute.DayNumber; int RI(string n) => Convert.ToInt32(Pr.E(R, n)); double RD(string n) => Convert.ToDouble(Pr.E(R, n));
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var A = typeof(Karrierewelt).Assembly; Type Art(string n) => A.GetTypes().First(t => t.Name == n);
        var krank = Pr.E(leu, "_krank")!; var gt = krank.GetType().GetGenericArguments()[0];
        void Krank(int w, int tage) { var g = Pr.M(krank, "Finde", w) ?? Activator.CreateInstance(gt, true)!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { w }); Pr.S(g, "KrankBis", tage == 0 ? 0 : Heute() + tage); }
        void Vertraut(int wer, int zu, double v, double s = 70) { p.Schritt(() => Pr.M(bez, "Trage", wer, zu)); var c = Pr.M(bez, "Suche", wer, zu)!; Pr.S(c, "Vertrauen", v); Pr.S(c, "Sympathie", s); Pr.S(c, "Am", Heute()); }
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Bestand.Alter(w) is > 22 and < 45 && k.Fahrten.Laufende(w) is null).ToList();
        var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First(); var expZiel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition).Select(x => x.Ziel).First();
        var was = pl.GetType().GetMethods(Pr.F).Where(x => x.Name == "WasSagtEr").OrderByDescending(x => x.GetParameters().Length).First(); DateOnly Fern(int i) => new DateOnly(k.Heute.Year + 3, 7, 1).AddDays(40 * i);
        object Sagt(int wer, int fragt, string z, DateOnly von, DateOnly bis) => was.Invoke(pl, new object?[] { wer, fragt, z, "", von, bis, k.Regeln.Fahrtart(z), 2, true, null, -1, false })!;
        string Nein(object m) => Pr.E(m, "Nein")!.ToString()!; bool Ja(object m) => (bool)Pr.E(m, "Ja")!;

        // Zwei, die sicher zusammen gehen würden
        int fragt = 0, ja = 0;
        foreach (var a in klettern) { foreach (var b in klettern.Take(200)) { if (a == b) continue; Konto(b, 5_000_000); Vertraut(b, a, 95, 95); if (Ja(Sagt(b, a, ziel, Fern(0), Fern(0).AddDays(4)))) { fragt = a; ja = b; break; } } if (ja != 0) break; }
        p.Info($"Zusage von {ja} an {fragt}");

        p.Versuch("Krank, Rente, Vertrauen", () =>
        {
            var von = Fern(0); var bis = von.AddDays(4);
            foreach (var d in new[] { -1, 0, 1 })
            { Krank(ja, von.DayNumber - Heute() + d); var m = Sagt(ja, fragt, ziel, von, bis); bool kann = k.Leute.KannKlettern(ja); p.P("PlanungMitkommen 26 krank bis zur Abreise ist in Ordnung", $"krank bis Abreise{d:+0;-0;+0}, kann jetzt klettern {kann}", !kann && d > 0, Nein(m) == "Verletzt"); }
            Krank(ja, 0);
            var ruhm = p.T("Ruhm"); var namen = Pr.E(ruhm, "_name")!; var name = namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { ja })!; var st = Pr.E(name, "Stand")!;
            foreach (var s in new[] { Karrierestand.Aktiv, Karrierestand.Halbrente, Karrierestand.Rente }) { Pr.S(name, "Stand", Enum.ToObject(st.GetType(), (int)s)); var r26 = Nein(Sagt(ja, fragt, ziel, von, bis)); p.P("PlanungMitkommen 26 in Rente keine Lust", $"{s}, gesund", s == Karrierestand.Rente ? "KeineLust" : "Keiner", r26); }
            Pr.S(name, "Stand", st);
            double ab = RD("VertrauenAb");
            foreach (var v in new[] { 0.0, ab - .01, ab, ab + .01 }) { Vertraut(ja, fragt, v, 95); p.P("PlanungMitkommen 27 ohne Vertrauen nicht", $"Vertrauen {v} bei Schwelle {ab}", v < ab, Nein(Sagt(ja, fragt, ziel, von, bis)) == "MagIhnNicht"); }
            Vertraut(ja, fragt, 95, 95);
        });

        p.Versuch("Was man dafür absagen müsste", () =>
        {
            int w = klettern.First(x => x != ja && x != fragt && k.Fahrten.Von(x).Count == 0);
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", w, new[] { w }, Fern(2), 5)).Fahrt!;
            int Zahl(DateOnly von, DateOnly bis) => Pr.M(pl, "ImWeg", w, von, bis) is Fahrt[] l ? l.Length : -1;
            foreach (var (von, soll, n) in new[] { (f.Rueckkehr.AddDays(-1), 1, "beginnt einen Tag vor der Rückkehr"), (f.Rueckkehr, 0, "beginnt am Rückkehrtag"), (f.Rueckkehr.AddDays(1), 0, "beginnt danach") })
                p.P("PlanungMitkommen 47 Überschneidung mit dem Alten", n, soll, Zahl(von, von.AddDays(10)));
            foreach (var (bis, soll, n) in new[] { (f.Abreise.AddDays(-1), 0, "endet davor"), (f.Abreise, 0, "endet am Abreisetag"), (f.Abreise.AddDays(1), 1, "endet einen Tag danach") })
                p.P("PlanungMitkommen 47 Überschneidung mit dem Alten", n, soll, Zahl(f.Abreise.AddDays(-10), bis));
            Pr.S(f, "Stand", Fahrtstand.Hinreise); p.P("PlanungMitkommen 47 Laufendes sagt keiner ab", "Fahrt läuft", -1, Zahl(f.Abreise, f.Rueckkehr)); Pr.S(f, "Stand", Fahrtstand.Geplant);
        });

        var planTyp = Art("Planstand");
        object NeuerPlan(string z, DateOnly ab, long nr, Vorhabenart art = Vorhabenart.Tour) { var x = Activator.CreateInstance(planTyp, true)!; Pr.S(x, "Nr", nr); Pr.S(x, "Art", art); Pr.S(x, "Ziel", z); Pr.S(x, "Ab", ab.DayNumber); Pr.S(x, "Tage", 4); return x; }

        p.Versuch("Nicht mehr fragen als erlaubt", () =>
        {
            int max = RI("GefragtHoechstens"); var gut = pl.GetType().GetMethod("GutGenug", Pr.F)!;
            var zielB = Pr.M(R, "Berg", ziel)!; var route = Pr.M(pl, "Route", ziel, "");
            var kandidaten = klettern.Where(x => x != fragt && x != ja && (bool)gut.Invoke(pl, new object?[] { fragt, x, zielB, route })!).Take(max).ToList();
            p.Info($"Höchstens {max}, Kandidaten {kandidaten.Count}, Fahrtensoll {RI("TourLeute")}");
            int nr = 0;
            foreach (var davor in new[] { max - 2, max - 1, max })
            {
                // genau "davor" Leute sagen Nein, dann kommt der, der zusagt
                var bek = (IEnumerable<int>)Pr.M(pl, "Fragbare", fragt, ziel)!;
                foreach (var x in bek.ToList()) if (!kandidaten.Contains(x) && x != ja) Krank(x, 4000);
                for (int i = 0; i < kandidaten.Count; i++) { Krank(kandidaten[i], i < davor ? 0 : 4000); Vertraut(fragt, kandidaten[i], 60, 99 - i); Vertraut(kandidaten[i], fragt, 0, 50); }
                Krank(ja, 0); Vertraut(fragt, ja, 60, 99 - max - 1); Vertraut(ja, fragt, 95, 95); Konto(ja, 5_000_000); Konto(fragt, 5_000_000);
                var reihe = ((IEnumerable<int>)Pr.M(pl, "Fragbare", fragt, ziel)!).Where(x => (bool)gut.Invoke(pl, new object?[] { fragt, x, zielB, route })!).ToList();
                int stelle = reihe.IndexOf(ja);
                var ab = Fern(5 + nr++); var x2 = NeuerPlan(ziel, ab, 700100 + nr); Plaene(fragt).Clear(); Plaene(fragt).Add(x2);
                bool ging = false; p.Schritt(() => ging = (bool)Pr.M(pl, "Trommle", fragt, Kopf(fragt), x2)!);
                var fahrt = (int)Pr.E(x2, "Fahrt")! is var fn && fn != 0 ? k.Fahrten.Finde(fn) : null;
                p.P("PlanungMitkommen 101 nur so viele werden gefragt", $"Zusagender an Stelle {stelle + 1} von höchstens {max}", stelle >= 0 && stelle < max, fahrt is not null && fahrt.Leute.Contains(ja));
                Plaene(fragt).Clear(); foreach (var x in bek.ToList()) Krank(x, 0); foreach (var x in kandidaten) Krank(x, 0); Krank(ja, 0);
            }
        });

        p.Versuch("Teams: Größe, Mindestzahl, Können", () =>
        {
            var gerufen = new List<int>(); k.Verteiler.Hoere<Zugesagt>("pruefteam", m => gerufen.Add(m.Wer)); int teams = 0, zuGross = 0, zuKlein = 0, zuSchwach = 0, belegt = 0, abgemachtTour = 0, genau = 0;
            var trommle = pl.GetType().GetMethod("Trommle", Pr.F)!; long nr = 710000; int i = 20;
            var berge = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().ToList();
            foreach (var w in klettern.Take(250))
            {
                Konto(w, 5_000_000); foreach (var x in ((IEnumerable<int>)Pr.M(pl, "Fragbare", w, "")!).Take(30).ToList()) { Konto(x, 5_000_000); Vertraut(x, w, 90, 90); }
                foreach (var z in new[] { ziel, expZiel })
                {
                    var art = k.Regeln.Fahrtart(z); var x2 = NeuerPlan(z, Fern(i++ % 60), ++nr, Vorhabenart.Projekt); Plaene(w).Clear(); Plaene(w).Add(x2);
                    gerufen.Clear(); bool ging = false; try { p.Schritt(() => ging = (bool)trommle.Invoke(pl, new object[] { w, Kopf(w), x2 })!); } catch { continue; }
                    int fn = (int)Pr.E(x2, "Fahrt")!; if (fn == 0 || k.Fahrten.Finde(fn) is not { } f) continue; teams++;
                    var b = Pr.M(R, "Berg", z)!; bool exp = (bool)Pr.E(b, "Expedition")!; int soll = exp ? RI("ExpeditionLeute") : RI("TourLeute");
                    var plan = Pr.M(pl, "PlanFuer", w, x2); if (plan is not null) soll = Convert.ToInt32(Pr.E(plan, "Kletterer"));
                    int dazu = 1 + gerufen.Count(m => f.Leute.Contains(m)); if (dazu > soll) { zuGross++; if (zuGross < 4) p.Info($"101 zu groß: {f.Leute.Count} bei Soll {soll}, Expedition {exp}, Plan {(plan is null ? "keiner" : "ja")}, Rollen {string.Join(",", f.Leute.Select(m => k.Leute.Rolle(m)))}"); } if (dazu == soll) genau++;
                    int mind = (int)Pr.M(pl, "Mindestens", b, x2)!; if (f.Leute.Count < mind && f.Leute.Count > 1) zuKlein++;
                    var r = Pr.M(pl, "Route", z, "");
                    if (!exp && f.Leute.Count > 1 && r is not null && f.Leute.Max(m => (double)Pr.M(pl, "Luft", Pr.M(pl, "Geschaetzt", w, m), Pr.E(r, "Route"))!) < RD("ProjektLuftAb")) zuSchwach++;
                    if (!exp && f.Leute.Any(m => m != w && k.Expeditionen.Abgemacht(f.Nr, m)?.Geld is Beitragsart.Pro)) abgemachtTour++;
                }
                Plaene(w).Clear(); if (teams >= 120) break;
            }
            p.P("PlanungMitkommen 101 nie mehr als das Soll", $"{teams} Teams, {genau} genau voll", 0, zuGross);
            p.P("PlanungMitkommen 111 nie unter der Mindestzahl", $"{teams} Teams", 0, zuKlein);
            p.P("PlanungMitkommen 112 einer muss es können", $"{teams} Teams", 0, zuSchwach);
            p.P("PlanungMitkommen 107 bessere Angebote nur bei Expeditionen", $"{teams} Teams", 0, abgemachtTour);
        });

        p.Versuch("Wer schon etwas vorhat", () =>
        {
            var trommle = pl.GetType().GetMethod("Trommle", Pr.F)!; int nr = 0;
            foreach (var art in new[] { Vorhabenart.Tour, Vorhabenart.Projekt })
            {
                var ab = Fern(70 + nr++); var alt = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ja, new[] { ja }, ab, 4)).Fahrt!;
                foreach (var x in ((IEnumerable<int>)Pr.M(pl, "Fragbare", fragt, ziel)!).ToList()) if (x != ja) Krank(x, 4000);
                Vertraut(fragt, ja, 90, 95); Vertraut(ja, fragt, 95, 95); Konto(ja, 5_000_000); Konto(fragt, 5_000_000);
                var x2 = NeuerPlan(ziel, ab, 720000 + nr, art); Plaene(fragt).Clear(); Plaene(fragt).Add(x2); var gemeldet = new List<int>();
                k.Verteiler.Hoere<Zugesagt>("pruef" + nr, m => { if (m.Wer == ja) gemeldet.Add(1); }); k.Verteiler.Hoere<Abgesagt>("pruef" + nr, m => { if (m.Wer == ja) gemeldet.Add(0); });
                p.Schritt(() => trommle.Invoke(pl, new object[] { fragt, Kopf(fragt), x2 }));
                p.P("PlanungMitkommen 103 für eine Tour fragt man keinen Verplanten", $"Vorhaben {art}, {(gemeldet.Count > 0 ? "gefragt" : "nicht gefragt")}", art == Vorhabenart.Projekt, gemeldet.Count > 0);
                Plaene(fragt).Clear(); foreach (var x in ((IEnumerable<int>)Pr.M(pl, "Fragbare", fragt, ziel)!).ToList()) Krank(x, 0); if (alt.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(alt, Platzgrund.KeinGeld);
            }
        });

        p.Versuch("Ausfall: verschieben oder streichen, trotzdem fahren", () =>
        {
            int nr = 0; var frei = klettern.Where(x => x != fragt && x != ja && k.Fahrten.Von(x).Count == 0).ToList(); int gi = 0;
            Fahrt Neu(Fahrtart art, int n, DateOnly ab) { var leute = frei.Skip(gi).Take(n).ToList(); gi += n; return k.Fahrten.Plane(new Fahrtplan("planung", art, art == Fahrtart.Tour ? ziel : expZiel, "", leute[0], leute, ab, art == Fahrtart.Tour ? 4 : 40)).Fahrt!; }
            foreach (var (art, mind) in new[] { (Fahrtart.Tour, 2), (Fahrtart.Expedition, 3) })
            foreach (var n in new[] { mind, mind + 1, mind + 2 })
            {
                var f = Neu(art, n, Fern(100 + 3 * nr++)); var wer = f.Leute.Last(); var ab = f.Abreise;
                foreach (var x in ((IEnumerable<int>)Pr.M(pl, "Fragbare", f.Leiter, f.Ziel)!).ToList()) if (!f.Leute.Contains(x)) Krank(x, 6000);
                var nt = Art("Fahrtnotiz"); ((IDictionary)Pr.E(pl, "_fahrten")!)[f.Nr] = Activator.CreateInstance(nt, new object[] { 0L, Vorhabenart.Projekt, 0 });
                p.Schritt(() => Pr.M(pl, "Ersetze", f, wer));
                bool verschoben = f.Abreise != ab; bool raus = !f.Leute.Contains(wer);
                p.P("PlanungMitkommen 144 zu wenige: verschieben, sonst ohne ihn", $"{art}, {n} Leute, Mindestzahl {mind}", n - 1 < mind ? "verschoben, er bleibt" : "ohne ihn", verschoben && !raus ? "verschoben, er bleibt" : raus && !verschoben ? "ohne ihn" : "anderes");
            }
            foreach (var n in new[] { 1, 2, 3, 4 })
            {
                var f = Neu(Fahrtart.Expedition, n, k.Heute.AddDays(900 + 45 * nr++)); var r = (int?)Pr.M(pl, "FaehrtTrotzdem", f, -1);
                if (n >= 3) p.P("PlanungMitkommen 153 genug Leute fahren", $"Expedition mit {n}", (object?)f.Leiter, r); else p.Info($"153 Expedition mit {n}: {r?.ToString() ?? "nein"}");
            }
            foreach (var n in new[] { 2, 3 })
            { var f = Neu(Fahrtart.Tour, n, k.Heute.AddDays(900 + 45 * nr++)); p.P("PlanungMitkommen 153 genug Leute fahren", $"Tour mit {n}", (object?)f.Leiter, (int?)Pr.M(pl, "FaehrtTrotzdem", f, -1)); }
            // 154: ab wann schon bezahlt ist
            int frist = RI("FristExpedition"); int faelle = 0;
            foreach (var w in frei.Skip(gi).ToList())
            {
                if (faelle >= 3) break; var partner = frei.Skip(gi).First(x => x != w);
                var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, expZiel, "", w, new[] { w, partner }, k.Heute.AddDays(900 + 45 * nr++), 40)).Fahrt; if (f is null) continue;
                var alt = f.Abreise; var wesen = Pr.M(pl, "Wesen", w); bool traum = k.Planung.Lebenstraum(w)?.Berg == f.Ziel;
                var kost = k.Geld.Kosten(w, f.Ziel, f.Art, 2, alt, f.BergBis.DayNumber - f.BergAb.DayNumber + 1).Posten.Where(q => q.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung).Sum(q => q.Betrag) / 2.0;
                bool ohne = (bool)Pr.M(R, "FaehrtTrotzdem", 0.0, (double)k.Geld.Lohn(w), wesen, traum)!, mit = (bool)Pr.M(R, "FaehrtTrotzdem", kost, (double)k.Geld.Lohn(w), wesen, traum)!;
                if (ohne == mit) { k.Fahrten.SageAb(f, Platzgrund.KeinGeld); continue; }
                foreach (var d in new[] { -1, 0, 1 })
                { Pr.S(f, "Abreise", k.Heute.AddDays(frist + d)); p.P("PlanungMitkommen 154 ab der Frist ist Geld schon weg", $"Abreise in {frist + d} Tagen, Frist {frist}", (object?)((d <= 0 ? mit : ohne) ? w : null), (int?)Pr.M(pl, "FaehrtTrotzdem", f, -1)); }
                Pr.S(f, "Abreise", alt); faelle++;
            }
            p.Info($"154 Fälle mit Unterschied: {faelle}");
        });

        p.Versuch("Rechte erst ab drei Leuten", () =>
        {
            var rechte = geld.GetType().GetMethod("VerhandeltRechte", Pr.F)!; var frei = Enumerable.Repeat(klettern.Where(x => x != fragt && x != ja).ToList(), 6).SelectMany(x => x).ToList(); int gi = 0, nr = 0;
            foreach (var (art, n) in new[] { (Fahrtart.Tour, 3), (Fahrtart.Expedition, 2), (Fahrtart.Expedition, 3) })
            {
                int verloren = 0, fahrten = 0;
                for (int i = 0; i < 25 && gi + n <= frei.Count; i++)
                {
                    var leute = frei.Skip(gi).Take(n).ToList(); gi += n; var f = k.Fahrten.Plane(new Fahrtplan("planung", art, art == Fahrtart.Tour ? ziel : expZiel, "", leute[0], leute, k.Heute.AddDays(1500 + 50 * nr++), art == Fahrtart.Tour ? 4 : 40)).Fahrt; if (f is null) continue;
                    foreach (var x in leute.Skip(1)) Vertraut(leute[0], x, 30, 30);
                    var kassen = (IDictionary)Pr.E(geld, "_kassen")!; if (!kassen.Contains(f.Nr)) { p.Schritt(() => Pr.M(geld, "Kasse", f.Nr)); }
                    fahrten++; int vorher = f.Leute.Count; p.Schritt(() => Pr.M(pl, "Beitraege", f)); verloren += vorher - f.Leute.Count;
                }
                if (art == Fahrtart.Expedition && n == 3) p.P("PlanungMitkommen 137 Streit um Rechte nur bei Expeditionen ab drei", $"{art} mit {n}, {fahrten} Fahrten, {verloren} sprangen ab", true, verloren > 0);
                else if (fahrten == 0) p.Info($"137 {art} mit {n}: keine Fahrt"); else p.P("PlanungMitkommen 137 Streit um Rechte nur bei Expeditionen ab drei", $"{art} mit {n}, {fahrten} Fahrten", 0, verloren);
            }
        });

        p.Versuch("Als Pro nur wegen Geldnot gefährlich", () =>
        {
            int faelle = 0;
            var alsPro = pl.GetType().GetMethod("AlsPro", Pr.F)!;
            var berge = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().Where(b => (bool)Pr.E(b, "Expedition")!).Take(60).Select(b => (string)Pr.E(b, "Id")!).ToList();
            foreach (var w in klettern.Where(x => !k.Beziehungen.HatPartner(x)))
            {
                var kk = Kopf(w); var h = StandVon(k, w); if (k.Geld.Haushalt(w).Kreditrest > 0) continue;
                var tr = Pr.E(kk, "Traum"); Pr.S(kk, "Traum", null); Plaene(w).Clear();
                foreach (var z in berge)
                {
                    int? Preis(int konto) { Konto(w, konto); return (int?)alsPro.Invoke(pl, new object[] { w, z, "", Fern(0), Fern(0).AddDays(60), true }); }
                    var reich = Preis(1000); var arm = Preis(-1);
                    if (reich is not null || arm is null) continue;
                    p.P("PlanungMitkommen 165 Gefahr nur, wer Schulden hat", $"Person {w}, Konto -1", true, Preis(-1) is not null);
                    p.P("PlanungMitkommen 165 Gefahr nur, wer Schulden hat", $"Person {w}, Konto 0", false, Preis(0) is not null);
                    p.P("PlanungMitkommen 165 Gefahr nur, wer Schulden hat", $"Person {w}, Konto 1", false, Preis(1) is not null);
                    faelle++; break;
                }
                Pr.S(kk, "Traum", tr); if (faelle >= 3) break;
            }
            p.Info($"165 Fälle: {faelle}");
        });

        p.Versuch("Eigenes Team bis elf", () =>
        {
            var frei = Enumerable.Repeat(klettern.Where(x => x != fragt && x != ja).ToList(), 6).SelectMany(x => x).ToList(); int gi = 0, nr = 0;
            foreach (var n in new[] { 11, 12 })
            {
                var leiter = frei.Skip(gi).First(x => !Startregeln_Kader(k, x)); var leute = new List<int> { leiter }; leute.AddRange(frei.Skip(gi).Where(x => x != leiter).Distinct().Take(n - 1)); gi += n + 2;
                var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, expZiel, "", leiter, leute, k.Heute.AddDays(4000 + 60 * nr++), 40)).Fahrt; if (f is null) { p.Info($"172 keine Fahrt mit {n}"); continue; }
                int w = klettern.Last(x => x != leiter && !f.Leute.Contains(x)); double ab = RD("EigenesTeamSympathie");
                Vertraut(leiter, w, 80, ab); Konto(leiter, 5_000_000);
                p.P("PlanungMitkommen 172 höchstens zwölf im Team", $"schon {f.Leute.Count} Leute, Sympathie {ab}", f.Leute.Count < 12, k.Planung.NimmtEigenesTeam(f.Nr, w, false));
                if (n == 11) foreach (var s in new[] { ab - .01, ab, ab + .01 }) { Vertraut(leiter, w, 80, s); bool geldOk = (bool)Pr.E(Pr.M(pl, "Geld", leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1, false, 0L, null, null, -1)!, "Item1")!; if (geldOk) p.P("PlanungMitkommen 172 oder er mag ihn genug", $"Sympathie {s} bei Schwelle {ab}", s >= ab, k.Planung.NimmtEigenesTeam(f.Nr, w, false)); }
            }
        });
        p.Ende();
    }
    static bool Startregeln_Kader(Karrierewelt k, int w) => k.Expeditionen.StaatPlant(w);
}
