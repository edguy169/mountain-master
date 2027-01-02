using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Was ein Brief ist (Anfrage 107): Einladungen und Angebote sind offene Fragen, Antworten auf eigene Bitten hebt Thema 8 auf oder stehen bei den Beziehungen.</summary>
internal static class Briefe
{
    private static readonly HashSet<string> Einladungen = new(StringComparer.Ordinal) { "expeditionen/einladung", "planung/mitkommen", "planung/weiter_mit", "planung/zweiter", "beziehungen/platz_angebot", "beziehungen/mitkommen" };
    private static readonly HashSet<string> Angebote = new(StringComparer.Ordinal) { "geld/vertrag", "geld/verlag", "geld/verlaengern", "geld/auftritt", "geld/bank", "expeditionen/firma", "expeditionen/gast", "expeditionen/gegenangebot", "expeditionen/stelle", "expeditionen/auftrag", "ruhm/werbung", "ruhm/erbe", "beziehungen/mentor_angebot", "beziehungen/mentor_annehmen", "beziehungen/mentor_zahlt", "beziehungen/fuersprache" };
    /// <summary>Die Enden der Kennungen von Texten, mit denen jemand auf eine Bitte antwortet.</summary>
    private static readonly string[] Antworten = { "karriere_expeditionen.kommt_", "karriere_expeditionen.leiter_", "karriere_expeditionen.nimmt_", "karriere_expeditionen.antrag_", "karriere_expeditionen.eigenes_team_", "karriere_geld.er_stiftung_", "karriere_geld.er_bank_nein_", "karriere_beziehungen.mentor_nein_" };
    public static string Art(Karrierefrage q) => Einladungen.Contains(q.Art) ? "einladung" : Angebote.Contains(q.Art) ? "angebot" : "";
    public static bool IstAntwort(TextRef t) => Antworten.Any(a => t.Schluessel.StartsWith(a, StringComparison.Ordinal));
}

