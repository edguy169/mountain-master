using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

// Entscheiden wie am Berg (P170): schätzen, einigen, murren, sich trennen. Vor einer Frage an den Spieler wird nicht gewürfelt, darum kommt sie nach dem Laden genauso wieder.
public sealed partial class Abenteuer
{
    /// <summary>Was die Gruppe tut. null heißt, der Spieler ist gefragt.</summary>
    /// <param name="wunsch">Was der Spieler will.</param>
    /// <param name="antwort">Er hat auf die offene Frage geantwortet.</param>
    private Abenteuertat? Entscheide(Abenteuergruppe g, Abenteuertat? wunsch, bool antwort)
    {
        // Wer wieder gehen kann, wartet nicht auf die Leute aus dem Dorf
        if (g.AusDemDorf && g.Lebende.All(KannGehen)) { g.AusDemDorf = false; g.HilfeAb = null; (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Koerper); }
        if (g.HilfeAb is not null) return Abenteuertat.Warten; if (g.InSpalte.Count > 0) { if (g.InSpalte.Keys.Any(n => g.Von(n).Lebt)) RufeHilfe(g, g.InSpalte.Keys.First(), true); return Abenteuertat.Warten; }
        if (WartetAufHirten(g)) return Abenteuertat.Warten;
        if (Not(g, wunsch, antwort) is not var (offen, tat)) return null; if (offen) return tat;
        var plan = Plan(g); if (g.WasserBis is not null) return plan; int knapp = Knapp(g); if (knapp > g.Knapp) (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung); if (knapp > 0 && TagNr - g.GefragtAm >= U.R.DorfAlle) (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung);     // solange es nicht reicht, jede Woche neu
        g.Knapp = knapp; if (knapp > 0 && !g.KnappGemeldet) { g.KnappGemeldet = true; Melde(g, WasserReicht(g) ? "berg.vorrat_knapp" : "abenteuer.wasser_knapp"); } if (Wueste && g.Wasser <= 0 && !g.WasserGemeldet) { g.WasserGemeldet = true; Melde(g, "abenteuer.wasser_leer"); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung); }
        if (wunsch == plan || wunsch is Abenteuertat.Weiter && plan is Abenteuertat.Umkehren or Abenteuertat.Weiter) { if (!antwort && !g.NeuEntscheiden) wunsch = null; }
        // Reicht das Wasser nicht, geht es zum nächsten Wasser, auch zurück zum letzten Brunnen, wenn der näher ist. Ein Spieler sagt es selbst
        if (wunsch is null && !g.Lebende.Any(l => l.Spieler && l.Koerper.EntscheidetMit) && !WasserReicht(g)) { if (KannZumWasser(g)) { ZumWasser(g); return Plan(g); } if (Math.Abs(g.LetzterBrunnenKm - g.Km) > 1e-6 && TageBis(g, NaechsterBrunnen(g)) <= TageZurueck(g)) { g.NeuEntscheiden = false; return Plan(g); } }
        if (!g.NeuEntscheiden && wunsch is null) return plan;
        return Berate(g, plan, wunsch, antwort);
    }

    /// <summary>Was ohne Beratung ansteht: im Sturm liegen bleiben, etwa jeden siebten Tag Pause, sonst weiter (P344).</summary>
    private Abenteuertat Plan(Abenteuergruppe g)
    {
        // ANNAHME: Im Sturm geht nur weiter, wer nichts mehr zu trinken hat, denn Liegenbleiben ist dann der sichere Tod
        if (Heutiges(g).Sturm && !Verdurstet(g)) return Abenteuertat.Aussitzen; bool durst = Wueste && (WasserTage(g) < TageBis(g, NaechsterBrunnen(g)) + 1 || g.Kamele > 0 && g.KameleOhne > 0 && g.KameleOhne + TageBis(g, NaechsterBrunnen(g)) >= Gr.KamelOhneWasser - 1); var weiter = g.GibtAuf ? Abenteuertat.Umkehren : Abenteuertat.Weiter;
        if (!durst && g.SeitPause >= U.R.PauseAlle - 1) return Abenteuertat.Pause; if (!durst && g.Lebende.Any(l => l.Koerper.Energie < U.R.EnergieMindestens + 10 && !g.Mitgenommen.Contains(l.Nummer))) return Abenteuertat.Pause;
        // Wer Kopfweh von der Höhe hat, steigt nicht weiter hinauf (P171)
        double morgen = Karte.Hoehe(Math.Clamp(g.Km + g.Richtung * 20, 0, Karte.LaengeKm)); if (!durst && morgen > Karte.Hoehe(g.Km) + 50 && g.Lebende.Any(l => l.Koerper.Hoehenkrankheit >= U.L.NichtHoeherAb)) return Abenteuertat.Pause; return weiter;
    }

    private bool Verdurstet(Abenteuergruppe g) => (Wueste ? g.Wasser <= 0 : g.Rationen <= 0 && _boden[Karte.AbschnittBei(g.Km).Nr].Eis) && g.Lebende.Any(l => l.Koerper.Durst >= 1);

    // ---- Reicht es? ------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Tage bis dorthin und wie oft Essen und Wasser dafür reichen. Mit halben Rationen kommt man weiter, aber nur, bis so viel fehlt, dass der Hunger schwer wird. Wasser kann niemand halbieren, einen Tag hält man ohne aus (P65).</summary>
    private (double Tage, double Rueckweg, bool Knapp) Reicht(Abenteuergruppe g, bool hin, double bis)
    {
        var (r, auf) = (g.Richtung, g.AufgebenBis); try
        {
            if (!hin) { g.Richtung = bis >= g.Km ? 1 : -1; g.AufgebenBis = bis; } double tage = Math.Max(.5, TageBis(g, bis)), essen = Math.Max(.5, TageBisEssen(g)), da = EssenTage(g), mal = (da + Fehlen(g)) / essen; if (Wueste) mal = Math.Min(mal, (WasserTage(g) + OhneWasser(g)) / Math.Max(.5, TageBis(g, NaechsterBrunnen(g))));
            return (tage, Math.Min(9, mal), da < essen);
        }
        finally { (g.Richtung, g.AufgebenBis) = (r, auf); }
    }
    private static double OhneWasser(Abenteuergruppe g) { double t = 1; foreach (var l in g.Lebende) t = Math.Min(t, 1 - l.Koerper.Durst); return Math.Max(0, t); }
    /// <summary>Das nächste Wasser in der anderen Richtung. Wer aufgegeben hat und umkehrt, findet es auch vor sich, wenn der Brunnen dort näher ist.</summary>
    private double Hinten(Abenteuergruppe g) { var auf = g.AufgebenBis; try { g.AufgebenBis = null; g.Richtung = -g.Richtung; return NaechsterBrunnen(g); } finally { g.Richtung = -g.Richtung; g.AufgebenBis = auf; } }
    private double TageZurueck(Abenteuergruppe g) => TageBis(g, Hinten(g));
    private bool KannZumWasser(Abenteuergruppe g) => Math.Abs(g.LetzterBrunnenKm - g.Km) > 1e-6 && Math.Abs(Hinten(g) - g.Km) > 1e-6 && TageZurueck(g) is var t && t < TageBis(g, NaechsterBrunnen(g)) && t <= WasserTage(g) + OhneWasser(g) + 1;
    private void ZumWasser(Abenteuergruppe g) { g.WasserBis = Hinten(g); g.Richtung = -g.Richtung; g.NeuEntscheiden = false; }
    /// <summary>So viele Tagesrationen dürfen jedem noch fehlen.</summary>
    private double Fehlen(Abenteuergruppe g) { double f = U.K.HungerSchwerAb; foreach (var l in g.Lebende) f = Math.Min(f, U.K.HungerSchwerAb - l.Koerper.Hunger); return Math.Max(0, f); }
    private bool WasserReicht(Abenteuergruppe g) => !Wueste || WasserTage(g) + OhneWasser(g) >= TageBis(g, NaechsterBrunnen(g));
    /// <summary>0 es reicht, 1 nur mit halben Rationen, 2 gar nicht.</summary>
    private int Knapp(Abenteuergruppe g) { var (_, mal, knapp) = Reicht(g, !g.GibtAuf, g.AufgebenBis ?? Karte.LaengeKm); return mal < 1 ? 2 : knapp && EssenTage(g) < .9 * TageBisEssen(g) ? 1 : 0; }

    /// <summary>ANNAHME: Wer aufgibt, geht zum nächsten Ort, von dem man wegkommt: Start, Ziel, ein Ort mit Essen oder eine Station, die es in diesem Jahr gibt.</summary>
    private (double Km, double Tage, double Rueckweg, bool Knapp) Ausgang(Abenteuergruppe g)
    {
        var alle = new List<double> { 0, Karte.LaengeKm }; foreach (var o in Karte.Orte) if (IstOrt(o) || o.Art == "station" && o.GibtEs(Heute.Year)) alle.Add(o.Km); double vor = alle.Where(k => k >= g.Km).DefaultIfEmpty(Karte.LaengeKm).Min(), hinter = alle.Where(k => k <= g.Km).DefaultIfEmpty(0).Max();
        var a = Reicht(g, false, vor); var b = Reicht(g, false, hinter); var (km, w) = a.Tage <= b.Tage ? (vor, a) : (hinter, b);
        // Wo jede Woche ein Dorf kommt, sind sie dort schon draußen
        if (Angabe.Doerfer == Doerfer.JedeWoche && Math.Max(1, U.R.DorfAlle - g.SeitDorf) is var dorf && dorf < w.Tage) { double da = EssenTage(g); return (km, dorf, Math.Min(9, (da + Fehlen(g)) / dorf), da < dorf); }
        return (km, w.Tage, w.Rueckweg, w.Knapp);
    }

    // ---- Beraten ------------------------------------------------------------------------------------------------------------------------------------------------

    private Abenteuertat? Berate(Abenteuergruppe g, Abenteuertat plan, Abenteuertat? wunsch, bool antwort)
    {
        var leute = g.Lebende.Where(l => l.Koerper.EntscheidetMit).ToList(); if (leute.Count == 0) { g.NeuEntscheiden = false; return Abenteuertat.Pause; } var w = Heutiges(g); var ps = leute.Select(l => l.Jetzt(Morgen)).ToArray(); int n = leute.Count; bool keine = !Dienst.Hubschrauber, hilfe = KannRufen(g, false);
        var taten = new List<Abenteuertat>(); var je = new List<Moeglichkeit[]>(); var tage = new List<double>(); int gehen = Geher(g).Count(); double risiko = Risiko(g, 20, gehen), risikoAllein = gehen > 1 ? Risiko(g, 20, 1) : risiko;
        void Dazu(Abenteuertat t, double d, Moeglichkeit m) { taten.Add(t); tage.Add(d); je.Add(Enumerable.Repeat(m with { Stunden = d * 24, KeineRettung = keine }, n).ToArray()); }
        var aus = Ausgang(g); var hin = Reicht(g, true, Karte.LaengeKm); var wetter = plan == Abenteuertat.Aussitzen ? Bergwetter.Gut : w.Grob;            // im Sturm geht niemand los, sie warten auf besseres Wetter
        if (!g.GibtAuf)
        {
            Dazu(plan == Abenteuertat.Aussitzen ? Abenteuertat.Aussitzen : Abenteuertat.Weiter, hin.Tage, new Moeglichkeit(Was.Weiter) { Chance = risiko, Wetter = wetter, Rueckweg = hin.Rueckweg, VorratKnapp = hin.Knapp, WegWeit = hin.Knapp && hin.Tage > 1 });
            // Eine Pause darf jeder wählen, ob sie etwas bringt, sieht er an der Gefahr danach. Für alle gelten dieselben Möglichkeiten (FIX-13, Fund 13)
            if (plan != Abenteuertat.Aussitzen) { double mal = Math.Min(hin.Rueckweg, hin.Rueckweg * Math.Max(0, 1 - 1 / Math.Max(1, Math.Min(EssenTage(g) + Fehlen(g), WasserTage(g))))); Dazu(Abenteuertat.Pause, hin.Tage + 1, new Moeglichkeit(Was.Pause) { Chance = risiko, Rueckweg = mal, VorratKnapp = hin.Knapp, WegWeit = hin.Knapp && hin.Tage > 1 }); }
        }
        if (Wueste && KannZumWasser(g)) Dazu(Abenteuertat.ZumWasser, hin.Tage + 2 * TageZurueck(g), new Moeglichkeit(Was.Umweg) { Chance = risiko, Wetter = wetter, Rueckweg = Math.Min(9, (WasserTage(g) + OhneWasser(g)) / Math.Max(.5, TageZurueck(g))) });
        Dazu(Abenteuertat.Umkehren, aus.Tage, new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Chance = risiko, Wetter = wetter, Rueckweg = aus.Rueckweg, VorratKnapp = aus.Knapp, WegWeit = aus.Knapp && aus.Tage > 1 });
        if (hilfe) Dazu(Abenteuertat.HilfeRufen, 1, new Moeglichkeit(Was.Warten) { ZumZiel = false });
        var alleine = new Moeglichkeit(Was.Allein) { Allein = true, Chance = risikoAllein, Wetter = wetter, Rueckweg = hin.Rueckweg, VorratKnapp = hin.Knapp, WegWeit = hin.Knapp && hin.Tage > 1, KeineRettung = keine, Stunden = hin.Tage * 24 };
        bool zelt = g.Zelte.Count(z => z != Geraetezustand.Kaputt) >= 2; int normal = taten.Count; if (n > 1 && !g.GibtAuf && leute.Any(l => l.Spieler)) { taten.Add(Abenteuertat.Allein); tage.Add(hin.Tage); je.Add(Enumerable.Repeat(alleine, n).ToArray()); }
        var grenzen = leute.Select((l, i) => U.E.Grenze(ps[i], new Zielumstand(l.Ziel, Neuland, g.Km > Karte.LaengeKm / 2, false, false, l.Familie, l.NachScheitern))).ToArray(); IReadOnlyList<Moeglichkeit>[] Sicht(int zahl) => Enumerable.Range(0, n).Select(i => (IReadOnlyList<Moeglichkeit>)je.Take(zahl).Select(x => x[i]).ToArray()).ToArray(); var ms = Sicht(taten.Count);

        int sp = leute.FindIndex(l => l.Spieler), wahl = wunsch is { } wu ? taten.FindIndex(t => t == wu || wu == Abenteuertat.Weiter && t == Abenteuertat.Aussitzen) : -1; if (wahl < 0 && g.GibtAuf && wunsch == Abenteuertat.Weiter) wahl = 0;
        if (sp >= 0 && g.NeuEntscheiden && wahl < 0)
        {
            var rat = U.E.Will(ps[sp], ms[sp], grenzen[sp], ps, g.GibtAuf); if (!WasserReicht(g) && taten.IndexOf(Abenteuertat.ZumWasser) is >= 0 and var trinken) rat = rat with { Nr = trinken };          /* alle anderen gingen jetzt zum Wasser */ var ge = ms[sp].Select(m => U.E.Gefahr(ps[sp], m, ps)).ToArray();
            // Ist nichts mehr zu essen da, zählt das für seine Meinung wie am Berg, auch wenn bald ein Dorf kommt
            bool leer = EssenTage(g) < 1; var sieht = ms[sp].Select((m, i) => leer && m.Art != Was.Warten ? m with { VorratKnapp = true, WegWeit = m.WegWeit || tage[i] > 1 } : m).ToArray(); var sagt = Meinungen(ps[sp], sieht, sieht.Select(m => U.E.Gefahr(ps[sp], m, ps)).ToArray(), grenzen[sp]); Frage = new Abenteuerfrage(g.Nr, g.Anlass, Schlimmster(g), taten.Select((t, i) => new Abenteuerwahl(t, ge[i], tage[i]) { Meinung = sagt[i] }).ToArray(), rat.Nr); return null;
        }
        var anlass = g.Anlass; g.NeuEntscheiden = false; g.GefragtAm = TagNr; if (wahl < 0 && sp >= 0) return plan; if (wahl >= 0 && taten[wahl] == Abenteuertat.Allein) { Trenne(g, new[] { leute[sp] }, true); return Plan(g); }
        if (wahl < normal && sp < 0) ms = Sicht(normal); int zurueckNr = taten.IndexOf(Abenteuertat.Umkehren); if (zurueckNr < 0) return hilfe && aus.Rueckweg < 1 && RufeHilfe(g, g.Leiter, false) ? Abenteuertat.Warten : plan;
        if (g.GibtAuf && sp < 0) { if (hilfe && aus.Rueckweg < 1) { RufeHilfe(g, g.Leiter, false); return Abenteuertat.Warten; } return plan; }
        // Einigen: Der Leiter hat das letzte Wort, lässt sich aber umstimmen
        var chef = Array.Find(ps, p => p.Nummer == g.Leiter); Beschluss Einige() => U.E.Einigen(ps, ms, grenzen, anlass, chef, spieler: wahl >= 0 ? (ps[sp], wahl) : null, abstieg: g.GibtAuf); var b = Einige();
        if (n > 1 && !ms[0][b.Plan].ZumZiel && !g.GibtAuf && zelt && Enumerable.Range(0, n).Any(k => ms[k][b.Wuensche[k].Nr].ZumZiel && !ps[k].Wesen.Hat(Wesen.Teamspieler | Wesen.Treu | Wesen.NieAllein))) { for (int k = 0; k < n; k++) if (ms[k].All(m => !m.Allein)) ms[k] = ms[k].Append(alleine).ToArray(); b = Einige(); }
        // Der Spieler will weiter, und die anderen setzen sich durch: Dann steht da, wer warum umkehren will, und er entscheidet, ob er mitgeht oder allein weiterzieht (FIX-14, Punkt 24)
        if (sp >= 0 && wahl >= 0 && ms[sp][wahl].ZumZiel && !g.GibtAuf && taten.IndexOf(Abenteuertat.Allein) is >= 0 and var solo)
        {
            var (a2, nr2, _, _, _) = U.E.Aufloesen(ps, b, ms, Teil, zelt, g.GibtAuf); if (a2 != Entscheidung.Trennung.Teilen && (a2 == Entscheidung.Trennung.AlleKehrenUm || (nr2 >= 0 && nr2 < taten.Count ? taten[nr2] : Abenteuertat.Umkehren) == Abenteuertat.Umkehren))
            {
                int gegen = Enumerable.Range(0, n).Where(k => k != sp && !ms[k][b.Wuensche[k].Nr].ZumZiel).OrderBy(k => ps[k].Nummer == g.Leiter ? 0 : 1).DefaultIfEmpty(-1).First(); if (gegen < 0) gegen = Enumerable.Range(0, n).First(k => k != sp); var beide = new[] { ms[sp][zurueckNr], ms[sp][solo] }; var gef = beide.Select(m => U.E.Gefahr(ps[sp], m, ps)).ToArray(); var sagt = Meinungen(ps[sp], beide, gef, grenzen[sp]); var davon = ms[gegen][wahl];
                g.NeuEntscheiden = true; Frage = new Abenteuerfrage(g.Nr, Lagenart.Uneinig, ps[gegen].Nummer, new[] { new Abenteuerwahl(Abenteuertat.Umkehren, gef[0], tage[zurueckNr]) { Meinung = sagt[0] }, new Abenteuerwahl(Abenteuertat.Allein, gef[1], tage[solo]) { Meinung = sagt[1] } }, 0) { Worum = davon.VorratKnapp ? "seite.abenteuer_stimmt_essen" : davon.Chance >= U.E.R.KleinsteChance ? "seite.abenteuer_stimmt_gefahr" : "seite.abenteuer_stimmt_genug" }; return null;
            }
        }
        for (int k = 0; k < n; k++)
        {
            int wer = ps[k].Nummer; if (b.Wuensche[k].Art == Wunschart.MitBedenken) Melde(g, "berg.wird_zu_heiss", new[] { wer }).Mit(("grund", U.E.Sorge(ps[k], ms[k][Math.Min(b.Plan, ms[k].Count - 1)], ps))); if (b.Haltungen[k] == Haltung.Murrt) Melde(g, "berg.murrt", new[] { wer }).Mit(("was", ms[0][b.Plan].Art), ("grund", U.E.Sorge(ps[k], ms[k][Math.Min(b.Plan, ms[k].Count - 1)], ps))); else if (b.Haltungen[k] == Haltung.Widerspricht) Melde(g, "berg.widerspricht", new[] { wer }).Mit(("was", ms[0][b.Plan].Art), ("was_anders", b.Wuensche[k].Nr < ms[k].Count ? ms[k][b.Wuensche[k].Nr].Art : null), ("grund", U.E.Sorge(ps[k], ms[k][Math.Min(b.Plan, ms[k].Count - 1)], ps))); else if (b.Haltungen[k] == Haltung.WeigertSich) Melde(g, "berg.weigert_sich", new[] { wer }).Mit(("grund", U.E.Sorge(ps[k], ms[k][Math.Min(b.Plan, ms[k].Count - 1)], ps)));
        }
        if (b.Umgestimmt && chef is not null) for (int k = 0; k < n; k++) if (b.Wuensche[k].Nr == b.Plan) { Melde(g, "berg.fuehrer_umgestimmt", new[] { chef.Nummer, ps[k].Nummer }).Mit(("was", ms[0][b.Plan].Art)); break; }
        if (!g.GibtAuf && Enumerable.Range(0, n).Select(k => ms[k][b.Wuensche[k].Nr].ZumZiel).Distinct().Count() > 1) Schwer(g, Tourlage.WeiterOderUmkehren);
        Entscheidung.Gruppenteil Teil(IReadOnlyList<int> wer, bool weiter) => new(wer.Select(k => ps[k]).ToArray(), 9, wer.Count == 1 ? U.E.Gefahr(ps[wer[0]], weiter ? alleine : ms[wer[0]][zurueckNr] with { Chance = risikoAllein }) : 0, grenzen[wer[0]]);
        var (art, nr, hinauf, zurueck, _) = U.E.Aufloesen(ps, b, ms, Teil, zelt, g.GibtAuf);
        if (art == Entscheidung.Trennung.Teilen)
        {
            Melde(g, "berg.teilt_sich", new[] { ps[hinauf[0]].Nummer, ps[zurueck[0]].Nummer }); if (hinauf.Count == 1) Melde(g, "berg.allein_weiter", new[] { ps[hinauf[0]].Nummer });
            // Wer nicht mitreden kann, bleibt bei denen, die umkehren
            var heim = Trenne(g, zurueck.Select(k => leute[k]).Concat(g.Lebende.Where(l => !l.Koerper.EntscheidetMit)).ToArray(), false); KehreUm(heim); return Plan(g);
        }
        var was = nr >= 0 && nr < taten.Count ? taten[nr] : Abenteuertat.Umkehren; if (art == Entscheidung.Trennung.AlleKehrenUm) was = Abenteuertat.Umkehren;
        switch (was)
        {
            case Abenteuertat.Umkehren: if (!g.GibtAuf) KehreUm(g); return Plan(g);
            case Abenteuertat.HilfeRufen: RufeHilfe(g, g.Leiter, false); return Abenteuertat.Warten;
            case Abenteuertat.ZumWasser: ZumWasser(g); return Plan(g);
            case Abenteuertat.Pause: return plan == Abenteuertat.Aussitzen ? plan : Abenteuertat.Pause;
            default: return plan == Abenteuertat.Pause && wahl >= 0 && taten[wahl] == Abenteuertat.Weiter ? Abenteuertat.Weiter : plan;
        }
    }
    private int Schlimmster(Abenteuergruppe g) => g.Anlass is Lagenart.Koerper or Lagenart.Not ? g.Lebende.MaxBy(l => l.Jetzt(Morgen).WieSchlimm)!.Nummer : 0;

    /// <summary>Sie geben auf und gehen dorthin, von wo man am schnellsten wegkommt.</summary>
    private void KehreUm(Abenteuergruppe g)
    {
        g.WasserBis = null; var a = Ausgang(g); g.AufgebenBis = a.Km; if (Math.Abs(a.Km - g.Km) > 1e-6) g.Richtung = a.Km > g.Km ? 1 : -1; g.NeuEntscheiden = false; g.KnappGemeldet = false; Melde(g, "abenteuer.aufgeben", new[] { g.Leiter }, new object[] { Karte.Orte.LastOrDefault(o => Math.Abs(o.Km - a.Km) < 1e-3)?.Nr ?? -1 });
    }

    /// <summary>Ein Teil geht ab jetzt für sich. Alles wird nach Köpfen geteilt, der Funk bleibt bei der größeren Gruppe.</summary>
    private Abenteuergruppe Trenne(Abenteuergruppe g, IReadOnlyList<Mitglied> wer, bool melden)
    {
        int alle = g.Lebende.Count(), n = wer.Count; double t = (double)n / alle; var neu = new Abenteuergruppe { Nr = Gruppen.Count, Leiter = wer.Any(l => l.Nummer == g.Leiter) ? g.Leiter : wer.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Fuehrung))!.Nummer, Km = g.Km, Richtung = g.Richtung, WasserBis = g.WasserBis, AmOrt = g.AmOrt, AufgebenBis = g.AufgebenBis, Einteilung = g.Einteilung, SeitPause = g.SeitPause, SeitDorf = g.SeitDorf, LetzterBrunnenKm = g.LetzterBrunnenKm, Sturmtage = g.Sturmtage, Morgens = true, LetztesWetter = g.LetztesWetter, Knapp = g.Knapp, GefragtAm = TagNr, KameleOhne = g.KameleOhne, HalbeRationen = g.HalbeRationen, Verirrt = g.Verirrt, Verirrtage = g.Verirrtage };
        // Auch was sonst noch für sie galt, geht mit (FIX-13, Fund 7). Gerufene Hilfe kommt zu denen, die bleiben
        (neu.WasserGemeldet, neu.KnappGemeldet, neu.HeissGemeldet, neu.DoppeltGemeldet, neu.KeineHilfeGemeldet, neu.WasserStufe, neu.AmWasser, neu.RestUhr, neu.RestStunden, neu.UmwegStunden, neu.VonKm) = (g.WasserGemeldet, g.KnappGemeldet, g.HeissGemeldet, g.DoppeltGemeldet, g.KeineHilfeGemeldet, g.WasserStufe, g.AmWasser, g.RestUhr, g.RestStunden, g.UmwegStunden, g.VonKm); foreach (var (wen, wie) in g.Geredet) neu.Geredet[wen] = wie; neu.Tote.UnionWith(g.Tote);
        neu.Rationen = g.Rationen * t; g.Rationen -= neu.Rationen; neu.Wasser = g.Wasser * t; g.Wasser -= neu.Wasser; neu.Kamele = (int)Math.Round(g.Kamele * t); g.Kamele -= neu.Kamele; neu.Medizin = (int)Math.Round(g.Medizin * t); g.Medizin -= neu.Medizin; if (g.Funk && n * 2 > alle) (neu.Funk, g.Funk) = (true, false);
        g.Zelte.Sort(); int zelte = Math.Min(g.Zelte.Count, Math.Max(g.Zelte.Count > 1 ? 1 : 0, (int)Math.Round(g.Zelte.Count * t))); for (int i = 0; i < zelte; i++) { neu.Zelte.Add(g.Zelte[0]); g.Zelte.RemoveAt(0); }
        foreach (var l in wer) { g.Leute.Remove(l); neu.Leute.Add(l); foreach (var (was, wann) in g.Zuletzt) neu.Zuletzt[was] = wann; if (g.Mitgenommen.Remove(l.Nummer)) neu.Mitgenommen.Add(l.Nummer); } if (g.Leute.All(l => l.Nummer != g.Leiter || !l.Lebt)) NeuerLeiter(g);
        // ANNAHME: Den bestellten Nachschub bekommt, wer weiter zum Ziel geht
        if (!g.GibtAuf) { } else { foreach (int o in g.Nachschub) neu.Nachschub.Add(o); g.Nachschub.Clear(); } if (melden) Melde(neu, "berg.allein_weiter", new[] { wer[0].Nummer }); Gruppen.Add(neu); return neu;
    }
    private static void NeuerLeiter(Abenteuergruppe g) { if (g.Lebende.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Fuehrung) + (l.Koerper.EntscheidetMit ? 10 : 0)) is { } neu) g.Leiter = neu.Nummer; }
}
