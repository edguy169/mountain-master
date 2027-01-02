using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern;

/// <summary>Den Berg kennenlernen, bevor man hinaufgeht (P104, P168, P171, P221): Fernglas, zuschauen, Erkundungstour und weitererzählen. Und ein kleineres Ziel, wenn die Zeit für das große nicht reicht (P342).</summary>
public sealed partial class Spielkern
{
    /// <summary>
    /// Die besten Plätze, um sich das anzusehen, was ihm an dieser Linie noch unbekannt ist, höchstens drei Tage hin und zurück.
    /// Ein Vorschlag ändert nichts an dem, was er weiß, sonst wäre der Spielstand davon abhängig, welche Seiten gezeigt wurden. Altern tut sein Wissen erst, wenn er wirklich schaut.
    /// </summary>
    public IReadOnlyList<Aussichtsplatz> Aussicht(Mitglied wer, Linie linie, int start, DateOnly tag) =>
        wer.Karte is not { } k || linie.Unbekannte(k) == 0 ? Array.Empty<Aussichtsplatz>() : Linienplaner.WoErkunden(linie, k, Plankopf.Von(wer), start).Where(a => a.Feld != start && a.Tage <= Linienplaner.Regeln.ErkundenTage).ToArray();

    /// <summary>
    /// Eine Erkundungstour zu zweit, Feld für Feld wie jede andere Tour: zum Aussichtsplatz, dort einen Tag mit dem Fernglas schauen und zurück. null, wenn er auf seiner Karte keinen Weg dorthin weiß.
    /// </summary>
    public Bergtour? BeginneErkundung(IReadOnlyList<Mitglied> leute, Aussichtsplatz platz, int start, DateTime los)
    {
        var chef = leute[0]; if (leute.Count == 0 || chef.Karte is null || WegDorthin(chef, start, platz.Feld, DateOnly.FromDateTime(los)) is not { } f) return null; var regeln = Unterwegs.Regeln;
        var auf = Weg.Ueber(Gelaende!, f, regeln, Welt!.Jahr.Steht, "erkundung"); var ab = Weg.Ueber(Gelaende!, f.Reverse().ToArray(), regeln, Welt.Jahr.Steht, "erkundung");
        var t = NeueTour(new Tourverlauf { Gegend = Welt.Gelaende.Ordner, Beginn = DateOnly.FromDateTime(los), BeginnUhr = los.TimeOfDay.TotalHours, Ausgangspunkt = start }); var g = new Berggruppe { Auf = auf, Ab = ab, Beginn = los, Zelt = true, SchautOben = true }; g.Leute.AddRange(leute); t.Beginne(g); return t;
    }
    private int[]? WegDorthin(Mitglied wer, int start, int ziel, DateOnly tag)
    {
        var bild = Linienplaner.Bild.Lies(wer.Karte!, Plankopf.Von(wer), Wetter.TagNr(tag)); return bild.SucheAlle(start, new[] { ziel }, new Bergbild.Suchart { Darf = f => bild.Drueber(f) <= 0 })[0] is { Length: > 1 } w ? w : null;
    }

