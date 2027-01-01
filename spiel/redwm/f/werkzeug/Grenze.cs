using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Grenze(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string tor, string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{tor}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        void SF(object o, string n, object v) { var f = o.GetType().GetField(n, F)!; f.SetValue(o, f.FieldType.IsEnum ? Enum.Parse(f.FieldType, v.ToString()!) : v is null ? null : Convert.ChangeType(v, Nullable.GetUnderlyingType(f.FieldType) ?? f.FieldType)); }
        FragtSeiten.Fragt = true; var w = Welt.Neu(saat, 300); w.K.Weiter(300); FragtSeiten.Fragt = false; var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var bez = Thema(k, "Beziehungen");
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        void Reich(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); }
        void Alt(int n, int jahre, int tageDazu) => Setze(k.Bestand[n].Kletterer, "Geburtstag", k.Heute.AddYears(-jahre).AddDays(-tageDazu));
        var freie = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 22 and < 40 && k.Leute.KannKlettern(x) && !k.Fahrten.Von(x).Any() && !k.Beziehungen.HatPartner(x) && k.Beziehungen.Kinder(x) == 0).Take(40).ToList();
        foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));

        Versuch("Zahle", () =>
        {
            int n = freie[0]; Reich(n, 500);
            P("Zahle", "501 von 500", false, k.Geld.Zahle(n, 501, Zahlgrund.Sonstiges));
            P("Zahle", "500 von 500 (das Letzte)", "True 0", $"{k.Geld.Zahle(n, 500, Zahlgrund.Sonstiges)} {k.Geld.Konto(n)}");
            P("Zahle", "1 von 0", false, k.Geld.Zahle(n, 1, Zahlgrund.Sonstiges));
            P("Zahle", "0 von 0", true, k.Geld.Zahle(n, 0, Zahlgrund.Sonstiges));
            Reich(n, -10); P("Zahle", "0 bei Schulden", true, k.Geld.Zahle(n, 0, Zahlgrund.Sonstiges));
        });

        Versuch("Miete", () =>
        {
            int n = freie[1]; var g = StandVon(k, n); Setze(g, "Wohnung", Wohnung.Klein); Setze(g, "Eigen", 0);
            int kosten = (int)Rufe(R, "UmzugImOrt", Wohnung.Klein, (double)Rufe(R, "Lebenskosten", (string)Rufe(geld, "Land", n), k.Heute.Year)!)!;
            Reich(n, kosten - 1); P("MieteWohnung", $"Konto 1 unter {kosten}", false, k.Geld.MieteWohnung(n, Wohnung.Gross));
            Reich(n, kosten); P("MieteWohnung", "Konto genau", "True 0", $"{k.Geld.MieteWohnung(n, Wohnung.Gross)} {k.Geld.Konto(n)}");
            Reich(n, 100000); P("MieteWohnung", "dieselbe noch einmal", false, k.Geld.MieteWohnung(n, Wohnung.Gross));
        });

        Versuch("Kauf", () =>
        {
            int treffer = 0;
            foreach (var n in freie.Skip(2))
            {
                var g = StandVon(k, n); Reich(n, 10_000_000); if (k.Geld.KannKaufen(n) is not { } wo) continue;
                int preis = (int)Rufe(geld, "Preis", n, wo)!; int um = (int)Rufe(R, "UmzugImOrt", (Wohnung)Feld(g, "Wohnung"), (double)Rufe(R, "Lebenskosten", (string)Rufe(geld, "Land", n), k.Heute.Year)!)!;
                Reich(n, preis + um - 1); P("KaufeWohnung", $"ohne Kredit, 1 unter {preis + um}", false, k.Geld.KaufeWohnung(n, wo, 0));
                P("KaufeWohnung", "Kredit -1", false, k.Geld.KaufeWohnung(n, wo, -1));
                double hoch = preis * ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("kredit").GetProperty("kauf_hoechstens").GetDouble();
                Reich(n, 10_000_000); P("KaufeWohnung", "Kredit über dem Höchstsatz", false, k.Geld.KaufeWohnung(n, wo, (int)hoch + 1));
                Reich(n, preis + um); P("KaufeWohnung", "genau genug", "True 0", $"{k.Geld.KaufeWohnung(n, wo, 0)} {k.Geld.Konto(n)}");
                if (++treffer == 1) break;
            }
            if (treffer == 0) Console.WriteLine("info\tniemand kann kaufen");
        });

        Versuch("Zusammen wegfahren", () =>
        {
            int er = freie[10]; var l = Prop(bez, "Ich"); SF(l, "Partner", er); SF(l, "Stand", "Zusammen"); var z = Feld(bez, "Z"); SF(z, "UrlaubBis", 0); Reich(ich, 1_000_000);
            var von = k.Heute.AddDays(200);
            P("FahrtZusammenWeg", "0 Tage", false, k.Beziehungen.FahrtZusammenWeg(von, 0));
            P("FahrtZusammenWeg", "Beginn gestern", false, k.Beziehungen.FahrtZusammenWeg(k.Heute.AddDays(-1), 2));
            int v = k.Geld.Konto(ich); bool ja = false; k.Verteiler.Schritt(() => ja = k.Beziehungen.FahrtZusammenWeg(von, 1)); int preis = v - k.Geld.Konto(ich);
            P("FahrtZusammenWeg", "1 Tag", true, ja);
            if (ja && preis > 0) { SF(z, "UrlaubBis", 0); var v2 = von.AddDays(30); Reich(ich, preis - 1); bool a = false; k.Verteiler.Schritt(() => a = k.Beziehungen.FahrtZusammenWeg(v2, 1)); P("FahrtZusammenWeg", $"Konto 1 unter {preis}", false, a); Reich(ich, preis); k.Verteiler.Schritt(() => a = k.Beziehungen.FahrtZusammenWeg(v2, 1)); P("FahrtZusammenWeg", "Konto genau", "True 0", $"{a} {k.Geld.Konto(ich)}"); }
        });

        Versuch("Treffen mit 17 und 18", () =>
        {
            var l = Prop(bez, "Ich"); SF(l, "Stand", "Allein"); SF(l, "Partner", 0); var z = Feld(bez, "Z"); SF(z, "Schwarm", 0);
            int wen = freie[11]; Alt(wen, 18, -1); var a = k.Beziehungen.FragtNachTreffen(wen).ToString(); P("FragtNachTreffen", "andere Person 17 Jahre und 364 Tage", "GehtNicht", a!);
        });

        Versuch("Klettern ab 14", () =>
        {
            int n = freie[12]; Alt(n, 14, -1); P("KannKlettern", "13 Jahre und 364 Tage", false, k.Leute.KannKlettern(n)); Alt(n, 14, 0); P("KannKlettern", "genau 14", true, k.Leute.KannKlettern(n)); Alt(n, 30, 0);
        });

        Versuch("Bank", () =>
        {
            var g = StandVon(k, ich); Setze(g, "RatenSeit", null!); P("FragtBank", "Betrag 0", false, k.Geld.FragtBank(0, 5)); P("FragtBank", "Betrag -5", false, k.Geld.FragtBank(-5, 5));
            var alt = k.Bestand[ich].Kletterer.Geburtstag; Alt(ich, 18, -1); P("FragtBank", "17 Jahre 364 Tage", false, k.Geld.FragtBank(10, 5)); P("NimmKredit", "17 Jahre 364 Tage", false, k.Geld.NimmKredit(ich, 10, 5));
            P("KannKaufen", "17 Jahre 364 Tage", true, k.Geld.KannKaufen(ich) is null); Setze(k.Bestand[ich].Kletterer, "Geburtstag", alt);
        });

        Versuch("Nimm frei", () =>
        {
            int n = freie[13]; var von = k.Heute.AddDays(100);
            P("NimmFrei", "Ende vor Anfang", false, k.Geld.NimmFrei(n, von, von.AddDays(-1)));
        });

        Versuch("Teilzeit zwölf Monate", () =>
        {
            var beruf = Art("Berufe");
            var alle = new[] { "Ski", "Wald", "Bau", "Taxi", "Kneipe", "Laden", "Post", "Fabrik" };
            var teil = beruf.GetFields(F).Where(f => f.IsLiteral || f.IsStatic).Select(f => f.GetValue(null) as string).Where(s => s is not null && (int)beruf.GetMethod("Teilzeittage", F)!.Invoke(null, new object[] { s! })! > 0).ToList();
            int gepr = 0;
            foreach (var n in freie.Skip(14))
            {
                var darf = teil.Where(s => (Berufshindernis)Rufe(geld, "DarfBeruf", n, s!)! == Berufshindernis.Keins).Take(2).ToList(); if (darf.Count < 2) continue; var g = StandVon(k, n);
                Setze(g, "Beruf", darf[0]!); Setze(g, "BerufSeit", k.Heute.AddMonths(-12).AddDays(1)); P("WechsleBeruf", "Teilzeit nach 12 Monaten minus 1 Tag", false, k.Geld.WechsleBeruf(n, darf[1]!));
                Setze(g, "BerufSeit", k.Heute.AddMonths(-12)); P("WechsleBeruf", "Teilzeit nach genau 12 Monaten", true, k.Geld.WechsleBeruf(n, darf[1]!)); gepr++; break;
            }
            if (gepr == 0) Console.WriteLine($"info\tkeine zwei Teilzeitberufe gefunden ({teil.Count})");
        });

        Versuch("Fahrten berühren sich", () =>
        {
            int n = freie[20]; var ziel = k.Regeln.Berge.Alle.Where(b => b.Hoehe < 4500).Select(b => b.Id).Take(300).ToList();
            Fahrt? a = null; foreach (var z in ziel) { a = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, z, "", n, new[] { n }, k.Heute.AddDays(100 + 7 * z.Length % 90), 5)).Fahrt; if (a is not null) break; }
            if (a is null) { Console.WriteLine("info\tkeine Tour planbar"); return; }
            var von = (DateOnly)Feld(a, "Abreise"); var bis = (DateOnly)Feld(a, "Rueckkehr");
            P("Fahrten.Frei", "endet am Tag der Abreise", true, k.Fahrten.Frei(n, von.AddDays(-3), von));
            P("Fahrten.Frei", "reicht einen Tag hinein", false, k.Fahrten.Frei(n, von.AddDays(-3), von.AddDays(1)));
            P("Fahrten.Frei", "beginnt am Tag der Rückkehr", true, k.Fahrten.Frei(n, bis, bis.AddDays(3)));
            P("Fahrten.Frei", "beginnt einen Tag vorher", false, k.Fahrten.Frei(n, bis.AddDays(-1), bis.AddDays(3)));
        });

        Versuch("Antwortnummern", () =>
        {
            FragtSeiten.Fragt = true; for (int i = 0; i < 800 && !k.Fragen.Offen.Any(); i++) k.Weiter(3); FragtSeiten.Fragt = false;
            if (!k.Fragen.Offen.Any()) { Console.WriteLine("info\tkeine Frage offen"); return; }
            var f = k.Fragen.Offen.First(); string Werf(int wahl) { try { k.Fragen.Beantworte(f.Nr, wahl); return "angenommen"; } catch (ArgumentException) { return "abgewiesen"; } }
            P("Beantworte", "Wahl -1", "abgewiesen", Werf(-1)); P("Beantworte", $"Wahl {f.Antworten.Count} (eins zu weit)", "abgewiesen", Werf(f.Antworten.Count)); P("Beantworte", "letzte Antwort", "angenommen", Werf(f.Antworten.Count - 1));
        });

        Versuch("Routenname", () =>
        {
            var ruhm = Thema(k, "Ruhm"); var z = "OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES"; var route = k.Kern.Karrierewelt.Fern.Routen(z).First().Id;
            bool darf = (bool)Rufe(ruhm, "DarfBenennen", z, route)!; Console.WriteLine($"info\tdarf benennen: {darf}");
            P("NenneRoute", "leerer Name", false, Rufe(ruhm, "NenneRoute", z, route, "")!);
            P("NenneRoute", "nur Leerzeichen", false, Rufe(ruhm, "NenneRoute", z, route, "   ")!);
            P("NenneRoute", "61 Zeichen", false, Rufe(ruhm, "NenneRoute", z, route, new string('a', 61))!);
            if (darf) P("NenneRoute", "60 Zeichen", true, Rufe(ruhm, "NenneRoute", z, route, new string('a', 60))!);
        });

        Versuch("Dazugeben genau", () =>
        {
            var kassen = (IDictionary)Feld(geld, "_kassen")!; Fahrt? f = null; for (int i = 0; i < 300 && (f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && kassen.Contains(x.Nr) && !(bool)Feld(kassen[x.Nr]!, "Bezahlt")! && !x.Leute.Contains(ich))) is null; i++) k.Weiter(5); if (f is null) { Console.WriteLine("info\tkeine unbezahlte Fahrt"); return; }
            int n = freie[21]; Reich(n, 300); P("GibtDazu", "genau alles (300)", "True 0", $"{k.Geld.GibtDazu(f.Nr, n, 300)} {k.Geld.Konto(n)}"); P("GibtDazu", "1 bei 0", false, k.Geld.GibtDazu(f.Nr, n, 1));
        });
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
