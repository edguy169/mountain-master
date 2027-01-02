using System.Globalization;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Was ein Verein vorhat, wann das Geld reicht und wer mitfährt (P127, P147, P156, P250)
public sealed partial class Expeditionsthema
{
    /// <summary>Im Januar wird zuerst der Organisator geprüft, dann das Ziel gesucht, dann geschaut, ob das Geld reicht (P276).</summary>
    private void Januar()
    {
        if (_vereine.Count == 0) return; foreach (var g in K.Geld.AlleGeber(K.Heute.Year)) if (g.Art == Geberart.Verein && !_vereine.ContainsKey(g.Kennung)) _vereine[g.Kennung] = new Vereinsstand { Id = g.Kennung, Ruht = _vereine.Values.Count(v => v.Ruht) > _vereine.Count / 2 };
        foreach (var v in _vereine.Values.ToArray())
        {
            if (Geber(v.Id) is not { } g) { Aufgeloest(v); continue; } if (v.Ruht) continue; PruefeChef(v, g); if (v.Chef == 0 || v.Fahrt != 0 && K.Fahrten.Finde(v.Fahrt) is not null || v.Ab > K.Heute.DayNumber) continue; v.Fahrt = 0; if (g.Art == Geberart.Staat) continue;
            if ((g.Ziele & Foerderziel.Talente) != 0) { Nachwuchs(v, g); continue; } if (v.Chef == K.Spieler && SelbstDran(K.Spieler)) { Zielwahl(v); continue; } if (v.Ziel.Length == 0 || !NochZuHaben(v, g)) Zielsuche(v, g); if (v.Ziel.Length > 0) PlaneVerein(v, g);
        }
        StaatImJanuar(); FreieLeiter(); FirmenImJanuar();
    }
    /// <summary>Diesen Verein oder Staat gibt es nicht mehr. Wer ihn geleitet hat, ist frei (P161).</summary>
    private void Aufgeloest(Vereinsstand v) { foreach (int w in new[] { v.Chef, v.Zweiter }) if (w > 0 && K.Bestand.Lebt(w)) K.Leute.GibStelle(w, "zusaetzlich"); _vereine.Remove(v.Id); }

    // ---- Das Ziel (P127, P250) -----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was ein Ziel dem Verein an Prestige bringt: der Wert des Bergs mal der Rekord. Ist er schon bestiegen, macht eine neue Linie nur, wer Neues, große Wände oder die Alpen fördert.</summary>
    private (double Prestige, bool Neu) Prestige(Bergblick b, Foerderziel z)
    {
        if (!K.Ruhm.SchonGeschafft(b.Id)) return (b.Wert * R.RekordUnbestiegen, false); if ((z & (Foerderziel.Neues | Foerderziel.GrosseWaende | Foerderziel.Alpen)) != 0 && K.Fern.Routen(b.Id).Any(r => !r.Bekannt)) return (b.Wert * R.RekordNeueLinie, true);
        return (b.Wert * (K.Ruhm.ChronikAm(b.Id).Count(e => e.Art == Chronikart.Erstbesteigung) == 1 && K.Ruhm.Begehungen(b.Id, "") <= 1 && b.Info.Routen <= 1 ? R.RekordZweite : R.RekordOft), false);
    }
    /// <summary>Passt der Berg zum Schwerpunkt des Vereins? Für sauberen Stil und Neues kommt jeder infrage, dort zählt, wie sie gehen.</summary>
    private bool PasstBerg(Bergblick b, string route, Foerderziel z) => (z & Foerderziel.Hoehe) != 0 && b.Hoehe >= 7000 || (z & Foerderziel.Alpen) != 0 && b.Alpen || (z & (Foerderziel.Neues | Foerderziel.SaubererStil)) != 0 && (z & Foerderziel.Hoehe) == 0 || (z & Foerderziel.GrosseWaende) != 0 && (K.Geld.Trifft(b.Id, route, b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour, Array.Empty<int>()) & Foerderziel.GrosseWaende) != 0;

