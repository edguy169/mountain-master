namespace MountainMaster.Kern.Karriere.Expeditionen;

// Vorbereiten: die Liste, die vom Starttermin rückwärts rechnet, und was passiert, wenn etwas fehlt (P92, P247)
public sealed partial class Expeditionsthema
{
    private void VerbindeFristen()
    {
        Faellig("expeditionen/erinnerung", v => Erinnert((int)v.Zahl, (Fristart)int.Parse(v.Angabe, System.Globalization.CultureInfo.InvariantCulture))); Faellig("expeditionen/material", v => MaterialGehtLos((int)v.Zahl));
        Auf<FahrtVerschoben>(m => NeueFristen(m.Fahrt, true)); Auf<ReisetageAnders>(m => NeueFristen(m.Fahrt, false)); Auf<LeiterWechsel>(m => NeueFristen(m.Fahrt, false));
        K.Fragen.BeiAntwort("expeditionen/fehlt", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f || Firmenfahrt(f.Nr)) return; switch (q.Angabe.Split(' ')[wahl]) { case "kleiner": if (!MachKleiner(f.Nr)) K.Fahrten.SageAb(f, Platzgrund.ZuWenigLeute); break; case "jahr": if (!K.Planung.VerschiebeUmEinJahr(f.Nr)) K.Fahrten.SageAb(f, Platzgrund.ZuWenigLeute); break; case "ab": K.Fahrten.SageAb(f, Platzgrund.Abgesagt); break; } });
        K.Fragen.BeiAntwort("expeditionen/material", (q, wahl) => { if (Geplant((int)q.Zahl) is { } f && _exp.TryGetValue(f.Nr, out var x)) { switch (q.Antworten[wahl].Schluessel.Split('.')[^1]) { case "mit_schiff": x.Marken["material"] = 1; break; case "vor_ort": x.Marken["material"] = VorOrt; break; default: Fliegt(f, x, true); break; } } });
    }

    /// <summary>Bei einer Expedition einen Monat, bevor er Leute fragen muss. Ist dieser Tag vorbei, zählt der letzte, den das Land noch annimmt.</summary>
    private DateOnly AntragBis(Fahrt f, Genehmigungsauskunft g)
    {
        var letzter = f.Abreise.AddMonths(-g.VorlaufMonate); if (!_exp.ContainsKey(f.Nr)) return letzter; var frueher = f.Abreise.AddMonths(-R.LeuteMonate).AddMonths(-R.GenehmigungVorLeuten); return frueher < letzter && frueher >= K.Heute ? frueher : letzter;
    }
    public DateOnly? AntragBis(int fahrtNr) => K.Fahrten.Finde(fahrtNr) is { } f && Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count) is { Stand: not Genehmigungsstand.Unnoetig } g ? AntragBis(f, g) : null;
    public bool AntragLaeuft(int fahrtNr) => !DarfLos(fahrtNr) && _antrag.TryGetValue(fahrtNr, out var a) && !a.Erteilt;

    public IReadOnlyList<Frist> Fristen(int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f || Firmenfahrt(fahrtNr) || !_exp.TryGetValue(fahrtNr, out var x)) return Array.Empty<Frist>();      // bei einer Firma ist alles geregelt
        var l = new List<Frist>(); var leute = f.Abreise.AddMonths(-R.LeuteMonate); var g = Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count);
        // Spätestens einen Monat, bevor er Leute fragen muss, soll sie beantragt sein
        if (g.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Vergeben) l.Add(new(Fristart.Genehmigung, AntragBis(f, g), Beantragt(fahrtNr) || DarfLos(fahrtNr)));
        l.Add(new(Fristart.Leute, leute, f.Leute.Count >= x.Plan.Gebraucht)); l.Add(new(Fristart.Material, f.BergAb.AddDays(-R.SchiffTage), x.Marken.ContainsKey("material"))); l.Add(new(Fristart.Geld, K.Geld.Zahltag(f), K.Geld.IstBezahlt(fahrtNr))); l.Add(new(Fristart.Abreise, f.Abreise, f.Stand != Fahrtstand.Geplant)); l.Add(new(Fristart.Anmarsch, f.BergAb, f.Stand is Fahrtstand.AmBerg or Fahrtstand.Rueckreise)); return l.OrderBy(y => y.Bis).ToArray();
    }

    /// <summary>Der Tag oder der Leiter ist ein anderer. Was bisher gefragt und vorgemerkt war, gilt nicht mehr, es fängt mit den neuen Tagen von vorn an (REDWM 2, 6, 20).</summary>
    private void NeueFristen(Fahrt f, bool andererTag)
    {
        if (f.Stand != Fahrtstand.Geplant || !_exp.TryGetValue(f.Nr, out var x)) return; if (andererTag) x.Marken.Remove("material"); foreach (var q in K.Fragen.Offen.Where(q => q.Zahl == f.Nr && q.Art is "expeditionen/material" or "expeditionen/fehlt" && q.Zahl == f.Nr).ToArray()) K.Fragen.NimmZurueck(q.Nr); FristenFuer(f, x);
    }
    private void FristenFuer(Fahrt f, Expedition x)
    {
        K.Vormerkliste.StreicheZu("expeditionen/erinnerung", f.Nr); K.Vormerkliste.StreicheZu("expeditionen/material", f.Nr); if (f.Stand != Fahrtstand.Geplant || Firmenfahrt(f.Nr)) return; var schiff = f.BergAb.AddDays(-R.SchiffTage); if (schiff > K.Heute) Merke(schiff, "expeditionen/material", 0, f.Nr); else if (!x.Marken.ContainsKey("material")) Merke(K.Heute.AddDays(1), "expeditionen/material", 0, f.Nr); if (!f.Leute.Contains(K.Spieler) || f.Leiter != K.Spieler || !K.SpielerLebt) return;
        // Zwei Wochen vor jeder Frist hält das Spiel an und sagt, was fehlt
        // Liegt die Frist näher, fragt es gleich am nächsten Morgen (REDWM 26). Für die Leute bleibt auch dann so lange Zeit, bis die ersten Antworten da sind
        foreach (var y in Fristen(f.Nr)) if (!y.Erledigt && y.Art != Fristart.Anmarsch && Erinnerungstag(f, y) is { } tag) Merke(tag, "expeditionen/erinnerung", K.Spieler, f.Nr, ((int)y.Art).ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    private DateOnly? Erinnerungstag(Fahrt f, Frist y)
    {
        var tag = y.Bis.AddDays(-R.ErinnerungTage); if (tag > K.Heute) return tag; var morgen = K.Heute.AddDays(1);
        if (y.Art == Fristart.Leute) { var spaeter = K.Heute.AddDays(R.ErinnerungTage); return spaeter < f.Abreise ? spaeter : morgen < f.Abreise ? morgen : null; }
        return y.Art != Fristart.Genehmigung && y.Bis >= morgen ? morgen : null;      // nach der Genehmigung wird ohnehin gleich gefragt
    }
    private void Erinnert(int nr, Fristart art)
    {
        if (Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x) || f.Leiter != K.Spieler || !K.SpielerLebt || Fristen(nr).FirstOrDefault(y => y.Art == art) is not { Erledigt: false } was) return; if (was.Bis.AddDays(-R.ErinnerungTage) > K.Heute) return;      // inzwischen verschoben
        if (art == Fristart.Leute && was.Bis < K.Heute) was = was with { Bis = K.Heute.AddDays(Math.Clamp(f.Abreise.DayNumber - K.Heute.DayNumber - 1, 0, R.ErinnerungTage)) }; if (was.Bis < K.Heute) return;
        if (art == Fristart.Material) { FrageMaterial(f, x, was.Bis); return; } if (art == Fristart.Leute) { FrageFehlt(f, x, was.Bis); return; }
        K.Halte(Anhaltegrund.Termin, 0, Text("frist_" + (int)art, ("ziel", Berg(f.Ziel)), ("tag", was.Bis.Day), ("monat", Monat(was.Bis))));
    }
    /// <summary>Mit dem Schiff dauert es acht Wochen und kostet wenig, mit dem Flugzeug ist es in Tagen da und kostet viel.</summary>
    private void FrageMaterial(Fahrt f, Expedition x, DateOnly bis)
    {
        if (!SelbstDran(K.Spieler) || Offen("expeditionen/material", f.Nr)) return; double kg = NochKg(f, x); if (kg < 1) { x.Marken["material"] = 1; return; } K.Fragen.Stelle("expeditionen/material", Text(MaterialVorOrt(f.Ziel) ? "frage_material" : "frage_material_nur_essen", ("ziel", Berg(f.Ziel)), ("kg", (int)kg), ("tag", bis.Day), ("monat", Monat(bis))), new[] { Text("mit_schiff"), FliegtFuer(f, x, K.Spieler) is var mehr && mehr > 0 ? Text("mit_flugzeug", ("m", mehr)) : Text("mit_flugzeug_frei") }.Concat(MaterialVorOrt(f.Ziel) ? new[] { Text("vor_ort") } : Array.Empty<TextRef>()).ToArray(), 0, 0, bis, 0, f.Nr);
    }
    private const int VorOrt = 3;
    /// <summary>ANNAHME: In armen Ländern (reisen.json) gibt es kein gutes Material, keine Medizin und keinen Sauerstoff, überall sonst schon. Essen gibt es überall.</summary>
    public bool MaterialVorOrt(string ziel) => K.Zeit.GibtEsAllesZuKaufen(ziel, K.Heute.Year);
    /// <summary>Wer selbst nichts sagt, schickt das Material rechtzeitig mit dem Schiff.</summary>
    private void MaterialGehtLos(int nr)
    {
        if (Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x) || x.Marken.ContainsKey("material")) return; var schiff = f.BergAb.AddDays(-R.SchiffTage); if (schiff > K.Heute) return; if (schiff.AddDays(1) >= K.Heute || K.Leute.Startexpedition(nr) is not null) x.Marken["material"] = 1; else if (MaterialVorOrt(f.Ziel)) x.Marken["material"] = VorOrt; else Fliegt(f, x);      // für das Schiff ist es zu spät
    }
    /// <summary>Das Material fliegt. Was das mehr kostet als das Schiff, legen alle zusammen, die selbst zahlen.</summary>
    private void Fliegt(Fahrt f, Expedition x, bool gefragt = false)
    {
        x.Marken["material"] = 2; int mehr = FliegtMehr(f, x); if (mehr <= 0 || x.Geber.Length > 0 && K.Geld.GeberGibt(x.Geber, mehr)) return;
        var zahlt = Selbstzahler(f, x); foreach (int w in zahlt) if (K.Bestand.Lebt(w)) { int je = (int)Math.Ceiling(mehr / (double)zahlt.Length); K.Geld.Muss(w, je, Zahlgrund.Reise); if (w == K.Spieler && !gefragt) Sage(Text("material_fliegt", ("ziel", Berg(f.Ziel)), ("m", je)), f.Leiter); }
    }
    /// <summary>Was noch hinmuss. Was dort schon eingelagert ist, bleibt, wo es ist.</summary>
    private double NochKg(Fahrt f, Expedition x) => Math.Max(0, Bedarfkg(x.Plan, Math.Max(f.Leute.Count, 1)) - Eingelagert(f.Leiter, f.Ziel));
    private int FliegtMehr(Fahrt f, Expedition x) => (int)Math.Round(NochKg(f, x) * Math.Max(0, K.Zeit.Fracht(f.Leiter, f.Ziel, f.Abreise, false).JeKg - R.SchiffM));
    private static int[] Selbstzahler(Fahrt f, Expedition x) => f.Leute.Where(w => x.Abgemacht.GetValueOrDefault(w)?.Geld is not (Beitragsart.Eingeladen or Beitragsart.Pro)).ToArray();
    /// <summary>Was das Flugzeug ihn selbst mehr kostet. Das Schiff steckt schon in den Kosten der Fahrt (REDWM 61).</summary>
    private int FliegtFuer(Fahrt f, Expedition x, int wer) { int mehr = FliegtMehr(f, x); var zahlt = Selbstzahler(f, x); return mehr <= 0 || !zahlt.Contains(wer) || x.Geber.Length > 0 && K.Geld.Geberkasse(x.Geber) >= mehr ? 0 : (int)Math.Ceiling(mehr / (double)zahlt.Length); }
    private bool Offen(string art, int nr) => K.Fragen.Offen.Any(q => q.Art == art && q.Zahl == nr);

    /// <summary>Es sind zu wenige Leute zusammengekommen. Der Spieler entscheidet: kleiner, ein Jahr später, absagen oder trotzdem so (P243, P247).</summary>
    private void FrageFehlt(Fahrt f, Expedition x, DateOnly bis)
    {
        if (!SelbstDran(K.Spieler) || Offen("expeditionen/fehlt", f.Nr)) return; var l = new List<(string A, TextRef T)>(); if (KleinerePlanung(f, x) is { } k) l.Add(("kleiner", Text("fehlt_kleiner", ("art", T(Text("artname_" + (int)k.Art)))))); if (K.Planung.GehtEinJahrSpaeter(f.Nr)) l.Add(("jahr", Text("fehlt_jahr"))); l.Add(("so", Text("fehlt_trotzdem"))); l.Add(("ab", Text("fehlt_absagen"))); int so = l.FindIndex(y => y.A == "so");
        K.Fragen.Stelle("expeditionen/fehlt", Text("frage_fehlt", ("ziel", Berg(f.Ziel)), ("da", f.Leute.Count), ("braucht", x.Plan.Gebraucht), ("tag", bis.Day), ("monat", Monat(bis))), l.Select(y => y.T).ToArray(), 0, so, bis, 0, f.Nr, string.Join(' ', l.Select(y => y.A)));
    }

    /// <summary>Eine Art kleiner, die mit den Leuten geht, die schon dabei sind.</summary>
    private Aufstellung? KleinerePlanung(Fahrt f, Expedition x)
    {
        int i = Array.IndexOf(Kleiner, x.Plan.Art); if (i < 0) return null; int n = f.Leute.Count; for (i++; i < Kleiner.Length; i++) { var (von, bis, _, _) = R.Grenzen(Kleiner[i]); if (n < von || n > bis) continue; if (Kleiner[i] == Expeditionsart.Alpinstil && K.Regeln.Berge[f.Ziel].Hoehe >= 7000 && !K.Beziehungen.HaeltFuerMoeglich(f.Leiter, f.Leiter, Wagnis.Alpinstil, K.Regeln.Berge[f.Ziel].Hoehe)) continue; if (Stelle(Kleiner[i], f.Leiter, f.Ziel, f.Abreise, n) is { } p) return p with { Gebraucht = Math.Min(p.Gebraucht, n) }; } return null;
    }
    public bool GehtKleiner(int fahrtNr) => Geplant(fahrtNr) is { } f && _exp.TryGetValue(fahrtNr, out var x) && KleinerePlanung(f, x) is not null;
    public bool MachKleiner(int fahrtNr) { if (Geplant(fahrtNr) is not { } f || !_exp.TryGetValue(fahrtNr, out var x) || KleinerePlanung(f, x) is not { } p) return false; x.Unten.Clear(); Stelle(fahrtNr, p); return true; }
}
