using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Warum jemand heute das tut, was ansteht, oder warum heute nichts ansteht (SPIELTEST-1, Punkt 2).</summary>
public enum Tagesgrund : byte
{
    // Es ist etwas zu tun
    WegFehlt, LagerFehlt, Anpassen, WeiterHinauf, ZumGipfel, Gipfeltag, Geschafft, Zurueck, Seile, Krank, Erholen, EssenKnapp, NichtsMehrOben,
    // Heute nicht
    KeinerKann, Sturm, SchlechtesWetter, Gipfelwetter, Pause, ZuGefaehrlich, Muede, ErstAnsehen, NichtAngepasst, AndereArbeiten, Selbst, Abstieg, Ruhetag,
}
/// <param name="Lager">Um welches Lager es geht, eins mehr als das letzte ist der Gipfel.</param>
/// <param name="Material">Kilo Material, die dort noch fehlen.</param>
/// <param name="Essenstage">Für so viele Tage fehlt dort noch Essen, für alle zusammen.</param>
/// <param name="Mal">Wie viele Traglasten das noch sind, oder wie viele Tage Arbeit am Weg.</param>
/// <param name="Bis">Bis wann es ungefähr dauert, null, wenn man es nicht sagen kann.</param>
/// <param name="Braucht">So gut müsste jemand klettern.</param>
/// <param name="Kann">So gut klettert der Beste hier.</param>
/// <param name="Haken">Mit Haken ginge es.</param>
public sealed record Heuteblick(Tagesgrund Grund, int Lager = 0, double Material = 0, int Essenstage = 0, int Mal = 0, DateOnly? Bis = null, double Braucht = 0, double Kann = 0, bool Eis = false, bool Haken = false, double Stunden = 0);
/// <summary>Wie weit sie mit einem Teil des Ablaufs sind: Weg vorbereiten, Lager füllen, hinaufziehen, Gipfel.</summary>
/// <param name="Fertig">So viele Lager haben ihren Weg, oder so viel Prozent liegen oben.</param>
public readonly record struct Ablaufteil(bool Dran, bool Erledigt, int Fertig, int Von);

public sealed partial class Expedition
{
    /// <summary>Wollen sie alles frei klettern? Nein heißt, sie dürfen Haken nehmen, dann reicht zum Seilelegen, wer das kann (P126). Ohne Angabe zählt nur das freie Klettern, wie bei allen anderen Teams.</summary>
    public bool? Frei { get; set; }
    /// <summary>Was beim Klettern mit Haken zählt.</summary>
    public Bewegung.Hakenregeln? Hakenregeln { get; set; }
    /// <summary>Wie gut einer mit Haken klettert: 55 % Fels, 30 % Risikoeinschätzung, 15 % Ausdauer.</summary>
    private double MitHaken(Expeditionsteilnehmer t) { if (Hakenregeln is not { } h) return 0; return h.Fels * t.M.Koerper.Koennen(Faehigkeit.Fels) + h.Risiko * t.M.Koerper.Koennen(Faehigkeit.Risiko) + h.Ausdauer * t.M.Koerper.Koennen(Faehigkeit.Ausdauer); }
    private bool LegtMitHaken(Expeditionsteilnehmer t, Etappenblick b) => !b.Eis && b.Haken > 0 && MitHaken(t) >= b.Haken + 1 && t.M.Koerper.Koennen(Faehigkeit.Fels) >= b.Pendel;

