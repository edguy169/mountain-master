using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>FIX-13 Teil A: was am Berg entschieden wird.</summary>
public static class Fix13Tests
{
    // ---- Fund 1 ----

    [Pruefung("test")]
    public static void Wer_umkehren_waehlt_kehrt_um()
    {
        int gewaehlt = 0, uneins = 0, getrennt = 0; for (int s = 0; s < 14; s++)
        {
            using var k = BergtourTests.Kern(100 + s, 2 + s % 2, 6 + s % 3, s % 2 == 0 ? BergtourTests.Nordwand : BergtourTests.Westflanke, Spielweise.Selbst); var t = k.Bergtour!; int n = 0;
            Berggruppe Meine() => t.Gruppen.Single(g => g.Leute.Any(l => l.Spieler)); while (!t.Fertig && n++ < 4000)
            {
                if (t.Notfrage is { } q) { t.AntworteNotfall(q.Rat); continue; } if (t.Frage is not { } f) { t.Schritt(); continue; }
                int um = f.Moeglich.ToList().FindIndex(m => m.Art == Was.Umkehren); if (um < 0 || f.Gruppe.Stelle < 1 + s) { t.Antworte(f.Rat.Nr); continue; }
                gewaehlt++; t.Antworte(um); if (t.Frage is { Lage: Lagenart.Uneinig } u)
                {
                    uneins++; Ist.Gleich(2, u.Moeglich.Count, "mitgehen oder nicht"); Ist.Gleich(Was.Umkehren, u.Moeglich[1].Eigentlich!.Value, "seine Wahl"); int vorher = t.Gruppen.Count;
                    if (s % 4 == 3) { t.Antworte(0); Ist.Gleich(vorher, t.Gruppen.Count, "zusammen"); break; }
                    t.Antworte(1); getrennt++; Ist.Gleich(vorher + 1, t.Gruppen.Count, "sie trennen sich");
                }
                Ist.Wahr(Meine().Abwaerts, $"Saat {s}: es geht hinunter"); break;
            }
        }
        Console.WriteLine($"  {gewaehlt} mal umkehren gewählt, {uneins} mal uneinig, {getrennt} mal getrennt"); Ist.Wahr(gewaehlt >= 8, "oft genug: " + gewaehlt);
    }

    [Pruefung("test")]
    public static void Was_der_Spieler_waehlt_gilt_fuer_ihn()
    {
        // Egal was er wählt: Ohne Rückfrage geschieht genau das, sonst wird er gefragt, bevor etwas geschieht
        var zufall = new Random(7); int antworten = 0, uneins = 0; for (int s = 0; s < 10; s++)
        {
            using var k = BergtourTests.Kern(200 + s, 2 + s % 3, 6 + s % 3, s % 2 == 0 ? BergtourTests.Nordwand : BergtourTests.Westflanke, Spielweise.Selbst); var t = k.Bergtour!; int n = 0;
            while (!t.Fertig && n++ < 1500)
            {
                if (t.Notfrage is { } q) { t.AntworteNotfall(q.Rat); continue; } if (t.Frage is not { } f) { t.Schritt(); continue; } var meine = f.Gruppe; bool auf = !meine.Abwaerts; double vorher = k.Gelaende!.Z[meine.Feld]; int nr = zufall.Next(f.Moeglich.Count); var m = f.Moeglich[nr]; var was = m.Eigentlich ?? m.Art; antworten++; t.Antworte(nr); if (t.Frage is { Lage: Lagenart.Uneinig }) { uneins++; continue; }
                var g = t.Gruppen.Single(x => x.Leute.Any(l => l.Spieler)); if (was == Was.Umkehren) Ist.Wahr(g.Abwaerts, "umkehren"); else if (auf && was is Was.Weiter or Was.Schnell or Was.Haken or Was.Umweg) Ist.Wahr(!g.Umgekehrt || g.Not is not null || g.Leute.Any(l => !l.Lebt), $"{was} heißt nicht umkehren");
            }
        }
        Console.WriteLine($"  {antworten} Antworten, {uneins} mal uneinig"); Ist.Wahr(uneins > 0, "manchmal sind sie uneinig");
    }

    // ---- Fund 7 ----

