namespace MountainMaster.Kern.Leiten;

// Was in den Lagern liegt, verdirbt und verweht nach denselben Regeln wie überall am Berg (P118, FIX-15 F9).
// Das Basislager ist bewirtschaftet und bleibt, wie es ist. Flaschen wehen nicht davon, und was sie in einer Expedition verlieren, ist ein Hundertstel, das wird nicht gerechnet
public sealed partial class Expedition
{
    /// <summary>Jeden Abend, für die Lager über dem Basislager und was abseits liegt.</summary>
    private void VorraeteDraussen()
    {
        for (int i = 1; i <= Letztes; i++) Draussen(Lager[i], i, Da.Any(x => x.Wo == i));
        foreach (var l in Abseits) Draussen(l, -1, false);
    }
    private void Draussen(Expeditionslager l, int nr, bool bewohnt)
    {
        double rk = P.Lager.Regeln.RationKg;
        if (l.Rationen + l.Depot.Rationen <= 1e-9) l.EssenSeit = 0;
        else if (l.EssenSeit == 0) l.EssenSeit = Heute.DayNumber;
        else if (Heute.DayNumber - l.EssenSeit >= Berg.EssenHaelt(l.Hoehe))
        {
            double kg = (l.Rationen + l.Depot.Rationen) * rk; l.Rationen = 0; l.Depot = (l.Depot.MaterialKg, 0, l.Depot.Flaschen); l.EssenSeit = 0;
            if (nr > 0 && kg >= 1) Melde("berg.essen_verdorben", 20, nr, werte: new[] { Ort(nr) }).Mit(("kilo", kg));
        }
        // Unter einem heilen Zelt weht nichts davon. Was unterwegs liegen blieb, hat keins
        double teil = Berg.Verweht(l.Feld, Heute); if (teil > 0)
        {
            bool zelt = l.Steht && (Berg.Zelte(l.Feld, Heute) is not { } z || z.Brauchbar > 0); var d = l.Depot;
            double m = zelt ? 0 : l.MaterialKg * teil, r = zelt ? 0 : l.Rationen * teil;
            l.MaterialKg -= m; l.Rationen -= r; l.Depot = (d.MaterialKg * (1 - teil), d.Rationen * (1 - teil), d.Flaschen);
            l.Verweht += m + d.MaterialKg * teil + (r + d.Rationen * teil) * rk;
        }
        // Dass etwas fehlt, sieht man erst, wenn jemand dort ist
        if (bewohnt && l.Verweht >= 1) { Melde("berg.vorrat_verweht", 20, nr, werte: new[] { Ort(nr) }).Mit(("kilo", l.Verweht)); l.Verweht = 0; }
    }
}
