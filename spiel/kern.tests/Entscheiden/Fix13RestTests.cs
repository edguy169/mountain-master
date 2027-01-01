using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>FIX-13 Teil A, was noch keine Prüfung hatte.</summary>
public static class Fix13RestTests
{
    private static object? Rufe(object o, string was, params object?[] w) => Karriere.Fix11.Innen.Rufe(o, was, w);
    private const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE";

    private static Spielkern Jungfrau(long saat, int zahl, out Expedition x, bool kennt)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, saat); var tag = new DateOnly(1966, 7, 1); var l = new List<Mitglied>();
        foreach (var kl in k.Zufallsteam(Guggi, zahl, 1966, Vorlagenstufe.SehrGut))
        {
            k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6);
            l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Vertraut = m.Vertraut, Mag = m.Mag }); if (kennt) l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); else l[^1].Karte!.Lerne(k.Gelaende!.Route(Guggi)!.Felder, 3);
        }
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, Linie.Aus(k.Gelaende!.Route(Guggi)!), tag) ?? throw new PruefungFehlt("kein Plan"); x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, 2); return k;
    }

    /// <summary>Fund 4: Auch ein sehr starker Kletterer mit starken Nerven bleibt allein am Seil, wenn er eines hat und nichts anderes wollte.</summary>
    [Pruefung]
    public static void Auch_der_Beste_bleibt_allein_am_Seil()
    {
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 1980, 7001); var u = Unterwegs.Baue(JahrTests.Daten, welt); var g = welt.Gelaende; var tag = new DateOnly(1980, 9, 5); var v = new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(JahrTests.Daten["lager"]), new Entscheidungsregeln(JahrTests.Daten["entscheiden_am_berg"])); int zahl = 0, ohne = 0;
        foreach (var st in g.Routen.Where(x => x.Felder.Length > 20 && x.WertFels >= 6).Take(40).SelectMany(x => Weg.Auf(g, x, BewegungHilfe.Regeln, false, welt.Jahr.Steht).Stellen).Where(x => x.Klettern && x.ZumAbseilen && x.Wert is 5 or 6 or 7).Take(60))
        {
            var k = new Kletterer { Nummer = 1, Geburtstag = new DateOnly(1950, 1, 1), Koennen = Enumerable.Repeat((byte)10, 10).ToArray() }; var ko = new Kern.Koerper(k, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, new Zufall(1)); var m = new Mitglied(new Geher(k, ko, Ausstattung.Neueste(welt.Jahr, Teil.Seil, Teil.Felssicherung, Teil.Helm)) { KenntWeg = true, NurFrei = true }, Wesen.Keines);
            if (v.Stelle(new[] { m }, st, Technik.Ueblich, tag.ToDateTime(new TimeOnly(10, 0))) is not { } b) continue; zahl++; if (b.Wie.Seil == Seilart.OhneSeil) ohne++;
        }
        Ist.Wahr(zahl > 0, "steile schwere Stellen"); Ist.Gleich(0, ohne, $"ohne Seil von {zahl} Stellen");
    }

    /// <summary>Fund 35: Auch auf der Expedition lernt man im Vorbeigehen, was neben der Route liegt.</summary>
    [Pruefung]
    public static void Auf_der_Expedition_lernt_man_was_neben_der_Route_liegt()
    {
        using var k = Jungfrau(5, 4, out var x, false); var m = x.Leute.First(l => !l.Hochtraeger).M; var route = k.Gelaende!.Route(Guggi)!.Felder.ToHashSet(); int Neben() => Enumerable.Range(0, k.Gelaende!.N).Count(f => !route.Contains(f) && !m.Karte!.Grau(f));
        int vorher = Neben(); for (int t = 0; t < 12 && x.Stand == Expeditionsstand.Laeuft; t++) x.Berg.Gegangen(m, 0, 1, x.Heute.AddDays(t)); Ist.Wahr(Neben() > vorher, $"vorher {vorher}, nachher {Neben()} Felder neben der Route");
        int[] Schon(Spielkern q) => (int[])Karriere.Fix11.Innen.Feld<object>(Karriere.Fix11.Innen.Feld<Expeditionskarte>(q, "_expeditionskarte"), "SchonGegangen"); using var b = KletterHilfe.Neu(1); b.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Speicherstand()))!); Ist.Wahr(Schon(k).Length > 0 && Schon(k).SequenceEqual(Schon(b)), "nach dem Laden weiß er, was er schon gelernt hat");
    }

    /// <summary>Fund 52: Wer vormittags schon am Schlafplatz ist, geht weiter, wenn es sich bei Tag ausgeht. Am Nachmittag bleibt er.</summary>
    [Pruefung]
    public static void Vormittags_legt_sich_keiner_hin()
    {
        using var k = BergtourTests.Kern(81, 2, 7, BergtourTests.Westflanke); var t = k.Bergtour!; var g = t.Gruppen[0]; for (int n = 0; n < 60 && t.Schritt() && g.Stelle < g.Weg.Stellen.Count * 2 / 3; n++) { } Ist.Wahr(!g.Abwaerts && g.Stelle > 0, "sie sind unterwegs"); var leute = g.Leute;
        Ist.Wahr(leute.All(l => l.Koerper.Hoehenkrankheit < .5), "niemand hat Kopfweh"); var tag = g.Jetzt.Date; var plan = Karriere.Fix11.Innen.Feld<IDictionary<int, int>>(g, "Nachtplan"); plan.Clear(); plan[g.Stelle] = 1;
        bool Um(double uhr) { typeof(Berggruppe).GetProperty("Jetzt")!.GetSetMethod(true)!.Invoke(g, new object[] { tag.AddHours(uhr) }); return (bool)Rufe(t, "FruehGenug", g, leute)!; }
        Ist.Wahr(Um(8), "um acht gehen sie weiter"); Ist.Wahr(!Um(16), "um vier bleiben sie"); Ist.Wahr(!Um(2), "nachts auch");
    }

    /// <summary>Fund 58: Fixseile gehören zur Expedition mit Lagern. Dort hängen sie, sobald der Weg vorbereitet wird. Auf einer Tour ohne Lager verlangt die Packliste keine.</summary>
    [Pruefung]
    public static void Fixseile_legt_wer_den_Weg_vorbereitet()
    {
        using var k = Jungfrau(6, 4, out var x, true); var karte = Karriere.Fix11.Innen.Feld<Expeditionskarte>(k, "_expeditionskarte"); int lager = -1; Stelle[] Steil(int l) => karte.Hinauf.Stellen.Skip(karte.Lager[l - 1]).Take(karte.Lager[l] - karte.Lager[l - 1]).Where(s => s.Klettern).ToArray(); for (int l = 1; l < karte.Lager.Length && lager < 0; l++) if (Steil(l).Length > 0) lager = l; Ist.Wahr(lager > 0, "eine Etappe mit Klettern");
        var st = Steil(lager); int Haengen() => st.Count(s => k.Unterwegs.Fixseile.Liegt(s)); int vorher = Haengen(); Rufe(karte, "HaengeSeile", karte.Felder(lager - 1, lager), lager, x.Heute); Ist.Wahr(vorher < st.Length, $"vorher hängen {vorher} von {st.Length}"); Ist.Gleich(st.Length, Haengen(), "danach hängen alle");
        var auf = Weg.Auf(k.Gelaende!, k.Gelaende!.Route(BergtourTests.Nordwand)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); double Seile(Stil s) => k.Lagerplaner.Packliste.Baue(Kern.Packliste.Felder(auf, k.Unterwegs.Rechnung, x.Heute), Kern.Packliste.Felder(auf.Hinunter(), k.Unterwegs.Rechnung, x.Heute), new[] { (8.0, 8.0), (8.0, 8.0) }, 1966, s).Zeilen.Where(z => z.Teil == Kern.Packliste.Fixseil).Sum(z => (double)z.Menge);
        foreach (var s in new[] { Stil.AlleinOhneSeil, Stil.Allein, Stil.Alpinstil }) Ist.Gleich(0.0, Seile(s), s + " braucht keine"); Ist.Wahr(Seile(Stil.Belagerung) > 0, "die Belagerung schon");
    }

    /// <summary>Fund 60: Wer dabei ist, wenn auf der Expedition einer schwer verunglückt, hilft erst. Der Schreck kommt am Abend.</summary>
    [Pruefung("test")]
    public static void Der_Schreck_wartet_bis_geholfen_ist()
    {
        int abends = 0, unfaelle = 0; var falsch = new List<string>(); for (int nr = 0; nr < 30; nr++)
        {
            var wartet = new HashSet<int>(); var e = Leiten.ExpeditionTests.Neu(nr, 8, 0, gefahr: 12, ziel: Zielgewicht.Traum); for (int t = 0; t < 60 && e.Stand == Expeditionsstand.Laeuft; t++)
            {
                e.Ereignisse.Clear(); e.Tag(); var schwer = e.Ereignisse.Where(x => x.Kennung == "berg.verletzt_schwer").ToArray(); unfaelle += schwer.Length; abends += e.Ereignisse.Count(x => x.Kennung is "berg.schreck" or "berg.schock" && Math.Abs(x.Uhr - 19) < .01);
                foreach (var l in e.Leute.Where(l => l.M.Lebt && l.Da)) { if (l.M.Gemuet.Wartend != Reaktion.Nichts && wartet.Contains(l.Nummer)) falsch.Add($"Lauf {nr}, Tag {t}: {l.Nummer} wartet noch"); if (l.M.Gemuet.Wartend == Reaktion.Nichts || e.Ereignisse.Any(x => x.Kennung is "berg.schreck" or "berg.schock" && x.Beteiligte.Contains(l.Nummer))) wartet.Remove(l.Nummer); else wartet.Add(l.Nummer); }
            }
        }
        Ist.Wahr(unfaelle > 5 && abends > 0, $"{unfaelle} Unfälle, {abends} mal abends erschrocken"); Ist.Gleich(0, falsch.Count, string.Join("; ", falsch.Take(3)));
    }

    /// <summary>Fund 108: Nach einer Teilung rechnet erst die eine und dann die andere Gruppe. Erzählt wird trotzdem in der Reihenfolge der Uhr.</summary>
    [Pruefung("test")]
    public static void Erzaehlt_wird_nach_der_Uhr()
    {
        int saetze = 0; var falsch = new List<string>(); for (int s = 0; s < 6; s++)
        {
            using var k = BergtourTests.Kern(900 + s, 4, 5 + s % 3, s % 2 == 0 ? BergtourTests.Nordwand : BergtourTests.Westflanke, Spielweise.Selbst); k.BeginneSzenen(); for (int n = 0; n < 400 && k.Szenen!.Weiter() is { } z; n++) { DateTime? da = null; foreach (var x in z.Saetze) { var um = x.Tag.ToDateTime(TimeOnly.MinValue).AddHours(x.Um); saetze++; if (da is { } v && um < v.AddMinutes(-1)) falsch.Add($"Saat {s}, Szene {z.Nr}: {x.Kennung} um {um:HH:mm} nach {v:HH:mm}"); da = um; } if (z.Wahlen.FirstOrDefault(q => q.Geht) is not null) k.Szenen.Waehle(MountainMaster.Tests.Szenen.Szenentouren.Rat(z)); }
        }
        Console.WriteLine($"  {saetze} Sätze"); Ist.Wahr(saetze > 50, "genug Sätze: " + saetze); Ist.Gleich(0, falsch.Count, string.Join("; ", falsch.Take(5)));
    }
}
