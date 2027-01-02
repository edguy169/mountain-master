using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Namen von Touren, Routen und Leistungen, so wie sie auf den Seiten Climbers, All climbers und im Rückblick stehen.</summary>
internal sealed class Tournamen
{
    private static readonly Lazy<Dictionary<string, string[]>> Alte = new(() => { var asm = typeof(Tournamen).Assembly; using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith(".alte_touren.json", StringComparison.Ordinal)))!; return JsonSerializer.Deserialize<Dictionary<string, string[]>>(s)!; });
    private readonly Karrierewelt _k;
    public Tournamen(Karrierewelt k) => _k = k;
    private Texte T => _k.Kern.Texte;
    private string Berg(string ziel) => _k.Kern.Texte.Name(_k.Regeln.Berge.Finde(ziel)?.Name ?? "");

    /// <summary>Eine Tour aus daten/startansehen_1963.json. Dort stehen deutsche und englische Namen gemischt, hier kommt der in der Sprache des Spielers.</summary>
    public string Alt(string tour) => Alte.Value.TryGetValue(tour, out var n) ? n[T.Sprache == "de" ? 1 : 0] : tour;
    /// <summary>Berg und Route. Ohne Namen der Route nur der Berg.</summary>
    public string Tour(string ziel, string route) { string b = Berg(ziel), r = route.Length > 0 ? _k.Ruhm.Routenname(ziel, route) : ""; return r.Length > 0 && r != b ? b + ", " + r : b; }
    public string Als(Chronikart art) => T.Hole("karriere_person.erste_" + art.ToString().ToLowerInvariant());

    /// <summary>Was er geleistet hat, in einer Zeile, etwa „Everest, first ascent“.</summary>
    public string Leistung(Leistungseintrag l, IReadOnlyList<Chronikeintrag> chronik)
    {
        if (l.Art == Leistungsart.Sammelziel) return T.Hole(Ruhmtexte.Liste(l.Route)); if (l.Art == Leistungsart.Ehrung) return T.Hole("karriere_person.ehrung_" + l.Route); if (l.FahrtNr == 0 && l.Route.Length > 0 && _k.Regeln.Berge.Finde(l.Ziel) is null) return Alt(l.Route);
        bool kennung = l.Route.StartsWith("ROUTE_", StringComparison.Ordinal);      // sonst ist es der Name der Tour aus der Zeit vor 1963
        // Steht es auch als Rekord in der Chronik, sagt es das Wichtigste dazu
        var e = chronik.Where(c => c.Ziel == l.Ziel && c.Tag.Year == l.Jahr && c.Art is not (Chronikart.HoechsterPunkt or Chronikart.Sammelziel)).OrderBy(c => c.Art).FirstOrDefault(); if (l.FahrtNr == 0 && l.Route.Length > 0 && !kennung && (e is null || Alt(l.Route).Contains(Als(Chronikart.Erstbesteigung), StringComparison.Ordinal))) return Alt(l.Route);
        string name = e?.Art == Chronikart.Erstbesteigung || l.FahrtNr == 0 && !kennung ? Berg(l.Ziel) : Tour(l.Ziel, l.Route); return e is null ? name : name + ", " + Als(e.Art);
    }
}

public sealed partial class PersonSeite
{
    private Tournamen? _namen; private Karrierewelt? _namenVon;
    private Tournamen Namen { get { if (_namen is null || !ReferenceEquals(_namenVon, K)) (_namen, _namenVon) = (new Tournamen(K), K); return _namen; } }
    private string Leistungsname(Leistungseintrag l, IReadOnlyList<Chronikeintrag> chronik) => Namen.Leistung(l, chronik);

