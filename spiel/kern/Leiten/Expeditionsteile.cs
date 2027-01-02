using MountainMaster.Kern.Gefahren;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was einer an einem Tag tut (P67, P98, P119). Ab KleineTour ist es etwas, das man sich im Basislager selbst aussucht.</summary>
public enum Tagwerk : byte { Frei, Ruhen, WegVorbereiten, LastenTragen, Runde, ZumLager, Gipfelgang, Hinunter, KrankeVersorgen, Flicken, Fernglas, SeilePruefen, Trainieren, Abbauen, AufEigeneFaust, KleineTour, Reden, MutMachen, StreitKlaeren, Besuchen, Schreiben, Zuschauen, Erkunden, Suchen }

/// <summary>Der Auftrag eines Einzelnen für heute.</summary>
/// <param name="Von">Lager, von dem es losgeht, 0 ist das Basislager.</param>
/// <param name="Nach">Lager, zu dem es geht. Nach dem letzten Lager kommt der Gipfel.</param>
/// <param name="Gruppe">Wer dieselbe Zahl hat, geht zusammen. 0 heißt allein im Lager.</param>
/// <param name="Mit">Mit wem er redet, wem er Mut macht oder mit wem er sich verträgt.</param>
/// <param name="Frei">Er hat heute keinen Auftrag und sucht sich das selbst aus.</param>
/// <param name="Leicht">Mit wenig Last, etwa wer oben am Weg arbeiten soll. Sonst nimmt jeder etwas mit hinauf.</param>
public readonly record struct Tagesauftrag(int Wer, Tagwerk Was, int Von, int Nach, int Gruppe = 0, bool Leicht = false, int Mit = 0, bool Frei = false);

/// <summary>Was zwischen zwei Leuten hängen bleibt. Die Werte dafür stehen in der Tabelle der Beziehungen (P130), eingetragen werden sie sofort in <see cref="Beziehungen"/>.</summary>
public enum Folgeart : byte
{
    EgoistischGehandelt, WocheMitgearbeitet, Geredet, StreitGeklaert, UnfaireAuswahl, AbspracheGebrochen, AbspracheGebrochenGutGegangen, Verschwiegen, AufEigeneFaust,
    /// <summary>Es ging gerade noch gut.</summary>
    SchlechtGefuehrt,
    PlatzBekommen, Geholfen, AufgabeZugetraut, AufgabeErledigt, EtappenzielGeschafft, ZielGeschafft, GrossesGeschafft, Zusammengewachsen, SchwererStreit, SchlechtGefuehrtLeicht, SchlechtGefuehrtSchwer, SchlechtGefuehrtFastTot, SchlechtGefuehrtTot,
    /// <summary>An mindestens drei Tagen einer Woche im selben Trupp.</summary>
    GutZusammengearbeitet,
    /// <summary>Jemand im Team ist gestorben, und der Abgebrühte macht einfach weiter. Das nehmen ihm die Mitfühlenden übel (P297).</summary>
    MachtEinfachWeiter,
    /// <summary>Der versprochene Platz ist gehalten worden.</summary>
    WortGehalten,
    AmWetterGescheitert,
    /// <summary>Beim Weitergehen oder Umkehren recht behalten.</summary>
    RechtBehalten,
    AlleInGefahr,
    // FIX-18 B, hinten angehängt, damit alte Spielstände dieselben Nummern behalten
    GescheitertDurchFehler,
    UnglueckVerhindert,
    AufgabeVerpatzt,
    RedetHinein,
}
/// <param name="Wer">Wer es getan oder erlebt hat. Wer von beiden danach anders denkt, steht je Anlass in den Regeln.</param>
/// <param name="Mal">Weniger als 1, wenn einer nur dabei war.</param>
public readonly record struct Beziehungsfolge(DateOnly Tag, int Wer, int Zu, Folgeart Art, double Mal = 1);

/// <summary>Eine Erkundungstour zum besten Aussichtsplatz (P171): zu zweit, höchstens drei Tage, einen davon schauen sie mit dem Fernglas.</summary>
/// <param name="Stunden">Einfacher Weg dorthin.</param>
/// <param name="Tag">Tage, die sie schon unterwegs sind.</param>
/// <param name="Dort">Schlafen sie dort? Dann zählt die Höhe des Platzes zum Anpassen.</param>
public sealed record Erkundung(int Feld, double Hoehe, double Stunden, int Tag = 0, bool Geschaut = false, bool Dort = false);

