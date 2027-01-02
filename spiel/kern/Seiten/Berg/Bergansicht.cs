using System.IO.Compression;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern.Seiten;

/// <summary>
/// Der Kern hinter der 3D-Ansicht (S6.3): betritt die Gegend, schickt je Feld, was die eigene Figur weiß oder glaubt, und setzt zusammen, was über dem Berg liegt.
/// Die Ansicht selbst (ansicht/berg.js) kennt nur diese fertigen Werte. Was wirklich im Fels steckt, verlässt den Kern nicht.
/// </summary>
public sealed partial class Bergansicht
{
    private readonly Spielkern _kern;
    private WeltAmBerg? _welt;
    private string _figur = "";
    private readonly HashSet<string> _bilder = new();
    private int _stand;

    public Bergansicht(Spielkern kern) => _kern = kern;

    private Formate Fmt => _kern.Formate;
    private string T(string schluessel, params (string, object)[] werte) => _kern.Texte.Hole(schluessel, werte);
    private WeltAmBerg Welt => _welt!;
    private Gelaende G => _welt!.Gelaende;
    private Linienplaner Planer { get { var p = _kern.Linienplaner; p.Bild.Gesperrt = Abbruch; return p; } }
    /// <summary>Wo der Fels weggebrochen ist, nur auf der festen Tour mit 14.</summary>
    private IReadOnlySet<int>? Abbruch => _kern.Kindheit?.Lehrtour?.Gesperrt is { Count: > 0 } w ? w : null;
    /// <summary>Ging beim Laden der Karte etwas schief? Dann bleibt die Seite ohne 3D benutzbar.</summary>
    public bool Kaputt { get; private set; }

    /// <summary>Die Frage der gezeigten Seite, null wenn es hier keine Karte gibt.</summary>
    public Bergfrage? Frage => _kern.Werte.Berg3D;

    // ---- Betreten -----------------------------------------------------------------------------------------------------------------------

    /// <summary>Ja, wenn für diese Frage alles geladen ist und eine Antwort sofort geht.</summary>
    public bool Offen(Bergfrage q) => _welt is not null && ReferenceEquals(_welt, _kern.Welt) && Passt(q) && _figur == Figur(q);

    private bool Passt(Bergfrage q) => _kern.Welt is { } w && w.Gelaende.Ordner == q.Gegend && w.Jahr.Jahr == q.Jahr && w.Zone == WeltAmBerg.ZoneFuer(w.Wetter, w.Gelaende, q.Ziel);
    private static string Figur(Bergfrage q) => $"{q.Wer}|{q.Kopf}|{q.Ziel}";

    /// <summary>Betritt die Gegend, wenn man noch nicht dort ist. Nur hier werden dafür Dateien gelesen.</summary>
    public bool Oeffne(Bergfrage q)
    {
        if (Offen(q)) return true;
        Kaputt = false;
        if (_kern.Gelaende?.Ordner != q.Gegend)
        {
            var b = _kern.Betrete(q.Gegend);
            if (!b.Ok || _kern.Gelaende is null) { Kaputt = true; return false; }
            // Die alte Karte und die Zwischenstände des Ladens belegen sonst noch lange gut ein halbes Gigabyte. Aufgeräumt wird, wenn die Seite längst steht
            _ = Task.Delay(4000).ContinueWith(_ => GC.Collect(2, GCCollectionMode.Forced, blocking: false));
        }
        if (!Passt(q)) _kern.BaueWelt(q.Jahr, q.Saat, q.Ziel);
        if (!ReferenceEquals(_welt, _kern.Welt)) { _welt = _kern.Welt; _bilder.Clear(); VergissLinie(); Planer.Bild.Bereite(); }
        _figur = Figur(q);
        ZeigeBilder(q);
        _stand++;
        var dann = _dann; _dann = null;
        dann?.Invoke(q);
        return true;
    }

    private Action<Bergfrage>? _dann;
    /// <summary>Tut es gleich, wenn die Karte da ist, sonst sobald sie geladen ist.</summary>
    public void Dann(Action<Bergfrage> was)
    {
        _dann = null;
        if (Frage is not { } q) return;
        if (Offen(q)) was(q); else _dann = was;
    }

