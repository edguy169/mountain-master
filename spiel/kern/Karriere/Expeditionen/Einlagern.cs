using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Material vor Ort einlagern oder heimschicken (P245)
public sealed partial class Expeditionsthema
{
    private sealed class Gut { public string Start = "", Ziel = ""; public double Kg; public int Bis; }
    /// <summary>Je Leiter, was er dort liegen hat, und unter einem leeren Ort, was zuhause steht.</summary>
    private readonly SortedDictionary<int, List<Gut>> _lager = new();

    private void VerbindeEinlagern()
    {
        Faellig("expeditionen/miete", v => MieteFaellig(v.Wer, v.Angabe)); Auf<VomBergZurueck>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && _exp.TryGetValue(m.Fahrt.Nr, out var x)) WohinDamit(m.Fahrt, x); });
        Auf<FahrtBeginnt>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && _exp.TryGetValue(m.Fahrt.Nr, out var x)) NimmtMit(m.Fahrt, x); }); Auf<Gestorben>(m => _lager.Remove(m.Wer));
        K.Fragen.BeiAntwort("expeditionen/einlagern", (q, wahl) => { if (K.Regeln.Berge.Finde(q.Angabe) is null || !K.SpielerLebt) return; double kg = q.Zahl / 10.0; if (wahl == 0) LagereEin(K.Spieler, q.Angabe, kg); else if (wahl == 1) SchickHeim(K.Spieler, kg); });
    }

    /// <summary>Der Ort in einem Satz. Hat der Anmarsch keinen, steht dort die Gegend, und die heißt auf Englisch manchmal anders.</summary>
    private string Startwort(string ziel, string start) => K.Regeln.Berge[ziel] is var b && start == b.Gebietsname ? Ruhm.Ruhmtexte.Gebiet(K.Kern.Texte, b) : start;
    private string Startort(string ziel) => K.Zeit.Anmarsch(ziel, K.Heute.Year).Start is { Length: > 0 } s ? s : K.Regeln.Berge[ziel].Gebietsname;
    private double Bedarfkg(Aufstellung plan, int kletterer) => kletterer * (plan.Art == Expeditionsart.Belagerung ? R.KgBelagerung : R.KgKlein);
    /// <summary>Miete im Monat: Gezahlt wird nur der Anteil am Zimmer, mal den Lebenskosten des Landes.</summary>
    private double Miete(string ziel, double kg) => R.Miete(kg, K.Geld.Lebenskosten(K.Regeln.Berge[ziel].Laender[0], K.Heute.Year));

    public IReadOnlyList<Lagergut> Eingelagertes(int wer) => _lager.TryGetValue(wer, out var l) ? l.Where(g => g.Start.Length > 0).Select(g => new Lagergut(g.Ziel, g.Kg, Math.Round(Miete(g.Ziel, g.Kg), 2), DateOnly.FromDayNumber(g.Bis))).ToArray() : Array.Empty<Lagergut>();
    public double Eingelagert(int wer, string ziel) { if (!_lager.TryGetValue(wer, out var l)) return 0; string s = Startort(ziel); return l.Where(g => g.Start == s).Sum(g => g.Kg); }

    public (double Anteil, int Fracht) MaterialDa(int leiter, string ziel, Aufstellung plan)
    {
        double braucht = Bedarfkg(plan, plan.Kletterer), dort = 0, daheim = 0; if (_lager.TryGetValue(leiter, out var l)) { string s = Startort(ziel); foreach (var g in l) if (g.Start == s) dort += g.Kg; else if (g.Start.Length == 0) daheim += g.Kg; } dort = Math.Min(dort, braucht); daheim = Math.Min(daheim, braucht - dort); return ((dort + daheim) / braucht, (int)Math.Round((braucht - dort) * R.SchiffM));
    }

    /// <summary>Beim Losfahren kommt mit, was dort liegt und was zuhause steht. Danach entscheidet er neu.</summary>
    private void NimmtMit(Fahrt f, Expedition x)
    {
        if (!_lager.TryGetValue(f.Leiter, out var l)) return; double braucht = Bedarfkg(x.Plan, Math.Max(1, f.Leute.Count)); string s = Startort(f.Ziel); foreach (var g in l.Where(g => g.Start == s || g.Start.Length == 0).OrderBy(g => g.Start.Length == 0).ToArray()) { double n = Math.Min(braucht, g.Kg); g.Kg -= n; braucht -= n; if (g.Kg < 1) l.Remove(g); } if (l.Count == 0) _lager.Remove(f.Leiter);
    }

    /// <summary>
    /// Eingelagert wird, wenn er in den nächsten drei Jahren dort wieder etwas plant und die Miete bis dahin weniger kostet als das Schiff heim und wieder hin. Alle anderen schicken es heim. Der Spieler wird gefragt und sieht beide Preise.
    /// </summary>
    private void WohinDamit(Fahrt f, Expedition x)
    {
        int wer = f.Leiter; if (!K.Bestand.Lebt(wer) || Verschlossen(wer)) return; double kg = Bedarfkg(x.Plan, Math.Max(1, f.Leute.Count(K.Bestand.Lebt))); int miete = (int)Math.Ceiling(Miete(f.Ziel, kg) * 12), schiff = (int)Math.Round(kg * R.SchiffM); double? jahre = KommtWieder(wer, f.Ziel);
        bool lagern = jahre is { } j && j <= R.LagernJahre && miete * Math.Max(1, Math.Ceiling(j)) < 2 * schiff;
        if (SelbstDran(wer)) { K.Fragen.Stelle("expeditionen/einlagern", Text("frage_einlagern", ("kg", (int)kg), ("ort", Startwort(f.Ziel, Startort(f.Ziel)))), new[] { Text("lagern", ("m", miete)), Text("heimschicken", ("m", schiff)), Text("verschenken") }, lagern ? 0 : 1, 1, K.Heute.AddDays(7), 0, (long)Math.Round(kg * 10), f.Ziel); return; }
        if (lagern) LagereEin(wer, f.Ziel, kg); else SchickHeim(wer, kg);
    }
    /// <summary>In wie vielen Jahren er dort wieder etwas vorhat, nichts, wenn gar nicht. ANNAHME: Ein Ziel ohne Termin zählt als eines im nächsten Jahr.</summary>
    private double? KommtWieder(int wer, string ziel)
    {
        string s = Startort(ziel); foreach (var p in K.Planung.Jahresplan(wer)) if (p.Ziel.Length > 0 && p.Ab > K.Heute && Startort(p.Ziel) == s) return (p.Ab.DayNumber - K.Heute.DayNumber) / 365.0; return K.Planung.Ziele(wer).Any(z => z.Berg.Length > 0 && Startort(z.Berg) == s) ? 1 : null;
    }
    private void LagereEin(int wer, string ziel, double kg)
    {
        int m = (int)Math.Ceiling(Miete(ziel, kg) * 12); if (!K.Geld.Zahle(wer, m, Zahlgrund.Sonstiges)) { SchickHeim(wer, kg); return; } if (!_lager.TryGetValue(wer, out var l)) _lager[wer] = l = new(); string s = Startort(ziel); if (l.FirstOrDefault(g => g.Start == s) is { } da) { da.Kg += kg; return; } var bis = K.Heute.AddYears(1); l.Add(new Gut { Start = s, Ziel = ziel, Kg = kg, Bis = bis.DayNumber }); Merke(bis, "expeditionen/miete", wer, 0, s);
    }
    private void SchickHeim(int wer, double kg)
    {
        if (!K.Geld.Zahle(wer, (int)Math.Round(kg * R.SchiffM), Zahlgrund.Sonstiges)) return; if (!_lager.TryGetValue(wer, out var l)) _lager[wer] = l = new(); if (l.FirstOrDefault(g => g.Start.Length == 0) is { } da) da.Kg += kg; else l.Add(new Gut { Kg = kg });
    }
    /// <summary>Ein Jahr ist um. Wer dort nichts mehr vorhat, lässt es heimschicken. Wer nicht zahlen kann, verliert es, der Vermieter verkauft es.</summary>
    private void MieteFaellig(int wer, string start)
    {
        if (!_lager.TryGetValue(wer, out var l) || l.FirstOrDefault(g => g.Start == start) is not { } gut) return; if (!SelbstDran(wer) && KommtWieder(wer, gut.Ziel) is null) { l.Remove(gut); SchickHeim(wer, gut.Kg); return; }
        int m = (int)Math.Ceiling(Miete(gut.Ziel, gut.Kg) * 12); if (K.Geld.Konto(wer) >= m && K.Geld.Zahle(wer, m, Zahlgrund.Sonstiges)) { gut.Bis = K.Heute.AddYears(1).DayNumber; Merke(K.Heute.AddYears(1), "expeditionen/miete", wer, 0, start); if (wer == K.Spieler) Sage(Text("miete_bezahlt", ("kg", (int)gut.Kg), ("ort", Startwort(gut.Ziel, start)), ("m", m)), 0); return; }
        l.Remove(gut); if (l.Count == 0) _lager.Remove(wer); if (wer == K.Spieler) Sage(Text("lager_verloren", ("kg", (int)gut.Kg), ("ort", Startwort(gut.Ziel, start))), 0);
    }

    private void SchreibeLager(JsonObject teil) { if (_lager.Count > 0) teil["lager"] = new JsonArray(_lager.Select(x => (JsonNode?)new JsonArray(x.Key, new JsonArray(x.Value.Select(g => (JsonNode?)new JsonArray(g.Start, g.Ziel, g.Kg, g.Bis)).ToArray()))).ToArray()); }
    private void LiesLager(JsonObject teil) { _lager.Clear(); foreach (var n in teil["lager"]?.AsArray() ?? new JsonArray()) _lager[n![0]!.GetValue<int>()] = n[1]!.AsArray().Select(g => new Gut { Start = g![0]!.GetValue<string>(), Ziel = g[1]!.GetValue<string>(), Kg = g[2]!.GetValue<double>(), Bis = g[3]!.GetValue<int>() }).ToList(); }
}