/// <summary>Einer in der Expedition.</summary>
public sealed class Expeditionsteilnehmer
{
    public Mitglied M { get; }
    public bool Hochtraeger { get; init; }
    public bool Versprochen { get; init; }
    /// <summary>Er zahlt als Gast einer Firma und bekommt dafür seinen Versuch (EICHEN-N).</summary>
    public bool Gast { get; init; }
    /// <summary>An diesem Tag kam er von seinem letzten Gipfelversuch zurück, und so viele hat er hinter sich.</summary>
    public int LetzterAngriff { get; internal set; } = -99; public int Angriffe { get; internal set; }
    /// <summary>Er will auf dieser Expedition nicht mehr zum Gipfel, hilft aber weiter mit.</summary>
    public bool HatGenug { get; internal set; }
    /// <summary>Nach dem ersten Gipfel hat der Leiter ihm auf seine Frage noch einen Versuch erlaubt.</summary>
    public bool Erlaubt { get; internal set; }
    public bool Gefragt { get; internal set; }
    /// <summary>Auf welcher Etappe es ihn zuletzt erwischt hat.</summary>
    public int? Unfallort { get; set; }
    public Bergaufgabe Rolle { get; internal set; }
    public int Trupp { get; internal set; }
    /// <summary>0 ist das Basislager, danach die Lager von unten nach oben.</summary>
    public int Wo { get; internal set; }
    /// <summary>So viele Tage Pause hat er noch.</summary>
    public int Pause { get; internal set; }
    /// <summary>So viele Stunden war er heute schon auf den Beinen. Der Rest des Tages ist Ruhe.</summary>
    public double Unterwegs { get; internal set; }
    /// <summary>Ein enger Freund ist gestorben. Vor diesem Tag geht er nicht wieder hinauf (P178).</summary>
    public int TrauertBis { get; internal set; }
    public int Lasten { get; internal set; }
    /// <summary>So viele Lasten hat er hoch oben getragen, seit er zuletzt unten ausgeruht hat.</summary>
    public int ObenHintereinander { get; internal set; }
    /// <summary>Runden zum Anpassen, die er schon hinter sich hat.</summary>
    public int Runden { get; internal set; }
    public Tagwerk Heute { get; internal set; }
    public bool WarOben { get; internal set; }
    /// <summary>Die höchste Stelle, die er wirklich betreten hat, und ihr Feld, -1 ohne Karte (FIX-13, Fund 5).</summary>
    public (double Hoehe, int Feld) Hoechstes { get; internal set; } = (0, -1);
    /// <summary>Nach Hause gegangen oder im Basislager fertig mit dieser Expedition.</summary>
    public bool Heim { get; internal set; }
    /// <summary>Er macht oben nicht mehr mit, bleibt aber da.</summary>
    public bool BleibtUnten { get; internal set; }
    /// <summary>Weiß der Leiter, dass er höhenkrank ist?</summary>
    public bool Bekannt { get; internal set; }
    public double KrankGestern { get; internal set; }
    public bool Enttaeuscht { get; internal set; }
    /// <summary>Tage in Folge, an denen es oben nichts zu essen und kein Gas gab.</summary>
    public int OhneEssen { get; internal set; }
    /// <summary>Er ist von Beruf Arzt und behandelt wie mit Überleben 9 (P120).</summary>
    public bool ArztVonBeruf { get; init; }
    /// <summary>Was er an ruhigen Tagen tut, das Erste, was heute geht (P119). Leer heißt ausruhen.</summary>
    public List<Tagwerk> Dauerliste { get; } = new();
    /// <summary>Halbe Tage, die er hier trainiert und geschrieben hat. Was sie bringen, rechnet das Leben zuhause.</summary>
    public double Trainingstage { get; internal set; }
    public double Schreibtage { get; internal set; }
    /// <summary>Wo er zuletzt gemeldet war und wann, so weit es im Basislager bekannt ist.</summary>
    public int GemeldetWo { get; internal set; }
    public int GemeldetAm { get; internal set; }
    /// <summary>Wo die Figur des Spielers ihn zuletzt mit eigenen Augen gesehen hat.</summary>
    public (int Wo, int Tag)? Gesehen { get; internal set; }
    /// <summary>Er ist auf dem Anmarsch zurückgeblieben und kommt erst an diesem Tag, sonst null.</summary>
    public DateOnly? KommtAm { get; internal set; }
    /// <summary>Der Arzt wollte ihn hinunterschicken, der Leiter hat es nicht getan.</summary>
    public bool RatUebergangen { get; internal set; }
    /// <summary>Ihm fehlt etwas, ohne das er nicht auf den Gletscher kann, und niemand hat es übrig.</summary>
    public bool OhneAusruestung { get; internal set; }
    /// <summary>Er kam nicht an, und niemand weiß, wo er ist. Sonst null.</summary>
    public Vermisst? Vermisst { get; internal set; }
    /// <summary>Er ist gestorben, und das Team weiß es.</summary>
    internal bool TotBekannt;
    /// <summary>Er ist gerade auf einer Erkundungstour, sonst null.</summary>
    public Erkundung? Erkundet { get; internal set; }
    internal int ZuletztGedrueckt = -99, Gepflegt;
    /// <summary>Wann und wo er gestorben ist, für den Bericht. Feld −1, wenn keiner den Ort kennt.</summary>
    public Tourvorfall? Tod { get; set; }
    internal int ZuletztGeredet = -99, RundeZiel = -1, RundeNaechte, Mitgearbeitet; internal bool Schwieg, BehaeltEs;
    public int Nummer => M.Nummer; public bool Da => M.Lebt && !Heim && KommtAm is null && Vermisst is null;
    public Expeditionsteilnehmer(Mitglied m) { M = m; }
    /// <summary>Ist gerade auf dem Nachbarberg, um sich anzupassen (F25).</summary>
    public bool AmNachbarn { get; internal set; }