    /// <summary>
    /// Annahme (Frage im Bericht S6): Im Prototyp fällt alles vor der Tour weg, auch das Besorgen von Bildern (P323). Deshalb hat die Figur die Bilder des Bergs schon angeschaut,
    /// die es in diesem Jahr zu kaufen gab (P223). Alles darauf ist unsicher.
    /// </summary>
    private void ZeigeBilder(Bergfrage q) => LerneBilder(q.Wer, q.Ziel);
    /// <summary>Dasselbe für jeden, der mitgeht.</summary>
    internal void LerneBilder(int wer, string ziel)
    {
        if (_kern.Welt is not { } w || !_bilder.Add($"{wer}|{ziel}|{w.Jahr.AnteilBilder(ziel)}")) return; var rs = w.Routensicht; var gibt = rs.GibtBild(w.Jahr.AnteilBilder(ziel)).ToHashSet(); var karte = w.Karte(wer); var blick = Kern.Welt.Blick.Von(_kern.Kartei[wer], _kern.Eigenschaften);
        foreach (int seite in w.Gelaende.RoutenAmZiel(ziel).SelectMany(r => w.Gelaende.Routen[r].Felder).Distinct().Select(rs.SeiteVon).Distinct().Where(gibt.Contains).Order()) if (karte.NeuesBild("seite " + seite)) w.Lernen.Bild(karte, blick, rs.BildFelder(seite), "seite " + seite);
    }

    // ---- Wissen je Feld -------------------------------------------------------------------------------------------------------------------

    private static readonly Gefahrenart[] Gefahren = { Gefahrenart.Lawine, Gefahrenart.Steinschlag, Gefahrenart.Serac };
    private static readonly double[] Gewicht = { 2.0, 1.5, 2.5 };       // wie in Feldschaetzung.GefahrOhne

    /// <summary>
    /// Was die Figur an diesem Feld von einer Gefahr hält, 0 nichts gesehen, 1 selten bis 3 oft. Steckt in der Schätzung ein Irrtum, steckt er auch hier drin.
    /// </summary>
    private int Gefahr(EigeneKarte k, Bergbild bild, int f, int art)
    {
        if (k.Gefahr(f) == Wissensstufe.Grau) return 0;
        byte da = art == 0 ? G.StufeLawine[f] : art == 1 ? G.StufeStein[f] : G.StufeSerac[f];
        var uebersehen = k.Uebersehen(f);
        if (da == 0 || (uebersehen & Gefahren[art]) != 0) return 0;
        double wahr = uebersehen == Gefahrenart.Keine ? G.Berg.Gefahr[f] : Welt.Feldschaetzung.GefahrOhne(f, uebersehen);
        return (int)Math.Clamp(Math.Round(da + (bild.Gefahr[f] - wahr) / Gewicht[art], MidpointRounding.AwayFromZero), 1, 3);
    }

    /// <summary>Kennung des Wissens, damit es nicht noch einmal geschickt wird, wenn sich nichts geändert hat. Dazulernen kann sie mit jedem Tag und jeder Szene.</summary>
    private string Wissensstand(Bergfrage q) => $"{q.Gegend}|{q.Jahr}|{_figur}|{_stand}|{q.Tag}|{_kern.Szenen?.Tagebuch.Count}";

    private JsonObject Wissen(Bergfrage q)
    {
        var k = Welt.Karte(q.Wer);
        var bild = Planer.Bild.Lies(k, q.Kopf);
        var w = new byte[G.N * 4];
        for (int f = 0; f < G.N; f++)
        {
            int s = (int)k.Schwierigkeit(f), g = (int)k.Gefahr(f), o = 4 * f;
            if (s == 0 && g == 0) continue;
            int a = s | g << 2, b = 0;
            if (s > 0)
            {
                var (_, mitte, von, bis) = k.Anzeige(f, q.Kopf.Blick, Welt.Regeln, bild.Schwer);
                w[o] = (byte)Math.Clamp(Bergbild.Ganz(mitte), 1, 10);
                w[o + 3] = (byte)(von | (bis - von) << 4);
                b |= G.Lager[f] << 6;
            }
            if (g > 0)
            {
                a |= Gefahr(k, bild, f, 0) << 4 | Gefahr(k, bild, f, 1) << 6;
                b |= Gefahr(k, bild, f, 2) | Math.Min((int)G.Spalten[f], 3) << 2 | G.Wechte[f] << 4;
            }
            w[o + 1] = (byte)a; w[o + 2] = (byte)b;
        }
        return new JsonObject { ["stand"] = Wissensstand(q), ["daten"] = Gepackt(w) };
    }

    private static string Gepackt(byte[] roh)
    {
        using var m = new MemoryStream();
        using (var z = new GZipStream(m, CompressionLevel.Fastest, true)) z.Write(roh);
        return Convert.ToBase64String(m.GetBuffer(), 0, (int)m.Length);
    }

    private const double GanzWeissCm = 25;        // ab so viel Neuschnee ist ein Hang ganz weiß (Annahme fürs Auge, keine Regel)

    /// <summary>Neuschnee je Feld, damit der Berg dort weiß wird, wo es geschneit hat (P303).</summary>
    private JsonObject Schnee(Bergfrage q, double stunde)
    {
        var lage = Welt.Schnee.Lage(q.Tag, stunde);
        var w = new byte[G.N]; bool da = false;
        for (int f = 0; f < G.N; f++) { double cm = lage.Neuschnee(f); if (cm > .5) { w[f] = (byte)Math.Min(255, cm / GanzWeissCm * 255); da = true; } }
        return new JsonObject { ["daten"] = da ? Gepackt(w) : "" };
    }

