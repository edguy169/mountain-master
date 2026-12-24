using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Nachtrag S4.6b: wer Steine lostritt, gibt es zu oder redet sich heraus (P49), und Umwege werden schneller gesucht, mit demselben Ergebnis.</summary>
public static class SteineUndTempoTests
{
    private static readonly DateOnly Juli = new(1966, 7, 1);

    [Pruefung]
    public static void Zugeben_oder_herausreden_nach_Charakter()
    {
        using var k = TeamHilfe.Kern(); var tag = GuterTag(k, Juli); var t = Spieler(k, Nordwand, tag, 4, 7, Spielweise.Ueberspringen, Neutral); k.BeginneMitAnderen(tag, false); var unten = t.Gruppen[0]; var m = unten.Leute[0]; var partner = unten.Leute[1]; double mal = k.Beziehungsregeln.DabeiMal;
        Mitglied Oben(params string[] charakter) => k.LegeTeamAn(Leute(k, 1, 7, charakter), Nordwand, tag, beginn: Um(tag, 3)).Leute.Single();
        // Vertrauen und Sympathie des Getroffenen und seines Partners zu dem, der oben war, vorher und nachher
        (double V, double S, double PV, double PS, string Was) Wirf(Mitglied er, double vertrauen, double sympathie, double seine = 50)
        {
            foreach (var l in unten.Leute) { k.Beziehungen.Setze(l.Nummer, er.Nummer, vertrauen, sympathie); k.Beziehungen.Setze(er.Nummer, l.Nummer, 50, seine); } t.Ereignisse.Clear(); t.SteinVon!(t, unten, m, er.Nummer); var e = t.Ereignisse.Single(); Ist.Folge(new[] { er.Nummer }, e.Beteiligte.ToArray(), "es steht da, wer es war");
            return (k.Beziehungen.Vertrauen(m.Nummer, er.Nummer) - vertrauen, k.Beziehungen.Sympathie(m.Nummer, er.Nummer) - sympathie, k.Beziehungen.Vertrauen(partner.Nummer, er.Nummer) - vertrauen, k.Beziehungen.Sympathie(partner.Nummer, er.Nummer) - sympathie, e.Kennung);
        }
        void Nah(double soll, double ist, string text) => Ist.Wahr(Math.Abs(soll - ist) < 1e-9, $"{text} ({ist:0.##} statt {soll:0.##})");
        var normal = Oben(Neutral); var a = Wirf(normal, 50, 50); Ist.Gleich("berg.steine_losgetreten", a.Was, "die meisten geben es zu"); Nah(2, a.V, "wie eine angenommene Entschuldigung"); Nah(8, a.S, "wie eine angenommene Entschuldigung"); Nah(2 * mal, a.PV, "wer dabei war, reagiert schwächer"); Nah(8 * mal, a.PS, "wer dabei war, reagiert schwächer");
        a = Wirf(normal, 39, 50); Nah(0, a.V, "unter Vertrauen 40 nimmt er sie nicht an"); Nah(0, a.S, "unter Vertrauen 40 nimmt er sie nicht an");
        var schlampig = Oben("IRRESPONSIBLE"); a = Wirf(schlampig, 40, 50, 90); Ist.Gleich("berg.ausrede", a.Was, "Verantwortungslose reden sich immer heraus"); Nah(-5, a.V, "wer ihm nicht traut, glaubt die Ausrede nicht"); Nah(0, a.S, "gemocht wird er deshalb nicht weniger"); Nah(-5 * mal, a.PV, "der Partner auch, schwächer");
        var stolz = Oben("PROUD"); Ist.Gleich("berg.ausrede", Wirf(stolz, 40, 50, 67).Was, "Stolze reden sich heraus"); Ist.Gleich("berg.steine_losgetreten", Wirf(stolz, 50, 50, 68).Was, "außer bei engen Freunden (P297)");
        // Wer ihm vertraut, durchschaut es nur, wenn er die Gefahr erkennt
        int glaubt = 0, merkt = 0; for (int i = 0; i < 40; i++) { var er = Oben("IRRESPONSIBLE"); if (Wirf(er, 60, 60).V < 0) merkt++; else glaubt++; } Console.WriteLine($"       von 40 Ausreden vor jemandem, der ihm vertraut, fallen {merkt} auf"); Ist.Wahr(glaubt > 0 && merkt > glaubt, "die meisten, aber nicht alle");
        // Tritt der Spieler selbst einen los, sieht er auf seiner Seite, was er sagt
        t.Ereignisse.Clear(); var team = k.Gemeinschaft!.Teams.First(x => x.Leute.Contains(normal)); team.Tour!.SteinVon!(team.Tour, team.Tour.Gruppen[0], normal, m.Nummer); Ist.Gleich("berg.steine_losgetreten", t.Ereignisse.Single().Kennung, "der Spieler gibt es zu");
    }