    /// <summary>Weiß man von dieser Tour? Von der eigenen Familie, von Freunden und von Toten, die ihre Seite behalten, alles, sonst was in der Zeitung stand (P305, P304).</summary>
    private bool KenntTour(int wer, Toureintrag t) => !K.SpielerLebt || Ich(wer) || !K.Bestand.Lebt(wer) || Dabei(t, K.Spieler) || (Lebenslauf is { } l && (l.WarSpieler(wer) || l.ErfaehrtPrivates(wer))) || K.Ruhm.KamInDieNews(t);
    private static bool Dabei(Toureintrag t, int wer) => t.Oben.Contains(wer) || t.Dabei.Contains(wer);
    private const int NamenImMit = 2;
    private string Mit(Toureintrag t, int wer)
    {
        var l = t.Oben.Concat(t.Dabei).Distinct().Where(x => x != wer).ToList(); if (l.Remove(K.Spieler)) l.Insert(0, K.Spieler); if (l.Count == 0) return T(P + "allein");
        string s = string.Join(", ", l.Take(NamenImMit).Select(x => Ich(x) ? T(P + "dir") : NameVon(x))); return l.Count > NamenImMit ? T(P + "und_mehr", ("namen", s), ("zahl", l.Count - NamenImMit)) : s;
    }

    private sealed record Zeit(DateOnly Tag, string Wann, string Was, string Mit, string Wie, string Art, string Farbe, int Tour = -1);

    private void Geschichte(JsonObject o, Mensch? p, Altprofil? alt)
    {
        var l = new List<Zeit>(); var touren = Array.Empty<Toureintrag>(); bool tagebuch = p is not null && Ich(p.Nummer) && K.Beziehungen.Tagebuch.Count > 0; if (_nur == "tagebuch" && !tagebuch) _nur = "alles";
        string Wann(Chronikeintrag e) => e.Ungefaehr ? T(P + "um", ("jahr", Jahr(e.Tag.Year))) : Jahr(e.Tag.Year);
        void Frueher(IReadOnlyList<Chronikeintrag> chronik, IEnumerable<Leistungseintrag> taten)
        {
            // Vor 1963 steht nur das Jahr fest. Dieselbe Tour kann in beiden Listen stehen
            var schon = new HashSet<(int, string)>(); foreach (var t in taten.Where(t => t.FahrtNr == 0 && t.Jahr < Startregeln.ErstesJahr && t.Art is Leistungsart.Frueher or Leistungsart.Tour)) { string n = Leistungsname(t, chronik); if (n.Length == 0) continue; if (t.Ziel.Length > 0) schon.Add((t.Jahr, t.Ziel)); l.Add(new(new DateOnly(t.Jahr, 1, 1), Jahr(t.Jahr), n, "", "", "tour", "")); }
            foreach (var e in chronik.Where(e => e.NurJahr && !schon.Contains((e.Tag.Year, e.Ziel)))) l.Add(new(e.Tag, Wann(e), Namen.Tour(e.Ziel, e.Art == Chronikart.Erstbesteigung ? "" : e.Route) + ", " + Namen.Als(e.Art), "", "", "tour", ""));
        }
        if (alt is not null) { Frueher(alt.Geschichte, alt.Groesste); l.Add(new(new DateOnly(alt.Gestorben, 12, 31), Jahr(alt.Gestorben), Satz(alt.Tod), "", "", "leben", "achtung")); }
        else if (p is not null)
        {
            int w = p.Nummer; Frueher(K.Ruhm.ChronikVon(w), K.Ruhm.Leistungen(w).Where(t => t.FahrtNr == 0)); touren = K.Ruhm.TourenVon(w).ToArray();
            for (int i = 0; i < touren.Length; i++) if (KenntTour(w, touren[i])) { var t = touren[i]; var (wie, farbe) = Ausgang(t, w); string neu = K.Ruhm.ChronikVon(w).Where(e => e.Tag == t.Tag && e.Ziel == t.Ziel && e.Art != Chronikart.HoechsterPunkt).OrderBy(e => e.Art).Select(e => ", " + Namen.Als(e.Art)).FirstOrDefault() ?? ""; l.Add(new(t.Tag, F.TagMonatJahr(t.Tag), Namen.Tour(t.Ziel, t.Route) + neu, Mit(t, w), wie, "tour", farbe, i)); }
            foreach (var e in Lebenslauf?.Leben(w) ?? Array.Empty<Lebensereignis>()) if (Lebenssatz(e, w) is { Length: > 0 } s) l.Add(new(e.Tag, F.TagMonatJahr(e.Tag), s, "", "", "leben", e.Art is Momentart.Tod or Momentart.Verletzt or Momentart.Schaden or Momentart.HerzOderSchlag ? "achtung" : ""));
        }
        if (_nur == "tagebuch") l.Clear(); if (tagebuch && _nur is "tagebuch" or "alles") l.AddRange(K.Beziehungen.Tagebuch.Select(z => new Zeit(z.Tag, F.TagMonatJahr(z.Tag), Satz(z.Text), "", "", "tagebuch", ""))); if (_nur == "touren") l.RemoveAll(z => z.Art != "tour"); else if (_nur == "leben") l.RemoveAll(z => z.Art != "leben");
        var reihe = _aeltesteZuerst ? l.Select((z, i) => (z, i)).OrderBy(x => x.z.Tag).ThenBy(x => x.i) : l.Select((z, i) => (z, i)).OrderByDescending(x => x.z.Tag).ThenByDescending(x => x.i);
        o["geschichte"] = new JsonObject
        {
            ["nur"] = _nur, ["filter"] = Liste(new[] { "alles", "touren", "leben" }.Concat(tagebuch ? new[] { "tagebuch" } : Array.Empty<string>()).Select(f => new JsonObject { ["id"] = f, ["name"] = T(P + "nur_" + f) })), ["auf"] = _aeltesteZuerst, ["leer"] = l.Count > 0 ? "" : T(P + (p is not null && Ich(p.Nummer) ? "noch_nichts" : "weiss_nichts_davon")),
            ["zeilen"] = Liste(reihe.Select(x => new JsonObject { ["wann"] = x.z.Wann, ["was"] = x.z.Was, ["mit"] = x.z.Mit, ["wie"] = x.z.Wie, ["art"] = x.z.Art, ["farbe"] = x.z.Farbe, ["nr"] = x.z.Tour })),
        };
        if (_tour >= 0 && _tour < touren.Length && p is not null && KenntTour(p.Nummer, touren[_tour])) o["tour"] = Tourblatt(touren[_tour], Lebenslauf?.Bericht(p.Nummer, touren[_tour].Ziel, touren[_tour].Tag));
    }

