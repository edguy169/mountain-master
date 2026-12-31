using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>S3.4: Verletzungen, was man damit noch kann, Versorgen, Heilen und Sterben (P121, P322, P326, P178).</summary>
public static class VerletzungTests
{
    private static Koerper Mit(Kletterer wer, double anpassung, params (Zustandsart Art, Stufe Stufe)[] was)
    {
        var k = Neu(wer, ("angepasst", anpassung));
        foreach (var (a, s) in was) Regeln.Verletze(k, a, s);
        return k;
    }
    private static Koerper Mit(params (Zustandsart, Stufe)[] was) => Mit(Mensch(6), 5000, was);

    [Pruefung]
    public static void Welche_Verletzung_ein_Sturz_oder_Treffer_bringt()
    {
        // Schwere erste Verletzung nach der Tabelle, in Prozent. Was es in der Stufe nicht gibt, wird neu gezogen
        var soll = new (Unfallursache U, (Zustandsart A, int P)[] L)[]
        {
            (Unfallursache.Sturz, new[] { (Zustandsart.Beinbruch, 22), (Zustandsart.Gehirnerschuetterung, 18), (Zustandsart.Rippen, 15), (Zustandsart.Schulter, 12), (Zustandsart.Ruecken, 10), (Zustandsart.InnereVerletzung, 10), (Zustandsart.Handgelenk, 8), (Zustandsart.Knoechel, 5) }),
            (Unfallursache.Steinschlag, new[] { (Zustandsart.Beinbruch, 14), (Zustandsart.Gehirnerschuetterung, 24), (Zustandsart.Rippen, 18), (Zustandsart.Schulter, 8), (Zustandsart.InnereVerletzung, 8), (Zustandsart.Handgelenk, 10), (Zustandsart.OffeneWunde, 18) }),
            (Unfallursache.Eisschlag, new[] { (Zustandsart.Beinbruch, 20), (Zustandsart.Gehirnerschuetterung, 15), (Zustandsart.Rippen, 10), (Zustandsart.Ruecken, 10), (Zustandsart.InnereVerletzung, 20), (Zustandsart.Quetschung, 25) }),
            (Unfallursache.Lawine, new[] { (Zustandsart.Beinbruch, 20), (Zustandsart.Gehirnerschuetterung, 18), (Zustandsart.Rippen, 15), (Zustandsart.Schulter, 12), (Zustandsart.Ruecken, 8), (Zustandsart.InnereVerletzung, 8), (Zustandsart.Quetschung, 12), (Zustandsart.Unterkuehlung, 7) }),
            (Unfallursache.Spalte, new[] { (Zustandsart.Beinbruch, 20), (Zustandsart.Gehirnerschuetterung, 15), (Zustandsart.Rippen, 10), (Zustandsart.Schulter, 15), (Zustandsart.Ruecken, 10), (Zustandsart.Handgelenk, 10), (Zustandsart.Knoechel, 20) }),
        };
        var r = new Zufall(2); const int n = 30000;
        foreach (var (u, l) in soll)
        {
            var z = new Dictionary<Zustandsart, int>(); var anzahl = new int[5];
            for (int i = 0; i < n; i++)
            {
                var v = Regeln.ZieheVerletzungen(u, Stufe.Schwer, r);
                z[v[0].Art] = z.GetValueOrDefault(v[0].Art) + 1; anzahl[v.Count]++;
                Ist.Gleich(v.Count, v.Select(x => x.Art).Distinct().Count(), "jede Art nur einmal");
                for (int j = 0; j < v.Count; j++) { Ist.Gleich(3 - j, (int)v[j].Stufe, "jede weitere eine Stufe weniger"); Ist.Wahr(Regeln.Gibt(v[j].Art, v[j].Stufe), "die Stufe gibt es"); }
            }
            foreach (var (a, p) in l) Nah(p, 100.0 * z.GetValueOrDefault(a) / n, 1.2, $"{u}, {a}");
            Ist.Gleich(l.Length, z.Count, "sonst nichts"); for (int j = 1; j <= 3; j++) Nah(33.3, 100.0 * anzahl[j] / n, 1.2, "eine bis drei");
        }
        // Mittel: die vier kleinen teilen sich die Hälfte
        int klein = 0, helm = 0, ohne = 0;
        for (int i = 0; i < n; i++)
        {
            if (Regeln.ZieheVerletzungen(Unfallursache.Sturz, Stufe.Mittel, r)[0].Art is Zustandsart.Prellung or Zustandsart.Knie or Zustandsart.Hand or Zustandsart.Gesicht) klein++;
            if (Regeln.ZieheVerletzungen(Unfallursache.Steinschlag, Stufe.Schwer, r, true)[0].Art == Zustandsart.Gehirnerschuetterung) helm++;
            if (Regeln.ZieheVerletzungen(Unfallursache.Steinschlag, Stufe.Schwer, r, true, true)[0].Art == Zustandsart.Gehirnerschuetterung) ohne++;
        }
        Nah(50, 100.0 * klein / n, 1.2, "Prellung, Knie, Hand und Gesicht"); Nah(12, 100.0 * helm / n, .8, "mit Helm halb so oft am Kopf"); Nah(18, 100.0 * ohne / n, .9, "angeschlagener Helm ein Viertel seltener");
        for (int i = 0; i < 2000; i++) { var v = Regeln.ZieheVerletzungen(Unfallursache.Sturz, Stufe.SehrSchwer, r); Ist.Wahr(v.Count is >= 2 and <= 4 && v[0].Stufe == Stufe.SehrSchwer, "sehr schwer bringt zwei bis vier"); Ist.Gleich(1, Regeln.ZieheVerletzungen(Unfallursache.Sturz, Stufe.Leicht, r).Count, "leicht bringt eine"); }
        int leicht = 0, schwer = 0; for (int i = 0; i < n; i++) { if (Regeln.ZieheStufe(Unfallfolge.Leicht, r) == Stufe.Leicht) leicht++; if (Regeln.ZieheStufe(Unfallfolge.Schwer, r) == Stufe.Schwer) schwer++; }
        Nah(50, 100.0 * leicht / n, 1.2, "leicht verletzt ist zur Hälfte leicht"); Nah(66.7, 100.0 * schwer / n, 1.2, "schwer verletzt ist zu zwei Dritteln schwer");
    }

