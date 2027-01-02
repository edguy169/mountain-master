using System.Globalization;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Große Leiter ohne Verein (P133, P278), der Spieler als Organisator (P287) und Gäste, die mitzahlen (P149, P251)
public sealed partial class Expeditionsthema
{
    private void VerbindeLeiter()
    {
        K.Fragen.BeiAntwort("expeditionen/auftrag", (q, wahl) => { if (!_vereine.TryGetValue(q.Angabe, out var v) || Geber(v.Id) is not { } g || v.Chef != K.Spieler || v.Ziel.Length == 0) return; if (wahl == 2) { string alt = v.Ziel, weg = v.Weg; v.Weg = alt; Zielsuche(v, g); v.Weg = weg; if (v.Ziel != alt) Zielwahl(v); return; } if (wahl == 3) return; var ab = DateOnly.FromDayNumber((int)q.Zahl); NimmtAuftrag(v, g, wahl == 1 ? ab.AddYears(1) : ab); });
        K.Fragen.BeiAntwort("expeditionen/gast", (q, wahl) => { if (wahl == 0 && Geplant((int)q.Zahl) is { } f && _exp.TryGetValue(f.Nr, out var x)) NimmtGast(f, x, q.Von, int.Parse(q.Angabe, CultureInfo.InvariantCulture)); });
    }

    // ---- Große Leiter (P278) ------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Jeden Januar: Läuft schon etwas, passt ein erlaubtes Ziel zu seinem Traum, glaubt er daran, und findet er Leute, die es sich leisten können? Nach einem Fehlschlag kommen Sture immer wieder, die anderen geben den Traum irgendwann auf, das regelt die Planung wie bei jedem.
    /// </summary>
    private void FreieLeiter()
    {
        foreach (int w in _orgas.ToArray())
        {
            if (!K.Bestand.Lebt(w) || w == K.Spieler || Leitet(w) || K.Leute.Stelle(w) == "staat" || K.Leute.Rolle(w) != Leuterolle.Organisator || Organisiert(w) || K.Leute.Koennen(w, Faehigkeit.Fuehrung) < P.NoetigeFuehrung(true, false, Wesen(w))) continue; bool neu = K.Planung.Lebenstraum(w) is { } t && (P.Ziel(t.Nr).Suche.Wie & Zielart.Neu) != 0;
            foreach (string ziel in K.Planung.Traumberge(w).Take(3)) if (GrosserPlan(w, P.Berg(ziel), neu)) break;
        }
    }
    /// <summary>
    /// Wer zahlt, entscheidet, und das gilt für alle gleich. Einer Firma gehört, was sie ausrichtet. Einem Auftraggeber gehört sie, wenn ein Verein oder Staat sie macht, wenn ein großer Leiter sie auf die Beine gestellt hat (P133, P278) oder wenn Geldgeber mindestens die Hälfte zahlen. Legen alle zusammen, gehört sie den Freunden.
    /// ANNAHME: Die Unternehmungen vom Spielstart (P230) hat jemand geschickt, ihr Geld ist schon erledigt.
    /// </summary>
    public Leiten.Traegerschaft GehoertWem(int nr)
    {
        if (Firmenfahrt(nr)) return Leiten.Traegerschaft.Firma; if (GeberVon(nr).Length > 0 || K.Leute.Startexpedition(nr) is not null || K.Geld.AnteilDerGeber(nr) >= .5) return Leiten.Traegerschaft.Auftraggeber;
        return _exp.TryGetValue(nr, out var x) && x.Organisator > 0 && _orgas.Contains(x.Organisator) ? Leiten.Traegerschaft.Auftraggeber : Leiten.Traegerschaft.Freunde;
    }
    private bool GrosserPlan(int wer, Bergblick b, bool neu)
    {
        string route = Vereinsroute(b, neu, 0); if (route.Length == 0 || !b.Expedition) return false; int tage = K.Planung.Bergtage(b.Id, route); foreach (var art in Arten(wer, b.Id))
        {
            if (Freier(wer, b.Id, 6, tage) is not { } ab || ab > K.Heute.AddMonths(18) || Stelle(art, wer, b.Id, ab) is not { } plan) return false; var reise = K.Zeit.Reise(wer, b.Id, ab); int anteil = K.Geld.Kosten(wer, b.Id, Fahrtart.Expedition, plan.Kletterer, ab, tage, plan).Summe / plan.Kletterer + reise.Kosten; if (K.Geld.Konto(wer) + 12 * R.LagernJahre * Math.Max(0, K.Geld.Ueberschuss(wer)) < anteil) continue;
            var wen = K.Planung.WenFragen(wer, b.Id, route, ab, ab.AddDays(tage + reise.TageHin + reise.TageZurueck), 60); if (wen.Count < plan.Gebraucht - 1 || StelleAuf(wer, null, b.Id, route, ab, plan, plan.Kletterer, wen, true) is not { } f) continue; if (!f.Leute.Contains(wer)) K.Geld.GibtDazu(f.Nr, wer, Math.Min(anteil, Math.Max(0, K.Geld.Konto(wer)))); return true;
        }
        return false;
    }

