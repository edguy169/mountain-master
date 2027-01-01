using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was der Spieler als Leiter nach einem starken Beben anordnet.</summary>
public enum Bebenantwort : byte { Weiter, Warten, Absteigen }

// Ein Beben, während die Expedition am Berg ist (LAWINEN L6). Es kommt aus demselben Kalender wie für alle anderen, und keiner weiß vorher davon
public sealed partial class Expedition
{
    /// <summary>Der Spieler leitet, und es hat stark gebebt: Geht es weiter, warten sie, oder ist Schluss? Antwort über <see cref="NachBeben"/>. Antwortet er nicht, geht es weiter.</summary>
    public Beben? Bebenfrage { get; private set; }
    public void NachBeben(Bebenantwort a)
    {
        if (Bebenfrage is null) return; Bebenfrage = null; if (a == Bebenantwort.Weiter) _pauseBis = Math.Min(_pauseBis, TagNr); else if (a == Bebenantwort.Absteigen) { NachBebenHeim = true; Schluss(Leute.Any(l => l.WarOben) ? Expeditionsstand.Fertig : Expeditionsstand.NachUnglueckSchluss); }
    }
    /// <summary>Ist die Expedition wegen eines Bebens zu Ende?</summary>
    public bool NachBebenHeim { get; private set; }
    /// <summary>Wer heute Feld für Feld unterwegs war, hat das Beben dort schon erlebt.</summary>
    private IReadOnlySet<int>? _feldFuerFeld;

    /// <param name="morgens">Wo jeder am Morgen war.</param>
    private void Bebt(IReadOnlyDictionary<int, int> morgens)
    {
        foreach (var b in Berg.Beben(Heute))
        {
            bool stark = b.Staerke == Bebenstaerke.Stark; Melde(stark ? "berg.beben_stark" : "berg.beben", b.Uhr, 0); if (Berg.LawinenImBeben(b) > 0) Melde("berg.beben_ringsum", b.Uhr, 0);
            // ANNAHME: Von sieben bis fünfzehn Uhr sind die unterwegs, die heute etwas am Weg zu tun hatten, jede Gruppe irgendwo auf ihrer Etappe. Alle anderen sind im Lager
            var gruppen = Da.Where(x => x.M.Lebt && _feldFuerFeld?.Contains(x.Nummer) != true).GroupBy(x => { int war = morgens.GetValueOrDefault(x.Nummer, x.Wo); bool geht = b.Uhr is >= 7 and < 15 && (war != x.Wo || x.Heute is Tagwerk.LastenTragen or Tagwerk.WegVorbereiten or Tagwerk.Runde or Tagwerk.Gipfelgang); return geht ? (Etappe: Math.Min(Letztes, Math.Min(war, x.Wo)), Lager: -1) : (Etappe: -1, Lager: b.Uhr < 7 ? war : x.Wo); }).OrderBy(g => g.Key).Select(g => (g.Key, Wer: g.ToArray())).ToArray();
            foreach (var (wo, wer) in gruppen)
            {
                int feld = wo.Lager >= 0 ? Lager[wo.Lager].Feld : Berg.FeldAufEtappe(wo.Etappe, _w.Random()); if (feld < 0) continue; var was = Berg.ImBeben(b, feld, wo.Lager >= 0, wer.Select(x => x.M).ToArray(), _w);
                for (int i = 0; i < wer.Length; i++) foreach (var u in was[i]) if (wer[i].M.Lebt && u.Folge != Unfallfolge.Heil) { K.Verunglueckt(wer[i].M.Koerper, u, _w, Meldungen, true); if (!wer[i].M.Lebt) Stirbt(wer[i], Todesgrund.Route, b.Uhr, Da.ToArray()); }
            }
            // Ein Lager, über das etwas kam, gibt es nicht mehr. Das Basislager bauen sie wieder auf
            for (int i = 1; i <= Letztes; i++) if (Lager[i].Steht && Berg.LagerWegImBeben(b, Lager[i].Feld)) { var l = Lager[i]; l.Steht = false; l.MaterialKg = l.Rationen = l.Flaschen = 0; _zerstoert.Add(i); Melde("berg.lager_weg", b.Uhr, i, werte: new[] { Ort(i) }).Mit(("grund", "beben")); Raeume(i); }
            if (Endet || !Da.Any()) continue; _pauseBis = Math.Max(_pauseBis, TagNr + 1 + Berg.PauseNachBeben(b)); if (!stark) continue; if (Angriff is { } an) { an.Zurueck = true; an.Grund = Umkehrgrund.Verhaeltnisse; }
            if (Chef.M.Spieler) Bebenfrage = b; else if (Berg.BrichtNachBebenAb(b, Chef.M.Wesen, Leiter)) { NachBebenHeim = true; Schluss(Expeditionsstand.NachUnglueckSchluss); }
        }
        _feldFuerFeld = null;
    }
}
