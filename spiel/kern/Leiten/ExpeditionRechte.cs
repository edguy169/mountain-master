using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Leiten;

// Wer darf was: Was man ohne Funk weiß, wer außer dem Leiter planen darf, was als Absage zählt, und wer redet (FIX-15 C)
public sealed partial class Expedition
{
    /// <summary>Kommt ein Wort von einem zum anderen: mit Funk immer, ohne nur im selben Lager (F17).</summary>
    public bool Erreicht(int a, int b) => Funk || Von(a).Wo == Von(b).Wo;
    /// <summary>Wo einer nach dem Wissen des anderen ist, und seit welchem Tag er nichts Neueres hat. Unten erfährt man, was erzählt wird, oben nur, was man selbst gesehen hat.</summary>
    public (int Wo, int Tag) Kennt(int ich, int wer)
    {
        var a = Von(ich); var o = Von(wer); if (Erreicht(ich, wer)) return (o.Wo, TagNr); return a.Wo == 0 || o.Gesehen is not { } g ? (o.GemeldetWo, o.GemeldetAm) : g;
    }
    private void Sehen() { if (Da.FirstOrDefault(x => x.M.Spieler) is { } ich) foreach (var x in Da) if (x.Wo == ich.Wo) x.Gesehen = (x.Wo, TagNr); }

    /// <summary>Vertraut der Leiter dem Materialchef, teilt der die Lasten ein (P68), ab dem Vertrauen, ab dem ein Leiter Aufgaben abgibt.</summary>
    public bool PlantLasten(int wer) => Stand == Expeditionsstand.Laeuft && !ZiehtAb && wer != Leiter && Rollen.TryGetValue(Teamrolle.Materialchef, out int chef) && chef == wer && Von(wer).Da && L.Ueberlaesst(Jetzt(Chef), Jetzt(Von(wer)));

    private static bool IstArbeit(Tagwerk was) => was is Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.Runde or Tagwerk.ZumLager or Tagwerk.Gipfelgang or Tagwerk.Hinunter or Tagwerk.KrankeVersorgen or Tagwerk.Flicken or Tagwerk.SeilePruefen or Tagwerk.Abbauen or Tagwerk.Suchen;
    /// <summary>Tut er etwas anderes, als der Leiter will? Wer an einem freien Tag im Lager bleibt, widerspricht nicht, was er dort auch tut (P68, F13).</summary>
    public static bool Widerspricht(Tagesauftrag befehl, Tagesauftrag tut) => !befehl.Frei && (tut.Was != befehl.Was || tut.Nach != befehl.Nach) && (IstArbeit(befehl.Was) || tut.Nach != tut.Von);
    /// <summary>Wer nicht leitet und seinen Tag anders verbringt, als ihm gesagt wurde, hat abgelehnt. Gibt, ob es so war.</summary>
    public bool GehtEigenenWeg(int wer, IReadOnlyList<Tagesauftrag> heute)
    {
        if (wer == Leiter || ZiehtAb || Fragt is not null || !Von(wer).Da) return false; var befehl = Vorschlag().FirstOrDefault(a => a.Wer == wer); var tut = heute.FirstOrDefault(a => a.Wer == wer); if (befehl.Wer != wer || tut.Wer != wer || !Widerspricht(befehl, tut)) return false; LehntAb(wer); return true;
    }

    /// <summary>Leitet der Spieler, redet seine Figur nur von selbst, wenn er das einmal so einstellt (F20). Sonst schlägt sie es nur vor.</summary>
    public bool RedetVonSelbst { get; set; }
    private readonly List<(int Wer, bool Mut, int? Mit)> _rat = new();
    /// <summary>Mit wem die Figur des Leiters heute reden würde: Mut machen oder zwei, die Streit haben.</summary>
    public IReadOnlyList<(int Wer, bool Mut, int? Mit)> Gespraechsrat => _rat;
}