    private bool NochZuHaben(Vereinsstand v, Geldgeber g) { var b = P.Berg(v.Ziel); if (Prestige(b, g.Ziele).Prestige * 1.01 < b.Wert * (v.Neu ? R.RekordNeueLinie : R.RekordOft)) return false; return Erlaubt(v.Chef, v.Ziel) && (!v.Neu || K.Fern.Routen(v.Ziel).Any(r => r.Id == v.Route && !r.Bekannt)); }
    private bool Erlaubt(int chef, string ziel) { var gut = K.Zeit.GuteMonate(ziel); return gut.Count > 0 && Enumerable.Range(1, R.BezahlbarJahre).Any(j => Genehmigung(chef, ziel, new DateOnly(K.Heute.Year + j, gut[0], 1).AddDays(-20), 4).Stand != Genehmigungsstand.Gesperrt); }

    /// <summary>Gewürfelt wird unter den fünf besten Zielen, die passen, erlaubt sind und in drei Jahren bezahlbar. Hält der Organisator eins nicht für möglich, kommt das nächste.</summary>
    private void Zielsuche(Vereinsstand v, Geldgeber g)
    {
        (v.Ziel, v.Route, v.Neu, v.Versuche) = ("", "", false, 0); var l = BesteZiele(v, g, R.BesteZiele); if (l.Count == 0) return; double oben = l[0].Prestige; var gleich = l.Where(x => x.Prestige >= oben - 1e-9).ToArray();
        // Bringen mehrere gleich viel, sucht der Organisator den Berg aus. Ist einer davon aus seinem Traum, nimmt er den
        var traum = K.Planung.Traumberge(v.Chef); var x = gleich.Length > 1 && gleich.FirstOrDefault(y => traum.Contains(y.Berg.Id)) is { Berg: not null } t ? t : l[(int)Wuerfel.RandRange(l.Count)]; (v.Ziel, v.Route, v.Neu) = (x.Berg.Id, x.Route, x.Neu);
    }
    private List<(Bergblick Berg, string Route, bool Neu, double Prestige)> BesteZiele(Vereinsstand v, Geldgeber g, int zahl)
    {
        var l = new List<(Bergblick, string, bool, double)>(); int geprueft = 0; foreach (var (b, p, neu) in P.Berge.Where(b => !b.Abenteuer && b.Wert > 0 && b.Id != v.Weg && K.Fern.HatBlatt(b.Id)).Select(b => (B: b, X: Prestige(b, g.Ziele))).Select(x => (x.B, x.X.Prestige, x.X.Neu)).OrderByDescending(x => x.Prestige).ThenBy(x => Fest("vereinsziel", x.B.Nr, new DateOnly(K.Heute.Year, 1, 1))))
        {
            if (l.Count >= zahl || geprueft > 60) break; string route = Vereinsroute(b, neu, g.Ziele); if (neu && route.Length == 0 || !PasstBerg(b, route, g.Ziele) || _vereine.Values.Any(y => y != v && y.Ziel == b.Id && Geber(y.Id)?.Land == g.Land)) continue; geprueft++; if (!Erlaubt(v.Chef, b.Id) || Vereinsplan(v, g, b, route, K.Heute.AddYears(1), Hoechstens(g)) is null) continue; l.Add((b, route, neu, p));
        }
        return l;
    }
    /// <summary>So viel kann er in drei Jahren höchstens beisammenhaben.</summary>
    private int Hoechstens(Geldgeber g) => K.Geld.Geberkasse(g.Kennung) + (R.BezahlbarJahre - 1) * K.Geld.Jahresgeld(g.Kennung);
    /// <summary>Die Route sucht der Organisator aus: die leichteste, die es verlangt.</summary>
    private string Vereinsroute(Bergblick b, bool neu, Foerderziel z) { var alle = K.Fern.Routen(b.Id).Where(r => !r.InDerWand).ToArray(); IEnumerable<Fernroute> l = alle.Where(r => r.Bekannt != neu).ToArray(); if (!neu && !l.Any()) l = alle; if ((z & Foerderziel.GrosseWaende) != 0 && l.Where(r => (K.Geld.Trifft(b.Id, r.Id, b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour, Array.Empty<int>()) & Foerderziel.GrosseWaende) != 0).ToArray() is { Length: > 0 } wand) l = wand; return l.OrderBy(r => Math.Max(r.Fels, r.Eis)).ThenBy(r => r.Hoehenmeter).ThenBy(r => r.Id, StringComparer.Ordinal).FirstOrDefault()?.Id ?? ""; }

