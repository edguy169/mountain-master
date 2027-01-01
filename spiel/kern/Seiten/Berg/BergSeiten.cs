using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

// Die Seiten rund um die 3D-Ansicht (S6.3, P303, P325, P333). Alles, was dort steht, kommt fertig aus Bergansicht.

/// <summary>Was Routen und Neue Linie gleich haben. Es gibt sie vor der Tour und auf Tour, dann mit dem Menü links.</summary>
public abstract class BergplanSeite : WerteSeite
{
    protected BergplanSeite(Spielkern kern, string name, string text, params Angabe[] mehr) : base(kern, name, text,
        new Angabe[]
        {
            new("leiste", Typ.Objekt, "wie auf den Seiten der Tour, leer vor der Tour"),
            new("laedt", Typ.Wahrheit, "ja, solange der Kern die Gegend noch nicht betreten hat. Dann sind alle Listen leer"),
            new("kaputt", Typ.Wahrheit, "ja, wenn sich die Karte nicht laden ließ"),
            new("karriere", Typ.Wahrheit, "ja im World Mode, dann gehört die Seite zur Planung und nicht zur einzelnen Tour"),
            new("titel", Typ.Text, "Name des Bergs"),
            new("name", Typ.Text, "Vorname der eigenen Figur"),
            new("gesicht", Typ.Objekt, "ihr Kopf"),
        }.Concat(mehr).ToArray())
    {
        MitMenue();
        Auswahl("seite", "Ein Punkt im Menü links (Antwort zeige)", d => !W.TourLaeuft ? null : Text(d, "id") switch { Seitennamen.Planung => Seitennamen.Planung, Seitennamen.Expedition => Seitennamen.Expedition, _ => W.TourSeite }, new Angabe("id", Typ.Text, "id der Seite"));
        Auswahl("ich", "Das eigene Bild unten links (Antwort zeige mit dem Profil)", _ => { if (!W.TourLaeuft) return null; W.EigenesProfil(); return Seitennamen.Profil; });
    }

    protected Bergansicht A => Kern.Ansicht;

    protected override JsonObject Werte()
    {
        var q = A.Frage; bool offen = q is not null && A.Offen(q);
        var o = offen ? Inhalt(q!) : Leer();
        o["leiste"] = W.TourLaeuft ? W.Leiste(Name) : new JsonObject();
        o["laedt"] = q is not null && !offen && !A.Kaputt;
        o["kaputt"] = q is null || A.Kaputt;
        o["karriere"] = Kern.Karrierewelt is not null;
        o["titel"] = q?.Berg ?? "";
        o["name"] = q?.Name ?? "";
        o["gesicht"] = W.EigenerKopf();
        return o;
    }
    protected abstract JsonObject Inhalt(Bergfrage q);
    protected abstract JsonObject Leer();
    protected override void NachWerten(Bruecke bruecke) => A.SchickeBild(bruecke, Name);

    /// <summary>Tut etwas am Berg, wenn die Karte da ist. Vorher tut der Knopf nichts.</summary>
    protected Func<JsonObject, string?> Tu(Action<Bergfrage, JsonObject> was) => d => { if (A.Frage is { } q && A.Offen(q)) was(q, d); return null; };
}

