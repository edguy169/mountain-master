using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Firmen an allen Bergen, die das Konzept nennt (P166, WM-LÜCKEN Teil D, F10).</summary>
public static class FirmenWegeTests
{
    private static DateOnly T(int j, int m, int t) => new(j, m, t);

    [Pruefung]
    public static void Jeder_Normalweg_steht_auf_seinem_Berg()
    {
        var k = Weltprobe.Neu(60, 1); var r = k.Kern.Teamregeln.Firmen; foreach (var w in r.Wege)
        {
            Ist.Wahr(w.Ziel is not null && w.Route is not null, w.Name + " hat Ziel und Route"); var route = k.Fern.Routen(w.Ziel!).FirstOrDefault(x => x.Id == w.Route); Ist.Wahr(route is not null, $"{w.Name}: {w.Route} gibt es am Berg"); Console.WriteLine($"  ab {w.Jahr} {w.Saison,-9} {k.Regeln.Berge[w.Ziel!].Name,-14} {route!.Name,-40} bekannt {route.Bekannt}, 2020 {r.Gruppe(w, 2020)}");
            Ist.Wahr(r.Hergerichtet(w.Route!, T(w.Jahr, w.Saison == "Herbst" ? 10 : w.Saison == "Sommer" ? 7 : 5, 1)) is not null, "in der Saison hergerichtet"); Ist.Wahr(r.Hergerichtet(w.Route!, T(w.Jahr - 1, 5, 1)) is null, "vorher nicht"); Ist.Gleich(0, r.Gruppe(w, w.Jahr - 1).Teams, "vorher keine Teams");
        }
        int Teams(string n) => r.Gruppe(r.Wege.First(w => k.Regeln.Berge[w.Ziel!].Name == n), 2020).Teams; Ist.Gleich(6, Teams("Manaslu"), "Manaslu"); Ist.Gleich(6, Teams("Ama Dablam"), "Ama Dablam"); Ist.Gleich(4, Teams("Lhotse"), "Lhotse"); foreach (string n in new[] { "K2", "Broad Peak", "Makalu", "Kangchenjunga", "Dhaulagiri I", "Annapurna I" }) Ist.Wahr(Teams(n) is 1 or 2, n + " eins bis zwei"); Ist.Gleich(12, r.Gruppe(r.Wege[0], 2020).Teams, "Everest von Süden");
    }

    [Pruefung]
    public static void Im_Januar_bekommt_jeder_Berg_seine_Leiter_und_der_Spieler_zwei_Angebote()
    {
        foreach (int jahr in new[] { 1996, 2012, 2020 })
        {
            var (k, ich, _) = Seiten.Karrierestart.Welt(KletterHilfe.Neu(5), Berufe.Bergfuehrer, 20000, 9); Innen.Setze(k, "<Heute>k__BackingField", T(jahr, 1, 1)); var leute = k.Bestand.Lebende.Where(p => p.Nummer != ich && p.Art == Personenart.Kletterer && k.Fahrten.Von(p.Nummer).Count == 0).Take(60).Select(p => p.Nummer).ToArray();
            foreach (int w in leute) { var x = k.Bestand[w].Kletterer; x.Koennen[(int)Faehigkeit.Hoehe] = 9; x.Geburtstag = T(jahr - 35, 1, 1); x.Land = "NEPALESE"; k.Verteiler.Schritt(() => { k.Planung.NeuesLand(w, "GERMAN"); ((Geldthema)k.Geld).BeginneMit(w, Berufe.Bergfuehrer, 5000); }); }
            k.Bestand[ich].Kletterer.Geburtstag = T(jahr - 35, 1, 1); Innen.Tue(k, k.Ruhm, "Zaehle", ich, "probe", "", 4000.0, 0.0, 1.0, 0, false); Innen.Tue(k, k.Expeditionen, "FirmenImJanuar"); var f = k.Fahrten.Alle.Where(x => k.Expeditionen.Firmenfahrt(x.Nr)).ToArray();
            Console.WriteLine($"  {jahr}: " + string.Join(", ", f.GroupBy(x => k.Regeln.Berge[x.Ziel].Name + " " + x.BergAb.Month).Select(g => g.Key + "x" + g.Count()))); var soll = k.Kern.Teamregeln.Firmen.Wege.Where(w => w.Jahr <= jahr).ToArray(); foreach (var w in soll) Ist.Gleich(k.Kern.Teamregeln.Firmen.Gruppe(w, jahr).Teams, f.Count(x => x.Ziel == w.Ziel && x.Route == w.Route), jahr + " " + w.Route);
            var fragen = k.Fragen.Offen.Where(q => q.Art == "expeditionen/firma").ToArray(); Console.WriteLine("    " + string.Join(" / ", fragen.Select(q => k.Kern.Texte.Hole(q.Text)))); Ist.Gleich(jahr < 2010 ? 1 : 2, fragen.Length, "Angebote an den Spieler");
        }
    }
}
