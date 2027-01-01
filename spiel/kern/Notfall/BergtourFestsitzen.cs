using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Entscheiden;

// Festsitzen (RETTUNG Punkt 2) und was einer selbst tun kann, der Hilfe braucht (Punkt 4). Es gilt für alle gleich, mit und ohne Seil. Der Spieler wird gefragt, alle anderen entscheiden mit denselben Zahlen.
public sealed partial class Bergtour
{
    /// <summary>
    /// So viele Stunden können sie hier noch stehen. null heißt, so lange sie wollen: Sie hängen im Seil oder haben Platz zum Sitzen.
    /// ANNAHME: Ohne Seil steht man auf einem Absatz, in Firn oder bis 50 Grad wie auf einem Band, sonst an kleinen Griffen. Flacher als 35 Grad kann man sitzen.
    /// </summary>
    private double? Stehzeit(Berggruppe g)
    {
        if (g.Stelle >= g.Weg.Stellen.Count) return null; int f = g.Feld; if (_g.Steil[f] < SitzenBisGrad || _g.Steil[f] < 60 && _g.Lager[f] >= 1) return null; bool amFels = g.Weg.Stellen[g.Stelle].Klettern || g.Stelle > 0 && g.Weg.Stellen[g.Stelle - 1].Klettern;
        if (!amFels || Ausstattung.Beste(g.Lebende.Select(l => l.Geher).ToArray(), Teil.Seil) is not null) return null;
        bool band = g.Stelle > 0 && g.Weg.Stellen[g.Stelle - 1].Ort >= 0 || _g.Steil[f] <= Rettung!.Regeln.BandBisGrad || _u.Rechnung.IstFirn(f); double h = double.MaxValue;
        foreach (var l in g.Lebende) h = Math.Min(h, Rettung!.Regeln.StehtStunden(band, l.Koerper.Koennen(Faehigkeit.Kraft), l.Koerper.Koennen(Faehigkeit.Nerven), l.Koerper.Energie)); return h == double.MaxValue ? null : h;
    }
    private const double SitzenBisGrad = 35;

    /// <summary>Wann frühestens jemand bei ihnen sein kann, so wie sie es selbst abschätzen. null, wenn niemand davon weiß.</summary>
    private DateTime? HilfeKommtUm(Berggruppe g, Notlage n)
    {
        DateTime? um = null; void Auch(DateTime? t) { if (t is { } x && (um is null || x < um)) um = x; } if (n.HubschrauberAb is { } h && KannHolen(g.Feld)) Auch(h); Auch(n.TruppOben); if (n.AmFussAb is { } f && Rettung!.Dienst.SteigtHoch) Auch(f.AddHours(2)); foreach (var k in n.Kommen) Auch(k.Da); return um;
    }

    /// <summary>
    /// Können sie nicht mehr lange stehen, müssen sie es wagen, solange die Kraft noch reicht. Gibt es niemanden, der rechtzeitig kommt, warten und rufen sie ein Viertel der Zeit. ANNAHME. Falsch, wenn nichts zu tun war.
    /// </summary>
    private bool HaeltSich(Berggruppe g, Notlage n)
    {
        if (n.StehtBis is not { } bis) return false; if (n.Retter > 0 || Stehzeit(g) is null) { n.StehtBis = null; return false; }
        if (g.Jetzt >= bis) { Faellt(g, n); return true; }
        if (!n.Schwach && g.Jetzt >= n.StandAb!.Value.AddHours((bis - n.StandAb.Value).TotalHours * .6)) { n.Schwach = true; Melde(g, "berg.haelt_kaum_noch", new[] { (g.Lebende.FirstOrDefault(l => l.Spieler) ?? g.Lebende.First()).Nummer }).Mit(("minuten", n.StehtBis is { } steht ? Math.Max(1, (int)(steht - g.Jetzt).TotalMinutes) : null), ("boden", Boden(g.Feld))); }
        if (n.Wagt is null && !Gefragt(g, n) && Entscheidet(g) && (HilfeKommtUm(g, n) is { } da ? da >= bis : g.Jetzt >= n.StandAb!.Value.AddHours((bis - n.StandAb.Value).TotalHours / 4))) Wage(g, n, null); return false;
    }
    /// <summary>Kann dort noch jemand etwas entscheiden? Wer kaum mehr ansprechbar ist, wagt von selbst keinen Abstieg (FIX-14, Punkt 21).</summary>
    private static bool Entscheidet(Berggruppe g) => g.Lebende.Any(l => l.Koerper.EntscheidetMit);
    private void Wage(Berggruppe g, Notlage n, bool? hinauf) { n.Wagt = hinauf is null ? 2 : hinauf.Value ? 1 : 0; n.Probiert = true; n.Stelle = g.Stelle; n.Entschieden = false; g.OhneFortschritt = 0; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; foreach (var s in g.Seile) s.Fehlversuche = 0; }

