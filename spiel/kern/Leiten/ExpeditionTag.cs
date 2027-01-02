using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Leiten;

// Was an einem Tag geschieht: Wege in Etappen, Abend und Nacht, der Morgen mit allen Entscheidungen des Leiters
public sealed partial class Expedition
{
    private DateTime Uhr(double h) => Heute.ToDateTime(TimeOnly.MinValue).AddHours(h);
    private object Ort(int lager) => -1 - (lager <= Letztes ? Lager[lager].Feld : Lager[^1].Feld);
    private Bergereignis Melde(string was, double uhr, int lager, int[]? wer = null, object[]? werte = null, int[]? dazu = null) { var e = Bergereignis.Neu(was, Heute, uhr, lager <= Letztes ? Lager[lager].Feld : Lager[^1].Feld, wer, werte, dazu).Mit(("lager", lager), ("leute", dazu is { Length: > 0 } ? dazu.Length : null)); Ereignisse.Add(e); return e; }

    // ANNAHME: Wo einer von ihnen umgekommen ist, kommt ihnen die Stelle doppelt so gefährlich vor. Was wirklich droht, ändert das nicht (EICHEN-L)
    private const double NachTodGefaehrlicher = 2;
    /// <summary>Ein Unglück am Weg: wo, bis zu welchem Tag es nachwirkt und wer davon weiß (FIX-15, F30).</summary>
    private sealed record Merkstelle(int[] Stellen, Bewegung.Unfallursache Woran, int Bis, SortedSet<int> Kennen);
    private readonly List<Merkstelle> _merkstellen = new();
    private double Gemerkt(Etappenblick b, int wer) => _merkstellen.Any(u => TagNr <= u.Bis && u.Kennen.Contains(wer) && u.Stellen.Any(s => s >= b.AbStelle && s < b.BisStelle)) ? NachTodGefaehrlicher : 1;
    private static Bewegung.Unfallursache? AmOrt(Todesursache u) => u switch { Todesursache.Steinschlag => Bewegung.Unfallursache.Steinschlag, Todesursache.Eisschlag => Bewegung.Unfallursache.Eisschlag, Todesursache.Lawine => Bewegung.Unfallursache.Lawine, Todesursache.Spalte => Bewegung.Unfallursache.Spalte, _ => null };
    /// <summary>Lag die Ursache am Ort, merken sie sich die ganze Bahn, so lange wie auf der Tour, und nur wer davon weiß: mit Funk alle, sonst wer dabei war. Höhenkrankheit, Kälte oder ein gerissenes Seil sagen über die Stelle nichts.</summary>
    private void MerkeBahn(Expeditionsteilnehmer x, Bewegung.Unfallursache? woran, IEnumerable<Expeditionsteilnehmer> dabei)
    {
        if (woran is not { } art || Berg.Bahn(x.Unfallort ?? x.Wo, Heute, art, _w.Random) is not { Count: > 0 } bahn) return;
        var wissen = (Funk ? Da : dabei).Append(x).Where(o => o.M.Lebt).Distinct().ToArray(); int tage = Berg.Merktage(art);
        _merkstellen.Add(new(bahn.ToArray(), art, tage >= int.MaxValue - TagNr ? int.MaxValue : TagNr + tage, new SortedSet<int>(wissen.Select(o => o.Nummer)))); foreach (var o in wissen) Berg.Erfahren(o.M, bahn, Heute, art);
    }
    /// <summary>Am Abend erzählt es, wer davon weiß, allen im selben Lager, und mit Funk allen.</summary>
    private void Weitersagen()
    {
        foreach (var u in _merkstellen) if (TagNr <= u.Bis)
        {
            var orte = Da.Where(x => u.Kennen.Contains(x.Nummer)).Select(x => x.Wo).ToHashSet(); if (orte.Count == 0) continue;
            foreach (var o in Da.Where(o => !u.Kennen.Contains(o.Nummer) && (Funk || orte.Contains(o.Wo))).ToArray()) { u.Kennen.Add(o.Nummer); Berg.Erfahren(o.M, u.Stellen, Heute, u.Woran); }
        }
    }
    /// <summary>Wie eine Etappe heute einem vorkommt, der sie gehen soll.</summary>
    /// <param name="seile">Hängen dort schon Fixseile? Dann zählt nicht, ob er die Stelle selbst klettern könnte.</param>
    private Moeglichkeit Sicht(Etappenblick b, Person p, double energie, bool seile = false) => new(Was.Weiter)
    {
        Stunden = b.Stunden + b.StundenHinunter, Chance = Math.Min(1, b.Chance * Berg.Sieht(p[Faehigkeit.Risiko]) * Gemerkt(b, p.Nummer)), Summe = b.Schwerste >= 3 && !seile ? p[b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels] - b.Schwerste : null, Wetter = Berg.Wetter(Heute) switch { Phase.Gut => Bergwetter.Gut, Phase.Schlecht => Bergwetter.Schnee, _ => Bergwetter.Sturm }, Rueckweg = energie,
    };

    /// <summary>Eine Gruppe tut, was heute dran ist.</summary>
    private void Mach(List<Expeditionsteilnehmer> t, Tagesauftrag a)
    {
        if (t.Count == 0) return; int bis = a.Nach; _schon = Genau?.Invoke(this, t, a); // wer schon Feld für Feld unterwegs war, hat unterwegs entschieden
        if (_schon is null && a.Nach > a.Von && a.Was is (Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.ZumLager or Tagwerk.Runde or Tagwerk.SeilePruefen))
        {
            // Hochträger sagen Nein, wenn es ihnen zu gefährlich ist, und jeder andere geht nicht über seine Grenze
            var b = Berg.Etappe(bis - 1, Heute, false); var chef = Jetzt(Chef);
            var ht = t.Where(x => x.Hochtraeger).ToArray(); bool seile = a.Was != Tagwerk.WegVorbereiten;
            if (ht.Length > 0)
            {
                var leute = ht.Select(Jetzt).ToArray(); var m = Sicht(b, leute[0], 2, seile); var wer = ht.Select(x => x.M.Wer).ToArray(); var (antwort, _) = L.Weigern(leute, chef, m, geld: DoppelterLohn?.Invoke(this, wer, false) ?? true); if (antwort == Traegerantwort.DoppelterLohn) DoppelterLohn?.Invoke(this, wer, true);
                if (antwort == Traegerantwort.BleibenUnten) { Melde("berg.hochtraeger_weigern_sich", 7, a.Von).Mit(("grund", E.Sorge(leute[0], m, leute)), ("leute", ht.Length), ("arbeit", a.Was)); foreach (var x in ht) { t.Remove(x); x.Heute = Tagwerk.Ruhen; } }
                else foreach (var (x, p) in ht.Zip(leute)) if (!L.TraegerGeht(L.TraegerRechnung(p, chef, m, antwort == Traegerantwort.DoppelterLohn ? Krise.MehrLohn : 0))) { Melde("berg.ein_hochtraeger_bleibt", 7, a.Von, new[] { x.Nummer }).Mit(("grund", E.Sorge(p, m, leute)), ("arbeit", a.Was)); t.Remove(x); x.Heute = Tagwerk.Ruhen; }
            }
            foreach (var x in t.Where(x => !x.Hochtraeger && !(x.M.Spieler && SelbstGewaehlt)).ToArray()) { if (Weigert(x, a.Von, bis, seile, t)) { LehntDemLeiterAb(x.Nummer, a.Von)?.Mit(("grund", E.Sorge(Jetzt(x), Sicht(b, Jetzt(x), 2, seile))), ("arbeit", a.Was)); t.Remove(x); x.Heute = Tagwerk.Ruhen; if (a.Was == Tagwerk.WegVorbereiten && t.Count == 1) Melde("berg.partner_faellt_aus", 7, a.Von, new[] { x.Nummer, t[0].Nummer }).Mit(("grund", E.Sorge(Jetzt(x), Sicht(b, Jetzt(x), 2, seile))), ("arbeit", a.Was)); } }
            if (t.Count == 0) return;
        }
        var los = t.ToArray(); if (_bez is not null && a.Nach != a.Von) Zusammenhalt.ImTrupp(Heute, t.Select(x => x.Nummer).ToArray(), Folge); try { switch (a.Was)
        {
            case Tagwerk.WegVorbereiten:
                if (t.Count < Mindestens) return; if (t.Count > 0) Verteile(t, a);
                var weg = Berg.Etappe(bis - 1, Heute, false); bool gehend = Aufbauplaner.NurSpuren(weg); double weit = t.Min(x => Wegteil(x, bis)); var da = Gang(t, a.Von, bis, gehend ? .8 : .5, true, weit * Wegtag(t[0], bis)); if (da.Count == 0) return; var lager = Lager[bis]; lager.Weg += _schon is not null && WegGeschafft is { } geschafft ? geschafft : (da.Count >= P.Aufbau.Vorne || gehend && da.Count > 1 ? 1 : .6) * weit; if (_schon is null) foreach (var x in da) Erreicht(x, bis - 1, lager.Weg / P.Aufbau.Wegtage(weg));
                if (lager.Weg >= P.Aufbau.Wegtage(weg) && !lager.Steht) { lager.Steht = true; lager.WegVorher = 0; Berg.Vorbereitet(bis, Heute); double zelt = Math.Min(Lager[bis - 1].MaterialKg, P.Lager.Regeln.SchlafplatzKg * Math.Min(4, da.Count)); Lager[bis - 1].MaterialKg -= zelt; lager.MaterialKg += zelt; Melde("berg.lager_steht", An(15), bis, werte: new[] { Ort(bis) }, dazu: Nr(da)).Mit(("hoehe_lager", lager.Hoehe), ("plaetze", Schlafplaetze(bis)), ("letztes", bis == Letztes)); FolgeAlle(da, Folgeart.EtappenzielGeschafft); foreach (var x in da) Folge(x.Nummer, Leiter, Folgeart.AufgabeErledigt); Melde("berg.auftrag_erledigt", An(15) + 1, bis, new[] { da[0].Nummer }).Mit(("arbeit", Tagwerk.WegVorbereiten)); }
                else if (!lager.Steht) Melde("berg.arbeit_am_weg", An(15), bis, werte: new[] { Ort(bis) }, dazu: Nr(da)).Mit(("tage", Math.Max(1, (int)Math.Ceiling(P.Aufbau.Wegtage(weg) - lager.Weg - .05))), ("prozent", (int)Math.Round(100 * lager.Weg / Math.Max(.01, P.Aufbau.Wegtage(weg)))), ("klettern", !gehend));
                // Wo man nur geht, tragen sie dabei schon ihre Lasten mit, so wie am Denali alle
                if (gehend && lager.Steht && a.Von == bis - 1) { double kg = Nimm(a.Von, bis, da); Bringe(bis, kg, a.Von, kg); }
                Muede(da, bis); Weiter(a, bis, da); Bleibe(a, bis, da); break;
            case Tagwerk.LastenTragen: { double kg = Nimm(bis - 1, bis, t); var oben = Gang(t, a.Von, bis, .8, true, legtAb: true); int mit = MitLast(oben); Bringe(bis, kg * mit / t.Count, bis - 1, kg); if (!a.Frei) Verpatzt(t, bis); if (oben.Count > 0) { if (mit > 0) Melde("berg.lasten_oben", An(14), bis, werte: new[] { Ort(bis) }, dazu: Nr(oben.Where(x => !_abgelegt.Contains(x.Nummer)))).Mit(("kilo", kg * mit / t.Count), ("fehlt_kilo", Kg(Fehlt(bis)))); foreach (var x in oben) x.Lasten++; Muede(oben, bis); Weiter(a, bis, oben); Bleibe(a, bis, oben); } break; }
            case Tagwerk.ZumLager: case Tagwerk.Runde:
                if (a.Von == bis) { foreach (var x in t) if (a.Was == Tagwerk.Runde) x.RundeNaechte++; break; }
                if (bis < a.Von) goto case Tagwerk.Hinunter; if (bis > Fest) { MitDemZelt(t, a.Von, bis); break; } { var traegt = t.Where(x => !NurGast(x)).ToList(); double kg = traegt.Count == 0 ? 0 : Nimm(a.Von, bis, traegt) / 2; if (a.Leicht) kg *= .6; else if (bis - a.Von == 1) kg *= 1.6; var oben = Gang(t, a.Von, bis, a.Leicht || traegt.Count == 0 ? .3 : bis - a.Von == 1 ? .8 : .5, false, legtAb: !a.Leicht && traegt.Count > 0); if (traegt.Count > 0) Bringe(bis, kg * MitLast(oben.Where(x => !NurGast(x)).ToList()) / traegt.Count, a.Von, kg); Proviant(oben, a.Von, bis); /* wer oben am Weg arbeiten soll, geht mit wenig Last hinauf */ if (oben.Count > 0) Melde("berg.lager_erreicht", An(15), bis, werte: new[] { Ort(bis), An(15) }, dazu: Nr(oben)).Mit(("hoehe_lager", Lager[bis].Hoehe), ("arbeit", a.Was), ("richtung", "auf")); foreach (var x in oben) { x.Wo = bis; if (a.Was == Tagwerk.Runde) { if (x.RundeZiel <= 0) x.RundeNaechte = 0; x.RundeZiel = Math.Max(x.RundeZiel, bis); if (bis == x.RundeZiel) x.RundeNaechte++; } } break; }
            case Tagwerk.Suchen: Gang(t, a.Von, bis, .2, true); break;
            case Tagwerk.Hinunter: Hinunter(t, bis); break;
            case Tagwerk.Gipfelgang: Gipfelgang(t); break;
            case Tagwerk.SeilePruefen:
                // Ausgebessert wird, was sie finden. Versteckte Schäden übersieht auch, wer gezielt prüft, je nach Risikoeinschätzung (P99, FIX-13, Funde 69 und 125)
                if (Gang(t, a.Von, bis, .3, true) is { Count: > 0 } prueft) { Lager[bis].SeileSeit = 0; Lager[bis].SeileFraglich = false; var weg2 = Berg.Etappe(bis - 1, Heute, false); var (schaeden, fort, stunden, rest) = Berg.PruefeSeile(prueft.Select(x => x.M).ToArray(), bis, Heute, Math.Max(0, Arbeitsstunden - weg2.Stunden - weg2.StundenHinunter)); Lager[bis].SeileFraglich = rest; Ausbessern(prueft, bis, stunden); if (schaeden > 0) Melde("berg.altes_fixseil", 11, bis, new[] { t[0].Nummer }).Mit(("zahl", schaeden)); if (fort) Melde("berg.fixseile_weg", 11, bis); if (schaeden > 0 || fort) Melde("berg.fixseil_ausgebessert", 13, bis, dazu: Nr(t)).Mit(("grund", fort ? "weg" : "schadhaft"), ("zahl", schaeden > 0 ? schaeden : null), ("von_lager", bis - 1)); } break;
            case Tagwerk.Abbauen: Baue(t, a.Nach); break;
        } } finally { _inGruppe = 0; if (a.Nach != a.Von) FehltEiner(los); }
    }
    /// <summary>Seile flicken und neu spannen ist Arbeit, und die kostet Kraft (FIX-15, F16).</summary>
    private void Ausbessern(List<Expeditionsteilnehmer> t, int lager, double stunden)
    {
        if (stunden <= 0) return; foreach (var x in t.Where(x => x.M.Lebt).ToArray()) { K.Arbeite(x.M.Koerper, stunden, Berg.Luft(Lager[lager].Hoehe, Heute, 14), _w, Meldungen); if (!x.M.Lebt) Stirbt(x, Todesgrund.Krankheit, 16, t); }
    }
    /// <summary>Wer oben geschlafen hat, ist morgen oben (SPIELTEST-2, Punkt 14).</summary>
    private void Bleibe(Tagesauftrag a, int bis, List<Expeditionsteilnehmer> da) { if (Uebernachtet && bis == a.Nach && Lager[bis].Steht) foreach (var x in da.Where(x => x.M.Lebt && x.Wo == a.Von)) x.Wo = bis; }
    /// <summary>Ist die Arbeit früh getan und reichen Kraft und Wetter, wird der Tag genutzt: Seile zum nächsten Lager oder eine zweite Last (SPIELTEST-2, Punkt 34).</summary>
    private void Weiter(Tagesauftrag a, int bis, List<Expeditionsteilnehmer> da)
    {
        if (da.Count == 0 || Berg.Wetter(Heute) != Phase.Gut || _schon is not null && !Mehrgemacht || _schon is null && da.Any(x => !KannArbeiten(x))) return;
        if (a.Was == Tagwerk.WegVorbereiten)
        {
            var weg = Berg.Etappe(bis - 1, Heute, false); double zuviel = Lager[bis].Weg - P.Aufbau.Wegtage(weg); if (zuviel <= .05 || bis >= Letztes || Lager[bis + 1].Steht) return;
            var n = Lager[bis + 1]; Lager[bis].Weg = P.Aufbau.Wegtage(weg); n.Weg += Math.Max(0, Math.Min(zuviel, P.Aufbau.Wegtage(Berg.Etappe(bis, Heute, false)) - n.Weg - .05));
        }
        else
        {
            var b = Berg.Etappe(bis - 1, Heute, false); if (b.Stunden + b.StundenHinunter > Arbeitsstunden / 2 || Kg(Fehlt(bis)) <= .5) return; double kg = Nimm(bis - 1, bis, da); Bringe(bis, kg, bis - 1, kg); foreach (var x in da) x.Lasten++;
        }
    }