    [Pruefung]
    public static void Ein_Unfall_kommt_aus_der_Bewegung_im_Koerper_an()
    {
        var r = new Zufall(6); var m = new List<Koerpermeldung>();
        Stueck S(params Unfall[] u) => Gang(1) with { Art = Stueckart.Klettern, Unfaelle = u };
        var k = Neu(6); Regeln.Bewege(k, S(new Unfall(Unfallursache.Sturz, Unfallfolge.Tot, 200, false)), Luft(3000), r, m); Ist.Gleich(Todesursache.Sturz, k.Ursache, "ein tödlicher Sturz"); Ist.Wahr(m.Any(x => x.Was == Koerperereignis.Tot), "wird gemeldet");
        foreach (var (u, t) in new[] { (Unfallursache.Steinschlag, Todesursache.Steinschlag), (Unfallursache.Eisschlag, Todesursache.Eisschlag), (Unfallursache.Lawine, Todesursache.Lawine), (Unfallursache.Spalte, Todesursache.Spalte), (Unfallursache.Blitz, Todesursache.Blitz) })
        { var x = Neu(6); Regeln.Bewege(x, S(new Unfall(u, Unfallfolge.Tot, 0, false)), Luft(3000), r); Ist.Gleich(t, x.Ursache, "Ursache"); }
        k = Neu(6); Regeln.Bewege(k, S(new Unfall(Unfallursache.Sturz, Unfallfolge.Heil, 5, true)), Luft(3000), r); Ist.Gleich(0, k.Leiden.Count, "ein gehaltener Sturz ohne Folgen");
        k = Neu(6); Regeln.Bewege(k, S(new Unfall(Unfallursache.Blitz, Unfallfolge.Schwer, 0, false, 0, 3)), Luft(3000), r); Ist.Gleich(Stufe.Schwer, k.Wie(Zustandsart.Blitz), "beim Blitz steht die Stufe fest"); Ist.Gleich(Kann.NurGestuetzt, k.Gehen.Kann, "schwer vom Blitz getroffen ist man benommen");
        double e = k.Energie; k = Neu(6); Regeln.Bewege(k, S(), Luft(3000), r); Nah(e, k.Energie, 1e-9, "das Stück kostet mit und ohne Unfall gleich viel");
    }