    /// <summary>Wie viele fahren und wie, und was es kostet, wenn der Verein alles zahlt. Nichts, wenn der Organisator es so nicht führen kann oder es zu teuer ist.</summary>
    private (Aufstellung? Plan, int Leute, int Kosten)? Vereinsplan(Vereinsstand v, Geldgeber g, Bergblick b, string route, DateOnly ab, int geld)
    {
        int tage = K.Planung.Bergtage(b.Id, route), reise = K.Zeit.Reise(v.Chef, b.Id, ab).Kosten; int Kosten(int n, Aufstellung? p) => K.Geld.Kosten(v.Chef, b.Id, b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour, n, ab, tage, p).Summe + reise * (n + (p is null ? 0 : 1));
        if (!b.Expedition) { int n = I(R.Annahmen.GetProperty("alpentour_leute"), g.Gross ? "gross" : "klein"); for (; n >= 2; n--) if (Kosten(n, null) is var m && m <= geld) return (null, n, m); return null; }
        bool sauber = (g.Ziele & Foerderziel.SaubererStil) != 0 && (g.Ziele & Foerderziel.Hoehe) == 0; foreach (var a in sauber ? new[] { Expeditionsart.Alpinstil, Expeditionsart.Selbststaendig }.Where(Arten(v.Chef, b.Id).Contains) : Arten(v.Chef, b.Id)) if (Stelle(a, v.Chef, b.Id, ab, sauber ? 4 : 0) is { } p && Kosten(p.Kletterer, p) is var m && m <= geld) return (p, p.Kletterer, m); return null;
    }
    private static int I(System.Text.Json.JsonElement e, string n) => e.GetProperty(n).GetInt32();

    // ---- Reicht das Geld (P147)? -----------------------------------------------------------------------------------------------------------------------------------

    private void PlaneVerein(Vereinsstand v, Geldgeber g)
    {
        var b = P.Berg(v.Ziel); if (Vereinsplan(v, g, b, v.Route, K.Heute.AddYears(1), K.Geld.Geberkasse(g.Kennung)) is not { } x) { if (Vereinsplan(v, g, b, v.Route, K.Heute.AddYears(1), Hoechstens(g)) is null) v.Ziel = ""; return; } if (Freier(v.Chef, v.Ziel, x.Leute, K.Planung.Bergtage(b.Id, v.Route)) is not { } ab) return; Vormerken(v, ab, x.Plan?.Art);
    }
    private void Vormerken(Vereinsstand v, DateOnly ab, Expeditionsart? art) { v.Ab = ab.DayNumber; v.Art = art is { } a ? (int)a : -1; var los = ab.AddMonths(-Vorlauf(v.Chef, v.Ziel, ab)); Merke(los > K.Heute ? los : K.Heute.AddDays(1), "expeditionen/verein", 0, ab.DayNumber, v.Id); }
    /// <summary>So viele Monate vorher muss er Leute fragen und den Antrag stellen (P92).</summary>
    private int Vorlauf(int wer, string ziel, DateOnly ab) { var g = Genehmigung(wer, ziel, ab, 4); return Math.Max(R.LeuteMonate, g.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Vergeben ? g.VorlaufMonate + R.GenehmigungVorLeuten : 0); }
    /// <summary>Der nächste Termin in den nächsten drei Jahren, an dem das Wetter passt, das Land offen ist und der Platz frei.</summary>
    private DateOnly? Freier(int wer, string ziel, int leute, int tage, DateOnly? ab0 = null)
    {
        var gut = K.Zeit.GuteMonate(ziel); var ab = ab0 ?? K.Heute.AddMonths(R.LeuteMonate).AddDays(5); for (var ende = K.Heute.AddYears(R.BezahlbarJahre); ab < ende; ab = ab.AddDays(15)) { if (!gut.Contains(ab.AddDays((int)(tage * .7)).Month)) continue; var g = Genehmigung(wer, ziel, ab, leute); if (g.Stand is Genehmigungsstand.Gesperrt or Genehmigungsstand.Vergeben || g.Stand == Genehmigungsstand.Noetig && ab.AddMonths(-g.VorlaufMonate) < K.Heute || K.Zeit.Sicherheit(ziel, ab) == Unsicherheit.Krieg) continue; return ab; } return null;
    }

    // ---- Leute holen und los (P147) ----------------------------------------------------------------------------------------------------------------------------------

