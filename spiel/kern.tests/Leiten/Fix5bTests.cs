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
        var echt = t.Rolle ?? throw new PruefungFehlt("am Berg fragt niemand nach den Rollen"); t.Rolle = (gr, lage) => { gefragt++; var wer = echt(gr, lage); if (wer is int n) { mit++; Ist.Wahr(gr.Lebende.Any(l => l.Nummer == n), "nur, wer da ist"); } return wer; }; t.Beginne(g); var wer = leute.Select(l => l.Jetzt(tag.ToDateTime(new TimeOnly(9, 0)))).ToArray(); int schritte = 0; while (!t.Fertig && schritte++ < 5000) t.Schritt();
        Console.WriteLine($"       {gefragt} Abstimmungen, bei {mit} passte jemandes Rolle"); Ist.Wahr(gefragt > 0 && mit > 0, "bei jeder Abstimmung wird nachgesehen, wessen Rolle passt");
        // und die Punkte machen einen Unterschied, gefragt ausgeruht am Anfang, denn ein Erschöpfter zählt in jeder Rolle wenig
        double ohne = k.Entscheidung.Stimme(wer[1], wer, Lagenart.NeueStelle), dafuer = k.Entscheidung.Stimme(wer[1], wer, Lagenart.NeueStelle, rolle: true); Ist.Wahr(dafuer > ohne + 3, "sein Wort zählt mehr");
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
    /// <summary>Nach einer Expedition, bei der keiner oben war, sind Unsichere vorsichtiger, bis wieder etwas klappt (P297).</summary>
    [Pruefung]
    public static void Eine_gescheiterte_Expedition_wirkt_nach()
    {
        int nein = 0, ja = 0; for (int nr = 1; nr <= 8; nr++) foreach (var (tage, gipfel) in new[] { (6, 8850.0), (60, 7200.0) })
        {
            var e = ExpeditionTests.Neu(nr, 8, 0, koennen: 8, tage: tage, basis: gipfel > 8000 ? 5300 : 4500, gipfel: gipfel); while (e.Stand == Expeditionsstand.Laeuft) e.Tag(); if (e.Stand == Expeditionsstand.KleineresZiel) continue; bool oben = e.Gipfel.Count > 0; if (oben) ja++; else nein++;
            Ist.Wahr(e.Leute.Where(x => x.M.Lebt).All(x => x.M.NachScheitern == !oben), "wer mit war, merkt es sich"); Ist.Wahr(!oben || !e.Neuland && !e.Rekord, "danach ist nichts mehr neu");
        }
        Console.WriteLine($"       {ja} mal oben, {nein} mal nicht"); Ist.Wahr(ja > 0 && nein > 0, "beides kommt vor"); var en = KletterHilfe.Kern.Entscheidung; var p = new Person(Enumerable.Repeat(5.0, 10).ToArray()) { Wesen = Wesen.Unsicher }; Ist.Wahr(en.Grenze(p, new Zielumstand(Zielgewicht.Normal, NachScheitern: true)) < en.Grenze(p, new Zielumstand(Zielgewicht.Normal)), "Unsichere nehmen dann weniger in Kauf");
    }
    private static Mitglied[] Leute(Spielkern k, string route, int zahl, DateOnly tag, int spieler = -1) => k.Zufallsteam(route, zahl, tag.Year, Vorlagenstufe.SehrGut).Select((kl, i) =>
    {
        k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = Mitglied.Von(k.Geher(kl.Nummer, a, 6), k.Eigenschaften, k.Welt);
        var l = new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == spieler }; l.Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); return l;
    }).ToArray();

    // ---- C15 bis C27 ----------------------------------------------------------------------------------------------------------------------------------------

    private static T Ruf<T>(object an, string was, params object?[] mit) => (T)an.GetType().GetMethods(Innen).First(m => m.Name == was && m.GetParameters().Length == mit.Length).Invoke(an, mit)!;
    private static void Wesen_(Expeditionsteilnehmer x, Wesen w) => typeof(Mitglied).GetField("<Wesen>k__BackingField", Innen)!.SetValue(x.M, w);
    /// <summary>Ein Berg, auf dem nur die Etappe durch den Eisbruch anders ist.</summary>
    private static double Uhr(Wesen fuehrer, double stunden, double gefroren) => LeiterregelnFuer().Aufbruch(new Person(Enumerable.Repeat(5.0, 10).ToArray()) { Wesen = fuehrer }, stunden, gefroren) ?? -99;
    private static Leiterregeln LeiterregelnFuer() => KletterHilfe.Kern.Leiterregeln;

    /// <summary>Durch einen Eisbruch gehen sie nachts los (P176): 5 Stunden, davon 4 gefährlich, heißt halb vier. Auf der echten Karte brechen Gruppen verschieden früh auf, und nie nach 7 Uhr, außer jemand ist undiszipliniert.</summary>
    [Pruefung("test")]
    public static void Aufbruch_nach_der_Regel()
    {
        Ist.Gleich(3.0, Uhr(Wesen.Keines, 5, 4), "Eisbruch, normal"); Ist.Gleich(4.0, Uhr(Wesen.Waghalsig, 5, 4), "Eisbruch, waghalsig"); Ist.Gleich(2.0, Uhr(Wesen.Vorsichtig, 5, 4), "Eisbruch, vorsichtig");
        using var k = EverestKarte.Kern() ?? throw new PruefungFaelltAus($"die Karte {Ort.Everest} liegt nur in mountain-master-maps und ist hier nicht da"); var (x, _, _) = EverestKarte.Beginne(k, 0, 12, 20, 8); var alle = x.Leute.ToArray(); int gefaehrlich = 0;
        for (int i = 0; i < x.Letztes; i++)
        {
            var b = x.Berg.Etappe(i, x.Heute, false); double auf = Ruf<double>(x, "Aufbruch", alle, i, i + 1, 0.0, 1.0), ab = Ruf<double>(x, "Aufbruch", alle, i + 1, i, 0.0, 1.0); Console.WriteLine($"       Etappe {i}: {b.Stunden:0.0} h, davon {b.Gefroren:0.0} h, die gefroren sein sollten; los um {auf:0.0}, hinunter um {ab:0.0}");
            Ist.Wahr(auf is >= 0 and <= 7.5 && ab is >= 0 and <= 7.5 && b.Gefroren <= b.Stunden + 1e-9, "zwischen Mitternacht und 7 Uhr"); if (b.Gefroren <= 0) continue; gefaehrlich++; Ist.Wahr(auf <= Math.Max(0, 9 - b.Gefroren) + .5, "bis 9 Uhr sind sie durch");
        }
        Ist.Wahr(gefaehrlich > 0, "der Khumbu-Eisbruch gehört dazu");
    }

    /// <summary>Flaschen werden nach der Regel gekauft (18, 21, 25 für zwei Gipfelleute und zwei Helfer), und wer ohne geht, hat eine für den Notfall. Wird es knapp, schlafen zuerst Kranke, dann Gipfelleute, dann Helfer damit.</summary>
    [Pruefung]
    public static void Flaschen_nach_der_Regel()
    {
        var e = ExpeditionTests.Neu(1, 12, 20); double soll = e.Plan.Bedarf.Sum(b => b.Flaschen), hat = e.Lager[0].Flaschen; Console.WriteLine($"       in den Lagern sollen {soll:0.0} Flaschen liegen, gekauft sind {hat:0}, früher waren es {Math.Ceiling(soll * 1.5):0}"); Ist.Wahr(hat >= soll && hat < soll * 1.5, "nach der Regel und nicht einfach die Hälfte mehr");
        var ohne = ExpeditionTests.Neu(1, 12, 20, flasche: false, basis: 5000, gipfel: 7800); Ist.Gleich((double)ohne.Plan.Gipfelgruppe * ohne.Plan.Gipfelgruppen, ohne.Lager[0].Flaschen, "ohne Flasche eine je Gipfelmann für den Notfall");
        int l = e.Letztes; e.Lager[l].GetType().GetProperty("Steht")!.SetValue(e.Lager[l], true); var da = e.Leute.Where(x => !x.Hochtraeger).Take(6).ToArray(); foreach (var x in da) typeof(Expeditionsteilnehmer).GetProperty("Wo")!.SetValue(x, l);
        typeof(Expedition).GetProperty("Angriff")!.SetValue(e, new Gipfelangriff { Leute = new[] { da[2].Nummer, da[3].Nummer }, Helfer = new[] { da[0].Nummer, da[1].Nummer }, Weg = new[] { l } }); da[5].M.Koerper.Setze_("Hoehenkrankheit", 60.0);
        HashSet<int> Wer(double flaschen) { typeof(Expeditionslager).GetProperty("Flaschen")!.SetValue(e.Lager[l], flaschen); return Ruf<HashSet<int>>(e, "SchlaeftMitFlasche", l, (IReadOnlyList<Expeditionsteilnehmer>)da); }
        Ist.Wahr(Wer(.5).SetEquals(new[] { da[5].Nummer }), "die letzte bekommt der Kranke"); Ist.Wahr(Wer(1.5).SetEquals(new[] { da[5].Nummer, da[2].Nummer, da[3].Nummer }), "dann die Gipfelleute"); Ist.Wahr(Wer(4).Count == 3, "Helfer erst, wenn die Gipfelleute für morgen genug haben"); Ist.Wahr(Wer(7).IsSupersetOf(new[] { da[0].Nummer, da[1].Nummer }) , "dann die Helfer");
    }

    /// <summary>Wem unterwegs die Kraft ausgeht, der legt seine Last ab, und sie liegt am Weg.</summary>
    [Pruefung]
    public static void Lasten_werden_abgelegt()
    {
        int abgelegt = 0, tage = 0; for (int nr = 1; nr <= 18; nr++) { var e = ExpeditionTests.Neu(nr, 12, 20); while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 50) { foreach (var x in e.Da) if (x.M.Koerper.Energie > 50 && e.TagNr % 3 == 0) x.M.Koerper.Setze_("Energie", 45.0); e.Tag(); tage++; } abgelegt += Wie(e, "depot"); }
        Console.WriteLine($"       in {tage} Tagen mit müden Leuten {abgelegt} mal ein Depot am Weg"); Ist.Wahr(abgelegt > 0, "es kommt vor"); var l = LeiterregelnFuer(); var p = new Person(Enumerable.Repeat(5.0, 10).ToArray()) { Energie = 29 }; Ist.Wahr(l.Depot(p, 1, 1, 9), "unter 30 Energie"); p.Energie = 60; Ist.Wahr(l.Depot(p, 6, 4.5, 5) && !l.Depot(p, 4, 3, 5), "oder wenn es nur ohne Last vor der Dunkelheit reicht");
    }

    /// <summary>Ein schwacher, kontrollierender Leiter bekommt nicht alle Aufgaben unter, ein guter und gelassener schon (P176).</summary>
    [Pruefung]
    public static void Aufgaben_abgeben()
    {
        double Liegt(Wesen w) { int n = 0, tage = 0; for (int nr = 1; nr <= 6; nr++) { var e = ExpeditionTests.Neu(nr, 12, 20, leiter: w); e.Chef.M.Wer.Koennen[(int)Faehigkeit.Fuehrung] = 1; while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 40) { var a = e.Vorschlag(); int b = e.BleibtLiegen; Ist.Wahr(a.SequenceEqual(e.Vorschlag()), "ansehen ändert nichts"); n += b; tage++; e.Tag(a); } } return (double)n / tage; }
        double streng = Liegt(Wesen.Kontrollierend), locker = Liegt(Wesen.Gelassen); Console.WriteLine($"       je Tag bleibt liegen: kontrollierend {streng:0.00}, gelassen {locker:0.00}"); Ist.Wahr(streng > locker + .05, "wer alles selbst macht, bei dem bleibt mehr liegen");
    }

    /// <summary>Nach einem Todesfall ruhen alle drei Tage und enge Freunde fünf (P178). Abgebrühte verlieren dabei fünf Sympathie bei den Mitfühlenden (P297).</summary>
    [Pruefung]
    public static void Nach_einem_Todesfall()
    {
        var e = ExpeditionTests.Neu(4, 12, 0); e.Tag(); var kl = e.Da.Where(x => x.Nummer != e.Leiter).ToArray(); var tot = kl[0]; var freund = kl[1]; var kalt = kl[2]; var weich = kl[3]; foreach (var x in e.Da) Wesen_(x, Wesen.Keines); Wesen_(kalt, Wesen.Abgebrueht); Wesen_(weich, Wesen.Mitfuehlend); freund.M.Steht = n => n == tot.Nummer ? Naehe.Eng : Naehe.Team; double vor = e.Beziehungen!.Sympathie(weich.Nummer, kalt.Nummer), anders = e.Beziehungen.Sympathie(freund.Nummer, kalt.Nummer);
        var liste = (System.Collections.IList)typeof(Expedition).GetField("_tote", Innen)!.GetValue(e)!; liste.Add((tot.Nummer, Todesgrund.Route)); typeof(Expedition).GetMethod("NachUnglueck", Innen)!.Invoke(e, null);
        Ist.Gleich(e.TagNr + 3, e.PauseBis, "das Team ruht drei Tage"); Ist.Gleich(e.TagNr + 5, freund.TrauertBis, "der enge Freund fünf"); Ist.Wahr(kl.Skip(2).All(x => x.TrauertBis <= e.TagNr), "sonst niemand"); Ist.Gleich(vor - 5, e.Beziehungen.Sympathie(weich.Nummer, kalt.Nummer), "der Abgebrühte verliert bei dem, der mitfühlt"); Ist.Gleich(anders, e.Beziehungen.Sympathie(freund.Nummer, kalt.Nummer), "sonst nicht");
    }

    /// <summary>Auf einer Tour ohne Lager ist es genauso, und je Totem zählt es einmal.</summary>
    [Pruefung]
    public static void Nach_einem_Todesfall_auf_einer_Tour()
    {
        using var k = KletterHilfe.Neu(5); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, 5); const string guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; var r = k.Gelaende!.Route(guggi)!; var tag = new DateOnly(1966, 7, 1); var leute = Leute(k, guggi, 4, tag); foreach (var l in leute) typeof(Mitglied).GetField("<Wesen>k__BackingField", Innen)!.SetValue(l, Wesen.Keines);
        typeof(Mitglied).GetField("<Wesen>k__BackingField", Innen)!.SetValue(leute[1], Wesen.Abgebrueht); typeof(Mitglied).GetField("<Wesen>k__BackingField", Innen)!.SetValue(leute[2], Wesen.Mitfuehlend);
        var auf = Weg.Auf(k.Gelaende, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var t = k.NeueTour(new Tourverlauf { Gegend = k.Welt.Gelaende.Ordner, Beginn = tag, BeginnUhr = 4, Ausgangspunkt = auf.Stellen[0].FeldVon }); var g = new Berggruppe { Auf = auf, Ab = Weg.Auf(k.Gelaende, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.ToDateTime(new TimeOnly(4, 0)) }; g.Leute.AddRange(leute); t.Beginne(g); k.Beziehungen.Verbinde(leute);
        leute[3].Koerper.Setze_("Ursache", Todesursache.Sturz); Ist.Wahr(!leute[3].Lebt, "einer ist tot"); var schwer = typeof(Spielkern).GetMethod("SchwererTag", Innen)!; double Vor() => k.Beziehungen.Sympathie(leute[2].Nummer, leute[1].Nummer); double a = Vor(); t.Zusammenhalt.NeuerToter(-1); schwer.Invoke(k, new object[] { g, Tourlage.VerletztOderTot }); double b = Vor(); schwer.Invoke(k, new object[] { g, Tourlage.VerletztOderTot }); Ist.Gleich(b, Vor(), "je Totem einmal"); Console.WriteLine($"       Sympathie vorher {a:0}, nachher {b:0}"); Ist.Wahr(b < a, "der Abgebrühte verliert bei dem, der mitfühlt");
    }

    /// <summary>Im Sturm fragt es den Spieler im Lager, ob er hinausgeht. Antwortet er nicht, entscheidet seine Figur, und es geht weiter. Ungesicherte Zelte gehen öfter kaputt (P118).</summary>
    [Pruefung("test")]
    public static void Zelte_im_Sturm()
    {
        int gefragt = 0; for (int nr = 1; nr <= 12 && gefragt < 3; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20, spieler: 2); while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 60)
            {
                if (e.Sturmfrage is int wo) { gefragt++; Ist.Wahr(wo > 0 && e.StehtAn().Contains(Haltegrund.Frage), "es hält an"); int tag = e.TagNr; var (g, n) = e.Weiter(true); Ist.Wahr(g.Contains(Haltegrund.Frage) && n == 0, "und wartet auf die Antwort"); var spieler = e.Leute.First(x => x.M.Spieler); if (gefragt == 1) { e.Weiter(true); Ist.Wahr(e.TagNr > tag, "ohne Antwort geht es trotzdem weiter"); } else { double vor = spieler.M.Koerper.Energie; e.AntworteSturm(gefragt == 2); Ist.Wahr(e.Sturmfrage is null, "gefragt wird einmal am Tag"); e.Tag(); } }
                else e.Tag();
            }
        }
        Ist.Wahr(gefragt > 0, "es wird gefragt"); using var k = KletterHilfe.Neu(3); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1963, 3); int Kaputt(bool sichert)
        {
            int n = 0; var b = new Lagerbuch(k.Welt!, k.Lagerregeln, 0); var g = k.Gelaende!; for (int i = 0, z = 0; i < g.N && z < 40; i += 977) if (g.Z[i] > 3600 && g.Lager[i] >= 1) { z++; var l = b.Baue(i, -1, new DateOnly(1963, 1, 5), 3); b.ZiehEin(l, new DateOnly(1963, 1, 5), new[] { ExpeditionTests.Neu(1, 4, 0).Leute[0].M.Koerper }); l.GetType().GetProperty("KeinerSichert", Innen)!.SetValue(l, !sichert); b.HoleNach(l, new DateOnly(1963, 2, 5)); n += l.Zelte.Sum(q => (int)q); } return n;
        }
        int mit = Kaputt(true), nicht = Kaputt(false); Console.WriteLine($"       {gefragt} mal gefragt; ein Monat Winter an 40 Plätzen: gesichert {mit} Stufen schlechter, sonst {nicht}"); Ist.Wahr(nicht > mit * 2, "Sichern hilft");
    }

    /// <summary>Vertrauensvolle beginnen bei Fremden mit 60, Misstrauische mit 40, ein gebrochenes Wort zählt für Treue doppelt, Stolze entschuldigen sich nur bei engen Freunden und Bescheidene immer (P297).</summary>
    [Pruefung]
    public static void Was_Eigenschaften_unter_Leuten_bewirken()
    {
        var art = new Dictionary<int, Wesen> { [1] = Wesen.Vertrauensvoll, [2] = Wesen.Misstrauisch, [3] = Wesen.Treu, [4] = Wesen.Keines }; var b = new Beziehungen(ExpeditionTests.Bezregeln.Value) { WesenVon = n => art[n] };
        Ist.Gleich(60.0, b.Vertrauen(1, 4), "vertrauensvoll"); Ist.Gleich(40.0, b.Vertrauen(2, 4), "misstrauisch"); Ist.Gleich(50.0, b.Vertrauen(4, 1), "alle anderen"); Ist.Gleich(50.0, b.Sympathie(1, 4), "Sympathie bleibt"); Ist.Wahr(!b.Kennt(1, 4), "gespeichert wird davon nichts");
        var tag = new DateOnly(1963, 5, 1); b.Trage(new Beziehungsfolge(tag, 1, 3, Folgeart.AbspracheGebrochen)); b.Trage(new Beziehungsfolge(tag, 1, 4, Folgeart.AbspracheGebrochen)); Ist.Gleich(28.0, b.Vertrauen(3, 1), "dem Treuen doppelt"); Ist.Gleich(39.0, b.Vertrauen(4, 1), "den anderen einmal"); b.Trage(new Beziehungsfolge(tag, 1, 3, Folgeart.EgoistischGehandelt)); Ist.Gleich(21.0, b.Vertrauen(3, 1), "anderes auch einmal");
        Ist.Wahr(!Beziehungsregeln.EntschuldigtSich(Wesen.Stolz, 67) && Beziehungsregeln.EntschuldigtSich(Wesen.Stolz, 68) && Beziehungsregeln.EntschuldigtSich(Wesen.Bescheiden, 0) && Beziehungsregeln.EntschuldigtSich(Wesen.Keines, 0), "wer sich entschuldigt");
        // im Lager: zwei Stolze vertragen sich nicht, ein Bescheidener geht von selbst hin
        int Vertragen(Wesen eins, Wesen zwei) { var e = ExpeditionTests.Neu(6, 8, 0); var x = e.Da.Where(q => q.Nummer != e.Leiter).Take(2).ToArray(); Wesen_(x[0], eins); Wesen_(x[1], zwei); foreach (var (p, q) in new[] { (x[0], x[1]), (x[1], x[0]) }) e.Beziehungen!.Setze(p.Nummer, q.Nummer, 55, 45); ((Dictionary<(int, int), int>)typeof(Zusammenhalt).GetField("_streit", Innen)!.GetValue(e.Zusammenhalt)!)[(Math.Min(x[0].Nummer, x[1].Nummer), Math.Max(x[0].Nummer, x[1].Nummer))] = 1; typeof(Expedition).GetMethod("Vertrage", Innen)!.Invoke(e, new object[] { x[0], x[1] }); return e.Streit(x[0].Nummer, x[1].Nummer); }
        Ist.Gleich(1, Vertragen(Wesen.Stolz, Wesen.Stolz), "zwei Stolze bleiben im Streit"); Ist.Gleich(0, Vertragen(Wesen.Stolz, Wesen.Bescheiden), "der Bescheidene entschuldigt sich"); Ist.Gleich(0, Vertragen(Wesen.Keines, Wesen.Stolz), "alle anderen auch");
    }

    /// <summary>Der Block im Kopf (P195, P242): 1963 gilt ohne Flasche alles über 8.517 m als unmöglich, im Alpinstil über 7.760 m und ein Achttausender im Winter ganz. Mit macht nur, wer visionär ist oder so jemandem genug vertraut.</summary>
    [Pruefung]
    public static void Was_als_unmoeglich_gilt()
    {
        var g = KletterHilfe.Kern.Glaube; bool U(Unmoegliches was, int jahr, double h) => g.GiltAlsUnmoeglich(was, jahr, h);
        Ist.Wahr(!U(Unmoegliches.OhneFlasche, 1963, 8516) && U(Unmoegliches.OhneFlasche, 1963, 8611) && !U(Unmoegliches.OhneFlasche, 1976, 8611) && U(Unmoegliches.OhneFlasche, 1977, 8848) && !U(Unmoegliches.OhneFlasche, 1978, 8848), "ohne Flasche"); Ist.Wahr(!U(Unmoegliches.Alpinstil, 1963, 7760) && U(Unmoegliches.Alpinstil, 1963, 8035) && U(Unmoegliches.Alpinstil, 1975, 8080) && !U(Unmoegliches.Alpinstil, 1976, 8163), "Alpinstil"); Ist.Wahr(U(Unmoegliches.AchttausenderImWinter, 1980, 8027) && !U(Unmoegliches.AchttausenderImWinter, 1981, 8027) && !U(Unmoegliches.AchttausenderImWinter, 1963, 7900), "Achttausender im Winter"); Ist.Wahr(!U(Unmoegliches.Frei, 1963, 6) && U(Unmoegliches.Frei, 1963, 7), "frei bis VI+");
        Ist.Wahr(!g.GiltAlsUnmoeglich(Unmoegliches.OhneFlasche, 1963, 8848, 8516), "schafft es jemand früher, fällt der Block früher"); Ist.Wahr(g.MachtMit(true, false, 0) && g.MachtMit(false, true, 60) && !g.MachtMit(false, true, 59) && !g.MachtMit(false, false, 100), "wer mitmacht");
        // in der Expedition: ohne Flasche geht niemand, außer der Leiter ist visionär und sie vertrauen ihm
        (int Oben, int Los) Lauf(bool block, Wesen chef) { int oben = 0, los = 0; for (int nr = 1; nr <= 6; nr++) { var e = ExpeditionTests.Neu(nr, 8, 0, koennen: 8, tage: 60, leiter: chef, basis: 4500, gipfel: 7200, flasche: false); if (block) e.GiltAlsUnmoeglich = (_, ohne) => ohne; while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); if (e.Angriff is { } a) { los++; Ist.Wahr(a.Leute.All(n => e.HaeltFuerMoeglich(e.Von(n))), "es geht nur, wer daran glaubt oder vertraut"); } } oben += e.Oben.Count; } return (oben, los); }
        var frei = Lauf(false, Wesen.Keines); var nein = Lauf(true, Wesen.Keines); var ja = Lauf(true, Wesen.Visionaer); Console.WriteLine($"       oben waren ohne Block {frei.Oben}, mit Block {nein.Oben}, mit Block und visionärem Leiter {ja.Oben}"); Ist.Wahr(frei.Oben > 0 && nein.Los == 0 && ja.Oben > 0, "der Block hält nur die auf, die nicht glauben");
    }

    /// <summary>Beim Gipfelgang bricht ein Treuer dem Leiter nie das Wort, wenn der sein Freund ist, auch nicht für den Lebenstraum (P177, P297). Mit Ausdauer 6 sind sie so langsam, dass es oft zu spät wird, sonst wäre es nie der Fall. Zu spät wird es, weil sich der Leiter bei der Zeit verschätzt.</summary>
    [Pruefung("test")]
    public static void Ein_treuer_Freund_haelt_sein_Wort()
    {
        int spaet = 0; int Bruch(double mag) { int n = 0; for (int nr = 1; nr <= 40; nr++) { var e = ExpeditionTests.Neu(nr, 12, 20, koennen: 8, ziel: Zielgewicht.Traum); foreach (var x in e.Leute) if (x.Nummer != e.Leiter && !x.Hochtraeger) { x.M.Wer[Faehigkeit.Ausdauer] = 6; Wesen_(x, Wesen.Treu | Wesen.Undiszipliniert | Wesen.Ehrgeizig | Wesen.Stur | Wesen.Egoistisch | Wesen.Verantwortungslos | Wesen.Waghalsig); { e.Beziehungen!.Setze(x.Nummer, e.Leiter, 50, mag); e.Beziehungen.Setze(e.Leiter, x.Nummer, 40, 50); } } while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); foreach (var x in e.Leute) if (x.Nummer != e.Leiter && !x.Hochtraeger) { e.Beziehungen!.Setze(x.Nummer, e.Leiter, 50, mag); e.Beziehungen.Setze(e.Leiter, x.Nummer, 40, 50); } } n += Wie(e, "umkehrzeit_gebrochen"); spaet += Wie(e, "umkehrzeit"); } return n; }
        int fremd = Bruch(50), freund = Bruch(60); Console.WriteLine($"       zu spät dran " + spaet); Console.WriteLine($"       Umkehrzeit gebrochen in 40 Expeditionen: ohne Freundschaft {fremd}, als Freunde {freund}"); Ist.Gleich(0, freund, "ein Treuer bricht einem Freund nie das Wort"); Ist.Wahr(fremd > 0, "sonst kommt es vor");
    }
}
internal static class Fix5bHilfe { public static void Setze_(this Koerper k, string was, object wert) => typeof(Koerper).GetProperty(was)!.SetValue(k, wert); }
