using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Was in der Chronik steht und wer wann ruhiger wird (RED4-K F9, F10, F21, F22, F23).</summary>
public static class RuhmFundeTests
{
    private static Tourstil Stil(string[]? weitere = null, bool gerade = false, bool seite = false) => new(true, false, 2, weitere ?? Array.Empty<string>(), 5, seite, gerade);
    private static void Fern(Ruhmprobe p, Tourstil? stil, bool gross = true) => p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 8849, 0, 1, gross, 0, stil));

    [Pruefung]
    public static void Zwei_Gipfel_in_einem_Zug_sind_eine_Ueberschreitung()       // K-F9, P193, P316
    {
        var p = Ruhmprobe.Neu(); var a = p.Leute(3); Fern(p, Stil(new[] { Ruhmprobe.Lhotse })); p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, a, Ruhmprobe.Oben(new DateOnly(1963, 5, 1)), Fahrtart.Expedition, 60);
        var t = p.R.TourenAm(Ruhmprobe.Everest).Last(); Ist.Wahr(t.Ueberschreitung && t.Weitere.SequenceEqual(new[] { Ruhmprobe.Lhotse }), "mit dem zweiten Gipfel in der Chronik"); Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Everest).Any(e => e.Art == Chronikart.Ueberschreitung && e.Wer.Contains(a[0])), "als Rekord");
        var ohne = Ruhmprobe.Neu(); var b = ohne.Leute(3); Fern(ohne, Stil()); ohne.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, b, Ruhmprobe.Oben(new DateOnly(1963, 5, 1)), Fahrtart.Expedition, 60); double mit = p.R.Leistungen(a[0]).Single(x => x.FahrtNr > 0).Ansehen, einer = ohne.R.Leistungen(b[0]).Single(x => x.FahrtNr > 0).Ansehen;
        Console.WriteLine($"  Everest allein {einer:0}, mit Lhotse {mit:0}"); Ist.Wahr(mit > einer * 1.2, "sie ist mehr wert"); Ist.Wahr(!ohne.R.TourenAm(Ruhmprobe.Everest).Last().Ueberschreitung, "ohne zweiten Gipfel keine");
        p.Lade(); var c = p.Leute(3); Fern(p, Stil(new[] { Ruhmprobe.Lhotse })); p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, c, Ruhmprobe.Oben(new DateOnly(1964, 5, 1)), Fahrtart.Expedition, 60); Ist.Gleich(1, p.R.ChronikAm(Ruhmprobe.Everest).Count(e => e.Art == Chronikart.Ueberschreitung), "auch nach dem Laden weiß man, dass es sie schon gab"); Ist.Wahr(p.R.TourenAm(Ruhmprobe.Everest).Count(x => x.Ueberschreitung) == 2, "beide Touren stehen da");
        // Auch wenn auf dem zweiten Gipfel vorher noch nie jemand war, muss der Spielstand wieder aufgehen
        string selten = p.K.Regeln.Berge.Alle.Select(b => b.Id).Last(z => (int)Innen.Rufe(Innen.Feld<object>(p.R, "_id"), "Finde", z)! < 0 && p.K.Kern.Wertregeln.AngabeZu(z) is not null); var d = p.Leute(2); Fern(p, Stil(new[] { selten }), false); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, d, Ruhmprobe.Oben(new DateOnly(1965, 7, 1))); p.Lade(); Ist.Wahr(p.R.TourenAm(Ruhmprobe.Eiger).Last().Weitere.Contains(selten), "auch nach dem Laden");
    }

    [Pruefung]
    public static void Die_erste_gerade_Linie_ist_die_Direttissima()       // K-F9, P316
    {
        var p = Ruhmprobe.Neu(); string neu = p.K.Fern.Routen(Ruhmprobe.Eiger).First(r => !r.Bekannt).Id; var a = p.Leute(2); Fern(p, Stil(gerade: true), false); p.Tour(Ruhmprobe.Eiger, neu, a, Ruhmprobe.Oben(new DateOnly(1963, 7, 1), neu: true)); Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Eiger).Any(e => e.Art == Chronikart.Direttissima && e.Wer.Contains(a[0])), "sie steht in der Chronik");
        p.Lade(); var b = p.Leute(2); Fern(p, Stil(gerade: true), false); p.Tour(Ruhmprobe.Eiger, neu, b, Ruhmprobe.Oben(new DateOnly(1964, 7, 1), neu: true)); Ist.Gleich(1, p.R.ChronikAm(Ruhmprobe.Eiger).Count(e => e.Art == Chronikart.Direttissima && e.Tag.Year >= 1963), "durch eine Wand gibt es nur eine");
    }

    [Pruefung]
    public static void Rettung_und_Rollen_stehen_in_der_Chronik()       // K-F10, K-F23, P32, P194
    {
        var p = Ruhmprobe.Neu(); var a = p.Leute(4); p.VorDemEnde = f => { p.K.Verteiler.Melde(new FerneTourVorbei(f, 4000, 9, 1, false, 0, Stil())); p.K.Verteiler.Melde(new RettungAmBerg(f, new[] { a[3] }, new[] { a[1] })); };
        p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, a, Ruhmprobe.Oben(new DateOnly(1963, 7, 1), wer: a[..3])); p.Lade(); var t = p.R.TourenAm(Ruhmprobe.Eiger).Last(); Ist.Wahr(t.Gerettet.SequenceEqual(new[] { a[3] }) && t.Retter.SequenceEqual(new[] { a[1] }) && t.Bohrhaken == 2, "wer gerettet wurde und wer half, auch nach dem Laden");
        Ist.Wahr(t.Rollen(a[0]).SequenceEqual(new[] { Chronikrolle.Leiter, Chronikrolle.Gipfelteam }) && t.Rollen(a[1]).SequenceEqual(new[] { Chronikrolle.Gipfelteam, Chronikrolle.Retter }) && t.Rollen(a[3]).SequenceEqual(new[] { Chronikrolle.Team }), "wer was gemacht hat");
        // Die Meldung in der Zeitung, wenn sonst nichts daran neu war
        var q = Ruhmprobe.Neu(spieler: true); var b = q.Leute(3); q.VorDemEnde = f => { q.K.Verteiler.Melde(new FerneTourVorbei(f, 3000, 0, 1, false, 0, Stil())); q.K.Verteiler.Melde(new RettungAmBerg(f, new[] { b[2] }, new[] { b[0] })); }; foreach (int w in b) { q.Mag[(q.K.Spieler, w)] = 80; q.Mag[(w, q.K.Spieler)] = 80; }
        q.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, b, _ => Bergergebnis.Umgekehrt); for (int i = 0; i < 40; i++) q.K.Weiter(1); Ist.Wahr(q.R.Zeitung.SelectMany(z => z.Meldungen).Any(m => m.Text.Schluessel == "karriere_ruhm.news_rettung"), "die Rettung steht in der Zeitung, auch wenn alle leben");
    }

    [Pruefung]
    public static void Der_Juengste_und_der_Aelteste_am_Berg()       // K-F21, P32
    {
        var p = Ruhmprobe.Neu(leute: 400); int Alt(int w) => p.K.Bestand.Alter(w); var l = p.Leute(40).OrderBy(Alt).ToArray(); int jung = l[0], alt = l[^1], a = l[15], b = l[25]; p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, new[] { a, b }, Ruhmprobe.Oben(new DateOnly(1963, 5, 1), flaschen: true), Fahrtart.Expedition, 60);
        Ist.Wahr(!p.R.ChronikAm(Ruhmprobe.Everest).Any(e => e.Art is Chronikart.Juengster or Chronikart.Aeltester), "die ersten geben das Alter nur vor"); p.Lade();
        p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, new[] { alt, jung }, Ruhmprobe.Oben(new DateOnly(1964, 5, 1), flaschen: true), Fahrtart.Expedition, 60); var c = p.R.ChronikAm(Ruhmprobe.Everest); Ist.Wahr(c.Single(e => e.Art == Chronikart.Juengster).Wer.Single() == jung && c.Single(e => e.Art == Chronikart.Aeltester).Wer.Single() == alt, "Jüngster und Ältester");
    }

    [Pruefung]
    public static void Lebt_die_Familie_vom_Klettern_sucht_er_zuerst_eine_Stelle()       // K-F22, P270
    {
        var p = Ruhmprobe.Neu(geld: true); var l = p.Leute(40); var g = (Kern.Karriere.Geld.Geldthema)p.K.Geld; foreach (int w in l) g.BeginneMit(w, Kern.Karriere.Geld.Berufe.Profi, 3000); l = new[] { l.First(p.K.Geld.FamilieLebtVomKlettern), l.First(w => !p.K.Beziehungen.HatPartner(w) && p.K.Beziehungen.Kinder(w) == 0) };
        Ist.Wahr(p.K.Geld.FamilieLebtVomKlettern(l[0]) && !p.K.Geld.FamilieLebtVomKlettern(l[1]), "nur einer hat Familie"); foreach (int w in l) p.K.Verteiler.Schritt(() => p.R.FindetKeinenTraum(w)); Ist.Gleich(Karrierestand.Halbrente, p.R.Stand(l[1]), "ohne Familie gleich"); Ist.Gleich(Karrierestand.Aktiv, p.R.Stand(l[0]), "mit Familie noch nicht");
        p.Lade(); for (int i = 0; i < 70 && p.R.Stand(l[0]) == Karrierestand.Aktiv; i++) p.K.Weiter(1); Console.WriteLine($"  jetzt {p.K.Geld.Beruf(l[0])} am {p.K.Heute}"); Ist.Gleich(Karrierestand.Halbrente, p.R.Stand(l[0]), "mit der neuen Stelle hört er auf"); Ist.Wahr(p.K.Geld.Beruf(l[0]) != Kern.Karriere.Geld.Berufe.Profi, "er hat einen anderen Beruf");
    }
}
