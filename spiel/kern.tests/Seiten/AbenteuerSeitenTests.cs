using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>Die Abenteuer ohne Klettern auf den Seiten (S8.2).</summary>
public static class AbenteuerSeitenTests
{
    private static JsonObject Zeige(SeitenTests.Spieler s, string seite, string art, params (string, JsonNode)[] daten) { var d = new JsonObject(); foreach (var (k, v) in daten) d[k] = v.DeepClone(); s.Sende(seite, art, d); return s.Werte(s.Antworten.LastOrDefault(a => a["art"]!.GetValue<string>() == "zeige") is { } z ? z["daten"]!["seite"]!.GetValue<string>() : seite); }
    private static JsonObject Waehle(SeitenTests.Spieler s, string kurz) { Zeige(s, "start", "neue_tour"); Zeige(s, "ziel", "zeile_aendern", ("zeile", "art"), ("richtung", 1)); return Zeige(s, "gegend", "nehmen", ("gegend", s.Kern.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel), ("berg", "")); }
    private static string Wert(JsonObject w, string zeile) => w["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == zeile)!["wert"]!.GetValue<string>();

    [Pruefung]
    public static void Alle_Abenteuer_stehen_zur_Wahl_mit_Laenge_und_Jahr()
    {
        using var s = new SeitenTests.Spieler(); Waehle(s, "nordpol"); var l = s.Werte("gegend")["gegenden"]!.AsArray(); Ist.Gleich(20, l.Count, "Abenteuer"); Ist.Wahr(l.All(x => x!["ab"]!.GetValue<string>().Contains(" km", StringComparison.Ordinal)), "jedes mit Länge");
        Ist.Wahr(l.Single(x => x!["name"]!.GetValue<string>() == "On skis to the South Pole")!["ab"]!.GetValue<string>().EndsWith("from 1985", StringComparison.Ordinal), "zum Südpol kommt man ab 1985");
        var w = Waehle(s, "suedpol"); Ist.Gleich("1985", Wert(w, "jahr"), "das Jahr springt dahin, wo es losgeht"); w = Zeige(s, "ziel", "zeile_aendern", ("zeile", "jahr"), ("richtung", -1)); Ist.Gleich(Kern.Welt.Weltjahr.Letztes.ToString(), Wert(w, "jahr"), "davor kommt niemand hin");
        w = Zeige(s, "ziel", "zeile_aendern", ("zeile", "art"), ("richtung", 1)); Ist.Wahr(!w["abenteuer"]!.GetValue<bool>() && w["zeilen"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "route"), "zurück zum Klettern");
    }

    [Pruefung]
    public static void Vorraete_Nachschub_und_Schlitten_wirken()
    {
        using var s = new SeitenTests.Spieler(); Waehle(s, "suedpol"); for (int i = 0; i < 5; i++) Zeige(s, "ziel", "zeile_aendern", ("zeile", "jahr"), ("richtung", 1)); Zeige(s, "team", "team_wuerfeln"); int Tage(JsonObject x) => int.Parse(Wert(x, "essen").Split(' ')[0]); var w = s.Werte("proviant"); int mit = Tage(w); Ist.Gleich(3, w["nachschub"]!.AsArray().Count, "drei Plätze für Nachschub");
        foreach (var o in w["nachschub"]!.AsArray().ToArray()) w = Zeige(s, "proviant", "nachschub", ("nr", o!["nr"]!.DeepClone())); Ist.Wahr(Tage(w) > mit * 1.5, $"ohne Nachschub muss mehr mit, {Tage(w)} statt {mit} Tage"); int ohne = Tage(w); w = Zeige(s, "proviant", "zeile_aendern", ("zeile", "essen"), ("richtung", 1)); Ist.Gleich(ohne + 1, Tage(w), "ein Tag mehr");
        w = Zeige(s, "proviant", "zeile_aendern", ("zeile", "schlitten"), ("richtung", 1)); Ist.Wahr(w["angaben"]!.AsArray()[^1]!["art"]!.GetValue<string>() == "achtung", "auf dem Rücken ist es zu viel"); Zeige(s, "proviant", "los"); var t = s.Kern.Abenteuer!; Ist.Wahr(!t.Schlitten && t.Gruppen[0].Nachschub.Count == 0, "so gehen sie los"); Ist.Gleich(ohne + 1.0, Math.Round(t.EssenTage(t.Gruppen[0])), "mit dem Essen");
    }

    /// <summary>Mitten im Abenteuer zugemacht und neu geladen, auch bei offener Frage: danach passiert genau dasselbe.</summary>
    [Pruefung]
    public static void Nach_dem_Laden_geht_es_genau_gleich_weiter()
    {
        int fragen = 0; foreach (var (kurz, saat) in new[] { ("nordpol", 3), ("neuseeland", 4), ("taklamakan", 5), ("amazonas_fuss", 6) })
        {
            string o = SeitenTests.NeuerOrdner(); SeitenTests.Spieler? s = null, n = null; try
            {
                s = new SeitenTests.Spieler(o, saat); Waehle(s, kurz); Zeige(s, "team", "team_wuerfeln"); var w = Zeige(s, "proviant", "los"); var r = new Random(saat); static (string, (string, JsonNode)) Was(JsonObject w, Random r) => w["wahl"]!.AsArray() is { Count: > 0 } l ? ("wahl", ("nr", r.Next(l.Count))) : ("weiter", ("wie", "ereignis"));
                for (int i = 0; i < 25 && w.ContainsKey("ende") && !w["ende"]!.GetValue<bool>(); i++)
                {
                    if (i >= 4) { if (w["wahl"]!.AsArray().Count > 0) fragen++; string p = Path.Combine(o, "x"); Directory.CreateDirectory(p); s.Kern.NachEntscheidung(); File.Copy(SpielstandDatei.Pfad(o, SpielstandDatei.Erste), Path.Combine(p, "spielstand.json"), true); n = new SeitenTests.Spieler(p, 99); n.Sende("start", "laden"); Ist.Gleich(w.ToJsonString(), n.Werte("abenteuer").ToJsonString(), kurz + " nach dem Laden"); var a = Was(w, new Random(i)); Zeige(n, "abenteuer", a.Item1, a.Item2); w = Zeige(s, "abenteuer", a.Item1, a.Item2); Ist.Gleich(w.ToJsonString(), s.Werte("abenteuer").ToJsonString(), "Ansehen ändert nichts"); Ist.Gleich(w.ToJsonString(), n.Werte("abenteuer").ToJsonString(), $"{kurz}, Schritt {i} nach dem Laden"); n.Dispose(); n = null; }
                    else { var a = Was(w, r); w = Zeige(s, "abenteuer", a.Item1, a.Item2); }
                }
            }
            finally { n?.Dispose(); s?.Dispose(); Ort.Aufraeumen(o); }
        }
        Ist.Wahr(fragen > 3, $"auch bei offener Frage, {fragen} mal");
    }

    [Pruefung]
    public static void Wasser_im_Weg_fragt_nur_wenn_man_es_will()
    {
        int gefragt = 0; foreach (var wahl in new[] { Wasserwahl.Fragen, Wasserwahl.Umweg, Wasserwahl.Hindurch })
        {
            int fragen = 0, durch = 0, umweg = 0; for (int saat = 0; saat < 4; saat++)
            {
                var k = new Spielkern(Ort.Wurzel(), 40 + saat); k.Starte(); var a = k.Abenteuerregeln.Alle.First(x => x.Kurz == "neuseeland"); var leute = Enumerable.Range(0, 2).Select(i => k.AbenteuerMitglied(Teams.AusVorlage(k.Anlage, k.Kartei, k.Wuerfel, new Vorlage(Schwerpunkt.UeberlebenEntdecken, Vorlagenstufe.ImLandVorn), 1975).Nummer, i == 0)).ToArray();
                var t = k.BeginneAbenteuer(a.Ziel, new DateOnly(1975, 12, 1), leute, leute[0].Nummer, wasser: wahl); for (int i = 0; i < 400 && !t.Fertig; i++) { if (t.Frage is { } f) { if (f.Worum is not null) fragen++; k.BeantworteAbenteuer(f.Rat); } else k.AbenteuerTag(); durch += t.Ereignisse.Count(e => e.Kennung is "abenteuer.fluss_durch" or "abenteuer.mitgerissen"); umweg += t.Ereignisse.Count(e => e.Kennung == "abenteuer.fluss_umweg"); t.Ereignisse.Clear(); }
            }
            if (wahl == Wasserwahl.Fragen) gefragt = fragen; else Ist.Gleich(0, fragen, "gefragt bei " + wahl); if (wahl == Wasserwahl.Hindurch) Ist.Wahr(durch > umweg, $"hindurch {durch}, außen herum {umweg}"); if (wahl == Wasserwahl.Umweg) Ist.Wahr(umweg > durch, $"außen herum {umweg}, hindurch {durch}");
        }
        Ist.Wahr(gefragt > 3, $"sonst wird gefragt, {gefragt} mal");
    }

    /// <summary>Was der Spieler zu Möglichkeiten meint, passt zur Gefahr, so wie er sie einschätzt (Nachtrag zu S8.2). Alle Fragen aller Abenteuer.</summary>
    [Pruefung]
    public static void Die_Meinung_passt_zur_Gefahr()
    {
        var paare = new SortedDictionary<string, int>(StringComparer.Ordinal); var meint = new SortedDictionary<string, string>(StringComparer.Ordinal); int andere = 0; var wort = new[] { "entscheiden.meinung_wohl", "entscheiden.meinung_zu_heiss", "entscheiden.meinung_zu_gefaehrlich", "entscheiden.meinung_niemals" };
        for (int saat = 0; saat < 60; saat++)
        {
            var k = new Spielkern(Ort.Wurzel(), 700 + saat); k.Starte(); var a = k.Abenteuerregeln.Alle.ElementAt(saat % k.Abenteuerregeln.Alle.Count); var stufe = (Vorlagenstufe)(4 + saat / 20 * 2); var los = new DateOnly(2000, a.LosMonat, 5);
            var leute = Enumerable.Range(0, 3).Select(i => k.AbenteuerMitglied(Teams.AusVorlage(k.Anlage, k.Kartei, k.Wuerfel, new Vorlage(Schwerpunkt.UeberlebenEntdecken, stufe), 2000).Nummer, i == 0)).ToArray(); var t = k.BeginneAbenteuer(a.Ziel, los, leute, leute[0].Nummer); var r = new Random(saat);
            for (int i = 0; i < 300 && !t.Fertig; i++)
            {
                t.Ereignisse.Clear(); if (t.Frage is not { } f) { k.AbenteuerTag(); continue; }
                var w = f.Wahlen; if (f.Worum is not null) { string p = f.Worum + ": " + wort.ToList().IndexOf(w[0].Meinung!) + "/" + wort.ToList().IndexOf(w[1].Meinung!); paare[p] = paare.GetValueOrDefault(p) + 1; if (w[0].Gefahr - w[1].Gefahr >= 9) Ist.Wahr(w[0].Meinung != w[1].Meinung || w[0].Meinung!.EndsWith("gefaehrlich", StringComparison.Ordinal) || w[0].Meinung!.EndsWith("niemals", StringComparison.Ordinal), $"{a.Kurz}: hindurch {w[0].Gefahr:0} und außen herum {w[1].Gefahr:0} klingen gleich"); } else andere++; if (f.Worum is null) foreach (var x in w) { string p = "sonst " + x.Tat; meint[p] = meint.GetValueOrDefault(p, "") + wort.ToList().IndexOf(x.Meinung!); }
                Ist.Wahr(w.All(x => x.Meinung is not null), "jede Möglichkeit hat eine Meinung"); k.BeantworteAbenteuer(f.Worum is null ? f.Rat : r.Next(2));
            }
        }
        Console.WriteLine("       " + string.Join(", ", paare.Select(x => $"{x.Key} {x.Value} mal")) + $", andere Fragen {andere}" + string.Concat(meint.Select(x => $"\n       {x.Key} " + string.Join("/", "0123".Select(c => x.Value.Count(d => d == c)))))); Ist.Wahr(paare.Where(x => x.Key[^1] != x.Key[^3]).Sum(x => x.Value) > paare.Sum(x => x.Value) / 2, "am Wasser klingt es meistens verschieden");
    }

    /// <summary>Ab 2010 kommt auf Grönland selten jemand geflogen (Frage 25), in bewohnten Gegenden holt einer Leute aus dem Dorf (Frage 26).</summary>
    [Pruefung]
    public static void Hilfe_auf_Groenland_und_aus_dem_Dorf()
    {
        var k = new Spielkern(Ort.Wurzel(), 5); k.Starte(); foreach (string kurz in new[] { "groenland_quer", "groenland_laengs" }) { var karte = k.Abenteuerkarte(k.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel); Ist.Gleich(Kern.Notfall.Rettungsstufe.Niemand, k.AbenteuerRettung(karte, 2009).Stufe, kurz + " 2009"); Ist.Gleich(Kern.Notfall.Rettungsstufe.Selten, k.AbenteuerRettung(karte, 2010).Stufe, kurz + " 2010"); }
        var leute = Enumerable.Range(0, 2).Select(_ => k.AbenteuerMitglied(Teams.AusVorlage(k.Anlage, k.Kartei, k.Wuerfel, new Vorlage(Schwerpunkt.UeberlebenEntdecken, Vorlagenstufe.SehrGut), 1970).Nummer)).ToArray(); var t = k.BeginneAbenteuer(k.Abenteuerregeln.Alle.First(a => a.Kurz == "amazonas_fuss").Ziel, new DateOnly(1970, 4, 2), leute); for (int i = 0; i < 12; i++) k.AbenteuerTag(); t.Ereignisse.Clear();
        k.Koerperregeln.Verunglueckt(leute[1].Koerper, new Unfall(Unfallursache.Sturz, Unfallfolge.Schwer, 0, false, 12), k.Wuerfel, t.Meldungen); if (!leute[1].Lebt || leute[1].Koerper.Gehen.Kann == Kann.Selbst) throw new PruefungFaelltAus("der Unfall ging anders aus"); var melde = new List<string>(); int tage = 0; while (!t.Fertig && tage++ < 60) { k.AbenteuerTag(); melde.AddRange(t.Ereignisse.Select(e => e.Kennung)); t.Ereignisse.Clear(); }
        Ist.Wahr(melde.Contains("abenteuer.holt_hilfe") && (melde.Contains("abenteuer.hilfe_aus_dorf") || melde.Contains("berg.tot") || melde.Contains("berg.besser")), "einer holt Leute: " + string.Join(", ", melde.Distinct()));
    }

    /// <summary>Der Rand der Reliefkarte läuft bei allen Karten weich aus, und unter der Route liegt trotzdem Gelände (Nachtrag zu S8.2).</summary>
    [Pruefung]
    public static void Der_Kartenrand_ist_weich()
    {
        var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(); foreach (var (ziel, name, _) in k.Abenteuerliste)
        {
            var karte = k.Abenteuerkarte(ziel); var p = Enumerable.Range(0, 200).Select(i => karte.Lage(karte.LaengeKm * i / 199)).ToArray(); var (mx, my) = p[100]; double halb = Math.Clamp(karte.LaengeKm * 60, 8000, 90000);
            foreach (var aus in new[] { Kartenausschnitt.Um(p.Min(x => x.X), p.Min(x => x.Y), p.Max(x => x.X), p.Max(x => x.Y), 1000, 980, .12), Kartenausschnitt.Um(mx - halb, my - halb, mx + halb, my + halb, 1000, 980, 0) })
            {
                var (roh, w, h) = Reliefbild.Deckend(karte, aus); if (roh.Length == 0) continue; int sprung = 0; for (int y = 1; y < h; y++) for (int x = 1; x < w; x++) sprung = Math.Max(sprung, Math.Max(Math.Abs(roh[y * (w + 1) + 1 + x] - roh[y * (w + 1) + x]), Math.Abs(roh[y * (w + 1) + 1 + x] - roh[(y - 1) * (w + 1) + 1 + x])));
                double kachel = karte.Kachelpunkte * karte.Aufloesung / aus.MeterJePunkt / (aus.Px / (double)w); Ist.Wahr(kachel < 5 || sprung < 255 / Math.Min(kachel * .2, 3), $"{name}: harter Rand, Sprung {sprung} bei {kachel:0} Punkten je Kachel");
                int gut = 0, alle = 0; foreach (var q in p) { var (x, y) = aus.Im(q.X, q.Y); int u = (int)(x * w / aus.Px), v = (int)(y * h / aus.Py); if (u < 0 || v < 0 || u >= w || v >= h) continue; alle++; if (roh[v * (w + 1) + 1 + u] > 150) gut++; } Ist.Wahr(gut >= alle * .7, $"{name}: unter der Route fehlt das Gelände, {gut} von {alle}");
            }
        }
    }

    [Pruefung]
    public static void Alle_Orte_haben_einen_englischen_Namen()
    {
        var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(); var deutsch = new System.Text.RegularExpressions.Regex(@"[äöüß]|\b(der|die|das|am|im|bei|bis|nach|und|von|zum|zur|Aufstieg|Abstieg|Rand|Ufer|Lager|Gletscher|Plateau (Mitte|zum|unter)|Weg|Anstieg)\b|gletscher|station\b|küste", System.Text.RegularExpressions.RegexOptions.CultureInvariant); var falsch = new List<string>();
        foreach (var (ziel, name, _) in k.Abenteuerliste) { var karte = k.Abenteuerkarte(ziel); foreach (string n in karte.Orte.Select(o => o.Name).Concat(karte.Abschnitte.Select(a => a.Name)).Append(name)) if (k.Bergnamen.Ort(karte.Ordner, n, true) is var e && deutsch.IsMatch(e) && !e.Contains("whaling station", StringComparison.Ordinal) && !e.Contains("degree to the station", StringComparison.Ordinal)) falsch.Add(e); }
        Ist.Wahr(falsch.Count == 0, "noch deutsch: " + string.Join(", ", falsch));
    }
}
