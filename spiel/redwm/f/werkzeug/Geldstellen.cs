using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Jede Geldstelle einzeln: Zustand setzen, Aktion rufen, Kontounterschied gegen die angezeigte Zahl rechnen.</summary>
    public static void Geldstellen(int saat)
    {
        var w = Welt.Neu(saat, 200);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365 * 2);
        while (w.K.Heute.Month != 2) w.K.Weiter(1);
        var geld = Thema(w.K, "Geld");
        int ich = w.Ich, ok = 0, nein = 0;
        var k = w.K;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        object St(int wer) => StandVon(k, wer);
        void Reich(int wer, int m) { var g = St(wer); Setze(g, "Stand", m); Setze(g, "Seit", k.Heute); Setze(g, "Summe", 0); }
        int KontoVon(int wer) => k.Geld.Konto(wer);
        int Delta(int wer, Action a) { int v = KontoVon(wer); a(); return KontoVon(wer) - v; }
        int Preis(int wer) => 0;
        int umz(int wer) => (int)Ruf(Feld(geld, "R"), "UmzugImOrt", Feld(St(wer), "Wohnung"), k.Geld.Lebenskosten((string)Ruf(geld, "Land", wer), k.Heute.Year));
        var nutzer = new[] { ich, k.Bestand.Lebende.Select(p => p.Nummer).First(n => n != ich && k.Bestand.Alter(n) is > 22 and < 45) };
        foreach (int n in nutzer)
        {
            string wer = n == ich ? "Spieler" : "anderer";
            var g = St(n);
            void Leer() { Setze(g, "Eigen", 0); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null); Setze(g, "Fahrzeug", Enum.Parse(Art("Fahrzeug"), "Keins")); }
            Leer(); Reich(n, 500000);
            // Mieten
            var andere = ((Enum)Feld(g, "Wohnung")).ToString() == "Gross" ? "Klein" : "Gross";
            int soll = umz(n);
            bool b = false;
            P($"MieteWohnung {wer}", -soll, Delta(n, () => b = k.Geld.MieteWohnung(n, (dynamic)Enum.Parse(Art("Wohnung"), andere))));
            Reich(n, soll - 1); var vorW = Feld(g, "Wohnung").ToString();
            P($"MieteWohnung {wer} ohne Geld bleibt alles", (0, vorW), (Delta(n, () => k.Geld.MieteWohnung(n, (dynamic)Enum.Parse(Art("Wohnung"), andere == "Gross" ? "Klein" : "Gross"))), Feld(g, "Wohnung").ToString()));
            // Kaufen
            Reich(n, 500000);
            var wo = (dynamic)Enum.Parse(Art("Wohnung"), "Gross");
            int preis = k.Geld.Kaufpreis(n, wo), kredit = k.Geld.Kaufkredit(n, wo); soll = umz(n);
            int d = Delta(n, () => b = k.Geld.KaufeWohnung(n, wo, kredit));
            P($"KaufeWohnung {wer} (Preis {preis}, Kredit {kredit}) gekauft", true, b);
            if (!b) Console.WriteLine($"info\tnicht gekauft: Wohnung {Feld(g, "Wohnung")} Eigen {Feld(g, "Eigen")} RatenSeit {Feld(g, "RatenSeit")} Konto {k.Geld.Konto(n)} Umzug {soll} Kinder {k.Beziehungen.Kinder(n)} Alter {k.Bestand.Alter(n)} Beruf {k.Geld.Beruf(n)} Kredit jetzt {k.Geld.Kaufkredit(n, wo)}");
            if (b)
            {
                P($"KaufeWohnung {wer} Konto", kredit - preis - soll, d);
                P($"KaufeWohnung {wer} Restschuld angezeigt", kredit, k.Geld.Haushalt(n).Kreditrest);
                int rest = k.Geld.Haushalt(n).Kreditrest;
                P($"VerkaufeWohnung {wer}", (int)Math.Round(preis * 0.95 - rest), Delta(n, () => k.Geld.VerkaufeWohnung(n)));
                P($"VerkaufeWohnung {wer} Kredit weg", 0, k.Geld.Haushalt(n).Kreditrest);
                P($"VerkaufeWohnung {wer} zweites Mal nichts", 0, Delta(n, () => k.Geld.VerkaufeWohnung(n)));
            }
            // Fahrzeug
            Leer(); Reich(n, 500000);
            var auto = (dynamic)Enum.Parse(Art("Fahrzeug"), "KleinesAuto");
            int ap = -Delta(n, () => k.Geld.KaufeFahrzeug(n, auto));
            int apsoll = (int)Ruf(Feld(geld, "R"), "Fahrzeugpreis", (object)auto);
            P($"KaufeFahrzeug {wer}", apsoll, ap);
            P($"KaufeFahrzeug {wer} zweites nicht", 0, Delta(n, () => k.Geld.KaufeFahrzeug(n, auto)));
            P($"VerkaufeFahrzeug {wer}", (int)Math.Round(apsoll * (double)Feld(Feld(geld, "R"), "FahrzeugVerkauf")), Delta(n, () => k.Geld.VerkaufeFahrzeug(n)));
            P($"VerkaufeFahrzeug {wer} zweites Mal nichts", 0, Delta(n, () => k.Geld.VerkaufeFahrzeug(n)));
            Reich(n, apsoll - 1); P($"KaufeFahrzeug {wer} 1 M zu wenig", 0, Delta(n, () => k.Geld.KaufeFahrzeug(n, auto)));
            Reich(n, apsoll); P($"KaufeFahrzeug {wer} genau genug", -apsoll, Delta(n, () => k.Geld.KaufeFahrzeug(n, auto)));
            // Ausrüstung
            Leer(); Reich(n, 500000);
            var angebot = k.Geld.Markt(n).FirstOrDefault();
            if (angebot is not null)
            {
                var sachen = (IList)Feld(g, "Sachen"); sachen.Clear();
                P($"Kaufe {wer} {angebot.Modell}", -angebot.Zusammen, Delta(n, () => k.Geld.Kaufe(n, angebot)));
                P($"Kaufe {wer} Stück da", 1, sachen.Count);
                int nach = Delta(n, () => k.Geld.Kaufe(n, angebot, true));
                P($"Kaufe {wer} mit Eintausch (Stücke danach)", 1, sachen.Count);
                int wert = (int)Ruf(geld, "Verkaufswert", sachen[0]);
                P($"Kaufe {wer} mit Eintausch Konto (Verkauf minus Preis)", wert - angebot.Zusammen, nach);
                P($"Verkaufe {wer}", wert, Delta(n, () => k.Geld.Verkaufe(n, angebot.Teil)));
                P($"Verkaufe {wer} zweites Mal nichts", 0, Delta(n, () => k.Geld.Verkaufe(n, angebot.Teil)));
                Reich(n, angebot.Zusammen - 1); P($"Kaufe {wer} 1 M zu wenig", 0, Delta(n, () => k.Geld.Kaufe(n, angebot)));
                Reich(n, angebot.Zusammen); P($"Kaufe {wer} genau genug", -angebot.Zusammen, Delta(n, () => k.Geld.Kaufe(n, angebot)));
            }
            // Kredit
            Leer(); Reich(n, 1000);
            var a5 = k.Geld.Kreditrahmen(n).FirstOrDefault(x => x.Jahre == 5);
            if (a5 is not null && a5.Hoechstens > 0)
            {
                int hoch = a5.Hoechstens;
                P($"NimmKredit {wer} 1 über dem Rahmen", 0, Delta(n, () => k.Geld.NimmKredit(n, hoch + 1, 5)));
                P($"NimmKredit {wer} 0", 0, Delta(n, () => k.Geld.NimmKredit(n, 0, 5)));
                P($"NimmKredit {wer} genau Rahmen {hoch}", hoch, Delta(n, () => k.Geld.NimmKredit(n, hoch, 5)));
                P($"NimmKredit {wer} Restschuld", hoch, k.Geld.Haushalt(n).Kreditrest);
            }
            else Console.WriteLine($"ohne\tNimmKredit {wer}: kein Rahmen");
            // Alpenverein
            Leer(); Reich(n, 5000); Setze(g, "Alpenverein", false); Setze(g, "VereinBezahlt", 0);
            int beitrag = -Delta(n, () => k.Geld.SetzeAlpenverein(n, true));
            P($"Alpenverein {wer} Beitritt", n == ich ? 1 : 0, beitrag > 0 ? 1 : 0);
            P($"Alpenverein {wer} raus und wieder rein im selben Jahr", 0, Delta(n, () => { k.Geld.SetzeAlpenverein(n, false); k.Geld.SetzeAlpenverein(n, true); }));
        }
        // Alpenverein: im Dezember bezahlt, im selben Dezember aus und wieder ein
        {
            var g = St(ich); Reich(ich, 900000); Setze(g, "Alpenverein", true); Setze(g, "VereinBezahlt", 0);
            while (k.Heute.Month != 11) k.Weiter(1); var s0 = k.Heute; while (k.Heute.Month != 12) k.Weiter(1);
            int dez = -k.Geld.Buchungen(ich).Where(b => b.Tag > s0 && b.Was == "Versicherung").Sum(b => b.Betrag);
            int nochmal = -Delta(ich, () => { k.Geld.SetzeAlpenverein(ich, false); k.Geld.SetzeAlpenverein(ich, true); });
            Console.WriteLine($"info\tAlpenverein am {k.Heute}: im Dezember gebucht {dez}, nach Austritt und Eintritt am selben Tag noch einmal {nochmal}");
        }
        // Monatsposten des Spielers gegen die angezeigte Haushaltslage, und Raten bis zum Schluss
        {
            var g = St(ich); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "RatenOffen", 0); Setze(g, "Eigen", 0); Reich(ich, 900000);
            var fz = (dynamic)Enum.Parse(Art("Fahrzeug"), "KleinesAuto"); if (Feld(g, "Fahrzeug").ToString() == "Keins") k.Geld.KaufeFahrzeug(ich, fz);
            k.Geld.SetzeAlpenverein(ich, false);
            var a5 = k.Geld.Kreditrahmen(ich).FirstOrDefault(x => x.Jahre == 5);
            int betrag = a5 is null ? 0 : Math.Min(a5.Hoechstens, 2000); if (betrag > 0) k.Geld.NimmKredit(ich, betrag, 5);
            var h = k.Geld.Haushalt(ich);
            var seit = k.Heute; while (k.Heute.Month == seit.Month) k.Weiter(1);
            var neu = k.Geld.Buchungen(ich).Where(b => b.Tag > seit).ToArray();
            int Summe(string was) => -neu.Where(b => b.Was == was).Sum(b => b.Betrag);
            var h2 = k.Geld.Haushalt(ich);
            P("Monat: Auto gebucht wie angezeigt", h2.Auto, Summe("Fahrzeug"));
            P("Monat: Rate gebucht wie angezeigt", h.Raten, Summe("Kreditrate"));
            P("Monat: Wohnen gebucht wie angezeigt", h2.Wohnkosten, Summe("Wohnen"));
            Console.WriteLine($"info\tMonat: angezeigt Leben {h2.Leben}, gebucht Essen {Summe("Essen")} + Familie {Summe("Familie")}; Buchungen {string.Join(", ", neu.Select(b => b.Was + " " + b.Betrag))}");
            int raten = Summe("Kreditrate"), monate = 1;
            while (((IList)Feld(St(ich), "Kredite")).Count > 0 && monate < 70 && k.SpielerLebt && w.Ich == ich)
            {
                Reich(ich, 900000); var s0 = k.Heute; while (k.Heute.Month == s0.Month) k.Weiter(1); monate++;
                raten -= k.Geld.Buchungen(ich).Where(b => b.Tag > s0 && b.Was == "Kreditrate").Sum(b => b.Betrag);
            }
            if (betrag > 0) P($"Kredit {betrag} auf 5 Jahre: Monate bis weg und Summe der Raten", (60, 60 * h.Raten), (monate, raten));
        }
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