public sealed class RouteSeite : BergplanSeite
{
    public RouteSeite(Spielkern kern) : base(kern, Seitennamen.Route, "Der Berg in 3D mit den bekannten Routen und dem Knopf für eine neue",
        new Angabe("routen", Typ.Liste, "je id, name, jahr, kann (schaffst du, schwer für dich, noch zu schwer), art und an"),
        new Angabe("angaben", Typ.Liste, "zur gewählten Route, je name, wert und art"),
        new Angabe("planen", Typ.Text, "Beschriftung des Knopfs, leer wenn man hier nichts wählen kann"),
        new Angabe("gemerkt", Typ.Liste, "eigene Linien für später, je nr und name"),
        new Angabe("meldung", Typ.Text, "fertiger Text, direkt nachdem man eine Linie gemerkt hat, sonst leer (FIX-13, Fund 84)"))
    {
        Auswahl("waehlen", "Eine Route in der Liste, noch einmal hebt es auf (Antwort werte)", Tu((_, d) => A.WaehleRoute(Text(d, "id"))), new Angabe("id", Typ.Text, "id der Route"));
        Auswahl("planen", "Die gewählte Route planen (Antwort zeige)", _ => A.Frage is { } q && A.Offen(q) && A.PlaneRoute(q) ? W.TourLaeuft ? W.NachRoute : W.KarriereSeite(Seitennamen.Route, true) ?? Seitennamen.Ziel : null);
        Auswahl("zeichnen", "Draw a line (Antwort zeige)", _ => { A.Dann(q => { if (W.TourLaeuft && !W.KannWechseln) A.BeginneUmplanen(q); else A.BeginneNeu(q, true); }); return Seitennamen.Linie; });
        Auswahl("vorschlagen", "Die Figur schlägt Linien vor (Antwort zeige)", _ => { A.Dann(A.SchlageVor); return Seitennamen.Linie; });
        Auswahl("weiter", "An einer gemerkten Linie weitermachen (Antwort zeige)", d => { int nr = Zahl(d, "nr"); A.Dann(q => A.MacheWeiter(q, nr)); return Seitennamen.Linie; }, new Angabe("nr", Typ.Zahl, "Nummer der Linie"));
        Auswahl("zurueck", "Der Pfeil neben dem Titel (Antwort zeige)", _ => W.TourLaeuft ? Seitennamen.Expedition : W.KarriereSeite(Seitennamen.Route, false) ?? Seitennamen.Ziel);
    }
    protected override JsonObject Inhalt(Bergfrage q) => A.Routenseite(q);
    protected override JsonObject Leer() => new() { ["routen"] = new JsonArray(), ["angaben"] = new JsonArray(), ["planen"] = "", ["gemerkt"] = new JsonArray(), ["meldung"] = "" };
}