    /// <summary>
    /// Wer in ein höheres Lager zieht, hat Essen für drei Tage im eigenen Rucksack, höchstens so viel, dass es dort für alle so lange reicht. Sonst essen sie denen dort alles weg und müssen gleich wieder hinunter (EICHEN-C).
    /// ANNAHME: Die paar Kilo stecken in der normalen Last. Aus einem Lager am Berg nehmen sie nur, was dort für die anderen nicht gebraucht wird.
    /// </summary>
    private void Proviant(IReadOnlyList<Expeditionsteilnehmer> t, int von, int bis)
    {
        if (t.Count == 0 || bis > Fest) return; const double tage = 3; double fehlt = Math.Min(t.Count * tage, tage * (t.Count + Da.Count(x => x.Wo == bis && !t.Contains(x))) - Lager[bis].Rationen); if (fehlt <= 0) return;
        double da = von == 0 ? Lager[0].Rationen - 5 * Da.Count() : Lager[von].Rationen - tage * Da.Count(x => x.Wo == von && !t.Contains(x)), nimmt = Math.Clamp(da, 0, fehlt); Lager[von].Rationen -= nimmt; Lager[bis].Rationen += nimmt;
    }
    private static int[] Nr(IEnumerable<Expeditionsteilnehmer> t) => t.Select(x => x.Nummer).ToArray();
    /// <summary>Wer vorne geht, wer führt: Der Gruppenführer kommt nach P176, die Seilschaften aus den Regeln zum Aufteilen. Hier zählt nur, dass ein Führer da ist.</summary>
    private void Verteile(List<Expeditionsteilnehmer> t, Tagesauftrag a) { var b = Berg.Etappe(a.Nach - 1, Heute, false); int f = L.Gruppenfuehrer(t.Select(Jetzt).ToArray(), b.Schwerste, Jetzt(Chef), b.Eis).Nummer; int i = t.FindIndex(x => x.Nummer == f); if (i > 0) (t[0], t[i]) = (t[i], t[0]); }
    /// <summary>Unten nach jeder fünften Last ein Tag Pause, über 6.800 m nach jeder ein Tag dort oben, nach der dritten hintereinander zwei Tage weiter unten. Vorne wechseln sich die Seilschaften jeden Tag ab (P98).</summary>
    private void Muede(IEnumerable<Expeditionsteilnehmer> t, int bis) { foreach (var x in t) if (Hoch(bis) && x.Heute != Tagwerk.WegVorbereiten) { x.ObenHintereinander++; x.Pause = Math.Max(x.Pause, x.ObenHintereinander >= P.Aufbau.ObenHintereinander ? P.Aufbau.PauseOben + 1 : P.Aufbau.ObenDazwischen); } else if (x.Heute == Tagwerk.WegVorbereiten || x.Lasten % P.Aufbau.PauseNach == 0) x.Pause = Math.Max(x.Pause, 1); }

    // ---- Lasten --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer in diesem Gang nicht mehr weiterkonnte.</summary>
    private readonly HashSet<int> _ausgegangen = new();
    /// <summary>Wer seine Last unterwegs liegen lässt oder vor Erschöpfung nicht ankommt, hat die Aufgabe nicht erfüllt. Wen ein Unglück aufhält, dem trägt das keiner nach.</summary>
    private void Verpatzt(IReadOnlyList<Expeditionsteilnehmer> t, int bis)
    {
        foreach (var x in t.Where(x => (_abgelegt.Contains(x.Nummer) || _ausgegangen.Contains(x.Nummer)) && x.M.Lebt && x.Nummer != Leiter)) { Folge(x.Nummer, Leiter, Folgeart.AufgabeVerpatzt); Melde("berg.aufgabe_verpatzt", 16, bis, new[] { x.Nummer, Leiter }, new[] { Ort(bis) }); }
    }
    /// <summary>So viel nehmen sie zusammen mit, höchstens was da ist und oben fehlt.</summary>
    private double Nimm(int von, int bis, List<Expeditionsteilnehmer> t)
    {
        double kann = t.Sum(x => P.Aufbau.Traegt(x.M.Koerper.Koennen(Faehigkeit.Kraft), (HoeheVon(von) + HoeheVon(bis)) / 2)); var u = Uebrig_(von); var f = Fehlt(bis);
        return Math.Min(kann, Kg((Math.Min(u.MaterialKg, f.MaterialKg), Math.Min(u.Rationen, f.Rationen), Math.Min(u.Flaschen, f.Flaschen))) + Kg(Lager[bis].Depot));
    }
    /// <summary>Was ankommt, kommt aus dem Lager darunter: zuerst Essen und Schlafplätze, dann alles andere. Was nicht ankommt, liegt als Depot am Weg.</summary>
    private void Bringe(int bis, double kg, int von, double losgetragen)
    {
        if (losgetragen <= 0) return; var l = Lager[bis]; var u = Lager[von]; double liegt = Kg(l.Depot), depot = Math.Min(liegt, kg); if (depot > 0) { if (Berg.Zelte(l.Feld, Heute) is { } z && z.SchneeCm > VerschneitAbCm && _w.Random() >= P.Lager.Regeln.FindenJeStunde(z.SchneeCm, 5, true, false)) { Melde("berg.depot_weg", 13, bis).Mit(("grund", "zugeschneit"), ("schnee_cm", z.SchneeCm), ("kilo", liegt)); depot = 0; } else Melde("berg.depot_gefunden", 13, bis).Mit(("kilo", depot), ("was", Depotwort(l.Depot))); } if (depot > 0) { double t = depot / liegt; var d = l.Depot; l.MaterialKg += d.MaterialKg * t; l.Rationen += d.Rationen * t; l.Flaschen += d.Flaschen * t; l.Depot = (d.MaterialKg * (1 - t), d.Rationen * (1 - t), d.Flaschen * (1 - t)); } double rest = losgetragen - depot;
        var f = Fehlt(bis); var da = Uebrig_(von); f = (Math.Min(f.MaterialKg, da.MaterialKg), Math.Min(f.Rationen, da.Rationen), Math.Min(f.Flaschen, da.Flaschen)); double ges = Kg(f); if (rest <= 1e-9 || ges <= 1e-9) return; double an = Math.Clamp((kg - depot) / rest, 0, 1), frei = Math.Min(rest, ges); var b = Plan.Bedarf[bis - 1]; double rk = P.Lager.Regeln.RationKg;
        // Zuerst Essen und Schlafplätze für die, die dort wohnen, der Rest im Verhältnis zu dem, was noch weiter hinauf soll
        double r = Math.Min(Math.Min(f.Rationen, Math.Max(0, b.Rationen - l.Rationen)), frei * .4 / rk); frei -= r * rk; double m = Math.Min(Math.Min(f.MaterialKg, Math.Max(0, b.MaterialKg - l.MaterialKg)), frei * .6); frei -= m;
        f = (f.MaterialKg - m, f.Rationen - r, f.Flaschen); ges = Kg(f); double mal = ges <= 1e-9 ? 0 : Math.Min(1, frei / ges); m += f.MaterialKg * mal; r += f.Rationen * mal; double fl = f.Flaschen * mal; u.MaterialKg -= m; u.Rationen -= r; u.Flaschen -= fl;
        l.MaterialKg += m * an; l.Rationen += r * an; l.Flaschen += fl * an; if (an < 1 - 1e-9) { var d = l.Depot; l.Depot = (d.MaterialKg + m * (1 - an), d.Rationen + r * (1 - an), d.Flaschen + fl * (1 - an)); Melde("berg.depot", 13, bis, werte: new[] { Ort(bis) }).Mit(("kilo", (m + r + fl) * (1 - an)), ("was", Depotwort((m, r, fl))), ("grund", "nicht_weiter")); }
    }

    // ---- Wie hoch sie wirklich waren (FIX-13, Fund 5) ---------------------------------------------------------------------------------------------------

    /// <summary>Er ist auf dieser Etappe so weit gekommen, 1 heißt bis zum Ende.</summary>
    private void Erreicht(Expeditionsteilnehmer x, int etappe, double anteil)
    {
        anteil = Math.Clamp(anteil, 0, 1); double a = HoeheVon(etappe), z = HoeheVon(etappe + 1); int f = anteil >= 1 && etappe + 1 <= Letztes ? Lager[etappe + 1].Feld : Berg.FeldAufEtappe(Math.Min(etappe, Letztes), anteil); double h = anteil >= 1 ? z : f >= 0 && Berg.Hoehe(f) is > 0 and var da ? da : a + (z - a) * anteil;
        if (h > x.Hoechstes.Hoehe) x.Hoechstes = (h, f);
    }
    /// <summary>Feld für Feld gegangen: Dann steht im Verlauf, wie hoch jeder kam.</summary>
    internal void Erreicht(Tourverlauf v) { foreach (var x in Leute) foreach (var s in v.Stuecke) if (s.HoechsterPunkt > x.Hoechstes.Hoehe && Array.IndexOf(s.Leute, x.Nummer) >= 0) x.Hoechstes = (s.HoechsterPunkt, s.Felder.Length == 0 ? -1 : s.Abwaerts ? s.Felder[0] : s.Felder[^1]); }
    /// <summary>Die höchste Stelle, an der einer von ihnen wirklich war.</summary>
    public (double Hoehe, int Feld) Hoechstes => Leute.Select(l => l.Hoechstes).Append((Lager[0].Hoehe, Lager[0].Feld)).MaxBy(h => h.Item1);

