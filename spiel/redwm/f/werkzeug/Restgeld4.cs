using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restgeld4(int saat)
    {
        FragtSeiten.Fragt = true;
        var w = Welt.Neu(saat, 250); w.K.Weiter(400); FragtSeiten.Fragt = false;
        var k = w.K; int ich = w.Ich; int ok = 0, nein = 0;
        var geld = Thema(k, "Geld"); var bez = Thema(k, "Beziehungen"); var ruhm = Thema(k, "Ruhm"); var exp = Thema(k, "Expeditionen"); var R = Feld(geld, "R");
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        void Reich(int n, int m) => Setze(StandVon(k, n), "Stand", m);
        int Konto(int n) => k.Geld.Konto(n);
        void Tu(Action a) { try { k.Verteiler.Schritt(a); } catch (Exception x) { Console.WriteLine($"FEHLER\t{(x.InnerException ?? x).GetType().Name}: {(x.InnerException ?? x).Message}"); } }
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x.InnerException ?? x; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()}"); } }
        var npc = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich && k.Bestand.Alter(n) is > 22 and < 45 && !k.Beziehungen.HatPartner(n) && k.Beziehungen.Kinder(n) == 0 && !(bool)Ruf(geld, "ImKader", n)).Take(20).ToArray();
        int a1 = npc[0];

        Versuch("SpartUnterwegs", () =>
        {
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition);
            var ab = f.Abreise; var von = k.Heute.AddDays(-45); Setze(f, "Abreise", von);
            var g = StandVon(k, a1); Reich(a1, 10000); int v = Konto(a1); Ruf(geld, "SpartUnterwegs", a1, g, f);
            var wochen = new Dictionary<(int, int), int>(); for (var t = von.AddDays(7); t <= k.Heute; t = t.AddDays(7)) { var e = t.AddDays(-1); wochen[(e.Year, e.Month)] = wochen.GetValueOrDefault((e.Year, e.Month)) + 1; }
            double anteil = wochen.Values.Sum(n => Math.Min(1, .25 * n)); int leben = k.Geld.Haushalt(a1).Leben;
            Console.WriteLine($"info\tUnterwegs: 45 Tage, Anteil {anteil}, Essen im Monat {leben}, gutgeschrieben {Konto(a1) - v}");
            P("Unterwegs gespart (±2)", true, Math.Abs(anteil * leben - (Konto(a1) - v)) <= 2); Setze(f, "Abreise", ab);
        });

        Versuch("Führen", () =>
        {
            var g = StandVon(k, a1); Setze(g, "Beruf", MountainMaster.Kern.Karriere.Geld.Berufe.Bergfuehrer); Reich(a1, 0); Setze(g, "Gefuehrt", 0.0);
            var tag = k.Heute; var t = new Tagesanteil(a1, tag, 1.0, false, ""); int v = Konto(a1); Ruf(geld, "SpielerFuehrt", t);
            int lohn = (int)Math.Round((double)Ruf(R, "Tageslohn", MountainMaster.Kern.Karriere.Geld.Berufe.Bergfuehrer, Land(k, geld, a1), tag.Year, k.Ruhm.Lebenswerk(a1)));
            P("Führen: ein Tag Lohn", lohn, Konto(a1) - v);
            int bezahlt = 1; for (int i = 0; i < 40; i++) { v = Konto(a1); Ruf(geld, "SpielerFuehrt", t); if (Konto(a1) > v) bezahlt++; }
            double grenze = Convert.ToDouble(Ruf(R, "Fuehrertage", tag.Month, (bool)Ruf(geld, "ImSueden", a1)));
            P($"Führen: höchstens {grenze} Tage im Monat bezahlt", (int)Math.Ceiling(grenze), bezahlt);
        });

        Versuch("Interview", () =>
        {
            var l = Feld(ruhm, "_name"); var idx = l.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1); var name = idx.GetValue(l, new object[] { ich })!; Setze(name, "Ruhm", 5000); Setze(name, "Jahr", k.Heute.Year);
            var V = Feld(ruhm, "V"); var G = Prop2(V, "G"); var leist = ((IEnumerable)Ruf(ruhm, "Leistungen", ich)).Cast<object>().Count();
            int soll = (int)Math.Round((double)Ruf(G, "Interviewgeld", (double)Ruf(G, "WertDerTour", k.Ruhm.Ruhm(ich), 0.0)));
            Reich(ich, 0); int v = Konto(ich); Ruf(ruhm, "InterviewZurEhrung");
            Console.WriteLine($"info\tInterview: Leistungen {leist}, Ruhm {k.Ruhm.Ruhm(ich)}"); P("Interview zur Ehrung: Geld einmal", soll, Konto(ich) - v);
        });

        Versuch("Lesung", () =>
        {
            var l = Feld(ruhm, "_name"); var idx = l.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1); var name = idx.GetValue(l, new object[] { a1 })!; Setze(name, "Ruhm", 5000); Setze(name, "Jahr", k.Heute.Year);
            var typ = ruhm.GetType().GetNestedType("Lesereise", (System.Reflection.BindingFlags)60)!; var r = Activator.CreateInstance(typ, true)!; Setze(r, "Wer", a1); Setze(r, "Soll", 3); Setze(r, "Bis", k.Heute.AddMonths(6));
            ((IList)Feld(ruhm, "_lesungen")).Add(r); Reich(a1, 0); int v = Konto(a1); Ruf(ruhm, "Lesung", a1, 0.5); P("Lesung: halber Abend noch nichts", 0, Konto(a1) - v);
            var G = Prop2(Feld(ruhm, "V"), "G"); int hon = (int)Math.Round((double)Ruf(G, "Vortragshonorar", (double)Ruf(ruhm, "Erzaehlwert", a1, 0)));
            Ruf(ruhm, "Lesung", a1, 0.5); P("Lesung: ganzer Abend ein Honorar", hon, Konto(a1) - v);
            for (int i = 0; i < 10; i++) Ruf(ruhm, "Lesung", a1, 1.0); P("Lesung: höchstens 3 Honorare", 3 * hon, Konto(a1) - v);
        });

        Versuch("Partnergeld und Vertragsgeld im Monat", () =>
        {
            var g = StandVon(k, ich); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "RatenOffen", 0); Reich(ich, 100000);
            var typ = Art("Vertrag"); var vt = Neu("Vertrag"); var geber = ((IEnumerable)Ruf(geld, "AlleGeber", k.Heute.Year)).Cast<object>().First(); string id = (string)Prop(geber, "Kennung");
            Setze(vt, "Nr", 8888); Setze(vt, "Wer", ich); Setze(vt, "Geber", id); Setze(vt, "Fixum", 1200); Setze(vt, "Von", k.Heute);
            var nach = (IDictionary)Feld(geld, "_vertragVon"); var liste = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(typ))!; liste.Add(vt); nach[ich] = liste;
            int vor = k.Geld.Buchungen(ich).Count; Ruf(geld, "SpielerKosten", ich, g, k.Heute.Year, k.Heute.Month);
            var neu = k.Geld.Buchungen(ich).Skip(vor).ToList(); P("Vertrag 1200 im Jahr: 100 im Monat", 100, neu.Where(b => b.Was is "Firma" or "Foerderer").Sum(b => b.Betrag));
        });

        Versuch("Expeditionstopf zahlt zuerst", () =>
        {
            var kassen = (IDictionary)Feld(geld, "_kassen");
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Stand == Fahrtstand.Geplant && x.Leute.Count > 1 && !x.Leute.Contains(ich) && kassen.Contains(x.Nr));
            int n = f.Leiter; var stand = f.Stand; Setze(f, "Stand", Fahrtstand.AmBerg);
            var kasse = kassen[f.Nr]!; var topf = (IList)Feld(kasse, "Topf"); topf.Clear(); var z = Neu("Zuschuss"); Setze(z, "Geber", "x"); Setze(z, "Betrag", 60); Setze(z, "Rest", 60); topf.Add(z);
            bool laeuft = k.Fahrten.Laufende(n)?.Nr == f.Nr; Reich(n, 100); int v = Konto(n); bool ja = k.Geld.Zahle(n, 100, Zahlgrund.Traeger);
            Console.WriteLine($"info\tTopf: Fahrt läuft {laeuft}"); P("Topf 60 + Konto 40", "True 40 0", $"{ja} {v - Konto(n)} {Feld(z, "Rest")}");
            Setze(z, "Rest", 60); Reich(n, 10); v = Konto(n); ja = k.Geld.Zahle(n, 100, Zahlgrund.Traeger); P("Topf 60 + zu wenig Konto: alles bleibt", "False 0 60", $"{ja} {v - Konto(n)} {Feld(z, "Rest")}");
            Setze(f, "Stand", stand);
        });

        Versuch("Träger verlangen mehr", () =>
        {
            var mt = typeof(MountainMaster.Kern.Leiten.Marsch); var regeln = k.Kern.Marschregeln;
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 3 && x.Stand == Fahrtstand.Geplant);
            var weg = Ruf(exp, "Marschweg", f.Ziel); var m = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(mt);
            void S(string n, object wert) { var fi = mt.GetField(n, (System.Reflection.BindingFlags)60) ?? mt.GetField($"<{n}>k__BackingField", (System.Reflection.BindingFlags)60)!; fi.SetValue(m, wert); }
            S("DoppelterLohn", 4); S("Traeger", 20); S("Tiere", 0); S("R", regeln); S("Weg", weg!); S("Beginn", k.Heute.AddDays(-10)); S("Heute", k.Heute);
            var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in da) Reich(n, 100000); var v = da.ToDictionary(n => n, n => Konto(n));
            Ruf(exp, "MarschVorbei", f, m, 0.0); int mehr = (int)Math.Round(4 * 20 * regeln.TraegerAmTag);
            P($"Träger verlangen {mehr} mehr, {da.Length} Leute legen zusammen", da.Length * (int)Math.Ceiling(mehr / (double)da.Length), da.Sum(n => v[n] - Konto(n)));
        });

        Versuch("Beben, hinfahren", () =>
        {
            var ziel = k.Fahrten.Alle.First(f => f.Art == Fahrtart.Expedition).Ziel; Reich(ich, 100000); var weg = k.Zeit.Reise(ich, ziel, k.Heute); int v = Konto(ich);
            Ruf(bez, "HilftImTal", a1, "hinfahren", 0, ziel);
            Console.WriteLine($"info\tBeben hinfahren: gezahlt {v - Konto(ich)}, Weg {weg.Kosten}"); P("Beben, hinfahren: Reisekosten einmal", weg.Kosten, v - Konto(ich));
        });

        Versuch("Bestellte Ausrüstung / Rechte", () => { });

        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