    [Pruefung]
    public static void Es_war_wirklich_jemand_ueber_ihnen()
    {
        using var k = TeamHilfe.Kern(); var g = k.Gelaende!; var u = k.Unterwegs; var ueber = u.Gefahren.Kletternde; var weg = Weg.Auf(g, g.Route(Nordwand)!, u.Regeln, false, k.Welt!.Jahr.Steht); var felder = weg.Stellen.SelectMany(z => z.Glieder).Select(z => z.Feld).Distinct().Where(f => g.Stein[f] > 0).ToArray();
        Geher G(int nr) => k.Mitglied(nr, new Ausstattung()).Geher; var unten = Leute(k, 2, 7).Select(G).ToArray(); var oben = Leute(k, 2, 7).Select(G).ToArray(); var nummern = oben.Select(l => l.Wer.Nummer).ToHashSet(); int hier = -1; int[] darueber = Array.Empty<int>();
        foreach (int f in felder.OrderByDescending(f => g.Stein[f])) { darueber = felder.Where(z => g.Z[z] > g.Z[f]).ToArray(); if (darueber.Length == 0) continue; ueber.Klettert(oben, darueber, Juli, 0, 5); if (ueber.WerUeber(f, Juli, 2, unten.Select(l => l.Wer.Nummer).ToArray()) is not null) { hier = f; break; } } Ist.Wahr(hier >= 0, "es gibt eine Stelle in der Falllinie");
        (int Alle, int Von, HashSet<int> Wer) Steine(bool jemand)
        {
            int alle = 0, von = 0; var wer = new HashSet<int>(); for (int d = 0; d < 1500; d++) for (int h = 1; h < 22; h += 2)
            {
                var tag = Juli.AddDays(d); ueber.Klettert(oben, jemand ? darueber : Array.Empty<int>(), tag, h - 1, 4); var e = u.Warte(unten, hier, tag, h, 2, new Zufall(d * 100 + h));
                foreach (var x in e.Stuecke.SelectMany(z => z.Unfaelle)) { if (x.Ursache != Unfallursache.Steinschlag) { Ist.Wahr(x.Von is null, "nur Steine kommen von jemandem"); continue; } alle++; if (x.Von is { } v) { von++; wer.Add(v); } }
            }
            return (alle, von, wer);
        }
        var ohne = Steine(false); var mit = Steine(true); Console.WriteLine($"       ohne jemanden darüber {ohne.Alle} Steine, mit {mit.Alle}, davon losgetreten {mit.Von}"); Ist.Gleich(0, ohne.Von, "ist niemand darüber, war es auch niemand"); Ist.Wahr(ohne.Alle > 20 && mit.Von > 0, "es gibt genug Steine"); Ist.Wahr(mit.Wer.SetEquals(nummern), "mal war es der eine, mal der andere");
        Ist.Wahr(Math.Abs(mit.Alle - mit.Von - ohne.Alle) <= Math.Max(3, .05 * ohne.Alle), "ohne sie kämen genau die übrigen Steine herunter"); Ist.Wahr(mit.Von > .8 * ohne.Alle && mit.Von < 1.25 * ohne.Alle, "zusammen etwa doppelt so viele (S3.7)");
    }

    [Pruefung]
    public static void Uebersprungene_Zufallszahlen_aendern_nichts()
    {
        foreach (int weg in new[] { 0, 1, 7, 311, 312, 313, 5000, 123457 }) { var a = new Zufall("reihe"); var b = new Zufall("reihe"); a.Random(); b.Random(); for (int i = 0; i < weg; i++) a.Random(); b.Ueberspringe(weg); for (int i = 0; i < 700; i++) Ist.Gleich(a.Random(), b.Random(), $"nach {weg} ausgelassenen geht es genauso weiter"); }
    }

    [Pruefung]
    public static void Eine_schon_gelesene_Karte_gibt_dieselben_Umwege()
    {
        using var k = TeamHilfe.Kern(); var g = k.Gelaende!; var alt = k.Linienplaner; Linienplaner Frisch() => new(k.Welt!, k.Unterwegs.Regeln, new Linienregeln(k.Daten!["linien"]), k.Linienbuch, f => k.Unterwegs.Rechnung.Steckt(f, true).Anteil); int umwege = 0;
        var leute = Leute(k, 3, 6).Select(n => (Karte: k.Welt!.Karte(n), Kopf: Plankopf.Von(k.Kartei[n], k.Eigenschaften))).ToArray(); var linien = new[] { Nordwand, Mittellegi, Westflanke }.Select(r => MountainMaster.Kern.Linien.Linie.Aus(g.Route(r)!)).ToArray(); int tag = Wetter.TagNr(Juli);
        foreach (var l in leute) l.Karte.Lerne(g.Wandnetze.SelectMany(w => w.FeldJePunkt).Where(f => f >= 0).Distinct(), 2);
        string Zeile(Linienplaner p, (EigeneKarte Karte, Plankopf Kopf) l, int d) => string.Join(";", linien.SelectMany(z => p.Markiere(z, l.Karte, l.Kopf, d).SelectMany(m => p.Umwege(z, m, l.Karte, l.Kopf, d).Select(u => $"{m.Von}-{m.Bis}:{string.Join(',', u.Felder)}").Prepend($"{m.Art} {m.Von} {m.Bis} {m.Feld}"))));
        void Gleich(string wann) { foreach (var l in leute) for (int d = tag; d < tag + 2; d++) { string soll = Zeile(Frisch(), l, d); umwege += soll.Count(c => c == ':'); Ist.Gleich(soll, Zeile(alt, l, d), wann); Ist.Gleich(soll, Zeile(alt, l, d), wann + ", noch einmal"); } }
        Gleich("am Anfang"); int vorher = alt.Bild.Eingelesen; for (int i = 0; i < 5; i++) Zeile(alt, leute[0], tag); Ist.Gleich(vorher + 1, alt.Bild.Eingelesen, "dieselbe Karte wird nur einmal gelesen");
        // Weiß er etwas Neues, wird neu gelesen
        var felder = linien[0].Felder; leute[0].Karte.Lerne(felder.Skip(20).Take(40).ToArray(), 3); Gleich("nach dem Klettern"); leute[1].Karte.Passiert(felder.Skip(60).Take(10).ToArray(), tag, Abgang.Steinschlag, k.Welt!.Regeln); Gleich("nach einem Steinschlag"); leute[2].Karte.ErzaehltVon(leute[0].Karte); Gleich("wenn ihm jemand etwas erzählt hat"); Console.WriteLine($"       {umwege} Umwege verglichen"); Ist.Wahr(umwege > 20, "es gibt genug zu vergleichen");
    }
}