    // ---- Ein Feld in Worten (P325) ----------------------------------------------------------------------------------------------------------

    private static readonly Dictionary<string, string> Formen = new()
    {
        ["Weg und Geröll"] = "seite.feld_f_geroell", ["Flacher Gletscher"] = "seite.feld_f_gletscher", ["Gletscherbruch"] = "seite.feld_f_bruch", ["Randkluft"] = "seite.feld_f_randkluft",
        ["Firnhang"] = "seite.feld_f_firnhang", ["Firngrat"] = "seite.feld_f_firngrat", ["Eiswand"] = "seite.feld_f_eiswand", ["Rinne"] = "seite.feld_f_rinne", ["Steiles und dünnes Eis"] = "seite.feld_f_duennes_eis",
        ["Raueis und Eispilz"] = "seite.feld_f_raueis", ["Leichter Fels"] = "seite.feld_f_leicht", ["Felsgrat"] = "seite.feld_f_felsgrat", ["Platte"] = "seite.feld_f_platte", ["Riss"] = "seite.feld_f_riss",
        ["Kamin"] = "seite.feld_f_kamin", ["Verschneidung"] = "seite.feld_f_verschneidung", ["Steile Wand"] = "seite.feld_f_wand", ["Dach und Überhang"] = "seite.feld_f_dach", ["Quergang"] = "seite.feld_f_quergang",
        ["Fels mit Schnee und Eis"] = "seite.feld_f_mixed",
    };
    private static readonly Dictionary<string, string> Boeden = new()
    {
        ["Fels"] = "seite.feld_b_fels", ["Geröll"] = "seite.feld_f_geroell", ["Wiese"] = "seite.feld_b_wiese", ["Wald"] = "seite.feld_b_wald", ["Firn"] = "seite.feld_b_firn", ["Eis"] = "seite.feld_b_eis", ["Moräne"] = "seite.feld_b_moraene",
        ["Wasser"] = "seite.feld_b_wasser", ["Weg"] = "seite.feld_b_weg",
    };
    private static readonly Dictionary<string, string> Gesteine = new() { ["Granit"] = "seite.feld_g_granit", ["Diorit"] = "seite.feld_g_diorit", ["Gneis"] = "seite.feld_g_gneis", ["Kalk"] = "seite.feld_g_kalk" };
    private static readonly string[] Wissensworte = { "seite.feld_nie", "seite.feld_unsicher", "seite.feld_fast_sicher", "seite.feld_sicher" };
    private static readonly string[] Schlafplatz = { "seite.feld_schlaf_0", "seite.feld_schlaf_1", "seite.feld_schlaf_2", "seite.feld_schlaf_3" };
    private static readonly string[] Risse = { "", "seite.feld_riss_1", "seite.feld_riss_2", "seite.feld_riss_3", "seite.feld_riss_4" };
    private static readonly string[] Oft = { "seite.feld_oft_0", "seite.feld_oft_1", "seite.feld_oft_2", "seite.feld_oft_3" };

    private static JsonObject Zeile(string name, string wert, string art = "") => new() { ["name"] = name, ["wert"] = wert, ["art"] = art };
    private string Spanne(int von, int bis) => von == bis ? Fmt.Zahl(von) : T("seite.feld_von_bis", ("von", von), ("bis", bis));

    private string Gelaendetext(int f)
    {
        if (G.Art[f] == Gelaende.Klettern)
        {
            string form = T(Formen.GetValueOrDefault(G.Bausteine[G.Baustein[f]], "seite.feld_b_fels"));
            bool fels = G.Fels[f] >= G.Eis[f] && Gesteine.ContainsKey(G.Gesteine[G.Gestein[f]]);
            return fels ? T("seite.feld_form_gestein", ("form", form), ("gestein", T(Gesteine[G.Gesteine[G.Gestein[f]]])), ("grad", (int)G.Steil[f])) : T("seite.feld_form", ("form", form), ("grad", (int)G.Steil[f]));
        }
        string boden = G.Art[f] == Gelaende.Wanderweg ? "seite.feld_b_weg" : G.Art[f] == Gelaende.Wasser ? "seite.feld_b_wasser" : Boeden.GetValueOrDefault(G.Boeden[G.Boden[f]], "seite.feld_b_fels");
        return T("seite.feld_form", ("form", T(boden)), ("grad", (int)G.Steil[f]));
    }

    /// <summary>Am Berg haben nur die Felder der eigenen Linie Werte (P303), sonst jedes.</summary>
    public bool Zeigbar(Bergfrage q, string seite, int f) => seite is not (Seitennamen.AmBerg or Seitennamen.Bericht) || _kern.Werte.Tourort is { } ort && Aus(ort.Linie).Platz(f) >= 0;

