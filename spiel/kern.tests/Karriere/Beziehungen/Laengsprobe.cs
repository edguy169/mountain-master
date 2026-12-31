using System.Globalization;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Beziehungen;

/// <summary>Die Probe am Ende von Thema 3: fünfzig Jahre ohne Spieler (beziehungen --jahre 50 --leute 843 --saat 1). Zeigt nur an, dreht an nichts.</summary>
public static class Laengsprobe
{
    public static void Lauf(int jahre, int leute, long saat, TextWriter aus)
    {
        var k = Weltprobe.Neu(leute, saat); var z = new SortedDictionary<string, int>(StringComparer.Ordinal); void Plus(string was) => z[was] = z.GetValueOrDefault(was) + 1; var v = k.Verteiler; var b = k.Beziehungen;
        v.Hoere<Geheiratet>("pruefung", _ => Plus("Hochzeiten")); v.Hoere<KindGeboren>("pruefung", m => { if (!m.Zweiter) Plus("Kinder"); }); v.Hoere<Getrennt>("pruefung", _ => Plus("Trennungen")); v.Hoere<Zusammengekommen>("pruefung", m => { if (m.Partner > m.Wer) Plus("Kletterpaare"); });
        v.Hoere<MentorGefunden>("pruefung", _ => Plus("Mentoren")); v.Hoere<MentorZuEnde>("pruefung", _ => Plus("Mentor zu Ende")); v.Hoere<RivaleGeworden>("pruefung", _ => Plus("Rivalen neu")); v.Hoere<Zerstritten>("pruefung", _ => Plus("Zerstritten")); v.Hoere<AbspracheGebrochen>("pruefung", _ => Plus("Wort gebrochen")); v.Hoere<TrickAufgeflogen>("pruefung", _ => Plus("Trick heraus")); v.Hoere<Kennengelernt>("pruefung", m => Plus("Kennengelernt " + m.Wo));
        string N(double x) => x.ToString("0.0", CultureInfo.InvariantCulture);
        Zeige("Anfang 1963");
        for (int bis = 1973; bis <= 1963 + jahre; bis += 10) { double s = Weltprobe.Laufe(k, new DateOnly(bis, 1, 1)); Zeige($"bis Ende {bis - 1} ({N(s)} s)"); }
        void Zeige(string wann)
        {
            var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && k.Leute.Rolle(p.Nummer) == Leuterolle.Kletterer && k.Bestand.Alter(p.Nummer) >= 18).Select(p => p.Nummer).ToArray(); double M(Func<int, double> f) => l.Length == 0 ? 0 : l.Average(f); double A(Func<int, bool> f) => 100 * M(w => f(w) ? 1 : 0);
            aus.WriteLine($"{wann}: {l.Length} Kletterer, kennt {N(M(w => b.Bekannte(w).Count))}, Freunde {N(M(w => b.Freunde(w).Count))}, enge {N(M(w => b.Freunde(w, Freundschaft.EngerFreund).Count))}, beste {N(M(w => b.Freunde(w, Freundschaft.BesterFreund).Count))}, feste Seilpartner {N(M(w => b.Bekannte(w).Count(x => b.WieStehen(w, x).FesterSeilpartner)))}, Rivalen {N(M(w => b.Rivalen(w).Count))}, ohne Freund {N(A(w => b.Freunde(w).Count == 0))} %");
            aus.WriteLine($"   verheiratet {N(A(w => b.Stand(w) == Familienstand.Verheiratet))} %, zusammen {N(A(w => b.Stand(w) == Familienstand.Zusammen))} %, allein {N(A(w => b.Stand(w) == Familienstand.Allein))} %, getrennt {N(A(w => b.Stand(w) == Familienstand.Getrennt))} %, mit Kindern {N(A(w => b.KinderVon(w).Count > 0))} %, mit Kletterer zusammen {N(A(w => b.PartnerNummer(w) != 0))} %, hat Mentor {N(A(w => b.Mentor(w) is not null))} %, Ruf " + string.Join(" ", Enum.GetValues<Partnerruf>().Select(r => r + " " + N(A(w => b.Ruf(w) == r)))));
            aus.WriteLine("   " + string.Join(", ", z.Select(x => x.Key + " " + x.Value)) + $", Spielstand {k.Speichern()["themen"]!["beziehungen"]!.ToJsonString().Length / 1000} von {k.Speichern().ToJsonString().Length / 1000} Tausend Zeichen"); z.Clear(); aus.Flush();
        }
    }
}
