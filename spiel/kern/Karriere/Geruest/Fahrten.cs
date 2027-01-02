using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

public enum Fahrtart : byte { Klettergarten, Tour, Expedition, Abenteuer }
public enum Fahrtstand : byte { Geplant, Hinreise, AmBerg, Rueckreise, Vorbei, Geplatzt }
/// <summary>Warum aus einer geplanten Fahrt nichts wird.</summary>
public enum Platzgrund : byte { Abgesagt, NiemandDa, ZuWenigLeute, KeineGenehmigung, KeinGeld, Wetter, KeinPlan }
public enum Ausfallgrund : byte { Gestorben, Verletzt, NochUnterwegs, Abgesagt, KeinGeld, DarfNicht }

/// <summary>Wo jemand gerade steckt. Am Berg heißt vom ersten Tag des Anmarschs bis zum Ende des Rückmarschs (P78).</summary>
public enum Lebenslage : byte { Zuhause, Reise, Berg }

/// <summary>So wollen sie klettern, wenn es nicht wie üblich sein soll (Anfrage 67): frei heißt ohne sich an Haken hochzuziehen, ohne Seil geht nur allein.</summary>
public enum Kletterstil : byte { Ueblich, Frei, OhneSeil }

/// <summary>Was man für eine neue Fahrt wissen muss. Die Reisetage rechnet das Gerüst mit <see cref="IZeit.Reise"/> dazu.</summary>
/// <param name="Von">Kennung des Themas, das sie plant.</param>
/// <param name="Ziel">Kennung des Bergs wie in daten/massivliste.json.</param>
/// <param name="Route">Kennung der Route, leer wenn sie noch offen ist.</param>
/// <param name="Bergtage">So viele Tage ist man voraussichtlich am Berg, mit Anmarsch und Rückmarsch.</param>
public sealed record Fahrtplan(string Von, Fahrtart Art, string Ziel, string Route, int Leiter, IReadOnlyList<int> Leute, DateOnly Abreise, int Bergtage)
{
    /// <summary>Der Leiter fährt danach nicht heim, er bleibt erst einmal dort (P226).</summary>
    public bool OhneHeimreise { get; init; }
    public Kletterstil Stil { get; init; }
    /// <summary>Auf einem Abenteuer keinen Nachschub einfliegen lassen. Ohne Angabe bestellen sie, wenn es Tage spart.</summary>
    public bool? OhneNachschub { get; init; }
}

/// <summary>Was am Berg herausgekommen ist.</summary>
/// <param name="Oben">Wer auf dem Gipfel war.</param>
/// <param name="Gipfeltag">Der Tag, an dem sie oben standen. Er zählt für den Winter (P246).</param>
/// <param name="NeueRoute">Die Route ist vorher niemand gegangen.</param>
/// <param name="Wertung">Die genaue Wertung der Tour, wenn sie der Kern am Berg gerechnet hat, sonst nichts.</param>
public sealed record Bergergebnis(IReadOnlyList<int> Oben, DateOnly? Gipfeltag, string Route = "", bool NeueRoute = false, bool Flaschen = false, Wert.Tourergebnis? Wertung = null)
{
    /// <summary>Hatte das Team Flaschen: wer trotzdem ohne ging (EICHEN-P). Hatte es keine, gingen alle ohne.</summary>
    public IReadOnlyList<int> Ohne { get; init; } = Array.Empty<int>();
    /// <summary>Wer eine Linie bis an ihr Ende geklettert ist, auch wenn dort kein Gipfel war oder er danach starb. Leer, wenn es dieselben sind wie <see cref="Oben"/>.</summary>
    public IReadOnlyList<int> Durch { get; init; } = Array.Empty<int>();
    /// <summary>War er ohne Flasche unterwegs?</summary>
    public bool OhneFlasche(int wer) => !Flaschen || Ohne.Contains(wer);
    /// <summary>Hat es wenigstens einer ohne geschafft, oder, wenn keiner oben war, ohne versucht?</summary>
    public bool EinerOhne => !Flaschen || (Oben.Count > 0 ? Oben.Any(Ohne.Contains) : Ohne.Count > 0);
    public static readonly Bergergebnis Umgekehrt = new(Array.Empty<int>(), null);
}

