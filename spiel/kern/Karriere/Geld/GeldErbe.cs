using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>
/// Das Erbe (Auftraggeber, 01.01.2027), für alle gleich: Vom Geld werden erst die Schulden bezahlt. Reicht es nicht, erbt niemand etwas. Den Rest bekommt zur Hälfte der Partner, zur Hälfte zu gleichen Teilen die Kinder.
/// Die eigene Wohnung geht an den Partner, sonst an die Kinder, die Ausrüstung von zuhause an das Kind, das klettert. Kinder unter 18 bekommen ihr Geld am 18. Geburtstag.
/// </summary>
public sealed partial class Geldthema
{
    /// <summary>Was für ein Kind aufgehoben ist, bis es 18 ist, oder bis der Spieler mit ihm weiterspielt. Kinder ohne eigene Figur sind nur ein Geburtstag und die Eltern.</summary>
    private sealed record Erbteil(int Geboren, int Von, int Anderer, int Geld, Wohnung Wohnung, int Eigen, List<Kredit> Kredite);
    private readonly List<Erbteil> _erbteile = new();
    /// <summary>Ausrüstung, auf die das erste Kind wartet, das klettert.</summary>
    private sealed record Erbsachen(int Von, int Anderer, int Bis, List<Stueck> Sachen);
    private readonly List<Erbsachen> _erbsachen = new();
    /// <summary>Welcher Mensch welches Kind ist, denn seine Eltern kennen nur den Geburtstag.</summary>
    private readonly List<(int Wer, int Geboren)> _kindIst = new();

    private void VerbindeErbe()
    {
        Auf<KindKlettert>(m =>
        {
            // Die Meldung kommt am 18. Geburtstag, oder einen Tag daneben, wenn er am 29. Februar war
            var eltern = K.Leute.Eltern(m.Wer).Append(m.Elternteil).Distinct().ToArray();
            int geboren = eltern.SelectMany(e => K.Beziehungen.KinderVon(e)).Select(t => t.DayNumber).Where(t => Math.Abs(Volljaehrig(t) - K.Heute.DayNumber) <= 2).DefaultIfEmpty(Wer(m.Wer).Geburtstag.DayNumber).First(); NimmAn(m.Wer, eltern, geboren);
        });
        Faellig("geld/erbe", _ => Aufraeumen());
        Auf<Gestorben>(m => Vererbe(m.Wer, K.Fahrten.Laufende(m.Wer)));
    }

    private static int Volljaehrig(int geboren) => DateOnly.FromDayNumber(geboren).AddYears(18).DayNumber;
    private bool KindDesSpielers(int von, int anderer) => K.Spieler != 0 && (von == K.Spieler || anderer == K.Spieler);

    public void NimmErbe(int kind, int elternteil, DateOnly geboren) => NimmAn(kind, new[] { elternteil }, geboren.DayNumber);

    private void NimmAn(int wer, int[] eltern, int geboren)
    {
        _kindIst.Add((wer, geboren)); if (_geld.Finde(wer) is null) return; bool Seins(int von, int anderer) => eltern.Contains(von) || anderer != 0 && eltern.Contains(anderer);
        foreach (var t in _erbteile.Where(t => t.Geboren == geboren && Seins(t.Von, t.Anderer)).ToArray()) { _erbteile.Remove(t); var s = _erbsachen.FirstOrDefault(s => s.Von == t.Von); if (s is not null) _erbsachen.Remove(s); Erbt(wer, t.Von, t.Geld, t.Wohnung, t.Eigen, s?.Sachen ?? new(), t.Kredite); }
        foreach (var s in _erbsachen.Where(s => Seins(s.Von, s.Anderer)).ToArray()) { _erbsachen.Remove(s); Erbt(wer, s.Von, 0, Wohnung.Klein, 0, s.Sachen, new()); }
    }

    /// <summary>Wer 18 ist und nicht klettert, hat sein Geld bekommen und lebt außerhalb dieser Welt davon. Nur die Kinder des Spielers bleiben stehen, mit ihnen kann er weiterspielen.</summary>
    private void Aufraeumen()
    {
        _erbteile.RemoveAll(t => Volljaehrig(t.Geboren) < K.Heute.DayNumber && !KindDesSpielers(t.Von, t.Anderer)); _erbsachen.RemoveAll(s => s.Bis < K.Heute.DayNumber && !KindDesSpielers(s.Von, s.Anderer));
    }

