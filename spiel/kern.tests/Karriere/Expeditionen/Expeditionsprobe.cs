using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Eine kleine Welt mit dem Spieler, einem Leiter und ein paar Freunden, alle gut genug und mit genug Geld.</summary>
internal static class Expeditionsprobe
{
    public const string Everest = Geldprobe.Everest;
    public static int Mensch(Karrierewelt k, int koennen = 9, int geld = 60000, string beruf = "WEALTHY", string land = "GERMAN", string ort = "München", params string[] zuege)
    {
        var x = Geldprobe.Mensch(k.Kern, land, ort, 32, zuege); for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)koennen; k.Bestand.Nimm(x); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(x.Nummer, beruf, geld); k.Allein(x.Nummer); return x.Nummer;
    }
    public static void Freunde(Karrierewelt k, int a, int b, int v = 40, int s = 45) { foreach (var (x, y) in new[] { (a, b), (b, a) }) { k.Beziehungen.LerntKennen(x, y, Kennenlernort.Tour); k.Beziehungen.Aendere(x, y, v, s); } }
    /// <summary>Genau diese Eigenschaften und keine anderen.</summary>
    public static void Zuege(Karrierewelt k, int wer, params string[] zuege) { var l = k.Bestand[wer].Kletterer.Eigenschaften; l.Clear(); foreach (string z in zuege) l.Add(k.Kern.Anlage.Eigenschaften.Alle.First(e => e.NameInDaten.Equals(z, StringComparison.OrdinalIgnoreCase)).Nr); }
    public static void Raeume(Karrierewelt k) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(q.Nr); }
    /// <param name="fragen">Bekommt der Spieler Fragen, oder entscheidet seine Figur wie jeder andere?</param>
    public static (Karrierewelt K, int Ich, int Leiter, int[] Freunde) Lage(int geld = 60000, int freunde = 4, long saat = 3, string[]? leiterZuege = null)
    {
        var k = Weltprobe.Neu(80, saat, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; var x = k.Bestand[ich].Kletterer; string vorher = x.Land; (x.Land, x.Heimat, x.Frau) = ("GERMAN", "München", false); k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, vorher)); for (int i = 0; i < 10; i++) x.Koennen[i] = 9; WeiterspielenTests.Laufe(k, 3); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "WEALTHY", geld); k.Allein(ich); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, null));
        int l = Mensch(k, 9, 80000, "WEALTHY", "GERMAN", "München", leiterZuege ?? Array.Empty<string>()); var f = Enumerable.Range(0, freunde).Select(_ => Mensch(k)).ToArray(); Freunde(k, ich, l); foreach (int w in f) { Freunde(k, ich, w); Freunde(k, l, w); } Raeume(k); k.Kern.Texte.WaehleSprache("de"); return (k, ich, l, f);
    }
    public static Fahrt Plane(Karrierewelt k, int leiter, int[] leute, string ziel, Expeditionsart art, int monate = 9, int tage = 45, int kletterer = 0)
    {
        Fahrt? f = null; k.Verteiler.Schritt(() => { f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, ziel, "", leiter, leute, k.Heute.AddMonths(monate), tage)).Fahrt ?? throw new PruefungFehlt("die Fahrt ging nicht"); if (k.Expeditionen.Stelle(art, leiter, ziel, f.Abreise, kletterer) is { } p) k.Expeditionen.Stelle(f.Nr, p); }); return f!;
    }
    /// <summary>Antwortet mit dem Satz, dessen Kennung so heißt.</summary>
    public static void Antworte(Karrierewelt k, Karrierefrage q, string kennung) { int i = q.Antworten.ToList().FindIndex(a => a.Schluessel == "karriere_expeditionen." + kennung); if (i < 0) throw new PruefungFehlt(kennung + " steht nicht zur Wahl, nur " + string.Join(", ", q.Antworten.Select(a => a.Schluessel))); k.Fragen.Beantworte(q.Nr, i); }
    public static Karrierefrage Offen(Karrierewelt k, string art) => k.Offen("expeditionen/" + art) ?? throw new PruefungFehlt("keine Frage " + art);
    public static string Satz(Karrierewelt k, Karrierefrage q) { k.Kern.Texte.WaehleSprache("de"); return k.Kern.Texte.Hole(q.Text) + " [" + string.Join(" / ", q.Antworten.Select(a => k.Kern.Texte.Hole(a))) + "]"; }
    /// <summary>Läuft weiter und beantwortet alles mit dem Vorschlag der Figur, bis die Fahrt vorbei ist.</summary>
    public static List<string> BisHeim(Karrierewelt k, Fahrt f, Func<Karrierefrage, int?>? wahl = null)
    {
        var gesehen = new List<string>(); k.Kern.Texte.WaehleSprache("de"); for (int i = 0; i < 900 && f.Stand is not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt); i++) { var v = k.Weiter(1); foreach (var h in v.Halte) if (h.Text is { } t) gesehen.Add(k.Kern.Texte.Hole(t)); foreach (var q in k.Fragen.Offen.ToArray()) { gesehen.Add(q.Art); k.Fragen.Beantworte(q.Nr, wahl?.Invoke(q) ?? (q.Art.StartsWith("expeditionen/", StringComparison.Ordinal) ? q.Vorschlag : q.OhneAntwort)); } } return gesehen;
    }
}