/// <summary>Eine geplante oder laufende Fahrt. Ändern lässt sie sich nur über <see cref="Fahrten"/>.</summary>
public sealed class Fahrt
{
    public int Nr { get; internal init; }
    public string Von { get; internal init; } = "";
    public Fahrtart Art { get; internal init; }
    public string Ziel { get; internal set; } = "";
    public string Route { get; internal set; } = "";
    public int Leiter { get; internal set; }
    internal List<int> LeuteListe { get; init; } = new();
    /// <summary>Wer mitfährt, der Leiter eingeschlossen. Wer unterwegs stirbt, bleibt stehen.</summary>
    public IReadOnlyList<int> Leute => LeuteListe;
    public DateOnly Abreise { get; internal set; }
    /// <summary>Der erste Tag des Anmarschs.</summary>
    public DateOnly BergAb { get; internal set; }
    /// <summary>Der letzte Tag des Rückmarschs, bis dahin nur geschätzt.</summary>
    public DateOnly BergBis { get; internal set; }
    /// <summary>An diesem Morgen sind sie wieder zuhause.</summary>
    public DateOnly Rueckkehr { get; internal set; }
    public Fahrtstand Stand { get; internal set; }
    /// <summary>Der Leiter bleibt nach der Tour dort (P226).</summary>
    public bool OhneHeimreise { get; internal set; }
    public Kletterstil Stil { get; internal set; }
    /// <summary>Auf diesem Abenteuer lassen sie keinen Nachschub einfliegen (NACHSCHUB).</summary>
    public bool OhneNachschub { get; internal set; }
    /// <summary>Wer am Berg ausgestiegen und dort geblieben ist. Er steht noch bei den Leuten, ist aber nicht mehr mit ihnen unterwegs.</summary>
    public List<int> Geblieben { get; } = new();
    /// <summary>Tage der Heimreise.</summary>
    internal int TageZurueck { get; set; }
    internal long Vormerkung { get; set; }
    public bool Laeuft => Stand is Fahrtstand.Hinreise or Fahrtstand.AmBerg or Fahrtstand.Rueckreise;
}

/// <summary>Eine neue Fahrt, oder wer in dieser Zeit nicht kann.</summary>
public sealed record Planergebnis(Fahrt? Fahrt, IReadOnlyList<int> Verhindert);

/// <summary>
/// Das Fahrtenbuch: wer wann wohin unterwegs ist (P145). Niemand ist auf zwei Fahrten gleichzeitig. Das Gerüst führt jede Fahrt durch ihre Abschnitte und meldet jeden,
/// was am Berg geschieht, rechnet Thema 1. Vorbei ist vorbei: Was danach noch zählt, merken sich die Themen selbst.
/// </summary>
public sealed class Fahrten
{
    private readonly Karrierewelt _k;
    private readonly SortedDictionary<int, Fahrt> _alle = new();
    private readonly Dictionary<int, List<Fahrt>> _je = new();
    private int _naechste = 1;
    internal const string WeiterArt = "geruest/fahrt";

    internal Fahrten(Karrierewelt k) => _k = k;

    /// <summary>Alles Geplante und Laufende, das Älteste zuerst.</summary>
    public IReadOnlyCollection<Fahrt> Alle => _alle.Values;
    public Fahrt? Finde(int nr) => _alle.GetValueOrDefault(nr);
    /// <summary>Die Fahrten einer Person, die nächste zuerst.</summary>
    public IReadOnlyList<Fahrt> Von(int wer) => _je.TryGetValue(wer, out var l) ? l : Array.Empty<Fahrt>();
    public Fahrt? Laufende(int wer) { foreach (var f in Von(wer)) if (f.Laeuft) return f; return null; }
    /// <summary>Die nächste, die noch nicht begonnen hat.</summary>
    public Fahrt? Naechste(int wer) { foreach (var f in Von(wer)) if (f.Stand == Fahrtstand.Geplant) return f; return null; }

    public Lebenslage Lage(int wer) => Laufende(wer) switch { null => Lebenslage.Zuhause, { Stand: Fahrtstand.AmBerg } => Lebenslage.Berg, _ => Lebenslage.Reise };

    /// <summary>Ist diese Person von diesem bis zu jenem Tag auf keiner anderen Fahrt? Am Tag der Rückkehr darf sie schon wieder los.</summary>
    public bool Frei(int wer, DateOnly von, DateOnly bis, Fahrt? ausser = null)
    {
        foreach (var f in Von(wer)) if (f != ausser && f.Abreise < bis && von < f.Rueckkehr) return false;
        return true;
    }

