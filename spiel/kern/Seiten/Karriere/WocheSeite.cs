using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>
/// Der Wochenplan (oberflaeche/week.png, P77). Man stellt eine Woche zusammen und behält sie dann. Einzelne Tage gelten nur einmal. Womit man einen Tag füllen kann, steht darunter, und was gerade nicht geht, sagt warum.
/// </summary>
public sealed class WocheSeite : Lebensseite
{
    /// <summary>Die Woche, an der man gerade stellt, null solange sie so ist wie im Kalender.</summary>
    private Tagesplan[]? _entwurf; private int _tag, _haelfte; private DateOnly _einmal;
    protected override void Vergiss() { base.Vergiss(); _entwurf = null; }
    protected override void VonVorn() { base.VonVorn(); (_entwurf, _tag, _haelfte, _einmal) = (null, 0, 0, default); }
    internal WocheSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Woche, "Your week, der Wochenplan (P77)",
        new Angabe("tage", Typ.Liste, "Montag bis Sonntag, je tag (Kürzel), arbeit (das Wort, leer an freien Tagen), ganz (ja, wenn eine Sache den freien Tag füllt), erste und zweite (je id des Knopfs, name, ton und an)")) { }

    protected override string Titel => T("karriere_woche.titel");
    private Tagesplan[] Jetzt => _entwurf ?? K.Kalender.Woche.ToArray();
    private bool Einmal => _einmal > K.Heute.AddDays(-1) && _einmal != default;
    private Tagesplan Gewaehlt => Einmal ? K.Kalender.Am(_einmal) : Jetzt[_tag];
    /// <summary>Der nächste solche Wochentag. Ob man dann arbeitet, weiß das Geld.</summary>
    private DateOnly Naechster(int tag) { var t = K.Heute.AddDays(1); while (((int)t.DayOfWeek + 6) % 7 != tag) t = t.AddDays(1); return t; }
    private bool Arbeit(int tag) => K.Geld.Arbeitet(Ich, Einmal ? _einmal : Naechster(tag));

    protected override IEnumerable<Knopf> Oben => !K.SpielerLebt || _entwurf is null ? Array.Empty<Knopf>() : new[] { Zeigt("zurueck_setzen", T("karriere_woche.zurueck_setzen"), () => _entwurf = null), Tut("behalten", T("karriere_woche.behalten"), () => { var e = _entwurf!; for (int i = 0; i < 7; i++) K.Kalender.SetzeWochentag((DayOfWeek)((i + 1) % 7), e[i]); _entwurf = null; }) with { An = true } };

    private void Lege(Tat t)
    {
        // Der feste Partner wird beim ersten Eintragen gefragt (P85)
        if (t.Was == "seilpartner" && int.TryParse(t.Angabe, out int x) && !Jetzt.Concat(K.Kalender.Woche).Any(p => p.Erste == t || p.Zweite == t)) { bool ja = false; Bitte(() => ja = K.Planung.FragtSeilpartner(x)); if (!ja) return; }
        var p = Gewaehlt; bool arbeit = Arbeit(_tag); if (arbeit) p = p with { Erste = t }; else if (p.Zweite is null) p = new(t); else p = _haelfte == 0 ? p with { Erste = t } : p with { Zweite = t }; if (p.Erste == p.Zweite) p = new(p.Erste); Setze(p);
    }
    private void Setze(Tagesplan p) { if (Einmal) { K.Kalender.SetzeTag(_einmal, p); return; } var e = Jetzt.ToArray(); e[_tag] = p; _entwurf = e.SequenceEqual(K.Kalender.Woche) ? null : e; }

    internal static string Tatname(Karriereseite s, Spielkern kern, Tat x, Func<int, string> wer)
    {
        var t = kern.Texte; int i = Array.IndexOf(Begriffe.FaehigkeitCodes.ToArray(), x.Angabe); if (x.Was == "training" && i >= 0) return t.Hole(Bezeichnungen.Schluessel((Faehigkeit)i));
        if (x.Was == "seilpartner" && int.TryParse(x.Angabe, out int p) && wer(p) is { Length: > 0 } n) return t.Hole("karriere_woche.mit", ("name", n)); return t.Gibt("karriere_zuhause.tat_" + x.Was) ? t.Hole("karriere_zuhause.tat_" + x.Was) : x.Was;
    }
    private string Name1(Tat x) => Tatname(this, Kern, x, NameVon);
    private static string Ton(Tat x) => x.Was switch { "training" or "klettergarten" or "seilpartner" => "training", "erholung" => "ruhe", "freunde" or "familie" or "treffen" or "kind" => "leute", _ => "arbeit" };

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        yield return new Block("woche", "", "breit", false, Array.Empty<Blattzeile>(), Felder().ToArray()) { Text = new[] { K.Geld.Arbeitet(Ich, Naechster(0)) ? T("karriere_woche.abend", ("prozent", (int)Math.Round(100 * K.Regeln.Beruf(K.Geld.Beruf(Ich)).Abend))) : T("karriere_woche.frei") }.Concat(_entwurf is null ? Array.Empty<string>() : new[] { T("karriere_woche.noch_nicht") }).Concat((K.Zeit.ImKrankenhaus(Ich) ?? K.Zeit.HeimAm(Ich)) is { } bis ? new[] { T("karriere_woche.erst_daheim", ("tag", F.TagMonat(bis))) } : Array.Empty<string>()).Concat(Antworten).Concat(Einmal && Urlaubsfrage == _einmal ? new[] { Urlaubsfolge(_einmal) } : Array.Empty<string>()).ToArray() };
        yield return Wahl(); yield return Form(); yield return Nur();
    }
    private IEnumerable<Knopf> Felder() { for (int i = 0; i < 7; i++) for (int j = 0; j < 2; j++) { int tag = i, h = j; yield return Zeigt($"feld{i}_{j}", "", () => (_tag, _haelfte, _einmal) = (tag, h, default), !Einmal && _tag == i && _haelfte == j); } }

    /// <summary>Womit man die gewählte Stelle füllen kann.</summary>
    private Block Wahl()
    {
        bool arbeit = Arbeit(_tag); var p = Gewaehlt; var jetzt = !arbeit && p.Zweite is not null && _haelfte == 1 ? p.Zweite : p.Erste; var angebot = K.Kalender.Angebot; int nr = 0;
        Knopf W(Tat t, string grund = "", string? name = null) => new("w" + nr++, name ?? Name1(t), () => { Lege(t); return null; }, grund) { An = jetzt == t, Ton = Ton(t) };
        var training = new[] { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer, Faehigkeit.Kraft }.Select(f => W(new("training", Begriffe.FaehigkeitCodes[(int)f]), K.Beziehungen.DarfUeben(Ich, f == Faehigkeit.Ausdauer) ? "" : T("karriere_woche.babypause"))).ToList(); if (angebot.Contains("klettergarten")) training.Add(W(new("klettergarten", Begriffe.FaehigkeitCodes[(int)Faehigkeit.Fels]), K.Beziehungen.DarfUeben(Ich, true) ? "" : T("karriere_woche.babypause")));
        if (angebot.Contains("seilpartner")) foreach (int w in K.Beziehungen.Freunde(Ich).Where(w => K.Leute.KannKlettern(w) && K.Zeit.WohnenNah(Ich, w)).Take(2)) training.Add(W(new("seilpartner", w.ToString(System.Globalization.CultureInfo.InvariantCulture))));
        var leute = new List<Knopf> { W(new("freunde")) }; if (K.Beziehungen.HatPartner(Ich) || K.Beziehungen.Kinder(Ich) > 0) leute.Add(W(new("familie")));
        var zusammen = KinderZusammen(); if (zusammen.Length > 1) leute.Add(W(new("kind", string.Join(',', zusammen)), arbeit || p.Zweite is not null ? T("karriere_woche.ganzer_tag") : "", T("karriere_woche.alle_kinder", ("namen", Kindernamen(zusammen)))));
        var treffen = new List<Knopf>(); if (K.Beziehungen.Schwarm > 0) foreach (string was in K.Beziehungen.Unternehmungen) treffen.Add(W(new("treffen", was), "", T("karriere_woche.treffen_" + was)));
        for (int i = 1; i <= K.Beziehungen.KinderVon(Ich).Count; i++) if (K.Leute.Kind(Ich, i) is { } kind) leute.Add(W(new("kind", i.ToString(System.Globalization.CultureInfo.InvariantCulture)), arbeit || p.Zweite is not null ? T("karriere_woche.ganzer_tag") : !SoWeit(kind) ? T("karriere_woche.zu_klein") : "", kind.Name.Length > 0 ? T("karriere_woche.kind", ("name", kind.Name)) : null));
        var arbeiten = K.Ruhm.Vermarktungsarbeiten(Ich); string Hat(Vermarktung v, string nein) => arbeiten.Any(a => a.Was == v && a.Bis is null) ? "" : T(nein); var mehr = new List<Knopf> { W(new("erholung")) };
        if (K.Geld.Beruf(Ich) == Berufe.Bergfuehrer) mehr.Add(W(new("arbeit"), "", T("karriere_woche.fuehren"))); mehr.Add(W(new("schreiben"), Hat(Vermarktung.Buch, "karriere_woche.kein_buch"))); if (arbeiten.Any(a => a.Was == Vermarktung.Interviews)) mehr.Add(W(new("interviews"))); mehr.Add(W(new("vortrag"), K.Ruhm.AbendeFrei(Ich) > 0 ? "" : T("karriere_woche.keine_abende")));
        if (K.Ruhm.Lesungen(Ich).Count > 0) mehr.Add(W(new("lesung"))); if (K.Geld.Vertraege(Ich).Any(v => v.TageImJahr > 0)) mehr.Add(W(new("firma")));
        string titel = Einmal ? F.TagMonat(_einmal) : F.Wochentag(Naechster(_tag)); titel = arbeit ? T("karriere_woche.am_abend", ("tag", titel)) : p.Zweite is null ? titel : T(_haelfte == 0 ? "karriere_woche.erste_haelfte" : "karriere_woche.zweite_haelfte", ("tag", titel));
        var k = new List<Knopf>(); if (!arbeit) k.Add(p.Zweite is null ? Zeigt("teilen", T("karriere_woche.teilen"), () => { _haelfte = 1; Setze(new(p.Erste, p.Erste.Was == "erholung" ? new Tat("freunde") : new Tat("erholung"))); }) : Zeigt("ganz", T("karriere_woche.ganz"), () => { Setze(new(jetzt)); _haelfte = 0; })); if (Einmal && Urlaubstag(_einmal)) k.Add(Tut("urlaubnehmen", T(K.Geld.FreierTag(Ich, _einmal) ? "karriere_woche.doch_arbeiten" : Urlaubsfrage == _einmal ? "karriere_woche.wirklich_frei" : "karriere_woche.frei_nehmen", ("zahl", K.Geld.Urlaubsrest(Ich, _einmal.Year))), () => Urlaubsklick(_einmal))); if (Einmal) k.Add(Zeigt("wieder_woche", T("karriere_woche.wieder_woche"), () => _einmal = default));
        return new Block("wahl", titel, "links", false, Array.Empty<Blattzeile>(), k.ToArray()) { Neben = Einmal ? T("karriere_woche.nur_dieser") : "", Wahl = new[] { new Wahlreihe(T("karriere_woche.training"), training.ToArray()), new Wahlreihe(T("karriere_woche.leute"), leute.ToArray()), new Wahlreihe(treffen.Count == 0 ? "" : T("karriere_woche.treffen", ("name", NameVon(K.Beziehungen.Schwarm))), treffen.ToArray()), new Wahlreihe(T("karriere_woche.anderes"), mehr.ToArray()) }.Where(w => w.Knoepfe.Length > 0).ToArray() };
    }

    /// <summary>Was nachlässt, und was in dieser Woche niemand übt.</summary>
    private Block Form()
    {
        var woche = Jetzt; bool Uebt(Faehigkeit f) => woche.Any(t => new[] { t.Erste, t.Zweite }.Any(x => x is not null && (x.Was == "training" && x.Angabe == Begriffe.FaehigkeitCodes[(int)f] || f == Faehigkeit.Fels && (x.Was is "klettergarten" or "seilpartner"))));
        var z = new[] { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer, Faehigkeit.Kraft }.Select(f => { double weg = K.Leute.FehltForm(Ich, f); return new Blattzeile(T(Bezeichnungen.Schluessel(f)), T(weg >= 1 ? "karriere_woche.eingerostet" : weg >= .05 ? "karriere_woche.laesst_nach" : "karriere_woche.in_form"), weg >= .05 ? "achtung" : "ok") { Unten = Uebt(f) ? "" : T("karriere_woche.nicht_geuebt") }; }).ToArray();
        return new Block("form", T("karriere_woche.form"), "mitte", false, z);
    }

    /// <summary>Tage, die anders sind als die Woche, und Termine.</summary>
    private Block Nur()
    {
        var z = new List<(DateOnly, Blattzeile)>(); for (int i = 0; i < 120; i++) { var t = K.Heute.AddDays(i); if (K.Kalender.Einzeln(t)) { var p = K.Kalender.Am(t); z.Add((t, new Blattzeile(p.Zweite is null ? Name1(p.Erste) : T("karriere_woche.beides", ("eins", Name1(p.Erste)), ("zwei", Name1(p.Zweite))), "", "", Zeigt("weg" + t.DayNumber, T("karriere_woche.weg"), () => K.Kalender.SetzeTag(t, null))) { Vorn = F.TagMonat(t) })); } }
        foreach (var t in K.Kalender.Termine.Take(6)) z.Add((t.Tag, new Blattzeile(Satz(t.Text), "") { Vorn = F.TagMonat(t.Tag) })); var l = z.OrderBy(x => x.Item1).Select(x => x.Item2).ToList();
        if (Einmal) l.Insert(0, new Blattzeile(T("karriere_woche.tag"), F.Tag(_einmal)) { Id = "tag", Pfeile = r => { var t = _einmal.AddDays(Math.Sign(r)); if (t >= K.Heute) _einmal = t; } });
        return new Block("nur", T("karriere_woche.nur_einmal"), "rechts", false, l.Count > 0 ? l : new List<Blattzeile> { new(T("karriere_woche.nichts_anders"), "") }, Zeigt("einzeln", T("karriere_woche.einzeln"), () => (_einmal, _haelfte) = (K.Heute.AddDays(1), 0), Einmal));
    }

    protected override void Mehr(JsonObject o) => o["tage"] = Liste(Enumerable.Range(0, K.SpielerLebt ? 7 : 0).Select(i =>
    {
        var p = Jetzt[i]; bool arbeit = K.Geld.Arbeitet(Ich, Naechster(i)); JsonObject Als(Tat? t, int j) => t is null ? new JsonObject() : new JsonObject { ["id"] = $"feld{i}_{j}", ["name"] = Name1(t), ["ton"] = Ton(t), ["an"] = !Einmal && _tag == i && (_haelfte == j || arbeit || p.Zweite is null) };
        return new JsonObject { ["tag"] = F.Wochentag(Naechster(i)), ["arbeit"] = arbeit ? Kern.Texte.Hole(Geldtexte.Beruf(K.Geld.Beruf(Ich))) is var b && b.Contains(',') ? b[..b.IndexOf(',')] : b : "", ["ganz"] = !arbeit && p.Zweite is null, ["erste"] = Als(p.Erste, 0), ["zweite"] = arbeit ? new JsonObject() : Als(p.Zweite, 1) };
    }));
}
