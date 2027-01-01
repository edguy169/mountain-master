using System.Globalization;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten.Spiel;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Die Hall of Fame (oberflaeche/hall_of_fame.png, P211, P212, P292, P308, Anfragen 44 und 112). Auch die Toten von vor 1963 haben ein Gesicht.</summary>
public sealed class HalleSeite : Lebensseite
{
    private string _nur = "alle", _wer = "";
    protected override void VonVorn() { base.VonVorn(); (_nur, _wer) = ("alle", ""); }
    internal HalleSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Halle, "Hall of Fame (P211)") { }
    protected override string Titel => T("karriere_halle.titel");
    protected override string Menuepunkt => Karriereseitennamen.Leute;
    protected override string? Zurueck => Karriereseitennamen.Leute;
    private static string Kennung(Ehrenplatz e) => e.Nummer > 0 ? "p" + e.Nummer.ToString(CultureInfo.InvariantCulture) : "alt_" + e.Name;
    private static string J(int jahr) => jahr.ToString(CultureInfo.InvariantCulture);

    protected override IEnumerable<Block> Bloecke()
    {
        var alle = K.Ruhm.HallOfFame; var l = alle.Select((e, i) => (E: e, Platz: i + 1)).Where(x => _nur == "alle" || _nur == "leben" && x.E.Gestorben is null || _nur == "neu" && x.E.Seit == K.Heute.Year).ToList(); var wahl = l.FirstOrDefault(x => Kennung(x.E) == _wer).E ?? l.FirstOrDefault().E;
        yield return new Block("liste", "", "links", false, l.Count > 0 ? l.Select(x => new Blattzeile(x.E.Name, F.Zahl(x.E.Lebenswerk)) { Vorn = J(x.Platz), Gesicht = x.E.Nummer, Bild = x.E.Nummer > 0 ? null : Altgesicht(K.Ruhm.Altprofil(x.E.Name)!), Unten = T("karriere_halle.zeile", ("land", Landwort(x.E.Land)), ("zeit", x.E.Gestorben is { } g ? T("karriere_halle.von_bis", ("von", J(x.E.Geboren)), ("bis", J(g))) : T("karriere_halle.geboren", ("jahr", J(x.E.Geboren))))), Klick = Zeigt(Kennung(x.E), "", () => _wer = Kennung(x.E), x.E == wahl) }).ToArray() : new[] { new Blattzeile(T("karriere_halle.niemand"), "") }) { Neben = T("karriere_halle.lebenswerk"), Wahl = new[] { new Wahlreihe("", new[] { "alle", "leben", "neu" }.Select(n => Zeigt("nur_" + n, n == "alle" ? T("karriere_halle.alle", ("zahl", alle.Count)) : T("karriere_halle.nur_" + n), () => (_nur, _wer) = (n, ""), _nur == n)).ToArray()) } };
        if (wahl is not null) yield return wahl.Nummer > 0 ? Heute(wahl) : Frueher(wahl);
    }
    private string Landwort(string land) => Bezeichnungen.Laender.TryGetValue(land, out var s) ? T(s) : "";

    private IEnumerable<Blattzeile> Taten(IEnumerable<Leistungseintrag> l) => l.Where(x => x.Ziel.Length > 0).Take(5).Select(x => new Blattzeile(x.Art == Leistungsart.Frueher && K.Regeln.Berge.Finde(x.Ziel) is null ? x.Route : x.FahrtNr > 0 && x.Route.Length > 0 ? T("karriere_tour.berg_route", ("berg", Bergname(x.Ziel)), ("route", Routenname(x.Ziel, x.Route))) : x.Art == Leistungsart.Frueher && x.Route.Length > 0 ? x.Route : Bergname(x.Ziel), "") { Vorn = J(x.Jahr) });
    private IEnumerable<Blattzeile> Balken(Func<int, int> wert) => Enumerable.Range(0, 10).Select(i => new Blattzeile(T(Bezeichnungen.Schluessel((Faehigkeit)i)), J(wert(i))) { Balken = wert(i) });
    private IEnumerable<Knopf> Berge(IEnumerable<string> ziele) => ziele.Where(z => K.Regeln.Berge.Finde(z) is not null).Distinct().Take(3).Select((z, i) => ZumBerg("berg" + i, z));

    private Block Heute(Ehrenplatz e)
    {
        var p = K.Bestand[e.Nummer]; var z = new List<Blattzeile> { Zwischen(T("karriere_halle.bleibt")) }; var taten = K.Ruhm.Leistungen(e.Nummer); z.AddRange(Taten(taten)); var text = new List<string> { T("karriere_halle.wer", ("zeit", e.Gestorben is { } g ? T("karriere_halle.von_bis", ("von", J(e.Geboren)), ("bis", J(g))) : T("karriere_halle.geboren", ("jahr", J(e.Geboren)))), ("ort", Kern.Anlage.OrtsName(p.Kletterer.Heimat))), T("karriere_halle.art", ("talent", T(Bezeichnungen.Schluessel(p.Kletterer.Talent))), ("feld", T(Bezeichnungen.Schluessel(p.Kletterer.Schwerpunkt)))) };
        // Von jemandem, der lebt, weiß man nur, was man selbst einschätzen kann, und nie in Zahlen
        int nr = e.Nummer; return new Block("person", e.Name, "rechts", true, z, new[] { Zu("geschichte", T("karriere_halle.geschichte"), Karriereseitennamen.Leute, () => A.Zeige(Nr(nr))) }.Concat(Berge(taten.Select(t => t.Ziel))).ToArray()) { Gesicht = nr, Text = text, Neben = T("karriere_halle.seit", ("jahr", J(e.Seit))) };
    }
    private Block Frueher(Ehrenplatz e)
    {
        var a = K.Ruhm.Altprofil(e.Name)!; var z = new List<Blattzeile> { Zwischen(T("karriere_halle.bleibt")) }; z.AddRange(Taten(a.Groesste)); z.Add(Zwischen(T("karriere_halle.beste_zeit"))); z.AddRange(Balken(i => a.Koennen[i]));
        return new Block("person", a.Name, "rechts", true, z, Berge(a.Geschichte.Select(c => c.Ziel).Concat(a.Groesste.Select(g => g.Ziel))).ToArray()) { Bild = Altgesicht(a), Text = new[] { T("karriere_halle.wer", ("zeit", T("karriere_halle.von_bis", ("von", J(a.Geboren)), ("bis", J(a.Gestorben)))), ("ort", a.Heimat)), T("karriere_halle.art", ("talent", T(Bezeichnungen.Schluessel(a.Talent))), ("feld", T(Bezeichnungen.Schluessel(a.Schwerpunkt)))), Satz(a.Tod) }, Schilder = a.Eigenschaften.Select(c => K.Kern.Eigenschaften.Alle.FirstOrDefault(x => x.Code == c)).OfType<Eigenschaft>().Select(x => T(Bezeichnungen.Schluessel(x))).ToArray() };
    }

    /// <summary>Von den Toten früherer Zeiten gibt es keinen Kletterer, aber ein Bild: gewürfelt aus dem Namen, also immer dasselbe.</summary>
    private System.Text.Json.Nodes.JsonObject Altgesicht(Altprofil a)
    {
        long zahl = a.Name.Aggregate(7L, (h, c) => (h * 131 + c) % 1_000_003); string vor = a.Name.Split(' ')[0]; var namen = Kern.Anlage.Namen; var k = new Kletterer { Vorname = vor, Frau = namen.NurFrauen(vor), Geburtstag = new DateOnly(a.Geboren, 7, 1), Land = a.Land, Heimat = a.Heimat, Zahl = zahl, Entstanden = 1, Namensliste = namen.Laender.Contains(a.Land) ? namen.Kultur(zahl, a.Land, namen.Orte(a.Land).First(), a.Geboren) : namen.Listen.First() };
        // Bilder gibt es ab 1960, so alt wie bei seinem Tod
        int heute = Startregeln.ErstesJahr; k.Geburtstag = new DateOnly(heute - Math.Max(18, a.Gestorben - a.Geboren), 7, 1); k.Entstanden = heute; return A.Koepfe(Kern).Kopf(Kern.Bild(k, new DateOnly(heute, 12, 31)), Zustandsfarbe.Grau);
    }
}

