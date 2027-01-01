using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Geld.Geldprobe;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>WM5.4: Förderer, Firmen, Stiftungen, Vereine, Verlage und wem die Geschichte gehört. Die Zahlen sind die aus stiftung_probe, rechte_probe und angebote_probe.</summary>
public static class GeldgeberTests
{
    private static Fahrt Fahrt(Geldprobe p, DateOnly ab, params int[] leute) => p.K.Fahrten.Plane(new Fahrtplan("geld", Fahrtart.Expedition, Everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", leute[0], leute, ab, 30)).Fahrt ?? throw new InvalidOperationException("Es fährt niemand");

    [Pruefung]
    public static void Stiftungen_und_Geschichten_rechnen_wie_in_den_Vorlagen()
    {
        var p = Neu(leute: 10);
        var r = p.G.R;
        Ist.Wahr(r.Zuschuss(13500, 40000) == 4050 && r.Zuschuss(13500, 150000) == 2250 && r.Zuschuss(13500, 400000) == 1350 && r.Zuschuss(127000, 400000) == 5000, "Zuschuss wie in stiftung_probe");
        Ist.Wahr(r.Schritte(6, 4810, 6, 7100, true, false) == 3 && r.Schritte(8, 8126, 7, 8035, false, false) == 0 && r.Schritte(5, 3900, 8, 8126, true, false) == 8, "Schritte wie in ziele_probe");
        Ist.Wahr(r.WertDerTour(440, 400) == 12400 && r.WertDerTour(3000, 2700) == 84000, "Wert der Tour aus P143");
        Ist.Wahr(Math.Round(r.WertDerTour(3000, 2700) * r.Medienanteil(Medium.Film)) == 56000 && Math.Round(r.WertDerTour(3000, 2700) * r.Medienanteil(Medium.Exklusivrechte)) == 28000, "Anteile aus P143");
        Ist.Wahr(r.Ankommen(.1) == .7 && r.Ankommen(.5) == 1 && r.Ankommen(.9) == 1.5 && r.Ankommen(.99) == 3, "Ankommen aus P143");
    }

    [Pruefung]
    public static void Rechte_wie_in_der_Vorlage()
    {
        var p = Neu(leute: 10);
        var r = p.G.R;
        Kletterer M(params string[] z) => Mensch(p.K.Kern, "GERMAN", "München", 30, z);
        Ist.Wahr(r.NormaleRechte(M("Teamspieler"), true, true) == Rechtestufe.AllesDemLeiter, "vorab verkauft gehört alles dem Leiter, egal wie er ist");
        Ist.Wahr(r.NormaleRechte(M(), false, false) == Rechtestufe.ErstDerLeiter && r.NormaleRechte(M(), false, true) == Rechtestufe.JederAlles, "normal");
        Ist.Wahr(r.NormaleRechte(M("Egoistisch"), false, false) == Rechtestufe.AllesDemLeiter && r.NormaleRechte(M("Bescheiden"), false, false) == Rechtestufe.JederAlles, "eine Stufe strenger oder lockerer");
        Ist.Wahr(!Geldregeln.Erlaubt(Rechtestufe.AllesDemLeiter, Vermarktung.Interviews, 5) && Geldregeln.Erlaubt(Rechtestufe.ErstDerLeiter, Vermarktung.Interviews, 0) && !Geldregeln.Erlaubt(Rechtestufe.ErstDerLeiter, Vermarktung.Buch, 0) && Geldregeln.Erlaubt(Rechtestufe.ErstDerLeiter, Vermarktung.Buch, 1) && Geldregeln.Erlaubt(Rechtestufe.JederAlles, Vermarktung.Film, 0), "was wann erlaubt ist");
        // Anstand 36 und Schwere 4: Mit Lebenstraum, oben und lebt davon sind es genau 40, das reicht nicht. Mit einer Eigenschaft mehr schon
        Ist.Wahr(!r.Veroeffentlicht(M(), 50, true, true, true, true) && r.Veroeffentlicht(M("Stur"), 50, true, true, true, true) && r.Veroeffentlicht(M(), 30, true, true, true, true) && !r.Veroeffentlicht(M("Stur", "Treu"), 50, true, true, true, true), "wer trotzdem veröffentlicht");
    }

    [Pruefung]
    public static void Wer_seine_Ruhe_will_unterschreibt_nie()
    {
        var p = Neu(leute: 10);
        int a = p.Dazu("TEACHER"), b = p.Dazu("TEACHER", zuege: "Unabhängig"), c = p.Dazu("TEACHER", zuege: new[] { "Unabhängig", "Verschlossen" });
        Ist.Wahr(p.G.Unterschreibt(a, Geberart.Firma) && !p.G.Unterschreibt(b, Geberart.Firma) && !p.G.Unterschreibt(c, Geberart.Verlag), "Firma und Verlag");
        Ist.Wahr(p.G.Unterschreibt(c, Geberart.Foerderer) && p.G.Unterschreibt(c, Geberart.Stiftung), "Helfen lassen sich alle");
    }

    [Pruefung]
    public static void Foerderer_und_Firmen_kommen_im_Januar_auf_einen_zu()
    {
        var p = Neu(leute: 20);
        p.Bis(1970, 6, 1);
        int star = p.Dazu("TEACHER", alter: 35, zuege: "Mag Himalaya"), jung = p.Dazu("STUDENT", alter: 20), fels = p.Dazu("TEACHER", alter: 35, zuege: "Nur Fels"), kader = p.Dazu("STATE_CLIMBER", land: "SOVIET_RUSSIAN", ort: "Moskau", zuege: "Mag Himalaya");
        (p.Ansehen[star], p.Ruhm[star], p.Ansehen[jung], p.Ansehen[fels], p.Ansehen[kader], p.Ruhm[kader]) = (4000, 3000, 150, 1300, 9000, 9000);
        int vorher = p.G.Ueberschuss(jung);
        p.Bis(1971, 1, 5);
        var v = p.G.Vertraege(star);
        Ist.Wahr(v.Count == 3 && v.Count(x => x.Art == Geberart.Firma) == 2 && v.Count(x => x.Art == Geberart.Foerderer) == 1, "eine externe Firma, eine aus der Szene und ein Förderer: " + string.Join(", ", v.Select(x => x.Name)));
        var ext = v.Single(x => x.TageImJahr == 20);
        Ist.Wahr(ext.Fixum == 15000 && ext.Beitrag == 15000, "Promi bekommt 10 M mal Ruhm, halb und halb");
        var sz = v.Single(x => x.TageImJahr == 10);
        Ist.Wahr(sz.Fixum == 6000 && sz.Beitrag == 6000 && sz.Bis!.Value.Year is >= 1972 and <= 1975, "Star bei einer Firma aus der Szene");
        Ist.Wahr(v.Single(x => x.Art == Geberart.Foerderer).Fixum == 0, "ein drittes Fixum gibt es nicht");
        Ist.Wahr(p.G.Hat(star, "pickel") && p.G.Ausruestung(star).Where(x => x.Teil == "pickel").Any(x => x.GekauftJahr >= 1960), "die Firma stellt den Pickel");
        var t = p.G.Vertraege(jung).Single();
        Ist.Wahr(t.Fixum == 5000 && t.Beitrag == 0 && t.TageImJahr == 0, "ein Talent bekommt alles als Fixum");
        Ist.Wahr(p.G.Ueberschuss(jung) - vorher > 200, "das Fixum kommt jeden Monat");
        Ist.Wahr(p.G.Vertraege(fels).Single(x => x.Art == Geberart.Firma) is { Fixum: 2000, Beitrag: 4000 } f && p.G.R.Geber.Single(g => g.Id == f.Geber).Groesse == "bigwall", "wer nur Fels klettert, passt nur zur Firma für Big Wall");
        Ist.Wahr(p.G.Vertraege(kader).Count == 0, "aus dem Kader nimmt niemand jemanden");
        // Zwei Jahre ohne passende Tour, und mit 26 ist bei Talenten Schluss
        p.Bis(1973, 1, 5);
        Ist.Wahr(!p.G.Vertraege(star).Any(x => x.Art == Geberart.Foerderer && x.Von.Year == 1971), "nach zwei Jahren ohne passende Tour hört er auf");
        p.Bis(1977, 1, 5);
        Ist.Wahr(p.G.Vertraege(jung).Count == 0, "mit 26 ist bei Talenten Schluss");
    }

    /// <summary>Läuft ein Vertrag mit einer Firma aus, wird der Platz neu vergeben. Wer drin war, behält ihn nur, wenn ihn niemand mit mehr Ansehen nimmt. Bei Firmen von außerhalb zählt der Ruhm (P157).</summary>
    [Pruefung]
    public static void Laeuft_ein_Vertrag_aus_bekommt_den_Platz_wer_am_meisten_Ansehen_hat()
    {
        var p = Neu(spieler: true, leute: 10); p.Bis(1970, 6, 1); p.G.BeginneMit(p.Ich, "TEACHER", 5000); var leute = Enumerable.Range(0, 60).Select(_ => p.Dazu("TEACHER", alter: 28, zuege: "Mag Himalaya")).ToList(); int behalten = 0, verloren = 0, anderswo = 0;
        var firma = p.G.R.Geber.Where(g => g.Art == "firma").ToDictionary(g => g.Id); Dictionary<int, Vertragsangabe[]> Alle() => leute.Append(p.Ich).ToDictionary(w => w, w => p.G.Vertraege(w).Where(v => v.Art == Geberart.Firma).ToArray());
        for (int jahr = 1971; jahr < 1982; jahr++)
        {
            for (int i = 0; i < leute.Count; i++) { p.Ansehen[leute[i]] = 1500 + i * 50 + (i * 37 + jahr * 23) % 61 * 15; p.Ruhm[leute[i]] = 1000 + i * 60 + (i * 29 + jahr * 17) % 61 * 18; }
            foreach (object v in Fix11.Innen.Feld<System.Collections.IDictionary>(p.G, "_vertraege").Values) { Fix11.Innen.Setze(v, "Passte", true); Fix11.Innen.Setze(v, "Tage", 60.0); }
            var vorher = Alle(); p.Bis(jahr, 1, 3); var jetzt = Alle();
            foreach (int wer in leute) foreach (var alt in vorher[wer].Where(v => v.Bis is { } b && b.Year < jahr))
            {
                double Wert(int w) => firma[alt.Geber].Groesse == "extern" ? p.Ruhm[w] : p.Ansehen[w]; if (jetzt[wer].Any(v => v.Nr == alt.Nr)) { behalten++; continue; } if (firma[alt.Geber].Groesse == "extern" && p.Ruhm[wer] < 2000) continue;       // dafür ist er nicht mehr bekannt genug
                verloren++; if (jetzt[wer].Any(v => v.Von.Year == jahr && v.Geber != alt.Geber)) anderswo++; var drin = leute.Where(w => jetzt[w].Any(v => v.Geber == alt.Geber && (v.Von.Year == jahr || vorher[w].Any(x => x.Nr == v.Nr && x.Bis is { } b && b.Year < jahr)))).ToArray(); Ist.Wahr(drin.Length > 0 && drin.All(w => Wert(w) >= Wert(wer)), $"{jahr} {alt.Name}: nur wer mehr zählt, nimmt ihm den Platz, {Wert(wer)} gegen {string.Join(" ", drin.Select(Wert))}");
            }
            foreach (var g in jetzt.Values.SelectMany(v => v).GroupBy(v => v.Geber)) Ist.Wahr(g.Count() <= (int)Fix11.Innen.Rufe(p.G, "Plaetze", firma[g.Key])!, g.Key + " hat nicht mehr Leute als Plätze"); p.Bis(jahr, 12, 20);
        }
        Console.WriteLine($"  {behalten} behalten ihren Platz, {verloren} verlieren ihn, {anderswo} davon finden gleich eine andere Firma"); Ist.Wahr(behalten > 5 && verloren > 5 && anderswo > 0, "alles kommt vor");
    }

    /// <summary>Für den Spieler gilt dasselbe, und er erfährt, wer den Platz jetzt hat.</summary>
    [Pruefung]
    public static void Verliert_der_Spieler_seinen_Platz_bei_einer_Firma_erfaehrt_er_an_wen()
    {
        foreach (bool bester in new[] { true, false })
        {
            var p = Neu(spieler: true, leute: 10, alter: 25); p.Bis(1970, 6, 1); p.G.BeginneMit(p.Ich, "TEACHER", 5000); var leute = Enumerable.Range(0, 60).Select(_ => p.Dazu("TEACHER", alter: 28, zuege: "Mag Himalaya")).ToList(); foreach (int w in leute) p.Ansehen[w] = 2000 + w % 40; p.Bis(1971, 1, 5);
            // Er steht bei einer Firma, die sonst voll ist, und sein Vertrag läuft dieses Jahr aus
            var alle = Fix11.Innen.Feld<System.Collections.IDictionary>(p.G, "_vertraege"); object v = alle.Values.Cast<object>().First(x => p.G.R.Geber.Single(g => g.Id == Fix11.Innen.Feld<string>(x, "Geber")) is { Art: "firma", Groesse: not ("extern" or "bigwall") }); int nr = Fix11.Innen.Feld<int>(v, "Nr"), war = Fix11.Innen.Feld<int>(v, "Wer"); string geber = Fix11.Innen.Feld<string>(v, "Geber");
            var von = Fix11.Innen.Feld<System.Collections.IDictionary>(p.G, "_vertragVon"); var liste = (System.Collections.IList)von[war]!; liste.Remove(v); var meine = (System.Collections.IList)Activator.CreateInstance(liste.GetType())!; meine.Add(v); von[p.Ich] = meine; Fix11.Innen.Setze(v, "Wer", p.Ich); Fix11.Innen.Setze(v, "Bis", new DateOnly(1971, 12, 31)); p.Ansehen[p.Ich] = bester ? 4000 : 1200; p.Bis(1971, 12, 20); Fix11.Innen.Setze(v, "Passte", true); Fix11.Innen.Setze(v, "Tage", 60.0);
            var n = Karrierewelt.Laden(p.K.Kern, System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(p.K))!.AsObject(), p.Wahl()); p.Tagebuch.Clear(); p.Bis(1972, 1, 5); var weg = p.Tagebuch.Where(t => t.Schluessel == "karriere_geld.er_vertrag_platz_vergeben").ToArray(); foreach (var w in new[] { p.K, n }) { Weltprobe.Laufe(w, p.K.Heute); foreach (var q in w.Fragen.Offen.Where(q => q.Art == "geld/verlaengern").ToArray()) w.Fragen.Beantworte(q.Nr, 0); } Ist.Gleich(bester, p.G.Vertraege(p.Ich).Any(x => x.Nr == nr), bester ? "der mit dem höchsten Ansehen behält ihn: " + string.Join(", ", p.Tagebuch.Select(t => t.Schluessel).Concat(p.K.Fragen.Offen.Select(q => q.Art))) : "zweitausend zählen mehr als zwölfhundert"); Ist.Gleich(bester ? 0 : 1, weg.Length, "er erfährt es einmal");
            if (!bester) { string wer = weg[0].Werte["wer"]; Ist.Wahr(leute.Any(w => p.K.Bestand[w].Name == wer && p.G.Vertraege(w).Any(x => x.Geber == geber)), $"den Platz hat jetzt {wer}"); }
            Ist.Gleich(Weltprobe.Stand(p.K), Weltprobe.Stand(n), "nach dem Laden geht es genauso aus");
        }
    }

    [Pruefung]
    public static void Kein_Geldgeber_hat_zu_viele_Leute()
    {
        var p = Neu(leute: 400);
        foreach (var m in p.K.Bestand.Lebende) { p.Ansehen[m.Nummer] = m.Nummer * 40 % 5000; p.Ruhm[m.Nummer] = m.Nummer * 17 % 3000; }
        p.Bis(1964, 1, 3);
        var alle = p.K.Bestand.Lebende.SelectMany(m => p.G.Vertraege(m.Nummer)).ToArray();
        Ist.Wahr(alle.Length > 20, "es gibt Verträge: " + alle.Length);
        foreach (var g in alle.GroupBy(v => v.Geber))
        {
            var a = p.G.R.Geber.Single(x => x.Id == g.Key);
            Ist.Wahr(a.Ab <= 1964 && g.Count() <= (a.Art == "firma" ? 3 : a.Groesse switch { "klein" => 1, "mittel" => 3, _ => 5 }), a.Name + " hat " + g.Count());
        }
        foreach (var m in p.K.Bestand.Lebende) Ist.Wahr(p.G.Vertraege(m.Nummer).Count(v => v.Art == Geberart.Foerderer) <= 1, "nur ein Förderer je Person");
    }

    [Pruefung]
    public static void Der_Spieler_entscheidet_selbst_und_muss_seine_Tage_machen()
    {
        var p = Neu(spieler: true, leute: 20);
        p.Ansehen[p.Ich] = 1500;
        p.Bis(1963, 1, 10);
        Ist.Wahr(p.K.Fragen.Offen.All(f => f.Art != "geld/vertrag"), "ohne passende Tour fragt ihn niemand, was er mag, entscheidet er selbst");
        p.Oben = true;
        var fahrt = p.K.Fahrten.Plane(new Fahrtplan("geld", Fahrtart.Tour, Eiger, "", p.Ich, new[] { p.Ich }, T(1963, 7, 1), 3)).Fahrt!;
        p.Bis(1963, 12, 31);
        while (p.K.Heute < T(1964, 1, 2)) p.K.BisZu(T(1964, 1, 2));
        var frage = p.K.Fragen.Offen.First(f => f.Art == "geld/vertrag");
        Ist.Wahr(p.G.Vertraege(p.Ich).Count == 0, "vor der Antwort gibt es keinen Vertrag");
        p.K.Fragen.Beantworte(frage.Nr, 0);
        var v = p.G.Vertraege(p.Ich).Single();
        Ist.Wahr(v.TageImJahr == 10 && v.Fixum == 2000, "Vertrag mit einer Firma aus der Szene");
        p.G.FuerDieFirma(p.Ich, 4);
        Ist.Wahr(p.G.Vertraege(p.Ich).Single().TageGemacht == 4, "vier Tage gemacht");
        p.Bis(1965, 1, 3);
        Ist.Wahr(p.G.Buchungen(p.Ich).Count(b => b.Was == "Firma") >= 10, "das Fixum steht in den Buchungen");
        Ist.Wahr(!p.G.Vertraege(p.Ich).Any(x => x.Nr == v.Nr), "wer seine Tage nicht macht, verliert den Vertrag");
    }

    [Pruefung]
    public static void Eine_Stiftung_fragt_nach_Land_Ziel_und_frueheren_Absagen()
    {
        var p = Neu(leute: 20);
        int d1 = p.Dazu("DOCTOR", 60000), d2 = p.Dazu("DOCTOR", 60000), ch = p.Dazu("DOCTOR", 60000, "SWISS", "Bern");
        foreach (int w in new[] { d1, d2, ch }) for (int i = 0; i < 10; i++) p.K.Bestand[w].Kletterer.Koennen[i] = 8;
        var deutsch = Fahrt(p, T(1964, 4, 1), d1, d2);
        string Von(string land) => p.G.R.Geber.Single(g => g.Art == "stiftung" && g.Land == land).Id;
        Ist.Wahr(p.G.WasSagtDieStiftung(Von("Schweiz"), deutsch.Nr) == Stiftungsnein.NiemandAusDemLand, "niemand aus der Schweiz");
        Ist.Wahr(p.G.WasSagtDieStiftung(Von("Deutschland"), deutsch.Nr) == Stiftungsnein.PasstNicht, "keine Talente");
        p.K.Fahrten.Dazu(deutsch, ch);
        var s = p.G.WasSagtDieStiftung(Von("Schweiz"), deutsch.Nr);
        Ist.Wahr(s == Stiftungsnein.Keins, "mit einem Schweizer geht es: " + s);
        Ist.Wahr(p.G.StelleAntrag(deutsch.Nr, Von("Schweiz")) == Stiftungsnein.Keins && p.G.StelleAntrag(deutsch.Nr, Von("Schweiz")) == Stiftungsnein.SchonGefragt, "nur ein Antrag");
        StiftungEntschieden? da = null;
        p.K.Verteiler.Hoere("test", (StiftungEntschieden m) => { if (m.FahrtNr == deutsch.Nr) da = m; });
        p.Bis(1963, 10, 2);
        Ist.Wahr(da is { Betrag: > 1000 and <= 5000 }, "Ja am 30. September: " + da);
        int vorher = p.G.Konto(d1);
        p.K.Fahrten.SageAb(deutsch, Platzgrund.Abgesagt);
        var neu = Fahrt(p, T(1965, 4, 1), d1, ch);
        Ist.Wahr(p.G.WasSagtDieStiftung(Von("Schweiz"), neu.Nr) == Stiftungsnein.AbgesagtOhneGrund, "zwei Jahre lang vergessen sie das nicht");
        Ist.Wahr(p.G.Konto(d1) == vorher, "das Geld der Stiftung bleibt nicht bei ihm");
    }

    [Pruefung]
    public static void Vereine_sparen_und_bekommen_den_Rest_zurueck()
    {
        var p = Neu(leute: 20);
        string gross = p.G.R.Geber.First(g => g.Art == "verein" && g.Groesse == "groß" && g.Land == "Deutschland").Id;
        Ist.Wahr(p.G.Geberkasse(gross) == 60000, "ein Jahresbudget zum Anfang");
        int a = p.Dazu("TEACHER", 300), b = p.Dazu("TEACHER", 300);
        (p.Ansehen[a], p.Ansehen[b]) = (700, 200);
        Ist.Wahr(p.G.VereinNimmt(gross, a, true) && !p.G.VereinNimmt(gross, b, true) && p.G.VereinNimmt(gross, b, false), "Himalaya erst ab Ansehen 600");
        p.Bis(1964, 1, 3);
        Ist.Wahr(p.G.Geberkasse(gross) == 120000, "er spart");
        var f = Fahrt(p, T(1964, 5, 1), a, b);
        int kostet = p.G.Kosten(a, Everest, Fahrtart.Expedition, 2, f.Abreise, 30).Summe;
        Ist.Wahr(!p.G.GeberZahlt(gross, f.Nr, 500000) && p.G.GeberZahlt(gross, f.Nr, kostet + 1000), "er zahlt nur, was er hat");
        p.K.BisZu(T(1964, 7, 20)); p.Bis(1964, 8, 1);
        Ist.Wahr(p.K.Fahrten.Finde(f.Nr) is null, "sie sind zurück");
        Ist.Wahr(p.G.Geberkasse(gross) is var rest && rest >= 120000 - kostet - 100 && rest <= 120000 - kostet + 1000, $"der Rest geht zurück, Kosten {kostet}, Kasse {rest}");
    }

    [Pruefung]
    public static void Wer_die_Geschichte_vorher_verkauft_behaelt_die_Rechte()
    {
        var p = Neu(leute: 20);
        p.Oben = true;
        int a = p.Dazu("DOCTOR", 60000), b = p.Dazu("DOCTOR", 60000, zuege: "Stolz");
        p.Ruhm[a] = 1000;
        var f = Fahrt(p, T(1963, 6, 1), a, b);
        Ist.Wahr(p.G.Rechte(f.Nr) == Rechtestufe.JederAlles, "unter Freunden darf jeder alles");
        var buch = p.G.Bietet(a, f.Nr, Medium.Buch)!;
        Ist.Wahr(buch.Art == Medienvertragsart.NurFuerDieTour && buch.Vorschuss == buch.Erwartet / 2 && buch.Erwartet >= 10000, "Vorschuss ist die Hälfte: " + buch);
        Ist.Wahr(p.G.Bietet(a, f.Nr, Medium.Film) is null && p.G.Bietet(b, f.Nr, Medium.Buch) is null, "kein Film unter Ruhm 2.000, und nur der Leiter verkauft");
        int nr = p.G.VerkaufeVorab(a, f.Nr, Medium.Buch);
        Ist.Wahr(nr > 0 && p.G.Rechte(f.Nr) == Rechtestufe.AllesDemLeiter && p.G.VerhandeltRechte(f.Nr, b, true, false) is null && p.G.VerhandeltRechte(f.Nr, b, false, true) == Rechtestufe.AllesDemLeiter, "verkauft ist verkauft");
        MedienErschienen? da = null;
        p.K.Verteiler.Hoere("test", (MedienErschienen m) => da = m);
        p.Bis(1963, 8, 1);
        Ist.Wahr(p.G.DarfVermarkten(a, f.Nr, Vermarktung.Buch) && !p.G.DarfVermarkten(b, f.Nr, Vermarktung.Interviews), "danach darf nur der Leiter");
        int vb = p.G.Konto(b), va = p.G.Konto(a);
        p.G.GegenDieRechte(b, f.Nr, 500);
        Ist.Wahr(p.G.Konto(b) == vb - 500 && p.G.Konto(a) == va + 500, "das Geld geht an den Leiter");
        Ist.Wahr(p.G.Medienvertraege(a).Single() is { Was: Medium.Buch } v && v.Nr == nr && v.FahrtNr == f.Nr, "der Vertrag ist offen");
        p.G.MedienFertig(nr, 12000);        // ob und wann er schreibt, sagt Thema 7
        p.K.Weiter(1);
        Ist.Wahr(p.G.Medienvertraege(a).Count == 0 && da is { Wer: var w, Einnahmen: > 0 } && w == a, "das Buch ist erschienen");
    }

    [Pruefung]
    public static void Wer_nichts_liefert_zahlt_zurueck()
    {
        var p = Neu(spieler: true, leute: 20);
        p.G.BeginneMit(p.Ich, "DOCTOR", 80000);
        p.Ruhm[p.Ich] = 1000;
        var f = Fahrt(p, T(1963, 6, 1), p.Ich);
        int nr = p.G.VerkaufeVorab(p.Ich, f.Nr, Medium.Buch), vor = 0;
        Ist.Wahr(nr > 0, "verkauft");
        p.K.Verteiler.Hoere("test", (VertragGeschlossen m) => vor = m.Betrag);
        p.Bis(1966, 9, 1);
        Ist.Wahr(p.G.Buchungen(p.Ich).Any(b => b.Was == "Sonstiges" && b.Betrag is < 0 and > -5000), "nach drei Jahren zahlt er zurück, was der Verlag nach der Tour noch nicht wiederhatte");
        p.G.BeginneMit(p.Ich, "DOCTOR", 80000);
        var g = Fahrt(p, T(1967, 6, 1), p.Ich);
        Ist.Wahr(p.G.Bietet(p.Ich, g.Nr, Medium.Buch) is { Erwartet: 10000 }, "danach zählt nur noch der Name");
        nr = p.G.VerkaufeVorab(p.Ich, g.Nr, Medium.Buch);
        p.G.MedienFertig(nr, 16000);
        Ist.Wahr(vor == 5000, "der Vorschuss war " + vor);
    }

    [Pruefung]
    public static void Geldgeber_ueberstehen_Speichern_und_Laden()
    {
        Geldprobe Welt()
        {
            var p = Neu(spieler: true, leute: 200, saat: 5);
            foreach (var m in p.K.Bestand.Lebende) { p.Ansehen[m.Nummer] = m.Nummer * 40 % 5000; p.Ruhm[m.Nummer] = m.Nummer * 17 % 3000; }
            p.G.BeginneMit(p.Ich, "DOCTOR", 80000);
            Fahrt(p, T(1964, 6, 1), p.Ich);
            p.G.VerkaufeVorab(p.Ich, p.K.Fahrten.Naechste(p.Ich)!.Nr, Medium.Buch);
            p.Bis(1964, 1, 4);
            return p;
        }
        var a = Welt();
        string stand = Weltprobe.Stand(a.K);
        var neu = Karrierewelt.Laden(a.K.Kern, System.Text.Json.Nodes.JsonNode.Parse(stand)!.AsObject(), a.Wahl());
        Ist.Gleich(stand, Weltprobe.Stand(neu), "gleich nach dem Laden");
        var b = Welt();
        while (b.K.Heute < T(1967, 1, 5)) b.K.BisZu(T(1967, 1, 5));
        while (neu.Heute < T(1967, 1, 5)) neu.BisZu(T(1967, 1, 5));
        Ist.Gleich(Weltprobe.Stand(b.K), Weltprobe.Stand(neu), "drei Jahre danach");
    }

    [Pruefung]
    public static void Expeditionen_die_1963_schon_feststanden_kosten_niemanden_etwas()
    {
        var k = Weltprobe.Neu(1000);
        var fahrten = k.Fahrten.Alle.Where(f => k.Leute.Startexpedition(f.Nr) is { Stand: "bezahlt" }).ToArray();
        Ist.Wahr(fahrten.Length > 5, "es gibt solche Fahrten: " + fahrten.Length);
        var kein = new List<string>();
        k.Verteiler.Hoere<GeldFehlt>("pruefung", m => { if (k.Leute.Startexpedition(m.Fahrt.Nr) is { Stand: "bezahlt" } s) kein.Add(s.Team); });
        Weltprobe.Laufe(k, new DateOnly(1963, 6, 1));
        Ist.Gleich(0, kein.Count, "niemandem fehlt Geld: " + string.Join(", ", kein));
    }

    [Pruefung]
    public static void Bei_Beruehmten_fragt_der_Verlag_selbst_und_gibt_einmal_Aufschub()
    {
        var p = Neu(spieler: true, leute: 20);
        p.G.BeginneMit(p.Ich, "DOCTOR", 80000);
        p.Ruhm[p.Ich] = 2500;
        var f = Fahrt(p, T(1964, 6, 1), p.Ich);
        p.Bis(1963, 1, 20);
        var frage = p.K.Fragen.Offen.Single(x => x.Art == "geld/verlag");
        Ist.Wahr(frage.Vorschlag == 1, "mit genug Geld würde seine Figur nicht verkaufen");
        int nr = 0;
        p.K.Fragen.Beantworte(frage.Nr, 0);
        Ist.Wahr(p.G.Rechte(f.Nr) == Rechtestufe.AllesDemLeiter, "verkauft");
        for (int i = 1; i < 20 && nr == 0; i++) if (p.G.BitteUmAufschub(i)) nr = i;
        Ist.Wahr(nr > 0 && !p.G.BitteUmAufschub(nr), "Aufschub gibt es einmal");
        p.Bis(1967, 12, 1);
        Ist.Wahr(!p.G.Buchungen(p.Ich).Any(b => b.Was == "Sonstiges" && b.Betrag < 0), "nach drei Jahren muss er noch nichts zurückzahlen");
        p.Bis(1968, 9, 1);
        Ist.Wahr(p.G.Buchungen(p.Ich).Any(b => b.Was == "Sonstiges" && b.Betrag is < 0 and > -5000), "nach vier schon");
    }
}
