using System.Text;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Szenen;

/// <summary>Ganze Touren als Text, so wie sie das Spiel erzählt (S5.1). Gebaut wird der ganze Kern, die Leute sind gewürfelt.</summary>
public static class Szenentouren
{
    public sealed record Tour(string Name, string Gegend, string Auf, string Ab, int Jahr, int Monat, double Start, Schwerpunkt Wer, int Stufe, bool Wand, double Rationen);
    public static readonly Tour[] Alle =
    {
        new("nose", Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", "MM_NEU_EL_CAPITAN_EAST_LEDGES", 1975, 6, 6, Schwerpunkt.FelsBigWall, 7, true, 6),
        new("eiger", Ort.Eiger, "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", "MM_NEU_EIGER_ABSTIEG", 1966, 7, 3, Schwerpunkt.EisMixed, 7, false, 4),
        new("westflanke", Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", "MM_NEU_EIGER_ABSTIEG", 1966, 7, 4, Schwerpunkt.EisMixed, 5, false, 2),
        new("wadirum", Ort.WadiRum, "ROUTE_JEBEL_RUM_HAMMADS_WAY", "MM_NEU_JEBEL_RUM_ABSTIEG", 1986, 10, 7, Schwerpunkt.FelsBigWall, 5, false, 2),
    };

    /// <summary>Ein Kern, in dem die Tour beginnt. Wer spielt, ist der Erste.</summary>
    /// <param name="kippt">Sie gehen bei gutem Wetter los, und am Tag darauf ist es nicht mehr gut.</param>
    public static Spielkern Kern(Tour t, long saat, Spielweise weise, int leute = 2, int? stufe = null, bool szenen = true, bool kippt = false)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Karte(t.Gegend) ?? throw new PruefungFaelltAus($"die Karte {t.Gegend} liegt nur in mountain-master-maps und ist hier nicht da")).Ok, "Gegend"); k.BaueWelt(t.Jahr, saat); var g = k.Gelaende!; var auf = g.Route(t.Auf)!;
        var tag = new DateTime(t.Jahr, t.Monat, 5).AddDays(saat * 7 % 20); double hoch = auf.Felder.Max(f => g.Z[f]); bool Gut(DateTime d) => Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt!.Zone, hoch, DateOnly.FromDateTime(d))); while (!Gut(tag) || kippt && Gut(tag.AddDays(1))) tag = tag.AddDays(1);
        var team = Enumerable.Range(0, leute).Select(_ => k.NeuerKletterer(new Vorlage(t.Wer, (Vorlagenstufe)(stufe ?? t.Stufe)), t.Jahr).Fertig(k.Kartei, k.Wuerfel)).ToArray();
        var tour = k.NeueTour(new Tourverlauf { Gegend = t.Gegend, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = t.Start, Ausgangspunkt = auf.Felder[0], Ziellinie = t.Auf }); tour.Spielweise = weise; Func<int, bool> steht = k.Welt!.Jahr.Steht;
        var gr = new Berggruppe { Auf = Weg.Auf(g, auf, k.Unterwegs.Regeln, false, steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, k.Unterwegs.Regeln, true, steht), Beginn = tag.AddHours(t.Start), Nachziehen = t.Wand };
        var teile = new List<string> { Teil.Seil, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" }; if (t.Gegend == Ort.Eiger) teile.AddRange(new[] { Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete }); if (t.Wand) teile.AddRange(new[] { Teil.Steigklemmen, Teil.Nachzug, Teil.Trittleitern, "schlafplatz" });
        for (int i = 0; i < leute; i++)
        {
            var m = k.Mitglied(team[i].Nummer, Ausstattung.Neueste(k.Welt.Jahr, teile.ToArray()), t.Wand ? 11 : 7.5); m.Ziel = t.Stufe >= 7 ? Zielgewicht.Gross : Zielgewicht.Normal; m.Rationen = t.Rationen;
            if (i == 0) m = new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Spieler = true, Ziel = m.Ziel, Rationen = m.Rationen, Vertraut = m.Vertraut, Mag = m.Mag }; gr.Leute.Add(m);
        }
        tour.Beginne(gr); if (szenen) k.BeginneSzenen(); return k;
    }

    /// <summary>So wählt der Spieler in den Prüfungen: was sein Kletterer rät.</summary>
    public static int Rat(Szene s) { int i = s.Wahlen.ToList().FindIndex(w => w.Rat); return i >= 0 ? i : s.Wahlen.ToList().FindIndex(w => w.Geht); }

    /// <summary>Spielt die Tour bis zum Ende und schreibt sie als Text mit.</summary>
    public static string Lauf(Spielkern k, StringBuilder? aus = null, Action<Szene>? sieh = null, int hoechstens = 5000)
    {
        aus ??= new StringBuilder(); var f = k.Szenen!; var T = k.Texte; int n = 0;
        while (f.Weiter() is { } s)
        {
            Ist.Wahr(++n < hoechstens, "hört nicht auf"); aus.AppendLine($"\n[{s.Nr + 1}] {s.Tag:d. M.}  {f.Kopf(s)}{(s.Notfall ? "  (red stripe)" : "")}"); if (s.Ergebnis.Count > 0) aus.AppendLine("  " + string.Join(" ", s.Ergebnis.Select(f.Text))); if (s.Jetzt.Count > 0) aus.AppendLine("  " + string.Join(" ", s.Jetzt.Select(f.Text)));
            foreach (var x in s.Gesagt) aus.AppendLine(x.Gesprochen ? $"  {f.Erzaehler.Name(x.Wer!.Value)}: \"{f.Text(x)}\"" : "  " + f.Text(x)); foreach (var w in s.Wahlen) aus.AppendLine($"    {(w.Geht ? "-" : "x")} {f.Text(w)}{(w.Meinung is { } m ? "  (" + T.Hole(m) + ")" : "")}{(w.Grund is { } gr ? "  (" + T.Hole(gr) + ")" : "")}{(w.Rat ? " *" : "")}");
            sieh?.Invoke(s); if (s.Wahlen.Any(w => w.Geht)) f.Waehle(Rat(s));
        }
        aus.AppendLine("\n--- Report ---"); foreach (var z in f.Bericht()) aus.AppendLine($"  {T.Hole(z.Name)}: {T.Hole(z.Wert)}"); return aus.ToString();
    }

    /// <summary>Einem bricht unterwegs das Bein, nach so vielen Szenen.</summary>
    public static string MitBeinbruch(Spielkern k, int wer, int nach, StringBuilder? aus = null, Action<Szene>? sieh = null) { int n = 0; return Lauf(k, aus, s => { sieh?.Invoke(s); if (++n == nach && k.Bergtour!.Gruppen[0].Leute.Count > wer) k.Koerperregeln.Verletze(k.Bergtour.Gruppen[0].Leute[wer].Koerper, Zustandsart.Beinbruch, Stufe.Schwer); }); }

    /// <summary>Für Beispiele im Bericht: dotnet run -- szenen --filter eiger --stufe 7.</summary>
    public static void Zeige(string filter, long saat, Spielweise weise, TextWriter aus, int? stufe = null, int leute = 2, string sprache = "en", int? bricht = null, bool andere = false)
    {
        foreach (var t in Alle.Where(t => t.Name.Contains(filter))) { using var k = Kern(t, saat, weise, leute, stufe); k.Texte.WaehleSprache(sprache); aus.WriteLine($"===== {t.Name}, Saat {saat}, {weise} ====="); if (Environment.GetEnvironmentVariable("MM_PLAN") is not null) foreach (var gr in k.Bergtour!.Gruppen) aus.WriteLine($"Plan {gr.Plan.Stunden:0.0} h hinauf, {gr.Auf.Stellen.Count} Stellen, Länge {gr.Auf.LaengeM:0} m, hoch {gr.Auf.Aufstieg:0} m, Werte {string.Join(" ", gr.Auf.Stellen.Select(x => x.Wert))}, " + string.Join(" ", gr.Auf.Stellen.Select((x, i) => $"{gr.Plan.StundenAb[i] - gr.Plan.StundenAb[i + 1]:0.0}"))); if (andere) k.BeginneMitAnderen(DateOnly.FromDateTime(k.Bergtour!.Gruppen[0].Beginn)); aus.WriteLine(bricht is { } b ? MitBeinbruch(k, b, 3) : Lauf(k)); aus.WriteLine($"  Szenen {k.Szenen!.Tagebuch.Count}, mit Frage {k.Szenen.Tagebuch.Count(s => s.Wahlen.Count > 0)}"); }
    }
}
