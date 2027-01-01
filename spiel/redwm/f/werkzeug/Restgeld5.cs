using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restgeld5(int saat)
    {
        FragtSeiten.Fragt = true;
        var w = Welt.Neu(saat, 250); w.K.Weiter(400); FragtSeiten.Fragt = false;
        var k = w.K; int ich = w.Ich; int ok = 0, nein = 0;
        var geld = Thema(k, "Geld"); var bez = Thema(k, "Beziehungen"); var R = Feld(geld, "R");
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        void Reich(int n, int m) => Setze(StandVon(k, n), "Stand", m);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x.InnerException ?? x; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace}"); } }

        Versuch("Partnergeld", () =>
        {
            var le = Feld(bez, "_leben"); var idx = le.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1);
            var e = idx.GetValue(le, new object[] { ich })!; var verw = k.Bestand.Lebende.Select(p => p.Nummer).First(n => n != ich && k.Bestand.Alter(n) is > 22 and < 45 && !k.Beziehungen.HatPartner(n)); Setze(k.Bestand[verw], "Art", MountainMaster.Kern.Karriere.Personenart.Angehoeriger); Setze(StandVon(k, verw), "Beruf", "TEACHER"); Setze(e, "Partner", verw); Setze(e, "Stand", Enum.Parse(Art("Familienstand"), "Verheiratet")); Setze(e, "WohntMit", true); Setze(e, "Beruf", "TEACHER");
            var p = k.Beziehungen.Partnerarbeit(ich);
            if (p is null || p.Anteil <= 0) { Console.WriteLine($"info\tPartnerarbeit {p?.Beruf} {p?.Anteil}"); return; }
            var g = StandVon(k, ich); Reich(ich, 100000); int vor = k.Geld.Buchungen(ich).Count; Ruf(geld, "SpielerKosten", ich, g, k.Heute.Year, k.Heute.Month);
            var ein = k.Geld.Buchungen(ich).Skip(vor).Where(b => b.Was == "Familie" && b.Betrag > 0).Sum(b => b.Betrag);
            int soll = (int)Math.Round((double)Ruf(R, "Durchschnittslohn", p.Beruf, (string)Ruf(geld, "Land", ich), k.Heute.Year, 0.0) * p.Anteil);
            P($"Partnerlohn {p.Beruf} Anteil {p.Anteil}: einmal im Monat", soll, ein);
        });

        Versuch("Tantieme", () =>
        {
            int vor = k.Geld.Buchungen(ich).Count; Ruf(Feld(k, "Vormerkliste"), "Merke", k.Heute.AddDays(1), "geld/tantieme", ich, 1234L, "Buch", false); k.Weiter(3);
            var t = k.Geld.Buchungen(ich).Skip(vor).Where(b => b.Was == "Buch").ToList(); P("Tantieme am Fälligkeitstag: einmal 1234", "1:1234", $"{t.Count}:{t.Sum(b => b.Betrag)}");
        });

        Versuch("Filmtage", () =>
        {
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 3);
            var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); int kam = da.First(n => n != f.Leiter), andere = da.Last(n => n != f.Leiter);
            Setze(StandVon(k, kam), "Beruf", MountainMaster.Kern.Karriere.Geld.Berufe.Kamera); Setze(StandVon(k, f.Leiter), "Beruf", MountainMaster.Kern.Karriere.Geld.Berufe.Kamera);
            var ab = f.Abreise; Setze(f, "Abreise", k.Heute.AddDays(-30));
            var medien = (IDictionary)Feld(geld, "_medien"); var m = Neu("Medienvertrag"); Setze(m, "Nr", 9100); Setze(m, "Wer", f.Leiter); Setze(m, "Fahrt", f.Nr); Setze(m, "Was", Enum.Parse(Art("Medium"), "Film")); medien[9100] = m;
            foreach (var n in da) Reich(n, 0); var v = da.ToDictionary(n => n, n => k.Geld.Konto(n)); Ruf(geld, "Filmtage", f);
            P("Filmtage 30 Tage: Kameramann 1500", 1500, k.Geld.Konto(kam) - v[kam]); P("Filmtage: Leiter nichts", 0, k.Geld.Konto(f.Leiter) - v[f.Leiter]); P("Filmtage: andere nichts", andere == kam ? 1500 : 0, k.Geld.Konto(andere) - v[andere]);
            medien.Remove(9100); Setze(f, "Abreise", ab);
        });

        Versuch("Schutzgeld", () =>
        {
            var orte = k.Regeln.Berge.Alle.Select(b => b.Id).ToList(); DateOnly? wann = null; string? ziel = null;
            for (var t = k.Heute; t.Year < 2000 && wann is null; t = t.AddMonths(3)) { ziel = orte.FirstOrDefault(id => k.Zeit.Sicherheit(id, t).ToString() == "Schutzgeld"); if (ziel is not null) wann = t; }
            if (wann is null) { Console.WriteLine("info\tSchutzgeld kommt bis 2000 nirgends vor"); return; }
            Console.WriteLine($"info\tSchutzgeld ab {wann} in {ziel}");
            while (k.Heute < wann.Value) k.Weiter(Math.Min(400, wann.Value.DayNumber - k.Heute.DayNumber));
            var zeit = Thema(k, "Zeit"); Console.WriteLine($"info\theute {k.Heute}, Sicherheit {k.Zeit.Sicherheit(ziel!, k.Heute)}");
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 2 && !x.Leute.Contains(k.Spieler)); var alt = f.Ziel; Setze(f, "Ziel", ziel!); var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in da) Reich(n, 100000);
            int preis = Convert.ToInt32(Prop2(Prop2(Feld(zeit, "Z"), "Gefahren"), "Schutzgeld")); var v = da.ToDictionary(n => n, n => k.Geld.Konto(n));
            k.Verteiler.Schritt(() => k.Verteiler.Melde(new AmBergAngekommen(f))); P($"Schutzgeld {preis} je Person", string.Join(",", da.Select(_ => preis)), string.Join(",", da.Select(n => v[n] - k.Geld.Konto(n)))); Setze(f, "Ziel", alt);
        });

        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