    /// <summary>Der Grund für den Auftrag von heute, oder warum heute keiner da ist. Es rechnet nichts Neues, es sagt nur, was der Vorschlag weiß.</summary>
    public Heuteblick Warum(int wer, Tagesauftrag? auftrag)
    {
        var x = Von(wer); return auftrag is { } a && a.Was is not (Tagwerk.Ruhen or Tagwerk.Frei) ? Auftragsgrund(x, a) : Wartegrund(x);
    }
    private Heuteblick Auftragsgrund(Expeditionsteilnehmer x, Tagesauftrag a)
    {
        switch (a.Was)
        {
            case Tagwerk.WegVorbereiten: return Am(Tagesgrund.WegFehlt, a.Nach);
            case Tagwerk.LastenTragen: return Am(Tagesgrund.LagerFehlt, a.Nach);
            case Tagwerk.Runde: return new(Tagesgrund.Anpassen, a.Nach);
            case Tagwerk.Gipfelgang: { var b = Berg.Etappe(Letztes, Heute, MitFlasche(x)); return new(Tagesgrund.Gipfeltag, a.Nach, Stunden: (Angriff is { } angriff && angriff.Leute.Contains(x.Nummer) ? angriff.Leute.Select(Von).Where(y => y.Da && y.Wo == x.Wo) : new[] { x }).Max(y => Berg.Etappe(Letztes, Heute, MitFlasche(y)).Auf(Tempo(y)))); /* sie gehen zusammen, also so schnell wie der Langsamste (WM-FUNDE, S F43) */ }
            case Tagwerk.ZumLager: return Angriff?.Leute.Contains(x.Nummer) == true ? new(Tagesgrund.ZumGipfel, a.Nach) : NaechstesLager <= Letztes && a.Nach == NaechstesLager - 1 ? Am(Tagesgrund.WegFehlt, NaechstesLager) with { Grund = Tagesgrund.WeiterHinauf } : Am(Tagesgrund.LagerFehlt, Math.Min(Letztes, a.Nach + 1));
            case Tagwerk.Hinunter:
                if (ZiehtAb) return new(Tagesgrund.Abstieg); if (Angriff is { Zurueck: true } an && an.Leute.Contains(x.Nummer)) return new(an.Geschafft ? Tagesgrund.Geschafft : Tagesgrund.Zurueck);
                if (IstKrank(x) || Schwer(x) || x.BleibtUnten) return new(Tagesgrund.Krank); if (x.OhneEssen >= 1 || KnappHier(x.Wo)) return new(Tagesgrund.EssenKnapp, x.Wo);
                return new(NaechstesLager > Letztes && x.M.Koerper.Energie >= .85 * x.M.Koerper.Obergrenze ? Tagesgrund.NichtsMehrOben : Tagesgrund.Erholen);
            case Tagwerk.SeilePruefen: return new(Tagesgrund.Seile, a.Nach);
            default: return new(Tagesgrund.Selbst);
        }
    }
    /// <summary>Was bis zu diesem Lager noch fehlt.</summary>
    private Heuteblick Am(Tagesgrund g, int lager)
    {
        if (g == Tagesgrund.WegFehlt) { double tage = P.Aufbau.Wegtage(Berg.Etappe(lager - 1, Heute, false)) - Lager[lager].Weg; return new(g, lager, Mal: Math.Max(1, (int)Math.Ceiling(tage - .05))); }
        var f = Fehlt(lager); double je = Da.Where(t => t.Wo < lager).Select(t => P.Aufbau.Traegt(t.M.Koerper.Koennen(Faehigkeit.Kraft), (HoeheVon(lager) + HoeheVon(lager - 1)) / 2)).DefaultIfEmpty(10).Average(); double kg = Kg(f) + Kg(Lager[lager].Depot);
        return new(g, lager, f.MaterialKg, (int)Math.Ceiling(f.Rationen / Math.Max(1, Da.Count())), Math.Max(1, (int)Math.Ceiling(kg / Math.Max(1, je))));
    }
    /// <summary>Kommt niemand über das nächste Stück? Das Wetter und eine Pause helfen dann nicht.</summary>
    private Heuteblick? KeinerKannVorn() => KeinerKann(NaechstesLager);
    /// <summary>Das erste Stück der ganzen Route, über das niemand vom Team kommt, null, wenn es überall einen gibt (FIX-14, Punkt 4). Gefragt wird vor dem ersten Tag.</summary>
    public Heuteblick? NiemandKannVor() { for (int s = 1; s <= Letztes + 1; s++) if (KeinerKann(s) is { } b) return b; return null; }
    private Heuteblick? KeinerKann(int s)
    {
        if (!Da.Any()) return null; var b = Berg.Etappe(Math.Min(s, Letztes + 1) - 1, Heute, false); if (s > Letztes ? b.Schwerste < 3 || Da.Any(t => t.WarOben || Als(t, b).ZuSchwer <= P.Gipfel.HoechstensZuSchwer) : Da.Any(t => LegtSeile(t, s))) return null; if (s > Letztes) { s = Letztes + 1; return new(Tagesgrund.KeinerKann, s, Braucht: Math.Ceiling(b.Schwerste - P.Gipfel.HoechstensZuSchwer), Kann: Da.Max(t => t.M.Koerper.Koennen(b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels)), Eis: b.Eis, Haken: Frei != false && !b.Eis && Hakenregeln is not null && Da.Any(t => b.Haken - MitHaken(t) <= P.Gipfel.HoechstensZuSchwer)); }
        return new(Tagesgrund.KeinerKann, s, Braucht: b.Schwerste + 1, Kann: Da.Max(t => t.M.Koerper.Koennen(b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels)), Eis: b.Eis, Haken: Frei != false && Da.Any(t => LegtMitHaken(t, b)));
    }
    private Heuteblick Wartegrund(Expeditionsteilnehmer x)
    {
        if (ZiehtAb) return new(Tagesgrund.Abstieg); if (KeinerKannVorn() is { } keiner) return keiner; var vh = Berg.Vorhersage(Heute, 8, x.M.Koerper.Koennen(Faehigkeit.Risiko)); DateOnly? Ab(Func<Phase, bool> gut) { for (int i = 1; i < vh.Count; i++) if (gut(vh[i])) return Heute.AddDays(i); return null; }
        int s = NaechstesLager, ziel = Math.Min(Letztes, s); if (Berg.Wetter(Heute) == Phase.Sturm) return new(Tagesgrund.Sturm, x.Wo, Bis: Ab(p => p != Phase.Sturm));
        if (IstKrank(x) || Schwer(x) || x.BleibtUnten) return new(Tagesgrund.Krank);
        if (x.Wo > 0 && (x.WarOben || Angriff is { Zurueck: true } zu && zu.Leute.Contains(x.Nummer))) return new(x.WarOben ? Tagesgrund.Geschafft : Tagesgrund.Zurueck);          // wer auf dem Rückweg ist, liest nichts mehr vom Gipfelwetter (RED Prototyp 26)
        if (TagNr < _pauseBis) return new(_ungefaehrlich > 0 ? Tagesgrund.ZuGefaehrlich : Tagesgrund.Pause, Bis: Beginn.AddDays(_pauseBis)); if (GemeinsameRuhe()) { var (nach10, steil) = P.Aufbau.Gemeinsam(Jahr, Da.Count()); int n = 10 + nach10; return new(Tagesgrund.Pause, Bis: Heute.AddDays(Math.Max(1, nach10 > 0 && _arbeitstage % n >= 10 ? n - _arbeitstage % n : steil))); }
        if (SchautErst(Unten())) return new(Tagesgrund.ErstAnsehen, ziel);
        if (Angriff is null && s > Letztes && _ungefaehrlich > 0 && !x.WarOben && Bereit || Angriff is { Gefaehrlich: true, Zurueck: false } ga && ga.Leute.Contains(x.Nummer)) return new(Tagesgrund.ZuGefaehrlich); bool imTeam = Angriff is { Zurueck: false } an && an.Leute.Contains(x.Nummer); if (!KannArbeiten(x) || imTeam && !Ausgeruht(x)) return new(Tagesgrund.Muede, Bis: Heute.AddDays(Math.Max(1, x.Pause)));
        if (imTeam || s > Letztes && Bereit) return new(Tagesgrund.Gipfelwetter, Letztes + 1, Bis: Fenster(x, vh)); if (!WetterReicht(ziel)) return new(Tagesgrund.SchlechtesWetter, ziel, Bis: Ab(p => p == Phase.Gut));
        if (Vorschlag().Any(a => a.Wer != x.Nummer && a.Von != a.Nach)) return new(!Angepasst(x, ziel) ? Tagesgrund.NichtAngepasst : Tagesgrund.AndereArbeiten, ziel); if (!Angepasst(x, ziel)) return new(Tagesgrund.NichtAngepasst, ziel);
        return s > Letztes && !Bereit ? Am(Tagesgrund.Ruhetag, Enumerable.Range(1, Letztes).FirstOrDefault(i => Kg(Fehlt(i)) > .5, 1)) : new(Tagesgrund.Ruhetag);
    }