    /// <summary>Die Werte eines Felds, wie die Figur sie kennt. Häufigkeit steht nur in Worten.</summary>
    public JsonObject Feld(Bergfrage q, int f)
    {
        if (f < 0 || f >= G.N) return new JsonObject { ["feld"] = -1, ["quelle"] = "", ["zeilen"] = new JsonArray() };
        var k = Welt.Karte(q.Wer);
        var bild = Planer.Bild.Lies(k, q.Kopf);
        int s = (int)k.Schwierigkeit(f), g = (int)k.Gefahr(f);
        var z = new JsonArray();
        if (s > 0)
        {
            z.Add(Zeile(T("seite.feld_gelaende"), Gelaendetext(f)));
            if (G.Art[f] == Gelaende.Klettern)
            {
                var (_, _, von, bis) = k.Anzeige(f, q.Kopf.Blick, Welt.Regeln, bild.Schwer);
                z.Add(Zeile(T("seite.feld_frei"), Spanne(von, bis)));
                // Ohne einen Riss, den man von hier sieht, schätzt er nur nach Steilheit und Form (P224)
                if (G.Fels[f] >= 6 && !k.KenntGriffe(f)) z.Add(Zeile(T("seite.feld_griffe"), T("seite.feld_griffe_unklar"), "achtung"));
                if (G.Fels[f] >= 3 && G.Fels[f] >= G.Eis[f])
                {
                    int riss = Math.Clamp(bild.Riss(f), 1, 4);
                    z.Add(Zeile(T("seite.feld_haken"), T("seite.feld_haken_wert", ("zahl", Fmt.Zahl(_kern.Unterwegs.Regeln.Haken.Wert(riss))), ("risse", T(Risse[riss])))));
                }
            }
            else z.Add(Zeile(T("seite.feld_frei"), T(G.Art[f] == Gelaende.Wasser && G.Berg.Schwer[f] >= 10 ? "seite.feld_geht_nicht" : "seite.feld_gehen")));
        }
        if (g > 0)
        {
            string Wort(int art) { int st = Gefahr(k, bild, f, art); return st == 0 || g > 1 ? T(Oft[st]) : T("seite.feld_moeglich"); }
            string Art(int art) => Gefahr(k, bild, f, art) > 0 ? "achtung" : "";
            z.Add(Zeile(T("seite.feld_steinschlag"), Wort(1), Art(1)));
            z.Add(Zeile(T("seite.feld_lawinen"), Wort(0), Art(0)));
            z.Add(Zeile(T("seite.feld_eisschlag"), Wort(2), Art(2)));
        }
        if (s > 0) z.Add(Zeile(T("seite.feld_schlafplatz"), T(Schlafplatz[Math.Min((int)G.Lager[f], 3)])));
        return new JsonObject { ["feld"] = f, ["quelle"] = T(Wissensworte[Math.Max(s, s == 0 ? Math.Min(g, 1) : s)]), ["zeilen"] = z };
    }

    // ---- Schilder, Licht, Sicht -----------------------------------------------------------------------------------------------------------------

    /// <summary>In der Karte steht hinter manchen Namen eine Erklärung in Klammern. Auf das Schild kommt nur der Name.</summary>
    private static string Ortsname(string name) { int i = name.IndexOf(" (", StringComparison.Ordinal); return i > 0 ? name[..i] : name; }

    private JsonObject Schild(string name, string art, int feld, double x, double y, double z, bool wichtig = false) =>
        new() { ["name"] = name, ["art"] = art, ["feld"] = feld, ["x"] = x, ["y"] = y, ["z"] = z, ["wichtig"] = wichtig };

    /// <summary>Beim Malen stehen nur der Berg selbst und die Plätze an der Linie da, sonst sieht man vor Schildern die Wand nicht (SPIELTEST-2, Punkt 5).</summary>
    private const double NahAnDerLinieM = 150, NahAmWegM = 400, GipfelNahM = 1500;
    private bool AnDerLinie(int f, IReadOnlyCollection<int> linie, double weit = NahAnDerLinieM) => linie.Any(l => Math.Pow(G.X[l] - G.X[f], 2) + Math.Pow(G.Y[l] - G.Y[f], 2) + Math.Pow(G.Z[l] - G.Z[f], 2) < weit * weit);

