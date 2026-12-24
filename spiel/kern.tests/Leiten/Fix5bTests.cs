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
    private const System.Reflection.BindingFlags Innen = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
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

    // ---- B6: neue Route, Rekord, Rivalen, Zuschauer (P170, P297) -----------------------------------------------------------------------------------

    private static void Wird(Expedition e, Wesen w) { var f = typeof(Mitglied).GetField("<Wesen>k__BackingField", Innen)!; foreach (var x in e.Leute) if (!x.Hochtraeger) f.SetValue(x.M, w); }
    private static void Setze(Expedition e, string was, object wert) => typeof(Expedition).GetProperty(was)!.SetValue(e, wert);

    /// <summary>Ab wie viel Gefahr der Leiter seine Leute nicht mehr hinaufschickt: Abenteuerlustige auf einer neuen Route später, Wetteifernde bei einem Rekord oder Rivalen, Stolze vor Leuten, Bescheidene dann früher.</summary>
    [Pruefung]
    public static void Umstaende_wirken_auch_auf_der_Expedition()
    {
        // Gesucht wird, mit wie viel weniger Mut als üblich er seine Leute gerade noch hinaufschickt. Drehen lässt sich das am besten an der Familie, die malgenommen wird (P269)
        double Mut(Wesen w, Action<Expedition>? was)
        {
            double geht = 1.6, nein = .3; for (int i = 0; i < 9; i++)
            {
                double m = (geht + nein) / 2; var e = ExpeditionTests.Neu(3, 8, 0, leiter: w, gefahr: 10, ziel: Zielgewicht.Normal); Wird(e, w); was?.Invoke(e); typeof(Mitglied).GetField("<Familie>k__BackingField", Innen)!.SetValue(e.Chef.M, m); e.Tag(); while (e.Berg.Wetter(e.Heute) != Phase.Gut && e.TagNr < 10) e.Tag();
                if ((int)typeof(Expedition).GetField("_ungefaehrlich", Innen)!.GetValue(e)! > 0) nein = m; else geht = m;
            }
            return geht;
        }
        foreach (var (name, w, was, mehrMut) in new (string, Wesen, Action<Expedition>, bool)[] { ("neue Route, abenteuerlustig", Wesen.Abenteuerlustig, e => Setze(e, "Neuland", true), true), ("Rekord, wetteifernd", Wesen.Wetteifernd, e => Setze(e, "Rekord", true), true), ("Rivale, wetteifernd", Wesen.Wetteifernd, e => e.RivaleDa = _ => true, true), ("Zuschauer, stolz", Wesen.Stolz, e => e.ZuschauerBei = (_, _) => true, true), ("Zuschauer, bescheiden", Wesen.Bescheiden, e => e.ZuschauerBei = (_, _) => true, false) })
        { double ohne = Mut(w, null), mit = Mut(w, was); Console.WriteLine($"       {name}: ihm reicht {ohne:0.00} vom üblichen Mut, mit dem Umstand {mit:0.00}"); Ist.Wahr(ohne is > .35 and < 1.55 && (mehrMut ? mit < ohne - .03 : mit > ohne + .03), name); }
        double gleich = Mut(Wesen.Teamspieler, null); Ist.Gleich(gleich, Mut(Wesen.Teamspieler, e => { Setze(e, "Neuland", true); Setze(e, "Rekord", true); e.RivaleDa = _ => true; e.ZuschauerBei = (_, _) => true; }), "allen anderen ist es gleich");
    }

    /// <summary>Der Kern sagt der Expedition, ob die Route neu ist, ob ein Rivale am Berg ist und ob jemand zusieht, und nach dem Laden gilt es weiter.</summary>
    [Pruefung("test")]
    public static void Der_Kern_kennt_die_Umstaende()
    {
        const string guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; using var k = KletterHilfe.Neu(4); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1963, 4); var tag = new DateOnly(1963, 7, 1); var leute = Leute(k, guggi, 6, tag); var ht = new HashSet<int>();
        var alt = k.PlaneExpedition(leute[0].Nummer, leute, ht, Kern.Linien.Linie.Aus(k.Gelaende!.Route(guggi)!), tag)!; var x = k.BeginneExpedition(alt, leute, ht, leute[0].Nummer, tag, 40, 2); Ist.Wahr(!x.Neuland && !x.Rekord, "die Guggiroute gibt es längst"); Ist.Wahr(!x.RivaleDa!(x) && !x.ZuschauerBei!(x, 0), "und niemand ist da"); k.BeendeExpedition();
        (Route R, Spielkern.Expeditionsvorhaben V)? neu = null; foreach (var r in k.Gelaende.Routen.Where(r => !r.Versuch && r.Felder.Length > 1 && !k.Welt!.Jahr.Kennt(r.Nr) && k.Tourwertung.Buch.AnRoute(r.Id).Begangen == 0)) if (k.PlaneExpedition(leute[0].Nummer, leute, ht, Kern.Linien.Linie.Aus(r), tag) is { } v) { neu = (r, v); break; }
        var (route, vor) = neu ?? throw new PruefungFehlt("keine offene Route mit Schlafplatz"); x = k.BeginneExpedition(vor, leute, ht, leute[0].Nummer, tag, 40, 2); Ist.Wahr(x.Neuland && x.Rekord, route.Id + " ist 1963 noch offen");
        k.BeginneMitAnderen(tag, false); var andere = k.Zufallsteam(guggi, 2, 1963, Vorlagenstufe.GuterAmateur).Select(l => l.Nummer).ToArray(); k.LegeTeamAn(andere, route.Id, tag, will: Zielart_()); Ist.Wahr(x.RivaleDa!(x), "das andere Team will auch zuerst hinauf"); Ist.Wahr(x.ZuschauerBei!(x, 0), "und steht am selben Einstieg"); Ist.Wahr(!x.RivaleVorne!(x), "noch ist es nicht vor ihnen");
        string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Wahr(b.Expedition!.Neuland && b.Expedition.Rekord && b.Expedition.RivaleDa!(b.Expedition), "nach dem Laden auch");
        static MountainMaster.Kern.AndereTeams.Zielart Zielart_() => MountainMaster.Kern.AndereTeams.Zielart.AlsErster;
    }
    private static Mitglied[] Leute(Spielkern k, string route, int zahl, DateOnly tag, int spieler = -1) => k.Zufallsteam(route, zahl, tag.Year, Vorlagenstufe.SehrGut).Select((kl, i) =>
    {
        k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = Mitglied.Von(k.Geher(kl.Nummer, a, 6), k.Eigenschaften, k.Welt);
        var l = new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == spieler }; l.Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); return l;
    }).ToArray();
}
