using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Genehmigungen (oberflaeche/permits.png, P12, P75, P185, P281 bis P288, Anfrage 109): für die eigenen Fahrten und für jeden anderen Berg, wann der Platz frei ist, wer ihn hat und was es bedeutet, ohne zu gehen.</summary>
public sealed class GenehmigungSeite : Lebensseite
{
    private string _berg = "", _suche = ""; private int _fahrt;
    protected override void VonVorn() { base.VonVorn(); (_berg, _suche, _fahrt) = ("", "", 0); }
    internal GenehmigungSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Genehmigung, "Permits (P185, P288)") { }
    protected override string Titel => T("karriere_genehmigung.titel");
    protected override string Menuepunkt => Karriereseitennamen.Vorhaben;
    protected override string? Zurueck => Karriereseitennamen.Vorhaben;
    protected override void Suche(string text) => _suche = text;
    private const int Zeiten = 4, Treffer = 8;

    private Fahrt[] Meine => K.Fahrten.Von(Ich).Where(f => f.Stand == Fahrtstand.Geplant).ToArray();
    private Fahrt? Die => _berg.Length > 0 ? null : Meine.FirstOrDefault(f => f.Nr == _fahrt) ?? Meine.FirstOrDefault(f => !K.Expeditionen.DarfLos(f.Nr)) ?? Meine.FirstOrDefault();
    /// <summary>Was dieser Fahrt an Erlaubnis fehlt, in einem Satz.</summary>
    private (string Text, string Art) Stand(Fahrt f)
    {
        var g = K.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count); if (g.Stand == Genehmigungsstand.Unnoetig) return (T("karriere_genehmigung.keine"), "ok"); if (K.Expeditionen.DarfLos(f.Nr)) return (T("karriere_genehmigung.da"), "ok"); if (K.Expeditionen.AntragLaeuft(f.Nr)) return (T("karriere_genehmigung.laeuft"), "");
        return g.Stand switch { Genehmigungsstand.Vergeben => (T("karriere_genehmigung.vergeben"), "achtung"), Genehmigungsstand.Gesperrt => (T("karriere_genehmigung.zu"), "achtung"), _ => K.Expeditionen.AntragBis(f.Nr) is { } bis && bis >= K.Heute ? (T("karriere_genehmigung.bis", ("tag", F.TagMonatJahr(bis))), "achtung") : (T("karriere_genehmigung.zeit_spaet"), "achtung") };
    }

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var z = new List<Blattzeile>(); foreach (var f in Meine) { var (text, art) = Stand(f); int nr = f.Nr; z.Add(new Blattzeile(Bergname(f.Ziel), text, art) { Unten = F.MonatJahr(f.Abreise.Month, f.Abreise.Year), Klick = Zeigt("fahrt" + nr, "", () => (_fahrt, _berg, _suche) = (nr, "", ""), Die?.Nr == nr) }); } if (z.Count == 0) z.Add(new(K.Fahrten.Laufende(Ich) is { } jetzt ? T("karriere_reise.ort_" + jetzt.Stand.ToString().ToLowerInvariant(), ("berg", Bergname(jetzt.Ziel))) : T("karriere_zuhause.nichts"), ""));
        if (_suche.Length > 1) { z.Add(Zwischen(T("karriere_genehmigung.gefunden"))); foreach (var b in K.Regeln.Berge.Alle.Where(b => b.Name.Contains(_suche, StringComparison.OrdinalIgnoreCase)).OrderByDescending(b => b.Hoehe).Take(Treffer)) { string id = b.Id; z.Add(new Blattzeile(Bergname(id), "") { Unten = Gebietsname(b), Klick = Zeigt("berg_" + id, "", () => _berg = id, _berg == id) }); } }
        foreach (var s in K.Expeditionen.Sperren(Ich)) { z.Add(Zwischen(T("karriere_genehmigung.gesperrt"))); z.Add(new(T("karriere_genehmigung.sperre", ("land", Landname(s.Land)), ("tag", F.TagMonatJahr(s.Bis))), "", "achtung") { Unten = s.Offen > 0 ? T("karriere_genehmigung.strafe_offen", ("m", M(s.Offen))) : "" }); }
        if (K.Expeditionen.GeschlosseneLaender(Ich) is { Count: > 0 } zu) { z.Add(Zwischen(T("karriere_genehmigung.geschlossen"))); z.Add(new(string.Join(", ", zu.Select(Landname)), "")); }
        yield return new Block("fahrten", T("karriere_genehmigung.fahrten"), "links", false, z) { Suche = _suche, Suchwort = T("karriere_genehmigung.anderer") };
        if ((Die?.Ziel ?? _berg) is { Length: > 0 } ziel) { yield return Berg(ziel, Die); if (Ohne(ziel, Die) is { } o) yield return o; } else yield return new Block("berg", T("karriere_genehmigung.kein_berg"), "rechts", true, Array.Empty<Blattzeile>()) { Text = new[] { T("karriere_genehmigung.suche") } };
    }

    private Block Berg(string ziel, Fahrt? f)
    {
        var b = K.Regeln.Berge[ziel]; int leute = f?.Leute.Count ?? 1; var tag = f?.Abreise ?? K.Heute.AddYears(1); var g = K.Expeditionen.Genehmigung(Ich, ziel, tag, leute); string wo = Mit(Hoehe(b.Hoehe), string.Join(", ", b.Laender.Select(Landname))); var z = new List<Blattzeile>(); var knoepfe = new List<Knopf>();
        foreach (var x in K.Expeditionen.Genehmigungszeiten(Ich, ziel, leute, Zeiten, f?.Abreise))
        {
            bool frei = x.Stand == Genehmigungsstand.Noetig && !x.ZuSpaet; string was = T("karriere_genehmigung.zeit_" + x.Saison, ("jahr", x.Jahr)); var k = new List<Knopf>(); var ab = x.Ab; int seine = x.SeineFahrt; bool meine = f is not null && ab == f.Abreise;
            if (x.WerHat == Ich && seine > 0) k.Add(Zu("mein" + seine, T("karriere_zuhause.ansehen"), Karriereseitennamen.Fahrt, () => A.Fahrt = seine)); else if (x.WerHat > 0) k.Add(Tut("frag" + seine, T("karriere_genehmigung.mitfragen"), () => { K.Expeditionen.SchreibeAn(seine, new Absprache(Beitragsart.Geteilt)); _gefragt.Add(seine); }, _gefragt.Contains(seine) ? T("karriere_fahrt.gefragt") : "")); else if (frei && f is null) k.Add(Zu("plan" + ab.DayNumber, T("karriere_vorhaben.planen"), Karriereseitennamen.Tour, () => { A.Plan = new Tourplan(); A.Plan.Nimm(K, ziel, ""); A.Plan.Ab = ab; }));
            z.Add(new Blattzeile(was, T(x.WerHat > 0 ? "karriere_genehmigung.zeit_vergeben" : x.Stand == Genehmigungsstand.Gesperrt ? "karriere_genehmigung.zeit_zu" : x.ZuSpaet ? "karriere_genehmigung.zeit_spaet" : "karriere_genehmigung.zeit_frei"), frei ? "ok" : "achtung", k.ToArray()) { Unten = x.WerHat == Ich ? T("karriere_genehmigung.du_hast") : x.WerHat > 0 ? T("karriere_genehmigung.hat", ("name", NameVon(x.WerHat))) : meine && (K.Expeditionen.AntragLaeuft(f!.Nr) || K.Expeditionen.DarfLos(f.Nr)) ? "" : T("karriere_genehmigung.antrag_bis", ("tag", F.TagMonatJahr(meine && K.Expeditionen.AntragBis(f!.Nr) is { } bis ? bis : x.AntragBis))) });
        }
        if (z.Count == 0) z.Add(new(T("karriere_genehmigung.braucht_keine"), "", "ok"));
        // Wer eine Genehmigung hat, ist kein Geheimnis. Jeden davon kann man fragen, ob man mit eigenem Team mitkann (P235)
        var haben = K.Expeditionen.Genehmigte(ziel).Where(x => !x.Leute.Contains(Ich)).ToArray(); if (haben.Length > 0) z.Add(Zwischen(T("karriere_genehmigung.wer_darf")));
        foreach (var x in haben.Take(Treffer))
        {
            int nr = x.Nr; if (K.Expeditionen.Zugesagt(ziel) is { } zu && zu.Dach == nr) { z.Add(new Blattzeile(NameVon(x.Leiter), F.MonatJahr(x.Abreise.Month, x.Abreise.Year), "ok", Zu("zusage" + nr, T("karriere_vorhaben.planen"), Karriereseitennamen.Tour, () => { A.Plan = new Tourplan(); A.Plan.Nimm(K, ziel, ""); A.Plan.Ab = x.Abreise; A.Plan.PasstZurZusage(K, x.Route); })) { Gesicht = x.Leiter, Unten = T("karriere_genehmigung.zugesagt") }); continue; }
            int eigene = f is not null && f.Ziel == ziel && !K.Expeditionen.DarfLos(f.Nr) ? f.Nr : K.Expeditionen.EigeneFahrt(nr); string grund = K.Expeditionen.MitlaufHindernis(nr, Ich, eigene); bool offen = K.Fragen.Offen.Any(q => q.Art == "expeditionen/mitlauf" && q.Zahl == nr); var antwort = K.Expeditionen.MitlaufAntwortBis(nr);
            z.Add(new Blattzeile(NameVon(x.Leiter), F.MonatJahr(x.Abreise.Month, x.Abreise.Year), "", new Knopf("team" + nr, T("karriere_genehmigung.eigenes_team"), () => { K.Verteiler.Schritt(() => K.Expeditionen.FrageEigenesTeam(nr, eigene)); if (K.Fragen.Offen.FirstOrDefault(q => q.Art == "expeditionen/mitlauf" && q.Zahl == nr) is not { } q) return null; A.Frage = q.Nr; return Karriereseitennamen.Frage; }, antwort is not null ? T("karriere_fahrt.gefragt") : grund.Length > 0 && !offen ? T("karriere_expeditionen.mitlauf_geht_nicht_" + grund, ("wer", NameVon(x.Leiter)), ("ziel", Bergname(ziel))) : "")) { Gesicht = x.Leiter, Unten = antwort is { } am ? T("karriere_fahrt.antwortet_am", ("tag", F.TagMonat(am))) : "" });
        } var zahlen = new List<Blattzeile>(); if (g.Stand != Genehmigungsstand.Unnoetig) { zahlen.Add(new(T("karriere_genehmigung.kostet"), M(g.Preis))); zahlen.Add(new(T("karriere_genehmigung.vorlauf"), g.VorlaufMonate == 0 ? T("karriere_genehmigung.vor_ort") : T("karriere_genehmigung.monate", ("zahl", g.VorlaufMonate)))); zahlen.Add(new(T("karriere_genehmigung.plaetze"), T("karriere_genehmigung.platz_" + K.Expeditionen.Platz(ziel, tag).ToString().ToLowerInvariant()))); if (g.VorlaufMonate > 0) zahlen.Add(new(T("karriere_genehmigung.antwort"), T("karriere_genehmigung.monatsende"))); }
        if (f is not null)
        {
            bool antrag = g.Stand != Genehmigungsstand.Unnoetig && !K.Expeditionen.DarfLos(f.Nr) && !K.Expeditionen.AntragLaeuft(f.Nr); int nr = f.Nr;
            if (antrag) knoepfe.Add(new Knopf("antrag", T("karriere_genehmigung.beantragen"), () => { K.Verteiler.Schritt(() => K.Expeditionen.Beantrage(nr)); if (K.Fragen.Offen.FirstOrDefault(q => q.Zahl == nr && q.Art is "expeditionen/antrag" or "expeditionen/leer") is not { } q) return null; A.Frage = q.Nr; return Karriereseitennamen.Frage; }, f.Leiter != Ich ? T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter))) : "", true)); knoepfe.Add(Zu("zur_fahrt", T("karriere_genehmigung.zur_fahrt"), Karriereseitennamen.Fahrt, () => A.Fahrt = nr));
        }
        knoepfe.Add(ZumBerg("zum_berg", ziel, T("karriere_genehmigung.zum_berg"))); return new Block("berg", Bergname(ziel), "rechts", true, z, knoepfe.ToArray()) { Neben = wo, Zahlen = zahlen };
    }
    private readonly HashSet<int> _gefragt = new();

    /// <summary>Was geschieht, wenn man ohne geht. Alle Zahlen kommen vom Kern, auch die Länge der Sperre.</summary>
    private Block? Ohne(string ziel, Fahrt? f)
    {
        var tag = f?.Abreise ?? K.Heute.AddYears(1); var leute = f?.Leute ?? new[] { Ich }; if (K.Expeditionen.Genehmigung(Ich, ziel, tag, leute.Count).Stand == Genehmigungsstand.Unnoetig || f is not null && K.Expeditionen.DarfLos(f.Nr)) return null; var o = K.Expeditionen.OhneGenehmigung(Ich, ziel, tag, leute, f?.Nr ?? 0); string land = Landname(K.Regeln.Berge[ziel].Laender[0]);
        var z = new List<Blattzeile> { new(T("karriere_genehmigung.erwischt"), T("karriere_genehmigung.erwischt_satz")), new(T("karriere_genehmigung.nicht_erwischt"), T("karriere_genehmigung.nicht_erwischt_satz", ("prozent", o.AmtProzent))) }; foreach (int w in o.Nicht.Take(3)) z.Add(new(T("karriere_genehmigung.kommt_nicht", ("name", NameVon(w))), "", "achtung") { Gesicht = w });
        var k = new List<Knopf>(); if (f is not null) k.Add(Sicher("heimlich", T("karriere_genehmigung.ohne_gehen"), () => K.Expeditionen.GehHeimlich(f.Nr), f.Leiter != Ich ? T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter))) : o.FuerVerein ? T("karriere_genehmigung.fuer_verein") : "") with { Ton = "rot" });
        return new Block("ohne", T("karriere_genehmigung.ohne"), "rechts", false, z, k.ToArray()) { Zahlen = new[] { new Blattzeile(T("karriere_genehmigung.gefahr"), T("karriere_kredit.prozent", ("zahl", o.Prozent)), "rot"), new Blattzeile(T("karriere_genehmigung.strafe"), M(o.Strafe), "rot"), new Blattzeile(T("karriere_genehmigung.sperre_land", ("land", land)), T(o.SperreJahre == 1 ? "karriere_kredit.ein_jahr" : "karriere_kredit.viele_jahre", ("zahl", o.SperreJahre)), "rot") } };
    }
}
