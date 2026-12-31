using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Paket 2: die Chronik (WM6.2).</summary>
public static class ChronikTests
{
    [Pruefung]
    public static void Die_alte_Geschichte_steht_mit_den_Namen_aus_dem_Spiel_drin()
    {
        var p = Ruhmprobe.Neu(); var k = p.K; var e = p.R.ChronikAm(Ruhmprobe.Everest); Console.WriteLine("  Everest: " + string.Join("; ", e.Select(x => $"{x.Tag.Year} {x.Art} {x.Name}")));
        var erste = e.First(x => x.Art == Chronikart.Erstbesteigung); Ist.Gleich(1953, erste.Tag.Year, "Everest"); Ist.Wahr(erste.Wer.Contains(p.Wer("Edward Hilliard")) && erste.Wer.Contains(p.Wer("Tsering Norbu")), "beide sind zum Anklicken da");
        Ist.Wahr(p.R.ChronikVon(p.Wer("Edward Hilliard")).Any(x => x.Ziel == Ruhmprobe.Everest), "und es steht in seiner Geschichte"); Console.WriteLine("  Eiger: " + string.Join("; ", p.R.ChronikAm(Ruhmprobe.Eiger).Select(x => $"{(x.Ungefaehr ? "um " : "")}{x.Tag.Year} {x.Art} {p.R.Routenname(x.Ziel, x.Route)}: {x.Name}")));
        // Jeder Berg hat entweder jemanden, der als Erster oben war, oder er ist noch frei. Kein echter Bergsteiger kommt vor
        int frei = 0, ohne = 0, gewuerfelt = 0; var namen = k.Kern.Anlage.Namen; var spielnamen = k.Regeln.Daten["personen_geschichte"].GetProperty("leute").EnumerateArray().Select(x => x.GetProperty("name").GetString()!).Concat(k.Regeln.Figuren.Keys).ToHashSet();
        foreach (var b in k.Regeln.Berge.Alle.Where((b, i) => i % 7 == 0 || b.Hoehe >= 7000))
        {
            var l = p.R.ChronikAm(b.Id); bool offen = !p.R.SchonGeschafft(b.Id); if (offen) { frei++; Ist.Wahr(l.All(x => x.Art != Chronikart.Erstbesteigung), b.Name + " ist noch frei"); continue; }
            if (l.All(x => x.Art != Chronikart.Erstbesteigung)) { ohne++; continue; } foreach (var x in l) { foreach (string n in x.Name.Split(", ")) Ist.Wahr(n.Length > 0 && (spielnamen.Contains(n) || !namen.Echt(n)), $"{b.Name}: {n}"); Ist.Wahr(x.Tag.Year is > 1500 and < 1963, $"{b.Name} {x.Tag.Year}"); if (x.Route.Length == 0) gewuerfelt++; }
        }
        Console.WriteLine($"  Stichprobe: {frei} noch frei, {ohne} ohne Eintrag, {gewuerfelt} mit gewürfeltem Namen"); Ist.Wahr(ohne <= 12, $"{ohne} Berge ohne ersten Besteiger");
        var andere = Ruhmprobe.Neu(saat: 5); foreach (var b in k.Regeln.Berge.Alle.Take(40)) Ist.Gleich(string.Join("|", p.R.ChronikAm(b.Id).Select(x => x.Name)), string.Join("|", andere.R.ChronikAm(b.Id).Select(x => x.Name)), "in jeder Welt dieselbe Geschichte");
    }