/// <summary>Mentor und Schützlinge (oberflaeche/mentor.png, P238, P273, Anfragen 56, 78 und 105).</summary>
public sealed class MentorSeite : Lebensseite
{
    private int _fragt;
    protected override void VonVorn() { base.VonVorn(); _fragt = 0; _wort.Clear(); }
    internal MentorSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Mentor, "Mentors, wer einem etwas beibringt und wem man selbst hilft (P273)") { }
    protected override string Titel => T("karriere_mentor.titel");
    protected override string Menuepunkt => Karriereseitennamen.Leute;
    protected override string? Zurueck => Karriereseitennamen.Leute;

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var meine = K.Beziehungen.Mentoren(Ich); foreach (int m in meine.Take(2)) yield return Einer(m, true); if (meine.Count == 0) yield return Suche();
        var jung = K.Beziehungen.Schuetzlinge(Ich); foreach (int s in jung.Take(3)) yield return Einer(s, false); if (jung.Count == 0) yield return new Block("keiner", T("karriere_mentor.lernt_von_dir"), "schueler", false, Array.Empty<Blattzeile>()) { Text = new[] { T("karriere_mentor.keiner") } };
    }

    private Block Einer(int w, bool mentor)
    {
        var p = K.Bestand[w]; var z = new List<Blattzeile>(); var k = new List<Knopf>(); var zustand = Zustandstext.Von(Kern.Texte, K.Leute.KoerperAmBerg(w)); z.Add(new(T("karriere_mentor.jetzt"), K.Fahrten.Laufende(w) is { } los ? T("karriere_mentor.unterwegs", ("berg", Bergname(los.Ziel))) : zustand["text"]!.GetValue<string>(), zustand["art"]!.GetValue<string>()));
        if (K.Fahrten.Von(w).FirstOrDefault(f => f.Stand == Fahrtstand.Geplant) is { } f) z.Add(new(T(f.Leute.Contains(Ich) ? "karriere_mentor.zusammen" : "karriere_mentor.naechste"), T("karriere_ausruestung.reise", ("berg", Bergname(f.Ziel)), ("tag", F.TagMonat(f.Abreise)))));
        foreach (var q in K.Fragen.Offen.Where(q => q.Von == w)) z.Add(new(Kern.Texte.Hole(q.Text), "", "", ZurFrage(q, true)) { Unten = "" }); string ab = mentor ? "m" : "s";
        if (_fragt == w) { z.Add(Zwischen(T("karriere_mentor.welcher"))); int i = 0; foreach (var (ziel, route) in Fragbar().Take(6)) z.Add(new(Bergname(ziel), route.Length > 0 ? Routenname(ziel, route) : "", "", Bittet("frag" + w + "_" + i++, T("karriere_mentor.frag"), () => K.Beziehungen.FragtNachBerg(Ich, w, ziel, route)))); if (i == 0) z.Add(new(T("karriere_mentor.keine_ziele"), "")); }
        else { z.Add(Zwischen(T(mentor ? "karriere_mentor.er_tut" : "karriere_mentor.du_tust"))); foreach (string s in new[] { "mitnehmen", "leute", "wissen", "wort" }) z.Add(new(T((mentor ? "karriere_mentor.er_" : "karriere_mentor.du_") + s), "") { Art = "ok_punkt" }); }
        if (mentor) k.Add(Zeigt("berg_" + w, T(_fragt == w ? "karriere_mentor.genug" : "karriere_mentor.nach_berg"), () => _fragt = _fragt == w ? 0 : w) with { Haupt = true });
        // Ein Wort einlegen geht nur für eine Fahrt, die schon jemand plant und auf der noch Platz ist
        var fuer = mentor ? K.Fahrten.Von(w).FirstOrDefault(f => f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition && !f.Leute.Contains(Ich)) : K.Fahrten.Von(Ich).FirstOrDefault(f => f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition && !f.Leute.Contains(w));
        k.Add(new Knopf("wort_" + w, fuer is null ? T(mentor ? "karriere_mentor.wort_mich" : "karriere_mentor.wort_ihn") : T("karriere_mentor.wort_fuer", ("berg", Bergname(fuer.Ziel))), () => { bool ja = false; Bitte(() => ja = K.Beziehungen.LegtWortEin(mentor ? w : Ich, mentor ? Ich : w, fuer!.Nr)); _wort[w] = T(ja ? "karriere_mentor.wort_ja" : "karriere_mentor.wort_nein"); return null; }, fuer is null ? T("karriere_mentor.keine_fahrt") : _wort.GetValueOrDefault(w, "")));
        if (!mentor && K.Fahrten.Von(Ich).FirstOrDefault(f => f.Stand == Fahrtstand.Geplant && f.Leiter == Ich && !f.Leute.Contains(w)) is { } meine) k.Add(Tut("lade_" + w, T("karriere_mentor.einladen", ("berg", Bergname(meine.Ziel))), () => { A.Eingeladen.Add((meine.Nr, w)); K.Expeditionen.LadeEin(meine.Nr, w); }, A.Eingeladen.Contains((meine.Nr, w)) ? T("karriere_fahrt.gefragt") : ""));
        k.Add(Sicher("ende_" + w, T("karriere_mentor.trennen"), () => K.Beziehungen.BeendeMentor(mentor ? w : Ich, mentor ? Ich : w)));
        var text = new List<string> { T("karriere_mentor.wer", ("alter", K.Bestand.Alter(w)), ("beruf", Kern.Texte.Hole(Geldtexte.Beruf(K.Geld.Beruf(w)))), ("ort", Kern.Anlage.OrtsName(p.Kletterer.Heimat))) }; if (K.Beziehungen.MentorSeit(mentor ? w : Ich, mentor ? Ich : w) is { } seit) text.Add(T(mentor ? "karriere_mentor.seit_er" : "karriere_mentor.seit_du", ("monat", F.MonatJahr(seit.Month, seit.Year)))); if (_fragt == w || Antwort.Length > 0) text.AddRange(Antworten);
        return new Block(ab + w, p.Name, mentor ? "mentor" : "schueler", false, z, k.ToArray()) { Gesicht = w, Text = text, Neben = T(mentor ? "karriere_mentor.dein" : "karriere_mentor.lernt_von_dir") };
    }
    private readonly Dictionary<int, string> _wort = new();
    /// <summary>Wonach man fragen kann: eigene Ziele und die Linien, die man sich gemerkt hat.</summary>
    private IEnumerable<(string Ziel, string Route)> Fragbar() => K.Planung.Merkliste(Ich).Select(m => (m.Ziel, m.Route)).Concat(K.Planung.Ziele(Ich).Where(v => v.Berg.Length > 0).Select(v => (v.Berg, v.Route.Length > 0 ? v.Route : K.Planung.Routen(Ich, v.Berg).FirstOrDefault() ?? ""))).Where(x => x.Item2.Length > 0).Distinct();

    private Block Suche()
    {
        var l = K.Beziehungen.Bekannte(Ich).Where(w => K.Beziehungen.WuerdeMentor(w, Ich)).OrderByDescending(w => K.Ruhm.Ansehen(w)).Take(8).ToArray();
        return new Block("suche", T("karriere_mentor.suche"), "mentor", false, l.Length > 0 ? l.Select(w => new Blattzeile(NameVon(w), "", "", Bittet("mentor" + w, T("karriere_mentor.frag_ihn"), () => K.Beziehungen.FragtMentor(w))) { Gesicht = w, Unten = T("karriere_mentor.wer", ("alter", K.Bestand.Alter(w)), ("beruf", Kern.Texte.Hole(Geldtexte.Beruf(K.Geld.Beruf(w)))), ("ort", Kern.Anlage.OrtsName(K.Bestand[w].Kletterer.Heimat))) }).ToArray() : new[] { new Blattzeile(T("karriere_mentor.niemand"), "") }) { Text = Antworten };
    }
}