    internal JsonObject Speichern(Func<Mitglied, JsonObject> mitglied) => new()
    {
        ["m"] = mitglied(M), ["tod"] = Tod is { } td ? new JsonArray(td.Feld, td.Tag.DayNumber, td.Uhr, (int)td.Grund, (int)td.Halt, td.TiefeM) : null, ["ht"] = Hochtraeger, ["versprochen"] = Versprochen, ["zahlen"] = new JsonArray((int)Rolle, Trupp, Wo, Pause, Lasten, Runden, (int)Heute, ZuletztGeredet, RundeZiel, RundeNaechte, Mitgearbeitet, OhneEssen, ObenHintereinander, LetzterAngriff, Angriffe), ["krank"] = KrankGestern, ["trauert"] = TrauertBis, ["ja"] = new JsonArray(WarOben, Heim, BleibtUnten, Bekannt, Enttaeuscht, Schwieg, ArztVonBeruf, RatUebergangen, OhneAusruestung, TotBekannt, BehaeltEs, Gast, HatGenug, Erlaubt, Gefragt),
        ["nachbar_weg"] = AmNachbarn, ["liste"] = new JsonArray(Dauerliste.Select(d => (JsonNode?)(int)d).ToArray()), ["lager"] = new JsonArray(Trainingstage, Schreibtage), ["hoch"] = new JsonArray(Hoechstes.Hoehe, Hoechstes.Feld), ["gemeldet"] = new JsonArray(GemeldetWo, GemeldetAm, ZuletztGedrueckt, Gepflegt), ["gesehen"] = Gesehen is { } gs ? new JsonArray(gs.Wo, gs.Tag) : null, ["kommt"] = KommtAm?.DayNumber, ["erkundet"] = Erkundet is { } e ? new JsonArray(e.Feld, e.Hoehe, e.Stunden, e.Tag, e.Geschaut ? 1 : 0, e.Dort ? 1 : 0) : null,
    };
    internal static Expeditionsteilnehmer Laden(JsonObject o, Func<JsonObject, Mitglied> mitglied)
    {
        var z = o["zahlen"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); var j = o["ja"]!.AsArray().Select(x => x!.GetValue<bool>()).ToArray();
        var x = new Expeditionsteilnehmer(mitglied(o["m"]!.AsObject())) { ArztVonBeruf = j.Length > 6 && j[6], RatUebergangen = j.Length > 7 && j[7], OhneAusruestung = j.Length > 8 && j[8], TotBekannt = j.Length > 9 && j[9], BehaeltEs = j.Length > 10 && j[10], Gast = j.Length > 11 && j[11], HatGenug = j.Length > 12 && j[12], Erlaubt = j.Length > 13 && j[13], Gefragt = j.Length > 14 && j[14], LetzterAngriff = z.Length > 13 ? z[13] : -99, Angriffe = z.Length > 14 ? z[14] : 0, Hochtraeger = o["ht"]!.GetValue<bool>(), Versprochen = o["versprochen"]!.GetValue<bool>(), Rolle = (Bergaufgabe)z[0], Trupp = z[1], Wo = z[2], Pause = z[3], Lasten = z[4], Runden = z[5], Heute = (Tagwerk)z[6], ZuletztGeredet = z[7], RundeZiel = z[8], RundeNaechte = z[9], Mitgearbeitet = z[10], OhneEssen = z[11], ObenHintereinander = z.Length > 12 ? z[12] : 0, KrankGestern = o["krank"]!.GetValue<double>(), WarOben = j[0], Heim = j[1], BleibtUnten = j[2], Bekannt = j[3], Enttaeuscht = j[4], Schwieg = j[5], TrauertBis = o["trauert"]?.GetValue<int>() ?? 0 };
        if (o["tod"] is JsonArray td) x.Tod = new(x.Nummer, Vorfallart.Tot, td[0]!.GetValue<int>(), DateOnly.FromDayNumber(td[1]!.GetValue<int>()), td[2]!.GetValue<double>(), x.M.Koerper.Ursache, (Bewegung.Sturzgrund)td[3]!.GetValue<int>(), (Bewegung.Sturzhalt)td[4]!.GetValue<int>(), td[5]!.GetValue<double>());
        if (o["liste"] is JsonArray li) x.Dauerliste.AddRange(li.Select(d => (Tagwerk)d!.GetValue<int>())); if (o["lager"] is JsonArray la) (x.Trainingstage, x.Schreibtage) = (la[0]!.GetValue<double>(), la[1]!.GetValue<double>());
        if (o["nachbar_weg"] is { } nw) x.AmNachbarn = nw.GetValue<bool>(); if (o["hoch"] is JsonArray ho) x.Hoechstes = (ho[0]!.GetValue<double>(), ho[1]!.GetValue<int>()); if (o["gemeldet"] is JsonArray ge) (x.GemeldetWo, x.GemeldetAm, x.ZuletztGedrueckt, x.Gepflegt) = (ge[0]!.GetValue<int>(), ge[1]!.GetValue<int>(), ge[2]!.GetValue<int>(), ge[3]!.GetValue<int>()); if (o["gesehen"] is JsonArray gs) x.Gesehen = (gs[0]!.GetValue<int>(), gs[1]!.GetValue<int>()); if (o["kommt"] is { } ka) x.KommtAm = DateOnly.FromDayNumber(ka.GetValue<int>()); if (o["erkundet"] is JsonArray er) x.Erkundet = new(er[0]!.GetValue<int>(), er[1]!.GetValue<double>(), er[2]!.GetValue<double>(), er[3]!.GetValue<int>(), er[4]!.GetValue<int>() == 1, er[5]!.GetValue<int>() == 1); return x;
    }
}

