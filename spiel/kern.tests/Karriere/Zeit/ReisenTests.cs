using System.Globalization;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Zeit;

namespace MountainMaster.Tests.Karriere.Zeit;

/// <summary>Reisen, Kosten, Anmarsch und gute Monate (WM0.3, P73, P74, P76, P132, P244).</summary>
public static class ReisenTests
{
    internal const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", K2 = "OBJ_KARAKORAM_BALTORO_MUZTAGH_K2";
    internal static Zielregeln Regeln => Zielregeln.Von(KletterHilfe.Kern.Karriereregeln);
    internal static string Finde(string ende) => KletterHilfe.Kern.Karriereregeln.Berge.Alle.First(b => b.Id.EndsWith(ende, StringComparison.Ordinal)).Id;
    private static DateOnly Tag(int jahr, int monat = 3, int tag = 1) => new(jahr, monat, tag);
    private static Reisepunkt Ort(string name) => name switch { "Yosemite" => new(name, "USA", 37.746, -119.594), "Kabul" => new(name, "Afghanistan", 34.566, 69.212), "Bombay" => new(name, "Indien", 18.95, 72.845), "Genua" => new(name, "Italien", 44.407, 8.926), _ => Regeln.Reisen.Heimat(name)! };
    private static Reiseangebot Mit(string a, string b, Reiseart art, DateOnly tag, Fahrzeug f = Fahrzeug.Keins) => Regeln.Reisen.Angebote(Ort(a), Ort(b), tag, f).First(x => x.Art == art);

    /// <summary>Die Tabelle aus dem Konzept. Der Preis darf 4 % daneben liegen, denn dort ist gerundet.</summary>
    [Pruefung]
    public static void Preise_und_Dauer_von_1963_stimmen_mit_der_Tabelle_im_Konzept()
    {
        var falsch = new List<string>();
        void P(string a, string b, Reiseart art, double preis, double von, double bis, Fahrzeug f = Fahrzeug.Keins)
        {
            var x = Mit(a, b, art, Tag(1963), f); Console.WriteLine($"  {a} bis {b}, {art}: {x.Preis} M, {x.Tage.ToString(CultureInfo.InvariantCulture)} Tage");
            if (Math.Abs(x.Preis - preis) > Math.Max(2, preis * .04) || x.Tage < von || x.Tage > bis) falsch.Add($"{a} bis {b} mit {art}: {x.Preis} M und {x.Tage} Tage statt {preis} M und {von} bis {bis}");
        }
        P("München", "Chamonix", Reiseart.Bahn, 45, 1, 1); P("New York", "Yosemite", Reiseart.Auto, 510, 10.5, 10.5, Fahrzeug.GrossesAuto); P("München", "New York", Reiseart.Flugzeug, 1050, 2, 2);
        P("München", "Kathmandu", Reiseart.Flugzeug, 1700, 3, 3); P("München", "Kathmandu", Reiseart.Ueberlandbus, 860, 33, 36); P("München", "Kathmandu", Reiseart.Trampen, 0, 41, 44); P("Kathmandu", "Kabul", Reiseart.Bus, 67, 7, 7.5);
        var s = Mit("Genua", "Bombay", Reiseart.Schiff, Tag(1963)); Console.WriteLine($"  Genua bis Bombay, Schiff: {s.Preis} M, {s.Tage} Tage"); if (s.Preis is < 640 or > 690 || s.Tage is < 11.5 or > 12.5) falsch.Add("Genua bis Bombay: " + s);
        Ist.Wahr(falsch.Count == 0, string.Join("\n", falsch));
    }

