using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was mit einer Gipfelgruppe ist, die nach der Umkehrzeit noch nicht oben ist: wie bisher, sie kehrt um, oder sie darf weiter (FIX-15, F21).</summary>
public enum Spaetregel : byte { WieImmer, Umkehren, Weiter }
/// <summary>Was mit einem beschädigten festen Seil geschieht (F32).</summary>
public enum Seilwahl : byte { Dranhaengen, ErstFlicken, OhneSeil, Warten }
/// <summary>Heute geht es zum Gipfel.</summary>
/// <param name="Los">Uhrzeit zum Losgehen samt dem, was der Leiter verschoben hat, unter 0 ist am Abend davor.</param>
/// <param name="Oben">Ist der Leiter selbst dabei? Dann entscheidet er oben und braucht nichts vorher zu sagen.</param>
public sealed record Gipfelfrage(double Los, double Umkehr, bool Oben)
{
    /// <summary>Leitet der Spieler, sonst geht er nur mit und verschiebt nichts.</summary>
    public bool Leitet { get; init; } = true;
    /// <summary>So weit ist die Umkehrzeit schon verschoben.</summary>
    public int Versatz { get; init; }
    /// <summary>Seine Einschätzung zum Rückweg, wenn er selbst hinaufgeht (K359), und was er damit macht.</summary>
    public bool? Reicht { get; init; }
    public bool Trotzdem { get; init; }
}

// Der Leiter wird gefragt (FIX-15, F21, F22, F32). Gefragt wird nur der Spieler, wenn er leitet oder selbst betroffen ist, alle anderen Leiter entscheiden weiter selbst
public sealed partial class Expedition
{
    /// <summary>Einmal eingestellt, gilt für alle weiteren Gipfelgänge.</summary>
    public Spaetregel Spaet { get; set; }
    public Gipfelfrage? Gipfelfrage => Stand != Expeditionsstand.Laeuft || Angriff is not { Zurueck: false } an || an.Gefragt == TagNr || Gipfelteam(an) is not { Count: > 0 } t ? null
        : Chef.M.Spieler ? an.Los is { } los && Erreicht(Leiter, t[0].Nummer) ? new(Verschoben(los, an.Versatz, an.Umkehr + an.Umkehrversatz), an.Umkehr + an.Umkehrversatz, t.Any(x => x.Nummer == Leiter)) { Versatz = an.Umkehrversatz, Reicht = t.Any(x => x.M.Spieler) ? an.Reicht : null, Trotzdem = an.Trotzdem } : null
        // Wer nur mitgeht, bekommt dieselbe Einschätzung und darf sie übergehen
        : an.Reicht is { } r && t.Any(x => x.M.Spieler) ? new(0, 0, true) { Leitet = false, Reicht = r, Trotzdem = an.Trotzdem } : null;
    /// <summary>0 so machen, 1 eine Stunde früher, 2 eine Stunde später, 3 die Regel für Verspätete weiterstellen, 4 bei knapper Kraft umkehren oder trotzdem weiter, 5 eine Stunde früher umkehren, 6 eine Stunde später.</summary>
    public void AntworteGipfel(int was)
    {
        if (Gipfelfrage is not { } f || Angriff is not { } an) return;
        switch (was) { case 0: an.Gefragt = TagNr; break; case 1 when f.Leitet: if (f.Los - 1 >= L.Frueheste) an.Versatz--; break; case 2 when f.Leitet: if (f.Los + 1 < f.Umkehr) an.Versatz++; break; case 3 when !f.Oben: Spaet = (Spaetregel)(((int)Spaet + 1) % 3); break; case 4 when f.Reicht is not null: an.Trotzdem = !an.Trotzdem; break; case 5 when f.Leitet && f.Versatz > -1 && f.Umkehr - 1 > f.Los: an.Umkehrversatz--; break; case 6 when f.Leitet && f.Versatz < 1: an.Umkehrversatz++; break; }
    }
    private double Verschoben(double los, int versatz, double umkehr) => versatz == 0 ? los : Math.Clamp(los + versatz, Math.Min(los, L.Frueheste), Math.Max(los, umkehr));
    private List<Expeditionsteilnehmer> Gipfelteam(Gipfelangriff an) => an.Leute.Select(Von).Where(x => x.Da && x.M.Lebt).ToList();
    /// <summary>Am Abend: Geht es morgen zum Gipfel, steht die Zeit jetzt fest, so wie der Leiter sie schätzt (P68).</summary>
    private void PlaneGipfel()
    {
        if (Angriff is not { } an) return; an.Los = null; an.Versatz = 0; an.Umkehrversatz = 0; an.Irrt = null; an.EigenIrrt = null; an.Reicht = null; an.Trotzdem = false;
        if (Stand != Expeditionsstand.Laeuft || an.Zurueck || !Gipfelwetter || Gipfelteam(an) is not { Count: > 0 } t || t.Any(x => x.Wo != Letztes)) return;
        var ich = t.FirstOrDefault(x => x.M.Spieler); if (!Chef.M.Spieler && ich is null) return;
        double vorrat = Lager[Letztes].Flaschen - FuerKranke(Letztes, t); var nimmt = t.Where(MitFlasche).ToArray(); bool luft = nimmt.Length > 0 && vorrat >= nimmt.Length; var b = Berg.Etappe(Letztes, Heute, luft && nimmt.Length == t.Count);
        int vorher = _inGruppe; _inGruppe = t.Count; if (SchnellerZug(t, b, luft && nimmt.Length == t.Count) is { } eilig) b = eilig; _inGruppe = vorher;
        var chef = Jetzt(Chef); var f = L.Gruppenfuehrer(t.Select(Jetzt).ToArray(), b.Schwerste, chef, b.Eis); double hinauf = b.Auf(t.Max(Tempo)), hinunter = b.Ab(t.Max(Tempo));
        if (ich is not null) Rueckwegschaetzung(an, ich, hinauf, hinunter, b, luft && MitFlasche(ich));
        if (!Chef.M.Spieler) return;
        an.Umkehr = L.Umkehrzeit(f.Nummer == Leiter ? f : chef, 18.5, hinunter); an.Irrt = P.Lager.Irrtum(Chef.M.Koerper.Koennen(Faehigkeit.Fuehrung), _w.Uniform(-1, 1));
        an.Los = L.Aufbruch(f, hinauf * an.Irrt.Value, b.Gefroren * t.Max(Tempo), Math.Min(L.Ankunft, an.Umkehr)) ?? (an.Umkehr < L.Ankunft ? L.Frueheste : 0);
    }

