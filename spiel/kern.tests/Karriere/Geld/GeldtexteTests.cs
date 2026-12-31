using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Geld;

public static class GeldtexteTests
{
    [Pruefung]
    public static void Zu_allem_was_das_Geld_sagt_gibt_es_einen_Text()
    {
        var kern = KletterHilfe.Neu();
        var alle = kern.Karriereregeln.Berufe.Select(Geldtexte.Beruf)
            .Concat(Enum.GetValues<Berufshindernis>().Where(x => x != Berufshindernis.Keins).Select(Geldtexte.Von)).Concat(Enum.GetValues<Berufsgrund>().Select(Geldtexte.Von))
            .Concat(Enum.GetValues<Fehlfolge>().Select(x => Geldtexte.Von(new Fehltage(1, 3, x)))).Concat(Enum.GetNames<Zahlgrund>().Concat(Enum.GetNames<Einnahme>()).Select(x => Geldtexte.Von(new Buchung(default, x, 1))))
            .Concat(Enum.GetValues<Wohnung>().Select(Geldtexte.Von)).Concat(Enum.GetValues<Lebensart>().Select(Geldtexte.Von)).Concat(Enum.GetValues<Fahrzeug>().Select(Geldtexte.Von))
            .Concat(Enum.GetValues<Versicherungsnein>().Where(x => x != Versicherungsnein.Keins).Select(Geldtexte.Von))
            .Concat(Enum.GetValues<Stiftungsnein>().Where(x => x != Stiftungsnein.Keins).Select(Geldtexte.Von)).Concat(Enum.GetValues<Rechtestufe>().Select(Geldtexte.Von)).Concat(Enum.GetValues<Medium>().Select(Geldtexte.Von))
            .Concat(Enum.GetValues<Medienvertragsart>().Select(Geldtexte.Von)).Concat(Enum.GetValues<Foerderziel>().Where(x => x != Foerderziel.Keins).Select(Geldtexte.Von)).Concat(Enum.GetValues<Bildantwort>().Select(Geldtexte.Von)).ToList();
        alle.AddRange(Enum.GetValues<Medium>().Select(x => Geldtexte.Von(new Medienangebot(x, Medienvertragsart.Frei, 2, 1), "Eiger")));
        alle.AddRange(new[] { Geldtexte.Ja, Geldtexte.Nein, Geldtexte.Von(new VertragBeendet(1, Geberart.Firma, "Ironside")), Geldtexte.Von(new StiftungEntschieden(1, "s", 100, Stiftungsnein.Keins), "S"), Geldtexte.Von(new StiftungEntschieden(1, "s", 0, Stiftungsnein.Keins), "S"), Geldtexte.Von(new GeldFehlt(1, null!, 5)) });
        foreach (string sprache in new[] { "en", "de" })
        {
            kern.Texte.WaehleSprache(sprache);
            foreach (var t in alle)
            {
                string s = kern.Texte.Hole(t);
                Ist.Wahr(!s.StartsWith('[') && !s.Contains('–') && !s.Contains('{'), $"{sprache}: {t.Schluessel} heißt {s}");
            }
        }
    }
}