    [Pruefung]
    public static void Mit_den_Jahren_aendert_sich_was_es_gibt_und_was_es_kostet()
    {
        var r = Regeln.Reisen; bool Gibt(Reiseart a, int jahr) => r.Angebote(Ort("München"), Ort("Kathmandu"), Tag(jahr)).Any(x => x.Art == a);
        Ist.Wahr(Gibt(Reiseart.Ueberlandbus, 1979) && !Gibt(Reiseart.Ueberlandbus, 1980), "der Überlandbus fährt bis 1979"); Ist.Wahr(Gibt(Reiseart.Schiff, 1975) && !Gibt(Reiseart.Schiff, 1976), "Schiffe fahren bis 1975");
        double vorher = Mit("Genua", "Bombay", Reiseart.Schiff, Tag(1967, 5)).Tage, zu = Mit("Genua", "Bombay", Reiseart.Schiff, Tag(1967, 6)).Tage; Ist.Wahr(zu > vorher * 1.9, $"ohne Suezkanal doppelt so lange ({vorher} und {zu} Tage)");
        Ist.Gleich(1.0, Mit("München", "Kathmandu", Reiseart.Flugzeug, Tag(2000)).Tage, "ab 2000 fliegt man überallhin an einem Tag"); double p63 = Mit("München", "New York", Reiseart.Flugzeug, Tag(1963)).Preis, p80 = Mit("München", "New York", Reiseart.Flugzeug, Tag(1980)).Preis; Ist.Wahr(Math.Abs(p80 / p63 - .4) < .01, "1980 kostet Fliegen noch 40 %");
        Ist.Wahr(r.Angebote(Ort("München"), Ort("New York"), Tag(1963)).All(x => x.Art is Reiseart.Flugzeug or Reiseart.Schiff), "über das Meer trampt niemand"); Ist.Gleich(1, r.Faehren(Ort("London"), Ort("Paris")), "nach England geht eine Fähre"); Ist.Gleich(null, r.Faehren(Ort("München"), Ort("Tokio")), "nach Japan nicht");
        Ist.Gleich(84, r.Fracht(Tag(1970), true, true).TageVon, "Fracht um Afrika herum"); Ist.Gleich(42, r.Fracht(Tag(1963), true, true).TageVon, "sonst sechs Wochen"); Ist.Gleich(20.0, r.Freigepaeck(Reiseart.Flugzeug, 32), "20 kg im Flugzeug"); Ist.Gleich(550.0, r.Freigepaeck(Reiseart.Auto, 32, Fahrzeug.GrossesAuto, 2) * 2, "zu zweit im großen Auto");
    }

    [Pruefung]
    public static void Jede_Heimat_und_jedes_Ziel_hat_einen_Ort_und_es_fuehrt_ein_Weg_hin()
    {
        var kern = KletterHilfe.Kern; var r = Regeln; var fehlt = kern.Anlage.Namen.Laender.SelectMany(l => kern.Anlage.Namen.Orte(l)).Distinct().Where(o => r.Reisen.Heimat(o) is null).ToArray(); Ist.Wahr(fehlt.Length == 0, "ohne Lage: " + string.Join(", ", fehlt));
        var ziele = kern.Karriereregeln.Berge.Alle; int ohne = 0; var start = new[] { "München", "Seoul", "Lima", "Kapstadt", "Christchurch", "Tokio", "Kathmandu" }.Select(Ort).ToArray();
        foreach (var b in ziele)
        {
            var (weg, wo) = r.Anmarsch(b.Id, 1963, false, kern.Marschregeln); Ist.Wahr(weg.Gehtage >= 0 && weg.Ruhetage >= 0, b.Name); if (weg.Basislager.Length == 0) ohne++;
            foreach (int jahr in new[] { 1963, 1990 }) foreach (var s in start) { var l = r.Reisen.Angebote(s, wo, Tag(jahr)); Ist.Wahr(l.Count > 0 && l.All(x => x.Preis >= 0 && x.Tage >= .5), $"von {s.Name} nach {b.Name} im Jahr {jahr}"); }
        }
        Console.WriteLine($"  {ziele.Count} Ziele, {ohne} davon höchstens einen Tag von der Straße");
    }

    [Pruefung]
    public static void Der_Anmarsch_wird_mit_Strassen_und_Flugplaetzen_kuerzer()
    {
        var m = KletterHilfe.Kern.Marschregeln; Anmarschauskunft A(string z, int j, bool f = false) => Regeln.Anmarsch(z, j, f, m).Weg;
        Ist.Gleich((22.0, "Everest Süd"), (A(Everest, 1963).Gehtage, A(Everest, 1963).Basislager), "Everest 1963"); Ist.Gleich(22.0, A(Everest, 1963, true).Gehtage, "1963 fliegt noch niemand nach Lukla"); Ist.Gleich((7.0, 500), (A(Everest, 1964, true).Gehtage, A(Everest, 1964, true).Flug), "ab 1964 schon");
        Ist.Gleich(14.0, A(K2, 1963).Gehtage, "K2 1963"); Ist.Gleich(7.0, A(K2, 1990).Gehtage, "K2 mit der Straße bis Askole"); Ist.Wahr(A(Everest, 2003, true) is { Hubschrauber: true, Gehtage: 0 }, "2003 mit dem Hubschrauber"); Ist.Gleich("", A(Eiger, 1963).Basislager, "am Eiger gibt es keinen Anmarsch");
        Ist.Gleich("Annapurna II und IV", A("OBJ_HIMALAYA_ANNAPURNA_HIMAL_ANNAPURNA_II", 1963).Basislager, "Annapurna II ist nicht Annapurna I");
    }