    private JsonArray Schilder(Bergfrage q, IReadOnlyCollection<int> linie, bool aufTour, bool malen = false)
    {
        // Am Berg sind Lager, Sättel und Gipfel die Wegpunkte, dort stehen sie den ganzen Weg entlang da
        bool berg = malen && !Genau(q); var weg = berg ? linie.Concat(GezeigteRoute(q)?.Felder ?? Bergfelder(q)).Distinct().ToArray() : Array.Empty<int>();
        var k = Welt.Karte(q.Wer); var aus = new JsonArray(); var schon = new HashSet<string>(StringComparer.Ordinal);
        foreach (var o in G.Orte.OrderByDescending(o => o.Feld >= 0 && linie.Contains(o.Feld)))
        {
            bool gipfel = o.Art == "gipfel", platz = o.Art is "lager" or "huette" || berg && o.Art == "scharte";
            if (!gipfel && !platz || o.Name.Length == 0 || platz && (!o.StehtIm(q.Jahr) || o.Feld >= 0 && k.Grau(o.Feld))) continue;      // von Plätzen, die man nie gesehen hat, weiß man nichts
            string name = Ortsname(o.Name);
            // Lagerplätze, die nur eine bestimmte Expedition benutzt hat, sind keine Wegpunkte, davon stehen am Everest Hunderte
            if (berg && platz && o.Expedition) continue;
            if (berg && name != q.Berg && (o.Feld < 0 || !AnDerLinie(o.Feld, weg, platz ? NahAmWegM : GipfelNahM))) continue;
            if (malen && !berg && (gipfel ? name != q.Berg : o.Feld < 0 || !AnDerLinie(o.Feld, linie))) continue;
            if (gipfel && name.StartsWith("Punkt ", StringComparison.Ordinal)) continue;                          // Kuppen ohne Namen heißen in der Karte nach ihrer Höhe
            name = _kern.Bergnamen.Ort(Welt.Gelaende.Ordner, name, _kern.Texte.Sprache == Texte.Grundsprache); name = char.ToUpperInvariant(name[0]) + name[1..]; if (!schon.Add(name)) continue;
            var schild = Schild(gipfel ? T("seite.feld_ort_hoehe", ("ort", name), ("hoehe", Fmt.Meter(o.Z))) : name, o.Art, o.Feld, o.X, o.Y, o.Z, linie.Contains(o.Feld)); if (gipfel && name == q.Berg) schild["ziel"] = true; aus.Add(schild);      // der Name des Bergs, auf den man will, geht vor
        }
        if (_kern.Werte.TourLaeuft) foreach (var p in _kern.Werte.Lagerplaetze.Where(p => p.Art.Length > 0)) aus.Add(Schild(p.Text, p.Art == "lager" ? "eigen" : p.Art, p.Feld, G.X[p.Feld], G.Y[p.Feld], G.Z[p.Feld], true));
        if (!aufTour) return aus;
        // Lager und Depots (P325), nur wer den Platz kennt, sieht das Schild (P179)
        var schonDa = _kern.Werte.Lagerplaetze.Select(p => p.Feld).ToHashSet();
        foreach (var l in _kern.Lagerbuch.Alle.Where(l => !l.Weg && !schonDa.Contains(l.Feld) && (l.Besitzer == q.Wer || l.KenntPlatz.Contains(q.Wer)) && !_kern.Lagerbuch.SchonGeholt(l, q.Tag)))
            aus.Add(Schild(l.Zelte.Count > 0 ? T("seite.feld_lager", ("nr", l.Nr)) : T("seite.feld_depot"), l.Zelte.Count > 0 ? "lager" : "depot", l.Feld, G.X[l.Feld], G.Y[l.Feld], G.Z[l.Feld], true));
        return aus;
    }

    private double Breite => Welt.Wetter.Zone(Welt.Zone).Breite;

    private const double Mittag = 13;              // beim Planen ist es immer Tag, es ist die eigene Karte und nicht der Blick nach draußen (P303)

    private JsonObject Licht(Bergfrage q, Tourort? ort)
    {
        double stunde = ort?.Stunde ?? Mittag, hoch = Tageslicht.Sonne(Breite, q.Tag, stunde);
        var sicht = _kern.Daten!["ansicht_am_berg"].GetProperty("sicht_m"); var nebel = sicht.GetProperty("nebel_schneefall_sturm");
        double unter = _kern.Daten["wetter"].GetProperty("licht").GetProperty("dunkel_wenn_sonne_unter_horizont_grad").GetDouble();
        if (ort is null && hoch < 12) hoch = 12;                                     // im Winter im Norden steht sie sonst auch mittags unter dem Horizont
        bool schlecht = ort?.SchlechteSicht == true;
        return new JsonObject
        {
            ["hoch"] = hoch, ["richtung"] = Tageslicht.Richtung(Breite, q.Tag, stunde), ["dunkel"] = unter,
            ["halb"] = schlecht ? nebel.GetProperty("halb").GetDouble() : 0, ["weg"] = schlecht ? nebel.GetProperty("weg").GetDouble() : 0,
            ["lampe"] = ort is null ? 0 : sicht.GetProperty("nacht_lampe").GetDouble(),
        };
    }

