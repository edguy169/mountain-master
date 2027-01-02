using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.AndereTeams;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil B, Fund 27: An der Engstelle entscheidet der Spieler, ob er überholt oder vorbeilässt.</summary>
public static class EngstelleFix15Tests
{
    [Pruefung]
    public static void Der_Spieler_entscheidet_an_der_Engstelle()
    {
        var gezaehlt = new Dictionary<(Teamfragenart, bool), int>(); int geladen = 0;
        int Zahl(Teamfragenart a, bool ja) => gezaehlt.GetValueOrDefault((a, ja));
        foreach (var (art, ich, sie, sieUm, route) in new[] { (Teamfragenart.Vorbei, 8, 4, 3.6, Mittellegi), (Teamfragenart.Vorlassen, 4, 8, 4.3, Mittellegi), (Teamfragenart.Vorbei, 8, 5, 3.6, Nordwand), (Teamfragenart.Vorlassen, 5, 8, 4.3, Nordwand) })
            for (int i = 0; i < 24 && (Zahl(art, true) < 2 || Zahl(art, false) < 2); i++)
            {
                using var k = TeamHilfe.Kern(); k.Wuerfel.Seed($"eng|{art}|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i)); var t = Spieler(k, route, tag, 4, ich, Spielweise.BeiGefahr, Neutral); var x = k.BeginneMitAnderen(tag, false); k.LegeTeamAn(Leute(k, 2, sie, Neutral), route, tag, beginn: Um(tag, sieUm));
                bool ja = i % 2 == 0;
                for (int n = 0; n < 4000; n++)
                {
                    if (x.Frage is { } f)
                    {
                        if (f.Art is not (Teamfragenart.Vorbei or Teamfragenart.Vorlassen)) { x.Antworte(false); continue; }
                        Ist.Wahr(!k.SchrittAmBerg(), "bis zur Antwort steht die Uhr"); Ist.Wahr(f.Gruppe.Leute.Any(l => l.Spieler), "gefragt wird der Spieler");
                        // Die Frage übersteht Speichern und Laden
                        string stand = JsonSerializer.Serialize(k.Speicherstand()); using (var b = KletterHilfe.Neu(1)) { b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); Ist.Gleich(f.Art, b.Gemeinschaft!.Frage!.Art, "nach dem Laden dieselbe Frage"); b.Gemeinschaft.Antworte(ja); geladen++; }
                        int vorher = x.Vorgelassen, gewartet = x.Gewartet; var frage = f; x.Antworte(ja); gezaehlt[(f.Art, ja)] = Zahl(f.Art, ja) + 1;
                        // Was daraus wird: Die Gruppe hinten ist beim nächsten Schritt dran
                        var hinten = f.Art == Teamfragenart.Vorbei ? f.Gruppe : f.Ihre; int stelle = hinten.Stelle; var wann = hinten.Jetzt; for (int m = 0; m < 200 && x.Frage is null && hinten.Stelle == stelle && hinten.Jetzt == wann; m++) { if (t.Frage is { } g) t.Antworte(g.Rat.Nr); else if (t.Notfrage is { } no) t.AntworteNotfall(no.Rat); else if (!k.SchrittAmBerg(Um(tag, 48))) break; }
                        if (hinten.Jetzt != wann || hinten.Stelle != stelle) Ist.Gleich(ja ? 1 : 0, x.Vorgelassen - vorher, ja ? "jetzt ist einer vorbei" : "keiner ist vorbei");
                        // Am selben Tag fragt für die zwei keiner noch einmal
                        for (int m = 0; m < 600 && hinten.Jetzt.Date == wann.Date; m++) { if (x.Frage is { } zwei) { Ist.Wahr(zwei.Art is not (Teamfragenart.Vorbei or Teamfragenart.Vorlassen), "nicht zweimal am selben Tag"); x.Antworte(false); } else if (t.Frage is { } g) t.Antworte(g.Rat.Nr); else if (t.Notfrage is { } no) t.AntworteNotfall(no.Rat); else if (!k.SchrittAmBerg(Um(tag, 24))) break; }
                        break;
                    }
                    if (t.Frage is { } fr) t.Antworte(fr.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(nf.Rat); else if (!k.SchrittAmBerg(Um(tag, 48)) && x.Frage is null && t.Frage is null && t.Notfrage is null) break;
                }
                k.BeendeTour(); k.BeendeMitAnderen();
            }
        Console.WriteLine($"       überholen: ja {Zahl(Teamfragenart.Vorbei, true)}, nein {Zahl(Teamfragenart.Vorbei, false)}; vorbeilassen: ja {Zahl(Teamfragenart.Vorlassen, true)}, nein {Zahl(Teamfragenart.Vorlassen, false)}; {geladen} mal geladen");
        Ist.Wahr(Zahl(Teamfragenart.Vorbei, true) > 0 && Zahl(Teamfragenart.Vorbei, false) > 0 && Zahl(Teamfragenart.Vorlassen, true) > 0 && Zahl(Teamfragenart.Vorlassen, false) > 0, "beide Fragen kommen mit beiden Antworten vor");
    }

    [Pruefung]
    public static void Die_Engstelle_steht_als_Wahl_in_der_Szene()
    {
        var gesehen = new HashSet<string>();
        foreach (var (art, ich, sie, sieUm) in new[] { (Teamfragenart.Vorbei, 8, 4, 3.6), (Teamfragenart.Vorlassen, 4, 8, 4.3) })
            for (int i = 0; i < 24; i++)
            {
                using var k = TeamHilfe.Kern(); k.Wuerfel.Seed($"eng|{art}|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i)); Spieler(k, Mittellegi, tag, 4, ich, Spielweise.BeiGefahr, Neutral); var x = k.BeginneMitAnderen(tag, false); k.LegeTeamAn(Leute(k, 2, sie, Neutral), Mittellegi, tag, beginn: Um(tag, sieUm));
                var folge = k.BeginneSzenen(); bool da = false;
                for (int n = 0; n < 400 && !da && folge.Weiter() is { } s; n++)
                {
                    int eng = Enumerable.Range(0, s.Wahlen.Count).FirstOrDefault(w => s.Wahlen[w].Was.StartsWith("szene.eng_", StringComparison.Ordinal), -1);
                    if (eng >= 0)
                    {
                        da = true; gesehen.Add(s.Wahlen[eng].Was); Ist.Gleich(2, s.Wahlen.Count, "zwei Antworten"); var saetze = s.Saetze.Select(z => z.Schluessel).ToArray(); Console.WriteLine($"       {string.Join(" ", saetze)} -> {string.Join(" / ", s.Wahlen.Select(w => w.Was))}");
                        Ist.Wahr(saetze.Contains(art == Teamfragenart.Vorbei ? "szene.eng_hinten" : "szene.eng_vorn"), "es steht da, worum es geht"); Ist.Wahr(saetze.Length <= 4, "höchstens vier Sätze"); folge.Waehle(eng); folge.Weiter();
                    }
                    else { int w = Enumerable.Range(0, s.Wahlen.Count).FirstOrDefault(w => s.Wahlen[w].Geht, -1); if (w >= 0) folge.Waehle(w); }
                }
                k.BeendeTour(); k.BeendeMitAnderen(); if (da) break;
            }
        Ist.Gleich(2, gesehen.Count, "beide Fragen stehen als Knöpfe da");
    }
}
