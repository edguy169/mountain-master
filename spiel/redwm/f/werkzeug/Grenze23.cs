using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Saisonplanung
    public static void Grenze23(int saat)
    {
        var p = new Pr(saat, 500); var k = p.K; int ich = p.Ich;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var bez = p.T("Beziehungen"); var geld = p.T("Geld"); var leu = p.T("Leute");
        var kopf = (IDictionary)Pr.E(pl, "_kopf")!;
        int RI(string n) => Convert.ToInt32(Pr.E(R, n)); double RD(string n) => Convert.ToDouble(Pr.E(R, n));
        int Heute() => k.Heute.DayNumber;
        object Kopf(int w) => kopf[w]!;
        IList Plaene(int w) => (IList)Pr.E(Kopf(w), "Plaene")!;
        DateOnly? NaechsterTag(int w) => k.Vormerkliste.Finde((long)Pr.E(Kopf(w), "Naechste")!)?.Tag;
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Bestand.Alter(w) is > 22 and < 45 && k.Fahrten.Laufende(w) is null).ToList();
        p.Info($"{klettern.Count} Planer");
        var planTyp = typeof(Karrierewelt).Assembly.GetTypes().First(t => t.Name == "Planstand");
        object NeuerPlan(Vorhabenart art, string ziel, int ab, int tage, int kosten = 0)
        { var x = Activator.CreateInstance(planTyp, true)!; Pr.S(x, "Nr", (long)(900000 + ab)); Pr.S(x, "Art", art); Pr.S(x, "Ziel", ziel); Pr.S(x, "Ab", ab); Pr.S(x, "Tage", tage); Pr.S(x, "Kosten", kosten); return x; }
        var expZiel = k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition).Select(f => f.Ziel).First();
        var tourZiel = k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Tour).Select(f => f.Ziel).First();

        p.Versuch("Nachdenken erst ab 18", () =>
        {
            int w = klettern[0]; var geb = p.GebVon(w); int neu = RI("NeuNachdenken");
            foreach (var (t, soll) in new[] { (1, false), (0, true), (-1, true) })
            {
                p.Geb(w, k.Heute.AddYears(-18).AddDays(t)); Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "Nachdenken", w));
                bool plant = Plaene(w).Count > 0;
                p.P("PlanungSaison 38 geplant wird erst ab 18", $"18 Jahre{-t:+0;-0;+0} Tage", soll, plant);
                p.P("PlanungSaison 38 nächstes Nachdenken", $"18 Jahre{-t:+0;-0;+0} Tage", (DateOnly?)k.Heute.AddDays(neu), NaechsterTag(w));
            }
            p.Geb(w, geb); Plaene(w).Clear();
        });

        p.Versuch("Krank oder in Babypause, dann später", () =>
        {
            int w = klettern[1], neu = RI("NeuNachdenken"); var krank = Pr.E(leu, "_krank")!; var gt = krank.GetType().GetGenericArguments()[0];
            var g = Pr.M(krank, "Finde", w) ?? Activator.CreateInstance(gt, true)!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { w }); var alt = Pr.E(g, "KrankBis")!;
            foreach (var d in new[] { 1, neu - 2, neu - 1, neu, neu + 30 })
            { Pr.S(g, "KrankBis", Heute() + d); Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "Nachdenken", w)); p.P("PlanungSaison 40 krank, nach dem Auskurieren neu", $"noch {d} Tage", (DateOnly?)k.Heute.AddDays(Math.Clamp(d + 1, 1, neu)), NaechsterTag(w)); p.P("PlanungSaison 40 krank, nichts geplant", $"noch {d} Tage", 0, Plaene(w).Count); }
            foreach (var d in new[] { 0, -1 })
            { Pr.S(g, "KrankBis", Heute() + d); Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "Nachdenken", w)); p.P("PlanungSaison 40 wieder gesund, dann wird geplant", $"krank bis heute{d:+0;-0;+0}", true, Plaene(w).Count > 0); }
            Pr.S(g, "KrankBis", alt); Plaene(w).Clear();
        });

        p.Versuch("Was eine Fahrt kostet", () =>
        {
            int w = klettern.First(x => !(bool)Pr.M(pl, "ImKader", x)!); var ab = k.Heute.AddMonths(6);
            p.P("PlanungSaison 63 Klettergarten kostet nichts", "Klettergarten", 0, Pr.M(pl, "Braucht", w, tourZiel, Fahrtart.Klettergarten, 2, ab, 2, null, null, -1));
            var r = k.Zeit.Reise(w, expZiel, ab); int leute = 4, tage = 40;
            var aus = k.Geld.FehlendeAusruestung(w, expZiel, Fahrtart.Expedition); int lohn = k.Geld.Urlaub(w, ab, ab.AddDays(r.TageHin + tage + r.TageZurueck - 1)).VerlorenerLohn;
            foreach (var zahlt in new[] { -1, 0, 1, 500 })
            {
                int teil = zahlt >= 0 ? zahlt : (int)Math.Ceiling(k.Geld.Kosten(w, expZiel, Fahrtart.Expedition, leute, ab, tage, null).Summe / (double)leute);
                p.P("PlanungSaison 63 Anteil, Reise, Ausrüstung, Lohn", $"zahlt {zahlt}: Anteil {teil}, Reise {r.Kosten}, Ausrüstung {aus}, Lohn {lohn}", teil + (zahlt == 0 ? 0 : r.Kosten) + aus + lohn, Pr.M(pl, "Braucht", w, expZiel, Fahrtart.Expedition, leute, ab, tage, null, null, zahlt));
            }
            foreach (var l in new[] { 0, 1 })
                p.P("PlanungSaison 63 geteilt durch mindestens einen", $"{l} Leute", (int)Math.Ceiling(k.Geld.Kosten(w, expZiel, Fahrtart.Expedition, l, ab, tage, null).Summe / 1.0) + r.Kosten + aus + lohn, Pr.M(pl, "Braucht", w, expZiel, Fahrtart.Expedition, l, ab, tage, null, null, -1));
        });

        p.Versuch("Was bis zum Stichtag zusammenkommt", () =>
        {
            int w = klettern.First(x => !k.Beziehungen.HatPartner(x)); int frist = RI("FristExpedition"), ftour = RI("FristTour");
            foreach (var konto in new[] { -50, 0, 1000 })
            foreach (var (art, f) in new[] { (Fahrtart.Expedition, frist), (Fahrtart.Tour, ftour) })
            foreach (var d in new[] { f - 1, f, f + 1, f + 304 })
            {
                Konto(w, konto); Plaene(w).Clear(); var ab = k.Heute.AddDays(d);
                double monate = Math.Max(0, d - f) / 30.4; int mehr = k.Geld.Ueberschuss(w); bool traum = false;
                double da = (double)Pr.M(pl, "Eigenes", w, art, traum)! + mehr * monate * (mehr > 0 ? RD("SparenMal") : 1);
                if (art == Fahrtart.Expedition && k.Beziehungen.GeldGrenze(w, traum) >= (int)Geldstufe.Kredit) da += k.Geld.TrautSichKredit(w, traum);
                p.P("PlanungSaison 72 Erspartes, Zuwachs bis zum Stichtag, Kredit", $"Konto {konto}, {art}, Abreise in {d} Tagen, Überschuss {mehr}", (int)da, Pr.M(pl, "Aufbringen", w, art, ab, traum, 0L));
            }
        });

        p.Versuch("Partner merkt, was genommen wird", () =>
        {
            int w = klettern.First(x => k.Beziehungen.HatPartner(x) is false);
            var frau = k.Bestand[w].Kletterer.Frau; int er = p.Alle.First(x => k.Bestand[x].Kletterer.Frau != frau && k.Bestand.Alter(x) > 20 && !k.Beziehungen.HatPartner(x) && x != w);
            var leben = Pr.E(bez, "_leben")!; object L(int n) => leben.GetType().GetProperty("Item")!.GetValue(leben, new object[] { n })!;
            // der Spieler als Fragender, damit man sieht, welche Stufe ankommt
            var lw = L(ich); var le = L(er);
            foreach (var (l, a) in new[] { (lw, er), (le, ich) }) { Pr.S(l, "Partner", a); Pr.S(l, "Stand", Enum.ToObject(Pr.E(l, "Stand")!.GetType(), 1)); Pr.S(l, "WohntMit", true); }
            p.P("PlanungSaison 77 Aufbau", "Spieler mit Partner", true, k.Beziehungen.HatPartner(ich));
            var fragen = k.Fragen; FragtSeiten.Fragt = true;
            var Z = Pr.E(bez, "Z")!; var gl = (int[])Pr.E(Z, "Geld")!;
            int nr = 0; var ab0 = k.Heute.AddYears(3);
            Fahrt Neu(Fahrtart art) { var ab = ab0.AddDays(120 * nr++); return k.Fahrten.Plane(new Fahrtplan("planung", art, art == Fahrtart.Expedition ? expZiel : tourZiel, "", ich, new[] { ich }, ab, art == Fahrtart.Expedition ? 40 : 3)).Fahrt!; }
            var ex = Neu(Fahrtart.Expedition); var tour = Neu(Fahrtart.Tour);
            void Mag(int a, int b, double s) { p.Schritt(() => Pr.M(bez, "Trage", a, b)); var c = Pr.M(bez, "Suche", a, b)!; Pr.S(c, "Sympathie", s); Pr.S(c, "Am", Heute()); }
            Mag(er, ich, 50); int grenze = k.Beziehungen.GeldGrenze(ich, false); p.Info($"Grenze {grenze}");
            int? Stufe(Fahrt f, int konto, int kosten)
            {
                ((IDictionary)Pr.E(fragen, "_offen")!).Clear(); Array.Clear(gl); Konto(ich, konto);
                p.Schritt(() => Pr.M(pl, "MerktDerPartner", ich, f, kosten));
                var q = fragen.Offen.FirstOrDefault(x => x.Art.EndsWith("/geld_berg")); return q is null ? null : (int)q.Zahl == 0 ? -1 : int.Parse(q.Angabe[(q.Angabe.IndexOf('|') + 1)..].Split(';')[0]);
            }
            int? Soll(int konto, int kosten, Fahrtart art) { if (art != Fahrtart.Expedition || kosten <= 0) return null; int s = kosten <= konto / 2 ? (int)Geldstufe.HalbesErspartes : kosten <= konto ? (int)Geldstufe.GanzesErspartes : (int)Geldstufe.Kredit; return s > grenze ? s : null; }
            foreach (var kosten in new[] { 0, 1, 499, 500, 501, 999, 1000, 1001 })
                p.P("PlanungSaison 77 halbes, ganzes Erspartes oder Kredit", $"Kosten {kosten} bei Konto 1000", Soll(1000, kosten, Fahrtart.Expedition), Stufe(ex, 1000, kosten));
            p.P("PlanungSaison 77 nur bei Expeditionen", "Tour, Kosten 5000", Soll(1000, 5000, Fahrtart.Tour), Stufe(tour, 1000, 5000));
            FragtSeiten.Fragt = false; ((IDictionary)Pr.E(fragen, "_offen")!).Clear();
        });

        p.Versuch("Mit Hoffnung auf die Stiftung", () =>
        {
            int w = klettern.First(x => !(bool)Pr.M(pl, "ImKader", x)! && !k.Beziehungen.HatPartner(x)); double luft = RD("GeldLuft"), ab_ = RD("MitHoffnungAb"); int frist = RI("FristExpedition");
            Plaene(w).Clear(); var ab = k.Heute.AddYears(2);
            int braucht = (int)Pr.M(pl, "Braucht", w, expZiel, Fahrtart.Expedition, 4, ab, 40, null, null, -1)!;
            var fr = ab.AddDays(-frist);
            bool termin = new[] { k.Heute.Year, k.Heute.Year + 1 }.SelectMany(j => new[] { new DateOnly(j, 1, 31), new DateOnly(j, 9, 30) }).Any(t => t > k.Heute.AddDays(14) && t < fr);
            foreach (var anteil in new[] { 0, ab_ - .02, ab_ + .02, luft - .02, luft + .02, 3.0 })
            {
                int ziel = (int)Math.Ceiling(braucht * anteil); int konto = 0; Konto(w, 0);
                int basis = (int)Pr.M(pl, "Aufbringen", w, Fahrtart.Expedition, ab, false, 0L)!; konto = ziel - basis; Konto(w, Math.Max(0, konto));
                int da = (int)Pr.M(pl, "Aufbringen", w, Fahrtart.Expedition, ab, false, 0L)!;
                bool soll = da >= braucht * luft || da >= braucht * ab_ && termin && k.Geld.KannBezahlen(w, expZiel, Fahrtart.Expedition, 4, ab, 40, null);
                var e = Pr.M(pl, "Geld", w, expZiel, Fahrtart.Expedition, 4, ab, 40, false, 0L, null, null, -1)!;
                p.P("PlanungSaison 85 Geld reicht oder Hoffnung auf Antrag", $"da {da} von {braucht} (Anteil {da / (double)braucht:0.00}), Termin möglich {termin}", soll, Pr.E(e, "Item1"));
            }
            foreach (var d in new[] { frist + 10, frist + 500 })
            {
                var a2 = k.Heute.AddDays(d); var f2 = a2.AddDays(-frist);
                bool t2 = new[] { k.Heute.Year, k.Heute.Year + 1 }.SelectMany(j => new[] { new DateOnly(j, 1, 31), new DateOnly(j, 9, 30) }).Any(t => t > k.Heute.AddDays(14) && t < f2);
                int b2 = (int)Pr.M(pl, "Braucht", w, expZiel, Fahrtart.Expedition, 4, a2, 40, null, null, -1)!;
                Konto(w, 0); int basis = (int)Pr.M(pl, "Aufbringen", w, Fahrtart.Expedition, a2, false, 0L)!; Konto(w, Math.Max(0, (int)(b2 * (ab_ + .03)) - basis));
                int da = (int)Pr.M(pl, "Aufbringen", w, Fahrtart.Expedition, a2, false, 0L)!;
                var e = Pr.M(pl, "Geld", w, expZiel, Fahrtart.Expedition, 4, a2, 40, false, 0L, null, null, -1)!;
                p.P("PlanungSaison 85 Antrag muss vor der Frist liegen", $"Abreise in {d} Tagen, Termin {t2}, Anteil {da / (double)b2:0.00}", da >= b2 * luft || da >= b2 * ab_ && t2 && k.Geld.KannBezahlen(w, expZiel, Fahrtart.Expedition, 4, a2, 40, null), Pr.E(e, "Item1"));
            }
        });

        p.Versuch("Wann gezahlt ist, wird nichts mehr zurückgelegt", () =>
        {
            int w = klettern[2]; int frist = RI("FristExpedition"), ftour = RI("FristTour");
            foreach (var (ziel, f, art) in new[] { (expZiel, frist, Vorhabenart.Projekt), (tourZiel, ftour, Vorhabenart.Tour) })
            foreach (var d in new[] { -1, 0, 1 })
            foreach (var fahrt in new[] { 0, 5 })
            { Plaene(w).Clear(); var x = NeuerPlan(art, ziel, Heute() + f + d, 5, 700); Pr.S(x, "Fahrt", fahrt); Plaene(w).Add(x); p.P("PlanungSaison 67 zurückgelegt bis zum Stichtag", $"{ziel}, Stichtag heute{d:+0;-0;+0}, Fahrt {fahrt}", fahrt == 0 || d >= 0 ? 700 : 0, k.Planung.Zurueckgelegt(w)); }
            Plaene(w).Clear();
        });

        p.Versuch("Wann der Beruf gefragt wird und Projekte", () => { p.Info("PlaneGrosses 120 und 122 siehe grenze24"); });
        p.Ende();
    }
}
