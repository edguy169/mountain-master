using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Der Leiter hat nachgerechnet (P342).</summary>
/// <param name="Rest">So viele Tage braucht es nach seiner Schätzung noch.</param>
/// <param name="Uebrig">So viele sind noch da.</param>
public readonly record struct Nachrechnung(int Tag, double Rest, int Uebrig) { public bool Reicht => Rest <= Uebrig; }

// Den Berg kennenlernen: Fernglas, mehrere Tage zuschauen, Erkundungstour (P104, P168, P171, P221). Und alle zwei Wochen nachrechnen, ob die Zeit reicht (P342)
public sealed partial class Expedition
{
    /// <summary>Regeln zum Beobachten (P171, P225). Ohne sie schaut nur jemand mit dem Fernglas, wenn es aufklart.</summary>
    public Umplanen? Umplanen { get; set; }
    /// <summary>Länger bringt das Zuschauen nichts Neues (P221).</summary>
    public int ZuschauenBis => Umplanen is { } u ? (int)u.ZuschauenHoechstens : 0;
    public const int ErkundenBis = 3, NachrechnenAlle = 14;

    private readonly HashSet<int> _geschaut = new();         // Lagerplätze, von denen seit dem letzten schlechten Wetter jemand hinaufgeschaut hat
    private int _spaehtFuer, _spaeht; private bool _erkundet;   // für welches Lager, wie viele Tage schon, war dafür schon jemand auf Erkundung

    // ---- Was der Leiter will --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Bleiben sie noch unten und schauen, oder gehen sie hinauf und bauen das nächste Lager (P171, P225)? Es zählt nur, was der Leiter weiß.</summary>
    public Untenbleiben Unten()
    {
        int s = NaechstesLager; if (Umplanen is not { } u || s > Letztes) return Untenbleiben.HochgehenUndBauen; var (grau, hoechstens) = Berg.Unbekannt(Chef.M, s);
        int schon = Da.Where(x => x.Wo == s - 1).Select(x => Berg.Zugeschaut(x.M, x.Wo)).DefaultIfEmpty(0).Max(); return u.Unten(grau, hoechstens, _ungefaehrlich == 0, Math.Max(schon, _spaehtFuer == s ? _spaeht : 0));
    }
    /// <summary>
    /// Weiß er zu wenig über die Strecke, wartet die Seilgruppe, solange sich noch etwas herausfinden lässt. ANNAHME: Hat von dort unten schon jemand geschaut und bringt auch eine Erkundungstour nichts mehr, gehen sie trotzdem, denn den Rest sieht man erst beim Hinaufgehen.
    /// </summary>
    private bool SchautErst(Untenbleiben u)
    {
        if (u != Untenbleiben.Fernglas) return false; int s = NaechstesLager; if (Da.Any(x => x.Erkundet is not null)) return true;
        return Da.Any(x => x.Wo == s - 1) && !_geschaut.Contains(Lager[s - 1].Feld) || KannErkunden(s);
    }
    private bool KannErkunden(int s) => s == 1 && !_erkundet && _geschaut.Contains(Lager[0].Feld) && Da.Count(KannMit) >= 2 && Berg.Aussicht(Chef.M, Heute).Count > 0;
    private bool KannMit(Expeditionsteilnehmer x) => x.Da && !x.Hochtraeger && x.Wo == 0 && x.Erkundet is null && !x.BleibtUnten && Koerperregeln.Schlimmste(x.M.Koerper) < Stufe.Mittel && x.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh && x.M.Koerper.Energie >= Basislager.KleineTour.EnergieAb;