    // ---- Unterwegs --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Eine Gruppe geht von Lager zu Lager. Es gibt einen Wurf je Etappe und Person (P117), Energie, Kälte und Höhe laufen mit. Gibt, wer ankommt.</summary>
    /// <param name="last">Wie voll der Rucksack ist, 1 ist so viel, wie er hier tragen kann.</param>
    /// <param name="teil">Wie weit sie kommen, 1 ist bis zum nächsten Lager. Am Weg arbeitet man nur, solange die Kraft reicht.</param>
    /// <param name="zurueck">Gehen sie am selben Tag wieder hinunter?</param>
    private List<Expeditionsteilnehmer> Gang(List<Expeditionsteilnehmer> t, int von, int bis, double last, bool zurueck, double teil = 1, bool legtAb = false)
    {
        _abgelegt.Clear(); _ausgegangen.Clear(); _angekommen = null; if (_schon is { } genau) { return t.Where(x => genau.Contains(x.Nummer) && x.M.Lebt).ToList(); }
        var oben = new List<Expeditionsteilnehmer>(t); _inGruppe = t.Count; double uhr = Aufbruch(t, von, bis, last, teil), rest = 0; for (int i = von; i < bis; i++) rest += Berg.Etappe(i, Heute, false).Stunden * oben.Max(Tempo) * (1 + .34 * last) * teil;
        for (int i = von; i < bis && oben.Count > 0; i++)
        {
            var b = Berg.Etappe(i, Heute, false); double h = b.Auf(oben.Max(Tempo)) * (1 + .34 * last) * teil;
            int mit = oben.Count(MitFlasche); bool welche = MitLuft(i, i + 1, mit) && (HoeheVon(i) > Basislager.FlascheAb || oben.Any(x => x.Heute != Tagwerk.LastenTragen) || oben.Any(x => MitFlasche(x) && !Schafft(x, i, i + 1, last, zurueck, false))); if (welche) Lager[i].Flaschen = Math.Max(0, Lager[i].Flaschen - mit * h * Sauerstoff.JeStundeGehen / Sauerstoff.Voll);       // hoch oben gehen sie mit Flasche, wenn genug da sind
            foreach (var x in oben.ToArray())
            {
                bool luft = welche && MitFlasche(x); if (luft) { x.M.Koerper.Sauerstoff.Lade(); x.M.Koerper.Flasche = true; }
                // Wer am beschädigten Seil vorbei ohne Seil geht, braucht länger und hängt an nichts (F32)
                var bx = Wahl(i + 1, x) == Seilwahl.OhneSeil ? Berg.OhneSeil(i, Heute, false) : b;
                NutzeAb(x, bx, oben, x.Heute == Tagwerk.WegVorbereiten); double eigen = h * Eigen(x, oben) * (bx == b ? 1 : Math.Max(1, bx.Stunden / Math.Max(.1, b.Stunden))), ab = !legtAb || last <= OhneLast ? 1 : _abgelegt.Contains(x.Nummer) ? 0 : LegtAb(x, i, eigen, rest, last, uhr, bx, luft);
                if (ab > 0) Geht(x, i, i + 1, eigen * ab, uhr, last, bx); if (ab < 1) { _abgelegt.Add(x.Nummer); if (x.M.Lebt) Geht(x, i, i + 1, eigen * (1 - ab) * (1 + .34 * OhneLast) / (1 + .34 * last), uhr + eigen * ab, OhneLast, bx); } if (luft) { x.M.Koerper.Flasche = false; x.M.Koerper.Sauerstoff.Ablegen(0); }
                if (zurueck && x.M.Lebt) Geht(x, i + 1, i, bx.Ab(Tempo(x)) * teil, uhr + h, 0, bx, true);
                if (Trifft(x, bx, i, uhr + h / 2, oben, teil, zurueck ? Richtung.HinUndHer : Richtung.Hinauf, 1 + .34 * last)) { Erreicht(x, i, .5 * teil); oben.Remove(x); if (x.M.Lebt) x.Wo = i; }
                else if (teil >= 1) Erreicht(x, i, 1); if (oben.Contains(x) && x.M.Koerper.Energie <= 5) { oben.Remove(x); x.Wo = i; _ausgegangen.Add(x.Nummer); Melde("berg.erschoepft", uhr + h, i, new[] { x.Nummer }).Mit(("stunden", Math.Max(1, (int)Math.Round(h)))); }
            }
            // Ein Schaden, den man sehen kann, fällt auf, wenn einer daran hinaufgeht, auch wenn er nicht danach sucht. Dann werden diese Seile geprüft (FIX-13, Fund 69)
            if (teil >= 1 && oben.Count > 0 && i + 1 <= Letztes && Lager[i + 1] is { Steht: true, SeileFraglich: false } && Berg.SiehtSchaden(oben.Select(x => x.M).ToArray(), i + 1, Heute)) { Lager[i + 1].SeileFraglich = true; SeilschadenGesehen(i + 1, oben); }
            uhr += h; rest -= h; Berg.Tritt(i, teil, Heute, uhr);
        }
        _inGruppe = 0; _angekommen = uhr; return oben;
    }
    private IReadOnlyList<int>? _schon; private double? _angekommen;
    /// <summary>Wann sie angekommen sind, für die Meldung. Feld für Feld gerechnet steht es dort genau.</summary>
    private double An(double sonst) => _angekommen is { } a ? Math.Min(21, Math.Round(a * 2) / 2) : sonst;
    /// <summary>Gehen sie hier mit Flasche? Über 7.500 m, wenn der Plan es vorsieht und welche da sind.</summary>
    private bool MitLuft(int von, int bis, int leute) => Plan.Flaschen && leute > 0 && HoeheVon(bis) > Basislager.FlascheAb && Lager[Math.Min(von, Letztes)].Flaschen - FuerKranke(Math.Min(von, Letztes), Array.Empty<Expeditionsteilnehmer>()) >= 2 * leute;
    /// <summary>Wievielmal so lange er braucht wie ein gewöhnlicher Kletterer.</summary>
    private static double Tempo(Expeditionsteilnehmer x) { double v = x.M.Koerper.Koennen(Faehigkeit.Ausdauer); return 400 / (150 + 50 * Math.Max(1, v)) * Math.Min(3, x.M.Koerper.Gehen.Zeit); }
    /// <summary>Da sind sie, wenn der Langsamste da ist. ANNAHME: Schnellere gehen ihr eigenes Tempo und warten zwischendurch, das Warten kostet keine Kraft.</summary>
    private static double Eigen(Expeditionsteilnehmer x, IReadOnlyList<Expeditionsteilnehmer> t) => Math.Min(1, Tempo(x) / t.Where(o => o.M.Lebt).Select(Tempo).DefaultIfEmpty(1).Max());
    /// <param name="eigeneSpur">Hier sind sie heute schon gegangen, die Spur ist also da.</param>
    private void Geht(Expeditionsteilnehmer x, int von, int bis, double stunden, double uhr, double last, Etappenblick b, bool eigeneSpur = false)
    {
        x.Unterwegs += stunden; NimmtSchmerztablette(x, von, uhr); double a = HoeheVon(von), z = HoeheVon(bis); var s = new Stueck { Kletterer = x.Nummer, Tag = Heute, Uhr = uhr % 24, Stunden = stunden, FeldVon = Lager[Math.Min(von, Letztes)].Feld, FeldBis = Lager[Math.Min(bis, Letztes)].Feld, HoeheVon = a, HoeheBis = z, Art = Stueckart.Gehen, Schnee = Schneestufe.Knoecheltief, FertigeSpur = true, LastAnteil = b.Schnell ? Math.Min(last, SchnellLast) : last, Gangart = b.Schnell ? Gangart.Schnell : Gangart.Normal };
        double steil = z > a ? b.Steil : 0; var luft = Berg.Luft((a + z) / 2, Heute, uhr % 24); foreach (var teil in Teile(s with { Stunden = stunden * (1 - steil) }, z > a ? b.SchneeHin : b.SchneeHer, eigeneSpur)) if (x.M.Lebt) K.Bewege(x.M.Koerper, teil, luft, _w, Meldungen, true); if (steil > 0 && x.M.Lebt) K.Bewege(x.M.Koerper, s with { Stunden = stunden * steil, AmFixseil = true, Wert = (int)b.Schwerste }, luft, _w, Meldungen, true);
        if (!x.M.Lebt) return; Berg.Gegangen(x.M, von, bis, Heute); if (bis > von && Berg.Verliert(x.M, b, Heute, _w) is { } weg) Melde("berg.teil_verloren", uhr % 24, Math.Min(bis, Letztes), new[] { x.Nummer }, new object[] { weg });
        // Bei schönem Wetter blendet der Schnee. ANNAHME: Tag ist von 6 bis 18 Uhr, und oberhalb des Basislagers liegt Schnee
        Kleinkram.Blendet(K, x.M.Koerper, Berg.Wetter(Heute) == Phase.Gut, true, Math.Max(0, Math.Min(uhr % 24 + stunden, 18) - Math.Max(uhr % 24, 6)), _w, Meldungen); if (bis == 0) x.M.Koerper.HandschuhWeg = x.M.Koerper.BrilleWeg = false;       // im Basislager gibt es Ersatz
    }
    /// <summary>Wie viele zusammen gehen und sich beim Spuren ablösen. Ohne Angabe eine Seilschaft vorn, wie im Plan.</summary>
    private int _inGruppe; private int Spurende => _inGruppe > 0 ? _inGruppe : Math.Clamp(Da.Count(), 1, P.Aufbau.Vorne);
    /// <summary>
    /// Gehen kostet so viel wie auf der einzelnen Tour (EICHEN-N Punkt 5): auf festem Boden nach dem Boden, im Schnee nach der Tiefe, in einer Spur weniger, und ohne Spur je nachdem, als Wievielter man geht. Vorn wechseln sie sich ab, jeder geht gleich lange an jedem Platz.
    /// </summary>
    private IEnumerable<Stueck> Teile(Stueck s, Schneeteil[]? schnee, bool eigeneSpur)
    {
        if (schnee is null) { yield return s; yield break; }
        foreach (var t in schnee)
        {
            var q = s with { Schnee = t.Tief, Boden = t.Boden, FertigeSpur = t.Spur || eigeneSpur, Stunden = s.Stunden * t.Anteil }; if (t.Tief == Schneestufe.Keiner || q.FertigeSpur) { yield return q; continue; }
            int n = Spurende; for (int p = 1; p <= Math.Min(4, n); p++) yield return q with { Art = Stueckart.Spuren, PlatzInReihe = p, Stunden = q.Stunden * (p < 4 ? 1.0 / n : (n - 3.0) / n) };
        }
    }
    private const double SturmPunkte = 1.5;       // wie im Konzept beim Klettern im Sturm
    private const double RutschTot = .8;          // ANNAHME: wie beim Sturz vom Firngrat, unten hält oft nichts mehr
    private enum Richtung : byte { HinUndHer, Hinauf, Hinunter }
    /// <summary>
    /// Was ihm auf diesem Weg droht. Steine, Eis und Lawinen treffen jeden gleich, der gleich lange darunter ist. Stürzen kann jeder verschieden oft: Es zählt, was ihm gegenüber einem ausgeruhten Kletterer fehlt, also Müdigkeit, Höhe, Kälte und Dunkelheit, und wo keine Seile hängen, auch sein Können (EICHEN-C).
    /// </summary>
    private (double Chance, double Tot, double[] Teile)? Droht(Expeditionsteilnehmer x, Etappenblick b, double uhr, double mal, Richtung weg, double blick, double traegt = 1)
    {
        if (b.Hin is not { } hin || b.Her is not { } her) { var an = new double[6]; double ganz = b.Anteile?.Sum() ?? 0; if (ganz > 0) for (int i = 0; i < 6; i++) an[i] = b.Chance * mal * b.Anteile![i] / ganz; else an[(int)b.Ursache] = b.Chance * mal; return (b.Chance * mal, b.Tot, an); }
        var teile = new double[6]; double tot = 0, summe = 0; var k = x.M.Koerper; double kalt = k.Wie(Zustandsart.Unterkuehlung) switch { Stufe.Keine => 0, Stufe.Leicht => .5, _ => 1.5 }, dunkel = uhr % 24 is < 5 or > 19 ? .5 : 0; if (x.Heute == Tagwerk.Gipfelgang && Berg.ObenSturm(Heute, uhr)) dunkel += SturmPunkte * 2 / Berg.MerktStunden(blick);          // wer den Umschwung früh merkt, ist weiter unten, wenn er kommt
        foreach (var (w, an) in new[] { (hin, weg != Richtung.Hinunter), (her, weg != Richtung.Hinauf) }) if (an)
        {
            double fehlt = k.Stellenabzug(HoeheVon(x.Wo)) - w.Abzug + kalt + dunkel, hier = 0; fehlt = b.Seile ? fehlt / 2 : fehlt + w.Koennen - k.Koennen(b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels);
            if (w.Rutscht is { } rutscht) { double c = Math.Min(.5, mal * Berg.Augen(Gefahrensorte.Sturz, blick) * rutscht(k.Stellenabzug(HoeheVon(x.Wo)) - w.HangAbzug + kalt + dunkel + w.Koennen - k.Koennen(Faehigkeit.Eis))); teile[0] += c; hier += c; tot += c * RutschTot - c * w.Tot; }
            // Spalte (4) und Blitz (5) hängen nicht daran, die Spalte hat ihr eigenes Erkennen
            for (int i = 0; i < 6; i++) { double c = Math.Min(.9, w.Droht[i] * mal * (w == hin && i is > 0 and < 4 ? traegt : 1) * (i < 4 ? Berg.Augen((Gefahrensorte)i, blick) : i == 4 ? Berg.SpalteBlick(blick) : 1) * (i == 0 ? w.Sturz(fehlt) : 1)); teile[i] += c; hier += c; } summe += hier; tot += hier * w.Tot;
        }
        // Am festen Seil hängt jeder mit seinem Gewicht: Ist ein Stück angeschlagen, kann es reißen (P99, fehlte auf der Expedition, EICHEN-F)
        if (b.Riss > 0) { double c = b.Riss * mal * (weg == Richtung.HinUndHer ? 2 : 1); teile[0] += c; summe += c; tot += c * b.RissTot; }
        double heil = 1; foreach (double c in teile) heil *= 1 - Math.Min(1, c);
        return (1 - heil, summe <= 0 ? .5 : tot / summe, teile);
    }
    /// <summary>
    /// Lawinen und Eisabbrüche kommen für alle, die an diesem Tag auf derselben Etappe sind, oft als derselbe Abgang: So oft trifft ein Abgang mehrere auf einmal, wie 2014 im Khumbu-Eisbruch. Wie oft es jeden Einzelnen trifft, ändert sich dadurch nicht (EICHEN-F).
    /// ANNAHME: Beim Eis ist es in 7 von 10 Fällen für einen derselbe Abgang wie für die anderen, sonst sein eigener, denn ein Abbruch trifft nur eine Bahn und nicht alle sind zur selben Stunde darunter. Wen es erwischt, mit dem erwischt es jeden Begleiter in etwa der Hälfte der Fälle.
    /// Bei Lawinen hängt es an der Stufe, je größer, desto mehr stehen darin (LAWINEN L5 Punkt 9).
    /// </summary>
    private const double GemeinsamerAbgang = .7;
    private readonly Dictionary<(int Tag, int Etappe, int Mal, bool Schnee), double> _abgaenge = new();
    /// <summary>Zum wievielten Mal er heute über diese Etappe geht. Wer beim ersten Mal durchkam, ist beim zweiten nicht sicher, also hat jeder Gang seinen eigenen Abgang (EICHEN-G).</summary>
    private readonly Dictionary<(int Tag, int Etappe, int Wer), int> _gaenge = new();
    /// <summary>Was ihn erwischt, null, wenn er durchkommt.</summary>
    private Unfallursache? Erwischt(int wer, double chance, double[] teile, int etappe, Lawinenstufe stufe)
    {
        double eis = Math.Min(1, teile[(int)Unfallursache.Eisschlag]), lawine = Math.Min(1, teile[(int)Unfallursache.Lawine]), masse = Math.Min(chance, 1 - (1 - eis) * (1 - lawine));
        int mal = _gaenge.GetValueOrDefault((TagNr, etappe, wer)); _gaenge[(TagNr, etappe, wer)] = mal + 1;
        if (lawine > 0 && Gemeinsam(true, Math.Sqrt(Berg.Begleiter(stufe))) < lawine) return Unfallursache.Lawine;
        if (eis > 0 && Gemeinsam(false, GemeinsamerAbgang) < eis) return Unfallursache.Eisschlag;
        // Beide müssen es im selben Abgang gewesen sein, deshalb die Wurzel
        double Gemeinsam(bool schnee, double oft)
        {
            if (_w.Random() >= oft) return _w.Random(); if (!_abgaenge.TryGetValue((TagNr, etappe, mal, schnee), out double u)) _abgaenge[(TagNr, etappe, mal, schnee)] = u = _w.Random(); return u;
        }
        if (masse >= 1 || _w.Random() >= (chance - masse) / (1 - masse)) return null;
        double y = _w.Random() * (teile.Sum() - teile[(int)Unfallursache.Eisschlag] - teile[(int)Unfallursache.Lawine]);
        for (int i = 0; i < 6; i++) if ((Unfallursache)i is not (Unfallursache.Eisschlag or Unfallursache.Lawine) && (y -= teile[i]) < 0) return (Unfallursache)i;
        return Unfallursache.Sturz;
    }
    /// <summary>Die beste Risikoeinschätzung unter denen, die leben. Er sagt an, wo es gefährlich ist (EICHEN-E).</summary>
    private static double Blick(IEnumerable<Expeditionsteilnehmer> wer) => wer.Where(o => o.M.Lebt).Select(o => o.M.Koerper.Koennen(Faehigkeit.Risiko)).DefaultIfEmpty(5).Max();

