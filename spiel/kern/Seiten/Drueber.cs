using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

// Was über einer anderen Seite liegt (Menü, Profil), dazu die Einstellungen.

/// <summary>Das Menü hinter dem Zeichen oben rechts (P325): Speichern, Laden, Einstellungen, Beenden.</summary>
public sealed class MenueSeite : WerteSeite
{
    private bool _gespeichert;

    public MenueSeite(Spielkern kern) : base(kern, Seitennamen.Menue, "Das Menü",
        new Angabe("von_selbst", Typ.Wahrheit, "ja, wenn das Spiel auf dieser Tour von selbst speichert, dann geht beides nicht von Hand (P22)"),
        new Angabe("kann_speichern", Typ.Wahrheit, "nein, wenn das Spiel nicht speichern kann"),
        new Angabe("kann_laden", Typ.Wahrheit, "ja, wenn es einen Spielstand gibt"),
        new Angabe("gespeichert", Typ.Wahrheit, "ja, direkt nach dem Speichern"),
        new Angabe("meldung", Typ.Text, "fertiger Text, wenn Speichern oder Laden nicht ging, sonst leer"))
    {
        Auswahl("speichern", "Save (Antwort werte, oder zeige mit einer Frage)", _ =>
        {
            string? frage = kern.SpeichereVonHand();
            _gespeichert = frage is null && !kern.SpeichertVonSelbst && kern.SpielstandProblem is null && kern.KannSpeichern;
            return frage;
        });
        Auswahl("laden", "Load (Antwort zeige mit der Seite des Spielstands, oder werte mit einer Meldung)", _ => kern.Lade() ? kern.Ablauf.Seite : null);
        Auswahl("ordner", "Den Ordner mit den Spielständen aufmachen (keine Antwort)", _ => { kern.ZeigeOrdner(); return Nichts; });
        Auswahl("einstellungen", "Settings (Antwort zeige)", _ => Seitennamen.Einstellungen);
        Auswahl("beenden", "Quit (keine Antwort, oder zeige mit einer Frage)", _ => kern.Beende() ? Nichts : Seitennamen.Rueckfrage);
        Auswahl("schliessen", "Das Kreuz (Antwort zeige mit der Seite darunter)", _ => kern.Ablauf.Seite);
    }

    protected override JsonObject Werte()
    {
        var w = new JsonObject
        {
            ["von_selbst"] = Kern.SpeichertVonSelbst,
            ["kann_speichern"] = Kern.KannSpeichern && !Kern.SpeichertVonSelbst,
            ["kann_laden"] = Kern.KannLaden && !Kern.SpeichertVonSelbst,
            ["gespeichert"] = _gespeichert,
            ["meldung"] = Kern.SpielstandProblem is TextRef p ? Kern.Texte.Hole(p) : "",
        };
        _gespeichert = false;
        return w;
    }
}

public sealed class ProfilSeite : WerteSeite
{
    public ProfilSeite(Spielkern kern) : base(kern, Seitennamen.Profil, "Eine Person ansehen",
        new Angabe("name", Typ.Text, "Vor- und Nachname"),
        new Angabe("wer", Typ.Text, "Alter und Ort"),
        new Angabe("angaben", Typ.Liste, "Talent, Schwerpunkt und Verschleiß, wenn er welchen hat, je name und wert"),
        new Angabe("gesicht", Typ.Objekt, "Kopf für den Zeichner"),
        new Angabe("werte", Typ.Liste, "die zehn Fähigkeiten, je name und wert"),
        new Angabe("gruppen", Typ.Liste, "Charakter und Körper, je name und eigenschaften (fertige Texte)"),
        new Angabe("kann_aendern", Typ.Wahrheit, "ja, solange die Tour nicht begonnen hat"))
    {
        Auswahl("aendern", "Edit, dieselben vier Schritte wie bei New climber (Antwort zeige)", _ =>
        {
            if (W.TourLaeuft) return kern.Ablauf.Seite;     // auf Tour ändert man niemanden mehr, und von dort käme man nicht zurück
            W.NeuBearbeiten();
            return Seitennamen.Heimat;
        });
        Auswahl("schliessen", "Das Kreuz (Antwort zeige mit der Seite darunter)", _ => kern.Ablauf.Seite);
    }
    protected override JsonObject Werte() => W.Profil();
}

/// <summary>Die Einstellungen (P330), nur drei: Sprache, Einheiten und Anzeige. Der Kern merkt sie sich und schickt nach dem Umschalten der Sprache die Texte neu.</summary>
public sealed class EinstellungenSeite : WerteSeite
{
    public EinstellungenSeite(Spielkern kern) : base(kern, Seitennamen.Einstellungen, "Was gerade eingestellt ist",
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText), new Angabe("meldung", Typ.Text, "Satz, wenn sich die Einstellungen nicht speichern ließen, sonst leer"))
    {
        MitMenue();
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile, sprache, einheiten oder anzeige (Antwort texte und werte)", _ => null, SeitenHilfe.ZeileAendern);   // Arbeit in BeiAuswahl
        Auswahl("zurueck", "Back (Antwort zeige mit der Seite davor)", _ => kern.Ablauf.VorDenEinstellungen);
    }

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        if (art == "zeile_aendern") { Wechsle(Text(daten, "zeile"), Zahl(daten, "richtung")); art = "start_fragen"; }   // die Texte kommen in der neuen Sprache
        base.BeiAuswahl(art, daten, bruecke);
    }

    private void Wechsle(string zeile, int richtung)
    {
        var e = Kern.Einstellungen;
        switch (zeile)
        {
            case "sprache": e.Sprache = Naechster(Texte.Sprachen, e.Sprache, richtung); Kern.Texte.WaehleSprache(e.Sprache); break;
            case "einheiten": e.Einheiten = Naechster(Einstellungen.AlleEinheiten, e.Einheiten, richtung); break;
            case "anzeige": e.Anzeige = Naechster(Einstellungen.AlleAnzeigen, e.Anzeige, richtung); Kern.AnzeigeGewechselt(); break;
            default: return;
        }
        _gespeichert = e.Speichere();
    }

    /// <summary>Ging das Speichern zuletzt? Sonst gelten sie nur, bis das Spiel zugeht, und das steht da (FIX-13, Fund 132).</summary>
    private bool _gespeichert = true;

    private static string Naechster(IReadOnlyList<string> alle, string jetzt, int richtung)
    {
        int i = Math.Max(0, alle.ToList().IndexOf(jetzt));
        return alle[((i + Math.Sign(richtung)) % alle.Count + alle.Count) % alle.Count];
    }

    protected override JsonObject Werte()
    {
        var e = Kern.Einstellungen;
        JsonObject Zeile(string id, string name, string wert) => new() { ["id"] = id, ["name"] = Kern.Texte.Hole(name), ["wert"] = Kern.Texte.Hole(wert), ["frei"] = true };
        return new JsonObject
        {
            ["zeilen"] = new JsonArray(
                Zeile("sprache", "einstellungen.sprache", e.Sprache == "de" ? "einstellungen.name_de" : "einstellungen.name_en"),
                Zeile("einheiten", "einstellungen.einheiten", e.Einheiten == Einstellungen.EinheitenFuss ? "einstellungen.fuss" : "einstellungen.meter"),
                Zeile("anzeige", "einstellungen.anzeige", e.Anzeige == Einstellungen.AnzeigeFenster ? "einstellungen.fenster" : "einstellungen.vollbild")),
            ["meldung"] = _gespeichert ? "" : Kern.Texte.Hole("einstellungen.nicht_gespeichert"),
        };
    }
}
