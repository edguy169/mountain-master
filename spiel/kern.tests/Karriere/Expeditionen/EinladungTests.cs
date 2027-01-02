using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Einladen, verhandeln, zusagen und Wort halten (P84, P149, P232 bis P235).</summary>
public static class EinladungTests
{
    internal const string Pumori = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_PUMORI", ChoOyu = "OBJ_HIMALAYA_MAHALANGUR_HIMAL_CHO_OYU";
    private static (Karrierewelt K, int Ich, int Leiter, Fahrt F) Eingeladen(string ziel, Expeditionsart art, int geld = 60000, int mit = 2, string[]? zuege = null) { var (k, ich, l, fr) = Lage(geld, 4, 3, zuege); var f = Plane(k, l, fr.Take(mit).Prepend(l).ToArray(), ziel, art); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, ich)); return (k, ich, l, f); }

    [Pruefung]
    public static void In_der_Einladung_steht_alles_und_zusagen_heisst_mitfahren()
    {
        var (k, ich, l, f) = Eingeladen(Pumori, Expeditionsart.Unterstuetzt); var q = Offen(k, "einladung"); string s = Satz(k, q); Console.WriteLine("  " + s); foreach (string was in new[] { k.Bestand[l].Name, "Pumori", "Hochträger", " M, und die Reise", "Zugesagt haben schon" }) Ist.Wahr(s.Contains(was, StringComparison.Ordinal), was + " steht darin");
        Antworte(k, q, "sagt_zu"); Ist.Wahr(f.Leute.Contains(ich) && k.Expeditionen.Abgemacht(f.Nr, ich) is { Geld: Beitragsart.Geteilt }, "er ist dabei und zahlt seinen Teil");
        (k, ich, l, f) = Eingeladen(Pumori, Expeditionsart.Unterstuetzt); int v = (int)k.Beziehungen.Vertrauen(l, ich); q = Offen(k, "einladung"); k.Fragen.Beantworte(q.Nr, q.Antworten.Count - 1); Ist.Wahr(!f.Leute.Contains(ich) && (int)k.Beziehungen.Vertrauen(l, ich) == v, "eine Absage nimmt niemand übel");
    }

    [Pruefung]
    public static void Verhandeln_geht_einmal_hin_und_her()
    {
        // Umsonst mit: Der enge Freund zahlt es, wenn er das Geld hat, und dann ist auch die Reise frei
        var (k, ich, l, f) = Eingeladen(Pumori, Expeditionsart.Unterstuetzt); Antworte(k, Offen(k, "einladung"), "will_umsonst"); var q = Offen(k, "einladung"); Console.WriteLine("  " + Satz(k, q)); Ist.Wahr(q.Antworten.Count == 2 && Satz(k, q).Contains("einverstanden", StringComparison.Ordinal) || Satz(k, q).Contains("says yes", StringComparison.Ordinal), "er ist einverstanden, danach heißt es ja oder nein"); Antworte(k, q, "sagt_zu");
        Ist.Gleich(Beitragsart.Eingeladen, k.Expeditionen.Abgemacht(f.Nr, ich)!.Geld, "eingeladen"); { var e = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp")[f.Nr]!; int Preis(Beitragsart b) => (int)Innen.Rufe(k.Expeditionen, "Zahlt", f, e, new Absprache(b))!; Ist.Wahr(Preis(Beitragsart.Geteilt) > 0 && Preis(Beitragsart.Eingeladen) == 0 && Preis(Beitragsart.Pro) == 0, "wer eingeladen ist oder bezahlt wird, zahlt nichts in die Kasse"); } Ist.Wahr(k.Geld.ReiseFrei(f.Nr, ich), "die Reise zahlt er nicht"); int vorher = k.Geld.Konto(ich), leiter = k.Geld.Konto(l); for (int i = 0; i < 400 && f.Stand == Fahrtstand.Geplant; i++) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
        Ist.Wahr(k.Geld.Buchungen(ich).All(b => b.Was is not ("Reise" or "Traeger") || b.Betrag > -100), "nichts davon steht auf seinem Konto: " + string.Join(", ", k.Geld.Buchungen(ich).TakeLast(6).Select(b => b.Was + " " + b.Betrag)));
        // Ein Leiter ohne Geld sagt Nein, das erste Angebot gilt weiter
        (k, ich, l, f) = Eingeladen(Pumori, Expeditionsart.Unterstuetzt); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(l, "WEALTHY", 0); Antworte(k, Offen(k, "einladung"), "will_umsonst"); q = Offen(k, "einladung"); Ist.Wahr(Satz(k, q).Contains("doesn't have the money", StringComparison.Ordinal) || Satz(k, q).Contains("kein Geld", StringComparison.Ordinal), "dafür ist kein Geld da"); Antworte(k, q, "sagt_zu"); Ist.Gleich(Beitragsart.Geteilt, k.Expeditionen.Abgemacht(f.Nr, ich)!.Geld, "das alte Angebot");
        // Lohn bekommt nur, wen der Leiter braucht. Mit zu wenigen Leuten braucht er ihn
        (k, ich, l, f) = Eingeladen(ChoOyu, Expeditionsart.Belagerung); Antworte(k, Offen(k, "einladung"), "will_lohn"); q = Offen(k, "einladung"); Antworte(k, q, "sagt_zu"); var a = k.Expeditionen.Abgemacht(f.Nr, ich)!; Console.WriteLine($"  Lohn {a.Geld} {a.Betrag} M"); Ist.Wahr(a.Geld == Beitragsart.Pro && a.Betrag is >= 1000 and <= 10000, "er bekommt Geld");
        // Ein fester Platz und nur bis ins Basislager
        (k, ich, l, f) = Eingeladen(ChoOyu, Expeditionsart.Belagerung); Antworte(k, Offen(k, "einladung"), "will_gipfel"); q = Offen(k, "einladung"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "sagt_zu"); Ist.Gleich(Hoehengrenze.Gipfelteam, k.Expeditionen.Abgemacht(f.Nr, ich)!.Hoehe, "fester Platz");
        (k, ich, l, f) = Eingeladen(ChoOyu, Expeditionsart.Belagerung); Antworte(k, Offen(k, "einladung"), "will_unten"); Antworte(k, Offen(k, "einladung"), "sagt_zu"); a = k.Expeditionen.Abgemacht(f.Nr, ich)!; Ist.Wahr(a.Hoehe == Hoehengrenze.NurBasislager && a.Aufgabe is Aufgabe.Funk or Aufgabe.Beobachter, "mit einem Posten unten");
    }

    /// <summary>Jede Forderung, die dasteht, bringt etwas anderes. Was der Leiter ohnehin ablehnen müsste, steht nicht da.</summary>
    [Pruefung]
    public static void Jede_Forderung_die_dasteht_bringt_etwas_Eigenes()
    {
        string[] Wahl(Karrierefrage q) => q.Antworten.Select(a => a.Schluessel[(a.Schluessel.IndexOf('.') + 1)..]).ToArray(); var alle = new HashSet<string>(StringComparer.Ordinal);
        foreach (int geld in new[] { 0, 60000 }) foreach (string wahl in new[] { "will_umsonst", "will_lohn", "will_gipfel", "will_unten" })
        {
            var (k, ich, l, fr) = Lage(60000, 4, 3); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(l, "WEALTHY", geld); var f = Plane(k, l, fr.Take(2).Prepend(l).ToArray(), ChoOyu, Expeditionsart.Belagerung); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, ich)); var q = Offen(k, "einladung"); var da = Wahl(q); Ist.Wahr(da.Contains("sagt_zu") && da.Contains("sagt_ab"), "ja und nein gehen immer"); if (geld == 0) Ist.Wahr(!da.Contains("will_umsonst") && !da.Contains("will_lohn"), "ein Leiter ohne Geld zahlt niemandem etwas: " + string.Join(", ", da)); if (!da.Contains(wahl)) continue;
            alle.Add(wahl); Antworte(k, q, wahl); q = Offen(k, "einladung"); Ist.Gleich(2, Wahl(q).Length, "danach heißt es ja oder nein"); Antworte(k, q, "sagt_zu"); var a = k.Expeditionen.Abgemacht(f.Nr, ich)!; Ist.Wahr(wahl switch { "will_umsonst" => a.Geld == Beitragsart.Eingeladen, "will_lohn" => a.Geld == Beitragsart.Pro, "will_gipfel" => a.Hoehe == Hoehengrenze.Gipfelteam, _ => a.Hoehe == Hoehengrenze.NurBasislager }, wahl + " steht jetzt in der Abmachung: " + a);
        }
        Ist.Wahr(alle.Count >= 3, "die Forderungen kommen vor: " + string.Join(", ", alle));
    }

    [Pruefung]
    public static void Mehr_Gipfelplaetze_als_geplant_versprechen_nur_Egoisten()
    {
        foreach (bool ego in new[] { false, true })
        {
            var (k, ich, l, fr) = Lage(60000, 5, 3, ego ? new[] { "Egoistisch" } : null); var f = Plane(k, l, fr.Prepend(l).ToArray(), ChoOyu, Expeditionsart.Belagerung); var plan = k.Expeditionen.Von(f.Nr)!; k.Verteiler.Schritt(() => k.Expeditionen.Stelle(f.Nr, plan, fr.Take(4).ToDictionary(w => w, _ => new Absprache(Beitragsart.Geteilt, 0, Aufgabe.Klettern, Hoehengrenze.Gipfelteam)))); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, ich)); Ist.Gleich(ego, Offen(k, "einladung").Antworten.Any(a => a.Schluessel.EndsWith("will_gipfel", StringComparison.Ordinal)), "verlangen kann er nur, was der Leiter gibt"); if (ego) Antworte(k, Offen(k, "einladung"), "will_gipfel"); Antworte(k, Offen(k, "einladung"), "sagt_zu"); Ist.Gleich(ego, k.Expeditionen.Abgemacht(f.Nr, ich)!.Hoehe == Hoehengrenze.Gipfelteam, ego ? "der Egoist verspricht den fünften Platz" : "vier Plätze, mehr gibt es nicht");
        }
    }

    [Pruefung]
    public static void Ein_gebrochenes_Versprechen_kostet_Vertrauen_ausser_mit_gutem_Grund()
    {
        double Danach(bool oben, int verletzt, bool zuviel)
        {
            var (k, ich, l, fr) = Lage(); var f = Plane(k, l, fr.Append(ich).Prepend(l).ToArray(), ChoOyu, Expeditionsart.Belagerung); var fest = new Absprache(Beitragsart.Geteilt, 0, Aufgabe.Klettern, Hoehengrenze.Gipfelteam); Zuege(k, ich, "Stur"); k.Verteiler.Schritt(() => k.Expeditionen.Stelle(f.Nr, k.Expeditionen.Von(f.Nr)!, (zuviel ? fr.Append(ich) : new[] { ich }).ToDictionary(w => w, _ => fest)));
            k.Beziehungen.Aendere(ich, l, -30, -30); double vor = k.Beziehungen.Vertrauen(ich, l) + k.Beziehungen.Sympathie(ich, l); var x = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp")[f.Nr]!; if (verletzt > 0) Innen.Feld<SortedDictionary<int, int>>(x, "Verletzt")[ich] = verletzt; Innen.Tue(k, k.Expeditionen, "NachDemBerg", f, x, new Bergergebnis(oben ? new[] { ich, fr[0] } : new[] { fr[0] }, k.Heute)); return k.Beziehungen.Vertrauen(ich, l) + k.Beziehungen.Sympathie(ich, l) - vor;
        }
        double gehalten = Danach(true, 0, false), halb = Danach(false, 0, false), voll = Danach(false, 0, true), schwer = Danach(false, (int)Stufe.Schwer, false); Console.WriteLine($"  gehalten {gehalten:0.0}, uneinsichtig {halb:0.0}, zu viel versprochen {voll:0.0}, schwer verletzt {schwer:0.0}"); Ist.Wahr(gehalten > 0 && halb < 0 && voll < halb - .1 && schwer == 0, "wie in der Tabelle");
    }

    [Pruefung]
    public static void Andere_verhandeln_genauso_mit_dem_Spieler()
    {
        // Einer kann es sich nicht leisten, einer will Geld, einer einen Platz
        var (k, ich, _, fr) = Lage(200000); var arm = Mensch(k, 9, 3000, "UNEMPLOYED"); Freunde(k, ich, arm); var f = Plane(k, ich, new[] { ich, fr[0] }, Pumori, Expeditionsart.Unterstuetzt); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, arm)); var q = k.Bis("expeditionen/gegenangebot", 40) ?? throw new PruefungFehlt("er antwortet nicht"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich("karriere_expeditionen.hat_kein_geld", q.Text.Schluessel, "er hat kein Geld"); Antworte(k, q, "einverstanden"); Ist.Wahr(f.Leute.Contains(arm) && k.Expeditionen.Abgemacht(f.Nr, arm)!.Geld == Beitragsart.Eingeladen, "er fährt umsonst mit");
        foreach (string wie in new[] { "einverstanden", "biete_haelfte", "dann_nicht" })
        {
            (k, ich, _, fr) = Lage(200000); int p = Mensch(k, 9, 60000, "OFFICE_ADMIN"); Freunde(k, ich, p); f = Plane(k, ich, new[] { ich, fr[0] }, Pumori, Expeditionsart.Unterstuetzt); Raeume(k); var x = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp")[f.Nr]!; int will = 6000; Innen.Tue(k, k.Expeditionen, "FrageGegenangebot", f, x, p, new Absprache(Beitragsart.Pro, will)); q = Offen(k, "gegenangebot"); if (wie == "einverstanden") Console.WriteLine("  " + Satz(k, q)); int? echt = k.Planung.EchterPreis(p, f.Ziel, f.Route, f.Abreise, f.Rueckkehr); Antworte(k, q, wie); bool da = f.Leute.Contains(p); Ist.Gleich(wie == "einverstanden" || wie == "biete_haelfte" && echt <= will / 2, da, $"{wie}, sein echter Preis {echt}"); if (da) Ist.Gleich(wie == "einverstanden" ? will : will / 2, k.Expeditionen.Abgemacht(f.Nr, p)!.Betrag, "der ausgemachte Betrag");
        }
        foreach (string wie in new[] { "einverstanden", "ohne_platz", "dann_nicht" })
        {
            (k, ich, _, fr) = Lage(200000); f = Plane(k, ich, new[] { ich, fr[0] }, ChoOyu, Expeditionsart.Belagerung); Raeume(k); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(fr[1], new Vorsatz(1, ChoOyu))); var x = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp")[f.Nr]!; Innen.Tue(k, k.Expeditionen, "FrageGegenangebot", f, x, fr[2], new Absprache(Beitragsart.Geteilt, 0, Aufgabe.Klettern, Hoehengrenze.Gipfelteam)); q = Offen(k, "gegenangebot"); Antworte(k, q, wie); Ist.Gleich(wie != "dann_nicht", f.Leute.Contains(fr[2]), wie); if (wie != "dann_nicht") Ist.Gleich(wie == "einverstanden", k.Expeditionen.Abgemacht(f.Nr, fr[2])!.Hoehe == Hoehengrenze.Gipfelteam, "mit oder ohne Versprechen");
        }
    }

    [Pruefung]
    public static void Offene_Verhandlung_uebersteht_das_Speichern()
    {
        var (k, ich, l, f) = Eingeladen(ChoOyu, Expeditionsart.Belagerung); Antworte(k, Offen(k, "einladung"), "will_gipfel"); var n = Weltprobe.NachDemLaden(k); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(n), "genau derselbe Stand"); Innen.Setze(n.Seiten, "_spielt", true); foreach (var w in new[] { k, n }) { Antworte(w, Offen(w, "einladung"), "sagt_zu"); for (int i = 0; i < 20; i++) { w.Weiter(1); foreach (var q in w.Fragen.Offen.ToArray()) w.Fragen.Beantworte(q.Nr, q.OhneAntwort); } } Innen.Setze(n.Seiten, "_spielt", false); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(n), "und es geht gleich weiter");
    }
}
