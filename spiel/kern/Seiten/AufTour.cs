using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

// Die Seiten auf Tour (S6.2, P303, P304, P325).

/// <summary>Was Expedition, Planung und Am Berg gleich haben: links das Menü mit den Seiten der Tour, oben Datum, Ort und Wetter.</summary>
public abstract class TourSeite : WerteSeite
{
    protected TourSeite(Spielkern kern, string name, string text, params Angabe[] mehr) : base(kern, name, text,
        new Angabe[] { new("leiste", Typ.Objekt, "datum, uhr (leer im Lager), ort, wetter, zeichen (klar, wolken, schnee), zustand (text und art), seiten (Menü links, je id, name und an), name und gesicht der eigenen Figur") }.Concat(mehr).ToArray())
    {
        MitMenue();
        Auswahl("seite", "Ein Punkt im Menü links (Antwort zeige)", d => Text(d, "id") switch
        {
            Seitennamen.Planung => Seitennamen.Planung,
            Seitennamen.Expedition => Seitennamen.Expedition,
            _ => W.TourSeite,
        }, new Angabe("id", Typ.Text, "id der Seite"));
        Auswahl("ich", "Das eigene Bild unten links (Antwort zeige mit dem Profil)", _ => { W.EigenesProfil(); return Seitennamen.Profil; });
    }
}

public sealed class ExpeditionSeite : TourSeite
{
    public ExpeditionSeite(Spielkern kern) : base(kern, Seitennamen.Expedition, "Das Lager und die ganze Expedition auf einen Blick",
        new Angabe("kann_vorspulen", Typ.Wahrheit, "nein, solange die eigene Seilschaft am Berg ist"),
        new Angabe("abstieg", Typ.Wahrheit, "ja, wenn die Expedition abgebrochen ist und nur noch heruntersteigt, dann gibt es statt der drei Knöpfe oben nur Weiter"),
        new Angabe("heute", Typ.Text, "was die eigene Figur zuletzt im Lager mitbekommen hat, sonst leer"),
        new Angabe("abend", Typ.Liste, "was der letzte Tag am Berg gebracht hat, je ein Satz, leer ohne"),
        new Angabe("jetzt", Typ.Liste, "höchstens drei Dinge, je nr, titel, grund (warum das dran ist oder warum nichts, sonst leer) und knoepfe (Texte)"),
        new Angabe("berg", Typ.Objekt, "Umriss der Linie auf einer Fläche von 716 mal 372: titel, begangen und offen (Punkte des Wegs), lager (je name, hoehe, x, y, schild (Höhe des Schilds), steht, vorrat, leute), hier (die eigene Seilschaft am Berg, sonst leer), gipfel, karte. In einer großen Wand statt dessen titel, karte und wand: umriss, toene (Relief, je Kästchen eine Ziffer) und spalten, fertig, offen, seile (Punkte), plaetze (je art unten, lager, geplant, band oder ziel, name, hoehe, x, y, schild, stand, leute) und hier"),
        new Angabe("gruppen", Typ.Liste, "Seilschaften, je nr, ort, leute (name, text, art, gesicht), traeger (fertiger Text, wie viele Hochträger dabei sind) und morgen (was sie heute tun, leer, solange sie am Berg ist)"),
        new Angabe("einteilen", Typ.Liste, "die zwei Möglichkeiten, wer die Leute einteilt, die Figur oder der Spieler, je name und an. Leer, wenn man es nicht umstellen kann"),
        new Angabe("andere", Typ.Liste, "die selbst angelegten weiteren Teams, je name und wert"),
        new Angabe("wetterquelle", Typ.Text, "woher die Vorhersage kommt"),
        new Angabe("wetter", Typ.Liste, "fünf Tage, je tag, zeichen, wort und achtung"),
        new Angabe("vorraete", Typ.Liste, "je name, wert und art"),
        new Angabe("ablauf", Typ.Liste, "der ganze Ablauf mit Lagern, je name, wert und stand (fertig, jetzt oder leer), sonst leer"),
        new Angabe("plan", Typ.Liste, "die nächsten Termine, je name und wert"),
        new Angabe("tabletten", Typ.Liste, "Knöpfe zum Tablette nehmen, je id, name und warnung (leer, wenn nichts dagegen spricht), leer ohne Medizin"))
    {
        Entscheidung("tablette", "Eine Tablette nehmen (Antwort zeige)", d => W.TabletteNehmen(Text(d, "id")), new Angabe("id", Typ.Text, "schmerz oder aufputsch"));
        Entscheidung("jetzt", "Ein Knopf unter Was jetzt (Antwort zeige)", d => W.JetztErledigen(Zahl(d, "nr"), Zahl(d, "knopf")), new Angabe("nr", Typ.Zahl, "nr des Dings"), new Angabe("knopf", Typ.Zahl, "Nummer des Knopfs"));
        Auswahl("lagerplatz", "Ein Lager in der Bergzeichnung setzen oder wegnehmen (Antwort werte)", d => { W.LagerplatzTu(Zahl(d, "feld")); return null; }, new Angabe("feld", Typ.Zahl, "feld des Platzes"));
        Entscheidung("vorspulen", "Zeit vergehen lassen (Antwort zeige)", d => W.Vorspulen(Text(d, "wie")), new Angabe("wie", Typ.Text, "tag, woche oder ereignis"));
        Auswahl("aendern", "Change bei einer Seilschaft (Antwort zeige)", d => W.MorgenOeffnen(Zahl(d, "gruppe")) ? Seitennamen.Morgen : Seitennamen.Expedition, new Angabe("gruppe", Typ.Zahl, "nr der Seilschaft"));
        Auswahl("einteilen", "Umstellen, wer einteilt, der Spieler oder seine Figur (Antwort werte)", _ => { W.SelbstEinteilen(); return null; });
        Auswahl("vorraete", "Alle Vorräte (Antwort zeige)", _ => { W.BlattWaehlen("vorraete"); return Seitennamen.Blatt; });
        Auswahl("in_3d", "See it in 3D (Antwort zeige)", _ => Kern.Ansicht.Beginne(W.GeplanteRoute));
        Auswahl("plan", "Change beim Plan (Antwort zeige)", _ => Seitennamen.Planung);
    }
    protected override JsonObject Werte() => W.Expedition();
}