    /// <summary>Alles, was sich zwischen zwei Gruppen unterscheidet, bis auf das, was mit Absicht nicht mitgeht.</summary>
    private static string[] Anders<T>(T a, T b, params string[] egal)
    {
        const System.Reflection.BindingFlags B = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; static bool Wert(Type t) => t.IsValueType || t == typeof(string);
        return typeof(T).GetProperties(B).Where(p => Wert(p.PropertyType) && p.CanRead && p.GetIndexParameters().Length == 0 && !egal.Contains(p.Name)).Select(p => (p.Name, A: p.GetValue(a), B: p.GetValue(b))).Concat(typeof(T).GetFields(B).Where(f => Wert(f.FieldType) && !f.Name.Contains('<') && !egal.Contains(f.Name)).Select(f => (f.Name, A: f.GetValue(a), B: f.GetValue(b)))).Where(x => !Equals(x.A, x.B)).Select(x => x.Name).ToArray();
    }

    [Pruefung("test")]
    public static void Wer_sich_trennt_behaelt_was_fuer_ihn_galt()
    {
        using var k = BergtourTests.Kern(5, 4, 7, BergtourTests.Nordwand); var t = k.Bergtour!; for (int i = 0; i < 25; i++) t.Schritt(); var alt = t.Gruppen[0];
        var g = new Berggruppe { Auf = alt.Auf, Ab = alt.Ab, Beginn = alt.Beginn, NurHinunter = true, NurHin = true, Gipfeltag = true, SchautOben = true, KannBleiben = true, Frei = true, Neuland = true, Zelt = true, Bescheid = true }; g.Leute.AddRange(alt.Leute);
        foreach (var (name, wert) in new (string, object)[] { ("Weg", alt.Weg), ("Stelle", 3), ("Jetzt", alt.Jetzt), ("Abwaerts", true), ("Umgekehrt", true), ("Umkehrzeit", alt.Jetzt.AddHours(3)), ("UmkehrGefragt", true), ("HalbeRationen", true), ("AufZeit", true), ("Mehrarbeit", true), ("ZuLangsam", true), ("WetterGewarnt", true), ("NaechteGeplant", true), ("AusGefragt", true), ("Verirrt", true), ("VerirrtGemerkt", true), ("KeinZurueck", true), ("SpurWeg", true), ("Hoehle", 12), ("HoehleMisslang", 13), ("Zusammengebrochen", 2), ("Hinuntergegangen", 1), ("PlanMal", 1.7), ("MehrStunden", 2.0), ("PlanAuf", I("PlanAuf")), ("PlanAb", I("PlanAb")), ("PlanZurueck", I("PlanZurueck")) }) Rettung.Wand.Setze(g, name, wert); object I(string was) => Karriere.Fix11.Innen.Feld<object>(alt, was);
        var neu = (Berggruppe)Karriere.Fix11.Innen.Rufe(t, "Spalte", g, (IReadOnlyList<Mitglied>)g.Leute.Take(2).ToArray())!;
        Ist.Gleich("", string.Join(", ", Anders(g, neu, "Nr", "LetzterKoerper", "Haken", "Technik", "NeuEntscheiden", "GefragtAn")), "das fehlt der neuen Gruppe");
    }

    [Pruefung("test")]
    public static void Auch_im_Abenteuer_geht_alles_mit()
    {
        using var k = KletterHilfe.Neu(3); var a = k.Abenteuerregeln.Alle.First(x => k.Abenteuerregeln.Angabe(x.Ziel) is not null); var t = Abenteuer.Abenteuerlauf.Starte(k, a.Ziel, 6, 1); var g = t.Gruppen[0];
        foreach (var (name, wert) in new (string, object)[] { ("KameleOhne", 4), ("HalbeRationen", true), ("Verirrt", true), ("Verirrtage", 2), ("WasserGemeldet", true), ("KnappGemeldet", true), ("HeissGemeldet", true), ("KeineHilfeGemeldet", true), ("AmWasser", "fluss"), ("WasserStufe", 2), ("UmwegStunden", 5.0), ("Morgens", true) }) Rettung.Wand.Setze(g, name, wert);
        var neu = (Kern.Abenteuer.Abenteuergruppe)Karriere.Fix11.Innen.Rufe(t, "Trenne", g, (IReadOnlyList<Mitglied>)g.Leute.Take(1).ToArray(), false)!;
        Ist.Gleich("", string.Join(", ", Anders(g, neu, "Nr", "Leiter", "Rationen", "Wasser", "Kamele", "Medizin", "Funk", "GefragtAm", "Heute", "HeuteKm", "HeuteStunden", "NeuEntscheiden", "Anlass")), "das fehlt der neuen Gruppe");
    }

