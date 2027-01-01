using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Spiel;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern für die Seiten der Oberfläche hält: ihre Werte, welche gerade gezeigt wird, dazu Speichern, Laden und Beenden aus dem Menü.</summary>
public sealed partial class Spielkern
{
    /// <summary>Woher die Seiten ihre Werte haben.</summary>
    public ISeitenwerte Werte => _werte ??= new Spielwerte(this);
    private ISeitenwerte? _werte;
    public Formate Formate { get; private set; } = null!;
    public Ablauf Ablauf { get; } = new();
    /// <summary>Was hinter der 3D-Ansicht steht (S6.3).</summary>
    public Bergansicht Ansicht => _ansicht ??= new Bergansicht(this);
    private Bergansicht? _ansicht;
    public Kopfspeicher Koepfe { get; private set; } = Kopfspeicher.Lade(null);

    internal LehreSeite? Lehrseite { get; private set; }
    private void BaueSeiten()
    {
        Formate = new Formate(this);
        foreach (var seite in Seitenliste.Alle(this)) { Bruecke.Registriere(seite); if (seite is LehreSeite l) Lehrseite = l; }
    }

    private void StarteSeiten()
    {
        // Was hier noch fehlt, hat kein Leser gemeldet. Das Spiel geht trotzdem auf und sagt es (FIX-13, Funde 20 und 131)
        try { Werte.Bereite(); } catch (Exception e) when (e is not OutOfMemoryException) { Bericht.Fehler("daten", "laden.start_fehler", ("grund", e.Message)); Werte.NichtBereit(); }
        Koepfe = Kopfspeicher.Lade(_einstellungenOrdner);
        Standkennung = Spielstaende.FirstOrDefault()?.Kennung ?? SpielstandDatei.Erste;      // der zuletzt gespeicherte, den nimmt auch das Laden zuerst
    }

    // ---- Speichern, Laden, Beenden (Menü, P325) ---------------------------------------------------------------------------

    /// <summary>Die Datei des laufenden Spielstands. Ohne Ordner (Tests) gibt es keine.</summary>
    public string? SpielstandPfad => Standpfad;
    public bool KannSpeichern => SpielstandPfad is not null;
    public bool KannLaden => Spielstaende.Count > 0;
    /// <summary>Warum Speichern oder Laden zuletzt nicht ging, sonst nichts.</summary>
    public TextRef? SpielstandProblem { get; private set; }

    /// <summary>Das Spiel soll sich schließen, gespeichert ist schon oder der Spieler wollte es nicht.</summary>
    public event Action? BeendenGewuenscht;
    /// <summary>In den Einstellungen wurde zwischen Vollbild und Fenster gewechselt.</summary>
    public event Action? AnzeigeGeaendert;
    internal void AnzeigeGewechselt() => AnzeigeGeaendert?.Invoke();

    private void SpeichereSeiten(JsonObject stand)
    {
        stand["seite"] = SeiteNachDemLaden(Ablauf.OhneEinstellungen);        // so, wie es nach dem Laden weitergeht
        if (Ablauf.Offen is not null) stand["ueber"] = Ablauf.Offen;
        stand["werte"] = Werte.Stand();
    }

    private void LadeSeiten(JsonObject stand)
    {
        if (stand["werte"] is JsonNode w) Werte.Uebernehme(w.AsObject());
        else Werte.NeueTour();      // ältere Spielstände haben noch keine, dann ist auch keine Tour begonnen
        // Eine offene Frage steht nach dem Laden wieder da, sonst käme man um die Antwort herum
        string seite = SeiteNachDemLaden(stand["seite"]?.GetValue<string>() ?? ""); if (seite == Seitennamen.Bericht && Werte.InKindheit) seite = Werte.NachBericht();
        Ablauf.Geladen(seite, stand["ueber"]?.GetValue<string>() is { } ueber && FensterPasst(ueber, seite) ? ueber : null);
    }

    /// <summary>Geht dieses Fenster nach dem Laden wieder auf? Auch vor der Tour kann eine Frage offen sein (FIX-13, Fund 114).</summary>
    private bool FensterPasst(string ueber, string seite) => Seitennamen.Ueber.Contains(ueber) && ueber switch
    {
        Seitennamen.Frage => Werte.TourLaeuft || Werte.FrageOffen, Seitennamen.Gegend => seite == Seitennamen.Ziel, Seitennamen.Profil => Werte.TourLaeuft || seite == Seitennamen.Team,
        Seitennamen.Morgen or Seitennamen.Rollen or Seitennamen.Blatt => Werte.TourLaeuft, _ => false,
    } && Bruecke.Seiten.OfType<WerteSeite>().FirstOrDefault(x => x.Name == ueber)?.Zeigbar() == true;

