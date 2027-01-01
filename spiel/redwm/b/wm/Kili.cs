using System;
using System.Collections.Generic;
using MountainMaster.Kern.Karriere;

// Sonderregeln aus daten/genehmigungen.json (einzelne Berge): greift die Regel, wird Preis verlangt, braucht man einen Fuehrer?
static class Kili
{
    public static void Zeige(int leute, int saat, int jahr)
    {
        var (k, x) = Gleich.Welt(Art.Spieler, leute, saat);
        foreach (var ziel in new[] { "OBJ_EAST_AFRICA_KILIMANJARO_MASSIF_KILIMANJARO", "OBJ_ANDES_PRINCIPAL_CORDILLERA_ACONCAGUA",
            "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_IMJA_TSE", "NEBEN_137_1_LANGSHISA_RI_6301", "OBJ_HIMALAYA_LANGTANG_HIMAL_YALA_PEAK" })
        {
            var g = k.Expeditionen.Genehmigung(ziel, new DateOnly(jahr, 10, 1), 2);
            Console.WriteLine($"{jahr}, 2 Leute, {k.Regeln.Berge[ziel].Name}: {g.Stand}, Preis {g.Preis} M, Vorlauf {g.VorlaufMonate}, Land '{g.Land}'");
        }
        if (jahr < 1991) return;
        Gleich.Bis(k, new DateOnly(1992, 3, 1), new Dictionary<string, int>());
        var kili = "OBJ_EAST_AFRICA_KILIMANJARO_MASSIF_KILIMANJARO";
        if (!k.SpielerLebt) { Console.WriteLine("Figur tot"); return; }
        var routen = k.Planung.Routen(x, kili);
        var ab = k.Heute.AddDays(60);
        var fahrt = k.Planung.Plane(x, new Tourvorschlag(Vorhabenart.Tour, kili, routen.Count > 0 ? routen[0] : "", ab, 10, 0, Array.Empty<int>()));
        Console.WriteLine($"{k.Heute}: Routen {routen.Count}; " + (fahrt is null ? "Plane: keine Fahrt" : $"Plane: Fahrt {fahrt.Nr} ab {fahrt.Abreise}, Leute {fahrt.Leute.Count}, Stand {fahrt.Stand}, darf los {k.Expeditionen.DarfLos(fahrt.Nr)}"));
    }
}