    /// <summary>Gegenstück zu verfahren/spiel/reisezeit_probe.py.</summary>
    [Pruefung]
    public static void Gute_Monate_wie_im_Konzept_und_niemand_faehrt_im_Monsun_nach_Nepal()
    {
        string M(string z) => string.Join(",", Regeln.Monate(z).Gut); Ist.Gleich("4,5,9,10,11", M(Everest), "Everest"); Ist.Gleich("6,7,8", M(K2), "K2"); Ist.Gleich("5,6,7,8,9", M(Eiger), "Nordalpen"); Ist.Gleich("5,6,7,8,9,10", M(Finde("_NANGA_PARBAT")), "Nanga Parbat"); Ist.Gleich("6,7,8,9", M("OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI"), "Denali");
        var heiss = new List<string>(); foreach (var b in KletterHilfe.Kern.Karriereregeln.Berge.Alle) { var (w, g) = Regeln.Monate(b.Id); Ist.Wahr(g.Length > 0 && w.Max() == 100, b.Name + " hat gute Monate"); if (w.Any(x => x == 0)) heiss.Add(b.Gebietsname + " " + string.Join(",", g)); }
        Console.WriteLine("  Zu heiß in einem Teil des Jahres: " + string.Join("; ", heiss.Distinct()));
    }

    [Pruefung]
    public static void Unsichere_Gegenden_haben_ihre_echten_Jahre()
    {
        Unsicherheit U(string ende, int jahr, int monat = 6) => Regeln.Sicherheit(Finde(ende), Tag(jahr, monat));
        Ist.Gleich((Unsicherheit.Sicher, Unsicherheit.Krieg, Unsicherheit.Unsicher), (U("_NOSHAQ", 1978), U("_NOSHAQ", 1985), U("_NOSHAQ", 2010)), "Noshaq"); Ist.Gleich(Unsicherheit.Sicher, U("_TIRICH_MIR", 1985), "der Tirich Mir liegt in Pakistan"); Ist.Gleich((Unsicherheit.Sicher, Unsicherheit.Unsicher, Unsicherheit.Sicher), (U("_NANGA_PARBAT", 2013, 5), U("_NANGA_PARBAT", 2013, 6), U("_NANGA_PARBAT", 2015)), "Nanga Parbat");
        Ist.Gleich((Unsicherheit.Schutzgeld, Unsicherheit.Sicher), (U("_MANASLU", 2000), U("_MOUNT_EVEREST", 2000)), "Schutzgeld in Nepal, nicht am Everest"); Ist.Gleich((Unsicherheit.Krieg, Unsicherheit.Unsicher), (U("_YERUPAJA", 1986), U("_HUASCARAN_SUR", 1986)), "Peru");
    }

    /// <summary>Gegenstück zu verfahren/spiel/karten_probe.py, so weit das Spiel es braucht: Nachbarn gegenseitig, und jedes Ziel findet sein Stück.</summary>
    [Pruefung]
    public static void Kartenstuecke_kennen_ihre_Nachbarn()
    {
        var l = Regeln.Stuecke.ToArray(); var berge = KletterHilfe.Kern.Karriereregeln.Berge; Ist.Gleich(303, l.Select(s => s.Gebiet).Distinct().Count(), "Gebiete"); Ist.Wahr(l.Length >= 319, "Stücke");
        foreach (var s in l) { foreach (var (n, _) in s.Nachbarn) Ist.Wahr(Regeln.StueckNr(n) is { } x && x.Gebiet == s.Gebiet && x.Nachbarn.Any(y => y.Stueck == s.Nr), s.Nr + " und " + n); foreach (string z in s.Ziele) Ist.Gleich(s, Regeln.Stueck(z), z); }
    }

