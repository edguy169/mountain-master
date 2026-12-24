using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>Korrekturen FIX-5b (BERICHT_RED2_K.md): Rollen im Team und der ganze Kreis der Regeln, die zwar gerechnet, aber von der Expedition nicht benutzt wurden.</summary>
public static class Fix5bTests
{
    private static int Wie(Expedition e, string was) => e.Ereignisse.Count(x => x.Kennung == "berg." + was);
    private static void Faellt(Expedition e, int nr) => typeof(Expeditionsteilnehmer).GetProperty(nameof(Expeditionsteilnehmer.Heim))!.SetValue(e.Von(nr), true);

    // ---- B5: Rollen (P171, P120, P170) -------------------------------------------------------------------------------------------------------------

    /// <summary>Ab vier Leuten hat jede Rolle den, der es am besten kann. Der Leiter kann sie umgeben, und fällt einer aus, rückt der Nächstbeste nach. Stirbt der Leiter, übernimmt der Stellvertreter.</summary>
    [Pruefung]
    public static void Rollen_im_Team()
    {
        Ist.Gleich(0, ExpeditionTests.Neu(1, 3, 0).Rollen.Count, "unter vier Leuten gibt es keine"); var ohne = ExpeditionTests.Neu(1, 6, 0); Ist.Wahr(ohne.Rolle(Teamrolle.Verbindung) is null && ohne.Rollen.Count == 5, "ohne Hochträger keine Verbindung zu ihnen");
        var e = ExpeditionTests.Neu(2, 12, 20); Ist.Gleich(6, e.Rollen.Count, "alle sechs Rollen"); var kl = e.Leute.Where(x => !x.Hochtraeger && x.Nummer != e.Leiter).ToArray(); double K(Expeditionsteilnehmer x, Faehigkeit f) => x.M.Wer[f];
        Ist.Wahr(e.Rollen.Values.All(n => kl.Any(x => x.Nummer == n)), "nur Kletterer, und nicht der Leiter"); Ist.Gleich(kl.Max(x => K(x, Faehigkeit.Fuehrung)), K(e.Von(e.Rolle(Teamrolle.Stellvertreter)!.Value), Faehigkeit.Fuehrung), "Stellvertreter nach Führung"); Ist.Gleich(kl.Max(x => K(x, Faehigkeit.Ueberleben)), K(e.Von(e.Rolle(Teamrolle.Materialchef)!.Value), Faehigkeit.Ueberleben), "Materialchef nach Überleben");
        double Mix(Expeditionsteilnehmer x, Faehigkeit wand, Faehigkeit b) => .6 * K(x, wand) + .4 * K(x, b); foreach (var (r, b) in new[] { (Teamrolle.Kletterchef, Faehigkeit.Risiko), (Teamrolle.Seilchef, Faehigkeit.Ueberleben) }) { var hat = e.Von(e.Rolle(r)!.Value); Ist.Wahr(new[] { Faehigkeit.Fels, Faehigkeit.Eis }.Any(f => Math.Abs(Mix(hat, f, b) - kl.Max(x => Mix(x, f, b))) < 1e-9), $"{r}: Fels oder Eis zählt 60 %"); }
        // Der Leiter gibt sie anders, und wer ausfällt, wird ersetzt
        var neu = kl.First(x => x.Nummer != e.Rolle(Teamrolle.Seilchef)); Ist.Wahr(e.GibRolle(Teamrolle.Seilchef, neu.Nummer) && e.Rolle(Teamrolle.Seilchef) == neu.Nummer, "umgegeben"); Faellt(e, neu.Nummer); e.Tag(); Ist.Wahr(e.Rolle(Teamrolle.Seilchef) is int n && n != neu.Nummer && e.Von(n).Da, "der Nächstbeste rückt nach"); Ist.Gleich(1, Wie(e, "posten_frei"), "und es wird gemeldet"); Ist.Wahr(!e.GibRolle(Teamrolle.Seilchef, neu.Nummer), "wer weg ist, bekommt keine");
        var stell = kl.Where(x => x.Da && x.Nummer != e.Rolle(Teamrolle.Stellvertreter)).MinBy(x => K(x, Faehigkeit.Fuehrung))!; e.GibRolle(Teamrolle.Stellvertreter, stell.Nummer); Faellt(e, e.Leiter); e.Tag(); Ist.Gleich(stell.Nummer, e.Leiter, "der Stellvertreter übernimmt, auch wenn andere besser führen"); Ist.Wahr(e.Rolle(Teamrolle.Stellvertreter) is int s && s != e.Leiter, "und bekommt selbst einen");
    }