    /// <summary>Erwischt es ihn auf dieser Etappe?</summary>
    /// <param name="traegt">Wie viel länger er mit seiner Last hinauf braucht. So viel länger ist er unter Steinen, Lawinen und Eis, wer die oberen Lager beliefert also am längsten (EICHEN-J Punkt 2).</param>
    private bool Trifft(Expeditionsteilnehmer x, Etappenblick b, int etappe, double uhr, IReadOnlyList<Expeditionsteilnehmer> dabei, double mal = 1, Richtung weg = Richtung.HinUndHer, double traegt = 1)
    {
        // Unterwegs erfroren oder an einer Krankheit gestorben
        if (!x.M.Lebt) { Stirbt(x, Todesgrund.Krankheit, uhr, dabei); return true; }
        if (Droht(x, b, uhr, mal, weg, Blick(dabei.Where(o => o.M.Lebt).Append(x)), traegt) is not { } gefahr || Erwischt(x.Nummer, gefahr.Chance, gefahr.Teile, etappe, b.Lawinenstufe) is not { } woran) return false; x.Unfallort = etappe; if (woran == Unfallursache.Lawine) MerkeLawine(x, b, etappe, uhr, dabei); if (woran is Unfallursache.Sturz or Unfallursache.Steinschlag or Unfallursache.Eisschlag && x.M.Geher.Ausstattung[Teil.Helm] is { } helm && _w.Random() < .1) Abnutzung.Leidet(helm); bool tot = _w.Random() < gefahr.Tot; K.Verunglueckt(x.M.Koerper, new Unfall(woran, tot ? Unfallfolge.Tot : Unfallfolge.Schwer, woran == Unfallursache.Sturz ? 20 : 0, false), _w, Meldungen, true);
        if (!x.M.Lebt) { Stirbt(x, woran == Unfallursache.Sturz ? Todesgrund.Fehler : Todesgrund.Route, uhr, dabei); return true; }
        MerkeBahn(x, woran, dabei); var art = x.M.Koerper.Leiden.Where(l => Koerperregeln.IstVerletzung(l.Art)).MaxBy(l => l.Stufe); Melde("berg.verletzt_schwer", uhr, x.Wo, new[] { x.Nummer }, new object[] { Koerpertexte.Schluessel(art?.Art ?? Zustandsart.Prellung) }).Mit(("unfall", woran), ("stufe", art?.Stufe), ("kann", x.M.Koerper.Gehen.Kann), ("meter", woran == Unfallursache.Sturz ? 20 : null));
        foreach (var o in dabei) if (o != x && o.M.Lebt) G.Erlebt(o.M.Koerper, o.M.Gemuet, o.M.Wesen, Erlebnis.AndererSchwerVerletzt, Uhr(uhr), _w, naehe: o.M.Naehe(x.Nummer), sicher: true, dringend: true); SchwererTag(Tourlage.VerletztOderTot, dabei);
        return true;
    }
    private readonly Dictionary<int, (double Uhr, Lawinenstufe Stufe, int Vorn, List<int> Erfasst, HashSet<int> Dabei)> _lawinen = new();
    /// <summary>
    /// Eine Lawine auf einer Etappe, die der Spieler nicht mitgeht. Auch von ihr erzählt der Bericht, wen sie erfasste und wer vorn ging (FIX-13, Nachtrag).
    /// ANNAHME: Vorn geht im Trupp, wer im Eis am besten ist. So gehen auch die Seilschaften, die Feld für Feld gerechnet werden.
    /// </summary>
    private void MerkeLawine(Expeditionsteilnehmer x, Etappenblick b, int etappe, double uhr, IReadOnlyList<Expeditionsteilnehmer> dabei)
    {
        if (etappe >= 1 && etappe <= Letztes) Lager[etappe].SeileFraglich = true; var alle = dabei.Append(x).Distinct().ToArray();
        if (!_lawinen.TryGetValue(etappe, out var l)) _lawinen[etappe] = l = (uhr, b.Lawinenstufe, alle.OrderByDescending(o => o.M.Koerper.Koennen(Faehigkeit.Eis)).ThenBy(o => o.Nummer).First().Nummer, new(), new()); if (!l.Erfasst.Contains(x.Nummer)) l.Erfasst.Add(x.Nummer); l.Dabei.UnionWith(alle.Select(o => o.Nummer));
    }
    /// <summary>Die Lawinen dieses Tags, und danach sind sie vergessen.</summary>
    internal IReadOnlyList<Tourlawine> HoleLawinen(DateOnly tag)
    {
        var r = _lawinen.OrderBy(l => l.Key).Select(l => new Tourlawine(tag, l.Value.Uhr % 24, new Lawinenhergang(l.Value.Stufe, 0, Lager[Math.Min(l.Key, Letztes)].Feld, l.Value.Vorn, -1, l.Value.Erfasst.ToArray(), l.Value.Dabei.Except(l.Value.Erfasst).Order().ToArray(), Abstand.MitAbstand, false), Array.Empty<int>())).ToArray(); _lawinen.Clear(); return r;
    }
    /// <summary>Hat es keiner gesehen, der davon erzählen kann, weiß es niemand, bis sie ihn suchen.</summary>
    private void Stirbt(Expeditionsteilnehmer x, Todesgrund grund, double uhr, IReadOnlyList<Expeditionsteilnehmer> dabei) { if (x.TotBekannt || _stumm.Contains(x.Nummer)) return; if (!Zeuge(x, dabei)) _stumm.Add(x.Nummer); else Tot(x, grund, uhr, dabei); }
    /// <summary>Am Abend: Wer heute starb, ohne dass es jemand gemeldet hat, wird vermisst oder steht jetzt als tot da. So geht kein Tod verloren.</summary>
    private void OhneMeldung() { foreach (var x in Leute) if (!x.M.Lebt && !x.TotBekannt && x.Vermisst is null) if (_stumm.Contains(x.Nummer)) x.Vermisst = Fehlt(x, Math.Clamp(x.Wo, 0, Letztes)); else Tot(x, Todesgrund.Krankheit, 20, Array.Empty<Expeditionsteilnehmer>()); }
    /// <summary>Feld für Feld gerechnet: Wer dabei gestorben ist, dessen Tod kennt das Team jetzt. Der Schreck derer, die dabei waren, ist dort schon gerechnet.</summary>
    /// <param name="mit">Alle, die auf dieser Etappe waren.</param>
    internal void StarbAufDerEtappe(IReadOnlySet<int> mit, IReadOnlyList<Tourvorfall>? vorfaelle = null)
    {
        _feldFuerFeld = mit;
        foreach (var v in (vorfaelle ?? Array.Empty<Tourvorfall>()).Where(v => v.Art == Vorfallart.Tot)) if (Leute.FirstOrDefault(l => l.Nummer == v.Kletterer) is { } tot) tot.Tod = v;
        foreach (var x in Leute.Where(x => mit.Contains(x.Nummer) && !x.M.Lebt && !x.TotBekannt && x.Vermisst is null).ToArray())
        {
            x.TotBekannt = true; var u = x.M.Koerper.Ursache; MerkeBahn(x, AmOrt(u), Da.Where(o => mit.Contains(o.Nummer))); _tote.Add((x.Nummer, u == Todesursache.Sturz ? Todesgrund.Fehler : u is Todesursache.Steinschlag or Todesursache.Eisschlag or Todesursache.Lawine ? Todesgrund.Route : Todesgrund.Krankheit));
            foreach (var o in Da) if (!mit.Contains(o.Nummer)) G.Erlebt(o.M.Koerper, o.M.Gemuet, o.M.Wesen, Erlebnis.TodGehoert, Uhr(20), _w, naehe: o.M.Naehe(x.Nummer), sicher: true);
        }
    }
    private void Tot(Expeditionsteilnehmer x, Todesgrund grund, double uhr, IReadOnlyList<Expeditionsteilnehmer> dabei)
    {
        MerkeBahn(x, AmOrt(x.M.Koerper.Ursache), dabei);
        x.TotBekannt = true;
        // Wer unterwegs verunglückt, starb nicht im Lager. ANNAHME: Die grobe Rechnung kennt nur die Etappe, genannt wird ihre Mitte (WM-FUNDE, S F42)
        int dort = grund != Todesgrund.Krankheit && x.Unfallort is { } unterwegs ? Berg.MitteDerEtappe(unterwegs) : -1; x.Tod ??= new(x.Nummer, Vorfallart.Tot, dort >= 0 ? dort : x.Wo >= 0 && x.Wo < Lager.Count ? Lager[x.Wo].Feld : -1, Heute, uhr, x.M.Koerper.Ursache);
        Melde("berg.tot", uhr, x.Wo, new[] { x.Nummer }, new object[] { Koerpertexte.Schluessel(x.M.Koerper.Ursache) }).Mit(("sofort", grund != Todesgrund.Krankheit), ("jemand_dabei", dabei.Any(o => o != x && o.M.Lebt))); _tote.Add((x.Nummer, grund)); if (grund == Todesgrund.Krankheit) RatWarRichtig(x);
        foreach (var o in Da) if (o != x) G.Erlebt(o.M.Koerper, o.M.Gemuet, o.M.Wesen, dabei.Contains(o) ? Erlebnis.TodDaneben : Erlebnis.TodGehoert, Uhr(uhr), _w, naehe: o.M.Naehe(x.Nummer), sicher: true, dringend: dabei.Contains(o)); SchwererTag(Tourlage.VerletztOderTot, Da);
    }
    private void Hinunter(List<Expeditionsteilnehmer> t, int bis)
    {
        int los = t[0].Wo; if (_schon is { } genau) { foreach (var x in t) if (genau.Contains(x.Nummer) && x.M.Lebt) x.Wo = bis; ZeltMitHinunter(t, los); NachRunde(t); return; }
        var begleitet = t.Count > 1 && t.FirstOrDefault(x => x.M.Koerper.Hoehenkrankheit >= 46 || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel) is { } k ? k : null; if (begleitet is not null) { var mit = t.First(x => x != begleitet); Melde("berg.wird_begleitet", 8, t[0].Wo, new[] { mit.Nummer, begleitet.Nummer }).Mit(("grund", begleitet.M.Koerper.Hoehenkrankheit >= 46 ? "krank" : "unfall"), ("kann", begleitet.M.Koerper.Gehen.Kann), ("zu_lager", bis)); Hilft(mit, begleitet); }
        _inGruppe = t.Count; double langsam = begleitet is null ? 1 : Math.Max(1, Tempo(begleitet) / t.Max(Tempo)); int von = t[0].Wo; double uhr = von > bis ? Aufbruch(t, von, bis) : 7; foreach (var x in t) NimmtFlasche(x, von);
        for (int i = von; i > bis; i--)
        {
            var b = Berg.Etappe(i - 1, Heute, false); double h = b.Ab(t.Where(x => x.M.Lebt).Select(Tempo).DefaultIfEmpty(1).Max()) * langsam; if (uhr + h > 19 && i < von) break;      // weiter kommen sie heute nicht
            // Ein Lager weiter unten bleiben sie über Nacht, wenn einer sonst zusammenbräche. Nur ernst Kranke müssen weiter
            if (i < von && (Lager[i].Steht && Lager[i].Rationen >= t.Count || i > Fest && Lager[von].Rationen >= t.Count) && t.All(x => x.M.Koerper.Hoehenkrankheit < 72 && !Koerperregeln.HatOedem(x.M.Koerper)) && t.Any(x => x.M.Lebt && x.M.Koerper.Energie - Kraft(x, i, i - 1, h * Eigen(x, t), .2, b) < Basislager.BleibtUebrig / 2)) break;
            foreach (var x in t.Where(x => x.M.Lebt).ToArray()) { NutzeAb(x, b, t, false); Geht(x, i, i - 1, h * Eigen(x, t), uhr, .2, b); x.Wo = i - 1; Trifft(x, b, i - 1, uhr + h / 2, t, b.Her is null ? .4 : 1, Richtung.Hinunter); } uhr += h; Berg.Tritt(i - 1, 1, Heute, uhr); if (!t.Any(Geht)) break;
        }
        _inGruppe = 0;
        foreach (var x in t) LegtFlaschenAb(x); ZeltMitHinunter(t, los);
        NachRunde(t);
    }