public sealed class LinieSeite : BergplanSeite
{
    public LinieSeite(Spielkern kern) : base(kern, Seitennamen.Linie, "Eine eigene Linie ziehen oder den Weg am Berg ändern (P333)",
        new Angabe("felder", Typ.Text, "wie viele Felder die Linie hat, leer ohne Linie"),
        new Angabe("linienname", Typ.Text, "der Arbeitsname, den man ihr gegeben hat, sonst leer. Nicht name, so heißt auf diesen Seiten die Figur (FIX-14, Punkt 60)"),
        new Angabe("zeilen", Typ.Liste, "zur Linie, je name, wert (kann leer sein) und art"),
        new Angabe("wert", Typ.Liste, "was die Tour ungefähr wert ist, ebenso"),
        new Angabe("meinung", Typ.Text, "was die Figur dazu sagt"),
        new Angabe("feld", Typ.Objekt, "das zuletzt berührte Feld mit quelle und zeilen, sonst leer"),
        new Angabe("stelle", Typ.Objekt, "die angeklickte Stelle mit titel und umwege (je nr und text), sonst leer"),
        new Angabe("vorschlaege", Typ.Liste, "je nr, text (schwerste Stelle), art und an"),
        new Angabe("kann_zurueck", Typ.Wahrheit, "ja, wenn es etwas zurückzunehmen gibt"),
        new Angabe("kann_loeschen", Typ.Wahrheit, "ja, wenn es etwas Gezeichnetes zum Löschen gibt"),
        new Angabe("kann_fertig", Typ.Wahrheit, "ja, wenn die Figur die Linie zu Ende suchen kann"),
        new Angabe("oben", Typ.Wahrheit, "ja, wenn die Linie oben ankommt"),
        new Angabe("grund", Typ.Text, "warum man noch nicht planen kann, sonst leer"),
        new Angabe("fertig", Typ.Text, "Beschriftung des Knopfs zum Fertigmachen"),
        new Angabe("umplanen", Typ.Wahrheit, "ja, wenn man am Berg ist und den Weg ändert"),
        new Angabe("genau", Typ.Wahrheit, "ja in einer steilen Wand, dort plant man Feld für Feld, sonst mit wenigen Wegpunkten"),
        new Angabe("zone", Typ.Objekt, "die angeklickte Gefahrenzone mit titel, satz, wege (je nr und text, nr minus 1 heißt nur der Satz) und durch (Beschriftung des Knopfs, der doch hineingeht), sonst leer"),
        new Angabe("bekannte", Typ.Liste, "beim Umplanen die bekannten Routen, die hier vorbeikommen, je id und name"))
    {
        var nr = new Angabe("nr", Typ.Zahl, "Nummer");
        Auswahl("schritt_zurueck", "Undo (Antwort werte)", Tu((q, _) => A.Zurueck(q)));
        Auswahl("name_schreiben", "Einen Arbeitsnamen für die Linie eintragen (Antwort werte)", Tu((q, d) => A.Benenne(q, Text(d, "name"))), new Angabe("name", Typ.Text, "der Name"));
        Auswahl("loeschen", "Clear (Antwort werte)", Tu((q, _) => A.Loesche(q)));
        Auswahl("bekannte", "Am Berg auf eine bekannte Route wechseln, die hier vorbeikommt (Antwort werte)", Tu((q, d) => A.NimmBekannte(q, Text(d, "id"))), new Angabe("id", Typ.Text, "id der Route"));
        Auswahl("zu_ende", "Die Figur macht die Linie fertig (Antwort werte)", Tu((q, _) => A.MacheFertig(q)));
        Auswahl("vorschlag", "Eine vorgeschlagene Linie nehmen (Antwort werte)", Tu((q, d) => A.NimmVorschlag(q, Zahl(d, "nr"))), nr);
        Auswahl("umweg", "Einen Umweg nehmen (Antwort werte)", Tu((q, d) => A.NimmUmweg(q, Zahl(d, "nr"))), nr);
        Auswahl("seitenweg", "Links oder rechts um die Zone herum (Antwort werte)", Tu((q, d) => A.NimmSeitenweg(q, Zahl(d, "nr"))), nr);
        Auswahl("mitten_durch", "Doch durch die Zone (Antwort werte)", Tu((q, _) => A.MittenDurch(q)));
        Auswahl("zone_zu", "Die Zone wieder schließen (Antwort werte)", Tu((q, _) => A.WaehleZone(q, -1, -1)));
        Auswahl("merken", "Save for later (Antwort zeige)", _ => { if (A.Frage is { } q && A.Offen(q)) { A.Merke(q); kern.NachDemMerken(); } return W.TourLaeuft && !W.KannWechseln ? W.TourSeite : Seitennamen.Route; });
        Entscheidung("planen", "Diese Linie planen (Antwort zeige)", _ => A.Frage is { } q && A.Offen(q) && A.Plane(q) ? W.TourLaeuft ? W.NachRoute : W.KarriereSeite(Seitennamen.Linie, true) ?? W.KinderSeite(Seitennamen.Linie, true) ?? Seitennamen.Ziel : null);
        Auswahl("zurueck", "Der Pfeil neben dem Titel (Antwort zeige)", _ => W.KannWechseln ? Seitennamen.Route : W.TourLaeuft ? W.TourSeite : W.KinderSeite(Seitennamen.Linie, false) ?? Seitennamen.Route);
    }
    protected override JsonObject Inhalt(Bergfrage q) => A.Linienseite(q);
    protected override JsonObject Leer() => new()
    {
        ["felder"] = "", ["linienname"] = "", ["zeilen"] = new JsonArray(), ["wert"] = new JsonArray(), ["meinung"] = "", ["feld"] = new JsonObject(), ["stelle"] = new JsonObject(), ["vorschlaege"] = new JsonArray(),
        ["kann_zurueck"] = false, ["kann_loeschen"] = false, ["kann_fertig"] = false, ["oben"] = false, ["grund"] = "", ["fertig"] = "", ["umplanen"] = false, ["genau"] = true, ["zone"] = new JsonObject(), ["bekannte"] = new JsonArray(),
    };
}

/// <summary>
/// Die 3D-Ansicht selbst. Sie ist keine eigene Seite, sondern steht auf mehreren Seiten und spricht immer hierüber mit dem Kern.
/// Gelesen wird nur beim ersten Öffnen einer Gegend, danach kommt alles aus dem Speicher.
/// </summary>
public sealed class Berg3DSeite : Seite
{
    private readonly Spielkern _kern;
    public Berg3DSeite(Spielkern kern) => _kern = kern;
    public override string Name => Seitennamen.Berg3D;