    /// <summary>Wer heute hinaufschaut (P171): wer am besten einschätzen kann und frei ist. Am Anfang, nach jedem schlechten Wetter wieder und solange der Leiter zu wenig weiß.</summary>
    private void Spaehen(Untenbleiben u, Func<Expeditionsteilnehmer, bool> frei, Dictionary<int, Tagesauftrag> r, ref int gruppe)
    {
        if (Berg.Wetter(Heute) == Phase.Sturm) return; int s = Math.Min(NaechstesLager, Letztes); bool gut = Berg.Wetter(Heute) == Phase.Gut;
        IEnumerable<Expeditionsteilnehmer> Wer(int wo) => Da.Where(t => frei(t) && t.Wo == wo && Fragbar(t) && t.M.Koerper.Energie >= Basislager.AusruhenUnter).OrderByDescending(t => u == Untenbleiben.Zuschauen ? Berg.Zugeschaut(t.M, wo) : 0).ThenByDescending(t => t.M.Koerper.Koennen(Faehigkeit.Risiko));
        if (u == Untenbleiben.Fernglas && s == 1 && KannErkunden(s))
        {
            // Zu zweit, und wer sich noch anpassen muss, geht zuerst mit
            var zwei = Da.Where(t => frei(t) && KannMit(t)).OrderByDescending(BrauchtRunde).ThenBy(t => t.Rolle == Bergaufgabe.WegVorbereiten).ThenByDescending(t => t.M.Koerper.Koennen(Faehigkeit.Risiko)).Take(2).ToArray();
            if (zwei.Length == 2) { gruppe++; foreach (var (t, o) in new[] { (zwei[0], zwei[1]), (zwei[1], zwei[0]) }) r[t.Nummer] = new(t.Nummer, Tagwerk.Erkunden, 0, 0, gruppe, Mit: o.Nummer); }
        }
        if (!gut) return; int oben = Letztes > 0 && u is Untenbleiben.Fernglas or Untenbleiben.Zuschauen ? s - 1 : 0;
        if (u == Untenbleiben.Zuschauen && Wer(oben).FirstOrDefault(t => Berg.Zugeschaut(t.M, oben) < ZuschauenBis) is { } z) { r[z.Nummer] = new(z.Nummer, Tagwerk.Zuschauen, oben, oben); return; }
        bool klar = TagNr < 3 || Berg.Wetter(Heute.AddDays(-1)) != Phase.Gut, fehlt = u == Untenbleiben.Fernglas && !_geschaut.Contains(Lager[oben].Feld);
        if ((klar || fehlt) && (Wer(oben).FirstOrDefault() ?? Wer(0).FirstOrDefault()) is { } f) r[f.Nummer] = new(f.Nummer, Tagwerk.Fernglas, f.Wo, f.Wo);
    }

    // ---- Erkundungstour --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer heute aufbricht, geht zu zweit zum besten Aussichtsplatz, den der Erste kennt. Ohne Begleiter oder ohne Platz bleiben sie da.</summary>
    private void BrichtAuf(Dictionary<int, Tagesauftrag> heute)
    {
        foreach (var a in heute.Values.Where(a => a.Was == Tagwerk.Erkunden && Von(a.Wer).Erkundet is null).OrderBy(a => a.Wer == Leiter ? 0 : 1).ThenBy(a => a.Wer).ToArray())
        {
            var x = Von(a.Wer); if (x.Erkundet is not null) continue; var mit = a.Mit > 0 ? Von(a.Mit) : Da.Where(o => o != x && KannMit(o) && heute.GetValueOrDefault(o.Nummer).Nach == 0).OrderByDescending(BrauchtRunde).ThenByDescending(o => Jetzt(x).Sympathie(Jetzt(o))).FirstOrDefault();
            if (mit is null || mit == x || !KannMit(mit) || KannHeute(x.Nummer, Tagwerk.Erkunden, mit.Nummer) != Lagergrund.Geht) { heute[x.Nummer] = a with { Was = Tagwerk.Ruhen, Gruppe = 0 }; if (mit is not null && heute.GetValueOrDefault(mit.Nummer).Was == Tagwerk.Erkunden && mit.Erkundet is null) heute[mit.Nummer] = heute[mit.Nummer] with { Was = Tagwerk.Ruhen, Gruppe = 0 }; continue; }
            var platz = (a.Frei ? Berg.Aussicht(x.M, Heute) : Berg.Aussicht(Chef.M, Heute)).FirstOrDefault() ?? Berg.Aussicht(x.M, Heute)[0]; x.Erkundet = mit.Erkundet = new Erkundung(platz.Feld, Berg.Hoehe(platz.Feld), platz.Stunden); heute[mit.Nummer] = a with { Wer = mit.Nummer, Mit = x.Nummer }; if (!a.Frei) _erkundet = true;
        }
    }
    /// <summary>Ein Tag auf Erkundung: am ersten hin, dann einen Tag schauen, spätestens am dritten sind sie zurück. Ist der Weg kurz, gehen sie nach dem Schauen gleich heim.</summary>
    private void Erkunde(Expeditionsteilnehmer t)
    {
        if (t.Erkundet is not { } e) return; double unten = Lager[0].Hoehe; bool kurz = e.Stunden <= Basislager.TagStunden / 3, krank = Da.Any(o => (o == t || o.Heute == Tagwerk.Erkunden && (o.Erkundet is null || o.Erkundet.Feld == e.Feld)) && (Schwer(o) || o.M.Koerper.Hoehenkrankheit >= 46 || o != t && o.Erkundet is null));
        void Weg(double von, double bis, int a, int b, double uhr) { double h = e.Stunden * Tempo(t) * (bis > von ? 1 : .6); if (h > .05) K.Bewege(t.M.Koerper, new Stueck { Kletterer = t.Nummer, Tag = Heute, Uhr = uhr, Stunden = h, FeldVon = a, FeldBis = b, HoeheVon = von, HoeheBis = bis, Art = Stueckart.Gehen, LastAnteil = .3 }, Berg.Luft((von + bis) / 2, Heute, uhr + h / 2), _w, Meldungen); }
        if (e.Tag == 0) { Weg(unten, e.Hoehe, Lager[0].Feld, e.Feld, 8); t.Erkundet = e with { Tag = 1, Dort = true }; return; }
        // Stürmt es oder ist einer krank, gehen sie sofort zurück
        bool geschaut = e.Geschaut; if (!geschaut && !krank && Berg.Wetter(Heute) != Phase.Sturm && (kurz || e.Tag + 1 < ErkundenBis) && Berg.SchauVon(t.M, e.Feld, Heute)) { geschaut = true; if (t.Nummer != Leiter) Erzaehle(t); }
        if (krank || e.Tag + 1 >= ErkundenBis || e.Geschaut || geschaut && kurz)
        {
            Weg(e.Hoehe, unten, e.Feld, Lager[0].Feld, 13); t.Erkundet = null; if (t.M.Lebt && Da.All(o => o == t || o.Erkundet?.Feld != e.Feld)) Melde("berg.erkundung_zurueck", 16, 0, dazu: Da.Where(o => o == t || heuteErkundet(o)).Select(o => o.Nummer).ToArray()).Mit(("was", geschaut ? "viel_gesehen" : "nichts_gesehen"), ("grund", krank ? "krank" : null), ("tage", e.Tag + 1)); return;
            bool heuteErkundet(Expeditionsteilnehmer o) => o.Heute == Tagwerk.Erkunden;
        }
        t.Erkundet = e with { Tag = e.Tag + 1, Geschaut = geschaut };
    }

