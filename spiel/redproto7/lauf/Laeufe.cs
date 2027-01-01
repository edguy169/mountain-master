using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Szenen;

namespace Red5F;

/// <summary>Spielt ganze Spiele verschiedener Art und ruft an jedem Haltepunkt <c>halt</c> auf. Die Logik ist den vorhandenen Probeläufen (GanzeTour, Zufallslauf) nachgebaut.</summary>
public static class Laeufe
{
    public static Spielkern Neu(long saat = 1) { var k = new Spielkern(Ort.Wurzel(), saat); k.Starte(); return k; }

    /// <summary>Läuft nach jedem Klick, noch vor dem Haltepunkt.</summary>
    public static Action<GanzeTour> Haken;

    /// <summary>Über die Knöpfe: Tour oder Expedition vom Start bis zum Bericht.</summary>
    public static void Knoepfe(int nr, int? gebiet, Action<Spielkern, string> halt, int hoechstens = 3000)
    {
        var r = new Random(nr); using var t = new GanzeTour(nr);
        int Z(int n) => r.Next(n);
        JsonArray L(string n) => t.Werte[n]!.AsArray();
        void Klick(string art, params (string, JsonNode)[] d) { t.Klick(art, d); Haken?.Invoke(t); halt(t.Kern, "knopf:" + (t.Drueber ?? t.Seite)); }
        string Hier() => t.Drueber ?? t.Seite;
        void Pfeil(string z, int n = 1) { for (int i = 0; i < n; i++) Klick("zeile_aendern", ("zeile", z), ("richtung", 1)); }
        Klick("neue_tour"); if (Z(4) > 0) Klick("wuerfeln"); if (gebiet is { } g) while (t.Kern.Werte.Berg3D!.Gegend != GanzeTour.Gebiete[g]) Pfeil("gebiet");
        if (Z(3) == 0) Pfeil("berg", Z(4)); if (Z(2) == 0) Pfeil("route", Z(6)); Pfeil("stil", Z(6)); if (Z(3) == 0) Pfeil("frei"); if (L("zeilen").Any(z => z!["id"]!.GetValue<string>() == "flaschen") && Z(2) == 0) Pfeil("flaschen"); if (Z(2) == 0) Pfeil("tod");
        Klick("weiter"); if (Z(3) > 0) Klick("team_wuerfeln"); else if (Z(2) == 0) Klick("aus_vorlage"); if (Z(3) == 0) { Klick("neu"); while (t.Seite != Seitennamen.Team) { if (Z(2) == 0) Klick("wuerfeln"); if (!t.Werte["kann_weiter"]!.GetValue<bool>()) Klick("wuerfeln"); Klick("weiter"); } }
        if (Z(4) == 0) { Klick("team_dazu"); Klick("team_wuerfeln"); if (Z(2) == 0) Klick("zeile_aendern", ("zeile", "route"), ("richtung", 1)); }
        Klick("weiter"); if (Z(2) == 0) Klick("verschieben", ("von", 0), ("teil", 0), ("nach", L("spalten").Count - 1));
        Klick("los"); if (Hier() == Seitennamen.Frage) Klick("antwort", ("nr", 0)); int ruhig = 0; bool ende = Z(6) == 0;
        while (Hier() != Seitennamen.Bericht && t.Klicks < hoechstens)
        {
            switch (Hier())
            {
                case Seitennamen.AmBerg: if (Z(80) == 0) { Klick("spielweise", ("nr", Z(2))); break; } if (ende && Z(5) == 0) { Klick("spielweise", ("nr", 2)); break; }
                    var w = L("wahl").Where(x => x!["geht"]!.GetValue<bool>()).ToList(); if (w.Count == 0) return; Klick("wahl", ("nr", w[Z(w.Count)]!["nr"]!.DeepClone())); break;
                case Seitennamen.Expedition:
                    var j = L("jetzt").SelectMany(x => Enumerable.Range(0, x!["knoepfe"]!.AsArray().Count).Select(k => (Nr: x["nr"]!.GetValue<int>(), k))).ToList(); int wurf = Z(20);
                    if (wurf < 10 && j.Count > 0) { var (n, k) = j[ruhig++ > 4 ? 0 : Z(j.Count)]; Klick("jetzt", ("nr", n), ("knopf", k)); }
                    else if (wurf < 12 && L("gruppen").Count > 0) { Klick("aendern", ("gruppe", Z(L("gruppen").Count))); if (t.Drueber == Seitennamen.Morgen) { var leute = L("leute"); if (leute.Count > 1 && Z(2) == 0) Klick("person", ("id", leute[Z(leute.Count)]!["id"]!.DeepClone())); var auf = L("am_berg").Concat(L("im_lager")).ToList(); if (auf.Count > 0) Klick("aufgabe", ("id", auf[Z(auf.Count)]!["id"]!.DeepClone())); if (Z(4) == 0) Klick("ruhig"); Klick(Z(5) == 0 ? "schliessen" : "fertig"); } }
                    else if (wurf == 12) { Klick("vorraete"); Klick("schliessen"); }
                    else if (t.Werte["kann_vorspulen"]!.GetValue<bool>()) Klick("vorspulen", ("wie", new[] { "tag", "woche", "ereignis", "ereignis" }[Z(4)])); else Klick("seite", ("id", Seitennamen.AmBerg)); break;
                case Seitennamen.Frage: Klick("antwort", ("nr", Z(Math.Max(1, L("antworten").Count)))); break;
                case Seitennamen.Ziel: return;
                default: return;
            }
        }
    }

