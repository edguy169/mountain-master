using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;
using Auswegart = MountainMaster.Kern.Leiten.Auswegart;

namespace MountainMaster.Kern.Seiten.Spiel;

// Am Ausgangspunkt und in den Lagern (P78, P104, P119, P168, P221): das Lager und alle Leute, wer heute was tut, warten, beobachten, erkunden
public sealed partial class Spielwerte
{
    private Expeditionsteilnehmer Mich => Ex!.Leute.First(l => l.Nummer == _t.Ich);

    /// <summary>Plant und beginnt die Expedition, der Spieler leitet sie. Nein, wenn es auf dieser Linie keine Plätze für Lager gibt.</summary>
    /// <param name="alt">Die Expedition, die im selben Basislager auf eine andere Linie umzieht. Ihre Leute sind schon da und behalten, wie es ihnen geht.</param>
    private bool StarteExpedition(DateOnly tag, Expedition? alt = null, bool schonDa = false)
    {
        var linie = _kern.Ansicht.LinieAus(Planlinie); var g = _kern.Gelaende!; var packs = Gepackt(); if (alt is null && !schonDa && !_t.OhneRoute) KommtAn(packs, linie.Start, tag); if (alt is not null) packs.RemoveAll(p => alt.Leute.FirstOrDefault(l => l.Nummer == p.Wer) is { Da: false }); var leute = packs.Select(p => _kern.MitgliedMit(p, p.Wer == _t.Ich)).ToList(); var traeger = new HashSet<int>();
        _kern.LandDerSeite = _kern.Seitenland(_z.Berg, linie.Start, linie.Ziel);
        // Am Everest entscheidet die Seite, von der man kommt (P165): Von Norden sind es Leute aus Tibet
        if (alt is not null) { var ht = alt.Da.Where(l => l.Hochtraeger).Select(l => l.M).ToArray(); leute.AddRange(ht); traeger = ht.Select(h => h.Nummer).ToHashSet(); } else if (_z.Hochtraeger > 0) { var ht = Heuere(linie.Start, tag, _kern.LandDerSeite); leute.AddRange(ht); traeger = ht.Select(h => h.Nummer).ToHashSet(); }
        // Wer leitet, plant auch. Beim Umziehen auf eine andere Route bleibt es derselbe, solange er da ist
        int leitet = alt is not null ? (leute.Any(l => l.Nummer == alt.Leiter) ? alt.Leiter : _t.Ich) : leute.Any(l => l.Nummer == _z.Leitet) ? _z.Leitet : _t.Ich;
        var (flaschen, ohne) = WerOhne(leitet, leute, traeger, linie, tag); if (_kern.PlaneExpedition(leitet, leute, traeger, linie, tag, flaschen, ohne: ohne) is not { } plan) { if (alt is null) _kern.EntlasseHochtraeger(traeger); return false; }
        // So lange bleiben sie höchstens: der Plan des Leiters und die Hälfte dazu (Annahme, eine Genehmigung mit Datum gibt es im Prototyp nicht)
        _kern.BeginneExpedition(plan, leute, traeger, leitet, tag, Math.Clamp((int)Math.Ceiling(plan.Plan.Tage * 1.5), 14, 90)); _ = Ex!.Rollen; Ex!.Frei = _z.Frei; Mich.M.Ziel = Wichtigkeit; Ex!.Gewichte = Gewichte; _kern.BeginneLagerszenen(_t.Ich); return true;      // die Rollen stehen von tag an fest, nicht erst beim Ansehen
    }

    // ---- Was der Tag bringt ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Vorschlag des Leiters für heute, geändert um das, was der Spieler von Hand eingeteilt hat.</summary>
    private IReadOnlyList<Tagesauftrag> Auftraege()
    {
        var l = Ex!.Vorschlag().ToDictionary(a => a.Wer); foreach (var h in _t.VonHand) if (Ex.Leute.FirstOrDefault(x => x.Nummer == h.Wer) is { Da: true, Erkundet: null, AmNachbarn: false } x && x.Wo == h.Von && Ex.GiltNoch(h.Auftrag) && Ex.DarfArbeiten(x, h.Auftrag.Was)) l[h.Wer] = h.Auftrag; return l.Values.ToArray();
    }
    private Tagesauftrag? MeinAuftrag => Ex is { } x && x.Leute.Any(l => l.Nummer == _t.Ich && l.Da) && Auftraege().FirstOrDefault(a => a.Wer == _t.Ich) is { Wer: > 0 } a && a.Nach != a.Von ? a : null;

    /// <summary>Den eigenen Auftrag selbst gehen, Szene für Szene. Der Tag der anderen wird danach gerechnet.</summary>
    private string GeheEtappe()
    {
        var a = Auftraege(); // Wer vor dem Start eine andere Seite hinunter gewählt hat, geht am Gipfeltag dort hinunter. Über den eigenen Weg bleibt es bei den Lagern
        Bewegung.Weg Hinunter(Bewegung.Weg auf, Bewegung.Weg ab) => _z.Abstieg.Length > 0 && _kern.GewaehlterAbstieg(auf, ab, _z.Abstieg) is var w && AndereSeite(w, Ex!.Lager[0].Feld) ? w : ab;
        if (_kern.BeginneEtappe(a, Hinunter) is not { } tour) { EinTag(); return NachTag(); } var g = tour.Gruppen[0]; tour.Spielweise = _t.Weise ?? _kern.Voreinstellung(g.Leute.First(l => l.Nummer == _t.Ich), g.Auf, g.Ab, g.Beginn); _t.Heute = a.Select(x => HandAuftrag.Aus(x)).ToList(); _t.Unterwegs = true; _t.Gruende.Clear(); _kern.BeginneSzenen(_t.Ich); return Weiter();
    }
    private string NachEtappe()
    {
        HefteEin(Szenentagebuch); if (_kern.Bergtour is { } bt) _t.Vorfaelle.AddRange(bt.Verlauf.Vorfaelle.Where(v => v.Art != Vorfallart.Tot)); bool drueben = Drueben; _t.Unterwegs = false; var a = _t.Heute.Select(h => h.Auftrag).ToArray(); _t.Heute.Clear(); Rechne(a); return drueben ? Beende() : NachTag();
    }
    /// <summary>Ein Tag ohne den Spieler am Berg. Sein Auftrag wird dann grob gerechnet wie bei allen anderen. Gibt, warum man anhalten sollte.</summary>
    private IReadOnlyList<Haltegrund> EinTag() { Rechne(Auftraege()); return _t.Gruende; }
    private void Rechne(IReadOnlyList<Tagesauftrag> auftraege)
    {
        // Beim Abstieg ist nur noch wichtig, wenn jemandem etwas passiert (FIX-6)
        var x = Ex!; if (_abendVor is not { } vorher || !_spult) _abendVor = vorher = x.Lager.Select(l => (l.Weg, l.Steht, l.MaterialKg, l.Rationen, l.Flaschen)).ToArray(); if (!_spult || _abendAb < 0) { _abendAb = x.Meldungen.Count; _weg.Clear(); } int ab = x.Ereignisse.Count; x.SelbstGewaehlt = _t.VonHand.Any(h => h.Wer == _t.Ich); _t.SeileVorher = !_t.OhneRoute && Seilfelder is { Count: > 0 } oben ? oben[^1] : -1; x.Notruf = HoertNotruf; _t.Ruf = ""; _t.Gruende = x.TagMitGruenden(() => _kern.RechneTagMitNotfall(auftraege)).Where(g => g is not (Haltegrund.Auftrag or Haltegrund.Ende or Haltegrund.Frage) && !(x.ZiehtAb && g is (Haltegrund.GutesWetter or Haltegrund.GruppeZurueck or Haltegrund.EssenKnapp or Haltegrund.ZeitReichtNicht))).Distinct().ToList(); _t.Haltangaben = new(x.Haltangaben);
        _weg.AddRange(x.Ereignisse.Skip(Math.Min(ab, x.Ereignisse.Count)).Where(e => e.Kennung is "berg.heimgehen" or "berg.suche_aufgegeben" && e.Beteiligte.Count > 0)); _t.Gemeldet = _kern.Lagerszenen?.Tagebuch.Count ?? 0; _t.ImLager = Lagervorfaelle(x).ToList(); _kern.Lagerszenen?.Tag();
        _t.VonHand.RemoveAll(h => !h.Ruhig || x.Leute.FirstOrDefault(l => l.Nummer == h.Wer) is not { Da: true } l || l.Wo != h.Von); if (ReferenceEquals(Ex, x)) _t.Abend = Fmt.Fest(() => Abendsaetze(vorher).Select(s => new[] { s })).Select(s => s[0]).ToList(); BisHeute(x.Heute); MerkeRuf();
    }
    /// <summary>Auch von fremden Gruppen kann ein Hilferuf kommen. Dafür vergeht bei ihnen erst der Tag.</summary>
    private bool HoertNotruf(DateOnly heute)
    {
        BisHeute(heute); if (_kern.Gemeinschaft is not { } g || Ex is not { } x || g.Hilferuf(x, heute) is not (true, var funk)) return false; _t.Ruf = Fmt.Fest(() => T(funk ? "seite.ruf_funk" : "seite.ruf_hoeren")); return true;
    }
    private void MerkeRuf() { if (_t.Ruf.Length == 0 || Ex is null) return; _t.Tagebuch.Add(new(Ex.Heute.AddDays(-1), 12, _t.Ruf)); _t.Abend.Insert(0, _t.Ruf); }
    /// <summary>Was mit dem eigenen Körper war, und bei den anderen, was ernst ist und wovon man hier weiß (FIX-13, Fund 65, vorher las es niemand).</summary>
    private void Koerperliches(Expedition x, List<string> z)
    {
        if (x.Leute.FirstOrDefault(l => l.Nummer == _t.Ich) is not { } ich) return; var schon = new HashSet<string>(); int andere = 0;
        foreach (var m in x.Meldungen.Skip(Math.Clamp(_abendAb, 0, x.Meldungen.Count)))
        {
            bool eigen = m.Kletterer == _t.Ich; if (m.Was is Koerperereignis.Tot || x.Leute.FirstOrDefault(l => l.Nummer == m.Kletterer) is not { } wer) continue;
            if (!eigen && (!(m.Was is Koerperereignis.Zusammengebrochen or Koerperereignis.Erfroren or Koerperereignis.Oedem || m.Was is Koerperereignis.Verletzt or Koerperereignis.Unterkuehlt && m.Stufe >= Stufe.Mittel) || !x.Funk && wer.Wo != ich.Wo || ++andere > 3)) continue;
            string s = T(m.Text, ("name", Rufname(m.Kletterer)), ("zustand", m.Zustand is { } a ? T(Koerpertexte.Schluessel(a)) : ""), ("stufe", T(Koerpertexte.Schluessel(m.Stufe)))); if (!schon.Add(s)) continue; z.Add(s.EndsWith('.') ? s : s + "."); if (m.Was == Koerperereignis.Zusammengebrochen && wer.M.Lebt) z.Add(Abendort(x, wer));
        }
    }
    /// <summary>Wo einer, der zusammengebrochen ist, am Abend ist und wer bei ihm ist (RED Prototyp 20).</summary>
    private string Abendort(Expedition x, Expeditionsteilnehmer wer)
    {
        bool du = wer.Nummer == _t.Ich; if (!wer.Da) return wer.Vermisst is not null ? T("seite.abend_verschwunden", ("name", Rufname(wer.Nummer))) : wer.Heim ? T("seite.abend_ist_fort", ("name", Rufname(wer.Nummer))) : ""; string ort = wer.Wo == 0 ? T("seite.abend_ort_basis") : T("seite.abend_ort_lager", ("nr", Math.Min(wer.Wo, x.Letztes)));
        var mit = x.Da.Where(l => l != wer && l.Wo == wer.Wo).ToArray(); return T((du ? "seite.abend_bist_" : "seite.abend_ist_") + (mit.Length == 0 ? "allein" : "mit"), ("name", Rufname(wer.Nummer)), ("ort", ort), ("namen", mit.Length == 0 ? "" : Aufgezaehlt(mit)));
    }
    /// <summary>Wer heute für immer wegging: heimgefahren, oder es sucht ihn keiner mehr (RED Prototyp 16 und 19).</summary>
    private IEnumerable<string> Abschiede(Expedition x)
    {
        var neu = _weg; var heim = neu.Where(e => e.Kennung == "berg.heimgehen").SelectMany(e => e.Beteiligte).Distinct().Where(n => n != _t.Ich).Select(x.Von).ToArray();
        if (heim.Length > 0) yield return T(heim.Length == 1 ? "seite.abend_heim" : "seite.abend_heim_mehrere", ("namen", Aufgezaehlt(heim))); foreach (int n in neu.Where(e => e.Kennung == "berg.suche_aufgegeben").SelectMany(e => e.Beteiligte).Distinct()) yield return T("seite.abend_suche_vorbei", ("name", Rufname(n)));
    }
    /// <summary>Am Abend: was heute dazukam, was jetzt fertig ist und was noch fehlt (SPIELTEST-2, Punkt 14).</summary>
    private List<string> Abendsaetze(IReadOnlyList<(double Weg, bool Steht, double MaterialKg, double Rationen, double Flaschen)> vorher)
    {
        var x = Ex!; var z = Abschiede(x).ToList(); if (ZiehtAb) return z;
        for (int i = 1; i < x.Lager.Count && i < vorher.Count; i++)
        {
            var l = x.Lager[i]; var v = vorher[i]; if (l.Steht && !v.Steht) z.Add(T("seite.abend_steht", ("lager", Satzlager(i)))); else if (l.Weg > v.Weg + 1e-9 && !l.Steht) z.Add(T("seite.abend_seile", ("lager", Satzlager(i))));
            double kg = l.MaterialKg - v.MaterialKg, essen = l.Rationen - v.Rationen, luft = l.Flaschen - v.Flaschen;
            var teile = new[] { kg >= 1 ? T("seite.feld_kilo", ("kg", Fmt.Zahl(Math.Round(kg)))) : "", essen >= 1 ? T("seite.abend_essen", ("zahl", Fmt.Zahl(Math.Floor(essen)))) : "", luft >= 1 ? T("seite.abend_flaschen", ("zahl", Fmt.Zahl(Math.Floor(luft)))) : "" }.Where(s => s.Length > 0).ToArray();
            if (teile.Length > 0) z.Add(T("seite.abend_gebracht", ("lager", Satzlager(i)), ("was", string.Join(", ", teile))));
        }
        if (x.Sturmnacht is { } sn) z.Insert(0, T(sn.Wer == 0 ? "seite.sturm_keiner" : sn.Wer == _t.Ich ? "seite.sturm_du" : "seite.sturm_anderer", ("name", sn.Wer == 0 ? "" : Rufname(sn.Wer))) + " " + (sn.Angeschlagen + sn.Kaputt == 0 ? T("seite.sturm_heil") : T("seite.sturm_schaden", ("angeschlagen", sn.Angeschlagen), ("kaputt", sn.Kaputt))));
        Koerperliches(x, z); z.RemoveAll(s => s.Length == 0); if (z.Count == 0) z.Add(T("seite.abend_nichts"));
        int fehlt = Enumerable.Range(1, x.Fest).Count(i => !x.Lager[i].Steht); if (!x.ZiehtAb) z.Add(fehlt == 0 ? T(x.Lager.Skip(x.Fest + 1).Any(l => !l.Steht) ? "seite.abend_feste_lager" : "seite.abend_alle_lager") : T("seite.abend_fehlt", ("lager", Satzlager(Enumerable.Range(1, x.Fest).First(i => !x.Lager[i].Steht))), ("zahl", Fmt.Zahl(fehlt))));
        if (MeinAuftrag is { } a) z.Add(T("seite.abend_morgen", ("was", Aufgabentext(a.Was, a.Nach)))); return z;
    }

