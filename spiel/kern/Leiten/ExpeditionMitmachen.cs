using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Warum einer überlegt, ob er noch mitmacht.</summary>
public enum Mitmachgrund : byte { Krank, KeinVertrauen, Todesfall, NachVersuch }
/// <param name="Rat">Was seine Figur von sich aus täte.</param>
public sealed record Mitmachfrage(Mitmachgrund Grund, Mitmachen Rat);

// Die Rechte des Spielers in der Expedition (FIX-13, Funde 12, 36 und 37): Wo jeder andere für sich entscheidet, wird er gefragt. Fragt ihn keiner, entscheidet seine Figur wie jede andere
public sealed partial class Expedition
{
    /// <summary>Die Frage an den Spieler, ob er noch mitmacht. Antwort über <see cref="AntworteMitmachen"/>. Lässt er sie stehen, tut seine Figur am nächsten Tag, was sie für richtig hält.</summary>
    public Mitmachfrage? MitmachFrage { get; private set; }
    /// <summary>Seine Antworten, damit dieselbe Frage nicht jeden Tag wiederkommt: bis zu welchem Rat er trotzdem dabeibleibt.</summary>
    private readonly Dictionary<Mitmachgrund, Mitmachen> _bleibtTrotz = new(); private bool _willHeim;
    private void FragtIhn(Expeditionsteilnehmer x, Mitmachgrund grund, Mitmachen rat)
    {
        if (!x.M.Spieler || MitmachFrage is not null || _ende is not null || _willHeim) return;
        if (grund is not (Mitmachgrund.Todesfall or Mitmachgrund.NachVersuch) && (rat < Mitmachen.BleibtUnten || _bleibtTrotz.TryGetValue(grund, out var schon) && rat <= schon || x.BleibtUnten && rat == Mitmachen.BleibtUnten)) return;
        MitmachFrage = new(grund, rat);
    }
    /// <summary>Was er tut: weitermachen, unten bleiben oder heimgehen. Leitet er, heißt heimgehen nach einem Todesfall, dass Schluss ist.</summary>
    public void AntworteMitmachen(Mitmachen was)
    {
        if (MitmachFrage is not { } f) return; MitmachFrage = null; if (Da.FirstOrDefault(l => l.M.Spieler) is not { } x) return; if (was <= Mitmachen.NichtMitIhmHoch) { _bleibtTrotz[f.Grund] = f.Rat; return; }
        if (f.Grund == Mitmachgrund.NachVersuch) { x.HatGenug = true; return; }
        if (x.Nummer == Leiter && f.Grund == Mitmachgrund.Todesfall) { Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.NachUnglueckSchluss); return; }
        if (was == Mitmachen.BleibtUnten) { x.BleibtUnten = true; return; }
        if (f.Grund == Mitmachgrund.Krank) { if (x.Wo > 0) { _willHeim = x.BleibtUnten = true; return; } x.Heim = true; Melde("berg.heimgehen", 9, 0, new[] { x.Nummer }).Mit(("grund", Heimwort(x)), ("verletzung", Schlimmstes(x))); NachAbholung(); return; }
        _willHeim = true; WillHeim(x); if (x.Heim) NachAbholung();
    }
    /// <summary>Er bleibt unten und will wieder mitmachen.</summary>
    public bool KannWiederMit(int wer) => Stand == Expeditionsstand.Laeuft && !ZiehtAb && Von(wer) is { Da: true } x && (x.BleibtUnten || x.HatGenug);
    /// <summary>Er will heim, allein ist es ihm aber zu weit oder zu gefährlich. Er geht, sobald jemand mitgeht.</summary>
    public bool WartetAufsHeimgehen(int wer) => _willHeim && Von(wer) is { Da: true, Wo: 0, Heim: false, M.Spieler: true };
    public void MachtWiederMit(int wer) { if (!KannWiederMit(wer)) return; Von(wer).BleibtUnten = Von(wer).HatGenug = false; _willHeim = false; }
    /// <summary>Am Morgen: Wer heim will und noch oben war, geht, sobald er unten ist und der Weg geht.</summary>
    private void SpielerWillHeim() { if (_willHeim && Da.FirstOrDefault(l => l.M.Spieler) is { Wo: 0 } x) WillHeim(x); }

    /// <summary>Hat der Spieler sich seinen Auftrag für heute selbst ausgesucht? Dann geht er ihn, auch wenn seine Figur es zu gefährlich fände.</summary>
    public bool SelbstGewaehlt { get; set; }
    /// <summary>Ginge er diese Etappe heute nicht, weil es ihm zu gefährlich ist? Für alle dieselbe Regel.</summary>
    private bool Weigert(Expeditionsteilnehmer x, int von, int bis, bool seile, IReadOnlyList<Expeditionsteilnehmer> t)
    {
        var chef = Jetzt(Chef); var p = Jetzt(x); var alle = t.Select(Jetzt).ToArray(); for (int i = Math.Min(von, bis - 1); i < bis; i++) if (E.Mitgehen(p, Sicht(Berg.Etappe(i, Heute, false), p, 2, seile || i < bis - 1), E.Grenze(p, Umstand(x, i, UeberHalb(i))), alle, new[] { chef }, chef, true) == Haltung.WeigertSich) return true; return false;
    }
    /// <summary>Kommt dem Spieler sein Auftrag zu gefährlich vor? Steht dabei, bevor er sich entscheidet. Geht er nicht selbst, bleibt seine Figur dann da, wie jeder andere auch.</summary>
    public bool IstIhmZuViel(int wer, IReadOnlyList<Tagesauftrag> heute)
    {
        var a = heute.FirstOrDefault(q => q.Wer == wer); if (a.Wer != wer || a.Nach <= a.Von || a.Was is not (Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.ZumLager or Tagwerk.Runde or Tagwerk.SeilePruefen)) return false;
        return Weigert(Von(wer), a.Von, a.Nach, a.Was != Tagwerk.WegVorbereiten, heute.Where(q => q.Was == a.Was && q.Von == a.Von && q.Nach == a.Nach && q.Gruppe == a.Gruppe).Select(q => Von(q.Wer)).Where(l => l.Da).ToArray());
    }

    /// <summary>Teilt der Spieler selbst ein (Fund 37), schlägt niemand etwas vor. Nur wer schon zum Gipfel geschickt oder auf Erkundung ist, macht weiter, alle anderen haben frei.</summary>
    private IReadOnlyList<Tagesauftrag> NurAngeordnet()
    {
        var r = new Dictionary<int, Tagesauftrag>(); int gruppe = 0, kaputt = 0; foreach (var t in Da) if (t.Erkundet is not null) r[t.Nummer] = new(t.Nummer, Tagwerk.Erkunden, t.Wo, 0); if (Angriff is { } an) GipfelAuftraege(an, r, ref gruppe);
        foreach (var t in Da) if (!r.ContainsKey(t.Nummer)) r[t.Nummer] = Freizeit(t, ref kaputt); NichtFestsitzen(r); BleibenOderHinunter(r); return r.Values.OrderBy(a => a.Gruppe).ThenBy(a => a.Wer).ToArray();
    }

    private JsonObject SpeichereMitmachen() => new() { ["frage"] = MitmachFrage is { } f ? new JsonArray((int)f.Grund, (int)f.Rat) : null, ["trotz"] = new JsonArray(_bleibtTrotz.OrderBy(t => t.Key).SelectMany(t => new JsonNode?[] { (int)t.Key, (int)t.Value }).ToArray()), ["heim"] = _willHeim, ["redet"] = RedetVonSelbst };
    private void LadeMitmachen(JsonObject? o)
    {
        RedetVonSelbst = o?["redet"]?.GetValue<bool>() ?? false;
        if (o is null) return; if (o["frage"] is JsonArray f) MitmachFrage = new((Mitmachgrund)f[0]!.GetValue<int>(), (Mitmachen)f[1]!.GetValue<int>()); _willHeim = o["heim"]?.GetValue<bool>() ?? false;
        if (o["trotz"] is JsonArray t) for (int i = 0; i + 1 < t.Count; i += 2) _bleibtTrotz[(Mitmachgrund)t[i]!.GetValue<int>()] = (Mitmachen)t[i + 1]!.GetValue<int>();
    }
}