    public static void Abenteuer(int nr, string ziel, Action<Spielkern, string> halt)
    {
        var r = new Random(nr); using var t = new GanzeTour(nr); int Z(int n) => r.Next(n); int szenen = 0;
        JsonArray L(string n) => t.Werte[n]!.AsArray();
        void Klick(string art, params (string, JsonNode)[] d) { t.Klick(art, d); Haken?.Invoke(t); halt(t.Kern, "abenteuer:" + (t.Drueber ?? t.Seite)); }
        string Hier() => t.Drueber ?? t.Seite;
        void Pfeil(string z) => Klick("zeile_aendern", ("zeile", z), ("richtung", Z(2) * 2 - 1));
        Klick("neue_tour"); Pfeil("art"); if (ziel is null) Klick("wuerfeln"); else { Klick("gegend"); Klick("nehmen", ("gegend", ziel), ("berg", "")); } foreach (string z in new[] { "monat", "jahr", "tod" }) if (Z(3) == 0) Pfeil(z);
        Klick("weiter"); Klick("team_wuerfeln"); Klick("weiter");
        foreach (var z in L("zeilen").ToArray()) if (Z(3) == 0) Pfeil(z!["id"]!.GetValue<string>()); foreach (var o in L("nachschub").ToArray()) if (Z(3) == 0) Klick("nachschub", ("nr", o!["nr"]!.DeepClone()));
        Klick("los");
        while (Hier() != Seitennamen.Bericht && t.Klicks < 3000)
        {
            if (Hier() == Seitennamen.Frage) { Klick("antwort", ("nr", Z(2))); continue; }
            if (Hier() != Seitennamen.Abenteuer) return; szenen++; var wahl = L("wahl"); bool ende = t.Werte["ende"]!.GetValue<bool>();
            if (wahl.Count > 0) { Klick("wahl", ("nr", wahl[Z(wahl.Count)]!["nr"]!.DeepClone())); continue; }
            int wurf = Z(60); if (ende || wurf < 14) Klick("weiter", ("wie", "ereignis")); else if (wurf < 17) Klick("weiter", ("wie", "tag")); else if (wurf == 19 && L("zeilen").Count > 0) Pfeil(L("zeilen")[Z(L("zeilen").Count)]!["id"]!.GetValue<string>()); else if (wurf < 26 && L("sonst") is { Count: > 0 } so) Klick("sonst", ("id", so[Z(so.Count)]!["id"]!.DeepClone())); else Klick("weiter", ("wie", "ereignis"));
        }
    }

