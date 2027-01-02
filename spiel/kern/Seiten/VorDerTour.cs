using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

// Die Seiten vor der Tour (S6.1, P323, P325). Sie rechnen nichts, sie reichen Auswahlen weiter und schicken fertige Werte.

public sealed class StartSeite : WerteSeite
{
    public StartSeite(Spielkern kern) : base(kern, Seitennamen.Start, "Was auf der Startseite steht",
        new Angabe("kann_laden", Typ.Wahrheit, "ja, wenn es einen Spielstand gibt"),
        new Angabe("karriere", Typ.Wahrheit, "ja, wenn New career im Menü steht. Bis der World Mode fertig ist, nur mit MM_KARRIERE=1 (vom Auftraggeber am 26.12.2026)"),
        new Angabe("daten_ok", Typ.Wahrheit, "nein, wenn beim Start eine Datei fehlte oder kaputt war, ohne die man nicht spielen kann"),
        new Angabe("meldungen", Typ.Liste, "fertige Texte zu Problemen beim Start oder beim Laden, sonst leer"))
    {
        Auswahl("neue_tour", "Single climb (Antwort zeige)", _ => { if (!kern.Werte.Bereit || !kern.NeuesSpiel()) return null; kern.Werte.NeueTour(); return Seitennamen.Ziel; });
        Auswahl("karriere", "New career (Antwort zeige)", _ => kern.Werte.Bereit ? Seitennamen.Karriere : null);
        Auswahl("kindheit", "Childhood, mit vier Jahren anfangen, auch ohne World Mode (Antwort zeige)", _ => kern.Werte.Bereit && kern.NeuesSpiel() ? kern.Werte.KindheitVomStart() : null);
        Auswahl("laden", "Load (Antwort zeige mit der Seite des Spielstands oder der Liste, oder werte mit einer Meldung)", _ => kern.LadeVonHand());
        Auswahl("einstellungen", "Settings (Antwort zeige)", _ => Seitennamen.Einstellungen);
        Auswahl("beenden", "Quit, das Fenster schließt sich (keine Antwort)", _ => kern.Beende() ? Nichts : Seitennamen.Rueckfrage);
    }

    protected override JsonObject Werte()
    {
        var meldungen = new JsonArray();
        foreach (var m in Kern.Bericht.Meldungen.Where(m => m.Schwere != Schwere.Hinweis))
            meldungen.Add(Kern.Texte.Hole("meldung.fehler", ("datei", m.Datei), ("text", Kern.Texte.Hole(m.Text))));
        if (Kern.SpielstandProblem is not null) meldungen.Add(Kern.SpielstandMeldung);
        return new JsonObject { ["kann_laden"] = Kern.KannLaden, ["karriere"] = Spiel.Spielwerte.WeltOffen, ["daten_ok"] = Kern.Bericht.Ok, ["meldungen"] = meldungen };
    }
}

