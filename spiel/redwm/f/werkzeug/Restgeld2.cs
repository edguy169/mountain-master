using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restgeld2(int saat)
    {
        FragtSeiten.Fragt = true;
        var w = Welt.Neu(saat, 250); w.K.Weiter(400); FragtSeiten.Fragt = false;
        var k = w.K; int ich = w.Ich; int ok = 0, nein = 0;
        var geld = Thema(k, "Geld"); var bez = Thema(k, "Beziehungen");
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        void Reich(int n, int m) => Setze(StandVon(k, n), "Stand", m);
        int Konto(int n) => k.Geld.Konto(n);
        void Tu(Action a) { try { k.Verteiler.Schritt(a); } catch (Exception x) { Console.WriteLine($"FEHLER\t{(x.InnerException ?? x).GetType().Name}: {(x.InnerException ?? x).Message}"); } }
        var l = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich && k.Bestand.Alter(n) is > 22 and < 45 && !k.Beziehungen.HatPartner(n)).Take(12).ToArray();

        // 1. Monat des Spielers: Anzeige gegen Buchung, mit Partner, der ein eigenes Konto hat (ein Kletterer aus der Welt)
        void Monat(string fall)
        {
            var g = StandVon(k, ich); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "RatenOffen", 0); Setze(g, "Eigen", 0); Setze(g, "Wohnung", Enum.Parse(Art("Wohnung"), "Klein")); Reich(ich, 900000);
            ((IList)Feld(g, "Unterwegs")).Clear();
            var h = k.Geld.Haushalt(ich); int vorher = k.Geld.Buchungen(ich).Count; Tu(() => Ruf(geld, "SpielerKosten", ich, StandVon(k, ich), k.Heute.Year, k.Heute.Month));
            var neu = k.Geld.Buchungen(ich).Skip(vorher).ToList(); Console.WriteLine("info\tBuchungen: " + string.Join(", ", neu.Select(b => $"{b.Was} {b.Betrag}"))); int S(string was) => -neu.Where(b => b.Was == was).Sum(b => b.Betrag);
            Console.WriteLine($"info\t{fall}: angezeigt Wohnen {h.Wohnkosten}, Leben {h.Leben}; gebucht Wohnen {S("Wohnen")}, Essen {S("Essen")}, Familie {S("Familie")}, Partnergeld {-S("Familie") * 0 + neu.Where(b => b.Was == "Familie" && b.Betrag > 0).Sum(b => b.Betrag)}");
            P($"{fall}: Wohnen gebucht wie angezeigt", h.Wohnkosten, S("Wohnen"));
            P($"{fall}: Essen und Familie gebucht wie angezeigtes Leben (±2)", true, Math.Abs(h.Leben - (S("Essen") + Math.Max(0, S("Familie")))) <= 2);
        }
        Monat("allein");
        int p1 = l[0];
        {
            var le = Feld(bez, "_leben"); var idx = le.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1);
            foreach (var (u, v) in new[] { (ich, p1), (p1, ich) }) { var e = idx.GetValue(le, new object[] { u })!; Setze(e, "Partner", v); Setze(e, "Stand", Enum.Parse(Art("Familienstand"), "Verheiratet")); Setze(e, "WohntMit", true); }
        }
        Console.WriteLine($"info\tPartner {p1}: Art {k.Bestand.Finde(p1)!.Art}, KontoBei {k.Beziehungen.KontoBei(p1)}, HatPartner {k.Beziehungen.HatPartner(ich)}");
        Monat("mit Partner, getrennte Konten");

        // 2. Zusammen wegfahren
        {
            Reich(ich, 100000); Setze(Feld(bez, "Z"), "UrlaubBis", 0);
            var von = k.Heute.AddDays(200); int v = Konto(ich); bool ja = false; Tu(() => ja = (bool)Ruf(bez, "FahrtZusammenWeg", von, 10, true, ""));
            var regel = Prop2(Prop2(bez, "D"), "Urlaub"); double jeTag = Convert.ToDouble(Prop2(regel, "Item3")), kind = Convert.ToDouble(Prop2(regel, "Item4"));
            if (ja) { P("Zusammen weg, 10 Tage: Preis", (int)Math.Round(10 * jeTag * (2 + k.Beziehungen.Kinder(ich) * kind)), v - Konto(ich)); v = Konto(ich); Tu(() => Ruf(bez, "FahrtZusammenWeg", von, 10, true, "")); P("Zusammen weg, dieselbe Zeit noch einmal", 0, v - Konto(ich)); }
            else Console.WriteLine("info\tZusammen weg ging nicht");
        }

        // 3. Bezahlter Mitfahrer: wer bezahlt ihn, was bei Absage, was wenn er ausfällt
        var kassen = (IDictionary)Feld(geld, "_kassen")!;
        var kandidaten = k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition && f.Leute.Count >= 3 && kassen.Contains(f.Nr) && !(bool)Feld(kassen[f.Nr]!, "Bezahlt") ).ToList();
        Console.WriteLine($"info\tunbezahlte Expeditionen mit 3+: {kandidaten.Count}");
        int nrf = 0;
        foreach (var fall in new[] { "Absage ohne Mitfahrerlohn", "Absage mit Mitfahrerlohn", "Mitfahrer fällt aus, Fahrt findet statt", "Mitfahrer bleibt dabei, Fahrt findet statt" })
        {
            var w2 = Welt.Neu(saat, 250); FragtSeiten.Fragt = true; w2.K.Weiter(400); FragtSeiten.Fragt = false;
            var k2 = w2.K; var geld2 = Thema(k2, "Geld"); var ka = (IDictionary)Feld(geld2, "_kassen")!;
            var f = k2.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && x.Art == Fahrtart.Expedition && x.Leute.Count >= 3 && !x.Leute.Contains(w2.Ich) && !x.Leute.Any(n => (bool)Ruf(geld2, "ImKader", n)) && Ruf(Feld(k2, "Leute"), "Startexpedition", x.Nr) is null && ka.Contains(x.Nr) && !(bool)Feld(ka[x.Nr]!, "Bezahlt"));
            if (f is null) { Console.WriteLine("info\tkeine passende Expedition"); break; }
            var kasse = ka[f.Nr]!; var beitrag = (IDictionary)Feld(kasse, "Beitrag")!; beitrag.Clear(); ((IList)Feld(kasse, "Topf")!).Clear(); Thema(k2, "Geld");
            var leute = f.Leute.ToArray(); var pro = leute.Last(n => n != f.Leiter);
            var tup = typeof(ValueTuple<,>).MakeGenericType(Art("Beitragsart"), typeof(int));
            if (fall != "Absage ohne Mitfahrerlohn") beitrag[pro] = Activator.CreateInstance(tup, Enum.Parse(Art("Beitragsart"), "Pro"), 3000);
            foreach (var n in leute) { Setze(StandVon(k2, n), "Stand", 100000); ((IList)Feld(StandVon(k2, n), "Frei")).Clear(); }
            var vorher = leute.ToDictionary(n => n, n => k2.Geld.Konto(n));
            k2.Verteiler.Schritt(() => Ruf(geld2, "MussStehen", f, false));
            var gezahlt = leute.ToDictionary(n => n, n => vorher[n] - k2.Geld.Konto(n));
            if (fall.StartsWith("Absage")) k2.Verteiler.Schritt(() => k2.Fahrten.SageAb(f, Platzgrund.Wetter));
            else { if (!fall.Contains("bleibt")) k2.Verteiler.Schritt(() => k2.Fahrten.Heraus(f, pro, Ausfallgrund.Abgesagt)); k2.Verteiler.Schritt(() => k2.Verteiler.Melde(new FahrtVorbei(f))); }
            var verlust = leute.ToDictionary(n => n, n => vorher[n] - k2.Geld.Konto(n));
            Console.WriteLine($"info\t{fall}: Fahrt {f.Nr} {f.Ziel}, Mitfahrer {pro}; zuerst gezahlt {string.Join(" ", leute.Select(n => $"{n}:{gezahlt[n]}"))}; am Ende fehlt {string.Join(" ", leute.Select(n => $"{n}:{verlust[n]}"))}; Summe weg {verlust.Values.Sum()}");
        }
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