    [Pruefung]
    public static void Jeder_reist_von_seinem_Wohnort_und_zahlt_seine_Fahrt()
    {
        var k = Weltprobe.Neu(300, 1, Themenwahl.Nur("zeit").Statt("planung", () => new Fern.Fernwelt.Ruhe())); var l = k.Bestand.Lebende.Where(p => p.Kletterer.Land == "GERMAN" && k.Leute.KannKlettern(p.Nummer)).Take(2).Select(p => p.Nummer).ToArray(); int wer = l[0];
        k.Bestand[wer].Kletterer.Heimat = "München"; foreach (int w in l) k.Geld.Bekomme(w, 20000, Einnahme.Sonstiges); var nah = k.Zeit.Reise(wer, Eiger, k.Heute); var weit = k.Zeit.Reise(wer, Everest, k.Heute); Console.WriteLine($"  München bis Eiger {nah}, Everest {weit}");
        Ist.Wahr(nah.TageHin <= 1 && nah.Kosten < 150, "in die Alpen mit der Bahn"); Ist.Wahr(weit.Kosten > 1000 && weit.Gehtage == 22, "nach Nepal ist es weit"); Ist.Wahr(k.Zeit.IstHausberg(wer, "OBJ_ALPS_WETTERSTEIN_MOUNTAINS_ZUGSPITZE") && !k.Zeit.IstHausberg(wer, Everest), "Hausberge"); Ist.Wahr(k.Zeit.Hausberge(wer).Count > 20, "München hat viele");
        int arm = k.Bestand.Lebende.First(p => p.Kletterer.Land == "GERMAN" && !l.Contains(p.Nummer)).Nummer; k.Geld.Zahle(arm, k.Geld.Konto(arm), Zahlgrund.Sonstiges); Ist.Wahr(k.Zeit.Reise(arm, Everest, k.Heute) is { Kosten: 0, TageHin: > 30 }, "wer kein Geld hat, trampt");
        var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", wer, l, k.Heute.AddDays(3), k.Zeit.Bergtage(Eiger, Fahrtart.Tour))).Fahrt!; k.Weiter(2); int vorher = k.Geld.Konto(wer); int kostet = k.Zeit.Reise(wer, Eiger, f.Abreise).Kosten; k.Weiter(1); Ist.Wahr(Math.Abs(vorher - kostet - k.Geld.Konto(wer)) <= k.Geld.Ueberschuss(wer) / 20 + 1, "die Fahrt ist bezahlt");
    }

    [Pruefung]
    public static void Genug_Reserve_fuer_das_Wetter()
    {
        var k = Weltprobe.Neu(50, 1, Themenwahl.Nur("zeit", "fern")); foreach (string z in new[] { Eiger, "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC", "OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN", "OBJ_ANDES_CORDILLERA_BLANCA_ALPAMAYO", Everest, K2 }.Where(z => k.Regeln.Berge.Finde(z) is not null))
            Console.WriteLine($"  {k.Regeln.Berge[z].Name}: {k.Zeit.Bergtage(z, k.Regeln.Berge[z].Hoehe >= 6500 ? Fahrtart.Expedition : Fahrtart.Tour)} Tage am Berg, Reserve für drei Tage am Stück {Regeln.Reserve(z, 3)}, für einen {Regeln.Reserve(z, 1)}");
        Ist.Wahr(k.Zeit.Bergtage(Eiger, Fahrtart.Tour) is >= 6 and <= 20, "Eiger"); Ist.Wahr(k.Zeit.Bergtage(Everest, Fahrtart.Expedition) is >= 90 and <= 130, "Everest mit 22 Tagen Anmarsch"); Ist.Gleich(1, k.Zeit.Bergtage(Eiger, Fahrtart.Klettergarten), "Klettergarten");
    }

    [Pruefung]
    public static void Von_jedem_Berg_fuehrt_ein_Weg_zu_jedem_anderen()
    {
        // Wer nach einer Tour in der Antarktis bleibt, will vielleicht zum Nachbarberg. Dort gibt es weder Straße noch Hafen (Anfrage 90)
        var k = Weltprobe.Neu(50, 1, Themenwahl.Nur("zeit")); var abgelegen = k.Regeln.Berge.Alle.Where(b => b.Breite < -60 || b.Breite > 72).GroupBy(b => k.Zeit.Anmarsch(b.Id, 1985).Start + (int)b.Breite + "/" + (int)b.Laenge).Select(g => g.First().Id).ToArray(); Ist.Wahr(k.Regeln.Berge.Alle.Any(b => b.Breite < -60 && b.Name.Contains("Vinson", StringComparison.Ordinal)), "Vinson ist dabei"); int wege = 0, kurz = 0;
        foreach (int jahr in new[] { 1963, 2010 }) foreach (string a in abgelegen) foreach (string b in abgelegen.Append(Eiger)) foreach (var (von, nach) in new[] { (a, b), (b, a) }) { var l = k.Zeit.Weiterreise(von, nach, new DateOnly(jahr, 6, 1)); Ist.Wahr(l.Count > 0, $"{jahr} von {von} nach {nach}"); wege++; if (l.Count == 1 && l[0].Art == Reiseart.Flugzeug) kurz++; }
        Console.WriteLine($"  {abgelegen.Length} abgelegene Berge, {wege} Wege, {kurz} davon nur mit dem Flugzeug");
    }
}