    // ---- Planen ---------------------------------------------------------------------------------------------------------------

    /// <summary>Trägt eine Fahrt ein. Kann jemand in dieser Zeit nicht, wird nichts eingetragen und das Ergebnis nennt ihn.</summary>
    /// <param name="schonDort">Sie sind am Tag der Abreise schon am Berg, wie die Expeditionen, die am 1. Januar 1963 unterwegs waren (P230).</param>
    public Planergebnis Plane(Fahrtplan p, bool schonDort = false)
    {
        if (p.Abreise < _k.Heute) throw new ArgumentException("Die Abreise ist schon vorbei");
        if (p.Bergtage < 1) throw new ArgumentException("Eine Fahrt hat mindestens einen Tag am Berg");
        if (!p.Leute.Contains(p.Leiter) || p.Leute.Distinct().Count() != p.Leute.Count) throw new ArgumentException("Der Leiter fährt mit, und jeder nur einmal");
        _ = _k.Regeln.Berge[p.Ziel];
        var (ab, bis, zurueck, tage) = Zeiten(p.Leiter, p.Ziel, p.Abreise, p.Bergtage, schonDort);
        var nein = p.Leute.Where(w => !_k.Bestand.Lebt(w) || !Frei(w, p.Abreise, zurueck)).ToArray();
        if (nein.Length > 0) return new Planergebnis(null, nein);
        var f = new Fahrt { Nr = _naechste++, Von = p.Von, Art = p.Art, Ziel = p.Ziel, Route = p.Route, Leiter = p.Leiter, LeuteListe = p.Leute.ToList(), Abreise = p.Abreise, BergAb = ab, BergBis = bis, Rueckkehr = zurueck, TageZurueck = tage, OhneHeimreise = p.OhneHeimreise, Stil = p.Stil, OhneNachschub = p.Art == Fahrtart.Abenteuer && (p.OhneNachschub ?? !_k.Kern.NachschubLohnt(p.Ziel, p.Abreise.Year, p.Leute.Count)) };
        Trage(f);
        f.Vormerkung = _k.Vormerkliste.Merke(f.Abreise, WeiterArt, 0, f.Nr);
        _k.Verteiler.Melde(new FahrtGeplant(f));
        return new Planergebnis(f, nein);
    }

    private (DateOnly BergAb, DateOnly BergBis, DateOnly Rueckkehr, int TageZurueck) Zeiten(int leiter, string ziel, DateOnly abreise, int bergtage, bool schonDort = false)
    {
        var r = _k.Zeit.Reise(leiter, ziel, abreise);
        if (r.TageHin < 0 || r.TageZurueck < 0) throw new InvalidOperationException("Eine Reise dauert nicht weniger als keinen Tag");
        var ab = abreise.AddDays(schonDort ? 0 : r.TageHin);
        var bis = ab.AddDays(bergtage - 1);
        return (ab, bis, bis.AddDays(1 + r.TageZurueck), r.TageZurueck);
    }

    /// <summary>Nachschub einfliegen lassen oder nicht. Ohne dauert es oft länger. Können dann nicht alle so lange, bleibt es bei den alten Tagen.</summary>
    public void StelleNachschub(Fahrt f, bool ohne)
    {
        NurGeplant(f); if (f.Art != Fahrtart.Abenteuer || f.OhneNachschub == ohne) return; int Tage() => _k.Kern.Abenteuerplan(f.Ziel, f.BergAb.Year, f.Leute.Count, f.OhneNachschub).Tage;
        int vorher = Tage(); f.OhneNachschub = ohne; int mehr = Tage() - vorher; if (mehr != 0) Verschiebe(f, f.Abreise, Math.Max(1, f.BergBis.DayNumber - f.BergAb.DayNumber + 1 + mehr));
    }

