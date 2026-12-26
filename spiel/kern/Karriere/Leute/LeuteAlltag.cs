using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was der Alltag zuhause mit jemandem macht: Lernen bei der Arbeit (P56) und wie man sich erholt, je nachdem, wie man wohnt und isst (P134, P137).</summary>
public sealed partial class Leutethema
{
    // ---- Arbeit ----------------------------------------------------------------------------------------------------------------------------------------

    public void HatGearbeitet(int wer, string beruf, double tage)
    {
        if (tage <= 0 || !K.Bestand.Lebt(wer) || KrankBis(wer) is not null) return;
        if (wer == K.Spieler) _gearbeitet += tage;
        foreach (var (f, punkte, schwere) in R.Arbeit(beruf))
        {
            Dazu(wer, f, punkte * tage, schwere);
            if (f <= Faehigkeit.Kraft) Halte(wer, f, Math.Min(R.TourHaelt, tage * R.TrainingHaelt), true);     // passende Arbeit hält die Form (P62)
        }
    }

    /// <summary>Die Arbeitstage der anderen seit dem letzten Mal, je nachdem, was er da gemacht hat.</summary>
    private Dictionary<string, int> Arbeitstage(int wer, int tage)
    {
        var aus = new Dictionary<string, int>(StringComparer.Ordinal);
        if (!R.LerntBei(K.Geld.Beruf(wer))) return aus;
        for (var t = K.Heute.AddDays(-tage); t < K.Heute; t = t.AddDays(1))
            if (K.Geld.LerntBei(wer, t) is { Length: > 0 } b && R.Arbeit(b).Count > 0) aus[b] = aus.GetValueOrDefault(b) + 1;
        return aus;
    }

    // ---- Der Rückblick am Monatsende (P77) ----------------------------------------------------------------------------------------------------------------

    /// <summary>Nur beim Spieler: Tage mit Arbeit und mit Training in diesem Monat.</summary>
    private double _gearbeitet; private int _trainiert; private DateOnly _zuletztTrainiert;

    private void VerbindeRueckblick()
    {
        Auf<MonatVorbei>(_ => MonatsRueckblick());
        Auf<Genesen>(m => { if (m.Wer == K.Spieler) K.Rueckblick.Trage(Rueckblickteil.Gesundheit, TextRef.Von("karriere_rueckblick.wieder_gesund")); });
    }

    /// <summary>Verletzungen stehen dort in Worten, nie in Prozent. Wo nichts war, steht auch nichts.</summary>
    private void MonatsRueckblick()
    {
        if (!K.SpielerLebt) return;
        int arbeit = (int)Math.Round(_gearbeitet, MidpointRounding.AwayFromZero);
        if (arbeit > 0) K.Rueckblick.Trage(Rueckblickteil.Arbeit, arbeit == 1 ? TextRef.Von("karriere_rueckblick.arbeit_ein_tag") : TextRef.Von("karriere_rueckblick.arbeit", ("tage", arbeit)));
        if (_trainiert > 0) K.Rueckblick.Trage(Rueckblickteil.Training, _trainiert == 1 ? TextRef.Von("karriere_rueckblick.training_ein_tag") : TextRef.Von("karriere_rueckblick.training", ("tage", _trainiert)));
        (_gearbeitet, _trainiert) = (0, 0);
        if (_krank.Finde(K.Spieler) is not { } g) return;
        foreach (bool verletzt in new[] { true, false })
        {
            var l = g.Leiden.Where(x => Koerperregeln.IstVerletzung(x.Art) == verletzt && x.Stufe >= Stufe.Mittel).ToArray();
            if (l.Length == 0) continue;
            double noch = l.Max(x => x.Noch(Tag));
            K.Rueckblick.Trage(Rueckblickteil.Gesundheit, TextRef.Von((verletzt, noch) switch
            {
                (true, > .67) => "karriere_rueckblick.verletzung_kaum", (true, > .25) => "karriere_rueckblick.verletzung_etwas", (true, _) => "karriere_rueckblick.verletzung_fast",
                (false, > .67) => "karriere_rueckblick.krankheit_kaum", (false, > .25) => "karriere_rueckblick.krankheit_etwas", _ => "karriere_rueckblick.krankheit_fast",
            }));
        }
        double kopf = Verfassung(K.Spieler);
        if (kopf < 85) K.Rueckblick.Trage(Rueckblickteil.Gesundheit, TextRef.Von(kopf < 60 ? "karriere_rueckblick.kopf_schlecht" : "karriere_rueckblick.kopf_besser"));
    }

    private void HatTrainiert(int wer) { if (wer == K.Spieler && _zuletztTrainiert != K.Heute) { _trainiert++; _zuletztTrainiert = K.Heute; } }
    private void SchreibeAlltag(JsonObject teil) { if (_gearbeitet > 0 || _trainiert > 0) teil["monat"] = new JsonArray(Math.Round(_gearbeitet, 3), _trainiert, _zuletztTrainiert.DayNumber); }
    private void LiesAlltag(JsonObject teil) { if (teil["monat"] is JsonArray a) (_gearbeitet, _trainiert, _zuletztTrainiert) = (a[0]!.GetValue<double>(), a[1]!.GetValue<int>(), DateOnly.FromDayNumber(a[2]!.GetValue<int>())); }

