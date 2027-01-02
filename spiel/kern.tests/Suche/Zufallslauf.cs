using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Szenen;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Suchlauf;

/// <summary>
/// Sucht Abstürze und Widersprüche (FIX-6): ganze Expeditionen und Touren in Szenen mit zufälligen Teams, Entscheidungen, Unglücken und Speicherpunkten. Gleiche Nummer, gleicher Lauf.
/// Aufruf: dotnet run -- zufall expedition --zahl 200, oder zufall szenen. Mit --nr läuft nur einer, mit --spur steht dabei, was er tut.
/// </summary>
public sealed class Zufallslauf : IDisposable
{
    private readonly Random _r, _l; private readonly bool _laedt; private readonly TextWriter? _aus; private Spielkern _k = null!; public int Geladen { get; private set; } public int Etappen { get; private set; } public string Ende { get; private set; } = "";
    private Zufallslauf(int nr, TextWriter? aus, bool laedt = true) { _r = new Random(nr * 7919 + 13); _l = new Random(nr * 104729 + 7); (_aus, _laedt) = (aus, laedt); }
    public void Dispose() => _k?.Dispose();
    private void Sag(string s) => _aus?.WriteLine("  " + s);
    private T Eins<T>(IReadOnlyList<T> l) => l[_r.Next(l.Count)];
    private bool Selten(int n) => _r.Next(n) == 0;
    private bool Laedt(int n) => _l.Next(n) == 0;
    private static readonly BindingFlags Innen = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    /// <summary>Speichert, lädt in einen neuen Kern und macht dort weiter. Noch einmal gespeichert muss es dasselbe sein.</summary>
    private void Lade()
    {
        string a = JsonSerializer.Serialize(_k.Speicherstand()); if (!_laedt) return; var neu = KletterHilfe.Neu(1); neu.Uebernehme(JsonSerializer.Deserialize<Spielstand>(a)!); string b = JsonSerializer.Serialize(neu.Speicherstand()); Geladen++; Gleich(a, b, "geladen und wieder gespeichert"); _k.Dispose(); _k = neu;
    }
    private static void Gleich(string a, string b, string was) { if (a == b) return; int i = 0; while (i < Math.Min(a.Length, b.Length) && a[i] == b[i]) i++; string S(string s) => s[Math.Max(0, i - 120)..Math.Min(s.Length, i + 120)]; throw new PruefungFehlt($"{was} ist nicht dasselbe: …{S(a)}… und …{S(b)}…"); }

    // ---- Eine Expedition -------------------------------------------------------------------------------------------------------------------------------------

    private static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" };
    private Expedition X => _k.Expedition!;