    private static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" };
    private static readonly BindingFlags Innen = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public static void Setze(object o, string name, object wert) => o.GetType().GetProperty(name, Innen)!.SetValue(o, wert);

    /// <summary>Eine Expedition direkt im Kern, mit Unglücken, selbst gespielten Etappen und Verschollenen (nach Zufallslauf).</summary>
    public static void Expedition(int nr, Action<Spielkern, string> halt)
    {
        var r = new Random(nr * 7919 + 13); bool Selten(int n) => r.Next(n) == 0; T Eins<T>(IReadOnlyList<T> l) => l[r.Next(l.Count)];
        Spielkern k;
        if (nr % 3 == 0) { k = EverestKarte.Kern(); int kl = 3 + r.Next(10), tr = r.Next(3) == 0 ? 0 : r.Next(20), ko = 5 + r.Next(5); EverestKarte.Beginne(k, nr, kl, tr, ko, 1963 + r.Next(25), 25 + r.Next(60), r.Next(3) > 0, spieler: r.Next(3) > 0); }
        else
        {
            int jahr = 1963 + r.Next(30); k = Neu(nr); k.Betrete(Ort.Eiger); k.BaueWelt(jahr, nr); const string route = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; var tag = new DateOnly(jahr, 6 + r.Next(3), 1 + r.Next(20)); int zahl = 2 + r.Next(10), ich = r.Next(-2, zahl); var l = new List<Mitglied>(); int i = -1; bool kennt = !Selten(3);
            foreach (var kl in k.Zufallsteam(route, zahl, jahr, (Vorlagenstufe)r.Next(4, 9))) { i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teile), 6); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = (Zielgewicht)r.Next(1, 4), Spieler = i == ich, Vertraut = m.Vertraut, Mag = m.Mag }); if (kennt) l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); }
            int leiter = Eins(l).Nummer; var ht = new HashSet<int>(); var v = k.PlaneExpedition(leiter, l, ht, MountainMaster.Kern.Linien.Linie.Aus(k.Gelaende!.Route(route)!), tag); if (v is null) return; k.BeginneExpedition(v, l, ht, leiter, tag, 8 + r.Next(40), 1 + r.Next(6));
        }
        using (k)
        {
            var X = k.Expedition!; X.SelbstEinteilen = Selten(5); int tage = 0, unglueck = r.Next(5); halt(k, "expedition:start");
            while (X.Stand == Expeditionsstand.Laeuft && ++tage < 150)
            {
                if (X.LagerFrage is { } f) { halt(k, "expedition:lagerfrage"); X.Waehle(f.Lager, Selten(8) ? null : Eins(f.Wege)); halt(k, "expedition"); continue; }
                if (unglueck > 0 && Selten(6))
                {
                    try { var da = X.Da.ToArray(); if (da.Length > 0) { var wer = Eins(da); int was = r.Next(3); if (was == 0) k.Koerperregeln.Verletze(wer.M.Koerper, Zustandsart.Beinbruch, (Stufe)r.Next(3, 5)); else if (was == 1) k.Koerperregeln.Verletze(wer.M.Koerper, (Zustandsart)r.Next(Enum.GetValues<Zustandsart>().Length), (Stufe)r.Next(1, 4)); else typeof(MountainMaster.Kern.Koerperregeln).GetMethod("Stirbt", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { wer.M.Koerper, (Todesursache)1, null }); } } catch (ArgumentException) { }
                }
                var chef = X.Chef; if (chef.M.Spieler || Selten(4)) { if (Selten(6) && X.Da.Any()) X.SchickeZumGipfel(X.Da.OrderBy(_ => r.Next()).Take(1 + r.Next(4)).Select(x => x.Nummer).ToArray()); if (Selten(25)) X.RufeZurueck(); if (Selten(120)) { X.BrichAb(); if (X.Stand != Expeditionsstand.Laeuft) break; } }
                var plan = X.Vorschlag().ToList();
                if (k.BeginneEtappe(plan) is { } t)
                {
                    t.Spielweise = (Spielweise)r.Next(3); int n = 0;
                    while (!k.Bergtour!.Fertig && ++n < 3000)
                    {
                        t = k.Bergtour!; if (Selten(15)) halt(k, "etappe");
                        if (t.Frage is { } f2) { halt(k, "etappe:frage"); t.Antworte(Selten(3) ? r.Next(f2.Moeglich.Count) : f2.Rat.Nr); } else if (t.Notfrage is { } q) { halt(k, "etappe:not"); t.AntworteNotfall(Selten(2) ? r.Next(q.Moeglich.Count) : q.Rat); } else t.Schritt();
                    }
                    halt(k, "etappe:ende");
                }
                k.RechneTag(plan); halt(k, "expedition");
            }
            halt(k, "expedition:ende"); k.BeendeExpedition(); halt(k, "expedition:danach");
        }
    }

    /// <summary>Eine Tour in Szenen, mit anderen Teams und Beinbruch.</summary>
    public static void Szenen(int nr, Action<Spielkern, string> halt)
    {
        var r = new Random(nr * 7919 + 13); bool Selten(int n) => r.Next(n) == 0; T Eins<T>(IReadOnlyList<T> l) => l[r.Next(l.Count)];
        var tour = Szenentouren.Alle[r.Next(Szenentouren.Alle.Length)]; int leute = 1 + r.Next(5); var weise = (Spielweise)(r.Next(8) == 0 ? 2 : r.Next(2)); bool andere = tour.Gegend == Ort.Eiger && Selten(2); int stufe = 4 + r.Next(5), bricht = Selten(2) ? r.Next(1, 8) : -1, n = 0;
        using var k = Szenentouren.Kern(tour, 5000 + nr, weise, leute, stufe); if (andere) k.BeginneMitAnderen(DateOnly.FromDateTime(k.Bergtour!.Gruppen[0].Beginn));
        halt(k, "szenen:start");
        while (++n < 1500)
        {
            if (k.Szenen!.Weiter() is not { } s) break; halt(k, "szenen");
            if (n == bricht) { var da = k.Bergtour!.Gruppen.SelectMany(g => g.Lebende).ToArray(); if (da.Length > 0) k.Koerperregeln.Verletze(Eins(da).Koerper, Zustandsart.Beinbruch, (Stufe)r.Next(3, 5)); halt(k, "szenen:bruch"); }
            var geht = Enumerable.Range(0, s.Wahlen.Count).Where(i => s.Wahlen[i].Geht).ToArray(); if (geht.Length > 0) k.Szenen!.Waehle(Selten(2) ? Eins(geht) : Szenentouren.Rat(s)); if (Selten(60)) k.Szenen!.Spielweise = (Spielweise)r.Next(3);
        }
        halt(k, "szenen:ende");
    }

    /// <summary>Der Anmarsch zu Fuß mit seinen Fragen (nach MarschTests).</summary>
    public static void Anmarsch(int nr, Action<Spielkern, string> halt)
    {
        using var k = Neu(nr + 1); k.Betrete(MountainMaster.Tests.Ort.Eiger); k.BaueWelt(1963, nr + 1);
        var l = MarschTests.Leute(k, 2 + nr % 7, spieler: nr % 2 == 0 ? 0 : -1, koennen: 3 + nr % 4); var weg = k.Marschregeln.Weg(nr % 2 == 0 ? "K2" : "Everest Süd", 1963, unruhig: true)!;
        var m = k.BeginneAnmarsch(weg, l, l[0].Nummer, new DateOnly(1963, 5, 1), nr % 5 == 0 ? 1 : 20 + nr % 3 * 100, nr % 7 == 0 ? 30 : 6 * 60, tiere: weg.Tier == MountainMaster.Kern.Leiten.Tragtier.Keins ? 0 : nr % 9);
        halt(k, "marsch:start"); int n = 0;
        while (!m.Angekommen && n++ < 200) { if (m.Frage is { } f) { halt(k, "marsch:frage"); k.BeantworteMarschfrage(f.Wahlen[(n + nr) % f.Wahlen.Count]); } else k.MarschBisEtwasPassiert(); halt(k, "marsch"); }
        halt(k, "marsch:ende");
    }
}
