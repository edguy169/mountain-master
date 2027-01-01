using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere;

/// <summary>Zwei Spielstände für die Bilder der Seiten zu den Leuten (probe_wm_leute.py): einer mitten im Leben, einer nach dem Tod, mit erwachsenem Kind.</summary>
public static class Leuteseitenstand
{
    public static int Schreibe(string ordner, int leute, int jahre, long saat)
    {
        var k = Weltprobe.Neu(leute, saat, null, true); int ich = k.Spieler; var i = k.Bestand[ich].Kletterer; k.Geld.Bekomme(ich, 20_000, Einnahme.Sonstiges);
        int sie = k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != ich && p.Kletterer.Frau != i.Frau && k.Bestand.Alter(p.Nummer) is >= 20 and <= 32).Select(p => p.Nummer).First(); k.Allein(ich, sie);
        foreach (int w in k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != ich && p.Nummer != sie).OrderBy(p => k.Zeit.WohnenNah(ich, p.Nummer) ? 0 : 1).ThenBy(p => p.Nummer).Take(9).Select(p => p.Nummer)) { k.Beziehungen.LerntKennen(ich, w, Kennenlernort.Tour); k.Beziehungen.Aendere(ich, w, 20, 30); k.Beziehungen.Aendere(w, ich, 20, 30); }
        void Lauf(int tage) { for (var bis = k.Heute.AddDays(tage); k.Heute < bis && k.SpielerLebt;) { k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.Vorschlag); } }
        Lauf(60); k.Allein(ich, sie); k.Paar(ich, sie); Lauf(200); k.Kind(i.Frau ? ich : sie); Lauf(jahre * 365 - 260); if (!k.SpielerLebt) { Console.WriteLine("der Spieler ist tot, andere Saat nehmen"); return 1; }
        SpielstandDatei.Speichern(Path.Combine(ordner, "leben.json"), k.Kern.Speicherstand());
        // Das Kind ist groß, und dann stirbt er am Eiger
        var kinder = Innen.Feld<System.Collections.IList>(k.Ruhm, "_kinder"); for (int n = 0; n < kinder.Count; n++) { var x = kinder[n]!; kinder[n] = Activator.CreateInstance(x.GetType(), Innen.Feld<int>(x, "Nummer"), k.Heute.AddYears(-20).DayNumber, Innen.Feld<int>(x, "Wer")); }
        k.Leute.Stirbt(ich, Todesart.AmBerg, "OBJ_ALPS_BERNESE_ALPS_EIGER", Todesursache.Steinschlag); var zeilen = new List<(DateOnly?, TextRef)>(); string wer = k.Bestand[sie].Name;
        foreach (string s in k.Kern.Texte.Schluessel.Where(s => s.StartsWith("danach.", StringComparison.Ordinal)).Order(StringComparer.Ordinal).Take(7)) zeilen.Add((k.Heute.AddDays(zeilen.Count), TextRef.Von(s, ("wer", wer), ("zahl", 2), ("ort", "Eiger"), ("tag", "3 July"))));
        Innen.Rufe(k.Seiten, "MerkeNachspiel", (object)zeilen); SpielstandDatei.Speichern(Path.Combine(ordner, "tot.json"), k.Kern.Speicherstand()); Console.WriteLine($"{k.Bestand[ich].Name}, {k.Heute}, Kinder über 18: {k.Ruhm.Nachfolger.Count}"); return 0;
    }
}