    /// <summary>Läuft eine Tour, geht es immer in der Tour weiter (P325). Ältere Spielstände nennen manchmal eine Seite, von der kein Weg dorthin führt.</summary>
    private string SeiteNachDemLaden(string gespeichert)
    {
        if (Karrierewelt is not null && !Werte.TourLaeuft) return Werte.KarriereNachLaden(gespeichert);
        if (Werte.InKindheit && !Werte.TourLaeuft && Kindheit is not null) return Werte.KinderNachLaden(gespeichert);
        if (Werte.TourLaeuft) return Seitennamen.AufTour.Contains(gespeichert) || gespeichert == Seitennamen.Packliste || gespeichert == Seitennamen.Route && Werte.KannWechseln && Werte.Berg3D is not null || gespeichert == Seitennamen.Team && Werte.Umbesetzt ? gespeichert : Werte.TourSeite;
        bool vorDerTour = Bruecke.Seiten.OfType<WerteSeite>().Any(x => x.Name == gespeichert) && !Seitennamen.Ueber.Contains(gespeichert) && !Seitennamen.AufTour.Contains(gespeichert);
        return vorDerTour && gespeichert != Seitennamen.Einstellungen ? gespeichert : Seitennamen.Start;
    }

    /// <summary>Speichert den ganzen Stand. Köpfe kommen nur mit, wenn man selbst speichert oder aufhört, sie lassen sich immer neu zeichnen.</summary>
    public bool Speichere(bool mitKoepfen = true)
    {
        SpielstandProblem = null;
        if (SpielstandPfad is null) return false;
        try { var s = Speicherstand(); SpielstandDatei.Speichern(_einstellungenOrdner!, Standkennung, Standtitel(s), s); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            SpielstandProblem = TextRef.Von("spielstand.nicht_geschrieben", ("grund", e.Message));
            return false;
        }
        if (mitKoepfen) Koepfe.Speichere();
        _ungespeichert = _gemeldet = false;
        return true;
    }

    public bool Lade()
    {
        SpielstandProblem = null;
        if (SpielstandPfad is null || SpeichertVonSelbst) return false;     // mit endgültigem Tod gibt es kein freies Laden (P22)
        try { Uebernehme(SpielstandDatei.Laden(SpielstandPfad).Spielstand); }
        catch (SpielstandException e) { SpielstandProblem = e.Text; return false; }
        _tourLief = Werte.TourLaeuft;
        _ungespeichert = _gemeldet = false;
        return true;
    }

    // ---- Zwei Modi (P22, P325) -------------------------------------------------------------------------------------------------

    /// <summary>Ja, solange eine Tour mit endgültigem Tod läuft. Dann speichert das Spiel selbst, und von Hand geht weder Speichern noch Laden.</summary>
    public bool SpeichertVonSelbst => Werte.TourLaeuft && Karrierewelt is null ? Werte.EndgueltigerTod : KarriereEndgueltig;
    /// <summary>Ist in der laufenden Karriere der Tod endgültig? Das gilt auch am Berg.</summary>
    private bool KarriereEndgueltig => Karrierewelt?.Seiten is Seiten.Karriere.Seitenthema { Endgueltig: true };

    private bool _tourLief, _ungespeichert, _gemeldet;

    /// <summary>
    /// Nach jeder Entscheidung und nach jedem Tag aufrufen, auch nach der, mit der die Tour endet. Mit endgültigem Tod wird dann gespeichert, sonst nur gemerkt,
    /// dass es etwas zu speichern gibt. Die Seiten rufen das selbst auf (<see cref="WerteSeite.Entscheidung"/>). Was am Berg ohne Klick entschieden wird (S4a, S5.1), ruft es hier.
    /// </summary>
    /// <returns>Nein, wenn das Speichern nicht ging. Der Spieler hat dann schon eine Meldung bekommen, aber nur einmal, bis es wieder geht.</returns>
    public bool NachEntscheidung()
    {
        if (_imKlick) { _nachDemKlick = true; return true; }
        bool laeuft = Werte.TourLaeuft || Karrierewelt is not null, geendet = _tourLief && !laeuft;
        _tourLief = laeuft;
        if (_beendet || !laeuft && !geendet) return true;
        _ungespeichert = true;
        if (!(Karrierewelt is null ? Werte.EndgueltigerTod : KarriereEndgueltig) || !KannSpeichern) return true;
        if (Speichere(mitKoepfen: false)) return true;
        if (!_gemeldet) ZeigeRueckfrage(new Rueckfrage(Rueckfragenart.NichtGespeichert));
        _gemeldet = true;
        return false;
    }

    private bool _imKlick, _nachDemKlick;
    /// <summary>Solange ein Klick noch rechnet, wird nicht gespeichert, sonst stünde ein halber Schritt in der Datei. Danach fragt die Seite mit <see cref="NachDemKlick"/>.</summary>
    internal T InEinemZug<T>(Func<T> klick) { _imKlick = true; _nachDemKlick = false; try { return klick(); } finally { _imKlick = false; } }
    /// <summary>Hat während des Klicks jemand speichern wollen?</summary>
    internal bool NachDemKlick { get { bool x = _nachDemKlick; _nachDemKlick = false; return x; } }

    /// <summary>Die Tour beginnt. Gibt die erste Seite.</summary>
    internal string GeheLos() { _tourLief = true; string seite = Werte.TourStarten(); _tourLief = Werte.TourLaeuft; return seite; }

