using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Partner und Familie (oberflaeche/family.png, P198 bis P202, P255 bis P265, P306, Anfragen 56, 78 und 104). Wer allein ist, findet hier, für wen er offen ist und wen er nach einem Treffen fragen kann.</summary>
public sealed class FamilieSeite : Lebensseite
{
    private int _tage = 7; private DateOnly _ab, _kindtag;
    protected override void VonVorn() { base.VonVorn(); (_tage, _ab, _kindtag) = (7, default, default); _sagte.Clear(); }
    internal FamilieSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Familie, "Partner and family, wer zu einem gehört und was er sagt") { }
    private static readonly int[] Laengen = { 2, 7, 14 };
    /// <summary>So weit voraus sucht die Seite den ersten Termin, an dem alle können.</summary>
    private const int Voraus = 120;
    private Partnerlage? P => K.Beziehungen.Partner;
    private string Vorname => P is { } p ? K.Bestand[p.Nummer].Kletterer.Vorname : "";
    private IEnumerable<(int Nr, Kindauskunft Kind)> Kinder => Enumerable.Range(1, K.Beziehungen.KinderVon(Ich).Count).Select(i => (i, K.Leute.Kind(Ich, i))).Where(x => x.Item2 is not null).Select(x => (x.i, x.Item2!));
    protected override string Titel
    {
        get { if (!K.SpielerLebt) return T("karriere_familie.titel"); var l = Kinder.Select(k => k.Kind.Name).Where(n => n.Length > 0).ToList(); if (P is not null) l.Insert(0, Vorname); return l.Count == 0 ? T("karriere_familie.titel") : l.Count == 1 ? l[0] : T("karriere_familie.namen", ("namen", string.Join(", ", l.SkipLast(1))), ("letzter", l[^1])); }
    }

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        if (P is { } p) { yield return Partner(p); yield return Plaene(); if (p.Wuensche.Any(w => !Stimmung(w))) yield return Wuensche(p); yield return Weg(); } else { yield return Allein(); if (Fragbar() is { Count: > 0 } l) yield return Treffen(l); }
        if (Kinder.Any(x => SoWeit(x.Kind))) yield return Kindertag(); foreach (var (nr, k) in Kinder) yield return Kind(nr, k); yield return Tagebuch();
    }

    /// <summary>Wie es zwischen den beiden steht, das gehört nach oben und nicht zu den Wünschen.</summary>
    private static bool Stimmung(TextRef t) => t.Schluessel.StartsWith("karriere_beziehungen.partner_", StringComparison.Ordinal);
    private Block Partner(Partnerlage p)
    {
        var text = new List<string> { p.Verheiratet is { } h ? T("karriere_familie.verheiratet", ("tag", F.TagMonatJahr(h))) : T(p.WohntMit ? "karriere_familie.wohnt_mit" : "karriere_familie.zusammen", ("tag", F.TagMonatJahr(p.Seit))) };
        if (K.Beziehungen.Partnerarbeit(Ich) is { Beruf.Length: > 0 } a) text.Add(a.Anteil <= 0 ? T("karriere_familie.bleibt_daheim") : Kern.Texte.Hole(Geldtexte.Beruf(a.Beruf, K.Bestand.Finde(p.Nummer)?.Kletterer.Frau == true))); text.AddRange(p.Wuensche.Where(Stimmung).Select(Satz)); if (p.KindErwartet is { } kind) text.Add(T("karriere_familie.kind_erwartet", ("monat", F.MonatJahr(kind.Month, kind.Year)))); text.AddRange(Antworten);
        var k = new List<Knopf>(); Knopf Fragt(string id, Privatfrage was, bool sicher = false) { string grund = K.Beziehungen.Hindernis(was) is { } h ? Satz(h) : ""; return sicher ? Sicher(id, T("karriere_familie.was_" + id), () => Bitte(() => K.Beziehungen.Frage(was)), grund) : Bittet(id, T("karriere_familie.was_" + id), () => K.Beziehungen.Frage(was), grund); }
        if (!p.WohntMit) k.Add(Fragt("zusammenziehen", Privatfrage.Zusammenziehen)); if (p.Verheiratet is null) k.Add(Fragt("heiraten", Privatfrage.Heiraten)); if (p.KindErwartet is null && p.WohntMit) k.Add(p.WillKind ? Fragt("doch_kein_kind", Privatfrage.DochKeinKind) : Fragt("kind_wollen", Privatfrage.WirWollenEinKind));
        foreach (var (was, satz) in WerBleibt()) k.Add(Bittet(was.ToString().ToLowerInvariant(), satz, () => K.Beziehungen.Frage(was)));
        k.Add(Fragt("trennen", Privatfrage.Trennen, true)); if (Gefragt("trennen")) text.Add(T("karriere_person.trennen_folge")); return new Block("partner", K.Bestand[p.Nummer].Name, "breit", true, Array.Empty<Blattzeile>(), k.ToArray()) { Gesicht = p.Nummer, Text = text };
    }

    /// <summary>Was er zu jeder geplanten Fahrt sagt, bevor man fährt.</summary>
    private Block Plaene()
    {
        var z = K.Fahrten.Von(Ich).Where(f => f.Stand == Fahrtstand.Geplant).Take(5).Select(f =>
        {
            var a = K.Beziehungen.WasSagtDieFamilie(Ich, f.Ziel, f.Abreise, f.Rueckkehr); int nr = f.Nr; return new Blattzeile(T("karriere_familie.fahrt", ("berg", Bergname(f.Ziel)), ("monat", F.MonatJahr(f.Abreise.Month, f.Abreise.Year))), T("karriere_familie.sagt_" + a.ToString().ToLowerInvariant()), a is Familienantwort.Ungern or Familienantwort.Streit ? "achtung" : "ok") { Unten = T("karriere_familie.weg_tage", ("tage", Tage(f.Rueckkehr.DayNumber - f.Abreise.DayNumber))), Klick = Zu("fahrt" + nr, "", Karriereseitennamen.Fahrt, () => A.Fahrt = nr) };
        }).ToArray();
        return new Block("plaene", T("karriere_familie.plaene", ("name", Vorname)), "links", false, z.Length > 0 ? z : new[] { new Blattzeile(T("karriere_zuhause.nichts"), "") });
    }
    private Block Wuensche(Partnerlage p) => new("wuensche", T("karriere_familie.wuensche", ("name", Vorname)), "links", false, p.Wuensche.Where(w => !Stimmung(w)).Select((w, i) => new Blattzeile(Satz(w), "", "", w.Schluessel.EndsWith("will_kaufen", StringComparison.Ordinal) ? new[] { Zu("wunsch" + i, T("karriere_familie.wohnungen"), Karriereseitennamen.Wohnung) } : Array.Empty<Knopf>())).ToArray());

    private Block Weg()
    {
        bool kinder = K.Beziehungen.Kinder(Ich) > 0; DateOnly? Erster(DateOnly ab) { for (int i = 0; i < Voraus; i++) if (K.Beziehungen.Wegfahren(ab.AddDays(i), _tage, kinder, "").Nein is Wegfahrtnein.Keins or Wegfahrtnein.ZuTeuer) return ab.AddDays(i); return null; }
        var von = _ab > K.Heute ? _ab : Erster(K.Heute.AddDays(1)) ?? K.Heute.AddDays(1); var w = K.Beziehungen.Wegfahren(von, _tage, kinder, ""); var z = new List<Blattzeile> { new(T("karriere_familie.wann"), F.VonBis(von, von.AddDays(_tage - 1))) { Id = "wann", Pfeile = r => { var t = von.AddDays(Math.Sign(r)); if (t > K.Heute) _ab = t; } }, new(T("karriere_familie.kostet"), M(w.Kosten), w.Nein == Wegfahrtnein.ZuTeuer ? "achtung" : "") }; if (w.Urlaubstage > 0) z.Add(new(T("karriere_familie.urlaub"), Tage(w.Urlaubstage)));
        return new Block("weg", T(kinder ? "karriere_familie.weg_alle" : "karriere_familie.weg"), "mitte", false, z, Tut("wegfahren", T("karriere_familie.wegfahren"), () => { if (K.Beziehungen.FahrtZusammenWeg(von, _tage, kinder)) _ab = default; }, w.Nein == Wegfahrtnein.Keins ? "" : T("karriere_familie.nein_" + w.Nein.ToString().ToLowerInvariant(), ("name", Vorname)), true)) { Wahl = new[] { new Wahlreihe("", Laengen.Select(t => Zeigt("tage" + t, T("karriere_familie.tage_" + t), () => (_tage, _ab) = (t, default), _tage == t)).ToArray()) } };
    }

    /// <summary>Ob an diesem Tag für einen ganzen Tag mit den Kindern Platz ist.</summary>
    private bool Kinderfrei(DateOnly t) => !K.Geld.Arbeitet(Ich, t) && !K.Kalender.Einzeln(t) && K.Fahrten.Frei(Ich, t, t.AddDays(1));
    /// <summary>Der gewählte Tag, sonst der nächste freie.</summary>
    private DateOnly? Kindtag => _kindtag > K.Heute && Kinderfrei(_kindtag) ? _kindtag : Enumerable.Range(1, 29).Select(i => K.Heute.AddDays(i)).Where(Kinderfrei).Cast<DateOnly?>().FirstOrDefault();

    /// <summary>Wann es losgeht, und alle zusammen, die so weit sind (P200).</summary>
    private Block Kindertag()
    {
        var frei = Kindtag; var z = new List<Blattzeile> { new(T("karriere_familie.wann"), frei is { } f ? F.TagMonat(f) : T("karriere_familie.kein_freier_tag")) { Id = "kinderwann", Pfeile = frei is null ? null : r => { for (int i = 1; i < 90; i++) { var t = frei.Value.AddDays(Math.Sign(r) * i); if (t <= K.Heute) return; if (Kinderfrei(t)) { _kindtag = t; return; } } } } };
        var alle = KinderZusammen(); var k = new List<Knopf>();
        if (alle.Length > 1) k.Add(Tut("kinderalle", T("karriere_familie.alle_tag", ("namen", Kindernamen(alle))), () => K.Kalender.SetzeTag(frei!.Value, new Tagesplan(new Tat("kind", string.Join(',', alle)))), frei is null ? T("karriere_familie.kein_freier_tag") : ""));
        if (Kinder.Count(x => SoWeit(x.Kind)) > alle.Length) z.Add(new(T("karriere_familie.je_erwachsenem", ("zahl", alle.Length)), ""));
        return new Block("kindertag", T("karriere_familie.kindertag"), "mitte", false, z, k.ToArray());
    }

    private Block Kind(int nr, Kindauskunft k)
    {
        DateOnly? frei = Kindtag; string angabe = nr.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var z = new List<Blattzeile> { k.Alter < k.NaechsteStufeAb ? new(T("karriere_familie.erst_ab", ("alter", k.NaechsteStufeAb)), "") : k.Stufen > 0 ? new(T("karriere_familie.klettert"), T("karriere_familie.stufen", ("zahl", k.Stufen)), "ok") : new(T("karriere_familie.alt_genug"), "", "ok") }; if (k.Stufen > 0) z.Add(new(T(k.HatSpass ? "karriere_familie.hat_spass" : "karriere_familie.kein_spass"), ""));
        return new Block("kind" + nr, T("karriere_familie.kind", ("name", k.Name.Length > 0 ? k.Name : T(k.Tochter ? "karriere_familie.tochter" : "karriere_familie.sohn")), ("alter", k.Alter)), "mitte", false, z, Tut("kindtag" + nr, frei is { } f ? T("karriere_familie.ein_tag", ("tag", F.TagMonat(f))) : T("karriere_familie.ein_tag_ohne"), () => K.Kalender.SetzeTag(frei!.Value, new Tagesplan(new Tat("kind", angabe))), !SoWeit(k) ? T("karriere_woche.zu_klein") : frei is null ? T("karriere_familie.kein_freier_tag") : "")) { Neben = T(k.Tochter ? "karriere_familie.tochter" : "karriere_familie.sohn") };
    }

    // ---- Wer allein ist ---------------------------------------------------------------------------------------------------------------------

    private Block Allein()
    {
        var z = new List<Blattzeile>(); if (K.Beziehungen.Schwarm is > 0 and var s) z.Add(new(T("karriere_familie.schwarm", ("name", K.Bestand[s].Name)), "", "", Zu("woche", T("karriere_familie.zur_woche"), Karriereseitennamen.Woche)) { Gesicht = s }); else z.Add(new(T("karriere_familie.allein"), ""));
        return new Block("allein", T("karriere_familie.offen"), "breit", true, z) { Text = Antworten, Wahl = new[] { new Wahlreihe("", Enum.GetValues<Offen>().Select(o => Zeigt("offen_" + o, T("karriere_familie.offen_" + o.ToString().ToLowerInvariant()), () => K.Beziehungen.OffenFuer = o, K.Beziehungen.OffenFuer == o)).ToArray()) } };
    }
    private List<int> Fragbar() => K.Beziehungen.Schwarm > 0 || K.Beziehungen.OffenFuer == Offen.Niemand ? new() : K.Beziehungen.Freunde(Ich).Where(w => K.Bestand.Alter(w) >= 18 && (K.Beziehungen.OffenFuer == Offen.Beide || K.Bestand[w].Kletterer.Frau == (K.Beziehungen.OffenFuer == Offen.Frauen)) && K.Beziehungen.Stand(w) == Familienstand.Allein).Take(8).ToList();
    private Block Treffen(List<int> l) => new("treffen", T("karriere_familie.fragen"), "links", false, l.Select(w => new Blattzeile(NameVon(w), T("karriere_familie.alter", ("zahl", K.Bestand.Alter(w))), "", new Knopf("frag" + w, T("karriere_familie.frag"), () => { var a = Privatantwort.GehtNicht; K.Verteiler.Schritt(() => a = K.Beziehungen.FragtNachTreffen(w)); _sagte[w] = T("karriere_familie.antwort_" + a.ToString().ToLowerInvariant()); return null; }, _sagte.GetValueOrDefault(w, ""))) { Gesicht = w }).ToArray());
    private readonly Dictionary<int, string> _sagte = new();

    private Block Tagebuch() { var z = Tagebuchzeilen.Alle(K).Take(12).Select(x => new Blattzeile(Satz(x.Text), "") { Vorn = F.TagMonat(x.Tag), Unten = x.Wer > 0 && x.Text.Schluessel.StartsWith("karriere_ruhm.post_", StringComparison.Ordinal) ? T("karriere_tagebuch.von", ("name", NameVon(x.Wer))) : "" }).ToArray(); return new Block("tagebuch", T("karriere_tagebuch.titel"), "rechts", false, z.Length > 0 ? z : new[] { new Blattzeile(T("karriere_tagebuch.leer"), "") }, Zu("alle_seiten", T("karriere_tagebuch.alle"), Karriereseitennamen.Tagebuch)); }
}