    // ---- Weitererzählen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Im Team erzählt man dem Leiter alles, was man gesehen hat, und denen, die im selben Lager auf den Weg nach oben warten (P168). Erzählt ist eine Stufe unsicherer als selbst gesehen.</summary>
    private void Erzaehle(Expeditionsteilnehmer t) { foreach (var o in Da) if (o != t && (o.Nummer == Leiter || o.M.Spieler && o.Wo == t.Wo && t.Erkundet is null || o.Wo == t.Wo && t.Erkundet is null && o.Rolle == Bergaufgabe.WegVorbereiten && !o.Hochtraeger)) Erzaehlt_(t, o); }
    /// <summary>Kann er ihm vom Berg etwas erzählen, was der andere noch nicht wusste?</summary>
    private static bool WeissMehr(Expeditionsteilnehmer wer, Expeditionsteilnehmer wem)
    {
        if (wer.M.Karte is not { } k || wem.M.Karte is not { } z || ReferenceEquals(k, z) || !ReferenceEquals(k.Berg, z.Berg)) return false;
        for (int f = 0; f < k.Berg.N; f++) { byte a = k.Roh(f), b = z.Roh(f); if (Welt.Wissen.Schwer(a) - 1 > Welt.Wissen.Schwer(b) || Welt.Wissen.Gefahr(a) - 1 > Welt.Wissen.Gefahr(b)) return true; } return false;
    }
    private static void Erzaehlt_(Expeditionsteilnehmer wer, Expeditionsteilnehmer wem) { if (wer.M.Karte is { } k && wem.M.Karte is { } z && !ReferenceEquals(k, z) && ReferenceEquals(k.Berg, z.Berg)) z.ErzaehltVon(k); }

    private void SpaehenMorgen()
    {
        if (Berg.Wetter(Heute.AddDays(-1)) != Phase.Gut) _geschaut.Clear();             // neuer Schnee, was sie gesehen haben, stimmt vielleicht nicht mehr (P171)
        int s = NaechstesLager; if (s != _spaehtFuer) { _spaehtFuer = s; _spaeht = 0; _erkundet = false; } if (Unten() == Untenbleiben.Fernglas) _spaeht++;
    }

    // ---- Reicht die Zeit noch? (P342) -------------------------------------------------------------------------------------------------------------------

