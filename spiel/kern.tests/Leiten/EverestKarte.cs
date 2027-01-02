using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Leiten;

/// <summary>Expeditionen am Everest auf der echten Karte aus dem Kartenprojekt: Südseite 1963, mit angeheuerten Hochträgern, Flaschen und Wetter der Gegend.</summary>
public static class EverestKarte
{
    public const string Sued = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", Ziel = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
    private static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack" };

    public static Spielkern? Kern() { if (Ort.Karte(Ort.Everest) is not { } p) return null; var k = KletterHilfe.Neu(1); if (!k.Betrete(p).Ok) throw new InvalidOperationException("Karte"); return k; }

    public sealed record Ergebnis(Expedition E, Spielkern.Expeditionsvorhaben? Plan, double PlanSekunden, double TagSekunden);

    /// <summary>Eine Expedition vom Basislager an, Leute aus Vorlagen mit Schwerpunkt Höhe.</summary>
    public static (Expedition E, Spielkern.Expeditionsvorhaben V, double Sekunden) Beginne(Spielkern k, int nr, int kletterer, int traeger, int koennen, int jahr = 1963, int tage = 75, bool flaschen = true, string route = Sued, bool spieler = false)
    {
        var beginn = new DateOnly(jahr, 3, 25); k.Kartei.Leeren(); k.VergissKoerper(); k.BaueWelt(jahr, nr + 1); var w = new Zufall($"everest|{nr}"); var linie = Linie.Aus(k.Gelaende!.Route(route)!); double basis = k.Gelaende.Z[linie.Start]; var leute = new List<Mitglied>();
        for (int i = 0; i < kletterer; i++)
        {
            var kl = k.NeuerKletterer(new Vorlage(Schwerpunkt.Hoehe, Vorlagenstufe.SehrGut), jahr).Fertig(k.Kartei, k.Wuerfel); for (int f = 0; f < 10; f++) kl[(Faehigkeit)f] = (int)Math.Clamp(koennen + w.RandInt(-1, 1), 1, 10); if (i == 0) kl[Faehigkeit.Fuehrung] = Math.Max(6, koennen);
            k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, beginn, basis); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teile), 6); leute.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Vertraut = m.Vertraut, Mag = m.Mag, Spieler = spieler && i == 1 }); leute[^1].Karte!.Lerne(linie.Felder, 3);
        }
        var ht = k.StelleHochtraeger(Ziel, Spielkern.Hochtraegerwunsch(traeger), basis, beginn, "Nepal"); leute.AddRange(ht); var nr_ = ht.Select(h => h.Nummer).ToHashSet(); var uhr = System.Diagnostics.Stopwatch.StartNew(); var v = k.PlaneExpedition(leute[0].Nummer, leute, nr_, linie, beginn, flaschen) ?? throw new InvalidOperationException("kein Plan"); double t = uhr.Elapsed.TotalSeconds;
        return (k.BeginneExpedition(v, leute, nr_, leute[0].Nummer, beginn, tage, 18), v, t);
    }

    public static void Tabelle(int zahl, TextWriter aus, int nurKletterer = 0, int nurKoennen = 0, bool lang = false, int ab = 0, bool nachrechnen = false)
    {
        if (Kern() is not { } k) { aus.WriteLine("Die Karte massiv_01_everest liegt nicht daneben (mountain-master-maps)"); return; } using var _ = k;
        foreach (var (kl, tr, ko) in new[] { (19, 37, 8), (12, 20, 8), (12, 20, 6), (12, 20, 4), (8, 4, 8), (8, 4, 6), (4, 0, 8) })
        {
            if (nurKletterer > 0 && kl != nurKletterer || nurKoennen > 0 && ko != nurKoennen) continue; var uhr = System.Diagnostics.Stopwatch.StartNew(); var l = new List<(Expeditionsstand Stand, int Oben, int Tote, int Leute, int Erster, int Tage, int Lager, int Heim)>(); double plan = 0; var nach = nachrechnen ? new List<(int Lauf, int Tag, double Noch, int Frist)>() : null; string erste = "";
            for (int i = ab; i < ab + zahl; i++)
            {
                var (e, v, t) = Beginne(k, i, kl, tr, ko); plan += t; if (i == ab) erste = $"Lager {string.Join(" ", v.Plan.Hoehen.Select(h => $"{h:0}"))}, {v.Plan.Kg:0} kg, Aufbau {v.Plan.Aufbau.Mitte:0} Tage; Etappen " + string.Join(" | ", Enumerable.Range(0, v.Karte.Lager.Length - 1).Select(j => v.Karte.Etappe(j, e.Heute, false)).Select(b => $"{b.Stunden:0.0}/{b.StundenHinunter:0.0} h, Wert {b.Schwerste}, Gefahr {b.Chance:P2} {b.Ursache}, tödlich {b.Tot:P0}, steil {b.Steil:P0}"));
                int naechstes = 1; while (e.Stand == Expeditionsstand.Laeuft) { if (lang && e.TagNr % 3 == 0) { var vo = e.Vorschlag(); aus.WriteLine($"      Tag {e.TagNr,2} {e.Berg.Wetter(e.Heute),-8} " + string.Join(" ", vo.GroupBy(a => (a.Was, a.Von, a.Nach)).OrderBy(g => g.Key.Von).Select(g => $"{g.Key.Was}{g.Key.Von}{(g.Key.Nach != g.Key.Von ? ">" + g.Key.Nach : "")}x{g.Count()}")) + "  fehlt " + string.Join("/", Enumerable.Range(1, e.Letztes).Select(j => { var f = e.Fehlt(j); return $"{f.MaterialKg + f.Rationen + f.Flaschen * 6:0}"; })) + $"  Energie {e.Da.Average(x => x.M.Koerper.Energie):0} Grenze {e.Da.Average(x => x.M.Koerper.Obergrenze):0} angepasst {e.Da.Average(x => x.M.Koerper.Anpassung):0}"); } if (nach is not null && e.TagNr > 0 && e.TagNr % 14 == 0) nach.Add((i, e.TagNr, e.RestTage(), e.TageUebrig)); k.RechneTag(); if (lang && e.NaechstesLager != naechstes) { naechstes = e.NaechstesLager; aus.WriteLine($"    Lauf {i} Tag {e.TagNr}: Lager {naechstes - 1} steht"); } } l.Add((e.Stand, e.Oben.Count, e.Leute.Count(x => !x.M.Lebt), e.Leute.Count, e.Gipfel.Count > 0 ? e.Gipfel[0].Tag.DayNumber - e.Beginn.DayNumber + 1 : 0, e.TagNr, e.Lager.Count - 1, e.Leute.Count(x => x.Heim)));
                if (lang) aus.WriteLine($"    Lauf {i}: {e.Stand} Tag {e.TagNr}, oben {e.Oben.Count}, Tote {e.Leute.Count(x => !x.M.Lebt)} ({string.Join(" ", e.Leute.Where(x => !x.M.Lebt).Select(x => x.M.Koerper.Ursache))}), heim {e.Leute.Count(x => x.Heim)}, bis Lager {e.NaechstesLager - 1}, Versuche {e.Versuche}; " + string.Join(" ", e.Ereignisse.GroupBy(y => y.Kennung[5..]).OrderByDescending(g => g.Count()).Take(60).Select(g => $"{g.Key} {g.Count()}")));
            }
            int M(IEnumerable<int> x) { var y = x.Where(q => q > 0).Order().ToArray(); return y.Length == 0 ? 0 : y[y.Length / 2]; }
            aus.WriteLine($"{kl}+{tr} Können {ko}: Gipfel {100.0 * l.Count(x => x.Oben > 0) / zahl:0} %, im Schnitt {l.Average(x => x.Oben):0.0} oben, Tote je 100 Leute {100.0 * l.Sum(x => x.Tote) / l.Sum(x => x.Leute):0.0}, mit Toten {100.0 * l.Count(x => x.Tote > 0) / zahl:0} %, erster Gipfel Tag {M(l.Select(x => x.Erster))}, Ende Tag {M(l.Select(x => x.Tage))}; {string.Join(", ", l.GroupBy(x => x.Stand).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"))}; geplant in {plan / zahl:0.00} s, alles {uhr.Elapsed.TotalSeconds:0} s"); aus.WriteLine("  " + erste); if (nach is not null) foreach (var g in nach.GroupBy(x => (x.Tag, Oben: l[x.Lauf - ab].Oben > 0)).OrderBy(g => g.Key)) { var y = g.Select(x => x.Frist - x.Noch).Order().ToArray(); aus.WriteLine($"    Tag {g.Key.Tag}, später oben {g.Key.Oben}: {y.Length} Läufe, Luft nach Schätzung {y[0]:0} bis {y[^1]:0}, Mitte {y[y.Length / 2]:0}"); }
        }
    }
}

