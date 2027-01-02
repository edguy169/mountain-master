using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Seiten;

/// <summary>EICHEN-O Punkt 1: was der Spieler bei einer Expedition liest, nach den Funden in BERICHT_REDPROTO.md.</summary>
public static class RedprotoSeitenTests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static GanzeTour Everest(int saat, int monat = 4, int leute = 6, string stil = "Siege", string stufe = "Elite")
    {
        var t = new GanzeTour(saat); Spieltest.Stufe = stufe; try { Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Monat = monat, Leute = leute, Stil = stil }); } finally { Spieltest.Stufe = null; } return t;
    }
    private static void Setze(object o, string name, object wert) => o.GetType().GetProperty(name)!.GetSetMethod(true)!.Invoke(o, new[] { wert });
    private static void Los(GanzeTour t) { t.Klick("los"); for (int i = 0; i < 5 && (t.Drueber ?? t.Seite) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); }

    /// <summary>66: Auf der Packseite stehen so viele Lager und so viel darin wie danach in der Expedition.</summary>
    [Pruefung]
    public static void Gepackt_wird_was_danach_gilt()
    {
        for (int saat = 1; saat <= 3; saat++)
        {
            using var t = Everest(saat); var da = t.Werte["lager"]!.AsArray().Select(l => S(l!["was"])).ToArray(); Los(t); var x = t.Kern.Expedition!; Ist.Gleich(x.Letztes, da.Length, $"Lauf {saat}: so viele Lager wie beim Packen");
            for (int i = 0; i < da.Length; i++) { double r = Math.Ceiling(x.Plan.Bedarf[i].Rationen); Ist.Wahr(r < 1 ? !da[i].Contains("rations", StringComparison.Ordinal) : da[i].Contains("rations " + r.ToString("0"), StringComparison.Ordinal), $"Lauf {saat}, Lager {i + 1}: {r} Rationen, gepackt „{da[i]}“"); }
        }
    }

    /// <summary>85: Ohne Flasche gewählt, gilt das beim Packen. Seit EICHEN-P wählt jeder für sich, für die anderen liegen weiter welche oben.</summary>
    [Pruefung]
    public static void Ohne_Sauerstoff_gilt_auch_beim_Packen()
    {
        using var t = Everest(2); t.Klick("zurueck"); Ist.Gleich(Seitennamen.Team, t.Seite, "zurück zum Team"); t.Klick("zurueck"); var z = t.Werte["zeilen"]!.AsArray().First(q => S(q!["id"]) == "flaschen")!; if (S(z["wert"]) != "No") t.Klick("zeile_aendern", ("zeile", "flaschen"), ("richtung", 1)); Ist.Gleich("No", S(t.Werte["zeilen"]!.AsArray().First(q => S(q!["id"]) == "flaschen")!["wert"]), "ohne Sauerstoff"); t.Klick("weiter"); t.Klick("weiter");
        Ist.Gleich(Seitennamen.Packliste, t.Seite, "Packliste"); Ist.Wahr(t.Werte["lager"]!.AsArray().Count > 0, "es gibt Lager"); var zeilen = t.Werte["zeilen"]!.AsArray().Where(x => S(x!["id"]).StartsWith("flasche_", StringComparison.Ordinal)).ToArray(); Ist.Gleich("Without", S(zeilen[0]!["wert"]), "ich gehe ohne"); bool andere = zeilen.Any(x => S(x!["wert"]) != "Without");
        Ist.Gleich(andere, t.Werte["lager"]!.AsArray().Any(l => S(l!["was"]).Contains("oxygen bottles", StringComparison.Ordinal)), "Flaschen liegen nur oben, wenn jemand welche nimmt (P176)");
    }

    /// <summary>64: Das Essen reicht für die Nächte, die dastehen, oder es steht da, dass es nicht reicht.</summary>
    [Pruefung]
    public static void Essen_passt_zu_den_Naechten()
    {
        foreach (string stufe in new[] { "4", "Elite" })
        {
            using var t = Everest(1, 5, 2, "Alpine style", stufe); double essen = t.Kern.Werte.Stand()["vorher"]!["Packliste"]!.AsArray().Take(2).Min(s => s!.AsArray().Where(x => S(x!["Teil"]) == "essen").Sum(x => x!["Menge"]!.GetValue<double>())); int naechte = t.Kern.Werte.Stand()["vorher"]!["Naechte"]!.GetValue<int>();
            Console.WriteLine($"       {stufe}: {naechte} Nächte, {essen} Tage Essen, {t.Werte["gepackt"]}"); Ist.Wahr(essen >= naechte + 1 || S(t.Werte["gepackt"]).Contains("hardly have the strength", StringComparison.Ordinal), "eine Rechnung oder eine Warnung");
        }
    }

    /// <summary>65: Zur falschen Jahreszeit warnt die Packseite, zur richtigen nicht.</summary>
    [Pruefung]
    public static void Falsche_Jahreszeit_steht_vorher_da()
    {
        foreach (var (monat, warnt) in new[] { (2, true), (4, false), (7, true), (9, false) }) { using var t = Everest(1, monat); Ist.Gleich(warnt, S(t.Werte["gepackt"]).Contains("At this time of year", StringComparison.Ordinal), $"Monat {monat}"); }
    }

    /// <summary>67: Dasselbe Lager hat auf jeder Seite dieselbe Höhe.</summary>
    [Pruefung]
    public static void Ein_Lager_hat_eine_Hoehe()
    {
        using var t = Everest(3); Los(t); var karte = t.Werte["berg"]!["lager"]!.AsArray().Select(l => S(l!["hoehe"])).ToHashSet(); t.Zeig(Seitennamen.Planung); string plan = S(t.Werte["zeilen"]!.AsArray().First(z => S(z!["id"]) == "lager")!["wert"]);
        var hoehen = System.Text.RegularExpressions.Regex.Matches(plan, @"\d+,\d{3}").Select(m => m.Value).ToArray(); Ist.Wahr(hoehen.Length > 2, plan); foreach (string h in hoehen) Ist.Wahr(karte.Any(k => k.Contains(h, StringComparison.Ordinal)), $"{h} steht nicht auf der Zeichnung: {string.Join(", ", karte)}");
    }

    /// <summary>18 und 92: Soll ein Kranker hinauf, steht es an der Aufgabe und das Spiel fragt nach. Nein lässt ihn unten.</summary>
    [Pruefung]
    public static void Kranke_gehen_nicht_ohne_Nachfrage_hinauf()
    {
        foreach (bool ja in new[] { false, true })
        {
            using var t = Everest(4); Los(t); var x = t.Kern.Expedition!; var er = x.Leute.First(l => !l.Hochtraeger && !l.M.Spieler); t.Kern.Koerperregeln.Verletze(er.M.Koerper, Zustandsart.Schulter, Stufe.Schwer); t.Zeig(Seitennamen.Expedition); var gruppen = t.Werte["gruppen"]!.AsArray(); int g = gruppen.ToList().FindIndex(q => q!["leute"]!.AsArray().Any(l => S(l!["name"]).Contains(er.M.Wer.Name.Split(' ')[0], StringComparison.Ordinal))); Ist.Wahr(g >= 0, "seine Gruppe");
            t.Klick("aendern", ("gruppe", g)); foreach (var l in t.Werte["leute"]!.AsArray().ToArray()) { bool soll = S(l!["id"]) == er.Nummer.ToString(); bool an = t.Werte["leute"]!.AsArray().First(q => S(q!["id"]) == S(l["id"]))!["an"]!.GetValue<bool>(); if (soll && !an) t.Klick("person", ("id", S(l["id"]))); }
            // Allein darf seit F23 keiner über Spalten, deshalb geht ein Gesunder mit
            string mit = S(t.Werte["leute"]!.AsArray().First(l => S(l!["id"]) != er.Nummer.ToString())!["id"]); if (!t.Werte["leute"]!.AsArray().First(l => S(l!["id"]) == mit)!["an"]!.GetValue<bool>()) t.Klick("person", ("id", mit));
            foreach (var l in t.Werte["leute"]!.AsArray().ToArray()) if (S(l!["id"]) != er.Nummer.ToString() && S(l["id"]) != mit && l["an"]!.GetValue<bool>()) t.Klick("person", ("id", S(l["id"])));
            var hinauf = t.Werte["am_berg"]!.AsArray().First(a => !S(a!["id"]).EndsWith("_0", StringComparison.Ordinal))!; Ist.Wahr(S(hinauf["warnung"]).Contains("sick", StringComparison.Ordinal), $"Warnung: {hinauf["warnung"]}"); t.Klick("aufgabe", ("id", S(hinauf["id"]))); t.Klick("fertig");
            Ist.Gleich(Seitennamen.Frage, t.Drueber ?? t.Seite, "das Spiel fragt nach"); t.Klick("antwort", ("nr", ja ? 0 : 1)); Ist.Gleich(ja, t.Kern.Werte.Stand()["tour"]!["VonHand"]!.AsArray().Any(h => h!["Wer"]!.GetValue<int>() == er.Nummer), ja ? "trotzdem eingeteilt" : "nicht eingeteilt");
        }
    }

    /// <summary>88: Es stehen nur so viele Zelte, wie Material da ist.</summary>
    [Pruefung]
    public static void Nur_vorhandene_Zelte_stehen()
    {
        using var t = Everest(5); Los(t); var x = t.Kern.Expedition!; var (vor, _) = x.Berg.Nacht(x.Lager[1].Feld, x.Heute, x.Leute.Take(6).Select(l => l.M.Koerper).ToArray(), false, true, 1); Ist.Wahr(vor is not null, "das Lager steht im Buch"); Ist.Gleich(1, vor!.Value.Brauchbar + vor.Value.Kaputt, "ein Zelt für sechs, mehr Material ist nicht da");
    }

    /// <summary>19: Wer so krank ist, dass er heimfährt, verschwindet nicht wortlos. Vorher steht es an der Aufgabe, danach am Abend.</summary>
    [Pruefung]
    public static void Wer_heimfaehrt_steht_am_Abend_da()
    {
        using var t = Everest(6); Los(t); var x = t.Kern.Expedition!; var er = x.Leute.First(l => !l.Hochtraeger && !l.M.Spieler); t.Kern.Koerperregeln.Verletze(er.M.Koerper, Zustandsart.Schulter, Stufe.Schwer); Ist.Wahr(x.FaehrtUntenHeim(er.Nummer), "mit so einer Verletzung ist Schluss"); t.Klick("vorspulen", ("wie", "tag")); if ((t.Drueber ?? t.Seite) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        string abend = t.Werte["abend"]!.ToJsonString(); Ist.Wahr(er.Heim && abend.Contains("back", StringComparison.Ordinal) && abend.Contains("home", StringComparison.Ordinal), $"heim {er.Heim}, Ereignisse {string.Join(" ", x.Ereignisse.Select(e => e.Kennung))}, am Abend: {abend}");
    }

    /// <summary>26: Ist Schluss, bietet keine Seite mehr an hinaufzugehen, auch wenn es vorher fest so eingeteilt war.</summary>
    [Pruefung]
    public static void Beim_Abzug_wird_nichts_nach_oben_angeboten()
    {
        bool geprueft = false;
        for (int saat = 1; saat <= 8; saat++)
        {
            using var t = Everest(saat); Los(t); var x = t.Kern.Expedition!; for (int i = 0; i < 20 && x.Stand == Expeditionsstand.Laeuft && x.Da.Count(o => o.Wo > 0) < 2; i++) { t.Klick("vorspulen", ("wie", "tag")); for (int k = 0; k < 5 && (t.Drueber ?? t.Seite) == Seitennamen.Frage; k++) t.Klick("antwort", ("nr", 0)); } t.Zeig(Seitennamen.Expedition); var gruppen = t.Werte["gruppen"]!.AsArray(); bool eingeteilt = false;
            for (int g = 0; g < gruppen.Count && !eingeteilt; g++)
            {
                t.Klick("aendern", ("gruppe", g)); var hinauf = t.Werte["am_berg"]!.AsArray().FirstOrDefault(a => S(a!["id"]) is var id && !id.EndsWith("_0", StringComparison.Ordinal)); if (hinauf is null) { t.Klick("zurueck"); continue; }
                t.Klick("aufgabe", ("id", S(hinauf["id"]))); t.Klick("ruhig"); t.Klick("fertig"); if ((t.Drueber ?? t.Seite) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); eingeteilt = true;
            }
            if (!eingeteilt) continue; x.BrichAb(); if (!x.ZiehtAb) continue; geprueft = true; t.Zeig(Seitennamen.Expedition);
            string alles = t.Werte["jetzt"]!.ToJsonString() + t.Werte["gruppen"]!.ToJsonString(); Ist.Wahr(!alles.Contains("Move up", StringComparison.Ordinal) && !alles.Contains("Carry loads", StringComparison.Ordinal) && !alles.Contains("Prepare", StringComparison.Ordinal), $"Lauf {saat}: {alles}");
        }
        Ist.Wahr(geprueft, "ein Abzug mit fester Einteilung");
    }

    /// <summary>Unfall und Rettung, die im Lager gemeldet wurden, stehen am Ende im Bericht, auch wenn der Abend sie längst erzählt hat (EICHEN-O, Verdacht).</summary>
    [Pruefung]
    public static void Unfall_und_Rettung_im_Lager_stehen_im_Bericht()
    {
        using var t = Everest(6); Los(t); var x = t.Kern.Expedition!; var er = x.Leute.First(l => !l.Hochtraeger && !l.M.Spieler); var tag = x.Heute;
        x.Ereignisse.Add(MountainMaster.Kern.Entscheiden.Bergereignis.Neu("berg.verletzt_schwer", tag, 9, x.Lager[0].Feld, new[] { er.Nummer }, new object[] { "x" }));
        x.Ereignisse.Add(MountainMaster.Kern.Entscheiden.Bergereignis.Neu("berg.gerettet", tag, 11, x.Lager[0].Feld, new[] { er.Nummer }));
        void Tag() { t.Klick("vorspulen", ("wie", "tag")); for (int k = 0; k < 5 && (t.Drueber ?? t.Seite) == Seitennamen.Frage; k++) t.Klick("antwort", ("nr", 0)); }
        Tag(); Ist.Wahr(x.Ereignisse.All(e => e.Kennung != "berg.gerettet"), "der Abend hat die Liste geleert"); x.BrichAb(); for (int i = 0; i < 10 && t.Seite != Seitennamen.Bericht; i++) Tag();
        Ist.Gleich(Seitennamen.Bericht, t.Seite, "Bericht"); var namen = t.Werte["zeilen"]!.AsArray().Select(z => S(z!["name"]) + "|" + S(z["wert"])).ToArray(); string alles = string.Join("\n", namen);
        Ist.Wahr(namen.Count(z => z.StartsWith("Accident|", StringComparison.Ordinal)) == 1, "der Unfall einmal: " + alles); Ist.Wahr(namen.Count(z => z.StartsWith("Rescue|", StringComparison.Ordinal)) == 1, "die Rettung einmal: " + alles);
    }

    /// <summary>92: Wer nicht trainieren darf, weil er krank ist, wird auch nicht ohne Warnung hinaufgeschickt.</summary>
    [Pruefung]
    public static void Was_das_Training_sperrt_warnt_auch_oben()
    {
        using var t = Everest(4); Los(t); var x = t.Kern.Expedition!; var er = x.Leute.First(l => !l.Hochtraeger && !l.M.Spieler); Setze(er.M.Koerper, "Hoehenkrankheit", 45.0); Setze(er, "Bekannt", false); Ist.Gleich(Lagergrund.Krank, x.KannHeute(er.Nummer, Tagwerk.Erkunden), "Erkunden gesperrt"); Ist.Wahr(x.ZuKrankFuerOben(er.Nummer), "dann auch oben eine Warnung");
    }

    /// <summary>67: Auf der Höhenzeichnung steht die Höhe nur einmal, nicht noch im Namen, auch in Fuß.</summary>
    [Pruefung]
    public static void Die_Hoehe_steht_auf_der_Zeichnung_nur_einmal()
    {
        var m = typeof(MountainMaster.Kern.Seiten.Spiel.Spielwerte).GetMethod("OhneHoehe", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        foreach (var (rein, raus) in new[] { ("the Base Camp in the Barun Valley at 4,850 m", "The Base Camp in the Barun Valley"), ("Base Camp in the Barun Valley, 4,700 m", "Base Camp in the Barun Valley"), ("Camp 2, on the glacier at 19,000 ft", "Camp 2, on the glacier"), ("Camp 1", "Camp 1") }) Ist.Gleich(raus, (string)m.Invoke(null, new object[] { rein })!, rein);
        using var t = Everest(3); Los(t); foreach (var l in t.Werte["berg"]!["lager"]!.AsArray()) Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(S(l!["name"]), @"\d (m|ft)$"), S(l["name"]));
    }

    /// <summary>20: Wer zusammenbricht, von dem steht am Abend da, wo er ist und wer bei ihm ist.</summary>
    [Pruefung]
    public static void Wer_zusammenbricht_steht_am_Abend_mit_Ort_da()
    {
        int gesehen = 0;
        for (int saat = 1; saat <= 10 && gesehen < 2; saat++)
        {
            using var t = Everest(saat); Los(t); var x = t.Kern.Expedition!; void Tag() { t.Klick("vorspulen", ("wie", "tag")); for (int k = 0; k < 5 && (t.Drueber ?? t.Seite) == Seitennamen.Frage; k++) t.Klick("antwort", ("nr", 0)); }
            for (int i0 = 0; i0 < 12 && t.Seite == Seitennamen.Expedition && x.Da.Count(o => o.Wo > 0) < 2; i0++) Tag(); if (t.Seite != Seitennamen.Expedition) continue; foreach (var l in x.Leute.Where(l => !l.M.Spieler)) Setze(l.M.Koerper, "Energie", 0.5); Tag(); if (t.Seite != Seitennamen.Expedition) continue;
            var abend = t.Werte["abend"]!.AsArray().Select(S).ToArray(); int i = Array.FindIndex(abend, z => z.Contains("can't go on", StringComparison.Ordinal)); if (i < 0) continue; gesehen++;
            Console.WriteLine("       " + string.Join(" | ", abend)); Ist.Wahr(i + 1 < abend.Length && (abend[i + 1].Contains("camp", StringComparison.OrdinalIgnoreCase) || abend[i + 1].Contains("disappeared", StringComparison.Ordinal)), "danach steht, wo er ist: " + string.Join(" | ", abend));
        }
        Ist.Wahr(gesehen > 0, "jemand ist zusammengebrochen");
    }
}