public sealed class ZielSeite : WerteSeite
{
    public ZielSeite(Spielkern kern) : base(kern, Seitennamen.Ziel, "Single climb, Ort und Zeit",
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText),
        new Angabe("titel", Typ.Text, "Berg und Route"),
        new Angabe("zeit", Typ.Text, "Monat und Jahr"),
        new Angabe("bild", Typ.Text, "Datei des Fotos in bild/, leer wenn es keins gibt"),
        new Angabe("profil", Typ.Liste, "Umriss der Route von der Seite für Berge ohne Foto, Punkte mit x und y von 0 bis 1"),
        new Angabe("karte", Typ.Wahrheit, "ja, wenn es den Berg in 3D gibt"),
        new Angabe("abenteuer", Typ.Wahrheit, "ja, wenn ein Abenteuer ohne Klettern gewählt ist"),
        new Angabe("relief", Typ.Objekt, SeitenHilfe.ReliefText),
        new Angabe("hinweis", Typ.Text, "was frei klettern auf einer Route mit Pendeln heißt, sonst leer"))
    {
        MitMenue();
        Auswahl("in_3d", "See it in 3D (Antwort zeige)", _ => W.IstAbenteuer ? null : kern.Ansicht.Beginne(kern.Werte.GeplanteRoute));
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { W.ZielAendern(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr) W.ZielAendern(Text(d, "zeile"), SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
        Auswahl("gegend", "Klick auf den Namen der Gegend, öffnet die Liste aller Gegenden (Antwort zeige)", _ => Seitennamen.Gegend);
        Auswahl("wuerfeln", "Random climb (Antwort werte)", _ => { W.ZielWuerfeln(); return null; });
        Auswahl("zurueck", "Back (Antwort zeige)", _ => W.KinderSeite(Seitennamen.Ziel, false) ?? Seitennamen.Start);
        Auswahl("weiter", "Next (Antwort zeige)", _ => { if (W.KinderSeite(Seitennamen.Ziel, true) is { } k) return k; W.TeamZurRoute(); return Seitennamen.Team; });
    }

    protected override JsonObject Werte() { var o = W.Ziel(); o["hinweis"] ??= ""; return o; }

    /// <summary>Will man eine Route mit Pendeln frei klettern, sieht der Kern in der Karte nach, ob es außen herum geht, und schickt die Seite dann noch einmal. Der Klick selbst wartet nicht darauf.</summary>
    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke) { base.BeiAuswahl(art, daten, bruecke); if (art is "zeile_aendern" or "zeile_waehlen" or "start_fragen" or "wuerfeln" && Kern.Ablauf.Seite == Name && W.PruefeFrei()) bruecke.Senden(Name, "werte", Werte()); }
}

public sealed class GegendSeite : WerteSeite
{
    public GegendSeite(Spielkern kern) : base(kern, Seitennamen.Gegend, "Alle Gegenden zur Auswahl, ein Blatt über Ort und Zeit. Das Suchfeld filtert nur die Anzeige",
        new Angabe("titel", Typ.Text, "Überschrift"),
        new Angabe("suche", Typ.Text, "Hinweis im Suchfeld"),
        new Angabe("gewaehlt", Typ.Text, "id der Gegend, die gerade gewählt ist"),
        new Angabe("region", Typ.Text, "Teil der Welt, der zuerst offen ist"),
        new Angabe("regionen", Typ.Liste, "Teile der Welt, je id und name"),
        new Angabe("gegenden", Typ.Liste, "je Gegend id, name, region, ab (leer, sonst fertiger Text, ab wann man dort eine Route kennt, bei Abenteuern dazu die Länge) und berge (id und name)"))
    {
        Auswahl("nehmen", "Eine Gegend oder ein Berg darin (Antwort zeige)", d => { W.GegendNehmen(Text(d, "gegend"), Text(d, "berg")); return Seitennamen.Ziel; }, new Angabe("gegend", Typ.Text, "id der Gegend"), new Angabe("berg", Typ.Text, "id des Bergs, leer für den ersten der Gegend"));
        Auswahl("schliessen", "Das Kreuz (Antwort zeige)", _ => Seitennamen.Ziel);
    }

    protected override JsonObject Werte() => W.Gegend();
}

