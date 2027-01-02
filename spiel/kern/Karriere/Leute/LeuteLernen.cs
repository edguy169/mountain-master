using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>
/// Lernen und Form (WM1.3). Der Spieler lernt jeden Tag, den er trainiert. Bei allen anderen zählt der Alltag pauschal nach Beruf und Touren (P145), gerechnet erst, wenn etwas passiert: am
/// Geburtstag, vor einer Fahrt und bei einer Verletzung.
/// </summary>
public sealed partial class Leutethema
{
    private void VerbindeLernen()
    {
        Auf<AmBergGelernt>(m => Lernt(m.Wer, m.Was));
        Auf<FahrtBeginnt>(m => { foreach (int w in m.Fahrt.Leute) if (K.Bestand.Lebt(w)) HoleNach(w); });
        Auf<FahrtVorbei>(m =>
        {
            foreach (int w in m.Fahrt.Leute)
                if (_person.Finde(w) is { } p && K.Bestand.Lebt(w)) { p.Gerechnet = Tag; p.Unterwegs = Math.Min(200, p.Unterwegs + Math.Max(1, m.Fahrt.BergBis.DayNumber - m.Fahrt.BergAb.DayNumber + 1)); }
        });
        Auf<VomBergZurueck>(m => { if (m.Ergebnis.Route.Length > 0) foreach (int w in m.Ergebnis.Oben) if (K.Bestand.Lebt(w)) Uebt(w, m.Ergebnis.Route, 0); });
        Auf<VermarktungFertig>(m => { if (_person.Finde(m.Wer) is { } p) p.Geschrieben = Math.Round(p.Geschrieben + m.Tage, 2); }); Auf<BerufGewechselt>(m => { if (m.Alt == Bergfuehrer || m.Neu == Bergfuehrer) StelleForm(m.Wer); });
        // Was er im Basislager trainiert hat, sind schon halbe Tage (P119). ANNAHME: Ausdauer, wie zuhause ohne Angabe
        Auf<ImBasislager>(m => { if (m.Trainiert > 0 && K.Bestand.Lebt(m.Wer)) Trainiert(m.Wer, Faehigkeit.Ausdauer, m.Trainiert); });
        K.Kalender.Biete("training", t => Trainiert(t.Wer, Array.IndexOf(Begriffe.FaehigkeitCodes.ToArray(), t.Angabe) is >= 0 and var f ? (Faehigkeit)f : Faehigkeit.Ausdauer, t.Anteil));
        K.Kalender.Biete("erholung", _ => { });       // was der Tag bringt, rechnet LebteTag
    }

    private static readonly string[] GestiegenText =
    {
        "karriere_leute.besser_fels", "karriere_leute.besser_eis", "karriere_leute.besser_ausdauer", "karriere_leute.besser_kraft", "karriere_leute.besser_hoehe", "karriere_leute.besser_ueberleben",
        "karriere_leute.besser_orientierung", "karriere_leute.besser_risiko", "karriere_leute.besser_nerven", "karriere_leute.besser_fuehrung",
    };
    private const string Bergfuehrer = "MOUNTAIN_GUIDE";

    // ---- Dazulernen ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Höher kommt er mit seinem Talent nicht (P55). Ein Elite-Allrounder darf nur vier Neunen haben.</summary>
    private static double Grenze(Kletterer k, Faehigkeit f)
    {
        int g = Hoechstwerte.Fuer(k.Talent, k.Schwerpunkt, f);
        if (g != 9 || k.Talent != Talentstufe.Elite || k.Schwerpunkt != Schwerpunkt.Allrounder || k[f] >= 9) return g;
        int neunen = 0; foreach (byte w in k.Koennen) if (w > Hoechstwerte.FuerAlle) neunen++;
        return neunen >= Hoechstwerte.AllrounderEliteNeunen ? Hoechstwerte.FuerAlle : g;
    }