    /// <summary>Wer von einer Runde zum Anpassen zurück ist, ruht unten (P173).</summary>
    private void NachRunde(List<Expeditionsteilnehmer> t)
    {
        foreach (var x in t.Where(x => x.M.Lebt && x.RundeZiel > 0)) { if (x.Wo == 0) { if (x.RundeNaechte >= P.Hoehe.Als(x.RundeZiel - 1, HoeheVon(x.RundeZiel), x.Runden).Naechte && x.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh) { x.Pause = Math.Max(x.Pause, P.Hoehe.Als(x.RundeZiel - 1, HoeheVon(x.RundeZiel), x.Runden).UntenTage); x.Runden++; Melde("berg.angepasst", 18, 0, new[] { x.Nummer }); } x.RundeZiel = -1; x.RundeNaechte = 0; } }
    }

    private const double LangerTag = 18;

    // ---- Gipfeltag (P177) -----------------------------------------------------------------------------------------------------------------------------------

    private void Gipfelgang(List<Expeditionsteilnehmer> t)
    {
        if (Angriff is not { } an) return;
        // Wer ohne Flasche geht, ist viel langsamer. Sind es zwei oder mehr von jeder Art, gehen sie am selben Tag in zwei Seilschaften, jede mit ihrer eigenen Zeit und ihrer eigenen Entscheidung (EICHEN-P Punkt 2)
        if (_schon is null && Plan.Ohne.Count > 0 && t.Where(OhneLuft).ToList() is { Count: >= 2 } ohne && t.Where(x => !OhneLuft(x)).ToList() is { Count: >= 2 } mitLuft)
        {
            int vorher = an.ObenGewartet; bool eben = an.Geschafft; var fertig = new List<Expeditionsteilnehmer>(); int wartet = 0, gewartet = vorher; var grund = Umkehrgrund.Keiner;
            foreach (var seil in new[] { ohne, mitLuft }) { var alle = seil.ToArray(); (an.Zurueck, an.ObenGewartet) = (false, vorher); Gipfelgang(seil); eben |= an.Geschafft; gewartet = Math.Max(gewartet, an.ObenGewartet); if (an.Zurueck) { fertig.AddRange(alle); if (!an.Geschafft) grund = an.Grund; } else wartet++; an.Geschafft = false; if (Angriff is null) return; }
            (an.Geschafft, an.ObenGewartet, an.Zurueck, an.Grund) = (eben, gewartet, wartet == 0, eben ? Umkehrgrund.Keiner : grund);
            // Eine Seilschaft wartet oben noch, die andere ist fertig und geht ohne sie hinunter
            if (wartet == 1) { foreach (var x in fertig.Where(x => x.Da && !x.WarOben)) SteigtAus(x); an.Leute = an.Leute.Where(n => fertig.All(x => x.Nummer != n)).ToArray(); } return;
        }
        if (_schon is { } genau)
        {
            var war = t.Where(x => genau.Contains(x.Nummer)).ToArray(); foreach (var x in war) { x.WarOben = true; Erreicht(x, Letztes, 1); } if (war.Length > 0) { Gipfel.Add((Heute, Nr(war))); Geschafft(war); } an.Zurueck = true; an.Geschafft = war.Length > 0; return;
        }
        double vorrat = Lager[Letztes].Flaschen - FuerKranke(Letztes, t); var nimmt = t.Where(MitFlasche).ToArray(); bool luft = nimmt.Length > 0 && vorrat >= nimmt.Length; var b = Berg.Etappe(Letztes, Heute, luft && nimmt.Length == t.Count);          // am selben Seil gibt der ohne Flasche das Tempo vor
        double je = 0; if (luft) { je = Math.Min(2, Math.Floor(vorrat / nimmt.Length)); foreach (var x in nimmt) { for (int i = 0; i < je; i++) x.M.Koerper.Sauerstoff.Lade(); x.M.Koerper.Flasche = true; } Lager[Letztes].Flaschen -= je * nimmt.Length; }
        var chef = Jetzt(Chef); var pers = t.Select(Jetzt).ToArray(); _inGruppe = t.Count;
        // Wer es sich zutraut, geht den Gipfeltag schnell und in einem Zug (Punkt 21)
        if (SchnellerZug(t, b, luft && nimmt.Length == t.Count) is { } eilig) { b = eilig; SchnelleZuege++; }
        var f = L.Gruppenfuehrer(pers, b.Schwerste, chef, b.Eis); var fuehrer = Von(f.Nummer); double hinauf = b.Auf(t.Max(Tempo)), hinunter = b.Ab(t.Max(Tempo));
        double umkehr = L.Umkehrzeit(f.Nummer == Leiter ? f : chef, 18.5, hinunter) + an.Umkehrversatz;
        // Losgegangen wird so früh, dass man vor der Umkehrzeit oben sein kann: Bei langem Abstieg heißt das am Abend davor (EICHEN-D)
        // Wie lange es hinauf dauert, schätzt der Leiter, und er irrt sich dabei so weit wie bei den Tagen (P68). Sonst käme nie jemand später an als ausgemacht (EICHEN-N Punkt 5)
        double gedacht = hinauf * (an.Irrt ?? P.Lager.Irrtum(Chef.M.Koerper.Koennen(Faehigkeit.Fuehrung), _w.Uniform(-1, 1)));
        double los = L.Aufbruch(f, gedacht, b.Gefroren * t.Max(Tempo), Math.Min(L.Ankunft, umkehr)) ?? (umkehr < L.Ankunft ? L.Frueheste : 0); if (an.Los is { } zugesagt) los = Verschoben(an.Leute.Length == t.Count ? zugesagt : los, an.Versatz, umkehr); double oben = los + hinauf; bool freund = f.Sympathie(chef) >= Leiterregeln.FreundAb;          // sein Wort gab er, als sie die Zeit ausmachten
        Melde("berg.umkehrzeit_ausgemacht", Math.Max(0, los), Letztes, werte: new object[] { umkehr }, dazu: Nr(t)).Mit(("los_uhr", ((los % 24) + 24) % 24), ("stunden", Math.Max(1, (int)Math.Round(gedacht))));
        void Schluss(bool geschafft, Umkehrgrund grund = Umkehrgrund.Keiner) { foreach (var x in t) LegtFlaschenAb(x); an.Zurueck = true; an.Geschafft = geschafft; an.Grund = grund;
            // Ein Ziel, das nicht geklappt hat, kostet bei jedem Versuch Verfassung, wie auf der Bergtour (P54, P225)
            if (!geschafft) foreach (var x in t.Where(x => x.M.Lebt && !x.WarOben)) G.Erlebt(x.M.Koerper, x.M.Gemuet, x.M.Wesen, Erlebnis.ZielNichtGeschafft, Uhr(18), _w, (int)x.M.Ziel, sicher: true); }
        Umkehrgrund Warum(double rest) => t.Any(x => !x.M.Lebt || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel) ? Umkehrgrund.Unfall : t.Any(x => x.M.Koerper.Energie < 1.2 * Kosten(x, rest, hinunter, b)) ? Umkehrgrund.Kraft : Umkehrgrund.Verhaeltnisse;
        var schonUnten = new List<Expeditionsteilnehmer>(); Expeditionsteilnehmer? ueberzogen = null;        // wer anders entschied, und wer alle über die Zeit mitnahm
        void Um(double uhr, Umkehrgrund grund) { _amWetter |= grund == Umkehrgrund.Wetter; hinunter *= Berg.ObenSturm(Heute, uhr) ? 1 + 1 / Berg.MerktStunden(Blick(t)) : 1; Melde("berg.umkehr", uhr, Letztes, werte: new[] { Ort(Letztes + 1) }, dazu: Nr(t)).Mit(("grund", grund), ("gipfeltag", true)); foreach (var x in t.Where(x => x.M.Lebt).ToArray()) VomGipfel(x, b, hinunter * .6, uhr, t, b.Her is null ? .2 : .5); Schluss(false, grund); }
        foreach (var x in t) NutzeAb(x, b, t, true); SchwererTag(Tourlage.WeiterOderUmkehren, t);
        // Mal hat man einen guten Tag, mal einen schlechten. Und an der Flasche geht manchmal das Gerät kaputt, wie unterwegs auch (P98)
        var form = t.ToDictionary(x => x.Nummer, _ => _w.Gauss(0, P.Aufbau.Gipfeltag.Tagesform)); var kaputt = new HashSet<int>(); if (luft) foreach (var x in nimmt) if (_w.Random() < E.R.GeraetKaputt(Heute.Year) && _w.Random() >= E.R.GeraetFlicken * x.M.Koerper.Koennen(Faehigkeit.Ueberleben)) kaputt.Add(x.Nummer);
        // Der Plan rechnet oben mit Seilen: Erst hängt das Gipfelteam sie auf, an einem anderen Tag geht es hinauf
        if (Plan.Gipfelseile && !b.Schnell && LegtGipfelseile(t, b, los)) { foreach (var x in t) LegtFlaschenAb(x); if (t.All(x => !x.M.Lebt)) Schluss(false, Umkehrgrund.Unfall); else if (WartetOben(an, t, true)) Melde("berg.ruhetag", 15, Letztes, dazu: Nr(t)); else Schluss(false, Umkehrgrund.Kraft); return; }
        bool dunkel, geschlafen = false;
        // Jeder schätzt selbst, ob es für den Rückweg noch reicht, und kann sich irren. Der Irrtum ist so groß wie beim Leiter (P68), nur zählt hier sein Überleben (Konzept, Höhe: „Reicht es noch für den Rückweg?“)
        var irrt = t.ToDictionary(x => x.Nummer, x => { double i = P.Lager.Irrtum(x.M.Koerper.Koennen(Faehigkeit.Ueberleben), _w.Uniform(-1, 1)); return x.M.Spieler && an.EigenIrrt is { } e ? e : i; });   // der Spieler hat schon am Morgen geschätzt
        // Vor dem Losgehen und auf halbem Weg reden sie, ob sie weitergehen
        for (int halb = 0; halb < 2; halb++)
        {
            // Wer für hinauf und zurück länger als einen Tag braucht, schläft auf halbem Weg und geht am Morgen weiter. Stärkere gehen in einem Zug (EICHEN-D, ANNAHME: ab 18 Stunden)
            if (halb == 1 && hinauf + hinunter > LangerTag)
            {
                foreach (var x in t.Where(x => x.M.Lebt)) K.Schlafe(x.M.Koerper, 8, new Rastplatz(Platzart.Zelt), Berg.Luft((HoeheVon(Letztes) + HoeheVon(Letztes + 1)) / 2, Heute, 22), _w, Meldungen);
                if (t.Any(x => !x.M.Lebt)) { Um(los + hinauf / 2, Umkehrgrund.Unfall); return; }
                oben = 4 + (oben - los) / 2; geschlafen = true; dunkel = oben + hinunter > 19;
            }
            if (halb == 1 && (geschlafen ? Berg.ObenSturm(Heute.AddDays(1), 6) : Berg.ObenSturm(Heute, los + hinauf / 2))) { Um(geschlafen ? 4 : los + hinauf / 2, Umkehrgrund.Wetter); return; }          // das Wetter schlägt um
            pers = t.Where(x => x.M.Lebt).Select(Jetzt).ToArray(); if (pers.Length == 0) { Schluss(false, Umkehrgrund.Unfall); return; } double rest = halb == 0 ? hinauf : hinauf / 2;
            // Jeder schätzt selbst, ob es noch reicht: Auf den Rückweg kommt seine Reserve, bei Sturen die halbe. Wer sieht, dass es nicht reicht, dreht um, die anderen gehen weiter (Konzept, Höhe: „Reicht es noch für den Rückweg?“, EICHEN-E)
            var knapp = pers.Where(p => !(an.Trotzdem && Von(p.Nummer).M.Spieler) && Von(p.Nummer).M.Koerper.Energie < (Kosten(Von(p.Nummer), rest, hinunter, b) + EigeneReserve(p) * Kosten(Von(p.Nummer), 0, hinunter, b)) * irrt[p.Nummer]).Select(p => Von(p.Nummer)).ToArray();
            if (knapp.Length > 0 && knapp.Length < pers.Length)
            {
                foreach (var x in knapp) { if (halb == 0) LegtFlaschenAb(x); else { Melde("berg.umkehr", los + hinauf / 2, Letztes, werte: new[] { Ort(Letztes + 1) }, dazu: new[] { x.Nummer }).Mit(("grund", Umkehrgrund.Kraft), ("gipfeltag", true)); VomGipfel(x, b, hinunter * .6, los + hinauf / 2, t, b.Her is null ? .2 : .5); LegtFlaschenAb(x); } t.Remove(x); }
                pers = t.Where(x => x.M.Lebt).Select(Jetzt).ToArray();
            }
            bool keiner = knapp.Length > 0 && knapp.Length >= pers.Length;
            var wege = pers.Select(p => { var x = Von(p.Nummer); double kosten = Kosten(x, rest, hinunter, b) * irrt[x.Nummer]; return (IReadOnlyList<Moeglichkeit>)new[] { Sicht(b, p, kosten <= 0 ? 9 : x.M.Koerper.Energie / kosten) with { Stunden = rest, Chance = b.Chance * (halb == 0 ? 1 : .6), KaltDanach = KaltNach(x, Letztes, halb == 0 ? los : geschlafen ? 4 : los + hinauf / 2, rest, hinunter, x.M.Koerper.Flasche) }, new Moeglichkeit(Was.Umkehren) { Stunden = hinunter * halb / 2, Chance = b.Chance * .2 * halb, ZumZiel = false } }; }).ToArray();
            var be = E.Einigen(pers, wege, pers.Select(p => E.Grenze(p, Umstand(Von(p.Nummer), Letztes, halb > 0))).ToArray(), Lagenart.NeueStelle, pers.FirstOrDefault(p => p.Nummer == fuehrer.Nummer), Gruppenart.Expedition, Rolle(Teamrolle.Kletterchef) is int kc ? pers.FirstOrDefault(p => p.Nummer == kc) : null, auftrag: true, eis: b.Eis);
            // Will das Team umkehren, geht trotzdem allein weiter, wer zu viel will und es sich selbst zutraut. Die anderen drehen um (EICHEN-K Punkt 4, wie bei „Reicht es noch für den Rückweg?“)
            if (!keiner && (be.Plan != 0 || be.Haltungen.Any(h => h == Haltung.WeigertSich)))
            {
                var weiter0 = pers.Where((p, i) => ZuViel(p) && E.Gefahr(p, wege[i][0]) <= E.Grenze(p, Umstand(Von(p.Nummer), Letztes, halb > 0))).Select(p => Von(p.Nummer)).ToArray();
                if (weiter0.Length > 0 && weiter0.Length < pers.Length)
                {
                    foreach (var x in t.Where(x => x.M.Lebt && !weiter0.Contains(x)).ToArray()) { schonUnten.Add(x); if (halb == 0) LegtFlaschenAb(x); else { Melde("berg.umkehr", los + hinauf / 2, Letztes, werte: new[] { Ort(Letztes + 1) }, dazu: new[] { x.Nummer }).Mit(("grund", Warum(rest)), ("gipfeltag", true)); VomGipfel(x, b, hinunter * .6, los + hinauf / 2, t, b.Her is null ? .2 : .5); LegtFlaschenAb(x); } t.Remove(x); }
                    pers = t.Where(x => x.M.Lebt).Select(Jetzt).ToArray(); be = null!;
                }
            }
            if (keiner || be is not null && (be.Plan != 0 || be.Haltungen.Any(h => h == Haltung.WeigertSich))) { if (halb == 0) { if (Warum(hinauf) == Umkehrgrund.Kraft && !b.Schnell) LegtGipfelseile(t, b, los); foreach (var x in t) LegtFlaschenAb(x); if (t.All(x => !x.M.Lebt)) { Schluss(false, Umkehrgrund.Unfall); return; } /* noch nicht wieder bei Kräften: eine Nacht mehr, wenn die Höhe es zulässt, sonst hinunter */ if (WartetOben(an, t, Warum(hinauf) == Umkehrgrund.Kraft)) { Melde("berg.ruhetag", los, Letztes, dazu: Nr(t)); return; } Schluss(false, Warum(hinauf)); Melde("berg.umkehr", los, Letztes, werte: new[] { Ort(Letztes) }, dazu: Nr(t)).Mit(("grund", an.Grund), ("gipfeltag", true)); } else Um(los + hinauf / 2, Warum(rest)); return; }
            if (halb == 1) foreach (var x in t.Where(x => kaputt.Contains(x.Nummer))) { x.M.Koerper.Flasche = false; Melde("berg.flasche_kaputt", los + hinauf / 2, Letztes, new[] { x.Nummer }).Mit(("geflickt", false), ("flaschen", x.M.Koerper.Sauerstoff.Teile.Count(s => s > 0))); }
            double ab = halb == 0 ? los : geschlafen ? 4 : los + hinauf / 2;
            foreach (var x in t.Where(x => x.M.Lebt).ToArray()) x.M.Koerper.Energie = Math.Clamp(x.M.Koerper.Energie - form[x.Nummer] * Kraft(x, Letztes, Letztes + 1, hinauf / 2, .3, b, x.M.Koerper.Flasche), 0, x.M.Koerper.Obergrenze);
            foreach (var x in t.Where(x => x.M.Lebt).ToArray()) { Geht(x, Letztes, Letztes + 1, hinauf / 2, ab, .3, b); Erreicht(x, Letztes, halb == 0 ? .5 : .99); Trifft(x, b, Letztes, ab + hinauf / 4, t, b.Hin is null ? .3 : .5, Richtung.Hinauf); } Berg.Tritt(Letztes, halb == 0 ? .5 : 1, Heute, ab + hinauf / 2);
            bool Schlecht(Expeditionsteilnehmer x) => !x.M.Lebt || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel || x.M.Koerper.Energie <= 8;
            // Kann einer nicht weiter, geht einer mit ihm hinunter, und der Rest geht weiter, wenn mindestens zwei bleiben (Konzept: „Kann er mit Begleitung gehen, teilt sich die Gruppe“, FIX-16). Ist einer tot oder trifft es den Führer, kehren alle um
            var schlecht = t.Where(Schlecht).ToArray();
            if (schlecht.Length > 0 && schlecht.All(x => x.M.Lebt && x != fuehrer && !x.M.Hilflos) && t.Count - 2 * schlecht.Length >= 2 && t.Where(x => !Schlecht(x) && x != fuehrer && !x.M.Spieler).OrderByDescending(x => x.Hochtraeger).ThenByDescending(x => schlecht.Max(y => x.M.Naehe(y.Nummer))).Take(schlecht.Length).ToArray() is var mit && mit.Length == schlecht.Length)
            {
                double um = los + hinauf * (halb + 1) / 2; Melde("berg.wird_begleitet", um, Letztes, new[] { mit[0].Nummer, schlecht[0].Nummer }).Mit(("grund", "krank"), ("kann", schlecht[0].M.Koerper.Gehen.Kann), ("leute", mit.Length), ("verletzung", null)); var zusammen = schlecht.Concat(mit).ToArray();
                foreach (var x in zusammen) { VomGipfel(x, b, hinunter * .6, um, zusammen, b.Her is null ? .2 : .5); LegtFlaschenAb(x); t.Remove(x); }
            }
            if (t.Any(Schlecht)) { Um(los + hinauf * (halb + 1) / 2, Warum(0)); return; }
        }
        // Es ist später geworden als ausgemacht: Hält er sich daran? Sonst entscheidet er selbst
        dunkel = oben + hinunter > 19;
        if (oben > umkehr)
        {
            Melde("berg.umkehrzeit", umkehr, Letztes, new[] { fuehrer.Nummer }, new object[] { umkehr }).Mit(("stunden", Math.Max(1, (int)Math.Round(oben - umkehr)))); f = Jetzt(fuehrer); bool befohlen = Chef.M.Spieler && f.Nummer != Leiter && Funk && Spaet != Spaetregel.WieImmer, frei = befohlen ? Spaet == Spaetregel.Weiter : f.Nummer == Leiter || L.FreieHand(chef, f), haelt = L.HaeltAbsprache(f, f.Nummer == Leiter ? null : chef, fuehrer.M.Ziel, oben - umkehr, RivaleDa?.Invoke(this) == true, f.Nummer != Leiter && freund); if (frei && f.Nummer != Leiter) Melde("berg.freie_hand", umkehr, Letztes, new[] { fuehrer.Nummer }); if (Funk && f.Nummer != Leiter && (frei || haelt)) Melde(frei ? "berg.leiter_sagt_ja" : "berg.leiter_sagt_nein", umkehr, Letztes, new[] { Leiter }).Mit(("worauf", "weitergehen"), ("stunden", Math.Max(1, (int)Math.Round(oben - umkehr))));
            var weiter = Sicht(b, f, 1.1) with { Stunden = oben - umkehr, Chance = b.Chance * .4, Nacht = dunkel, KaltDanach = KaltNach(fuehrer, Letztes, umkehr, oben - umkehr, hinunter, fuehrer.M.Koerper.Flasche) }; bool traut = E.Gefahr(f, weiter) <= E.Grenze(f, Umstand(fuehrer, Letztes, true));
            if (haelt && !frei || !traut)
            {
                // Wer zu viel will, sich nicht an die Zeit hält und es sich zutraut, geht trotzdem weiter. Die anderen kehren um (EICHEN-K Punkt 4)
                var trotz = t.Where(x => x.M.Lebt && x.Nummer != fuehrer.Nummer).Where(x => { var p = Jetzt(x); return ZuViel(p) && !L.HaeltAbsprache(p, chef, x.M.Ziel, oben - umkehr, RivaleDa?.Invoke(this) == true, p.Sympathie(chef) >= Leiterregeln.FreundAb) && E.Gefahr(p, Sicht(b, p, 1.1) with { Stunden = oben - umkehr, Chance = b.Chance * .4, Nacht = dunkel, KaltDanach = KaltNach(x, Letztes, umkehr, oben - umkehr, hinunter, x.M.Koerper.Flasche) }) <= E.Grenze(p, Umstand(x, Letztes, true)); }).ToArray();
                if (trotz.Length == 0) { Um(umkehr, Umkehrgrund.ZuSpaet); return; }
                foreach (var x in t.Where(x => x.M.Lebt && !trotz.Contains(x)).ToArray()) { schonUnten.Add(x); Melde("berg.umkehr", umkehr, Letztes, werte: new[] { Ort(Letztes + 1) }, dazu: new[] { x.Nummer }).Mit(("grund", Umkehrgrund.ZuSpaet), ("gipfeltag", true)); VomGipfel(x, b, hinunter * .6, umkehr, t, b.Her is null ? .2 : .5); LegtFlaschenAb(x); t.Remove(x); }
                Melde("berg.umkehrzeit_gebrochen", umkehr, Letztes, new[] { trotz[0].Nummer }, new object[] { umkehr }).Mit(("stunden", Math.Max(1, (int)Math.Round(oben - umkehr)))); frei = true;
            }
            if (!frei) { Melde("berg.umkehrzeit_gebrochen", umkehr, Letztes, new[] { fuehrer.Nummer }, new object[] { umkehr }).Mit(("stunden", Math.Max(1, (int)Math.Round(oben - umkehr)))); ueberzogen = fuehrer; }
        }
        foreach (var x in t) { x.WarOben = true; Erreicht(x, Letztes, 1); G.Erlebt(x.M.Koerper, x.M.Gemuet, x.M.Wesen, Erlebnis.ZielGeschafft, Uhr(oben % 24), _w, (int)x.M.Ziel); } Melde(Berg.OhneGipfel ? "berg.route_fertig" : "berg.gipfel", oben % 24, Letztes, werte: new[] { Ort(Letztes + 1), oben % 24 }, dazu: Nr(t)).Mit(("bis_uhr", umkehr % 24), ("zu_spaet", oben > umkehr), ("dunkel_abstieg", dunkel)); Gipfel.Add((Heute, Nr(t))); Geschafft(t);
        bool sturm = Berg.ObenSturm(Heute, oben + hinunter / 2); if (sturm) { Melde("berg.sturm", (oben + 1) % 24, Letztes, dazu: Nr(t)); dunkel |= oben + 1.5 * hinunter > 19; }
        foreach (var x in t.ToArray()) VomGipfel(x, b, hinunter * (dunkel ? 1.5 : 1) * (sturm ? 1.5 : 1), oben, t, b.Her is null ? dunkel ? .8 : .4 : dunkel ? 1.5 : 1);
        RechtBehalten(t, schonUnten, ueberzogen);
        Schluss(true);
    }
    /// <summary>Was er für sich selbst an Reserve will: die Werte aus dem Konzept (Mutige 10, normale 30, vorsichtige 50 %, Sture die Hälfte). Der Leiter plant mit den höheren aus EICHEN-B (EICHEN-F).</summary>
    private static bool ZuViel(Person p) => (p.Wesen.Hat(Wesen.Waghalsig) || p.Wesen.Hat(Wesen.Stur) || p.Wesen.Hat(Wesen.Ehrgeizig)) && !p.Wesen.Hat(Wesen.NieAllein) && !p.Wesen.Hat(Wesen.Vorsichtig);
    private double EigeneReserve(Person p) => P.Lager.ReserveAnteil(p.Wesen.Hat(Wesen.Waghalsig) ? MountainMaster.Kern.Reserve.Knapp : p.Wesen.Hat(Wesen.Vorsichtig) ? MountainMaster.Kern.Reserve.MitSpielraum : MountainMaster.Kern.Reserve.Normal, p.Wesen.Hat(Wesen.Stur));
    /// <summary>So oft ging eine Gruppe schnell, zum Messen. Zu sehen ist davon nichts.</summary>
    public int SchnelleZuege { get; private set; }
    /// <summary>
    /// Schnell gehen ist eine Entscheidung am Berg, jeder darf es versuchen (P96). Sie tun es, wenn es jedem einzelnen nach seinem Können, seiner Kraft und seinem Charakter weniger gefährlich vorkommt als der übliche Weg und dabei in Kauf zu nehmen ist.
    /// Am gerechneten Gipfeltag wird der Spieler nicht gefragt, deshalb entscheidet seine Figur wie jede andere (FIX-13, Fund 10).
    /// </summary>
    private Etappenblick? SchnellerZug(List<Expeditionsteilnehmer> t, Etappenblick b, bool luft)
    {
        if (t.Count == 0 || t.Any(x => !x.M.Lebt)) return null; double tempo = t.Max(Tempo), los = L.Aufbruch(Jetzt(t[0]), b.Auf(tempo), b.Gefroren * tempo) ?? 0;
        if (Berg.Schnell(Letztes, t.Select(x => x.M).ToArray(), Heute, Math.Max(0, los), luft) is not { } s) return null;
        foreach (var x in t)
        {
            var p = Jetzt(x); double lang = b.Auf(tempo) + b.Ab(tempo), kurz = s.Stunden + s.StundenHinunter, sonst = Kosten(x, b.Auf(tempo), b.Ab(tempo), b), eilig = Kosten(x, s.Stunden, s.StundenHinunter, s);
            var wie = Sicht(s, p, eilig <= 0 ? 9 : x.M.Koerper.Energie / eilig) with { Nacht = los + kurz > Dunkel }; double g = E.Gefahr(p, wie), ueblich = E.Gefahr(p, Sicht(b, p, sonst <= 0 ? 9 : x.M.Koerper.Energie / sonst) with { Nacht = los + lang > Dunkel });
            if (E.Verboten(p, wie) || g > E.Grenze(p, Umstand(x, Letztes))) return null;
            // Vorsichtige und Gewöhnliche gehen nur schnell, wenn es nicht gefährlicher ist und etwas bringt. Waghalsigen genügt, dass es deutlich schneller geht
            bool deutlich = kurz <= DeutlichSchneller * lang; if (!(g < ueblich || g <= ueblich && deutlich || deutlich && p.Wesen.Hat(Wesen.Waghalsig))) return null;
        }
        return s;
    }
    /// <summary>Wie voll der Rucksack am Gipfeltag ist, wer schnell geht, nimmt fast nichts mit (ANNAHME).</summary>
    private const double SchnellLast = .1;
    /// <summary>ANNAHME: Ab einem Fünftel gesparter Zeit lohnt die Mühe.</summary>
    private const double DeutlichSchneller = .8;
    /// <summary>
    /// Der Weg zurück ins letzte Lager. Wer leer ist, kommt nicht weiter und rastet am Hang. Wird es dabei Nacht oder hilft die Pause nichts mehr, sitzt er bis zum Morgen draußen (Konzept: „Erschöpft im Dunkeln, biwakiert“).
    /// ANNAHME: Die anderen warten nicht auf ihn, sie sind selbst am Ende (EICHEN-C).
    /// </summary>
    private void VomGipfel(Expeditionsteilnehmer x, Etappenblick b, double stunden, double uhr, IReadOnlyList<Expeditionsteilnehmer> t, double mal)
    {
        var g = P.Aufbau.Gipfeltag; var k = x.M.Koerper; double rest = 1, gerastet = 0, hoehe = (HoeheVon(Letztes) + HoeheVon(Letztes + 1)) / 2; int naechte = 0;
        while (rest > 0 && x.M.Lebt)
        {
            double kostet = Kraft(x, Letztes + 1, Letztes, stunden, .1, b, k.Flasche, true), teil = naechte >= g.Naechte ? rest : Math.Min(rest, Math.Max(0, k.Energie - 1) / Math.Max(.1, kostet));
            if (teil >= rest || teil > .1) { Geht(x, Letztes + 1, Letztes, stunden * teil, uhr, .1, b, true); bool ja = Trifft(x, b, Letztes, uhr + stunden * teil / 2, t, mal * teil, Richtung.Hinunter); uhr += stunden * teil; rest -= teil; if (ja && !x.M.Lebt) return; if (rest <= 1e-9) return; }
            double h = uhr % 24; var tag = Heute.AddDays((int)(uhr / 24));
            if (gerastet < g.Rast && h is >= 5 and < 19) { K.Raste(k, 1, new Rastplatz(Platzart.OhneSchutz), Berg.Luft(hoehe, tag, h), _w, Meldungen); uhr++; gerastet++; x.Unterwegs++; }
            else
            {
                if (naechte++ == 0) Melde("berg.biwak", h, Letztes, werte: new[] { Ort(Letztes) }, dazu: new[] { x.Nummer }).Mit(("grund", "abstieg_zu_lang")); double bis = h < 5 ? 5 - h : 29 - h; K.Schlafe(k, Math.Min(bis, 10), new Rastplatz(Platzart.OhneSchutz), Berg.Luft(hoehe, tag, h), _w, Meldungen); uhr += bis; gerastet = 0;
                if (naechte > 1 && x.M.Lebt) K.Tagesende(k, new Tageslage(tag, hoehe, Aufenthalt.Berg, Rationen: 0, Wasser: false, Bergtag: true), _w, Meldungen);
            }
            if (!x.M.Lebt) { Stirbt(x, Todesgrund.Krankheit, uhr, t); return; }
        }
    }
    /// <summary>Zusammen oben: Ist es für beide ein großes Ziel, zählt es mehr (P130).</summary>
    private void Geschafft(IReadOnlyList<Expeditionsteilnehmer> t) { for (int i = 0; i < t.Count; i++) for (int j = i + 1; j < t.Count; j++) Folge(t[i].Nummer, t[j].Nummer, t[i].M.Ziel >= Zielgewicht.Gross && t[j].M.Ziel >= Zielgewicht.Gross ? Folgeart.GrossesGeschafft : Folgeart.ZielGeschafft); }
    /// <summary>Wer wann oben war.</summary>
    public List<(DateOnly Tag, int[] Leute)> Gipfel { get; } = new();
    private double Kosten(Expeditionsteilnehmer x, double hinauf, double hinunter, Etappenblick b) => Kraft(x, Letztes, Letztes + 1, hinauf, .3, b, x.M.Koerper.Flasche) + Kraft(x, Letztes + 1, Letztes, hinunter, .1, b, x.M.Koerper.Flasche, true);
    /// <summary>Was ihn ein Weg an Energie kostet, ohne dass etwas geschieht.</summary>
    private double Kraft(Expeditionsteilnehmer x, int von, int bis, double stunden, double last, Etappenblick b, bool luft = false, bool eigeneSpur = false)
    {
        double a = HoeheVon(von), z = HoeheVon(bis), steil = z > a ? b.Steil : 0; Stueck S(double h, bool seil) => new Stueck { Kletterer = x.Nummer, Tag = Heute, Uhr = 8, Stunden = h, FeldVon = 0, FeldBis = 0, HoeheVon = a, HoeheBis = z, Art = Stueckart.Gehen, Schnee = Schneestufe.Knoecheltief, FertigeSpur = true, AmFixseil = seil, LastAnteil = b.Schnell ? Math.Min(last, SchnellLast) : last, Gangart = b.Schnell ? Gangart.Schnell : Gangart.Normal };
        double e = steil > 0 ? K.Kosten(x.M.Koerper, S(stunden * steil, true), luft) : 0; if (stunden * (1 - steil) > 0) foreach (var q in Teile(S(stunden * (1 - steil), false), z > a ? b.SchneeHin : b.SchneeHer, eigeneSpur)) e += K.Kosten(x.M.Koerper, q, luft); return e;
    }