    /// <summary>Auch für die anderen Teams vergeht die Zeit.</summary>
    private void BisHeute(DateOnly tag) => _kern.UntenBis(tag, !_spult);
    private bool _spult;
    /// <summary>Wie es vor dem Vorspulen war. „Der Tag“ erzählt danach alles, was in den übersprungenen Tagen dazukam, nicht nur den letzten (FIX-13, Fund 26).</summary>
    private (double Weg, bool Steht, double MaterialKg, double Rationen, double Flaschen)[]? _abendVor; private int _abendAb = -1; private readonly List<Entscheiden.Bergereignis> _weg = new();
    private string NachTag() => Ex is not { Stand: Expeditionsstand.Laeuft } x || !Mich.M.Lebt || Mich.Heim ? Beende() : x.Gipfelfrage is not null ? Frage(GipfelTag) : x.Seilfrage is not null ? Frage(SeilDa) : x.Nachsteigerfrage is not null ? Frage(NachsteigerDa) : x.LagerFrage is not null ? Frage(LagerWeg) : x.AlleinFrage ? Frage(AlleinWeiter) : x.MitmachFrage is not null ? Frage(NochDabei) : x.Bebenfrage is not null ? Frage(Beben) : x.EssenFrage(Auftraege()) ? Frage(EssenAus) : x.Sturmfrage is not null ? Frage(Sturm) : Suchfrage is not null ? Frage(Suchen) : Seitennamen.Expedition;
    private bool ZiehtAb => Ex is { ZiehtAb: true };
    private string Frage(string was) { _t.Frage = was; return Seitennamen.Frage; }

    /// <summary>Was die eigene Figur gestern im Lager mitbekommen hat, in denselben Sätzen wie am Berg (S4.7).</summary>
    private string Lagermeldung => _kern.Lagerszenen is { } l && Ex is { } x && l.Tagebuch.Count > _t.Gemeldet && l.Tagebuch[^1] is { } s ? string.Join(' ', s.Jetzt.Select(l.Erzaehler.Text).Concat(s.Gesagt.Select(g => g.Wer is { } w ? T("seite.spiel_sagt", ("name", l.Erzaehler.Name(w)), ("text", l.Erzaehler.Text(g))) : l.Erzaehler.Text(g)))) : "";

    // ---- Warten, beobachten, erkunden, bevor es losgeht -------------------------------------------------------------------------------------------------------

    private const int Los = 0, Warten = 1, Glas = 2, Zuschauen = 3, Erkunden = 4, Einueben = 5, Anpassen = 6;
    private MountainMaster.Kern.Linien.Aussichtsplatz? Aussichtspunkt => Gruppe is { } g && g.Leute.First(l => l.Nummer == _t.Ich) is { Lebt: true } ich && g.Lebende.Count() > 1 ? _kern.Aussicht(ich, _kern.Ansicht.LinieAus(Planlinie), g.Feld, Tourtag).FirstOrDefault() : null;
    /// <summary>Was man am Ausgangspunkt tun kann. Was nichts bringt, steht nicht da.</summary>
    private List<int> Unten()
    {
        var l = new List<int> { Los, Warten }; if (Gruppe is not { } g || _kern.Bergtour is not { } t) return l; if (Kern.Notfall.Rueckkehr.KannNichtGehen(_kern.Koerper(_t.Ich))) return new() { Warten }; if (Anpassungsrunde() is not null) l.Add(Anpassen); if (Wandziel && GeuebtHier < 30) l.Add(Einueben); if (t.KannSpaehen(g) == Spaehgrund.Geht && g.Leute.First(x => x.Nummer == _t.Ich).Karte is { } k && _kern.Ansicht.LinieAus(Planlinie).Unbekannte(k) >= 0) l.Add(Glas); if (t.KannSpaehen(g, Spaehart.Zuschauen) == Spaehgrund.Geht) l.Add(Zuschauen); if (Aussichtspunkt is not null) l.Add(Erkunden); return l;
    }
    private static readonly string[] Untentexte = { "seite.spiel_los", "seite.spiel_warten", "seite.spiel_fernglas", "seite.spiel_zuschauen", "seite.spiel_erkunden", "seite.spiel_einueben", "seite.spiel_anpassen" };
    private string Uebungsroute => Planlinie.Route ?? string.Join(',', Planlinie.Felder);
    private int GeuebtHier => _t.GeuebtRoute == Uebungsroute ? _t.Geuebt : 0;
    private void UebeEin()
    {
        if (GeuebtHier == 0 || Gruppe is not { } g) return; double punkte = _kern.Unterwegs.Regeln.Punkte.Geuebt(new Bewegung.Einuebung(GeuebtHier, true)); foreach (var l in g.Leute) l.Geher.Eingeuebt = Math.Max(l.Geher.Eingeuebt, punkte);
    }
    /// <summary>
    /// Ohne Lager und Expedition passt man sich an, indem man eine Weile höher schläft (SPIELTEST-2, Punkt 7). Wie hoch, wie lang und ob es überhaupt nötig ist, rechnet derselbe Planer wie für die Expeditionen. Null, wenn es nichts bringt.
    /// </summary>
    private (double Hoehe, int Naechte, int Unten)? Anpassungsrunde()
    {
        if (Ex is not null || _t.OhneRoute || Gruppe is not { } g || _kern.Gelaende is not { } karte || g.Lebende.FirstOrDefault(l => l.Nummer == _t.Ich) is not { } ich) return null;
        var planer = _kern.Expeditionsplaner.Hoehe; double basis = karte.Z[g.Feld], oben = karte.Z[_kern.Ansicht.LinieAus(Planlinie).Felder[^1]]; if (oben - ich.Koerper.Anpassung < _kern.Expeditionsplaner.Aufbau.NichtUeber) return null;
        var stufen = new List<double>(); for (double h = Math.Max(basis, ich.Koerper.Anpassung) + planer.JeRunde; h < oben; h += planer.JeRunde) stufen.Add(h); stufen.Add(oben);
        var plan = planer.Plane(ich.Wer, basis, stufen, angepasst: ich.Koerper.Anpassung); if (plan.Runden.Count == 0) return null; var r = plan.Runden[0];
        double hoehe = Math.Min(stufen[r.Lager], planer.Hoechstens); return hoehe <= ich.Koerper.Anpassung ? null : (hoehe, r.Naechte, r.UntenTage);
    }
    private void PasseAn()
    {
        if (Anpassungsrunde() is not { } r || Gruppe is not { } g || _kern.Bergtour is not { } t) return; var tag = Tourtag; t.WarteUnten(g, r.Naechte + r.Unten);
        foreach (var l in g.Lebende) for (int i = 0; i < r.Naechte; i++) _kern.Koerperregeln.TagNurHoehe(l.Koerper, r.Hoehe, r.Hoehe, false);
        HefteEin(tag, 12, () => T("seite.spiel_tag_angepasst", ("hoehe", Fmt.Meter(Math.Round(r.Hoehe / 10) * 10))));
    }
    private string TuUnten(int was)
    {
        if (Gruppe is not { } g || _kern.Bergtour is not { } t) return Seitennamen.Expedition; var tag = Tourtag; int vorher = t.Verlauf.Vorfaelle.Count;
        switch (was)
        {
            // Wer seit gestern krank ist oder verletzt zurückkam, bleibt da. Man sieht es, bevor man losgeht
            case Los: if (WerFehlt()) { StelleTour(tag, false); return Seitennamen.Expedition; } if (_z.ErstErkunden) { _z.ErstErkunden = false; if (Aussichtspunkt is not null) return Erkunde(); } return AlleinVorDerDaemmerung(g) is null ? GehLos() : Frage(NachtLos);
            case Warten: t.WarteUnten(g, 1); break;
            case Anpassen: PasseAn(); break;
            case Glas: case Zuschauen: var (_, klar) = t.Spaehe(g, was == Glas ? Spaehart.Fernglas : Spaehart.Zuschauen); HefteEin(tag, 12, () => T(klar > 0 ? was == Glas ? "seite.spiel_tag_fernglas" : "seite.spiel_tag_zugeschaut" : "seite.spiel_tag_nichts_gesehen")); break;
            case Erkunden: return Erkunde();
            // ANNAHME: Das Seil hängt dafür von oben, ein Tag am Seil zählt als ein Tag geübt
            case Einueben: _t.Geuebt = GeuebtHier + 1; _t.GeuebtRoute = Uebungsroute; t.WarteUnten(g, 1); UebeEin(); break;
        }
        BisHeute(Tourtag); if (!g.Lebende.Any(l => l.Nummer == _t.Ich)) return Beende(); return UnglueckUnten(t, vorher) ? Frage(Unglueck) : Seitennamen.Expedition;
    }
    private const string Unglueck = "unglueck_unten";
    /// <summary>Kam beim Warten jemand zu Schaden, hält das Spiel an und sagt, wer und wodurch. Wer tot ist oder nicht mitkann, ist danach nicht mehr im Team, auch nicht beim Packen (WM-FUNDE, O F17 und F19).</summary>
    private bool UnglueckUnten(Bergtour t, int vorher)
    {
        var neu = t.Verlauf.Vorfaelle.Skip(vorher).Where(v => v.Art is >= Vorfallart.Mittel and <= Vorfallart.Tot).ToArray(); if (neu.Length == 0) return false;
        _t.Unglueck = neu.Select(v => Fmt.Fest(() => T("szene.wer_was", ("wer", v.Kletterer == _t.Ich ? T("szene.du") : K(v.Kletterer).Name), ("was", v.Art == Vorfallart.Tot ? Fmt.Todeshergang(v) : v.Art == Vorfallart.Erfroren ? T("seite.unglueck_erfroren") : Fmt.Unfallhergang(v))))).ToList();
        foreach (var v in neu.Where(v => v.Art == Vorfallart.Tot)) _t.Verluste.Add(new Verlust { Wer = v.Kletterer, Tag = v.Tag, Satz = Fmt.Fest(() => T("szene.wer_was", ("wer", K(v.Kletterer).Name), ("was", Fmt.Todeshergang(v)))) });
        foreach (string satz in _t.Unglueck.ToArray()) HefteEin(Tourtag, 20, () => Fmt.Lies(satz)); if (WerFehlt()) StelleTour(Tourtag, false); return true;
    }
    /// <summary>An welchem Tag einer starb, der beim Warten umkam.</summary>
    public DateOnly? Todestag(int wer) => _t.Verluste.FirstOrDefault(v => v.Wer == wer)?.Tag;
    /// <summary>Zu zweit zum besten Aussichtsplatz und zurück, als eigene kleine Tour. Die anderen warten.</summary>
    private string Erkunde()
    {
        if (Aussichtspunkt is not { } platz || Gruppe is not { } g) return Seitennamen.Expedition; var bisher = _kern.Bergtour!.Verlauf.Unten(Tourtag); var ich = g.Leute.First(l => l.Nummer == _t.Ich); var mit = g.Lebende.Where(l => l != ich).MaxBy(l => l.Wer[Faehigkeit.Risiko])!; if (_kern.BeginneErkundung(new[] { ich, mit }, platz, g.Feld, g.Jetzt) is null) return Seitennamen.Expedition;
        _kern.Bergtour!.Spielweise = Spielweise.BeiGefahr; (_t.TageGewartet, _t.TageErkundet) = bisher; _t.Erkundet = true; return GehLos();
    }
    private string NachErkundung()
    {
        HefteEin(Szenentagebuch); var ende = Tourtag.AddDays(1); _t.TageErkundet += ende.DayNumber - _kern.Bergtour!.Verlauf.Beginn.DayNumber; bool lebe = !_kern.Koerper(_t.Ich).Tot, heil = Gruppe is { Stand: Gruppenstand.Unten }; if (!lebe || !heil) { _t.Erkundet = false; return Beende(); }
        _t.Erkundet = _t.Unterwegs = false; WerFehlt(); StelleTour(ende, false); BisHeute(ende); return Seitennamen.Expedition;
    }

