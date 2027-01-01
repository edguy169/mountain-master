using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Bewegung;

/// <summary>Hinüberpendeln (P346): der King Swing und alle anderen Pendel am El Capitan.</summary>
public static class PendelTests
{
    private const string Nose = "ROUTE_EL_CAPITAN_THE_NOSE", Hinunter = "MM_NEU_EL_CAPITAN_EAST_LEDGES";
    private static readonly DateOnly Tag = new(1963, 6, 10);
    private static Bewegungsregeln Regeln => BewegungHilfe.Regeln;
    private static Weg Auf(Gelaende g, string route = Nose) => Weg.Auf(g, g.Route(route)!, Regeln);
    private static Stelle King(Weg w) => w.Stellen.Single(s => s.Pendel?.Name == Pendel.KingSwing);

    // ---- Die Bewegung ------------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Der_King_Swing_geht_mit_Pendel()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 1963); var g = u.Rechnung.G; var st = King(Auf(g)); var p = st.Pendel!; var r = Regeln.Pendeln;
        Ist.Wahr(!g.SindNachbarn(p.Von, p.Nach) && g.Z[p.Nach] < g.Z[p.Von], "die beiden Felder berühren sich nicht, und drüben ist es tiefer"); Ist.Gleich(5, st.Wert, "bis 30 m ist es eine Stelle mit 5"); Ist.Wahr(st.FeldVon == p.Von && st.FeldBis == p.Nach && st.Glieder.Length == 1, "vom Boot Flake zur Eagle Ledge");
        Ist.Folge(new[] { 3, 3, 4, 4, 5, 5 }, new[] { 1, 10, 10.1, 20, 20.1, 30 }.Select(r.Wert).ToArray(), "3, 4 und 5 nach der Weite");
        var zwei = new[] { BewegungHilfe.Mensch(5, u.Welt.Jahr), BewegungHilfe.Mensch(6, u.Welt.Jahr) }; var wie = new Vorgehen(); var plan = u.Plane(zwei, st, wie, Tag, 10); Ist.Wahr(plan.Geht, "es geht: " + plan.Hindernis);
        var vorn = plan.Leute.Single(k => k.Vorn); Ist.Wahr(ReferenceEquals(vorn.Wer, zwei[1]) && vorn.Wuerfelt && !plan.Leute.Single(k => !k.Vorn).Wuerfelt, "der Bessere pendelt, der andere lässt sich ohne Wurf hinüber");
        BewegungHilfe.Nahe(Regeln.Klappt(vorn.Punkte.Summe), vorn.Klappt, 1e-9, "die Chance kommt aus der normalen Tabelle"); BewegungHilfe.Nahe(6 - 5, vorn.Punkte.Summe, .6, "Können minus 5"); BewegungHilfe.Nahe(50 / 60.0, plan.Stunden, 1e-9, "20 Minuten ablassen, 10 pendeln, 20 für den Zweiten"); Ist.Gleich(0.0, plan.HakenVerbraucht, "Haken braucht es keine");
        // Würfeln und Fragen passen zusammen
        var w = new Zufall("king swing"); int klappt = 0, daneben = 0, schlaegtAn = 0; const int n = 4000;
        for (int i = 0; i < n; i++)
        {
            BewegungHilfe.Heile(zwei, u.Welt.Jahr); var lauf = new Stellenlauf { Verfehlt = false }; var e = u.Versuche(zwei, st, wie, Tag, 10, w, lauf);
            if (e.Ausgang == Ausgang.Geschafft) { klappt++; BewegungHilfe.Nahe(50 / 60.0, e.Stunden, 1e-9, "Dauer"); Ist.Gleich(p.Nach, e.Stuecke[0].FeldBis, "drüben"); continue; }
            if (e.Ausgang == Ausgang.Unfall) continue; BewegungHilfe.Nahe(.5, e.Stunden, 1e-9, "Ablassen und ein Versuch"); Ist.Gleich(p.Von, e.Stuecke[0].FeldBis, "wieder am Stand"); Ist.Gleich(zwei[1].Wer.Nummer, e.Wer!.Wer.Nummer, "nur der Vordere");
            if (e.Ausgang == Ausgang.Sturz) { schlaegtAn++; var f = e.Stuecke[1].Unfaelle.Single(x => x.Ursache == Unfallursache.Sturz); Ist.Wahr(f.Hergang == Hergang.PendelAngeschlagen && f.Gehalten, "er schlägt an, das Seil hält"); } else daneben++;
            BewegungHilfe.Nahe((10 + 20) / 60.0, u.Plane(zwei, st, wie, Tag, 10, lauf).Stunden, 1e-9, "beim zweiten Mal hängt er schon unten");
        }
        BewegungHilfe.Nahe(vorn.Klappt, klappt / (double)n, .03, "so oft klappt es wirklich"); Ist.Wahr(daneben > 0 && schlaegtAn > 0, $"{daneben} mal daneben, {schlaegtAn} mal angeschlagen");
        Console.WriteLine($"       King Swing mit Können 6: {vorn.Klappt * 100:0} % beim ersten Versuch, daneben {daneben * 100.0 / n:0} %, angeschlagen {schlaegtAn * 100.0 / n:0} %");
    }

    [Pruefung]
    public static void Ohne_Seil_ohne_Sicherung_und_zurueck_geht_es_nicht()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 1963); var weg = Auf(u.Rechnung.G); var st = King(weg); Geher Mensch(params string[] ohne) { var m = BewegungHilfe.Mensch(7, u.Welt.Jahr); foreach (string t in ohne) m.Ausstattung[t] = null; return m; }
        bool Geht(IReadOnlyList<Geher> l, Stelle s, Vorgehen? v = null) => u.Frage(l, s, v ?? new Vorgehen(), Tag, 10).Hindernis == Hindernis.Keins;
        var zwei = new[] { Mensch(), Mensch() }; Ist.Wahr(Geht(zwei, st), "zu zweit mit allem"); Ist.Wahr(!Geht(new[] { Mensch(Teil.Seil), Mensch(Teil.Seil) }, st), "nicht ohne Seil"); Ist.Wahr(!Geht(zwei, st, new Vorgehen { Seil = Seilart.OhneSeil }) && !Geht(zwei, st, new Vorgehen { Seil = Seilart.Gleichzeitig }), "nicht, ohne dass einer sichert");
        Ist.Wahr(Geht(new[] { Mensch() }, st) && !Geht(new[] { Mensch(Teil.Felssicherung) }, st), "allein nur mit eigener Sicherung"); BewegungHilfe.Nahe(.5, u.Plane(new[] { Mensch() }, st, new Vorgehen(), Tag, 10).Stunden, 1e-9, "allein 30 Minuten");
        // Zurück nur, wo noch ein Seil hängt, auch nicht abgeseilt
        var her = weg.Zurueck().Stellen[weg.Stellen.Count - 1 - st.Nr]; Ist.Wahr(her.Pendel is { Zurueck: true } && her.FeldVon == st.FeldBis && her.FeldBis == st.FeldVon, "derselbe Schwung umgekehrt"); Ist.Wahr(!Geht(zwei, her) && u.SeileAb(zwei, her, Tag, 10, new Zufall(1)).Ausgang == Ausgang.NichtMoeglich, "ohne Seil nicht zurück");
        u.Fixseile.Lege(st, Tag); Ist.Wahr(Geht(zwei, her, new Vorgehen { AmFixseil = true, Abwaerts = true }), "mit hängendem Seil schon"); BewegungHilfe.Nahe(40 / 60.0, u.Plane(zwei, her, new Vorgehen { AmFixseil = true }, Tag, 10).Stunden, 1e-9, "je 20 Minuten");
    }

    [Pruefung]
    public static void Zu_weit_zu_flach_und_nach_oben_geht_nicht()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite); var r = Regeln.Pendeln; var netz = Pendelnetz.Von(g, r); int zahl = 0, flach = 0, weit = 0; double Weit(int a, int b) => Math.Sqrt(Math.Pow((double)g.X[a] - g.X[b], 2) + Math.Pow((double)g.Y[a] - g.Y[b], 2));
        var inRouten = g.Routen.SelectMany(x => x.Pendel.Select(p => p.Als(x))).Select(p => (p.Von, p.Nach)).ToHashSet();
        foreach (var p in netz.Values.SelectMany(l => l))
        {
            zahl++; Ist.Wahr(g.Steil[p.Von] >= 60 && p.SeitlichM is > 0 and <= 30 && p.TieferM > 0 && g.Z[p.Nach] < g.Z[p.Von] && !g.SindNachbarn(p.Von, p.Nach), $"{p} hält sich an die Regel"); if (inRouten.Contains((p.Von, p.Nach))) continue;
            Ist.Wahr(r.Von(g, p.Nach, p.Von) is null, "nach oben geht es nicht"); Ist.Wahr(r.Haelt(g, p.Nach), "drüben ist ein Riss oder Absatz");
        }
        for (int a = 0; a < g.N; a += 7) foreach (int b in g.FelderInDerNaehe(g.X[a], g.Y[a], 120)) { if (g.Steil[a] < 60) { flach++; Ist.Wahr(r.Von(g, a, b) is null, "in flachem Gelände nicht"); } else if (Weit(a, b) > 60 && r.Von(g, a, b) is { } p) { weit++; Ist.Wahr(p.SeitlichM <= 30, "nie weiter als 30 m"); } }
        Ist.Wahr(zahl > 100 && flach > 1000, $"{zahl} mögliche Pendel, {flach} flache Paare geprüft"); int boot = King(Auf(g)).FeldVon;
        var zuWeit = Enumerable.Range(0, g.N).First(f => g.Fels[f] >= 3 && g.Steil[f] >= 60 && Weit(boot, f) is > 120 and < 300 && g.Z[f] < g.Z[boot] && g.Z[f] > g.Z[boot] - 30); Ist.Wirft<ArgumentException>(() => Weg.Ueber(g, new[] { boot, zuWeit }, Regeln), "ein Weg über 120 m Wand geht nicht");
        Console.WriteLine($"       Im Yosemite gibt es {zahl} Stellen, an denen man pendeln könnte, ohne dass eine Route es tut");
    }

    // ---- Karte und Weg -----------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Neun_Routen_am_El_Capitan_haben_Pendel_und_andere_Karten_laden_wie_bisher()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite); var mit = g.Routen.Where(r => r.Pendel.Length > 0).ToArray(); Ist.Folge(new[] { "Grape Race", "Mirage", "Never Never Land", "North America Wall", "Quo Vadis", "Regular Northwest Face", "South Face", "The Nose", "The Prow" }, mit.Select(r => r.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray(), "die aus dem Auftrag, bei Cosmos, Neptune und South Seas liegen Stand und Ziel seit KARTEN-S im selben Feld, dazu Half Dome seit KARTEN-S 3, Mount Watkins und The Prow seit KARTEN-S 4");
        Ist.Gleich(2, g.Route(Nose)!.Pendel.Length, "an der Nose zwei"); int boot = King(Auf(g)).FeldVon, eagle = King(Auf(g)).FeldBis; Ist.Wahr(g.X[eagle] < g.X[boot] && g.Z[eagle] < g.Z[boot], "Eagle Ledge liegt links vom Boot Flake und tiefer"); var camp = g.Orte.Single(o => o.Name == "Camp IV"); Ist.Wahr(camp.X < g.X[boot] && g.Route(Nose)!.Felder.Contains(camp.Feld), "Camp IV auch links und auf der Nose");
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 1))
        {
            var w = Auf(g, r.Id); Ist.Folge(r.Felder, w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(), r.Name + ": jedes Feld genau einmal"); Ist.Gleich(r.Pendel.Length, w.Stellen.Count(s => s.Pendel is not null), r.Name + ": je Pendel eine Stelle"); BewegungHilfe.Nahe(g.Z[r.Felder[^1]] - g.Z[r.Felder[0]], w.Stellen.Sum(s => s.Hoehenmeter), 1, r.Name + ": Höhenmeter");
            for (int i = 1; i < w.Stellen.Count; i++) if (w.Stellen[i].Pendel is null && w.Stellen[i - 1].FeldBis != w.Stellen[i].FeldVon) Ist.Wahr(g.SindNachbarn(w.Stellen[i - 1].FeldBis, w.Stellen[i].FeldVon), r.Name + ": keine andere Lücke");
        }
        Ist.Wahr(Probenhilfe.Gelaende(Ort.Eiger).Routen.All(r => r.Pendel.Length == 0), "am Eiger steht noch keins");
    }

    [Pruefung]
    public static void Nach_dem_Pendel_fuehrt_der_Rueckzug_gerade_hinunter()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        foreach (var r in g.Routen.Where(r => r.Pendel.Length > 0))
        {
            var auf = Auf(g, r.Id); int erstes = auf.Stellen.First(s => s.Pendel is not null).Nr;
            for (int vor = 1; vor <= auf.Stellen.Count; vor++)
            {
                var ab = auf.Zurueck(vor); int an = auf.Stellen.Count - vor; if (vor <= erstes) { Ist.Wahr(ReferenceEquals(ab, auf.Zurueck()), "davor einfach zurück"); continue; }
                Ist.Gleich(auf.Stellen[vor - 1].FeldBis, ab.Stellen[an].FeldVon, $"{r.Name} vor Stelle {vor}: es geht dort los, wo sie stehen"); Ist.Gleich(r.Felder[0], ab.Stellen[^1].FeldBis, "und bis zum Einstieg"); double hoch = 0;
                for (int i = an; i < ab.Stellen.Count; i++) { var s = ab.Stellen[i]; Ist.Wahr(s.Pendel is null, "nie über ein Pendel zurück"); if (i > an) Ist.Wahr(g.SindNachbarn(ab.Stellen[i - 1].FeldBis, s.FeldVon), "ohne Lücke"); for (int k = 1; k < s.Glieder.Length; k++) hoch = Math.Max(hoch, (double)g.Z[s.Glieder[k].Feld] - g.Z[s.Glieder[k - 1].Feld]); }
                Ist.Wahr(hoch < 60, $"{r.Name}: beim Abseilen {hoch:0} m hinauf"); Ist.Wahr(ReferenceEquals(ab, auf.Zurueck(vor)), "einmal gesucht, dann gemerkt");
            }
            Ist.Wahr(ReferenceEquals(auf.Zurueck(auf.Stellen.Count, _ => true), auf.Zurueck()), "hängen überall Seile, geht es denselben Weg zurück"); Ist.Wahr(auf.Abgeseilt().Stellen.All(s => s.Pendel is null && (s.Abseilen || !s.Klettern)), "und wer abseilt, pendelt nie");
            Ist.Gleich(r.Felder[0], Weg.Auf(g, r, Regeln, true).Stellen[^1].FeldBis, "als Abstieg gewählt geht sie auch");
        }
    }

    // ---- Touren --------------------------------------------------------------------------------------------------------------------------------

    private static Spielkern Kern(int saat, int jahr = 1963) { var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Yosemite).Ok, "Gegend"); k.BaueWelt(jahr, saat); return k; }
    private static Bergtour Los(Spielkern k, bool frei = false, int koennen = 7, int vorDemSwing = 0)
    {
        var g = k.Gelaende!; var auf = Weg.Auf(g, g.Route(Nose)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); if (vorDemSwing > 0) { var f = g.Route(Nose)!; int boot = f.Pendel.First(p => p.Name == Pendel.KingSwing).Glied; auf = Weg.Ueber(g, f.Felder[(boot + 1 - vorDemSwing)..], k.Unterwegs.Regeln, k.Welt.Jahr.Steht); } var tag = new DateTime(k.Welt.Jahr.Jahr, 6, 1); while (!Wetter.GuterTag(k.Welt.Wetter.Tag(k.Welt.Zone, 2100, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
        var t = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 6, Ausgangspunkt = auf.Stellen[0].FeldVon }); var gr = new Berggruppe { Auf = auf, Ab = Weg.Auf(g, g.Route(Hinunter)!, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.AddHours(6), Nachziehen = true, Frei = frei };
        for (int i = 0; i < 2; i++) { var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, (Vorlagenstufe)koennen), k.Welt.Jahr.Jahr).Fertig(k.Kartei, k.Wuerfel); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Helm, Teil.Felssicherung, Teil.Trittleitern, Teil.Steigklemmen, Teil.Nachzug, "biwaksack", "schlafsack", "schlafplatz"), 11); m.Karte!.Lerne(Enumerable.Range(0, g.N).Where(f => g.Wand[f] > 0), 3); m.Ziel = Zielgewicht.Gross; m.Rationen = 10; m.Geher.KenntWeg = true; gr.Leute.Add(m); }
        t.Beginne(gr); return t;
    }
    private static void Lauf(Bergtour t) { int n = 0; while (t.Schritt()) Ist.Wahr(++n < 3000, "hört nicht auf"); }
    private static Berggruppe Eins(Bergtour t) => t.Gruppen[0];
    /// <summary>Steht vor dem King Swing.</summary>
    private static bool AmKingSwing(Bergtour t) => Eins(t) is { Abwaerts: false } g && g.Naechste.Pendel?.Name == Pendel.KingSwing;

    [Pruefung]
    public static void Eine_Tour_auf_der_Nose_1963_mitten_im_Pendel_gespeichert()
    {
        for (int saat = 1; saat <= 60; saat++)
        {
            using var a = Kern(saat); var ta = Los(a, koennen: 6); int n = 0; while (!(AmKingSwing(ta) && Eins(ta).Seile.Any(s => s.Lauf.Versuche > 0)) && ta.Schritt()) Ist.Wahr(++n < 3000, "hört nicht auf"); if (ta.Fertig) continue;       // beim ersten Mal geklappt oder vorher umgekehrt
            string text = JsonSerializer.Serialize(a.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Betrete(Ort.Yosemite); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
            Ist.Gleich(1, Eins(b.Bergtour!).Seile[0].Lauf.Versuche, "ein Versuch ist schon vorbei"); Lauf(ta); Lauf(b.Bergtour!); Ist.Gleich(ta.Verlauf.Speichern().ToJsonString(), b.Bergtour!.Verlauf.Speichern().ToJsonString(), "und es geht genauso weiter");
            if (!Eins(ta).WarOben) continue; var v = ta.Verlauf; Ist.Gleich(2, v.Stuecke.Count(s => s.Art == Fortbewegung.Pendeln && s.Geschafft), "zwei Pendel, an den Stovelegs und am King Swing"); var e = ta.Ereignisse.Select(x => x.Kennung).ToList(); Ist.Wahr(e.Contains("berg.king_swing") && e.Contains("berg.pendel_hinueber"), "und davon wird erzählt");
            Ist.Wahr(a.Tourwertung.Rechne(v).Leute.SelectMany(l => l.Leistungen).SelectMany(l => l.Gipfel).All(x => !x.Frei), "frei war das nicht"); Console.WriteLine($"       Nose 1963, Lauf {saat}: oben nach {(Eins(ta).ObenUm!.Value - Eins(ta).Beginn).TotalHours:0} Stunden, {v.Stuecke.Count(s => s.Art == Fortbewegung.Pendeln)} Versuche an beiden Pendeln"); return;
        }
        throw new PruefungFehlt("in 60 Läufen griff am King Swing keiner daneben und kam dann hinauf");
    }

    [Pruefung]
    public static void Wer_nach_dem_King_Swing_umkehrt_kommt_hinunter()
    {
        int unten = 0; var kehreUm = typeof(Bergtour).GetMethod("KehreUm", BindingFlags.NonPublic | BindingFlags.Instance)!;
        for (int saat = 1; saat <= 12 && unten < 3; saat++)
        {
            using var k = Kern(saat, 1975); var t = Los(k); int n = 0, swing = King(Eins(t).Auf).Nr; while (Eins(t) is { Abwaerts: false } x && x.Stelle != swing + 2 && t.Schritt()) Ist.Wahr(++n < 3000, "hört nicht auf"); var g = Eins(t); if (g.Abwaerts || g.Stelle != swing + 2) continue;
            kehreUm.Invoke(t, new object?[] { g, null }); Ist.Wahr(g.Abwaerts && g.Umgekehrt && g.Weg.Stellen.Skip(g.Stelle).All(s => s.Pendel is null), "der Rückweg meidet das Pendel"); string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Betrete(Ort.Yosemite); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "auf dem Rückweg gespeichert");
            Lauf(t); Lauf(b.Bergtour!); Ist.Gleich(t.Verlauf.Speichern().ToJsonString(), b.Bergtour!.Verlauf.Speichern().ToJsonString(), "geht genauso weiter"); if (g.Stand != Gruppenstand.Unten || g.Lebende.Count() < 2) continue; unten++; Ist.Wahr(t.Verlauf.Stuecke.Any(s => s.Abwaerts && s.Art == Fortbewegung.Abseilen), "sie seilen ab"); Ist.Wahr(t.Verlauf.Stuecke.All(s => !s.Abwaerts || s.Art != Fortbewegung.Pendeln), "und pendeln nicht zurück");
        }
        Ist.Wahr(unten >= 3, $"{unten} von drei kamen heil unten an");
    }

    [Pruefung]
    public static void Wer_frei_klettern_wollte_hat_das_nach_dem_Pendel_verloren()
    {
        // Vom Boot Flake an, damit sie frei bis dorthin kommen
        for (int saat = 1; saat <= 20; saat++)
        {
            using var k = Kern(saat, 1975); var t = Los(k, true, 8, 1); int n = 0; var auf = Eins(t).Auf; int swing = auf.Stellen.First(s => s.Pendel is not null).Nr; bool vorher = true;
            while (Eins(t) is { Abwaerts: false } x && x.Stelle <= swing) { vorher = x.Frei; if (!t.Schritt() || ++n > 3000) break; }
            if (!ReferenceEquals(Eins(t).Auf, auf) || Eins(t).Stelle != swing + 1 || Eins(t).Abwaerts || !vorher) continue; Ist.Wahr(!Eins(t).Frei, "nach dem Pendel ist frei vorbei"); return;
        }
        throw new PruefungFehlt("niemand kam frei bis zum Pendel");
    }

    // ---- Linien und ferne Touren --------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Neue_Linien_kennen_das_Pendel()
    {
        using var k = Kern(1, 1975); var g = k.Gelaende!; var plan = k.Linienplaner; int cap = plan.WandVon(g.Route(Nose)!.Ziel); var kopf = new Plankopf(new Blick(7, 5, 6, 6), 7, true); int mit = 0, alle = 0;
        var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut), 1975).Fertig(k.Kartei, k.Wuerfel); var karte = k.Welt!.Karte(p.Nummer); karte.Lerne(Enumerable.Range(0, g.N), 3);
        foreach (int f in new[] { 5, 6, 7, 8 }) foreach (var v in plan.DurchDieWand(karte, kopf with { Blick = new Blick(f, 5, 6, 6) }, cap, plan.Rand(cap).Unten[0], g.Orte.First(o => o.Name == "El Capitan").Feld))
        {
            alle++; if (!v.Linie.Pendelt(g)) continue; mit++; Ist.Wahr(v.Meinung.Pendelt, "er sagt es auch"); var weg = v.Linie.Weg(g, k.Unterwegs.Regeln); Ist.Wahr(weg.HatPendel && weg.Stellen.Where(s => s.Pendel is not null).All(s => s.Pendel!.SeitlichM <= 30), "der Weg hat das Pendel");
            var o = Linie.Laden(v.Linie.Speichern(), g); Ist.Folge(v.Linie.Felder, o.Felder, "gespeichert und geladen"); var ab = v.Linie.Weg(g, k.Unterwegs.Regeln, true); Ist.Wahr(!ab.HatPendel && ab.Stellen[^1].FeldBis == v.Linie.Start, "hinunter wird drüben abgeseilt");
        }
        // Wer die Nose nachzeichnet, darf dort auch pendeln
        var nose = g.Route(Nose)!; var l = Linie.Neu(g, "linie|probe", Linienart.Gezeichnet, nose.Felder); Ist.Wahr(l.Weg(g, k.Unterwegs.Regeln).Stellen.Any(s => s.Pendel?.Name == Pendel.KingSwing), "die eigene Linie über den King Swing"); Console.WriteLine($"       {mit} von {alle} gesuchten Linien durch den El Capitan pendeln");
    }

    [Pruefung]
    public static void Das_Etappenblatt_kennt_die_Pendel()
    {
        using var k = Kern(1); var blatt = Blattdatei.Lies(Blattdatei.Schreibe(Etappenblaetter.Baue(k, false))); var g = k.Gelaende!; foreach (var r in g.Routen) Ist.Folge(r.Pendel, blatt.Routen.Single(x => x.Id == r.Id).Pendel, r.Name + ": dieselben Pendel im Blatt");
    }
}
