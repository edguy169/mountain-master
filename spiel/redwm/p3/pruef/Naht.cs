using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Tests.Karriere;
namespace Pruef;

// Eigene Tour auf der Karte: betreten, verschieden beenden, danach weiterleben und nachsehen.
public static class Naht
{
    sealed class Selbst : SeitenPlatzhalter { public override bool SpieltAmBerg => true; public override bool FragtSpieler => true; }
    public static void Lauf()
    {
        var funde = new SortedDictionary<string, (int, string)>(); var faelle = new SortedDictionary<string, int>(); var uhr = System.Diagnostics.Stopwatch.StartNew();
        void Fund(string w, string d) { var a = funde.GetValueOrDefault(w); funde[w] = (a.Item1 + 1, a.Item2 ?? d); }
        var altWahl = Bau.Wahl; Bau.Wahl = Themenwahl.Echt.Statt("seiten", () => new Selbst());
        string[] wege = { "gipfel", "umkehr", "partner_stirbt", "ich_sterbe", "speichern", "zweimal" };
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 12) && uhr.Elapsed.TotalMinutes < 8; saat++)
        {
            var weg = wege[saat % wege.Length];
            try
            {
                var k = Bau.Neu(saat, 150, "profi"); int ich = k.Spieler; k.Geld.Bekomme(ich, 20000, Einnahme.Sonstiges);
                k.BisZu(new DateOnly(1963, 7, 1));
                foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort);
                int mit = k.Bestand.Lebende.Select(p => p.Nummer).First(w => w != ich && k.Leute.KannKlettern(w) && k.Fahrten.Von(w).Count == 0);
                foreach (var alt in k.Fahrten.Von(ich).ToArray()) if (alt.Stand == Fahrtstand.Geplant) k.Fahrten.Heraus(alt, ich, Ausfallgrund.Abgesagt);
                var ziel = k.Regeln.Berge.Alle.First(b => b.Name.Contains("Eiger")).Id;
                var pl = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", ich, new[] { ich, mit }, k.Heute.AddDays(3), 14));
                if (pl.Fahrt is null) continue; var f = pl.Fahrt;
                for (int t = 0; t < 40 && f.Stand != Fahrtstand.AmBerg; t++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Weiter(1); }
                if (f.Stand != Fahrtstand.AmBerg || !k.Kern.KarriereBetrittBerg()) { faelle["nicht am Berg " + f.Stand] = faelle.GetValueOrDefault("nicht am Berg " + f.Stand) + 1; continue; }
                k.Kern.BeginneTour(f.Leute, 0, k.Heute); faelle[weg] = faelle.GetValueOrDefault(weg) + 1;
                var p = new Pruefer(k, saat); double konto0 = k.Geld.Konto(ich);
                if (weg == "partner_stirbt") typeof(Koerper).GetProperty("Ursache")!.SetValue(k.Kern.Koerper(mit), Todesursache.Lawine);
                if (weg == "ich_sterbe") typeof(Koerper).GetProperty("Ursache")!.SetValue(k.Kern.Koerper(ich), Todesursache.Lawine);
                var erg = weg == "gipfel" || weg == "zweimal" ? new Bergergebnis(new[] { ich, mit }, k.Heute) : new Bergergebnis(Array.Empty<int>(), null);
                if (weg == "speichern")
                {
                    var b = Bau.NachDemLaden(k, true); k.Kern.KarriereVomBerg(erg); b.Kern.KarriereVomBerg(erg); 
                    for (int t = 0; t < 100; t++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); foreach (var q in b.Fragen.Offen.ToArray()) b.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Weiter(1); b.Weiter(1); if (Weltprobe.Stand(k) != Weltprobe.Stand(b)) { Fund("nach Laden am Berg ungleich", $"saat {saat} Tag {t}"); break; } }
                    continue;
                }
                k.Kern.KarriereVomBerg(erg);
                if (weg == "zweimal") { var s = Weltprobe.Stand(k); try { k.Kern.KarriereVomBerg(erg); if (Weltprobe.Stand(k) != s) Fund("zweites Heimgeben aendert die Welt", $"saat {saat}"); } catch (InvalidOperationException) { } }
                if (weg == "partner_stirbt" && k.Bestand.Lebt(mit)) Fund("toter Partner lebt nach der Tour", $"saat {saat}");
                if (weg == "ich_sterbe") { if (k.SpielerLebt) Fund("ich lebe nach Tod am Berg", $"saat {saat}"); continue; }
                bool daheim = false;
                for (int t = 0; t < 400 && k.SpielerLebt; t++)
                {
                    foreach (var q in k.Fragen.Offen.ToArray()) { if (q.Von == mit && !k.Bestand.Lebt(mit)) Fund("Frage vom Toten nach der Tour: " + q.Art, $"saat {saat}"); k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
                    var vor = k.Heute; k.Weiter(1); if (k.Heute == vor) continue; p.Tag();
                    if (!daheim && k.Lage == Lebenslage.Zuhause) { daheim = true; }
                    if (t == 60) { if (!daheim) Fund("60 Tage nach der Tour nicht daheim: " + k.Lage, $"saat {saat}"); if (k.Fahrten.Finde(f.Nr) is { Stand: not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt) }) Fund("Fahrt nach 60 Tagen noch offen", $"saat {saat}"); if (k.Beziehungen.PartnerNummer(ich) == mit && !k.Bestand.Lebt(mit)) Fund("toter Partner", ""); }
                }
            }
            catch (Exception e) { Affe.Fehler("naht " + weg, e); }
        }
        Bau.Wahl = altWahl;
        Console.WriteLine("FAELLE " + string.Join(", ", faelle.Select(x => x.Key + "=" + x.Value)));
        foreach (var (w, (n, d)) in funde) Console.WriteLine($"{n,4}x {w} | {d}");
        Pruefer.Ausgabe();
        foreach (var (w, (n, d)) in Affe.Abstuerze) Console.WriteLine($"{n}x ABSTURZ {w}\n{d[..Math.Min(900, d.Length)]}");
    }
}
