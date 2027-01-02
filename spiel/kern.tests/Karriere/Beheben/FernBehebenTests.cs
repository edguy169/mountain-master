using System.Collections;
using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>REDWM 1, 7, 48, 51, 53, 71 und 82: was fern am Berg geschieht und was davon ankommt.</summary>
public static class FernBehebenTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Pumori = Expeditionen.EinladungTests.Pumori;
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    /// <summary>Diese fünf enden auf einem Nebengipfel oder an einem anderen Turm desselben Massivs. Ob das so gemeint ist, klärt der Kartenbau (BERICHT_WM_BEHEBEN_B).</summary>
    private static readonly string[] Kartenfrage = { "ROUTE_RAKAPOSHI_EAST_RIDGE", "ROUTE_WENDENSTOCKE_TORAH", "MM_NEU_WENDENSTOCKE_POLYBE", "MM_NEU_KOH_I_MARCHECH_MORUSG_1965", "MM_NEU_KOH_I_MARCHECH_MORUSG_NORDOSTGRAT" };
    [Pruefung]
    public static void Nr1_jede_Route_endet_am_Gipfel_oder_am_Wandende()
    {
        var k = Griffe.Welt(91); int routen = 0; var versuche = new List<string>(); var falsch = new List<string>();
        foreach (var b in k.Regeln.Berge.Alle)
        {
            if (!k.Fern.HatBlatt(b.Id)) continue; var alle = k.Fern.Routen(b.Id); double oben = Math.Min(b.Hoehe, alle.Select(r => k.Fern.Hoehen(b.Id, r.Id)).Where(h => h.Count > 1).Select(h => h[^1]).DefaultIfEmpty(0).Max());      // manche Karte zeigt nur die Türme neben dem höchsten
            foreach (var r in alle) { routen++; if (r.Id.StartsWith("ATTEMPT_", StringComparison.Ordinal) || (r.Id + "_").Contains("_VERSUCH_", StringComparison.Ordinal)) versuche.Add(r.Id + (r.Bekannt ? " bekannt " + r.Jahr : "")); if (!r.Bekannt && !r.InDerWand && !r.OhneGipfel && k.Fern.Hoehen(b.Id, r.Id) is { Count: > 1 } h && h[^1] < oben - 400 && !Kartenfrage.Contains(r.Id)) falsch.Add($"{b.Name} {r.Id} {oben - h[^1]:0} m"); }
        }
        Console.WriteLine($"  {routen} Routen und Linien, {versuche.Count} alte Versuche ({string.Join(", ", versuche.Take(5))}), {falsch.Count} enden zu tief: {string.Join("; ", falsch.Take(60))}"); Ist.Gleich(0, versuche.Count, "ein alter Versuch ist keine Route"); Ist.Gleich(0, falsch.Count, "Routen, die weit unter dem Gipfel aufhören");
    }

    [Pruefung]
    public static void Nr7_eine_ferne_Fahrt_ist_nach_dem_Laden_dieselbe()
    {
        var t = typeof(Blattregal).Assembly.GetType("MountainMaster.Kern.Karriere.Fern.Fernfahrt")!; object Neu(object? laden) => laden is null ? System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t) : t.GetMethod("Laden", BindingFlags.Static | BindingFlags.Public)!.Invoke(null, new[] { laden })!;
        var x = Neu(null); foreach (var p in t.GetProperties(Alles).Where(p => p.SetMethod is not null)) { var w = p.PropertyType; object? v = w == typeof(int) ? 7 : w == typeof(bool) ? true : w == typeof(string) ? "x" : w == typeof(int[]) ? new[] { 3, 4 } : w == typeof(DateOnly) || w == typeof(DateOnly?) ? new DateOnly(1970, 5, 6) : w.IsEnum ? Enum.ToObject(w, 2) : w.IsArray && w.GetElementType()!.IsEnum ? Mit(w.GetElementType()!) : p.Name is "Koerper" or "Geuebt" ? Activator.CreateInstance(w) : w == typeof(MountainMaster.Kern.Leiten.Mitlaufabsprache) ? new MountainMaster.Kern.Leiten.Mitlaufabsprache(true, 3, (MountainMaster.Kern.Leiten.Mitbenutzt)1, (MountainMaster.Kern.Leiten.Gipfelvorrang)1) : null; p.SetValue(x, v); }
        static Array Mit(Type e) { var a = Array.CreateInstance(e, 2); a.SetValue(Enum.ToObject(e, 1), 0); return a; }
        var o = (JsonObject)t.GetMethod("Speichern")!.Invoke(x, null)!; var y = Neu(JsonNode.Parse(o.ToJsonString())); string Zeig(object? v) => v is IEnumerable l and not string ? string.Join(",", l.Cast<object>()) : v?.ToString() ?? ""; var anders = t.GetProperties(Alles).Where(p => p.SetMethod is not null && p.Name != "Rechnet" && p.Name != "OhneNachschub" /* gilt nur beim Losgehen: ein Abenteuer ist im selben Augenblick fertig gerechnet */ && Zeig(p.GetValue(x)) != Zeig(p.GetValue(y))).Select(p => p.Name).ToArray(); Ist.Gleich("", string.Join(", ", anders), "geht beim Laden verloren");
    }

    [Pruefung]
    public static void Nr48_eine_ferne_Lawine_wird_gemeldet_wie_eine_auf_der_Karte()
    {
        var k = Griffe.Welt(92); var l = k.Freie(3); var f = k.Fahrt(Eiger, 5, 8, Fahrtart.Tour, l[0], l); var gemeldet = new List<LawineAmBerg>(); k.Verteiler.Hoere<LawineAmBerg>("pruefung", gemeldet.Add); while (f.Stand != Fahrtstand.AmBerg) { if (f.Stand == Fahrtstand.Geplatzt) throw new PruefungFehlt("Aufbau: geplatzt"); k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        var fern = Feld<IDictionary>(k.Fern, "_fahrten"); Ist.Wahr(fern.Contains(f.Nr), "sie rechnet fern"); k.Verteiler.Schritt(() => Rufe(k.Fern, "Fertig", fern[f.Nr])); var aus = Feld<object>(fern[f.Nr]!, "Aus"); var lawinen = Feld<List<Tourlawine>>(aus, "Lawinen"); lawinen.Clear(); lawinen.Add(new(k.Heute, 9, new(Kern.Welt.Lawinenstufe.Ruhig, 0, 1, l[0], l[0], new[] { l[1] }, Array.Empty<int>(), Kern.Bewegung.Abstand.Zusammen, true), new[] { l[1] })); while (f.Stand is Fahrtstand.AmBerg) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        Ist.Wahr(gemeldet.Any(m => m.Fahrt.Nr == f.Nr && m.Vorn == l[0] && m.Erfasst.SequenceEqual(new[] { l[1] })), "niemand erfährt von der Lawine");
    }

    [Pruefung]
    public static void Nr51_im_Krieg_kommt_kein_Hubschrauber()
    {
        var k = Griffe.Welt(93); var p = typeof(Spielkern).GetProperty("KriegHier") ?? throw new PruefungFehlt("die Rettung fragt nicht nach Krieg"); var kern = k.Kern; Ist.Wahr(kern.Betrete(Ort.Eiger).Ok, "Gegend"); kern.BaueWelt(2005, 7); Ist.Wahr(kern.Rettungsdienst.Hubschrauber, "sonst kommt er"); var vorher = p.GetValue(kern); p.SetValue(kern, (Func<bool>)(() => true)); Ist.Wahr(!kern.Rettungsdienst.Hubschrauber, "im Krieg nicht"); p.SetValue(kern, vorher);
    }

    [Pruefung]
    public static void Nr53_wer_auf_der_Karte_gefunden_wird_steht_auch_in_der_Chronik()
    {
        var k = Griffe.Welt(94); var l = k.Freie(3); int weg = l[0]; string route = k.Fern.Routen(Eiger).First(r => r.Bekannt).Id; var gefunden = new List<Gefunden>(); k.Verteiler.Hoere<Gefunden>("pruefung", gefunden.Add); var tag = k.Heute.AddDays(-400);
        Tue(k, k.Ruhm, "Lege", weg, k.Bestand[weg].Name, Eiger, route, tag, Todesursache.Kaelte, -1, false); k.Kern.Verschollene.Dazu(new Kern.Notfall.ToterAmBerg { Nummer = weg, Gegend = "x", Linie = route, Feld = 5, Tag = tag, Ursache = Todesursache.Kaelte, ZuletztFeld = 5, ZuletztTag = tag, HoechsterGesehenM = 3000, HoechsterWirklichM = 3000 }); var toter = k.Kern.Verschollene.Alle.Last(); typeof(Kern.Notfall.ToterAmBerg).GetProperty("Bekannt")!.SetValue(toter, true); typeof(Kern.Notfall.ToterAmBerg).GetProperty("WieWeitGeklaert")!.SetValue(toter, true);
        var f = k.Fahrt(Eiger, 20, 5, Fahrtart.Tour, l[1], l[1], l[2]); Tue(k, k.Ruhm, "Suchen", f, route); Ist.Wahr(gefunden.Any(g => g.Wer == weg), "die Welt erfährt es");
        // Und umgekehrt: Findet ihn ein anderes Team, liegt er auf der Karte nicht mehr als verschwunden
        int zwei = k.Freie(4).First(w => !l.Contains(w)); Tue(k, k.Ruhm, "Lege", zwei, k.Bestand[zwei].Name, Eiger, route, tag, Todesursache.Kaelte, -1, false); k.Kern.Verschollene.Dazu(new Kern.Notfall.ToterAmBerg { Nummer = zwei, Gegend = "x", Linie = route, Feld = 5, Tag = tag, Ursache = Todesursache.Kaelte, ZuletztFeld = 5, ZuletztTag = tag, HoechsterGesehenM = 3000, HoechsterWirklichM = 3000 }); for (int i = 0; i < 400 && !gefunden.Any(g => g.Wer == zwei); i++) Tue(k, k.Ruhm, "Suchen", f, route); Ist.Wahr(gefunden.Any(g => g.Wer == zwei), "irgendwann findet ihn jemand"); Ist.Wahr(k.Kern.Verschollene.Alle.Last().Bekannt, "und die Karte weiß es auch");
    }

    [Pruefung]
    public static void Nr71_zurueck_heisst_es_erst_zuhause_und_mit_den_echten_Tagen()
    {
        var k = Griffe.Welt(95); int ich = k.Spieler; k.Sauber(ich, 50000); var f = k.Fahrt(Eiger, 20, 6, Fahrtart.Tour, k.Freie(1)[0], ich, k.Freie(1)[0]); int Zeilen() => k.Rueckblick.Zeilen.Count(z => z.Teil == Rueckblickteil.Reisen); int vorher = Zeilen(); var los = f.Abreise; int amBerg = -1; for (int i = 0; i < 400 && f.Stand is not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt) && k.SpielerLebt; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); if (f.Stand == Fahrtstand.Rueckreise && amBerg < 0) { amBerg = Zeilen(); Ist.Gleich(vorher, amBerg, "noch auf der Heimreise"); } }
        if (f.Stand != Fahrtstand.Vorbei || !k.SpielerLebt) throw new PruefungFehlt("Aufbau: " + f.Stand); var z = k.Rueckblick.Zeilen.Last(x => x.Teil == Rueckblickteil.Reisen); Ist.Gleich(k.Heute, z.Tag, "am Tag der Heimkehr"); Ist.Gleich(k.Heute.DayNumber - los.DayNumber, int.Parse(z.Text.Werte["tage"]), "die echten Tage");
    }

    [Pruefung]
    public static void Nr82_eine_kaputte_Kartendatei_wird_gemeldet()
    {
        string ordner = Path.Combine(Path.GetTempPath(), "mm_kaputt_" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(ordner); string quelle = Directory.GetFiles(Path.Combine(Ort.Wurzel(), "daten", "etappen"), "*.mmeb").OrderBy(f => new FileInfo(f).Length).First(); var ganz = File.ReadAllBytes(quelle);
        try { File.WriteAllBytes(Path.Combine(ordner, "halb.mmeb"), ganz[..(ganz.Length / 2)]); File.WriteAllBytes(Path.Combine(ordner, "ganz.mmeb"), ganz); File.WriteAllText(Path.Combine(ordner, "muell.mmeb"), "das ist keine Karte"); var r = Blattregal.Aus(ordner); Console.WriteLine("  " + string.Join("; ", r.Kaputt)); Ist.Gleich(2, r.Kaputt.Count, "beide fallen auf"); Ist.Gleich(1, r.Karten.Count, "die heile bleibt"); } finally { Directory.Delete(ordner, true); }
        var k = KletterHilfe.Neu(1); Ist.Wahr(k.Texte.Gibt("laden.karte_kaputt"), "dafür gibt es einen Satz, und der steht beim Start da");
    }
}