    [Pruefung]
    public static void Was_man_mit_einer_Verletzung_noch_kann()
    {
        const int gestuetzt = -1, nein = -2;
        (Zustandsart A, double[] Gehen, double[] Klettern)[] tabelle =
        {
            (Zustandsart.Knoechel, new[] { 1.2, 1.6, gestuetzt }, new[] { 1.2, 1.5, nein }), (Zustandsart.Knie, new[] { 1.2, 1.8, gestuetzt }, new[] { 1.2, 1.6, nein }), (Zustandsart.Schulter, new double[] { 1, 1, 1 }, new[] { 1.5, nein, nein }),
            (Zustandsart.Hand, new double[] { 1, 1, 1 }, new[] { 1.2, 1.8, nein }), (Zustandsart.ErfroreneFinger, new double[] { 1, 1, 1 }, new[] { 1.2, 1.8, nein }), (Zustandsart.ErfroreneZehen, new[] { 1.1, 1.4, 2 }, new[] { 1.1, 1.4, 2 }),
            (Zustandsart.Ruecken, new[] { 1.2, 1.6, gestuetzt, nein }, new[] { 1.2, 2, nein, nein }), (Zustandsart.Beinbruch, new double[] { double.NaN, gestuetzt, nein, nein }, new double[] { double.NaN, nein, nein, nein }),
            (Zustandsart.Handgelenk, new double[] { double.NaN, 1, 1 }, new double[] { double.NaN, nein, nein }), (Zustandsart.Rippen, new double[] { 1, 1, 1 }, new double[] { 1, 1, 1 }), (Zustandsart.Gehirnerschuetterung, new double[] { 1, 1, gestuetzt }, new double[] { 1, 1, nein }),
            (Zustandsart.InnereVerletzung, new double[] { double.NaN, 1, 1, nein }, new double[] { double.NaN, 1, 1, nein }),
        };
        foreach (var (a, g, kl) in tabelle) for (int i = 0; i < g.Length; i++)
        {
            Ist.Gleich(!double.IsNaN(g[i]), Regeln.Gibt(a, (Stufe)(i + 1)), $"{a} gibt es in Stufe {i + 1}"); if (double.IsNaN(g[i])) continue;
            var k = Mit((a, (Stufe)(i + 1)));
            Prueft(g[i], k.Gehen, $"{a} {(Stufe)(i + 1)}, Gehen"); Prueft(kl[i], k.Klettern, $"{a} {(Stufe)(i + 1)}, Klettern");
        }
        void Prueft(double soll, Fortkommen ist, string was) { Ist.Gleich(soll == gestuetzt ? Kann.NurGestuetzt : soll == nein ? Kann.GehtNicht : Kann.Selbst, ist.Kann, was); if (soll > 0) Nah(soll, ist.Zeit, 1e-9, was); }
        Nah(1.6 * 1.8, Mit((Zustandsart.Knoechel, Stufe.Mittel), (Zustandsart.Knie, Stufe.Mittel)).Gehen.Zeit, 1e-9, "mehrere Faktoren werden malgenommen");
        // Abseilen geht mit kaputtem Bein, aber nicht mit kaputter Hand
        Ist.Wahr(Mit((Zustandsart.Beinbruch, Stufe.Schwer)).KannAbseilen, "mit Beinbruch abseilen"); Ist.Wahr(!Mit((Zustandsart.Handgelenk, Stufe.Mittel)).KannAbseilen, "nicht mit gebrochenem Handgelenk"); Ist.Wahr(Mit((Zustandsart.Hand, Stufe.Mittel)).KannAbseilen && !Mit((Zustandsart.Hand, Stufe.Schwer)).KannAbseilen, "Hand erst ab schwer nicht"); Ist.Wahr(!Mit((Zustandsart.Gehirnerschuetterung, Stufe.Schwer)).KannAbseilen, "nicht benommen");
        // Punkte
        var b = Mit((Zustandsart.Beinbruch, Stufe.Schwer)); Nah(4, b.Abzug(Faehigkeit.Ausdauer), 1e-9, "Ausdauer"); Nah(2, b.Abzug(Faehigkeit.Fels), 1e-9, "Fels"); Nah(0, b.Abzug(Faehigkeit.Kraft), 1e-9, "Kraft"); Nah(2, b.Koennen(Faehigkeit.Ausdauer), 1e-9, "von 6 bleiben 2");
        var z = Mit((Zustandsart.Beinbruch, Stufe.Mittel), (Zustandsart.Schulter, Stufe.Leicht)); Nah(2, z.Abzug(Faehigkeit.Eis), 1e-9, "mehrere zählen zusammen"); Nah(0, Mit((Zustandsart.Ruecken, Stufe.SehrSchwer)).Koennen(Faehigkeit.Fels), 1e-9, "nie unter null");
        Ist.Wahr(b.WillSofortHinunter && b.EntscheidetMit, "ab schwer will er hinunter und entscheidet mit"); Ist.Wahr(!Mit((Zustandsart.Gehirnerschuetterung, Stufe.Schwer)).EntscheidetMit, "Benommene entscheiden nicht"); Ist.Wahr(!Mit((Zustandsart.Knie, Stufe.Mittel)).WillSofortHinunter, "mittel noch nicht");
        // Schmerztabletten
        var s = Mit((Zustandsart.Knie, Stufe.Mittel)); foreach (double weg in new[] { .3, .48, .58 }) { Regeln.NimmSchmerztablette(s); Nah(1.5 * (1 - weg), s.Abzug(Faehigkeit.Ausdauer) - (s.Wie(Zustandsart.Vergiftung) switch { Stufe.Schwer => 2, _ => 0 }), 1e-9, "Verletzungen kosten weniger"); Nah(1 + .8 * (1 - weg), s.Gehen.Zeit, 1e-9, "auch beim Tempo"); }
    }

