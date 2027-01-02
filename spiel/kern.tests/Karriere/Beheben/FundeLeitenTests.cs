using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Expeditionen;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-LÜCKEN Teil C und WM-FUNDE Zeile 4: das Leiten und der Staat. Die Kürzel sind die aus den Berichten.</summary>
public static class FundeLeitenTests
{
    private const string Pumori = Karrierestart.Pumori;
    private static void Antworten(Karrierewelt k, string ausser) { foreach (var q in k.Fragen.Offen.Where(q => q.Art != ausser).ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
    private static Karrierefrage? BisFrage(Karrierewelt k, string art, int tage) { for (int i = 0; i < tage && k.Offen(art) is null; i++) { k.Weiter(1); Antworten(k, art); } return k.Offen(art); }

    [Pruefung]
    public static void F9_und_B1_wer_erzaehlen_will_verhandelt_ueber_die_Rechte()
    {
        foreach (bool gibtNach in new[] { true, false })
        {
            var (k, ich, _, fr) = Lage(200000); int er = fr[0]; Zuege(k, er, "Stolz"); var f = Plane(k, ich, new[] { ich }, Pumori, Expeditionsart.Alpinstil, 9, 45, 3); Raeume(k); k.Verteiler.Schritt(() => k.Geld.SetzeRechte(f.Nr, Rechtestufe.AllesDemLeiter)); Ist.Wahr(k.Geld.WillMehrRechte(f.Nr, er), "ihm sind die Rechte wichtig");
            k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, er)); var q = BisFrage(k, "expeditionen/rechte", 60); Ist.Wahr(q is not null, "er fragt nach"); Console.WriteLine("       " + Satz(k, q!)); k.Fragen.Beantworte(q!.Nr, gibtNach ? 0 : 1); k.Weiter(1);
            Ist.Gleich((gibtNach, gibtNach ? Rechtestufe.AllesDemLeiter - 1 : Rechtestufe.AllesDemLeiter), (f.Leute.Contains(er), k.Geld.Rechte(f.Nr)), "nachgeben gilt für alle, sonst kommt er nicht");
        }
    }

