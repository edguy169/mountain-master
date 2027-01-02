using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests;

/// <summary>FIX-18 Teil B: Anlässe für Vertrauen und verlassene Zelte.</summary>
public static class Fix18BTests
{
    [Pruefung]
    public static void Verlassene_Zelte_trifft_der_Berg()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var g = k.Gelaende!; var heute = k.Expedition!.Heute;
        var welt = k.Unterwegs.Welt;
        // Die Felder, über die in zwei Monaten von selbst etwas kommt, und eine Kontrolle ohne den Berg
        var treffer = new List<(int Feld, DateOnly Wann)>();
        for (int f = 0; f < g.N && treffer.Count < 20; f += 997)
            for (int d = 1; d <= 60; d++) if (k.Unterwegs.TrifftLager(f, heute.AddDays(d))) { treffer.Add((f, heute.AddDays(d))); break; }
        Ist.Wahr(treffer.Count >= 5, $"Felder mit Lawine oder Eis: {treffer.Count}");
        var buch = new Lagerbuch(welt, k.Lagerregeln, .04) { Herunter = k.Unterwegs.TrifftLager };
        var ohne = new Lagerbuch(welt, k.Lagerregeln, .04);
        int weg = 0;
        foreach (var (f, wann) in treffer)
        {
            var a = buch.Baue(f, 1, heute, 1); var b = ohne.Baue(f, 1, heute, 1);
            buch.HoleNach(a, wann.AddDays(-0)); buch.HoleNach(a, wann.AddDays(1)); ohne.HoleNach(b, wann.AddDays(1));
            if (a.Weg) weg++;
            Ist.Wahr(a.Weg, "leeres Zelt ist nach dem Tag weg");
        }
        Console.WriteLine($"       {treffer.Count} Felder, {weg} Zelte weg, ohne Berg {ohne.Alle.Count(l => l.Weg)}");
    }

    [Pruefung]
    public static void Alte_Lager_laden_und_werden_weiter_gerechnet()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var heute = k.Expedition!.Heute;
        var buch = new Lagerbuch(k.Unterwegs.Welt, k.Lagerregeln, .04);
        var a = buch.Baue(1000, 1, heute, 2);
        var o = (System.Text.Json.Nodes.JsonObject)buch.Speichern().DeepClone();
        var neu = new Lagerbuch(k.Unterwegs.Welt, k.Lagerregeln, .04); neu.Laden(o);
        var b = neu[a.Nr];
        Ist.Wahr(!b.Weg && b.WegAm == 0 && b.Zelte.Count == 2, "alter Stand ohne neue Felder");
    }

    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static void Setze(object o, string was, object wert) { if (o.GetType().GetProperty(was, Alles) is { } p && p.CanWrite) p.SetValue(o, wert); else o.GetType().GetField(was, Alles)!.SetValue(o, wert); }
    private static object Rufe(object o, string was, params object[] mit) => o.GetType().GetMethod(was, Alles)!.Invoke(o, mit)!;
    private static int Zahl(Expedition x, string kennung) => x.Ereignisse.Count(e => e.Kennung == kennung);

    /// <summary>Zu spät umgekehrt und keiner oben: Das tragen sie dem Leiter nach, und zwar nur einmal.</summary>
    [Pruefung]
    public static void Durch_eigene_Fehler_gescheitert()
    {
        foreach (var grund in new[] { Umkehrgrund.ZuSpaet, Umkehrgrund.Vorraete, Umkehrgrund.Wetter })
        {
            using var t = Fix13BKnoepfeTests.Everest(3, "Siege", 8); var x = t.Kern.Expedition!;
            var wer = x.Da.First(p => p.Nummer != x.Leiter); var chef = x.Da.First(p => p.Nummer == x.Leiter);
            double vorher = x.Beziehungen!.Vertrauen(wer.Nummer, chef.Nummer);
            x.Folgen.Clear(); x.Umgekehrt.Add(grund); if (grund == Umkehrgrund.Wetter) Setze(x, "_amWetter", true); Rufe(x, "MerkeWort"); Rufe(x, "MerkeWort");
            int fehler = x.Folgen.Count(f => f.Art == Folgeart.GescheitertDurchFehler), wetter = x.Folgen.Count(f => f.Art == Folgeart.AmWetterGescheitert);
            if (grund == Umkehrgrund.Wetter) { Ist.Gleich(0, fehler, "am Wetter ist keiner schuld"); Ist.Wahr(wetter > 0, "Wetter zählt"); continue; }
            Ist.Wahr(fehler > 0 && fehler <= x.Da.Count() - 1, $"{grund}: {fehler} tragen es ihm nach"); Ist.Gleich(0, wetter, "nicht auch noch Wetter");
            Ist.Gleich(1, Zahl(x, "berg.gescheitert_fehler"), "einmal gemeldet");
        }
    }

    /// <summary>Das Lager, aus dem der Leiter sie herausgehalten hat, ist weg.</summary>
    [Pruefung]
    public static void Unglueck_verhindert()
    {
        using var t = Fix13BKnoepfeTests.Everest(3, "Siege", 8); var x = t.Kern.Expedition!;
        var wer = x.Da.First(p => p.Nummer != x.Leiter && p.Wo != 1);
        double vorher = x.Beziehungen!.Vertrauen(wer.Nummer, x.Leiter);
        Setze(x, "_gehaltenHeute", new (int Wer, int Lager)[] { (wer.Nummer, 1) }); x.Folgen.Clear(); Rufe(x, "Verhindert", new[] { 1 });
        Ist.Wahr(x.Beziehungen.Vertrauen(wer.Nummer, x.Leiter) > vorher, "mehr Vertrauen");
        Ist.Gleich(1, Zahl(x, "berg.unglueck_verhindert"), "gemeldet");
        Rufe(x, "Verhindert", new[] { 2 }); Ist.Gleich(1, Zahl(x, "berg.unglueck_verhindert"), "ein Lager, aus dem keiner zurückgehalten wurde, zählt nicht");
    }

    /// <summary>Wer eine aufgetragene Last liegen lässt oder nicht mehr weiterkann, hat sie verpatzt.</summary>
    [Pruefung]
    public static void Aufgabe_verpatzt()
    {
        using var t = Fix13BKnoepfeTests.Everest(3, "Siege", 8); var x = t.Kern.Expedition!;
        var leute = x.Da.Where(p => p.Nummer != x.Leiter).Take(3).ToList(); var wer = leute[0]; var muede = leute[1];
        ((HashSet<int>)typeof(Expedition).GetField("_abgelegt", Alles)!.GetValue(x)!).Add(wer.Nummer);
        ((HashSet<int>)typeof(Expedition).GetField("_ausgegangen", Alles)!.GetValue(x)!).Add(muede.Nummer);
        double vorher = x.Beziehungen!.Vertrauen(x.Leiter, wer.Nummer); x.Folgen.Clear(); Rufe(x, "Verpatzt", leute, 1);
        Ist.Gleich(2, x.Folgen.Count(f => f.Art == Folgeart.AufgabeVerpatzt), "zwei, der dritte kam an"); Ist.Gleich(2, Zahl(x, "berg.aufgabe_verpatzt"), "gemeldet");
        Ist.Wahr(x.Beziehungen.Vertrauen(x.Leiter, wer.Nummer) < vorher, "der Leiter traut ihm weniger");
    }

    /// <summary>Redet der Leiter hinein und die Arbeit bleibt liegen, ärgert das den, dem sie übertragen war. Macht sie doch einer, ist nichts.</summary>
    [Pruefung]
    public static void Leiter_redet_hinein()
    {
        using var t = Fix13BKnoepfeTests.Everest(3, "Siege", 8); var x = t.Kern.Expedition!;
        var wem = x.Da.First(p => p.Nummer != x.Leiter); var drein = new List<(int Wem, Tagwerk Was, int[] Leute)> { (wem.Nummer, Tagwerk.Flicken, new[] { wem.Nummer }) };
        double vorher = x.Beziehungen!.Vertrauen(wem.Nummer, x.Leiter); x.Folgen.Clear();
        Rufe(x, "HatHineingeredet", drein, new Dictionary<int, Tagesauftrag> { [wem.Nummer] = new(wem.Nummer, Tagwerk.Flicken, 0, 0) }); Ist.Gleich(0, Zahl(x, "berg.redet_rein"), "die Arbeit wird gemacht");
        Rufe(x, "HatHineingeredet", drein, new Dictionary<int, Tagesauftrag> { [wem.Nummer] = new(wem.Nummer, Tagwerk.Ruhen, 0, 0) }); Ist.Gleich(1, Zahl(x, "berg.redet_rein"), "gemeldet");
        Ist.Wahr(x.Beziehungen.Vertrauen(wem.Nummer, x.Leiter) < vorher, "weniger Vertrauen");
    }

    /// <summary>Beim Durchspielen mehrerer Expeditionen zählen, wie oft die Anlässe vorkommen.</summary>
    [Pruefung]
    public static void Wie_oft_kommt_es_vor()
    {
        var da = new Dictionary<string, int>();
        foreach (int saat in new[] { 2, 3, 4, 5, 6, 7, 8, 9 })
        {
            using var t = Fix13BKnoepfeTests.Everest(saat, "Siege", 8); var x = t.Kern.Expedition!;
            var gesehen = new HashSet<object>(ReferenceEqualityComparer.Instance);
            for (int tag = 0; tag < 70 && x.Stand == Expeditionsstand.Laeuft; tag++)
            {
                x.Tag(); foreach (var e in x.Ereignisse) if (gesehen.Add(e)) da[e.Kennung] = da.GetValueOrDefault(e.Kennung) + 1;
                if (x.Fragt is not null) x.FahrHeim(); if (x.AlleinFrage) x.GehtAllein(false);
            }
        }
        foreach (var k in new[] { "berg.aufgabe_verpatzt", "berg.redet_rein", "berg.unglueck_verhindert", "berg.gescheitert_fehler", "berg.erschoepft" }) Console.WriteLine($"       {k}: {da.GetValueOrDefault(k)}");
    }
}