    // ---- Andere Leute, Seile, Spuren ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wer ist noch zu sehen (P303)? Kein Berg im Weg und nah genug, mit Fernglas 5 km, ohne 1 km, bei Nacht und schlechter Sicht 300 m. Sonst steht der Punkt blass dort,
    /// wo man zuletzt von ihnen gehört hat, mit Uhrzeit. Von wem man nichts weiß, der fehlt.
    /// </summary>
    private JsonArray Leute(Bergfrage q, Tourort ort, int hier)
    {
        var d = _kern.Daten!["ansicht_am_berg"].GetProperty("andere_sieht_man_bis_m");
        bool schlecht = ort.SchlechteSicht || Welt.Wetter.Dunkel(Welt.Zone, q.Tag, ort.Stunde);
        double bis = d.GetProperty(schlecht ? "nacht_nebel_schneefall_sturm" : ort.Fernglas ? "mit_fernglas" : "ohne_fernglas").GetDouble();
        var aus = new JsonArray();
        foreach (var a in ort.Andere)
        {
            double e = a.Feld < 0 ? -1 : a.Feld == hier ? 0 : Welt.Sicht.Entfernung(Welt.Sicht.AugenAuf(hier), a.Feld);
            if (e >= 0 && e <= bis) aus.Add(new JsonObject { ["name"] = a.Name, ["feld"] = a.Feld, ["blass"] = false });
            else if (a.Zuletzt >= 0) aus.Add(new JsonObject { ["name"] = T("seite.feld_zuletzt", ("name", a.Name), ("uhr", Fmt.Uhr(a.ZuletztUhr))), ["feld"] = a.Zuletzt, ["blass"] = true });
        }
        // Leute von Firmen haben keine Namen, sie sind als Menge zu sehen (SPIELTEST-2, Punkt 19)
        if (_kern.Gemeinschaft is { Firmen.Count: > 0 } x)
            foreach (var o in x.Firmenorte(q.Tag.ToDateTime(TimeOnly.MinValue).AddHours(ort.Stunde)))
            {
                var auge = Welt.Sicht.AugenAuf(hier); var da = o.Felder.Where(f => f == hier || Welt.Sicht.Entfernung(auge, f) is >= 0 and var e && e <= bis).ToArray(); if (da.Length == 0) continue;
                aus.Add(new JsonObject { ["name"] = T(o.Stau ? "seite.feld_firmen_stau" : "seite.feld_firmen", ("zahl", o.Leute)), ["feld"] = da[da.Length / 2], ["blass"] = false, ["menge"] = Zahlen(da), ["zahl"] = Math.Max(1, o.Leute * da.Length / o.Felder.Length) });
            }
        return aus;
    }

    /// <summary>Aus einzelnen Feldern werden Stücke zwischen Nachbarn. Annahme: Seile und Spuren stehen auf der eigenen Karte, wo man selbst war oder direkt daneben (P179).</summary>
    private IEnumerable<JsonObject> Stuecke(EigeneKarte k, IEnumerable<int> felder, string art)
    {
        var da = felder.Where(f => k.Schwierigkeit(f) == Wissensstufe.Bekannt).ToHashSet();
        foreach (int f in da.Order())
            foreach (int n in G.Nachbarn(f).ToArray())
                if (n > f && da.Contains(n)) yield return Strich(art, new[] { f, n });
    }

    private static JsonArray Zahlen(IEnumerable<int> x) => new(x.Select(f => (JsonNode?)f).ToArray());
    private static JsonObject Strich(string art, IEnumerable<int> felder, string route = "") => new() { ["art"] = art, ["felder"] = Zahlen(felder), ["route"] = route };

    // ---- Alles, was über dem Berg liegt ------------------------------------------------------------------------------------------------------------