/// <summary>Ein Lager der Expedition und was darin liegt.</summary>
public sealed class Expeditionslager
{
    public required int Feld { get; init; }
    public required double Hoehe { get; init; }
    /// <summary>Tage Arbeit am Weg hierher, die schon getan sind.</summary>
    public double Weg { get; internal set; }
    public bool Steht { get; internal set; }
    /// <summary>Zelte, Seile und Material in kg. Das Basislager hat, was gekauft wurde.</summary>
    public double MaterialKg { get; internal set; }
    public double Rationen { get; internal set; }
    public double Flaschen { get; internal set; }
    /// <summary>Lasten, die unterwegs hierher liegen geblieben sind, jede Sorte für sich (FIX-13, Fund 41).</summary>
    public (double MaterialKg, double Rationen, double Flaschen) Depot { get; internal set; }
    /// <summary>So weit war der Weg hierher schon vorbereitet, bevor ein neuer Abschnitt dazwischenkam. Das Zelt steht noch. 0 heißt, das gilt hier nicht.</summary>
    internal double WegVorher { get; set; }
    /// <summary>Tag, seit dem das älteste Essen hier liegt, 0 ohne Essen (FIX-15, F9).</summary>
    internal int EssenSeit { get; set; }
    /// <summary>So viele Kilo hat der Wind hier geholt, seit zuletzt jemand da war.</summary>
    internal double Verweht { get; set; }
    /// <summary>Steht oder liegt hier etwas, oder ist am Weg hierher schon gearbeitet worden?</summary>
    public bool Belegt => Steht || Weg > 0 || WegVorher > 0 || MaterialKg + Rationen + Flaschen > 1e-9 || Depot != default;
    /// <summary>Alles, was hier und auf dem Weg hierher liegt, gehört ab jetzt zu diesem Lager.</summary>
    internal void GibAn(Expeditionslager an)
    {
        an.MaterialKg += MaterialKg + Depot.MaterialKg; an.Rationen += Rationen + Depot.Rationen; an.Flaschen += Flaschen + Depot.Flaschen; MaterialKg = Rationen = Flaschen = 0; Depot = default;
    }
    /// <summary>Tage, seit jemand die Seile auf dem Weg hierher geprüft hat.</summary>
    public int SeileSeit { get; internal set; }
    /// <summary>Seit der letzten Prüfung hat es dort gestürmt, viel geschneit oder eine Lawine gegeben, oder jemand hat im Vorbeigehen einen Schaden gesehen. Dann wird geprüft, ohne die Woche abzuwarten (FIX-13, Fund 59).</summary>
    public bool SeileFraglich { get; internal set; }
    /// <summary>Was der Leiter oder der Betroffene zum beschädigten Seil gesagt hat, und wann (F32).</summary>
    public Seilwahl Seilwahl { get; internal set; } public int SeilwahlTag { get; internal set; }
    /// <summary>Einheiten Medizin (P326).</summary>
    public int Medizin { get; internal set; }
    /// <summary>Was unten zuletzt über dieses Lager bekannt war: an welchem Tag, wie viele Rationen, wie viele Leute, ob es stand.</summary>
    public (int Tag, double Rationen, int Leute, bool Stand) Gemeldet { get; internal set; }

    internal JsonObject Speichern() { var o = new JsonObject { ["feld"] = Feld, ["hoehe"] = Hoehe, ["steht"] = Steht, ["was"] = new JsonArray(Weg, MaterialKg, Rationen, Flaschen, Depot.MaterialKg, Depot.Rationen, Depot.Flaschen, WegVorher, SeileFraglich ? 1.0 : 0.0), ["seile"] = SeileSeit, ["medizin"] = Medizin, ["gemeldet"] = new JsonArray(Gemeldet.Tag, Gemeldet.Rationen, Gemeldet.Leute, Gemeldet.Stand ? 1 : 0) }; if (Seilwahl != Seilwahl.Dranhaengen) o["seilwahl"] = new JsonArray((int)Seilwahl, SeilwahlTag); if (EssenSeit > 0) o["essen_seit"] = EssenSeit; if (Verweht > 0) o["verweht"] = Verweht; return o; }
    internal static Expeditionslager Laden(JsonObject o) { var w = o["was"]!.AsArray().Select(x => x!.GetValue<double>()).ToArray(); var seil = o["seilwahl"] as JsonArray; return new() { Seilwahl = (Seilwahl)(seil?[0]!.GetValue<int>() ?? 0), SeilwahlTag = seil?[1]!.GetValue<int>() ?? 0, Feld = o["feld"]!.GetValue<int>(), Hoehe = o["hoehe"]!.GetValue<double>(), Steht = o["steht"]!.GetValue<bool>(), Weg = w[0], MaterialKg = w[1], Rationen = w[2], Flaschen = w[3], Depot = (w[4], w.Length > 5 ? w[5] : 0, w.Length > 6 ? w[6] : 0), WegVorher = w.Length > 7 ? w[7] : 0, SeileFraglich = w.Length > 8 && w[8] > 0, SeileSeit = o["seile"]!.GetValue<int>(), Medizin = o["medizin"]?.GetValue<int>() ?? 0, EssenSeit = o["essen_seit"]?.GetValue<int>() ?? 0, Verweht = o["verweht"]?.GetValue<double>() ?? 0, Gemeldet = o["gemeldet"] is JsonArray g ? (g[0]!.GetValue<int>(), g[1]!.GetValue<double>(), g[2]!.GetValue<int>(), g[3]!.GetValue<int>() == 1) : default }; }
}

