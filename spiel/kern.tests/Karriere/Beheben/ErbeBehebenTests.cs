using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Erbe (WM-BEHEBEN A): Der Kredit auf dem Haus geht mit dem Haus, und Partner ist nur, wer verheiratet ist oder zusammen wohnt.</summary>
public static class ErbeBehebenTests
{
    private static (Karrierewelt K, int Er, int Sie) Zwei(long saat) { var k = Griffe.Welt(saat); var l = k.Freie(2); (k.Bestand[l[0]].Kletterer.Frau, k.Bestand[l[1]].Kletterer.Frau) = (false, true); k.Allein(l); foreach (int w in l) k.Sauber(w, 1000); return (k, l[0], l[1]); }
    private static void Haus(Karrierewelt k, int wer, int wert, int kredit) { Setze(k.Geldstand(wer), "Eigen", wert); Setze(k.Geldstand(wer), "Wohnung", Wohnung.Haus); if (kredit > 0) k.Kredit(wer, kredit, 25, k.Heute.AddYears(-5), true, 60); }

    [Pruefung]
    public static void Der_Kredit_auf_dem_Haus_geht_mit_dem_Haus_an_den_Partner()
    {
        var (k, er, sie) = Zwei(21); k.Paar(er, sie); k.Sauber(er, 2000); k.Sauber(sie, 1000); Haus(k, er, 30_000, 24_000); int rest = k.Rest(er), vorher = k.Geld.Konto(sie); k.Leute.Stirbt(er, Todesart.Unfall);
        Ist.Gleich(30_000, Feld<int>(k.Geldstand(sie), "Eigen"), "ihr gehört das Haus"); Ist.Wahr(Math.Abs(rest - k.Rest(sie)) <= 1, $"und der Kredit ({rest} gegen {k.Rest(sie)})"); Ist.Gleich(2000, k.Geld.Konto(sie) - vorher, "sein Geld bekommt sie ganz"); Ist.Wahr(k.Geld.Haushalt(sie).Raten > 0, "sie zahlt die Raten weiter");
    }

    [Pruefung]
    public static void Hat_der_Partner_schon_ein_Haus_wird_verkauft_und_der_Kredit_abgezogen()
    {
        var (k, er, sie) = Zwei(22); k.Paar(er, sie); k.Sauber(er, 2000); k.Sauber(sie, 1000); Haus(k, er, 30_000, 20_000); Haus(k, sie, 25_000, 0); int rest = k.Rest(er), vorher = k.Geld.Konto(sie); k.Leute.Stirbt(er, Todesart.Unfall);
        Ist.Wahr(Math.Abs(2000 + 28_500 - rest - (k.Geld.Konto(sie) - vorher)) <= 1, $"Erlös ohne den Kredit ({k.Geld.Konto(sie) - vorher})"); Ist.Gleich(0, k.Rest(sie), "und kein Kredit");
    }

    [Pruefung]
    public static void Solange_ein_Kind_wartet_ruht_der_Kredit_und_steht_im_Spielstand()
    {
        var (k, er, sie) = Zwei(23); k.Paar(er, sie); k.Kind(sie); k.Leute.Stirbt(er, Todesart.Unfall); k.Sauber(sie, 2000); Haus(k, sie, 30_000, 24_000); int rest = k.Rest(sie); k.Leute.Stirbt(sie, Todesart.Unfall);
        var l = Feld<System.Collections.IList>(k.Geld, "_erbteile"); var t = l.Cast<object>().Single(x => Feld<int>(x, "Von") == sie); Ist.Gleich(1, Feld<System.Collections.IList>(t, "Kredite").Count, "der Kredit wartet mit"); var g = Weltprobe.NeuGeladen(k, WeiterspielenTests.MitFragen); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(g), "gespeichert");
        var neu = g.Freie(1)[0]; g.Sauber(neu, 0); var geboren = Feld<int>(t, "Geboren"); Tue(g, g.Geld, "NimmAn", neu, new[] { sie }, geboren); Ist.Wahr(Math.Abs(g.Rest(neu) - rest) <= 1, $"es schuldet so viel wie sie damals ({rest} gegen {g.Rest(neu)})"); Ist.Gleich(30_000, Feld<int>(g.Geldstand(neu), "Eigen"), "und hat das Haus");
    }

    [Pruefung]
    public static void Wer_nur_zusammen_ist_und_getrennt_wohnt_erbt_nicht()
    {
        var (k, er, sie) = Zwei(24); k.Paar(er, sie); foreach (int w in new[] { er, sie }) Setze(k.Leben(w), "WohntMit", false); Ist.Wahr(!k.Beziehungen.HatPartner(er) && k.Beziehungen.Stand(er) == Familienstand.Zusammen, "zusammen, jeder in seiner Wohnung"); k.Sauber(er, 5000); k.Sauber(sie, 1000); int vorher = k.Geld.Konto(sie); k.Leute.Stirbt(er, Todesart.Unfall); Ist.Gleich(vorher, k.Geld.Konto(sie), "sie bekommt nichts");
        (k, er, sie) = Zwei(25); k.Paar(er, sie); k.Sauber(er, 5000); k.Sauber(sie, 1000); vorher = k.Geld.Konto(sie); k.Leute.Stirbt(er, Todesart.Unfall); Ist.Gleich(vorher + 5000, k.Geld.Konto(sie), "wer zusammen wohnt, erbt");
    }
}
