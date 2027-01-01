namespace MountainMaster.Kern.Karriere.Beziehungen;

// Reine Auskunft für die Seiten (WM-SEITEN D, Anfragen 104 und 105). Hier ändert sich nichts an der Welt
public sealed partial class Beziehungsthema
{
    public int Schwarm => Z.Schwarm;
    public IReadOnlyCollection<string> Unternehmungen => D.Unternehmungen;

    public Wegfahrt Wegfahren(DateOnly von, int tage, bool mitKindern, string ziel)
    {
        if (!HabPartner || tage < 1) return new(Wegfahrtnein.Allein, 0, 0); int ich = K.Spieler, kinder = mitKindern ? Kinder(ich) : 0; var bis = von.AddDays(tage - 1);
        double koepfe = 2 + kinder * D.Urlaub.Kind; int kosten = (int)Math.Round((tage * D.Urlaub.JeTag + (ziel.Length > 0 && K.Regeln.Berge.Finde(ziel) is not null ? K.Zeit.Reise(ich, ziel, von).Kosten : 0)) * koepfe); int urlaub = Enumerable.Range(0, tage).Count(i => K.Geld.Arbeitet(ich, von.AddDays(i)));
        var nein = von < K.Heute || Z.UrlaubBis > Tag ? Wegfahrtnein.SchonVerplant : !K.Fahrten.Frei(ich, von, bis.AddDays(1)) ? Wegfahrtnein.DuHastTour : !K.Fahrten.Frei(Er, von, bis.AddDays(1)) ? Wegfahrtnein.PartnerHatTour : !K.Geld.Urlaub(ich, von, bis).Geht ? Wegfahrtnein.KeinUrlaub : K.Geld.Konto(ich) < kosten ? Wegfahrtnein.ZuTeuer : Wegfahrtnein.Keins;
        return new(nein, kosten, urlaub);
    }

    /// <summary>Wann der Spieler und er sich darauf geeinigt haben, steht im Tagebuch. Was dort schon herausgefallen ist oder aus der Kindheit kommt, weiß niemand mehr genau.</summary>
    public DateOnly? MentorSeit(int mentor, int schueler)
    {
        int wer = IstSpieler(schueler) ? mentor : IstSpieler(mentor) ? schueler : 0; if (wer == 0) return null; string s = IstSpieler(schueler) ? "karriere_beziehungen.hast_mentor" : "karriere_beziehungen.hast_schuetzling";
        return Tagebuch.LastOrDefault(z => z.Wer == wer && z.Text.Schluessel == s)?.Tag;
    }
}