/// <summary>Was ins Tagebuch gehört: alles aus dem eigenen Leben und jede Nachricht, die weder Einladung noch Antwort noch Angebot ist. Die stehen in der Post (Auftraggeber, 01.01.2027).</summary>
internal static class Tagebuchzeilen
{
    public sealed record Zeile(DateOnly Tag, int Wer, TextRef Text, string Planen, int Ueber, bool Tod);
    public static IEnumerable<Zeile> Alle(Karrierewelt k) => k.Beziehungen.Tagebuch.Where(z => !Briefe.IstAntwort(z.Text)).Select((z, i) => (i, Z: new Zeile(z.Tag, z.Wer, z.Text, "", 0, false))).Concat(k.Ruhm.Post.Select((n, i) => (i, Z: new Zeile(n.Tag, n.VonWem, n.Text, n.Art == Postart.Geruecht ? n.Ziel : "", n.Ueber, n.Art == Postart.Gestorben)))).OrderByDescending(x => x.Z.Tag).ThenByDescending(x => x.i).Select(x => x.Z);
}

/// <summary>Das Tagebuch: was man erlebt hat und was einem andere geschrieben haben, das Neueste oben.</summary>
public sealed class TagebuchSeite : Lebensseite
{
    internal TagebuchSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Tagebuch, "Das Tagebuch mit Todesnachrichten, Glückwünschen und allem aus dem eigenen Leben (P194, Anfrage 56)") { }
    protected override string Titel => T("karriere_tagebuch.titel");
    private int _jahr;
    protected override void VonVorn() { base.VonVorn(); _jahr = 0; }
    private int[] Jahre => Tagebuchzeilen.Alle(K).Select(z => z.Tag.Year).Distinct().ToArray();
    private int Jahr => Jahre is var j && j.Contains(_jahr) ? _jahr : j.FirstOrDefault(K.Heute.Year);
    protected override IEnumerable<Knopf> Reiter => Jahre.Take(8).Select(j => Zeigt("jahr" + j, j.ToString(System.Globalization.CultureInfo.InvariantCulture), () => _jahr = j, j == Jahr));
    protected override IEnumerable<Block> Bloecke()
    {
        // Wie weit er mit seinen Sammlungen ist, steht vorn im Tagebuch (WM-FUNDE 3, K C9)
        var listen = K.Ruhm.Sammlungen(K.Spieler).Select(s => new Blattzeile(Kern.Texte.Hole(MountainMaster.Kern.Karriere.Ruhm.Ruhmtexte.Liste(s.Id)), T("karriere_vorhaben.von", ("zahl", s.Geschafft), ("alle", s.Alle)), s.Geschafft == s.Alle ? "ok" : "") { Unten = s.Fehlt.Count is 0 or > 4 ? "" : T("karriere_tagebuch.fehlt", ("namen", string.Join(", ", s.Fehlt.Select(Bergname)))) }).ToArray(); if (listen.Length > 0) yield return new Block("sammlungen", T("karriere_tagebuch.sammlungen"), "breit", false, listen);
        var z = new List<Blattzeile>(); int monat = 0, i = 0, jahr = Jahr;
        foreach (var x in Tagebuchzeilen.Alle(K).Where(z => z.Tag.Year == jahr))
        {
            if (x.Tag.Year * 12 + x.Tag.Month != monat) { monat = x.Tag.Year * 12 + x.Tag.Month; z.Add(Zwischen(F.MonatJahr(x.Tag.Month, x.Tag.Year))); } string ziel = x.Planen; int kopf = x.Tod ? x.Ueber : x.Wer; i++;
            z.Add(new Blattzeile(Satz(x.Text), "", "", ziel.Length > 0 && Daheim && K.SpielerLebt ? new[] { Zu("plan" + i, T("karriere_tagebuch.planen"), Karriereseitennamen.Tour, () => { A.Plan = new Tourplan(); A.Plan.Nimm(K, ziel, ""); }) } : Array.Empty<Knopf>()) { Vorn = F.TagMonat(x.Tag), Gesicht = kopf > 0 && K.Bestand.Finde(kopf) is not null ? kopf : 0, Unten = x.Planen.Length > 0 || x.Ueber > 0 && x.Wer > 0 ? T("karriere_tagebuch.von", ("name", NameVon(x.Wer))) : "" });
        }
        yield return new Block("seiten", "", "breit", true, z.Count > 0 ? z : new List<Blattzeile> { new(T("karriere_tagebuch.leer"), "") });
    }
}
