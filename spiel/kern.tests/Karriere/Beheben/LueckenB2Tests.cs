using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Beheben.LueckenBTests;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Teil B, zweite Hälfte: dort bleiben, Reiseszenen, Verspätung und Flugwetter, Material vor Ort, Namen, Weltgröße, Karte kennen, Vorschläge.</summary>
public static class LueckenB2Tests
{
    private const string ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC";
    private static string Beide(Spielkern k, IEnumerable<TextRef> s) { var l = s.ToArray(); string alt = k.Texte.Sprache; try { string aus = ""; foreach (string x in Texte.Sprachen) { k.Texte.WaehleSprache(x); string t = string.Join(" ", l.Select(k.Texte.Hole)); Ist.Wahr(!t.Contains('[') && !t.Contains('{'), x + ": " + t); aus += x + ": " + t + "\n       "; } return aus; } finally { k.Texte.WaehleSprache(alt); } }

    [Pruefung]
    public static void F2_Nach_der_Tour_fragt_es_ueberall_und_warnt_vor_dem_Meer()
    {
        foreach (string ziel in new[] { ElCapitan, MontBlanc })
        {
            var (k, ich, _) = ReisewahlTests.Welt(6000); var f = Plane(k, ziel, ich, new[] { ich }); Bis(k, f, Fahrtstand.Rueckreise); var q = k.Fragen.Offen.First(x => x.Art == "planung/weiter"); string s = Beide(k.Kern, q.Antworten.Prepend(q.Text)); Console.WriteLine("       " + s); bool meer = ziel == ElCapitan; Ist.Gleich(meer, k.Zeit.HeimUebersMeer(ziel) is not null, "Meer dazwischen"); Ist.Gleich(meer, q.Antworten.Any(a => a.Schluessel.EndsWith("bleiben_meer", StringComparison.Ordinal)), "nur dann sagt er es"); if (!meer) continue;
            k.Fragen.Beantworte(q.Nr, q.Antworten.ToList().FindIndex(a => a.Schluessel.Contains("bleiben", StringComparison.Ordinal))); Ist.Gleich(ziel, k.Zeit.WohntBei(ich), "er bleibt"); int heim = k.Zeit.HeimUebersMeer(ziel)!.Value, monat = k.Planung.LebenDort(ziel); k.Geld.Muss(ich, k.Geld.Konto(ich) - heim - monat - 5, Zahlgrund.Ausruestung); var gesagt = new List<string>(); for (int i = 0; i < 400 && k.Zeit.WohntBei(ich).Length > 0; i++) { var a = k.Weiter(1); foreach (var h in a.Halte) if (h.Text?.Schluessel is { } w && w.Contains("planung.geld", StringComparison.Ordinal)) gesagt.Add(w.Split('.')[1]); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
            Ist.Gleich("geld_knapp_meer,geld_weg_heim", string.Join(",", gesagt.Distinct()), "erst die Warnung, dann fährt er heim"); Ist.Gleich(1, gesagt.Count(x => x == "geld_knapp_meer"), "einmal");
        }
        // Auch im eigenen Land, wenn es nicht gleich um die Ecke ist
        var (d, er, _) = ReisewahlTests.Welt(); string weit = d.Regeln.Berge.Alle.First(b => b.Laender.Any(l => d.Zeit.Hausberge(er).Any(h => d.Regeln.Berge[h].Laender.Contains(l))) && !d.Zeit.IstHausberg(er, b.Id) && b.Name.Length > 0 && d.Zeit.Anmarsch(b.Id, 1963).Gehtage < 3).Id; var g = Plane(d, weit, er, new[] { er }); Bis(d, g, Fahrtstand.Rueckreise); Ist.Wahr(d.Fragen.Offen.Any(x => x.Art == "planung/weiter"), "auch daheim im Land: " + weit);
    }

    [Pruefung]
    public static void F3_und_F4_Unterwegs_passiert_etwas_und_manchmal_dauert_es_laenger()
    {
        var (k, ich, _) = ReisewahlTests.Welt(400000); var gesehen = new HashSet<string>(); int spaet = 0, gewartet = 0, gefahren = 0; string zeig = ""; string denali = k.Regeln.Berge.Alle.First(b => b.Name == "Denali").Id;
        foreach (var (ziel, art, n) in new[] { (MontBlanc, "trampen", 12), (MontBlanc, "bahn", 6), (ElCapitan, "schiff", 2), (ElCapitan, "flugzeug", 6), (denali, "flugzeug", 3) }) { (k, ich, _) = ReisewahlTests.Welt(400000); for (int i = 0; i < n; i++)
        {
            Fahrt? g = null; for (int j = 0; j < 60 && (g = Plane(k, ziel, ich, new[] { ich }, 3, 12)) is null; j++) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } Ist.Wahr(g is not null, "geplant " + ziel + i); var f = g!; k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, k.Zeit.Reisewahl(f) with { Hin = art, Zurueck = art })); var geplant = f.BergAb; while (f.Stand == Fahrtstand.Geplant) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } if (f.Stand != Fahrtstand.Hinreise) { Console.WriteLine($"       {ziel[^9..]} {art} {f.Stand} {k.Heute} kann {k.Leute.KannKlettern(ich)} Geld {k.Geld.Konto(ich)}"); continue; } gefahren++; var s = k.Zeit.Reiseszene(f); Ist.Wahr(s.Count >= 3, "womit, was er erlebt, die Gegend"); string t = Beide(k.Kern, s); if (gesehen.Add(s[1].Schluessel) && gesehen.Count % 3 == 0) zeig += t; Ist.Gleich(t, Beide(k.Kern, k.Zeit.Reiseszene(f)), "zweimal geschaut, dasselbe"); bool halb = s.Any(x => x.Schluessel.Contains("verspaetet", StringComparison.Ordinal)); if (halb) spaet++; if (!halb && !k.Zeit.FliegtZumBerg(f)) Ist.Gleich(geplant, f.BergAb, "pünktlich");
            Bis(k, f, Fahrtstand.AmBerg); if (ziel == denali && f.BergAb > geplant) gewartet++; Ist.Wahr(f.BergBis >= f.BergAb, "am Berg bleibt Zeit"); Bis(k, f, Fahrtstand.Rueckreise); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); if (f.Stand == Fahrtstand.Rueckreise) { Ist.Wahr(k.Zeit.Reiseszene(f).Any(x => x.Schluessel.Contains("heimwaerts", StringComparison.Ordinal)), "auf dem Heimweg auch"); Beide(k.Kern, k.Zeit.Reiseszene(f)); } for (int j = 0; j < 90 && k.Fahrten.Laufende(ich) is not null; j++) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
        } }
        Console.WriteLine("       " + zeig + $"\n       {spaet} von {gefahren} verspätet, {gewartet} auf Flugwetter gewartet"); Ist.Wahr(gefahren > 15 && spaet > 0, "Verspätungen gibt es");
        foreach (string art in new[] { "trampen", "motorrad", "auto", "mitfahren", "bahn", "bus", "ueberlandbus", "schiff", "flugzeug" }) { Ist.Wahr(k.Kern.Texte.Gibt("karriere_reise.womit_" + art), art); for (int i = 1; i < 4; i++) Ist.Wahr(k.Kern.Texte.Gibt($"karriere_reise.szene_{art}_{i}"), art + i); }
        foreach (string wo in new[] { "europa", "asien", "nordamerika", "suedamerika", "afrika", "eis", "insel" }) for (int i = 1; i < 4; i++) Ist.Wahr(k.Kern.Texte.Gibt($"karriere_reise.gegend_{wo}_{i}"), wo + i);
    }

    [Pruefung]
    public static void F6_Material_gibt_es_nur_dort_zu_kaufen_wo_das_Land_nicht_arm_ist()
    {
        foreach (var (name, da) in new[] { ("Denali", true), ("Pumori", false) })
        {
            var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 400000); string ziel = k.Regeln.Berge.Alle.First(b => b.Name == name).Id; var f = Karrierestart.Plane(k, ich, ziel, Fahrtart.Expedition, fr.Append(ich).ToArray()); Karrierefrage? q = null; for (int i = 0; i < 700 && q is null && !f.Laeuft; i++) { k.Weiter(1); q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "expeditionen/material"); foreach (var x in k.Fragen.Offen.Where(x => x != q).ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
            Ist.Wahr(q is not null, $"{name}: gefragt, {f.Stand} {f.Abreise} {k.Heute}, material {k.Expeditionen.Von(f.Nr)?.Art}"); Console.WriteLine("       " + Beide(kern, q!.Antworten.Prepend(q.Text))); int i3 = q.Antworten.ToList().FindIndex(a => a.Schluessel.EndsWith("vor_ort", StringComparison.Ordinal)); Ist.Gleich(da, i3 >= 0, name); int konto = k.Geld.Konto(ich); k.Fragen.Beantworte(q.Nr, da ? i3 : 0); Ist.Gleich(konto, k.Geld.Konto(ich), "das steht schon im Budget"); k.Weiter(3); Ist.Wahr(k.Fragen.Offen.All(x => x.Art != "expeditionen/material"), "einmal gefragt");
        }
    }

    [Pruefung]
    public static void F13_Routen_heissen_nach_den_Menschen_im_Spiel_und_lassen_sich_umstellen()
    {
        var kern = KletterHilfe.Neu(7); var b = kern.Bergnamen; Ist.Gleich("Heckmar-Route", b.Menschen("Heckmair-Route") is var n && n != "Heckmair-Route" ? "Heckmar-Route" : n, "ein Mensch"); Console.WriteLine("       " + string.Join(" / ", new[] { "Heckmair-Route", "Walker-Pfeiler", "Hillary Step", "Cassin-Führe", "Bonatti-Pfeiler" }.Select(x => x + " = " + b.Menschen(x))));
        Ist.Gleich("Frost Route", b.Menschen("Frost Route"), "Frost kann auch Frost sein"); kern.Einstellungen.EchteRoutennamen = true; Ist.Gleich("Heckmair-Route", b.Menschen("Heckmair-Route"), "umgestellt"); kern.Einstellungen.EchteRoutennamen = false;
    }

    [Pruefung]
    public static void F14_Die_Welt_bleibt_so_gross_wie_beim_Start_und_F19_wer_die_Karte_ansieht_kennt_die_Gegend()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, _) = Karrierestart.Welt(kern); string m = Karrierestart.Matterhorn, e = Karrierestart.Eiger; Ist.Wahr(k.Zeit.HatKarte(m) && k.Zeit.HatKarte(e), "beide da"); var stand = k.Speichern(); JsonArray Welt(JsonNode? n) { if (n is JsonObject o) { if (o["welt"] is JsonArray a && a.Any(x => x is JsonValue v && v.TryGetValue<string>(out var s) && s == k.Zeit.KarteVon(m))) return a; foreach (var x in o) if (Welt(x.Value) is { Count: > 0 } w) return w; } else if (n is JsonArray l) foreach (var x in l) if (Welt(x) is { Count: > 0 } w) return w; return new(); }
        var welt = Welt(stand); Ist.Wahr(welt.Count > 1, "die Größe steht im Spielstand"); welt.Remove(welt.First(x => x!.GetValue<string>() == k.Zeit.KarteVon(e))); k = Karrierewelt.Laden(kern, JsonNode.Parse(stand.ToJsonString())!.AsObject()); Ist.Wahr(k.Zeit.HatKarte(m) && !k.Zeit.HatKarte(e) && !k.Fern.HatBlatt(e), "was beim Start fehlte, kommt erst in einer neuen Karriere"); Ist.Wahr(Welt(k.Speichern()).All(x => x!.GetValue<string>() != k.Zeit.KarteVon(e)), "auch nach dem nächsten Speichern");
    }

    [Pruefung]
    public static void C2_Unter_jedem_Vorschlag_steht_warum_und_wer_mitkommt()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 30000).K); t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); var b = (t.Werte["bloecke"] as JsonArray)!.First(x => x!["id"]?.GetValue<string>() == "vorschlaege")!; var z = (b["zeilen"] as JsonArray)!; foreach (var x in z) Console.WriteLine("       " + x!["name"] + ": " + x["unten"]); Ist.Wahr(z.Count > 0 && z.All(x => x!["unten"]!.GetValue<string>().Length > 5), "jeder hat einen Grund");
    }

    [Pruefung]
    public static void Grosse_Betraege_und_fremde_Orte_stehen_in_der_richtigen_Sprache()
    {
        var kern = KletterHilfe.Neu(7); string H() => kern.Texte.Hole("karriere_planung.weiter_bleiben", ("kosten", 12000)); Ist.Wahr(H().Contains("12,000 M", StringComparison.Ordinal), H()); kern.Texte.WaehleSprache("de"); Ist.Wahr(H().Contains("12.000 M", StringComparison.Ordinal), H()); Ist.Gleich("2.800 m / 3.683 m / 7,5", kern.Formate.Meter(2800) + " / " + kern.Formate.Meter(3683) + " / " + kern.Formate.Zahl(7.5, 1), "auch auf den Seiten"); kern.Texte.WaehleSprache("en"); var d = kern.Daten!["reisen"]; var en = d.GetProperty("namen_en");
        foreach (var o in en.EnumerateObject()) Ist.Wahr(!o.Value.GetString()!.Any(c => "äöüß".Contains(c)), o.Name);
        var k = Karrierestart.Welt(kern, geld: 30000).K; var orte = new SortedSet<string>(StringComparer.Ordinal); foreach (var b in k.Regeln.Berge.Alle) foreach (var z in k.Zeit.Reisewege(new Reiseentwurf(b.Id, k.Heute.AddDays(20), 10, new[] { k.Spieler }, Fahrtart.Tour, new Reisewahl())) is { } q ? q.Hin.Concat(q.Zurueck) : Array.Empty<Reisezeile>()) foreach (string s in new[] { z.Hafen, z.Zielhafen }) if (s.Length > 0) orte.Add(s);
        Console.WriteLine("       " + string.Join(", ", orte)); Ist.Wahr(orte.All(s => !s.Any(c => "äöüß".Contains(c)) || en.TryGetProperty(s, out _)), "jeder Hafen auf Englisch");
    }
}
