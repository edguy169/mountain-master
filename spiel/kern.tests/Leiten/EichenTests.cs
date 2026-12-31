using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>EICHEN Everest: dieselbe Schätzung beim Einteilen und unterwegs, Ruhe nach der Arbeit, und wer oben trägt, bleibt oben.</summary>
public static class EichenTests
{
    /// <summary>Der Spieler arbeitet am Everest am Weg zu Lager 1 und trägt danach Lasten. Was es beim Einteilen heißt, plant die Gruppe auch unterwegs, und ohne Sturm ist sie am selben Tag wieder da.</summary>
    [Pruefung]
    public static void Unterwegs_gilt_dieselbe_Schaetzung()
    {
        if (Ort.Karte(Ort.Everest) is null) { Console.WriteLine("       ohne die Karte vom Everest"); return; }
        int touren = 0, zurueck = 0; foreach (var (ko, leute, nr) in new[] { (8, 2, 8), (6, 2, 1), (5, 4, 1) })
        {
            using var k = EverestKarte.Kern()!; var (e, _, _) = EverestKarte.Beginne(k, nr, 12, 20, ko, spieler: true); int hier = 0;
            for (int i = 0; i < 40 && hier < 5 && e.Stand == Expeditionsstand.Laeuft; i++)
            {
                var ich = e.Da.FirstOrDefault(x => x.M.Spieler); if (ich is null) break; var vo = e.Vorschlag().ToList(); var was = e.Lager[1].Steht ? Tagwerk.LastenTragen : Tagwerk.WegVorbereiten; bool Sturm(int h) => Vorausschau.Grob(k.Vorausschau.Lage(e.Lager[1].Feld, e.Heute.ToDateTime(new TimeOnly(h, 0)))) is not (Bergwetter.Gut or Bergwetter.Wind);
                var mit = e.Da.Where(x => x == ich || x.Wo == 0 && !x.Hochtraeger && x.Nummer != e.Leiter && x.M.Koerper.Energie > 70).OrderBy(x => x == ich ? 0 : 1).Take(leute).ToArray(); if (was == Tagwerk.LastenTragen && ko < 6) break; if (mit.Length < 2 || ich.Wo != 0 || ich.M.Koerper.Energie < 70 || Sturm(3) || Sturm(9) || Sturm(15)) { k.RechneTag(vo); continue; }
                vo.RemoveAll(a => mit.Any(m => m.Nummer == a.Wer) || was == Tagwerk.WegVorbereiten && a.Was == was); vo.AddRange(mit.Select(m => new Tagesauftrag(m.Nummer, was, 0, 1, 77))); double sagt = e.Dauert(mit, was, 0, 1), weg = e.Lager[1].Weg; var t = k.BeginneEtappe(vo)!; var g = t.Gruppen[0]; t.Spielweise = Spielweise.Ueberspringen; double plan = g.GeplanteStunden;
                Ist.Wahr(plan > .7 * sagt && plan < 1.3 * sagt, $"Können {ko}, {was}: beim Einteilen {sagt:0.0} Stunden, unterwegs {plan:0.0}"); while (!t.Fertig) t.Schritt(); hier++; touren++; double dauert = (g.Jetzt - g.Beginn).TotalHours; if (g.WarOben && dauert < 1.6 * sagt) zurueck++; Console.WriteLine($"       Können {ko} zu {mit.Length}, {was}: Einteilen {sagt:0.0}, unterwegs {plan:0.0}, wirklich {dauert:0.0} Stunden, oben {g.WarOben}"); k.RechneTag(vo);
                if (was == Tagwerk.WegVorbereiten && g.WarOben) Ist.Wahr(e.Lager[1].Weg > weg, "der Weg ist weiter");
            }
        }
        Ist.Wahr(touren >= 6, "es gab genug Etappen"); Ist.Wahr(zurueck >= touren - 2, $"ohne Sturm sind sie am selben Tag wieder da: {zurueck} von {touren}");
    }

