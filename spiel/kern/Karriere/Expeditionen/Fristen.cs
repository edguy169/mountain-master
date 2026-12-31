namespace MountainMaster.Kern.Karriere.Expeditionen;

// Vorbereiten: die Liste, die vom Starttermin rückwärts rechnet, und was passiert, wenn etwas fehlt (P92, P247)
public sealed partial class Expeditionsthema
{
    private void VerbindeFristen()
    {
        Faellig("expeditionen/erinnerung", v => Erinnert((int)v.Zahl, (Fristart)int.Parse(v.Angabe, System.Globalization.CultureInfo.InvariantCulture))); Faellig("expeditionen/material", v => MaterialGehtLos((int)v.Zahl));
        Auf<FahrtVerschoben>(m => { if (_exp.TryGetValue(m.Fahrt.Nr, out var x)) { x.Marken.Remove("material"); FristenFuer(m.Fahrt, x); } });
        K.Fragen.BeiAntwort("expeditionen/fehlt", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f) return; switch (q.Angabe.Split(' ')[wahl]) { case "kleiner": if (!MachKleiner(f.Nr)) K.Fahrten.SageAb(f, Platzgrund.ZuWenigLeute); break; case "jahr": if (!K.Planung.VerschiebeUmEinJahr(f.Nr)) K.Fahrten.SageAb(f, Platzgrund.ZuWenigLeute); break; case "ab": K.Fahrten.SageAb(f, Platzgrund.Abgesagt); break; } });
        K.Fragen.BeiAntwort("expeditionen/material", (q, wahl) => { if (Geplant((int)q.Zahl) is { } f && _exp.TryGetValue(f.Nr, out var x)) { if (wahl == 0) x.Marken["material"] = 1; else Fliegt(f, x); } });
    }

    public IReadOnlyList<Frist> Fristen(int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f || !_exp.TryGetValue(fahrtNr, out var x)) return Array.Empty<Frist>(); var l = new List<Frist>(); var leute = f.Abreise.AddMonths(-R.LeuteMonate); var g = Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count);
        // Spätestens einen Monat, bevor er Leute fragen muss, soll sie beantragt sein
        if (g.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Vergeben) { var vorlauf = f.Abreise.AddMonths(-g.VorlaufMonate); var spaetestens = leute.AddMonths(-R.GenehmigungVorLeuten); l.Add(new(Fristart.Genehmigung, vorlauf < spaetestens ? vorlauf : spaetestens, Beantragt(fahrtNr) || DarfLos(fahrtNr))); }
        l.Add(new(Fristart.Leute, leute, f.Leute.Count >= x.Plan.Gebraucht)); l.Add(new(Fristart.Material, f.BergAb.AddDays(-R.SchiffTage), x.Marken.ContainsKey("material"))); l.Add(new(Fristart.Geld, K.Geld.Zahltag(f), K.Geld.IstBezahlt(fahrtNr))); l.Add(new(Fristart.Abreise, f.Abreise, f.Stand != Fahrtstand.Geplant)); l.Add(new(Fristart.Anmarsch, f.BergAb, f.Stand is Fahrtstand.AmBerg or Fahrtstand.Rueckreise)); return l.OrderBy(y => y.Bis).ToArray();
    }

    private void FristenFuer(Fahrt f, Expedition x)
    {
        if (f.Stand != Fahrtstand.Geplant) return; var schiff = f.BergAb.AddDays(-R.SchiffTage); if (schiff > K.Heute) Merke(schiff, "expeditionen/material", 0, f.Nr); else if (!x.Marken.ContainsKey("material")) Merke(K.Heute.AddDays(1), "expeditionen/material", 0, f.Nr); if (!f.Leute.Contains(K.Spieler) || f.Leiter != K.Spieler || !K.SpielerLebt) return;
        // Zwei Wochen vor jeder Frist hält das Spiel an und sagt, was fehlt
        foreach (var y in Fristen(f.Nr)) if (!y.Erledigt && y.Art != Fristart.Anmarsch && y.Bis.AddDays(-R.ErinnerungTage) is var tag && tag > K.Heute) Merke(tag, "expeditionen/erinnerung", K.Spieler, f.Nr, ((int)y.Art).ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    private void Erinnert(int nr, Fristart art)
    {
        if (Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x) || f.Leiter != K.Spieler || !K.SpielerLebt || Fristen(nr).FirstOrDefault(y => y.Art == art) is not { Erledigt: false } was) return; if (was.Bis.AddDays(-R.ErinnerungTage) > K.Heute) return;      // inzwischen verschoben
        if (art == Fristart.Material) { FrageMaterial(f, x, was.Bis); return; } if (art == Fristart.Leute) { FrageFehlt(f, x, was.Bis); return; }
        K.Halte(Anhaltegrund.Termin, 0, Text("frist_" + (int)art, ("ziel", Berg(f.Ziel)), ("tag", was.Bis.Day), ("monat", Monat(was.Bis))));
    }
    /// <summary>Mit dem Schiff dauert es acht Wochen und kostet wenig, mit dem Flugzeug ist es in Tagen da und kostet viel.</summary>
    private void FrageMaterial(Fahrt f, Expedition x, DateOnly bis)
    {
        if (!SelbstDran(K.Spieler)) return; double kg = Bedarfkg(x.Plan, Math.Max(f.Leute.Count, 1)); K.Fragen.Stelle("expeditionen/material", Text("frage_material", ("ziel", Berg(f.Ziel)), ("kg", (int)kg), ("tag", bis.Day), ("monat", Monat(bis))), new[] { Text("mit_schiff", ("m", (int)Math.Round(kg * R.SchiffM))), Text("mit_flugzeug", ("m", (int)Math.Round(kg * K.Zeit.Fracht(f.Leiter, f.Ziel, f.Abreise, false).JeKg))) }, 0, 0, bis, 0, f.Nr);
    }
    /// <summary>Wer selbst nichts sagt, schickt das Material rechtzeitig mit dem Schiff.</summary>
    private void MaterialGehtLos(int nr)
    {
        if (Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x) || x.Marken.ContainsKey("material")) return; var schiff = f.BergAb.AddDays(-R.SchiffTage); if (schiff > K.Heute) return; if (schiff.AddDays(1) >= K.Heute || K.Leute.Startexpedition(nr) is not null) x.Marken["material"] = 1; else Fliegt(f, x);      // für das Schiff ist es zu spät
    }
    /// <summary>Das Material fliegt. Was das mehr kostet als das Schiff, legen alle zusammen, die selbst zahlen.</summary>
    private void Fliegt(Fahrt f, Expedition x)
    {
        x.Marken["material"] = 2; double kg = Bedarfkg(x.Plan, Math.Max(f.Leute.Count, 1)) - (_lager.TryGetValue(f.Leiter, out var l) ? l.Where(g => g.Start == Startort(f.Ziel)).Sum(g => g.Kg) : 0); int mehr = (int)Math.Round(Math.Max(0, kg) * Math.Max(0, K.Zeit.Fracht(f.Leiter, f.Ziel, f.Abreise, false).JeKg - R.SchiffM)); if (mehr <= 0 || x.Geber.Length > 0 && K.Geld.GeberGibt(x.Geber, mehr)) return;
        var zahlt = f.Leute.Where(w => x.Abgemacht.GetValueOrDefault(w)?.Geld is not (Beitragsart.Eingeladen or Beitragsart.Pro)).ToArray(); foreach (int w in zahlt) if (K.Bestand.Lebt(w)) K.Geld.Muss(w, (int)Math.Ceiling(mehr / (double)zahlt.Length), Zahlgrund.Reise);
    }

    /// <summary>Es sind zu wenige Leute zusammengekommen. Der Spieler entscheidet: kleiner, ein Jahr später, absagen oder trotzdem so (P243, P247).</summary>
    private void FrageFehlt(Fahrt f, Expedition x, DateOnly bis)
    {
        if (!SelbstDran(K.Spieler)) return; var l = new List<(string A, TextRef T)>(); if (KleinerePlanung(f, x) is { } k) l.Add(("kleiner", Text("fehlt_kleiner", ("art", T(Text("artname_" + (int)k.Art)))))); if (K.Planung.GehtEinJahrSpaeter(f.Nr)) l.Add(("jahr", Text("fehlt_jahr"))); l.Add(("so", Text("fehlt_trotzdem"))); l.Add(("ab", Text("fehlt_absagen"))); int so = l.FindIndex(y => y.A == "so");
        K.Fragen.Stelle("expeditionen/fehlt", Text("frage_fehlt", ("ziel", Berg(f.Ziel)), ("da", f.Leute.Count), ("braucht", x.Plan.Gebraucht), ("tag", bis.Day), ("monat", Monat(bis))), l.Select(y => y.T).ToArray(), 0, so, bis, 0, f.Nr, string.Join(' ', l.Select(y => y.A)));
    }

    /// <summary>Eine Art kleiner, die mit den Leuten geht, die schon dabei sind.</summary>
    private Aufstellung? KleinerePlanung(Fahrt f, Expedition x)
    {
        int i = Array.IndexOf(Kleiner, x.Plan.Art); if (i < 0) return null; int n = f.Leute.Count; for (i++; i < Kleiner.Length; i++) { var (von, bis, _, _) = R.Grenzen(Kleiner[i]); if (n < von || n > bis) continue; if (Kleiner[i] == Expeditionsart.Alpinstil && K.Regeln.Berge[f.Ziel].Hoehe >= 7000 && !K.Beziehungen.HaeltFuerMoeglich(f.Leiter, f.Leiter, Wagnis.Alpinstil, K.Regeln.Berge[f.Ziel].Hoehe)) continue; if (Stelle(Kleiner[i], f.Leiter, f.Ziel, f.Abreise, n) is { } p) return p with { Gebraucht = Math.Min(p.Gebraucht, n) }; } return null;
    }
    public bool MachKleiner(int fahrtNr) { if (Geplant(fahrtNr) is not { } f || !_exp.TryGetValue(fahrtNr, out var x) || KleinerePlanung(f, x) is not { } p) return false; x.Unten.Clear(); Stelle(fahrtNr, p); return true; }
}
