using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Zeit;

// Ein eigenes Team bei einer großen Expedition, auf der Karte des Spielers (P235)
public sealed partial class Zeitthema
{
    /// <summary>Fahrten, die zur selben Genehmigung gehören wie die des Spielers und am Fuß des Bergs auf ihn warten, damit beide auf derselben Karte gerechnet werden.</summary>
    private readonly SortedSet<int> _warten = new();

    private void VerbindeMitlaufBerg() => Faellig("zeit/mitlauf", v => { int nr = (int)v.Zahl; if (!_warten.Remove(nr) || K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.AmBerg } f) return; RechneBerg(f); });

    /// <summary>Die Fahrt auf derselben Genehmigung, null wenn es keine gibt.</summary>
    private Fahrt? Partner(Fahrt f) => K.Expeditionen.Mitlauf(f.Nr) is { } m ? K.Fahrten.Finde(m.Dach) : K.Expeditionen.TeamBei(f.Nr) is > 0 and var t ? K.Fahrten.Finde(t) : null;
    private bool WartetAufSpieler(Fahrt f)
    {
        if (_hier.Length > 0 || _laesstLaufen || Partner(f) is not { Stand: Fahrtstand.Geplant or Fahrtstand.Hinreise or Fahrtstand.AmBerg } p || !SpieltSelbst(p) || Regal.KarteVon(f.Ziel) is not { } karte || !Karten.GibtEs(karte)) return false;
        _warten.Add(f.Nr); Merke(K.Heute.AddDays(1), "zeit/mitlauf", 0, f.Nr); return true;
    }
    private bool _laesstLaufen;
    private void HoleWartende() { foreach (int nr in _warten.ToArray()) { _warten.Remove(nr); if (K.Fahrten.Finde(nr) is { Stand: Fahrtstand.AmBerg } f) RechneBerg(f); } }
    /// <summary>Der Spieler sieht sich seine Fahrt nicht an. Wer auf ihn gewartet hat, wird jetzt genauso gerechnet wie er.</summary>
    public override void RechneWartende() { _laesstLaufen = true; try { HoleWartende(); } finally { _laesstLaufen = false; } }

    private Expedition? ExpeditionVon(int nr) => K.SpielerAmBerg?.Nr == nr ? K.Kern.Expedition : _nahe.GetValueOrDefault(nr)?.Team?.Expedition;
    /// <summary>Sind beide im Basislager, gilt ab jetzt, was ausgemacht ist.</summary>
    private void KoppleTeams()
    {
        foreach (int nr in _nahe.Keys.Append(K.SpielerAmBerg?.Nr ?? 0).ToArray()) if (nr > 0 && K.Expeditionen.Mitlauf(nr) is { } m && ExpeditionVon(nr) is { } team && ExpeditionVon(m.Dach) is { } grosse)
        {
            if (team.Mitlauf is null && (team.Stand != Expeditionsstand.Laeuft || grosse.Stand != Expeditionsstand.Laeuft)) continue; K.Kern.KoppleMitlauf(grosse, team, m.Was, K.Expeditionen.BestehtAufErsten(m.Dach)); Abrechnen(nr, false);
        }
    }
    /// <summary>Hat jemand sein Wort gebrochen, erfahren es beide sofort. Gehalten ist es, wenn die Fahrt zu Ende ist.</summary>
    private void Abrechnen(int nr, bool zuEnde)
    {
        int teamNr = K.Expeditionen.Mitlauf(nr) is not null ? nr : K.Expeditionen.TeamBei(nr); if (teamNr == 0 || K.Expeditionen.Mitlauf(teamNr) is not { } m) return; var team = ExpeditionVon(teamNr)?.Mitlauf; var grosse = ExpeditionVon(m.Dach)?.Mitlauf; if (team is null && grosse is null) return;
        bool brach = team?.Gebrochen == true, sieBrachen = grosse?.Gebrochen == true; if (!brach && !sieBrachen && (!zuEnde || teamNr != nr)) return; K.Expeditionen.MitlaufErgebnis(teamNr, !brach && team is not null && (m.Was.HilfeBis == 0 || team.Erfuellt), brach, sieBrachen);
    }
}
