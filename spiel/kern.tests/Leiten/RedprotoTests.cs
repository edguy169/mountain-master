using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>EICHEN-O Punkt 1: die Funde zur Expedition aus BERICHT_REDPROTO.md, im Kern.</summary>
public static class RedprotoTests
{
    private static Expedition Baue(int nr, int spieler = -1, int leute = 8, double gefahr = .3) => ExpeditionTests.Baue(nr, leute, 0, gefahr: gefahr, flasche: false, koennen: 6, tage: 60, basis: 4600, gipfel: 7200, spieler: spieler).E;
    private static void Laufe(Expedition e, Func<bool> halt) { for (int i = 0; i < 200 && e.Stand == Expeditionsstand.Laeuft && !halt(); i++) e.Tag(); }

    /// <summary>16: Wird die Suche nach zweien aufgegeben, erfährt man es von beiden.</summary>
    [Pruefung]
    public static void Aufgegebene_Suche_steht_bei_jedem()
    {
        var e = Baue(1); foreach (int n in new[] { 4, 5 }) typeof(Expeditionsteilnehmer).GetProperty("Vermisst")!.SetValue(e.Von(n), new Vermisst(1, e.TagNr)); int ab = e.Ereignisse.Count;
        typeof(Expedition).GetMethod("SuchtNichtMehr", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(e, new object[] { new[] { e.Von(4), e.Von(5) } });
        Ist.Gleich("4, 5", string.Join(", ", e.Ereignisse.Skip(ab).Where(x => x.Kennung == "berg.suche_aufgegeben").SelectMany(x => x.Beteiligte)), "für jeden eine eigene Meldung");
    }

    /// <summary>41: Der Leiter lehnt nie seinen eigenen Auftrag ab.</summary>
    [Pruefung]
    public static void Der_Leiter_lehnt_nicht_seinen_eigenen_Auftrag_ab()
    {
        int geprueft = 0; for (int nr = 1; nr <= 20; nr++) { var e = Baue(nr); Laufe(e, () => e.NaechstesLager > e.Letztes); if (e.Stand != Expeditionsstand.Laeuft) continue; geprueft++; e.GiltAlsUnmoeglich = (_, _) => true; int ab = e.Ereignisse.Count; e.SchickeZumGipfel(new[] { 1, 2, 3 }); var neu = e.Ereignisse.Skip(ab).Where(x => x.Kennung == "berg.auftrag_abgelehnt").ToArray(); Ist.Wahr(neu.All(x => x.Beteiligte[0] != e.Leiter), "der Leiter sagt sich nicht selbst ab"); }
        Ist.Wahr(geprueft > 5, "oft genug geprüft");
    }

    /// <summary>42: Auch wer nur leicht verletzt ist, lässt sich versorgen.</summary>
    [Pruefung]
    public static void Leicht_Verletzte_kann_man_versorgen()
    {
        var e = Baue(2); Ist.Gleich(Lagergrund.NiemandKrank, e.KannHeute(3, Tagwerk.KrankeVersorgen), "alle gesund"); KoerperHilfe.Regeln.Verletze(e.Von(2).M.Koerper, Zustandsart.Schulter, Stufe.Leicht); Ist.Gleich(Lagergrund.Geht, e.KannHeute(3, Tagwerk.KrankeVersorgen), "um ihn kann sich jemand kümmern");
    }

    /// <summary>43: Ohne Funkgeräte meldet sich niemand über Funk.</summary>
    [Pruefung]
    public static void Ohne_Funk_keine_Funkmeldung()
    {
        int mit = 0; foreach (bool funk in new[] { true, false }) for (int nr = 1; nr <= 5; nr++) { var e = Baue(nr); e.Funk = funk; Laufe(e, () => false); int n = e.Ereignisse.Count(x => x.Kennung.StartsWith("berg.funk_", StringComparison.Ordinal)); if (funk) mit += n; else Ist.Gleich(0, n, "ohne Gerät kein Funk"); }
        Ist.Wahr(mit > 0, "mit Gerät schon");
    }

    /// <summary>68: In einem Lager isst, wer dort ist. Die Tage zählen nicht durch alle im ganzen Team.</summary>
    [Pruefung]
    public static void Essen_reicht_fuer_die_die_dort_sind()
    {
        int geprueft = 0; for (int nr = 3; nr <= 12 && geprueft <= 5; nr++) { var e = Baue(nr, spieler: 2); Laufe(e, () => { foreach (var b in e.Lage(2).Lager.Skip(1).Where(b => b.Leute > 0 && b.Leute < e.Da.Count())) { geprueft++; Ist.Wahr(Math.Abs(b.Rationen / b.Leute - b.EssenTage) < 1e-9, $"Lager {b.Nr}"); } return false; }); }          /* FIX-17: Eine Expedition ist früher fertig, darum notfalls mehrere */ Ist.Wahr(geprueft > 5, "oft genug geprüft");
    }
}

/// <summary>EICHEN-O Punkt 1: was der Leiter weiß und der Spieler bisher nicht lesen konnte.</summary>
public static class RedprotoGrundTests
{
    private static Expedition Baue(int nr, double gefahr) => ExpeditionTests.Baue(nr, 8, 0, gefahr: gefahr, flasche: false, koennen: 6, tage: 60, basis: 4600, gipfel: 7200).E;