    private void BeginneGuggi(int nr)
    {
        int jahr = 1963 + _r.Next(30); var k = _k = KletterHilfe.Neu(nr); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(jahr, nr); const string route = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; var tag = new DateOnly(jahr, 6 + _r.Next(3), 1 + _r.Next(20)); int zahl = 2 + _r.Next(14), ich = _r.Next(-2, zahl); var l = new List<Mitglied>(); int i = -1; bool kennt = !Selten(3);
        foreach (var kl in k.Zufallsteam(route, zahl, jahr, (Vorlagenstufe)_r.Next(4, 9))) { i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teile), 6); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = (Zielgewicht)_r.Next(1, 4), Spieler = i == ich, Vertraut = m.Vertraut, Mag = m.Mag }); if (kennt) l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); }
        int leiter = Eins(l).Nummer; var ht = new HashSet<int>(); var v = k.PlaneExpedition(leiter, l, ht, Linie.Aus(k.Gelaende!.Route(route)!), tag); if (v is null) { Ende = "kein Plan"; return; } k.BeginneExpedition(v, l, ht, leiter, tag, 8 + _r.Next(40), 1 + _r.Next(6)); Sag($"Guggi {jahr}, {zahl} Leute, Spieler {ich}, Leiter {leiter}, Lager {string.Join(" ", v.Plan.Hoehen)}");
    }
    private void BeginneEverest(int nr)
    {
        _k = EverestKarte.Kern()!; int kl = 3 + _r.Next(14), tr = _r.Next(3) == 0 ? 0 : _r.Next(30), ko = 5 + _r.Next(5); var (e, v, _) = EverestKarte.Beginne(_k, nr, kl, tr, ko, 1963 + _r.Next(25), 25 + _r.Next(60), _r.Next(3) > 0, spieler: _r.Next(3) > 0); Sag($"Everest, {kl} und {tr}, Können {ko}, Lager {string.Join(" ", v.Plan.Hoehen)}");
    }

    private void Expedition(int nr)
    {
        if (nr % 4 == 0 && Ort.Karte(Ort.Everest) is not null) BeginneEverest(nr); else BeginneGuggi(nr); if (Ende.Length > 0) return; X.SelbstEinteilen = Selten(5); int tage = 0, oben = 0, unglueck = _r.Next(4);
        while (X.Stand == Expeditionsstand.Laeuft)
        {
            Ist.Wahr(++tage < 400, "hört nicht auf"); if (Laedt(9)) Lade();
            if (X.LagerFrage is { } f) { var weg = Selten(8) ? null : Eins(f.Wege); Sag($"Tag {X.TagNr} Lager {f.Lager} weg, {weg?.Art}"); X.Waehle(f.Lager, weg); Stimmt("nach dem Ausweg"); continue; }
            if (unglueck > 0 && Selten(12)) Unglueck();
            var chef = X.Chef; if (chef.M.Spieler || X.Leute.All(l => !l.M.Spieler) && Selten(4))
            {
                if (Selten(6) && X.Da.Any()) { var wer = X.Da.OrderBy(_ => _r.Next()).Take(1 + _r.Next(4)).Select(l => l.Nummer).ToArray(); bool ja = X.SchickeZumGipfel(wer); Sag($"Tag {X.TagNr} zum Gipfel {string.Join(",", wer)}: {ja}"); }
                if (Selten(25)) { Sag("ruft zurück"); X.RufeZurueck(); } if (Selten(120)) { Sag("bricht ab"); X.BrichAb(); if (X.Stand != Expeditionsstand.Laeuft) break; }
            }
            var plan = X.Vorschlag().ToList(); if (Selten(3)) StelleUm(plan); string davor = string.Join(" ", X.Lager.Select(l => l.Steht ? "o" : "."));
            if (_k.BeginneEtappe(plan) is { } t) { Etappen++; Etappe(t); }
            _k.RechneTag(plan); if (X.Gipfel.Count > oben) { oben = X.Gipfel.Count; Sag($"Tag {X.TagNr} Gipfel {string.Join(",", X.Gipfel[^1].Leute)}"); } Stimmt($"Tag {X.TagNr}, {davor}");
        }
        Sag($"Ende {X.Stand} Tag {X.TagNr}: " + string.Join(" ", X.Leute.Select(l => $"{l.Nummer}:{(l.M.Lebt ? "" : "x")}{(l.Heim ? "heim" : l.Vermisst is not null ? "vermisst" : l.Wo)}"))); Ende = X.Stand.ToString(); Abdruck = OhneMerkhilfen(JsonSerializer.Serialize(_k.Speicherstand())); if (Laedt(3)) Lade();
        foreach (var l in X.Leute) Ist.Wahr(!l.M.Lebt || l.Heim || l.Vermisst is not null || l.Wo == 0, $"die Expedition ist zu Ende ({X.Stand}), aber {l.Nummer} ist noch in Lager {l.Wo}"); _k.BeendeExpedition(); foreach (var l in _k.Verschollene.Alle) Ist.Wahr(!_k.Kartei.Alle.Any(q => q.Nummer == l.Nummer) || _k.Koerper(l.Nummer).Tot, "wer verschollen ist, ist tot");
    }

    private void StelleUm(List<Tagesauftrag> plan)
    {
        for (int n = _r.Next(1, 4); n > 0 && plan.Count > 0; n--)
        {
            int i = _r.Next(plan.Count); var a = plan[i]; if (a.Was == Tagwerk.Erkunden) continue;
            switch (_r.Next(4)) { case 0: plan[i] = a with { Was = Tagwerk.Ruhen, Nach = a.Von, Gruppe = 0 }; break; case 1: if (a.Von > 0) plan[i] = a with { Was = Tagwerk.Hinunter, Nach = _r.Next(a.Von), Gruppe = 5000 + i }; break; case 2: var o = plan.Where(b => b.Von == a.Von && b.Wer != a.Wer).ToArray(); if (o.Length > 0) plan[i] = Eins(o) with { Wer = a.Wer }; break; default: if (a.Von < X.Letztes && X.Lager[a.Von + 1].Steht) plan[i] = a with { Was = Tagwerk.ZumLager, Nach = a.Von + 1, Gruppe = 6000 + i }; break; }
        }
    }

    private void Unglueck()
    {
        var da = X.Da.ToArray(); if (da.Length == 0) return; int was = _r.Next(4);
        if (was == 0 && X.Letztes > 0) { var steht = Enumerable.Range(1, X.Letztes).Where(i => X.Lager[i].Steht).ToArray(); if (steht.Length == 0) return; int z = Eins(steht); Sag($"Tag {X.TagNr} Lager {z} zerstört"); Setze(X.Lager[z], "Steht", false); foreach (var l in da.Where(l => l.Wo == z)) Setze(l, "Wo", z - 1); ((List<int>)typeof(Expedition).GetField("_zerstoert", Innen)!.GetValue(X)!).Add(z); }
        else { var wer = Eins(da); var wie = (Stufe)_r.Next(2, 5); Sag($"Tag {X.TagNr} {wer.Nummer} in Lager {wer.Wo} verletzt {wie}"); _k.Koerperregeln.Verletze(wer.M.Koerper, Zustandsart.Beinbruch, wie < Stufe.Schwer ? Stufe.Schwer : wie); }
    }
    private static void Setze(object o, string name, object wert) => o.GetType().GetProperty(name, Innen)!.SetValue(o, wert);

    private void Stimmt(string wann)
    {
        foreach (var l in X.Da) { Ist.Wahr(l.Wo <= X.Letztes, $"{wann}: {l.Nummer} ist in Lager {l.Wo} von {X.Letztes}"); Ist.Wahr(l.M.Koerper.Sauerstoff.Summe < 1e-6, $"{wann}: {l.Nummer} hat im Lager noch {l.M.Koerper.Sauerstoff.Summe:0.0} Teile Sauerstoff am Körper"); Ist.Wahr(!l.M.Koerper.Flasche, wann + ": die Flasche ist noch an"); }
        if (X.Stand == Expeditionsstand.Laeuft) Ist.Wahr(X.Chef.Da, wann + ": der Leiter ist nicht da"); foreach (var l in X.Lager) Ist.Wahr(l.Flaschen >= -1e-6 && l.Rationen >= -1e-6 && l.MaterialKg >= -1e-6 && !double.IsNaN(l.Flaschen + l.Rationen + l.MaterialKg), wann + ": Vorräte unter null");
        if (X.Berg is Expeditionskarte ka) { Ist.Gleich(X.Lager.Count + 1, ka.Lager.Length, wann + ": Karte und Expedition haben dieselben Lager"); for (int i = 1; i <= X.Letztes; i++) { int stelle = ka.Lager[i], f = X.Lager[i].Feld; bool Bei(int l) => l == f || _k.Gelaende!.Nachbarn(l).ToArray().Contains(f); Ist.Wahr(Bei(ka.Hinauf.Stellen[stelle].FeldVon) || stelle > 0 && Bei(ka.Hinauf.Stellen[stelle - 1].FeldBis), $"{wann}: Lager {i} liegt auf der Karte woanders"); }          /* das Zelt darf ein Feld neben der Linie stehen (EICHEN-I) */ }
        foreach (var e in X.Ereignisse) if (e.Kennung is "berg.tot" or "berg.gefunden_tot") Gemeldet.UnionWith(e.Beteiligte);          // die Meldungen selbst stehen nicht im Spielstand
        foreach (var l in X.Leute.Where(l => !l.M.Lebt && l.Vermisst is null)) Ist.Wahr(Gemeldet.Contains(l.Nummer), $"{wann}: der Tod von {l.Nummer} steht nirgends ({l.M.Koerper.Ursache})");
    }
    private readonly HashSet<int> Gemeldet = new();

    private void Etappe(Bergtour t)
    {
        t.Spielweise = (Spielweise)_r.Next(3); int n = 0;
        while (!_k.Bergtour!.Fertig)
        {
            t = _k.Bergtour!; Ist.Wahr(++n < 20000, "die Etappe hört nicht auf"); if (Laedt(150)) { Lade(); t = _k.Bergtour!; }
            if (t.Frage is { } f) t.Antworte(Selten(3) ? _r.Next(f.Moeglich.Count) : f.Rat.Nr); else if (t.Notfrage is { } q) t.AntworteNotfall(Selten(2) ? _r.Next(q.Moeglich.Count) : q.Rat); else t.Schritt();
        }
        TourStimmt(_k.Bergtour!); foreach (var v in _k.Bergtour!.Verlauf.Vorfaelle) if (v.Art == Vorfallart.Tot) Gemeldet.Add(v.Kletterer);
    }

    private void TourStimmt(Bergtour t)
    {
        bool gaeste(int nr) => _k.Kartei.Finde(nr) is null /* sein Team ist schon heimgefahren */ || _k.Gemeinschaft?.Teams.Any(x => x.Tour is { } o && !ReferenceEquals(o, t) && o.Gruppen.Any(g => g.Leute.Any(l => l.Nummer == nr))) == true;          // wer von einem anderen Team mitging, gehört wieder dorthin
        foreach (var g in t.Gruppen) { Ist.Wahr(g.Leute.All(l => ReferenceEquals(t.Gruppen.First(x => x.Leute.Contains(l)), g)), "keiner ist in zwei Gruppen"); foreach (var l in g.Leute) Ist.Gleich(!l.Lebt, t.Verlauf.Vorfaelle.Any(v => v.Kletterer == l.Nummer && v.Art == Vorfallart.Tot), $"Tod von {l.Nummer} im Verlauf ({l.Koerper.Ursache})"); }
        Ist.Wahr(t.Verlauf.Fertig, "das Ende steht im Verlauf"); foreach (var n in t.Verlauf.Teilnehmer) if (!gaeste(n.Kletterer)) Ist.Wahr(t.Gruppen.Any(g => g.Leute.Any(l => l.Nummer == n.Kletterer)), $"{n.Kletterer} ist verschwunden");
    }

    // ---- Eine Tour in Szenen ----------------------------------------------------------------------------------------------------------------------------------

    private void Szenen(int nr)
    {
        var tour = Szenentouren.Alle[_r.Next(3)]; int leute = 1 + _r.Next(5); var weise = (Spielweise)(_r.Next(8) == 0 ? 2 : _r.Next(2)); bool andere = tour.Gegend == Ort.Eiger && Selten(3); int stufe = 4 + _r.Next(5), bricht = Selten(3) ? _r.Next(1, 8) : -1, n = 0; Sag($"{tour.Name}, {leute} Leute, Stufe {stufe}, {weise}, andere {andere}, Bruch nach {bricht}");
        _k = Szenentouren.Kern(tour, 5000 + nr, weise, leute, stufe); if (andere) _k.BeginneMitAnderen(DateOnly.FromDateTime(_k.Bergtour!.Gruppen[0].Beginn));
        while (true)
        {
            Ist.Wahr(++n < 4000, "hört nicht auf"); if (Laedt(12)) { Sag("geladen"); Lade(); } if (_k.Szenen!.Weiter() is not { } s) break; Sag($"{s.Nr} {s.Tag:dd.MM.} {s.Uhr:0.0}: {string.Join(" | ", s.Wahlen.Select(w => w.Was))}"); if (Laedt(12)) { Sag("geladen, die Szene ist offen"); string Fragt() => _k.Bergtour!.Frage is { } f ? string.Join(" ", f.Moeglich.Select(m => $"{m.Art}/{m.Stunden:0.000}/{m.Chance:0.00000}/{m.Rueckweg:0.000}")) : _k.Bergtour.Notfrage is { } q ? string.Join(" ", q.Moeglich.Select(m => $"{m.Was}/{m.Gefahr:0.000}/{m.Stunden:0.000}")) : ""; string vor = Fragt(); Lade(); s = _k.Szenen!.Offen ?? throw new PruefungFehlt("die offene Szene ist weg"); Ist.Gleich(vor, Fragt(), "die Frage nach dem Laden"); }
            if (n == bricht) { var da = _k.Bergtour!.Gruppen.SelectMany(g => g.Lebende).ToArray(); if (da.Length > 0) { var wer = Eins(da); Sag($"{wer.Nummer} bricht sich das Bein"); _k.Koerperregeln.Verletze(wer.Koerper, Zustandsart.Beinbruch, (Stufe)_r.Next(3, 5)); } }
            var geht = Enumerable.Range(0, s.Wahlen.Count).Where(i => s.Wahlen[i].Geht).ToArray(); if (geht.Length > 0) { int w = Selten(2) ? Eins(geht) : Szenentouren.Rat(s); Sag("  nimmt " + s.Wahlen[w].Was); _k.Szenen!.Waehle(w); } if (Selten(60)) _k.Szenen!.Spielweise = (Spielweise)_r.Next(3);
        }
        var t = _k.Bergtour!; Ist.Wahr(t.Fertig, "die Szenen sind zu Ende, die Tour nicht"); TourStimmt(t); _k.Szenen!.Bericht(); Ende = string.Join("/", t.Gruppen.Select(g => g.Stand).Distinct().Order()); Abdruck = OhneMerkhilfen(JsonSerializer.Serialize(_k.Speicherstand())); if (Laedt(3)) Lade();
    }

    public string Abdruck { get; private set; } = "";
    /// <summary>Welche Schlafplätze sie schon einmal nachgesehen haben, ist nur eine Merkhilfe, die nach dem Laden später gefüllt wird. Am Spiel ändert sie nichts.</summary>
    private static string OhneMerkhilfen(string s) => System.Text.RegularExpressions.Regex.Replace(s, "\"schlafplatz\":\\[[^\\]]*\\],?", "");
    /// <summary>Derselbe Lauf einmal mit und einmal ohne Laden dazwischen muss gleich enden.</summary>
    private static void Zwilling(string art, int nr) { string[] a = new[] { true, false }.Select(laedt => { using var l = new Zufallslauf(nr, null, laedt); if (art == "szenen") l.Szenen(nr); else l.Expedition(nr); return l.Abdruck; }).ToArray(); Gleich(a[0], a[1], "mit und ohne Laden"); }

    // ---- Aufruf -------------------------------------------------------------------------------------------------------------------------------------------------

    public sealed record Ergebnis(int Nr, string? Fehler, string Wo, string Ende, int Geladen, int Etappen);
    public static Ergebnis Einer(string art, int nr, TextWriter? aus = null)
    {
        using var l = new Zufallslauf(nr, aus);
        try { if (art.StartsWith("zwilling-", StringComparison.Ordinal)) { Zwilling(art[9..], nr); return new(nr, null, "", "gleich", 0, 0); } if (art == "szenen") l.Szenen(nr); else l.Expedition(nr); return new(nr, null, "", l.Ende, l.Geladen, l.Etappen); }
        catch (Exception e) when (e is not PruefungFaelltAus) { var spur = e is SpielstandException { InnerException: { } innen } ? innen : e; string wo = string.Join(" < ", (spur.StackTrace ?? "").Split('\n').Where(z => z.Contains("MountainMaster.Kern.")).Take(3).Select(z => System.Text.RegularExpressions.Regex.Replace(z.Trim(), @"^at MountainMaster\.Kern\.(.*?)\(.*?/kern/(.*?):line (\d+)$", "$1 $2:$3"))); if (aus is not null) aus.WriteLine(spur); return new(nr, $"{spur.GetType().Name}: {spur.Message}", wo, l.Ende, l.Geladen, l.Etappen); }
    }
    public static int Lauf(string art, int ab, int zahl, TextWriter aus, bool spur)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var l = new List<Ergebnis>(); for (int nr = ab; nr < ab + zahl; nr++) { var e = Einer(art, nr, spur ? aus : null); l.Add(e); if (e.Fehler is not null) aus.WriteLine($"ROT {nr}: {(e.Fehler.Length > 420 ? e.Fehler[..420] : e.Fehler)} @ {e.Wo}"); }
        aus.WriteLine($"{art}: {zahl} Läufe, {l.Count(e => e.Fehler is not null)} mit Fehler, {l.Sum(e => e.Geladen)} mal geladen, {l.Sum(e => e.Etappen)} Etappen selbst gespielt, {uhr.Elapsed.TotalSeconds:0} s; Ende: " + string.Join(", ", l.Where(e => e.Fehler is null).GroupBy(e => e.Ende).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"))); return l.Any(e => e.Fehler is not null) ? 1 : 0;
    }
}
