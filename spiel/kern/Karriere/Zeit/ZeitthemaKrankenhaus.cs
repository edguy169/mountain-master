using System.Text.Json.Nodes;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Karriere.Zeit;

/// <summary>Er liegt dort im Krankenhaus, bis zu diesem Tag.</summary>
public sealed record InsKrankenhaus(int Wer, string Ziel, int Begleiter) : Meldung;

// Verletzt nach Hause (P192): erst ins Krankenhaus des Landes, einer bleibt bei ihm, dann mit dem Flugzeug heim. Für alle gleich, nach der Tour wie nach der Expedition.
public sealed partial class Zeitthema
{
    /// <param name="Begleiter">Wer bei ihm bleibt, 0 wenn niemand da ist.</param>
    private sealed record Liegt(int Fahrt, DateOnly Ab, DateOnly Bis, double MAmTag, int Plaetze, bool Versichert, int Begleiter);
    private readonly SortedDictionary<int, Liegt> _klinik = new();
    public DateOnly? ImKrankenhaus(int wer) => _klinik.TryGetValue(wer, out var l) ? l.Bis : null;
    public DateOnly? HeimAm(int wer) => _bleibt.ContainsKey(wer) ? K.Vormerkliste.Fuer(wer).FirstOrDefault(v => v.Art == "zeit/heim")?.Tag : null;
    /// <summary>
    /// Auf dem Weg ins Krankenhaus gilt weiter, wie lange jemand durchhält (P178, P192). Er ist versorgt, deshalb zählt eine Spalte mehr, ein sehr schwer Verletzter also wie mit Biwakzeug, und zu essen gibt es genug.
    /// ANNAHME: Gezählt werden die Tage vom Berg bis zur Straße, höchstens so viele, wie er die Verletzung schon hat, und nur wer nicht mehr gehen kann. Von der Straße bis ins Krankenhaus kommt kein Tag dazu
    /// </summary>
    private bool StirbtUnterwegs(Fahrt f, Koerper k, Stufe stufe)
    {
        if (stufe < Stufe.SehrSchwer || k.Gehen.Kann == Kann.Selbst) return false; double weg = Math.Ceiling(K.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage * FernR.RueckmarschMal), seit = k.Leiden.Where(l => l.Stufe == stufe).Select(l => l.Tage).DefaultIfEmpty(0).Max();
        return Math.Min(weg, Math.Max(seit, _verletztSeit.GetValueOrDefault(k.Wer.Nummer))) > K.Kern.Leiterregeln.Krise.HaeltDurch(0, Leiten.Schutz.Biwak);
    }
    /// <summary>Wie lange die Leute des Spielers ihre schwerste Verletzung schon haben, wenn sie vom Berg kommen. In der Welt beginnt sie erst mit diesem Tag.</summary>
    private readonly Dictionary<int, double> _verletztSeit = new();

    /// <summary>Bei wem er im Krankenhaus bleibt, 0 wenn bei niemandem.</summary>
    public int WachtBei(int wer) => _klinik.FirstOrDefault(x => x.Value.Begleiter == wer).Key;

    private void VerbindeKrankenhaus() { Auf<VomBergZurueck>(m => SchwerVerletzte(m.Fahrt)); Faellig("zeit/klinik", v => Entlassen(v.Wer)); Auf<Gestorben>(m => { if (_klinik.Remove(m.Wer, out var l)) Zahlt(m.Wer, l, 0); }); }

