using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Was Teams miteinander tun (S4.6): erzählen, zusammengehen, helfen, dazu die grobe Rechnung in der Ferne und der Spielstand.</summary>
public static class TeamsMiteinanderTests
{
    private static readonly DateOnly Juli = new(1966, 7, 1);
    private static void MoegenSich(Spielkern k, IEnumerable<int> a, IEnumerable<int> b, double wert) { foreach (int x in a) foreach (int y in b) { k.Beziehungen.Setze(x, y, wert, wert); k.Beziehungen.Setze(y, x, wert, wert); } }

    [Pruefung]
    public static void Zusammen_am_Seil_und_beide_waren_oben()
    {
        using var k = TeamHilfe.Kern(); int fest = 0, lose = 0, oben = 0, getrennt = 0, zusammen = 0;
        // Seit EICHEN-E geht die stärkere Seilschaft an brüchigem Fels schneller und wartet dann nicht mehr auf die schwächere. Zusammen gehen nur noch gleich Schnelle
        for (int i = 0; i < 60; i++)
        {
            k.Wuerfel.Seed($"zusammen|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i)); var x = k.BeginneMitAnderen(tag, false); var a = Leute(k, 2, 6, Neutral); var b = Leute(k, 2, 6, Neutral); var ta = k.LegeTeamAn(a, Mittellegi, tag, beginn: Um(tag, 3)); var tb = k.LegeTeamAn(b, Mittellegi, tag, beginn: Um(tag, 3.05)); MoegenSich(k, a, b, 85);
            bool f = false, l = false; int hoechstens = 0; x.NachSchritt = (_, _) => { foreach (var v in x.Zusammen.Where(v => !v.Hilft)) { f |= v.Fest; l |= !v.Fest; if (v.Fest) { hoechstens = Math.Max(hoechstens, v.A.Leute.Count); Ist.Wahr(v.B.Leute.Count == 0 && v.B.Stand == Gruppenstand.BeiAnderen, "wer mitgeht, steht nur an einer Stelle"); } } };
            Bis(k, Um(tag, 24 * 6)); if (f) { fest++; Ist.Gleich(4, hoechstens, "alle vier an einem Seil"); } if (l) lose++; if (f || l) zusammen++; if (x.Zusammen.Count == 0 && (f || l)) getrennt++;
            Ist.Folge(a.Order().ToArray(), ta.Leute.Select(m => m.Nummer).Order().ToArray(), "danach ist jeder wieder bei seinem Team"); Ist.Folge(b.Order().ToArray(), tb.Leute.Select(m => m.Nummer).Order().ToArray(), "danach ist jeder wieder bei seinem Team");
            // Wer mit den anderen oben war, hat den Gipfel auch in seinem eigenen Verlauf
            foreach (var (t, meine) in new[] { (ta, a), (tb, b) }) foreach (int nr in meine) { bool da = new[] { ta, tb }.Any(u => u.Tour!.Verlauf.Gipfel.Any(z => z.Leute.Contains(nr))); if (f && da) { oben++; Ist.Wahr(t.Tour!.Verlauf.Gipfel.Any(z => z.Leute.Contains(nr)), "der Gipfel steht auch bei seinem Team"); } }
            k.BeendeMitAnderen();
        }
        Console.WriteLine($"       sechzigmal: fest zusammen {fest}, lose {lose}, wieder getrennt {getrennt}, Gipfel in beiden Verläufen {oben}"); Ist.Wahr(fest > 0 && oben > 0, "wer gleich schnell ist und sich mag, geht am selben Seil weiter"); Ist.Gleich(zusammen, getrennt, "unten sind alle wieder für sich");
    }

    [Pruefung]
    public static void Teamspieler_bleiben_beim_Schwaecheren()
    {
        // Die erste Seilschaft ist die mit diesem Charakter, die zweite ist gleich stark oder eine Stufe schwächer
        (int Zusammen, int Gewartet) Messe(string wesen, int stufe)
        {
            using var k = TeamHilfe.Kern(); int zusammen = 0, gewartet = 0;
            for (int i = 0; i < 20; i++)
            {
                k.Wuerfel.Seed($"beibleiben|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i)); var x = k.BeginneMitAnderen(tag, false); var a = Leute(k, 2, 6, wesen); var b = Leute(k, 2, stufe, Neutral); k.LegeTeamAn(a, Mittellegi, tag, beginn: Um(tag, 3)); k.LegeTeamAn(b, Mittellegi, tag, beginn: Um(tag, 3.05)); MoegenSich(k, a, b, 85);
                bool z = false; x.NachSchritt = (_, _) => z |= x.Zusammen.Any(v => !v.Hilft); Bis(k, Um(tag, 24 * 6)); if (z) zusammen++; gewartet += x.Beigeblieben; k.BeendeMitAnderen();
            }
            return (zusammen, gewartet);
        }
        var treu = Messe("TEAM_PLAYER", 5); var ich = Messe("SELFISH", 5); var lose = Messe("TEAM_PLAYER", 6); var allein = Messe("SELFISH", 6);
        Console.WriteLine($"       mit Schwächeren zusammen: Teamspieler {treu.Zusammen}, Egoist {ich.Zusammen} von 20; unterwegs gewartet: Teamspieler {lose.Gewartet} mal, Egoist {allein.Gewartet} mal");
        Ist.Wahr(treu.Zusammen > ich.Zusammen, "der Teamspieler bleibt beim Schwächeren, der Egoist zieht davon"); Ist.Wahr(lose.Gewartet > 0, "vorne wartet der Teamspieler"); Ist.Gleich(0, allein.Gewartet, "der Egoist wartet nicht");
    }

    [Pruefung]
    public static void Der_Spieler_wird_gefragt()
    {
        using var k = TeamHilfe.Kern(); int gefragt = 0, ja = 0;
        for (int i = 0; i < 40 && gefragt < 4; i++)
        {
            k.Wuerfel.Seed($"gefragt|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i)); var t = Spieler(k, Mittellegi, tag, 3, 7, Spielweise.BeiGefahr, Neutral); var x = k.BeginneMitAnderen(tag, false); var a = Leute(k, 2, 5, Neutral); k.LegeTeamAn(a, Mittellegi, tag, beginn: Um(tag, 3)); MoegenSich(k, a, t.Gruppen[0].Leute.Select(l => l.Nummer), 85);
            for (int n = 0; n < 5000; n++)
            {
                if (x.Frage is { } f) { Ist.Wahr(!k.SchrittAmBerg(), "bis zur Antwort steht die Uhr"); Ist.Wahr(t.Ereignisse.Any(e => e.Kennung is "berg.zusammen_frage" or "berg.notruf_gehoert" or "berg.fremder_in_not"), "und es steht da, worum es geht"); if (gefragt == 0) { using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(k.Speicherstand()))!); Ist.Wahr(b.Gemeinschaft!.Frage is { } h && h.Art == f.Art && h.Seil == f.Seil && h.Andere.Nr == f.Andere.Nr && !b.SchrittAmBerg(), "auch nach dem Laden wartet die Frage noch"); } bool will = gefragt++ % 2 == 0; int vorher = x.Zusammen.Count; x.Antworte(will); if (f.Art == Teamfragenart.Zusammen) { Ist.Gleich(vorher + (will ? 1 : 0), x.Zusammen.Count, "ja heißt zusammen, nein heißt jeder für sich"); if (will) { ja++; Ist.Wahr(ReferenceEquals(x.Zusammen[^1].A, f.Gruppe), "es geht in der Tour des Spielers weiter"); } } continue; }
                if (t.Frage is { } g) { t.Antworte(g.Rat.Nr); continue; } if (t.Notfrage is { } no) { t.AntworteNotfall(no.Rat); continue; } if (!k.SchrittAmBerg(Um(tag, 48)) && x.Frage is null && t.Frage is null && t.Notfrage is null) break;
            }
            k.BeendeTour(); k.BeendeMitAnderen();
        }
        Console.WriteLine($"       {gefragt} mal gefragt, {ja} mal zusammen weiter"); Ist.Wahr(gefragt > 1 && ja > 0, "die anderen fragen ihn");
    }

    [Pruefung]
    public static void Wer_herunterkommt_erzaehlt_vom_Weg()
    {
        using var k = TeamHilfe.Kern(); int erzaehlt = 0, mehr = 0;
        for (int i = 0; i < 6; i++)
        {
            k.Wuerfel.Seed($"erzaehlt|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i)); k.BeginneMitAnderen(tag, false); var a = Leute(k, 2, 7, Neutral); k.LegeTeamAn(a, Westflanke, tag, beginn: Um(tag, 1)); var t = Spieler(k, Westflanke, tag, 6, 7, Spielweise.Ueberspringen, Neutral); var g = t.Gruppen[0]; var felder = g.Auf.Stellen.SelectMany(s => s.Glieder).Select(z => z.Feld).ToArray(); int Weiss() => g.Leute.Sum(l => felder.Sum(f => (int)l.Karte!.Schwierigkeit(f) + (int)l.Karte.Gefahr(f)));
            MoegenSich(k, a, g.Leute.Select(l => l.Nummer), 70); int vor = 0; bool da = false; Bis(k, Um(tag, 30), () => { if (da) return true; if (t.Ereignisse.Any(e => e.Kennung == "berg.andere_kommen_herunter")) { da = true; if (Weiss() > vor) mehr++; } vor = Weiss(); return da; }); if (da) erzaehlt++; k.BeendeTour(); k.BeendeMitAnderen();
        }
        Console.WriteLine($"       {erzaehlt} von 6 mal erzählt, danach {mehr} mal mehr gewusst"); Ist.Wahr(erzaehlt > 0 && mehr > 0, "wer oben war, erzählt den anderen vom Weg");
    }

    /// <summary>Einer bricht sich hoch oben das Bein, ein anderes Team ist in der Nähe oder nicht.</summary>
    private static (int Geholfen, int Lebt, int Heim) Beinbruch(int zahl, bool mitAnderen)
    {
        using var k = TeamHilfe.Kern(); int geholfen = 0, lebt = 0, heim = 0;
        for (int i = 0; i < zahl; i++)
        {
            k.Wuerfel.Seed($"not|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i * 2)); var x = k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(Leute(k, 2, 7, Neutral), Westflanke, tag, beginn: Um(tag, 4)); var b = mitAnderen ? k.LegeTeamAn(Leute(k, 4, 7, ""), Westflanke, tag, beginn: Um(tag, 4.4)) : null;
            Bis(k, Um(tag, 10)); var opfer = a.Leute.First(); k.Koerperregeln.Verletze(opfer.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Bis(k, Um(tag, 24 * 10)); geholfen += x.Geholfen; lebt += opfer.Lebt ? 1 : 0; heim += a.Tour!.Gruppen.Concat(b?.Tour!.Gruppen ?? new()).All(g => g.Stand is Gruppenstand.Unten or Gruppenstand.Gerettet or Gruppenstand.AlleTot) ? 1 : 0;
            if (b is not null) Ist.Gleich(4, b.Leute.Count(), "die Helfer sind danach wieder bei ihrem Team"); Ist.Gleich(2, a.Leute.Count(), "und keiner fehlt"); k.BeendeMitAnderen();
        }
        return (geholfen, lebt, heim);
    }
    [Pruefung]
    public static void Andere_helfen_in_der_Not()
    {
        // Vierzigmal gemessen: Beim Warten auf die Helfer trifft einen ein Stein, sonst überleben alle. Darum darf einer mehr sterben (RETTUNG)
        var ohne = Beinbruch(16, false); var mit = Beinbruch(16, true); Console.WriteLine($"       sechzehnmal ein Beinbruch in der Westflanke: allein {ohne}, mit einem Team in der Nähe {mit}"); Ist.Gleich(0, ohne.Geholfen, "wo keiner ist, hilft keiner"); Ist.Wahr(mit.Geholfen >= 12, "wer nah genug ist, hilft meistens"); Ist.Wahr(mit.Lebt >= ohne.Lebt - 1, "das schadet nicht"); Ist.Gleich(16, mit.Heim, "am Ende sind alle unten"); Ist.Gleich(16, ohne.Heim, "am Ende sind alle unten");
    }

    [Pruefung]
    public static void In_der_Ferne_kommt_dasselbe_heraus()
    {
        using var k = TeamHilfe.Kern();
        foreach (var (route, stufe, zahl) in new[] { (Mittellegi, 5, 40), (Nordwand, 8, 40) })
        {
            double[] Lauf(bool fern)
            {
                var z = new double[5]; for (int i = 0; i < zahl; i++)
                {
                    k.Wuerfel.Seed($"fern|{route}|{i}"); k.BaueWelt(1966, 500 + i); var tag = GuterTag(k, Juli.AddDays(i % 50)); var x = k.BeginneMitAnderen(tag, false); x.WeitWeg = _ => fern; var t = k.LegeTeamAn(Leute(k, 2, stufe), route, tag); Bis(k, Um(tag, 24 * 12), () => !t.AmBerg); var v = t.Tour!.Verlauf;
                    z[0] += t.Tour.Gruppen.Any(g => g.WarOben) ? 1 : 0; z[1] += (t.Tour.Gruppen.Max(g => g.Jetzt) - Um(tag, 0)).TotalHours / zahl; z[2] += t.Leute.Count(l => !l.Lebt); z[3] += v.Vorfaelle.Count(q => q.Art is Vorfallart.Schwer or Vorfallart.SehrSchwer); z[4] += t.Leute.Count(l => l.Koerper.Wie(Zustandsart.ErfroreneFinger) > 0 || l.Koerper.Wie(Zustandsart.ErfroreneZehen) > 0); if (fern) Ist.Wahr(t.Ergebnisse.Count > 0 && t.Fern, "nur das Ergebnis je Etappe bleibt"); k.BeendeMitAnderen(); k.VergissKoerper(); k.Kartei.Leeren();
                }
                return z;
            }
            var nah = Lauf(false); var fern = Lauf(true); Console.WriteLine($"       {route[12..28]}: oben, Stunden, tot, schwer verletzt, erfroren: nah {string.Join(" ", nah.Select(q => $"{q:0.#}"))}, fern {string.Join(" ", fern.Select(q => $"{q:0.#}"))}");
            Ist.Wahr(Math.Abs(nah[0] - fern[0]) <= .05 * zahl, "gleich viele Gipfel"); Ist.Wahr(Math.Abs(nah[1] - fern[1]) <= .05 * nah[1], "gleich lang unterwegs"); for (int j = 2; j < 5; j++) Ist.Wahr(Math.Abs(nah[j] - fern[j]) <= Math.Max(.05 * zahl * 2, 1), "gleich viele Tote, Verletzte und Erfrierungen (P122)");
        }
    }

    [Pruefung]
    public static void Gespeichert_und_geladen_geht_es_genauso_weiter()
    {
        // Die laufende Nummer für neue Linien zählt auch weiter, wenn eine offene Frage nach dem Laden noch einmal gerechnet wird. Sie ändert nichts am Spiel
        static string Ohne(string stand) => System.Text.RegularExpressions.Regex.Replace(stand, "(\"linien\":\\{[^{}]*?\"nummer\":)\\d+", "${1}0");
        static string Bild(Spielkern k) => Ohne(JsonSerializer.Serialize(k.Speicherstand())); int kb = 0; var hatte = new HashSet<string>();
        // Zwei gleich Schnelle allein am Grat: seit EICHEN-E geht in der großen Runde kaum noch jemand am selben Seil Seit EICHEN-F fängt die Suche bei dem Lauf an, in dem die beiden wirklich ans selbe Seil gehen
        static Spielkern AmSelbenSeil(int i) { var k = TeamHilfe.Kern(); k.Wuerfel.Seed($"zusammen|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, Juli.AddDays(i)); k.BeginneMitAnderen(tag, false); var p = Leute(k, 2, 6, Neutral); var q = Leute(k, 2, 6, Neutral); k.LegeTeamAn(p, Mittellegi, tag, beginn: Um(tag, 3)); k.LegeTeamAn(q, Mittellegi, tag, beginn: Um(tag, 3.05)); MoegenSich(k, p, q, 85); return k; }
        Spielkern Baue(int i) { if (i >= 3) return AmSelbenSeil(i + 26); var k = TeamHilfe.Kern(1990, 9 + i); k.Wuerfel.Seed($"speichern|{i}"); var tag = GuterTag(k, new DateOnly(1990, 7, 1)); if (i > 0) Spieler(k, Mittellegi, tag, 3, 7, i == 1 ? Spielweise.BeiGefahr : Spielweise.Ueberspringen, Neutral); k.BeginneMitAnderen(tag); for (int j = 0; j < 10; j++) { var l = Leute(k, 2, 5 + j % 4, Neutral); k.LegeTeamAn(l, j % 3 == 0 ? Nordwand : Mittellegi, tag, beginn: Um(tag, 3 + j * .05)); if (j > 0) MoegenSich(k, l, l.Select(n => n - 2), 85); if (i == 1) MoegenSich(k, l, k.Bergtour!.Gruppen[0].Leute.Select(m => m.Nummer), 85); } return k; }
        void Weiter(Spielkern k, int schritte, DateTime ende) { while (schritte-- > 0) { if (k.Gemeinschaft!.Frage is not null) k.Gemeinschaft.Antworte(true); else if (k.Bergtour?.Frage is { } f) k.Bergtour.Antworte(f.Rat.Nr); else if (k.Bergtour?.Notfrage is { } n) k.Bergtour.AntworteNotfall(n.Rat); else if (!k.SchrittAmBerg(ende) && !(k.Gemeinschaft.Frage is not null || k.Bergtour?.Frage is not null || k.Bergtour?.Notfrage is not null)) return; } }
        for (int i = 0; i < 3 || i < 14 && !hatte.Contains("am Seil"); i++)
        {
            using var k = Baue(i); var ende = Um(k.Gemeinschaft!.Heute, 40); if (i == 2) { Weiter(k, 60, ende); k.Koerperregeln.Verletze(k.Gemeinschaft.Teams.First(t => t.Art == Teamart.Eigen && t.AmBerg).Leute.First().Koerper, Zustandsart.Beinbruch, Stufe.Schwer); }
            for (int punkt = 0; punkt < 3; punkt++)
            {
                Weiter(k, 60 + 37 * punkt, ende); if (punkt % 2 == 1) for (int n = 0; n < 200 && k.Gemeinschaft.Frage is null && k.Gemeinschaft.Zusammen.All(v => v.KommtUm is null && !(i >= 3 && v.Fest)); n++) Weiter(k, 1, ende); var x = k.Gemeinschaft; if (x.Frage is not null) hatte.Add("Frage"); foreach (var v in x.Zusammen) hatte.Add(v.Hilft ? v.KommtUm is null ? "Helfer da" : "Helfer unterwegs" : v.Fest ? "am Seil" : "lose"); if (x.Teams.Any(t => t.Art == Teamart.Hobby)) hatte.Add("Hobby");
                string stand = JsonSerializer.Serialize(k.Speicherstand()); kb = Math.Max(kb, stand.Length / 1024); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); Ist.Gleich(Ohne(stand), Bild(b), "geladen steht dasselbe da"); { Weiter(b, 40, ende); using var c = KletterHilfe.Neu(1); c.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); Weiter(c, 40, ende); Ist.Gleich(Bild(b), Bild(c), "zweimal geladen, zweimal dasselbe"); Weiter(k, 40, ende); Ist.Gleich(Bild(k), Bild(b), "mit und ohne Speichern dasselbe"); }
            }
        }
        Console.WriteLine($"       höchstens {kb} KB, gespeichert mitten in: {string.Join(", ", hatte.Order(StringComparer.Ordinal))}"); Ist.Wahr(hatte.Contains("am Seil") && hatte.Contains("Hobby"), "auch mitten im Zusammengehen gespeichert");
    }
}
