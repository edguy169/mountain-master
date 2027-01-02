using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Planning: der Traum und was dafür fehlt, die nächsten zwei Jahre, was geplant ist und was ihm im Kopf herumgeht (oberflaeche/planning.png, P217, P304, Anfrage 64).</summary>
public sealed class VorhabenSeite : Blattseite
{
    internal VorhabenSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Vorhaben, "Planning, der Traum und die nächsten zwei Jahre (P217, P304)",
        new Angabe("strahl", Typ.Objekt, "die nächsten zwei Jahre als Zeitstrahl: titel, monate (je name und x) und fahrten (je nr, name, x, breite und sicher), x und breite von 0 bis 1"),
        new Angabe("fahrten", Typ.Liste, "Geplantes und Laufendes, " + FahrtText))
    {
        Auswahl("absagen", "Eine geplante Fahrt absagen (Antwort werte)", d => { if (!Vorbei && K.Fahrten.Finde(Zahl(d, "nr")) is { } f) SageAb(K, f); return null; }, new Angabe("nr", Typ.Zahl, "Nummer der Fahrt"));
        Auswahl("fahrt", "Eine Fahrt auf dem Zeitstrahl (Antwort zeige)", d => { if (K.Fahrten.Finde(Zahl(d, "nr")) is not { } f || !f.Leute.Contains(K.Spieler)) return null; A.Fahrt = f.Nr; return Karriereseitennamen.Fahrt; }, new Angabe("nr", Typ.Zahl, "Nummer der Fahrt"));
    }
    internal static void SageAb(Karrierewelt k, Fahrt f)
    {
        if (f.Stand != Fahrtstand.Geplant || !f.Leute.Contains(k.Spieler)) return; k.Verteiler.Schritt(() => { if (f.Leiter == k.Spieler) k.Fahrten.SageAb(f, Platzgrund.Abgesagt); else k.Fahrten.Heraus(f, k.Spieler, Ausfallgrund.Abgesagt); });
    }

    private string Zieltext(Vorsatz v) { string was = Kern.Texte.Hole(v.Berg.Length > 0 ? Planungstexte.ZielMitBerg(v.Nr) : Planungstexte.Ziel(v.Nr)); return v.Berg.Length == 0 || was.Contains(Bergname(v.Berg), StringComparison.Ordinal) ? was : T("karriere_planung.ziel_mit_berg", ("ziel", was), ("berg", Bergname(v.Berg))); }
    private Knopf Plane(string id, string ziel, string route, string text = "karriere_vorhaben.planen") => new(id, T(text), () => { A.Plan = new Tourplan(); A.Plan.Nimm(K, ziel, route); return Karriereseitennamen.Tour; });
    private const int Zeilen = 8;

    protected override IEnumerable<Block> Bloecke()
    {
        int ich = K.Spieler; if (!K.SpielerLebt) { yield return EndeBlock; yield break; } yield return Traum(ich);
        var geplant = new List<Blattzeile>(); foreach (var f in K.Fahrten.Von(ich)) geplant.Add(new Blattzeile(Bergname(f.Ziel), Von(f.Abreise, f.Rueckkehr), "", Zu("fahrt" + f.Nr, T("karriere_zuhause.ansehen"), f.Laeuft ? Karriereseitennamen.Reise : Karriereseitennamen.Fahrt, () => A.Fahrt = f.Nr)));
        foreach (var v in K.Planung.Jahresplan(ich).Where(v => v.FahrtNr == 0).Take(Zeilen - 1)) geplant.Add(new Blattzeile(Bergname(v.Ziel), F.MonatJahr(v.Ab.Month, v.Ab.Year), "", Plane("vorhaben" + geplant.Count, v.Ziel, v.Route)));
        yield return new Block("geplant", T("karriere_vorhaben.geplant"), "links", false, geplant.Count > 0 ? geplant : new List<Blattzeile> { new(T("karriere_zuhause.nichts"), "") }, new Knopf("neu", T("karriere_vorhaben.neuer_plan"), () => { A.Plan = new Tourplan(); return Karriereseitennamen.Tour; }, "", true), Zu("genehmigung", T("karriere_genehmigung.titel"), Karriereseitennamen.Genehmigung), Zu("verein", T("karriere_verein.titel"), Karriereseitennamen.Verein));
        var ideen = new List<Blattzeile>(); foreach (var m in K.Planung.Merkliste(ich)) { var (ziel, route) = (m.Ziel, m.Route); ideen.Add(new Blattzeile(T("karriere_tour.berg_route", ("berg", Bergname(ziel)), ("route", Routenname(ziel, route))), m.Gescheitert > 0 ? T(m.Gescheitert == 1 ? "karriere_vorhaben.gescheitert_eins" : "karriere_vorhaben.gescheitert", ("zahl", m.Gescheitert)) : "", "", Plane("idee" + ideen.Count, ziel, route), new Knopf("weg" + ideen.Count, T("karriere_vorhaben.streichen"), () => { K.Verteiler.Schritt(() => K.Planung.MerkeLinie(ich, ziel, route, true)); return null; }))); }
        yield return new Block("ideen", T("karriere_vorhaben.ideen"), "links", false, ideen.Count > 0 ? ideen : new List<Blattzeile> { new(T("karriere_vorhaben.keine_ideen"), "") });
        var ziele = K.Planung.Zielstaende(ich).Skip(K.Planung.Lebenstraum(ich) is null ? 0 : 1).Select(z => new Blattzeile(Zieltext(z.Ziel), z.Von > 1 ? T("karriere_vorhaben.von", ("zahl", z.Geschafft), ("alle", z.Von)) : "")).ToArray(); if (ziele.Length > 0) yield return new Block("ziele", T("karriere_vorhaben.ziele"), "rechts", false, ziele);
    }

    /// <summary>Der Traum auf Papier mit dem Bild seines Bergs und was noch fehlt. Ohne Traum stehen fünf zur Wahl (P216).</summary>
    private Block Traum(int ich)
    {
        if (K.Planung.Lebenstraum(ich) is not { } t || A.NeuerTraum)
        {
            var wahl = K.Planung.Traumvorschlaege(ich).Select((v, i) => new Blattzeile(Zieltext(v), "", "", new Knopf("traum" + i, T("karriere_vorhaben.nehmen"), () => { A.NeuerTraum = false; K.Verteiler.Schritt(() => K.Planung.SetzeTraum(ich, v)); return null; }))).ToList(); if (wahl.Count == 0) wahl.Add(new(T("karriere_vorhaben.kein_traum"), ""));
            if (A.AlleTraeume) return AlleTraeume(ich); var alle = new Knopf("alle", T("karriere_vorhaben.alle_ziele"), () => { (A.AlleTraeume, A.Traumsuche, A.Traumgruppe) = (true, "", 0); return null; });
            return new Block("traum", T("karriere_vorhaben.traum_wahl"), "rechts", true, wahl, K.Planung.Lebenstraum(ich) is null ? new[] { alle } : new[] { alle, new Knopf("ohne", T("karriere_planung.ohne_traum"), () => { A.NeuerTraum = false; K.Verteiler.Schritt(() => K.Planung.SetzeTraum(ich, null)); return null; }), new Knopf("bleibt", T("karriere_vorhaben.bleibt"), () => { A.NeuerTraum = false; return null; }) });
        }
        string berg = t.Berg.Length > 0 ? t.Berg : K.Planung.Traumberge(ich).FirstOrDefault() ?? ""; var z = new List<Blattzeile>(); if (K.Planung.Zielstaende(ich).FirstOrDefault() is { Von: > 1 } s) z.Add(new(T("karriere_vorhaben.weit"), T("karriere_vorhaben.von", ("zahl", s.Geschafft), ("alle", s.Von))));
        string route = t.Route; if (berg.Length > 0 && K.Planung.Auskunft(ich, berg, t.Route, A.Plan.Passt(K, berg)) is { } a) { route = a.Route; foreach (var f in Planungstexte.Von(a.Fehlt)) z.Add(new(Kern.Texte.Hole(f), "", "achtung")); if (a.Fehlt == Fehlt.Nichts) z.Add(new(T("karriere_vorhaben.bereit"), "", "ok")); }
        var k = new List<Knopf>(); if (berg.Length > 0) k.Add(Plane("traum_planen", berg, t.Route) with { Haupt = true }); k.Add(new Knopf("traum_anders", T("karriere_vorhaben.anders"), () => { A.NeuerTraum = true; return null; }));
        return new Block("traum", T("karriere_vorhaben.traum"), "rechts", true, z, k.ToArray()) { Text = new[] { Zieltext(t) }, Foto = berg.Length > 0 ? Foto(berg, route) : null };
    }

    /// <summary>Alle Ziele, die ein Lebenstraum sein können, nach Gruppen oder gesucht (P216, WM-FUNDE 3, K B22).</summary>
    private Block AlleTraeume(int ich)
    {
        var l = K.Planung.AlleTraeume(ich); var gruppen = l.Select(z => z.Gruppe).Distinct().ToArray(); int g = Math.Clamp(A.Traumgruppe, 0, Math.Max(0, gruppen.Length - 1)); bool sucht = A.Traumsuche.Length >= 2; string Gruppe(int n) => T("karriere_vorhaben.gruppe_" + n);
        var z = new List<Blattzeile>(); if (!sucht && gruppen.Length > 0) z.Add(new(T("karriere_vorhaben.gruppe"), Gruppe(gruppen[g])) { Id = "gruppe", Pfeile = r => A.Traumgruppe = Schritt(g, r, gruppen.Length), Liste = gruppen.Select(Gruppe).ToArray(), Stelle = g });
        foreach (var x in l.Where(x => sucht ? Zieltext(x.Ziel).Contains(A.Traumsuche, StringComparison.OrdinalIgnoreCase) : x.Gruppe == gruppen[g])) { var v = x.Ziel; z.Add(new(Zieltext(v), "", "", new Knopf("nimm" + v.Nr, T("karriere_vorhaben.nehmen"), () => { (A.NeuerTraum, A.AlleTraeume) = (false, false); K.Verteiler.Schritt(() => K.Planung.SetzeTraum(ich, v)); return null; }, x.Geht ? "" : T(x.Grund)))); }
        if (z.Count == 0) z.Add(new(T("karriere_tour.nichts_gefunden"), "")); return new Block("traum", T("karriere_vorhaben.traum_wahl"), "rechts", true, z, new Knopf("wenige", T("karriere_vorhaben.nur_passende"), () => { A.AlleTraeume = false; return null; })) { Suche = A.Traumsuche, Suchwort = T("karriere_vorhaben.ziel_suchen") };
    }
    protected override void Suche(string text) => A.Traumsuche = text;

    private const int StrahlTage = 730;
    protected override void Mehr(JsonObject o)
    {
        double X(DateOnly t) => Math.Clamp((t.DayNumber - K.Heute.DayNumber) / (double)StrahlTage, 0, 1); var monate = new JsonArray(); var erster = new DateOnly(K.Heute.Year, K.Heute.Month, 1).AddMonths(1); for (int i = 0; i < 24; i += 3) { var m = erster.AddMonths(i); monate.Add(new JsonObject { ["name"] = F.MonatJahr(m.Month, m.Year), ["x"] = X(m) }); }
        var l = K.SpielerLebt ? K.Fahrten.Von(K.Spieler) : Array.Empty<Fahrt>(); var striche = l.Where(f => f.Abreise.DayNumber - K.Heute.DayNumber < StrahlTage).Select(f => new JsonObject { ["nr"] = f.Nr, ["name"] = Bergname(f.Ziel), ["x"] = X(f.Abreise), ["breite"] = X(f.Rueckkehr) - X(f.Abreise), ["sicher"] = true }).ToList();
        if (K.SpielerLebt) foreach (var v in K.Planung.Jahresplan(K.Spieler).Where(v => v.FahrtNr == 0 && v.Ab >= K.Heute && v.Ab.DayNumber - K.Heute.DayNumber < StrahlTage)) striche.Add(new JsonObject { ["nr"] = 0, ["name"] = Bergname(v.Ziel), ["x"] = X(v.Ab), ["breite"] = X(v.Ab.AddDays(v.Tage)) - X(v.Ab), ["sicher"] = false });
        o["strahl"] = new JsonObject { ["titel"] = T("karriere_vorhaben.zwei_jahre"), ["monate"] = monate, ["fahrten"] = Liste(striche) }; o["fahrten"] = Liste(l.Select(FahrtWerte));
    }
}