    private (string Wie, string Farbe) Ausgang(Toureintrag t, int w) => t.Tote.Contains(w) ? (T(P + (t.Ausgang == Tourausgang.Verschwunden ? "ging_verschwunden" : "ging_tot")), "achtung") : t.Oben.Contains(w) ? (T(P + (t.Leiter == w && t.Expedition ? "ging_geleitet" : "ging_oben"), Frau(w)), "ok")
        : t.Ausgang == Tourausgang.Oben || t.Oben.Count > 0 ? (T(P + "ging_geholfen"), "") : (T(P + "ging_umgekehrt"), "achtung");

    /// <summary>Alles, was die Chronik über eine Tour weiß. Von den eigenen Touren dazu der Bericht und das Tagebuch.</summary>
    private JsonObject Tourblatt(Toureintrag t, Seitenthema.Tourbuch? b)
    {
        var z = new List<JsonObject>(); void Dazu(string name, string wert) { if (wert.Length > 0) z.Add(Paar(T(P + "blatt_" + name), wert)); } var leute = t.Oben.Concat(t.Dabei).Distinct().ToArray();
        Dazu("ausgang", T(Ruhmtexte.Name(t.Ausgang).Schluessel)); if (t.Hoechster > 0) Dazu("hoechster", F.Meter(t.Hoechster)); if (t.Stunden > 0) Dazu("stunden", T(P + "stunden", ("zahl", F.Zahl(t.Stunden, t.Stunden < 10 ? 1 : 0))));
        Dazu("art", string.Join(", ", new[] { t.Expedition ? "art_expedition" : leute.Length == 1 ? "art_allein" : "", t.Winter ? "art_winter" : "", t.Flaschen ? "art_flaschen" : "", t.Ueberschreitung ? "art_ueberschreitung" : "" }.Where(x => x.Length > 0).Select(x => T(P + x))));
        if (t.Bohrhaken >= 1) Dazu("bohrhaken", F.Zahl(t.Bohrhaken)); if (t.Gerettet.Count > 0) Dazu("gerettet", string.Join(", ", t.Gerettet.Select(NameVon)));
        if (b is not null) { z.Clear(); z.AddRange(b.Zeilen.Select(x => Paar(F.Lies(x[0]), F.Lies(x[1])))); }
        string Rolle(int w) => string.Join(", ", t.Rollen(w).Select(r => T(Ruhmtexte.Name(r).Schluessel, Frau(w))).Concat(t.Tote.Contains(w) ? new[] { T(P + "ging_tot") } : t.Oben.Contains(w) ? new[] { T(P + "ging_oben") } : Array.Empty<string>()));
        return new JsonObject { ["titel"] = Namen.Tour(t.Ziel, t.Route), ["zeit"] = F.TagMonatJahr(t.Tag), ["zeilen"] = Liste(z), ["teile"] = Liste((b?.Teile ?? Array.Empty<(string, string[][])>()).Select(x => new JsonObject { ["titel"] = F.Lies(x.Item1), ["zeilen"] = Liste(x.Item2.Select(y => new JsonObject { ["links"] = F.Lies(y[0]), ["rechts"] = F.Lies(y[1]) })) })), ["leute"] = Liste(leute.Concat(t.Retter.Except(leute)).Where(w => K.Bestand.Finde(w) is not null).Select(w => new JsonObject { ["id"] = Nr(w), ["name"] = NameVon(w), ["was"] = Rolle(w) })) };
    }