    [Pruefung]
    public static void Versorgen_mit_und_ohne_Material()
    {
        var helfer = Neu(Mensch(5, ueberleben: 3)); var schwach = Neu(Mensch(5, ueberleben: 1));
        var w = Mit((Zustandsart.OffeneWunde, Stufe.Mittel));
        Ist.Gleich("koerper.geht_nicht_medizin", Regeln.Pruefe(Behandlung.Verbinden, helfer, w, 1963, 0).Grund, "ohne Medizin geht Verbinden nicht"); Ist.Gleich("koerper.geht_nicht_koennen", Regeln.Pruefe(Behandlung.Verbinden, schwach, w, 1963, 1).Grund, "unter Überleben 2 auch nicht"); Ist.Wahr(Regeln.Pruefe(Behandlung.Verbinden, schwach, w, 1963, 1, true).Geht, "ein Arzt zählt wie 9");
        Ist.Gleich(new Versorgung(true, .5, 1), Regeln.Versorge(Behandlung.Verbinden, helfer, w, 1963, 1), "30 Minuten und eine Einheit"); Ist.Gleich("koerper.geht_nicht_nichts_da", Regeln.Pruefe(Behandlung.Verbinden, helfer, w, 1963, 1).Grund, "zweimal braucht es das nicht");
        var g = Mit((Zustandsart.Knie, Stufe.Schwer)); Ist.Gleich(Kann.NurGestuetzt, g.Gehen.Kann, "vorher nur gestützt"); Ist.Gleich(new Versorgung(true, 1, 0), Regeln.Versorge(Behandlung.Schienen, helfer, g, 1963, 0), "Schienen dauert eine Stunde und braucht kein Material");
        Ist.Gleich(Kann.Selbst, g.Gehen.Kann, "geschient geht er selbst"); Nah(1.8, g.Gehen.Zeit, 1e-9, "wie mit mittlerem Knie"); Nah(3, g.Abzug(Faehigkeit.Ausdauer), 1e-9, "die Punkte bleiben"); Ist.Wahr(!Regeln.Pruefe(Behandlung.Schienen, Neu(Mensch(5, ueberleben: 2)), Mit((Zustandsart.Knie, Stufe.Schwer)), 1963, 0).Geht, "Schienen erst ab 3");
        var b = Mit((Zustandsart.Beinbruch, Stufe.Schwer)); Regeln.Versorge(Behandlung.Schienen, helfer, b, 1963, 0); Ist.Gleich(Kann.NurGestuetzt, b.Gehen.Kann, "schwerer Beinbruch geschient, geht gestützt");
        // Höhenmedizin nach Jahr
        Koerper Oedem(string art) => Koerper.Laden(new JsonObject { ["oedem_m"] = 6400.0, ["angepasst"] = 6400.0, ["leiden"] = new JsonArray((JsonNode)new JsonArray(art, 3, 1.0, 90.0, 0.0, 0, 0.0, 0)) }, Mensch(5), Regeln);
        foreach (var (art, ab) in new[] { ("Hirnoedem", 1976), ("Lungenoedem", 1990) }) { Ist.Gleich("koerper.geht_nicht_jahr", Regeln.Pruefe(Behandlung.Hoehenmedizin, schwach, Oedem(art), ab - 1, 1).Grund, art + " vorher nicht"); Ist.Wahr(Regeln.Pruefe(Behandlung.Hoehenmedizin, schwach, Oedem(art), ab, 1).Geht, art + " ab dem Jahr, geben kann sie jeder"); }
        var o = Oedem("Hirnoedem"); Nah(.5, Regeln.OedemTod(o), 1e-9, "ohne alles 50 % am Tag"); Regeln.Versorge(Behandlung.Hoehenmedizin, helfer, o, 1976, 2); Nah(1 - Math.Sqrt(.5), Regeln.OedemTod(o), 1e-9, "eine Einheit hält zwölf Stunden"); Regeln.Versorge(Behandlung.Hoehenmedizin, helfer, o, 1976, 1); Nah(0, Regeln.OedemTod(o), 1e-9, "zwei den ganzen Tag");
        var r = new Zufall(1); Regeln.Tagesende(o, new Tageslage(Mai1963, 6400), r); Ist.Wahr(!o.Tot && o.Leiden[0].Stufe == Stufe.Schwer && Koerperregeln.HatOedem(o), "es wird nicht schlimmer, aber auch nicht gesund");
        // Entzündete Wunden
        int mit = 0, ohne = 0; const int n = 20000;
        for (int i = 0; i < n; i++)
        {
            var x = Mit((Zustandsart.OffeneWunde, Stufe.Leicht)); Regeln.Tagesende(x, new Tageslage(Mai1963, 5000), r); if (x.Leiden[0].Entzuendet) { ohne++; if (ohne < 50) { for (int d = 0; d < 21; d++) Regeln.Tagesende(x, new Tageslage(Mai1963, 5000), r); Ist.Gleich(Stufe.Schwer, x.Wie(Zustandsart.OffeneWunde), "ohne Behandlung jede Woche schlimmer"); } }
            var y = Mit((Zustandsart.OffeneWunde, Stufe.Leicht)); Regeln.Versorge(Behandlung.Verbinden, helfer, y, 1963, 1); Regeln.Tagesende(y, new Tageslage(Mai1963, 5000), r); if (y.Leiden[0].Entzuendet) mit++;
        }
        Nah(10, 100.0 * ohne / n, .8, "unversorgt entzündet sich jede zehnte"); Nah(2, 100.0 * mit / n, .4, "verbunden 2 %");
    }

