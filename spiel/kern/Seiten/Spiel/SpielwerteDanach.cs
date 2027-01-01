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
            _t.Danach = new(); foreach (var z in _kern.Danach(_t.Ich))
            {
                string ort = z.Feld >= 0 && _kern.Gelaende is not null && _kern.Szenen is { } s ? s.Erzaehler.Ortsname(-1 - z.Feld) : "", schluessel = z.Schluessel == "danach.vermisst_bleibt" && ort.Length > 0 && z.Damals is not null ? "danach.vermisst_zuletzt" : z.Schluessel;
                _t.Danach.Add(new[] { z.Tag is { } t ? Fmt.TagMonat(t) : "", T(schluessel, ("wer", z.Wer != 0 ? K(z.Wer).Name : ""), ("zahl", z.Zahl), ("ort", ort), ("tag", z.Damals is { } d ? Fmt.TagMonat(d) : "")) });
            }
        }
        _t.ZeigtDanach = !_t.ZeigtDanach;
    }
    private JsonObject Danachblatt() => new() { ["geht"] = KannDanach, ["offen"] = KannDanach && _t.ZeigtDanach, ["zeilen"] = Liste(KannDanach && _t.ZeigtDanach && _t.Danach is { } l ? l.Select(z => Paar(z[0], z[1])) : Enumerable.Empty<JsonObject>()) };
}
