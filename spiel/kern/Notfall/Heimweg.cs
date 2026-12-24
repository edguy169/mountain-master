using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Notfall;

/// <summary>Wie jemand allein vom Berg heimkommt (P192).</summary>
public enum Heimzustand : byte { Gesund, KannGehen, Kriecht }

/// <summary>Der Heimweg allein, vorausgerechnet.</summary>
/// <param name="Tage">Bis ins erste Dorf.</param>
/// <param name="FehlendeRationen">Ab 20 stirbt er.</param>
public readonly record struct Heimwegblick(double Tage, double FehlendeRationen, bool Ueberlebt);

/// <summary>Was mit einem Verletzten ab dem letzten Ort mit Straße geschieht.</summary>
/// <param name="Krankenhaustage">0 heißt, er fährt gleich heim.</param>
/// <param name="Plaetze">Plätze im Flugzeug, wer liegt, braucht zwei.</param>
/// <param name="KrankenhausM">Was es kostet, wenn niemand für ihn zahlt.</param>
public readonly record struct Heimreise(int Krankenhaustage, int Begleiter, bool MussFliegen, int Plaetze, double KrankenhausM);

/// <summary>
/// Allein zurück ins leere Lager, der Weg ins erste Dorf und verletzt nach Hause (P192, Vorlage heimweg_probe.py, Zahlen in daten/wenn_es_schiefgeht.json). Der Rückmarsch mit der Expedition steht bei <see cref="Leiten.Leiterregeln.Rueckmarsch"/>.
/// </summary>
public sealed class Heimwegregeln
{
    private readonly double[] _tempo; private readonly double _findet, _hungerTod, _bote, _krankSonst; private readonly Dictionary<string, double?> _dorf; private readonly int _begleiter, _liegend, _krankenhausAb; private readonly int[] _usaJahre; private readonly double[] _usa;
    public double FindetBisM { get; }

