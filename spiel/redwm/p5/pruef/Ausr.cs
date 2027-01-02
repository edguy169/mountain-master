using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fern;
namespace Pruef;

// Richtung (Art 30): dieselben Leute und Touren, nur die Ausrüstung ist anders. Wie Vergleich.Beginne, mit Baujahr der Teile, fehlenden Teilen und Zustand.
public static class Ausr
{
    const BindingFlags A = (BindingFlags)(-1);
    public static void Lauf()
    {
        string gegend = Start.Opt("--gegend", "massiv_07_matterhorn"), auf = Start.Opt("--auf", "ROUTE_MATTERHORN_H_RNLI_RIDGE"), ab = Start.Opt("--ab", "MM_NEU_MATTERHORN_ABSTIEG");
        int zahl = Start.Zahl("--zahl", 200), stufe = Start.Zahl("--stufe", 6), jahr = Start.Zahl("--jahr", 1975), monat = Start.Zahl("--monat", 8), leute = Start.Zahl("--leute", 2);
        bool wand = Start.Opt("--wand", "nein") == "ja", eis = Start.Opt("--eis", "ja") == "ja";
        using var haupt = Vergleich.Karte(gegend);
        var t = new Vergleich.Fall("p5a", gegend, auf, ab, jahr, monat, 4, Schwerpunkt.Allrounder, stufe, wand, 4, eis);
        foreach (var v in Start.Opt("--varianten", "normal;bau=1963").Split(';'))
        {
            int bau = jahr; var ohne = new HashSet<string>(); var zustand = Geraetezustand.Gut; bool halb = false; double rationen = 4, start = 4;
            foreach (var p in v.Split(',')) { var x = p.Split('='); if (x[0] == "bau") bau = int.Parse(x[1]); if (x[0] == "rationen") rationen = double.Parse(x[1], System.Globalization.CultureInfo.InvariantCulture); if (x[0] == "start") start = double.Parse(x[1]); if (x[0] == "ohne") foreach (var w in x[1].Split('+')) ohne.Add(w); if (x[0] == "zustand") zustand = Enum.Parse<Geraetezustand>(x[1]); }
            int oben = 0, tote = 0, n = 0; double std = 0; var ursachen = new SortedDictionary<string, int>();
            for (int i = 0; i < zahl; i++)
            {
                if (i % 10 == 0) { haupt.BaueWelt(jahr, 5000 + i / 10); _ = haupt.Vorausschau; }
                haupt.VergissKoerper(); var tour = Beginne(haupt, t with { Rationen = rationen, Start = start }, i, leute, bau, ohne, zustand, halb); tour.Laufe(); var a = Vergleich.Werte(tour); foreach (var g in tour.Gruppen) foreach (var l in g.Leute) if (!l.Lebt) { string c = l.Koerper.Ursache.ToString(); ursachen[c] = ursachen.GetValueOrDefault(c) + 1; } if (a.Oben) oben++; tote += a.Tote; std += a.Stunden; n += tour.Gruppen.Sum(g => g.Leute.Count);
            }
            Console.WriteLine($"{auf} stufe {stufe} jahr {jahr} [{v}]: oben {100.0 * oben / zahl:0.0} von 100 Touren, Tote {tote} von {n}, Stunden {std / zahl:0.0}; Ursachen {string.Join(", ", ursachen.Select(u => $"{u.Key} {u.Value}"))}");
        }
    }

    static Bergtour Beginne(Spielkern k, Vergleich.Fall t, int nr, int leute, int bau, HashSet<string> ohne, Geraetezustand zustand, bool halb)
    {
        var w = new Zufall($"vergleich|{t.Name}|{nr}"); var g = k.Gelaende!; var auf = g.Route(t.Auf)!; var wer = new Kletterer[leute]; var kartei = new Kartei();
        var leihe = typeof(Kartei).GetMethod("Leihe", A)!; var wuerfel = typeof(Spielkern).GetMethod("SetzeWuerfel", A)!;
        for (int i = 0; i < leute; i++) { wer[i] = MountainMaster.Kern.NeuerKletterer.AusVorlage(k.Anlage, kartei, w, new Vorlage(t.Wer, (Vorlagenstufe)(t.Stufe - nr % 3)), t.Jahr).Fertig(kartei, w); wer[i].Nummer = 1_000_000 + nr * 10 + i; leihe.Invoke(k.Kartei, new object[] { wer[i] }); }
        var tag = new DateTime(t.Jahr, t.Monat, 1).AddDays(w.RandRange(28)); double hoch = auf.Felder.Max(f => g.Z[f]); while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, hoch, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
        wuerfel.Invoke(k, new object[] { w }); var teile = new List<string> { Teil.Seil, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" }; if (t.Eis) teile.AddRange(new[] { Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete }); if (t.Wand) teile.AddRange(new[] { Teil.Steigklemmen, Teil.Nachzug, Teil.Trittleitern, "schlafplatz" });
        teile.RemoveAll(ohne.Contains);
        k.BeginneTour(wer.Select(x => x.Nummer), auf.Felder[0], DateOnly.FromDateTime(tag));
        var tour = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = t.Start, Ausgangspunkt = auf.Felder[0], Ziellinie = t.Auf }); tour.Spielweise = Spielweise.Ueberspringen; Func<int, bool> steht = k.Welt.Jahr.Steht;
        var gr = new Berggruppe { Auf = Weg.Auf(g, auf, k.Unterwegs.Regeln, false, steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, k.Unterwegs.Regeln, true, steht), Beginn = tag.AddHours(t.Start), Nachziehen = t.Wand };
        var alt = bau == t.Jahr ? k.Welt.Jahr : new Weltjahr(k.Daten, k.Welt.Ausruestung, g, bau);
        foreach (var x in wer)
        {
            var aus = Ausstattung.Neueste(alt, teile.ToArray()); if (zustand != Geraetezustand.Gut) foreach (var (id, geraet) in aus.Alle.ToArray()) geraet.Zustand = zustand;
            var m = k.Mitglied(x.Nummer, aus, t.Wand ? 11 : 7.5); m.Ziel = t.Stufe >= 7 ? Zielgewicht.Gross : Zielgewicht.Normal; m.Rationen = t.Rationen; gr.Leute.Add(m);
        }
        tour.Beginne(gr); return tour;
    }
}