    // ---- Expedition -------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Lager setzt, wer leitet, vor dem ersten Tag oder später im Basislager (SPIELTEST-2, Punkt 7).</summary>
    private bool LagerAenderbar => Ex is { } x && !_t.Unterwegs && !_t.OhneRoute && x.Letztes > 0 && x.Chef.M.Spieler && x.Leiter == _t.Ich && x.Von(_t.Ich).Wo == 0 && x.Angriff is null && x.Fragt is null && !x.ZiehtAb;
    public void LagerplatzTu(int feld)
    {
        if (!_t.Lagerwahl || !LagerAenderbar) return; var x = Ex!; var lager = x.Lager.Skip(1).ToList(); var da = lager.FirstOrDefault(l => l.Feld == feld);
        if (da is not null ? da.Steht || lager.Count == 1 : !_kern.Zeltplaetze.Contains(feld)) return;
        _kern.BaueLager(x, da is not null ? lager.Where(l => l != da).Select(l => l.Feld).ToArray() : lager.Select(l => l.Feld).Append(feld).ToArray());
    }
    /// <summary>Die Plätze, die beim Lagersetzen noch frei sind. Sie halten Abstand, damit die Schilder lesbar bleiben.</summary>
    private IEnumerable<int> FreiePlaetze(float[] z)
    {
        if (!_t.Lagerwahl || !LagerAenderbar) return Array.Empty<int>(); var x = Ex!; var frei = _kern.Zeltplaetze; var belegt = x.Lager.Select(l => (double)z[l.Feld]).ToList(); var aus = new List<int>();
        double spanne = frei.Count == 0 ? 0 : (frei.Max(f => z[f]) - (double)z[x.Lager[0].Feld]) / 12;
        foreach (int f in frei) if (belegt.All(h => Math.Abs(h - z[f]) >= Math.Max(15, spanne))) { aus.Add(f); belegt.Add(z[f]); }
        int hoechstens = Math.Max(3, 8 - x.Letztes); if (aus.Count > hoechstens) aus = Enumerable.Range(0, hoechstens).Select(i => aus[i * (aus.Count - 1) / (hoechstens - 1)]).Distinct().ToList();
        return aus;
    }
    /// <summary>Statt wessen man sich meldet: der Letzte, den der Leiter eingeteilt hat. Sagt er ja, tauschen sie.</summary>
    private void Melden(Leiten.Expedition x, Gipfelangriff an)
    {
        int statt = an.Leute.LastOrDefault(n => n != x.Leiter); if (statt == 0) statt = an.Leute[^1]; var (ja, _) = x.MeldetSich(_t.Ich, statt); if (ja) an.Leute[Array.IndexOf(an.Leute, statt)] = _t.Ich;
    }
    /// <summary>Warum es anhielt, mit Namen und Lager (Fund 27).</summary>
    private string Haltsatz(Haltegrund g)
    {
        string allgemein = T(Leitentexte.Schluessel(g)); var a = _t.Haltangaben.GetValueOrDefault(g); if (g == Haltegrund.LagerWeg) return Ex is { } y && (y.LagerFrage is { } f ? f.Lager : a?.Lager ?? -1) is > 0 and var nr ? T("seite.halt_lager_weg", ("lager", Satzlager(nr))) : allgemein;
        if (Ex is not { } x || a is null || a.Wer.Length == 0) return g == Haltegrund.Notruf && _t.Ruf.Length > 0 ? Fmt.Lies(_t.Ruf) : allgemein; var wer = a.Wer.Select(n => x.Leute.FirstOrDefault(l => l.Nummer == n)).Where(l => l is not null).Select(l => l!).ToArray(); if (wer.Length == 0) return allgemein;
        string namen = Aufgezaehlt(wer), zahl = wer.Length == 1 ? "" : "_mehrere"; if (g is Haltegrund.GruppeZurueck or Haltegrund.Gipfel) return T("seite.halt_" + (g == Haltegrund.Gipfel ? "gipfel" : "zurueck") + zahl, ("namen", namen)); if (g is not (Haltegrund.Todesfall or Haltegrund.JemandKrank or Haltegrund.Notruf)) return allgemein;
        string ort = string.Join(", ", wer.Select(l => Math.Min(l.Wo, x.Letztes)).Distinct().Order().Select(Satzlager)); return T("seite.halt_" + (g == Haltegrund.Todesfall ? "tot" : g == Haltegrund.Notruf ? "hilfe" : "krank") + zahl, ("namen", namen), ("ort", ort));
    }
    /// <summary>Höchstens drei Namen, dahinter, wie viele es noch sind.</summary>
    private string Aufgezaehlt(IReadOnlyList<Expeditionsteilnehmer> wer) { var n = wer.OrderBy(l => l.Nummer == _t.Ich ? 0 : l.Hochtraeger ? 2 : 1).Select(l => Rufname(l.Nummer)).ToArray(); int viele = n.Length > 4 ? 3 : n.Length; string vorn = string.Join(", ", n.Take(n.Length > viele ? viele : n.Length - 1)); return n.Length == 1 ? n[0] : T("seite.halt_und", ("namen", vorn), ("letzter", n.Length > viele ? T("seite.halt_weitere", ("zahl", n.Length - viele)) : n[^1])); }
    private const string NochDabei = "noch_dabei"; private const string GipfelTag = "gipfel_tag"; private const string SeilDa = "seil_schaden"; private const string NachsteigerDa = "nachsteiger"; private const string Leihen = "leihen"; private const string Bitten = "bitten"; private const string Bittantwort = "bitten_antwort"; private bool _bittenJa; private string _bittenWer = "";
    private (MountainMaster.Kern.AndereTeams.Team Von, MountainMaster.Kern.AndereTeams.Team Wer, bool Darf)? Leihbitte => _kern.Gemeinschaft?.Leihfrage is { } f && MeinTeam(f.Von) ? f : null;
    private bool MeinTeam(MountainMaster.Kern.AndereTeams.Team t) => Ex is { } x ? ReferenceEquals(t.Expedition, x) : ReferenceEquals(t, _kern.Gemeinschaft?.Spieler);
    private string NachFremden() => Ex is not null ? NachTag() : _t.Unterwegs ? Seitennamen.AmBerg : TourSeite;
    /// <summary>Auf der Tour: Will jemand an die eigenen Seile, oder braucht man die eines anderen, wird gefragt.</summary>
    private string? Fremdfrage => !_t.Unterwegs || Ex is not null ? null : Leihbitte is not null ? Frage(Leihen) : Bitte is not null ? Frage(Bitten) : null;
    private (MountainMaster.Kern.AndereTeams.Team Von, MountainMaster.Kern.AndereTeams.Team Wer)? Bitte => _kern.Gemeinschaft?.Bittfrage is { } f && MeinTeam(f.Wer) ? f : null;
    private string Leihsatz((MountainMaster.Kern.AndereTeams.Team Von, MountainMaster.Kern.AndereTeams.Team Wer, bool Darf) f) => T(f.Darf ? "seite.leihen_ja_gesagt" : "seite.leihen_nein_gesagt", ("name", Rufname(f.Wer.Sprecher().Nummer)));
    /// <summary>Volle Stunden wie im Satz am Berg (P38).</summary>
    private static int Aufzeit(double uhr) => (((int)Math.Round(uhr, MidpointRounding.AwayFromZero) % 24) + 24) % 24;
    private string Nachsteigersatz(int wer) => T("seite.nachsteiger", ("wer", Rufname(wer)));
    private string Gipfelsatz(Gipfelfrage f) => !f.Leitet ? T("seite.gipfeltag_mit") : T(f.Los < 0 ? "seite.gipfeltag_abend" : "seite.gipfeltag", ("uhr", Fmt.Uhr(Aufzeit(f.Los))), ("um", Fmt.Uhr(Aufzeit(f.Umkehr))));
    /// <summary>Welche Antworten es gibt, als Nummern für <see cref="Leiten.Expedition.AntworteGipfel"/>.</summary>
    private static int[] Gipfelwahl(Gipfelfrage f) => new[] { 0, 1, 2, 5, 6, 3, 4 }.Where(w => w switch { 0 => true, 1 or 2 => f.Leitet, 5 => f.Leitet && f.Versatz > -1, 6 => f.Leitet && f.Versatz < 1, 3 => !f.Oben, _ => f.Reicht is not null }).ToArray();
    private IEnumerable<string> Gipfelantworten(Gipfelfrage f) => Gipfelwahl(f).Select(w => T(w switch { 0 => "seite.gipfeltag_so", 1 => "seite.gipfeltag_frueher", 2 => "seite.gipfeltag_spaeter", 3 => "seite.gipfeltag_zu_spaet_" + (int)Ex!.Spaet, 5 => "seite.gipfeltag_umkehr_frueher", 6 => "seite.gipfeltag_umkehr_spaeter", _ => "seite.gipfeltag_trotzdem_" + (f.Trotzdem ? 1 : 0) }));
    private string Seilsatz(int etappe) => T("seite.seil_schaden", ("lager", Satzlager(etappe)));
    private static string Mitmachtitel(Mitmachfrage f) => f.Grund switch { Mitmachgrund.Krank => "seite.mitmachen_krank", Mitmachgrund.Todesfall => "seite.mitmachen_tod", Mitmachgrund.NachVersuch => "seite.mitmachen_versuch", _ => "seite.mitmachen_vertrauen" };
    /// <summary>Weiter, unten bleiben, heimgehen. Wer leitet, kann nicht einfach unten bleiben.</summary>
    private IReadOnlyList<Mitmachen> Mitmachwege() => Ex!.MitmachFrage?.Grund == Mitmachgrund.NachVersuch ? new[] { Mitmachen.MachtMit, Mitmachen.BleibtUnten } : Ex!.Leiter == _t.Ich ? new[] { Mitmachen.MachtMit, Mitmachen.GehtHeim } : new[] { Mitmachen.MachtMit, Mitmachen.BleibtUnten, Mitmachen.GehtHeim };
    /// <summary>Wer leitet, kann alles selbst einteilen, statt den Vorschlag seiner Figur zu nehmen (P119, FIX-13, Fund 37).</summary>
    private bool KannEinteilen => Ex is { ZiehtAb: false, Stand: Expeditionsstand.Laeuft } x && !_t.Unterwegs && x.Leiter == _t.Ich && x.Chef.M.Spieler;
    public void SelbstEinteilen() { if (KannEinteilen) { Ex!.SelbstEinteilen = !Ex.SelbstEinteilen; _t.VonHand.Clear(); } }
    private sealed record Ding(string Titel, params (string Text, Func<string> Tu)[] Knoepfe) { public string Grund { get; init; } = ""; }
    /// <summary>Höchstens drei Dinge, das Wichtigste zuerst (P325).</summary>
    private List<Ding> Jetzt()
    {
        var l = new List<Ding>(); if (_t.Unterwegs) { l.Add(new(Szene is { } s && _kern.Szenen is { } f ? Gross(f.Erzaehler.Ortsname(s.Ort)) : "", (T("seite.alle_nav_berg"), () => Seitennamen.AmBerg))); return l; }
        if (_t.Lagerwahl && LagerAenderbar)
        {
            var e = Ex!; int seile = Math.Min(e.Fest, e.Letztes); bool geht = e.Plan.Aufbau.Mitte < Aufbauplaner.Nie;
            l.Add(new(T("seite.lager_waehlen"), (T("seite.lager_fertig"), () => { _t.Lagerwahl = false; return Seitennamen.Expedition; }))
            { Grund = T(geht ? "seite.lager_waehlen_grund" : "seite.lager_geht_nicht", ("lager", e.Letztes), ("kg", Fmt.Zahl(Math.Round(e.Plan.Kg))), ("tage", Tage((int)Math.Ceiling(e.Plan.Tage))), ("seile", seile <= 0 ? T("seite.plan_fixseile_keine") : Satzlager(seile))) }); return l;
        }
        if (Lehrdinge() is { } lehre) return lehre; if (Eigendinge() is { } eigene) return eigene;
        if (RueckwegFehlt()) l.Add(new(T("seite.warnung_rueckweg"), (T("seite.warnung_rueckweg_packen"), () => Seitennamen.Packliste)));
        if (_t.OhneRoute) { if (Gruppe is not null) l.Add(ErstAnsehen()); return l; }
        if (Ex is null && _t.Zurueck) l.Add(new(T("seite.zurueck_titel"), Weitermachen(true).ToArray()) { Grund = string.Join(" ", _t.Fehlen.Select(Fehltsatz)) });
        if (Ex is not { } x) { if (Gruppe is { } g) l.Add(new(Bereitsatz(g), Unten().Select(u => (u == Anpassen && Anpassungsrunde() is { } r ? T(Untentexte[u], ("hoehe", Fmt.Meter(Math.Round(r.Hoehe / 10) * 10)), ("tage", Tage(r.Naechte + r.Unten))) : T(Untentexte[u]), (Func<string>)(() => TuUnten(u)))).Concat(KannWechseln ? new (string, Func<string>)[] { (T("seite.grund_andere_route"), RouteSuchen) } : Array.Empty<(string, Func<string>)>()).ToArray()) { Grund = (_t.Zurueck || _t.Fehlen.Count == 0 ? "" : string.Join(" ", _t.Fehlen.Select(Fehltsatz)) + " ") + Startgrund(g) + (_kern.Bergtour is { } bt && bt.KannSpaehen(g) == Spaehgrund.NichtsNeues ? " " + T(Leitentexte.Schluessel(Lagergrund.NichtsNeues)) : "") }); if (Antrag() is { } auch) l.Add(auch); return l; }
        if (x.Fragt is { } stand)
        {
            var wahl = new List<(string, Func<string>)>();
            if (x.KannNochmal) wahl.Add((T("seite.spiel_nochmal"), () => { x.NochEinVersuch(); return Seitennamen.Expedition; }));
            wahl.AddRange(Weitermachen(false));
            if (MeineFahrt is not null && x.Leiter == _t.Ich) wahl.Add((T("seite.spiel_kleineres_ziel"), () => Frage(KleineresZiel)));
            wahl.Add((T("seite.spiel_heimfahren"), () => { x.FahrHeim(); return NachTag(); }));
            l.Add(new(T("seite.spiel_wie_weiter"), wahl.ToArray()) { Grund = T("seite.spiel_wie_weiter_" + (x.Leute.Any(p => p.WarOben) && !x.AuftragErfuellt && x.Gehoert != Traegerschaft.Firma && !Mich2(x).WarOben ? x.KannNochmal ? "ohne_dich" : "ohne_dich_heim" : x.Leute.Any(p => p.WarOben) ? !x.KannNochmal ? "oben" : x.AuftragErfuellt ? "auftrag" : x.Gehoert == Traegerschaft.Firma ? "gaeste" : "erster" : stand == Expeditionsstand.ZeitVorbei ? "zeit" : stand == Expeditionsstand.ZuGefaehrlich ? "gefahr" : stand == Expeditionsstand.NachUnglueckSchluss ? "unglueck" : "keiner")) + (stand == Expeditionsstand.KeinerMehrFuerDenGipfel && Warumsatz(x) is { Length: > 0 } warum ? " " + T("seite.keiner_bleibt", ("gruende", warum)) : "") }); return l;
        }
        if (x.ZiehtAb && x.Endgrund is { } aus) l.Add(new(T("seite.ende_titel")) { Grund = T("seite.ende_grund", ("grund", Gross(T(Leitentexte.Schluessel(aus))))) });
        if (x.AlleinFrage) l.Add(new(T("seite.spiel_allein_frage"), (T("seite.spiel_entscheiden"), () => Frage(AlleinWeiter))) { Grund = Warumsatz(x) });
        if (Leihbitte is { } lb) l.Add(new(Leihsatz(lb), (T("seite.spiel_entscheiden"), () => Frage(Leihen))));
        if (Bitte is { } bf) l.Add(new(T("seite.bitten", ("name", Rufname(bf.Von.Sprecher().Nummer))), (T("seite.spiel_entscheiden"), () => Frage(Bitten))));
        if (x.Gipfelfrage is { } gf) l.Add(new(Gipfelsatz(gf), (T("seite.spiel_entscheiden"), () => Frage(GipfelTag))));
        if (x.Seilfrage is { } sk) l.Add(new(Seilsatz(sk), (T("seite.spiel_entscheiden"), () => Frage(SeilDa))));
        if (x.Nachsteigerfrage is { } ns) l.Add(new(Nachsteigersatz(ns), (T("seite.spiel_entscheiden"), () => Frage(NachsteigerDa))));
        if (x.MitmachFrage is { } mf) l.Add(new(T(Mitmachtitel(mf)), (T("seite.spiel_entscheiden"), () => Frage(NochDabei))));
        if (x.LagerFrage is not null) l.Add(new(Haltsatz(Haltegrund.LagerWeg), (T("seite.spiel_entscheiden"), () => Frage(LagerWeg))));
        if (x.EssenFrage(Auftraege())) l.Add(new(T("seite.essen_frage"), (T("seite.spiel_entscheiden"), () => Frage(EssenAus))));
        if (x.Bebenfrage is not null) l.Add(new(T("seite.beben_frage"), (T("seite.spiel_entscheiden"), () => Frage(Beben))));
        if (Suchfrage is { } su) l.Add(new(Suchsatz(su), (T("seite.spiel_entscheiden"), () => Frage(Suchen))));
        if (x.Sturmfrage is not null) l.Add(new(T(Leitentexte.Sturm.Frage), (T("seite.spiel_entscheiden"), () => Frage(Sturm))));
        if (x.FragtObErsSagt(_t.Ich)) l.Add(new(T("seite.krank_frage"), (T("seite.krank_sagen"), () => { x.SagtEs(_t.Ich, true); return Seitennamen.Expedition; }), (T("seite.krank_schweigen"), () => { x.SagtEs(_t.Ich, false); return Seitennamen.Expedition; })) { Grund = T("seite.krank_grund") });
        if (MeinAuftrag is { } a) l.Add(new(T("seite.spiel_dein_tag", ("was", Aufgabentext(a.Was, a.Nach))), (T("seite.spiel_selbst_gehen"), GeheEtappe), (T("seite.spiel_heute_bleiben"), () => { BleibeHeute(x, a); return Seitennamen.Expedition; })) { Grund = Grundtext(x.Warum(_t.Ich, a)) + (!x.SelbstEinteilen && _t.VonHand.All(h => h.Wer != _t.Ich) && x.IstIhmZuViel(_t.Ich, Auftraege()) ? " " + T("seite.spiel_zu_gefaehrlich") : "") }); else if (x.KannWiederMit(_t.Ich)) l.Add(new(T(x.WartetAufsHeimgehen(_t.Ich) ? "seite.mitmachen_wartet_heim" : "seite.mitmachen_unten"), (T("seite.mitmachen_wieder"), () => { x.MachtWiederMit(_t.Ich); return Seitennamen.Expedition; })) { Grund = x.WartetAufsHeimgehen(_t.Ich) ? T("seite.mitmachen_wartet_heim_grund") : "" }); else if (l.Count == 0) l.Add(x.SelbstEinteilen && x.Leiter == _t.Ich && x.Angriff is null ? new(T("seite.einteilen_selbst")) { Grund = T("seite.einteilen_selbst_grund") } : Wartet(x));
        if (x.DarfFragen(_t.Ich) && x.Erreicht(_t.Ich, x.Leiter)) l.Add(new(T(x.Gehoert == Traegerschaft.Firma ? "seite.gipfel_nur_gaeste" : "seite.gipfel_erreicht_schluss"), (T("seite.gipfel_fragen"), () => { var (ja, grund) = x.FragtNachGipfel(_t.Ich); HefteEin(x.Heute, 8, () => ja ? T("seite.gipfel_fragen_ja") : T(grund == Absagegrund.NichtFit ? "seite.gipfel_nein_fit" : grund == Absagegrund.ZuSchwach ? "seite.gipfel_nein_schwach" : "seite.gipfel_nein_ziel")); return Seitennamen.Expedition; })));
        if (Ausgemacht(x) is { } wort) l.Add(wort); if (x.DarfHeim(_t.Ich)) l.Add(new(T("seite.heim_titel"), (T("seite.heim_knopf"), () => Frage(HeimFrage))) { Grund = T("seite.heim_grund") });
        if (x.Angriff is { Zurueck: false } an)
        {
            // Nur der Leiter ruft zurück. Wer nicht leitet, kann sich melden, solange sie noch nicht los sind (P68, P119)
            if (x.Leiter == _t.Ich && !an.Leute.Any(n => x.Von(n).Da && x.Erreicht(_t.Ich, n))) l.Add(new(T("seite.spiel_kein_kontakt")));          // ohne Funk ruft man keinen zurück, den man nicht sieht (F17)
            else if (x.Leiter == _t.Ich) l.Add(new(an.Leute.Select(x.Von).Where(p => p.Da).ToArray() is { Length: > 0 } gt && gt.All(p => p.Wo == gt[0].Wo) && Auftraege().All(q => !an.Leute.Contains(q.Wer) || q.Von == q.Nach) ? T("seite.spiel_gipfelteam_wartet", ("lager", gt[0].Wo == 0 ? ImSatz(Lagername(0)) : Satzlager(gt[0].Wo))) : T("seite.spiel_gipfelteam"), (T("seite.spiel_zurueckrufen"), () => { x.RufeZurueck(); return Seitennamen.Expedition; })));
            else if (!an.Aufgebrochen && !an.Leute.Contains(_t.Ich) && x.Erreicht(_t.Ich, x.Leiter) && x.Leute.Any(p => p.Nummer == _t.Ich && p is { Da: true, WarOben: false, BleibtUnten: false }))
                l.Add(new(T("seite.spiel_gipfelteam_steht"), (T("seite.spiel_melden"), () => { Melden(x, an); return Seitennamen.Expedition; })));
        }
        foreach (var g in _t.Gruende.Where(g => g != Haltegrund.LagerWeg || x.LagerFrage is null)) l.Add(g == Haltegrund.ZeitReichtNicht && x.Leiter == _t.Ich ? new Ding(T(Leitentexte.Schluessel(g)), (T("seite.spiel_weiter_versuchen"), () => { _t.Gruende.Remove(g); return Seitennamen.Expedition; }), (T("seite.spiel_abbrechen"), () => Frage(Aufgeben))) is var zeit && MeineFahrt is not null ? zeit with { Knoepfe = new[] { zeit.Knoepfe[0], (T("seite.spiel_kleineres_ziel"), () => Frage(KleineresZiel)), zeit.Knoepfe[1] } } : zeit : new(Haltsatz(g))); if (VorDemStart) l.Add(new(T("seite.plan_pruefen"), (T("seite.plan_pruefen_knopf"), () => Seitennamen.Planung)) { Grund = (Jahreszeitsatz(x.Plan, x.Beginn) is { Length: > 0 } zeit ? zeit + " " : "") + T("seite.plan_pruefen_grund") });
        if (Antrag() is { } antrag) l.Add(antrag);
        return l.Take(3).ToList();
    }
    /// <summary>Den Partner kann man auch am Berg fragen, ob er einen heiratet (P261). Was er sagt, steht danach hier.</summary>
    private Ding? Antrag()
    {
        if (Kw is not { } k || MeineFahrt is not { } f || !k.SpielerLebt) return null; if (_antragFuer == f.Nr) return new(_antragSagt); int er = k.Beziehungen.PartnerNummer(_t.Ich);
        bool da = er > 0 && (Ex is { } x ? x.Leute.Any(l => l.Nummer == er && l.Da && l.Wo == x.Von(_t.Ich).Wo) : Gruppe?.Lebende.Any(l => l.Nummer == er) == true); if (!da || k.Beziehungen.Hindernis(Kern.Karriere.Privatfrage.Heiraten) is not null) return null;
        return new(T("seite.antrag", ("wer", Rufname(er))), (T("seite.antrag_knopf"), () => { var vorher = k.Beziehungen.Tagebuch.Count; k.Verteiler.Schritt(() => k.Beziehungen.Frage(Kern.Karriere.Privatfrage.Heiraten)); (_antragFuer, _antragSagt) = (f.Nr, k.Beziehungen.Tagebuch.Count > vorher ? _kern.Texte.Hole(k.Beziehungen.Tagebuch[^1].Text) : ""); return Seitennamen.Expedition; }));
    }
    private int _antragFuer; private string _antragSagt = "";
    private IReadOnlyList<Kern.Karriere.Tourvorschlag> Kleinere() => Kw is { } k && MeineFahrt is { } f && Ex is { } x ? k.Planung.KleinereZiele(f.Nr, x.Heute.AddDays(1)) : Array.Empty<Kern.Karriere.Tourvorschlag>();
    public string JetztErledigen(int nr, int knopf) => !_t.Laeuft ? _kern.Ablauf.Seite : Jetzt().ElementAtOrDefault(nr) is { } d && knopf >= 0 && knopf < d.Knoepfe.Length ? d.Knoepfe[knopf].Tu() : Seitennamen.Expedition;