    /// <summary>Die Kraft ist zu Ende. Was dann geschieht, rechnet dieselbe Regel wie bei jedem Sturz ohne Seil. Wer sich noch einmal fängt, steht danach nur noch kurz.</summary>
    private void Faellt(Berggruppe g, Notlage n)
    {
        var leute = g.Lebende.ToArray(); var st = g.Naechste; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var danach = new List<Action>(); double boden = g.Seile.FirstOrDefault()?.Lauf.UeberBoden ?? 1000;
        var e = _u.KannNichtMehr(leute.Select(l => l.Geher).ToArray(), st, g.Feld, boden, tag, uhr, _w); Trage(g, leute, e.Stuecke, danach); Vor(g, .02); foreach (var d in danach) d(); n.StehtBis = g.Jetzt.AddMinutes(5); if (g.Lebende.Any() && g.Not is { } x && ReferenceEquals(x, n) && n.Tat is not null) n.Wieder = g.Jetzt;
    }

    // ---- Der Spieler braucht selbst Hilfe ----------------------------------------------------------------------------------------------------------------

    /// <summary>Entscheidet hier der Spieler? Er sitzt mit den anderen fest, oder er ist der, dem etwas passiert ist, und niemand bei ihm kann helfen.</summary>
    private bool Gefragt(Berggruppe g, Notlage n) => Spielweise != Spielweise.Ueberspringen && g.Lebende.Any(l => l.Spieler && l.Koerper.EntscheidetMit) && (n.Art == Notart.SitzenFest || Helfer(g, n).Count == 0);

    /// <summary>Kann er sich allein hinunterschleppen? Nur wer noch irgendwie auf die Beine kommt.</summary>
    private bool KannSichSchleppen(Berggruppe g, Notlage n) => n.Art is Notart.Liegt or Notart.Haengt && Helfer(g, n).Count == 0 && g.Lebende.All(l => l.Koerper.EntscheidetMit && l.Koerper.Gehen.Kann != Kann.GehtNicht && !l.Hilflos && l.Koerper.Energie > 10) && Hinunter(g, g.Lebende.ToList(), true, false).Geht;

