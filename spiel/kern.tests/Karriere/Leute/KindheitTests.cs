using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Leute;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Kindheit und Jugend (P35, P186, P188).</summary>
public static class KindheitTests
{
    private static Kindheitsangaben Angaben(Spielkern kern, string region, Talentstufe talent = Talentstufe.Elite, Schwerpunkt feld = Schwerpunkt.FelsBigWall, long saat = 1) =>
        new(region, Kindheit.Regionen(kern)[region][0], "Max", "Muster", Aussehen(), talent, feld, Eigenschaften(kern), saat);
    private static AussehenWahl Aussehen() { var ein = KletterHilfe.Neu(7); return ein.NeuerKletterer().Aussehen; }
    private static string[] Eigenschaften(Spielkern kern)
    {
        var ein = KletterHilfe.Neu(7); var f = ein.NeuerKletterer().Fertig(ein.Kartei, ein.Wuerfel); return f.Eigenschaften.Select(e => kern.Eigenschaften[e].Code).ToArray();
    }
    private static Kindheit Spiele(Spielkern kern, Kindheitsangaben a, Func<Kindheitsszene, int>? wahl = null)
    {
        var k = kern.BeginneKindheit(a); int n = 0;
        while (k.Jetzt is { } s)
        {
            Ist.Wahr(s.Text.Count > 0 && s.Antworten.Count > 0 && n++ < 60, "jede Szene hat Text und Antwort");
            foreach (var t in s.Text.Concat(s.Antworten)) foreach (bool en in new[] { true, false }) { string x = kern.Texte.HoleIn(en, t.Schluessel, t.Werte.Select(w => (w.Key, (object)w.Value)).ToArray()); Ist.Wahr(!x.Contains('{') && !x.Contains("  ", StringComparison.Ordinal), s.Kennung + ": " + x); }
            k.Antworte(Math.Min(s.Antworten.Count - 1, wahl?.Invoke(s) ?? s.Vorschlag));
        }
        return k;
    }

    [Pruefung]
    public static void Die_Tabelle_der_Vorlage_kommt_genau_heraus()
    {
        var r = Leuteregeln.Von(KletterHilfe.Kern.Karriereregeln, KletterHilfe.Kern.Anlage); var j = new Jugend(KletterHilfe.Kern.Karriereregeln.Daten["kindheit"], r);
        foreach (var (art, talent, fels, eis, nerven, ausdauer, kraft) in new[]
        {
            ("wenig", Talentstufe.Normal, 4.0, 1.7, 1.8, 3.5, 3.0), ("normal", Talentstufe.Normal, 5.1, 2.6, 2.8, 4.8, 4.2), ("normal", Talentstufe.Elite, 6.0, 3.2, 3.3, 5.6, 5.0), ("alles", Talentstufe.Normal, 5.3, 3.8, 4.2, 5.2, 5.0), ("alles", Talentstufe.Aussergewoehnlich, 7.0, 4.9, 5.4, 7.0, 6.2),
        })
        {
            // Die Vorlage rechnet mit einem Schwerpunkt auf Fels und Nerven, den es so nicht gibt
            var v = j.Ganz(art, talent, (f, w) => f is Faehigkeit.Fels or Faehigkeit.Nerven ? r.Tempo(talent, Schwerpunkt.FelsBigWall, Faehigkeit.Fels, w) : r.Tempo(talent, Schwerpunkt.Allrounder, Faehigkeit.Kraft, w));
            foreach (var (f, soll) in new[] { (Faehigkeit.Fels, fels), (Faehigkeit.Eis, eis), (Faehigkeit.Nerven, nerven), (Faehigkeit.Ausdauer, ausdauer), (Faehigkeit.Kraft, kraft) })
                Ist.Wahr(Math.Abs(v[(int)f] - soll) <= .051, $"{art} {talent} {f}: {v[(int)f]:0.00} statt {soll}");
        }
    }