    /// <summary>An welchem Tag der Leiter nach der Vorhersage zum Gipfel losgehen würde, null, wenn noch keiner in Sicht ist.</summary>
    private DateOnly? Fenster(Expeditionsteilnehmer x, IReadOnlyList<Phase> vh)
    {
        var chef = Jetzt(Chef); int hin = Math.Max(0, GipfelWeg.Count(i => i > x.Wo) + (x.Wo > 0 ? 0 : 1) - 1); for (int i = 1; i < vh.Count; i++) if (L.Start(chef, Berg.Gipfelvorhersage(Heute, 8, hin + i, chef[Faehigkeit.Risiko]).Skip(i).ToArray(), hin, TageUebrig - i, hin + 3) == Gipfelstart.Los && vh[i] != Phase.Sturm) return Heute.AddDays(i); return null;
    }

    /// <summary>Der ganze Ablauf in vier Teilen und wo sie gerade stehen.</summary>
    public (Ablaufteil Weg, Ablaufteil Lager, Ablaufteil Hinauf, Ablaufteil Gipfel) Ablauf()
    {
        int s = NaechstesLager, fertig = Math.Min(s - 1, Fest); double soll = Plan.Bedarf.Sum(b => b.Kg), da = 0; for (int i = 1; i <= Letztes; i++) { var b = Plan.Bedarf[i - 1]; da += Math.Min(b.MaterialKg, Lager[i].MaterialKg) + Math.Min(b.Rationen, Lager[i].Rationen) * P.Lager.Regeln.RationKg + Math.Min(b.Flaschen, Lager[i].Flaschen) * FlascheKg; }
        bool weg = fertig >= Fest, voll = weg && Bereit || Angriff is not null || Gipfel.Count > 0, oben = Angriff is { Zurueck: false } a && a.Leute.Select(Von).Any(t => t.Da && t.Wo >= Letztes), zieht = Angriff is { Zurueck: false } && !oben;
        return (new(!weg, weg, fertig, Fest), new(!voll && fertig > 0, voll, soll <= 0 ? 100 : (int)Math.Min(voll ? 100 : 99, 100 * da / soll), 100), new(zieht, oben || Gipfel.Count > 0, 0, 0), new(oben, Gipfel.Count > 0, 0, 0));
    }
}
