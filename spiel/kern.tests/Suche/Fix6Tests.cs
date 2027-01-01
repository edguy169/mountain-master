using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.AndereTeams;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Notfall;
using MountainMaster.Tests.Szenen;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Suchlauf;

/// <summary>FIX-6: Funde aus RED-C Runde 2 und aus dem eigenen Suchlauf. Jede Prüfung ist ohne ihre Korrektur rot. Was es damals noch nicht gab, wird über den Namen gesucht, damit sich das nachweisen lässt.</summary>
public static class Fix6Tests
{
    private const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static void Setze(object o, string name, object? wert) { var t = o.GetType(); if (t.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else (t.GetField(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).SetValue(o, wert); }
    private static object? Hole(object o, string name) => o.GetType().GetProperty(name, Alles) is { } p ? p.GetValue(o) : (o.GetType().GetField(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).GetValue(o);
    private static object? Rufe(object o, string name, params object?[] a) => (o.GetType().GetMethod(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).Invoke(o, a);
    private static Spielkern Geladen(Spielkern k) { var neu = KletterHilfe.Neu(1); neu.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(k.Speicherstand()))!); return neu; }
    private static string Stand(Spielkern k) => JsonSerializer.Serialize(k.Speicherstand());

    private const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE";
    private static Spielkern Jungfrau(long saat, int zahl, out Expedition x, int spieler = -1, int jahr = 1966, int tage = 40)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(jahr, saat); var tag = new DateOnly(jahr, 7, 1); var l = new List<Mitglied>(); int i = -1;
        foreach (var kl in k.Zufallsteam(Guggi, zahl, jahr, Vorlagenstufe.SehrGut))
        {
            i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6);
            l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == spieler, Vertraut = m.Vertraut, Mag = m.Mag }); l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3);
        }
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, Linie.Aus(k.Gelaende!.Route(Guggi)!), tag) ?? throw new PruefungFehlt("kein Plan"); x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, tage, 2); return k;
    }
    private static bool Laeuft(Expedition x) => x.Stand == Expeditionsstand.Laeuft;

    // ---- Funde aus dem Bericht -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Fund 1: Wer einem anderen Team hilft, dessen Tour geht weiter, bis er unten ist, auch wenn mittendrin gespeichert und geladen wird.</summary>
    [Pruefung("test")]
    public static void Fund_1_Wer_hilft_spielt_weiter()
    {
        int geholfen = 0; for (int i = 0; i < 14 && geholfen < 3; i++)
        {
            var k = TeamHilfe.Kern(); try
            {
                k.Wuerfel.Seed($"fix6|{i}"); k.BaueWelt(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i * 2)); var t = TeamHilfe.Spieler(k, TeamHilfe.Mittellegi, tag, 4, 7, Spielweise.BeiGefahr, TeamHilfe.Neutral); var x = k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7, TeamHilfe.Neutral), TeamHilfe.Mittellegi, tag, beginn: TeamHilfe.Um(tag, 4.4)); k.BeginneSzenen();
                bool gebrochen = false, ja = false; int n = 0; var kern = k; var opfer = a.Leute.First(); x.NachSchritt = (_, _) => { if (gebrochen || kern.Bergtour!.Gruppen[0].Jetzt < TeamHilfe.Um(tag, 9)) return; gebrochen = true; kern.Koerperregeln.Verletze(opfer.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); };
                while (k.Szenen!.Weiter() is { } s)
                {
                    Ist.Wahr(++n < 500, "hört nicht auf");
                    if (gebrochen && n % 2 == 0) { var neu = Geladen(k); k.Dispose(); k = neu; s = k.Szenen!.Offen ?? throw new PruefungFehlt("die offene Szene ist nach dem Laden weg");  }
                    int w = s.Wahlen.ToList().FindIndex(q => q.Was == "szene.helfen_ja"); if (w >= 0) ja = true; if (s.Wahlen.Any(q => q.Geht)) k.Szenen!.Waehle(w >= 0 ? w : Szenentouren.Rat(s));
                }
                if (!ja) continue; geholfen++; var ich = k.Bergtour!.Gruppen.Concat(k.Gemeinschaft!.Teams.SelectMany(z => z.Tour?.Gruppen ?? new())).Where(g => g.Leute.Any(l => l.Spieler)).Distinct().ToArray();
                Ist.Gleich(1, ich.Length, "er steht in genau einer Gruppe"); Ist.Wahr(ich[0].Stand is Gruppenstand.Unten or Gruppenstand.Gerettet or Gruppenstand.AlleTot, "die Szenen enden erst, wenn er unten ist, nicht " + ich[0].Stand); Ist.Wahr(k.Bergtour.Fertig, "auch seine Tour ist zu Ende");
            }
            finally { k.Dispose(); }
        }
        Console.WriteLine($"       {geholfen} mal geholfen"); Ist.Wahr(geholfen > 0, "er hilft einmal");
    }

    /// <summary>Fund 2: Mit einem Lager weniger werden die Etappen neu eingeteilt. Der Gipfel ist nur der Gipfel.</summary>
    [Pruefung("test")]
    public static void Fund_2_Weniger_Lager_teilt_neu_ein()
    {
        int n = 0; for (int s = 1; s <= 12 && n < 3; s++)
        {
            using var k = Jungfrau(s, 12, out var x, tage: 60); if (x.Letztes < 2) continue; n++; for (int i = 0; i < 6 && Laeuft(x); i++) k.RechneTag(); if (!Laeuft(x)) continue; var ka = (Expeditionskarte)x.Berg; int weg = 1, vorher = x.Letztes, gipfel = ka.Lager[^1], oben = x.Lager[^1].Feld;
            x.Waehle(weg, new Ausweg(Kern.Leiten.Auswegart.WenigerLager, 0, 0)); Ist.Gleich(vorher - 1, x.Letztes, "ein Lager weniger"); Ist.Gleich(x.Lager.Count + 1, ka.Lager.Length, "die Karte hat dieselben Lager"); Ist.Gleich(gipfel, ka.Lager[^1], "ganz oben ist der Gipfel");
            var f = ka.Felder(x.Letztes, x.Letztes + 1); Ist.Gleich(ka.Hinauf.Stellen[^1].FeldBis, f[^1], "der Gipfelgang endet auf dem Gipfel"); Ist.Gleich(oben, f[0], "und beginnt im letzten Lager"); for (int i = 1; i <= x.Letztes; i++) Ist.Wahr(x.Lager[i].Feld == ka.Hinauf.Stellen[ka.Lager[i]].FeldVon || k.Gelaende!.SindNachbarn(x.Lager[i].Feld, ka.Hinauf.Stellen[ka.Lager[i]].FeldVon), "jedes Lager liegt am Ende seiner Etappe oder ein Feld daneben");
            using var b = Geladen(k); Ist.Gleich(Stand(k), Stand(b), "auch nach dem Laden"); int tage = 0; while (Laeuft(x) && tage++ < 120) k.RechneTag(); Ist.Wahr(!Laeuft(x), "und geht zu Ende");
        }
        Ist.Wahr(n > 0, "mit zwei Lagern gibt es das");
    }

    /// <summary>Fund 3: Kommt eine geteilte Gruppe zu den anderen zurück, um zu helfen, lässt sich danach speichern und laden.</summary>
    [Pruefung("test")]
    public static void Fund_3_Nach_der_Hilfe_laedt_der_Stand()
    {
        int n = 0; for (int s = 1; s <= 12; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 5, 1975); if (l.Gruppe.Abwaerts || l.Tour.Fertig) continue; var g = l.Gruppe; var zwei = g.Lebende.Skip(3).Take(2).ToList(); var t = (Berggruppe)Rufe(l.Tour, "Spalte", g, zwei)!; Setze(t, "Fuehrer", zwei[0]); NotfalltourTests.Bricht(l, 1); Rufe(l.Tour, "BeginneNot", g, g.Leute[1], Notart.Liegt);
            Rufe(l.Tour, "KommenHelfer", g, g.Not); if (t.Leute.Count > 0) continue; n++; using var b = Geladen(l.Kern); Ist.Gleich(5, b.Bergtour!.Gruppen.Sum(q => q.Leute.Count), "alle fünf sind da"); Ist.Gleich(Stand(l.Kern), Stand(b), "und der Stand ist derselbe");
        }
        Ist.Wahr(n >= 5, $"sie kommen dazu, {n} mal");
    }

    /// <summary>Fund 4: Stirbt jemand, während sie ihr Lager bauen, steht das im Verlauf und in den Ereignissen, und die anderen erleben es mit.</summary>
    [Pruefung("test")]
    public static void Fund_4_Tod_beim_Bauen_steht_da()
    {
        NotfalltourTests.Lage? da = null; for (int s = 1; s <= 12 && da is null; s++) { var x = NotfalltourTests.Eiger(s, 3, stelle: .1 + .05 * s, zelt: true); Setze(x.Gruppe, "Jetzt", x.Gruppe.Jetzt.Date.AddHours(20)); if (!x.Tour.Fertig && (double)((System.Runtime.CompilerServices.ITuple)Rufe(x.Tour.V, "Nachtlager", x.Gruppe.Lebende.ToList(), x.Gruppe.Feld, true, x.Gruppe.Jetzt)!)[2]! > .2) da = x; else x.Dispose(); }
        using var l = da ?? throw new PruefungFehlt("nirgends muss etwas gebaut werden"); var g = l.Gruppe; Setze(g, "Gebaut", false); NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); var m = g.Leute[1]; Setze(m.Koerper, "Durchgehalten", .9999); Ist.Wahr(m.Lebt, "noch lebt er");
        Rufe(l.Tour, "Ruhe", g, .2, true, false); Ist.Wahr(!m.Lebt, "er stirbt dabei"); Ist.Wahr(l.Tour.Verlauf.Vorfaelle.Any(v => v.Kletterer == m.Nummer && v.Art == Vorfallart.Tot), "das steht im Verlauf"); Ist.Wahr(l.Tour.Ereignisse.Any(e => e.Kennung == "berg.tot" && e.Beteiligte.Contains(m.Nummer)), "und wird erzählt");
    }

    /// <summary>Fund 5: Jede Sauerstoffflasche gibt es nur einmal, im Lager oder am Körper. Wer abends im Lager ist, hat seine abgelegt.</summary>
    [Pruefung]
    public static void Fund_5_Flaschen_gibt_es_nur_einmal()
    {
        int gaenge = 0; for (int nr = 1; nr <= 10; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20); double Summe() => e.Lager.Sum(l => l.Flaschen + l.Depot.Flaschen) + e.Leute.Sum(l => l.M.Koerper.Sauerstoff.Summe) / Sauerstoff.Voll; double vorher = Summe();
            while (Laeuft(e)) { e.Tag(); double jetzt = Summe(); Ist.Wahr(jetzt <= vorher + 1e-6, $"Lauf {nr}, Tag {e.TagNr}: aus {vorher:0.0} Flaschen werden {jetzt:0.0000} statt {vorher:0.0000}, Depots {string.Join(" ", e.Lager.Select(l => l.Depot.Flaschen))}"); vorher = jetzt; foreach (var x in e.Da) Ist.Wahr(x.M.Koerper.Sauerstoff.Summe < 1e-9 && !x.M.Koerper.Flasche, $"Lauf {nr}, Tag {e.TagNr}: Nr. {x.Nummer} hat im Lager noch Flaschen am Körper"); }
            gaenge += e.Versuche;
        }
        Ist.Wahr(gaenge > 3, "es gab Gipfelgänge");
    }

    /// <summary>Fund 6: Eine Tour im Januar 1963 beginnt, auch wenn das Wetter am ersten Tag der Welt schlecht ist.</summary>
    [Pruefung("test")]
    public static void Fund_6_Januar_1963()
    {
        for (int s = 1; s <= 12; s++)
        {
            using var k = TeamHilfe.Kern(1963, s); var g = k.Gelaende!; var auf = Weg.Auf(g, g.Route(TeamHilfe.Mittellegi)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var tag = new DateTime(1963, 1, 1);
            var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = new(1963, 1, 1), BeginnUhr = 5, Ausgangspunkt = auf.Stellen[0].FeldVon }); var gr = new Berggruppe { Auf = auf, Ab = auf.Zurueck(), Beginn = tag.AddHours(5) }; foreach (int nr in TeamHilfe.Leute(k, 2, 7, TeamHilfe.Neutral)) gr.Leute.Add(k.Mitglied(nr, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Helm, "biwaksack", "schlafsack"), 7)); foreach (var m in gr.Leute) m.Rationen = 4; t.Beginne(gr); Ist.Wahr((DateTime)Hole(gr, "Gut")! >= tag, "der gute Tag liegt nicht vor der Welt");
        }
    }

    /// <summary>Fund 7 und Spur: Ist Schluss, steigen erst alle ab. Zu Ende ist die Expedition, wenn keiner mehr oben ist und keiner mehr gesucht wird, vergessen wird keiner.</summary>
    [Pruefung("test")]
    public static void Fund_7_Zu_Ende_ist_es_erst_unten()
    {
        int oben = 0, liegt = 0; for (int s = 1; s <= 10; s++)
        {
            using var k = Jungfrau(s, 10, out var x); for (int i = 0; i < 20 && Laeuft(x) && x.Da.Count(l => l.Wo > 0) < 3; i++) k.RechneTag(); if (!Laeuft(x)) continue; var da = x.Da.Where(l => l.Wo > 0).ToArray(); if (da.Length < 2) continue; oben += da.Length;
            if (s % 2 == 0) { k.Koerperregeln.Verletze(da[0].M.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); liegt++; }
            x.BrichAb(); Ist.Wahr(Laeuft(x), "noch ist sie nicht zu Ende, oben sind Leute"); using var b = Geladen(k); int tage = 0; while (Laeuft(x) && tage++ < 60) { Ist.Wahr(x.Vorschlag().All(a => a.Nach <= a.Von), "hinauf geht keiner mehr"); k.RechneTag(); b.RechneTag(); }
            Ist.Wahr(!Laeuft(x) && tage > 0, "danach schon"); Ist.Wahr(x.Leute.All(l => !l.M.Lebt || l.Heim || l.Wo == 0 || l.Vermisst is { Aufgegeben: true }), "jeder ist unten, geholt oder vermisst"); Ist.Gleich(Stand(k), Stand(b), "nach dem Laden genauso");
        }
        Console.WriteLine($"       {oben} waren beim Abbruch oben, {liegt} mal lag einer"); Ist.Wahr(oben > 5 && liegt > 0, "kommt vor");
    }

    /// <summary>Fund 8: Wer am Ausgangspunkt zuschaut oder wartet, isst, was dort liegt. Er hungert nicht, und halbe Rationen gibt es auch nicht.</summary>
    [Pruefung("test")]
    public static void Fund_8_Unten_hungert_keiner()
    {
        for (int warten = 0; warten < 2; warten++)
        {
            using var l = NotfalltourTests.Eiger(4 + warten, 2, stelle: 0); var g = l.Gruppe; Ist.Gleich(0, g.Stelle, "sie sind noch unten"); var essen = g.Leute.Select(m => m.Rationen).ToArray(); if (warten == 1) l.Tour.WarteUnten(g, 10); else Ist.Wahr(l.Tour.Spaehe(g, Spaehart.Zuschauen, 10).Tage >= 9, "sie schauen zu");
            foreach (var m in g.Leute) Ist.Gleich(Stufe.Keine, m.Koerper.Wie(Zustandsart.Hunger), "kein Hunger"); Ist.Folge(essen, g.Leute.Select(m => m.Rationen).ToArray(), "der Rucksack ist voll wie vorher"); Ist.Gleich(false, (bool)Hole(g, "HalbeRationen")!, "keine halben Rationen");
        }
    }

    /// <summary>Fund 9: Reißt eine Lawine das Lager weg, die jemand am Berg losgetreten hat, ist es auch für die Expedition weg.</summary>
    [Pruefung("test")]
    public static void Fund_9_Lawine_ins_Lager()
    {
        int n = 0; for (int s = 1; s <= 8 && n < 3; s++)
        {
            using var k = Jungfrau(s, 12, out var x); for (int i = 0; i < 20 && Laeuft(x) && !(x.Lager[1].Steht && x.Lager[1].Rationen > 1); i++) k.RechneTag(); if (!Laeuft(x) || !x.Lager[1].Steht) continue; k.RechneTag(); if (k.Lagerbuch.Zerstoere(new[] { x.Lager[1].Feld }, x.Heute).Count == 0) continue; n++;
            int vor = x.Ereignisse.Count(e => e.Kennung == "berg.lager_weg"); k.RechneTag(); Ist.Wahr(x.Ereignisse.Count(e => e.Kennung == "berg.lager_weg") > vor, "es wird gemeldet"); Ist.Wahr(!x.Lager[1].Steht && x.Lager[1].Rationen < 1e-9, "das Lager ist weg, mit den Vorräten"); Ist.Wahr(x.Da.All(l => l.Wo != 1), "dort schläft niemand mehr");
        }
        Ist.Wahr(n > 0, "es kam vor");
    }

    /// <summary>Fund 10 und Spur „Die Tour hat keine Frage mehr“: Eine offene Frage steht nach dem Laden gleich wieder da, ohne neuen Wurf.</summary>
    [Pruefung("test")]
    public static void Fund_10_Offene_Frage_ohne_neuen_Wurf()
    {
        int gefragt = 0; for (int s = 1; s <= 3; s++)
        {
            using var k = TeamHilfe.Kern(1966, s); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(3 * s)); var t = TeamHilfe.Spieler(k, TeamHilfe.Mittellegi, tag, 4, 5, Spielweise.Selbst, TeamHilfe.Neutral); int schon = 0;
            for (int i = 0; i < 60 && !t.Fertig; i++) { if (t.Notfrage is { } not) t.AntworteNotfall(not.Rat); else if (t.Frage is { } q) { if (!q.Gruppe.Abwaerts && ++schon > s) break; t.Antworte(q.Rat.Nr); } else t.Schritt(); }
            if (t.Frage is not { } f || f.Gruppe.Abwaerts) continue; gefragt++; Setze(f.Gruppe, "Verirrt", true); Setze(f.Gruppe, "VerirrtGemerkt", false); Spielkern? alt = null;
            for (int i = 0; i < 5; i++) { var neu = Geladen(alt ?? k); alt?.Dispose(); alt = neu; Ist.Wahr(neu.Bergtour!.Frage is not null, "die Frage steht gleich wieder da"); Ist.Wahr(!neu.Bergtour.Gruppen[0].WeissVerirrt, "Laden hilft nicht beim Zurechtfinden"); Ist.Gleich(string.Join(" ", f.Moeglich.Select(m => m.Art)), string.Join(" ", neu.Bergtour.Frage!.Moeglich.Select(m => m.Art)), "es ist dieselbe Frage"); }
            alt!.Dispose();
        }
        Ist.Wahr(gefragt >= 2, "er wird gefragt");
    }

    /// <summary>Fund 11: Ein Zelt ist für zwei. Trennen sie sich, gibt es danach nicht mehr Zelte als vorher.</summary>
    [Pruefung("test")]
    public static void Fund_11_Ein_Zelt_bleibt_ein_Zelt()
    {
        foreach (var (leute, gehen, haben) in new[] { (2, 1, 1), (3, 1, 2), (4, 2, 2), (4, 1, 1), (4, 3, 1) }) { using var l = NotfalltourTests.Eiger(5, leute, zelt: true); var n = (Berggruppe)Rufe(l.Tour, "Spalte", l.Gruppe, l.Gruppe.Lebende.Take(gehen).ToList())!; Ist.Gleich(haben, new[] { l.Gruppe, n }.Count(g => g.Zelt), $"{leute} Leute, {gehen} gehen"); if (haben == 1 && gehen != leute - gehen) Ist.Gleich(gehen > leute - gehen, n.Zelt, "der größere Teil hat es"); }
        using var viele = NotfalltourTests.Eiger(5, 7, zelt: true); var z = (Berggruppe)Rufe(viele.Tour, "Spalte", viele.Gruppe, viele.Gruppe.Lebende.Take(3).ToList())!; Ist.Wahr(z.Zelt && viele.Gruppe.Zelt, "sieben Leute haben vier Zelte, das reicht für drei und vier"); using var b = Geladen(viele.Kern); Ist.Gleich(Stand(viele.Kern), Stand(b), "auch im Spielstand");
    }

    /// <summary>Fund 12: Wer noch nachkommt, wenn es heimgeht, geht mit.</summary>
    [Pruefung("test")]
    public static void Fund_12_Wer_nachkommt_geht_mit_heim()
    {
        using var k = Jungfrau(2, 6, out var x); var spaet = x.Leute[3]; Setze(spaet, "KommtAm", (DateOnly?)x.Heute.AddDays(6)); x.BrichAb(); Ist.Wahr(!Laeuft(x), "sie sind alle unten"); var m = k.BeginneRueckmarsch(new Marschweg("Guggi", "Dorf", 1000, 2300, 2)); Ist.Wahr(m.Leute.Any(l => l.Nummer == spaet.Nummer), "er ist dabei"); Ist.Gleich(6, m.Leute.Count, "alle sechs");
    }

    /// <summary>Leitet alles an einen anderen Berg weiter, nur zerstört wird, was die Prüfung will.</summary>
    public class Umleitung : DispatchProxy
    {
        public IExpeditionsberg Berg = null!; public Func<IReadOnlyList<Expeditionslager>, int[]> Trifft = _ => Array.Empty<int>();
        protected override object? Invoke(MethodInfo? m, object?[]? a) { if (m!.Name == nameof(IExpeditionsberg.Zerstoert)) return Trifft((IReadOnlyList<Expeditionslager>)a![1]!); try { return m.Invoke(Berg, a); } catch (TargetInvocationException e) when (e.InnerException is { } i) { throw i; } }
    }
    /// <summary>Fund 13: Werden in einer Nacht zwei Lager zerstört, steigen die Leute bis zum nächsten ab, das noch steht.</summary>
    [Pruefung]
    public static void Fund_13_Zwei_Lager_in_einer_Nacht()
    {
        int n = 0; for (int nr = 1; nr <= 12; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20); for (int i = 0; i < 40 && Laeuft(e) && !(e.Letztes >= 3 && e.Lager[2].Steht && e.Lager[3].Steht && e.Da.Any(x => x.Wo == 3)); i++) e.Tag(); if (!Laeuft(e) || e.Letztes < 3 || !e.Lager[3].Steht) continue;
            var um = DispatchProxy.Create<IExpeditionsberg, Umleitung>(); ((Umleitung)(object)um).Berg = e.Berg; ((Umleitung)(object)um).Trifft = _ => new[] { 2, 3 }; var feld = typeof(Expedition).GetField("<Berg>k__BackingField", Alles)!; var vorher = e.Berg; feld.SetValue(e, um); e.Tag(); feld.SetValue(e, vorher); if (!Laeuft(e)) continue; n++; foreach (var x in e.Da) Ist.Wahr(x.Wo == 0 || e.Lager[x.Wo].Steht, $"Lauf {nr}: Nr. {x.Nummer} schläft in Lager {x.Wo}, das weg ist");
        }
        Ist.Wahr(n > 3, "es kam vor");
    }

    /// <summary>Fund 14 und Spur: Wird der Leiter geholt, leitet noch am selben Tag jemand anders.</summary>
    [Pruefung("test")]
    public static void Fund_14_Ist_der_Leiter_fort_leitet_ein_anderer()
    {
        int geholt = 0; for (int s = 1; s <= 14 && geholt < 3; s++)
        {
            using var k = Jungfrau(s, 10, out var x, jahr: 1985); for (int i = 0; i < 20 && Laeuft(x) && x.Chef.Wo == 0; i++) k.RechneTag(); if (!Laeuft(x) || x.Chef.Wo == 0) continue; var chef = x.Chef; k.Koerperregeln.Verletze(chef.M.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); ((Dictionary<int, DateOnly>)Hole(k, "_lagernot")!)[chef.Nummer] = x.Heute;
            for (int i = 0; i < 8 && Laeuft(x) && chef.Da; i++) { k.RechneTag(); if (Laeuft(x)) Ist.Wahr(x.Chef.Da, "der Leiter ist da"); } if (chef.Heim) geholt++;
        }
        Ist.Wahr(geholt > 0, "er wird geholt");
    }

    /// <summary>Fund 15: Suchen verbraucht keine Nummern, und dieselbe Linie heißt jedes Mal gleich.</summary>
    [Pruefung("test")]
    public static void Fund_15_Gesuchte_Linien_heissen_immer_gleich()
    {
        using var k = TeamHilfe.Kern(); var ich = k.Mitglied(TeamHilfe.Leute(k, 1, 8, TeamHilfe.Neutral)[0], Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete)); ich.Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); var r = k.Gelaende.Route(TeamHilfe.Mittellegi)!; var kopf = Kern.Linien.Plankopf.Von(ich.Wer, k.Eigenschaften);
        string[] Suche() => k.Linienplaner.Vorschlaege(ich.Karte, kopf, new[] { r.Felder[0] }, new[] { r.Felder[^1] }, wieviele: 3).Select(v => v.Linie.Id).ToArray(); var a = Suche(); var b = Suche(); Ist.Wahr(a.Length > 0, "es gibt Vorschläge"); Ist.Folge(a, b, "beim zweiten Mal dieselben Namen"); Ist.Gleich(a.Length, a.Distinct().Count(), "jede hat ihren eigenen"); Ist.Wahr(k.Linienbuch.Leer, "Suchen verbraucht keine Nummer");
    }

    /// <summary>Fund 16: Nach dem Laden stehen bei derselben Frage dieselben Zahlen, auch wenn sich die Leute vorher schon etwas gemerkt hatten.</summary>
    [Pruefung("test")]
    public static void Fund_16_Nach_dem_Laden_dieselben_Zahlen()
    {
        int n = 0; for (int s = 1; s <= 4; s++)
        {
            using var k = TeamHilfe.Kern(1966, s); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(3 * s)); var t = TeamHilfe.Spieler(k, TeamHilfe.Mittellegi, tag, 4, 5, Spielweise.Selbst, TeamHilfe.Neutral); for (int i = 0; i < 60 && t.Frage is null && !t.Fertig; i++) t.Schritt(); if (t.Frage is not { } erste) continue; n++;
            var g = erste.Gruppe; foreach (var l in g.Leute) l.Geher.Eingeuebt = 0; Rufe(t, "Sammle", g, g.Lebende.ToList(), erste.Lage); foreach (var l in g.Leute) l.Geher.Eingeuebt = 1; Setze(t, "Frage", null); Setze(g, "NeuEntscheiden", true); Setze(g, "Anlass", erste.Lage); t.Schritt(); if (t.Frage is not { } f) throw new PruefungFehlt("er wird wieder gefragt");
            static string Zahlen(Spielerfrage q) => string.Join(" ", q.Moeglich.Select((m, i) => $"{m.Art} {m.Stunden:R} {m.Chance:R} {m.Rueckweg:R} {q.Gefahr[i]:R}")); using var neu = Geladen(k); if (neu.Bergtour!.Frage is null) neu.Bergtour.Schritt(); Ist.Gleich(Zahlen(f), Zahlen(neu.Bergtour.Frage!), "dieselben Zahlen");
        }
        Ist.Wahr(n >= 3, "er wird gefragt");
    }

    // ---- Eigene Funde ------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Kein Tod geht verloren: Wer in einer Expedition stirbt, dessen Tod wird gemeldet, oder er gilt als vermisst.</summary>
    [Pruefung]
    public static void Jeder_Tod_wird_gemeldet_oder_vermisst()
    {
        int tote = 0; for (int nr = 1; nr <= 14; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 12, gefahr: 10); while (Laeuft(e)) { e.Tag(); foreach (var x in e.Leute.Where(x => !x.M.Lebt && x.Vermisst is null)) Ist.Wahr(e.Ereignisse.Any(q => q.Kennung is "berg.tot" or "berg.gefunden_tot" && q.Beteiligte.Contains(x.Nummer)), $"Lauf {nr}, Tag {e.TagNr}: vom Tod von Nr. {x.Nummer} weiß niemand ({x.M.Koerper.Ursache})"); }
            tote += e.Leute.Count(x => !x.M.Lebt); foreach (var x in e.Leute) Ist.Wahr(!x.M.Lebt || x.Heim || x.Wo == 0 || x.Vermisst is not null, $"Lauf {nr}: Nr. {x.Nummer} ist noch in Lager {x.Wo}");
        }
        Ist.Wahr(tote > 10, "es sterben welche");
    }

    private sealed class Dieselben : INotfallhelfer
    {
        private readonly Mitglied[] _wer; public Dieselben(Mitglied[] wer) => _wer = wer; public bool HatFunk => true; public Mitglied? Finde(int nr) => _wer.FirstOrDefault(m => m.Nummer == nr);
        public IEnumerable<Nothelfer> Helfer(Bergtour t, Berggruppe g, DateTime jetzt) { yield return new(_wer, jetzt.AddHours(1)); }
    }
    /// <summary>Wer schon zu einem unterwegs ist, bricht nicht gleichzeitig zu einem anderen auf. Keiner steht in zwei Gruppen.</summary>
    [Pruefung("test")]
    public static void Helfer_gibt_es_nur_einmal()
    {
        using var l = NotfalltourTests.Eiger(6, 4); var g = l.Gruppe; var k = l.Kern; var t = (Berggruppe)Rufe(l.Tour, "Spalte", g, g.Lebende.Skip(2).ToList())!; var helfer = TeamHilfe.Leute(k, 2, 8, TeamHilfe.Neutral).Select(nr => k.Mitglied(nr, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Helm), 6)).ToArray(); foreach (var h in helfer) k.Koerperregeln.BeginneTour(h.Koerper, k.Wuerfel, DateOnly.FromDateTime(g.Jetzt), 2000);
        l.Tour.Rettung!.Andere.Add(new Dieselben(helfer)); foreach (var x in new[] { g, t }) { k.Koerperregeln.Verletze(x.Leute[0].Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Rufe(l.Tour, "BeginneNot", x, x.Leute[0], Notart.Liegt); Rufe(l.Tour, "FrageAndere", x, x.Not, x.Leute[0]); } int Zahl(Berggruppe q) => ((System.Collections.ICollection)Hole(q.Not!, "Kommen")!).Count; int kommen = Zahl(g) + Zahl(t); Ist.Wahr(kommen > 0, "sie kommen"); Ist.Gleich(1, kommen, "aber nur zu einem");
        foreach (var x in new[] { g, t }) { Setze(x, "Jetzt", x.Jetzt.AddHours(2)); Rufe(l.Tour, "KommenHelfer", x, x.Not); } foreach (var h in helfer) Ist.Gleich(1, l.Tour.Gruppen.Count(x => x.Leute.Any(m => m.Nummer == h.Nummer)), "jeder steht in genau einer Gruppe");
    }

    /// <summary>Aus den Fragen von FIX-5a: Im Notfall kann der Spieler seinen Sauerstoff abgeben und entscheidet danach weiter.</summary>
    [Pruefung("test")]
    public static void Sauerstoff_abgeben_als_Knopf()
    {
        // Zuerst wird gefragt, ob sie ihn versorgen (RETTUNG), danach kommt der Knopf
        int n = 0; for (int s = 1; s <= 8 && n < 3; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 3, weise: Spielweise.Selbst); if (l.Tour.Fertig) continue; while (l.Tour.Frage is { } alt) l.Tour.Antworte(alt.Rat.Nr); var ich = l.Gruppe.Leute[0]; var wen = l.Gruppe.Leute[1]; for (int i = 0; i < 2; i++) ich.Koerper.Sauerstoff.Lade(); l.Kern.Koerperregeln.Verletze(wen.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Setze(wen.Koerper, "OedemHoehe", 3500.0);
            Notfallfrage? f = null; for (int i = 0; i < 30 && f is null; i++) { if (l.Tour.Notfrage is { } q) { if (q.Moeglich.Any(m => m.Was == Nothandlung.Versorgen)) { l.Tour.AntworteNotfall(0); continue; } f = q; break; } if (l.Tour.Frage is { } z) l.Tour.Antworte(z.Rat.Nr); else l.Tour.Schritt(); } if (f is null || f.Opfer.Nummer != wen.Nummer) continue; n++;
            int knopf = f.Moeglich.ToList().FindIndex(m => Notfalltexte.Schluessel(m.Was) == "notfall.was_sauerstoff"); Ist.Wahr(knopf >= 0, "der Knopf ist da"); double vor = ich.Koerper.Sauerstoff.Summe; l.Tour.AntworteNotfall(knopf); Ist.Wahr(wen.Koerper.Sauerstoff.Summe > 0 && wen.Koerper.Flasche, "er hat jetzt eine Flasche und nimmt sie"); Ist.Wahr(Math.Abs(vor - ich.Koerper.Sauerstoff.Summe - Sauerstoff.Voll) < 1e-6, "eine weniger beim Spieler");
            for (int i = 0; i < 5 && l.Tour.Notfrage is null && l.Tour.Schritt(); i++) { } Ist.Wahr(l.Tour.Notfrage is { } danach && danach.Moeglich.All(m => Notfalltexte.Schluessel(m.Was) != "notfall.was_sauerstoff"), "danach entscheidet er weiter, der Knopf ist weg");
        }
        Ist.Wahr(n > 0, "er wird gefragt"); foreach (string sprache in new[] { "de", "en" }) { var texte = JsonNode.Parse(File.ReadAllText(Path.Combine(TextOrdner(), sprache + ".json")))!.AsObject(); Ist.Wahr(texte["notfall.was_sauerstoff"] is not null, sprache + " hat den Text"); }
    }
    private static string TextOrdner() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d is not null) { foreach (string p in new[] { Path.Combine(d.FullName, "texte"), Path.Combine(d.FullName, "spiel", "texte") }) if (File.Exists(Path.Combine(p, "de.json"))) return p; d = d.Parent; } string hier = Path.Combine(Directory.GetCurrentDirectory(), "..", "texte"); return hier; }

    /// <summary>Aus den Fragen von FIX-5a: Wer mit einem festen Partner beginnt, für den gilt er gleich als fester Seilpartner, auch nach dem Laden.</summary>
    [Pruefung("test")]
    public static void Fester_Partner_zum_Start()
    {
        using var k = KletterHilfe.Neu(1); var w = k.BeginneKarriere(new Karriereangaben(160)); var namen = w.Bestand.Lebende.ToDictionary(p => p.Nummer, p => p.Name); int Nr(string n) => namen.First(p => p.Value == n).Key; int a = Nr("Alberto Rabasa"), b = Nr("Ernesto Navales"), c = Nr("Roy Robson"), d = Nr("Joseph Fitch");
        Ist.Wahr(k.Seilpartner.Fest(a, b), "die feste Seilschaft gilt sofort"); Ist.Wahr(!k.Seilpartner.Fest(c, d), "Bekannte noch nicht"); using var g = Geladen(k); Ist.Wahr(g.Seilpartner.Fest(b, a), "auch nach dem Laden");
    }

    /// <summary>Nachtrag aus FIX-5b: Auch andere Teams mit Lagern kennen Rivalen, Zuschauer und den Block im Kopf, vor und nach dem Laden.</summary>
    [Pruefung("test")]
    public static void Andere_Teams_mit_Lagern_kennen_Rivalen_und_Zuschauer()
    {
        using var k = TeamHilfe.Kern(1966, 4); var tag = new DateOnly(1966, 7, 1); var x = k.BeginneMitAnderen(tag, false);
        Team Lege(Zielart will) { var l = k.Zufallsteam(Guggi, 6, 1966, Vorlagenstufe.SehrGut).Select(q => { k.Koerperregeln.BeginneTour(k.Koerper(q.Nummer), k.Wuerfel, tag, 2300); var m = k.Mitglied(q.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6); m.Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); return m; }).ToArray(); return k.LegeExpeditionAn(l[0].Nummer, l, new HashSet<int>(), Guggi, tag, 40, will: will) ?? throw new PruefungFehlt("kein Platz für Lager"); }
        void Stimmt(Expedition e, bool rivale, string wann)
        {
            Ist.Wahr(e.RivaleDa is not null && e.RivaleVorne is not null && e.ZuschauerBei is not null && e.GiltAlsUnmoeglich is not null, wann + ": alles ist verbunden"); Ist.Gleich(rivale, e.RivaleDa!(e), wann + ": Rivale"); Ist.Gleich(rivale, e.ZuschauerBei!(e, 0), wann + ": Leute in der Nähe"); Ist.Wahr(!e.RivaleVorne!(e), wann + ": keiner ist weiter oben"); Ist.Wahr(!e.GiltAlsUnmoeglich!(e, true), wann + ": die Jungfrau gilt nicht als unmöglich"); Ist.Wahr(e.Leute.All(e.HaeltFuerMoeglich), wann + ": sie trauen es sich zu");
        }
        var a = Lege(Zielart.AlsErster); Stimmt(a.Expedition!, false, "allein"); var b = Lege(Zielart.AlsErster); Stimmt(a.Expedition!, true, "zu zweit"); Stimmt(b.Expedition!, true, "die anderen"); for (int i = 0; i < 3; i++) k.NeuerTagAmBerg(x.Heute.AddDays(1));
        using var g = Geladen(k); foreach (var t in g.Gemeinschaft!.Teams.Where(t => t.Expedition is not null)) Ist.Wahr(t.Expedition!.RivaleDa?.Invoke(t.Expedition) == true && t.Expedition.ZuschauerBei is not null && t.Expedition.GiltAlsUnmoeglich is not null, "auch nach dem Laden"); foreach (var q in new[] { k, g }) for (int i = 0; i < 4; i++) q.NeuerTagAmBerg(q.Gemeinschaft!.Heute.AddDays(1)); Ist.Gleich(Stand(k), Stand(g), "und es geht gleich weiter");
    }

    // ---- Der Suchlauf selbst ------------------------------------------------------------------------------------------------------------------------------------

    private static void Suche(string art, int ab, int zahl) { for (int nr = ab; nr < ab + zahl; nr++) { GC.Collect(); var e = Zufallslauf.Einer(art, nr); Ist.Wahr(e.Fehler is null, $"{art} {nr}: {e.Fehler} @ {e.Wo}"); } }
    /// <summary>Ein kleiner Teil des Suchlaufs. Mehr davon: dotnet run -- zufall expedition --zahl 200.</summary>
    [Pruefung("test")]
    public static void Zufaellige_Expeditionen() => Suche("expedition", 1, 3);
    [Pruefung("test")]
    public static void Zufaellige_Touren_in_Szenen() => Suche("szenen", 0, 12);
    /// <summary>Derselbe Lauf mit und ohne Laden dazwischen endet gleich.</summary>
    [Pruefung("test")]
    public static void Mit_und_ohne_Laden_dasselbe() { Suche("zwilling-szenen", 0, 6); Suche("zwilling-expedition", 1, 2); }
}