    private void Dazu(int wer, Faehigkeit f, double punkte, double? schwere, double hoechstens = 10)
    {
        if (punkte <= 0 || _lern.Finde(wer) is not { } l) return;
        var k = Wer(wer);
        double grenze = Math.Min(hoechstens, Grenze(k, f)), vorher = k[f] + l.Rest[(int)f], v = R.Lerne(vorher, punkte, schwere, grenze, k.Talent, k.Schwerpunkt, f);
        if (v <= vorher) return;
        int ganz = (int)(v + 1e-7);
        l.Rest[(int)f] = Math.Clamp(Math.Round(v - ganz, 5), 0, .99999);
        if (ganz == k[f]) return;
        k[f] = Math.Min(10, ganz);
        Melde(new KoennenGestiegen(wer, f, k[f]));
        if (wer == K.Spieler) K.Rueckblick.Trage(Rueckblickteil.Training, TextRef.Von(GestiegenText[(int)f], ("wert", k[f])));
    }

    public void Lernt(int wer, IReadOnlyList<Lernstoff> was)
    {
        if (!K.Bestand.Lebt(wer)) return;
        foreach (var l in was)
        {
            Dazu(wer, l.Faehigkeit, l.Punkte, l.Schwere, l.Hoechstens);
            if (l.Faehigkeit <= Faehigkeit.Kraft && l.Punkte > 0) Halte(wer, l.Faehigkeit, R.TourHaelt);
        }
    }

    public void Trainiert(int wer, Faehigkeit f, double tage)
    {
        if (tage <= 0 || !K.Bestand.Lebt(wer) || KrankBis(wer) is not null || !K.Beziehungen.DarfUeben(wer, f == Faehigkeit.Ausdauer)) return;       // wer verletzt ist oder in der Babypause, kann nicht trainieren
        double bis = R.Daheim(f, Wintermonat(wer));
        if (bis <= 0) return;       // alles andere lernt man draußen
        HatTrainiert(wer);
        Dazu(wer, f, tage * R.PunkteJeTrainingstag, null, bis);
        Halte(wer, f, Math.Min(R.TourHaelt, tage * R.TrainingHaelt), true);
    }

    /// <summary>Der Monat, wie er auf der Nordhalbkugel hieße. Im Süden ist alles um sechs Monate verschoben (P14).</summary>
    private int Wintermonat(int wer) => R.Orte.Lage(Wer(wer).Heimat) is { Breite: < 0 } ? (K.Heute.Month + 5) % 12 + 1 : K.Heute.Month;

    /// <summary>Im Klettergarten geht es auch über das hinaus, was man zuhause lernt (P56). ANNAHME: Ein Tag bringt dort so viele Punkte wie ein Trainingstag. Eis gibt es nur im Winter.</summary>
    public void Klettergarten(int wer, Faehigkeit f, double tage)
    {
        if (tage <= 0 || f > Faehigkeit.Eis || !K.Bestand.Lebt(wer) || KrankBis(wer) is not null || R.Daheim(f, Wintermonat(wer)) <= 0 || !K.Beziehungen.DarfUeben(wer, true)) return;
        HatTrainiert(wer);
        Dazu(wer, f, tage * R.PunkteJeTrainingstag, null);
        Halte(wer, f, Math.Min(R.TourHaelt, tage * R.TrainingHaelt), true);
    }