    private static readonly Angabe SeitenName = new("seite", Typ.Text, "Name der Seite, auf der die Ansicht steht");

    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
    {
        new NachrichtenArt("gegend", "Diese Karte zeigen. Kommt sofort, damit die Oberfläche schon lädt, während der Kern die Gegend betritt",
            new Angabe("ordner", Typ.Text, "Ordner der Karte"), new Angabe("nebenan", Typ.Wahrheit, "ja, wenn sie im Kartenprojekt liegt und nicht in massive/"), new Angabe("ziel", Typ.Text, "Kennung des Bergs, damit man ihn schon sieht, bevor der Kern fertig ist"), new Angabe("route", Typ.Text, "Kennung der geplanten Route, kann leer sein")),
        new NachrichtenArt("wissen", "Was die Figur über jedes Feld weiß oder glaubt (P110), nie die Wahrheit",
            new Angabe("stand", Typ.Text, "Kennung, die Oberfläche schickt sie bei offen wieder mit"),
            new Angabe("daten", Typ.Text, "je Feld 4 Byte, gzip und Base64, Aufbau in spiel/BRUECKE.md")),
        new NachrichtenArt("schnee", "Wo Neuschnee liegt", new Angabe("daten", Typ.Text, "je Feld 1 Byte (0 keiner, 255 ganz weiß), gzip und Base64, leer ohne Schnee")),
        new NachrichtenArt("bild", "Alles, was über dem Berg liegt",
            SeitenName,
            new Angabe("modus", Typ.Text, "route (ansehen), linie (zeichnen, alle Felder farbig) oder tour (nur die eigene Linie)"),
            new Angabe("zeigt", Typ.Liste, "Felder mit Farbe und Muster"),
            new Angabe("linien", Typ.Liste, "je art (weg, route, luecke, umweg, fussweg, abstieg, seil, spur), felder und route (Kennung in der Karte, sonst leer)"),
            new Angabe("ringe", Typ.Liste, "Felder, die man als Nächstes antippen kann"),
            new Angabe("marken", Typ.Liste, "schwerste und gefährlichste Stellen, je nr, feld, art (schwer oder gefahr) und an"),
            new Angabe("leute", Typ.Liste, "andere, je name, feld und blass (nur gehört, nicht gesehen), eine Menge ohne Namen dazu menge (Felder) und zahl (Köpfe), die eigenen Leute im Lager dazu links (ja, das Schild steht links vom Punkt)"),
            new Angabe("frage", Typ.Zahl, "Feld mit Fragezeichen, wenn man merkt, dass man verirrt ist, sonst minus 1"),
            new Angabe("uhr", Typ.Objekt, "bei einer Tour auf Zeit die laufende Uhr mit zeit, best (beste bekannte Zeit), stand (vor oder hinter ihr), art und steht (ja, sobald sie oben waren), sonst leer"),
            new Angabe("ich", Typ.Objekt, "die eigene Linie und wo man ist, mit schluessel, route, felder, glied, irr (Irrwege) und sekunden (so lange wandert der Punkt), leer vor der Tour"),
            new Angabe("schilder", Typ.Liste, "je name, art (gipfel, huette, lager, depot, eigen (Lager der eigenen Expedition), geplant), feld, x, y, z und wichtig, dazu ziel (ja) beim Berg, auf den man will"),
            new Angabe("genau", Typ.Wahrheit, "ja, wenn man hier Feld für Feld plant, nein am Berg mit Wegpunkten und Zonen"),
            new Angabe("zonen", Typ.Liste, "Gefahrenzonen am Berg, je nr, art (0 Lawinen, 1 Steinschlag, 2 Eisschlag), name, feld (Mitte), felder und an"),
            new Angabe("punkte", Typ.Liste, "Felder, die der Spieler selbst angeklickt hat"),
            new Angabe("lager", Typ.Objekt, "Basislager oder Ausgangspunkt mit feld und name, leer wenn es keinen gibt. Es ist immer zu sehen"),
            new Angabe("ende", Typ.Zahl, "Feld, an dem die gemalte Linie gerade aufhört, sonst minus 1. Dort sind beim Malen Farben zu sehen, und der Blick wandert mit"),
            new Angabe("licht", Typ.Objekt, "hoch und richtung der Sonne in Grad, dunkel (so viele Grad unter dem Horizont ist Nacht), halb und weg (schlechte Sicht in Metern, 0 heißt klar) und lampe in Metern"),
            new Angabe("blick", Typ.Objekt, "wohin die Kamera schaut, mit nr (neu heißt hinfliegen), felder, wand (Kennung der Wand von vorn, sonst leer) und wandfelder (was darin in der Mitte steht)")),
        new NachrichtenArt("feld", "Antwort auf feld, die Werte eines Felds, wie die Figur sie kennt",
            new Angabe("feld", Typ.Zahl, "Nummer, minus 1 wenn es hier nichts zu zeigen gibt"),
            new Angabe("quelle", Typ.Text, "wie sicher sie sich ist"),
            new Angabe("zeilen", Typ.Liste, "je name, wert und art")),
    };

    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[]
    {
        new NachrichtenArt("offen", "Die Ansicht ist zu sehen (Antwort gegend, wissen, schnee und bild)", SeitenName,
            new Angabe("ordner", Typ.Text, "Karte, die sie schon hat, sonst leer"), new Angabe("stand", Typ.Text, "Wissen, das sie schon hat, sonst leer")),
        new NachrichtenArt("feld", "Ein Klick auf ein Feld (Antwort feld, beim Zeichnen kommt es zur Linie dazu)", SeitenName, new Angabe("feld", Typ.Zahl, "Nummer des Felds")),
        new NachrichtenArt("strich", "Eine Linie mit gedrückter Maustaste (Antwort bild)", SeitenName, new Angabe("felder", Typ.Liste, "Felder in der Reihenfolge, in der die Maus darüber ging")),
        new NachrichtenArt("marke", "Eine markierte Stelle angeklickt (Antwort bild)", SeitenName, new Angabe("nr", Typ.Zahl, "Nummer der Stelle")),
        new NachrichtenArt("zone", "Ein Klick auf eine Gefahrenzone (Antwort bild)", SeitenName, new Angabe("nr", Typ.Zahl, "Nummer der Zone"), new Angabe("feld", Typ.Zahl, "Feld unter der Maus")),
        new NachrichtenArt("da", "Die Gegend ist fertig gezeichnet (keine Antwort)", new Angabe("ms", Typ.Zahl, "wie lange es vom Öffnen an gedauert hat, fürs Protokoll")),
    };

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        if (art == "da") return;
        string seite = daten["seite"]!.GetValue<string>();
        var a = _kern.Ansicht;
        if (a.Frage is not { } q) return;
        if (art == "offen")
        {
            if (daten["ordner"]!.GetValue<string>() != q.Gegend) bruecke.Senden(Name, "gegend", new JsonObject { ["ordner"] = q.Gegend, ["ziel"] = q.Ziel, ["route"] = _kern.Werte.GeplanteRoute, ["nebenan"] = Karten.IstNebenan(_kern.Wurzel, q.Gegend) });
            bool war = a.Offen(q);
            if (!war) { a.Oeffne(q); Neu(seite, bruecke); }
            a.Schicke(bruecke, seite, daten["stand"]!.GetValue<string>());
            return;
        }
        if (!a.Offen(q)) return;
        switch (art)
        {
            case "feld":
                int f = (int)daten["feld"]!.GetValue<double>();
                if (seite == Seitennamen.Linie) { a.Strich(q, new[] { f }); Neu(seite, bruecke); a.SchickeBild(bruecke, seite); }
                else bruecke.Senden(Name, "feld", a.Zeigbar(q, seite, f) ? a.Feld(q, f) : a.Feld(q, -1));
                break;
            case "strich":
                a.Strich(q, daten["felder"]!.AsArray().Select(x => (int)x!.GetValue<double>()).ToArray());
                Neu(seite, bruecke); a.SchickeBild(bruecke, seite);
                break;
            case "zone":
                a.WaehleZone(q, (int)daten["nr"]!.GetValue<double>(), (int)daten["feld"]!.GetValue<double>());
                Neu(seite, bruecke); a.SchickeBild(bruecke, seite);
                break;
            case "marke":
                a.Marke(q, (int)daten["nr"]!.GetValue<double>());
                Neu(seite, bruecke); a.SchickeBild(bruecke, seite);
                break;
        }
    }

    private static void Neu(string seite, Bruecke bruecke)
    {
        if (bruecke.Seiten.FirstOrDefault(s => s.Name == seite) is WerteSeite s) s.SchickeWerte(bruecke);
    }
}