    /// <summary>Wer in den oberen Lagern sitzt, nicht ausgewählt ist und einen Grund hat, geht vielleicht ohne Auftrag los (P178).</summary>
    private void AufEigeneFaust(Dictionary<int, Tagesauftrag> heute)
    {
        if (Angriff is not { } an || Berg.Wetter(Heute) != Phase.Gut || !heute.Values.Any(a => a.Was == Tagwerk.Gipfelgang)) return; var b = Berg.Etappe(Letztes, Heute, false);
        bool ichVorne = an.Leute.Any(n => Von(n).M.Spieler);
        foreach (var (x, vorne) in Faustgaenger(heute).ToArray())
        {
            // Wer vorne geht, entscheidet, ob er wartet und ihn mitnimmt, ihn zurückschickt oder allein weitergeht (P178, FIX-15 D). ANNAHME: Alle anderen nehmen nur enge Menschen und Freunde mit
            var antwort = ichVorne && _nachsteiger.Tag == TagNr && _nachsteiger.Wer == x.Nummer ? _nachsteiger.Was : !ichVorne && an.Leute.Any(n => x.M.Naehe(n) >= Naehe.Freund) ? 0 : 2;
            if (antwort == 1) continue; var mit = antwort == 0 ? Gipfelteam(an).Append(x).ToArray() : new[] { x }; double hinauf = b.Auf(Tempo(x));
            x.Heute = Tagwerk.AufEigeneFaust; Melde(vorne == Leiterregeln.Vorne.Niemand ? "berg.auf_eigene_faust" : "berg.hinterher", 9, x.Wo, new[] { x.Nummer }).Mit(("grund", vorne == Leiterregeln.Vorne.Niemand ? "enttaeuscht" : Bergangaben.Wort(vorne))); Folge(x.Nummer, Leiter, Folgeart.AufEigeneFaust); NutzeAb(x, b, new[] { x }, false); Geht(x, Letztes, Letztes + 1, hinauf, 6, .2, b);
            if (Trifft(x, b, Letztes, 13, mit) || x.M.Koerper.Energie <= 8) { Erreicht(x, Letztes, .5); FehltEiner(new[] { x }); continue; } x.WarOben = true; Erreicht(x, Letztes, 1); Gipfel.Add((Heute, new[] { x.Nummer })); Melde(Berg.OhneGipfel ? "berg.route_fertig" : "berg.gipfel", 15, Letztes, werte: new[] { Ort(Letztes + 1), 15.0 }, dazu: new[] { x.Nummer }); Geht(x, Letztes + 1, Letztes, b.Ab(Tempo(x)), 15, .1, b, true); Trifft(x, b, Letztes, 17, new[] { x }, .6); if (x.M.Lebt) x.Wo = Letztes; FehltEiner(new[] { x });
        }
    }