/// <summary>Wie eine Etappe an einem Tag aussieht, so wie es die Leute erwarten.</summary>
/// <param name="Stunden">Hinauf ohne Last für einen gewöhnlichen Kletterer.</param>
/// <param name="Chance">Dass es einen auf dem Hin- und Rückweg schwer erwischt.</param>
/// <param name="Tot">Wie viele davon es nicht überleben, 0 bis 1.</param>
/// <param name="Schwerste">Der schwerste Wert.</param>
/// <param name="Steil">Anteil der Zeit, in dem man am Fixseil klettert statt zu gehen.</param>
/// <param name="Gefroren">So viele der Stunden hinauf sind es bis hinter die letzte Stelle, die gefroren sein sollte, also Eisbruch und Lawinenhänge (P176). 0, wenn es keine gibt.</param>
public readonly record struct Etappenblick(double Stunden, double StundenHinunter, double Chance, double Tot, double Schwerste, bool Eis, Bewegung.Unfallursache Ursache, double Steil = 0, double Gefroren = 0, double[]? Anteile = null)
{
    /// <summary>Was einem gewöhnlichen, ausgeruhten Kletterer allein hinauf und allein hinunter droht, null, wenn der Berg es nicht trennt.</summary>
    public Wegblick? Hin { get; init; } public Wegblick? Her { get; init; }
    /// <summary>Stunden hinauf für einen mit diesem Tempo. Gute Ausdauer macht nur das Gehen schneller, wie lange er klettert, hängt an seinem Können (EICHEN-D, Punkt 20).</summary>
    public double Auf(double tempo) => Schnell ? Stunden : Stunden * Dehnt(tempo, Klettert);
    public double Ab(double tempo) => Schnell ? StundenHinunter : StundenHinunter * Dehnt(tempo, KlettertAb);
    /// <summary>Ein langer Zug mit leichtem Gepäck in schneller Gangart (Punkt 21). Die Zeiten gelten schon für genau diese Leute.</summary>
    public bool Schnell { get; init; }
    /// <summary>Eine Firma hat hier schon Seile gelegt und gespurt (P166, FIX-16).</summary>
    public bool Hergerichtet { get; init; }
    /// <summary>Welche Stellen des Wegs die Etappe abdeckt, die erste und die hinter der letzten.</summary>
    public int AbStelle { get; init; } public int BisStelle { get; init; }
    /// <summary>Wie oft auf dieser Etappe ein angeschlagenes Fixseil unter einem reißt und das schwer ausgeht, je Durchgang, und wie viele davon sterben (P99, EICHEN-F).</summary>
    public double Riss { get; init; } public double RissTot { get; init; }
    private static double Dehnt(double tempo, double klettert) => tempo * (1 - Math.Clamp(klettert, 0, 1)) + Math.Max(1, tempo) * Math.Clamp(klettert, 0, 1);
    /// <summary>Anteil der Zeit an Kletterstellen, hinauf und hinunter.</summary>
    public double Klettert { get; init; }
    public double KlettertAb { get; init; }
    /// <summary>Der schwerste Wert, wenn man an den Felsstellen Haken nimmt, 0 ohne Angabe.</summary>
    public double Haken { get; init; }
    /// <summary>Das schwerste Pendel, 0 ohne. Das übt man so oft, bis es klappt.</summary>
    public double Pendel { get; init; }
    /// <summary>Die Stufe der Lawine, die auf dieser Etappe heute am ehesten kommt (LAWINEN L5 Punkt 9).</summary>
    public Lawinenstufe Lawinenstufe { get; init; }
    /// <summary>Worauf sie beim Gehen heute treten, hinauf und hinunter. null heißt, der Berg weiß es nicht.</summary>
    public Schneeteil[]? SchneeHin { get; init; } public Schneeteil[]? SchneeHer { get; init; }
    /// <summary>Hängen hier Seile an den steilen Stellen? Dann zählt das eigene Können beim Klettern nicht.</summary>
    public bool Seile { get; init; }
    /// <summary>Woran es liegt, wenn es einen trifft: gewürfelt nach den Anteilen von Sturz, Stein, Eis, Lawine, Spalte und Blitz, nicht immer das häufigste (EICHEN-B).</summary>
    public Bewegung.Unfallursache Zieh(double wurf) { if (Anteile is null) return Ursache; double x = wurf * Anteile.Sum(); for (int k = 0; k < Anteile.Length; k++) if ((x -= Anteile[k]) < 0) return (Bewegung.Unfallursache)k; return Ursache; }
}