public sealed class MorgenSeite : WerteSeite
{
    public MorgenSeite(Spielkern kern) : base(kern, Seitennamen.Morgen, "Wer macht heute was (P309)",
        new Angabe("leute", Typ.Liste, "alle am selben Ort, je id, name, zustand (leer wenn alles gut ist), an (geht mit) und gesicht"),
        new Angabe("am_berg", Typ.Liste, "Aufgaben am Berg, je id, name, an, warnung und zeit"),
        new Angabe("im_lager", Typ.Liste, "Aufgaben im Lager, ebenso, dazu grund (warum das heute nicht geht, leer, wenn es geht)"),
        new Angabe("lager", Typ.Text, "Überschrift der zweiten Spalte"),
        new Angabe("ruhig", Typ.Wahrheit, "gilt gleich für alle ruhigen Tage"))
    {
        var id = new Angabe("id", Typ.Text, "id");
        Auswahl("person", "Geht mit oder nicht (Antwort werte)", d => { W.MorgenPerson(Text(d, "id")); return null; }, id);
        Auswahl("aufgabe", "Eine Aufgabe (Antwort werte)", d => { W.MorgenAufgabe(Text(d, "id")); return null; }, id);
        Auswahl("ruhig", "Der Haken für alle ruhigen Tage (Antwort werte)", _ => { W.MorgenRuhig(); return null; });
        Entscheidung("fertig", "OK (Antwort zeige)", _ => { W.MorgenFertig(); return W.FrageOffen ? Seitennamen.Frage : W.MorgenGesperrt ? Seitennamen.Morgen : Seitennamen.Expedition; });
        Auswahl("schliessen", "Cancel (Antwort zeige)", _ => Seitennamen.Expedition);
    }
    protected override JsonObject Werte() => W.Morgen();
}