    // ---- Erholung --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was ein Tag zuhause der Verfassung bringt. ANNAHME: Was die Wohnung und das Essen bei der Erholung ausmachen, zählt als Aufschlag auf die Punkte aus der Tabelle.</summary>
    private double Tagesplus(int wer, double freierAnteil)
    {
        var h = K.Geld.Haushalt(wer);
        return (h.VerfassungFrei * freierAnteil + h.VerfassungArbeitstag * (1 - freierAnteil)) * (1 + h.Erholung);
    }

    /// <summary>Der Kopf ohne die Trauer. Beim Spieler zählt jeder Tag so, wie er ihn verbracht hat, bei allen anderen die Woche mit fünf Arbeits- oder Trainingstagen.</summary>
    private double Kopf(int wer, Gesundheit g) => g.Kopf >= 100 ? 100 : wer == K.Spieler ? g.Kopf : Math.Min(100, g.Kopf + Math.Max(0, Tag - g.KopfAm) * Tagesplus(wer, 1 - R.ArbeitstageJeWoche / 7));

    /// <summary>So voll kann die Energie wieder werden. Unten kommen 25 je Woche zurück (P60), je nach Wohnung und Essen etwas mehr oder weniger.</summary>
    private double Obergrenze(int wer, Gesundheit g) => g.Zehrt >= 100 ? 100 : Math.Min(100, g.Zehrt + Math.Max(0, Tag - g.ZehrtAm) * R.ObergrenzeJeWoche / 7 * (1 + K.Geld.Haushalt(wer).Erholung));

    public void LebteTag(int wer, bool arbeitet, double ruhe)
    {
        if (!K.Bestand.Lebt(wer)) return;
        if (arbeitet && K.Geld.LerntBei(wer, K.Heute) is { Length: > 0 } b) HatGearbeitet(wer, b, 1);
        if (_krank.Finde(wer) is not { Kopf: < 100 } g) return;
        double frei = arbeitet ? 0 : KrankBis(wer) is not null ? 1 : ruhe;       // wer liegt, der ruht
        (g.Kopf, g.KopfAm) = (Math.Min(100, Math.Round(Kopf(wer, g) + Tagesplus(wer, frei), 3)), Tag);
    }

    public void Belastet(int wer, double punkte)
    {
        if (punkte <= 0 || !K.Bestand.Lebt(wer)) return;
        double kopf = Verfassung(wer); var g = Krank(wer); (g.Kopf, g.KopfAm) = (Math.Round(Math.Clamp(kopf - punkte, 0, 100), 3), Tag);
    }

    public void Erholt(int wer, double tage)
    {
        if (tage > 0 && _krank.Finde(wer) is { Kopf: < 100 } g) (g.Kopf, g.KopfAm) = (Math.Min(100, Math.Round(Kopf(wer, g) + tage * Tagesplus(wer, 1), 3)), Tag);
    }
}

public sealed partial class Leuteregeln
{
    private readonly Dictionary<string, (Faehigkeit F, double Punkte, double Schwere)[]> _arbeit = new(StringComparer.Ordinal);
    public double ArbeitstageJeWoche { get; private set; }
    public double ObergrenzeJeWoche { get; private set; }

    private void LiesAlltag()
    {
        foreach (var b in D.GetProperty("beruf_lernen").EnumerateObject())
        {
            if (b.Value.ValueKind != JsonValueKind.Object) continue;
            double tage = b.Value.GetProperty("tage").GetDouble();
            _arbeit[b.Name] = b.Value.EnumerateObject().Where(x => x.Name != "tage").Select(x => (Enum.Parse<Faehigkeit>(x.Name), x.Value[0].GetDouble() / tage, x.Value[1].GetDouble())).ToArray();
        }
        var g = D.GetProperty("gesundheit");
        (ArbeitstageJeWoche, ObergrenzeJeWoche) = (g.GetProperty("arbeitstage_je_woche").GetDouble(), g.GetProperty("obergrenze_zurueck_je_woche").GetDouble());
    }

    /// <summary>Was ein Arbeitstag in diesem Beruf beibringt, Lernpunkte und wie schwer es ist.</summary>
    public IReadOnlyList<(Faehigkeit F, double Punkte, double Schwere)> Arbeit(string beruf) => _arbeit.GetValueOrDefault(beruf) ?? Array.Empty<(Faehigkeit, double, double)>();
    /// <summary>Kann man in diesem Beruf etwas fürs Klettern lernen? Bei Studenten kommt es auf das Fach an.</summary>
    public bool LerntBei(string beruf) => beruf == "STUDENT" || _arbeit.ContainsKey(beruf);
}