    /// <summary>
    /// Eine Gruppe ohne den Spieler steht am Ausgangspunkt. Ist ihr mehr vom Weg unbekannt, als der hinnimmt, der ihn am besten kennt (P168), schaut sie einen Tag mit dem Fernglas, und reicht das nicht, geht sie erst zum besten Aussichtsplatz.
    /// ANNAHME: Die Erkundung der anderen kostet Tage, wird aber nicht Feld für Feld gerechnet, denn es sind nur leichte Wege.
    /// </summary>
    private void SchautErst(Bergtour t, Berggruppe g)
    {
        if (g.Auftrag || g.SchautOben || g.Leute.Any(l => l.Spieler) || g.Lebende.Where(l => l.Karte is not null).MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung)) is not { } chef) return; var felder = g.Auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).Distinct().ToArray();
        bool Genug() => felder.Count(chef.Karte!.Grau) <= Welt!.Regeln.GrauHoechstens(chef.Blick) * felder.Length; if (felder.Length < 2 || Genug()) return;
        for (int i = 0; i < 3 && t.Spaehe(g).Klar == 0; i++) { } Teile(g, chef); if (Genug() || !g.Lebende.Any()) return;
        var linie = g.Auf.Route is { } r ? Linie.Aus(r) : Linie.Neu(Gelaende!, "linie|erkunden", Linienart.Gezeichnet, g.Auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray()); var tag = DateOnly.FromDateTime(g.Jetzt); if (Aussicht(chef, linie, g.Feld, tag).FirstOrDefault() is not { } platz) return;
        t.WarteUnten(g, platz.Tage); var dort = tag.AddDays(platz.Tage / 2); if (g.Lebende.Contains(chef)) Welt!.Lernen.Fernglas(chef.Karte!, chef.Blick, platz.Feld, Wetter.TagNr(dort), Welt.Wetter.FreieSicht(Welt.Zone, Gelaende!.Z[platz.Feld], dort, 12)); Teile(g, chef);
    }
    /// <summary>In der Gruppe erklärt der, der etwas weiß, es den anderen (P168).</summary>
    private static void Teile(Berggruppe g, Mitglied chef) { foreach (var l in g.Lebende) if (l != chef && l.Karte is { } k && chef.Karte is { } c) { c.ErzaehltVon(k); k.ErzaehltVon(c); } }

    /// <summary>
    /// Einer erzählt einem anderen, was er über diesen Berg weiß, je nachdem, wie gern er ihn hat und ob er dort selbst etwas vorhat (P238). Alles kommt eine Stufe unsicherer an.
    /// </summary>
    /// <returns>Wie viel er sagt.</returns>
    public Erzaehlt Erzaehle(Mitglied wer, Mitglied wem, DateTime wann, bool hatDortSelbstEtwasVor = false, bool imTausch = false)
    {
        if (wer.Karte is not { } k || wem.Karte is not { } z || ReferenceEquals(k, z) || !ReferenceEquals(k.Berg, z.Berg)) return Erzaehlt.Nichts; var p = wer.Jetzt(wann); var viel = Erzaehlregeln.WasErSagt(p, p.Sympathie(wem.Jetzt(wann)), hatDortSelbstEtwasVor, imTausch);
        // ANNAHME: Lebensgefährlich nennt er, was er selbst für eine große Gefahr hält
        Func<int, bool> toedlich = _ => false; if (viel is not (Erzaehlt.Alles or Erzaehlt.Nichts)) { var bild = Linienplaner.Bild.Lies(k, Plankopf.Von(wer), Wetter.TagNr(DateOnly.FromDateTime(wann))); toedlich = f => bild.Gefahr[f] >= Linienplaner.Regeln.GefahrGrossAb; }
        Erzaehlregeln.Weitererzaehlen(z, k, viel, toedlich, wem.Vertraut?.Invoke(wer.Nummer)); return viel;
    }

    // ---- Ein kleineres Ziel (P171, P183, P185, P342) -----------------------------------------------------------------------------------------------

    /// <summary>Haben sie für diesen höheren Berg auch eine Genehmigung? Das weiß das Leben zuhause. Ohne Antwort gehen nur die kleinen Berge, die bei jeder Genehmigung dabei sind.</summary>
    public Func<Bergort, bool>? DarfAuch { get; set; }

    /// <summary>
    /// Der Gipfel geht sich nicht mehr aus. Gesucht wird ein anderer Gipfel, der vom Basislager aus auf Wegen, die der Leiter sich zutraut, in den Tagen geht, die noch da sind, der höchste zuerst.
    /// Mindestens zwei müssen wollen und noch genug Kraft haben (Obergrenze ab 70).
    /// </summary>
    private Zweitesziel? SucheKleineresZiel(Expedition x)
    {
        if (x.Chef.M.Karte is not { } karte || Gelaende is not { } g || _expeditionslinie is not { } alt) return null; var chef = x.Jetzt(x.Chef); int tag = Wetter.TagNr(x.Heute), start = alt.Start; double oben = g.Z[alt.Ziel], unten = g.Z[start];
        var mit = x.Da.Where(l => !l.Hochtraeger && !l.BleibtUnten && l.M.Koerper.Obergrenze >= ZweitesZielKraft && Koerperregeln.Schlimmste(l.M.Koerper) < Stufe.Mittel).ToArray(); if (mit.Length < 2) return null;
        var klein = Daten!["genehmigungen"].GetProperty("kleine_berge"); double bisM = klein.GetProperty("hoechstens_m").GetDouble(), bisStunden = klein.GetProperty("hoechstens_stunden_vom_basislager").GetDouble();
        var gipfel = g.OrteInDerNaehe(g.X[start], g.Y[start], 15000).Select(i => g.Orte[i]).Where(o => o.Art == "gipfel" && o.Feld >= 0 && o.Feld != alt.Ziel && g.Z[o.Feld] < oben && g.Z[o.Feld] > unten && (g.Z[o.Feld] <= bisM || DarfAuch?.Invoke(o) == true)).OrderByDescending(o => g.Z[o.Feld]).ToArray(); if (gipfel.Length == 0) return null;
        var kopf = Plankopf.Von(x.Chef.M); var bild = Linienplaner.Bild.Lies(karte, kopf, tag); var wege = bild.SucheAlle(start, gipfel.Select(o => o.Feld).ToArray(), new Bergbild.Suchart { Darf = f => bild.Drueber(f) <= 0 && bild.Gefahr[f] < Linienplaner.Regeln.GefahrGrossAb, HoechstensKosten = x.TageUebrig * Linienplaner.Regeln.StundenAmTag * 4 });
        var moeglich = new List<Anderesziel>();
        for (int i = 0; i < gipfel.Length; i++)
        {
            if (wege[i] is not { Length: > 1 } w) continue; double std = bild.Stunden(w, Welt!.Jahr.Jahr); if (g.Z[gipfel[i].Feld] <= bisM && std > bisStunden && DarfAuch?.Invoke(gipfel[i]) != true) continue; bool erst = (double)w.Count(f => bild.Grau[f]) / w.Length > Welt.Regeln.GrauHoechstens(kopf.Blick);      // zu viel unbekannt: erst erkunden, das kostet drei Tage mehr (P171)
            moeglich.Add(new Anderesziel(i, Zielgewicht.Normal, Math.Ceiling(2 * std / Linienplaner.Regeln.StundenAmTag) + (erst ? Linienplaner.Regeln.ErkundenTage : 0), 0, true, 0, Zielschritt.EigenesInDerNaehe));
        }
        // Innerhalb eines Schritts nähme er sonst den kürzesten Weg. Hier ist einer so wichtig wie der andere, also der höchste
        foreach (var m in moeglich) if (Umplanen.WasJetzt(chef, new Leiten.Vorrat(x.TageUebrig, mit.Length, 0, 0, double.MaxValue / 4), new[] { m }).Nr >= 0) return new Zweitesziel(gipfel[m.Nr].Name, gipfel[m.Nr].Feld, wege[m.Nr]!, m.Tage, mit.Select(l => l.Nummer).ToArray());
        return null;
    }
    private const double ZweitesZielKraft = 70;           // P181
}