    // ---- Der Alltag der anderen (P145) ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Rechnet nach, was jemand seit dem letzten Mal zuhause trainiert hat und an kleinen Touren gegangen ist.</summary>
    private void HoleNach(int wer)
    {
        if (_person.Finde(wer) is not { } p) return;
        int tage = Tag - p.Gerechnet;
        if (tage <= 0) return;
        if (wer == K.Spieler || KrankBis(wer) is not null || K.Fahrten.Laufende(wer) is { Stand: not Fahrtstand.Hinreise }) { p.Gerechnet = Tag; return; }
        p.Gerechnet = Tag;
        if (!Klettert(wer) || Rolle(wer) != Leuterolle.Kletterer && K.Bestand[wer].Art != Personenart.Kletterer) return;
        var k = Wer(wer);
        var b = K.Planung.Bedeutung(wer);
        if (K.Ruhm.Stand(wer) == Karrierestand.Halbrente) b = Bedeutung.Hobby;      // ANNAHME: Wer in Halbrente ist, klettert noch so viel wie ein Hobbykletterer
        // Wer schreibt oder Vorträge hält, trainiert in der Zeit nicht (P254, Anfrage 51)
        double schrieb = Math.Round(p.Geschrieben + K.Ruhm.Vermarktungsarbeiten(wer).Sum(a => a.Tage * a.Fertig), 2), davon = Math.Max(0, schrieb - p.Abgezogen); p.Abgezogen = schrieb; double trainiert = R.TrainingstageImJahr(b) * tage / 365.25, uebt = trainiert <= 0 ? 1 : Math.Max(0, 1 - davon / trainiert);
        double jahre = tage / 365.25, berg = R.BergtageImJahr(b) * jahre;
        // Tage auf gerechneten Fahrten zählen schon dort
        int ab = (int)Math.Min(p.Unterwegs, Math.Ceiling(berg)); p.Unterwegs -= ab; berg = Math.Max(0, berg - ab);
        // Was er bei der Arbeit lernt, auch in zwei Hälften
        foreach (var (beruf, zahl) in Arbeitstage(wer, tage))
            foreach (var (f, punkte, schwere) in R.Arbeit(beruf)) for (int h = 0; h < 2; h++) Dazu(wer, f, punkte * zahl / 2, schwere);
        for (int i = 0; i < Begriffe.AnzahlFaehigkeiten; i++)
        {
            var f = (Faehigkeit)i;
            // Ein ganzes Jahr in zwei Hälften, sonst zählt die Schwere, die am Anfang gepasst hat, zu lange
            for (int h = 0; h < 2; h++)
            {
                if (f <= Faehigkeit.Kraft && K.Beziehungen.DarfUeben(wer, f is Faehigkeit.Ausdauer or Faehigkeit.Fels)) Dazu(wer, f, R.TrainingImJahr(b, f) * jahre * uebt / 2, null, R.DaheimImWinter(f));
                if (R.PunkteJeBergtag(f) > 0) Dazu(wer, f, berg / 2 * R.PunkteJeBergtag(f), R.Suchtschwere(b, f, k[f] + _lern[wer].Rest[i]));
            }
        }
        StelleForm(wer);
    }

    // ---- Form (P62) --------------------------------------------------------------------------------------------------------------------------------------------

    private Lernstand Anfangsform(int wer)
    {
        var l = new Lernstand();
        for (int i = 0; i < 4; i++) l.Form[i] = new Form(0, Tag, wer == K.Spieler ? Tag + R.TourHaelt : Form.Immer);
        return l;
    }

    /// <summary>Er tut etwas für diese Fähigkeit. So lange rostet sie nicht ein, und was fehlt, kommt zurück.</summary>
    /// <param name="dazu">Mehrere Trainingstage zählen zusammen, höchstens einen Monat voraus.</param>
    private void Halte(int wer, Faehigkeit f, double tage, bool dazu = false)
    {
        if (_lern.Finde(wer) is not { } l) return;
        int i = (int)f; var x = l.Form[i];
        if (x.Haelt == Form.Immer) return;
        int bis = dazu ? Math.Min(Tag + R.TourHaelt, Math.Max(Tag, x.Haelt) + (int)Math.Ceiling(tage)) : Math.Max(x.Haelt, Tag + (int)tage);
        l.Form[i] = new Form(Math.Round(R.Fehlt(x, i, Tag), 5), Tag, bis);
    }

