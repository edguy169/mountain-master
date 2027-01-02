using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Feste Aufgabe in einer Expedition (P98, Schritt 3). Sie wird nicht jeden Tag neu gewürfelt.</summary>
public enum Bergaufgabe : byte { Alles, WegVorbereiten, Lasten, Gipfel, Helfer, Reserve }

/// <summary>Wer welche Aufgabe hat.</summary>
/// <param name="Gruppe">Bei Lasten der Trupp, beim Gipfel die Gruppe, ab 0. Wer in keiner Gipfelgruppe ist, hat bei <paramref name="Gipfelgruppe"/> -1.</param>
public sealed record Eingeteilt(int Wer, Bergaufgabe Rolle, int Gruppe, int Gipfelgruppe = -1, bool Fuehrt = false);

/// <summary>Einer, der mitgeht, für den Planer.</summary>
/// <param name="ZuSchwer">Um so viel ist die schwerste bekannte Stelle zu schwer für ihn.</param>
public sealed record Expeditionsmitglied(Person Person, Kletterer Wer, bool Hochtraeger, double ZuSchwer, Zielgewicht Ziel = Zielgewicht.Normal, double Obergrenze = 100, bool Versprochen = false, bool Leiter = false, bool Gast = false)
{
    public int Nummer => Person.Nummer;
    public Anwaerter Anwaerter => new(Person, Obergrenze, ZuSchwer, Ziel, Versprochen);
}

/// <summary>Der Berg, wie ihn der Leiter kennt. Alle Zeiten sind seine Schätzung.</summary>
/// <param name="Plaetze">Vom Basislager nach oben, Platz 0 ist das Basislager.</param>
/// <param name="MitLast">Stunden von Platz zu Platz für den Langsamsten mit halber Last.</param>
/// <param name="OhneLast">Dasselbe für einen gewöhnlichen Kletterer ohne Last.</param>
/// <param name="GipfelUndZurueck">Stunden von diesem Platz zum Gipfel und wieder hierher.</param>
/// <param name="AnEinemTag">Kommen die, die Lasten tragen, an einem Tag vom einen Platz zum anderen und zurück?</param>
/// <param name="Eis">Ist die schwerste bekannte Stelle Eis oder Schnee?</param>
public sealed record Bergprofil(IReadOnlyList<Platzangebot> Plaetze, Func<int, int, double> MitLast, Func<int, int, double> OhneLast, Func<int, double> GipfelUndZurueck, Gipfelgelaende Oben, bool Eis = true, Func<int, int, bool>? AnEinemTag = null, Func<int, double>? GipfelKraft = null, Lagerplaner.Angriffsblick? Angriff = null)
{
    /// <summary>So viele Stunden dürfen Hinweg und Rückweg am Gipfeltag dauern, null für den üblichen Wert.</summary>
    public double? GipfeltagHoechstens { get; init; }
    /// <summary>Eine Firma hat den Weg hergerichtet (P166, FIX-16).</summary>
    public bool Hergerichtet { get; init; }
}