    // ---- Der Spieler leitet einen Verein (P287) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Im Januar sagt der Verein, was er will und was er dafür hat. Der Spieler nimmt es an, verschiebt es, will etwas anderes oder lässt es in diesem Jahr.</summary>
    private void Zielwahl(Vereinsstand v)
    {
        if (Geber(v.Id) is not { } g || K.Fragen.Offen.Any(q => q.Art == "expeditionen/auftrag")) return; if ((g.Ziele & Foerderziel.Talente) != 0) { Nachwuchs(v, g); return; } if (v.Ziel.Length == 0 || !NochZuHaben(v, g)) Zielsuche(v, g); if (v.Ziel.Length == 0) return; var b = P.Berg(v.Ziel); int da = K.Geld.Geberkasse(g.Kennung);
        if (Vereinsplan(v, g, b, v.Route, K.Heute.AddYears(1), da) is not { } x) { Sage(Text("verein_spart", ("verein", g.Name), ("ziel", b.Info.Name), ("m", da)), 0); return; } if (Freier(K.Spieler, v.Ziel, x.Leute, K.Planung.Bergtage(b.Id, v.Route)) is not { } ab) return;
        K.Fragen.Stelle("expeditionen/auftrag", Text(v.Neu ? "frage_auftrag_neu" : "frage_auftrag", ("verein", g.Name), ("ziel", b.Info.Name), ("m", da), ("monat", Monat(ab)), ("jahr", ab.Year)), new[] { Text("auftrag_ja"), Text("auftrag_spaeter"), Text("auftrag_anderes"), Text("auftrag_nein") }, 0, 3, K.Heute.AddDays(30), 0, ab.DayNumber, v.Id, Anhaltegrund.Einladung);
    }
    /// <summary>Er plant die Tour selbst, wie jede eigene. Der Verein zahlt für alle, was in seiner Kasse ist, was übrig bleibt, geht zurück.</summary>
    private void NimmtAuftrag(Vereinsstand v, Geldgeber g, DateOnly ab)
    {
        int ich = K.Spieler; var b = P.Berg(v.Ziel); int tage = K.Planung.Bergtage(b.Id, v.Route); var r = K.Zeit.Reise(ich, b.Id, ab); K.Planung.MachtFrei(ab, ab.AddDays(r.TageHin + tage + r.TageZurueck)); if (K.Fahrten.Plane(new Fahrtplan(Kennung, b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour, b.Id, v.Route, ich, new[] { ich }, ab, tage)).Fahrt is not { } f) return;
        v.Fahrt = f.Nr; int n = b.Expedition ? 4 : I(R.Annahmen.GetProperty("alpentour_leute"), g.Gross ? "gross" : "klein"); var x = _exp[f.Nr] = new Expedition { Nr = f.Nr, Plan = new Aufstellung(b.Expedition ? Expeditionsart.Selbststaendig : Expeditionsart.Alpinstil, n, 2, 0, new int[4], 0), Geber = g.Kennung, Organisator = ich }; x.Marken["frei"] = 1; Trage(f, x.Plan, null); Vereinbare(f, x, ich, new Absprache(Beitragsart.Eingeladen)); K.Geld.GeberZahlt(g.Kennung, f.Nr, K.Geld.Geberkasse(g.Kennung)); if (b.Expedition) Beantrage(f.Nr); else FrageWen(f);
    }