    private void BleibeHeute(Expedition x, Tagesauftrag a) { if (x.Leiter != _t.Ich) x.LehntAb(_t.Ich); Teile(_t.Ich, Tagwerk.Ruhen, a.Von); }

    public string Vorspulen(string wie)
    {
        if (!_t.Laeuft) return _kern.Ablauf.Seite; if (_t.Unterwegs) return Seitennamen.AmBerg;                       // am Berg vergeht Zeit nur mit den Szenen
        return Spule(wie, wie == "tag" ? 1 : wie == "woche" ? 7 : 60, false);
    }
    /// <summary>So viele Tage wollte der Spieler noch vergehen lassen, als das Spiel wegen seines eigenen Aufstiegs anhielt.</summary>
    private (string Wie, int Tage) _nochSpulen;
    private string Spule(string wie, int tage, bool ohneIhn)
    {
        _spult = true; _abendVor = null; _abendAb = -1; try { return LassVergehen(wie, tage, ohneIhn); } finally { _spult = false; if (_t.Laeuft && _kern.Gemeinschaft is { } g) _kern.HobbysKommen(g.Heute); }
    }
    /// <summary>Geht die eigene Figur heute selbst hinauf? Dann vergeht der Tag nicht, ohne dass der Spieler gefragt ist (WM-FUNDE, S F36).</summary>
    private bool SteigtHeute => !ZiehtAb && MeinAuftrag is { } a && a.Nach > a.Von;
    private const string EigenerTag = "eigener_tag";
    /// <param name="ohneIhn">Der Spieler hat eben gesagt, dass seine Figur heute ohne ihn geht.</param>
    private string LassVergehen(string wie, int wieLang, bool ohneIhn)
    {
        if (Ex is null)
        {
            int tage = wie == "tag" ? 1 : wie == "woche" ? 7 : 14; for (int i = 0; i < tage; i++) { string s = TuUnten(Warten); if (s != Seitennamen.Expedition) return s; if (wie == "ereignis" && Aussichten(1)[0] == Phase.Gut) break; } return Seitennamen.Expedition;
        }
        if (Ex.Fragt is not null && Ex.Leute.All(p => !p.Da || p.Wo == 0)) return Seitennamen.Expedition; if (Ex.Gipfelfrage is not null) return Frage(GipfelTag); if (Ex.Seilfrage is not null) return Frage(SeilDa); if (Ex.Nachsteigerfrage is not null) return Frage(NachsteigerDa); if (Ex.LagerFrage is not null) return Frage(LagerWeg); if (Ex.AlleinFrage) return Frage(AlleinWeiter); if (Ex.MitmachFrage is not null) return Frage(NochDabei); if (Ex.Bebenfrage is not null) return Frage(Beben); if (Suchfrage is not null) return Frage(Suchen); if (Ex.EssenFrage(Auftraege())) return Frage(EssenAus); int bis = ZiehtAb ? 60 : wieLang;
        for (int i = 0; i < bis; i++) { if (SteigtHeute && !(ohneIhn && i == 0)) { _nochSpulen = (wie, bis - i); return Frage(EigenerTag); } var g = EinTag(); string s = NachTag(); if (s != Seitennamen.Expedition || g.Count > 0) return s; if (wie == "ereignis" && MeinAuftrag is not null && !ZiehtAb) break; if (!ZiehtAb && Ex is { } hungrig && hungrig.Lager[Math.Clamp(Mich2(hungrig).Wo, 0, hungrig.Letztes)].Rationen < 1) break; /* ohne Essen spult niemand weiter, vorher hielt es nur einmal an und danach verhungerten alle in einem Klick */ } return Seitennamen.Expedition;
    }

    private string Lagername(int nr) => nr == 0 ? T(MitLagern ? "seite.spiel_basislager" : "seite.spiel_ausgangspunkt") : T("seite.spiel_lager", ("nr", nr)) + (nr > 0 && Ex is { } x && nr < x.Lager.Count && _kern.Gelaende?.Lagerlage(x.Lager[nr].Feld, Englisch) is { } wo ? ", " + _kern.Bergnamen.Masse(wo) : "");
    /// <summary>Wo es stehen soll, mit den Worten der Karte. Kennt sie dort keinen Platz, sagt auf der Packseite die Höhe, welches gemeint ist.</summary>
    private string Lagerwo(int feld, double hoehe) => _kern.Gelaende?.Lagerlage(feld, Englisch) is { } wo ? _kern.Bergnamen.Masse(wo) : T("seite.lager_hoehe", ("hoehe", Lagermeter(feld)));
    /// <summary>Die eine Höhe, die für ein Lager überall steht: die aus dem Namen des Platzes, sonst die seines Felds auf zehn Meter (RED Prototyp 67).</summary>
    private string Lagermeter(int feld) => _kern.Gelaende?.Lagerlage(feld, Englisch) is { } wo && System.Text.RegularExpressions.Regex.Match(_kern.Bergnamen.Masse(wo), @"\b\d[\d.,]* (m|ft)\b") is { Success: true } m ? m.Value : Fmt.Meter(Math.Round(_kern.Gelaende!.Hoehenangabe(feld) / 10) * 10);
    /// <summary>Dasselbe für mitten in einem Satz, dort kommt hinter den Zusatz ein Komma, wenn der Satz weitergeht.</summary>
    /// <summary>Auf der Zeichnung steht die Höhe schon daneben, darum hier ohne die aus dem Platz.</summary>
    private string Lagerschild(int nr) => OhneHoehe(Lagername(nr));
    private static string OhneHoehe(string name) => System.Text.RegularExpressions.Regex.Replace(name, @"(,| at| auf) [\d.,]+ (m|ft)$", "") is var k && k.Length > 0 ? char.ToUpperInvariant(k[0]) + k[1..] : name;
    private string Satzlager(int nr) => Lagername(nr) is var l && l.Contains(',') ? l + Texte.Beisatz : l;
    private string Aufgabentext(Tagwerk was, int nach) => was == Tagwerk.Runde && nach == 0 && Ex!.Nachbar is { } nb ? T("seite.nachbar_runde", ("berg", Nachbarname(nb.Id))) : was is Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.Runde or Tagwerk.ZumLager or Tagwerk.Hinunter or Tagwerk.SeilePruefen or Tagwerk.Abbauen && nach <= Ex!.Letztes ? T("seite.spiel_auftrag_lager", ("was", T(Leitentexte.Schluessel(was))), ("lager", Satzlager(nach))) : T(Leitentexte.Schluessel(was));

    private bool Verheimlicht(int nr) => nr != _t.Ich && Ex?.Leute.FirstOrDefault(l => l.Nummer == nr) is { Schwieg: true, Bekannt: false, M.Spieler: false } l && l.M.Koerper.Wie(Zustandsart.Hoehenkrankheit) < Stufe.Mittel;   // ab 46 sieht es jeder
    private JsonObject Sichtbar(JsonObject m, int nr) { if (Verheimlicht(nr) && Ex!.Leute.First(l => l.Nummer == nr).M.Koerper is { } k) { var z = Zustandstext.Von(_kern.Texte, k, true); m["text"] = z["text"]!.DeepClone(); m["art"] = z["art"]!.DeepClone(); } return m; }
    /// <summary>Wer am selben Ort dasselbe tut, steht zusammen. Von wem man ohne Funk nichts hört, steht dort, wo man ihn zuletzt wusste, mit dem Tag (F17).</summary>
    private List<(int Wo, Tagwerk Was, int Nach, List<Expeditionsteilnehmer> Leute, int Stand)> Gruppen()
    {
        var x = Ex!; var a = Auftraege().ToDictionary(q => q.Wer); return x.Da.Select(l => { var q = a.TryGetValue(l.Nummer, out var da) ? da : new Tagesauftrag(l.Nummer, Tagwerk.Ruhen, l.Wo, l.Wo); if (x.Erreicht(_t.Ich, l.Nummer)) return (l, Wo: l.Wo, A: q, Stand: -1); var k = x.Kennt(_t.Ich, l.Nummer); return (l, k.Wo, A: new Tagesauftrag(l.Nummer, Tagwerk.Frei, k.Wo, k.Wo), Stand: k.Tag); })
            .GroupBy(p => (p.Wo, p.A.Was, p.A.Nach, p.A.Gruppe, p.Stand)).OrderBy(g => g.Any(p => p.l.Nummer == _t.Ich) ? 0 : 1).ThenByDescending(g => g.Key.Wo).ThenBy(g => (int)g.Key.Was).ThenBy(g => g.Key.Gruppe).ThenBy(g => g.Key.Stand).Select(g => (g.Key.Wo, g.Key.Was, g.Key.Nach, g.Select(p => p.l).OrderBy(l => l.Nummer == _t.Ich ? 0 : l.Hochtraeger ? 2 : 1).ToList(), g.Key.Stand)).ToList();
    }

    public JsonObject Expedition()
    {
        var gruppen = new JsonArray(); var x = Ex; if (_t.Unterwegs || x is null) { if (Gruppe is { } g) gruppen.Add(new JsonObject { ["nr"] = 0, ["ort"] = Szene is { } s && _kern.Szenen is { } f ? Gross(f.Erzaehler.Ortsname(s.Ort)) : Startort, ["leute"] = Liste(g.Leute.Select(l => Sichtbar(Mensch(l.Wer, l.Koerper), l.Nummer))), ["traeger"] = "", ["morgen"] = "" }); }
        if (x is not null) { int nr = 0; foreach (var g in Gruppen()) { int n = nr++; if (_t.Unterwegs && g.Leute.Any(l => Gruppe?.Leute.Any(m => m.Nummer == l.Nummer) == true)) continue; int ht = g.Leute.Count(l => l.Hochtraeger); gruppen.Add(new JsonObject { ["nr"] = n, ["ort"] = Lagername(g.Wo), ["leute"] = Liste(g.Leute.Where(l => !l.Hochtraeger).Select(l => Sichtbar(Mensch(l.M.Wer, l.M.Koerper), l.Nummer))), ["traeger"] = ht == 0 ? "" : T(ht == 1 ? "seite.spiel_ein_traeger" : "seite.spiel_traeger", ("zahl", ht)), ["morgen"] = _t.Unterwegs ? "" : g.Stand >= 0 ? T("seite.spiel_ohne_funk", ("tag", Fmt.TagMonat(x.Beginn.AddDays(g.Stand)))) : Aufgabentext(g.Was, g.Nach), ["aendern"] = DarfEinteilen(g.Leute) }); } }
        return new JsonObject
        {
            ["tabletten"] = Tablettenwahl(), ["kann_vorspulen"] = Freigabe(Seitennamen.Expedition, "vorspulen") && !_t.Unterwegs, ["abstieg"] = ZiehtAb && !_t.Unterwegs, ["heute"] = _t.Unterwegs ? "" : Lagermeldung, ["abend"] = Texteliste(_t.Unterwegs || x is null ? Array.Empty<string>() : _t.Abend.Select(Fmt.Lies)), ["jetzt"] = Liste(Jetzt().Select((d, i) => new JsonObject { ["nr"] = i, ["titel"] = d.Titel, ["grund"] = d.Grund, ["knoepfe"] = Texteliste(d.Knoepfe.Select(k => k.Text)) })), ["berg"] = Bergzeichnung(), ["gruppen"] = gruppen, ["andere"] = Andereteams(), ["einteilen"] = !KannEinteilen ? new JsonArray() : Liste(new[] { false, true }.Select(b => new JsonObject { ["name"] = T(b ? "seite.einteilen_ist_selbst" : "seite.einteilen_ist_figur"), ["an"] = x!.SelbstEinteilen == b })),
            ["wetterquelle"] = T(Lehre is null ? Wetterher switch { Kern.Welt.Wetterquelle.Radio => "seite.spiel_vom_radio", Kern.Welt.Wetterquelle.EigenerDienst => "seite.spiel_vom_dienst", _ => "seite.spiel_vom_himmel" } : "karriere_kindheit.radio"), ["wetter"] = Lehre is null ? Liste(Aussichten(6).Skip(1).Select((p, i) => Tagesblick(Tourtag.AddDays(i + 1), p))) : Lehrwetter(),
            ["vorraete"] = Liste(Vorratsteile().Take(1).SelectMany(v => v.Zeilen).Take(4).Select(z => Paar(z.Name, z.Wert, z.Art))), ["ablauf"] = Ablaufzeilen(), ["plan"] = Termine(), ["leiste"] = Leiste(Seitennamen.Expedition),
        };
    }
    /// <summary>Was die eigene Figur für die nächsten Tage erwartet, ab heute (P173). Ob es stimmt, weiß sie nicht.</summary>
    private JsonObject Tagesblick(DateOnly tag, Phase p) => new() { ["tag"] = Fmt.Wochentag(tag), ["zeichen"] = Wetterzeichen[(int)p], ["wort"] = T(p == Phase.Gut ? "seite.spiel_v_gut" : p == Phase.Schlecht ? "seite.spiel_v_schlecht" : "seite.spiel_v_sturm"), ["achtung"] = p == Phase.Sturm };
    /// <summary>Woher sie das Wetter wissen, so wie die Mannschaft selbst rechnet: auf der Expedition nach dem Plan, auf einer Tour mit Radio im Gepäck (WM-FUNDE, S F38).</summary>
    private Kern.Welt.Wetterquelle Wetterher => Ex?.Quelle ?? (_kern.Bergtour is { } t && Gruppe is { } g ? t.Woher(g) : Kern.Welt.Wetterquelle.NurHimmel);
    private IReadOnlyList<Phase> Aussichten(int tage) => _kern.Welt!.Vorhersage.Fuer(_kern.Welt.Zone, Tourtag, tage, Wetterher, Wettermann);
    /// <summary>Das Wetter macht in der Gruppe der mit der besten Risikoeinschätzung (§ Aufgaben), so rechnet auch die Gruppe am Berg.</summary>
    private double Wettermann => Ex is null && Gruppe is { } g && g.Lebende.Any() ? g.Lebende.Max(l => l.Koerper.Koennen(Faehigkeit.Risiko)) : _kern.Koerper(_t.Ich).Koennen(Faehigkeit.Risiko);

