using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Pruef;

// Spieler ist Mitfahrer, der Leiter faellt aus, der Spieler uebernimmt. Kontrolle: Spieler leitet von Anfang an.
public static class Nachfolge
{
    public static void Lauf()
    {
        foreach (var kontrolle in new[] { true, false })
        {
            int faelle = 0, leiter = 0, mat = 0, fehlt = 0, halte = 0, flug = 0, ab = 0;
            for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 20); saat++)
            {
                var k = Bau.Neu(saat, 120, "leiter"); int ich = k.Spieler;
                var npc = k.Bestand.Lebende.Select(p => p.Nummer).Where(w => w != ich).Take(3).ToArray();
                var ziel = k.Regeln.Berge.Alle.First(b => b.Name.Contains("Everest")).Id;
                var pl = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, ziel, "", kontrolle ? ich : npc[0], kontrolle ? new[] { npc[0], ich } : new[] { npc[0], ich }, k.Heute.AddDays(500), 40));
                if (pl.Fahrt is null) continue;
                var f = pl.Fahrt; k.Weiter(1);
                if (f.Leiter != (kontrolle ? ich : npc[0]) || f.Stand != Fahrtstand.Geplant || !f.Leute.Contains(ich)) continue;
                foreach (var w in (kontrolle ? new[] { npc[1], npc[2], npc[0] } : new[] { npc[1], npc[2], npc[0] })) if (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant } && f.Leute.Contains(w)) k.Fahrten.Heraus(f, w, Ausfallgrund.Abgesagt);
                if (k.Fahrten.Finde(f.Nr) is not { Stand: Fahrtstand.Geplant }) continue;
                faelle++; if (f.Leiter == ich) leiter++; else continue;
                bool gm = false, gf = false; var tage = new HashSet<DateOnly>();
                for (int t = 0; t < 520 && k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant }; t++)
                {
                    var vor = k.Heute;
                    for (int i = 0; i < 50 && k.Heute == vor; i++)
                    {
                        foreach (var q in k.Fragen.Offen.ToArray()) { if (q.Art == "expeditionen/material") gm = true; if (q.Art == "expeditionen/fehlt") gf = true; k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/fehlt" ? q.OhneAntwort : q.Vorschlag); }
                        var h = k.Weiter(1); if (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant } g) foreach (var w in g.Leute.Where(w => w != ich).ToArray()) k.Fahrten.Heraus(g, w, Ausfallgrund.Abgesagt); foreach (var x in h.Halte) if (x.Grund == Anhaltegrund.Termin) tage.Add(k.Heute);
                    }
                }
                if (gm) mat++; if (gf) fehlt++; halte += tage.Count;
                if (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplatzt } or null) ab++;
            }
            Console.WriteLine($"{(kontrolle ? "von Anfang an Leiter" : "Leitung uebernommen")}: faelle {faelle} leiter {leiter} mit Materialfrage {mat} mit Fehlt-Frage {fehlt} Terminhalte {halte} geplatzt/weg {ab}");
        }
    }
}
