using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restgeld3(int saat)
    {
        FragtSeiten.Fragt = true;
        var w = Welt.Neu(saat, 250); w.K.Weiter(400); FragtSeiten.Fragt = false;
        var k = w.K; int ich = w.Ich; int ok = 0, nein = 0;
        var geld = Thema(k, "Geld"); var bez = Thema(k, "Beziehungen"); var ruhm = Thema(k, "Ruhm"); var zeit = Thema(k, "Zeit"); var R = Feld(geld, "R");
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        void Reich(int n, int m) => Setze(StandVon(k, n), "Stand", m);
        int Konto(int n) => k.Geld.Konto(n);
        void Tu(Action a) { try { k.Verteiler.Schritt(a); } catch (Exception x) { Console.WriteLine($"FEHLER\t{(x.InnerException ?? x).GetType().Name}: {(x.InnerException ?? x).Message}"); } }
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { Console.WriteLine($"TESTFEHLER\t{name}: {(x.InnerException ?? x).Message}"); } }
        var npc = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich && k.Bestand.Alter(n) is > 22 and < 45 && !k.Beziehungen.HatPartner(n) && k.Beziehungen.Kinder(n) == 0 && !(bool)Ruf(geld, "ImKader", n)).Take(20).ToArray();
        int a1 = npc[0], a2 = npc[1];

        Versuch("SpartUnterwegs", () =>
        {
            var f = k.Fahrten.Alle.First(x => x.Abreise < k.Heute.AddDays(-30));
            var g = StandVon(k, a1); Reich(a1, 10000); int v = Konto(a1); Tu(() => Ruf(geld, "SpartUnterwegs", a1, g, f));
            var wochen = new Dictionary<(int, int), int>(); for (var t = f.Abreise.AddDays(7); t <= k.Heute; t = t.AddDays(7)) { var e = t.AddDays(-1); wochen[(e.Year, e.Month)] = wochen.GetValueOrDefault((e.Year, e.Month)) + 1; }
            double anteil = wochen.Values.Sum(n => Math.Min(1, .25 * n));
            P($"Unterwegs gespart, {f.Abreise} bis heute, Anteil {anteil} Monate (±1)", true, Math.Abs(anteil * k.Geld.Haushalt(a1).Leben - (Konto(a1) - v)) <= 1);
        });

        Versuch("Unterhalt, Verein, Unterwegs", () =>
        {
            var g = StandVon(k, ich); Reich(ich, 100000); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "RatenOffen", 0); ((IList)Feld(g, "Unterwegs")).Clear(); Setze(g, "UnterhaltKinder", 0); Setze(g, "Alpenverein", false);
            List<Buchung> Monat(int monat) { int vor = k.Geld.Buchungen(ich).Count; Tu(() => Ruf(geld, "SpielerKosten", ich, g, k.Heute.Year, monat)); return k.Geld.Buchungen(ich).Skip(vor).ToList(); }
            int S(List<Buchung> l, string was) => -l.Where(b => b.Was == was).Sum(b => b.Betrag);
            var ohne = Monat(k.Heute.Month);
            Setze(g, "UnterhaltKinder", 2); var mit = Monat(k.Heute.Month);
            double satz = (double)Ruf(R, "Lebenskosten", Land(k, geld, ich), k.Heute.Year);
            double kind = ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("familie").GetProperty("kind_unterhalt").GetDouble();
            P("Unterhalt für 2 Kinder", (int)Math.Round(2 * kind * satz), S(mit, "Familie") - S(ohne, "Familie"));
            Setze(g, "UnterhaltKinder", 0); Setze(g, "Alpenverein", true); Setze(g, "VereinBezahlt", 0);
            var dez = Monat(12); P("Alpenverein im Dezember", ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("rettung").GetProperty("alpenverein_im_jahr").GetInt32(), S(dez, "Versicherung"));
            var nov = Monat(11); P("Alpenverein nicht im November", 0, S(nov, "Versicherung"));
            Setze(g, "Alpenverein", false);
            var von = new DateOnly(k.Heute.Year, k.Heute.Month, 1).AddDays(-10); var unterwegs = (IList)Feld(g, "Unterwegs");
            unterwegs.Add(new ValueTuple<DateOnly, DateOnly?>(von, von.AddDays(31)));
            var weg = Monat(k.Heute.Month);
            int n = 0; for (var t = von.AddDays(7); t <= von.AddDays(31); t = t.AddDays(7)) if (t.AddDays(-1).Month == k.Heute.Month) n++;
            P($"Essen im Monat mit {n} vollen Wochen unterwegs", (int)Math.Round(S(ohne, "Essen") * (1 - .25 * n)), S(weg, "Essen"));
        });

        Versuch("Zelt mit Partner", () =>
        {
            var g = StandVon(k, ich); Reich(ich, 1000);
            var le = Feld(bez, "_leben"); var idx = le.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1);
            foreach (var (u, v) in new[] { (ich, a2), (a2, ich) }) { var e = idx.GetValue(le, new object[] { u })!; Setze(e, "Partner", v); Setze(e, "Stand", Enum.Parse(Art("Familienstand"), "Verheiratet")); Setze(e, "WohntMit", true); }
            Setze(g, "Wohnung", Enum.Parse(Art("Wohnung"), "Camping")); Setze(g, "Eigen", 0);
            bool bleibt = (bool)Ruf(geld, "KommtMitInsZelt", ich) && (bool)Ruf(geld, "ZeltGeht", ich, g);
            int preis = (int)Ruf(R, "UmzugImOrt", Enum.Parse(Art("Wohnung"), "Camping"), (double)Ruf(R, "Lebenskosten", Land(k, geld, ich), k.Heute.Year));
            int v1 = Konto(ich); Tu(() => Ruf(geld, "ZeltMitPartner", ich)); P($"Zelt mit Partner (Partner bleibt im Zelt: {bleibt}): Umzug", bleibt ? 0 : preis, v1 - Konto(ich));
            v1 = Konto(ich); Tu(() => Ruf(geld, "ZeltMitPartner", ich)); if (!bleibt) P("Zelt mit Partner: nicht zweimal", 0, v1 - Konto(ich));
        });

        Versuch("FamilieNeu", () =>
        {
            int n = k.Bestand.Lebende.Select(p => p.Nummer).FirstOrDefault(x => x != ich && k.Beziehungen.Kinder(x) > 0);
            if (n == 0) { Console.WriteLine("info\tkeiner mit Kindern"); return; }
            var g = StandVon(k, n); Reich(n, 5000); Setze(g, "Wohnung", Enum.Parse(Art("Wohnung"), "Camping")); Setze(g, "Eigen", 0);
            var min = Ruf(R, "Mindestens", k.Beziehungen.Kinder(n));
            if (min.ToString() == "Camping") { Console.WriteLine($"info\t{k.Beziehungen.Kinder(n)} Kinder: Zelt reicht"); return; }
            int preis = (int)Ruf(R, "UmzugImOrt", Enum.Parse(Art("Wohnung"), "Camping"), (double)Ruf(R, "Lebenskosten", Land(k, geld, n), k.Heute.Year));
            int v = Konto(n); Tu(() => Ruf(geld, "FamilieNeu", n)); P("Kind da: Umzug aus dem Zelt einmal", preis, v - Konto(n)); P("Kind da: neue Wohnung groß genug", true, Convert.ToInt32(Feld(g, "Wohnung")) >= Convert.ToInt32(min));
            v = Konto(n); Tu(() => Ruf(geld, "FamilieNeu", n)); P("Kind da: nicht zweimal", 0, v - Konto(n));
        });

        Versuch("ZiehtKosten", () =>
        {
            var g = StandVon(k, a1); Reich(a1, 20000); Setze(g, "Eigen", 0); Setze(g, "Fahrzeug", Enum.Parse(Art("Fahrzeug"), "Keins"));
            var land = Land(k, geld, a1); int umzug = (int)Ruf(R, "Umzug", Feld(g, "Wohnung"), 1300.0, false, (double)Ruf(R, "Lebenskosten", land, k.Heute.Year));
            int koepfe = 1 + (k.Beziehungen.HatPartner(a1) ? 1 : 0) + k.Beziehungen.Kinder(a1);
            int v = Konto(a1); Tu(() => Ruf(geld, "ZiehtKosten", a1, g, land, land, 1000.0, 50)); P("Umzug 1000 km im Land: Möbel plus 50 M Fahrt je Kopf", umzug + 50 * koepfe, v - Konto(a1));
        });

        Versuch("Trinkgeld Träger (MarschVorbei)", () =>
        {
            var exp = Thema(k, "Expeditionen"); var typ = typeof(MountainMaster.Kern.Leiten.Marsch);
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 3 && x.Stand == Fahrtstand.Geplant);
            var m = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typ);
            foreach (var (name, wert) in new (string, object)[] { ("DoppelterLohn", 10), ("Lohn", 100), ("TagNr", 10) }) { var fi = typ.GetField(name, (System.Reflection.BindingFlags)60) ?? typ.GetField($"<{name}>k__BackingField", (System.Reflection.BindingFlags)60); if (fi is null) { Console.WriteLine($"info\tMarsch.{name} ist gerechnet, nicht setzbar"); return; } fi.SetValue(m, Convert.ChangeType(wert, fi.FieldType)); }
            var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in da) Reich(n, 1000);
            Tu(() => Ruf(exp, "MarschVorbei", f, m, 0.0)); int mehr = (int)Math.Round(10 * (100.0 / 20)); P($"Träger verlangen {mehr} mehr, {da.Length} Leute legen zusammen", da.Length * (int)Math.Ceiling(mehr / (double)da.Length), da.Sum(n => 1000 - Konto(n)));
        });

        Versuch("Reise", () =>
        {
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 2 && x.Stand == Fahrtstand.Geplant && !x.OhneHeimreise);
            var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in da) { Reich(n, 50000); Setze(StandVon(k, n), "Fahrzeug", Enum.Parse(Art("Fahrzeug"), "Keins")); }
            var soll = da.ToDictionary(n => n, n => (bool)Ruf(geld, "ReiseFrei", f.Nr, n) ? 0 : k.Zeit.Reise(n, f.Ziel, f.Abreise).Kosten);
            var erste = da.Take(3).Select(n => { var pl = Ruf(zeit, "Plan", n, f.Ziel, f.Abreise); var wo = ((System.Runtime.CompilerServices.ITuple)pl)[0]!; return $"{n}: Eigenes {Ruf(zeit, "Eigenes", n)}, Womit {wo}, Reise {k.Zeit.Reise(n, f.Ziel, f.Abreise).Kosten}"; }).ToArray(); Console.WriteLine("info\tReise vorher " + string.Join(" | ", erste));
            var alle = da.ToDictionary(n => n, n => Konto(n)); Ruf(zeit, "ReiseBeginnt", f); Console.WriteLine("info\tReise ohne Nachlauf bezahlt " + string.Join(",", da.Take(6).Select(n => alle[n] - Konto(n))));
            Console.WriteLine("info\tReise nachher " + string.Join(" | ", da.Take(3).Select(n => $"{n}: Reise {k.Zeit.Reise(n, f.Ziel, f.Abreise).Kosten}, ReiseFrei {Ruf(geld, "ReiseFrei", f.Nr, n)}")) + $"; Fahrt {f.Nr} {f.Art} {f.Ziel} OhneHeimreise {f.OhneHeimreise}");
            P($"Reise ohne Auto ({da.Length} Leute): jeder genau seinen Preis", string.Join(",", da.Select(n => soll[n])), string.Join(",", da.Select(n => 50000 - Konto(n))));
        });

        Versuch("Schutzgeld", () =>
        {
            var ziel = k.Regeln.Berge.Alle.Select(b => b.Id).FirstOrDefault(id => k.Zeit.Sicherheit(id, k.Heute).ToString() == "Schutzgeld");
            if (ziel is null) { Console.WriteLine("info\tkein Schutzgeldgebiet heute"); return; }
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 2 && x.Stand == Fahrtstand.Geplant && !x.Leute.Contains(ich));
            var alt = f.Ziel; Setze(f, "Ziel", ziel); var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in da) Reich(n, 1000);
            int preis = Convert.ToInt32(Prop2(Prop2(Feld(zeit, "Z"), "Gefahren"), "Schutzgeld"));
            Tu(() => k.Verteiler.Melde(new AmBergAngekommen(f))); P($"Schutzgeld {preis} je Person", string.Join(",", da.Select(_ => preis)), string.Join(",", da.Select(n => 1000 - Konto(n)))); Setze(f, "Ziel", alt);
        });

        Versuch("Dort bleiben", () =>
        {
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 2 && x.Stand == Fahrtstand.Geplant && !x.Leute.Contains(ich) && !x.OhneHeimreise);
            int n = f.Leute.Last(k.Bestand.Lebt); Reich(n, 100); Tu(() => k.Verteiler.Melde(new BleibtDort(f, n)));
            P("Bleibt dort: bezahlte Heimfahrt zurück", k.Zeit.Heimweg(n).Kosten, Konto(n) - 100);
        });

        Versuch("Versicherung", () =>
        {
            var f = k.Fahrten.Alle.First(x => x.Stand == Fahrtstand.Geplant && x.Art == Fahrtart.Expedition && x.Leute.Count > 1);
            int n = f.Leiter; var alt = f.Ziel;
            foreach (var ziel in k.Regeln.Berge.Alle.Select(b => b.Id))
            {
                var a = Ruf(geld, "Versicherung", n, ziel, 4, false, false, f.Abreise, false);
                if (Prop(a, "Nein").ToString() != "Keins" || (int)Prop(a, "ImMonat") < 1) continue;
                Setze(f, "Ziel", ziel); Reich(n, 100000); ((IList)Feld(StandVon(k, n), "Versichert")).Clear();
                int monate = Math.Max(1, (int)Math.Ceiling((f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / 30.4)), v = Konto(n); bool ja = false;
                Tu(() => ja = (bool)Ruf(geld, "Versichere", n, f.Nr, 4, false, false));
                P($"Versicherung {ziel}: {monate} Monate", monate * (int)Prop(a, "ImMonat"), v - Konto(n)); v = Konto(n);
                Tu(() => Ruf(geld, "Versichere", n, f.Nr, 4, false, false)); P("Versicherung: nicht doppelt", 0, v - Konto(n));
                ((IList)Feld(StandVon(k, n), "Versichert")).Clear(); Reich(n, monate * (int)Prop(a, "ImMonat") - 1); v = Konto(n); Tu(() => Ruf(geld, "Versichere", n, f.Nr, 4, false, false)); P("Versicherung 1 M zu wenig: nichts", 0, v - Konto(n));
                break;
            }
            Setze(f, "Ziel", alt);
        });

        Versuch("Medien zurück und geplatzt", () =>
        {
            var t = Art("Medienvertrag"); var z = Neu("Zuschuss"); Setze(z, "Rest", 300);
            var medien = (IDictionary)Feld(geld, "_medien")!;
            object M(int nr, string art, int privat) { var m = Neu("Medienvertrag"); Setze(m, "Nr", nr); Setze(m, "Wer", a1); Setze(m, "Vorschuss", 1000); Setze(m, "Privat", privat); Setze(m, "Art", Enum.Parse(Art("Medienvertragsart"), art)); medien[nr] = m; return m; }
            M(9001, "Frei", 0); Reich(a1, 1000); int v = Konto(a1); Tu(() => Ruf(geld, "MedienZurueck", 9001, z, false)); P("Buchvorschuss, Rest im Topf: geht an ihn", 300, Konto(a1) - v);
            M(9002, "NurFuerDieTour", 0); v = Konto(a1); Tu(() => Ruf(geld, "MedienZurueck", 9002, z, false)); P("Nur für die Tour: Rest bleibt beim Verlag", 0, Konto(a1) - v);
            M(9003, "Frei", 0); v = Konto(a1); Tu(() => Ruf(geld, "MedienZurueck", 9003, z, true)); P("Tour geplatzt: Rest geht nicht an ihn", 0, Konto(a1) - v);
            var g4 = M(9004, "Frei", 400); v = Konto(a1); Tu(() => Ruf(geld, "MedienGeplatzt", g4)); P("Geplatzt: privat Bekommenes zurück", 400, v - Konto(a1)); P("Geplatzt: Vertrag weg", false, medien.Contains(9004));
        });

        Versuch("Verkauf danach", () =>
        {
            var l = Feld(ruhm, "_name"); var idx = l.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1); var name = idx.GetValue(l, new object[] { a1 })!; Setze(name, "Ruhm", 5000); Setze(name, "Jahr", k.Heute.Year);
            var buch = Enum.Parse(Art("Medium"), "Buch"); var a = Ruf(geld, "BietetDanach", a1, 5000.0, buch, 1.0);
            if (a is null) { Console.WriteLine($"info\tkein Angebot, Ruhm {k.Ruhm.Ruhm(a1)}"); return; }
            int vor = (int)Prop(a, "Vorschuss"), v = Konto(a1); Tu(() => Ruf(geld, "VerkaufeDanach", a1, 77777, 5000.0, buch, 1.0)); P("Geschichte danach verkauft: Vorschuss einmal", vor, Konto(a1) - v);
            v = Konto(a1); Tu(() => Ruf(geld, "VerkaufeDanach", a1, 77777, 5000.0, buch, 1.0)); P("Dieselbe Geschichte zweimal: nichts", 0, Konto(a1) - v);
        });

        Versuch("Vortrag", () =>
        {
            ((IDictionary)Feld(ruhm, "_abende")).Remove(a1); Reich(a1, 0); var buchungen = new List<int>();
            for (int i = 0; i < 25; i++) { int v = Konto(a1); Tu(() => Ruf(ruhm, "Vortrag", a1, 0)); if (Konto(a1) != v) buchungen.Add(Konto(a1) - v); }
            var vm = Feld(ruhm, "V"); int hon = (int)Math.Round((double)Ruf(Prop2(vm, "G"), "Vortragshonorar", (double)Ruf(ruhm, "Erzaehlwert", a1, 0)));
            Console.WriteLine($"info\tVortrag: {buchungen.Count} bezahlte Abende, je {string.Join(",", buchungen.Distinct())}, Honorar nachgefragt {hon}");
            P("Vortrag: höchstens 20 bezahlte Abende im Monat", 20, buchungen.Count); P("Vortrag: je Abend das Honorar", hon, buchungen.FirstOrDefault());
        });

        Versuch("Werbung", () =>
        {
            FragtSeiten.Fragt = true; Reich(ich, 100); var vorher = k.Fragen.Offen.Count;
            Tu(() => k.Fragen.Stelle("ruhm/werbung", MountainMaster.Kern.TextRef.Von("karriere_ruhm.termin_lesungen", ("ziel", "x"), ("zahl", 1)), new[] { MountainMaster.Kern.TextRef.Von("karriere_ruhm.termin_lesungen", ("ziel", "x"), ("zahl", 1)), MountainMaster.Kern.TextRef.Von("karriere_ruhm.termin_lesungen", ("ziel", "y"), ("zahl", 2)) }, 0, 1, k.Heute.AddDays(10), zahl: 500));
            var q = k.Fragen.Offen.Last(x => x.Art == "ruhm/werbung"); Tu(() => k.Fragen.Beantworte(q.Nr, 0)); P("Werbung angenommen: Geld einmal", 600, Konto(ich)); Tu(() => k.Fragen.Beantworte(q.Nr, 0)); P("Werbung zweimal beantwortet: nicht doppelt", 600, Konto(ich)); FragtSeiten.Fragt = false;
        });

        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }

    private static string Land(MountainMaster.Kern.Karriere.Karrierewelt k, object geld, int wer) => (string)Ruf(geld, "Land", wer);
}