    /// <summary>Wer heute ohne Auftrag losginge, und wer aus seiner Sicht vorne ist. Würfelt nichts.</summary>
    private IEnumerable<(Expeditionsteilnehmer Wer, Leiterregeln.Vorne Vorne)> Faustgaenger(Dictionary<int, Tagesauftrag> heute)
    {
        if (Angriff is not { } an || Berg.Wetter(Heute) != Phase.Gut || !heute.Values.Any(a => a.Was == Tagwerk.Gipfelgang)) yield break; var b = Berg.Etappe(Letztes, Heute, false); var chef = Jetzt(Chef);
        foreach (var x in Da.Where(x => !x.Hochtraeger && !x.M.Spieler && !x.WarOben && x.Wo >= Math.Max(1, Letztes - 1) && !an.Leute.Contains(x.Nummer) && heute[x.Nummer].Was is Tagwerk.Ruhen or Tagwerk.ZumLager).ToArray())
        {
            if (GiltAlsUnmoeglich?.Invoke(this, true) == true && !Visionaer(x)) continue;          // auf eigene Faust hieße ohne Flasche, daran denkt er nicht einmal (P195)
            var p = Jetzt(x); var naehe = an.Leute.Select(n => x.M.Naehe(n)).Max(); var vorne = naehe == Naehe.Eng ? Leiterregeln.Vorne.Eng : RivaleVorne?.Invoke(this) == true ? Leiterregeln.Vorne.Rivale : naehe == Naehe.Freund ? Leiterregeln.Vorne.Freund : Leiterregeln.Vorne.Niemand; double hinauf = b.Auf(Tempo(x)), kosten = Kosten(x, hinauf, b.Ab(Tempo(x)), b);
            if (L.Alleingang(p, Umstand(x, Letztes), Sicht(b, p, kosten <= 0 ? 9 : x.M.Koerper.Energie / kosten) with { Allein = true, Stunden = hinauf, KaltDanach = KaltNach(x, Letztes, 6, hinauf, b.Ab(Tempo(x)), false) }, chef, x.M.Koerper.Hoehenkrankheit, x.Enttaeuscht, vorne)) yield return (x, vorne);
        }
    }
    private (int Tag, int Wer, int Was) _nachsteiger;
    /// <summary>Jemand will dem Spieler auf eigene Faust zum Gipfel nachsteigen, und er hat noch nicht gesagt, was dann geschieht.</summary>
    public int? Nachsteigerfrage
    {
        get
        {
            if (Stand != Expeditionsstand.Laeuft || Angriff is not { Zurueck: false } an || !an.Leute.Any(n => Von(n).M.Spieler) || Berg.Wetter(Heute) != Phase.Gut) return null;
            var x = Faustgaenger(Vorschlag().ToDictionary(a => a.Wer)).Select(f => (int?)f.Wer.Nummer).FirstOrDefault();
            return x is { } n && (_nachsteiger.Tag != TagNr || _nachsteiger.Wer != n) ? n : null;
        }
    }
    /// <summary>0 warten und mitnehmen, 1 zurückschicken, 2 weitergehen.</summary>
    public void AntworteNachsteiger(int was) { if (Nachsteigerfrage is { } n) _nachsteiger = (TagNr, n, Math.Clamp(was, 0, 2)); }