    private void Vererbe(int wer, Fahrt? unterwegs)
    {
        if (_geld.Finde(wer) is not { } g) return; var b = K.Beziehungen; int partner = b.PartnerNummer(wer); bool hatPartner = (b.Stand(wer) == Familienstand.Verheiratet || b.HatPartner(wer)) && (partner == 0 || K.Bestand.Lebt(partner));      // nur wer verheiratet ist oder zusammen wohnt
        if (!hatPartner) partner = 0;
        int Kindnummer(int geboren) => _kindIst.Where(k => k.Geboren == geboren && K.Leute.Eltern(k.Wer).Contains(wer)).Select(k => k.Wer).FirstOrDefault();
        var kinder = b.KinderVon(wer).Select(t => (Geboren: t.DayNumber, Wer: Kindnummer(t.DayNumber))).Where(k => k.Wer == 0 || K.Bestand.Lebt(k.Wer)).ToArray();

        // Die Ausrüstung, die er dabeihatte, ist weg
        var sachen = g.Sachen.Where(s => s.Zustand != Geraetezustand.Kaputt).ToList(); if (unterwegs is not null) foreach (string t in Braucht(wer, unterwegs.Ziel, unterwegs.Route, unterwegs.Art)) if (Bestes(g, t) is { } s) sachen.Remove(s);
        int da = Math.Max(0, Kontostand(g)), schulden = Math.Max(0, -Kontostand(g)) + (int)Math.Ceiling(g.Kredite.Where(k => !k.Wohnung).Sum(k => Rest(wer, k))) + (g.RatenSeit is null ? 0 : g.RatenOffen);
        if (schulden > da || !hatPartner && kinder.Length == 0) { Melde(new Nachlass(wer, da, Math.Min(da, schulden), 0, 0, 0, Math.Max(0, da - schulden))); return; }

        int rest = da - schulden, verkauft = 0; Wohnung haus = g.Wohnung; int eigen = g.Eigen; var aufDemHaus = g.Kredite.Where(k => k.Wohnung).ToList(); foreach (var k in aufDemHaus) k.Bezahlt = Abbezahlt(wer, k);      // der Kredit auf dem Haus geht mit dem Haus
        // Mehrere Kinder können sich eine Wohnung nicht teilen, und zwei Wohnungen hat niemand. Dann wird sie verkauft, wie bei jedem Verkauf
        if (eigen > 0 && (hatPartner ? partner != 0 && _geld.Finde(partner) is { Eigen: > 0 } : kinder.Length > 1 || kinder[0].Wer != 0 && _geld.Finde(kinder[0].Wer) is { Eigen: > 0 })) { verkauft = Math.Max(0, (int)Math.Round(eigen * R.VerkaufAnteil - aufDemHaus.Sum(k => Rest(wer, k)))); eigen = 0; }
        int fuerPartner = !hatPartner ? 0 : kinder.Length == 0 ? rest : rest - rest / 2, fuerKinder = rest - fuerPartner; if (hatPartner) fuerPartner += verkauft; else fuerKinder += verkauft;
        int anLeute = 0, wartet = 0, draussen = 0;
        var klettert = kinder.FirstOrDefault(k => k.Wer != 0 && K.Bestand[k.Wer].Art == Personenart.Kletterer).Wer;
        if (hatPartner) { if (partner != 0 && _geld.Finde(partner) is not null) { anLeute += fuerPartner; Erbt(partner, wer, fuerPartner, haus, eigen, new(), aufDemHaus); } else draussen += fuerPartner; }
        for (int i = 0; i < kinder.Length; i++)
        {
            var (geboren, kind) = kinder[i]; int teil = fuerKinder / kinder.Length + (i < fuerKinder % kinder.Length ? 1 : 0), heim = hatPartner ? 0 : eigen;
            if (kind != 0 && _geld.Finde(kind) is not null) { anLeute += teil; Erbt(kind, wer, teil, haus, heim, kind == klettert ? sachen : new(), aufDemHaus); continue; }
            int anderer = partner != 0 ? partner : K.Spieler != wer && K.SpielerLebt && b.KinderVon(K.Spieler).Any(t => t.DayNumber == geboren) ? K.Spieler : 0; int ab = Volljaehrig(geboren);
            if (ab <= K.Heute.DayNumber && !KindDesSpielers(wer, anderer)) { draussen += teil; continue; }
            wartet += teil; if (teil > 0 || heim > 0) _erbteile.Add(new(geboren, wer, anderer, teil, haus, heim, heim > 0 ? aufDemHaus : new())); if (ab >= K.Heute.DayNumber) Merke(DateOnly.FromDayNumber(ab).AddDays(3), "geld/erbe", 0);
        }
        // Klettert noch keins, wartet die Ausrüstung auf das erste, das es tut
        if (klettert == 0 && sachen.Count > 0 && kinder.Any(k => k.Wer == 0) && kinder.Max(k => Volljaehrig(k.Geboren)) is var bis && (bis >= K.Heute.DayNumber || KindDesSpielers(wer, partner))) { _erbsachen.Add(new(wer, partner, bis, sachen)); if (bis >= K.Heute.DayNumber) Merke(DateOnly.FromDayNumber(bis).AddDays(3), "geld/erbe", 0); }
        Melde(new Nachlass(wer, da + verkauft, schulden, anLeute, wartet, draussen, 0));
    }