    /// <summary>Speichern im Menü. Mit endgültigem Tod gibt es das nicht.</summary>
    internal void SpeichereVonHand() { if (!SpeichertVonSelbst) Speichere(); }

    /// <summary>
    /// Load: Bei einem einzigen Spielstand lädt er gleich, sonst kommt die Liste. Gibt die Seite, die dann zu sehen ist, oder nichts, wenn es nicht ging (FIX-13, Fund 88).
    /// </summary>
    internal string? LadeVonHand() => Spielstaende is { Count: 1 } l && !(l[0].Kennung == Standkennung && SpeichertVonSelbst) ? LadeVonHand(l[0].Kennung) : Spielstaende.Count > 0 ? Seitennamen.Staende : null;
    /// <summary>Einen bestimmten laden. Ist es der laufende und nicht alles gespeichert, fragt das Spiel vorher.</summary>
    internal string? LadeVonHand(string kennung, bool gefragt = false)
    {
        if (!gefragt && _ungespeichert && kennung == Standkennung && !SpeichertVonSelbst) { _zuLaden = kennung; return Frage(new Rueckfrage(Rueckfragenart.LadenVerwirft)); }
        return LadeStand(kennung) ? Ablauf.Seite : null;
    }
    private string _zuLaden = "";

    // ---- Beenden ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Beenden aus dem Menü. Mit endgültigem Tod wird vorher gespeichert, sonst fragt das Spiel, wenn es etwas Ungespeichertes gibt. Geht das Speichern nicht, sagt es das und fragt.
    /// </summary>
    /// <param name="sofort">Ohne Frage, wenn Windows herunterfährt. Dann wird nur mit endgültigem Tod gespeichert.</param>
    /// <returns>Ja, wenn das Spiel jetzt zugeht. Bei nein steht die Frage in <see cref="Rueckfrage"/>.</returns>
    public bool Beende(bool sofort = false)
    {
        if (_beendet) return true;
        if ((Werte.TourLaeuft || Karrierewelt is not null) && KannSpeichern && !sofort)
        {
            if (SpeichertVonSelbst && !Speichere()) { Frage(new Rueckfrage(Rueckfragenart.BeendenOhneSpeichern)); return false; }
            if (!SpeichertVonSelbst && _ungespeichert) { Frage(new Rueckfrage(Rueckfragenart.Beenden)); return false; }
        }
        else if (SpeichertVonSelbst) Speichere();
        Schliesse();
        return true;
    }
    private bool _beendet;

    private void Schliesse()
    {
        _beendet = true;
        Koepfe.Speichere();
        BeendenGewuenscht?.Invoke();
    }

    /// <summary>
    /// Das Kreuz am Fenster. Bei nein bleibt es offen, und die Oberfläche zeigt eine Frage. Kommt das Kreuz noch einmal, ohne dass die Oberfläche die Frage gezeigt hat,
    /// ist sie wohl abgestürzt, dann geht das Fenster zu.
    /// </summary>
    public bool FensterSchliesst(bool sofort = false)
    {
        bool niemandZeigtSie = Rueckfrage is { Gesehen: false };
        if (Beende(sofort || niemandZeigtSie)) return true;
        ZeigeRueckfrage(Rueckfrage!);
        return false;
    }

    // ---- Fragen des Spiels selbst ------------------------------------------------------------------------------------------------

    /// <summary>Die offene Frage, sonst nichts.</summary>
    public Rueckfrage? Rueckfrage { get; private set; }

    private string Frage(Rueckfrage f) { Rueckfrage = f; return Seitennamen.Rueckfrage; }

    private void ZeigeRueckfrage(Rueckfrage f)
    {
        Frage(f);
        Bruecke.Senden(Ablauf.Seite, "zeige", new JsonObject { ["seite"] = Seitennamen.Rueckfrage, ["ueber"] = true });
    }

    /// <summary>Antwort des Spielers. Gibt die Seite, die danach zu sehen ist, oder nichts, wenn sich das Spiel schließt.</summary>
    internal string BeantworteRueckfrage(Rueckfragenantwort antwort)
    {
        var f = Rueckfrage;
        Rueckfrage = null;
        string zurueck = Ablauf.Offen ?? Ablauf.Seite;
        if (f is null || !f.Antworten.Contains(antwort)) return zurueck;
        switch (antwort)
        {
            case Rueckfragenantwort.SpeichernUndBeenden:
                if (!Speichere()) return Frage(new Rueckfrage(Rueckfragenart.BeendenOhneSpeichern));
                Schliesse();
                return "";
            case Rueckfragenantwort.OhneSpeichernBeenden:
                Schliesse();
                return "";
            case Rueckfragenantwort.NochEinmal:
                return Speichere() ? zurueck : Frage(new Rueckfrage(Rueckfragenart.NichtGespeichert));
            case Rueckfragenantwort.Ersetzen: return LadeVonHand(_zuLaden, gefragt: true) ?? (Spielstaende.Count > 1 ? Seitennamen.Staende : Seitennamen.Menue);
            default: return zurueck;
        }
    }
}