    /// <summary>
    /// Verschiebt eine geplante Fahrt. Gibt, wer dann nicht kann. In dem Fall bleibt alles, wie es war. Das ist die eine Stelle für jedes Verschieben: Sie meldet es allen,
    /// und Zahltag, Urlaub, Förderung, Genehmigung und Erinnerungen wandern darauf mit (REDWM 2 bis 6).
    /// </summary>
    public IReadOnlyList<int> Verschiebe(Fahrt f, DateOnly abreise, int? bergtage = null)
    {
        NurGeplant(f);
        if (abreise < _k.Heute) throw new ArgumentException("Die Abreise ist schon vorbei");
        var (ab, bis, zurueck, tage) = Zeiten(f.Leiter, f.Ziel, abreise, bergtage ?? f.BergBis.DayNumber - f.BergAb.DayNumber + 1);
        var nein = f.Leute.Where(w => !Frei(w, abreise, zurueck, f)).ToArray();
        if (nein.Length > 0) return nein;
        var alt = f.Abreise; bool gleich = alt == abreise && f.BergAb == ab && f.BergBis == bis && f.Rueckkehr == zurueck;
        (f.Abreise, f.BergAb, f.BergBis, f.Rueckkehr, f.TageZurueck) = (abreise, ab, bis, zurueck, tage);
        foreach (int w in f.Leute) Ordne(w);
        Danach(f, f.Abreise);
        if (!gleich) _k.Verteiler.Melde(alt == abreise ? new ReisetageAnders(f) : new FahrtVerschoben(f, alt));
        return nein;
    }

    /// <summary>Ein anderes Ziel oder eine andere Route, solange man noch nicht am Berg ist (P224). Die Tage bleiben, wer mehr braucht, verschiebt danach.</summary>
    public void SetzeZiel(Fahrt f, string ziel, string route)
    {
        if (f.Stand is not (Fahrtstand.Geplant or Fahrtstand.Hinreise)) throw new InvalidOperationException("Dafür ist es zu spät");
        _ = _k.Regeln.Berge[ziel];
        (f.Ziel, f.Route) = (ziel, route);
    }

    /// <summary>Noch jemand kommt mit. Gibt nein, wenn er in dieser Zeit nicht kann oder dort nicht mehr Leute erlaubt sind.</summary>
    public bool Dazu(Fahrt f, int wer)
    {
        NurGeplant(f);
        if (f.Leute.Contains(wer)) return true;
        if (!_k.Bestand.Lebt(wer) || !Frei(wer, f.Abreise, f.Rueckkehr) || !_k.Expeditionen.PlatzImTeam(f)) return false;
        f.LeuteListe.Add(wer);
        TrageBei(wer, f);
        _k.Verteiler.Melde(new KommtDazu(f, wer));
        return true;
    }

    /// <summary>Einer fährt doch nicht mit. Fällt der Leiter aus oder bleiben zu wenige, entscheidet <see cref="IPlanung.FaehrtTrotzdem"/>.</summary>
    public void Heraus(Fahrt f, int wer, Ausfallgrund grund)
    {
        NurGeplant(f);
        if (!f.LeuteListe.Remove(wer)) return;
        NimmBei(wer, f);
        _k.Verteiler.Melde(new NichtDabei(f, wer, grund));
        if (f.Leute.Count == 0) { Platze(f, Platzgrund.NiemandDa); return; }
        if (_k.Planung.FaehrtTrotzdem(f, wer) is not { } leiter) { Platze(f, Platzgrund.ZuWenigLeute); return; }
        if (!f.Leute.Contains(leiter)) throw new InvalidOperationException("Der neue Leiter fährt gar nicht mit");
        if (f.Leiter == leiter) return;
        int alt = f.Leiter; f.Leiter = leiter;
        _k.Verteiler.Melde(new LeiterWechsel(f, alt));
        ReiseWieDerLeiter(f);
    }

    /// <summary>Er wohnt jetzt woanders. Wo er der Leiter ist, zählen die Reisetage ab heute von dort, wenn dann noch alle Zeit haben (REDWM 29).</summary>
    public void NachUmzug(int wer) { foreach (var f in Von(wer).ToArray()) if (f.Stand == Fahrtstand.Geplant && f.Leiter == wer) ReiseWieDerLeiter(f); }