    private void SchwerVerletzte(Fahrt f)
    {
        var wo = Strasse(f.Ziel, K.Heute.Year); foreach (int w in f.Leute.ToArray())
        {
            if (!K.Bestand.Lebt(w) || _klinik.ContainsKey(w) || f.Geblieben.Contains(w)) continue; var k = K.Leute.KoerperFuerTour(w); var stufe = Koerperregeln.Schlimmste(k); int tage = K.Kern.Koerperregeln.Krankenhaus(stufe); string heim = Wohnort(w).Land;
            var r = K.Kern.Notfallregeln.Heimweg.Verletzt(stufe, k.Gehen.Kann != Kann.Selbst, tage, wo.Land == "USA" ? "USA" : "", K.Heute.Year); if (r.Krankenhaustage == 0) continue;
            if (StirbtUnterwegs(f, k, stufe)) { if (K.SpielerLebt) K.Beziehungen.Notiere(w, TextRef.Von(w == K.Spieler ? "karriere_reise.tod_unterwegs_du" : "karriere_reise.tod_unterwegs", ("name", K.Bestand[w].Name))); K.Leute.Stirbt(w, Todesart.AmBerg, f.Ziel, Todesursache.Verletzung); continue; } double amTag = r.KrankenhausM / r.Krankenhaustage; bool versichert = K.Geld.Versichert(w, f.Nr);
            // Im eigenen Land liegt er fast vor der Haustür, da bleibt niemand dort. Was es kostet, hängt am Land
            if (wo.Land == heim) { if (!versichert && !K.Geld.ZahltZuhause(w, heim, Z.Reisen.Europa(Wohnort(w)))) K.Geld.BezahleKrankenhaus(w, (int)Math.Round(r.KrankenhausM), r.Krankenhaustage, 0, false); continue; }
            var bis = K.Heute.AddDays(r.Krankenhaustage); int wacht = r.Begleiter == 0 ? 0 : f.Leute.Where(x => x != w && K.Bestand.Lebt(x) && !f.Geblieben.Contains(x) && Koerperregeln.Schlimmste(K.Leute.KoerperFuerTour(x)) < Stufe.Schwer).OrderBy(x => x == K.Spieler).ThenBy(x => !K.Fahrten.Frei(x, f.Rueckkehr, bis, f)).ThenByDescending(x => K.Beziehungen.Vertrauen(x, w)).ThenBy(x => x).FirstOrDefault();
            _klinik[w] = new(f.Nr, K.Heute, bis, amTag, r.Plaetze, versichert, wacht); Merke(bis, "zeit/klinik", w); K.Fahrten.BleibtDort(f, w); if (wacht != 0) K.Fahrten.BleibtDort(f, wacht); Melde(new InsKrankenhaus(w, f.Ziel, wacht));
            // Wer im Krankenhaus liegt oder dort wacht, muss nicht mehr sagen, ob er heim will (5E N6)
            if (K.Spieler == w || K.Spieler == wacht) foreach (var q in K.Fragen.Offen.Where(q => q.Art is "planung/weiter" or "planung/weiter_mit" or "planung/tour").ToArray()) K.Fragen.NimmZurueck(q.Nr);
            if (K.SpielerLebt && K.Spieler == wacht) K.Beziehungen.Notiere(w, TextRef.Von("karriere_reise.wacht_bei", ("name", K.Bestand[w].Name), ("tage", r.Krankenhaustage)));
        }
    }

    /// <summary>Er will nicht bleiben (P121, P192). Bezahlt wird, was er da war.</summary>
    public void VerlasstKrankenhaus(int wer) { if (_klinik.ContainsKey(wer)) { foreach (var v in K.Vormerkliste.Fuer(wer).Where(v => v.Art == "zeit/klinik").ToArray()) K.Vormerkliste.Streiche(v.Nr); Entlassen(wer); } }

    private void Entlassen(int wer)
    {
        if (!_klinik.Remove(wer, out var l)) return; if (!K.Bestand.Lebt(wer) || !_bleibt.TryGetValue(wer, out var ziel)) { Zahlt(wer, l, 0); return; }
        // Schwer Verletzte fliegen. Wo gar kein Flug geht, fährt er, wie es am schnellsten geht
        var wege = Angebote(Strasse(ziel, K.Heute.Year), Wohnort(wer), K.Heute); var flug = wege.Where(a => a.Art == Reiseart.Flugzeug).MinBy(a => a.Preis) ?? wege.Where(a => a.Art != Reiseart.Trampen).MinBy(a => a.Tage); Zahlt(wer, l, (flug?.Preis ?? 0) * l.Plaetze);
        Merke(K.Heute.AddDays(Math.Max(1, Ganze(flug?.Tage ?? 1))), "zeit/heim", wer); if (l.Begleiter != 0 && _bleibt.ContainsKey(l.Begleiter) && !_klinik.Values.Any(x => x.Begleiter == l.Begleiter)) K.Planung.FahrHeim(l.Begleiter);
    }
    private void Zahlt(int wer, Liegt l, int flug) { int tage = Math.Max(0, Math.Min(K.Heute.DayNumber, l.Bis.DayNumber) - l.Ab.DayNumber); K.Geld.BezahleKrankenhaus(wer, (int)Math.Round(tage * l.MAmTag), tage, flug, l.Versichert); }

    private void SchreibeKrankenhaus(JsonObject teil) { if (_klinik.Count > 0) teil["klinik"] = new JsonArray(_klinik.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Fahrt, x.Value.Ab.DayNumber, x.Value.Bis.DayNumber, x.Value.MAmTag, x.Value.Plaetze, x.Value.Versichert ? 1 : 0, x.Value.Begleiter)).ToArray()); }
    private void LiesKrankenhaus(JsonObject teil)
    {
        _klinik.Clear(); foreach (var n in teil["klinik"]?.AsArray() ?? new JsonArray()) { int I(int i) => n![i]!.GetValue<int>(); _klinik[I(0)] = new(I(1), DateOnly.FromDayNumber(I(2)), DateOnly.FromDayNumber(I(3)), n![4]!.GetValue<double>(), I(5), I(6) == 1, I(7)); }
    }
}