    [Pruefung]
    public static void Jede_Tour_steht_in_der_Chronik_auch_wenn_sie_umkehrten()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(3); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l, Ruhmprobe.Oben()); p.VorDemEnde = f => { p.K.Verteiler.Melde(new FerneTourVorbei(f, 3500, 0, 1, false, 0)); p.K.Leute.Stirbt(l[2], Todesart.AmBerg, f.Ziel, Todesursache.Sturz); };
        int tote = p.R.ToteAm(Ruhmprobe.Eiger); Ist.Wahr(tote >= 20, $"am Eiger starben bis 1962 schon über 20, hier {tote}"); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l, _ => Bergergebnis.Umgekehrt); var t = p.R.TourenVon(l[2]); Ist.Gleich(2, t.Count, "zwei Touren"); Ist.Gleich(Tourausgang.Umgekehrt, t[1].Ausgang, "die zweite nicht bis oben"); Ist.Gleich(3500.0, t[1].Hoechster, "bis 3.500 m"); Ist.Wahr(t[1].Tote.Single() == l[2] && t[1].Drama, "der Tote steht dabei");
        Ist.Gleich(tote + 1, p.R.ToteAm(Ruhmprobe.Eiger), "und zählt am Berg"); Ist.Gleich(2, p.R.TourenAm(Ruhmprobe.Eiger).Count, "am Berg stehen beide");
    }

    private const string NeueLinie = "ROUTE_EIGER_NORTH_FACE_JOHN_HARLIN_DIRETTISSIMA_1966";
    [Pruefung]
    public static void Wer_zuerst_oben_war_ist_der_Erste_auch_wenn_ein_anderes_Team_frueher_heimkommt()
    {
        var p = Ruhmprobe.Neu(); var a = p.Leute(2); var b = p.Leute(2); var k = p.K;
        p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 8027, 0, 1, true, 0)); // A steht am 1. Mai oben, B am 3. und ist zuerst zuhause
        k.Verteiler.Melde(new RouteEroeffnet(Ruhmprobe.Shisha, "a", "A", a, new DateOnly(1963, 5, 1))); p.Tour(Ruhmprobe.Shisha, "b", b, Ruhmprobe.Oben(new DateOnly(1963, 5, 3), flaschen: true), Fahrtart.Expedition, 10); Ist.Wahr(p.R.ChronikVon(b[0]).All(e => e.Art != Chronikart.Erstbesteigung), "B war nicht der Erste");
        p.Lade(); p.Tour(Ruhmprobe.Shisha, "a", a, Ruhmprobe.Oben(new DateOnly(1963, 5, 1), neu: true, flaschen: true), Fahrtart.Expedition, 10); Ist.Wahr(p.R.ChronikVon(a[0]).Any(e => e.Art == Chronikart.Erstbesteigung), "A war es"); Ist.Wahr(p.R.Leistungen(a[0])[0].Ansehen > p.R.Leistungen(b[0])[0].Ansehen, $"und bekommt mehr dafür: A {string.Join(", ", p.R.Leistungen(a[0]))}\n B {string.Join(", ", p.R.Leistungen(b[0]))}"); Ist.Gleich("A", p.R.Routenname(Ruhmprobe.Shisha, "a"), "so heißt sie");
    }

    [Pruefung]
    public static void Der_Spieler_gibt_seiner_Route_einen_Namen()
    {
        var p = Ruhmprobe.Neu(spieler: true); var k = p.K; int ich = k.Spieler, freund = p.Leute(1)[0]; p.VorDemEnde = f => k.Verteiler.Melde(new RouteEroeffnet(f.Ziel, f.Route, "Irgendwer Route", f.Leute.ToArray(), k.Heute));
        p.Tour(Ruhmprobe.Eiger, "NEU|Eiger|neue_linie_1", new[] { ich, freund }, Ruhmprobe.Oben(neu: true)); var frage = k.Fragen.Offen.Single(f => f.Art == "ruhm/routenname"); Console.WriteLine("  " + k.Kern.Texte.Hole(frage.Text) + " " + string.Join(" / ", frage.Antworten.Select(k.Kern.Texte.Hole)));
        Ist.Wahr(k.Fragen.Beantworte(frage.Nr, 1), "beantwortet"); string name = p.R.Routenname(Ruhmprobe.Eiger, "NEU|Eiger|neue_linie_1"); Ist.Gleich(k.Kern.Texte.Hole(frage.Antworten[1]), name, "der gewählte Name gilt"); Ist.Wahr(p.R.NenneRoute(Ruhmprobe.Eiger, "NEU|Eiger|neue_linie_1", " Morgenrot "), "ein eigener geht auch"); p.Lade(); Ist.Gleich("Morgenrot", p.R.Routenname(Ruhmprobe.Eiger, "NEU|Eiger|neue_linie_1"), "auch nach dem Laden");
        Ist.Wahr(!p.R.NenneRoute(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, "Meine"), "eine fremde Route nicht");
    }

    [Pruefung]
    public static void Verschwundene_werden_gefunden_und_die_Chronik_berichtigt()
    {
        int gefunden = 0, erster = 0, welten = 8;
        for (int saat = 1; saat <= welten; saat++)
        {
            var p = Ruhmprobe.Neu(saat: saat); Weltprobe.Laufe(p.K, new DateOnly(1963, 5, 1)); var weg = p.Leute(2); p.VorDemEnde = f => { foreach (int w in weg) p.K.Leute.Stirbt(w, Todesart.Verschollen, f.Ziel, Todesursache.Kaelte); };
            p.Tour(Ruhmprobe.Shisha, "x", weg, Ruhmprobe.Oben(), Fahrtart.Expedition, 10); Ist.Gleich(Tourausgang.Verschwunden, p.R.TourenVon(weg[0]).Single().Ausgang, "man weiß nur, dass sie weg sind"); Ist.Wahr(!p.R.SchonGeschafft(Ruhmprobe.Shisha) && p.R.ChronikVon(weg[0]).Count == 0, "niemand weiß, dass sie oben waren");
            p.VorDemEnde = null; var l = p.Leute(2); p.Tour(Ruhmprobe.Shisha, "x", l, Ruhmprobe.Oben(), Fahrtart.Expedition, 10); double ansehen = p.R.Ansehen(l[0]);
            for (int i = 0; i < 3; i++) p.Tour(Ruhmprobe.Shisha, "x", p.Leute(2), Ruhmprobe.Oben(), Fahrtart.Expedition, 10);
            var g = p.O.Alle.OfType<Gefunden>().Where(m => weg.Contains(m.Wer)).ToArray(); gefunden += g.Length; if (!g.Any(m => m.WarErster)) { Ist.Wahr(p.R.ChronikVon(l[0]).Any(e => e.Art == Chronikart.Erstbesteigung), "bis dahin gilt der andere"); continue; }
            erster++; var e = p.R.ChronikAm(Ruhmprobe.Shisha).Single(x => x.Art == Chronikart.Erstbesteigung); Ist.Wahr(e.Wer.All(weg.Contains), "jetzt stehen sie als Erste da"); Ist.Wahr(p.R.Ansehen(l[0]) >= ansehen * .85, "die anderen behalten ihr Ansehen"); string s = Weltprobe.Stand(p.K); p.Lade(); Ist.Gleich(s, Weltprobe.Stand(p.K), "auch nach dem Laden"); Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Shisha).Single(x => x.Art == Chronikart.Erstbesteigung).Wer.All(weg.Contains), "bleibt berichtigt");
        }
        Console.WriteLine($"  In {welten} Welten {gefunden} von {2 * welten} gefunden, {erster} mal war es die Erstbesteigung"); Ist.Wahr(gefunden >= welten && erster > 0, "wer erfriert, liegt meist auf der Route");
    }
}