/// <summary>Der grobe Plan von zuhause (P172). Im Basislager und am Berg wird er nur noch genauer.</summary>
/// <param name="Aufbau">Tage vom Basislager bis zum Gipfel, die Mitte vieler Durchläufe, dazu 10 und 90 von 100.</param>
/// <param name="RundenTage">So lange braucht der Langsamste der Gipfelleute zum Anpassen.</param>
/// <param name="Tage">Alles zusammen samt Rückweg ins Basislager und Reserve, wie der Leiter es schätzt. Mit wenig Führung liegt er daneben.</param>
/// <param name="ZuWenigHoehe">Wer nach den Runden trotzdem krank würde. Den nimmt der Planer erst nach allen anderen für den Gipfel, endgültig entschieden wird am Berg.</param>
public sealed record Expeditionsplan(Lagerzahl Zahl, IReadOnlyList<Geplant> Lager, double Basis, double[] Hoehen, int Gross, Lagerbedarf[] Bedarf, Reserve Reserve, bool Flaschen, int Gipfelgruppe, int Gipfelgruppen, (double Mitte, double Von, double Bis) Aufbau, double RundenTage, double Tage, IReadOnlyList<Eingeteilt> Leute, IReadOnlyDictionary<int, Rundenplan> Runden, IReadOnlyList<int> ZuWenigHoehe)
{
    public double Kg => Bedarf.Sum(b => b.Kg);
    /// <summary>Der Plan geht nur auf, wenn auch über dem letzten Lager Seile hängen. Das Gipfelteam legt sie zuerst.</summary>
    public bool Gipfelseile { get; init; }
    /// <summary>So viel wiegt in diesem Jahr eine Sauerstoffflasche (FIX-13, Fund 71, vorher immer 6 kg).</summary>
    public double FlascheKg { get; init; } = 6;
    /// <summary>So viele Stunden rechnet der Plan für den Weg zu jedem Lager, ohne Last, an einem gewöhnlichen Tag.</summary>
    public double[] Stunden { get; init; } = Array.Empty<double>();
    /// <summary>Wenigstens die Hälfte der Kletterer geht ohne Flasche. Dann werden wie ohne Flaschen nur die Lager bis rund 7.300 m vorher aufgebaut (P242, FIX-18).</summary>
    public bool MeistOhne { get; init; }
    /// <summary>Wer ohne Flasche geht, obwohl das Team welche hat (EICHEN-P). Leer, wenn alle gleich gehen.</summary>
    public IReadOnlyList<int> Ohne { get; init; } = Array.Empty<int>();
    /// <summary>Nimmt er Flaschen? Hochträger tun es, sobald welche da sind.</summary>
    public bool MitFlasche(int wer) => Flaschen && !Ohne.Contains(wer);
    public Eingeteilt? Von(int nummer) => Leute.FirstOrDefault(l => l.Wer == nummer);
}

/// <summary>
/// Der eine Planer für alle Leiter der Spielwelt (P98, P172 bis P174, P236, P237). Der Knopf Planen lassen benutzt genau diesen, mit der Führung und dem Charakter der eigenen Figur.
/// </summary>
public sealed class Expeditionsplaner
{
    public const int TruppBis = 7, TruppFuehrenAb = 5; private const double FixseilUeberStelle = 1;       // P98, P163 und daten/hochtraeger.json
    public Lagerplaner Lager { get; } public Aufbauplaner Aufbau { get; } public Akklimatisierungsplaner Hoehe { get; } public Gipfelwahl Gipfel { get; } public Leiterregeln Regeln { get; }
    public Expeditionsplaner(Lagerplaner lager, Aufbauplaner aufbau, Akklimatisierungsplaner hoehe, Gipfelwahl gipfel, Leiterregeln regeln) { Lager = lager; Aufbau = aufbau; Hoehe = hoehe; Gipfel = gipfel; Regeln = regeln; }

    public static Reserve Charakter(Person p) => Lagerplaner.NachCharakter(p.Wesen.Hat(Wesen.Waghalsig), p.Wesen.Hat(Wesen.Vorsichtig));
    /// <summary>So vorsichtig rechnet er mit der Höhe (P173, Vorlage: mutig 1, normal 1,15, vorsichtig 1,3).</summary>
    public static double Hoehenvorsicht(Reserve r) => r switch { Reserve.Knapp => 1, Reserve.MitSpielraum => 1.3, _ => 1.15 };

