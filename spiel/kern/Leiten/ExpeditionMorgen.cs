using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

// Der Morgen: Wer ist krank und sagt es, mit wem redet der Leiter, was tun nach einem Unglück, geht es zum Gipfel oder ist Schluss
public sealed partial class Expedition
{
    private Vorrat Uebrig => new(TageUebrig, Da.Count(x => !x.Hochtraeger && !x.BleibtUnten && Koerperregeln.Schlimmste(x.M.Koerper) <= Stufe.Leicht), Da.Count(x => x.Hochtraeger && !x.BleibtUnten), Lager.Sum(l => l.Flaschen), double.MaxValue / 4);

    // ---- Schluss ------------------------------------------------------------------------------------------------------------------------------------------

    private Expeditionsstand? _ende; private int _endeSeit;
    /// <summary>Es ist Schluss, aber oben sind noch Leute, oder jemand wird noch gesucht. Sie kommen erst herunter, vorher ist die Expedition nicht zu Ende.</summary>
    public bool ZiehtAb => Stand == Expeditionsstand.Laeuft && _ende is not null;
    private bool Endet => Stand != Expeditionsstand.Laeuft || _ende is not null;
    private void Schluss(Expeditionsstand s) { if (Endet) return; ZiehAb(s); if (Da.Any()) Melde("berg.abbruch", 8, 0, new[] { Leiter }).Mit(("grund", s), ("oben", Leute.Any(l => l.WarOben))); Abschluss(); }
    private void ZiehAb(Expeditionsstand s) { Fragt = null; MitmachFrage = null; Bebenfrage = null; _ende = s; _endeSeit = TagNr; Angriff = null; LagerFrage = null; AlleinFrage = false; }
    /// <summary>
    /// Der Spieler leitet, und von selbst wäre jetzt Schluss. Stattdessen bleiben alle im Basislager, und er entscheidet (SPIELTEST-2, Punkt 4). Steht da, was dagegen spricht. Nur die Zeit und sein eigenes Aufhören beenden es.
    /// </summary>
    public Expeditionsstand? Fragt { get; private set; }
    private void SchlussVonSelbst(Expeditionsstand s)
    {
        if (Endet) return; if (Chef.M.Spieler && Chef.Da && TageUebrig > 0) { Fragt = s; Angriff = null; return; } Schluss(s);
    }
    /// <summary>Lohnt ein neuer Versuch überhaupt: Ist noch jemand da, der nicht oben war?</summary>
    public bool KannNochmal => Fragt is not null && Da.Any(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && !x.HatGenug);
    /// <summary>Der Spieler will es noch einmal versuchen. Erst ruhen sie sich aus.</summary>
    public void NochEinVersuch() { if (!KannNochmal) return; Fragt = null; _ungefaehrlich = 0; if (Gipfel.Count > 0) _weiterNachGipfel = true; _naechsterAngriff = TagNr + (_nachGipfelGefragt ? 0 : (int)L.Ruhetage); }
    /// <summary>Der Spieler fährt heim. Gezählt wird, was erreicht ist.</summary>
    public void FahrHeim() { if (Fragt is not { } s) return; Fragt = null; Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : s); }

    /// <summary>Der Spieler leitet, und außer ihm geht keiner mehr mit: Geht er allein weiter, oder bricht er ab? Antwort über <see cref="GehtAllein"/>.</summary>
    public bool AlleinFrage { get; private set; }
    /// <summary>Er hat sich entschieden, allein weiterzugehen.</summary>
    public bool Allein { get => _allein || Leute.Count == 1; private set => _allein = value; }      // wer schon allein losgezogen ist, hat sich damit entschieden (P309)
    private bool _allein;
    public void GehtAllein(bool ja) { if (!AlleinFrage) return; AlleinFrage = false; if (ja) { Allein = true; if (Gipfel.Count > 0) _weiterNachGipfel = _nachGipfelGefragt = true; /* er hat eben gesagt, dass er weitermacht, die Frage nach dem Gipfel wäre dieselbe noch einmal */ } else Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.KeinerMehrFuerDenGipfel); }
    private bool FragtAllein() { if (Allein || Leute.Count < 2 || !Chef.M.Spieler || Chef.WarOben || Chef.BleibtUnten) return false; AlleinFrage = true; return true; }
    /// <summary>So viele müssen es mindestens sein, um am Weg zu arbeiten. ANNAHME: Wer sich entschieden hat, allein weiterzugehen, bereitet auch den Weg allein vor, so langsam wie zu zweit.</summary>
    private int Mindestens => Allein ? 1 : 2;
    /// <summary>ANNAHME: Länger als 30 Tage wartet niemand. Wer dann noch oben liegt, gilt als vermisst.</summary>
    private const int AbzugHoechstens = 30;
    /// <summary>Sind alle unten und keiner wird mehr gesucht, ist die Expedition zu Ende.</summary>
    private void Abschluss()
    {
        if (Stand != Expeditionsstand.Laeuft || _ende is not { } s) return; if (TagNr - _endeSeit > AbzugHoechstens) { foreach (var x in Da.Where(x => x.Wo > 0).ToArray()) x.Vermisst = new(x.Wo - 1, TagNr); foreach (var g in Leute.Where(x => x.Vermisst is { Aufgegeben: false }).GroupBy(x => x.Vermisst!).ToArray()) SuchtNichtMehr(g.ToArray()); }
        if (Da.Any(x => x.Wo > 0 || x.Erkundet is not null || x.AmNachbarn) || Leute.Any(x => x.Vermisst is { Aufgegeben: false })) return; Stand = s; MerkeAusgang();
    }
    /// <summary>Beim Abzug geht jeder hinunter, so weit das Wetter es zulässt. Ohne Essen warten sie auch den Sturm nicht ab.</summary>
    /// <summary>Ob eine Aufgabe noch zählt. Ist Schluss, gilt nichts mehr, was hinaufführt, auch keine feste Einteilung von früher (RED Prototyp 26). Anzeige und Rechnung fragen hier.</summary>
    public bool GiltNoch(Tagesauftrag a) => !ZiehtAb || a.Nach <= a.Von && a.Was is not (Tagwerk.Gipfelgang or Tagwerk.WegVorbereiten);
    private IReadOnlyList<Tagesauftrag> Abzug()
    {
        bool sturm = Berg.Wetter(Heute) == Phase.Sturm; var r = Da.Select(x => x.Erkundet is not null ? new Tagesauftrag(x.Nummer, Tagwerk.Erkunden, x.Wo, 0) : x.Wo == 0 || sturm && !MussHinunter(x) && Lager[x.Wo].Rationen >= Da.Count(o => o.Wo == x.Wo) ? new(x.Nummer, Tagwerk.Ruhen, x.Wo, x.Wo) : new(x.Nummer, Tagwerk.Hinunter, x.Wo, 0, x.Wo)).ToDictionary(a => a.Wer); BleibenOderHinunter(r); return r.Values.ToArray();
    }
    /// <summary>Er wurde geholt oder ist heimgegangen. War er der Leiter, übernimmt gleich ein anderer.</summary>
    internal void NachAbholung() { if (Stand != Expeditionsstand.Laeuft) return; if (!Da.Any()) Keiner(); else if (!Chef.Da) { NeuerLeiter(); Melde("berg.plan_geaendert", 7, 0, new[] { Leiter }).Mit(("grund", "neuer_leiter")); } Abschluss(); }
    private void Keiner() { if (Leute.Any(x => x.Vermisst is { Aufgegeben: false } && x.M.Lebt)) SuchtNichtMehr(Leute.Where(x => x.Vermisst is { Aufgegeben: false }).ToArray()); Stand = _ende ?? (Leute.Any(l => l.M.Lebt) ? Expeditionsstand.KeinerMehrFuerDenGipfel : Expeditionsstand.AlleTot); MerkeAusgang(); }

    private void Morgen() { Beraten(); Abschluss(); }
    private bool GehoertHeim(Expeditionsteilnehmer x, int? wo = null) => (wo ?? x.Wo) == 0 && x.M.Koerper.Leiden.Any(l => l.Art == Zustandsart.Lungenentzuendung && Plan.Basis >= 4500 || l.Stufe >= Stufe.Schwer && l.Art is not (Zustandsart.Hoehenkrankheit or Zustandsart.Panik or Zustandsart.Hunger or Zustandsart.Durst));
    /// <summary>Kommt er so krank oder verletzt ins Basislager, fährt er heim und ist nicht mehr dabei. Die eigene Figur wird vorher gefragt.</summary>
    public bool FaehrtUntenHeim(int wer) => !Von(wer).M.Spieler && GehoertHeim(Von(wer), 0);
    private void Beraten()
    {
        foreach (var x in Leute) if (x.KommtAm <= Heute) { x.KommtAm = null; if (x.M.Lebt) Melde("berg.lager_erreicht", 15, 0, werte: new[] { Ort(0), 15.0 }, dazu: new[] { x.Nummer }); }
        SucheVermisste();
        if (!Da.Any()) { Keiner(); return; }
        // Ist der Leiter tot, übernimmt der mit der besten Führung (P178)
        if (!Chef.Da) { NeuerLeiter(); Melde("berg.plan_geaendert", 7, 0, new[] { Leiter }).Mit(("grund", "neuer_leiter")); }
        // Mit einer Lungenentzündung oder schwer verletzt gehört man ganz hinunter, ein hohes Basislager reicht nicht (P65, P192)
        foreach (var x in Da.Where(x => !x.M.Spieler && GehoertHeim(x)).ToArray()) { x.Heim = true; Melde("berg.heimgehen", 9, 0, new[] { x.Nummer }).Mit(("grund", Heimwort(x)), ("verletzung", Schlimmstes(x))); if (!Da.Any()) { Keiner(); return; } }
        if (Da.FirstOrDefault(x => x.M.Spieler && GehoertHeim(x)) is { } selbst) FragtIhn(selbst, Mitmachgrund.Krank, Mitmachen.GehtHeim); SpielerWillHeim(); if (!Da.Any()) { Keiner(); return; }
        if (!Chef.Da) NeuerLeiter(); RueckeNach();
        Visite(); ErsetzeKaputtes(); Kranke(); Gespraeche(); if (_ende is not null) { _tote.Clear(); _zerstoert.Clear(); return; } if (TagNr == Basislager.ArbeitSchweisstNach) SchwererTag(Tourlage.ArbeitUndLasten, Da); if (_tote.Count > 0) NachUnglueck(); if (_zerstoert.Count > 0 && !Endet) LagerWeg(); if (Endet) return;
        foreach (var x in Da.Where(x => x.Nummer != Leiter).ToArray()) { var m = L.MachtNochMit(Jetzt(x), Jetzt(Chef)); if (x.M.Spieler) FragtIhn(x, Mitmachgrund.KeinVertrauen, m); else if (m == Mitmachen.GehtHeim) WillHeim(x); else if (m == Mitmachen.BleibtUnten) x.BleibtUnten = true; }
        if (Angriff is null && NaechstesLager <= Letztes && !SelbstEinteilen && !Da.Any(x => x.Nummer != Leiter && !x.BleibtUnten) && FragtAllein()) return;          // zu zweit, und der andere bleibt unten
        // Auch im Basislager wartet niemand ohne Essen (EICHEN-N Punkt 11)
        // Sitzt nur ein Teil von ihnen ohne Essen im Basislager und oben liegt noch etwas, wird trotzdem abgebrochen, sobald keiner mehr zum Gipfel unterwegs ist: Beim Abzug bringen die von oben es mit (WM-FUNDE, S F40)
        if (Lager[0].Rationen < .05 * Da.Count() && Da.Any(x => x.Wo == 0) && (Da.All(x => x.Wo == 0) || Angriff is null or { Zurueck: true })) { Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.KriseOhneAusweg); return; }
        if (GiltBis is { } gilt && Heute > gilt) { Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.GenehmigungVorbei); return; }
        if (TageUebrig <= 0) { Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.ZeitVorbei); return; }
        SpaehenMorgen(); RechneNach(); if (Endet) return;
        ZuGefaehrlich(); if (Endet) return;
        if (Fragt is not null) return;
        if (Angriff is { } an) { var team = an.Leute.Select(Von).Where(x => x.Da).ToArray(); if (team.Length == 0 || an.Zurueck && team.All(x => x.Wo <= Plan.Gross + 1)) NachVersuch(an); else if (Nachruecken(an)) { Merke(an); }  else Oben_(an, team); }
        if (!Endet && Angriff is null && WartetZuLange()) { SchlussVonSelbst(Expeditionsstand.Fertig); return; }
        if (!Endet && Angriff is null) GehtEsLos();
    }

    // ---- Leute (P175) -------------------------------------------------------------------------------------------------------------------------------------

    private void Kranke()
    {
        var chef = Jetzt(Chef);
        foreach (var x in Da)
        {
            double k = x.M.Koerper.Hoehenkrankheit; if (k < P.Hoehe.GesundUnter) { x.Bekannt = false; x.Schwieg = false; x.BehaeltEs = false; continue; }
            if (k < P.Hoehe.Kopfweh || x.Bekannt || x.M.Spieler && x.Schwieg) continue;
            if (x.Nummer != Leiter && (x.M.Spieler || L.Verschweigt(Jetzt(x), k, x.M.Ziel, chef, x.Rolle == Bergaufgabe.Gipfel || Angriff?.Leute.Contains(x.Nummer) == true || !x.WarOben)))
            {
                if (!x.Schwieg) { x.Schwieg = true; Melde("berg.verschweigt", 7, x.Wo, new[] { x.Nummer }); } var arzt = Arzt(x); var nachbar = Da.FirstOrDefault(o => o != x && o.Wo == x.Wo && o != arzt);
                var wer = L.FaelltAuf(k, arzt?.Wo == x.Wo ? AlsArzt(arzt) : null, nachbar is null ? null : Jetzt(nachbar), nachbar is null ? Naehe.Fremder : nachbar.M.Naehe(x.Nummer), _w); if (wer == Leiterregeln.WerMerktEs.Niemand) continue;
                Folge(x.Nummer, Leiter, Folgeart.Verschwiegen); int merkt = wer == Leiterregeln.WerMerktEs.Arzt ? arzt!.Nummer : wer == Leiterregeln.WerMerktEs.Zeltnachbar ? nachbar!.Nummer : Leiter; if (merkt != x.Nummer) Melde("berg.fliegt_auf", 7, x.Wo, new[] { merkt, x.Nummer });
            }
            else Melde(k >= 46 ? "berg.hoehenkrank" : "berg.kopfweh", 7, x.Wo, new[] { x.Nummer });
            x.Bekannt = true;
        }
    }

    private void Gespraeche()
    {
        _rat.Clear(); var da = Da.Where(x => x.Wo == Chef.Wo && x != Chef).ToArray(); if (da.Length == 0) return; var pers = da.Select(Jetzt).ToArray(); var chef = Jetzt(Chef); var paare = new List<(Person, Person, double)>();
        for (int i = 0; i < pers.Length; i++) for (int j = i + 1; j < pers.Length; j++) { double s = Math.Min(pers[i].Sympathie(pers[j]), pers[j].Sympathie(pers[i])); if (Streit(pers[i].Nummer, pers[j].Nummer) > 0) s = Math.Min(s, L.StreitUnter - 1); if (s < 50 && TagNr - Math.Max(da[i].ZuletztGeredet, da[j].ZuletztGeredet) >= L.RedenAlleTage) paare.Add((pers[i], pers[j], s)); }
        foreach (var g in L.MitWemReden(chef, pers, paare, n => Von(n).ZuletztGeredet is > -99 and var t ? t : null, TagNr, _w))
        {
            if (Chef.M.Spieler && !RedetVonSelbst) { _rat.Add((g.Wer, g.Art == Gespraechsart.MutMachen, g.Mit)); continue; }          // nur, wenn der Spieler will (F20)
            var x = Von(g.Wer); x.ZuletztGeredet = TagNr;
            if (g.Art == Gespraechsart.MutMachen) { x.M.Koerper.Verfassung += Basislager.MutMachen(chef[Faehigkeit.Fuehrung]); Melde("berg.mut_gemacht", 18, x.Wo, new[] { Leiter, x.Nummer }).Mit(("grund", Traurig(x))); }
            else if (g.Mit is int mit) { if (Von(mit).ZuletztGeredet == TagNr) continue; Von(mit).ZuletztGeredet = TagNr; Melde("berg.streit", 18, x.Wo, new[] { x.Nummer, mit }).Mit(("grund", Zusammenhalt.Worum(x.Nummer, mit) is { } worum ? Bergangaben.Wort(worum) : "alter_streit"), ("wieder", true)); if (Jetzt(x).Vertrauen(Jetzt(Von(mit))) >= Basislager.StreitVertrauenAb) Vertrage(x, Von(mit)); }
            else Folge(x.Nummer, Leiter, Folgeart.Geredet);
        }
    }

    /// <summary>Er will heim. Zu weit allein geht er nicht, dann wartet er unten, bis jemand mitgeht (P181).</summary>
    private void WillHeim(Expeditionsteilnehmer x, bool begleitung = false)
    {
        x.BleibtUnten = true; if (x.Wo > 0) return; begleitung |= x.Hochtraeger || Da.Any(o => o != x && o.BleibtUnten && o.Wo == 0);
        if (!L.KannHeim(Jetzt(x), Gehtage, begleitung, Lager[0].Rationen, 1, 0, x.M.Koerper.Hoehenkrankheit).Ja) return; x.Heim = true; Lager[0].Rationen = Math.Max(0, Lager[0].Rationen - Gehtage); Melde("berg.heimgehen", 9, 0, new[] { x.Nummer }).Mit(("grund", Heimwort(x)));
    }

    // ---- Wenn etwas schiefgeht (P178) --------------------------------------------------------------------------------------------------------------------------

    private void NachUnglueck()
    {
        var tote = _tote.ToArray(); _tote.Clear(); _unglueck = TagNr - _letztesUnglueck <= Krise.UnglueckZaehltTage ? _unglueck + 1 : 1; _letztesUnglueck = TagNr; var grund = tote.Any(t => t.Grund == Todesgrund.Route) ? Todesgrund.Route : tote[0].Grund;
        _pauseBis = Math.Max(_pauseBis, TagNr + (int)Krise.Pause(_unglueck)); Melde("berg.pause_nach_tod", 9, 0).Mit(("um_wen", tote[0].Wer), ("zahl", tote.Length), ("tage", Math.Max(1, _pauseBis - TagNr)));
        // Enge Freunde brauchen zwei Tage mehr (P178), und Abgebrühte, die einfach weitermachen, verlieren bei den Mitfühlenden (P297)
        foreach (var x in Da) if (tote.Any(t => x.M.Naehe(t.Wer) == Naehe.Eng)) x.TrauertBis = Math.Max(x.TrauertBis, TagNr + (int)Krise.Pause(_unglueck, true));
        foreach (var _ in tote) foreach (var kalt in Da.Where(x => x.M.Wesen.Hat(Wesen.Abgebrueht)).ToArray()) foreach (var m in Da.Where(x => x != kalt && x.M.Wesen.Hat(Wesen.Mitfuehlend))) Folge(m.Nummer, kalt.Nummer, Folgeart.MachtEinfachWeiter);
        var chef = Jetzt(Chef); int schwerste = NaechstesLager <= Letztes ? NaechstesLager - 1 : Letztes; var b = Berg.Etappe(schwerste, Heute, false); if (Angriff is { } a) { a.Zurueck = true; a.Grund = Umkehrgrund.Unfall; }
        (NachTodAntwort Was, double) Frag(Expeditionsteilnehmer x) { var p = Jetzt(x); return Krise.NachTod(p, x.Hochtraeger ? Zielgewicht.Normal : x.M.Ziel, tote.Max(t => x.M.Naehe(t.Wer)), grund, tote.Length, E.Gefahr(p, Sicht(b, p, 2, x.Rolle != Bergaufgabe.WegVorbereiten)), new[] { chef }, chef, true, x.Hochtraeger, x.Hochtraeger, _unglueck, x.Hochtraeger ? null : Umstand(x, schwerste)); }
        // Der Spieler wird gefragt, ob er leitet oder nicht (FIX-13, Fund 36)
        if (Da.FirstOrDefault(x => x.M.Spieler) is { } ich) FragtIhn(ich, Mitmachgrund.Todesfall, Frag(ich).Was switch { NachTodAntwort.MachtWeiter => Mitmachen.MachtMit, NachTodAntwort.BleibtUnten => Mitmachen.BleibtUnten, _ => Mitmachen.GehtHeim });
        if (!Chef.M.Spieler && Frag(Chef).Was != NachTodAntwort.MachtWeiter) { Schluss(Expeditionsstand.NachUnglueckSchluss); return; }
        int gefragt = 0, weg = 0; var ht = Da.Where(x => x.Hochtraeger).ToArray();
        foreach (var x in Da.Where(x => x.Nummer != Leiter && !x.M.Spieler).ToArray()) { var w = Frag(x).Was; Melde("berg.wer_macht_weiter", 10, x.Wo, new[] { x.Nummer }).Mit(("antwort", w), ("um_wen", tote[0].Wer)); if (x.Hochtraeger) { gefragt++; if (w != NachTodAntwort.MachtWeiter) { weg++; x.BleibtUnten = true; } } else if (w == NachTodAntwort.GehtHeim) WillHeim(x); else if (w == NachTodAntwort.BleibtUnten) x.BleibtUnten = true; }
        if (gefragt > 0 && !Krise.HochtraegerMachenWeiter(gefragt, weg)) foreach (var x in ht) x.BleibtUnten = true;
        if (Da.Count(x => !x.Hochtraeger && !x.BleibtUnten) < 2) SchlussVonSelbst(Expeditionsstand.NachUnglueckSchluss);
    }

    /// <summary>So viele Tage dauert es ungefähr noch, bis alles oben liegt und sie am Gipfel waren.</summary>
    /// <summary>So lange warten sie im Schnitt auf ein Fenster, bevor es zum Gipfel geht. ANNAHME: die Hälfte von dem, was sie unterwegs höchstens warten (EICHEN-C).</summary>
    private const double FensterTage = 3;
    public double RestTage(int? lager = null)
    {
        // Unten ist öfter gutes Wetter als oben, das weiß der Planer auch. Und wer schon weit oben steht, hat den Weg dorthin hinter sich (EICHEN-C, vorher galt überall 0,55 und der ganze Weg)
        double gaenge = 0, weg = 0; for (int i = 1; i <= Fest; i++) { if (i == lager) continue; double gut = Hoch(i) ? P.Aufbau.GutOben : P.Aufbau.GutUnten; gaenge += Kg(Fehlt(i)) / Math.Max(1, P.Aufbau.Traegt(5, (HoeheVon(i) + HoeheVon(i - 1)) / 2)) * (Hoch(i) ? 3 : 1.2) / gut; if (!Lager[i].Steht) weg += (Math.Max(0, P.Aufbau.Wegtage(Ueblich(i)) - Lager[i].Weg) + 1) / gut; }
        if (SieBauenNoch) weg = Math.Min(weg, Mitlauf!.AndereRest); int arbeiter = Math.Max(2, Da.Count(x => !x.BleibtUnten)), oben = Da.Where(x => !x.Hochtraeger && !x.BleibtUnten).Select(x => x.Wo).DefaultIfEmpty(0).Max();
        return Math.Max(gaenge / arbeiter, weg) + (Letztes == 0 ? 0 : Math.Max(1, P.Hoehe.Unterwegs(Plan.Basis, Plan.Hoehen, Letztes - 1).Count - oben) + 1) + 3 + (Hoch(Letztes) ? FensterTage : 0);
    }

    /// <summary>Die Etappe zu diesem Lager, wie der Leiter sie geplant hat. Mit dem tiefen Schnee von heute zu rechnen, hieße, dass er bis zum Ende der Expedition liegen bleibt. So kamen nach jedem großen Schneefall viel zu viele Tage heraus (FIX-18). Ältere Spielstände kennen die Zeiten nicht, dann gilt heute.</summary>
    private Etappenblick Ueblich(int lager) { var b = Berg.Etappe(lager - 1, Heute, false); return Plan.Stunden.Length == Letztes ? b with { Stunden = Math.Min(b.Stunden, Plan.Stunden[lager - 1]) } : b; }

    private void LagerWeg()
    {
        int z = _zerstoert.Max(); _zerstoert.Clear(); if (z > Fest) { if (Angriff is { } g) { g.Zurueck = true; g.Grund = Umkehrgrund.Verhaeltnisse; } return; } var chef = Jetzt(Chef);
        // Neu aufgebaut wird nach dem Sturm. Der Wind, der das Lager heute zerlegt hat, zählt für den Weg dorthin nicht (WETTER Punkt 1)
        var danach = Enumerable.Range(0, 10).Select(i => Heute.AddDays(i)).FirstOrDefault(d => Berg.Wetter(d) == Phase.Gut, Heute); var b = Berg.Etappe(z - 1, danach, false); double gef = E.Gefahr(chef, Sicht(b, chef, 2) with { Wetter = danach == Heute ? Sicht(b, chef, 2).Wetter : Bergwetter.Gut }); int fit = Uebrig.Leute; var wege = new List<Ausweg> { new(Auswegart.Reparieren, RestTage(), gef, 2) };
        // Was ein Lager zerstört, macht den Weg dorthin meist auch für ein paar Tage gefährlich. Das ist kein Grund heimzufahren: Er wartet, bis der Schnee sich gesetzt hat, und repariert dann. Ob es wirklich besser wird, sieht er jeden Morgen nach (P171, FIX-18)
        double sonst = Math.Min(gef, SonstGefahr(z - 1, chef)); if (sonst < gef) wege.Add(new(Auswegart.Abwarten, RestTage() + SetztSich, sonst, 2));
        if (Letztes > 1 && (z < Letztes ? b.Stunden + Berg.Etappe(z, danach, false).Stunden <= 9 * 1.1 : GehtVonTiefer(danach))) wege.Add(new(Auswegart.WenigerLager, RestTage(z), Math.Min(100, sonst + 8), z < Letztes ? 4 : 2)); wege.Add(new(Auswegart.NurEinGipfelteam, MitPlan(FuerEinTeam(), () => RestTage()), Math.Min(100, sonst + 4), 2));
        _andere = AndereRoute?.Invoke(this); if (_andere is { } r) wege.Add(new(Auswegart.AndereRoute, r.Plan.Aufbau.Mitte + r.MehrTage + 3, r.Gefahr, 2, AndereRoute: true));
        // Gipfel und Route sind zwei Ziele (P183): Wem der Gipfel viel wichtiger ist, dem steht die andere Route vorn, sonst steht sie ganz hinten
        if (Chef.M.Spieler) { LagerFrage = (z, Gewichte is { } gw && Krisenregeln.RouteWechseln(gw.Gipfel, gw.Route) == Routenwechsel.Gern ? wege.OrderByDescending(w => w.AndereRoute).ToList() : wege); return; }
        var (wahl, nein) = Krise.Waehle(chef, Uebrig, wege, Gewichte?.Gipfel ?? Chef.M.Ziel, _w.Uniform(-1, 1), route: Gewichte?.Route, umstand: Umstand(Chef, z - 1)); KeinAusweg = wahl is null ? nein : null; Waehle(z, wahl);
    }
    /// <summary>
    /// Nur noch ein Gipfelteam (P178): In jedes Lager kommt nur, was eine einzige Gruppe auf dem Weg hinauf braucht, ohne Helfer und ohne Vorräte für lange Arbeit. Was schon dort liegt, zählt mit. Vorher blieb alles wie im großen Plan und galt nur als ein Fünftel schneller (FIX-18).
    /// </summary>
    private Expeditionsplan FuerEinTeam()
    {
        int g = Math.Max(Allein ? 1 : 2, Plan.Gipfelgruppe); var eng = P.Lager.Bedarf(Plan.Bedarf.Length, -1, g, g, g, Plan.Flaschen, Reserve, FlascheKg, zusammen: true);
        return Plan with { Gipfelgruppen = 1, Bedarf = Plan.Bedarf.Select((q, i) => { var (m, r, f) = (Math.Min(q.MaterialKg, eng[i].MaterialKg), Math.Min(q.Rationen, eng[i].Rationen), Math.Min(q.Flaschen, eng[i].Flaschen)); return q with { Leute = Math.Min(q.Leute, eng[i].Leute), MaterialKg = m, Rationen = r, Flaschen = f, Kg = Kg((m, r, f)) }; }).ToArray() };
    }
    /// <summary>Rechnet etwas so aus, als gälte schon ein anderer Plan.</summary>
    private double MitPlan(Expeditionsplan plan, Func<double> was) { var alt = Plan; Plan = plan; try { return was(); } finally { Plan = alt; } }
    /// <summary>Warum der Leiter in der letzten Krise keinen Ausweg sah, je Ausweg der Grund. Null, solange es einen gab.</summary>
    public IReadOnlyList<(Ausweg Weg, Hinderungsgrund Warum)>? KeinAusweg { get; private set; }
    /// <summary>In zwei bis drei Tagen setzt sich tiefer Neuschnee (Konzept, Schneetabelle).</summary>
    private const double SetztSich = 3;
    /// <summary>Wie gefährlich ihm diese Etappe an den guten Tagen der letzten zwei Wochen vorkam, im Mittel. An einem schlechten Tag wäre er ohnehin nicht gegangen. Gab es keinen guten, weiß er nichts Schlechtes.</summary>
    private double SonstGefahr(int etappe, Person chef)
    {
        var l = Enumerable.Range(1, 14).Select(i => Heute.AddDays(-i)).Where(d => d >= Beginn && Berg.Wetter(d) == Phase.Gut).Select(d => E.Gefahr(chef, Sicht(Berg.Etappe(etappe, d, false), chef, 2) with { Wetter = Bergwetter.Gut })).Order().ToArray(); return l.Length == 0 ? 0 : l[l.Length / 2];
    }
    /// <summary>Das letzte Lager ist weg: Kämen wenigstens zwei auch aus dem Lager darunter an einem Tag hinauf und zurück? Es gelten der längste Gipfeltag, den der Planer zulässt, und ihre Kraft.</summary>
    private bool GehtVonTiefer(DateOnly tag)
    {
        var u = Berg.Etappe(Letztes - 1, tag, Plan.Flaschen); var o = Berg.Etappe(Letztes, tag, Plan.Flaschen);
        return Da.Count(x => !x.Hochtraeger && !x.BleibtUnten && !Schwer(x) && u.Auf(Tempo(x)) + o.Auf(Tempo(x)) + u.Ab(Tempo(x)) + o.Ab(Tempo(x)) <= P.Lager.GipfeltagNotfalls
            && Kraft(x, Letztes - 1, Letztes, u.Auf(Tempo(x)), .3, u, MitFlasche(x)) + Kraft(x, Letztes, Letztes - 1, u.Ab(Tempo(x)), .1, u, MitFlasche(x), true) + Kraft(x, Letztes, Letztes + 1, o.Auf(Tempo(x)), .3, o, MitFlasche(x)) + Kraft(x, Letztes + 1, Letztes, o.Ab(Tempo(x)), .1, o, MitFlasche(x), true) <= VolleKraft - Basislager.BleibtUebrig) >= 2;
    }
    private Routenplan? _andere;
    /// <summary>Ein Lager ist weg, und der Spieler leitet: Das sind die Auswege. Er entscheidet mit <see cref="Waehle"/>, null heißt Schluss.</summary>
    public (int Lager, IReadOnlyList<Ausweg> Wege)? LagerFrage { get; private set; }
    public void Waehle(int z, Ausweg? weg)
    {
        LagerFrage = null; if (weg is null || weg.Art == Auswegart.Schluss) { if (Leute.Any(l => l.WarOben)) Schluss(Expeditionsstand.Fertig); else if (!Chef.M.Spieler && KleineresZiel?.Invoke(this) is { } klein) GibAuf(klein); /* reicht es für keine Route, nimmt er ein kleineres Ziel (P171) */ else Schluss(Expeditionsstand.KriseOhneAusweg); return; } if (weg.Art == Auswegart.AndereRoute && (_andere ?? AndereRoute?.Invoke(this)) is { } r) { Umstellen(r); return; } Melde("berg.plan_geaendert", 9, 0, new[] { Leiter }).Mit(("grund", "lager_weg"), ("neu", weg.Art), ("von_lager", z));
        if (weg.Art == Auswegart.WenigerLager && Letztes > 1) { Lager[z].GibAn(Lager[z - 1]); /* was dort noch liegt, kommt ins Lager darunter (FIX-13, Fund 57) */ Lager.RemoveAt(z); foreach (var x in Leute) { if (x.Wo >= z) x.Wo--; if (x.GemeldetWo >= z) x.GemeldetWo--; if (x.Gesehen is { } gs && gs.Wo >= z) x.Gesehen = (gs.Wo - 1, gs.Tag); if (x.RundeZiel >= z) x.RundeZiel--; if (x.Vermisst is { } v && v.Von >= z) x.Vermisst = v with { Von = v.Von - 1 }; } T(z); Berg.OhneLager(z); Berg.SeileNurBis(SeilBis); Angriff = null; }
        else if (weg.Art == Auswegart.NurEinGipfelteam) Plan = FuerEinTeam();
        void T(int n) { var l = Plan.Lager.ToList(); l.RemoveAt(n - 1); var be = Plan.Bedarf.ToList(); if (n == be.Count && n > 1) be[n - 2] = be[n - 1]; /* von dort geht es jetzt zum Gipfel, also gehört alles dafür dorthin */ be.RemoveAt(n - 1); var h = Plan.Hoehen.ToList(); h.RemoveAt(n - 1); var st = Plan.Stunden.ToList(); if (st.Count == h.Count + 1) { if (n < st.Count) st[n] += st[n - 1]; st.RemoveAt(n - 1); } Plan = Plan with { Stunden = st.ToArray(), Lager = l, Bedarf = be.ToArray(), Hoehen = h.ToArray(), Gross = Math.Min(Plan.Gross >= n ? Plan.Gross - 1 : Plan.Gross, Math.Max(0, l.Count - 1)) }; }
    }

    /// <summary>Kommt dem Leiter die nächste Etappe zu gefährlich vor, wartet er. Nach 14 Tagen wird es nicht mehr besser (P171).</summary>
    private void ZuGefaehrlich()
    {
        int e = Math.Min(NaechstesLager, Lager.Count) - 1; if (Chef.M.Spieler || e >= Letztes || Berg.Wetter(Heute) == Phase.Sturm) return; var chef = Jetzt(Chef); chef.Energie = 80; var weg = Berg.Etappe(e, Heute, false); bool keiner = NaechstesLager <= Letztes && Da.All(t => t.M.Wer[weg.Eis ? Faehigkeit.Eis : Faehigkeit.Fels] < weg.Schwerste + 1);          // kann hier niemand Seile legen, hilft nur eine andere Route
        if (!keiner && TrautSich(Chef, 0, e + 1)) { _ungefaehrlich = 0; return; } _pauseBis = Math.Max(_pauseBis, TagNr + 1); if (Berg.Wetter(Heute) != Phase.Gut) return;
        // Starre Leiter halten am Plan fest, bis es nicht mehr anders geht, anpassungsfähige ändern ihn sofort (P171, FIX-15 D). Sofort nur einmal, sonst geht es zwischen zwei Routen hin und her
        bool sofort = !_sofortGewechselt && chef.Wesen.Hat(Entscheiden.Wesen.Anpassungsfaehig); if (++_ungefaehrlich < GefahrTage && !sofort) return;          // bei schlechtem Wetter warten sie auch, aufgeben tun sie erst nach vielen guten Tagen (EICHEN-Q)
        if (AndereRoute?.Invoke(this) is { } r && r.Gefahr <= E.Grenze(chef, Umstand(Chef, e)) && (r.Plan.Aufbau.Mitte + r.MehrTage) * (1 + L.Reserve(chef)) <= TageUebrig) { if (_ungefaehrlich < GefahrTage) _sofortGewechselt = true; Umstellen(r); } else if (_ungefaehrlich >= GefahrTage) Schluss(Expeditionsstand.ZuGefaehrlich);
    }

    // ---- Zum Gipfel (P177, P236, P237) -------------------------------------------------------------------------------------------------------------------------------

    private int[] GipfelWeg => Letztes == 0 ? Array.Empty<int>() : P.Hoehe.Unterwegs(Plan.Basis, Plan.Hoehen, Letztes - 1).Select(i => i + 1).Append(Fest).Append(Letztes).Distinct().Order().ToArray();
    private Anwaerter Als(Expeditionsteilnehmer x, Etappenblick b) { var p = Jetzt(x); p.Energie = 100; return new(p, x.M.Koerper.Obergrenze, b.Schwerste < 3 ? 0 : Math.Min(b.Schwerste - p[b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels], Frei == false && !b.Eis && b.Haken > 0 && Hakenregeln is not null ? b.Haken - MitHaken(x) : 99), x.M.Ziel, x.Versprochen); }

    /// <summary>Kann er es ohne Flasche überhaupt, wenn das Team keine hat? Die Regel steht in <see cref="Flaschenwahl"/>. Ohne sie (in Rechenproben) gilt es als geschafft.</summary>
    internal Func<Expeditionsteilnehmer, double, bool>? KannOhne { get; set; }
    private bool KannSoHoch(Expeditionsteilnehmer x) => MitFlasche(x) || KannOhne?.Invoke(x, Gipfelhoehe) != false;
    private void GehtEsLos()
    {
        if (!Bereit || TagNr < _naechsterAngriff || TagNr < _pauseBis || SelbstEinteilen && Chef.M.Spieler || HaeltSichDaran) return; var weg = GipfelWeg; int rest = weg.Length + 3; var b = Berg.Etappe(Letztes, Heute, Plan.Flaschen); var chef = Jetzt(Chef);
        var kl = Da.Where(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && DarfHinauf(x) && x.TrauertBis <= TagNr && HaeltFuerMoeglich(x) && (x.M.Spieler || KannSoHoch(x)) && (x.Wo <= Plan.Gross + 1 || HoeheVon(x.Wo) <= WartenBis) && x.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh && L.MachtNochMit(Jetzt(x), chef) == Mitmachen.MachtMit).ToList();
        // Auch wenn alle Lager stehen, sieht sich der Leiter jeden Tag den ganzen Weg an, mit denselben Grenzen wie beim Aufbau. Nach 14 Tagen wird es nicht mehr besser (P171, EICHEN-N Punkt 2). Leitet der Spieler, sagt ihm das seine Figur, und er kann trotzdem jemanden schicken
        if (Letztes > 0 && kl.Count > 0) { if (TrautSich(Chef, 0, Letztes + 1)) _ungefaehrlich = 0; else { if (++_ungefaehrlich >= GefahrTage) SchlussVonSelbst(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.ZuGefaehrlich); return; } }
        // Jeder entscheidet für sich, ob er sich den Weg heute zutraut, und ruht nach einem Versuch vier Tage (EICHEN-N Punkte 3 und 4). Den Spieler hält dabei niemand zurück
        var heute = kl.Where(x => !RuhtNachVersuch(x) && (x.M.Spieler || x == Chef || TrautSich(x, 0, Letztes + 1))).ToList(); var fertig = heute.Where(x => !BrauchtRunde(x) && x.M.Koerper.Energie >= 60).ToList();
        var begleitet = kl.Count == 1 && heute.Count == 1 ? Begleiter(heute[0]) : null; if (kl.Count == 1 && (begleitet is null || fertig.Count == 0) && TageUebrig > rest && Begleiter(kl[0], true) is not null) return;
        if (fertig.Count < 2 && begleitet is null) { if (TageUebrig > rest + 4 && kl.Count >= 2) return; fertig = heute; }                     // noch nicht angepasst, aber es ist noch Zeit
        // Ohne Flasche gehen die, denen der Gipfeltag am wenigsten Kraft kostet. Ein Schwächerer am Seil hielte die Stärkeren auf (EICHEN-C)
        if (Plan.Flaschen && Plan.Ohne.Count > 0 && Gipfelhoehe > Basislager.FlascheAb) { var frei = Berg.Etappe(Letztes, Heute, false); var ohne = fertig.Where(OhneLuft).ToList(); if (ohne.Count > 2) { var kostet = ohne.ToDictionary(x => x, x => Kosten(x, frei.Auf(Tempo(x)), frei.Ab(Tempo(x)), frei) / x.M.Koerper.Obergrenze); double grenze = kostet.Values.Order().ElementAt(1) * SchwaecherHoechstens; fertig = fertig.Where(x => !OhneLuft(x) || kostet[x] <= grenze || x.Versprochen).ToList(); } }      // dasselbe für die, die in einem gemischten Team ohne gehen
        if (!Plan.Flaschen && Gipfelhoehe > Basislager.FlascheAb && fertig.Count > 2) { var kostet = fertig.ToDictionary(x => x, x => Kosten(x, b.Auf(Tempo(x)), b.Ab(Tempo(x)), b) / x.M.Koerper.Obergrenze); double grenze = kostet.Values.Order().ElementAt(1) * SchwaecherHoechstens; fertig = fertig.Where(x => kostet[x] <= grenze || x.Versprochen).ToList(); }
        // Losgeschickt wird nach der Vorhersage, mit dem Wind am Gipfel. Diese Zeile war seit EICHEN-D aus Versehen weg, der Leiter schickte seitdem jeden Tag los (EICHEN-N Punkt 6)
        var vh = Berg.Gipfelvorhersage(Heute, VorhersageTage, weg.Length, chef[Faehigkeit.Risiko]); var start = L.Start(chef, vh, weg.Length, TageUebrig, rest); if (start == Gipfelstart.Warten && !WartetWeiterOben(vh, weg)) return; if (start == Gipfelstart.ZuSpaet) { SchlussVonSelbst(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.ZeitVorbei); return; }
        var anw = fertig.Select(x => Als(x, b)).ToArray(); int leitet = fertig.FindIndex(x => x.Nummer == Leiter); var reihe = P.Gipfel.Reihenfolge(chef, anw, leitet, b.Eis, NurDieExpedition); int helfer = Da.Count() >= 8 ? 2 : 0;
        int n = P.Gipfel.WieViele(reihe.Count, Da.Count(), Gelaende, Plan.Lager.Count > 0 && Plan.Lager[^1].Eng, Letztes == 0 ? null : Math.Max(2, Math.Min(Schlafplaetze(Fest) - (Fest < Letztes ? 0 : helfer), Voll ? 99 : ReichtFuer))); // Mit Flaschen gehen nur so viele, wie oben Flaschen für sie liegen, zwei für jeden (P176, EICHEN-D)
        int mitLuft = Plan.Flaschen && Letztes > 0 && HoeheVon(Letztes) > Basislager.FlascheAb ? Math.Max(2, (int)(Lager[Fest].Flaschen / 2)) : int.MaxValue; bool gemischt = reihe.Any(i => OhneLuft(fertig[i])) && reihe.Any(i => !OhneLuft(fertig[i])); if (reihe.Any(i => !OhneLuft(fertig[i])) && !gemischt) n = Math.Min(n, mitLuft);
        var team = gemischt ? Seilschaften(reihe, anw, fertig, n, mitLuft) : P.Gipfel.Team(reihe, anw, n);
        if (team.Count == 0 && Allein && fertig.FindIndex(x => x.Nummer == Leiter) is >= 0 and var ich) team = new[] { ich };
        // Der letzte Gast und wem ein Platz versprochen ist, geht mit einem Begleiter (EICHEN-N Punkt 1)
        int? fuehrt = team.Count == 0 && begleitet is not null && fertig.Count == 1 && start == Gipfelstart.Los && P.Gipfel.KommtInFrage(anw[0]) ? begleitet.Nummer : null; if (fuehrt is not null) team = new[] { 0 };
        if (fuehrt is null && team.Count > 0 && team.All(i => NurGast(fertig[i]))) { if (GastFuehrer() is not { } gf) return; fuehrt = gf.Nummer; }
        // Schluss ist erst, wenn keine zwei mehr können und wollen. Sind sie nur gerade hoch oben beim Tragen oder trauern, warten sie (EICHEN-D, am Lhotse zogen sie deshalb ab, bevor es einer versucht hatte)
        if (team.Count == 0) { /* Sind die anderen nur müde, oben oder krank, wird gewartet (FIX-13, Fund 29) */ var nochDa = Da.Where(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && DarfHinauf(x) && HaeltFuerMoeglich(x) && (x.M.Spieler || KannSoHoch(x)) && L.MachtNochMit(Jetzt(x), chef) == Mitmachen.MachtMit).Take(2).ToArray(); bool nochAndere = TageUebrig > rest + 4 && (nochDa.Length == 2 || nochDa.Length == 1 && Begleiter(nochDa[0], true) is not null); if (nochAndere) return; if (kl.Count == 1 && kl[0].Nummer == Leiter && FragtAllein()) return; SchlussVonSelbst(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.KeinerMehrFuerDenGipfel); return; }
        var leute = team.Select(i => fertig[i].Nummer).Concat(fuehrt is int fu ? new[] { fu } : Array.Empty<int>()).ToArray(); var hilf = Da.Where(x => !leute.Contains(x.Nummer) && !NurGast(x) && KannArbeiten(x)).OrderBy(x => x.Rolle == Bergaufgabe.Helfer ? 0 : x.Hochtraeger ? 1 : 2).ThenByDescending(x => x.M.Koerper.Koennen(Faehigkeit.Hoehe)).Take(helfer).Select(x => x.Nummer).ToArray();
        Melde("berg.gutes_wetter_kommt", 7, 0, new[] { Leiter }); foreach (int i in leute) { Melde("berg.gipfelteam", 7, 0, new[] { i }).Mit(("leute", leute.Length), ("mit", leute.Length > 1 ? leute.First(o => o != i) : null), ("tage", GipfelWeg.Length)); Folge(i, Leiter, Folgeart.AufgabeZugetraut); } SchwererTag(Tourlage.Gipfelteam, Da.Where(x => !x.Hochtraeger)); foreach (var x in fertig.Where(x => !leute.Contains(x.Nummer) && x.M.Ziel >= Zielgewicht.Gross)) { x.Enttaeuscht = true; Melde("berg.nicht_im_gipfelteam", 7, 0, new[] { x.Nummer }).Mit(("grund", hilf.Contains(x.Nummer) ? "helfer" : !P.Gipfel.KommtInFrage(Als(x, b)) ? "nicht_fit" : "andere_staerker"), ("reserve", hilf.Contains(x.Nummer))); }
        foreach (var x in fertig) if (x.Versprochen && !leute.Contains(x.Nummer)) BrichtVersprechen(x, b);
        if (Gipfelwahl.Unfair(team, reihe, anw, leitet, b.Eis)) foreach (var x in fertig.Where(x => !leute.Contains(x.Nummer))) Unfair(x, leute, b);
        Los(leute, hilf);
    }
    /// <summary>
    /// Ein Gipfelteam aus Leuten mit und ohne Flasche (EICHEN-P Punkt 2). Wer ohne geht, ist viel langsamer, deshalb gehören sie in eigene Seilschaften. Ab vier Leuten gehen zwei zugleich, sonst geht zuerst die Art, zu der der Beste gehört, und die anderen sind beim nächsten Mal dran.
    /// Ist einer der Einzige seiner Art, geht er mit den anderen.
    /// </summary>
    private IReadOnlyList<int> Seilschaften(IReadOnlyList<int> reihe, IReadOnlyList<Anwaerter> anw, IReadOnlyList<Expeditionsteilnehmer> wer, int n, int mitLuft)
    {
        var ohne = reihe.Where(i => OhneLuft(wer[i])).ToList(); var mit = reihe.Where(i => !OhneLuft(wer[i])).ToList(); bool ohneVorn = OhneLuft(wer[reihe[0]]); IReadOnlyList<int> Team(List<int> l, int k) => k < 1 ? Array.Empty<int>() : P.Gipfel.Team(l, anw, k);
        if (ohne.Count >= 2 && mit.Count >= 2)
        {
            if (n < 4) return ohneVorn ? Team(ohne, n) : Team(mit, Math.Min(n, mitLuft)); int o = Math.Clamp((int)Math.Round(n * (double)ohne.Count / reihe.Count), 2, n - 2); return Team(mit, Math.Min(n - o, mitLuft)).Concat(Team(ohne, o)).ToArray();
        }
        // Nur einer geht anders als die anderen: Er kommt mit, wenn Platz ist, oder wenn er der Beste ist
        return mit.Count > mitLuft ? Team(reihe.Where(i => OhneLuft(wer[i]) || mit.IndexOf(i) < mitLuft).ToList(), n) : Team(reihe.ToList(), n);
    }
    /// <summary>
    /// Bis rund 6.500 m lässt sich mehrere Tage warten, und von dort ist der Weg zum Gipfel kürzer (P177). Ist das Fenster von ganz unten nicht abzusehen, ziehen sie schon einmal so weit hinauf, solange kein Sturm angesagt ist (EICHEN-C).
    /// ANNAHME: Es lohnt sich ab zwei Tagen kürzerem Weg, und dort oben liegt Essen für drei Tage.
    /// </summary>
    private bool WartetWeiterOben(IReadOnlyList<Phase> vh, int[] weg) { int w = Warteplatz(weg); return w >= 1 && Lager[weg[w]].Rationen >= 6 && vh.Take(w + 1).All(p => p == Phase.Gut); }
    /// <summary>Der wievielte Halt auf dem Weg das höchste Lager bis 6.500 m ist, -1 ohne.</summary>
    private int Warteplatz(int[] weg) { int w = -1; for (int i = 0; i < weg.Length - 1; i++) if (weg[i] <= Fest && HoeheVon(weg[i]) <= WartenBis) w = i; return w; }
    private const double SchwaecherHoechstens = 1.15, WartenBis = 6500; private const int UntenHoechstens = 6;
    /// <summary>Sitzen sie dort und das Fenster ist noch nicht da?</summary>
    private bool WartetAufsFenster(Gipfelangriff an, int wo)
    {
        if (an.Aufgebrochen || an.Zurueck || Chef.M.Spieler && SelbstEinteilen) return false; int w = Warteplatz(an.Weg); if (w < 0 || wo != an.Weg[w]) return false; var chef = Jetzt(Chef); int hin = an.Weg.Length - 1 - w;
        if (L.Start(chef, Berg.Gipfelvorhersage(Heute, 8, hin, chef[Faehigkeit.Risiko]), hin, TageUebrig, hin + 3) != Gipfelstart.Warten) { an.Aufgebrochen = true; return false; }
        if (++an.UntenGewartet > UntenHoechstens) { an.Zurueck = true; an.Grund = Umkehrgrund.Wetter; } return true;
    }
    private void Los(int[] leute, int[] helfer) { if (MussWarten != Wortgrund.Keiner) Mitlauf!.Gebrochen = true; /* wer vorher losgeht, bricht sein Wort (P235) */ Angriff = new Gipfelangriff { Leute = leute, Helfer = helfer, Weg = GipfelWeg }; foreach (var x in leute.Select(Von)) { x.RundeZiel = -1; x.Pause = 0; } }

    /// <summary>
    /// Der Spieler leitet und stellt das Gipfelteam selbst zusammen oder stellt den Vorschlag seiner Figur um (P236). Ab jetzt gehen diese Leute hinauf. Lässt er Bessere unten, merken die sich das.
    /// </summary>
    /// <returns>Falsch, wenn es das letzte Lager noch nicht gibt oder jemand nicht da ist.</returns>
    public bool SchickeZumGipfel(IReadOnlyList<int> leute, IReadOnlyList<int>? helfer = null)
    {
        if (Endet || leute.Count == 0 || NaechstesLager <= Letztes || leute.Concat(helfer ?? Array.Empty<int>()).Any(n => Leute.All(l => l.Nummer != n || !l.Da))) return false;
        // Wer es für unmöglich hält und dem Spieler nicht genug vertraut, sagt ab (P195)
        foreach (int n in leute) if (!HaeltFuerMoeglich(Von(n))) LehntDemLeiterAb(n, Von(n).Wo)?.Mit(("grund", "unmoeglich"), ("arbeit", Tagwerk.Gipfelgang)); leute = leute.Where(n => HaeltFuerMoeglich(Von(n))).ToArray(); if (leute.Count == 0) return false; var b = Berg.Etappe(Letztes, Heute, Plan.Flaschen); Los(leute.ToArray(), helfer?.ToArray() ?? Array.Empty<int>()); if (Angriff is { } an && Chef.M.Spieler) an.Aufgebrochen = true;          /* wer sie selbst schickt, will nicht erst auf besseres Wetter warten */ foreach (int i in leute) { Melde("berg.gipfelteam", 7, 0, new[] { i }).Mit(("leute", leute.Count), ("mit", leute.Count > 1 ? leute.First(o => o != i) : null), ("tage", GipfelWeg.Length)); Folge(i, Leiter, Folgeart.AufgabeZugetraut); } SchwererTag(Tourlage.Gipfelteam, Da.Where(x => !x.Hochtraeger));
        var wollen = Da.Where(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && x.Nummer != Leiter && P.Gipfel.KommtInFrage(Als(x, b))).ToArray(); /* FIX-20: auch wer gar nicht in Frage käme, zählt mit, sonst fand es keiner unfair, wenn gerade die Schwächsten gingen */ double schlechtester = leute.Select(Von).Where(x => !x.Versprochen).Select(x => Gipfelwahl.Wert(Als(x, b), b.Eis)).DefaultIfEmpty(100).Min(); foreach (var x in wollen) if (!leute.Contains(x.Nummer) && Gipfelwahl.Wert(Als(x, b), b.Eis) > schlechtester + 1e-9) Unfair(x, leute, b);
        foreach (var x in Da) if (x.Versprochen && !x.WarOben && x.Nummer != Leiter && !leute.Contains(x.Nummer)) BrichtVersprechen(x, b); return true;
    }
    private readonly HashSet<int> _gebrochen = new();
    /// <summary>
    /// Ihm war ein Platz im Gipfelteam versprochen, und er ist nicht dabei (P234). Ohne guten Grund ist das ein gebrochenes Wort. Ist er verletzt oder zu schwach, sieht er es ein oder nicht, dann zählt es halb.
    /// </summary>
    private void BrichtVersprechen(Expeditionsteilnehmer x, Etappenblick b)
    {
        if (_gebrochen.Contains(x.Nummer)) return; var k = x.M.Koerper; var s = Koerperregeln.Schlimmste(k); if (s >= Stufe.Schwer || k.Gehen.Kann != Kann.Selbst) return; bool eigen = x.M.Wesen.Hat(Wesen.Stur | Wesen.Stolz | Wesen.Egoistisch), traum = x.M.Ziel == Zielgewicht.Traum;
        bool grund = s != Stufe.Keine || !P.Gipfel.KommtInFrage(Als(x, b)); if (grund && (s == Stufe.Mittel ? !(eigen && traum) : !eigen && !traum && Jetzt(x).Vertrauen(Jetzt(Chef)) >= 50)) return;
        _gebrochen.Add(x.Nummer); Melde("berg.versprechen_gebrochen", 7, 0, new[] { Leiter }).Mit(("um_wen", x.Nummer), ("grund", grund ? "nicht_fit" : "andere_staerker")); Folge(Leiter, x.Nummer, Folgeart.AbspracheGebrochen, grund ? .5 : 1);
    }
    /// <summary>Er kam unfair nicht ins Gipfelteam. Das trägt er dem Leiter nach und denen, die schlechter sind und trotzdem gehen (P130).</summary>
    private void Unfair(Expeditionsteilnehmer x, IReadOnlyList<int> team, Etappenblick b) { Folge(x.Nummer, Leiter, Folgeart.UnfaireAuswahl); double w = Gipfelwahl.Wert(Als(x, b), b.Eis); foreach (int n in team) if (n != x.Nummer && Gipfelwahl.Wert(Als(Von(n), b), b.Eis) < w) Folge(x.Nummer, n, Folgeart.PlatzBekommen); }
    /// <summary>Der Spieler leitet und ruft das Gipfelteam zurück.</summary>
    public void RufeZurueck() { if (Angriff is { } a) { a.Zurueck = true; a.Grund = Umkehrgrund.Gerufen; } }
    /// <summary>Der Spieler leitet und bricht die Expedition ab.</summary>
    public void BrichAb() => Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.Abgebrochen);
    /// <summary>Er leitet für einen Verein oder den Staat oder klettert nicht selbst, dann nimmt er immer die Besten.</summary>
    public bool NurDieExpedition { get; init; }

    /// <summary>Oben im letzten Lager: warten auf Wetter, aber nicht länger, als die Höhe es zulässt.</summary>
    private void Oben_(Gipfelangriff an, Expeditionsteilnehmer[] team)
    {
        if (an.Zurueck) return; if (team.Any(x => x.M.Koerper.Hoehenkrankheit >= 46 || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel || Schwer(x)) || team.Length < 2 && Leute.Count > 1 && !Allein) { an.Zurueck = true; an.Grund = team.Any(x => x.M.Koerper.Leiden.Any(l => Koerperregeln.IstVerletzung(l.Art) && l.Stufe >= Stufe.Mittel)) ? Umkehrgrund.Unfall : Umkehrgrund.Krank; return; }
        int wo = team.Min(x => x.Wo); if (!(wo == Letztes && Gipfelwetter) && team.Any(x => MussHinunter(x))) { an.Zurueck = true; an.Grund = Umkehrgrund.Kraft; return; } if (wo < Letztes && KommtNichtWeiter(an, team, wo)) return; an.WartetHeute = WartetAufsFenster(an, wo); if (an.WartetHeute || an.Zurueck) return; if (wo < Letztes && WegZuGefaehrlich(an, team, wo)) { an.WartetHeute = true; return; } if (wo < Letztes) { if (wo > Plan.Gross + 1 && team.All(x => x.Heute == Tagwerk.Ruhen) && ++an.Gewartet > 3) { an.Zurueck = true; an.Grund = WetterReicht(Letztes) ? Umkehrgrund.Kraft : Umkehrgrund.Wetter; } return; } if (Gipfelwetter) return; WartetOben(an, team);
    }
    /// <summary>
    /// Ausgeruht, und trotzdem reicht die Kraft nicht bis ins nächste Lager: Warten hilft dann nicht (FIX-13, Fund 29, vorher saßen sie so bis zum Ende der Zeit). Nach drei solchen Tagen geht, wer es nicht schafft, aus dem Gipfelteam, die anderen gehen weiter.
    /// ANNAHME: drei Tage, so lange warten sie auch sonst auf bessere Verhältnisse.
    /// </summary>
    private bool KommtNichtWeiter(Gipfelangriff an, Expeditionsteilnehmer[] team, int wo)
    {
        var schwach = team.Where(x => x.Wo == wo && x.M.Koerper.Energie >= .95 * x.M.Koerper.Obergrenze && !Schafft(x, wo, wo + 1, .3, false)).ToArray(); if (schwach.Length == 0) { an.Festgesessen = 0; return false; }
        if (Berg.Wetter(Heute) != Phase.Gut || ++an.Festgesessen <= 3) return false; an.Festgesessen = 0; foreach (var x in schwach) Melde("berg.umkehr", 7, wo, werte: new[] { Ort(wo + 1) }, dazu: new[] { x.Nummer }).Mit(("grund", Umkehrgrund.Kraft));
        an.Leute = an.Leute.Where(n => schwach.All(x => x.Nummer != n)).ToArray(); int noch = team.Length - schwach.Length; if (noch >= (Allein || Leute.Count == 1 ? 1 : 2)) { foreach (var x in schwach) SteigtAus(x); return false; } an.Leute = an.Leute.Concat(schwach.Select(x => x.Nummer)).ToArray(); an.Zurueck = true; an.Grund = Umkehrgrund.Kraft; return true;
    }
    /// <summary>Noch eine Nacht im letzten Lager, rund um 8.000 m also höchstens eine oder zwei (P177). Danach geht es hinunter.</summary>
    private bool WartetOben(Gipfelangriff an, IReadOnlyCollection<Expeditionsteilnehmer> team, bool zuSchwach = false)
    {
        int leute = team.Count, mit = team.Count(MitFlasche); double essen = Letztes == 0 ? 99 : Lager[Letztes].Rationen / leute, luft = mit > 0 ? Lager[Letztes].Flaschen / mit / 1.5 - 1 : 0; if (L.WieLangeWarten(HoeheVon(Letztes), essen, luft) is { } t && an.ObenGewartet++ >= t) { an.Zurueck = true; an.Grund = zuSchwach ? Umkehrgrund.Kraft : !Gipfelwetter ? Umkehrgrund.Wetter : essen < 1.5 ? Umkehrgrund.Vorraete : Umkehrgrund.Kraft; } return !an.Zurueck;
    }

    /// <summary>Wie jeder Gipfelversuch ausging, der Reihe nach. Keiner heißt, sie waren oben.</summary>
    public List<Umkehrgrund> Umgekehrt { get; } = new();
    private void NachVersuch(Gipfelangriff an)
    {
        Angriff = null; Merke(an); if (Endet || Fragt is not null) return;
        // Der Spieler leitet: Nach dem ersten Gipfel sagt er, ob es weitergeht (EICHEN-N Punkt 1)
        if (Gipfel.Count > 0 && !_nachGipfelGefragt && Chef.M.Spieler && Chef.Da && TageUebrig > 0) { _nachGipfelGefragt = true; Fragt = Expeditionsstand.Fertig; return; }
        WerNoch();
    }
    /// <summary>Was vom Versuch bleibt, und jeder überlegt, ob er noch einmal will.</summary>
    private void Merke(Gipfelangriff an)
    {
        if (!an.Geschafft && an.Grund != Umkehrgrund.Keiner && Da.Any() && Ereignisse.All(e => e.Kennung != "berg.umkehr")) Melde("berg.gipfelgang_abgesagt", 8, 0, new[] { Leiter }, dazu: an.Leute).Mit(("grund", an.Grund), ("aufgebrochen", an.Aufgebrochen));
        Versuche++; Umgekehrt.Add(an.Geschafft ? Umkehrgrund.Keiner : an.Grund); if (!an.Geschafft) foreach (var x in an.Leute.Select(Von).Where(x => x.Da)) G.Erlebt(x.M.Koerper, x.M.Gemuet, x.M.Wesen, Erlebnis.ZielNichtGeschafft, Uhr(8), _w, (int)x.M.Ziel); FragtNachVersuch(an);
    }
    private void WerNoch()
    {
        var chef = Jetzt(Chef); var wer = Da.Where(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && DarfHinauf(x)).ToArray(); var leute = wer.Select(x => { var p = Jetzt(x); return (p, x.M.Koerper.Obergrenze); }).ToArray(); bool frisch = wer.Count(x => !RuhtNachVersuch(x) && L.FitFuerGipfel(Jetzt(x), x.M.Koerper.Obergrenze)) >= 2;
        var noch = L.ZweiterVersuch(chef, Uebrig with { Flaschen = wer.Any(MitFlasche) ? Lager.Sum(l => l.Flaschen) : 99 }, GipfelWeg.Length + 3, wer.Any(MitFlasche) ? 6 : 0, leute, frisch, Leute.Count == 1 || Allein || wer.Length == 1 && Begleiter(wer[0], true) is not null);
        // Ist der Spieler nur Mitglied und darf fragen, bleibt ihm dafür ein Tag, bevor sie abbauen
        if (noch.Count == 0 && Da.Any(x => x.M.Spieler && DarfFragen(x.Nummer)) && TageUebrig > GipfelWeg.Length + 7) { _naechsterAngriff = TagNr + 1; return; }
        if (noch.Count == 0) { SchlussVonSelbst(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : TageUebrig < GipfelWeg.Length + 7 ? Expeditionsstand.ZeitVorbei : Expeditionsstand.KeinerMehrFuerDenGipfel); return; } _naechsterAngriff = TagNr;          // geruht wird jeder für sich
    }

    // ---- Heim (P181, P184) --------------------------------------------------------------------------------------------------------------------------------------------

    private void Baue(List<Expeditionsteilnehmer> t, int lager) { if (lager is > 0 && lager <= Letztes) { Lager[lager].Steht = false; Melde("berg.abbau", 12, lager, werte: new[] { Ort(lager) }, dazu: Nr(t)); } }

    /// <summary>Was sie herunterholen, was oben bleibt und wie es heimgeht. Erst, wenn die Expedition zu Ende ist.</summary>
    public (IReadOnlyList<(int Lager, double Kg)> Holt, IReadOnlyList<(int Lager, double Kg)> Bleibt, int Traeger, int Wartetage, int Gehtage, int Tiere, int Getragen) Heimweg(double tageBisBestellt = 0, bool funk = false, Marschregeln? marsch = null, Tragtier tier = Tragtier.Keins)
    {
        var chef = Jetzt(Chef.M.Lebt ? Chef : Leute.First(l => l.M.Lebt)); var oben = Enumerable.Range(1, Letztes).Reverse().Where(i => Lager[i].Steht).Select(i => { var b = Berg.Etappe(i - 1, Heute, false); return new Leiterregeln.Abbaulager(i, Lager[i].MaterialKg + Lager[i].Flaschen * FlascheKg, E.Gefahr(chef, Sicht(b, chef, 2)), 1); }).ToArray();
        var (holt, bleibt) = L.Abbauen(chef, oben, Math.Max(0, TageUebrig), Da.Select(Jetzt).ToArray()); foreach (var (i, _) in holt) Melde("berg.abbau", 12, i, werte: new[] { Ort(i) });
        int getragen = Da.Count(x => x.M.Koerper.Gehen.Kann == Kann.GehtNicht), geht = Da.Count(x => x.M.Koerper.Gehen.Kann == Kann.NurGestuetzt); var (tr, tiere, warten, gehen) = L.Rueckmarsch(Gehtage, Lager[0].MaterialKg + holt.Sum(h => h.Kg), getragen, geht, tageBisBestellt, funk, marsch, tier); return (holt, bleibt, tr, warten, gehen, tiere, Math.Min(tiere, getragen));
    }

    // ---- Der Spieler als Mitglied (P68, P119) -----------------------------------------------------------------------------------------------------------------------------

    private readonly Dictionary<(int, int), (int Lage, bool Ja, Absagegrund Grund)> _gefragt = new();
    /// <summary>Jemand meldet sich statt eines anderen, für eine Gruppe oder den Gipfel. Gewürfelt wird erst wieder, wenn sich etwas geändert hat.</summary>
    public (bool Ja, Absagegrund Grund) MeldetSich(int wer, int statt)
    {
        var x = Von(wer); var b = Berg.Etappe(Letztes, Heute, MitFlasche(x)); var chef = Jetzt(Chef); var a = Als(x, b); var o = Als(Von(statt), b); double v = chef.Vertrauen(Jetzt(x)); double w = Gipfelwahl.Wert(a, b.Eis), wo = Gipfelwahl.Wert(o, b.Eis);
        int lage = 0; foreach (int teil in new[] { (int)(x.M.Koerper.Anpassung / 200), (int)Koerperregeln.Schlimmste(x.M.Koerper), (int)(v / 5), Plan.Hoehen.Length, (int)(w / 3), (int)(wo / 3) }) lage = lage * 61 + teil; if (_gefragt.TryGetValue((wer, statt), out var alt) && alt.Lage == lage) return (alt.Ja, alt.Grund);
        var (chance, grund) = P.Gipfel.SagtJa(a, w, wo, v); bool ja = chance > 0 && _w.Random() < chance; Melde(ja ? "berg.melden_ja" : "berg.melden_nein", 8, x.Wo, new[] { Leiter }).Mit(("grund", ja || grund == Absagegrund.Keiner ? null : grund), ("wofuer", "gipfel"), ("statt", statt == wer ? null : statt), ("um_wen", wer)); _gefragt[(wer, statt)] = (lage, ja, ja ? Absagegrund.Keiner : grund); return (ja, ja ? Absagegrund.Keiner : grund);
    }
    /// <summary>Er lehnt seinen Auftrag ab. Ohne guten Grund zählt das beim Leiter wie egoistisch gehandelt (P68).</summary>
    public bool DarfHeim(int wer) { var x = Von(wer); return x.Da && x.Wo == 0 && wer != Leiter && L.KannHeim(Jetzt(x), Gehtage, false, Lager[0].Rationen, 1, 0, x.M.Koerper.Hoehenkrankheit).Ja; }
    /// <summary>Ob die eigene Figur sagt, dass es ihr schlecht geht, entscheidet der Spieler (P175). Bis dahin weiß es der Leiter nicht.</summary>
    public bool FragtObErsSagt(int wer) { var x = Von(wer); return x.Da && wer != Leiter && x.Schwieg && !x.Bekannt && !x.BehaeltEs; }
    public void SagtEs(int wer, bool ja) { var x = Von(wer); if (ja) { x.Bekannt = true; x.Schwieg = false; Melde("berg.hoehenkrank", 7, x.Wo, new[] { wer }); } else x.BehaeltEs = true; }
    public bool LehntAb(int wer) { var x = Von(wer); bool grund = GuterGrund(x); if (wer != Leiter && Ereignisse.Any(e => e.Kennung == "berg.auftrag_abgelehnt" && e.Tag == Heute && e.Beteiligte[0] == wer)) return grund; /* einmal am Tag */ if (!grund) Folge(wer, Leiter, Folgeart.EgoistischGehandelt); LehntDemLeiterAb(wer, x.Wo)?.Mit(("grund", grund ? "nicht_fit" : "keine_lust")); return grund; }
    /// <summary>Er sagt dem Leiter ab. Der Leiter redet dabei nicht mit sich selbst, er bleibt einfach da (RED Prototyp 41).</summary>
    private Bergereignis? LehntDemLeiterAb(int wer, int lager) => wer == Leiter ? null : Melde("berg.auftrag_abgelehnt", 7, lager, new[] { wer, Leiter });

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------------------------------------

    public JsonObject Speichern(Func<Mitglied, JsonObject> mitglied) => new()
    {
        ["ereignisse"] = Ereignisse.Count == 0 ? null : new JsonArray(Ereignisse.Select(e => (JsonNode?)e.Speichern()).ToArray()), ["meldungen"] = Meldungen.Count == 0 ? null : new JsonArray(Meldungen.Select(m => (JsonNode?)m.Speichern()).ToArray()),
        ["beginn"] = Beginn.DayNumber, ["heute"] = Heute.DayNumber, ["frist"] = Frist, ["leiter"] = Leiter, ["stand"] = (int)Stand, ["versuche"] = Versuche, ["umgekehrt"] = new JsonArray(Umgekehrt.Select(g => (JsonNode?)(int)g).ToArray()), ["selbst"] = SelbstEinteilen, ["reserve"] = Reserve, ["gipfel_m"] = Gipfelhoehe, ["gelaende"] = (int)Gelaende, ["gehtage"] = Gehtage, ["fuer_andere"] = NurDieExpedition,
        ["mitlauf"] = Mitlauf?.Speichern(), ["gipfelweg"] = _gipfelweg, ["zahlen"] = new JsonArray(_pauseBis, _arbeitstage, _ungefaehrlich, _unglueck, _letztesUnglueck, _naechsterAngriff, _saat), ["ruhte"] = _ruhteVorDemSteilen, ["sofort"] = _sofortGewechselt, ["plan"] = JsonSerializer.SerializeToNode(PlanStand.Von(Plan)), ["lager"] = new JsonArray(Lager.Select(l => (JsonNode?)l.Speichern()).ToArray()), ["abseits"] = new JsonArray(Abseits.Select(l => (JsonNode?)l.Speichern()).ToArray()), ["mitmachen"] = SpeichereMitmachen(), ["fragen"] = SpeichereFragen(), ["gipfel_gesagt"] = new JsonArray(_gipfelGesagt.Order().Select(g => (JsonNode?)g).ToArray()), ["leute"] = new JsonArray(Leute.Select(l => (JsonNode?)l.Speichern(mitglied)).ToArray()),
        ["angriff"] = Angriff is not { } a ? null : new JsonObject { ["leute"] = JsonSerializer.SerializeToNode(a.Leute), ["helfer"] = JsonSerializer.SerializeToNode(a.Helfer), ["weg"] = JsonSerializer.SerializeToNode(a.Weg), ["gewartet"] = a.Gewartet, ["oben"] = a.ObenGewartet, ["zurueck"] = a.Zurueck, ["grund"] = (int)a.Grund, ["unten"] = a.UntenGewartet, ["los"] = a.Aufgebrochen, ["wartet"] = a.WartetHeute, ["geschafft"] = a.Geschafft, ["fest"] = a.Festgesessen, ["gefahr"] = new JsonArray(a.Gefaehrlich ? 1 : 0, a.GefahrGewartet), ["zeiten"] = a.Los is { } zl ? new JsonArray(zl, a.Umkehr, a.Irrt ?? 1, a.Versatz, a.Gefragt, a.Umkehrversatz) : null, ["eigen"] = a.Reicht is { } re ? new JsonArray(a.EigenIrrt ?? 1, re, a.Trotzdem, a.Gefragt) : null },
        ["oben"] = new JsonArray(Gipfel.Select(g => (JsonNode?)new JsonObject { ["tag"] = g.Tag.DayNumber, ["wer"] = JsonSerializer.SerializeToNode(g.Leute) }).ToArray()), ["fragt"] = Fragt is { } fr ? (int)fr : null, ["runden_wunsch"] = Rundenwunsch, ["nachbar"] = Nachbar is { } nb ? new JsonArray(nb.Id, nb.Hoehe) : null, ["gewichte"] = Gewichte is { } gg ? new JsonArray((int)gg.Gipfel, (int)gg.Route) : null, ["beben_heim"] = NachBebenHeim ? true : null, ["beben"] = Bebenfrage is { } be ? new JsonArray(be.Grosswetterlage, be.Tag.DayNumber, be.Uhr, (int)be.Staerke, be.Nachbeben) : null, ["ende"] = _ende is { } en ? new JsonArray((int)en, _endeSeit) : null, ["lagerfrage"] = LagerFrage?.Lager, ["allein"] = AlleinFrage ? 1 : Allein ? 2 : 0, ["wege"] = LagerFrage is null ? null : JsonSerializer.SerializeToNode(LagerFrage.Value.Wege), ["folgen"] = JsonSerializer.SerializeToNode(Folgen),
        ["gefragt"] = new JsonArray(_gefragt.OrderBy(g => g.Key).Select(g => (JsonNode?)new JsonArray(g.Key.Item1, g.Key.Item2, g.Value.Lage, g.Value.Ja ? 1 : 0, (int)g.Value.Grund)).ToArray()),
        ["willen"] = SpeichereWillen(), ["spaehen"] = SpeichereSpaehen(), ["not"] = SpeichereNot(), ["rollen"] = SpeichereRollen(), ["funk"] = Funk, ["am_wetter"] = _amWetter, ["bericht"] = Wetterbericht, ["dienst"] = Quelle == Welt.Wetterquelle.EigenerDienst ? true : null, ["frei"] = Frei, ["neuland"] = _neuland, ["rekord"] = _rekord, ["zusammenhalt"] = Zusammenhalt.Speichern(), ["geredet"] = new JsonArray(_geredet.Where(s => TagNr - s.Value < Basislager.AlleTage).OrderBy(s => s.Key).Select(s => (JsonNode?)new JsonArray(s.Key.Item1, s.Key.Item2, s.Value)).ToArray()),
    };
    private sealed record PlanStand(int Zahl, Geplant[] Lager, double Basis, double[] Hoehen, int Gross, Lagerbedarf[] Bedarf, int Reserve, bool Flaschen, int Gipfelgruppe, int Gipfelgruppen, double Mitte, double Von_, double Bis, double RundenTage, double Tage, Eingeteilt[] Leute, int[] ZuWenig, bool Gipfelseile = false, double FlascheKg = 6, int[]? Ohne = null, double[]? Stunden = null, bool MeistOhne = false)
    {
        public static PlanStand Von(Expeditionsplan p) => new((int)p.Zahl, p.Lager.ToArray(), p.Basis, p.Hoehen, p.Gross, p.Bedarf, (int)p.Reserve, p.Flaschen, p.Gipfelgruppe, p.Gipfelgruppen, p.Aufbau.Mitte, p.Aufbau.Von, p.Aufbau.Bis, p.RundenTage, p.Tage, p.Leute.ToArray(), p.ZuWenigHoehe.ToArray(), p.Gipfelseile, p.FlascheKg, p.Ohne.Count == 0 ? null : p.Ohne.ToArray(), p.Stunden, p.MeistOhne);
        public Expeditionsplan Plan() => new((Lagerzahl)Zahl, Lager, Basis, Hoehen, Gross, Bedarf, (Reserve)Reserve, Flaschen, Gipfelgruppe, Gipfelgruppen, (Mitte, Von_, Bis), RundenTage, Tage, Leute, new Dictionary<int, Rundenplan>(), ZuWenig) { Gipfelseile = Gipfelseile, FlascheKg = FlascheKg, Ohne = Ohne ?? Array.Empty<int>(), Stunden = Stunden ?? Array.Empty<double>(), MeistOhne = MeistOhne };
    }
    public static Expedition Laden(JsonObject o, Expeditionsplaner planer, Koerperregeln koerper, Gemuetsregeln gemuet, Basislagerregeln basis, IExpeditionsberg berg, Zufall wurf, Func<JsonObject, Mitglied> mitglied, Beziehungen? beziehungen = null, Abnutzung? abnutzung = null, double funkKommtDurch = .62)
    {
        static T L<T>(JsonNode? n) => n.Deserialize<T>()!; var z = L<int[]>(o["zahlen"]);
        var x = new Expedition(planer, koerper, gemuet, basis, berg, L<PlanStand>(o["plan"]).Plan(), DateOnly.FromDayNumber(L<int>(o["beginn"])), L<int>(o["frist"]), L<double>(o["reserve"]), wurf) { Heute = DateOnly.FromDayNumber(L<int>(o["heute"])), Leiter = L<int>(o["leiter"]), Stand = (Expeditionsstand)L<int>(o["stand"]), Versuche = L<int>(o["versuche"]), SelbstEinteilen = L<bool>(o["selbst"]), Gipfelhoehe = L<double>(o["gipfel_m"]), Gelaende = (Gipfelgelaende)L<int>(o["gelaende"]), Gehtage = L<double>(o["gehtage"]), Gehoert = o["willen"] is JsonArray wi ? (Traegerschaft)wi[0]!.GetValue<int>() : Traegerschaft.Freunde, NurDieExpedition = L<bool>(o["fuer_andere"]), _pauseBis = z[0], _arbeitstage = z[1], _ungefaehrlich = z[2], _unglueck = z[3], _letztesUnglueck = z[4], _naechsterAngriff = z[5], _saat = z[6], _sofortGewechselt = o["sofort"]?.GetValue<bool>() ?? false, _ruhteVorDemSteilen = L<bool>(o["ruhte"]), Abnutzung = abnutzung, FunkKommtDurch = funkKommtDurch, _bez = beziehungen, Wetterbericht = o["bericht"]?.GetValue<bool>() ?? false, Funk = o["funk"]?.GetValue<bool>() ?? true, _amWetter = o["am_wetter"]?.GetValue<bool>() == true, Frei = o["frei"]?.GetValue<bool>(), Mitlauf = o["mitlauf"] is JsonObject ml ? Kern.Leiten.Mitlauf.Laden(ml) : null };
        if (o["ereignisse"] is JsonArray er) x.Ereignisse.AddRange(er.Select(e => Bergereignis.Laden(e!))); if (o["meldungen"] is JsonArray me) x.Meldungen.AddRange(me.Select(m => Koerpermeldung.Laden(m!)));
        foreach (var l in o["lager"]!.AsArray()) x.Lager.Add(Expeditionslager.Laden(l!.AsObject())); if (o["abseits"] is JsonArray ab) foreach (var l in ab) x.Abseits.Add(Expeditionslager.Laden(l!.AsObject())); foreach (var l in o["leute"]!.AsArray()) x.Leute.Add(Expeditionsteilnehmer.Laden(l!.AsObject(), mitglied));
        // Ältere Spielstände wissen den höchsten Punkt nicht, dann zählt, wo er schläft oder ob er oben war
        foreach (var l in x.Leute) if (l.Hoechstes.Hoehe <= 0 && (l.Wo > 0 || l.WarOben)) l.Hoechstes = l.WarOben ? (x.Gipfelhoehe, -1) : (x.Lager[Math.Min(l.Wo, x.Letztes)].Hoehe, x.Lager[Math.Min(l.Wo, x.Letztes)].Feld);
        if (o["angriff"] is JsonObject a) x.Angriff = new() { Leute = L<int[]>(a["leute"]), Helfer = L<int[]>(a["helfer"]), Weg = L<int[]>(a["weg"]), Gewartet = L<int>(a["gewartet"]), ObenGewartet = L<int>(a["oben"]), Zurueck = L<bool>(a["zurueck"]), Grund = (Umkehrgrund)(a["grund"]?.GetValue<int>() ?? 0), UntenGewartet = a["unten"]?.GetValue<int>() ?? 0, Aufgebrochen = a["los"]?.GetValue<bool>() ?? false, WartetHeute = a["wartet"]?.GetValue<bool>() ?? false, Geschafft = L<bool>(a["geschafft"]), Festgesessen = a["fest"]?.GetValue<int>() ?? 0, Gefaehrlich = a["gefahr"]?[0]?.GetValue<int>() == 1, GefahrGewartet = a["gefahr"]?[1]?.GetValue<int>() ?? 0 };
        if (o["angriff"] is JsonObject { } az && az["zeiten"] is JsonArray zt && x.Angriff is { } gn) (gn.Los, gn.Umkehr, gn.Irrt, gn.Versatz, gn.Gefragt) = (zt[0]!.GetValue<double>(), zt[1]!.GetValue<double>(), zt[2]!.GetValue<double>(), zt[3]!.GetValue<int>(), zt[4]!.GetValue<int>());
        if (o["angriff"] is JsonObject { } au && au["zeiten"] is JsonArray { Count: > 5 } uz && x.Angriff is { } um) um.Umkehrversatz = uz[5]!.GetValue<int>();
        if (o["angriff"] is JsonObject { } ae && ae["eigen"] is JsonArray eig && x.Angriff is { } gang) (gang.EigenIrrt, gang.Reicht, gang.Trotzdem, gang.Gefragt) = (eig[0]!.GetValue<double>(), eig[1]!.GetValue<bool>(), eig[2]!.GetValue<bool>(), eig[3]!.GetValue<int>());
        foreach (var g in o["oben"]!.AsArray()) x.Gipfel.Add((DateOnly.FromDayNumber(L<int>(g!["tag"])), L<int[]>(g["wer"]))); if (o["runden_wunsch"] is { } rw) x.Rundenwunsch = rw.GetValue<int>(); if (o["nachbar"] is JsonArray na) x.Nachbar = new(na[0]!.GetValue<string>(), na[1]!.GetValue<double>()); if (o["gewichte"] is JsonArray ge) x.Gewichte = ((Zielgewicht)ge[0]!.GetValue<int>(), (Zielgewicht)ge[1]!.GetValue<int>()); if (o["fragt"] is { } fr) x.Fragt = (Expeditionsstand)fr.GetValue<int>(); x.LadeWillen(o["willen"]); x.NachBebenHeim = o["beben_heim"]?.GetValue<bool>() ?? false; if (o["beben"] is JsonArray be) x.Bebenfrage = new Beben(L<string>(be[0]), DateOnly.FromDayNumber(L<int>(be[1])), L<double>(be[2]), (Bebenstaerke)L<int>(be[3]), L<bool>(be[4])); if (o["ende"] is JsonArray en) (x._ende, x._endeSeit) = ((Expeditionsstand)en[0]!.GetValue<int>(), en[1]!.GetValue<int>()); (x.AlleinFrage, x.Allein) = (o["allein"]?.GetValue<int>() == 1, o["allein"]?.GetValue<int>() == 2); if (o["lagerfrage"] is { } f) x.LagerFrage = (L<int>(f), L<Ausweg[]>(o["wege"])); x.Folgen.AddRange(L<Beziehungsfolge[]>(o["folgen"])); foreach (var g in o["gefragt"]!.AsArray()) { var q = L<int[]>(g); x._gefragt[(q[0], q[1])] = (q[2], q[3] == 1, (Absagegrund)q[4]); }
        x.Berg.SeileNurBis(x.SeilBis); x._gipfelweg = o["gipfelweg"]?.GetValue<double>() ?? 0; if (x._gipfelweg >= x.GipfelseilTage(x.Berg.Etappe(x.Letztes, x.Heute, false))) x.Berg.SeileZumGipfel(true); if (o["umgekehrt"] is JsonArray ug) foreach (var g in ug) x.Umgekehrt.Add((Umkehrgrund)g!.GetValue<int>()); x.LadeSpaehen(o["spaehen"] as JsonObject); x.LadeNot(o["not"] as JsonObject); x.LadeMitmachen(o["mitmachen"] as JsonObject); x.LadeFragen(o["fragen"] as JsonObject); x._gipfelGesagt.UnionWith(o["gipfel_gesagt"] is JsonArray gg ? gg.Select(g => g!.GetValue<int>()) : x.Leute.Where(l => l.WarOben).Select(l => l.Nummer)); (x.Neuland, x.Rekord) = (o["neuland"]?.GetValue<bool>() ?? false, o["rekord"]?.GetValue<bool>() ?? false); x.LadeRollen(o["rollen"], o["arzt"]?.GetValue<int>());
        x.Zusammenhalt.Laden(o["zusammenhalt"] as JsonObject); if (o["geredet"] is JsonArray gr) foreach (var s in gr) { var q = L<int[]>(s); x._geredet[(q[0], q[1])] = q[2]; } beziehungen?.Verbinde(x.Leute.Select(l => l.M).ToArray());
        if (o["dienst"]?.GetValue<bool>() == true) x.Quelle = Welt.Wetterquelle.EigenerDienst; return x;
    }
}