    /// <summary>Wessen Rolle zur Lage passt, dessen Wort zählt am Berg 6 Punkte mehr (P170), auf der Etappe wie auf jeder anderen Tour ab vier Leuten.</summary>
    [Pruefung]
    public static void Rolle_zaehlt_in_der_Abstimmung()
    {
        Ist.Gleich(Teamrolle.Kletterchef, Rollen.Passt(Lagenart.NeueStelle), "neue Stelle"); Ist.Gleich(Teamrolle.Seilchef, Rollen.Passt(Lagenart.NeueStelle, true), "altes Seil"); Ist.Gleich(Teamrolle.Materialchef, Rollen.Passt(Lagenart.Ausruestung), "Ausrüstung"); Ist.Gleich(Teamrolle.Arzt, Rollen.Passt(Lagenart.Koerper), "Verletzung"); Ist.Wahr(Rollen.Passt(Lagenart.Wetter) is null, "Wetter");
        int gefragt = 0, mit = 0; using var k = KletterHilfe.Neu(5); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, 5); const string guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; var r = k.Gelaende!.Route(guggi)!; var tag = new DateOnly(1966, 7, 1);
        var leute = k.Zufallsteam(guggi, 5, 1966, Vorlagenstufe.GuterAmateur).Select(kl => { k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = Mitglied.Von(k.Geher(kl.Nummer, a, 6), k.Eigenschaften, k.Welt); m.Ziel = Zielgewicht.Gross; return m; }).ToArray();
        var auf = Weg.Auf(k.Gelaende, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var t = k.NeueTour(new Tourverlauf { Gegend = k.Welt.Gelaende.Ordner, Beginn = tag, BeginnUhr = 4, Ausgangspunkt = auf.Stellen[0].FeldVon }); var g = new Berggruppe { Auf = auf, Ab = Weg.Auf(k.Gelaende, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.ToDateTime(new TimeOnly(4, 0)) }; g.Leute.AddRange(leute);
        var echt = t.Rolle ?? throw new PruefungFehlt("am Berg fragt niemand nach den Rollen"); t.Rolle = (gr, lage) => { gefragt++; var wer = echt(gr, lage); if (wer is int n) { mit++; Ist.Wahr(gr.Lebende.Any(l => l.Nummer == n), "nur, wer da ist"); } return wer; }; t.Beginne(g); int schritte = 0; while (!t.Fertig && schritte++ < 5000) t.Schritt();
        Console.WriteLine($"       {gefragt} Abstimmungen, bei {mit} passte jemandes Rolle"); Ist.Wahr(gefragt > 0 && mit > 0, "bei jeder Abstimmung wird nachgesehen, wessen Rolle passt");
        // und die Punkte machen einen Unterschied
        var wer = leute.Select(l => l.Jetzt(tag.ToDateTime(new TimeOnly(9, 0)))).ToArray(); double ohne = k.Entscheidung.Stimme(wer[1], wer, Lagenart.NeueStelle), dafuer = k.Entscheidung.Stimme(wer[1], wer, Lagenart.NeueStelle, rolle: true); Ist.Wahr(dafuer > ohne + 3, "sein Wort zählt mehr");
    }
}