/// <summary>Ein Teil einer Etappe mit demselben Boden unter den Füßen: wie tief sie einsinken, ob eine Spur da ist und welchen Anteil der Gehzeit es ausmacht (EICHEN-N Punkt 5).</summary>
public readonly record struct Schneeteil(Schneestufe Tief, bool Spur, Bewegung.Untergrund Boden, double Anteil);

/// <summary>Eine Richtung einer Etappe.</summary>
/// <param name="Droht">Wie oft es einen trifft, nach Sturz, Stein, Eis, Lawine, Spalte und Blitz.</param>
/// <param name="Tot">Wie oft es dann tödlich ausgeht.</param>
/// <param name="Summe">Wie viel besser der gewöhnliche Kletterer dort im Schnitt ist, wo man stürzen kann.</param>
/// <param name="Abzug">Was ihm Höhe und Müdigkeit dabei schon nehmen.</param>
/// <param name="Koennen">Sein Können im Fels oder Eis.</param>
public sealed record Wegblick(double[] Droht, double Tot, double Summe, double Abzug, double Koennen)
{
    /// <summary>Wievielmal so oft einer stürzt, dem so viele Punkte fehlen.</summary>
    public required Func<double, double> Sturz { get; init; }
    /// <summary>Wie oft einer beim Gehen am steilen Firnhang ausrutscht und nicht mehr bremsen kann, dem gegenüber dem gewöhnlichen Kletterer so viele Punkte fehlen. null, wo es keinen gibt.</summary>
    public Func<double, double>? Rutscht { get; init; }
    public double HangAbzug { get; init; }
}