    // ---- Funde 10, 38 und 48 ----

    [Pruefung("test")]
    public static void Uebersprungen_ist_die_Tour_dieselbe_mit_und_ohne_Spieler()
    {
        // Wer nicht gefragt wird, dessen Figur entscheidet wie jede andere: Mit und ohne Spielerfigur muss dieselbe Tour herauskommen
        int naechte = 0; for (int s = 0; s < 8; s++)
        {
            string Lauf(bool spieler) { using var k = BergtourTests.Kern(400 + s, 2 + s % 2, 6 + s % 3, BergtourTests.Nordwand); var t = k.Bergtour!; if (spieler) { Rettung.Wand.Setze(t.Gruppen[0].Leute[0], "Spieler", true); Rettung.Wand.Setze(t.Gruppen[0], "NaechteGeplant", false); } t.Laufe(); naechte += t.Verlauf.Rasten.Count; return string.Join("|", t.Gruppen.Select(g => $"{g.Stand} {g.WarOben} {g.Umgekehrt} {g.Jetzt:dd HH:mm} {g.Lebende.Count()}")); }
            Ist.Gleich(Lauf(false), Lauf(true), "Saat " + s);
        }
        Ist.Wahr(naechte > 0, "sie schlafen in der Wand");
    }

    [Pruefung("test")]
    public static void Zur_Umkehrzeit_raet_die_Figur_was_abgemacht_ist()
    {
        int zeiten = 0, um = 0; for (int s = 0; s < 40 && zeiten < 8; s++)
        {
            using var k = BergtourTests.Kern(500 + s, 1 + s % 2, 5, BergtourTests.Westflanke, Spielweise.Selbst); var t = k.Bergtour!; int n = 0; while (!t.Fertig && n++ < 1500)
            {
                if (t.Notfrage is { } q) { t.AntworteNotfall(q.Rat); continue; } if (t.Frage is not { } f) { t.Schritt(); continue; }
                if (f.Lage == Lagenart.Umkehrzeit) { zeiten++; if (f.Moeglich[f.Rat.Nr].Art == Was.Umkehren) um++; var satz = t.Ereignisse.Last(e => e.Kennung == "berg.umkehrzeit"); Ist.Wahr(Math.Abs(f.Gruppe.Umkehrzeit!.Value.TimeOfDay.TotalHours - (double)satz.Werte[0]) < .01, "die abgemachte Zeit"); break; } t.Antworte(f.Rat.Nr);
            }
        }
        Console.WriteLine($"  {zeiten} mal Umkehrzeit, {um} mal rät er umzukehren"); Ist.Wahr(zeiten > 0 && um * 2 >= zeiten, $"meistens hält er sich daran: {um} von {zeiten}");
    }

    // ---- Fund 4 ----

    /// <summary>Mit Seil und ohne den Wunsch, ohne Seil zu klettern, geht er in steilem, schwerem Gelände nie ohne Seil.</summary>
    [Pruefung("test")]
    public static void Allein_mit_Seil_bleibt_er_am_Seil()
    {
        int steil = 0, ohne = 0, oben = 0; for (int s = 0; s < 6; s++)
        {
            using var k = BergtourTests.Kern(500 + s, 1, 8, BergtourTests.Nordwand); var t = k.Bergtour!; var g = t.Gruppen[0]; for (int n = 0; n < 6000 && t.Schritt(); n++) { } if (g.WarOben) oben++;
            foreach (var x in t.Verlauf.Stuecke.Where(x => x.Wert >= 5 && x.Art == Kern.Leiten.Fortbewegung.Frei)) { var st = g.Auf.Stellen.FirstOrDefault(y => y.Glieder.Any(z => x.Felder.Contains(z.Feld))); if (st is null || !st.ZumAbseilen) continue; steil++; if (x.Seil == Kern.Bewegung.Seilart.OhneSeil) ohne++; }
        }
        Console.WriteLine($"  {steil} steile schwere Stücke, {ohne} ohne Seil, {oben} mal oben"); Ist.Wahr(steil > 10, "genug Stücke: " + steil); Ist.Gleich(0, ohne, "keines ohne Seil");
    }
}
