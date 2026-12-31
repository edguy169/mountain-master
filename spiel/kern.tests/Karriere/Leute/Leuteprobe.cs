using System.Globalization;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Die Probe am Ende von Thema 2: fünfzig Jahre ohne Spieler (leute --jahre 50 --leute 843 --saat 1). Zeigt nur an, dreht an nichts.</summary>
public static class Leuteprobe
{
    public static void Lauf(int jahre, int leute, long saat, TextWriter aus)
    {
        var k = Weltprobe.Neu(leute, saat); int neu = 0, fahrten = 0, gipfel = 0; var tote = new SortedDictionary<string, int>(StringComparer.Ordinal);
        k.Verteiler.Hoere<Gestorben>("pruefung", m => { string was = m.Art == Todesart.Krankheit && m.Ziel.Length > 0 ? "Schlaganfall am Berg" : m.Art.ToString(); tote[was] = tote.GetValueOrDefault(was) + 1; });
        k.Verteiler.Hoere<FahrtBeginnt>("pruefung", _ => fahrten++); k.Verteiler.Hoere<Gipfel>("pruefung", _ => gipfel++);
        int vorher = k.Bestand.Alle.Count();
        Zeige("Anfang 1963");
        for (int bis = 1970; bis <= 1963 + jahre; bis += 10) { Weltprobe.Laufe(k, new DateOnly(bis, 1, 1)); Zeige("bis Ende " + (bis - 1)); }
        void Zeige(string wann)
        {
            int zahl = k.Bestand.Alle.Count(); neu = zahl - vorher; vorher = zahl;
            var l = k.Bestand.Lebende.ToArray(); var kl = l.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer).ToArray(); var alter = l.Select(p => k.Bestand.Alter(p.Nummer)).Order().ToArray(); var a2 = kl.Select(p => k.Bestand.Alter(p.Nummer)).Order().ToArray();
            string Beste(Faehigkeit f) => string.Join(" ", kl.Select(p => k.Leute.Koennen(p.Nummer, f)).OrderDescending().Take(10).Select(x => x.ToString("0.#", CultureInfo.InvariantCulture)));
            int summe = tote.Values.Sum();
            aus.WriteLine($"{wann}: leben {l.Length}, klettern {kl.Length}, Alter Mitte {alter[alter.Length / 2]}, Kletterer {a2[a2.Length / 2]}, über 60 {alter.Count(x => x > 60)}, über 80 {alter.Count(x => x > 80)}, neu {neu}, tot {summe} ({string.Join(", ", tote.Select(t => t.Key + " " + t.Value))}), Fahrten {fahrten}, Gipfel {gipfel}, Frauen {l.Count(p => p.Kletterer.Frau) * 100.0 / l.Length:0} %");
            foreach (var f in new[] { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Hoehe }) aus.WriteLine($"   beste zehn {f}: {Beste(f)}   ab 8: {kl.Count(p => p.Kletterer[f] >= 8)}, ab 9: {kl.Count(p => p.Kletterer[f] >= 9)}");
            tote.Clear(); fahrten = gipfel = 0;
        }
    }
}
