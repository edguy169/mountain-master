using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Szenen;

namespace MountainMaster.Kern.Seiten.Spiel;

// Lawinen und Beben auf den Seiten (LAWINEN L7): wie weit sie im Hang auseinander gehen und was im Bericht steht
public sealed partial class Spielwerte
{
    private static readonly string[] Gaenge = { "seite.berg_abstand_zusammen", "seite.berg_abstand_mit", "seite.berg_abstand_einzeln" };
    private static readonly string[] Lawinengroessen = { "seite.bericht_lawine_klein", "seite.bericht_lawine_mittel", "seite.bericht_lawine_gross", "seite.bericht_lawine_riesig" };

    /// <summary>Zusammen, mit Abstand oder einzeln, aber nur wenn die Gruppe den Hang vor sich erkannt hat und gerade übers Weitergehen redet.</summary>
    private JsonArray Abstandwahl(Szene s) => Lehre is null && !s.Notfall && s.Wahlen.All(w => w.Ja is null && w.Hilfe is null) && _kern.Bergtour?.Hangwahl is { } h ? Liste(Gaenge.Select((t, i) => new JsonObject { ["name"] = T(t), ["an"] = i == (int)h.Wie })) : new JsonArray();

    /// <summary>Danach wird dieselbe Frage neu gestellt, mit der neuen Zeit und der neuen Gefahr.</summary>
    public string AbstandWaehlen(int nr)
    {
        if (!_t.Unterwegs || nr < 0 || nr >= Gaenge.Length || _kern.Szenen is not { Offen: { } da } f || Abstandwahl(da).Count == 0 || _kern.Bergtour!.Hangwahl?.Wie == (Abstand)nr) return TourSeite;
        HoleFrage(f); if (_kern.Bergtour.GehtMit((Abstand)nr)) f.Umgeplant(); return Weiter();
    }

    /// <summary>Wer an der nächsten Stelle vorsteigen kann. Wer sich nicht traut, ist grau, und es steht dabei.</summary>
    private JsonArray Vorsteigerwahl(Szene s) => Lehre is null && !s.Notfall && s.Wahlen.All(w => w.Ja is null && w.Hilfe is null) && _kern.Bergtour?.Vorsteigen is { Count: > 0 } l ? Liste(l.Select(w => new JsonObject { ["name"] = w.Nummer == _t.Ich ? T("seite.berg_vorn_du") : Rufname(w.Nummer), ["an"] = w.An, ["geht"] = w.Geht, ["nicht"] = w.Geht ? "" : T("seite.berg_vorn_nein", ("wer", Rufname(w.Nummer))) })) : new JsonArray();

    private JsonArray Sicherungswahl(Szene s) => Lehre is null && !s.Notfall && s.Wahlen.All(w => w.Ja is null && w.Hilfe is null) && _kern.Bergtour?.Sicherungen is { Count: > 0 } l
        ? Liste(l.Select((w, i) => new JsonObject { ["name"] = T("seite.berg_seil_" + (int)w.Art), ["an"] = w.An, ["geht"] = w.Geht })) : new JsonArray();

    /// <summary>Dieselbe Frage mit der anderen Art zu sichern.</summary>
    public string SichernSo(int nr)
    {
        if (!_t.Unterwegs || _kern.Szenen is not { Offen: { } da } f || nr < 0 || Sicherungswahl(da).Count <= nr) return TourSeite; HoleFrage(f);
        if (_kern.Bergtour!.Sicherungen is var l && nr < l.Count && _kern.Bergtour.Sichere(l[nr].Art)) f.NeueWahlen(); return Seitennamen.AmBerg;
    }

    /// <summary>Dieselbe Frage mit dem anderen vorn. Der Text der Karte bleibt stehen, Zeiten und Meinungen sind neu.</summary>
    public string VorsteigenLassen(int nr)
    {
        if (!_t.Unterwegs || _kern.Szenen is not { Offen: { } da } f || Vorsteigerwahl(da).Count <= nr || nr < 0) return TourSeite; HoleFrage(f);
        var l = _kern.Bergtour!.Vorsteigen; if (nr < l.Count && _kern.Bergtour.SteigeVor(l[nr].Nummer)) f.NeueWahlen(); return Seitennamen.AmBerg;
    }

    /// <summary>In der Karriere nimmt die Welt die Lawinen am Ende der Fahrt mit, deshalb merkt sich der Bericht die eigenen.</summary>
    private void MerkeLawinen() => _t.Lawinen = _kern.Berglawinen.Where(l => l.Tag >= _t.Beginn && l.Was.Erfasst.Concat(l.Was.Daneben).Any(_t.Leute.Contains)).ToList();

    private IEnumerable<JsonObject> Lawinenzeilen() => _t.Lawinen.Select(l => Paar(T("seite.bericht_lawine"), Lawinensatz(l), l.Was.Erfasst.Contains(_t.Ich) ? "achtung" : ""));
    /// <summary>Wie groß, wer vorn ging, wer sie auslöste, wen sie erfasste, wer stehen blieb und wer gewarnt hatte (LAWINEN L5 Punkt 8), in einem Satz.</summary>
    private string Lawinensatz(Leiten.Tourlawine l)
    {
        string Wer(IReadOnlyCollection<int> n) { var namen = n.Take(n.Count > 4 ? 3 : 4).Select(i => Rufname(i)).Where(x => x.Length > 0).ToList(); if (n.Count > 4) namen.Add(T("seite.bericht_lawine_weitere", ("zahl", n.Count - 3))); return namen.Count < 2 ? string.Concat(namen) : T("seite.bericht_lawine_und", ("a", string.Join(", ", namen.Take(namen.Count - 1))), ("b", namen[^1])); }
        var w = l.Was; var teile = new List<string> { T(Lawinengroessen[(int)w.Stufe], ("tag", Fmt.TagMonat(l.Tag))) };
        if (w.Vorn > 0 && w.Erfasst.Length + w.Daneben.Length > 1) teile.Add(!w.Erfasst.Concat(w.Daneben).Contains(_t.Ich) ? T("seite.bericht_lawine_vorn", ("wer", Wer(new[] { w.Vorn }))) : T(w.Gang == Abstand.Zusammen && w.AmSeil ? "seite.bericht_lawine_seil" : w.Gang == Abstand.Zusammen ? "seite.bericht_lawine_zusammen" : w.Gang == Abstand.MitAbstand ? "seite.bericht_lawine_abstand" : "seite.bericht_lawine_einzeln", ("wer", Wer(new[] { w.Vorn }))));
        teile.Add(w.Ausgeloest > 0 ? T("seite.bericht_lawine_loest", ("wer", Wer(new[] { w.Ausgeloest }))) : T("seite.bericht_lawine_von_selbst")); if (w.Erfasst.Length > 0) teile.Add(T("seite.bericht_lawine_erfasst", ("wer", Wer(w.Erfasst))));
        if (w.Daneben.Length > 0) teile.Add(T(w.Daneben.Length == 1 ? "seite.bericht_lawine_daneben" : "seite.bericht_lawine_daneben_mehrere", ("wer", Wer(w.Daneben)))); if (l.Gewarnt.Length > 0) teile.Add(T(l.Gewarnt.Length == 1 ? "seite.bericht_lawine_gewarnt" : "seite.bericht_lawine_gewarnt_mehrere", ("wer", Wer(l.Gewarnt)))); return string.Join(", ", teile) + ".";
    }
}