    [Pruefung]
    public static void B4_der_Leiter_bietet_an_was_er_will()
    {
        var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, new[] { ich }, Pumori, Expeditionsart.Alpinstil, 9, 45, 3); Raeume(k); int vorher = k.Expeditionen.Anteil(f.Nr, k.Expeditionen.Uebliches(f.Nr, fr[0])); var frei = new Absprache(Beitragsart.Eingeladen); Ist.Gleich((true, 0), (vorher > 0, k.Expeditionen.Anteil(f.Nr, frei)), "eingeladen zahlt er nichts");
        k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, fr[0], frei)); for (int i = 0; i < 60 && !f.Leute.Contains(fr[0]); i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/wen" ? q.Antworten.Count - 1 : q.OhneAntwort); }
        Ist.Wahr(f.Leute.Contains(fr[0]), "er kommt mit"); Ist.Gleich(Beitragsart.Eingeladen, k.Expeditionen.Abgemacht(f.Nr, fr[0])!.Geld, "zu dem, was ausgemacht ist");
    }

    [Pruefung]
    public static void B15_vor_dem_Umbuchen_wird_gefragt()
    {
        foreach (bool ja in new[] { true, false })
        {
            var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, fr.Append(ich).ToArray(), k.Regeln.Berge.Alle.First(b => b.Name == "Rakaposhi").Id, Expeditionsart.Selbststaendig, 18); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); Antworte(k, Offen(k, "antrag"), "beantragen");
            for (int i = 0; i < 40 && !k.Expeditionen.DarfLos(f.Nr); i++) { k.Weiter(1); Antworten(k, ""); } Raeume(k); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "erteilt"); int geld = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Fahrten.Verschiebe(f, f.Abreise.AddYears(1)));
            var q = k.Offen("expeditionen/umbuchen"); Ist.Wahr(q is not null, "er wird gefragt"); Ist.Gleich(geld, k.Geld.Konto(ich), "noch ist nichts bezahlt"); if (ja) Console.WriteLine("       " + Satz(k, q!)); k.Fragen.Beantworte(q!.Nr, ja ? 0 : 1); Ist.Gleich((ja ? 1000 : 2000, ja), (geld - k.Geld.Konto(ich), k.Expeditionen.DarfLos(f.Nr)), "die halbe Gebühr und gültig, oder die ganze ist weg");
        }
    }

    [Pruefung]
    public static void B5_am_Berg_entscheidet_der_Spieler_ob_sie_sich_zusammentun()
    {
        foreach (bool ja in new[] { true, false })
        {
            var (k, ich, leiter, fr) = Lage(200000); Zuege(k, leiter); var neu = k.Regeln.Berge.Alle.First(b => k.Fern.HatBlatt(b.Id) && !k.Ruhm.SchonGeschafft(b.Id) && b.Id != Pumori && k.Fern.Routen(b.Id).Any(r => !r.InDerWand)).Id;
            var g = k.Fahrt(neu, 30, 20, Fahrtart.Tour, leiter, leiter, fr[0]); var f = k.Fahrt(neu, 30, 20, Fahrtart.Tour, ich, ich, fr[1]); Raeume(k); var am = Rufe(k.Zeit, "Bei", neu) as List<int>; am!.Add(g.Nr); am.Add(f.Nr); Setze(g, "<Stand>k__BackingField", Fahrtstand.AmBerg); Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg);
            Ist.Gleich(Kern.AndereTeams.Zielart.AlsErster, k.Planung.WasWillTeam(f), "unbestiegen"); var gemeldet = new List<KonkurrenzAmBerg>(); k.Verteiler.Hoere<KonkurrenzAmBerg>("probe", m => gemeldet.Add(m)); Tue(k, k.Zeit, "SindAndereDa", f); var q = k.Offen("zeit/zusammen"); Ist.Wahr(q is not null, "er wird gefragt"); Ist.Gleich(0, gemeldet.Count, "noch ist nichts entschieden"); if (ja) Console.WriteLine("       " + Satz(k, q!));
            k.Fragen.Beantworte(q!.Nr, ja ? 0 : 1); Ist.Gleich(ja, gemeldet.Single().Zusammen, "es gilt, was er sagt");
        }
    }

    [Pruefung]
    public static void C7_jeder_weitere_Sturmtag_im_Zelt_zaehlt_noch_einmal()
    {
        using var k = MountainMaster.Tests.AndereTeams.TeamHilfe.Kern(); var leute = MountainMaster.Tests.AndereTeams.TeamHilfe.Leute(k, 2, 7).Select(n => k.Mitglied(n, new Kern.Bewegung.Ausstattung())).ToArray(); int mit = 0; for (int s = 1; s < 60; s++)
        {
            var z = new Kern.Leiten.Zusammenhalt(); var wie = new List<(Kern.Leiten.Folgeart, double)>(); void Folge(int a, int b, Kern.Leiten.Folgeart w, double m) => wie.Add((w, m)); z.Schwer(Kern.Leiten.Tourlage.Sturmtage, leute, k.Beziehungsregeln, new Zufall(s), Folge, (_, _, _) => { }); int erst = wie.Count; var y = new Kern.Leiten.Zusammenhalt(); y.Laden(z.Speichern()); y.NochEinTag(leute, Folge);
            if (erst == 0) { Ist.Gleich(0, wie.Count, "war nichts, kommt nichts dazu"); continue; } mit++; Ist.Gleich((wie[0].Item1, 1.0 / 3), wie[^1], "dasselbe noch einmal zu einem Drittel"); Ist.Gleich(2, wie.Count, "je Tag einmal");
        }
        Ist.Wahr(mit > 0, "es kommt vor");
    }

    [Pruefung]
    public static void B8_will_das_Kind_nicht_wird_er_gefragt()
    {
        foreach (bool zwingt in new[] { false, true })
        {
            var k = Griffe.Welt(611); int ich = k.Spieler; k.Verteiler.Melde(new KindGeboren(ich, 1)); var l = Feld<System.Collections.IList>(k.Ruhm, "_kinder"); for (int n = 0; n < l.Count; n++) { var x = l[n]!; l[n] = Activator.CreateInstance(x.GetType(), Feld<int>(x, "Nummer"), k.Heute.AddYears(-12).DayNumber, Feld<int>(x, "Wer")); } Feld<List<int>>(k.Leben(ich), "Kinder").Clear(); Feld<List<int>>(k.Leben(ich), "Kinder").Add(k.Heute.AddYears(-12).DayNumber);
            var ks = Rufe(k.Leute, "Findekind", ich, 1)!; Setze(ks, "Geboren", k.Heute.AddYears(-10).DayNumber); Setze(ks, "Stufen", 1);
            Raeume(k); Karrierefrage? q = null; for (int m = 0; m < 60 && q is null; m++) { Tue(k, k.Beziehungen, "MitDemKind", "1", 1.0); q = k.Offen("beziehungen/kind_will_nicht"); if (q is null) for (int i = 0; i < 30; i++) { k.Weiter(1); Antworten(k, ""); } } Ist.Wahr(q is not null, "irgendwann will es nicht"); if (zwingt) Console.WriteLine("       " + Satz(k, q!)); int vorher = k.Merkposten(); k.Fragen.Beantworte(q!.Nr, zwingt ? 1 : 0);
            Ist.Gleich(zwingt, k.Tagebuch(vorher).Contains("karriere_beziehungen.kind_gezwungen"), "nur wer es mitnimmt"); Tue(k, k.Beziehungen, "MitDemKind", "1", 1.0); Ist.Wahr(k.Offen("beziehungen/kind_will_nicht") is null, "in diesem Monat fragt es nicht noch einmal");
        }
    }

    [Pruefung]
    public static void B2_und_B14_am_Berg_ein_kleineres_Ziel_suchen_und_einen_Antrag_machen()
    {
        Karrierewelt k = null!; var t = LueckenBTests.Auf(kern => k = Karrierestart.Bringe(kern, "expedition OBJ_ANDES_CORDILLERA_BLANCA_HUASCARAN_SUR")); int ich = k.Spieler; var f = k.SpielerAmBerg!; var werte = (Kern.Seiten.Spiel.Spielwerte)t.Kern.Werte; Kern.Leiten.Expedition? Ex() => Rufe(werte, "get_Ex") as Kern.Leiten.Expedition;
        t.Zeig(Karriereseitennamen.Reise); LueckenBTests.Druecke(t, "zum_berg"); for (int i = 0; i < 40 && Ex() is null; i++) { if (werte.Karrieremarsch is { } m) { for (int j = 0; j < 9 && m.Frage is not null; j++) LueckenBTests.Druecke(t, "wahl0"); } if (LueckenBTests.Knoepfe(t.Werte).Any(x => x["id"]!.GetValue<string>() == "tag_gehen")) LueckenBTests.Druecke(t, "tag_gehen"); else break; }
        t.Klick("los"); for (int i = 0; i < 9 && t.Drueber is not null; i++) { if (t.Drueber == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else t.Klick("schliessen"); } var ex = Ex(); Ist.Wahr(ex is not null, "sie sind im Basislager"); List<(int Nr, int Knopf, string Text)> Jetzt() => t.Werte["jetzt"]!.AsArray().SelectMany(x => x!["knoepfe"]!.AsArray().Select((y, i) => (x["nr"]!.GetValue<int>(), i, y!.ToJsonString()))).ToList();
        int er = f.Leute.First(w => w != ich); k.Bestand[er].Kletterer.Frau = !k.Bestand[ich].Kletterer.Frau; k.Paar(ich, er); var tour = Feld<object>(werte, "_t"); t.Zeig(Seitennamen.Expedition); var da = Jetzt(); Console.WriteLine($"  Partner {k.Beziehungen.PartnerNummer(ich)} {k.Beziehungen.Hindernis(Privatfrage.Heiraten)}\n       " + string.Join("\n       ", da));
        var a = da.First(x => x.Text.Contains("Propose")); t.Klick("jetzt", ("nr", a.Nr), ("knopf", a.Knopf)); Console.WriteLine("       " + string.Join(" / ", t.Werte["jetzt"]!.AsArray().Select(x => x!["titel"]))); Ist.Wahr(!Jetzt().Any(x => x.Text.Contains("Propose")), "einmal je Tour");
        Feld<List<Kern.Leiten.Haltegrund>>(tour, "Gruende").Add(Kern.Leiten.Haltegrund.ZeitReichtNicht); t.Zeig(Seitennamen.Expedition); var z = Jetzt().First(x => x.Text.Contains("easier goal")); t.Klick("jetzt", ("nr", z.Nr), ("knopf", z.Knopf)); Console.WriteLine("       " + t.Werte["titel"] + " " + t.Werte["antworten"]!.ToJsonString()); var soll = k.Planung.KleinereZiele(f.Nr, ex!.Heute.AddDays(1))[0]; t.Klick("antwort", ("nr", 0)); Ist.Wahr(ex.Stand != Kern.Leiten.Expeditionsstand.Laeuft || ex.ZiehtAb, "diese Expedition ist vorbei"); Ist.Gleich((soll.Ziel, soll.Route), Feld<SortedDictionary<int, (string, string)>>(k.Planung, "_danach")[f.Nr], "dorthin geht es danach");
        var b = Weltprobe.NachDemLaden(k); Ist.Gleich((soll.Ziel, soll.Route), Feld<SortedDictionary<int, (string, string)>>(b.Planung, "_danach")[f.Nr], "nach dem Laden noch da");
        k.Verteiler.Schritt(() => Rufe(k.Planung, "LeiterZiehtWeiter", f, new Bergergebnis(Array.Empty<int>(), null))); var neu = k.Fahrten.Von(ich).FirstOrDefault(x => x.Nr != f.Nr && x.Ziel == soll.Ziel); Ist.Wahr(neu is not null, "die neue Tour steht"); Console.WriteLine($"       {k.Regeln.Berge[neu!.Ziel].Name} {neu.Abreise}");
    }

    // ---- S F4, der Staat ----------------------------------------------------------------------------------------------------------------------------------

    private static (Karrierewelt K, int Ich) Kader()
    {
        var k = Weltprobe.Neu(1000, 7, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; string alt = k.Bestand[ich].Kletterer.Land; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("RUSSIAN", "Moskau"); for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 7; k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, alt)); k.Kern.Texte.WaehleSprache("de"); return (k, ich);
    }
    [Pruefung]
    public static void F4_der_Staat_fragt_und_Ablehnen_kostet()
    {
        var (k, ich) = Kader(); var q = BisFrage(k, "expeditionen/staat", 400); Ist.Wahr(q is not null, "er wird gefragt"); Console.WriteLine("       " + Satz(k, q!)); var f = k.Fahrten.Finde((int)q!.Zahl)!; Ist.Wahr(f.Leute.Contains(ich), "er ist eingeteilt"); int leute = f.Leute.Count, geld = k.Geld.Konto(ich), lohn = k.Geld.Lohn(ich); Ist.Wahr(lohn > 0, "er bekommt Lohn"); k.Geldstand(ich); k.Hat(ich, 5000); geld = k.Geld.Konto(ich);
        k.Fragen.Beantworte(q.Nr, 1); Ist.Gleich((false, leute, geld - lohn), (f.Leute.Contains(ich), f.Leute.Count, k.Geld.Konto(ich)), "ein anderer fährt, ein Monatslohn ist weg"); Ist.Wahr(k.SpielerLebt && k.Ruhm.Stand(ich) != Karrierestand.Rente, "noch ist er dabei");
        var w = Weltprobe.NachDemLaden(k); Ist.Wahr((bool)Rufe(w.Expeditionen, "Geweigert", ich)!, "der Staat vergisst es auch nach dem Laden nicht");
        var zweite = BisFrage(k, "expeditionen/staat", 360); if (zweite is null || k.Heute.Year != 1963) { Console.WriteLine("       keine zweite Fahrt im selben Jahr"); return; } Console.WriteLine("       " + Satz(k, zweite)); k.Fragen.Beantworte(zweite.Nr, 1); Ist.Wahr(k.Ruhm.Stand(ich) == Karrierestand.Rente, "beim zweiten Mal ist die Karriere vorbei");
    }
    [Pruefung]
    public static void F4_wer_verletzt_ist_zahlt_nichts()
    {
        var (k, ich) = Kader(); var q = BisFrage(k, "expeditionen/staat", 400)!; k.Fragen.NimmZurueck(q.Nr); var f = k.Fahrten.Finde((int)q.Zahl)!; k.Verteiler.Schritt(() => k.Leute.Verletze(ich, f.Abreise.AddMonths(2), 3)); k.Hat(ich, 5000); int geld = k.Geld.Konto(ich);
        if (!f.Leute.Contains(ich)) { Console.WriteLine("       er ist schon abgemeldet"); Ist.Gleich(geld, k.Geld.Konto(ich), "nichts bezahlt"); return; } Tue(k, k.Expeditionen, "Weigert", f, ich); Ist.Gleich((false, geld), (f.Leute.Contains(ich), k.Geld.Konto(ich)), "mit gutem Grund kostet es nichts"); Ist.Wahr(!(bool)Rufe(k.Expeditionen, "Geweigert", ich)!, "und zählt nicht");
    }
    [Pruefung]
    public static void N6_eine_schon_wartende_Frage_warnt_vor_dem_Ende()
    {
        var (k, ich) = Kader(); var q = BisFrage(k, "expeditionen/staat", 400)!; k.Hat(ich, 5000);
        var zweite = k.Fragen.Stelle("expeditionen/staat", q.Text, q.Antworten, 0, 0, k.Heute.AddDays(5), 0, q.Zahl); Ist.Gleich("karriere_expeditionen.staat_nein", zweite.Antworten[1].Schluessel, "vorher kostet es Lohn");
        k.Fragen.Beantworte(q.Nr, 1); Ist.Gleich("karriere_expeditionen.staat_nein_raus", k.Fragen.Finde(zweite.Nr)!.Antworten[1].Schluessel, "jetzt sagt der Knopf, dass es das Ende ist");
        var f = k.Fahrten.Alle.First(x => x.Stand == Fahrtstand.Geplant && x.Nr != q.Zahl); k.Fahrten.Dazu(f, ich); Tue(k, k.Expeditionen, "Weigert", f, ich);
        Ist.Wahr(k.Ruhm.Stand(ich) == Karrierestand.Rente, "die Karriere ist vorbei"); Ist.Wahr(k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_expeditionen.staat_raus"), "und das Tagebuch sagt warum");
    }
}