    /// <summary>Reicht es auch für den Rückweg? Er schätzt wie alle am Gipfeltag, mit seiner Reserve, und der Irrtum gilt dann auch oben (K359).</summary>
    private void Rueckwegschaetzung(Gipfelangriff an, Expeditionsteilnehmer ich, double hinauf, double hinunter, Etappenblick b, bool luft)
    {
        an.EigenIrrt = P.Lager.Irrtum(ich.M.Koerper.Koennen(Faehigkeit.Ueberleben), _w.Uniform(-1, 1)); bool war = ich.M.Koerper.Flasche; ich.M.Koerper.Flasche = luft;
        an.Reicht = !(ich.M.Koerper.Energie < (Kosten(ich, hinauf, hinunter, b) + EigeneReserve(Jetzt(ich)) * Kosten(ich, 0, hinunter, b)) * an.EigenIrrt.Value); ich.M.Koerper.Flasche = war;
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

    /// <summary>Darf er heute allein dorthin? Allein geht nur, wer gesund ist, bei Sicht, auf einem bekannten Weg ohne Spalten oder mit Fixseilen (P309, FIX-15 F23). Keiner: er darf.</summary>
    public Alleingrund DarfAllein(int wer, Tagwerk was, int nach)
    {
        var x = Von(wer); bool spalten = false; for (int i = Math.Min(x.Wo, nach) + 1; i <= Math.Max(x.Wo, nach) && i <= Letztes; i++) spalten |= Berg.SpaltenOhneSeil(i, Heute);
        bool hinauf = nach > x.Wo; return Bewegung.Seilschaften.DarfLos(1, spalten, wegSuchen: was == Tagwerk.WegVorbereiten, bekannt: !hinauf || nach <= Letztes && Lager[nach].Steht, gesund: !hinauf || !ZuKrankFuerOben(wer), guteSicht: Berg.Wetter(Heute) != Welt.Phase.Sturm || !hinauf).Grund;
    }
    /// <summary>
    /// Kein Leiter schickt einen allein hinauf, der nicht allein darf, auch der im Rechner nicht: Er geht mit jemandem, der denselben Weg hat, oder bleibt heute. Die eigene Figur darf sich selbst trotzdem losschicken.
    /// Wer von Anfang an allein unterwegs ist, hat keinen Leiter, der ihn schickt, und niemanden, mit dem er gehen könnte. Sonst käme eine Alleinbegehung nie über das letzte Lager hinaus (STABIL).
    /// </summary>
    private void NiemandAllein(Dictionary<int, Tagesauftrag> heute)
    {
        if (Leute.Count(l => !l.Hochtraeger) == 1) return;
        foreach (var a in heute.Values.OrderBy(a => a.Wer).ToArray())
        {
            var jetzt = heute[a.Wer]; if (jetzt.Nach <= jetzt.Von || jetzt.Was is not (Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.ZumLager or Tagwerk.Runde or Tagwerk.SeilePruefen) || Von(a.Wer) is not { Da: true } x || x.M.Spieler && SelbstGewaehlt) continue;
            var andere = heute.Values.Where(b => b.Wer != jetzt.Wer && b.Von == jetzt.Von && b.Nach == jetzt.Nach && Von(b.Wer).Da).OrderBy(b => b.Wer).ToArray();
            if (andere.Any(b => (b.Was, b.Gruppe, b.Leicht) == (jetzt.Was, jetzt.Gruppe, jetzt.Leicht)) || DarfAllein(jetzt.Wer, jetzt.Was, jetzt.Nach) == Alleingrund.Keiner) continue;
            heute[a.Wer] = andere.Length > 0 ? jetzt with { Was = andere[0].Was, Gruppe = andere[0].Gruppe, Leicht = andere[0].Leicht } : jetzt with { Was = Tagwerk.Ruhen, Nach = jetzt.Von, Gruppe = 0 };
        }
    }

    private JsonObject? SpeichereFragen() => Spaet == Spaetregel.WieImmer && _seilfrage is null ? null : new JsonObject { ["spaet"] = (int)Spaet, ["seil"] = _seilfrage };
    private void LadeFragen(JsonObject? o) { if (o is null) return; Spaet = (Spaetregel)(o["spaet"]?.GetValue<int>() ?? 0); _seilfrage = o["seil"]?.GetValue<int>(); }
}
