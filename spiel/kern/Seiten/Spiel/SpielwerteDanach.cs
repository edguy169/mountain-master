using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Spiel;

// „What happened after“: Was die anderen nach dem Tod des Spielers erfuhren (Merkliste 43, RETTUNG Punkt 6)
public sealed partial class Spielwerte
{
    /// <summary>Eine einzelne Tour ist mit dem Tod zu Ende, dort kommt der Knopf gleich. In der Kindheit und nach einem Abenteuer gibt es ihn nicht.</summary>
    private bool KannDanach => !InKarriere && _t.Bericht is not null && Kind is null && _t.Abenteuer is null && _kern.Kartei.Finde(_t.Ich) is not null && _kern.Koerper(_t.Ich).Tot;

    /// <summary>Hin zu „What happened after“ und wieder zurück zum Ergebnis. Gerechnet wird beim ersten Mal, danach steht es fest.</summary>
    public void ZeigeDanach()
    {
        if (!KannDanach) return; if (_t.Danach is null)
        {
            SchreibeFest(); var l = _kern.Nachspieltexte(_t.Ich); _t.Danach = Fmt.Fest(() => l.Select(z => new[] { z.Tag is { } t ? Fmt.TagMonat(t) : "", _kern.Texte.Hole(z.Text) }));
        }
        _t.ZeigtDanach = !_t.ZeigtDanach;
    }
    private JsonObject Danachblatt() => new() { ["geht"] = KannDanach, ["offen"] = KannDanach && _t.ZeigtDanach, ["zeilen"] = Liste(KannDanach && _t.ZeigtDanach && _t.Danach is { } l ? l.Select(z => Paar(Fmt.Lies(z[0]), Fmt.Lies(z[1]))) : Enumerable.Empty<JsonObject>()) };
}
