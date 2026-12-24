using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests;

/// <summary>Ausrüstung nutzt sich durch Benutzen und Alter ab (P139, Fund K11).</summary>
public static class AbnutzungTests
{
    private static readonly DateOnly Tag = new(1963, 6, 1);
    private static readonly (string Teil, double Chance, int Jahre)[] Soll =
    {
        (Teil.Seil, .01, 7), (Teil.Steigeisen, .0025, 24), (Teil.Pickel, .0025, 30), (Teil.Eisgeraete, .0025, 20), (Teil.Helm, .005, 8), (Teil.Felssicherung, .0025, 28), (Teil.Steigklemmen, .0025, 18),
        (Teil.Nachzug, .0025, 16), (Teil.Trittleitern, .0025, 18), (Packliste.Biwaksack, .005, 10), (Packliste.Schlafsack, .005, 12), (Packliste.Schlafplatz, .005, 12), (Teil.Suchgeraet, .005, 10),
    };

    private static Geraet Neu(Spielkern kern, string teil) => new(kern.Lagerplaner.Packliste.Markt.Teil(teil).Modelle[0]) { Gekauft = 1963 };

    [Pruefung]
    public static void Benutzen_und_Alter_wie_im_Konzept()
    {
        var kern = KletterHilfe.Kern; var a = kern.Abnutzung; var r = new Zufall(3);
        Ist.Gleich(kern.Lagerplaner.Packliste.Markt.Teile.Count, Soll.Length, "alle 13 Teile");
        foreach (var (teil, chance, jahre) in Soll)
        {
            int schlechter = 0; const int n = 60000; for (int i = 0; i < n; i++) { var g = Neu(kern, teil); if (a.Benutze(teil, g, Tag, r)) { schlechter++; Ist.Gleich(Geraetezustand.Angeschlagen, g.Zustand, "eine Stufe"); } }
            KoerperHilfe.Nah(chance, schlechter / (double)n, 4.5 * Math.Sqrt(chance / n), $"{teil} an einem Tag im Einsatz");
            var alt = Neu(kern, teil); a.Altere(teil, alt, 1963 + jahre - 1); Ist.Gleich(Geraetezustand.Gut, alt.Zustand, $"{teil} hält {jahre} Jahre"); a.Altere(teil, alt, 1963 + jahre); Ist.Gleich(Geraetezustand.Angeschlagen, alt.Zustand, "danach angeschlagen"); Ist.Wahr(!a.Flicke(teil, alt, 1963 + jahre), "und nicht mehr zu flicken");
            var jung = Neu(kern, teil); jung.Zustand = Geraetezustand.Angeschlagen; Ist.Wahr(a.Flicke(teil, jung, 1964) && jung.Zustand == Geraetezustand.Gut, "Flicken macht wieder gut"); jung.Zustand = Geraetezustand.Kaputt; Ist.Wahr(!a.Flicke(teil, jung, 1964) && !a.Benutze(teil, jung, Tag, r), "Kaputtes ist Müll");
        }
        // Nur einmal am Tag, egal wie oft man es in die Hand nimmt
        int je = 0; for (int i = 0; i < 4000; i++) { var g = Neu(kern, Teil.Seil); for (int k = 0; k < 40; k++) a.Benutze(Teil.Seil, g, Tag, r); if (g.Zustand != Geraetezustand.Gut) je++; } KoerperHilfe.Nah(.01, je / 4000.0, .006, "vierzigmal am selben Tag zählt einmal");
        int seile = 0; for (int i = 0; i < 4000; i++) { var g = Neu(kern, Teil.Seil); for (int k = 0; k < 60; k++) a.Benutze(Teil.Seil, g, Tag.AddDays(k), r); if (g.Zustand != Geraetezustand.Gut) seile++; } KoerperHilfe.Nah(1 - Math.Pow(.99, 60), seile / 4000.0, .03, "auf zwei Monaten Expedition leidet fast jedes zweite Seil");
    }

