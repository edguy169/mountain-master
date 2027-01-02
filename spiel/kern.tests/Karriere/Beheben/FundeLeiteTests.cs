using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Fix11.Innen;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-LÜCKEN Teil C und WM-FUNDE Zeile 4: die Leute. Die Kürzel sind die aus BERICHT_REDWM_K2.md.</summary>
public static class FundeLeuteTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", K2 = "OBJ_KARAKORAM_BALTORO_MUZTAGH_K2";
    private static List<(int, int, int, double, double)> Folgen(Karrierewelt k) => Feld<List<(int, int, int, double, double)>>(k.Beziehungen, "_folgen");
    private static void Zuruecksetzen(Karrierewelt k, int a, int b, double v, double s) => k.Beziehungen.Aendere(a, b, v - k.Beziehungen.Vertrauen(a, b), s - k.Beziehungen.Sympathie(a, b));
    private static void Kennen(Karrierewelt k, params int[] l) { foreach (int a in l) foreach (int b in l) if (a < b) k.Beziehungen.LerntKennen(a, b, Kennenlernort.Tour); }

    [Pruefung]
    public static void C6_wem_er_mehr_vertraut_dem_glaubt_er_auch_spaeter()
    {
        var k = Griffe.Welt(401); var l = k.Freie(4); int freund = l[0], a = l[1], b = l[2], zu = l[3]; Kennen(k, l); foreach (int w in new[] { a, b }) { Zuruecksetzen(k, w, freund, 80, 85); Zuruecksetzen(k, freund, w, 80, 85); } Zuruecksetzen(k, freund, zu, 40, 50);
        void Eng() { foreach (int w in new[] { a, b }) Setze(Rufe(k.Beziehungen, "NimmPaar", freund, w)!, "Stufe", Freundschaft.EngerFreund); }
        Zuruecksetzen(k, freund, a, 60, 85); Zuruecksetzen(k, freund, b, 50, 85); var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, zu, zu, a, b); Eng(); Folgen(k).Add((f.Nr, a, zu, -20, -20)); double vorher = k.Beziehungen.Sympathie(freund, zu); Tue(k, k.Beziehungen, "ErzaehltFreunden", f, a, zu, -20.0, -20.0); double danach = k.Beziehungen.Sympathie(freund, zu); Ist.Wahr(danach < vorher, $"er glaubt a: {vorher} {danach}");
        Folgen(k).Clear(); Tue(k, k.Beziehungen, "HoertEsAnders", freund); Ist.Wahr(Math.Abs(danach - k.Beziehungen.Sympathie(freund, zu)) < .01, "a vertraut er noch mehr"); Zuruecksetzen(k, freund, b, 90, 95); Eng(); Tue(k, k.Beziehungen, "HoertEsAnders", freund); Ist.Wahr(Math.Abs(vorher - k.Beziehungen.Sympathie(freund, zu)) < .6, "jetzt glaubt er b, der es anders sah");
    }

    [Pruefung]
    public static void C13_halb_bleibt_nur_wenn_der_Tote_ein_Freund_oder_Verwandter_war()
    {
        double Bleibt(bool freund)
        {
            var k = Griffe.Welt(402); var l = k.Freie(3); Kennen(k, l); var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, l[0], l); Zuruecksetzen(k, l[1], l[2], 50, freund ? 90 : 50); Setze(Rufe(k.Beziehungen, "NimmPaar", l[1], l[2])!, "Stufe", freund ? Freundschaft.EngerFreund : Freundschaft.Bekannter); k.Verteiler.Schritt(() => k.Leute.Stirbt(l[2], Todesart.AmBerg, Eiger, Todesursache.Sturz));
            return (bool)Rufe(k.Beziehungen, "StandNahe", l[1], l[2])! ? .5 : 0;
        }
        Ist.Gleich((.5, .0), (Bleibt(true), Bleibt(false)), "nur beim Freund");
    }

    [Pruefung]
    public static void C14_wenn_es_keiner_gesehen_hat_redet_keiner()
    {
        int Mal(double vertrauen, bool erkennt) { var k = Griffe.Welt(403); var l = k.Freie(3); Kennen(k, l); foreach (int w in l.Skip(1)) { Zuruecksetzen(k, w, l[0], vertrauen, 50); k.Bestand[w].Kletterer[Faehigkeit.Risiko] = erkennt ? 10 : 1; } var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, l[1], l); Feld<ICollection<(int, int)>>(k.Beziehungen, "_liessZurueck").Add((f.Nr, l[0])); Tue(k, k.Beziehungen, "RufNachTour", f, l); return Feld<int>(Rufe(k.Beziehungen, "RufVon", l[0])!, "Zurueckgelassen"); }
        Ist.Gleich(1, Mal(70, true), "sie haben es erkannt"); Ist.Gleich(1, Mal(20, false), "sie trauen es ihm zu"); int summe = 0; summe += Mal(70, false); Ist.Gleich(0, summe, "sie merken es nicht und vertrauen ihm");
    }

    [Pruefung]
    public static void C16_und_C17_man_merkt_was_sich_gezeigt_hat_und_kennt_leichte_Alleingaenge_in_der_Gegend()
    {
        var k = Griffe.Welt(404); int w = k.Freie(1)[0], ich = k.Spieler; Kennen(k, ich, w); var alle = k.Kern.Eigenschaften; var kl = k.Bestand[w].Kletterer; var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, w, w, ich); string vorher = string.Join(",", k.Beziehungen.KenntZuege(ich, w)); Tue(k, k.Beziehungen, "WarenZusammen", ich, w, f);
        Tue(k, k.Beziehungen, "Bemerkt", ich, w, f, new Bergergebnis(Array.Empty<int>(), null)); var p = Rufe(k.Beziehungen, "NimmPaar", ich, w)!; var sah = Feld<List<byte>>(p, ich < w ? "MerktA" : "MerktB"); Ist.Wahr(sah.Count <= 2, "höchstens zwei je Tour"); Ist.Wahr(sah.All(z => kl.Eigenschaften.Contains(z)), "nur was er wirklich ist"); string stand = Weltprobe.Stand(k); Ist.Gleich(stand, Weltprobe.Stand(Weltprobe.NeuGeladen(k)), "und es steht im Spielstand");
        // Drei leichte Alleingänge
        for (int i = 0; i < 3; i++) { var g = k.Fahrt(Eiger, 30 + i, 5, Fahrtart.Tour, w, w); Feld<Dictionary<int, IReadOnlyList<Kern.Karriere.Fern.Lernstoff>>>(k.Beziehungen, "_gelernt")[w] = new[] { new Kern.Karriere.Fern.Lernstoff(Faehigkeit.Fels, 2, 5) }; Tue(k, k.Beziehungen, "BekannteTat", g, new Bergergebnis(new[] { w }, k.Heute, g.Route), new[] { w }); }
        var t = Rufe(Feld<object>(k.Beziehungen, "_taten"), "Finde", w); Ist.Wahr(t is not null && (Feld<int>(t, "ArtenGegend") > 0 || Feld<int>(t, "Arten") > 0), "man erzählt es sich");
    }

    [Pruefung]
    public static void C28_wer_dabei_war_verraet_die_Tour_ohne_Genehmigung_nicht()
    {
        var k = Griffe.Welt(405); var l = k.Freie(3); Kennen(k, l); var treu = k.Kern.Eigenschaften.Finde("LOYAL")!; var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, l[0], l); typeof(Kletterer).GetProperty("Eigenschaften")!.SetValue(k.Bestand[l[2]].Kletterer, k.Bestand[l[2]].Kletterer.Eigenschaften.Append(treu.Nr).Distinct().ToList()); int auf = 0; k.Verteiler.Hoere<TrickAufgeflogen>("t", _ => auf++);
        k.Verteiler.Schritt(() => k.Expeditionen.GehHeimlich(f.Nr)); Ist.Wahr(k.Expeditionen.IstHeimlich(f.Nr), "niemand weiß davon"); if (!f.Leute.Contains(l[2])) k.Verteiler.Schritt(() => k.Fahrten.Dazu(f, l[2])); k.Verteiler.Schritt(() => k.Beziehungen.MerkeTrick(l[0], l[1], Trick.OpferBeschuldigen, new[] { l[2] }, f.Nr)); Ist.Gleich(0, auf, "wer dabei war, schweigt erst einmal");
        int fremd = k.Freie(6).First(w => !l.Contains(w)); typeof(Kletterer).GetProperty("Eigenschaften")!.SetValue(k.Bestand[fremd].Kletterer, k.Bestand[fremd].Kletterer.Eigenschaften.Append(treu.Nr).Distinct().ToList()); k.Verteiler.Schritt(() => k.Beziehungen.MerkeTrick(l[0], l[1], Trick.OpferBeschuldigen, new[] { fremd }, f.Nr)); Ist.Gleich(1, auf, "wer nicht dabei war, sagt es gleich");
    }

    [Pruefung]
    public static void B9_die_Figur_sagt_vorher_dass_sie_das_nie_taete()
    {
        var k = Griffe.Welt(406); k.Kern.Texte.WaehleSprache("de"); int w = k.Freie(1)[0]; Kennen(k, k.Spieler, w); bool nie = k.Beziehungen.NieMeineArt(Trick.FalschesErzaehlen, w, Eiger); string S(string a) => k.Kern.Texte.Hole(TextRef.Von("karriere_beziehungen." + a, ("wer", "X"), ("nie", nie ? 1 : 0)));
        Ist.Wahr(nie, "gegen einen Bekannten ohne großes Ziel"); Ist.Wahr(S("antwort_leichter_als_wahr").Contains("nie"), S("antwort_leichter_als_wahr")); nie = false; Ist.Wahr(!S("antwort_leichter_als_wahr").Contains("nie"), "sonst steht nichts da");
    }

    [Pruefung]
    public static void B10_wer_das_Versprechen_bricht_wird_zur_Rede_gestellt()
    {
        var k = Griffe.Welt(407); int ich = k.Spieler, w = k.Freie(1)[0]; Kennen(k, ich, w); var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, ich, ich, w); k.Verteiler.Schritt(() => k.Beziehungen.BrichtAbsprache(ich, w, f.Nr)); var q = k.Offen("beziehungen/zur_rede"); Ist.Wahr(q is not null && q!.Text.Schluessel.EndsWith("gegendieabsprache"), "er stellt den Spieler zur Rede: " + q?.Text); Ist.Wahr(k.Kern.Texte.Hole(q!.Text).Length > 5, "mit einem Satz");
        double vorher = k.Beziehungen.Sympathie(w, ich); k.Fragen.Beantworte(q.Nr, 0); Ist.Wahr(k.Beziehungen.Sympathie(w, ich) < vorher + 20, "und es hat Folgen");
        k.Verteiler.Schritt(() => k.Beziehungen.BrichtAbsprache(w, ich, f.Nr)); Ist.Wahr(k.Offen("beziehungen/opfer") is not null, "umgekehrt kann der Spieler sich wehren");
    }

    [Pruefung]
    public static void B13_wer_das_Ueberleben_vorwirft_macht_sich_unbeliebt()
    {
        var k = Griffe.Welt(408); int ich = k.Spieler; var l = k.Freie(3); Kennen(k, l.Append(ich).ToArray()); foreach (int w in l) Zuruecksetzen(k, w, ich, 60, 60); var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, ich, ich, l[0]); Tue(k, k.Beziehungen, "WirftUeberlebenVor", ich, l[0], f.Nr);
        foreach (int w in l) Ist.Wahr(k.Beziehungen.Sympathie(w, ich) < 60, "jeder mag ihn weniger: " + k.Beziehungen.Sympathie(w, ich)); Ist.Wahr(k.Tagebuch().Contains("karriere_beziehungen.vorwurf_von_dir"), "und es steht da");
    }

    [Pruefung]
    public static void B25_nach_einer_Tour_kann_er_sich_als_Mentor_anbieten()
    {
        var k = Griffe.Welt(409, 200); int ich = k.Spieler; var s = k.Freie(200, w => k.Bestand.Alter(w) < 28 && k.Beziehungen.Mentor(w) is null && k.Planung.Bedeutung(w) != Bedeutung.Hobby).First(); var kl = k.Bestand[ich].Kletterer; kl.Geburtstag = k.Bestand[s].Kletterer.Geburtstag.AddYears(-12); foreach (var x in Enum.GetValues<Faehigkeit>()) kl[x] = 9; foreach (var x in new[] { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer, Faehigkeit.Hoehe }) k.Bestand[s].Kletterer[x] = 4;
        Ist.Wahr(k.Beziehungen.Hindernis(Bitte.Lehren, s) is not null, "ohne gemeinsame Tour nicht"); var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, ich, ich, s); Tue(k, k.Beziehungen, "WarenZusammen", ich, s, f); Ist.Gleich(null, k.Beziehungen.Hindernis(Bitte.Lehren, s)?.Schluessel, "danach ja"); k.Verteiler.Schritt(() => k.Beziehungen.BietetMentor(s)); Ist.Wahr(k.Beziehungen.Schuetzlinge(ich).Contains(s), "er ist sein Schützling");
    }

    [Pruefung]
    public static void B26_ueber_einen_gemeinsamen_Freund_darf_er_fragen()
    {
        var k = Griffe.Welt(410, 120); int ich = k.Spieler; var l = k.Freie(2, w => !k.Beziehungen.Kennt(ich, w) && !k.Beziehungen.Bekannte(ich).Any(x => k.Beziehungen.Kennt(x, w))); int freund = l[0], fremd = l[1]; Ist.Wahr(!k.Beziehungen.DarfFragen(ich, fremd) || k.Ruhm.Ansehen(ich) >= 300, "niemand kennt beide"); Kennen(k, ich, freund); Kennen(k, freund, fremd);
        Zuruecksetzen(k, freund, ich, 40, 60); Ist.Wahr(!k.Beziehungen.DarfFragen(ich, fremd), "der Freund traut ihm nicht"); Zuruecksetzen(k, freund, ich, 60, 60); k.Bestand[fremd].Kletterer.Land = k.Bestand[ich].Kletterer.Land; Ist.Wahr(k.Beziehungen.DarfFragen(ich, fremd), "jetzt darf er"); Zuruecksetzen(k, freund, fremd, 70, 95); Zuruecksetzen(k, ich, freund, 90, 95); k.Bestand[fremd].Kletterer[Faehigkeit.Fels] = 9; k.Bestand[fremd].Kletterer[Faehigkeit.Eis] = 9; k.Bestand[fremd].Kletterer[Faehigkeit.Hoehe] = 9;
        var ab = k.Heute.AddDays(60); Ist.Wahr(k.Planung.WerKaemeMit(ich, Eiger, "", ab, ab.AddDays(5)).Any(m => m.Wer == fremd), "und er steht in der Auswahl"); string vorher = Weltprobe.Stand(k); k.Planung.WerKaemeMit(ich, Eiger, "", ab, ab.AddDays(5)); Ist.Gleich(vorher, Weltprobe.Stand(k), "das Ansehen der Seite ändert nichts");
    }

    [Pruefung]
    public static void C4_wer_nach_einem_Bild_fragt_verraet_seinen_Plan()
    {
        var k = Griffe.Welt(411); int w = k.Freie(1)[0]; Kennen(k, k.Spieler, w); int hoert = 0; k.Verteiler.Hoere<PlanVerraten>("t", m => { if (m.Ziel == Eiger) hoert++; }); k.Verteiler.Schritt(() => k.Geld.BitteUmBild(k.Spieler, w, Eiger, "nord")); Ist.Gleich(1, hoert, "er weiß jetzt davon");
    }

    [Pruefung]
    public static void C5_warum_er_mitkommt_sagt_er_erst_ab_Sympathie_68()
    {
        var k = Griffe.Welt(412); int w = k.Freie(1)[0]; Kennen(k, k.Spieler, w); string Sagt() => Kern.Karriere.Planung.Planungstexte.Sagt(k, new Mitkommer(w, true, Neingrund.Keiner, Jagrund.Ziel)).Schluessel; Zuruecksetzen(k, w, k.Spieler, 60, 60); Ist.Gleich("karriere_planung.ja_ohne_grund", Sagt(), "vorher nicht"); Zuruecksetzen(k, w, k.Spieler, 75, 75); Ist.Gleich("karriere_planung.ja_ziel", Sagt(), "dann schon");
        Ist.Gleich("karriere_planung.nein_keinelust", Kern.Karriere.Planung.Planungstexte.Sagt(k, new Mitkommer(w, false, Neingrund.KeineLust, Jagrund.Keiner)).Schluessel, "warum er absagt, sagt er immer");
    }

    [Pruefung]
    public static void C25_auf_ein_Geruecht_kann_man_antworten()
    {
        var k = Griffe.Welt(413); int ich = k.Spieler, w = k.Freie(1)[0]; Kennen(k, ich, w); Zuruecksetzen(k, w, ich, 80, 90); foreach (var x in new[] { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Hoehe }) k.Bestand[ich].Kletterer[x] = 9; var f = k.Fahrt(Eiger, 60, 5, Fahrtart.Tour, w, w); k.Verteiler.Schritt(() => k.Vormerkliste.Merke(k.Heute.AddDays(1), "ruhm/geruecht", ich, f.Nr)); var q = k.Bis("ruhm/geruecht", 3); Ist.Wahr(q is not null, "es wird gefragt"); Ist.Gleich(3, q!.Antworten.Count, "drei Antworten"); k.Fragen.Beantworte(q.Nr, 0); k.Weiter(1); Ist.Wahr(f.Leute.Contains(ich), "er ist dabei"); Ist.Wahr(k.Tagebuch().Contains("karriere_ruhm.geruecht_ja"), "und er erfährt es");
    }
}
