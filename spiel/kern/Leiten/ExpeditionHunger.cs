using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

// Niemand verhungert oder verdurstet still in einem Lager (EICHEN-N Punkt 11, Anfrage 116). Ohne Gas gibt es dort oben auch kein Wasser
public sealed partial class Expedition
{
    private int _essenBleibt = -1;
    /// <summary>Heute Abend gibt es in diesem Lager nichts mehr. ANNAHME: Reste unter einem Zwanzigstel Tagesration je Kopf zählen nicht.</summary>
    private bool NichtsMehrDa(int wo) => wo > 0 && wo <= Letztes && Lager[wo].Rationen < .05 * Math.Max(1, Da.Count(x => x.Wo == wo));
    private bool SitztOhneEssen(Expeditionsteilnehmer x) => x.Da && x.Wo > 0 && x.Erkundet is null && x.M.Koerper.Gehen.Kann == Kann.Selbst && (x.OhneEssen >= 1 || NichtsMehrDa(x.Wo) && Berg.Wetter(Heute) != Phase.Sturm);
    /// <summary>
    /// Der Spieler sitzt in einem Lager, in dem heute Abend das Essen und das Gas aus sind, und sein Auftrag ist zu bleiben. Er wird gefragt, bevor der Tag vergeht, auch beim Vorspulen. Antwort über <see cref="BleibtOhneEssen"/>, sonst steigt er ab.
    /// </summary>
    public bool EssenFrage(IReadOnlyList<Tagesauftrag>? heute = null) => Stand == Expeditionsstand.Laeuft && _essenBleibt != TagNr && Da.FirstOrDefault(x => x.M.Spieler) is { } ich && SitztOhneEssen(ich) && ((heute ?? Vorschlag()).FirstOrDefault(a => a.Wer == ich.Nummer) is var a && (a.Wer == 0 || Schlaeft(a) == ich.Wo));
    /// <summary>Wohin er absteigen würde: ins nächste Lager mit Essen für zwei Tage, sonst ins Basislager.</summary>
    public int EssenZiel(int wer) => WoEssenIst(Von(wer));
    /// <summary>Er bleibt trotzdem. Das gilt für heute, morgen wird er wieder gefragt.</summary>
    public void BleibtOhneEssen() => _essenBleibt = TagNr;

    /// <summary>Wer noch gehen kann, bleibt nicht, wo es nichts zu essen und zu trinken gibt, egal wer ihn dort eingeteilt hat. Nur der Spieler darf es für sich anders entscheiden.</summary>
    private void NichtVerhungern(Dictionary<int, Tagesauftrag> heute)
    {
        foreach (var x in Da.Where(SitztOhneEssen).ToArray())
        {
            if (_feldFuerFeld?.Contains(x.Nummer) == true || x.M.Spieler && _essenBleibt == TagNr || !heute.TryGetValue(x.Nummer, out var a) || Schlaeft(a) != x.Wo) continue;
            int ziel = WoEssenIst(x); heute[x.Nummer] = new(x.Nummer, Tagwerk.Hinunter, x.Wo, ziel, 9500 + 100 * x.Wo + ziel); if (Angriff is { Zurueck: false } an && an.Leute.Contains(x.Nummer)) { an.Zurueck = true; an.Grund = Umkehrgrund.Vorraete; }
        }
    }
}