    [Pruefung]
    public static void Heilen_Rueckfall_und_Dauerschaden()
    {
        var r = new Zufall(3);
        foreach (var (a, s, tage) in new[] { (Zustandsart.Knie, Stufe.Leicht, 10), (Zustandsart.Knie, Stufe.Mittel, 35), (Zustandsart.Knie, Stufe.Schwer, 90), (Zustandsart.Beinbruch, Stufe.Schwer, 115), (Zustandsart.Ruecken, Stufe.SehrSchwer, 180), (Zustandsart.ErfroreneZehen, Stufe.Leicht, 14), (Zustandsart.ErfroreneZehen, Stufe.Mittel, 42), (Zustandsart.ErfroreneZehen, Stufe.Schwer, 120) })
        {
            var k = Mit((a, s)); double voll = k.Abzug(Faehigkeit.Ausdauer); int d = 0;
            while (k.Leiden.Count > 0) { Regeln.Tagesende(k, new Tageslage(Mai1963, 1000), r); d++; if (d * 2 == tage) Nah(voll / 2, k.Abzug(Faehigkeit.Ausdauer), 1e-6, "nach der halben Zeit fehlt noch die Hälfte"); }
            Ist.Gleich(tage, d, $"{a} {s} heilt in Tagen");
        }
        var p = Mit((Zustandsart.Knie, Stufe.Mittel)); int schnell = 0; while (p.Leiden.Count > 0) { Regeln.Tagesende(p, new Tageslage(Mai1963, 1000, Pflege: 8), r); schnell++; } Ist.Gleich(25, schnell, "gepflegt mit Überleben 8 heilt es 40 % schneller");
        // Rückfall: ein Zehntel von dem, was noch fehlt
        int rueck = 0; const int n = 20000;
        for (int i = 0; i < n; i++) { var k = Mit((Zustandsart.Knie, Stufe.Leicht)); Regeln.Tagesende(k, new Tageslage(Mai1963, 1000, Bergtag: true), r); if (k.Wie(Zustandsart.Knie) == Stufe.Mittel) { rueck++; Nah(35, k.Leiden[0].Heiltage, 1e-9, "die Heilung beginnt von vorn"); } }
        Nah(10, 100.0 * rueck / n, .8, "frisch verletzt 10 % je Bergtag"); Nah(.05, Regeln.RueckfallChance(Halb(), Halb().Leiden[0]), .001, "bei der Hälfte 5 %");
        Nah(.088, Regeln.RueckfallChance(Mit(Mensch(6, eigenschaften: "INJURY_RESISTANT"), 5000, (Zustandsart.Knie, Stufe.Leicht)), new Leiden()), .001, "robust 12 % seltener");
        Koerper Halb() { var k = Mit((Zustandsart.Knie, Stufe.Leicht)); for (int d = 0; d < 5; d++) Regeln.Tagesende(k, new Tageslage(Mai1963, 1000), r); return k; }
        // Dauerschaden: schwer erfroren ohne gute Versorgung über die Hälfte, mit bester etwa 12 %
        var z = Mit((Zustandsart.ErfroreneZehen, Stufe.Schwer)); Nah(.58, Regeln.DauerschadenChance(z, z.Leiden[0], Mai1963), 1e-9, "ohne Krankenhaus und Helfer"); z.Leiden[0].Krankenhaustage = 5; Nah(.34, Regeln.DauerschadenChance(z, z.Leiden[0], Mai1963), 1e-9, "mit Krankenhaus");
        var arzt = Koerper.Laden(new JsonObject { ["leiden"] = new JsonArray((JsonNode)new JsonArray("ErfroreneZehen", 3, 1.0, 120.0, 0.0, 0, 9.0, 5)) }, Mensch(6), Regeln); double beste = Regeln.DauerschadenChance(arzt, arzt.Leiden[0], Mai1963); Console.WriteLine($"       Schwer erfroren, mit bester Versorgung bleibt in {beste * 100:0} % etwas zurück (Konzept etwa 12 %)"); Nah(.12, beste, .03, "mit bester Versorgung");
        Nah(0, Regeln.DauerschadenChance(z, Mit((Zustandsart.Rippen, Stufe.Schwer)).Leiden[0], Mai1963), 1e-9, "Rippen heilen ganz aus");
        Ist.Gleich(Stufe.Mittel, Regeln.WasBleibt(Zustandsart.ErfroreneZehen, Stufe.Schwer), "es bleibt, was unter Mittel steht"); Ist.Gleich(Stufe.Leicht, Regeln.WasBleibt(Zustandsart.Knie, Stufe.Mittel), "eine Stufe weniger"); Ist.Gleich(Stufe.Mittel, Regeln.WasBleibt(Zustandsart.Beinbruch, Stufe.Mittel), "wo es leicht nicht gibt, mittel");
        var d1 = Koerper.Laden(new JsonObject { ["dauer"] = new JsonArray((JsonNode)new JsonArray("ErfroreneZehen", 2), (JsonNode)new JsonArray("Hand", 2), (JsonNode)new JsonArray("ErfroreneFinger", 2)) }, Mensch(9), Regeln);
        Nah(1 + 1.5, d1.Abzug(Faehigkeit.Fels, 5), 1e-9, "Zehen und Hand zählen zusammen, am selben Körperteil nur der größte"); Nah(0, d1.Abzug(Faehigkeit.Fels, 4), 1e-9, "im leichten Gelände merkt man nichts"); Nah(1, d1.Abzug(Faehigkeit.Ausdauer, 0), 1e-9, "Ausdauer fehlt überall");
    }