    [Pruefung]
    public static void In_allen_sieben_Regionen_fuehrt_die_Kindheit_in_die_Welt()
    {
        var regionen = Kindheit.Regionen(KletterHilfe.Kern).Keys.ToArray();
        Ist.Gleich(7, regionen.Length, "Regionen");
        foreach (string r in regionen)
        {
            var kern = KletterHilfe.Neu(4); var k = Spiele(kern, Angaben(kern, r));
            if (k.Stand == Kindheitsstand.Gestorben) continue;
            Ist.Gleich(18, k.Alter, "Alter"); Ist.Wahr(k.SeilGeschenkt && k.Gelernt.Count >= 25, "was man gelernt hat: " + k.Gelernt.Count);
            int ich = k.Spieler, freund = k.Freund, mentor = k.Mentor; bool gut = k.PruefungGeschafft;
            var w = kern.KarriereNachKindheit(new Karriereangaben(240, 0, 4, Themenwahl.Nur("leute")));
            Ist.Gleich(ich, w.Spieler, "man spielt sich selbst weiter"); Ist.Gleich(240, w.Bestand.AnzahlLebende, "Leute");
            Ist.Gleich(18, w.Bestand.Alter(ich), "man ist 18"); Ist.Gleich(gut ? 2 : 1, w.Leute.MentorenAmAnfang(ich).Count, "Mentoren"); Ist.Gleich(mentor, w.Leute.MentorenAmAnfang(ich)[0], "der erste Mentor");
            if (freund != 0) { Ist.Gleich(freund, w.Leute.PartnerAmAnfang(ich), "der beste Freund"); Ist.Gleich(85.0, w.Beziehungen.Vertrauen(ich, freund), "Vertrauen"); }
            Ist.Wahr(w.Leute.Vorgeschichte(ich).Count > 0, "seine Touren zählen");
            Ist.Wahr(w.Beziehungen.Bekannte(ich).Count() >= 3, "er kennt Leute");
            Console.WriteLine($"  {r}: Fels {k.Koennen(Faehigkeit.Fels):0.0}, Eis {k.Koennen(Faehigkeit.Eis):0.0}, {k.Touren.Count} eigene Touren, zweiter Mentor {(gut ? "ja" : "nein")}, kennt {w.Beziehungen.Bekannte(ich).Count()}");
        }
    }

    [Pruefung]
    public static void Speichern_mitten_in_der_Kindheit_aendert_nichts()
    {
        var kern = KletterHilfe.Neu(4); var k = kern.BeginneKindheit(Angaben(kern, Kindheit.Regionen(kern).Keys.First()));
        for (int i = 0; i < 15; i++)
        {
            string vor = k.Speichern().ToJsonString(); _ = (k.Jetzt, k.Jetzt); Ist.Gleich(vor, k.Speichern().ToJsonString(), "Nachschauen ändert nichts");
            Ist.Gleich(vor, Kindheit.Laden(kern, JsonNode.Parse(vor)!.AsObject()).Speichern().ToJsonString(), "nach dem Laden gleich");
            k.Antworte(k.Jetzt!.Vorschlag);
        }
    }

    [Pruefung]
    public static void Wer_viel_wagt_stirbt_auch_mal_und_wer_faul_ist_wird_nicht_eingeladen()
    {
        int tot = 0, freund = 0, eingeladen = 0; const int N = 40;
        for (int i = 0; i < N; i++) { var kern = KletterHilfe.Neu(50 + i); var k = Spiele(kern, Angaben(kern, Kindheit.Regionen(kern).Keys.ElementAt(i % 7), Talentstufe.Normal, saat: i), s => s.Kennung == "wochenplan" || s.Kennung.StartsWith("wie_", StringComparison.Ordinal) ? 2 : 0); tot += k.Stand == Kindheitsstand.Gestorben ? 1 : 0; freund += k.Stand == Kindheitsstand.Fertig && k.Freund == 0 ? 1 : 0; eingeladen += k.PruefungGeschafft ? 1 : 0; }
        Console.WriteLine($"  Wer immer das Schwerste und Meiste nimmt: von {N} sterben {tot}, {freund} verlieren den Freund, {eingeladen} bekommen den zweiten Mentor");
        Ist.Wahr(tot is > 0 and < N * 3 / 4, $"{tot} von {N} tot"); Ist.Wahr(eingeladen > 0, "manche schaffen es");
        int faul = 0;
        for (int i = 0; i < 10; i++) { var kern = KletterHilfe.Neu(90 + i); faul += Spiele(kern, Angaben(kern, Kindheit.Regionen(kern).Keys.ElementAt(i % 7), Talentstufe.Normal, saat: i), _ => 0).PruefungGeschafft ? 1 : 0; }
        Ist.Gleich(0, faul, "ohne Training wird man nicht eingeladen");
    }

