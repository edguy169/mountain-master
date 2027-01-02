using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Vereine und Stiftungen (oberflaeche/club.png, P146, P147, P250, P252, P275 bis P279, Anfragen 42, 86 und 111). Eine eigene Stiftung gibt es nicht (Auftraggeber, 01.01.2027).</summary>
public sealed class VereinSeite : Lebensseite
{
    private int _fahrt; private bool _abgeben;
    protected override void Vergiss() { base.Vergiss(); _abgeben = false; }
    protected override void VonVorn() { base.VonVorn(); _fahrt = 0; _abgeben = false; }
    internal VereinSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Verein, "Clubs and foundations (P147, P252)") { }
    protected override string Titel => T("karriere_verein.titel");
    protected override string Menuepunkt => Karriereseitennamen.Vorhaben;
    protected override string? Zurueck => Karriereseitennamen.Vorhaben;

    private string Ziele(Foerderziel z) => string.Join(", ", Enum.GetValues<Foerderziel>().Where(x => x != Foerderziel.Keins && z.HasFlag(x)).Select(x => Kern.Texte.Hole(Geldtexte.Von(x))));
    private string Ziel(Vereinslage v) => v.Ziel.Length == 0 ? T("karriere_verein.kein_ziel") : T(v.NeueLinie ? "karriere_verein.ziel_neu" : "karriere_verein.ziel_gipfel", ("berg", Bergname(v.Ziel)));

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var geber = K.Geld.AlleGeber(K.Heute.Year).ToDictionary(g => g.Kennung); var alle = K.Expeditionen.Vereine.Where(v => geber.ContainsKey(v.Kennung)).ToArray(); string mein = K.Expeditionen.Verein(Ich); var v0 = alle.FirstOrDefault(v => v.Kennung == mein);
        if (v0 is not null) { var g = geber[mein]; yield return Meiner(v0, g); yield return Letzte(); } else yield return Keiner(mein);
        string land = K.Regeln.LandDeutsch(K.Leute.Wohnland(Ich)); yield return new Block("andere", T(v0 is null ? "karriere_verein.vereine" : "karriere_verein.andere"), "links", false, alle.Where(v => v != v0).OrderBy(v => geber[v.Kennung].Land == land ? 0 : 1).ThenByDescending(v => v.Ansehen).Select(v => new Blattzeile(geber[v.Kennung].Name, v.Versuche > 0 ? T(v.Versuche == 1 ? "karriere_verein.ein_versuch" : "karriere_verein.versuche", ("zahl", v.Versuche)) : "") { Unten = T("karriere_verein.zeile", ("land", Landname(geber[v.Kennung].Land)), ("leiter", v.Organisator > 0 ? NameVon(v.Organisator) : T("karriere_verein.ohne_leiter")), ("ziel", Ziel(v))) }).ToArray());
        yield return Stiftungen();
    }

    private Block Meiner(Vereinslage v, Geldgeber g)
    {
        var z = new List<Blattzeile> { new(T("karriere_verein.ziel"), Ziel(v)), new(T("karriere_verein.bisher"), v.Versuche == 0 ? T("karriere_verein.noch_keiner") : T(v.Versuche == 1 ? "karriere_verein.ein_versuch" : "karriere_verein.versuche", ("zahl", v.Versuche))) }; var meinung = K.Expeditionen.WieZufrieden(Ich); z.Add(new(T("karriere_verein.meinung_" + meinung.ToString().ToLowerInvariant()), "", meinung is Vereinsmeinung.Unzufrieden or Vereinsmeinung.WillNeuen ? "achtung" : "ok"));
        var k = new List<Knopf>(); if (v.FahrtNr > 0) { int nr = v.FahrtNr; k.Add(Zu("expedition", T("karriere_verein.expedition"), K.Fahrten.Finde(nr)?.Leute.Contains(Ich) == true ? Karriereseitennamen.Leiten : Karriereseitennamen.Vorhaben, () => A.Fahrt = nr) with { Haupt = true }); } foreach (var q in K.Fragen.Offen.Where(q => q.Art is "expeditionen/auftrag" or "expeditionen/stelle")) k.Add(ZurFrage(q, true)); if (v.Ziel.Length > 0) k.Add(ZumBerg("ziel", v.Ziel));
        if (K.Expeditionen.KannAmtAbgeben(Ich)) { k.Add(Tut("abgeben", T(_abgeben ? "karriere_verein.wirklich_abgeben" : "karriere_verein.abgeben"), () => { if (_abgeben) K.Expeditionen.GibAmtAb(Ich); _abgeben = !_abgeben; })); if (_abgeben) k.Add(Tut("behalten", T("karriere_verein.doch_behalten"), () => _abgeben = false)); }
        return new Block("verein", g.Name, "breit", true, z, k.ToArray()) { Neben = T("karriere_verein.du_leitest"), Zahlen = new[] { new Blattzeile(T("karriere_verein.kasse"), M(K.Geld.Geberkasse(g.Kennung))), new Blattzeile(T("karriere_verein.jedes_jahr"), M(K.Geld.Jahresgeld(g.Kennung))), new Blattzeile(T("karriere_verein.foerdert"), Ziele(g.Ziele)) } };
    }
    private Block Keiner(string mein) => new("verein", T("karriere_verein.keiner"), "breit", true, Array.Empty<Blattzeile>()) { Text = new[] { T(mein.Length > 0 ? "karriere_verein.kader" : "karriere_verein.keiner_satz") } };

    /// <summary>Die letzten Expeditionen, die er selbst geführt hat. Danach richtet sich, was ein Verein von ihm hält.</summary>
    private Block Letzte()
    {
        var z = K.Ruhm.TourenVon(Ich).Where(t => t.Expedition && t.Leiter == Ich).Reverse().Take(3).Select(t => new Blattzeile(Bergname(t.Ziel), Kern.Texte.Hole(Ruhmtexte.Name(t.Ausgang)), t.Ausgang == Tourausgang.Oben ? "ok" : "achtung") { Vorn = t.Tag.Year.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToArray();
        return new Block("letzte", T("karriere_verein.letzte"), "rechts", false, z.Length > 0 ? z : new[] { new Blattzeile(T("karriere_verein.noch_keine"), "") });
    }

    /// <summary>Welche Stiftung eine eigene Fahrt fördern würde, und wenn nicht, warum (P252).</summary>
    private Block Stiftungen()
    {
        var meine = K.Fahrten.Von(Ich).Where(f => f.Stand == Fahrtstand.Geplant && f.Leiter == Ich && f.Art != Fahrtart.Klettergarten).ToArray(); var f = meine.FirstOrDefault(f => f.Nr == _fahrt) ?? meine.FirstOrDefault(f => f.Art == Fahrtart.Expedition) ?? meine.FirstOrDefault(); var z = new List<Blattzeile>(); string antrag = f is null ? "" : K.Geld.GeldFuer(f.Nr)?.Antrag ?? "";
        foreach (var s in K.Geld.AlleGeber(K.Heute.Year).Where(g => g.Art == Geberart.Stiftung).Select(g => (G: g, N: f is null ? Stiftungsnein.Keins : K.Geld.WasSagtDieStiftung(g.Kennung, f.Nr))).OrderBy(x => x.N == Stiftungsnein.Keins ? 0 : 1))
            z.Add(new Blattzeile(s.G.Name, antrag == s.G.Name ? T("karriere_verein.liegt_dort") : "", "ok", f is not null && s.N == Stiftungsnein.Keins ? new[] { Tut("frag_" + s.G.Kennung, T("karriere_verein.fragen"), () => K.Geld.StelleAntrag(f.Nr, s.G.Kennung)) } : Array.Empty<Knopf>()) { Unten = s.N == Stiftungsnein.Keins || antrag == s.G.Name ? T("karriere_verein.stiftung", ("ziele", Ziele(s.G.Ziele)), ("land", Landname(s.G.Land))) : Kern.Texte.Hole(Geldtexte.Von(s.N)) });
        return new Block("stiftungen", T("karriere_verein.stiftungen"), "rechts", false, z) { Neben = f is null ? T("karriere_verein.keine_fahrt") : meine.Length > 1 ? "" : T("karriere_verein.fuer", ("berg", Bergname(f.Ziel))), Wahl = meine.Length < 2 ? Array.Empty<Wahlreihe>() : new[] { new Wahlreihe("", meine.Take(4).Select(x => Zeigt("fuer" + x.Nr, Bergname(x.Ziel), () => _fahrt = x.Nr, x == f)).ToArray()) } };
    }
}