    /// <summary>Ab so vielen Leuten ist es eine große Expedition. Sie nimmt Sauerstoff für jedes Mitglied mit, damit nach dem ersten Gipfel jeder Gesunde noch einmal gehen kann, solange Wetter und Vorräte reichen (EICHEN-D, ANNAHME).</summary>
    public const int FlaschenFuerAlle = 16;
    /// <summary>Rechnet die ganze Expedition einmal grob durch. null, wenn es keinen Weg mit Schlafplätzen gibt.</summary>
    /// <param name="flaschen">Gehen sie mit Sauerstoff?</param>
    /// <param name="zufall">Von -1 bis 1, wie weit sich der Leiter bei den Tagen verschätzt. 0 für den, der selbst einteilt.</param>
    /// <param name="reserve">Was der Spieler einstellt, null nach dem Charakter.</param>
    /// <param name="zahl">Wenige, normal oder viele Lager, null lässt den Leiter wählen.</param>
    /// <param name="mehrRunden">Der Spieler will so viele Runden mehr oder weniger, als vorgeschlagen.</param>
    /// <param name="nurDieExpedition">Er plant nur oder leitet für Verein oder Staat, dann nimmt er die Besten (P236).</param>
    /// <param name="ohne">Wer ohne Flasche geht, wenn das Team welche hat.</param>
    public Expeditionsplan? Plane(Person leiter, IReadOnlyList<Expeditionsmitglied> leute, Bergprofil berg, int jahr, bool flaschen, double flascheKg = 6, double zufall = 0, Reserve? reserve = null, Lagerzahl? zahl = null, int mehrRunden = 0, bool nurDieExpedition = false, IReadOnlyList<int>? felderFest = null, IReadOnlyCollection<int>? ohne = null)
    {
        var r = reserve ?? Charakter(leiter); double anteil = Lager.ReserveAnteil(r, leiter.Wesen.Hat(Wesen.Stur)); int team = leute.Count, arbeiter = Math.Max(2, leute.Count(l => !l.Gast)); double kraft = leute.Where(l => !l.Gast).DefaultIfEmpty(leute[0]).Average(l => l.Person[Faehigkeit.Kraft]), pech = Pech(leiter[Faehigkeit.Fuehrung]);
        int[] ohneLuft = !flaschen || ohne is null ? Array.Empty<int>() : leute.Where(l => !l.Hochtraeger && ohne.Contains(l.Nummer)).Select(l => l.Nummer).ToArray();
        // Ein kleines Team ohne Hochträger und ohne Flaschen zieht zusammen hinauf, wie im Alpinstil, solange oben keine Kletterstelle alle warten lässt (EICHEN-C, ANNAHME: bis sechs Leute)
        bool zusammen = !flaschen && team <= KleinBis && leute.All(l => !l.Hochtraeger) && berg.Oben != Gipfelgelaende.SteilOderUnbekannt;
        var plaene = new List<(Lagerzahl Zahl, List<Geplant> L, int Gross, double Tage)>();
        // Der Spieler hat die Lager selbst gesetzt (SPIELTEST-2, Punkt 7). Dann rechnet der Planer nur noch, was das kostet
        if (felderFest is not null)
        {
            var plaetze = Enumerable.Range(1, Math.Max(0, berg.Plaetze.Count - 1)).Where(i => felderFest.Contains(berg.Plaetze[i].Feld)).DistinctBy(i => berg.Plaetze[i].Feld).ToArray(); if (plaetze.Length == 0) return null;
            var eigene = plaetze.Select((p, i) => new Geplant(p, berg.MitLast(i == 0 ? 0 : plaetze[i - 1], p), !berg.Plaetze[p].Sicher && berg.Plaetze[p].StufeMoeglich)).ToList(); int gross = Lager.GrossesLager(eigene, berg.Plaetze);
            plaene.Add((zahl ?? Lagerzahl.Normal, eigene, gross, Tage(eigene, gross, 2).Mitte));
        }
        else foreach (var z in zahl is { } fest ? new[] { fest } : Enum.GetValues<Lagerzahl>())
        {
            var l = Lager.WaehleLager(berg.Plaetze, berg.MitLast, berg.GipfelUndZurueck, z, berg.AnEinemTag, berg.GipfelKraft, berg.Angriff, berg.GipfeltagHoechstens); if (l is null || plaene.Any(p => p.L.Count == l.Count)) continue;
            int gross = l.Count == 0 ? 0 : Lager.GrossesLager(l, berg.Plaetze); plaene.Add((z, l, gross, l.Count == 0 ? 1 : Tage(l, gross, 2).Mitte));
        }
        if (plaene.Count == 0) return null;
        // Ein Plan, mit dem das letzte Lager nie steht, ist keiner, auch wenn er die wenigsten Lager hat (EICHEN-D, am Lhotse waren es 263 Tage)
        if (plaene.Any(p => p.Tage < Aufbauplaner.Nie)) plaene.RemoveAll(p => p.Tage >= Aufbauplaner.Nie);
        var wahl = plaene[plaene.Count == 1 ? 0 : Lager.WaehlePlan(plaene.Select(p => (p.L.Count, p.Tage)).ToArray(), r)];
        double basis = berg.Plaetze[0].Hoehe; var hoehen = wahl.L.Select(x => berg.Plaetze[x.Platz].Hoehe).ToArray(); double vorsicht = Hoehenvorsicht(r);
        // Zuerst das Anpassen: Wer es nie so weit bringt, kommt für den Gipfel nicht in Frage
        var runden = leute.ToDictionary(l => l.Nummer, l => Runden(l)); var zuHoch = leute.Where(l => runden[l.Nummer].KrankBeimGipfel >= 46).Select(l => l.Nummer).ToArray();
        Rundenplan Runden(Expeditionsmitglied m)
        {
            var p = Hoehe.Plane(m.Wer, basis, hoehen, vorsicht); if (mehrRunden == 0 || hoehen.Length == 0) return p;
            var l = p.Runden.ToList(); for (int i = 0; i > mehrRunden && l.Count > 0; i--) l.RemoveAt(l.Count - 1); for (int i = 0; i < mehrRunden; i++) { var ziele = Hoehe.Ziele(basis, hoehen); if (ziele.Count == 0) break; int lg = ziele[Math.Min(l.Count, ziele.Count - 1)]; l.Add(Hoehe.Als(lg, hoehen[lg], l.Count)); }
            return p with { Runden = l, Tage = l.Sum(x => x.Naechte + x.UntenTage + Hoehe.Unterwegs(basis, hoehen, x.Lager).Count) };
        }
        var kletterer = leute.Where(l => !l.Hochtraeger).ToArray(); int fit = kletterer.Count(l => Gipfel.KommtInFrage(l.Anwaerter));
        bool eng = wahl.L.Count > 0 && wahl.L[^1].Eng; int gruppe = Math.Max(2, Gipfel.WieViele(fit, team, berg.Oben, eng, tageMit: wahl.L.Count == 0 ? null : n => Tage(wahl.L, wahl.Gross, n).Mitte));
        if (zusammen) gruppe = Math.Max(gruppe, fit);
        var (gruppen, einteilung) = Einteilen(leiter, leute, berg, gruppe, zuHoch, nurDieExpedition, zusammen);
        var aufbau = wahl.L.Count == 0 ? (1, 1, 1) : Tage(wahl.L, wahl.Gross, gruppe); var bedarf = wahl.L.Count == 0 ? Array.Empty<Lagerbedarf>() : Bedarf(wahl.L, wahl.Gross, gruppe);
        double angepasst = einteilung.Where(e => e.Gipfelgruppe >= 0).Select(e => runden[e.Wer].Tage).DefaultIfEmpty(0).Max(), runter = Math.Ceiling(wahl.L.Count / 3.0);
        // Gebaut und angepasst wird nebeneinander, zum Gipfel geht es erst, wenn beides fertig ist
        double tage = (Math.Max(aufbau.Item1, angepasst + (wahl.L.Count == 0 ? 1 : Hoehe.Unterwegs(basis, hoehen, wahl.L.Count - 1).Count + 2)) + runter) * (1 + anteil) * Lager.Irrtum(leiter[Faehigkeit.Fuehrung], zufall);
        return new(wahl.Zahl, wahl.L, basis, hoehen, wahl.Gross, bedarf, r, flaschen, gruppe, gruppen, aufbau, angepasst, tage, einteilung, runden, zuHoch) { FlascheKg = flascheKg, Ohne = ohneLuft, Stunden = wahl.L.Select((l, i) => berg.OhneLast(i == 0 ? 0 : wahl.L[i - 1].Platz, l.Platz)).ToArray() };

        Lagerbedarf[] Bedarf(List<Geplant> l, int gross, int gruppe)
        {
            int kl = leute.Count(x => !x.Hochtraeger), oben = flaschen && team >= FlaschenFuerAlle ? kl : Math.Min(gruppe * 2, Math.Max(2, kl));
            // Gehen nicht alle mit Flasche, kann trotzdem jeder dran sein, der eine nimmt. Sicher gerechnet sind also möglichst viele von ihnen im Gipfelteam
            (int, int)? luft = ohneLuft.Length == 0 ? null : Math.Min(oben, kl - ohneLuft.Length) is var mit ? (mit, Math.Min(oben - mit, ohneLuft.Length)) : null;
            return Lager.Bedarf(l.Count, gross, team, gruppe, oben, flaschen, anteil, flascheKg, zusammen, luft);
        }
        (double Mitte, double Von, double Bis) Tage(List<Geplant> l, int gross, int gruppe)
        {
            var h = l.Select(x => berg.Plaetze[x.Platz].Hoehe).Prepend(berg.Plaetze[0].Hoehe).ToArray(); var st = new double[l.Count]; for (int i = 0; i < st.Length; i++) st[i] = berg.OhneLast(i == 0 ? 0 : l[i - 1].Platz, l[i].Platz);
            return Aufbau.Tage(new Aufbaulage(h, st, Bedarf(l, gross, gruppe).Select(b => b.Kg).ToArray(), gross, arbeiter, jahr, kraft, pech, Aufbau.GutUnten, Aufbau.GutOben) { Hergerichtet = berg.Hergerichtet });
        }
    }