    [Pruefung]
    public static void Sturm_auf_8300_m_mit_einem_Verletzten()
    {
        // Zwei Tage Sturm im Zelt. Der Gesunde kommt durch, der mit dem Beinbruch hält einen Tag, geschient zwei, der sehr schwer Verletzte einen halben
        var u = Luft(8300, -50);
        double Stunden(params (Zustandsart, Stufe)[] was) { var k = Mit(Mensch(9), 7000, was); return Lebt(k); }
        double Lebt(Koerper k) { double h = 0; while (!k.Tot && h < 72) { Regeln.Raste(k, 1, ImZelt, u, new Zufall(1)); h++; } return h; }
        Nah(72, Stunden(), 0, "der Gesunde lebt nach drei Tagen noch"); Nah(24, Stunden((Zustandsart.Beinbruch, Stufe.Schwer)), 1, "schwer verletzt, wie mit Biwakzeug ein Tag"); Nah(12, Stunden((Zustandsart.InnereVerletzung, Stufe.SehrSchwer)), 1, "sehr schwer verletzt, ein halber Tag");
        var g = Mit(Mensch(9), 7000, (Zustandsart.Beinbruch, Stufe.Schwer)); Regeln.Versorge(Behandlung.Schienen, Neu(Mensch(5)), g, 1963, 0);
        Ist.Gleich(Kann.NurGestuetzt, g.Gehen.Kann, "geschient kann er gestützt gehen"); Nah(48, Lebt(g), 1, "versorgt und warm hält er im Zelt zwei Tage durch"); Ist.Gleich(Todesursache.Verletzung, g.Ursache, "Ursache");
        var s = Mit(Mensch(9), 7000, (Zustandsart.Ruecken, Stufe.SehrSchwer)); Nah(.5, Regeln.HaeltNochTage(s, 8300, Kaelteort.Zelt), 1e-9, "so schätzen es die anderen");
        // Tabelle bei P178 für Gesunde
        double[][] tage = { new double[] { 7, 5, 4, 2 }, new double[] { 6, 4, 2, 1 }, new[] { 5, 3, 1, .5 } }; var orte = new[] { Kaelteort.Zelt, Kaelteort.Biwaksack, Kaelteort.ImFreien };
        for (int o = 0; o < 3; o++) for (int i = 0; i < 4; i++) Nah(tage[o][i], Regeln.HaeltNochTage(Neu(5), new[] { 6000, 7000, 8000, 8500 }[i], orte[o]), 1e-9, $"hält durch, {orte[o]}, Zeile {i}");
        Nah(10, Regeln.HaeltNochTage(Neu(5), 5500, Kaelteort.Zelt, 3), 1e-9, "bis 7.000 m kommt das Essen dazu"); Nah(4, Regeln.HaeltNochTage(Neu(5), 7500, Kaelteort.Zelt, 3), 1e-9, "darüber nicht");
        // Auf 5.000 m im Zelt mit Essen: unversorgt sechs Tage wie mit Biwakzeug, geschient wartet er auf Hilfe
        foreach (bool versorgt in new[] { false, true })
        {
            var l = Mit((Zustandsart.Beinbruch, Stufe.Schwer)); if (versorgt) Regeln.Versorge(Behandlung.Schienen, Neu(Mensch(5)), l, 1963, 0);
            int d = 0; while (!l.Tot && d < 20) { Regeln.SitzeFest(l, ImZelt, Luft(5000, -5), new Zufall(1)); Regeln.Tagesende(l, new Tageslage(Mai1963, 5000), new Zufall(4)); d++; }
            Ist.Gleich(versorgt ? 20 : 6, d, versorgt ? "geschient lebt er nach 20 Tagen noch" : "unversorgt sechs Tage");
        }
        var f = Mit((Zustandsart.Beinbruch, Stufe.Schwer)); double st = 0; while (!f.Tot) { Regeln.Raste(f, 1, Draussen, Luft(5000, -5), new Zufall(1)); st++; } Nah(5 * 24, st, 1, "ohne alles unter 6.000 m fünf Tage");
        var arm = Mit((Zustandsart.Schulter, Stufe.Schwer)); for (int i = 0; i < 24 * 14; i++) Regeln.Raste(arm, 1, new Rastplatz(Platzart.OhneSchutz, true), Luft(5000, -5), new Zufall(1)); Ist.Wahr(!arm.Tot, "wer selbst gehen kann, stirbt nicht an der Schulter");
    }
}
