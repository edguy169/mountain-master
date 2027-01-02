namespace MountainMaster.Kern.Karriere.Geld;

// Stiftungen (P252) und die Reihenfolge, in der ein Leiter Geld auftreibt (P251)
public sealed partial class Geldthema
{
    private void VerbindeStiftung()
    {
        Faellig("geld/stiftung", _ => { Entscheiden(); MerkeTermin(); });
        Faellig("geld/auftreiben", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f && _kassen.TryGetValue(f.Nr, out var k)) TreibeAuf(f, k); });
    }

    private DateOnly Termin(DateOnly ab)
    {
        foreach (int j in new[] { ab.Year, ab.Year + 1 })
            foreach (var t in new[] { new DateOnly(j, 1, 31), new DateOnly(j, 9, 30) }) if (t > ab) return t;
        throw new InvalidOperationException();
    }
    private void MerkeTermin() => Merke(Termin(K.Heute), "geld/stiftung");

    /// <summary>Der Leiter sieht ein paar Tage nach der Planung, ob das Geld reicht. Der Spieler kümmert sich selbst.</summary>
    partial void PlaneGeld(Fahrt f)
    {
        if (f.Art is Fahrtart.Klettergarten or Fahrtart.Abenteuer || K.Expeditionen.Firmenfahrt(f.Nr)) return;
        var tag = K.Heute.AddDays(Werte.GetProperty("auftreiben_nach_tagen").GetInt32());
        if (tag < Frist(f)) Merke(tag, "geld/auftreiben", 0, f.Nr);
    }

    /// <summary>So viel fehlt der ganzen Gruppe noch, ohne dass jemand Kredit aufnimmt.</summary>
    private int Luecke(Fahrt f, Fahrtkasse k)
    {
        FuelleVertraege(f, k);
        var teile = Teile(f, k);
        int m = 0;
        foreach (int w in f.Leute)
        {
            if (ImKader(w) || k.Gezahlt.ContainsKey(w)) continue;
            m += Math.Max(0, teile[w] + (Umsonst(k, w) ? 0 : K.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten) + _geld[w].Frei.Where(x => x.Fahrt == f.Nr).Sum(x => x.Verlust) - k.NurFuer(w) - Math.Max(0, Konto(w)));
        }
        return m;
    }

    /// <summary>Die Reihenfolge aus P251: erst was da ist, dann eine Stiftung, dann die Geschichte verkaufen. Gäste sucht Thema 5, den Rest und den Kredit rechnet der Tag, an dem das Geld da sein muss.</summary>
    private void TreibeAuf(Fahrt f, Fahrtkasse k)
    {
        if (IstSpieler(f.Leiter) && f.Art == Fahrtart.Expedition) { VerlagFragtSpieler(f, k); Gaeste(f, k); }
        if (IstSpieler(f.Leiter) || ImKader(f.Leiter) || _geld.Finde(f.Leiter) is null || k.Bezahlt || SchonBezahlt(f, k)) return;
        int fehlt = Luecke(f, k);
        if (fehlt <= 0 || k.Antrag.Length > 0) return;
        if (f.Art == Fahrtart.Expedition && !k.Topf.Any(z => z.Geber.StartsWith("stiftung", StringComparison.Ordinal)))
        {
            // Er fragt die, die am besten passt, zuerst die aus seinem eigenen Land
            string land = Land(f.Leiter);
            foreach (var g in R.Geber.Where(g => g.Art == "stiftung").OrderBy(g => g.Land == land ? 0 : 1)) if (StelleAntrag(f.Nr, g.Id) == Stiftungsnein.Keins) return;
        }
        VerkaufeGeschichte(f, k, fehlt); Gaeste(f, k);
    }

    // ---- Anträge ---------------------------------------------------------------------------------------------------------------------------

    public Stiftungsnein WasSagtDieStiftung(string kennung, int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f || !_kassen.TryGetValue(fahrtNr, out var k) || k.Bezahlt || Termin(K.Heute) >= Frist(f)) return Stiftungsnein.ZuSpaet;
        if (k.Antrag.Length > 0 || k.Gefragt.Length > 0 && k.Gefragt != kennung || k.Topf.Any(z => z.Geber.StartsWith("stiftung", StringComparison.Ordinal))) return Stiftungsnein.SchonGefragt;
        return Pruefe(R.Gib(kennung), f, k);
    }

    private Stiftungsnein Pruefe(Geberangabe s, Fahrt f, Fahrtkasse k)
    {
        if (s.Art != "stiftung" || !s.Gibt(K.Heute.Year)) return Stiftungsnein.PasstNicht;
        // Ohne Route ist der Plan nicht fertig (P252), das gilt für jeden
        if (f.Route.Length == 0) return Stiftungsnein.PlanNichtFertig;
        if (!f.Leute.Any(w => Land(w) == s.Land)) return Stiftungsnein.NiemandAusDemLand;
        if ((Treffer(f.Ziel, f.Route, f.Leute, f.Abreise.Year, !K.Ruhm.SchonGeschafft(f.Ziel), false) & s.ZieleIm(K.Heute.Year)) == 0) return Stiftungsnein.PasstNicht;
        if (k.Topf.Any(z => _geberkasse.ContainsKey(z.Geber))) return Stiftungsnein.SchonBezahlt;
        if (f.Leute.Min(w => Schritte(w, f.Ziel, f.Route)) >= R.ZuWeitAb) return Stiftungsnein.ZuWeitWeg;
        int jahre = K.Regeln.Daten["geld_auftreiben"].GetProperty("stiftungen").GetProperty("nein").GetProperty("abgesagt_ohne_grund_in_jahren").GetInt32();
        return _geld.Finde(f.Leiter)?.AbgesagtAm is { } a && a.AddYears(jahre) > K.Heute ? Stiftungsnein.AbgesagtOhneGrund : Stiftungsnein.Keins;
    }

    /// <summary>
    /// Was sie dem Team zutraut: Sie kennt nur die Chronik, die Höhe und den leichtesten bekannten Weg.
    /// ANNAHME: Wie hoch jemand vor seiner Zeit in dieser Welt schon war, steht nirgends. Es gilt ein Gipfel von 4.000 m, mit Ansehen ab 100 der Mont Blanc. Wie schwer er geklettert ist, sagt Thema 2, sonst eine Stufe unter seinem Können.
    /// </summary>
    private int Schritte(int wer, string ziel, string route)
    {
        var g = _geld[wer];
        var h = Werte.GetProperty("vorgeschichte_hoehe");
        int kann = g.WarSchwer > 0 ? g.WarSchwer : Math.Max(1, (int)Math.Max(K.Leute.Koennen(wer, Faehigkeit.Fels), K.Leute.Koennen(wer, Faehigkeit.Eis)) - 1);
        double hoch = Math.Max(g.WarHoch, h[K.Ruhm.Ansehen(wer) >= 100 ? 1 : 0].GetInt32()), berg = K.Regeln.Berge[ziel].Hoehe;
        var (fels, eis) = Schwerste(ziel, "");
        bool niemand = !K.Ruhm.SchonGeschafft(ziel) || route.Length > 0 && K.Fern.Routen(ziel).Any(r => r.Id == route && !r.Bekannt);
        return R.Schritte(kann, hoch, Math.Max(fels, eis), berg, hoch < 6000 && berg >= 6000, niemand);
    }

    public Stiftungsnein StelleAntrag(int fahrtNr, string kennung)
    {
        var nein = WasSagtDieStiftung(kennung, fahrtNr);
        if (nein == Stiftungsnein.Keins) _kassen[fahrtNr].Antrag = _kassen[fahrtNr].Gefragt = kennung;
        return nein;
    }

    /// <summary>Am 31. Januar und 30. September verteilt jede Stiftung ihr halbes Budget. Reicht es selbst mit dem kleinsten Anteil nicht, geht es nach dem Ansehen des Leiters.</summary>
    private void Entscheiden()
    {
        foreach (var s in R.Geber)
        {
            if (s.Art != "stiftung") continue;
            var ja = new List<(Fahrt F, Fahrtkasse K, double Kosten)>();
            foreach (var k in _kassen.Values.Where(k => k.Antrag == s.Id).ToArray())
            {
                k.Antrag = "";
                if (K.Fahrten.Finde(k.Nr) is not { Stand: Fahrtstand.Geplant } f || k.Bezahlt) continue;
                // Land und Alter der Leute prüft sie noch einmal
                if (Pruefe(s, f, k) is var n && n != Stiftungsnein.Keins) { Melde(new StiftungEntschieden(f.Nr, s.Id, 0, n)); TreibeAufDanach(f, k); continue; }
                ja.Add((f, k, Kosten(f, k).Summe + f.Leute.Sum(w => K.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten)));
            }
            double alle = ja.Sum(x => x.Kosten), rest = R.Stiftungsbudget;
            foreach (var (f, k, kosten) in ja.OrderByDescending(x => K.Ruhm.Ansehen(x.F.Leiter)).ThenBy(x => x.F.Nr))
            {
                int m = Math.Min(R.Zuschuss(kosten, alle), (int)rest);
                rest -= m;
                if (m > 0) k.Topf.Add(new Zuschuss { Geber = s.Id, Betrag = m, Rest = m });
                Melde(new StiftungEntschieden(f.Nr, s.Id, m, Stiftungsnein.Keins));
                if (m > 0) Melde(new VertragGeschlossen(f.Leiter, Geberart.Stiftung, s.Name, m, f.Nr));
                TreibeAufDanach(f, k);
            }
        }
    }

    /// <summary>Reicht es nach der Stiftung immer noch nicht, verkauft der Leiter die Geschichte.</summary>
    private void TreibeAufDanach(Fahrt f, Fahrtkasse k) { if (!IstSpieler(f.Leiter) && _geld.Finde(f.Leiter) is not null && Luecke(f, k) is > 0 and var fehlt) { VerkaufeGeschichte(f, k, fehlt); Gaeste(f, k); } }
    /// <summary>Reicht es dann immer noch nicht, sucht Thema 5 höchstens zwei Gäste, die mitzahlen (P149, P251).</summary>
    private void Gaeste(Fahrt f, Fahrtkasse k) { if (f.Art == Fahrtart.Expedition && f.Stand == Fahrtstand.Geplant && Luecke(f, k) is > 0 and var fehlt) K.Expeditionen.SuchtGaeste(f.Nr, fehlt); }

    /// <summary>
    /// Womit ein Leiter beim Planen über das eigene Geld hinaus rechnet (P251). ANNAHME: von einer passenden Stiftung den kleinsten Anteil, dazu das beste Angebot für die Geschichte. Kommt es anders, fehlt das Geld am Stichtag.
    /// </summary>
    private double Hoffnung(int wer, string ziel, double kosten, int leute, DateOnly abreise)
    {
        double m = 0;
        var t = Treffer(ziel, "", Enumerable.Repeat(wer, Math.Max(1, leute)).ToArray(), abreise.Year, !K.Ruhm.SchonGeschafft(ziel), false);
        string land = Land(wer);
        if (R.Geber.Any(g => g.Art == "stiftung" && g.Land == land && (g.ZieleIm(abreise.Year) & t) != 0) && Schritte(wer, ziel, "") < R.ZuWeitAb) m += Math.Min(kosten * Werte.GetProperty("stiftung_hoffnung").GetDouble(), 5000);
        if (Unterschreibt(wer, true)) m += Enum.GetValues<Medium>().Max(x => Angebot(wer, ziel, "", false, abreise.Year, x)?.Vorschuss ?? 0);
        return m;
    }
}
