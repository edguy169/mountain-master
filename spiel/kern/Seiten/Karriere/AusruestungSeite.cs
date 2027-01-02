using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Die Ausrüstung: zuhause, eingelagert und dabei (oberflaeche/gear_home.png, gear_stored.png und gear_with_you.png, P31, P139, P141, P245, Merkliste 58).</summary>
public sealed class AusruestungSeite : Lebensseite
{
    private string _wo = "", _teil = ""; private bool _billig; private readonly HashSet<string> _bestellt = new(StringComparer.Ordinal);
    protected override void VonVorn() { base.VonVorn(); (_wo, _teil, _billig) = ("", "", false); _bestellt.Clear(); }
    internal AusruestungSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Ausruestung, "Gear, was man hat, was fehlt und was es kostet",
        new Angabe("punkte", Typ.Liste, "Orte auf der Weltkarte bei Eingelagertem, je x und y von 0 bis 1 und name, sonst leer")) { }

    private string Wo => _wo.Length > 0 ? _wo : Daheim ? "daheim" : "dabei";
    protected override string Titel => T("karriere_ausruestung.titel");
    protected override IEnumerable<Knopf> Reiter => K.SpielerLebt ? new[] { "daheim", "lager", "dabei" }.Select(w => Zeigt("wo_" + w, T("karriere_ausruestung.wo_" + w), () => _wo = w, Wo == w)) : Array.Empty<Knopf>();

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        if (Wo == "lager") { foreach (var b in Lager()) yield return b; yield break; }
        // Auf einer Reise hat man alles bei sich, was man besitzt (IGeld.FuerDenBerg), zuhause liegt dann nichts
        bool hier = Wo == "daheim" == Daheim; if (!hier) { yield return new Block("leer", "", "breit", false, Array.Empty<Blattzeile>()) { Text = new[] { T(Daheim ? "karriere_ausruestung.nicht_weg" : "karriere_ausruestung.alles_dabei") } }; yield break; }
        if (Reise() is { } f) yield return Fuer(f); yield return Sachen(); if (_teil.Length > 0) yield return Laden(); else yield return Angebot(); if (!Daheim) yield return Bestellen();
    }

    private Fahrt? Reise() => K.Fahrten.Laufende(Ich) ?? K.Fahrten.Naechste(Ich);
    private IReadOnlyList<string> Fehlt(Fahrt f) => K.Geld.Braucht(Ich, f.Ziel, f.Route, f.Art).Where(t => !K.Geld.Hat(Ich, t, f.Ziel)).ToArray();

    /// <summary>Oben auf Papier: was man für die nächste Tour braucht und was davon fehlt.</summary>
    private Block Fuer(Fahrt f)
    {
        var braucht = K.Geld.Braucht(Ich, f.Ziel, f.Route, f.Art); var fehlt = Fehlt(f); var hab = K.Geld.Ausruestung(Ich).Concat(K.Geld.TeileBei(Ich, K.Expeditionen.Startort(f.Ziel))).ToArray(); var z = new List<Blattzeile>();
        foreach (string t in braucht) { bool da = !fehlt.Contains(t), kaputt = da && hab.Where(a => a.Teil == t).All(a => a.Zustand != Geraetezustand.Gut); z.Add(new(Teilname(t), da ? kaputt ? T("karriere_ausruestung.angeschlagen") : T("karriere_ausruestung.da") : T("karriere_ausruestung.fehlt"), da && !kaputt ? "ok" : "achtung")); }
        var k = new List<Knopf>(); var wahl = Array.Empty<Wahlreihe>(); if (fehlt.Count > 0 && Daheim) { var zettel = K.Geld.Einkaufszettel(Ich, fehlt, f.Ziel, _billig); int m = zettel.Kauft.Count > 0 ? zettel.Summe : K.Geld.Preis(Ich, fehlt.Where(t => !K.Geld.Bestellt(Ich, t)).ToArray(), _billig); if (m > 0) { k.Add(Tut("alles", T(zettel.Kauft.Count > 0 && zettel.Offen.Count > 0 ? "karriere_tour.kaufen_teil" : "karriere_ausruestung.kaufe_alles", ("m", M(m))), () => K.Geld.KaufeFehlendes(Ich, fehlt, f.Ziel, _billig), zettel.Kauft.Count == 0 ? T("karriere_tour.zu_wenig") : "", true));
            // Neu oder so billig wie möglich (P141, WM-LÜCKEN F29). Vorgeschlagen ist das Neue
            wahl = new[] { new Wahlreihe("", new[] { Zeigt("neu", T("karriere_ausruestung.das_neueste"), () => _billig = false, !_billig), Zeigt("billig", T("karriere_ausruestung.das_billigste"), () => _billig = true, _billig) }) }; } }
        return new Block("reise", T("karriere_ausruestung.reise", ("berg", Bergname(f.Ziel)), ("tag", F.TagMonat(f.Laeuft ? f.BergAb : f.Abreise))), "breit", true, z, k.ToArray()) { Wahl = wahl, Text = new[] { T(f.Laeuft ? "karriere_ausruestung.diese_reise" : "karriere_ausruestung.naechste_reise") } };
    }

    /// <summary>Jedes Teil, das es gibt, eine Zeile, mit dem Stück, das man davon hat.</summary>
    private Block Sachen()
    {
        var hab = K.Geld.Ausruestung(Ich).GroupBy(a => a.Teil).ToDictionary(g => g.Key, g => g.OrderBy(a => a.Zustand).ThenByDescending(a => a.GekauftJahr).ToArray()); var f = Reise(); var fehlt = f is null ? Array.Empty<string>() : Fehlt(f); var markt = Hier(); var z = new List<Blattzeile>();
        foreach (var t in Markt.Teile)
        {
            string id = t.Id; if (hab.TryGetValue(id, out var stuecke))
            {
                foreach (var (a, i) in stuecke.Select((a, i) => (a, i)))
                {
                    var k = new List<Knopf>(); if (i == 0 && a.Zustand == Geraetezustand.Angeschlagen && !a.ZuAlt) k.Add(Tut("flicken_" + id, T("karriere_ausruestung.flicken"), () => K.Geld.Flicke(Ich, id), "", true));
                    if (Daheim && i == 0 && a.Verkaufswert > 0) k.Add(Tut("verkaufen_" + id, T("karriere_ausruestung.verkaufen", ("m", M(a.Verkaufswert))), () => K.Geld.Verkaufe(Ich, id)));
                    if (i == 0 && a.Zustand != Geraetezustand.Kaputt && K.Expeditionen.LagertBei(Ich).Length > 0) { int miete = K.Expeditionen.Teilmiete(Ich, a.Modell); k.Add(Tut("lassen_" + id, T("karriere_ausruestung.hier_lassen", ("m", M(miete))), () => K.Expeditionen.LagereTeilEin(Ich, a.Modell), Zuwenig(miete))); }
                    string modell = Modellname(id, a.Modell), teil = Teilname(id), stand = a.Zustand switch { Geraetezustand.Gut => "gut", Geraetezustand.Kaputt => "kaputt", _ => a.ZuAlt ? "alt" : "angeschlagen" };
                    z.Add(new Blattzeile(teil, T("karriere_ausruestung.stand_" + stand), a.Zustand == Geraetezustand.Gut ? "ok" : "achtung", k.ToArray()) { Vorn = T("karriere_ausruestung.seit", ("jahr", a.GekauftJahr)), Unten = modell == teil ? "" : modell, Klick = i == 0 ? Zeigt("teil_" + id, teil, () => _teil = id, _teil == id) : null });
                }
                continue;
            }
            bool gibt = markt.Any(a => a.Teil == id) || K.Geld.Bestellbar(Ich, false).Any(a => a.Teil == id); string kein = fehlt.Contains(id) ? "fehlt" : gibt ? "keins" : t.Modelle.All(m => m.KaufbarAb > K.Heute.Year) ? "noch_nicht" : "nicht_hier";
            z.Add(new Blattzeile(Teilname(id), T("karriere_ausruestung.kein_" + kein), fehlt.Contains(id) ? "achtung" : "leer") { Vorn = "", Klick = Zeigt("teil_" + id, Teilname(id), () => _teil = id, _teil == id) });
        }
        return new Block("sachen", "", "links", false, z);
    }

    /// <summary>Was es dort zu kaufen gibt, wo man gerade ist.</summary>
    private IReadOnlyList<Marktangebot> Hier() => Daheim || Reise() is not { } f ? K.Geld.Markt(Ich) : K.Regeln.Berge[f.Ziel].Laender.SelectMany(l => K.Geld.Markt(Ich, l)).Distinct().ToArray();
    private string Zuwenig(int m) => Geldgrund(Ich, m);

    /// <summary>Das gewählte Teil mit allem, was es dazu zu kaufen gibt.</summary>
    private Block Laden()
    {
        string id = _teil; var z = new List<Blattzeile>(); var alt = K.Geld.Ausruestung(Ich).Where(a => a.Teil == id).Select(a => a.Verkaufswert).DefaultIfEmpty(0).Max();
        foreach (var a in Hier().Where(a => a.Teil == id)) { int m = a.Zusammen; z.Add(new Blattzeile(a.Gebraucht ? T("karriere_ausruestung.gebraucht") : T("karriere_ausruestung.ladenneu"), M(m), "", Tut("kauf" + z.Count, T("karriere_ausruestung.kaufen"), () => K.Geld.Kaufe(Ich, a), Zuwenig(m), !a.Gebraucht)) { Unten = a.Gebraucht ? T("karriere_ausruestung.gebraucht_satz") : Modellname(id, a.Modell) is var n && n != Teilname(id) ? n : "" }); }
        if (Daheim) foreach (var a in K.Geld.Bestellbar(Ich, false).Where(a => a.Teil == id && !Hier().Any(h => h.Modell == a.Modell && !h.Gebraucht))) z.Add(Bestellung(a, z.Count));
        var knoepfe = new List<Knopf>(); if (alt > 0 && Daheim && Hier().FirstOrDefault(a => a.Teil == id && !a.Gebraucht) is { } neu) knoepfe.Add(Tut("tauschen", T("karriere_ausruestung.tauschen", ("m", M(Math.Max(0, neu.Zusammen - alt)))), () => K.Geld.Kaufe(Ich, neu, true), Zuwenig(neu.Zusammen - alt)));
        return new Block("laden", Teilname(id), "rechts", false, z.Count > 0 ? z : new List<Blattzeile> { new(T("karriere_ausruestung.gibt_es_nicht"), "") }, knoepfe.ToArray()) { Text = new[] { T("karriere_ausruestung.nutzt_" + Kurz(id)) } };
    }
    private string Kurz(string teil) { string s = Markt.Teil(teil).TextSchluessel; return s[(s.IndexOf("teil_", StringComparison.Ordinal) + 5)..]; }

    /// <summary>Ohne Wahl steht rechts, was für die Reise fehlt und hier zu haben ist, sonst alles auf dem Markt.</summary>
    private Block Angebot()
    {
        if (Daheim) return new Block("laden", T("karriere_ausruestung.laden"), "rechts", false, Array.Empty<Blattzeile>()) { Text = new[] { T("karriere_ausruestung.waehle") } };
        var z = Hier().GroupBy(a => a.Teil).Select(g => g.OrderBy(a => a.Gebraucht).First()).Select((a, i) => new Blattzeile(Teilname(a.Teil), M(a.Zusammen), "", Tut("kauf" + i, T("karriere_ausruestung.kaufen"), () => K.Geld.Kaufe(Ich, a), Zuwenig(a.Zusammen)))).ToArray();
        string ort = Reise() is { } f ? Ort(K.Expeditionen.Startort(f.Ziel)) : ""; return new Block("laden", Reise() is { } r && K.Expeditionen.Startort(r.Ziel) == K.Regeln.Berge[r.Ziel].Gebietsname ? T("karriere_ausruestung.laden_gegend") : T("karriere_ausruestung.laden_in", ("ort", ort)), "rechts", false, z.Length > 0 ? z : new[] { new Blattzeile(T("karriere_ausruestung.markt_leer"), "") }) { Neben = z.Length > 0 && Hier().All(a => a.Gebraucht) ? T("karriere_ausruestung.nur_gebraucht") : "" };
    }
    private Blattzeile Bestellung(Marktangebot a, int i)
    {
        var da = K.Heute.AddDays(a.Tage); return new Blattzeile(Modellname(a.Teil, a.Modell), M(a.Zusammen), "", Tut("bestell" + a.Modell + i, T("karriere_ausruestung.bestellen"), () => { if (K.Geld.Kaufe(Ich, a)) _bestellt.Add(a.Modell); }, Zuwenig(a.Zusammen))) { Unten = _bestellt.Contains(a.Modell) ? T("karriere_ausruestung.bestellt") : T("karriere_ausruestung.da_am", ("tag", F.TagMonat(da))) };
    }
    /// <summary>Unterwegs kommt eine Bestellung erst, wenn sie da ist. Was zu spät käme, geht nicht und sagt es.</summary>
    private Block Bestellen()
    {
        var f = Reise(); var fehlt = f is null ? Array.Empty<string>() : Fehlt(f).ToArray(); var z = new List<Blattzeile>();
        foreach (string t in fehlt) foreach (bool schiff in new[] { false, true }) foreach (var a in K.Geld.Bestellbar(Ich, schiff).Where(a => a.Teil == t).TakeLast(1))
                { var da = K.Heute.AddDays(a.Tage); bool spaet = f is { Laeuft: true } && da > f.BergAb; var b = Bestellung(a, z.Count) with { Name = T(schiff ? "karriere_ausruestung.per_schiff" : "karriere_ausruestung.per_flug", ("was", Teilname(t))) }; if (spaet) b = b with { Art = "", Knoepfe = b.Knoepfe.Select(k => k with { Grund = T("karriere_ausruestung.zu_spaet") }).ToArray() }; z.Add(b); }
        return new Block("bestellen", T("karriere_ausruestung.von_zuhause"), "rechts", false, z.Count > 0 ? z : new List<Blattzeile> { new(T("karriere_ausruestung.nichts_fehlt"), "") });
    }

    /// <summary>Zelte, Seile und Kocher früherer Expeditionen und einzelne eigene Teile, die irgendwo liegen (Merkliste 58).</summary>
    private IEnumerable<Block> Lager()
    {
        var alle = K.Expeditionen.Eingelagertes(Ich); int i = 0;
        foreach (var g in alle)
        {
            var p = K.Expeditionen.Lagerpreise(Ich, g.Bei); string start = Ort(K.Expeditionen.Startort(g.Bei)); var plan = K.Fahrten.Von(Ich).FirstOrDefault(f => f.Stand == Fahrtstand.Geplant && K.Expeditionen.Startort(f.Ziel) == start); bool knapp = K.Geld.Konto(Ich) < p.EinJahr && g.BezahltBis <= K.Heute.AddMonths(3);
            var z = g.Teile.Select(m => new Blattzeile(Modellname(Markt.Teile.First(t => t.Modelle.Any(x => x.Id == m)).Id, m), "")).ToList(); z.Add(plan is null ? new(T("karriere_ausruestung.nichts_geplant"), "") : new(T("karriere_ausruestung.brauchst_du", ("berg", Bergname(plan.Ziel)), ("monat", F.MonatJahr(plan.Abreise.Month, plan.Abreise.Year))), "", "ok")); z.Add(new(T(knapp ? "karriere_ausruestung.miete_knapp" : "karriere_ausruestung.miete_weiter", ("m", M(p.EinJahr)), ("tag", F.Tag(g.BezahltBis))), "", knapp ? "achtung" : ""));
            yield return new Block("lager" + i++, start, "lager", false, z, Tut("heim" + i, T("karriere_ausruestung.heimschicken", ("m", M(p.Heim))), () => K.Expeditionen.HoleHeim(Ich, g.Bei), Zuwenig(p.Heim)), Tut("weg" + i, T("karriere_ausruestung.verschenken"), () => K.Expeditionen.Verschenke(Ich, g.Bei))) { Neben = Landname(K.Regeln.Berge[g.Bei].Laender[0]), Zahlen = new[] { new Blattzeile(T("karriere_ausruestung.material"), F.Gewicht(g.Kg)), new Blattzeile(T("karriere_ausruestung.miete"), T("karriere_ausruestung.im_monat", ("m", M((int)Math.Ceiling(g.ImMonat))))), new Blattzeile(T("karriere_ausruestung.bezahlt_bis"), F.TagMonatJahr(g.BezahltBis), knapp ? "achtung" : "") } };
        }
        var daheim = new List<Blattzeile>(); if (K.Expeditionen.Zuhause(Ich) is > 0 and var kg) daheim.Add(new(T("karriere_ausruestung.material_daheim"), F.Gewicht(kg)));
        yield return new Block("einlagern", alle.Count == 0 ? T("karriere_ausruestung.nichts_eingelagert") : T("karriere_ausruestung.mehr_einlagern"), "lager", false, daheim) { Text = new[] { T(K.Expeditionen.LagertBei(Ich).Length > 0 ? "karriere_ausruestung.einlagern_hier" : "karriere_ausruestung.einlagern_satz") } };
    }

    protected override void Mehr(JsonObject o)
    {
        var l = new List<JsonObject>(); if (K.SpielerLebt && Wo == "lager") { string ort = K.Bestand[Ich].Kletterer.Heimat; if (K.Zeit.Ortslage(ort) is { } h) l.Add(Kartenpunkt(h.Breite, h.Laenge, Ort(ort))); foreach (var g in K.Expeditionen.Eingelagertes(Ich)) { var b = K.Regeln.Berge[g.Bei]; l.Add(Kartenpunkt(b.Breite, b.Laenge, K.Expeditionen.Startort(g.Bei))); } }
        o["punkte"] = Liste(l);
    }
}
