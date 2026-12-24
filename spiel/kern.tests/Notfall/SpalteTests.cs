using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4: Wer in der Spalte steckt und nicht herauskommt, den ziehen die Retter heraus. Gesucht wird eine Route mit vielen Spalten, dann gehen viele kleine Gruppen, bis es passiert.</summary>
public static class SpalteTests
{
    [Pruefung("test")]
    public static void Aus_der_Spalte_holen_ihn_die_Retter()
    {
        using var k = KletterHilfe.Neu(5); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1985, 5); var g = k.Gelaende!; var w = new Zufall("spalte"); int notfaelle = 0, heraus = 0, tot = 0, touren = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        var routen = g.Routen.Where(r => r.Felder.Length > 20 && r.Felder.Max(f => Math.Max(g.Fels[f], g.Eis[f])) <= 4).OrderByDescending(r => r.Felder.Sum(f => (double)g.Spalten[f])).Take(3).ToArray();
        for (int i = 0; i < 4000 && notfaelle < 14 && uhr.Elapsed.TotalSeconds < 60; i++)
        {
            var r = routen[i % routen.Length]; var tag = new DateTime(1985, 7, 1).AddDays(w.RandInt(0, 50)); while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3500, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1); var auf = Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt.Jahr.Steht); var gr = new Berggruppe { Auf = auf, Ab = auf.Zurueck(), Beginn = tag.AddHours(5) };
            for (int j = 0; j < (i % 4 == 0 ? 1 : 2); j++) { var m = BewegungHilfe.Mensch(5, k.Welt.Jahr, (Faehigkeit.Risiko, 2), (Faehigkeit.Kraft, 1), (Faehigkeit.Ueberleben, 1)); gr.Leute.Add(new Mitglied(m, Wesen.Waghalsig) { Rationen = 4, Ziel = Zielgewicht.Traum }); }
            var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), Ausgangspunkt = auf.Stellen[0].FeldVon }); t.Spielweise = Spielweise.Ueberspringen; t.Beginne(gr); bool steckt = false; int n = 0; while (t.Schritt()) { steckt |= t.Gruppen.Any(x => x.Not?.Art == Notart.InDerSpalte); Ist.Wahr(++n < 6000, "hört auf"); } touren++;
            foreach (var x in t.Gruppen) Ist.Wahr(x.Stand is Gruppenstand.Unten or Gruppenstand.AlleTot or Gruppenstand.Gerettet, "endet mit " + x.Stand); if (!steckt) continue; notfaelle++; if (t.Ereignisse.Any(e => e.Kennung is "berg.aus_der_spalte" or "berg.gerettet")) heraus++; else tot++; Console.WriteLine($"       {r.Id} zu {t.Verlauf.Teilnehmer.Count}: " + string.Join(" ", t.Ereignisse.Where(e => e.Art.Gruppe == Ereignisgruppe.Not || e.Kennung.Contains("spalte")).Select(e => e.Kennung[5..]).Concat(t.Notmeldungen.Select(e => e.Schluessel[8..]))));
        }
        Console.WriteLine($"       {touren} Touren, {notfaelle} steckten in der Spalte fest, {heraus} kamen heraus, {tot} nicht, {uhr.Elapsed.TotalSeconds:0} s"); Ist.Wahr(notfaelle >= 10 && heraus >= 3 && tot >= 2, "zu zweit holt der andere Hilfe, allein findet einen keiner"); Ist.Wahr(k.Verschollene.Alle.Any(x => !x.Bekannt && x.BegrabenBis >= 2025), "aus der Spalte gibt ihn erst der Gletscher frei");
    }
}