    /// <summary>Der Umriss der Linie von der Seite, mit Lagern, Gipfel und wo man gerade ist, auf einer Fläche von 716 mal 372.</summary>
    private JsonObject Bergzeichnung()
    {
        if (_t.OhneRoute) return new JsonObject { ["titel"] = Titel, ["karte"] = true, ["wand"] = Wandzeichnung(Wand(), true) }; if (Wand() is { Wand: true } wand) return new JsonObject { ["titel"] = Titel, ["karte"] = true, ["wand"] = Wandzeichnung(wand) };
        const double Links = 262, Rechts = 640, Oben = 74, Tief = 338; var g = _kern.Gelaende!; var f = _kern.Ansicht.LinieAus(Planlinie).Felder; var w = new double[f.Count]; for (int i = 1; i < w.Length; i++) w[i] = w[i - 1] + Math.Sqrt(Math.Pow(g.X[f[i]] - g.X[f[i - 1]], 2) + Math.Pow(g.Y[f[i]] - g.Y[f[i - 1]], 2)) + .01;
        double unten = f.Min(i => (double)g.Z[i]), hoch = Math.Max(unten + 1, f.Max(i => (double)g.Z[i])); (int X, int Y) P(int i) => ((int)(Links + w[i] / w[^1] * (Rechts - Links)), (int)(Tief - (g.Z[f[i]] - unten) / (hoch - unten) * (Tief - Oben))); JsonNode N(int i) { var (x, y) = P(i); return new JsonArray(x, y); }
        int Glied(int feld) { int n = -1; double best = double.MaxValue; for (int i = 0; i < f.Count; i++) { double d = f[i] == feld ? -1 : Math.Pow(g.X[f[i]] - g.X[feld], 2) + Math.Pow(g.Y[f[i]] - g.Y[feld], 2) + Math.Pow(g.Z[f[i]] - g.Z[feld], 2); if (d < best) (best, n) = (d, i); } return n; }
        int schritt = Math.Max(1, f.Count / 70); var punkte = Enumerable.Range(0, f.Count).Where(i => i % schritt == 0 || i == f.Count - 1).ToList(); var x = Ex; int hier = _t.Unterwegs && Gruppe is { } gr ? Glied(gr.Feld) : -1, weit = Math.Max(hier, x is null ? 0 : Weitestes(x, f));
        var lage = x?.Lage(_t.Ich); var lager = new List<JsonNode?>();
        void Lager(string name, int glied, bool steht, string vorrat, IEnumerable<int> leute, int feld = -1, int platz = -1) { var (px, py) = P(glied); lager.Add(new JsonObject { ["feld"] = _t.Lagerwahl ? feld : -1, ["name"] = OhneHoehe(name), ["hoehe"] = Lagermeter(platz >= 0 ? platz : f[glied]), ["x"] = px, ["y"] = py, ["schild"] = py - 12, ["steht"] = steht, ["vorrat"] = vorrat, ["leute"] = Liste(leute.Take(3).Select(n => (JsonNode?)Gesicht(n))) }); }
        if (x is null) Lager(Startort, 0, true, "", _t.Unterwegs ? Array.Empty<int>() : _t.Leute); else for (int i = 0; i < x.Lager.Count; i++) { var b = lage!.Lager[i]; bool da = i == 0 || b.Steht; Lager(Lagerschild(i), Glied(x.Lager[i].Feld), da, da && i > 0 ? T("seite.spiel_essen_fuer", ("tage", Tage((int)b.EssenTage))) : "", x.Da.Where(l => x.Kennt(_t.Ich, l.Nummer).Wo == i && !l.Hochtraeger && !(_t.Unterwegs && Gruppe?.Leute.Any(m => m.Nummer == l.Nummer) == true)).Select(l => l.Nummer), i > 0 ? x.Lager[i].Feld : -1, x.Lager[i].Feld); }
        foreach (int frei in FreiePlaetze(g.Z)) { Lager(T("seite.lager_platz"), Glied(frei), false, "", Array.Empty<int>(), frei, frei); lager[^1]!["frei"] = true; }
        var (gx, gy) = P(f.Count - 1); int gipfel = g.OrteAmFeld(f[^1]).FirstOrDefault(o => g.Orte[o].Art == "gipfel", -1);
        // Die Schilder stehen links über ihrem Punkt und rücken auseinander, bis sich keins mehr überdeckt. Ganz oben ist die Überschrift
        lager = lager.OrderByDescending(l => l!["y"]!.GetValue<int>()).ToList(); int Hoch = 72, Abstand = lager.Count > 11 ? Math.Max(22, 260 / lager.Count) : lager.Count > 6 ? 26 : 30; var ys = lager.Select(l => l!["schild"]!.GetValue<int>()).Append(gy - 34).ToArray(); for (int i = 1; i < ys.Length; i++) ys[i] = Math.Min(ys[i], ys[i - 1] - (i == 1 && _t.Lagerwahl ? Abstand + 6 : Abstand)); int mindestens = Hoch; for (int i = ys.Length - 1; i > 0 && ys[i] < mindestens; i--) { ys[i] = mindestens; mindestens += Abstand; } for (int i = 0; i < lager.Count; i++) lager[i]!["schild"] = ys[i];
        // Und so weit links, dass keins die Linie verdeckt, die neben ihm hochgeht
        int Rand(int px, int y) => Math.Min(px - 16, punkte.Select(P).Where(p => p.Y > y - 24 && p.Y < y + 12).Select(p => p.X - 9).DefaultIfEmpty(px).Min()); for (int i = 0; i < lager.Count; i++) lager[i]!["rand"] = Rand(lager[i]!["x"]!.GetValue<int>(), ys[i]);
        return new JsonObject
        {
            ["titel"] = Titel, ["begangen"] = Liste(punkte.Where(i => i <= weit).Append(weit).Distinct().Select(N)), ["offen"] = Liste(punkte.Where(i => i >= weit).Prepend(weit).Distinct().Select(N)), ["lager"] = Liste(lager), ["karte"] = true,
            ["hier"] = hier < 0 ? new JsonObject() : new JsonObject { ["hoehe"] = Fmt.Meter(g.Hoehenangabe(f[hier])), ["x"] = P(hier).X, ["y"] = P(hier).Y, ["leute"] = Liste(Gruppe!.Leute.Take(5).Select(l => (JsonNode?)Gesicht(l.Nummer))) },
            ["gipfel"] = new JsonObject { ["name"] = gipfel >= 0 ? _kern.Bergnamen.Ort(_z.Gebiet, g.Orte[gipfel].Name, Englisch) : T("seite.spiel_routenende"), ["hoehe"] = Fmt.Meter(g.Hoehenangabe(f[^1])), ["x"] = gx, ["y"] = gy, ["schild"] = ys[^1], ["rand"] = Rand(gx, ys[^1]) },
        };
    }

    /// <summary>So weit war auf dieser Linie wirklich schon jemand, als Stelle in der Linie (FIX-13, Fund 5). Nach einem Wechsel der Route zählt, was davon auf der neuen liegt.</summary>
    private static int Weitestes(Expedition x, IReadOnlyList<int> f)
    {
        var dort = x.Leute.Select(l => l.Hoechstes.Feld).Append(x.Lager[0].Feld).Concat(x.Lager.Skip(1).Where(l => l.Steht).Select(l => l.Feld)).ToHashSet(); int w = 0; for (int i = 0; i < f.Count; i++) if (dort.Contains(f[i])) w = i; return x.Gipfel.Count > 0 ? f.Count - 1 : w;
    }

    /// <summary>Die selbst angelegten Teams, so weit man von ihnen weiß: Unten sieht man, ob sie zurück sind, am Berg nicht.</summary>
    private JsonArray Andereteams()
    {
        if (_kern.Gemeinschaft is not { } x) return new JsonArray(); var eigene = _z.Teams.Select((t, i) => (t, i)).Skip(1).Where(p => p.t.Leute.Count > 0).Select(p =>
        {
            var team = x.Teams.FirstOrDefault(q => q.Leute.Any(l => l.Nummer == p.t.Leute[0])); return new JsonObject { ["name"] = T("seite.spiel_team_nr", ("nr", p.i + 1)), ["wert"] = T(team is { AmBerg: true } ? "seite.spiel_team_unterwegs" : "seite.spiel_team_zurueck", ("route", Routenname(p.t.Route) ?? "")) };
        }); return Liste(eigene.Concat(Firmenleute(x)));
    }

    /// <summary>Leute von Firmen, die jemand aus dem Team morgens von seinem Lager aus sieht, so viele wie auf der 3D-Karte und mit dem Ort (SPIELTEST-2, Punkt 19).</summary>
    private IEnumerable<JsonObject> Firmenleute(AndereTeams.Gemeinschaft x)
    {
        if (Ex is not { } e || _t.Unterwegs || x.Firmen.Count == 0) yield break; double bis = _kern.Daten!["ansicht_am_berg"].GetProperty("andere_sieht_man_bis_m").GetProperty("ohne_fernglas").GetDouble(); var g = _kern.Gelaende!; var augen = e.Da.Select(l => e.Lager[l.Wo].Feld).Distinct().ToArray(); var sicht = _kern.Welt!.Sicht;
        foreach (var o in x.Firmenorte(e.Heute.ToDateTime(new TimeOnly(7, 0)))) if (augen.Any(a => o.Felder.Any(f => f == a || sicht.Entfernung(sicht.AugenAuf(a), f) is >= 0 and var w && w <= bis)))
            yield return new JsonObject { ["name"] = T(o.Stau ? "seite.feld_firmen_stau" : "seite.feld_firmen", ("zahl", Fmt.Zahl(o.Leute))), ["wert"] = Lagerwo(o.Felder[o.Felder.Length / 2], g.Z[o.Felder[o.Felder.Length / 2]]) };
    }

    private sealed record Vorratsteil(string Titel, IReadOnlyList<(string Name, string Wert, string Art)> Zeilen);
    private List<Vorratsteil> Vorratsteile()
    {
        var l = new List<Vorratsteil>(); if (Ex is not { } x) { double essen = Seilschaft.Select(m => m.Rationen).DefaultIfEmpty(0).Average(); l.Add(new(T("seite.berg_seilschaft"), new[] { (T("seite.berg_essen"), Tage((int)Math.Round(essen)), "") })); return l; }
        var lage = x.Lage(_t.Ich); for (int i = 0; i < lage.Lager.Count; i++) if (i == 0 || lage.Lager[i].Steht)
            {
                var b = lage.Lager[i]; bool knapp = b.Rationen < 3 * b.Leute; var z = new List<(string, string, string)> { (T("seite.berg_essen"), i == 0 ? Tage((int)b.EssenTage) : T("seite.spiel_rationen", ("zahl", Fmt.Zahl(Math.Floor(b.Rationen)))), knapp ? "achtung" : "") }; if (x.Plan.Flaschen && i > 0) z.Add((T("seite.spiel_vor_flaschen"), Fmt.Zahl(x.Lager[i].Flaschen), "")); if (i == 0) z.Add((T("seite.spiel_vor_medizin"), Fmt.Zahl(lage.Medizin), "")); if (b.Stand < x.Heute.AddDays(-1)) z.Add((T("seite.spiel_vor_stand"), Fmt.TagMonat(b.Stand), "")); l.Add(new(Lagername(i), z));
            }
        return l;
    }
    private JsonArray Termine()
    {
        var l = new List<JsonNode?>(); if (Ex is { } x) { l.Add(Paar(T("seite.spiel_termin_tag"), T("seite.spiel_tag_von", ("nr", x.TagNr + 1), ("zahl", x.Frist)))); l.Add(Paar(T("seite.spiel_termin_heim"), Fmt.TagMonat(x.Beginn.AddDays(x.Frist)))); if (x.GiltBis is { } gilt) l.Add(Paar(T("seite.spiel_termin_genehmigung"), Fmt.TagMonat(gilt))); return Liste(l); }
        l.Add(Paar(T("seite.spiel_termin_beginn"), Fmt.TagMonat(_t.Beginn))); if (!_t.OhneRoute && !_t.Expedition) l.Add(Paar(T("seite.gepackt_naechte"), Naechtewort(_z.Naechte))); return Liste(l);
    }

    // ---- Wer macht heute was (P119) --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Teilt jemanden von Hand ein, ab jetzt gilt das statt des Vorschlags.</summary>
    private void Teile(int wer, Tagwerk was, int nach, int gruppe = 0, bool ruhig = false, int mit = 0) { var x = Ex!.Von(wer); _t.VonHand.RemoveAll(h => h.Wer == wer); _t.VonHand.Add(new(wer, was, x.Wo, nach, gruppe, false, mit, false, ruhig)); }
    private static string Kennung(Tagwerk was, int nach) => $"{(int)was}_{nach}";

    /// <summary>In einer großen Gruppe ist erst nur der erste gewählt, dazunehmen geht leichter als abwählen.</summary>
    public bool MorgenOeffnen(int gruppe)
    {
        if (!_t.Laeuft || _t.Unterwegs || Ex is null || Gruppen().ElementAtOrDefault(gruppe) is not { Leute: not null } g || !DarfEinteilen(g.Leute)) return false; _t.MorgenGruppe = gruppe; _t.MorgenLeute = g.Leute.Take(Ex.Leiter != _t.Ich || g.Leute.Count > 6 ? 1 : 6).Select(l => l.Nummer).ToList(); _t.MorgenAufgabe = Kennung(g.Was, g.Nach); _t.MorgenRuhig = g.Leute.All(l => _t.VonHand.Any(h => h.Wer == l.Nummer && h.Ruhig)) || AufListe(_t.MorgenAufgabe); return true;
    }
    /// <summary>Steht die Aufgabe im Lager auf der Liste für ruhige Tage der eigenen Figur (F19)?</summary>
    private bool AufListe(string id) => NurIch && Ex!.Von(_t.Ich) is var ich && ich.Dauerliste.Any(t => Kennung(t, ich.Wo) == id);
    private bool NurIch => Ex is not null && _t.MorgenLeute.Count == 1 && _t.MorgenLeute[0] == _t.Ich;
    /// <summary>Ein Haken gilt für alle ruhigen Tage, auch in einem anderen Lager. Flicken steht vorne, denn es gilt nur, solange etwas angeschlagen ist.</summary>
    private void SetzeAufListe(Tagwerk was, bool an)
    {
        var liste = Ex!.Von(_t.Ich).Dauerliste; liste.Remove(was); if (!an) return;
        if (was == Tagwerk.Ruhen) liste.Clear(); liste.Insert(was == Tagwerk.Flicken || !liste.Contains(Tagwerk.Flicken) ? 0 : 1, was);
    }
    /// <summary>Der Leiter teilt alle ein, die er erreicht. Wer nicht leitet, nur sich selbst, und als Materialchef mit dem Vertrauen des Leiters die Lasten (F14).</summary>
    private bool DarfEinteilen(IReadOnlyList<Expeditionsteilnehmer> leute) => leute.Any(l => l.Nummer == _t.Ich) || leute.All(l => Ex!.Erreicht(_t.Ich, l.Nummer)) && (Ex!.Leiter == _t.Ich || Ex.PlantLasten(_t.Ich) && leute.All(l => l.Nummer != Ex.Leiter && l.Wo < Ex.Letztes && Ex.Lager[l.Wo + 1].Steht));
    private List<Expeditionsteilnehmer> Morgengruppe => Ex is { } x && !_t.Unterwegs ? Gruppen().ElementAtOrDefault(_t.MorgenGruppe) is { Leute: { } l } ? l : x.Da.Take(1).ToList() : new();