    // ---- Zahlende Gäste (P149, P251) ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Höchstens zwei Gäste, nur mit Basislager. Jeder zahlt, was er kostet, und dazu bis zu 10.000 M. ANNAHME: Es kommt nur, wer den Leiter kennt oder aus seinem Land ist und genug Geld hat. Er bleibt im Basislager.
    /// </summary>
    public void SuchtGaeste(int fahrtNr, int fehlt)
    {
        if (fehlt <= 0 || Geplant(fahrtNr) is not { } f || !_exp.TryGetValue(fahrtNr, out var x) || x.Geber.Length > 0 || x.Plan.Art is Expeditionsart.Alpinstil or Expeditionsart.Allein or Expeditionsart.AlleinOhneSeil || K.Zeit.Sicherheit(f.Ziel, f.Abreise) == Unsicherheit.Krieg) return; int schon = x.Unten.Count(u => u.Posten == Aufgabe.Gast) + x.Abgemacht.Values.Count(a => a.Geld == Beitragsart.Gast), noch = Math.Min(R.GaesteHoechstens - schon, (int)Math.Ceiling(fehlt / (double)R.GastHoechstens)); if (noch <= 0) return; int je = Math.Min(R.GastHoechstens, (int)Math.Ceiling(fehlt / (double)noch)), chef = Verantwortlich(f, x);
        foreach (int w in _gaeste.Where(w => K.Bestand.Lebt(w) && !f.Leute.Contains(w) && (K.Beziehungen.Kennt(w, chef) || Wer(w).Land == Wer(chef).Land) && !_exp.Values.Any(y => y.Unten.Any(u => u.Wer == w)) && K.Geld.Konto(w) >= Gastkosten(f, x, w) + je).OrderByDescending(w => K.Beziehungen.Kennt(w, chef)).ThenByDescending(w => K.Beziehungen.Sympathie(w, chef)).ThenBy(w => w).Take(noch).ToArray())
        {
            if (SelbstDran(f.Leiter)) { K.Fragen.Stelle("expeditionen/gast", Text("frage_gast", ("wer", Name(w)), ("ziel", Berg(f.Ziel)), ("m", je), ("fehlt", fehlt)), new[] { Text("gast_ja", ("wer", Name(w))), Text("gast_nein") }, 0, 1, K.Heute.AddDays(14), w, f.Nr, je.ToString(CultureInfo.InvariantCulture), Anhaltegrund.Einladung); return; } NimmtGast(f, x, w, je);
        }
    }
    private int Gastkosten(Fahrt f, Expedition x, int wer) => K.Geld.Kosten(f.Leiter, f.Ziel, f.Art, Math.Max(1, f.Leute.Count), f.Abreise, Bergtage(f), x.Plan).Selbstkosten + K.Zeit.Reise(wer, f.Ziel, f.Abreise).Kosten;
    private void NimmtGast(Fahrt f, Expedition x, int wer, int gibt)
    {
        if (!K.Bestand.Lebt(wer) || !K.Geld.GibtDazu(f.Nr, wer, gibt)) return; K.Geld.Muss(wer, Gastkosten(f, x, wer), Zahlgrund.Reise); x.Unten.Add((wer, Aufgabe.Gast)); foreach (int w in f.Leute.Append(Verantwortlich(f, x)).Distinct()) if (w != wer && !K.Beziehungen.Kennt(wer, w)) K.Beziehungen.LerntKennen(wer, w, Kennenlernort.UeberFreunde); if (f.Leute.Contains(K.Spieler) && f.Leiter != K.Spieler && K.SpielerLebt) Sage(Text("gast_dabei", ("wer", Name(wer)), ("ziel", Berg(f.Ziel)), ("m", gibt)), wer);
    }
}