public sealed class PlanungSeite : TourSeite
{
    public PlanungSeite(Spielkern kern) : base(kern, Seitennamen.Planung, "Der Plan der laufenden Tour, zum Umplanen",
        new Angabe("titel", Typ.Text, "Name des Bergs"),
        new Angabe("zurueck", Typ.Text, "Name der Seite, zu der der Pfeil führt"),
        new Angabe("zeilen", Typ.Liste, "je id, name, wert, gesichter und aendern (ja, wenn es etwas zu wählen gibt)"),
        new Angabe("termine", Typ.Liste, "je name und wert"),
        new Angabe("kann_absagen", Typ.Wahrheit, "nein, solange die eigene Seilschaft am Berg ist"))
    {
        Auswahl("aendern", "Change an einer Zeile (Antwort zeige)", d => W.PlanAendern(Text(d, "id")), new Angabe("id", Typ.Text, "id der Zeile"));
        Auswahl("absagen", "Cancel this trip (Antwort zeige mit einer Frage)", _ => W.AbsagenFragen());
        Auswahl("zurueck", "Der Pfeil neben dem Titel (Antwort zeige)", _ => W.TourSeite);
    }
    protected override JsonObject Werte() => W.Planung();
}

public sealed class RollenSeite : WerteSeite
{
    public RollenSeite(Spielkern kern) : base(kern, Seitennamen.Rollen, "Wer im Team wofür da ist (P171), ab vier Leuten",
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText + ", dazu gesicht"),
        new Angabe("kann_aendern", Typ.Wahrheit, "ja, wenn die eigene Figur leitet und gerade nicht am Berg ist"))
    {
        Auswahl("zeile_aendern", "Ein Pfeil an einer Rolle (Antwort werte)", d => { W.RolleAendern(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("vorschlagen", "Jede Rolle dem Besten geben (Antwort werte)", _ => { W.RollenVorschlagen(); return null; });
        Auswahl("schliessen", "Fertig oder das Kreuz (Antwort zeige)", _ => Seitennamen.Planung);
    }
    protected override JsonObject Werte() => W.Rollen();
}

public sealed class FrageSeite : WerteSeite
{
    public FrageSeite(Spielkern kern) : base(kern, Seitennamen.Frage, "Jemand fragt, oder man wählt etwas im Plan. Ein Blatt mit höchstens drei Antworten",
        new Angabe("name", Typ.Text, "wer fragt, leer wenn niemand"),
        new Angabe("gesicht", Typ.Objekt, "sein Kopf, sonst leer"),
        new Angabe("titel", Typ.Text, "die Frage"),
        new Angabe("gedanke", Typ.Text, "was die eigene Figur dazu weiß, sonst leer"),
        new Angabe("gruende", Typ.Liste, "fertige Sätze unter der Frage, je Grund einer, meist leer"),
        new Angabe("antworten", Typ.Liste, "Texte der Antworten"))
    {
        Entscheidung("antwort", "Eine Antwort (Antwort zeige)", d => W.Antworte(Zahl(d, "nr")), new Angabe("nr", Typ.Zahl, "Nummer der Antwort"));
        Entscheidung("schliessen", "Nicht geantwortet, zählt wie nichts sagen (Antwort zeige)", _ => W.Antworte(-1));
    }
    protected override JsonObject Werte() => W.Frage();
}

public sealed class BergSeite : TourSeite
{
    public BergSeite(Spielkern kern) : base(kern, Seitennamen.AmBerg, "Am Berg, links der Berg in 3D, rechts die Szene (P303)",
        new Angabe("karte", Typ.Wahrheit, "ja, wenn es den Berg in 3D gibt"),
        new Angabe("umplanen", Typ.Wahrheit, "ja, solange man den Weg noch ändern kann"), new Angabe("hinunter", Typ.Wahrheit, "ja, wenn man oben steht und auch anders hinunter kann"),
        new Angabe("spielweise", Typ.Zahl, "0 alles spielen, 1 nur bei Gefahr fragen"),
        new Angabe("notfall", Typ.Wahrheit, "roter Streifen über der Szene"),
        new Angabe("titel", Typ.Text, "Überschrift der Szene"),
        new Angabe("ziel", Typ.Text, "worum es gerade geht, wenn er jemandem hilft oder selbst Hilfe braucht, sonst leer"),
        new Angabe("abbrechen", Typ.Wahrheit, "ja, wenn er den Einsatz jetzt abbrechen kann"),
        new Angabe("auftrag", Typ.Text, "was heute dran ist, für welches Lager und wie weit sie sind, leer ohne Auftrag"),
        new Angabe("text", Typ.Text, "höchstens vier Sätze"),
        new Angabe("zitate", Typ.Liste, "was die anderen sagen, je text und gesicht"),
        new Angabe("abstand", Typ.Liste, "wie weit sie im Lawinenhang vor ihnen auseinander gehen, je name und an (ja beim gewählten), leer ohne Hang"),
        new Angabe("hinweise", Typ.Liste, "kurze Sätze zum Lesen: wer führt und was übernimmt, ob auf dem Grat eine Wechte zu sehen ist"),
        new Angabe("vorn", Typ.Liste, "wer an der nächsten Stelle vorsteigen kann, je name, an (ja beim gewählten), geht und nicht (warum nicht), leer ohne Wahl"),
        new Angabe("sicherung", Typ.Liste, "wie an der nächsten Stelle gesichert wird, je name, an und geht, leer ohne Wahl"),
        new Angabe("wahl", Typ.Liste, "Möglichkeiten, je nr, name, zeit (wie lange dieser Schritt dauert, oder der Grund, warum es nicht geht), meinung (was der eigene Kletterer davon hält), art (achtung, wenn er abrät) und geht"),
        new Angabe("leute", Typ.Liste, "die Seilschaft, je name, text, art und gesicht"),
        new Angabe("bis_ziel", Typ.Text, "wie lange es bis oben oder unten noch dauert, steht einmal über den Möglichkeiten, leer ohne Auswahl"),
        new Angabe("essen", Typ.Text, "wie lange das Essen reicht"),
        new Angabe("heute", Typ.Liste, "die letzten drei Dinge, je uhr und text"),
        new Angabe("tabletten", Typ.Liste, "Knöpfe zum Tablette nehmen, je id, name und warnung (leer, wenn nichts dagegen spricht), leer ohne Medizin"),
        new Angabe("tempo", Typ.Liste, "vorsichtig, normal oder schnell, je nr, name und an, leer wo man es nicht wählen kann"))
    {
        Entscheidung("tablette", "Eine Tablette nehmen (Antwort zeige)", d => W.TabletteNehmen(Text(d, "id")), new Angabe("id", Typ.Text, "schmerz oder aufputsch"));
        Entscheidung("tempo", "Das Tempo der eigenen Seilschaft (Antwort zeige)", d => W.TempoWaehlen(Zahl(d, "nr")), new Angabe("nr", Typ.Zahl, "0 normal, 1 vorsichtig, 2 schnell"));
        var nr = new Angabe("nr", Typ.Zahl, "Nummer");
        Entscheidung("wahl", "Eine Möglichkeit (Antwort zeige)", d => W.Waehle(Zahl(d, "nr")), nr);
        Entscheidung("vorn", "Wer an der nächsten Stelle vorsteigt (Antwort zeige)", d => W.VorsteigenLassen(Zahl(d, "nr")), nr);
        Entscheidung("sicherung", "Ohne Seil, gleichzeitig am Seil oder gesichert (Antwort zeige)", d => W.SichernSo(Zahl(d, "nr")), nr);
        Entscheidung("abstand", "Zusammen, mit Abstand oder einzeln durch den Lawinenhang (Antwort zeige)", d => W.AbstandWaehlen(Zahl(d, "nr")), nr);
        Entscheidung("einsatz_abbrechen", "Break off the rescue (Antwort zeige)", _ => W.EinsatzAbbrechen());
        Entscheidung("spielweise", "Play it all, Only danger oder Skip to the end (Antwort zeige)", d => W.SpielweiseWaehlen(Zahl(d, "nr")), nr);
        Auswahl("rucksaecke", "Backpacks (Antwort zeige mit der Packliste)", _ => Seitennamen.Packliste);
        Auswahl("umplanen", "Change the route (Antwort zeige)", _ => { if (W.KannAbstieg) return W.AbstiegFragen(); if (W.KannWechseln) return W.RouteSuchen(); if (!W.KannUmplanen) return null; Kern.Ansicht.Dann(Kern.Ansicht.BeginneUmplanen); return Seitennamen.Linie; });
        Auswahl("ganze_tour", "Whole trip (Antwort zeige)", _ => { W.BlattWaehlen("tagebuch"); return Seitennamen.Blatt; });
    }
    protected override JsonObject Werte() => W.AmBerg();
}

public sealed class BlattSeite : WerteSeite
{
    public BlattSeite(Spielkern kern) : base(kern, Seitennamen.Blatt, "Ein Blatt zum Nachlesen, die ganze Tour oder alle Vorräte",
        new Angabe("titel", Typ.Text, "Überschrift"),
        new Angabe("art", Typ.Text, "tagebuch oder vorraete"),
        new Angabe("teile", Typ.Liste, "je titel und zeilen mit links und rechts"))
        => Auswahl("schliessen", "Das Kreuz (Antwort zeige mit der Seite darunter)", _ => kern.Ablauf.Seite);
    protected override JsonObject Werte() => W.Blatt();
}

public sealed class BerichtSeite : WerteSeite
{
    public BerichtSeite(Spielkern kern) : base(kern, Seitennamen.Bericht, "Der Bericht am Ende der Tour (P325)",
        new Angabe("titel", Typ.Text, "Berg und Route"),
        new Angabe("zeit", Typ.Text, "Monat und Jahr"),
        new Angabe("karte", Typ.Wahrheit, "ja, wenn die fertige Linie in 3D zu sehen ist"),
        new Angabe("abenteuer", Typ.Wahrheit, "ja nach einem Abenteuer ohne Klettern"),
        new Angabe("relief", Typ.Objekt, SeitenHilfe.ReliefText),
        new Angabe("geschichte", Typ.Wahrheit, "ja in der Kindheit und im World Mode, dann geht es danach mit Weiter zurück in die Geschichte"),
        new Angabe("zeilen", Typ.Liste, "Ausgang, Dauer, Gipfel, Verletzungen, Erfrierungen und was neu ist, je name, wert und art"),
        new Angabe("taufe", Typ.Objekt, "wer als Erster auf einer neuen Route war, gibt ihr einen Namen: frage, name, hinweis und vorschlaege (Texte), sonst leer"),
        new Angabe("danach", Typ.Objekt, "was nach dem Tod des Spielers geschah: geht, offen und zeilen, je name (der Tag) und wert"),
        new Angabe("nochmal", Typ.Liste, "nach einer gescheiterten Tour: was man beim nächsten Versuch ändern kann, je nr und name, sonst leer"))
    {
        MitMenue();
        Auswahl("nachlesen", "Read again (Antwort zeige)", _ => { W.BlattWaehlen("tagebuch"); return Seitennamen.Blatt; });
        Auswahl("name_schreiben", "Der neuen Route einen Namen geben (Antwort werte)", d => { W.TaufeRoute(Text(d, "name")); return null; }, new Angabe("name", Typ.Text, "der Name"));
        Auswahl("name_wuerfeln", "Drei andere Vorschläge (Antwort werte)", _ => { W.WuerfleRoutennamen(); return null; });
        Auswahl("danach", "What happened after, auf und zu (Antwort werte)", _ => { W.ZeigeDanach(); return null; });
        Auswahl("neue_tour", "New climb (Antwort zeige)", _ => W.NachBericht());
        Auswahl("nochmal", "Dieselbe Tour noch einmal, mit einer Änderung (Antwort zeige)", d => W.NochEinmal(Zahl(d, "nr")), new Angabe("nr", Typ.Zahl, "Nummer"));
    }
    protected override JsonObject Werte() => W.Bericht();
}