    [Pruefung]
    public static void Am_Berg_nutzt_sich_ab_was_im_Einsatz_ist()
    {
        var kern = KletterHilfe.Neu(5); kern.Betrete(Ort.Eiger); kern.BaueWelt(1966, 5); Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 2); var g = kern.Gelaende!; var rechnung = kern.Unterwegs.Rechnung;
        var leute = kern.Kartei.Alle.Select(k => kern.Geher(k.Nummer, Ausstattung.Neueste(kern.Welt!.Jahr, BewegungHilfe.Alles), 8)).ToArray(); var tag = new DateOnly(1966, 8, 6);
        int fels = BewegungHilfe.Feld(g, f => g.Fels[f] >= 4 && g.Eis[f] == 0 && g.Spalten[f] == 0 && !rechnung.IstFirn(f) && !rechnung.IstEis(f) && !rechnung.AufSchnee(f, tag, Schneestufe.Keiner)), eis = BewegungHilfe.Feld(g, f => g.Eis[f] >= 5 && rechnung.IstEis(f) && g.Spalten[f] == 0), wiese = BewegungHilfe.Feld(g, f => g.Art[f] == Gelaende.Wanderweg && !rechnung.AufSchnee(f, tag, Schneestufe.Keiner) && g.Spalten[f] == 0);
        Stueck S(int feld, Stueckart art, bool gesichert = false, bool haken = false, bool fix = false, double last = .3) => new() { Kletterer = leute[0].Wer.Nummer, Tag = tag, Uhr = 9, Stunden = 1, FeldVon = feld, FeldBis = feld, HoeheVon = g.Z[feld], HoeheBis = g.Z[feld], Art = art, Gesichert = gesichert, MitHaken = haken, AmFixseil = fix, LastAnteil = last };
        void Pruefe(string was, Stueck s, params string[] teile) => Ist.Folge(teile.Order().ToArray(), Abnutzung.ImEinsatz(rechnung, leute[0], leute, s).Select(x => x.Teil).Order().ToArray(), was);
        Pruefe("auf dem Wanderweg", S(wiese, Stueckart.Gehen)); Pruefe("gesichert im Fels", S(fels, Stueckart.Klettern, true), Teil.Helm, Teil.Seil, Teil.Felssicherung); Pruefe("frei allein im Fels", S(fels, Stueckart.Klettern), Teil.Helm); Pruefe("mit Haken", S(fels, Stueckart.Klettern, true, true), Teil.Helm, Teil.Seil, Teil.Felssicherung, Teil.Steigklemmen, Teil.Trittleitern);
        Pruefe("Gepäck am Seil nachgezogen", S(fels, Stueckart.Klettern, true, last: 0), Teil.Helm, Teil.Seil, Teil.Felssicherung, Teil.Nachzug); Pruefe("im schweren Eis", S(eis, Stueckart.Klettern, true), Teil.Helm, Teil.Seil, Teil.Felssicherung, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete); Pruefe("abseilen", S(fels, Stueckart.Abseilen), Teil.Helm, Teil.Seil); Pruefe("rasten", S(fels, Stueckart.Warten));
        // Über das Eintragen einer Bewegung, 3.000 Tage am selben Seil und immer wieder neu gekauft
        int schlecht = 0; const int n = 3000;
        for (int i = 0; i < n; i++) { foreach (var l in leute) l.Ausstattung[Teil.Seil] = Neu(kern, Teil.Seil); kern.TrageEin(new Ergebnis(Ausgang.Geschafft, Hindernis.Keins, 1, new[] { S(fels, Stueckart.Klettern, true) with { Tag = tag.AddDays(i % 20) } }), leute); schlecht += leute.Count(l => l.Ausstattung[Teil.Seil]!.Angeschlagen); kern.VergissKoerper(); }
        KoerperHilfe.Nah(.01, schlecht / (double)n, .006, "je Tag wird jedes hundertste Seil schlechter, das zweite im Rucksack nicht");
        var nacht = leute[0]; foreach (string t in new[] { Packliste.Biwaksack, Packliste.Schlafsack, Packliste.Schlafplatz }) nacht.Ausstattung[t] = Neu(kern, t); int sack = 0; for (int i = 0; i < 4000; i++) { nacht.Ausstattung[Packliste.Biwaksack] = Neu(kern, Packliste.Biwaksack); kern.NutzeNachts(nacht, Unterkunft.Haengematte, tag); if (nacht.Ausstattung[Packliste.Biwaksack]!.Angeschlagen) sack++; } KoerperHilfe.Nah(.005, sack / 4000.0, .004, "der Biwaksack in der Nacht");
    }
}
