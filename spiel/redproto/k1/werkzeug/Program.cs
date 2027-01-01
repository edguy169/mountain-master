// Nachstellen zum Bericht BERICHT_REDPROTO_K1. Aufruf: dotnet run -c Release -- <was>
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;
using Red5F;

Console.OutputEncoding = System.Text.Encoding.UTF8;
switch (args.Length > 0 ? args[0] : "")
{
    case "wochenplan": Wochenplan(); break;
    case "kalifornien": Kalifornien(); break;
    case "pauschal": Pauschal(); break;
}

// Zweimal dieselbe Kindheit bis zum Wochenplan. Einmal alles auf Fels, einmal alles auf Eis, dann weiter bis 14.
static void Wochenplan()
{
    foreach (string art in new[] { "fels", "eis", "kraft" })
    {
        using var l = new KindheitLauf(1, true);
        l.Spiele("Bayern", touren: false, bis: "wochenplan");
        var k = l.Kern.Kindheit;
        Console.WriteLine($"{art}: Alter {k.Alter}, vorher Fels {k.Koennen(Faehigkeit.Fels):F2} Eis {k.Koennen(Faehigkeit.Eis):F2} Kraft {k.Koennen(Faehigkeit.Kraft):F2}");
        for (int i = 0; i < 31; i++) l.Klick("zeile_aendern", ("zeile", art), ("richtung", 1));
        Console.WriteLine($"  Plan Fels/Eis/Ausdauer/Kraft: {string.Join("/", k.Training)}");
        l.Klick("antwort", ("nr", 0));
        Console.WriteLine($"  nach dem Knopf: Alter {k.Alter}, Fels {k.Koennen(Faehigkeit.Fels):F2} Eis {k.Koennen(Faehigkeit.Eis):F2} Kraft {k.Koennen(Faehigkeit.Kraft):F2}, Plan {string.Join("/", k.Training)}");
    }
}

// Kalifornien mit 13: welche Knöpfe die Lehrtour wirklich anbietet.
static void Kalifornien()
{
    using var l = new KindheitLauf(1, true);
    l.Spiele("Kalifornien", bis: "eis");
    Console.WriteLine("Seite davor: " + string.Join(" | ", l.Werte["text"]!.AsArray().Select(x => x!.GetValue<string>())));
    var k = l.Kern.Kindheit;
    l.Klick("antwort", ("nr", 0));
    var t = k.Lehrtour;
    Console.WriteLine(t is null ? "keine Lehrtour" : "Lektionen: " + string.Join(", ", t.Plan.Lektionen.Select(x => x.Id)));
}

// Ab 15: immer "An jedem freien Tag", "Das Schwerste", "Allein", ohne eine Tour zu spielen.
static void Pauschal()
{
    int tot = 0, n = 0;
    for (int saat = 1; saat <= 12; saat++)
    {
        using var l = new KindheitLauf(saat, true);
        l.Spiele("Bayern", touren: false, bis: "wie_oft_15");
        var k = l.Kern.Kindheit; if (k?.Jetzt is null) continue; n++;
        var gelesen = new List<string>();
        for (int i = 0; i < 40 && k.Stand == Kindheitsstand.Laeuft && k.Jetzt is not null; i++)
        {
            string id = k.Jetzt.Kennung;
            int wahl = id.StartsWith("wie_oft") || id.StartsWith("wie_schwer") ? 2 : id.StartsWith("mit_wem") ? 1 : id.StartsWith("beruf") ? 0 : 1;
            var texte = l.Werte["text"]!.AsArray().Select(x => x!.GetValue<string>()).ToList();
            if (id.StartsWith("wie_") || id.StartsWith("mit_")) gelesen.AddRange(texte);
            l.Klick("antwort", ("nr", l.Werte["tour"]!.GetValue<bool>() ? 1 : wahl));
        }
        if (k.Stand == Kindheitsstand.Gestorben)
        {
            tot++;
            if (tot == 1) { Console.WriteLine("Gefragt wurde: " + string.Join(" | ", gelesen.Distinct())); Console.WriteLine("Todesseite: " + l.Werte["art"] + " | " + string.Join(" | ", l.Werte["text"]!.AsArray().Select(x => x!.GetValue<string>()))); }
        }
    }
    Console.WriteLine($"{tot} von {n} Kindern starben vor 18");
}
