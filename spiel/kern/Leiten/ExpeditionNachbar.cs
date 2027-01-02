using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Ein leichter Berg in der Nähe, auf den die erste Runde zum Anpassen führen kann (F25, Konzept "Ein Nachbarberg geht auch"). Gewählt wird er in der Planung.</summary>
public sealed record Nachbarberg(string Id, double Hoehe);

public sealed partial class Expedition
{
    /// <summary>Null heißt, auch die erste Runde geht auf den eigenen Berg.</summary>
    public Nachbarberg? Nachbar { get; set; }
    /// <summary>ANNAHME (ZAHLEN_OFFEN): ein Tag hin und einer zurück.</summary>
    private const int NachbarWeg = 2;
    /// <summary>In welchem Lager am eigenen Berg die erste Runde enden würde. So hoch schlafen sie am Nachbarberg. 0 ohne Runde.</summary>
    private int ErsteRunde => P.Hoehe.Ziele(Plan.Basis, Plan.Hoehen) is { Count: > 0 } z ? z[0] + 1 : 0;
    private bool GehtZumNachbarn(Expeditionsteilnehmer t) => Nachbar is not null && t.Wo == 0 && t.Runden == 0 && t.RundeZiel <= 0 && !t.Hochtraeger && ErsteRunde > 0 && BrauchtRunde(t) && Berg.Wetter(Heute) != Phase.Sturm;

    /// <summary>Wer drüben ist, kommt heute für nichts anderes in Frage.</summary>
    private void BleibtDrueben(Dictionary<int, Tagesauftrag> heute)
    {
        foreach (var t in Da) { if (ZiehtAb) t.AmNachbarn = false; if (t.AmNachbarn) heute[t.Nummer] = new(t.Nummer, Tagwerk.Runde, 0, 0); else if (Nachbar is not null && t.Runden == 0 && heute.TryGetValue(t.Nummer, out var a) && a is { Was: Tagwerk.Runde, Von: 0, Nach: 0 }) t.AmNachbarn = true; }
    }

    /// <summary>Am Abend: Wer lange genug drüben war, ist angepasst. Mit Kopfweh kommt er zurück und holt die Runde nach.</summary>
    private void VomNachbarn()
    {
        foreach (var x in Da.Where(x => x.AmNachbarn).ToArray())
        {
            var r = P.Hoehe.Als(ErsteRunde - 1, HoeheVon(ErsteRunde), x.Runden); bool kopf = x.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh; if (!kopf && x.RundeNaechte < r.Naechte + NachbarWeg) continue;
            if (!kopf) { x.Pause = Math.Max(x.Pause, r.UntenTage); x.Runden++; Melde("berg.angepasst", 18, 0, new[] { x.Nummer }); } x.AmNachbarn = false; x.RundeNaechte = 0;
        }
    }
}