/// <summary>Was die Expedition vom Berg und vom Wetter braucht.</summary>
/// <summary>Was vom Wetter aufhält.</summary>
public enum Wetterhindernis : byte { Nichts, Wind, Niederschlag, Sicht }
public interface IExpeditionsberg
{
    /// <summary>Die Etappe für einen, der das Seil nicht benutzt. Ohne eigene Rechnung wie mit Seil.</summary>
    Etappenblick OhneSeil(int von, DateOnly tag, bool flasche) => Etappe(von, tag, flasche);
    Phase Wetter(DateOnly tag);
    /// <summary>Hat eine Firma diesen Weg heute hergerichtet? Dann hängen Seile bis oben, und es gibt eine Spur (P166, FIX-16).</summary>
    bool Hergerichtet(DateOnly tag) => false;
    /// <summary>Was die Firma heute Morgen macht: Seile legen und ausbessern, an guten Tagen eine Spur treten.</summary>
    void RichtetHer(DateOnly tag) { }
    /// <summary>Was an diesem Tag dort oben gegen das Gehen spricht. Wolken allein halten keinen auf (FIX-13).</summary>
    Wetterhindernis Hindert(int lager, DateOnly tag) => Wetter(tag) == Phase.Gut ? Wetterhindernis.Nichts : Wetterhindernis.Wind;
    /// <summary>Jemand ist diese Etappe gegangen, so weit: Im Schnee ist jetzt eine Spur.</summary>
    void Tritt(int etappe, double anteil, DateOnly tag, double uhr) { }
    /// <summary>So viel schneit es an diesem Tag auf diesem Feld.</summary>
    double NeuschneeCm(int feld, DateOnly tag) => 0;
    /// <summary>Diese Leute prüfen die Seile bis zu diesem Lager und bessern aus, was sie finden. Gibt, wie viele Schäden sie fanden und ob Stücke fehlten oder begraben waren.</summary>
    /// <summary>Sucht die Seile ab und bessert aus. Ausbessern dauert halb so lang wie neu legen (FIX-15, F16).</summary>
    (int Schaeden, bool Fort, double Stunden, bool Offen) PruefeSeile(IReadOnlyList<Mitglied> leute, int lager, DateOnly tag, double hoechstens = double.MaxValue) => (0, false, 0, false);
    /// <summary>Sieht einer von ihnen im Vorbeigehen, dass an den Seilen etwas nicht stimmt?</summary>
    bool SiehtSchaden(IReadOnlyList<Mitglied> leute, int lager, DateOnly tag) => false;
    /// <summary>Diesen Weg ist er jetzt gegangen, von einem Lager zum nächsten. Seine Karte kennt danach die Stellen, die Felder daneben und was man von oben sieht (FIX-13, Fund 35).</summary>
    void Gegangen(Mitglied wer, int von, int bis, DateOnly tag) { }
    /// <summary>Fällt ihm auf dieser Etappe etwas hinunter? Gibt das Teil (FIX-13, Fund 47).</summary>
    string? Verliert(Mitglied wer, Etappenblick b, DateOnly tag, Zufall wurf) => null;
    /// <summary>Endet die Route weit unter dem Gipfel? Dann haben sie oben die Route geschafft, nicht den Berg (FIX-13).</summary>
    bool OhneGipfel => false;
    IReadOnlyList<Phase> Vorhersage(DateOnly heute, int tage, double risikoeinschaetzung);
    /// <summary>Dasselbe für das Gipfelteam: Ab dem Gipfeltag zählt auch der Sturm, der oben angesagt ist.</summary>
    IReadOnlyList<Phase> Gipfelvorhersage(DateOnly heute, int tage, int gipfeltag, double risikoeinschaetzung) => Vorhersage(heute, tage, risikoeinschaetzung);
    /// <param name="von">Lager, in dem es losgeht, 0 ist das Basislager. Vom letzten geht es zum Gipfel.</param>
    Etappenblick Etappe(int von, DateOnly tag, bool flasche);
    /// <summary>Von diesem Lager zum Gipfel und zurück in einem schnellen Zug, mit genau diesen Leuten (Punkt 21). null, wenn es so nicht geht.</summary>
    Etappenblick? Schnell(int von, IReadOnlyList<Mitglied> leute, DateOnly tag, double los, bool flasche) => null;
    /// <summary>Wievielmal so oft Sturz, Stein, Eis und Lawine treffen, wenn der Beste am Seil so gut einschätzt (EICHEN-E).</summary>
    double Augen(Gefahrensorte was, double risiko) => 1;
    /// <summary>Erfasst eine Lawine dieser Stufe einen auf der Etappe, dann so oft auch jeden seiner Begleiter.</summary>
    double Begleiter(Lawinenstufe stufe) => .5;
    /// <summary>Wie viel von der Gefahr er beim Entscheiden vor sich sieht (EICHEN-I Punkt 10).</summary>
    double Sieht(double risiko) => 1;
    /// <summary>Wievielmal so oft es in eine Spalte geht, wenn der Beste am Seil so gut einschätzt. Die Etappen rechnen mit Risikoeinschätzung 5 (EICHEN-I).</summary>
    double SpalteBlick(double risiko) => 1;
    /// <summary>So viele Stunden vorher merkt, wer so einschätzt, dass das Wetter umschlägt. Üblich sind 2 (EICHEN-I).</summary>
    double MerktStunden(double risiko) => 2;
    /// <summary>Stürmt es am Gipfel, obwohl der Himmel klar ist? Dann bleibt die Gipfelgruppe im Zelt.</summary>
    bool ObenSturm(DateOnly tag) => false;
    /// <summary>Stürmt es zu dieser Stunde am Gipfel? Das Wetter kann umschlagen, während sie unterwegs sind.</summary>
    bool ObenSturm(DateOnly tag, double stunde) => false;
    /// <summary>Das Wetter dort oben an diesem Tag.</summary>
    Umgebung Luft(double hoehe, DateOnly tag, double stunde);
    /// <summary>Hat eine Lawine, Eis oder eine Wechte das Lager auf diesem Feld weggerissen? Danach ist der Platz wieder frei.</summary>
    bool Verschuettet(int feld, DateOnly tag) => false;
    /// <summary>Dieses Lager gibt es nicht mehr. Aus den beiden Etappen davor und dahinter wird eine.</summary>
    void OhneLager(int lager) { }
    /// <summary>Über diesem Lager hängen keine Seile, dort nimmt die Gipfelgruppe ihr Zelt mit.</summary>
    void SeileNurBis(int lager) { }
    /// <summary>Auch über dem letzten Lager hängen jetzt Seile an den steilen Stellen.</summary>
    void SeileZumGipfel(bool liegen) { }
    /// <summary>Wie oft eine Lawine oder Eis in einer Nacht über dieses Feld kommt, auf dem ein Lager steht (EICHEN-Q).</summary>
    /// <param name="nochSchneeCm">So viel Schnee käme bis dahin noch dazu.</param>
    double LagerDroht(int feld, DateOnly tag, double nochSchneeCm = 0) => 0;
    /// <summary>Lager, die in dieser Nacht zerstört wurden, ab 1.</summary>
    IEnumerable<int> Zerstoert(DateOnly tag, IReadOnlyList<Expeditionslager> lager, Zufall w);
    /// <summary>Was einem geschieht, der in dem Lager schlief, das gerade weggerissen wurde. null, wenn nur die Zelte im Sturm brachen.</summary>
    (Bewegung.Unfallursache Woran, Bewegung.Unfallfolge Folge)? ImLager(int lager, int leute, Zufall w) => null;
    /// <summary>Der Weg zu diesem Lager ist fertig, an den steilen Stellen hängen jetzt Seile, oder sie sind gerade ausgebessert worden.</summary>
    void Vorbereitet(int lager, DateOnly tag) { }
    /// <summary>Einer schaut einen Tag lang mit dem Fernglas hinauf und trägt es in seine Karte ein (P104, P110). Gibt, wie viele Felder er gesehen hat, 0 bei schlechter Sicht oder ohne Karte.</summary>
    int Fernglas(Mitglied wer, int lager, DateOnly tag) => 0;
    /// <summary>Einer schaut vom Lager aus einen Tag lang zu, wie oft etwas abgeht (P221). Gibt, wie viele Tage er das von dort schon getan hat.</summary>
    int Zuschauen(Mitglied wer, int lager, DateOnly tag) => 0;
    int Zugeschaut(Mitglied wer, int lager) => 0;
    /// <summary>Welcher Anteil der Strecke von einem Lager zum nächsten ihm unbekannt ist und wie viel er hinnimmt, beides 0 bis 1 (P168).</summary>
    (double Grau, double Hoechstens) Unbekannt(Mitglied wer, int bis) => (0, 1);
    /// <summary>Die besten Plätze, um sich das Unbekannte an der Linie anzusehen, höchstens drei Tage hin und zurück. Leer, wenn es nichts bringt.</summary>
    IReadOnlyList<Linien.Aussichtsplatz> Aussicht(Mitglied wer, DateOnly tag) => Array.Empty<Linien.Aussichtsplatz>();
    /// <summary>Er steht an diesem Platz und schaut einen Tag mit dem Fernglas. Falsch bei schlechter Sicht.</summary>
    bool SchauVon(Mitglied wer, int feld, DateOnly tag) => false;
    double Hoehe(int feld) => 0;
    // Ein Beben (LAWINEN L6). Auf fernen Touren macht das die Welt, dort bebt es hier nie
    IReadOnlyList<Beben> Beben(DateOnly tag) => Array.Empty<Beben>();
    /// <summary>Der Tag ist vorbei: Was heute auf liegende Seile kam, reißt sie weg.</summary>
    void SeileUeberNacht(DateOnly tag) { }
    /// <summary>Liegen auf der Etappe zu diesem Lager Spalten, über die kein festes Seil führt?</summary>
    bool SpaltenOhneSeil(int lager, DateOnly tag) => false;
    /// <summary>So viele Lawinen hat es am ganzen Berg ausgelöst.</summary>
    int LawinenImBeben(Beben b) => 0;
    /// <summary>Was den Leuten auf diesem Feld dabei passiert, je Person.</summary>
    IReadOnlyList<Bewegung.Unfall>[] ImBeben(Beben b, int feld, bool imLager, IReadOnlyList<Mitglied> leute, Zufall w) => leute.Select(_ => (IReadOnlyList<Bewegung.Unfall>)Array.Empty<Bewegung.Unfall>()).ToArray();
    bool LagerWegImBeben(Beben b, int feld) => false;
    /// <summary>Das Feld, auf dem man nach diesem Anteil der Etappe ist, -1, wenn der Berg das nicht weiß.</summary>
    int FeldAufEtappe(int etappe, double anteil) => -1;
    int PauseNachBeben(Beben b) => 0;
    bool BrichtNachBebenAb(Beben b, Wesen leiter, int nummer) => false;
    /// <summary>Wie die Zelte auf diesem Lagerplatz heute dastehen, null, wenn dort keine stehen.</summary>
    Zeltstand? Zelte(int feld, DateOnly tag) => null;
    /// <summary>Eine Nacht für die Zelte dort (P118). Gibt den Stand davor und danach.</summary>
    /// <param name="flach">Der Letzte hat sie flachgelegt.</param>
    /// <param name="gesichert">Es geht jemand hinaus und spannt nach.</param>
    (Zeltstand? Vorher, Zeltstand? Danach) Nacht(int feld, DateOnly tag, IReadOnlyCollection<Koerper> bewohner, bool flach, bool gesichert = true, int zelte = int.MaxValue) => (null, null);
    bool FlickeZelt(int feld, double ueberleben) => false;
    /// <summary>So viele Tage hält Essen in dieser Höhe (P118).</summary>
    double EssenHaelt(double hoehe) => double.MaxValue;
    /// <summary>Welcher Teil von dem, was hier ohne heiles Zelt liegt, heute davonweht, 0 bis 1 (P118).</summary>
    double Verweht(int feld, DateOnly tag) => 0;
    /// <summary>Die Stellen, in denen dieses Unglück geschah. null, wenn der Berg das nicht weiß.</summary>
    IReadOnlyList<int>? Bahn(int von, DateOnly tag, Bewegung.Unfallursache art, Func<double> wurf) => null;
    /// <summary>So viele Tage hält man eine Stelle danach für gefährlicher, dieselbe Regel wie auf der Tour (FIX-15, F30).</summary>
    /// <summary>Ein Feld auf halbem Weg dieser Etappe, minus 1, wenn es keins gibt.</summary>
    int MitteDerEtappe(int von) => -1;
    int Merktage(Bewegung.Unfallursache art) => int.MaxValue;
    /// <summary>Er erfährt von dem Unglück, und seine Karte merkt es sich.</summary>
    void Erfahren(Mitglied wer, IReadOnlyList<int> stellen, DateOnly tag, Bewegung.Unfallursache art) { }
    /// <summary>Wie die Fixseile zu diesem Lager aussehen: Sind welche beschädigt, sind welche weg oder begraben (P99)?</summary>
    (bool Beschaedigt, bool Weg) Seile(int lager, DateOnly tag) => (false, false);
}