    /// <summary>Was von diesem Lager aus heute geht. Am Berg sind das die Etappen zu den Lagern daneben, im Lager die Liste aus P119.</summary>
    private (List<(Tagwerk Was, int Nach, double Stunden)> Berg, List<Tagwerk> Lager) Aufgaben(Expeditionsteilnehmer wer)
    {
        var x = Ex!; int wo = wer.Wo, s = x.NaechstesLager; var b = new List<(Tagwerk, int, double)>(); void Dazu(Tagwerk was, int nach) { var leute = x.Da.Where(l => l.Wo == wo && _t.MorgenLeute.Contains(l.Nummer)).DefaultIfEmpty(wer).ToArray(); if (b.All(y => (y.Item1, y.Item2) != (was, nach))) b.Add((was, nach, x.Dauert(leute, was, wo, nach))); }
        if (x.ZiehtAb) { if (wo > 0) Hinunter(); return (b, Lagerliste()); }                                    // es ist Schluss, hinauf geht keiner mehr
        if (wo + 1 == s && s <= x.Letztes) Dazu(Tagwerk.WegVorbereiten, s); foreach (var a in x.Vorschlag().Where(a => a.Von == wo && a.Nach != wo && Math.Abs(a.Nach - wo) == 1 && a.Was is not (Tagwerk.Gipfelgang or Tagwerk.AufEigeneFaust))) Dazu(a.Was, a.Nach);
        if (wo < x.Letztes && x.Lager[wo + 1].Steht) { Dazu(Tagwerk.LastenTragen, wo + 1); Dazu(Tagwerk.ZumLager, wo + 1); Dazu(Tagwerk.SeilePruefen, wo + 1); Dazu(Tagwerk.Runde, wo + 1); } if (s > x.Letztes && !wer.Hochtraeger && x.Angriff is null) b.Add((Tagwerk.Gipfelgang, x.Letztes + 1, 0)); if (wo > 0) Hinunter();
        if (wo == 0 && x.Nachbar is not null && wer.Runden == 0 && !wer.Hochtraeger && !wer.AmNachbarn) Dazu(Tagwerk.Runde, 0);
        b.RemoveAll(a => !x.DarfArbeiten(wer, a.Item1)); if (x.Leiter != _t.Ich) { b.RemoveAll(a => a.Item1 == Tagwerk.Gipfelgang); if (Andere(wer)) b.RemoveAll(a => a.Item1 != Tagwerk.LastenTragen); }          // zum Gipfel meldet man sich (F13), als Materialchef plant man nur Lasten (F14)
        return (b, Lagerliste());
        void Hinunter() => b.Add((Tagwerk.Hinunter, 0, Enumerable.Range(0, wo).Sum(i => x.Berg.Etappe(i, x.Heute, false).StundenHinunter)));
        List<Tagwerk> Lagerliste() => Leiten.Expedition.Lagerliste.Where(t => x.KannHeute(wer.Nummer, t) == Lagergrund.Geht && DarfWaehlen(t, wer)).ToList();
    }

    /// <summary>Gehört zu den Gewählten noch jemand außer der eigenen Figur?</summary>
    private bool Andere(Expeditionsteilnehmer wer) => wer.Nummer != _t.Ich || _t.MorgenLeute.Any(n => n != _t.Ich);
    /// <summary>Reden, Mut machen und Streit klären kann man niemanden lassen (F18). Wer nicht leitet, teilt anderen nichts im Lager zu (F14).</summary>
    private bool DarfWaehlen(Tagwerk was, Expeditionsteilnehmer wer) => !Andere(wer) || Ex!.Leiter == _t.Ich && was is not (Tagwerk.Reden or Tagwerk.MutMachen or Tagwerk.StreitKlaeren);

    public JsonObject Morgen()
    {
        var leute = Morgengruppe; if (leute.Count == 0) return new JsonObject { ["leute"] = new JsonArray(), ["am_berg"] = new JsonArray(), ["im_lager"] = new JsonArray(), ["lager"] = "", ["ruhig"] = false }; var wer = leute.FirstOrDefault(l => _t.MorgenLeute.Contains(l.Nummer)) ?? leute[0]; var (berg, lager) = Aufgaben(wer);
        JsonObject Z(Tagwerk was, int nach, double h) => new() { ["id"] = Kennung(was, nach), ["name"] = Aufgabentext(was, nach), ["an"] = Kennung(was, nach) == _t.MorgenAufgabe, ["warnung"] = Warnung(was, nach, wer), ["zeit"] = h <= 0 ? nach == wer.Wo && AufListe(Kennung(was, nach)) ? T("seite.morgen_auf_liste") : "" : T(Math.Round(h) <= 1 ? "seite.spiel_etwa_stunde" : "seite.spiel_etwa_stunden", ("zahl", Math.Max(1, Math.Round(h)))) };
        return new JsonObject
        {
            ["leute"] = Liste(leute.Select(l => { var z = Zustandstext.Von(_kern.Texte, l.M.Koerper, Verheimlicht(l.Nummer)); return new JsonObject { ["id"] = l.Nummer.ToString(), ["name"] = Rufname(l.Nummer), ["zustand"] = (string)z["art"]! == "ok" ? l.Versprochen && Ex!.Leiter == _t.Ich && l.Nummer != _t.Ich && l.Angriffe == 0 ? T("seite.morgen_versprochen") : "" : (string)z["text"]!, ["an"] = _t.MorgenLeute.Contains(l.Nummer), ["gesicht"] = Gesicht(l.Nummer) }; })),
            ["am_berg"] = Liste(berg.Select(a => Z(a.Was, a.Nach, a.Stunden))), ["im_lager"] = Liste(Leiten.Expedition.Lagerliste.Where(t => Ex!.KannHeute(wer.Nummer, t) != Lagergrund.KeinBuch).Select(t => { var z = Z(t, wer.Wo, 0); var g = Ex!.KannHeute(wer.Nummer, t); z["grund"] = !DarfWaehlen(t, wer) ? T(t is Tagwerk.Reden or Tagwerk.MutMachen or Tagwerk.StreitKlaeren ? "seite.spiel_nur_selbst" : "seite.spiel_nur_leiter") : g == Lagergrund.Geht ? "" : T(Leitentexte.Schluessel(g)); return z; }).OrderBy(z => ((string)z["grund"]!).Length == 0 ? 0 : 1)), ["lager"] = T("seite.spiel_im_lager", ("lager", wer.Wo == 0 ? ImSatz(Lagername(0)) : Satzlager(wer.Wo))), ["ruhig"] = _t.MorgenRuhig,
        };
    }
    public void MorgenPerson(string id) { if (!int.TryParse(id, out int n) || Morgengruppe.All(l => l.Nummer != n) || Ex!.Leiter != _t.Ich && n != _t.Ich && !Ex.PlantLasten(_t.Ich)) return; if (!_t.MorgenLeute.Remove(n)) _t.MorgenLeute.Add(n); if (_t.MorgenLeute.Count == 0) _t.MorgenLeute.Add(n); }      // einer muss gewählt sein
    public void MorgenAufgabe(string id) { if (Morgengruppe.FirstOrDefault() is { } w && Aufgaben(w) is var (b, l) && (b.Any(a => Kennung(a.Was, a.Nach) == id) || l.Any(t => Kennung(t, w.Wo) == id))) { bool war = AufListe(_t.MorgenAufgabe); _t.MorgenAufgabe = id; if (AufListe(id)) _t.MorgenRuhig = true; else if (war) _t.MorgenRuhig = false; } }
    public void MorgenRuhig() => _t.MorgenRuhig = !_t.MorgenRuhig;

    private const string KrankHinauf = "krank_hinauf", PlatzVersprochen = "platz_versprochen";
    /// <summary>Wem ein Platz am Gipfel versprochen ist, wer gesund ist und jetzt nicht mitgeschickt wird.</summary>
    private List<Expeditionsteilnehmer> Uebergangen() => Ex is not { } x || x.Leiter != _t.Ich ? new() : x.Da.Where(l => l.Versprochen && l.Nummer != _t.Ich && l.M.Lebt && l.Angriffe == 0 && !_t.MorgenLeute.Contains(l.Nummer) && !x.ZuKrankFuerOben(l.Nummer)).ToList();
    private bool ZumGipfel => _t.MorgenAufgabe.StartsWith(((int)Tagwerk.Gipfelgang) + "_", StringComparison.Ordinal);
    /// <summary>Die Gewählten, die zu krank oder verletzt sind, um weiter hinaufzugehen.</summary>
    private List<Expeditionsteilnehmer> Kranke() => Ex is not { } x ? new() : Morgengruppe.Where(l => _t.MorgenLeute.Contains(l.Nummer) && x.ZuKrankFuerOben(l.Nummer)).ToList();
    /// <summary>Was man vor dem Einteilen wissen muss: Er ist krank, er fährt von unten heim, oder er geht allein.</summary>
    private string Warnung(Tagwerk was, int nach, Expeditionsteilnehmer wer)
    {
        var x = Ex!; bool ichSelbst = _t.MorgenLeute.Count == 1 && _t.MorgenLeute[0] == _t.Ich && wer.Nummer == _t.Ich;
        if (ichSelbst && x.Leiter != _t.Ich && !x.ZiehtAb && x.Vorschlag().FirstOrDefault(a => a.Wer == _t.Ich) is { Wer: > 0 } befehl && Leiten.Expedition.Widerspricht(befehl, new(_t.Ich, was, wer.Wo, nach))) return T("seite.spiel_w_absage");
        if (ichSelbst && Rat(was) is { } rat) return T("seite.spiel_w_rat", ("name", Rufname(rat)));
        if (was == Tagwerk.Hinunter) return Morgengruppe.Any(l => _t.MorgenLeute.Contains(l.Nummer) && Ex!.FaehrtUntenHeim(l.Nummer)) ? T("seite.spiel_w_heim") : ""; if (nach == wer.Wo) return "";
        return string.Join(", ", Kranke().Select(l => T("seite.spiel_w_krank", ("name", Rufname(l.Nummer)))).Concat(_t.MorgenLeute.Count == 1 ? new[] { Solotext(was, nach) } : Array.Empty<string>()));
    }
    /// <summary>Wer einzeln gewählt ist, geht allein. Darf er das nicht, steht der Grund dabei, und einen anderen schickt man so nicht hinauf (FIX-15 F23).</summary>
    private string Solotext(Tagwerk was, int nach)
    {
        int n = _t.MorgenLeute[0]; var grund = Ex!.DarfAllein(n, was, nach); if (grund == Bewegung.Alleingrund.Keiner) return T("seite.spiel_w_allein");
        return T(n != _t.Ich && nach > Ex.Von(n).Wo ? "seite.spiel_w_nicht_allein" : "seite.spiel_w_allein_grund", ("grund", T("seite.allein_" + grund.ToString().ToLowerInvariant())));
    }
    /// <summary>Soll ein anderer allein hinauf, obwohl er nicht allein darf, und geht niemand denselben Weg? Sich selbst darf man trotz Warnung schicken.</summary>
    public bool MorgenGesperrt
    {
        get
        {
            if (Ex is not { } x || _t.MorgenLeute.Count != 1 || _t.MorgenLeute[0] is var n && n == _t.Ich || Morgengruppe.FirstOrDefault(l => l.Nummer == n) is not { } wer) return false;
            if (Aufgaben(wer).Berg.FirstOrDefault(a => Kennung(a.Was, a.Nach) == _t.MorgenAufgabe) is not { Nach: var nach, Was: not (Tagwerk.Frei or Tagwerk.Gipfelgang or Tagwerk.Hinunter) } a || nach <= wer.Wo) return false;
            return x.DarfAllein(n, a.Was, nach) != Bewegung.Alleingrund.Keiner && !_t.VonHand.Any(h => h.Wer != n && h.Von == wer.Wo && h.Nach == nach);
        }
    }
    /// <summary>Mit wem die eigene Figur bei dieser Aufgabe reden würde, null ohne Rat.</summary>
    private int? Rat(Tagwerk was) => Ex is { } x && was is Tagwerk.MutMachen or Tagwerk.StreitKlaeren && x.Gespraechsrat.Where(r => r.Mut == (was == Tagwerk.MutMachen)).Select(r => (int?)r.Wer).FirstOrDefault() is { } n && x.KannHeute(_t.Ich, was, n) == Lagergrund.Geht ? n : null;
    /// <summary>Soll ein Kranker hinauf, fragt das Spiel vorher nach (RED Prototyp 18 und 92).</summary>
    public void MorgenFertig()
    {
        if (Morgengruppe.FirstOrDefault(l => _t.MorgenLeute.Contains(l.Nummer)) is not { } wer) return; _t.Frage = ""; if (MorgenGesperrt) return; if (Aufgaben(wer).Berg.Any(a => a.Nach > wer.Wo && Kennung(a.Was, a.Nach) == _t.MorgenAufgabe) && Kranke().Count > 0) { _t.Frage = KrankHinauf; return; } if (ZumGipfel && Uebergangen().Count > 0) { _t.Frage = PlatzVersprochen; return; } Einteilen();
    }
    private void Einteilen()
    {
        var leute = Morgengruppe.Where(l => _t.MorgenLeute.Contains(l.Nummer)).ToList(); if (leute.Count == 0) return; var x = Ex!; var (berg, lager) = Aufgaben(leute[0]); int gruppe = 1000 + _t.VonHand.Count;
        if (berg.FirstOrDefault(a => Kennung(a.Was, a.Nach) == _t.MorgenAufgabe) is { Nach: var nach, Was: not Tagwerk.Frei } a)
        {
            // Wer zum Gipfel soll, geht als Gipfelteam über die Lager hinauf (P236)
            if (a.Was == Tagwerk.Gipfelgang && x.Leiter == _t.Ich) { foreach (var l in leute) _t.VonHand.RemoveAll(h => h.Wer == l.Nummer); Schicke(x, leute.Where(l => !l.Hochtraeger).Select(l => l.Nummer).ToArray()); return; } foreach (var l in leute) Teile(l.Nummer, a.Was, nach, gruppe, _t.MorgenRuhig); return;
        }
        if (lager.Cast<Tagwerk?>().FirstOrDefault(t => Kennung(t!.Value, leute[0].Wo) == _t.MorgenAufgabe) is not { } was) return;
        foreach (var l in leute)
        {
            if (x.KannHeute(l.Nummer, was) != Lagergrund.Geht) continue; int mit = Rat(was) is { } vorschlag && l.Nummer == _t.Ich ? vorschlag : was is Tagwerk.Reden or Tagwerk.MutMachen or Tagwerk.StreitKlaeren or Tagwerk.Erkunden ? leute.Concat(x.Da).FirstOrDefault(o => o.Nummer != l.Nummer && o.Wo == l.Wo && x.KannHeute(l.Nummer, was, o.Nummer) == Lagergrund.Geht)?.Nummer ?? 0 : 0; bool liste = NurIch && was != Tagwerk.Erkunden; if (liste) SetzeAufListe(was, _t.MorgenRuhig); Teile(l.Nummer, was, l.Wo, 0, _t.MorgenRuhig && !liste, mit); if (was == Tagwerk.Erkunden) break;      // erkundet wird zu zweit
        }
    }

    // ---- Planung und Fragen -------------------------------------------------------------------------------------------------------------------------------------------

    private static readonly string[] Reservenamen = { "seite.plan_reserve_knapp", "seite.plan_reserve_normal", "seite.plan_reserve_viel" };
    private static Kern.Reserve Reservestufe(Leiten.Expedition x) => Enum.GetValues<Kern.Reserve>().MinBy(r => Math.Abs(x.P.Lager.ReserveAnteil(r) - x.Reserve));
    /// <summary>Noch ist kein Tag vergangen, und die eigene Figur leitet.</summary>
    private bool VorDemStart => Ex is { } x && !_t.Unterwegs && x.Heute == x.Beginn && x.Chef.M.Spieler;