    /// <summary>Welche Wand die meisten dieser Felder zeigt, leer wenn die Linie kaum in einer Wand liegt.</summary>
    private string Wandkennung(IReadOnlyCollection<int> felder)
    {
        var w = felder.Select(G.WandVon).Where(x => x is not null).GroupBy(x => x!.Nr).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).FirstOrDefault();
        return w is null || w.Count() * 5 < felder.Count ? "" : w.First()!.Kurz;
    }

    private JsonObject Bild(string seite, Bergfrage q) => Bild(seite, q, seite is Seitennamen.AmBerg or Seitennamen.Bericht ? _kern.Werte.Tourort : null);

    /// <summary>Dasselbe für einen Platz am Berg, den jemand vorgibt.</summary>
    public JsonObject Bild(string seite, Bergfrage q, Tourort? ort)
    {
        var linien = new JsonArray(); var ringe = new JsonArray(); var marken = new JsonArray(); var leute = new JsonArray(); var ich = new JsonObject();
        IReadOnlyList<int> zeigt = Array.Empty<int>(), blick; string blickNr; int frage = -1; IReadOnlyList<int>? vorn = null;
        if (ort is not null)
        {
            var l = Aus(ort.Linie); int glied = Math.Clamp(ort.Glied, 0, l.Anzahl - 1);
            zeigt = l.Felder;
            ich = Ich(ort, l, glied); if (ort.Abstieg is { Count: > 1 } hinunter) linien.Add(Strich("abstieg", hinunter));
            if (ort.Verirrt is { Bemerkt: true, Gefunden: false } v) frage = l.Felder[Math.Clamp(v.Sicher, 0, l.Anzahl - 1)];
            if (seite == Seitennamen.AmBerg)
            {
                var k = Welt.Karte(q.Wer);
                foreach (var s in Stuecke(k, _kern.Unterwegs.Fixseile.Felder, "seil")) linien.Add(s);
                foreach (var s in Stuecke(k, Welt.Spuren.Felder.Where(f => Welt.Spuren.Stand(f, q.Tag, ort.Stunde) != Spurstand.Keine), "spur")) linien.Add(s);
                leute = Leute(q, ort, l.Felder[glied]);
            }
            int bis = Math.Clamp(ort.NaechsterPlatz, glied, l.Anzahl - 1);
            blick = ort.Vorbei ? l.Felder : l.Felder.Skip(Math.Max(0, glied - 2)).Take(bis - Math.Max(0, glied - 2) + 1).ToArray();
            blickNr = $"{seite}|{ort.Schluessel}|{glied}|{l.Id}";
        }
        else if (seite == Seitennamen.Linie)
        {
            LinieImBild(q, linien, ringe, marken);
            (zeigt, blick) = (Entwurf(q)?.Felder ?? Array.Empty<int>(), GezeigteRoute(q)?.Felder ?? Bergfelder(q));
            blickNr = $"plan|{q.Ziel}|{_route}";       // von den Routen her bleibt die Kamera, wo sie war
            if (Entwurf(q) is { } e) { vorn = e.Felder; if (_kern.Werte.TourLaeuft) (blick, blickNr) = Abbruchblick(q) is { } nah ? (nah, $"umplanen|{q.Ziel}|{nah[0]}") : (e.Felder, $"umplanen|{q.Ziel}"); }      // unterwegs geht es um den eigenen Weg, nicht um den ganzen Berg
        }
        else
        {
            var r = GezeigteRoute(q);
            if (r is not null) { zeigt = r.Felder; linien.Add(Strich("route", Array.Empty<int>(), r.Id)); }
            blick = r?.Felder ?? Bergfelder(q);
            blickNr = $"plan|{q.Ziel}|{_route}";
        }
        // Was die eigene Expedition am Berg hat, ist auf jeder Seite zu sehen: Seile, wo geklettert wird, und wer in welchem Lager ist
        if (_kern.Werte.TourLaeuft)
        {
            if (ort is null && _kern.Werte.Tourort is { Vorbei: false } da) leute = Leute(q, da, Aus(da.Linie).Felder[Math.Clamp(da.Glied, 0, Aus(da.Linie).Anzahl - 1)]);
            var f = _kern.Werte.Seilfelder; for (int i = 1; i < f.Count; i++) if (Klettert(f[i]) || Klettert(f[i - 1])) linien.Add(Strich("seil", new[] { f[i - 1], f[i] }));
            foreach (var p in _kern.Werte.Lagerplaetze.Where(p => p.Leute.Length > 0)) leute.Add(new JsonObject { ["name"] = p.Leute, ["feld"] = p.Feld, ["blass"] = false, ["links"] = true });
        }
        return new JsonObject
        {
            ["uhr"] = _kern.Werte.Zeituhr, ["genau"] = seite != Seitennamen.Linie || Genau(q), ["zonen"] = seite == Seitennamen.Linie && !Genau(q) ? ZonenImBild(q) : new JsonArray(), ["punkte"] = seite == Seitennamen.Linie ? Wegpunkte(q) : new JsonArray(),
            ["seite"] = seite, ["modus"] = seite == Seitennamen.Linie ? "linie" : ort is not null ? "tour" : "route",
            ["zeigt"] = Zahlen(zeigt), ["linien"] = linien, ["ringe"] = ringe, ["marken"] = marken, ["leute"] = leute, ["frage"] = frage, ["ich"] = ich,
            ["lager"] = Lagerzeichen(q, ort), ["ende"] = seite == Seitennamen.Linie ? Entwurf(q)?.Ziel ?? _start : -1,
            ["schilder"] = Schilder(q, zeigt.Count > 0 ? zeigt.ToHashSet() : blick.ToHashSet(), ort is not null, seite == Seitennamen.Linie), ["licht"] = Licht(q, ort),
            ["blick"] = new JsonObject { ["nr"] = blickNr, ["felder"] = Zahlen(blick), ["wand"] = Wandkennung(vorn ?? blick), ["wandfelder"] = Zahlen(vorn ?? blick) },
        };
    }

    /// <summary>
    /// Von wo man losgeht (SPIELTEST-2, Punkt 6): auf Tour das Basislager oder der Ausgangspunkt, davor der Anfang der gezeigten oder geplanten Route, sonst dort, wo die meisten bekannten Routen losgehen.
    /// </summary>
    private int Ausgangspunkt(Bergfrage q)
    {
        if (_kern.Werte.Ausgang.Feld is >= 0 and var da && da < G.N) return da;
        if ((GezeigteRoute(q) ?? G.Route(_kern.Werte.GeplanteRoute)) is { Felder.Length: > 0 } r) return r.Felder[0];
        return Routen(q).Select(r => r.Felder[0]).GroupBy(f => f).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).FirstOrDefault()?.Key ?? -1;
    }
    private JsonObject Lagerzeichen(Bergfrage q, Tourort? ort)
    {
        int f = ort is { Vorbei: true } ? Aus(ort.Linie).Start : Ausgangspunkt(q); string name = _kern.Werte.Ausgang.Name;
        return f < 0 ? new JsonObject() : new JsonObject { ["feld"] = f, ["name"] = name.Length > 0 ? char.ToUpperInvariant(name[0]) + name[1..] : T("seite.spiel_ausgangspunkt") };
    }

    private JsonObject Ich(Tourort ort, Linie l, int glied)
    {
        var p = _kern.Daten!["ansicht_am_berg"].GetProperty("punkt");
        double jeStelle = p.GetProperty("sekunden_je_stelle").GetDouble(), hoechstens = p.GetProperty("sekunden_hoechstens_bis_zur_naechsten_szene").GetDouble();
        // Eine Sekunde je Stelle von rund 100 m und höchstens vier bis zur nächsten Szene
        string schluessel = ort.Schluessel + "|" + l.Id; double sekunden = 0;
        if (_war.Schluessel == schluessel && _war.Glied != glied)
        {
            double meter = Weg.Glieder(G, l.Felder, 1).Skip(Math.Min(_war.Glied, glied)).Take(Math.Abs(glied - _war.Glied)).Sum(x => x.LaengeM);
            sekunden = Math.Min(hoechstens, Math.Max(1, Math.Round(meter / 100)) * jeStelle);
        }
        _war = (schluessel, glied);
        var irr = ort.Verirrt is { Gefunden: true } v ? new JsonArray(Zahlen(v.Irrweg)) : new JsonArray();
        return new JsonObject { ["schluessel"] = schluessel, ["route"] = l.Route?.Id ?? "", ["felder"] = Zahlen(l.Felder), ["glied"] = glied, ["irr"] = irr, ["sekunden"] = sekunden };
    }

    /// <summary>
    /// Die Felder der bekannten Routen am Berg, damit die Kamera den ganzen Berg zeigt, solange nichts gewählt ist. Führen viele durch eine Wand, zählt nur diese Wand, sonst schaute man von oben auf den Wanderweg.
    /// </summary>
    private IReadOnlyList<int> Bergfelder(Bergfrage q)
    {
        var l = Routen(q).SelectMany(r => r.Felder).Distinct().ToArray();
        if (l.Length == 0) l = G.RoutenAmZiel(q.Ziel).SelectMany(r => G.Routen[r].Felder).Distinct().ToArray();
        string wand = Wandkennung(l);
        return wand.Length == 0 ? l : l.Where(f => G.WandVon(f)?.Kurz == wand).ToArray();
    }

    /// <summary>Was eine Seite mit 3D-Ansicht braucht, der Reihe nach. hat ist der Stand des Wissens, den die Oberfläche schon hat.</summary>
    public void Schicke(Bruecke b, string seite, string hat)
    {
        if (Frage is not { } q || !Offen(q)) return;
        if (hat != Wissensstand(q)) b.Senden(Seitennamen.Berg3D, "wissen", Wissen(q));
        if (seite == Seitennamen.AmBerg) b.Senden(Seitennamen.Berg3D, "schnee", Schnee(q, _kern.Werte.Tourort?.Stunde ?? Mittag));
        else b.Senden(Seitennamen.Berg3D, "schnee", new JsonObject { ["daten"] = "" });
        b.Senden(Seitennamen.Berg3D, "bild", Bild(seite, q));
    }

    /// <summary>Nur neu, was über dem Berg liegt, nach einer Auswahl auf derselben Seite.</summary>
    public void SchickeBild(Bruecke b, string seite) { if (Frage is { } q && Offen(q)) b.Senden(Seitennamen.Berg3D, "bild", Bild(seite, q)); }
}