    [Pruefung]
    public static void Im_April_kommt_die_Frage_nach_der_ersten_neuen_Route()
    {
        int gefragt = 0;
        foreach (string r in Kindheit.Regionen(KletterHilfe.Kern).Keys)
        {
            var kern = KletterHilfe.Neu(4); var k = Spiele(kern, Angaben(kern, r)); if (k.Stand != Kindheitsstand.Fertig) continue;
            var w = kern.KarriereNachKindheit(new Karriereangaben(200, 0, 4));
            // Solange es keine Seite für Fragen gibt, gilt sofort der Vorschlag, und der heißt mitgehen
            Weltprobe.Laufe(w, new DateOnly(1963, 4, 12));
            var t = w.Fahrten.Alle.FirstOrDefault(x => x.Leute.Contains(w.Spieler) && w.Leute.MentorenAmAnfang(w.Spieler).Contains(x.Leiter));
            if (t is null) { Console.WriteLine($"  {r}: keine passende Linie"); continue; }
            var linie = w.Fern.Routen(t.Ziel).First(x => x.Id == t.Route); gefragt++;
            Console.WriteLine($"  {r}: {w.Regeln.Berge[t.Ziel].Name}, Fels {linie.Fels}, Eis {linie.Eis}, {linie.Hoehenmeter:0} m, los am {t.Abreise:dd.MM.yyyy}, {t.Leute.Count} Leute");
            Ist.Wahr(!linie.Bekannt && t.Abreise.Month is >= 6 and <= 9, r + ": eine neue Linie im Sommer");
        }
        Ist.Wahr(gefragt >= 5, $"fast überall gibt es eine solche Linie, hier in {gefragt} Regionen");
    }

    /// <summary>Von jedem der 21 Startorte findet jeder der beiden Mentoren eine Linie, die noch niemand gegangen ist und die passt (P188).</summary>
    [Pruefung]
    public static void An_jedem_Startort_gibt_es_eine_erste_neue_Route()
    {
        var suche = typeof(Leutethema).GetMethod("NeueLinie", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; var fehlt = new List<string>();
        foreach (var (region, orte) in Kindheit.Regionen(KletterHilfe.Kern)) foreach (string ort in orte)
        {
            var kern = KletterHilfe.Neu(4); var k = Spiele(kern, Angaben(kern, region) with { Ort = ort }); if (k.Stand != Kindheitsstand.Fertig) { fehlt.Add(ort + " gestorben"); continue; }
            var w = kern.KarriereNachKindheit(new Karriereangaben(200, 0, 4)); var ich = w.Bestand[w.Spieler].Kletterer; int kann = Math.Max(ich[Faehigkeit.Fels], ich[Faehigkeit.Eis]);
            foreach (int m in w.Leute.MentorenAmAnfang(w.Spieler))
            {
                bool zweiter = w.Leute.MentorenAmAnfang(w.Spieler)[0] != m;
                if (suche.Invoke(w.Leute, new object[] { m }) is not ValueTuple<string, string> l) { fehlt.Add(ort + (zweiter ? ", zweiter Mentor" : ", erster Mentor")); continue; }
                var b = w.Regeln.Berge[l.Item1]; var r = w.Fern.Routen(l.Item1).First(x => x.Id == l.Item2); int s = Math.Max(r.Fels, r.Eis);
                Console.WriteLine($"  {ort} (kann {kann}), {(zweiter ? "zweiter" : "erster")} Mentor: {b.Name} {b.Hoehe:0} m, Fels {r.Fels}, Eis {r.Eis}, {r.Hoehenmeter:0} m hoch, {r.Stunden:0.0} h, Gefahr {r.Gefahr}, {b.Routen} bekannte Routen");
                Ist.Wahr(zweiter ? s <= kann + 1 : s <= 4, ort + ": passt zum Können");
            }
        }
        Ist.Gleich("", string.Join("; ", fehlt), "überall findet sich eine");
    }
}
