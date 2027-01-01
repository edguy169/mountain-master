using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Punkt 0: Wer nach der Tour dort bleibt, fehlt zuhause, und auch andere bleiben (P226, FIX-11 Fragen 3 und 4).</summary>
public static class ResteTests
{
    private const string ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN";
    private static int Weg(Karrierewelt k, int wer) => (int)Innen.Rufe(k.Beziehungen, "WegTage", wer, k.Leben(wer))!;
    /// <summary>Alle Tage beantworten, ohne dass die Figur etwas Neues unternimmt.</summary>
    private static void Warte(Karrierewelt k, int tage) { for (int i = 0; i < tage; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "planung/tour" ? q.Antworten.Count - 2 : q.OhneAntwort); } }

    [Pruefung]
    public static void Wer_dort_bleibt_fehlt_zuhause_wie_auf_einer_langen_Fahrt()
    {
        double Danach(bool bleibt)
        {
            var k = Weltprobe.Neu(120, 3, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; var x = k.Bestand[ich].Kletterer; (x.Land, x.Heimat, x.Frau) = ("GERMAN", "München", false); WeiterspielenTests.Laufe(k, 3); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "WEALTHY", 60000);
            var y = Geldprobe.Mensch(k.Kern, "GERMAN", "München", 28); y.Frau = true; k.Bestand.Nimm(y, Personenart.Angehoeriger); int sie = y.Nummer; ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(sie, "OFFICE_ADMIN", 0); k.Allein(ich, sie); k.Paar(ich, sie); k.Beziehungen.Aendere(sie, ich, 30, 60);
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ElCapitan, "", ich, new[] { ich }, k.Heute.AddDays(3), 4)).Fahrt!; for (int i = 0; i < 90 && f.Stand is not (Fahrtstand.Rueckreise or Fahrtstand.Vorbei); i++) Warte(k, 1); Ist.Gleich(Fahrtstand.Rueckreise, f.Stand, "der Berg ist vorbei"); int vorher = Weg(k, ich);
            if (bleibt) { k.Verteiler.Schritt(() => k.Fahrten.BleibtDort(f, ich)); Ist.Gleich(ElCapitan, k.Zeit.WohntBei(ich), "er wohnt dort"); }
            Warte(k, 60); if (bleibt) { Ist.Wahr(Weg(k, ich) >= vorher + 59 && Weg(k, ich) <= vorher + 62, $"jeder Tag zählt genau einmal, {vorher} und {Weg(k, ich)}"); k = Weltprobe.NeuGeladen(Weltprobe.NachDemLaden(k), WeiterspielenTests.MitFragen); Ist.Gleich(1.0, (double)Innen.Rufe(k.Beziehungen, "MonatsAnteilWeg")!, "den ganzen Monat weg, auch nach dem Laden"); }
            Warte(k, 130); double mag = k.Beziehungen.PartnerNummer(ich) == 0 ? 0 : k.Beziehungen.Sympathie(sie, ich); Console.WriteLine($"  {(bleibt ? "dort geblieben" : "heimgefahren")}: {Weg(k, ich)} Tage weg, Sympathie {mag:0}");
            if (bleibt && k.Zeit.WohntBei(ich).Length > 0) { int noch = Weg(k, ich); k.Verteiler.Schritt(() => k.Planung.FahrHeim(ich)); for (int i = 0; i < 60 && k.Zeit.WohntBei(ich).Length > 0; i++) Warte(k, 1); Ist.Gleich("", k.Zeit.WohntBei(ich), "wieder zuhause"); int da = Weg(k, ich); Ist.Wahr(da >= noch, "die Zeit dort bleibt gezählt"); Warte(k, 20); Ist.Gleich(da, Weg(k, ich), "zuhause kommt nichts mehr dazu"); }
            return mag;
        }
        double heim = Danach(false), dort = Danach(true); Ist.Wahr(dort < heim - 5, $"ein halbes Jahr weg macht Ärger: {dort:0} statt {heim:0}");
    }

    [Pruefung]
    public static void Auch_andere_bleiben_dort_aber_nur_ohne_Familie_und_Stelle()
    {
        var k = Weltprobe.Neu(500, 5); int bleiben = 0, heim = 0, weiter = 0; var da = new HashSet<int>(); k.Verteiler.Hoere<ZiehtWeiter>("pruefung", _ => weiter++);
        k.Verteiler.Hoere<BleibtDort>("pruefung", m => { bleiben++; da.Add(m.Wer); Ist.Wahr(!k.Beziehungen.HatPartner(m.Wer) && k.Beziehungen.Kinder(m.Wer) == 0, "ohne Familie"); Ist.Wahr(Kern.Karriere.Geld.Berufe.OhneDienst(k.Geld.Beruf(m.Wer)), "ohne Stelle: " + k.Geld.Beruf(m.Wer)); }); k.Verteiler.Hoere<WiederDaheim>("pruefung", m => heim++);
        int vonDort = 0; k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => { if (k.Zeit.WohntBei(m.Fahrt.Leiter).Length > 0) vonDort++; }); Weltprobe.Laufe(k, new DateOnly(1967, 1, 1)); Console.WriteLine($"  vier Jahre, 500 Leute: {weiter} mal weitergezogen, {bleiben} mal dort geblieben, {vonDort} Fahrten von dort aus, {heim} wieder daheim"); Ist.Wahr(bleiben > 0 && vonDort > 0 && heim > 0, "das kommt vor"); Ist.Wahr(k.Bestand.Lebende.Count(p => k.Zeit.WohntBei(p.Nummer).Length > 0) <= bleiben - heim + 5, "niemand hängt dort fest");
    }
}