    public const int KleinBis = 6;
    /// <summary>So oft geht an einem Tag etwas schief, je nach Führung (Vorlage planer2.py): 25 % bei 2, 10 % bei 6, 2 % bei 10.</summary>
    public static double Pech(double fuehrung) { double[] x = { 2, 4, 6, 8, 10 }, y = { .25, .18, .10, .05, .02 }; if (fuehrung <= 2) return y[0]; for (int i = 1; i < 5; i++) if (fuehrung <= x[i]) return y[i - 1] + (y[i] - y[i - 1]) * (fuehrung - x[i - 1]) / 2; return y[^1]; }

    /// <summary>
    /// Gibt jedem eine feste Aufgabe (P98, Schritt 3). Bis drei Leute machen alles nacheinander, bis sieben geht eine Seilschaft vor und der Rest trägt, ab acht gibt es alle Aufgaben und mindestens zwei Gipfelgruppen.
    /// </summary>
    public (int Gruppen, IReadOnlyList<Eingeteilt> Leute) Einteilen(Person leiter, IReadOnlyList<Expeditionsmitglied> leute, Bergprofil berg, int gruppe, IReadOnlyCollection<int>? zuHoch = null, bool nurDieExpedition = false, bool zusammen = false)
    {
        var kl = leute.Where(l => !l.Hochtraeger).ToArray(); var anw = kl.Select(l => l.Anwaerter).ToArray(); int leitet = Array.FindIndex(kl, l => l.Leiter); var f = berg.Eis ? Faehigkeit.Eis : Faehigkeit.Fels;
        var reihe = Gipfel.Reihenfolge(leiter, anw, leitet, berg.Eis, nurDieExpedition).OrderBy(i => zuHoch?.Contains(kl[i].Nummer) == true && !anw[i].Versprochen).ToList(); var gipfel = new Dictionary<int, int>(); int gruppen = 0;
        zusammen |= leute.Count <= 3; int hoechstens = zusammen ? 1 : 2;       // wer danach noch kann, geht, wenn es so weit ist
        while (reihe.Count >= 2 && gruppen < hoechstens)
        {
            int n = Math.Min(gruppe, reihe.Count); if (reihe.Count - n == 1 && n == 2) n = 3; var t = Gipfel.Team(reihe, anw, n); if (t.Count == 0) break;
            foreach (int i in t) { gipfel[kl[i].Nummer] = gruppen; reihe.Remove(i); } gruppen++;
        }
        int Gg(Expeditionsmitglied m) => gipfel.TryGetValue(m.Nummer, out int g) ? g : -1; if (zusammen) return (gruppen, leute.Select(l => new Eingeteilt(l.Nummer, Bergaufgabe.Alles, 0, Gg(l), l.Leiter)).ToArray());
        var rolle = new Dictionary<int, (Bergaufgabe R, int G)>(); foreach (var l in kl) if (Gg(l) >= 0) rolle[l.Nummer] = (Bergaufgabe.Gipfel, Gg(l));
        // Der Weg: vier Starke, die nicht als Erste zum Gipfel sollen. In kleinen Teams reicht eine Seilschaft, und wenn sonst keiner da ist, macht es die zweite Gipfelgruppe oder auch die erste
        int vorne = leute.Count >= 8 ? 4 : 2; bool Kann(Expeditionsmitglied m) => -m.ZuSchwer >= FixseilUeberStelle;
        foreach (var m in leute.Where(l => !l.Gast).OrderBy(l => Gg(l) switch { -1 => 0, 0 => 2, _ => 1 }).ThenByDescending(Kann).ThenByDescending(l => l.Person[f] + (l.Person[Faehigkeit.Hoehe] + l.Person[Faehigkeit.Ausdauer]) / 4.0).Where(l => leute.Count >= 8 ? Gg(l) != 0 : true).Take(vorne)) rolle[m.Nummer] = (Bergaufgabe.WegVorbereiten, 0);
        foreach (var m in leute.Where(l => l.Gast && !rolle.ContainsKey(l.Nummer))) rolle[m.Nummer] = (Bergaufgabe.Reserve, 0); var rest = leute.Where(l => !rolle.ContainsKey(l.Nummer)).ToList();          // Gäste einer Firma tragen nicht (FIX-18)
        if (leute.Count >= 8)
        {
            // Zwei Helfer tragen das letzte Lager hoch, das können die mit Kraft und Höhe
            foreach (var m in rest.OrderByDescending(l => l.Person[Faehigkeit.Hoehe] + l.Person[Faehigkeit.Kraft]).Take(2).ToArray()) { rolle[m.Nummer] = (Bergaufgabe.Helfer, 0); rest.Remove(m); }
            // Ein Kletterer bleibt als Reserve, wenn einer übrig ist
            if (rest.Count(l => !l.Hochtraeger) >= 2 && rest.Where(l => !l.Hochtraeger).MaxBy(l => Gipfelwahl.Wert(l.Anwaerter, berg.Eis)) is { } ersatz) { rolle[ersatz.Nummer] = (Bergaufgabe.Reserve, 0); rest.Remove(ersatz); }
        }
        // Trupps bis sieben, geführt von einem Kletterer oder einem Hochträger, der führen kann
        int trupps = (rest.Count + TruppBis - 1) / TruppBis; var fuehrer = rest.Where(l => !l.Hochtraeger || l.Wer[Faehigkeit.Fuehrung] >= TruppFuehrenAb).OrderByDescending(l => l.Wer[Faehigkeit.Fuehrung]).Take(trupps).Select(l => l.Nummer).ToList();
        int tr = 0; foreach (int n in fuehrer) rolle[n] = (Bergaufgabe.Lasten, tr++); int k = 0; foreach (var m in rest.Where(l => !fuehrer.Contains(l.Nummer))) rolle[m.Nummer] = (Bergaufgabe.Lasten, trupps == 0 ? 0 : k++ % trupps);
        return (gruppen, leute.Select(l => new Eingeteilt(l.Nummer, rolle[l.Nummer].R, rolle[l.Nummer].G, Gg(l), fuehrer.Contains(l.Nummer))).ToArray());
    }
}