    /// <summary>Die Reisetage zählen vom Wohnort des Leiters. Hat einer danach schon etwas anderes vor, bleibt es bei den alten Tagen.</summary>
    private void ReiseWieDerLeiter(Fahrt f)
    {
        var (ab, bis, zurueck, tage) = Zeiten(f.Leiter, f.Ziel, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1);
        if (ab == f.BergAb && zurueck == f.Rueckkehr || f.Leute.Any(w => !Frei(w, f.Rueckkehr, zurueck, f))) return;
        (f.BergAb, f.BergBis, f.Rueckkehr, f.TageZurueck) = (ab, bis, zurueck, tage);
        _k.Verteiler.Melde(new ReisetageAnders(f));
    }

    public void SageAb(Fahrt f, Platzgrund grund) { NurGeplant(f); Platze(f, grund); }

    private static void NurGeplant(Fahrt f) { if (f.Stand != Fahrtstand.Geplant) throw new InvalidOperationException("Die Fahrt hat schon begonnen oder ist vorbei"); }

    private void Platze(Fahrt f, Platzgrund grund)
    {
        f.Stand = Fahrtstand.Geplatzt;
        _k.Vormerkliste.Streiche(f.Vormerkung);
        Weg(f);
        _k.Verteiler.Melde(new FahrtGeplatzt(f, grund));
    }

    // ---- Der Lauf einer Fahrt -------------------------------------------------------------------------------------------------

    private void Danach(Fahrt f, DateOnly tag)
    {
        _k.Vormerkliste.Streiche(f.Vormerkung);
        f.Vormerkung = _k.Vormerkliste.Merke(tag, WeiterArt, 0, f.Nr);
    }

    internal void Weiter(Vormerkung v)
    {
        if (Finde((int)v.Zahl) is not { } f) return;
        switch (f.Stand)
        {
            case Fahrtstand.Geplant:
                foreach (int w in f.Leute.ToArray())
                {
                    // Wer heute heimkommt, ist erst zuhause und fährt dann wieder los, egal welche Fahrt zuerst geplant war (RED3-C, A2)
                    if (Laufende(w) is { Stand: Fahrtstand.Rueckreise } alt && alt.Rueckkehr <= _k.Heute) { _k.Vormerkliste.Streiche(alt.Vormerkung); Daheim(alt); }
                    Ausfallgrund? weg = Laufende(w) is not null ? Ausfallgrund.NochUnterwegs : !_k.Leute.KannKlettern(w) ? Ausfallgrund.Verletzt : null;
                    if (weg is { } g) Heraus(f, w, g);
                    if (f.Stand == Fahrtstand.Geplatzt) return;
                }
                f.Stand = Fahrtstand.Hinreise;
                _k.Verteiler.Melde(new FahrtBeginnt(f));
                Danach(f, f.BergAb);
                break;
            case Fahrtstand.Hinreise:
                f.Stand = Fahrtstand.AmBerg;
                _k.Verteiler.Melde(new AmBergAngekommen(f));
                if (_k.Seiten.SpieltAmBerg && _k.SpielerLebt && f.Leute.Contains(_k.Spieler) && !_k.Expeditionen.FirmaVonSelbst(f)) _k.Halte(Anhaltegrund.AmBerg);
                else _k.Zeit.RechneBerg(f);
                break;
            case Fahrtstand.Rueckreise:
                Daheim(f);
                break;
        }
    }

    private void Daheim(Fahrt f)
    {
        f.Stand = Fahrtstand.Vorbei;
        Weg(f);
        _k.Verteiler.Melde(new FahrtVorbei(f));
    }

    /// <summary>Der Rückmarsch ist geschafft, heute beginnt die Heimreise. Ruft Thema 1, wenn es am Berg fertig ist, egal ob früher oder später als geplant.</summary>
    public void VomBerg(Fahrt f, Bergergebnis ergebnis)
    {
        if (f.Stand != Fahrtstand.AmBerg) throw new InvalidOperationException("Diese Fahrt ist nicht am Berg");
        foreach (int w in ergebnis.Oben) if (!f.Leute.Contains(w)) throw new ArgumentException("Auf dem Gipfel war jemand, der gar nicht dabei ist: " + w);
        f.Stand = Fahrtstand.Rueckreise;
        if (ergebnis.Route.Length > 0) f.Route = ergebnis.Route;
        f.BergBis = _k.Heute;
        f.Rueckkehr = _k.Heute.AddDays(Math.Max(1, f.TageZurueck));
        _k.Verteiler.Melde(new VomBergZurueck(f, ergebnis));
        Danach(f, f.Rueckkehr);
    }