/// <summary>Nur zum Nachsehen.</summary>
public static class EverestProfil
{
    /// <summary>Warum in den oberen Lagern niemand weitergeht, und wie der ausgedachte Berg im Vergleich aussieht.</summary>
    public static void Warum(TextWriter aus, int nr = 0, int kl = 12, int tr = 20, int ko = 8)
    {
        var (te, tb, _) = ExpeditionTests.Baue(1, 12, 20, koennen: 8); aus.WriteLine("ausgedacht: " + string.Join(" | ", Enumerable.Range(0, te.Lager.Count).Select(j => tb.Etappe(j, te.Beginn, false)).Select(b => $"{b.Stunden:0.0}/{b.StundenHinunter:0.0} h, Wert {b.Schwerste}, {b.Chance:P2}, steil {b.Steil:P0}")) + " Lager " + string.Join(" ", te.Plan.Hoehen) + $" {te.Plan.Kg:0} kg");
        using var k = EverestKarte.Kern()!; var (e, v, _) = EverestKarte.Beginne(k, nr, kl, tr, ko); var f = typeof(Expedition).GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); object? R(string n, params object?[] a) => f.First(m => m.Name == n && m.GetParameters().Length == a.Length).Invoke(e, a);
        while (e.Stand == Expeditionsstand.Laeuft) { if (e.TagNr is > 22 and < 60) { var vo = e.Vorschlag().ToDictionary(a => a.Wer); foreach (var x in e.Da.Where(x => x.Wo >= 3)) { int bis = Math.Min(x.Wo + 1, e.Letztes); aus.WriteLine($"Tag {e.TagNr} {e.Berg.Wetter(e.Heute)} Nr {x.Nummer} {x.M.Wer.Hochtraeger} Lager {x.Wo} Energie {x.M.Koerper.Energie:0}/{x.M.Koerper.Obergrenze:0} angepasst {x.M.Koerper.Anpassung:0} Pause {x.Pause} arbeiten {R("KannArbeiten", x)} ausgeruht {R("Ausgeruht", x)} angepasst {R("Angepasst", x, bis)} schafft.3 {R("Schafft", x, bis - 1, bis, .3, false)} hin/zurück.8 {R("Schafft", x, bis - 1, bis, .8, true)} {(double)R("Hin_Zurueck", x, bis)!:0.0} h: {vo[x.Nummer].Was} {vo[x.Nummer].Von}>{vo[x.Nummer].Nach}, knapp {e.Lager[x.Wo].Rationen:0}"); } } k.RechneTag(); }
    }
    /// <summary>Warum im Basislager so viele sitzen: die Gründe je Tag, gezählt.</summary>
    public static void Unten(TextWriter aus, int nr = 0, int kl = 12, int tr = 20, int ko = 8)
    {
        using var k = EverestKarte.Kern()!; var (e, _, _) = EverestKarte.Beginne(k, nr, kl, tr, ko); var f = typeof(Expedition).GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); object? R(string n, params object?[] a) => f.First(m => m.Name == n && m.GetParameters().Length == a.Length).Invoke(e, a);
        while (e.Stand == Expeditionsstand.Laeuft)
        {
            var vo = e.Vorschlag().ToDictionary(a => a.Wer); var da = e.Da.Where(x => x.Wo == 0 && vo[x.Nummer].Nach == 0).ToArray(); int pause = (int)typeof(Expedition).GetField("_pauseBis", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(e)!;
            string G(Expeditionsteilnehmer x) => pause > e.TagNr ? "Pause aller" : x.BleibtUnten ? "bleibt unten" : (bool)R("GemeinsameRuhe")! ? "gemeinsame Ruhe" : x.OhneAusruestung ? "ohne Ausrüstung" : x.Pause > 0 ? "Pause" : x.M.Koerper.Leiden.Count > 0 && !(bool)R("KannArbeiten", x)! ? "krank" : x.Rolle == Bergaufgabe.Gipfel && x.Trupp == 0 ? "geschont" : !(bool)R("KannArbeiten", x)! ? "Energie" : !(bool)R("Angepasst", x, 1)! ? "nicht angepasst" : (double)R("Hin_Zurueck", x, 1)! is var h && h > 13 ? "zu langsam" : !(bool)R("Schafft", x, 0, 1, .8, true)! ? "Kraft" : "frei";
            aus.WriteLine($"Tag {e.TagNr,2} {e.Berg.Wetter(e.Heute),-8} unten {da.Length,2}: " + string.Join(", ", da.GroupBy(G).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()} ({g.Count(Expedition.FuehrtTrupp)} führen, {g.Count(x => (bool)R("Schafft", x, 0, 1, .8, false)!)} schaffen hinauf)")) + $"  fehlt {string.Join("/", Enumerable.Range(1, e.Letztes).Select(i => { var f_ = e.Fehlt(i); return $"{f_.MaterialKg + f_.Rationen:0}"; }))} Betten {string.Join("/", Enumerable.Range(1, e.Letztes).Select(i => e.Schlafplaetze(i)))} belegt {string.Join("/", Enumerable.Range(1, e.Letztes).Select(i => e.Da.Count(x => x.Wo == i)))} Last {string.Join("/", Enumerable.Range(1, e.Letztes).Select(i => vo.Values.Count(a => a.Nach == i && a.Von < i)))} Flaschen fehlen {string.Join("/", Enumerable.Range(1, e.Letztes).Select(i => $"{e.Fehlt(i).Flaschen:0}"))} voll {e.Voll} reicht für {e.ReichtFuer} {(e.Angriff is { } an ? $"ANGRIFF {string.Join(",", an.Leute.Select(n => e.Von(n)).Select(x => $"{x.Wo}/{x.M.Koerper.Energie:0}/{vo.GetValueOrDefault(x.Nummer).Was}"))} zurück {an.Zurueck}, Gipfeltag mit Flasche {e.Berg.Etappe(e.Letztes, e.Heute, true).Stunden:0.0}/{e.Berg.Etappe(e.Letztes, e.Heute, true).StundenHinunter:0.0} h, ohne {e.Berg.Etappe(e.Letztes, e.Heute, false).Stunden:0.0} h, {e.Berg.Etappe(e.Letztes, e.Heute, true).Chance:P1}, Wert {e.Berg.Etappe(e.Letztes, e.Heute, true).Schwerste}, Flaschen {e.Lager[^1].Flaschen:0}" : "")}\n        Gipfelleute {string.Join(" ", e.Da.Where(x => x.Rolle == Bergaufgabe.Gipfel && x.Trupp == 0).Select(x => $"{x.Wo}:{x.Runden}{((bool)R("BrauchtRunde", x)! ? "!" : "")}/{x.M.Koerper.Anpassung:0}/{x.M.Koerper.Energie:0}"))}"); int vor = e.Ereignisse.Count; k.RechneTag(); if (e.Angriff is not null || vo.Values.Any(a => a.Was == Tagwerk.Gipfelgang)) aus.WriteLine("        " + string.Join(", ", e.Ereignisse.Skip(vor).Select(x => $"{x.Uhr:0.0} {x.Kennung}")));
        }
    }
    /// <summary>Wer im Basislager sitzt, obwohl er dürfte, und was ihm der Weg zum ersten Lager abverlangt.</summary>
    public static void Kraft(TextWriter aus, int nr, int tag)
    {
        using var k = EverestKarte.Kern()!; var (e, _, _) = EverestKarte.Beginne(k, nr, 12, 20, 8); var f = typeof(Expedition).GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static); object? R(string n, params object?[] a) => f.First(m => m.Name == n && m.GetParameters().Length == a.Length).Invoke(e, a);
        while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < tag) k.RechneTag(); var b = e.Berg.Etappe(0, e.Heute, false); aus.WriteLine($"Etappe {b.Stunden:0.0}/{b.StundenHinunter:0.0} h");
        foreach (var x in e.Da.OrderBy(x => x.Wo)) { double t = (double)R("Tempo", x)!; aus.WriteLine($"{(x.Hochtraeger ? "HT" : "K ")} {x.M.Wer.Hochtraeger,-8} Lager {x.Wo} Ausdauer {x.M.Koerper.Koennen(Faehigkeit.Ausdauer):0.0} Kraft {x.M.Koerper.Koennen(Faehigkeit.Kraft):0.0} Energie {x.M.Koerper.Energie:0}/{x.M.Koerper.Obergrenze:0} Tempo {t:0.00} braucht hinauf {R("Kraft", x, 0, 1, b.Stunden * t * 1.27, .8, b, false, false):0} zurück {R("Kraft", x, 1, 0, b.StundenHinunter * t, 0.0, b, false, true):0} Leiden {string.Join(",", x.M.Koerper.Leiden.Select(l => $"{l.Art} {l.Stufe}"))} Lasten {x.Lasten} unten {x.BleibtUnten}"); }
    }
    /// <summary>Welche Plätze der Leiter für sicher hält und wie weit sie auseinanderliegen.</summary>
    public static void Plaetze(TextWriter aus)
    {
        using var k = EverestKarte.Kern()!; k.BaueWelt(1963, 1); var g = k.Gelaende!; var linie = Linie.Aus(g.Route(EverestKarte.Sued)!); var kl = k.NeuerKletterer(new Vorlage(Schwerpunkt.Hoehe, Vorlagenstufe.Elite), 1963).Fertig(k.Kartei, k.Wuerfel); var m = k.Mitglied(kl.Nummer, new Ausstattung()); m.Karte!.Lerne(linie.Felder, 3);
        var bild = k.Linienplaner.Bild.Lies(m.Karte, MountainMaster.Kern.Linien.Plankopf.Von(kl, k.Eigenschaften), 80); var ka = (Expeditionskarte)typeof(Spielkern).GetMethod("Karte", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(k, new object?[] { linie.Weg(g, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht), null })!;
        var p = ka.Profil(5, new DateOnly(1963, 3, 25), true, f => !bild.Grau[f] && bild.Gefahr[f] <= k.Linienplaner.Regeln.GefahrRuhigBis, f => bild.Grau[f]); aus.WriteLine($"ruhig bis {k.Linienplaner.Regeln.GefahrRuhigBis}");
        for (int i = 0; i < p.Plaetze.Count; i++) { var q = p.Plaetze[i]; aus.WriteLine($"{i,3} {q.Hoehe:0} m Wert {q.Wert} sicher {q.Sicher} Gefahr {bild.Gefahr[linie.Felder.First(f => Math.Abs(g.Z[f] - q.Hoehe) < .01)]:0.0} Stufe {q.StufeMoeglich} steil davor {q}  Stunden vom Basislager {p.MitLast(0, i):0.0}, Gipfel und zurück {p.GipfelUndZurueck(i):0.0}"); }
    }
    public static void Zeige(TextWriter aus, string route = EverestKarte.Sued)
    {
        using var k = EverestKarte.Kern()!; k.BaueWelt(1963, 1); var g = k.Gelaende!; var linie = Linie.Aus(g.Route(route)!); var v = k.Vorausschau; var weg = linie.Weg(g, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); double z = 0;
        for (int i = 0; i < weg.Stellen.Count; i++) { var s = weg.Stellen[i]; int f = s.FeldVon; z += s.Minuten; aus.WriteLine($"{i,3} Feld {f} {g.Z[f]:0} m, Lager {g.Lager[f]}, Zelt {v.L.Moeglich(v.U.Rechnung, f, 0).Any(b => b.Was == Unterkunft.Zelt)}, Wert {s.Wert} {(s.Klettern ? "klettern" : "gehen")} Spalten {g.Spalten[f]} Serac {g.Serac[f]:P2} Stein {g.Stein[f]:0.00} Steil {g.Steil[f]:0} {s.Minuten:0} min, {g.Bausteine[g.Baustein[f]]}"); }
    }
}