    private void Erbt(int wer, int von, int geld, Wohnung haus, int eigen, List<Stueck> sachen, List<Kredit> kredite)
    {
        var g = _geld[wer]; if (geld > 0) Buche(wer, geld, nameof(Einnahme.Erbe)); if (eigen > 0 && g.Eigen == 0) SetzeWohnung(wer, g, Max(haus, R.Mindestens(K.Beziehungen.Kinder(wer))), eigen, false); else eigen = 0;
        // Solange ein Kind auf das Haus wartet, ruht der Kredit. ANNAHME
        if (eigen > 0) foreach (var k in kredite) { k.Seit = K.Heute.AddMonths(-k.Bezahlt); if (k.Bezahlt >= 12 * k.Jahre) continue; g.Kredite.Add(k); Merke(k.Seit.AddYears(k.Jahre), "geld/kredit", wer); }
        Rechne(wer, g); foreach (var s in sachen) s.Ort = ""; g.Sachen.AddRange(sachen);      // was irgendwo eingelagert war, holen sie heim if (geld == 0 && eigen == 0 && sachen.Count == 0) return;
        Melde(new Geerbt(wer, von, geld, eigen > 0, sachen.Count)); if (!IstSpieler(wer) || !K.SpielerLebt) return;
        var was = new List<string>(); if (geld > 0) was.Add("geld"); if (eigen > 0) was.Add("haus"); if (sachen.Count > 0) was.Add("sachen"); var text = TextRef.Von("karriere_geld.er_erbe_" + string.Join("_", was), ("wer", K.Bestand[von].Name), ("betrag", geld));
        K.Beziehungen.Notiere(0, text); K.Halte(Anhaltegrund.Gestorben, von, text);
        if (eigen > 0 && kredite.Sum(k => Rest(wer, k)) is > 0 and var offen) K.Beziehungen.Notiere(0, TextRef.Von("karriere_geld.er_erbe_kredit", ("betrag", (int)Math.Round(offen)), ("rate", kredite.Sum(k => k.Rate))));
    }

    private void SchreibeErbe(JsonObject teil)
    {
        if (_erbteile.Count > 0) teil["erbe"] = new JsonArray(_erbteile.Select(t => (JsonNode?)new JsonArray(t.Geboren, t.Von, t.Anderer, t.Geld, (int)t.Wohnung, t.Eigen, new JsonArray(t.Kredite.Select(k => (JsonNode?)k.Schreibe()).ToArray()))).ToArray());
        if (_erbsachen.Count > 0) teil["erbsachen"] = new JsonArray(_erbsachen.Select(s => { var o = new JsonObject { ["v"] = new JsonArray(s.Von, s.Anderer, s.Bis) }; new Geldstand { Sachen = s.Sachen }.SchreibeSachen(o); return (JsonNode?)o; }).ToArray());
        if (_kindIst.Count > 0) teil["kind_ist"] = new JsonArray(_kindIst.SelectMany(k => new JsonNode?[] { k.Wer, k.Geboren }).ToArray());
    }
    private void LiesErbe(JsonObject teil)
    {
        _erbteile.Clear(); _erbsachen.Clear(); _kindIst.Clear(); static int Z(JsonNode n, int i) => n[i]!.GetValue<int>();
        foreach (var n in teil["erbe"]?.AsArray() ?? new JsonArray()) _erbteile.Add(new(Z(n!, 0), Z(n!, 1), Z(n!, 2), Z(n!, 3), (Wohnung)Z(n!, 4), Z(n!, 5), n!.AsArray().Count > 6 ? n[6]!.AsArray().Select(k => Kredit.Lies(k!)).ToList() : new()));
        foreach (var n in teil["erbsachen"]?.AsArray() ?? new JsonArray()) { var g = new Geldstand(); g.LiesSachen(n!.AsObject()); var v = n!["v"]!; _erbsachen.Add(new(Z(v, 0), Z(v, 1), Z(v, 2), g.Sachen)); }
        if (teil["kind_ist"] is JsonArray a) for (int i = 0; i < a.Count; i += 2) _kindIst.Add((Z(a, i), Z(a, i + 1)));
    }
}