    /// <summary>Die anderen fahren heim, er bleibt dort und kann von da aus gleich wieder etwas planen (P226, Anfrage 65).</summary>
    public void BleibtDort(Fahrt f, int wer)
    {
        if (f.Stand != Fahrtstand.Rueckreise) throw new InvalidOperationException("Dort bleiben kann man erst nach der Tour"); if (!f.Leute.Contains(wer) || f.Geblieben.Contains(wer) || !_k.Bestand.Lebt(wer)) return;
        f.Geblieben.Add(wer); NimmBei(wer, f); _k.Verteiler.Melde(new BleibtDort(f, wer));
    }

    internal void IstGestorben(int wer)
    {
        foreach (var f in Von(wer).ToArray()) if (f.Stand == Fahrtstand.Geplant) Heraus(f, wer, Ausfallgrund.Gestorben);
    }

    // ---- Wer auf welcher Fahrt ist -----------------------------------------------------------------------------------------

    private void Trage(Fahrt f) { _alle.Add(f.Nr, f); foreach (int w in f.Leute) if (!f.Geblieben.Contains(w)) TrageBei(w, f); }
    private void Weg(Fahrt f) { _alle.Remove(f.Nr); foreach (int w in f.Leute) NimmBei(w, f); }
    private void TrageBei(int w, Fahrt f) { if (!_je.TryGetValue(w, out var l)) _je[w] = l = new(); l.Add(f); Ordne(w); }
    private void NimmBei(int w, Fahrt f) { if (_je.TryGetValue(w, out var l) && l.Remove(f) && l.Count == 0) _je.Remove(w); }
    private void Ordne(int w) => _je[w].Sort((a, b) => a.Abreise != b.Abreise ? a.Abreise.CompareTo(b.Abreise) : a.Nr.CompareTo(b.Nr));

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------

    internal JsonObject Speichern() => new()
    {
        ["naechste"] = _naechste,
        ["liste"] = new JsonArray(_alle.Values.Select(f => (JsonNode?)new JsonArray(f.Nr, f.Von, (int)f.Art, f.Ziel, f.Route, f.Leiter, new JsonArray(f.Leute.Select(l => (JsonNode?)l).ToArray()),
            f.Abreise.DayNumber, f.BergAb.DayNumber, f.BergBis.DayNumber, f.Rueckkehr.DayNumber, f.TageZurueck, (int)f.Stand, f.Vormerkung, (f.OhneHeimreise ? 1 : 0) + 2 * (int)f.Stil, new JsonArray(f.Geblieben.Select(w => (JsonNode?)w).ToArray()), f.OhneNachschub ? 1 : 0)).ToArray()),
    };

    internal void Laden(JsonObject o)
    {
        _naechste = o["naechste"]!.GetValue<int>();
        foreach (var n in o["liste"]!.AsArray())
        {
            var a = n!.AsArray();
            DateOnly Tag(int i) => DateOnly.FromDayNumber(a[i]!.GetValue<int>());
            var f = new Fahrt
            {
                Nr = a[0]!.GetValue<int>(), Von = a[1]!.GetValue<string>(), Art = (Fahrtart)a[2]!.GetValue<int>(), Ziel = a[3]!.GetValue<string>(), Route = a[4]!.GetValue<string>(), Leiter = a[5]!.GetValue<int>(),
                LeuteListe = a[6]!.AsArray().Select(l => l!.GetValue<int>()).ToList(), Abreise = Tag(7), BergAb = Tag(8), BergBis = Tag(9), Rueckkehr = Tag(10), TageZurueck = a[11]!.GetValue<int>(),
                Stand = (Fahrtstand)a[12]!.GetValue<int>(), Vormerkung = a[13]!.GetValue<long>(),
            };
            foreach (int w in f.Leute) if (_k.Bestand.Finde(w) is null) throw new FormatException("Fahrt " + f.Nr);
            if (a.Count > 14) { f.OhneHeimreise = a[14]!.GetValue<int>() % 2 == 1; f.Stil = (Kletterstil)(a[14]!.GetValue<int>() / 2); f.Geblieben.AddRange(a[15]!.AsArray().Select(w => w!.GetValue<int>())); } if (a.Count > 16) f.OhneNachschub = a[16]!.GetValue<int>() != 0;
            Trage(f);
        }
    }
}