public sealed class TeamSeite : WerteSeite
{
    public TeamSeite(Spielkern kern) : base(kern, Seitennamen.Team, "Wer mitgeht, dazu weitere Teams (P328)",
        new Angabe("teams", Typ.Liste, "Namen aller Teams, das eigene zuerst, leer solange es nur das eigene gibt"),
        new Angabe("gezeigt", Typ.Zahl, "Nummer des gezeigten Teams, 0 ist das eigene"),
        new Angabe("ziel", Typ.Liste, "Nur bei weiteren Teams, wohin sie gehen. " + SeitenHilfe.ZeilenText),
        new Angabe("leute", Typ.Liste, "je Person nr, name, wer (Alter und Ort), woher (selbst erstellt, Vorlage oder gewürfelt), ich (ja oder nein), leitet und kann_leiten (ja oder nein, nur bei Expeditionen), werte (Liste aus name und wert) und gesicht"),
        new Angabe("abenteuer", Typ.Wahrheit, "ja vor einem Abenteuer, dann gibt es keine weiteren Teams"),
        new Angabe("vorlage", Typ.Text, "Name der gewählten Vorlage"),
        new Angabe("stufenwahl", Typ.Text, "Beschriftung des Knopfs, ob Random zur Route passt oder die Stufe fest nimmt"),
        new Angabe("kann_weiter", Typ.Wahrheit, "nein, solange einem Team Leute fehlen"),
        new Angabe("grund", Typ.Text, "warum es nicht weitergeht, sonst leer"))
    {
        MitMenue();
        var nr = new Angabe("nr", Typ.Zahl, "Nummer der Person");
        Auswahl("team_zeigen", "Ein anderes Team ansehen (Antwort werte)", d => { W.TeamZeigen(Zahl(d, "team")); return null; }, new Angabe("team", Typ.Zahl, "Nummer des Teams"));
        Auswahl("team_dazu", "Another team (Antwort werte)", _ => { W.TeamDazu(); return null; });
        Auswahl("team_weg", "Das gezeigte weitere Team wieder löschen (Antwort werte)", _ => { W.TeamWeg(); return null; });
        Auswahl("team_wuerfeln", "Random team (Antwort werte)", _ => { W.TeamWuerfeln(); return null; });
        Auswahl("zeile_aendern", "Ein Pfeil beim Ziel eines weiteren Teams (Antwort werte)", d => { W.TeamZielAendern(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr) W.TeamZielAendern(Text(d, "zeile"), SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
        Auswahl("vorlage_aendern", "Ein Pfeil bei der Vorlage (Antwort werte)", d => { W.VorlageAendern(Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern[1]);
        Auswahl("stufe_fest", "Stufe beim Würfeln: passend zur Route oder fest (Antwort werte)", _ => { W.StufeUmschalten(); return null; });
        Auswahl("aus_vorlage", "Die gewählte Vorlage kommt ins Team (Antwort werte)", _ => { W.AusVorlage(); return null; });
        Auswahl("gewuerfelt", "Random, jemand Gewürfeltes kommt ins Team (Antwort werte)", _ => { W.GewuerfeltDazu(); return null; });
        Auswahl("neu", "Create new (Antwort zeige)", _ => { W.NeuBeginnen(); return Seitennamen.Heimat; });
        Auswahl("weg", "Remove (Antwort werte)", d => { W.PersonWeg(Zahl(d, "nr")); return null; }, nr);
        Auswahl("profil", "Profile (Antwort zeige)", d => { W.ProfilWaehlen(Zahl(d, "nr")); return Seitennamen.Profil; }, nr);
        Auswahl("leiter", "Diese Person leitet die Expedition (Antwort werte)", d => { W.LeiterWaehlen(Zahl(d, "nr")); return null; }, nr);
        Auswahl("zurueck", "Back (Antwort zeige)", _ => W.Umbesetzt ? W.UmbesetzenAbbrechen() : Seitennamen.Ziel);
        Auswahl("weiter", "Next (Antwort zeige)", _ => W.Umbesetzt ? W.UmbesetztWeiter() : W.IstAbenteuer ? Seitennamen.Proviant : W.OhneRoute && !W.TourLaeuft ? kern.GeheLos() : Seitennamen.Packliste);
    }

    protected override JsonObject Werte() => W.Team();

    /// <summary>Während man sein Team ansieht, betritt der Kern schon die Gegend. Danach gehen gewürfelte Leute, Packliste und Losgehen sofort.</summary>
    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke) { base.BeiAuswahl(art, daten, bruecke); if (art == "start_fragen") W.Vorbereiten(); }
}

/// <summary>Was die vier Schritte von New climber gemeinsam haben: links das Bild mit Name, unten Zufall, Zurück und Weiter.</summary>
public abstract class NeuSeite : WerteSeite
{
    protected NeuSeite(Spielkern kern, string name, string text, string zurueck, string weiter, Action<ISeitenwerte> wuerfeln, params Angabe[] mehr) : base(kern, name, text,
        new Angabe[]
        {
            new("name", Typ.Text, "Vor- und Nachname"),
            new("wer", Typ.Text, "Alter und Ort"),
            new("gesicht", Typ.Objekt, "Kopf für den Zeichner, mit schluessel, angaben, ton und farbe"),
            new("kann_weiter", Typ.Wahrheit, "nein, solange auf dieser Seite etwas nicht passt"),
            new("grund", Typ.Text, "warum es nicht weitergeht, sonst leer"),
        }.Concat(mehr).ToArray())
    {
        MitMenue();
        Auswahl("wuerfeln", "Der Knopf mit dem Würfel (Antwort werte)", _ => { wuerfeln(W); return null; });
        Auswahl("zurueck", "Back (Antwort zeige)", _ => zurueck == Seitennamen.Team ? W.NeuAbbrechen() : zurueck);
        Auswahl("weiter", weiter == Seitennamen.Team ? "Done (Antwort zeige)" : "Next (Antwort zeige)", _ => { if (!Werte()["kann_weiter"]!.GetValue<bool>()) return null; if (weiter == Seitennamen.Team) return W.NachNeu(); return weiter; });
    }

    protected void MitZeilen(Action<ISeitenwerte, string, int> aendern)
    {
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { aendern(W, Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr) aendern(W, Text(d, "zeile"), SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
    }
}

public sealed class HeimatSeite : NeuSeite
{
    public HeimatSeite(Spielkern kern) : base(kern, Seitennamen.Heimat, "New climber, Schritt 1, Name, Geschlecht, Heimat und Alter (P311)", Seitennamen.Team, Seitennamen.Aussehen, w => w.HeimatWuerfeln(),
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText),
        new Angabe("frau", Typ.Wahrheit, "ja für eine Frau"),
        new Angabe("fest", Typ.Wahrheit, "ja, wenn man hier nicht zwischen Mann und Frau wählt, in der Kindheit ist es immer ein Junge (P199)"),
        new Angabe("vorname", Typ.Text, "Vorname"),
        new Angabe("nachname", Typ.Text, "Nachname"))
    {
        MitZeilen((w, z, r) => w.HeimatAendern(z, r));
        Auswahl("geschlecht", "Mann oder Frau (Antwort werte)", d => { W.GeschlechtWaehlen(d["frau"]!.GetValue<bool>()); return null; }, new Angabe("frau", Typ.Wahrheit, "ja für eine Frau"));
        Auswahl("name_schreiben", "Ein Name wurde geschrieben (Antwort werte)", d => { W.NameSchreiben(Text(d, "vorname"), Text(d, "nachname")); return null; },
            new Angabe("vorname", Typ.Text, "Vorname"), new Angabe("nachname", Typ.Text, "Nachname"));
        Auswahl("name_wuerfeln", "Der Würfel neben dem Namen (Antwort werte)", _ => { W.NameWuerfeln(); return null; });
    }
    protected override JsonObject Werte() => W.Heimat();
}

public sealed class AussehenSeite : NeuSeite
{
    public AussehenSeite(Spielkern kern) : base(kern, Seitennamen.Aussehen, "New climber, Schritt 2, Aussehen (P311)", Seitennamen.Heimat, Seitennamen.Talent, w => w.AussehenWuerfeln(),
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText))
    {
        MitZeilen((w, z, r) => w.AussehenAendern(z, r));
    }
    protected override JsonObject Werte() => W.Aussehen();
}

public sealed class TalentSeite : NeuSeite
{
    public TalentSeite(Spielkern kern) : base(kern, Seitennamen.Talent, "New climber, Schritt 3, Talent und Können (P186)", Seitennamen.Aussehen, Seitennamen.Charakter, w => w.TalentWuerfeln(),
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText),
        new Angabe("faehigkeiten", Typ.Liste, "die zehn Fähigkeiten, je id, name, wert (text, so wie ihn das Alter zulässt), mehr und weniger (ja, wenn der Knopf geht)"),
        new Angabe("uebrig", Typ.Text, "fertiger Text, wie viele Punkte noch frei sind"),
        new Angabe("hinweis", Typ.Text, "warum Talentstufen fehlen und ob man im Staatskader startet, sonst leer"),
        new Angabe("erklaerung", Typ.Text, "was Talent, Schwerpunkt und Punkte bedeuten"))
    {
        MitZeilen((w, z, r) => w.TalentAendern(z, r));
        Auswahl("faehigkeit_aendern", "Plus oder Minus an einer Fähigkeit (Antwort werte)", d => { W.FaehigkeitAendern(Text(d, "id"), Zahl(d, "richtung")); return null; },
            new Angabe("id", Typ.Text, "id der Fähigkeit"), SeitenHilfe.ZeileAendern[1]);
    }
    protected override JsonObject Werte() => W.Talent();
}

public sealed class CharakterSeite : NeuSeite
{
    public CharakterSeite(Spielkern kern) : base(kern, Seitennamen.Charakter, "New climber, Schritt 4, Charakter und Körper", Seitennamen.Talent, Seitennamen.Team, w => w.CharakterWuerfeln(),
        new Angabe("gruppen", Typ.Liste, "Charakter, Körper und Vorlieben, je name, stand (fertiger Text, wie viele gewählt sind) und eigenschaften mit id, name, an und frei (nein, wenn ein Gegensatz gewählt oder die Grenze erreicht ist)"))
        => Auswahl("eigenschaft", "Eine Eigenschaft an- oder abwählen (Antwort werte)", d => { W.EigenschaftUmschalten(Text(d, "id")); return null; }, new Angabe("id", Typ.Text, "id der Eigenschaft"));
    protected override JsonObject Werte() => W.Charakter();
}

public sealed class PacklisteSeite : WerteSeite
{
    public PacklisteSeite(Spielkern kern) : base(kern, Seitennamen.Packliste, "Eine Spalte je Person und eine für das, was am Ausgangspunkt bleibt. Unterwegs öffnen die Rucksäcke dieselbe Seite (P325)",
        new Angabe("auf_tour", Typ.Wahrheit, "ja, wenn man sie unterwegs öffnet"), new Angabe("berg", Typ.Text, "im World Mode der Berg als Überschrift, sonst leer"),
        new Angabe("spalten", Typ.Liste, "je name, gewicht (fertiger Text), zu_viel (ja oder nein), gesicht (fehlt bei der letzten Spalte) und teile mit name, gewicht und wofuer (ein Satz, wofür es auf dieser Route gut ist)"),
        new Angabe("grund", Typ.Text, "warum man noch nicht losgehen kann, dann ist der Knopf grau, sonst leer"),
        new Angabe("gepackt", Typ.Text, "wer für welche Route gepackt hat, unterwegs leer"),
        new Angabe("fehlt", Typ.Liste, "was nötig ist und in keinem Rucksack steckt, je name und grund"),
        new Angabe("lager", Typ.Liste, "was für jedes Lager bereitliegt, je name und was (fertiger Text), sonst leer"),
        new Angabe("zeilen", Typ.Liste, "wann die Sauerstoffflaschen aufgesetzt werden, leer, wenn keiner selbst welche trägt"),
        new Angabe("tragtiere", Typ.Liste, "leer, wenn es auf dem Weg ins Basislager keine Tragtiere gibt, sonst ein Eintrag: art (Bild), name und traeger (fertige Texte), mehr und weniger (ja, wenn der Knopf geht) und in der Karriere kosten"))
    {
        MitMenue();
        Auswahl("tragtiere_aendern", "Ein Tragtier mehr oder weniger (Antwort werte)", d => { W.TragtiereAendern(Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern[1]);
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { W.PackenAendern(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr) W.PackenAendern(Text(d, "zeile"), SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
        Auswahl("verschieben", "Ein Teil in eine andere Spalte gezogen (Antwort werte)", d => { W.Verschieben(Zahl(d, "von"), Zahl(d, "teil"), Zahl(d, "nach")); return null; },
            new Angabe("von", Typ.Zahl, "Nummer der Spalte"), new Angabe("teil", Typ.Zahl, "Nummer des Teils darin"), new Angabe("nach", Typ.Zahl, "Nummer der neuen Spalte"));
        Auswahl("neu_packen", "Pack again, die Figur packt noch einmal selbst (Antwort werte)", _ => { W.NeuPacken(); return null; });
        Auswahl("zurueck", "Back (Antwort zeige)", _ => W.Packt ? W.PackenAbbrechen() : W.TourLaeuft ? W.TourSeite : W.KarriereSeite(Seitennamen.Packliste, false) ?? W.KinderSeite(Seitennamen.Packliste, false) ?? Seitennamen.Team);
        Entscheidung("los", "Start climb (Antwort zeige)", _ => W.Packt ? W.FertigGepackt() : W.TourLaeuft ? W.TourSeite : kern.GeheLos());
    }
    protected override JsonObject Werte() => W.Packliste();
}