    public JsonObject Planung()
    {
        JsonObject Z(string id, string name, string wert, bool aendern, IEnumerable<int>? leute = null) => new() { ["id"] = id, ["name"] = T(name), ["wert"] = wert, ["gesichter"] = leute is null ? new JsonArray() : Liste(leute.Select(n => (JsonNode?)Gesicht(n))), ["aendern"] = aendern };
        var z = new List<JsonNode?> { Z("route", "seite.ziel_route", _z.Linien.Gewaehlt is { } l ? Linienname(l) : Zielname, KannUmplanen || KannWechseln), Z("stil", "seite.ziel_stil", Stilzeile, false), Z("wer", "seite.spiel_plan_wer", string.Join(", ", _t.Leute.Select(Rufname)), false, _t.Leute), Z("ausruestung", "seite.spiel_plan_ausruestung", T("seite.packliste_rucksaecke"), true) };
        if (_t.Laeuft && _t.Abenteuer is null && Lektion is null) z.Add(Z("tempo", "seite.plan_tempo", Tempowort(_t.Tempo), true));
        if (_t.Laeuft && !_t.Expedition && _t.Abenteuer is null && Lektion is null && Kind is null && _kern.Bergtour is not null) z.Add(Z("umkehr", "seite.ziel_umkehr", Umkehrwort(_z.Umkehrstunde), true));
        if (Ex is { } x) { z.Add(Z("lager", "seite.spiel_plan_lager", x.Letztes == 0 ? "0" : x.Letztes + ": " + string.Join(", ", Enumerable.Range(1, x.Letztes).Select(i => Lagermeter(x.Lager[i].Feld))) + Zeltsatz(x), LagerAenderbar));
            var runden = x.Anpassungshoehen.ToList(); string hoehen = runden.Count == 0 ? T("seite.plan_anpassung_keine") : string.Join(", ", runden.Select(h => Fmt.Meter(Math.Round(h / 10) * 10)));
            if (x.Rundenwunsch is { } rw) hoehen = rw == 0 || runden.Count == 0 ? T("seite.plan_anpassung_nur_noetig") : T("seite.plan_anpassung_runden", ("zahl", rw), ("hoehen", string.Join(", ", Enumerable.Range(0, rw).Select(i => Fmt.Meter(Math.Round(runden[Math.Min(i, runden.Count - 1)] / 10) * 10)))));
            if (!_z.ExpeditionGemacht && VorDemStart && runden.Count > 0) z.Add(Z("runden", "seite.plan_warum_runden", T("seite.plan_runden_erklaert"), false));
            z.Add(Z("anpassung", "seite.plan_anpassung", hoehen, x.Letztes > 0 && x.Leiter == _t.Ich && x.Chef.M.Spieler));
            int seile = Math.Min(x.Fest, x.Letztes); z.Add(Z("fixseile", "seite.plan_fixseile", seile <= 0 ? T("seite.plan_fixseile_keine") : T("seite.plan_fixseile_bis", ("lager", seile), ("hoehe", Lagermeter(x.Lager[seile].Feld))), false));
            if ((x.Nachbar is not null || VorDemStart && NaherBerg(x) is not null) && runden.Count > 0) z.Add(Z("nachbar", "seite.plan_nachbar", x.Nachbar is { } nb ? T("seite.nachbar_runde", ("berg", Nachbarname(nb.Id))) : T("seite.plan_nachbar_hier"), VorDemStart)); if (x.Leiter == _t.Ich && x.Chef.M.Spieler) z.Add(Z("reden", "seite.plan_reden", T(x.RedetVonSelbst ? "seite.plan_reden_figur" : "seite.plan_reden_ich"), true)); z.Add(Z("reserve", "seite.plan_reserve", T(Reservenamen[(int)Reservestufe(x)]), VorDemStart));
            z.Add(Z("funk", "seite.plan_funk", JaNein(x.Funk), VorDemStart)); z.Add(Z("bericht", "seite.plan_bericht", T(Wetterwort(x.Quelle)), VorDemStart && Wetterwahl.Length > 1)); if (x.Rollen.Count > 0) z.Add(Z("rollen", "seite.spiel_plan_rollen", string.Join(", ", x.Rollen.OrderBy(r => r.Key).GroupBy(r => r.Value).Select(g => T("szene.wer_was", ("wer", K(g.Key).Vorname), ("was", string.Join(", ", g.Select(r => T(Leitentexte.Schluessel(r.Key)))))))), KannRollen, x.Rollen.Values.Distinct())); } return new JsonObject { ["titel"] = Bergname(Berg), ["zurueck"] = T(_t.Unterwegs ? "seite.alle_nav_berg" : "seite.alle_nav_expedition"), ["zeilen"] = Liste(z), ["termine"] = Termine(), ["kann_absagen"] = !_t.Unterwegs && !ZiehtAb, ["leiste"] = Leiste(Seitennamen.Planung) };
    }
    /// <summary>ANNAHME (ZAHLEN_OFFEN): "in der Nähe" ist bis 12 km vom Basislager, "leicht" heißt Fels höchstens 3 und Eis höchstens 4.</summary>
    private const double NaheM = 12000;
    /// <summary>Der nächste leichte Berg in der Nähe, der bis zur Höhe der ersten Runde reicht, sonst null (F25).</summary>
    private Reiseberg? NaherBerg(Leiten.Expedition x)
    {
        if (_kern.Gelaende is not { } g || x.Anpassungshoehen.FirstOrDefault() is not (> 0 and var hoch)) return null; int unten = x.Lager[0].Feld;
        double Weit(Reiseberg b) => b.Routen.Where(r => !r.OhneLinie && !r.Versuch && r.Felder.Length > 0 && r.WertFels <= 3 && r.WertEis <= 4).Select(r => Math.Sqrt(Math.Pow(g.X[r.Felder[^1]] - g.X[unten], 2) + Math.Pow(g.Y[r.Felder[^1]] - g.Y[unten], 2))).DefaultIfEmpty(double.MaxValue).Min();
        return Gebiet.Berge.Where(b => b.Id != Berg.Id && b.Hoehe >= hoch && Weit(b) <= NaheM).MinBy(Weit);
    }
    private string Nachbarname(string id) => Gebiet.Berge.FirstOrDefault(b => b.Id == id) is { } b ? Bergname(b) : id;
    private static string Wetterwort(Wetterquelle q) => "seite.plan_wetter_" + q.ToString().ToLowerInvariant();
    /// <summary>Woher sie das Wetter wissen. In der Karriere ist das bestellt und bezahlt, bevor es losgeht, weniger geht immer.</summary>
    private Wetterquelle[] Wetterwahl => InKarriere && MeineFahrt is { } f && Kw is { } k ? Enumerable.Range(0, (int)k.Expeditionen.Wetterquelle(f.Nr) + 1).Select(i => (Wetterquelle)i).ToArray() : new[] { Wetterquelle.NurHimmel, Wetterquelle.Radio, Wetterquelle.EigenerDienst };
    public string PlanAendern(string id)
    {
        if (!_t.Laeuft) return _kern.Ablauf.Seite; if (id == "tempo" && Lektion is null) { _t.Tempo = (_t.Tempo + 1) % Tempi.Length; return Seitennamen.Planung; } if (id == "umkehr" && !_t.Expedition && Kind is null && _kern.Bergtour is { } um) { int jetzt = um.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Spieler))?.Jetzt.Hour ?? 0; _z.Umkehrstunde = Naechstes(Loszeiten.Where(h => h is null || h > jetzt).ToArray(), _z.Umkehrstunde, 1); um.NimmUmkehrwunsch(); return Seitennamen.Planung; } if (id == "anpassung" && Ex is { Letztes: > 0 } ax && ax.Leiter == _t.Ich && ax.Chef.M.Spieler) { ax.Rundenwunsch = ax.Rundenwunsch is not { } n ? 0 : n >= 4 ? null : n + 1; return Seitennamen.Planung; } if (id == "nachbar" && VorDemStart && Ex is { } nx && NaherBerg(nx) is { } nah) { nx.Nachbar = nx.Nachbar is null ? new(nah.Id, nah.Hoehe) : null; return Seitennamen.Planung; } if (id == "reden" && Ex is { } rx && rx.Leiter == _t.Ich && rx.Chef.M.Spieler) { rx.RedetVonSelbst = !rx.RedetVonSelbst; return Seitennamen.Planung; } if (id == "lager" && LagerAenderbar) { _t.Lagerwahl = true; return Seitennamen.Expedition; } if (Ex is { } ex && VorDemStart && id is "reserve" or "funk" or "bericht") { if (id == "funk") ex.Funk = !ex.Funk; else if (id == "bericht") ex.Quelle = Wetterwahl[(Math.Max(0, Array.IndexOf(Wetterwahl, ex.Quelle)) + 1) % Wetterwahl.Length]; else ex.SetzeReserve((Kern.Reserve)(((int)Reservestufe(ex) + 1) % 3)); return Seitennamen.Planung; } if (id == "ausruestung") return Seitennamen.Packliste; if (id == "rollen" && KannRollen) return Seitennamen.Rollen; if (id == "route" && KannWechseln) return RouteSuchen(); if (id != "route" || !KannUmplanen) return Seitennamen.Planung; _kern.Ansicht.Dann(_kern.Ansicht.BeginneUmplanen); return Seitennamen.Linie;
    }
    public string AbsagenFragen() { if (!_t.Laeuft || _t.Unterwegs) return TourSeite; if (Ex is { } nicht && nicht.Leiter != _t.Ich) return nicht.DarfHeim(_t.Ich) ? Frage(HeimFrage) : TourSeite; return Frage(Ex is null ? Absagen : Abbrechen); }

    /// <summary>Hat das Vorspulen angehalten, weil die eigene Figur heute hinaufgeht?</summary>
    public bool FrageNachEigenemTag => _t.Frage == EigenerTag;
    public bool FrageOffen => _t.Frage.Length > 0;
    public JsonObject Frage()
    {
        JsonObject Bau(string titel, IEnumerable<string> antworten, string gedanke = "") => new() { ["titel"] = titel, ["gedanke"] = gedanke, ["name"] = "", ["gesicht"] = new JsonObject(), ["gruende"] = new JsonArray(), ["antworten"] = Texteliste(antworten) }; if (_t.Frage is KeineLager or KeineLagerHier) return Bau(T(_kern.KeinPlan switch { Planhindernis.ZuGefaehrlich => "seite.spiel_keine_lager_gefahr", Planhindernis.ZuWeit => "seite.spiel_keine_lager_weit", _ => "seite.spiel_keine_lager" }), new[] { T("seite.spiel_keine_lager_ja"), T("allgemein.zurueck") });
        if (_t.Frage == NiemandVor) return Bau(Niemandsatz() ?? T("seite.niemand_vor"), new[] { T("seite.niemand_trotzdem"), T(KannWechseln ? "seite.grund_andere_route" : "allgemein.zurueck") });
        if (_t.Frage == NachtLos) return Bau(T("seite.nacht_allein", ("uhr", Fmt.Uhr(Gruppe?.Jetzt.Hour ?? 0))), new[] { T("seite.nacht_los"), T("seite.nacht_warten", ("uhr", Fmt.Uhr((Gruppe is { } allein ? AlleinVorDerDaemmerung(allein) : null) ?? 6))), T("allgemein.zurueck") });
        if (_t.Frage == Bergwahl) return Bau(T("seite.los_frage"), Bergantworten());
        if (_t.Frage == Routenwahl) return Bau(T("seite.los_welche_route"), Routenantworten());
        if (_t.Frage == Mitreden) { var mit = Bau(Fmt.Lies(_t.Gruppenfrage), Mitredeantworten()); mit["gruende"] = Texteliste(_t.Gruppengruende.Select(Fmt.Lies)); return mit; }
        if (_t.Frage == AbstiegFrage) return Bau(T("seite.abstieg_frage"), Abstiegsantworten());
        if (_t.Frage == NaechstesZiel) return Bau(T("seite.zurueck_anderer_berg"), AndereBerge().Select(b => Bergname(b)).Append(T("allgemein.zurueck")));
        if (_t.Frage is AbenteuerUmkehren or AbenteuerAllein or AbenteuerHilfe) return Bau(T(_t.Frage == AbenteuerUmkehren ? "seite.abenteuer_frage_umkehren" : _t.Frage == AbenteuerAllein ? "seite.abenteuer_frage_allein" : "seite.abenteuer_frage_hilfe"), new[] { T(_t.Frage == AbenteuerUmkehren ? "entscheiden.was_umkehren" : _t.Frage == AbenteuerAllein ? "entscheiden.was_allein" : "seite.abenteuer_tat_hilfe"), T("seite.abenteuer_frage_nein") });
        if (_t.Frage == Unglueck) { var u = Bau(T("seite.unglueck_titel"), InKarriere || Kind is null ? new[] { T("seite.unglueck_weiter"), T("seite.spiel_heimfahren") } : new[] { T("seite.unglueck_weiter") }); u["gruende"] = Texteliste(_t.Unglueck.Select(Fmt.Lies)); return u; }
        if (_t.Frage == EigenerTag) return Bau(T("seite.spiel_dein_tag", ("was", MeinAuftrag is { } ma ? Aufgabentext(ma.Was, ma.Nach) : "")), new[] { T("seite.eigener_tag_selbst"), T("seite.spiel_heute_bleiben"), T("seite.eigener_tag_ohne") });
        if (_t.Frage == HeimFrage) return Bau(T("seite.heim_frage"), new[] { T("seite.heim_ja"), T("seite.heim_nein") });
        if (_t.Frage == Bitten && Bitte is { } um) return Bau(T("seite.bitten", ("name", Rufname(um.Von.Sprecher().Nummer))), Enumerable.Range(0, 3).Select(w => T("seite.bitten_" + w)));
        if (_t.Frage == Bittantwort) return Bau(T(_bittenJa ? "seite.bitten_erlaubt" : "seite.bitten_nein", ("name", _bittenWer)), new[] { T("seite.bitten_weiter") });
        if (_t.Frage == Leihen && Leihbitte is { } bitte) return Bau(Leihsatz(bitte), new[] { T("seite.leihen_so"), T("seite.leihen_ja"), T("seite.leihen_nein"), T("seite.leihen_wissen") });
        if (_t.Frage == GipfelTag && Ex?.Gipfelfrage is { } g) { var gipfel = Bau(Gipfelsatz(g), Gipfelantworten(g)); if (g.Reicht is { } reicht) gipfel["gruende"] = Texteliste(new[] { T(reicht ? "seite.rueckweg_reicht" : "seite.rueckweg_knapp") }); return gipfel; }
        if (_t.Frage == NachsteigerDa && Ex?.Nachsteigerfrage is { } steigt) return Bau(Nachsteigersatz(steigt), Enumerable.Range(0, 3).Select(w => T("seite.nachsteiger_" + w)));
        if (_t.Frage == SeilDa && Ex?.Seilfrage is { } seil) return Bau(Seilsatz(seil), Enum.GetValues<Seilwahl>().Select(w => T("seite.seil_" + (int)w)));
        if (_t.Frage == NochDabei && Ex?.MitmachFrage is { } mf) return Bau(T(Mitmachtitel(mf)), Mitmachwege().Select(w => T("seite.mitmachen_" + (w == Mitmachen.GehtHeim ? Ex.Leiter == _t.Ich && mf.Grund == Mitmachgrund.Todesfall ? "schluss" : "heim" : w == Mitmachen.BleibtUnten ? mf.Grund == Mitmachgrund.NachVersuch ? "genug" : "bleibt" : mf.Grund == Mitmachgrund.NachVersuch ? "nochmal" : "weiter"))), T("seite.mitmachen_rat_" + (mf.Grund == Mitmachgrund.NachVersuch ? mf.Rat == Mitmachen.MachtMit ? "nochmal" : "genug" : mf.Rat >= Mitmachen.GehtHeim ? "heim" : mf.Rat == Mitmachen.BleibtUnten ? "unten" : "weiter")));
        if (_t.Frage == AlleinWeiter) { var allein2 = Bau(T("seite.spiel_allein_frage"), new[] { T("seite.spiel_allein_ja"), T("seite.spiel_allein_nein") }); allein2["gruende"] = Texteliste(Ex!.WarumKeiner().Select(g => Warumsatz(Ex, g.Wer))); return allein2; }
        if (_t.Frage == KleineresZiel) { var kl = Kleinere(); return Bau(T(kl.Count == 0 ? "seite.kleineres_ziel_keins" : "seite.kleineres_ziel"), kl.Select(v => T("seite.kleineres_ziel_wahl", ("berg", Kw!.Regeln.Berge[v.Ziel].Name), ("route", Kw.Ruhm.Routenname(v.Ziel, v.Route)), ("tage", v.Tage), ("m", Fmt.Zahl(v.Kosten)))).Append(T("allgemein.zurueck"))); }
        if (_t.Frage == PlatzVersprochen) { var u = Uebergangen(); return Bau(T("seite.platz_versprochen", ("namen", u.Count == 0 ? "" : Aufgezaehlt(u)), ("zahl", u.Count)), new[] { T("seite.platz_versprochen_ja"), T("seite.platz_versprochen_nein") }); }
        if (_t.Frage == KrankHinauf) { var k = Kranke(); return Bau(T(k.Count == 1 ? "seite.krank_hinauf" : "seite.krank_hinauf_mehrere", ("namen", k.Count == 0 ? "" : Aufgezaehlt(k))), new[] { T("seite.krank_hinauf_ja"), T("seite.krank_hinauf_nein") }); }
        if (_t.Frage == Beben) return Bau(T("seite.beben_frage"), new[] { T("seite.beben_weiter"), T("seite.beben_warten"), T("seite.beben_absteigen") });
        if (_t.Frage == Suchen && Suchfrage is { } su) return Bau(Suchsatz(su), su.Antworten.Select(a => T(Leitentexte.Schluessel(a, su.Gefunden))), Suchstand(su));
        if (_t.Frage == EssenAus && Ex is { } hunger) return Bau(T("seite.essen_frage"), new[] { hunger.EssenZiel(_t.Ich) is > 0 and var nach ? T("seite.essen_ab", ("lager", Satzlager(nach))) : T("seite.essen_ab_basis"), T("seite.essen_bleiben") });
        if (_t.Frage == Sturm) return Bau(T(Leitentexte.Sturm.Frage), new[] { T(Leitentexte.Sturm.Hinaus), T(Leitentexte.Sturm.Drinnen) });
        if (_t.Frage == LagerWeg && Ex?.LagerFrage is { } f) return Bau(Haltsatz(Haltegrund.LagerWeg), f.Wege.Select(w => T(Leitentexte.Schluessel(w.Art))).Append(T(Leitentexte.Schluessel(Auswegart.Schluss)))); return Bau(T("seite.spiel_absagen_frage"), new[] { T("seite.spiel_absagen_ja"), T("seite.spiel_absagen_nein") });
    }
    /// <param name="nr">Minus 1 heißt, der Spieler hat das Blatt geschlossen.</param>
    public string Antworte(int nr)
    {
        string f = _t.Frage; _t.Frage = "";
        switch (f)
        {
            case KeineLager: if (nr != 0) return Seitennamen.Packliste; SetzeStil(Expeditionsart.Alpinstil); return _kern.GeheLos();
            case KeineLagerHier: if (nr != 0) return Seitennamen.Packliste; if (Ex is { } laeuft && !NichtsAmBerg(laeuft)) return PackenAbbrechen(); SetzeStil(Expeditionsart.Alpinstil); Packe(); return FertigGepackt();
            case AbenteuerUmkehren or AbenteuerAllein or AbenteuerHilfe when nr == 0 && Ab is not null: return Tu(f == AbenteuerUmkehren ? Kern.Abenteuer.Abenteuertat.Umkehren : f == AbenteuerAllein ? Kern.Abenteuer.Abenteuertat.Allein : Kern.Abenteuer.Abenteuertat.HilfeRufen);
            case Absagen when nr == 0 && InKarriere: return NachHause();   // dieselbe Heimkehr wie nach jeder Tour, damit Tote, Verletzte, Tage und Geld bleiben (WM-FUNDE, O F18)
            case Absagen when nr == 0: _kern.RaeumeTourAb(); _t = new Tourstand(); return Seitennamen.Ziel;
            case NiemandVor: return nr == 0 || !KannWechseln ? Seitennamen.Expedition : RouteSuchen();
            case NachtLos:
                if (nr == 0) return GehLos(); if (nr != 1 || Gruppe is not { } wartet || AlleinVorDerDaemmerung(wartet) is not { } hell) return Seitennamen.Expedition;
                _kern.Bergtour!.WarteBis(wartet, hell); return GehLos();
            case Bergwahl: _t = new Tourstand(); return BergNehmen(nr);
            case Routenwahl: _t = new Tourstand(); return RouteNehmen(nr);
            case Mitreden: return Mitgeredet(nr);
            case AbstiegFrage: return AbstiegNehmen(nr);
            case NaechstesZiel: return nr >= 0 && AndereBerge().ElementAtOrDefault(nr) is { } neu ? AndererBerg(neu) : Seitennamen.Expedition;
            case Abbrechen or Aufgeben when nr == 0 && Ex is { } x: x.BrichAb(); return NachTag();
            case Unglueck: _t.Unglueck.Clear(); return nr == 1 ? NachHause() : Seitennamen.Expedition;
            case EigenerTag: var (wie, noch) = _nochSpulen; _nochSpulen = default; if (nr < 0 || MeinAuftrag is not { } mein) return Ex is null ? Seitennamen.Bericht : Seitennamen.Expedition; if (nr == 0) return GeheEtappe(); if (nr == 1) { BleibeHeute(Ex!, mein); return Seitennamen.Expedition; } return Spule(wie ?? "tag", Math.Max(1, noch), true);
            case HeimFrage: if (nr != 0 || Ex is not { } h) return Seitennamen.Expedition; h.GehHeim(_t.Ich); return NachTag();
            case KleineresZiel: if (Ex is { } ende && MeineFahrt is { } mf && Kleinere().ElementAtOrDefault(nr) is { } neu2 && nr >= 0) { Kw!.Verteiler.Schritt(() => Kw.Planung.NimmDanach(mf.Nr, neu2)); if (ende.Fragt is not null) ende.FahrHeim(); else ende.BrichAb(); return NachTag(); } return Seitennamen.Expedition;
            case PlatzVersprochen: if (nr == 0) Einteilen(); return Seitennamen.Expedition;
            case KrankHinauf: if (nr < 0) return Seitennamen.Expedition; if (nr != 0) { foreach (var q in Kranke()) _t.MorgenLeute.Remove(q.Nummer); if (_t.MorgenLeute.Count == 0) return Seitennamen.Expedition; } if (ZumGipfel && Uebergangen().Count > 0) { _t.Frage = PlatzVersprochen; return Seitennamen.Frage; } Einteilen(); return Seitennamen.Expedition;
            case AlleinWeiter: if (nr >= 0) Ex?.GehtAllein(nr == 0); return nr < 0 || Ex is null ? Seitennamen.Expedition : NachTag();
            case Leihen: if (nr >= 0) _kern.Gemeinschaft?.AntworteLeihen(nr == 0 ? null : nr != 2, nr == 3); return NachFremden();
            case Bitten:
                if (nr < 0 || Bitte is not { } wen) return NachFremden(); _bittenWer = Rufname(wen.Von.Sprecher().Nummer); _bittenJa = _kern.Gemeinschaft!.AntworteBitte(nr); return nr >= 2 ? NachFremden() : Frage(Bittantwort);
            case Bittantwort: return NachFremden();
            case GipfelTag: if (nr < 0 || Ex is not { Gipfelfrage: { } gq } gx || nr >= Gipfelwahl(gq).Length) return Seitennamen.Expedition; gx.AntworteGipfel(Gipfelwahl(gq)[nr]); return nr == 0 ? NachTag() : Frage(GipfelTag);
            case NachsteigerDa: if (nr < 0 || Ex is not { } nx) return Seitennamen.Expedition; nx.AntworteNachsteiger(nr); return NachTag();
            case SeilDa: if (nr < 0 || Ex is not { } sx) return Seitennamen.Expedition; sx.AntworteSeil((Seilwahl)Math.Min(nr, 3)); return NachTag();
            case NochDabei: if (nr >= 0 && Ex is { } md && Mitmachwege().ElementAtOrDefault(nr) is var weg && nr < Mitmachwege().Count) md.AntworteMitmachen(weg); return nr < 0 || Ex is null ? Seitennamen.Expedition : NachTag();
            case Beben: if (nr < 0 || Ex is not { } be) return Ex is null ? Seitennamen.Bericht : Seitennamen.Expedition; be.NachBeben((Bebenantwort)nr); return NachTag();
            case Suchen: return Gesucht(nr);
            case EssenAus: if (nr < 0 || Ex is not { } hu) return Ex is null ? Seitennamen.Bericht : Seitennamen.Expedition; if (nr == 0) Teile(_t.Ich, Tagwerk.Hinunter, hu.EssenZiel(_t.Ich)); else hu.BleibtOhneEssen(); return Seitennamen.Expedition;
            case Sturm: if (nr >= 0 && Ex is { } st) { st.AntworteSturm(nr == 0); _t.Abend.Insert(0, Fmt.Fest(() => T(nr == 0 ? "seite.sturm_gehst" : "seite.sturm_bleibst"))); } return Ex is null ? Seitennamen.Bericht : Seitennamen.Expedition;         // wer das Blatt schließt, lässt die Figur selbst entscheiden
            case LagerWeg when Ex?.LagerFrage is { } l: if (nr < 0) return Seitennamen.Expedition; if (nr > l.Wege.Count) return Seitennamen.Expedition; Ex.Waehle(l.Lager, nr < l.Wege.Count ? l.Wege[nr] : null); return NachTag();
            case Absagen or Abbrechen: return Seitennamen.Planung;                    // Aufgeben fragt auf der Seite der Expedition, dahin geht es auch zurück
        }
        return _t.Laeuft ? TourSeite : _t.Bericht is not null ? Seitennamen.Bericht : Seitennamen.Ziel;
    }

    // ---- Rollen im Team (P171) -------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Vergeben darf sie der Leiter, und nur, solange er bei den anderen ist und nicht selbst klettert.</summary>
    private bool KannRollen => Ex is { } x && !_t.Unterwegs && x.Leiter == _t.Ich && x.Rollen.Count > 0;
    /// <summary>Wer diese Rolle haben kann. ANNAHME: Hochträger bekommen keine, der Leiter darf jede außer der des Stellvertreters selbst behalten.</summary>
    private IReadOnlyList<int> Kandidaten(Teamrolle r) => Ex!.Da.Where(l => !l.Hochtraeger && !(r == Teamrolle.Stellvertreter && l.Nummer == Ex.Leiter)).Select(l => l.Nummer).ToArray();
    public JsonObject Rollen() => new()
    {
        ["zeilen"] = Ex is not { } x ? new JsonArray() : Liste(x.Rollen.OrderBy(r => r.Key).Select(r => new JsonObject { ["id"] = ((int)r.Key).ToString(), ["name"] = T(Leitentexte.Schluessel(r.Key), ("frau", K(r.Value).Frau ? 1 : 0)), ["wert"] = K(r.Value).Name, ["frei"] = KannRollen && Kandidaten(r.Key).Count > 1, ["gesicht"] = Gesicht(r.Value) })), ["kann_aendern"] = KannRollen,
    };
    public void RolleAendern(string id, int richtung)
    {
        if (!KannRollen || !int.TryParse(id, out int nr) || !Ex!.Rollen.TryGetValue((Teamrolle)nr, out int hat)) return; var wer = Kandidaten((Teamrolle)nr); if (wer.Count == 0) return; int i = wer.ToList().IndexOf(hat); Ex.GibRolle((Teamrolle)nr, wer[i < 0 ? 0 : Kreis(i, richtung, wer.Count)]);
    }
    public void RollenVorschlagen() { if (KannRollen) foreach (var r in Ex!.Rollen.Keys.ToArray()) Ex.GibRolle(r, null); }

    // ---- Bericht einer Expedition --------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was bisher gemerkt ist, und was noch in den Meldungen von heute steht.</summary>
    private IEnumerable<Lagervorfall> Lagervorfaelle(Expedition x) => _t.ImLager.Concat(x.Ereignisse.Where(e => e.Kennung is "berg.verletzt_schwer" or "berg.gerettet" && e.Beteiligte.Count > 0).Select(e => new Lagervorfall(e.Beteiligte[0], e.Tag, e.Kennung == "berg.gerettet"))).Distinct();
    private IEnumerable<JsonObject> Expeditionsbericht()
    {
        if (_kern.Expedition is not { } x) yield break; string Wer(IEnumerable<int> l) => string.Join(", ", l.Select(n => n == _t.Ich ? T("szene.du") : K(n).Name)); bool tot = !Mich2(x).M.Lebt;
        yield return Paar(T("szene.bericht_ausgang"), Gross(T(tot ? "szene.ausgang_tot" : x is { Stand: Expeditionsstand.Laeuft, Gipfel.Count: 0 } && x.Leute.Any(l => l.Nummer == _t.Ich && l.Heim) ? "seite.ausgang_heimgegangen" : x.Stand != Expeditionsstand.Laeuft ? Leitentexte.Schluessel(x.Stand) : x.Gipfel.Count > 0 ? Leitentexte.Schluessel(Expeditionsstand.Fertig) : x.Fragt is { } offen ? Leitentexte.Schluessel(offen) : "leiten.stand_ohne_ausweg")), tot ? "achtung" : ""); yield return Paar(T("szene.bericht_linie"), Zielname); yield return Paar(T("szene.bericht_dauer"), Tage(Math.Max(1, x.TagNr)));
        foreach (var g in x.Gipfel) yield return Paar(T("szene.bericht_gipfel"), T("seite.spiel_gipfel_wer", ("tag", Fmt.TagMonat(g.Tag)), ("wer", Wer(g.Leute))), "ok"); if (x.Gipfel.Count == 0) yield return Paar(T("szene.bericht_hoechster"), Fmt.Meter(x.Hoechstes.Feld is >= 0 and var hf ? _kern.Gelaende!.Hoehenangabe(hf) : x.Hoechstes.Hoehe));
        var verletzt = x.Leute.Where(l => l.M.Koerper.Leiden.Any(y => Szenen.Szenenfolge.StehtImBericht(y.Art))).Select(l => T("szene.wer_was", ("wer", l.Nummer == _t.Ich ? T("szene.du") : l.M.Wer.Name), ("was", string.Join(", ", l.M.Koerper.Leiden.Where(y => Szenen.Szenenfolge.StehtImBericht(y.Art)).Select(y => T(Koerpertexte.Schluessel(y.Art))).Distinct())))).ToArray(); yield return Paar(T("szene.bericht_verletzt"), verletzt.Length == 0 ? T("szene.niemand") : string.Join("; ", verletzt));
        foreach (var h in _kern.AlleinHeim.DistinctBy(h => h.Nummer)) yield return Paar(T("seite.spiel_allein_heim"), h.Tage is { } t ? T("seite.spiel_allein_heim_da", ("wer", Wer(new[] { h.Nummer })), ("tage", Tage(t))) : T("seite.spiel_allein_heim_nicht", ("wer", Wer(new[] { h.Nummer }))), h.Tage is null ? "achtung" : "");
        // Unfälle und Rettungen: was im Lager gemeldet wurde, und was auf den eigenen Etappen geschah (FIX-14, Punkt 6)
        var lager = Lagervorfaelle(x).ToArray(); foreach (var u in lager.Where(u => !u.Gerettet)) yield return Paar(T("szene.bericht_unfall"), T("szene.wer_was", ("wer", Wer(new[] { u.Wer })), ("was", Fmt.TagMonat(u.Tag))), u.Wer == _t.Ich ? "achtung" : "");
        foreach (var v in _t.Vorfaelle.Where(v => v.Art is >= Vorfallart.Mittel and <= Vorfallart.SehrSchwer)) yield return Paar(T("szene.bericht_unfall"), T("szene.wer_was", ("wer", Wer(new[] { v.Kletterer })), ("was", Fmt.Unfallhergang(v))), v.Kletterer == _t.Ich ? "achtung" : "");
        foreach (var (wer, tag) in lager.Where(u => u.Gerettet).Select(u => (u.Wer, u.Tag)).Concat(_t.Vorfaelle.Where(v => v.Art == Vorfallart.Gerettet).Select(v => (v.Kletterer, v.Tag))).Distinct()) yield return Paar(T("szene.bericht_gerettet"), T("szene.wer_was", ("wer", Wer(new[] { wer })), ("was", Fmt.TagMonat(tag))), "ok");
        var mein = tot ? Mich2(x).Tod : null; foreach (var l in x.Leute.Where(l => !l.M.Lebt && (mein is null || l.Tod is not { } sein || sein.Tag < mein.Tag || sein.Tag == mein.Tag && sein.Uhr <= mein.Uhr))) yield return Paar(T("szene.bericht_tot"), T("szene.wer_was", ("wer", l.Nummer == _t.Ich ? T("szene.du") : l.M.Wer.Name), ("was", l.Tod is { } td ? Fmt.Todeshergang(td) : T(Koerpertexte.Schluessel(l.M.Koerper.Ursache)))), "achtung");
    }
    private Expeditionsteilnehmer Mich2(Expedition x) => x.Leute.First(l => l.Nummer == _t.Ich);
}
