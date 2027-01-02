using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;
using MountainMaster.Tests.Karriere.Fix11;
using Expeditionsart = MountainMaster.Kern.Karriere.Expeditionsart;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Ein eigenes Team mit eigenem Plan auf der Genehmigung einer großen Expedition (P235): fragen, aushandeln, und was die Genehmigung für beide erlaubt.</summary>
public static class EigenesTeamTests
{
    private const string Pumori = EinladungTests.Pumori;
    private static void Tage(Karrierewelt k, int n, Action<string>? hoert = null) { for (int i = 0; i < n; i++) { foreach (var h in k.Weiter(1).Halte) if (h.Text is { } t) hoert?.Invoke(k.Kern.Texte.Hole(t)); foreach (var q in k.Fragen.Offen.Where(q => !q.Art.StartsWith("expeditionen/", StringComparison.Ordinal)).ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } }
    private static void Tu(Karrierewelt k, Action was) => k.Verteiler.Schritt(was);
    /// <summary>Jemand hat eine Genehmigung für diesen Berg.</summary>
    private static Fahrt Genehmigt(Karrierewelt k, int leiter, int[] leute, int monate = 15, string ziel = Pumori) { var f = Plane(k, leiter, leute, ziel, Expeditionsart.Selbststaendig, monate); Tu(k, () => k.Expeditionen.Beantrage(f.Nr)); if (leiter == k.Spieler) Antworte(k, Offen(k, "antrag"), "beantragen"); Tage(k, 32); Raeume(k); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "die Genehmigung ist da"); return f; }
    private static Karrierefrage Wartet(Karrierewelt k, string was) { for (int i = 0; i < 90; i++) { if (k.Offen("expeditionen/mitlauf") is { } q) return q; Tage(k, 1, s => was += " | " + s); } throw new PruefungFehlt("keine Antwort " + was); }