    // ---- Abend und Nacht ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Lawine oder Eis kam nachts über das Lager: Jeder, der dort schlief, kann getroffen sein.</summary>
    private void ImLagerGetroffen(int z)
    {
        var hier = Da.Where(x => x.Wo == z && x.M.Lebt).ToArray();
        foreach (var x in hier) if (Berg.ImLager(z, hier.Length, _w) is { } t && t.Folge != Unfallfolge.Heil) { K.Verunglueckt(x.M.Koerper, new Unfall(t.Woran, t.Folge, 0, false), _w, Meldungen, true); x.Unfallort = null;          /* FIX-20: im Lager, nicht mehr dort, wo ihm früher unterwegs etwas geschah */ if (!x.M.Lebt) Stirbt(x, Todesgrund.Route, 24, hier); }
        // Ohne Zelt sitzen sie bis zum Morgen draußen
        foreach (var (h, m) in Kleinkram.WaermenFuesse(K, hier.Where(x => x.M.Lebt).Select(x => x.M).ToArray(), OhneZelt)) Melde("berg.fuesse_waermen", 2, z, new[] { h.Nummer, m.Nummer }).Mit(("stelle_am_koerper", "zehen"), ("hilft", !m.Koerper.TaubeFuesse));
        foreach (var x in hier.Where(x => x.M.Lebt)) K.Schlafe(x.M.Koerper, OhneZelt, new Rastplatz(Platzart.OhneSchutz), Berg.Luft(Lager[z].Hoehe, Heute.AddDays(1), 2), _w, Meldungen);
        OhneLagerHinunter(z, hier);
    }
    /// <summary>Ihr letztes Zelt ist weg: Sie steigen am Morgen ab, so müde und durchgefroren, wie sie sind, auch wenn es noch stürmt.</summary>
    private void OhneLagerHinunter(int z, Expeditionsteilnehmer[] hier)
    {
        int unten = z - 1; while (unten > 0 && !Lager[unten].Steht) unten--;
        foreach (var x in hier.Where(x => x.M.Lebt))
        {
            for (int i = z; i > unten && x.M.Lebt; i--) { var b = Berg.Etappe(i - 1, Heute, false); double h = b.Ab(Tempo(x)) * (Berg.Wetter(Heute) == Phase.Sturm ? 1.5 : 1); Geht(x, i, i - 1, h, 29, .2, b); Trifft(x, b, i - 1, 29 + h / 2, hier, b.Her is null ? .4 : 1, Richtung.Hinunter); }
            if (!x.M.Lebt) Stirbt(x, Todesgrund.Krankheit, 24, hier);
        }
    }
    private const double OhneZelt = 5;          // ANNAHME: Es passiert mitten in der Nacht, bis zum Morgen sind es fünf Stunden
    /// <summary>Ihr Lager gibt es nicht mehr: Sie kommen im nächsten darunter unter, das noch steht.</summary>
    private void Raeume(int lager) { int z = lager - 1; while (z > 0 && !Lager[z].Steht) z--; foreach (var x in Da.Where(x => x.Wo == lager)) x.Wo = z; }
    private const double RuheStunden = 8, SchlafStunden = 9;
    /// <summary>Erst helfen, dann zittern (P129): Was den Tag über warten musste, kommt abends, und was nachts geschah, am Morgen.</summary>
    private void HoltNach(double uhr) { foreach (var x in Da.ToArray()) if (x.M.Gemuet.Wartend != Reaktion.Nichts) Melde(G.Nachholen(x.M.Koerper, x.M.Gemuet, Uhr(uhr)) == Reaktion.Schock ? "berg.schock" : "berg.schreck", uhr, x.Wo, new[] { x.Nummer }); }
    private void Abend(Dictionary<int, Tagesauftrag> heute)
    {
        bool sturm = Berg.Wetter(Heute) == Phase.Sturm; foreach (var x in Da) LegtFlaschenAb(x);
        HoltNach(19);
        for (int i = 0; i < Lager.Count; i++)
        {
            var hier = Da.Where(x => x.Wo == i).ToArray(); if (hier.Length == 0) continue; var l = Lager[i]; double teilt = hier.Max(x => x.M.Koerper.Koennen(Faehigkeit.Ueberleben)), satt = P.Lager.Regeln.RationJeTag(l.Rationen, hier.Length, i == 0 ? Math.Min(5, Math.Max(0, TageUebrig)) : 1, teilt);
            double braucht = P.Lager.Regeln.Verbrauch(hier.Length, 1, satt, teilt), isst = Math.Min(braucht, l.Rationen); if (braucht > 0) satt *= isst / braucht; l.Rationen -= isst; if (satt < 1 && i > 0) { Melde(satt <= 0 ? "berg.vorrat_knapp" : "berg.halbe_rationen", 18, i).Mit(("was", "essen"), ("tage", (int)Math.Floor(l.Rationen / Math.Max(1, hier.Length) * (satt < 1 ? 2 : 1))), ("leute", hier.Length)); SchwererTag(Tourlage.EssenKnapp, hier); }
            int arzt = hier.Where(x => x.Heute == Tagwerk.KrankeVersorgen).OrderByDescending(Heilkunst).FirstOrDefault()?.Nummer ?? 0; double pflege = arzt > 0 ? Heilkunst(Von(arzt)) : 0; var platz = new Rastplatz(i == 0 ? Platzart.Basislager : Platzart.Zelt); var mitFlasche = SchlaeftMitFlasche(i, hier);
            foreach (var x in hier)
            {
                var k = x.M.Koerper; bool ruht = x.Heute is Tagwerk.Ruhen or Tagwerk.Frei, lagerarbeit = x.Heute is Tagwerk.Flicken or Tagwerk.Fernglas or Tagwerk.KrankeVersorgen or Tagwerk.Trainieren or Tagwerk.Reden or Tagwerk.MutMachen or Tagwerk.StreitKlaeren or Tagwerk.Schreiben or Tagwerk.Besuchen or Tagwerk.Zuschauen; double vorher = k.Hoehenkrankheit, hoehe = x.AmNachbarn ? Math.Min(Nachbar!.Hoehe, HoeheVon(ErsteRunde)) : x.Erkundet is { Dort: true } weg ? weg.Hoehe : l.Hoehe; var schlaeft = hoehe != l.Hoehe ? new Rastplatz(Platzart.Zelt) : platz;
                bool luft = mitFlasche.Contains(x.Nummer); if (luft) { l.Flaschen = Math.Max(0, l.Flaschen - JeNacht); k.Sauerstoff.Lade(); k.Flasche = true; }      // hoch oben schlafen sie mit Flasche, das bringt mehr als mit Flasche zu arbeiten
                // Wer unterwegs war, ruht sich danach bis zum Schlafen aus, so wie auf jeder anderen Tour und in den Abenteuern auch. ANNAHME: Von den 15 wachen Stunden zählen höchstens so viele wie an einem Ruhetag
                double ruhe = lagerarbeit ? Basislager.RuheBeiArbeit : ruht ? RuheStunden : Math.Clamp(24 - SchlafStunden - x.Unterwegs, 0, RuheStunden); if (ruht && i > 0 && x.Unterwegs <= 0 && hoehe >= K.FestsitzenAb) K.SitzeFest(k, schlaeft, Berg.Luft(hoehe, Heute, 12), _w, Meldungen);          // ein ganzer Tag samt Nacht im Zelt so hoch oben (P61)
                else { if (ruhe > 0) K.Raste(k, ruhe, platz, Berg.Luft(l.Hoehe, Heute, 12), _w, Meldungen); K.Schlafe(k, SchlafStunden, schlaeft, Berg.Luft(hoehe, Heute, 2), _w, Meldungen); } k.Flasche = false; Leere(k);
                K.Tagesende(k, new Tageslage(Heute, hoehe, i == 0 && x.Erkundet is null && !x.AmNachbarn ? Aufenthalt.Basislager : Aufenthalt.Berg, Rationen: satt, Wasser: satt > 0 || i == 0, Bergtag: !ruht && !lagerarbeit, Pflege: Koerperregeln.Schlimmste(k) > Stufe.Keine ? pflege : 0), _w, Meldungen); if (k.Hoehenkrankheit >= 72 || Koerperregeln.HatOedem(k)) RatWarRichtig(x); G.Tag(k, x.M.Gemuet, x.M.Wesen, hier.Length == 1, sturm && i > 0, hier.Length, i == 0 && ruht, hier.Any(o => o != x && x.M.Naehe(o.Nummer) >= Naehe.Freund));
                if (x == hier[^1] && i > 0 && hier.Any(o => o.M.Gemuet.Sturmtage >= 3)) { if (_bez is not null && hier.Any(o => o.M.Gemuet.Sturmtage > 3)) Zusammenhalt.NochEinTag(hier.Select(o => o.M), Folge); SchwererTag(Tourlage.Sturmtage, hier); } x.OhneEssen = satt <= 0 && i > 0 ? x.OhneEssen + 1 : 0; x.KrankGestern = vorher; if (!x.M.Lebt) Tot(x, Todesgrund.Krankheit, 23, hier); else if (vorher < 24 && k.Hoehenkrankheit >= 24 && vorher < k.Hoehenkrankheit) x.Schwieg = false;
            }
        }
        var weg_ = Berg.Zerstoert(Heute, Lager, _w).Where(z => z > 0 && z <= Letztes && Lager[z].Steht).ToArray(); foreach (int z in weg_) { Lager[z].Steht = false; Lager[z].MaterialKg *= .2; Lager[z].Rationen *= .3; Lager[z].Flaschen *= .5; _zerstoert.Add(z); Melde("berg.lager_weg", 2, z, werte: new[] { Ort(z) }).Mit(("grund", "gefahr")); } foreach (int z in weg_) { ImLagerGetroffen(z); Raeume(z); } Verhindert(weg_);
        foreach (var x in Leute) if (x.KommtAm is not null && x.M.Lebt) K.Tagesende(x.M.Koerper, new Tageslage(Heute, Lager[0].Hoehe * .8, Aufenthalt.Anmarsch), _w, Meldungen);          // wer noch auf dem Anmarsch ist
        VomNachbarn();
        // Wer oben lebt und jetzt angepasst ist, hat seine Runde hinter sich, ohne ganz hinunterzugehen
        foreach (var x in Da.Where(x => x.RundeZiel > 0 && x.Wo == x.RundeZiel && LebtOben(x.Wo) && x.RundeNaechte >= P.Hoehe.Als(x.RundeZiel - 1, HoeheVon(x.RundeZiel), x.Runden).Naechte && x.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh && !BrauchtRunde(x)).ToArray()) { x.Runden++; x.RundeZiel = -1; x.RundeNaechte = 0; Melde("berg.angepasst", 18, x.Wo, new[] { x.Nummer }); }
        _bez?.Vergeht(1, n => Leute.FirstOrDefault(x => x.Nummer == n)?.M.Wesen ?? Wesen.Keines);
        // Wer eine Woche mitgearbeitet hat, dem vertraut der Leiter ein wenig mehr
        if (TagNr % 7 == 6) foreach (var x in Da) { if (x.Mitgearbeitet >= 3) Folge(x.Nummer, Leiter, Folgeart.WocheMitgearbeitet); x.Mitgearbeitet = 0; }
    }
}