    /// <summary>
    /// Wer zuhause genug tut, bleibt von selbst in Form: Bergführer in allem, wer ernsthaft klettert auch. Ein Hobbykletterer schafft es bei drei von vieren, das Eis lässt er schleifen,
    /// außer es ist sein Schwerpunkt, dann den Fels.
    /// </summary>
    private void StelleForm(int wer)
    {
        if (_lern.Finde(wer) is not { } l || KrankBis(wer) is not null) return;
        bool fuehrer = K.Geld.Beruf(wer) == Bergfuehrer; var k = Wer(wer);
        var b = wer == K.Spieler ? Bedeutung.Hobby : K.Planung.Bedeutung(wer);
        for (int i = 0; i < 4; i++)
        {
            bool immer = fuehrer || wer != K.Spieler && Klettert(wer) && (b != Bedeutung.Hobby || i != (int)(k.Schwerpunkt == Schwerpunkt.EisMixed ? Faehigkeit.Fels : Faehigkeit.Eis));
            var x = l.Form[i];
            if (immer == (x.Haelt == Form.Immer)) continue;
            l.Form[i] = new Form(Math.Round(R.Fehlt(x, i, Tag), 5), Tag, immer ? Form.Immer : Tag + R.TourHaelt);
        }
    }

    /// <summary>Ab heute kann er nichts mehr für seine Form tun.</summary>
    private void Rostet(int wer)
    {
        if (_lern.Finde(wer) is not { } l) return;
        for (int i = 0; i < 4; i++) l.Form[i] = new Form(Math.Round(R.Fehlt(l.Form[i], i, Tag), 5), Tag, Tag);
    }

    public double FehltForm(int wer, Faehigkeit f) => f <= Faehigkeit.Kraft && _lern.Finde(wer) is { } l ? Math.Min(R.Fehlt(l.Form[(int)f], (int)f, Tag), Wer(wer)[f] - 1) : 0;

    // ---- Routen einüben (P71) --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Je Person die Routen, die sie geklettert ist, und wie viele Tage sie daran geübt hat.</summary>
    private readonly SortedDictionary<int, SortedDictionary<string, int>> _geuebt = new();
    /// <summary>So viele merkt er sich, zuerst vergisst er die, die er nur einmal gegangen ist.</summary>
    private const int RoutenImKopf = 40;

    public void Uebt(int wer, string route, int tage)
    {
        if (route.Length == 0 || !K.Bestand.Lebt(wer)) return;
        if (!_geuebt.TryGetValue(wer, out var l)) _geuebt[wer] = l = new(StringComparer.Ordinal);
        l[route] = l.GetValueOrDefault(route) + Math.Max(0, tage);
        if (l.Count > RoutenImKopf) l.Remove(l.Where(x => x.Key != route).MinBy(x => x.Value).Key);
    }
    public Einuebung Eingeuebt(int wer, string route) => _geuebt.TryGetValue(wer, out var l) && l.TryGetValue(route, out int tage) ? new Einuebung(tage, true) : default;

    private void SchreibeGeuebt(JsonObject teil)
    {
        if (_geuebt.Count == 0) return;
        var o = new JsonArray();
        foreach (var (wer, l) in _geuebt) { var a = new JsonArray { wer }; foreach (var (route, tage) in l) { a.Add((JsonNode)route); a.Add((JsonNode)tage); } o.Add((JsonNode)a); }
        teil["geuebt"] = o;
    }
    private void LiesGeuebt(JsonObject teil)
    {
        foreach (var n in teil["geuebt"]?.AsArray() ?? new JsonArray())
        {
            var a = n!.AsArray(); var l = _geuebt[a[0]!.GetValue<int>()] = new(StringComparer.Ordinal);
            for (int i = 1; i < a.Count; i += 2) l[a[i]!.GetValue<string>()] = a[i + 1]!.GetValue<int>();
        }
    }
}
