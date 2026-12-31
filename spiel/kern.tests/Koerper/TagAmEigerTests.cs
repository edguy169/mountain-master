using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests;

/// <summary>Bewegung, Körper und Lager zusammen: ein Tag an der Eiger-Westflanke für 2, 20 und 100 Leute.</summary>
public static class TagAmEigerTests
{
    [Pruefung]
    public static void Ein_ganzer_Tag_mit_Bewegung_Koerper_und_Lager()
    {
        var kern = KletterHilfe.Neu(5); kern.Betrete(Ort.Eiger); kern.BaueWelt(1966, 5);
        Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 100);
        var g = kern.Gelaende!; var u = kern.Unterwegs; var weg = Weg.Ueber(g, g.Route("ROUTE_EIGER_WEST_FLANK")!.Felder, u.Regeln, kern.Welt!.Jahr.Steht);
        var tag = new DateOnly(1966, 8, 6); int meldungen = 0, gegangen = 0;

        void Tag(int leute, DateOnly t)
        {
            var buch = kern.Lagerbuch;
            for (int p = 0; p < leute; p += 2)
            {
                var paar = new[] { p, p + 1 }.Select(i => kern.Geher(kern.Kartei.Alle[i].Nummer, Ausstattung.Neueste(kern.Welt!.Jahr, BewegungHilfe.Alles), 8)).ToArray();
                foreach (var x in paar) kern.Koerperregeln.BeginneTour(x.Koerper, kern.Wuerfel);
                double uhr = 5; int hier = weg.Stellen[0].FeldVon;
                foreach (var st in weg.Stellen)
                {
                    if (uhr > 15) break;
                    var e = u.Versuche(paar, st, new Vorgehen { Seil = Seilart.Gleichzeitig }, t, uhr, kern.Wuerfel);
                    if (e.Ausgang == Ausgang.NichtMoeglich) break;
                    meldungen += kern.TrageEin(e, paar).Count; uhr += e.Stunden; gegangen++;
                    if (e.Ausgang == Ausgang.Geschafft) hier = st.FeldBis;
                    if (paar.Any(x => x.Tot)) break;
                }
                var lager = buch.Baue(hier, p, t, 1); buch.LegeAb(lager, new Vorraete { Rationen = 4 }, t); buch.ZiehEin(lager, t, paar.Select(x => x.Koerper).ToArray());
                foreach (var x in paar)
                {
                    var (platz, nass) = kern.Lagerregeln.Nacht(Unterkunft.Zelt, true, Schlafsack.Gut, false, false, lager.Zelte[0]);
                    kern.Koerperregeln.Raste(x.Koerper, 3, platz, Umgebung.Aus(kern.Welt!.Wetter, kern.Welt.Zone, g.Z[hier], t, 19, nass), kern.Wuerfel);
                    kern.Koerperregeln.Schlafe(x.Koerper, 8, platz, Umgebung.Aus(kern.Welt.Wetter, kern.Welt.Zone, g.Z[hier], t.AddDays(1), 2, nass), kern.Wuerfel);
                    kern.Koerperregeln.Tagesende(x.Koerper, new Tageslage(t.AddDays(1), g.Z[hier], Bergtag: true), kern.Wuerfel);
                }
            }
            buch.HoleNach(t.AddDays(1));
        }

        Tag(100, tag);           // warm laufen, Wetter und Schnee dieser Woche sind dann gerechnet
        var k0 = kern.Koerper(kern.Kartei.Alle[0].Nummer); Ist.Wahr(k0.Energie < 100 || k0.Tot, "ein Tag am Berg macht müde"); Ist.Wahr(gegangen > 50 * 5, "sie sind wirklich gegangen");
        long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben;
        // Jedes Mal mit frischen Körpern, sonst misst man Verletzte und Tote, die nicht mehr gehen
        double Miss(int leute) { double beste = double.MaxValue; for (int i = 0; i < 3; i++) { kern.VergissKoerper(); var uhr = Stopwatch.StartNew(); Tag(leute, tag); beste = Math.Min(beste, uhr.Elapsed.TotalSeconds); } return beste; }
        double a = Miss(2), b = Miss(20), c = Miss(100);
        Console.WriteLine($"       Ein ganzer Tag am Eiger: 2 Leute {a * 1000:0.0} ms, 20 Leute {b * 1000:0.0} ms, 100 Leute {c * 1000:0.0} ms, {meldungen} Meldungen");
        Ist.Wahr(c < b * 5 * 1.6 + .005, "die Zeit wächst nur mit der Zahl der Leute"); Ist.Wahr(c < 1, "100 Leute unter einer Sekunde");
        Ist.Gleich(gelesen, Dateizugriff.Gelesen, "keine Datei gelesen"); Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "keine Datei geschrieben");
    }
}