    /// <summary>Die Fragen an den, der Hilfe braucht: Zeichen geben, Schutz suchen, es wagen oder sich selbst hinunterschleppen.</summary>
    private bool FrageOpfer(Berggruppe g, Notlage n, Mitglied opfer)
    {
        var ich = g.Lebende.First(l => l.Spieler); var p = ich.Jetzt(g.Jetzt); V.Vergiss(); var m = new List<Notwahl>(); double grenze = E.GrenzeRettung(p, Entscheiden.Naehe.Eng, ich.Ziel, HilfeAussicht.Gut); var leute = g.Lebende.ToList(); double h = Opferschritt(g, n); var bleibt = V.Bleiben(leute, g.Feld, g.Jetzt, Math.Min(24, h)); int i0 = leute.IndexOf(ich);
        double Bleibt() => E.Gefahr(p, new Moeglichkeit(Was.Biwak) { ZumZiel = false, Chance = bleibt[i0], Wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)), VorratKnapp = ich.Rationen < 1 }); m.Add(new(Nothandlung.Signale, Bleibt(), grenze, h, 0)); if (n.StehtBis is null) m.Add(new(Nothandlung.Schutz, Bleibt(), grenze, h, 0));
        if (n.Art == Notart.SitzenFest)
        {
            foreach (bool hinauf in new[] { true, false })
            {
                if (hinauf && g.Abwaerts) continue; var (weg, ab) = hinauf ? (g.Weg, g.Stelle) : Hinab(g); if (ab >= weg.Stellen.Count) continue; var x = V.Stueck(leute.Count <= 3 ? leute : leute.Take(2).ToArray(), weg, ab, Technik.Ueblich, g.Jetzt, !hinauf || g.Abwaerts, g.Zelt); if (x is null) continue; int wo = Math.Min(i0, x.Schlimm.Length - 1);
                m.Add(new(hinauf ? Nothandlung.Riskieren : Nothandlung.Zurueck, E.Gefahr(p, new Moeglichkeit(hinauf ? Was.Weiter : Was.Umkehren) { ZumZiel = hinauf, Chance = x.Schlimm[wo], Summe = x.Summe[wo], Wetter = x.Wetter, Rueckweg = Math.Min(9, ich.Koerper.Energie / Math.Max(.01, x.Energie[wo])) }), grenze, x.Stunden, 0));
            }
        }
        else if (KannSichSchleppen(g, n)) { var hin = Hinunter(g, leute, true, false); m.Add(new(Nothandlung.Zurueck, Bleibt(), grenze, hin.Stunden, 0)); }
        // Sein Kletterer riefe um Hilfe, solange jemand kommen könnte. Sonst nähme er, was am wenigsten gefährlich ist
        bool Hoffnung() => n.Gemeldet is not null || Rettung!.Dienst.Stufe != Rettungsstufe.Niemand || Rettung.Andere.Count > 0; int rat = n.StehtBis is { } bis && !(HilfeKommtUm(g, n) < bis) && m.FindIndex(x => x.Was is Nothandlung.Riskieren or Nothandlung.Zurueck) >= 0 || !Hoffnung() && m.Any(x => x.Was is Nothandlung.Riskieren or Nothandlung.Zurueck) ? m.IndexOf(m.Where(x => x.Was is Nothandlung.Riskieren or Nothandlung.Zurueck).MinBy(x => x.Gefahr)) : n.Tat == Nothandlung.Signale && m.Any(x => x.Was == Nothandlung.Schutz) || V.Lage(g.Feld, g.Jetzt) is { Dunkel: true } or { Schlimm: true } && m.Any(x => x.Was == Nothandlung.Schutz) ? 1 : 0;
        var aussicht = n.Gemeldet is null && Rettung!.Dienst.Stufe == Rettungsstufe.Niemand && Rettung.Andere.Count == 0 ? HilfeAussicht.Keine : Entscheidung.Aussicht(Haelt(g, n, opfer, g.Lebende) * 24, HilfeKommtUm(g, n) is { } um ? Math.Max(.1, (um - g.Jetzt).TotalHours) : 24);
        _notOffen = (g, m); Notfrage = new Notfallfrage(g, ich, opfer, aussicht, m, rat); n.Entschieden = false; return true;
    }
    /// <summary>So lange dauert es, bis er wieder gefragt wird: am Stand ohne Seil nur ein Viertel der Zeit, die er noch stehen kann, sonst bis zum nächsten Morgen oder Abend.</summary>
    private double Opferschritt(Berggruppe g, Notlage n)
    {
        if (n.StehtBis is { } bis) return Math.Clamp((bis - g.Jetzt).TotalHours / 2, 1 / 30.0, 2); var (hell, dunkel) = V.Hell(g.Jetzt); return Math.Clamp(((g.Jetzt < hell ? hell : g.Jetzt < dunkel ? dunkel : Morgen(g)) - g.Jetzt).TotalHours, 1, 12);
    }

    /// <summary>Ein Schritt für den, der selbst Hilfe braucht. Falsch, wenn hier jemand anderes entscheidet oder er es jetzt wagt.</summary>
    private bool OpferSchritt(Berggruppe g, Notlage n, Mitglied opfer)
    {
        if (!Gefragt(g, n)) return false; var wahl = n.Wahl; n.Wahl = null;
        if (wahl is null && (n.Tat is null || g.Jetzt >= n.Wieder)) return FrageOpfer(g, n, opfer);
        if (wahl is Nothandlung.Riskieren or Nothandlung.Zurueck && n.Art == Notart.SitzenFest) { n.Tat = null; Wage(g, n, wahl == Nothandlung.Riskieren); return false; }
        if (wahl == Nothandlung.Zurueck) { n.Tat = null; n.Selbst = true; n.Unterwegs = true; n.BisStelle = int.MaxValue; if (!g.Abwaerts) KehreUm(g, "unfall"); Melde(g, "berg.schleppt_sich", new[] { opfer.Nummer }).Mit(Not(g, n, opfer)); return true; }
        if (wahl is { } w) { n.Tat = w; n.Wieder = g.Jetzt.AddHours(Opferschritt(g, n)); }
        double h = Math.Min(WarteStunden(g, n), Math.Max(1 / 60.0, (n.Wieder - g.Jetzt).TotalHours)); Ruhe(g, h, n.Tat != Nothandlung.Signale && n.StehtBis is null); return true;
    }

    /// <summary>
    /// Macht sich dort jemand bemerkbar, mit Rufen und Zeichen (RETTUNG Punkt 1)? Der Spieler entscheidet es für sich, sonst tut es, wer bei Bewusstsein ist.
    /// </summary>
    internal static bool GibtZeichen(Berggruppe g) => g.Not is { } n && (n.Tat is { } t ? t == Nothandlung.Signale : g.Lebende.Any(l => l.Koerper.EntscheidetMit));
}