    /// <summary>Wer am Nachmittag wieder im Lager ist, ruht sich bis zum Schlafen aus. Nach einer Last fehlt am Morgen deutlich weniger als vorher, als nur die Nacht zählte.</summary>
    [Pruefung]
    public static void Nach_der_Arbeit_ruht_man()
    {
        var (e, _, _) = ExpeditionTests.Baue(2, 12, 20, koennen: 8); int n = 0; double plus = 0;
        while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 40) { foreach (var x in e.Da) if (e.Vorschlag().First(a => a.Wer == x.Nummer).Was == Tagwerk.LastenTragen && x.Wo <= 1) x.M.Koerper.Setze_("Energie", 60.0); var vor = e.Da.Where(x => x.Wo <= 1 && x.M.Koerper.Energie == 60).ToArray(); e.Tag(); foreach (var x in vor) if (x.Heute == Tagwerk.LastenTragen && x.M.Lebt && x.Unterwegs is > 0 and < 10) { n++; plus += x.M.Koerper.Energie - 60; } }
        Console.WriteLine($"       {n} Lasten, am Morgen danach im Schnitt {plus / Math.Max(1, n):+0;-0} Energie"); Ist.Wahr(n > 5, "es wurde getragen"); Ist.Wahr(plus / n > 0, "Ruhe und Nacht bringen unten mehr, als eine Last kostet");
    }

    /// <summary>Über 6.800 m trägt man jeden zweiten Tag und nach drei Lasten hintereinander geht es hinunter. Und leer steigt keiner hinauf.</summary>
    [Pruefung]
    public static void Oben_jeden_zweiten_Tag()
    {
        int lasten = 0, hintereinander = 0; for (int nr = 1; nr <= 6; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20, koennen: 8); var gestern = new HashSet<int>(); while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); var heute = e.Da.Where(x => x.Heute == Tagwerk.LastenTragen && x.ObenHintereinander > 0 && x.Pause > 0).Select(x => x.Nummer).ToHashSet(); lasten += heute.Count; hintereinander += heute.Count(gestern.Contains); foreach (var x in e.Da) Ist.Wahr(x.ObenHintereinander <= e.P.Aufbau.ObenHintereinander + 1, "nach drei Lasten geht es hinunter"); gestern = heute; }
        }
        Console.WriteLine($"       {lasten} Lasten hoch oben, davon {hintereinander} am Tag nach der letzten"); Ist.Wahr(lasten > 20, "oben wird getragen"); Ist.Wahr(hintereinander < .15 * lasten, "fast nie zwei Tage nacheinander");
    }

    /// <summary>Wer allein mit Lagern loszieht, bekommt jeden Tag gesagt, was zu tun ist, und kommt auch voran (gemeldet an der Nose, 26.12.2026: Es hieß immer nur Rest, und die Arbeit am Weg zählte nicht).</summary>
    [Pruefung]
    public static void Allein_mit_Lagern_geht_es_voran()
    {
        int lager = 0, oben = 0; for (int nr = 1; nr <= 12; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 1, 0, tage: 60, koennen: 8, flasche: false, spieler: 1, basis: 4500, gipfel: 6500); bool dran = false; while (e.Stand == Expeditionsstand.Laeuft) { dran |= e.Vorschlag().Any(a => a.Was == Tagwerk.WegVorbereiten); e.Tag(); }
            Ist.Wahr(dran, $"Lauf {nr}: der Weg wird vorgeschlagen"); if (e.Lager.Skip(1).Any(l => l.Steht)) lager++; if (e.Oben.Contains(1)) oben++;
        }
        Ist.Wahr(lager >= 10 && oben >= 6, $"von 12 stellen {lager} ein Lager auf und {oben} kommen hinauf");
    }

    /// <summary>Zu zweit, der Spieler leitet, und der andere will nicht mehr mit: Das Spiel fragt, statt die Expedition zu beenden. Sagt er ja, versucht er es allein, sagt er nein, ist Schluss. Leitet er nicht, bleibt alles wie bisher.</summary>
    [Pruefung]
    public static void Der_andere_will_nicht_mit()
    {
        int oben = 0, weiter = 0; for (int nr = 1; nr <= 8; nr++) foreach (bool ja in new[] { true, false })
        {
            var e = ExpeditionTests.Neu(nr, 2, 0, tage: 45, koennen: 7, flasche: false, spieler: 1, basis: 4500, gipfel: 6500); typeof(Expeditionsteilnehmer).GetProperty("BleibtUnten")!.SetValue(e.Von(2), true); for (int i = 0; i < 40 && e.Stand == Expeditionsstand.Laeuft && !e.AlleinFrage; i++) e.Tag();
            Ist.Wahr(e.AlleinFrage && e.Stand == Expeditionsstand.Laeuft, $"Lauf {nr}: der Spieler wird gefragt, {e.Stand} an Tag {e.TagNr}"); Ist.Wahr(e.StehtAn().Contains(Haltegrund.Frage), "und das Vorspulen hält an"); e.GehtAllein(ja); Ist.Wahr(!e.AlleinFrage, "die Frage ist beantwortet");
            if (!ja) { Ist.Wahr(e.Stand == Expeditionsstand.KeinerMehrFuerDenGipfel || e.ZiehtAb, "er bricht ab"); continue; } int tag = e.TagNr; while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); Ist.Wahr(!e.AlleinFrage, "gefragt wird nur einmal"); } if (e.TagNr > tag) weiter++; if (e.Oben.Contains(1)) oben++;
        }
        Console.WriteLine($"       acht Mal allein weiter an einem 6.500er: {weiter} machen weiter, {oben} oben"); Ist.Gleich(8, weiter, "es geht weiter"); Ist.Wahr(oben >= 3, "allein kommt er auch hinauf");
        var n = ExpeditionTests.Neu(1, 2, 0, tage: 45, koennen: 7, flasche: false, basis: 4500, gipfel: 6500); typeof(Expeditionsteilnehmer).GetProperty("BleibtUnten")!.SetValue(n.Von(2), true); while (n.Stand == Expeditionsstand.Laeuft) n.Tag(); Ist.Wahr(!n.AlleinFrage, "andere fragt niemand");
    }
}