    private void EsGehtLos(string id, int abNr)
    {
        if (!_vereine.TryGetValue(id, out var v) || Geber(id) is not { } g || v.Ab != abNr) return; v.Ab = 0; if (v.Chef == 0 || v.Ziel.Length == 0 || v.Fahrt != 0) return; var ab = DateOnly.FromDayNumber(abNr); var b = P.Berg(v.Ziel); if (g.Art == Geberart.Staat) { StaatFaehrt(v, g, ab); return; }
        if (Vereinsplan(v, g, b, v.Route, ab, K.Geld.Geberkasse(g.Kennung)) is not { } x) return; bool hoch = b.Hoehe >= 7000; var land = K.Planung.Landsleute(g.Land).Where(w => K.Geld.VereinNimmt(g.Kennung, w, hoch)).ToArray(); if (Erkundet(v, g, b, x.Kosten, ab, land, true)) return; var f = StelleAuf(v.Chef, g, v.Ziel, v.Route, ab, x.Plan, x.Leute, land, true);
        // Bekommt er die Leute nicht zusammen, geht er kleiner (P243, P247)
        if (f is null && x.Plan is { } gross) foreach (var a in Kleiner.SkipWhile(a => a != gross.Art).Skip(1).Where(Arten(v.Chef, v.Ziel).Contains)) if (Stelle(a, v.Chef, v.Ziel, ab) is { } p && StelleAuf(v.Chef, g, v.Ziel, v.Route, ab, p, p.Kletterer, land, true) is { } da) { f = da; break; }
        if (f is not null) v.Fahrt = f.Nr; else if (++v.Versuche >= R.VereinVersuche) { v.Weg = v.Ziel; (v.Ziel, v.Versuche) = ("", 0); }
    }

    /// <summary>
    /// Kennt der Organisator den Weg nicht, schickt er zuerst eine kleine Gruppe auf einer bekannten Route hin, die sich die Linie ansieht (P231, BERICHT_WM_EXPEDITIONEN Frage 2). Gibt es dort keine bekannte Route, sehen sie sich die Linie von unten an. Kostet das mehr als halb so viel wie die Expedition, ist der erste Versuch die Erkundung.
    /// </summary>
    private bool Erkundet(Vereinsstand v, Geldgeber g, Bergblick b, double kosten, DateOnly ab, IEnumerable<int> wen, bool fragen)
    {
        string linie = v.Ziel + "|" + v.Route; if (!v.Neu || !b.Expedition || v.Erkundet == linie || K.Planung.KenntGenug(v.Chef, v.Ziel, v.Route)) return false; v.Erkundet = linie; string bekannt = Vereinsroute(b, false, 0); bool gibtEine = bekannt.Length > 0 && K.Fern.Routen(b.Id).Any(r => r.Id == bekannt && r.Bekannt); if (!gibtEine) bekannt = v.Route; if (Stelle(Expeditionsart.Selbststaendig, v.Chef, b.Id, ab, ErkundenZu) is not { } plan) return false;
        // Gibt es dort noch keine bekannte Route, gehen sie an der Linie selbst nachsehen, so weit es geht, und drehen um (P225, P231)
        int kurz = gibtEine ? 0 : K.Planung.NachsehenTage(b.Id), tage = gibtEine ? K.Planung.Bergtage(b.Id, bekannt) : kurz; double preis = K.Geld.Kosten(v.Chef, b.Id, Fahrtart.Expedition, plan.Kletterer, ab, tage, plan).Summe + K.Zeit.Reise(v.Chef, b.Id, ab).Kosten * plan.Kletterer; if (!P.Budget(kosten, preis, false).Erkunden || StelleAuf(v.Chef, g, b.Id, bekannt, ab, plan, plan.Kletterer, wen, fragen, "erkundung", kurz) is not { } f) return false; v.Fahrt = f.Nr; return true;
    }
    public bool IstErkundung(int fahrtNr) => _exp.TryGetValue(fahrtNr, out var x) && x.Marken.ContainsKey("erkundung");
    /// <summary>Zu viert, wie im Beispiel im Konzept (P231).</summary>
    private const int ErkundenZu = 4;

