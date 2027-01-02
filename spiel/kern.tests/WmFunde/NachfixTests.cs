using System.Collections;
using System.Linq;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Seiten;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.WmFunde.AblaufTests;

namespace MountainMaster.Tests.WmFunde;

/// <summary>WM-NACHFIX, Ablauf, Tod, Berg und Speichern (Prüfer 5B, 5E, 5I).</summary>
public static class NachfixTests
{
    /// <summary>5E N1: Bleibt irgendwo eine Tour unberechnet, rechnet das Spiel die nächsten trotzdem, und die liegen gebliebene mit.</summary>
    [Pruefung]
    public static void Eine_unberechnete_Tour_haelt_die_Welt_nicht_an()
    {
        using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "heim")); var k = t.Kern.Karrierewelt!; var l = Innen.Feld<IDictionary>(k.Fern, "_fahrten"); object? haengt = null; int nr = 0;
        for (int i = 0; i < 60 && haengt is null; i++) { k.Weiter(1); Karrierestart.Antworte(k); foreach (DictionaryEntry e in l) if (Innen.Feld<object?>(e.Value!, "Aus") is not null && !Innen.Feld<bool>(e.Value!, "Expedition") && Innen.Feld<System.DateOnly>(e.Value!, "Ab").DayNumber > k.Heute.DayNumber) { haengt = e.Value; nr = (int)e.Key; } }
        Ist.Wahr(haengt is not null, "eine ferne Tour läuft"); Innen.Setze(haengt!, "Aus", null); k.Vormerkliste.Fuer(0).Where(v => v.Art == "fern/weiter" && v.Zahl == nr).ToList().ForEach(v => k.Vormerkliste.Streiche(v.Nr));
        int neu = 0; var schon = l.Keys.Cast<int>().ToHashSet(); for (int i = 0; i < 250 && neu < 5; i++) { k.Weiter(1); Karrierestart.Antworte(k); neu += l.Keys.Cast<int>().Count(schon.Add); }
        System.Console.WriteLine($"       {neu} neue ferne Touren"); Ist.Wahr(neu > 0, "es fahren andere"); foreach (DictionaryEntry e in l) Ist.Wahr(Innen.Feld<object?>(e.Value!, "Aus") is not null || Innen.Feld<object?>(e.Value!, "Rechnet") is not null, $"Tour {e.Key} ist gerechnet"); Ist.Wahr(k.Fahrten.Finde(nr) is null or { Stand: not Fahrtstand.AmBerg } || l.Contains(nr), "auch die hängende");
    }

    /// <summary>5B N1: Läuft eine Route auf der neuen Karte anders, lädt der alte Stand trotzdem. Dann gilt die Route, wie sie jetzt ist.</summary>
    [Pruefung]
    public static void Ein_alter_Umweg_passt_nicht_mehr_zur_neuen_Karte()
    {
        using var t = AmFuss(4, "expedition"); var g = t.Kern.Gelaende!; var r = g.Routen.First(r => r.Felder.Length > 5); JsonObject Stand(int[] f) => new() { ["id"] = r.Id, ["versetzt"] = new JsonArray(f.Select(x => (JsonNode?)x).ToArray()) };
        var lang = r.Felder.Take(2).Concat(r.Felder).ToArray(); Ist.Wahr(Linie.Laden(Stand(lang), g).Felder.SequenceEqual(r.Felder), "andere Länge"); var anders = (int[])r.Felder.Clone(); anders[2] = g.Nachbarn(r.Felder[2])[0]; Ist.Wahr(Linie.Laden(Stand(anders), g).Felder.SequenceEqual(anders), "ein passender Umweg bleibt");
        // Derselbe Fall im ganzen Stand: eine laufende Expedition, deren Route vorher zwei Felder mehr hatte
        for (int i = 0; i < 12 && t.Kern.Expedition is { } y && y.Lager.Skip(1).All(z => !z.Steht); i++) if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0));
        var stand = new JsonObject(); Innen.Rufe(t.Kern, "SpeichereExpedition", stand); var o = stand["expedition"]!.AsObject(); var da = o["linie"]!.AsObject(); var route = g.Route(da["id"]!.GetValue<string>())!; da["versetzt"] = new JsonArray(route.Felder.Take(2).Concat(route.Felder).Select(x => (JsonNode?)x).ToArray()); int lager = t.Kern.Expedition!.Lager.Count; var felder = t.Kern.Expedition.Lager.Select(x => x.Feld).ToArray();
        Innen.Rufe(t.Kern, "LadeExpedition", JsonNode.Parse(stand.ToJsonString()), t.Kern.Wuerfel); Ist.Gleich(lager, t.Kern.Expedition!.Lager.Count, "gleich viele Lager"); Ist.Wahr(t.Kern.Expedition.Lager.Select(x => x.Feld).SequenceEqual(felder), "an denselben Plätzen"); t.Zeig(Seitennamen.Expedition); for (int i = 0; i < 4; i++) if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0));
    }

    /// <summary>5B N2 und F17: Stirbt der Spieler, nachdem eine neue Linie geklettert war, und war niemand auf einem Gipfel, geht es trotzdem zum Endbild. Der Tod steht an seinem Tag im Tagebuch.</summary>
    [Pruefung]
    public static void Eigener_Tod_nach_einer_neuen_Route_fuehrt_zum_Ende()
    {
        using var t = ZuZweitAmFuss(); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; int ich = k.Spieler; for (int i = 0; i < 2; i++) { if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0)); }
        Innen.Setze(t.Kern.Koerper(ich), "<Ursache>k__BackingField", Todesursache.Sturz); var neu = t.Kern.Gelaende!.Routen.First(r => r.Felder.Length > 1 && k.Fern.Routen(f.Ziel).FirstOrDefault(x => x.Id == r.Id) is null or { Bekannt: false }); k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(f, new Bergergebnis(System.Array.Empty<int>(), k.Heute, neu.Id, true)));
        Ist.Wahr(!k.SpielerLebt, "er ist tot"); var z = k.Beziehungen.Tagebuch.Last(x => x.Text.Schluessel.StartsWith("karriere_ruhm.eigener_tod_")); Ist.Gleich(k.Bestand[ich].Todestag!.Value, z.Tag, "am selben Tag");
    }

    /// <summary>5I N40: Ein eingesetzter Text am Satzanfang beginnt groß.</summary>
    [Pruefung]
    public static void Die_Frage_zum_Krankenhaus_beginnt_gross()
    {
        using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "heim")); foreach (bool en in new[] { true, false }) { string s = t.Kern.Texte.HoleIn(en, "karriere_leute.frage_krankenhaus", ("was", "@" + Koerpertexte.Schluessel(Zustandsart.Beinbruch))); System.Console.WriteLine("       " + s); Ist.Wahr(char.IsUpper(s[0]), s); }
    }
}