    [Pruefung]
    public static void Der_Spieler_fragt_von_sich_aus_und_macht_jeden_Punkt_aus()
    {
        var (k, ich, l, fr) = Lage(200000); var g = Genehmigt(k, l, new[] { l, fr[0] }); Ist.Wahr(k.Expeditionen.Genehmigte(Pumori).Any(x => x.Nr == g.Nr), "jeder sieht, wer eine hat"); Ist.Gleich("", k.Expeditionen.MitlaufHindernis(g.Nr, ich, 0), "nichts steht im Weg"); Tu(k, () => Ist.Wahr(k.Expeditionen.FrageEigenesTeam(g.Nr, 0), "er fragt selbst"));
        Karrierefrage Q() => Offen(k, "mitlauf"); Console.WriteLine("  " + Satz(k, Q()));
        foreach (string was in new[] { "geld", "ohne_geld", "geld" }) Antworte(k, Q(), "mitlauf_aendert_wir_" + (was == "geld" ? "ohne_geld" : "geld")); Ist.Wahr(Q().Antworten.Any(a => a.Schluessel.EndsWith("wir_geld", StringComparison.Ordinal)), "jetzt bietet er kein Geld");
        for (int i = 0; i < 3; i++) Antworte(k, Q(), "mitlauf_aendert_wir_hilfe"); foreach (int was in new[] { 0, 1, 2 }) Antworte(k, Q(), "mitlauf_aendert_wir_was_" + was); Antworte(k, Q(), "mitlauf_aendert_wir_zuerst_1"); Console.WriteLine("  " + Satz(k, Q())); Antworte(k, Q(), "mitlauf_senden"); string hoert = "";
        for (int i = 0; i < 90 && k.Expeditionen.Zugesagt(Pumori) is null; i++) Tage(k, 1, s => hoert += " | " + s); Console.WriteLine("  " + hoert); var z = k.Expeditionen.Zugesagt(Pumori); Ist.Wahr(z is not null, "der Freund sagt zu"); var soll = new Mitlaufabsprache(false, 3, Mitbenutzt.Alles, Gipfelvorrang.GrosseZuerst); Ist.Gleich(soll, z!.Value.Was, "genau das ist ausgemacht");
        // Er plant seine Fahrt, und sie geht auf dieser Genehmigung, zur selben Zeit
        Raeume(k); var f = Plane(k, ich, new[] { ich, fr[1] }, Pumori, Expeditionsart.Alpinstil, 12); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "ohne eigenen Antrag"); Ist.Gleich(g.Nr, k.Expeditionen.Mitlauf(f.Nr)!.Value.Dach, "auf der Genehmigung des Freundes"); Ist.Gleich(soll, k.Expeditionen.Mitlauf(f.Nr)!.Value.Was, "mit derselben Abmachung"); Ist.Gleich(g.Abreise, f.Abreise, "sie reisen zusammen"); Ist.Gleich("schon", k.Expeditionen.MitlaufHindernis(g.Nr, fr[2], 0), "ein zweites Team geht nicht mehr");
        var neu = Weltprobe.NachDemLaden(k); Ist.Gleich(soll, neu.Expeditionen.Mitlauf(f.Nr)!.Value.Was, "auch nach dem Laden");
        // Verschiebt sich die große Expedition, geht das Team mit
        Tu(k, () => { var alt = g.Abreise; Ist.Gleich(0, k.Fahrten.Verschiebe(g, g.Abreise.AddDays(10)).Count, "sie können"); k.Verteiler.Melde(new FahrtVerschoben(g, alt)); }); Ist.Wahr(f.Stand == Fahrtstand.Geplant && f.Abreise == g.Abreise, "das Team reist mit ihnen später");
    }

    [Pruefung]
    public static void Der_Leiter_macht_ein_Gegenangebot_wenn_ihm_jemand_fuer_die_schwerste_Stelle_fehlt()
    {
        var (k, ich, _, fr) = Lage(200000); int fremd = Mensch(k, 9, 900000), auch = Mensch(k, 9, 900000); foreach (int w in new[] { fremd, auch }) Zuege(k, w); var g = Genehmigt(k, fremd, new[] { fremd, auch }); Tu(k, () => k.Expeditionen.FrageEigenesTeam(g.Nr, 0)); Antworte(k, Offen(k, "mitlauf"), "mitlauf_senden"); string hoert = ""; for (int i = 0; i < 90 && hoert.Length == 0; i++) Tage(k, 1, s => { if (s.Contains("Nein", StringComparison.Ordinal)) hoert = s; }); Console.WriteLine("  " + hoert); Ist.Wahr(hoert.Length > 0 && k.Expeditionen.Zugesagt(Pumori) is null, "ein Fremder, dem nichts fehlt, sagt Nein");
        foreach (int w in new[] { fremd, auch }) for (int i = 0; i < 10; i++) k.Bestand[w].Kletterer.Koennen[i] = 1; Tu(k, () => k.Expeditionen.FrageEigenesTeam(g.Nr, 0)); Antworte(k, Offen(k, "mitlauf"), "mitlauf_senden"); var q = Wartet(k, ""); Console.WriteLine("  " + Satz(k, q)); Ist.Wahr(k.Kern.Texte.Hole(q.Text).Contains("bis Lager 3", StringComparison.Ordinal), "er will Hilfe");
        Antworte(k, q, "einverstanden"); Ist.Gleich(3, k.Expeditionen.Zugesagt(Pumori)?.Was.HilfeBis ?? 0, "und damit geht es");
        // Ein eigenes Gegenangebot, danach heißt es ja oder nein
        (k, ich, _, fr) = Lage(200000); fremd = Mensch(k, 1, 900000); Zuege(k, fremd); g = Genehmigt(k, fremd, new[] { fremd, Mensch(k, 1, 900000) }); Tu(k, () => k.Expeditionen.FrageEigenesTeam(g.Nr, 0)); Antworte(k, Offen(k, "mitlauf"), "mitlauf_senden"); q = Wartet(k, ""); Antworte(k, q, "mitlauf_aendert_wir_ohne_hilfe"); Antworte(k, Offen(k, "mitlauf"), "mitlauf_gegen"); hoert = ""; for (int i = 0; i < 90 && hoert.Length == 0; i++) Tage(k, 1, s => { if (s.Contains("sagt ab", StringComparison.Ordinal)) hoert = s; }); Console.WriteLine("  " + hoert); Ist.Wahr(hoert.Length > 0 && k.Expeditionen.Zugesagt(Pumori) is null, "ohne Hilfe nicht");
    }

    [Pruefung]
    public static void Andere_fragen_den_Spieler_und_einander()
    {
        // Der Spieler hat den Platz. Der Freund bekommt keine Genehmigung und fragt ihn
        var (k, ich, l, fr) = Lage(200000); Zuege(k, l); var meine = Genehmigt(k, ich, new[] { ich, fr[0] }); var f = Plane(k, l, new[] { l, fr[1] }, Pumori, Expeditionsart.Alpinstil, 14); Tu(k, () => k.Fahrten.Verschiebe(f, meine.Abreise.AddDays(5))); Tu(k, () => k.Expeditionen.Beantrage(f.Nr)); var q = Wartet(k, ""); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich(l, q.Von, "es fragt der Freund");
        Antworte(k, q, "mitlauf_aendert_sie_hilfe"); Antworte(k, Offen(k, "mitlauf"), "mitlauf_aendert_sie_was_0"); Antworte(k, Offen(k, "mitlauf"), "mitlauf_aendert_sie_was_1"); Console.WriteLine("  " + Satz(k, Offen(k, "mitlauf"))); Antworte(k, Offen(k, "mitlauf"), "mitlauf_gegen");
        var m = k.Expeditionen.Mitlauf(f.Nr); Ist.Wahr(m is { } && m.Value.Dach == meine.Nr && m.Value.Was is { HilfeBis: 1, Was: Mitbenutzt.MitSeilen }, $"er nimmt das Gegenangebot an: {m}"); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "und darf los"); Ist.Gleich(f.Nr, k.Expeditionen.TeamBei(meine.Nr), "bei ihm");
        // Dasselbe ohne den Spieler
        (k, ich, l, fr) = Lage(200000); var g = Genehmigt(k, l, new[] { l, fr[0] }); f = Plane(k, fr[1], new[] { fr[1], fr[2] }, Pumori, Expeditionsart.Alpinstil, 14); Tu(k, () => k.Fahrten.Verschiebe(f, g.Abreise.AddDays(5))); Tu(k, () => k.Expeditionen.Beantrage(f.Nr)); Tage(k, 32); m = k.Expeditionen.Mitlauf(f.Nr); Console.WriteLine($"  untereinander: {m}"); Ist.Wahr(m is { } && m.Value.Dach == g.Nr && k.Expeditionen.DarfLos(f.Nr) && f.Abreise == g.Abreise, "sie machen es unter sich aus");
        // Platzt die große Expedition, hat auch das Team keine Genehmigung mehr
        Tu(k, () => k.Fahrten.SageAb(g, Platzgrund.KeineGenehmigung)); Ist.Gleich(Fahrtstand.Geplatzt, f.Stand, "ohne sie geht es nicht");
    }

    [Pruefung]
    public static void Hoechstzahl_Berg_und_Route_gelten_fuer_beide_zusammen()
    {
        var (k, ich, l, fr) = Lage(200000, 13); VereinTests.Am(k, new DateOnly(2003, 6, 1)); string[] routen = k.Fern.Routen(Pumori).Select(r => r.Id).ToArray(); Console.WriteLine($"  {routen.Length} Routen"); var g = Genehmigt(k, l, fr.Take(12).Append(l).ToArray(), 11); Ist.Gleich(13, g.Leute.Count, "dreizehn auf einer Genehmigung für fünfzehn");
        var zwei = Plane(k, ich, new[] { ich, fr[12] }, Pumori, Expeditionsart.Alpinstil, 10); Raeume(k); Ist.Gleich("", k.Expeditionen.MitlaufHindernis(g.Nr, ich, zwei.Nr), "zwei passen noch"); int dritter = Mensch(k); Freunde(k, ich, dritter); Tu(k, () => k.Fahrten.Dazu(zwei, dritter)); Ist.Gleich("voll", k.Expeditionen.MitlaufHindernis(g.Nr, ich, zwei.Nr), "drei sind zu viele");
        Tu(k, () => k.Fahrten.Heraus(zwei, dritter, Ausfallgrund.Abgesagt)); if (routen.Length > 1) { Tu(k, () => { k.Fahrten.SetzeZiel(g, Pumori, routen[0]); k.Fahrten.SetzeZiel(zwei, Pumori, routen[1]); }); Ist.Gleich("route", k.Expeditionen.MitlaufHindernis(g.Nr, ich, zwei.Nr), "ab 2000 gilt sie nur für ihre Route"); Tu(k, () => k.Fahrten.SetzeZiel(zwei, Pumori, routen[0])); Ist.Gleich("", k.Expeditionen.MitlaufHindernis(g.Nr, ich, zwei.Nr), "auf derselben geht es"); }
        Tu(k, () => k.Fahrten.SetzeZiel(zwei, EinladungTests.ChoOyu, "")); Ist.Gleich("berg", k.Expeditionen.MitlaufHindernis(g.Nr, ich, zwei.Nr), "ein anderer Berg steht nicht darauf");
    }

    /// <summary>Weit weg vom Spieler benutzt das Team die Lager und Seile der großen Expedition, und beide erfahren danach, ob das Wort gehalten wurde.</summary>
    [Pruefung]
    public static void Auch_weit_weg_gehen_beide_zusammen()
    {
        var (k, _, l, fr) = Lage(200000, 6); Zuege(k, l); var g = Genehmigt(k, l, new[] { l, fr[0], fr[1], fr[2] }); var f = Plane(k, fr[3], new[] { fr[3], fr[4] }, Pumori, Expeditionsart.Alpinstil, 14); Tu(k, () => k.Fahrten.Verschiebe(f, g.Abreise)); Tu(k, () => k.Expeditionen.Beantrage(f.Nr)); Tage(k, 32); Ist.Wahr(k.Expeditionen.Mitlauf(f.Nr) is not null, "ausgemacht");
        var was = new Mitlaufabsprache(true, 1, Mitbenutzt.Alles, Gipfelvorrang.GrosseZuerst); Innen.Feld<SortedDictionary<int, Mitlaufabsprache>>(k.Expeditionen, "_mitlauf")[f.Nr] = was; double vorher = k.Beziehungen.Vertrauen(l, fr[3]); bool geladen = false; int lager = 0, wort = -1;
        for (int i = 0; i < 700 && f.Stand is not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt); i++)
        {
            Tage(k, 1); Raeume(k); var fern = (System.Collections.IDictionary)Innen.Feld<object>(k.Fern, "_fahrten"); if (!fern.Contains(f.Nr) || !fern.Contains(g.Nr)) continue;
            if (Innen.Feld<object?>(fern[g.Nr]!, "Aus") is { } a) lager = Math.Max(lager, ((System.Collections.ICollection)Innen.Feld<object>(a, "Stand")).Count); if (Innen.Feld<object?>(fern[f.Nr]!, "Aus") is { } b) wort = Innen.Feld<int>(b, "Wort");
            if (!geladen && wort >= 0) { geladen = true; _ = Weltprobe.NachDemLaden(k); }
        }
        Console.WriteLine($"  {lager} verschiedene Tage im Lagerbuch der großen Expedition, Wort {wort}, Vertrauen {vorher:0} und dann {k.Beziehungen.Vertrauen(l, fr[3]):0}, geladen {geladen}"); Ist.Gleich(Fahrtstand.Vorbei, f.Stand, "sie sind wieder zuhause"); Ist.Wahr(lager > 1, "das Team weiß, wann welches Lager stand"); Ist.Wahr(wort >= 0 && geladen, "gerechnet und gespeichert");
    }
}