    /// <summary>15: Bevor der Leiter wegen der Gefahr aufgibt, zählt er herunter, und danach steht der Grund da.</summary>
    [Pruefung]
    public static void Das_Ende_wegen_Gefahr_kuendigt_sich_an()
    {
        int zu = 0; for (int nr = 1; nr <= 20; nr++) { var e = Baue(nr, 12); int? gestern = null; while (e.Stand == Expeditionsstand.Laeuft && !e.ZiehtAb) { gestern = e.NochBisSchluss; e.Tag(); } if ((e.Endgrund ?? e.Stand) != Expeditionsstand.ZuGefaehrlich) continue; zu++; Ist.Gleich<int?>(1, gestern, $"Lauf {nr}: am Tag davor steht, dass es nur noch ein Tag ist"); }
        Ist.Wahr(zu > 3, $"oft genug geprüft, {zu}");
    }

    /// <summary>17: Kommt niemand mit, steht bei jedem ein Grund.</summary>
    [Pruefung]
    public static void Wer_nicht_mitkommt_hat_einen_Grund()
    {
        var e = Baue(4, .3); e.GiltAlsUnmoeglich = (_, _) => true; KoerperHilfe.Regeln.Verletze(e.Von(3).M.Koerper, Zustandsart.Schulter, Stufe.Schwer); var g = e.WarumKeiner(); Ist.Gleich(7, g.Sum(x => x.Wer.Length), "alle außer dem Leiter"); Ist.Gleich(Keinergrund.Krank, e.WarumNicht(3), "der Verletzte"); Ist.Gleich(Keinergrund.OhneFlasche, e.WarumNicht(2), "die anderen glauben nicht daran");
    }

    /// <summary>26: Wer vom Gipfel oder von einem Versuch zurückkommt und noch oben ist, liest vom Abstieg und nicht, dass nur noch gutes Wetter für den Gipfel fehlt.</summary>
    [Pruefung]
    public static void Auf_dem_Rueckweg_steht_nichts_vom_Gipfel()
    {
        int geprueft = 0; for (int nr = 1; nr <= 20; nr++) { var e = Baue(nr, .3); while (e.Stand == Expeditionsstand.Laeuft) { foreach (var x in e.Da.Where(x => x.Wo > 0 && (x.WarOben || e.Angriff is { Zurueck: true } a && a.Leute.Contains(x.Nummer)))) { geprueft++; var g = e.Warum(x.Nummer, null).Grund; Ist.Wahr(g is not (Tagesgrund.Gipfelwetter or Tagesgrund.NichtAngepasst or Tagesgrund.AndereArbeiten or Tagesgrund.ZumGipfel), $"Lauf {nr}, Tag {e.TagNr}: {g}"); } e.Tag(); } }
        Ist.Wahr(geprueft > 20, $"oft genug geprüft, {geprueft}");
    }
}
