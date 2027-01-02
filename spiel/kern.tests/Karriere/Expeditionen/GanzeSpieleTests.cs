using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Jede Frage dieses Themas kommt in einer Karriere vor, die von der Einladung oder dem eigenen Plan bis zur Heimkehr durchläuft. Ohne Seiten, die Welt läuft Tag für Tag, niemand hilft nach. Verein, Auftrag, Gast und Beben stehen in ihren eigenen Prüfungen.</summary>
public static class GanzeSpieleTests
{
    private const string Pumori = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_PUMORI";
    private static Fahrt Eigene(Karrierewelt k, int ich, int[] mit, string ziel, int monate) { Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Projekt, ziel, "", k.Heute.AddMonths(monate), 40, 3000, mit))); return f ?? throw new PruefungFehlt("er kann nichts planen"); }
    private static int Wahl(Karrierefrage q, params string[] will) { for (int i = 0; i < q.Antworten.Count; i++) if (will.Contains(q.Antworten[i].Schluessel["karriere_expeditionen.".Length..])) return i; return q.Vorschlag; }
    /// <summary>Läuft bis heim. Gibt die Fragen in ihrer Reihenfolge zurück und prüft, dass er danach frei ist und wieder planen kann.</summary>
    private static List<string> Durch(Karrierewelt k, int ich, Fahrt f, params string[] will)
    {
        var l = BisHeim(k, f, q => q.Art.StartsWith("expeditionen/", StringComparison.Ordinal) ? Wahl(q, will) : null).Where(s => s.StartsWith("expeditionen/", StringComparison.Ordinal)).Select(s => s["expeditionen/".Length..]).Distinct().ToList(); for (int i = 0; i < 5; i++) k.Weiter(1); foreach (var q in k.Fragen.Offen.Where(q => q.Art.StartsWith("expeditionen/", StringComparison.Ordinal)).ToArray()) { l.Add(q.Art["expeditionen/".Length..]); k.Fragen.Beantworte(q.Nr, Wahl(q, will)); }
        if (k.SpielerLebt) Ist.Wahr(k.Fahrten.Laufende(ich) is null || k.Fahrten.Laufende(ich) != f, "danach ist er wieder frei"); return l;
    }
    private static void Kommt(List<string> l, params string[] arten) { foreach (string a in arten) Ist.Wahr(l.Contains(a), $"die Frage {a} kommt vor, es kamen {string.Join(", ", l)}"); Console.WriteLine("  " + string.Join(", ", l)); }
    private static void Heim(Fahrt f) => Ist.Gleich(Fahrtstand.Vorbei, f.Stand, "bis zur Heimkehr, geplant war " + f.Abreise);

    [Pruefung]
    public static void Eingeladen_verhandelt_mitgefahren_und_heim()
    {
        // Der fremde Leiter darf zum Preiswunsch nein sagen oder vor der Abreise verletzt ausfallen (dann platzt die Fahrt nach den Regeln); dann zählt die nächste Welt.
        for (int saat = 5; ; saat++)
        {
            var (k, ich, l, fr) = Lage(saat: saat); var f = Plane(k, l, fr.Take(2).Prepend(l).ToArray(), Pumori, Expeditionsart.Unterstuetzt, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, ich)); Antworte(k, Offen(k, "einladung"), "will_umsonst"); k = Weltprobe.NachDemLaden(k); f = k.Fahrten.Finde(f.Nr)!; var g = Durch(k, ich, f, "sagt_zu"); Kommt(g, "einladung"); 
            if (saat < 12 && (!f.Leute.Contains(ich) || f.Stand == Fahrtstand.Geplatzt && !k.Leute.KannKlettern(f.Leiter))) continue;
            Heim(f); Ist.Wahr(f.Leute.Contains(ich) || !k.SpielerLebt, "er war dabei");
            return;
        }
    }

    [Pruefung]
    public static void Selbst_geplant_mit_Leuten_Antrag_Material_und_Rest()
    {
        var (k, ich, _, fr) = Lage(400000, 5); var f = Eigene(k, ich, new[] { fr[0] }, Pumori, 16); var l = Durch(k, ich, f, "art_3", "naechster_termin", "beantragen", "mit_schiff", "fehlt_trotzdem", "lagern"); Kommt(l, "art", "wen", "antrag", "material", "einlagern"); Heim(f); if (k.SpielerLebt) Ist.Gleich(1, k.Expeditionen.Eingelagertes(ich).Count, "sein Material liegt dort");
    }

    [Pruefung]
    public static void Einer_ohne_Geld_kommt_umsonst_mit()
    {
        var (k, ich, _, fr) = Lage(400000); int arm = Mensch(k, 9, 3000, "UNEMPLOYED"); Freunde(k, ich, arm); var f = Plane(k, ich, new[] { ich, fr[0] }, Pumori, Expeditionsart.Unterstuetzt, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, arm)); var l = Durch(k, ich, f, "naechster_termin", "beantragen", "einverstanden", "fehlt_trotzdem"); Kommt(l, "gegenangebot"); Heim(f); Ist.Wahr(f.Leute.Contains(arm) || !k.Bestand.Lebt(arm), "er war dabei");
    }

    [Pruefung]
    public static void Zu_wenige_Leute_und_trotzdem_gefahren()
    {
        var (k, ich, _, fr) = Lage(400000); var f = Plane(k, ich, new[] { ich, fr[0], fr[1] }, Pumori, Expeditionsart.Selbststaendig, 16); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); var l = Durch(k, ich, f, "beantragen", "fehlt_trotzdem", "mit_schiff"); Kommt(l, "antrag", "fehlt"); Heim(f);
    }

    [Pruefung]
    public static void Zu_spaet_beantragt_naechster_Termin_und_hin()
    {
        var (k, ich, _, fr) = Lage(400000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 9); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); var l = Durch(k, ich, f, "naechster_termin", "beantragen", "fehlt_trotzdem"); Kommt(l, "leer", "antrag"); Heim(f);
    }

    [Pruefung]
    public static void Er_schreibt_einen_Leiter_an_und_faehrt_mit()
    {
        var (k, ich, l, fr) = Lage(100000); var f = Plane(k, l, fr.Take(2).Prepend(l).ToArray(), Pumori, Expeditionsart.Belagerung, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, new Vorsatz(4, Pumori))); Innen.Tue(k, k.Expeditionen, "HoertDavon", f); var q = k.Offen("expeditionen/anschreiben") ?? throw new PruefungFehlt("er kommt nicht auf die Idee"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "als_teilnehmer"); var g = Durch(k, ich, f, "sagt_zu"); Heim(f); Ist.Wahr(f.Leute.Contains(ich) || !k.SpielerLebt, "er durfte mit: " + string.Join(", ", g));
    }

    [Pruefung]
    public static void Ohne_Genehmigung_einmal_erwischt_und_einmal_oben()
    {
        bool strafe = false, erzaehlt = false; for (long s = 3; s < 40 && !(strafe && erzaehlt); s++)
        {
            var (k, ich, _, fr) = Lage(300000, 2, s); foreach (int w in fr) { Zuege(k, w, "Verantwortungslos", "Waghalsig", "Unabhängig"); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(w, new Vorsatz(4, Pumori))); } Fahrt f; try { f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Alpinstil, 3); } catch (PruefungFehlt) { continue; /* in dieser Welt hat ein Freund schon etwas vor */ } Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.GehHeimlich(f.Nr)); if (f.Stand != Fahrtstand.Geplant) continue; var l = Durch(k, ich, f, "strafe_zahlen", "erzaehlen"); if (f.Stand != Fahrtstand.Vorbei) continue; strafe |= l.Contains("strafe"); erzaehlt |= l.Contains("erzaehlen"); Console.WriteLine($"  Welt {s}: {string.Join(", ", l)}");
        }
        Ist.Wahr(strafe, "einmal erwischt, bestraft und heim"); Ist.Wahr(erzaehlt, "einmal oben, heim und erzählt");
    }

    [Pruefung]
    public static void Als_Fuehrer_einer_Firma_bis_heim()
    {
        var (k, ich, _, _) = Lage(20000); foreach (var x in k.Fahrten.Alle.ToArray()) if (x.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter)); VereinTests.Am(k, new DateOnly(1996, 1, 2)); var name = Innen.Feld<object>(k.Ruhm, "_name"); Innen.Setze(name.GetType().GetProperty("Item")!.GetValue(name, new object[] { ich })!, "Lebenswerk", 5000.0); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, Kern.Karriere.Geld.Berufe.Bergfuehrer, 1000); Innen.Tue(k, k.Expeditionen, "FirmenImJanuar"); Antworte(k, Offen(k, "firma"), "firma_ja"); var f = k.Fahrten.Von(ich).Single(x => k.Expeditionen.Firmenfahrt(x.Nr)); int vor = k.Geld.Konto(ich); Durch(k, ich, f); Heim(f); if (k.SpielerLebt) Ist.Wahr(k.Geld.Konto(ich) > vor, "mit Lohn");
    }

    [Pruefung]
    public static void Ein_Hochtraeger_faellt_auf_und_alle_kommen_heim()
    {
        var (k, ich, _, fr) = Lage(400000, 6); k.Bestand[ich].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = 10; var f = Plane(k, ich, fr.Append(ich).ToArray(), k.Regeln.Berge.Alle.First(b => b.Name == "Cho Oyu").Id, Expeditionsart.Belagerung, 16); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); bool los = false; k.Verteiler.Hoere<AmBergAngekommen>("pruefung", m => { if (m.Fahrt == f && !los) { los = true; k.Vormerkliste.Merke(k.Heute.AddDays(9), "expeditionen/hochtraeger", 0, f.Nr, "talent"); } }); var l = Durch(k, ich, f, "beantragen", "hochtraeger_ja", "fehlt_trotzdem"); Kommt(l, "hochtraeger"); Heim(f); if (k.SpielerLebt) Ist.Wahr(k.Bestand.Alle.Any(p => p.Art == Personenart.Hochtraeger && k.Beziehungen.Kennt(ich, p.Nummer)), "er kennt ihn danach");
    }

    [Pruefung]
    public static void Aus_dem_Osten_in_den_Westen_und_wieder_heim()
    {
        var (k, ich, _, _) = Lage(5000); string alt = k.Bestand[ich].Kletterer.Land; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("POLISH", "Zakopane"); k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, alt)); string eiger = k.Regeln.Berge.Alle.First(b => b.Name == "Eiger").Id; Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, eiger, "", ich, new[] { ich }, k.Heute.AddDays(200), 10)).Fahrt); Raeume(k); var l = Durch(k, ich, f!, "westen_heim"); Kommt(l, "westen"); Heim(f!); Ist.Gleich("POLISH", k.Bestand[ich].Kletterer.Land, "er ist wieder zuhause");
    }
}