    /// <summary>
    /// Der Organisator holt die Leute zusammen, zuerst Freunde, dann die Besten. Kann er selbst so hoch, geht er mit und führt. Sonst führt am Berg der, der es am besten kann, und er sitzt im Basislager.
    /// </summary>
    /// <param name="g">Wer zahlt, nichts, wenn alle zusammenlegen.</param>
    private Fahrt? StelleAuf(int chef, Geldgeber? g, string ziel, string route, DateOnly ab, Aufstellung? plan, int soll, IEnumerable<int> wen, bool fragen, string marke = "", int nurTage = 0)
    {
        var b = P.Berg(ziel); int tage = nurTage > 0 ? nurTage : K.Planung.Bergtage(ziel, route); var reise = K.Zeit.Reise(chef, ziel, ab); var bis = ab.AddDays(reise.TageHin + tage + reise.TageZurueck); var art = b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour; bool frei = g is not null;
        var gut = K.Planung.GutGenugFuer(wen.Where(w => w != chef), ziel, route, ab, bis, 2, fragen && b.Expedition).ToArray(); var team = new List<int>(); bool selbst = K.Leute.KannKlettern(chef) && K.Bestand[chef].Art == Personenart.Kletterer && K.Fahrten.Frei(chef, ab, bis) && K.Leute.Koennen(chef, Faehigkeit.Hoehe) >= P.HoeheBraucht(b.Hoehe) - 1 && (K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route) is not { } weg || Math.Min(K.Leute.Koennen(chef, Faehigkeit.Fels) - weg.Fels, K.Leute.Koennen(chef, Faehigkeit.Eis) - weg.Eis) >= -2); if (selbst) team.Add(chef);
        bool spieler = false; var wechsel = new List<(int Wer, Fahrt Alt)>(); var fuerGeld = new List<int>(); var abgemacht = new Dictionary<int, Absprache>(); foreach (int w in gut.OrderByDescending(w => K.Beziehungen.Sympathie(chef, w) >= R.FreundAb))
        {
            if (team.Count >= soll) break; if (_exp.Values.Any(y => y.Unten.Any(u => u.Wer == w))) continue; if (w == K.Spieler && SelbstDran(w)) { spieler = true; if (!fragen) team.Add(w); continue; } if (fragen) { if (K.Beziehungen.Babypause(w) is { } p && p > ab) continue; if (!K.Fahrten.Frei(w, ab, bis)) { if (K.Planung.LiesseFallen(w, chef, ziel, route, ab, bis, soll) is not { } alt) continue; wechsel.Add((w, alt)); Melde(new Zugesagt(w, chef, ziel)); team.Add(w); continue; } var m = K.Planung.WasSagtEr(w, chef, ziel, route, ab, bis, frei ? 0 : -1); if (!m.Ja) { if (g is not null && m.Nein is Neingrund.KeineLust or Neingrund.ZuLeicht or Neingrund.ZuGefaehrlich) fuerGeld.Add(w); else Melde(new Abgesagt(w, chef, ziel, m.Nein)); continue; } Melde(new Zugesagt(w, chef, ziel)); } team.Add(w);
        }
        int braucht = plan is null ? 2 : Math.Min(plan.Gebraucht, b.Hoehe >= 7000 ? 4 : 3); 
        // Wer keinen Grund hat, kommt nur gegen Lohn. Fehlen sonst Leute, zahlt ihn der, dem die Expedition gehört (P233)
        foreach (int w in fuerGeld) if (g is not null && team.Count < braucht && K.Planung.VerlangtAlsPro(w, ziel, route, ab, bis) is { } will && will <= R.ProHoechstens && K.Planung.HaetteZeit(w, ab, bis) && K.Geld.Geberkasse(g.Kennung) >= K.Geld.Kosten(chef, ziel, art, braucht, ab, tage, plan).Summe + abgemacht.Values.Sum(a => a.Betrag) + will) { abgemacht[w] = new Absprache(Beitragsart.Pro, will); team.Add(w); Melde(new Zugesagt(w, chef, ziel)); } else Melde(new Abgesagt(w, chef, ziel, Neingrund.KeineLust));
        if (team.Count < braucht) return null; int leiter = selbst ? chef : team.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(); if (b.Expedition && !selbst && K.Leute.Koennen(leiter, Faehigkeit.Fuehrung) < P.NoetigeFuehrung(true, false, Wesen(leiter)) && K.Leute.Koennen(chef, Faehigkeit.Fuehrung) < P.NoetigeFuehrung(true, plan?.Art == Expeditionsart.Belagerung, Wesen(chef))) return null;
        foreach (var (w, alt) in wechsel) K.Planung.LaesstFallen(w, alt); if (K.Fahrten.Plane(new Fahrtplan(Kennung, art, ziel, route, leiter, team, ab, tage)) is not { Fahrt: { } f }) return null; var x = _exp[f.Nr] = new Expedition { Nr = f.Nr, Plan = plan ?? new Aufstellung(Expeditionsart.Alpinstil, team.Count, 2, 0, new int[4], 0), Geber = g?.Kennung ?? "", Organisator = chef }; if (marke.Length > 0) x.Marken[marke] = 1;
        if (g is not null)
        {
            // Der Verein zahlt alles, auch die Reisen. Reicht es nicht ganz, legen die Teilnehmer den Rest zusammen (P147)
            int kosten = abgemacht.Values.Sum(a => a.Betrag) + K.Geld.Kosten(leiter, ziel, art, team.Count, ab, tage, plan).Summe + team.Append(chef).Distinct().Where(w => g.Art != Geberart.Staat).Sum(w => K.Zeit.Reise(w, ziel, ab).Kosten), da = Math.Min(K.Geld.Geberkasse(g.Kennung), kosten); if (da >= kosten) x.Marken["frei"] = 1; K.Geld.GeberZahlt(g.Kennung, f.Nr, da);
        }
        Trage(f, x.Plan, abgemacht); if (b.Expedition) Beantrage(f.Nr); if (spieler && fragen && K.SpielerLebt && f.Leute.Count < soll + 1) LadeEin(f.Nr, K.Spieler); else if (!fragen && f.Leute.Contains(K.Spieler)) Sage(Text("staat_schickt", ("ziel", Berg(ziel)), ("monat", Monat(ab)), ("jahr", ab.Year), ("leute", f.Leute.Count)), 0); if (!fragen) StaatFragt(f); return f;
    }

    /// <summary>Einmal im Jahr eine kleine Expedition für drei bis fünf Leute unter 25, dazu der Beste, den er für den Berg bekommt (P156). Das Ziel richtet sich danach, was die Jungen können.</summary>
    private void Nachwuchs(Vereinsstand v, Geldgeber g)
    {
        var a = R.Annahmen.GetProperty("nachwuchs"); int von = a.GetProperty("leute")[0].GetInt32(), bis = a.GetProperty("leute")[1].GetInt32(), unter = I(a, "unter"); double hoehe = a.GetProperty("hoehe")[0].GetDouble(), unterM = a.GetProperty("hoehe")[1].GetDouble(); var land = K.Planung.Landsleute(g.Land); var jung = land.Where(w => K.Bestand.Alter(w) < unter && K.Bestand.Alter(w) >= 18 && K.Leute.KannKlettern(w)).ToArray(); if (jung.Length < von) return;
        int geld = K.Geld.Geberkasse(g.Kennung); foreach (var b in P.Berge.Where(b => b.Expedition && !b.Abenteuer && b.Hoehe >= hoehe && b.Hoehe < unterM && K.Fern.HatBlatt(b.Id) && b.Id != v.Weg).OrderBy(b => Fest("nachwuchs", b.Nr, new DateOnly(K.Heute.Year, 1, 1))).Take(60))
        {
            string route = Vereinsroute(b, false, 0); if (route.Length == 0 || !Erlaubt(v.Chef, b.Id)) continue; int tage = K.Planung.Bergtage(b.Id, route); if (Freier(v.Chef, b.Id, bis + 1, tage) is not { } ab || ab >= K.Heute.AddMonths(18)) continue; var ende = ab.AddDays(tage + 20); var gut = K.Planung.GutGenugFuer(jung, b.Id, route, ab, ende, 1).Take(bis * 2).ToArray(); if (gut.Length < von) continue;
            var plan = Stelle(Expeditionsart.Selbststaendig, v.Chef, b.Id, ab, bis + 1); if (plan is null || K.Geld.Kosten(v.Chef, b.Id, Fahrtart.Expedition, plan.Kletterer, ab, tage, plan).Summe + K.Zeit.Reise(v.Chef, b.Id, ab).Kosten * plan.Kletterer > geld) continue;
            var bester = K.Planung.GutGenugFuer(land.Except(jung), b.Id, route, ab, ende, 0).Take(8).Where(w => w == K.Spieler || K.Planung.WasSagtEr(w, v.Chef, b.Id, route, ab, ende, 0).Ja).Take(1); (v.Ziel, v.Route, v.Neu, v.Versuche) = (b.Id, route, false, 0); if (StelleAuf(v.Chef, g, b.Id, route, ab, plan, bis + 1, bester.Concat(gut), true, "nachwuchs") is { } f) v.Fahrt = f.Nr; else v.Ziel = ""; return;
        }
    }
}