    public Heimwegregeln(JsonElement allein, JsonElement verletzt)
    {
        var t = allein.GetProperty("tempo"); _tempo = new[] { t.GetProperty("gesund").GetDouble(), t.GetProperty("kann_gehen").GetDouble(), t.GetProperty("kriecht").GetDouble() }; _findet = allein.GetProperty("essen_finden_je_punkt_ueber_2").GetDouble(); FindetBisM = allein.GetProperty("essen_finden_bis_m").GetDouble(); _hungerTod = allein.GetProperty("hunger_tod_ab_rationen").GetDouble(); _bote = allein.GetProperty("bote_tempo").GetDouble();
        _dorf = allein.GetProperty("dorf_gehtage").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.ValueKind == JsonValueKind.Null ? (double?)null : p.Value.GetDouble(), StringComparer.Ordinal);
        _begleiter = verletzt.GetProperty("begleiter").GetInt32(); _liegend = verletzt.GetProperty("liegend_plaetze").GetInt32(); _krankenhausAb = verletzt.GetProperty("krankenhaus_ab").GetString() == "schwer" ? 3 : throw new InvalidDataException("krankenhaus_ab");
        var m = verletzt.GetProperty("krankenhaus_m_je_tag"); _krankSonst = m.GetProperty("sonst").GetDouble(); (_usaJahre, _usa) = Jahreswerte.Tabelle(m.GetProperty("USA"));
    }

    /// <summary>Gehtage vom Basislager bis zum ersten Dorf, null wo niemand wohnt.</summary>
    /// <param name="berg">Name des Bergs wie in der Liste, sonst gilt der übliche Wert.</param>
    public double? DorfGehtage(string berg, bool unbewohnt = false) => unbewohnt ? null : _dorf.TryGetValue(berg, out var t) ? t : _dorf["sonst"];

    /// <summary>Wer gehen kann, geht. Verletzt ist, wer mittel verletzt ist oder schlimmer.</summary>
    public static Heimzustand Zustand(Koerper k) => k.Gehen.Kann != Kann.Selbst ? Heimzustand.Kriecht : Koerperregeln.Schlimmste(k) >= Stufe.Mittel ? Heimzustand.KannGehen : Heimzustand.Gesund;
    /// <summary>So viele Etappen einer Expedition schafft er am Tag.</summary>
    public double Tempo(Heimzustand z) => _tempo[(int)z];
    /// <summary>Was er am Tag an Essen findet, unter 4.000 m und nicht im Winter.</summary>
    public double Findet(double ueberleben, double hoehe, bool winter) => winter || hoehe >= FindetBisM ? 0 : Math.Max(0, ueberleben - 2) * _findet;

    /// <summary>Schafft er es allein bis ins Dorf?</summary>
    /// <param name="unter4000">Anteil des Wegs unter 4.000 m.</param>
    public Heimwegblick Allein(double gehtage, Heimzustand z, double ueberleben, double rationen = 0, double unter4000 = .5, bool winter = false)
    {
        double d = gehtage / Tempo(z), fehlt = Math.Max(0, d - rationen - d * unter4000 * Findet(ueberleben, 0, winter)); return new(d, fehlt, fehlt < _hungerTod);
    }

    /// <summary>Sind die anderen noch im Lager, wenn er so viele Tage nach dem Aufgeben ankommt? Erst ist Pause, dann wird gepackt.</summary>
    public static bool NochDa(double tageDanach, double pause, double packen) => tageDanach <= pause + packen;

    /// <summary>Holt ein Bote aus dem Dorf die Expedition noch ein? Gibt die Tage, nach denen er sie erreicht, null wenn sie vorher an der Straße sind.</summary>
    /// <param name="vorsprung">So viele Gehtage sind sie vor dem Dorf.</param>
    /// <param name="bisStrasse">So viele Gehtage hat die Expedition noch.</param>
    /// <param name="ihrTempo">Etappen am Tag, die sie schaffen.</param>
    public double? BoteErreicht(double vorsprung, double bisStrasse, double ihrTempo = 1) { double t = Math.Max(0, vorsprung) / Math.Max(.01, _bote * ihrTempo - ihrTempo); return t * ihrTempo <= bisStrasse ? t : null; }

    /// <summary>
    /// Er macht sich auf den Weg, Tag für Tag mit dem echten Körper. Gibt die Tage bis ins Dorf, null wenn er es nicht erreicht.
    /// </summary>
    /// <param name="hoehe">Höhe des Wegs, 0 am Anfang bis 1 im Dorf.</param>
    /// <param name="rationen">Was er im leeren Lager an Resten fand.</param>
    public int? Gehe(Koerperregeln koerper, Koerper k, double? gehtage, double rationen, DateOnly tag, bool winter, Func<double, DateOnly, Umgebung> luft, Func<double, double> hoehe, Zufall w, List<Koerpermeldung>? m = null, int hoechstens = 60)
    {
        double weg = 0; for (int t = 0; t < hoechstens && !k.Tot; t++)
        {
            double anteil = gehtage is > 0 and var g ? Math.Min(1, weg / g) : 0, h = hoehe(anteil), findet = Findet(k.Koennen(Faehigkeit.Ueberleben), h, winter), isst = Math.Min(1, rationen); rationen -= isst;
            // Wer es gut kann, baut sich einen besseren Schutz für die Nacht (P192). ANNAHME: ab Überleben 5 wie eine Windmauer, sonst ohne Schutz
            koerper.Schlafe(k, 9, new Rastplatz(k.Koennen(Faehigkeit.Ueberleben) >= 5 ? Platzart.Windmauer : Platzart.OhneSchutz, Schlafsack: Schlafsack.Keiner), luft(h, tag), w, m); koerper.Tagesende(k, new Tageslage(tag, h, Rationen: Math.Min(1, isst + findet), Wasser: true, Bergtag: true), w, m); tag = tag.AddDays(1);
            if (k.Tot) return null; weg += Tempo(Zustand(k)); if (gehtage is { } ziel && weg >= ziel - 1e-9) return t + 1;
        }
        return null;
    }

    /// <summary>Verletzt nach Hause: Krankenhaus ab schwer, einer fährt mit, schwer Verletzte fliegen (P192).</summary>
    /// <param name="krankenhaustage">Je Stufe, siehe <see cref="Koerperregeln.Krankenhaus"/>.</param>
    /// <param name="land">In dem das Krankenhaus steht.</param>
    public Heimreise Verletzt(Stufe schlimmste, bool liegt, int krankenhaustage, string land, int jahr)
    {
        bool schwer = (int)schlimmste >= _krankenhausAb; int tage = schwer ? krankenhaustage : 0; return new(tage, schwer ? _begleiter : 0, schwer, liegt ? _liegend : 1, tage * (land == "USA" ? Jahreswerte.InStufen(_usaJahre, _usa, jahr) : _krankSonst));
    }
}
