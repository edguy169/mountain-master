using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was mit einer Gipfelgruppe ist, die nach der Umkehrzeit noch nicht oben ist: wie bisher, sie kehrt um, oder sie darf weiter (FIX-15, F21).</summary>
public enum Spaetregel : byte { WieImmer, Umkehren, Weiter }
/// <summary>Was mit einem beschädigten festen Seil geschieht (F32).</summary>
public enum Seilwahl : byte { Dranhaengen, ErstFlicken, OhneSeil, Warten }
/// <summary>Heute geht es zum Gipfel.</summary>
/// <param name="Los">Uhrzeit zum Losgehen samt dem, was der Leiter verschoben hat, unter 0 ist am Abend davor.</param>
/// <param name="Oben">Ist der Leiter selbst dabei? Dann entscheidet er oben und braucht nichts vorher zu sagen.</param>
public sealed record Gipfelfrage(double Los, double Umkehr, bool Oben);

// Der Leiter wird gefragt (FIX-15, F21, F22, F32). Gefragt wird nur der Spieler, wenn er leitet oder selbst betroffen ist, alle anderen Leiter entscheiden weiter selbst
public sealed partial class Expedition
{
    /// <summary>Einmal eingestellt, gilt für alle weiteren Gipfelgänge.</summary>
    public Spaetregel Spaet { get; set; }
    public Gipfelfrage? Gipfelfrage => Stand != Expeditionsstand.Laeuft || !Chef.M.Spieler || Angriff is not { Zurueck: false, Los: { } los } an || an.Gefragt == TagNr || Gipfelteam(an) is not { Count: > 0 } t || !Erreicht(Leiter, t[0].Nummer) ? null
        : new(Verschoben(los, an.Versatz, an.Umkehr), an.Umkehr, t.Any(x => x.Nummer == Leiter));
    /// <summary>0 so machen, 1 eine Stunde früher, 2 eine Stunde später, 3 die Regel für Verspätete weiterstellen.</summary>
    public void AntworteGipfel(int was)
    {
        if (Gipfelfrage is not { } f || Angriff is not { } an) return;
        switch (was) { case 0: an.Gefragt = TagNr; break; case 1: if (f.Los - 1 >= L.Frueheste) an.Versatz--; break; case 2: if (f.Los + 1 < f.Umkehr) an.Versatz++; break; case 3 when !f.Oben: Spaet = (Spaetregel)(((int)Spaet + 1) % 3); break; }
    }
    private double Verschoben(double los, int versatz, double umkehr) => versatz == 0 ? los : Math.Clamp(los + versatz, Math.Min(los, L.Frueheste), Math.Max(los, umkehr));
    private List<Expeditionsteilnehmer> Gipfelteam(Gipfelangriff an) => an.Leute.Select(Von).Where(x => x.Da && x.M.Lebt).ToList();
    /// <summary>Am Abend: Geht es morgen zum Gipfel, steht die Zeit jetzt fest, so wie der Leiter sie schätzt (P68).</summary>
    private void PlaneGipfel()
    {
        if (Angriff is not { } an) return; an.Los = null; an.Versatz = 0; an.Irrt = null;
        if (Stand != Expeditionsstand.Laeuft || !Chef.M.Spieler || an.Zurueck || !Gipfelwetter || Gipfelteam(an) is not { Count: > 0 } t || t.Any(x => x.Wo != Letztes)) return;
        double vorrat = Lager[Letztes].Flaschen - FuerKranke(Letztes, t); var nimmt = t.Where(MitFlasche).ToArray(); bool luft = nimmt.Length > 0 && vorrat >= nimmt.Length; var b = Berg.Etappe(Letztes, Heute, luft && nimmt.Length == t.Count);
        int vorher = _inGruppe; _inGruppe = t.Count; if (SchnellerZug(t, b, luft && nimmt.Length == t.Count) is { } eilig) b = eilig; _inGruppe = vorher;
        var chef = Jetzt(Chef); var f = L.Gruppenfuehrer(t.Select(Jetzt).ToArray(), b.Schwerste, chef, b.Eis); double hinauf = b.Auf(t.Max(Tempo)), hinunter = b.Ab(t.Max(Tempo));
        an.Umkehr = L.Umkehrzeit(f.Nummer == Leiter ? f : chef, 18.5, hinunter); an.Irrt = P.Lager.Irrtum(Chef.M.Koerper.Koennen(Faehigkeit.Fuehrung), _w.Uniform(-1, 1));
        an.Los = L.Aufbruch(f, hinauf * an.Irrt.Value, b.Gefroren * t.Max(Tempo), Math.Min(L.Ankunft, an.Umkehr)) ?? (an.Umkehr < L.Ankunft ? L.Frueheste : 0);
    }

    // ---- Schaden am festen Seil (F32) ------------------------------------------------------------------------------------------------------------------
    /// <summary>Die Etappe, an deren Seil einer einen Schaden gesehen hat, solange der Spieler noch nicht gesagt hat, was geschehen soll.</summary>
    public int? Seilfrage => Stand == Expeditionsstand.Laeuft && _seilfrage is { } k && k <= Letztes && Lager[k].SeileFraglich ? k : null;
    private int? _seilfrage;
    private void SeilschadenGesehen(int etappe, IReadOnlyList<Expeditionsteilnehmer> dort)
    {
        Lager[etappe].Seilwahl = Seilwahl.Dranhaengen; if (dort.Any(x => x.M.Spieler) || Chef.M.Spieler && dort.Count > 0 && Erreicht(Leiter, dort[0].Nummer)) _seilfrage = etappe;
    }
    public void AntworteSeil(Seilwahl was)
    {
        if (Seilfrage is not { } k) return; _seilfrage = null; Lager[k].Seilwahl = was; Lager[k].SeilwahlTag = TagNr;
    }
    /// <summary>Gilt seine Wahl für ihn? Als Leiter für alle, sonst nur für die eigene Figur.</summary>
    private Seilwahl Wahl(int etappe, Expeditionsteilnehmer x) => etappe < 1 || etappe > Letztes || !Lager[etappe].SeileFraglich || !(Chef.M.Spieler || x.M.Spieler) ? Seilwahl.Dranhaengen
        : Lager[etappe].Seilwahl == Seilwahl.Warten && TagNr > Lager[etappe].SeilwahlTag ? Seilwahl.Dranhaengen : Lager[etappe].Seilwahl;
    /// <summary>Wer an einem beschädigten Seil vorbei hinauf soll: Er flickt zuerst, oder er bleibt einen Tag unten.</summary>
    private Tagesauftrag AmSeil(Tagesauftrag a)
    {
        if (a.Nach <= a.Von || a.Was is not (Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.Runde or Tagwerk.ZumLager) || Von(a.Wer) is not { Da: true } x) return a;
        for (int k = a.Von + 1; k <= a.Nach; k++) switch (Wahl(k, x)) { case Seilwahl.ErstFlicken: return a with { Was = Tagwerk.SeilePruefen, Nach = k }; case Seilwahl.Warten: return a with { Was = Tagwerk.Ruhen, Nach = a.Von, Gruppe = 0 }; }
        return a;
    }

    private JsonObject? SpeichereFragen() => Spaet == Spaetregel.WieImmer && _seilfrage is null ? null : new JsonObject { ["spaet"] = (int)Spaet, ["seil"] = _seilfrage };
    private void LadeFragen(JsonObject? o) { if (o is null) return; Spaet = (Spaetregel)(o["spaet"]?.GetValue<int>() ?? 0); _seilfrage = o["seil"]?.GetValue<int>(); }
}