/// <summary>Die Post: Einladungen, Antworten und Angebote, sonst nichts (oberflaeche/mail.png, P194, Auftraggeber 01.01.2027). Jeder Brief ist in der Ichform seines Absenders. Die Sätze sind Arbeitssätze, die fertigen schreibt TEXTE.</summary>
public sealed class PostSeite : Lebensseite
{
    private string _nur = "alle", _offen = "";
    protected override void VonVorn() { base.VonVorn(); (_nur, _offen) = ("alle", ""); }
    internal PostSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Post, "Mail, Einladungen, Antworten und Angebote (P194)",
        new Angabe("brief", Typ.Objekt, "text (der offene Brief in der Ichform) und ohne (ja, wenn der Absender kein Gesicht hat)")) { }
    protected override string Titel => T("karriere_post.titel");

    private sealed record Brief(string Id, string Art, DateOnly Tag, int Von, string Absender, TextRef Text, Karrierefrage? Frage);
    private List<Brief> Alle()
    {
        var l = new List<Brief>(); foreach (var q in K.Fragen.Offen) if (Briefe.Art(q) is { Length: > 0 } art) l.Add(new("q" + q.Nr, art, K.Heute, K.Bestand.Finde(q.Von) is null ? 0 : q.Von, Absender(q.Von, q.Text, q.Art), q.Text, q)); int i = 0;
        foreach (var z in K.Beziehungen.Tagebuch.Where(z => Briefe.IstAntwort(z.Text)).Select(z => (z.Tag, z.Wer, z.Text)).Concat((K.Seiten as Seitenthema)?.Antworten.Select(z => (z.Tag, z.Wer, z.Text)) ?? Enumerable.Empty<(DateOnly, int, TextRef)>()).OrderByDescending(z => z.Item1)) l.Add(new("a" + i++, "antwort", z.Item1, K.Bestand.Finde(z.Item2) is null ? 0 : z.Item2, Absender(z.Item2, z.Item3, "antwort"), z.Item3, null));
        return l;
    }
    /// <summary>Eine Person, sonst die Firma oder der Verein aus dem Text, sonst wer so etwas schreibt.</summary>
    private string Absender(int wer, TextRef t, string art)
    {
        if (NameVon(wer) is { Length: > 0 } n) return n; foreach (string k in new[] { "name", "verein" }) if (t.Werte.TryGetValue(k, out var w) && w.Length > 0) return w.StartsWith('@') ? Satz(new TextRef(w[1..], new Dictionary<string, string>())) : w; if (t.Werte.TryGetValue("land", out var land) && land.Length > 0) return T("karriere_post.amt", ("land", land.StartsWith('@') ? land : Landname(land)));
        string s = "karriere_post.von_" + art.Replace('/', '_'); return Kern.Texte.Gibt(s) ? T(s) : T("karriere_post.von_unbekannt");
    }

    /// <summary>Derselbe Brief in der Ichform: Gibt es zu einem Text einen eigenen Satz, gilt der, auch für die Teile, aus denen er zusammengesetzt ist.</summary>
    private string Ichform(TextRef t)
    {
        string Ich(string s) { string neu = "karriere_post.ich_" + s[(s.IndexOf('.') + 1)..]; return Kern.Texte.Gibt(neu) ? neu : s; }
        string Wert(string w) => w.StartsWith('@') ? string.Join('\n', w.Split('\n').Select(Teil)) : w;
        string Teil(string w) { if (!w.StartsWith('@')) return w; var teile = w[1..].Split('|'); teile[0] = Ich(teile[0]); return "@" + string.Join('|', teile); }
        return Satz(new TextRef(Ich(t.Schluessel), t.Werte.ToDictionary(x => x.Key, x => Wert(x.Value))));
    }

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var alle = Alle(); var l = alle.Where(b => _nur == "alle" || b.Art == _nur).ToList(); var wahl = l.FirstOrDefault(b => b.Id == _offen);
        yield return new Block("liste", "", "links", false, l.Count > 0 ? l.Select(b => new Blattzeile(b.Absender, b.Frage is { } q ? T("karriere_post.bis", ("tag", F.TagMonat(q.Bis))) : F.TagMonat(b.Tag), b.Frage is null ? "leer" : "achtung2") { Gesicht = b.Von, Unten = Worum(b), Klick = Zeigt(b.Id, "", () => Lies(b), b == wahl) }).ToArray() : new[] { new Blattzeile(T("karriere_post.leer"), "") }) { Wahl = new[] { new Wahlreihe("", new[] { "alle", "einladung", "angebot", "antwort" }.Select(a => Zeigt("nur_" + a, T("karriere_post.nur_" + a), () => (_nur, _offen) = (a, ""), _nur == a)).ToArray()) } };
        if (wahl is not null) yield return Blatt(wahl);
    }

    /// <summary>Gelesen ist ein Brief erst, wenn man ihn anklickt. Die Seite nur zu öffnen ändert nichts.</summary>
    private void Lies(Brief b) { _offen = b.Id; if (K.Seiten is not Seitenthema th) return; if (b.Frage is { } q) th.Gezeigt.Add(q.Nr); else th.PostBis = Math.Max(th.PostBis, b.Tag.DayNumber); }

    private string Worum(Brief b) { string s = b.Text.Werte.TryGetValue("ziel", out var z) && !z.StartsWith('@') ? z : b.Frage is { } q && K.Fahrten.Finde((int)q.Zahl) is { } f && q.Art.StartsWith("expeditionen", StringComparison.Ordinal) ? Bergname(f.Ziel) : ""; return s.Length > 0 ? T("karriere_post.worum_" + b.Art, ("berg", s)) : T("karriere_post.art_" + b.Art); }

    private Block Blatt(Brief b)
    {
        var z = new List<Blattzeile>(); var k = new List<Knopf>();
        if (b.Frage is { } q)
        {
            if (Fahrt(q) is { } f) { z.Add(new(T("karriere_fahrt.wann"), Von(f.Abreise, f.Rueckkehr))); var schon = f.Leute.Where(w => w != b.Von && w != Ich).ToArray(); if (schon.Length > 0) z.Add(new(T("karriere_post.dabei"), Namen(schon))); var mein = K.Fahrten.Von(Ich).Where(x => x.Nr != f.Nr && x.Abreise <= f.Rueckkehr && f.Abreise <= x.Rueckkehr).Select(x => Bergname(x.Ziel)).ToArray(); z.Add(new(T("karriere_post.schon_geplant"), mein.Length > 0 ? string.Join(", ", mein) : T("karriere_post.nichts"), mein.Length > 0 ? "achtung" : "ok")); if (KeinerVor(f, f.Leute.Append(Ich).Distinct()) is { Length: > 0 } keiner) z.Add(new(T("karriere_tour.route"), Routenname(f.Ziel, f.Route), "achtung") { Unten = keiner }); if (K.Beziehungen.WasSagtDieFamilie(Ich, f.Ziel, f.Abreise, f.Rueckkehr) is not Familienantwort.KeinPartner and var sagt) z.Add(new(T("karriere_post.partner"), T("karriere_familie.sagt_" + sagt.ToString().ToLowerInvariant()), sagt is Familienantwort.Einverstanden ? "ok" : "achtung")); }
            for (int i = 0; i < q.Antworten.Count; i++) { int nr = i; k.Add(new Knopf("antwort" + i, Kern.Texte.Hole(q.Antworten[i]), () => { K.Fragen.Beantworte(q.Nr, nr); _offen = ""; return Vorbei ? Karriereseitennamen.Ende : Zeitlauf.Hin(K, Name); }, "", i == 0)); } if (Fahrt(q) is { } g) k.Add(ZumBerg("berg", g.Ziel, T("karriere_post.berg_ansehen")));
        }
        return new Block("brief", b.Absender, "rechts", true, z, k.ToArray()) { Gesicht = b.Von, Text = b.Von > 0 ? new[] { F.TagMonatJahr(b.Tag) } : Array.Empty<string>(), Neben = b.Frage is { } x ? T("karriere_zuhause.antworte_bis", ("tag", F.TagMonat(x.Bis))) : "" };
    }
    private Fahrt? Fahrt(Karrierefrage q) => Eingeladen(q);

    protected override void Mehr(JsonObject o) { var alle = K.SpielerLebt ? Alle().Where(b => _nur == "alle" || b.Art == _nur).ToList() : new(); var b = alle.FirstOrDefault(b => b.Id == _offen); o["brief"] = new JsonObject { ["text"] = b is null ? "" : Ichform(b.Text), ["ohne"] = b is null || b.Von == 0 }; }
}