    private string Lebenssatz(Lebensereignis e, int w)
    {
        string wer = e.Art == Momentart.Tod ? "" : NameVon(e.Wer); bool ohne = wer.Length == 0; var mit = ("wer", (object)wer);
        switch (e.Art)
        {
            case Momentart.Zusammen: return T(P + (ohne ? "leben_zusammen_ohne" : "leben_zusammen"), mit); case Momentart.Hochzeit: return T(P + (ohne ? "leben_hochzeit_ohne" : "leben_hochzeit"), mit); case Momentart.Getrennt: return T(P + (ohne ? "leben_getrennt_ohne" : "leben_getrennt"), mit); case Momentart.Kind: return T(P + "leben_kind");
            case Momentart.Mentor: return T(P + "leben_mentor", mit); case Momentart.MentorVorbei: return T(P + "leben_mentorvorbei", mit); case Momentart.Schuetzling: return T(P + "leben_schuetzling", mit);
            case Momentart.Verletzt: return T(P + "leben_verletzt", ("zahl", e.Zahl)); case Momentart.Schaden: return T(P + "leben_schaden", ("was", T(Koerpertexte.Schluessel((Zustandsart)e.Zahl)))); case Momentart.HerzOderSchlag: return Gross(T(Koerpertexte.Schluessel((Zustandsart)e.Zahl)));
            case Momentart.Ehrung: return T(P + "ehrung_" + e.Was); case Momentart.Halbrente: return T(P + "leben_halbrente"); case Momentart.Aufgehoert: return T(P + "leben_aufgehoert"); case Momentart.Comeback: return T(P + "leben_comeback");
            case Momentart.Umzug: return T(P + "leben_umzug", ("ort", Ort(e.Was))); case Momentart.Beruf: return e.Was.Length == 0 ? "" : T(P + "leben_beruf", ("beruf", Kern.Texte.Hole(Geldtexte.Beruf(e.Was, K.Bestand.Finde(w)?.Kletterer.Frau == true)))); case Momentart.Buch: return T(P + "leben_buch"); case Momentart.Film: return T(P + "leben_film");
            case Momentart.Traum: return T(P + "leben_traum", ("was", Traum(w, e.Zahl, e.Was))); case Momentart.Tod: return Gross(Tod(e)); default: return "";
        }
    }
    private static string Gross(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];
    private string Traum(int wer, int nr, string berg) { bool frau = K.Bestand.Finde(wer)?.Kletterer.Frau == true; string z = Kern.Texte.Hole(Berg(berg).Length > 0 ? MountainMaster.Kern.Karriere.Planung.Planungstexte.ZielMitBerg(nr, frau) : MountainMaster.Kern.Karriere.Planung.Planungstexte.Ziel(nr, frau)); return Berg(berg) is { Length: > 0 } b ? z + " (" + b + ")" : z; }
}