    /// <summary>Was der Leiter zuletzt ausgerechnet hat. Leitet der Spieler, sieht er es hier und entscheidet selbst.</summary>
    public Nachrechnung? Nachgerechnet { get; private set; }
    /// <summary>Sucht ein kleineres Ziel, für das es noch reicht. null heißt, es gibt keines.</summary>
    public Func<Expedition, Zweitesziel?>? KleineresZiel { get; set; }
    /// <summary>Dorthin gehen sie jetzt, wenn die Expedition mit <see cref="Expeditionsstand.KleineresZiel"/> geendet hat.</summary>
    public Zweitesziel? Neuesziel { get; private set; }

    /// <summary>Alle zwei Wochen rechnet der Leiter nach. Reicht die Zeit nach seiner Schätzung nicht mehr für den Gipfel, sucht er ein kleineres Ziel oder bricht ab. Wie gut er schätzt, hängt an seiner Führung.</summary>
    private void RechneNach()
    {
        if (Endet || TagNr == 0 || TagNr % NachrechnenAlle != 0 || Letztes == 0 || Angriff is not null || Bereit || Leute.Any(l => l.WarOben)) return;
        var n = new Nachrechnung(TagNr, RestTage() * P.Lager.Irrtum(Chef.M.Koerper.Koennen(Faehigkeit.Fuehrung), _w.Uniform(-1, 1)), TageUebrig); Nachgerechnet = n; if (n.Reicht || Chef.M.Spieler) return;
        GibAuf(KleineresZiel?.Invoke(this));
    }
    /// <summary>Der Gipfel geht sich nicht mehr aus: Es wird ein kleineres Ziel oder das Ende. Der Spieler ruft es selbst, wenn er leitet.</summary>
    public void GibAuf(Zweitesziel? neu)
    {
        if (neu is null) { Schluss(Expeditionsstand.ZeitReichtNicht); return; }
        if (Endet) return; Neuesziel = neu; ZiehAb(Expeditionsstand.KleineresZiel); Ereignisse.Add(Bergereignis.Neu("berg.anderes_ziel", Heute, 8, Lager[0].Feld, werte: new object[] { -1 - neu.Feld })); Abschluss();
    }

    private JsonNode SpeichereSpaehen() => new JsonObject { ["geschaut"] = new JsonArray(_geschaut.Order().Select(x => (JsonNode?)x).ToArray()), ["fuer"] = new JsonArray(_spaehtFuer, _spaeht, _erkundet ? 1 : 0), ["rechnung"] = Nachgerechnet is { } n ? new JsonArray(n.Tag, n.Rest, n.Uebrig) : null, ["neu"] = Neuesziel?.Speichern() };
    private void LadeSpaehen(JsonObject? o)
    {
        if (o is null) return; foreach (var x in o["geschaut"]!.AsArray()) _geschaut.Add(x!.GetValue<int>()); var f = o["fuer"]!.AsArray(); (_spaehtFuer, _spaeht, _erkundet) = (f[0]!.GetValue<int>(), f[1]!.GetValue<int>(), f[2]!.GetValue<int>() == 1);
        if (o["rechnung"] is JsonArray r) Nachgerechnet = new(r[0]!.GetValue<int>(), r[1]!.GetValue<double>(), r[2]!.GetValue<int>()); if (o["neu"] is JsonObject n) Neuesziel = Zweitesziel.Laden(n);
    }
}

/// <summary>Ein kleineres Ziel in der Nähe, für das Zeit und Kraft noch reichen (P171, P181, P183).</summary>
/// <param name="Kennung">Der Gipfel im Gelände.</param>
/// <param name="Leute">Wer mitwill und noch genug Kraft hat, mindestens zwei.</param>
public sealed record Zweitesziel(string Kennung, int Feld, IReadOnlyList<int> Felder, double Tage, IReadOnlyList<int> Leute)
{
    internal JsonObject Speichern() => new() { ["ziel"] = Kennung, ["feld"] = Feld, ["felder"] = new JsonArray(Felder.Select(x => (JsonNode?)x).ToArray()), ["tage"] = Tage, ["leute"] = new JsonArray(Leute.Select(x => (JsonNode?)x).ToArray()) };
    internal static Zweitesziel Laden(JsonObject o) => new(o["ziel"]!.GetValue<string>(), o["feld"]!.GetValue<int>(), o["felder"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(), o["tage"]!.GetValue<double>(), o["leute"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray());
}
