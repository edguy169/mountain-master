using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Wie Ausrüstung durch Benutzen und Alter schlechter wird und wie man sie flickt (P139). Ohne eigenen Stand, der steht im <see cref="Geraet"/>.</summary>
public sealed class Abnutzung
{
    private readonly Ausruestung _markt;
    private readonly Dictionary<string, double> _jeKlasse;

    public Abnutzung(Ausruestung markt, JsonElement ausruestung)
    {
        _markt = markt;
        _jeKlasse = ausruestung.GetProperty("regeln").GetProperty("verschlechtern_je_einsatztag").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetDouble(), StringComparer.Ordinal);
        foreach (var t in markt.Teile) if (!_jeKlasse.ContainsKey(t.Klasse)) throw new InvalidDataException("Klasse " + t.Klasse);
    }

    /// <summary>Chance, an einem Tag im Einsatz eine Stufe schlechter zu werden: Seil 1 %, Stoff und Kunststoff 0,5 %, Metall 0,25 %.</summary>
    public double JeEinsatztag(string teil) => _jeKlasse[_markt.Teil(teil).Klasse];

    /// <summary>Nach seiner Lebensdauer ist ein Teil angeschlagen und lässt sich nicht mehr flicken. Benutzen darf man es weiter.</summary>
    public bool ZuAlt(string teil, Geraet g, int jahr) => g.Gekauft is int k && jahr - k >= _markt.Teil(teil).HaeltJahre;

    /// <summary>Was zu alt ist, ist mindestens angeschlagen.</summary>
    public void Altere(string teil, Geraet g, int jahr) { if (g.Zustand == Geraetezustand.Gut && ZuAlt(teil, g, jahr)) g.Zustand = Geraetezustand.Angeschlagen; }

    /// <summary>Das Teil war an diesem Tag im Einsatz. Gewürfelt wird höchstens einmal am Tag. Gibt, ob es dabei schlechter wurde.</summary>
    public bool Benutze(string teil, Geraet g, DateOnly tag, Zufall r)
    {
        int t = Wetter.TagNr(tag);
        if (g.Zustand == Geraetezustand.Kaputt || g.BenutztAm >= t) return false;
        g.BenutztAm = t;
        Altere(teil, g, tag.Year);
        if (r.Random() >= JeEinsatztag(teil)) return false;
        g.Zustand++;
        return true;
    }

    /// <summary>Ein Sturz oder Schlag trifft das Teil und macht es eine Stufe schlechter (§28, FIX-15 D).</summary>
    public static void Leidet(Geraet g) => g.Zustand = (Geraetezustand)Math.Min((int)Geraetezustand.Kaputt, (int)g.Zustand + 1);

    /// <summary>Flicken macht aus angeschlagen wieder gut. Kaputtes ist Müll, zu Altes bleibt, wie es ist.</summary>
    public bool Flicke(string teil, Geraet g, int jahr)
    {
        if (g.Zustand != Geraetezustand.Angeschlagen || ZuAlt(teil, g, jahr)) return false;
        g.Zustand = Geraetezustand.Gut;
        return true;
    }

    /// <summary>Was in diesem Stück im Einsatz ist, und an wem. Bei Seil, Felssicherung, Nachzugsystem und Trittleitern ist es das beste, das jemand mithat.</summary>
    public static IEnumerable<(string Teil, Geraet Geraet)> ImEinsatz(Stellenrechnung rechnung, Geher g, IReadOnlyList<Geher> leute, Stueck s)
    {
        if (s.Art == Stueckart.Warten) yield break;
        var ge = rechnung.G;
        bool schnee = false, eis = false, spalten = false; int eiswert = 0;
        foreach (int f in s.FeldVon == s.FeldBis ? new[] { s.FeldVon } : new[] { s.FeldVon, s.FeldBis })
        {
            if (f < 0 || f >= ge.N) continue;
            schnee |= rechnung.AufSchnee(f, s.Tag, s.Schnee); eis |= rechnung.IstEis(f); spalten |= ge.Spalten[f] > 0; eiswert = Math.Max(eiswert, ge.Eis[f]);
        }
        bool klettert = s.Art is Stueckart.Klettern or Stueckart.Sichern;
        IEnumerable<string> Eigene()
        {
            if (klettert || s.Art == Stueckart.Abseilen || s.AmFixseil) yield return Teil.Helm;
            if (schnee || eis) { yield return Teil.Steigeisen; yield return Teil.Pickel; yield return Teil.Suchgeraet; }
            if (klettert && eiswert >= 5) yield return Teil.Eisgeraete;
            if (s.AmFixseil || s.MitHaken) yield return Teil.Steigklemmen;
        }
        IEnumerable<string> Gemeinsame()
        {
            if (s.Gesichert || s.MitHaken || s.Art is Stueckart.Abseilen or Stueckart.Sichern || spalten && leute.Count > 1) yield return Teil.Seil;
            if ((s.Gesichert || s.MitHaken) && klettert) yield return Teil.Felssicherung;
            if (s.MitHaken) yield return Teil.Trittleitern;
            if (klettert && s.LastAnteil <= 0 && g.LastKg > 0) yield return Teil.Nachzug;
        }
        foreach (string t in Eigene()) if (g.Ausstattung[t] is { } x) yield return (t, x);
        foreach (string t in Gemeinsame()) if (Ausstattung.Beste(leute, t) is { } x) yield return (t, x);
    }
}

public sealed partial class Spielkern
{
    private Abnutzung? _abnutzung;
    private Datenbestand? _abnutzungAus;

    public Abnutzung Abnutzung
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_abnutzung is null || !ReferenceEquals(daten, _abnutzungAus)) (_abnutzung, _abnutzungAus) = (new Abnutzung(new Ausruestung(daten["ausruestung"]), daten["ausruestung"]), daten);
            return _abnutzung;
        }
    }

    /// <summary>Eine Nacht mit Biwaksack, Schlafsack und Schlafplatz in der Wand, soweit er sie mithat. Sie nutzen sich ab wie alles andere (P139).</summary>
    public void NutzeNachts(Geher g, Unterkunft was, DateOnly tag)
    {
        var teile = new List<string>(3);
        if (was is not (Unterkunft.Huette or Unterkunft.Zelt)) { teile.Add(Packliste.Biwaksack); teile.Add(Packliste.Schlafsack); }
        if (was is Unterkunft.Haengematte or Unterkunft.Portaledge or Unterkunft.PortaledgeSturm) teile.Add(Packliste.Schlafplatz);
        foreach (string t in teile) if (g.Ausstattung[t] is { } x) Abnutzung.Benutze(t, x, tag, Wuerfel);
    }

    private void NutzeAb(Geher g, IReadOnlyList<Geher> leute, Stueck s)
    {
        foreach (var (teil, geraet) in MountainMaster.Kern.Abnutzung.ImEinsatz(Unterwegs.Rechnung, g, leute, s)) Abnutzung.Benutze(teil, geraet, s.Tag, Wuerfel);
    }
}
