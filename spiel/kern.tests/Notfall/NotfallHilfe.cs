using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

internal static class NotfallHilfe
{
    private static readonly Lazy<Notfallregeln> N = new(() => new Notfallregeln(n => JahrTests.Daten[n], Umkehrtouren.E.Value, Umkehrtouren.L.Value.Krise));
    public static Notfallregeln Regeln => N.Value;
    /// <summary>Der Dienst dieser Gegend und dieses Jahres, wie im Spiel.</summary>
    public static Notfalldienst Dienst(Gelaende g, int jahr, List<Rettungseinsatz>? rechnungen = null, List<ToterAmBerg>? tote = null, string? region = null) =>
        new(Regeln, Regeln.Dienst(region ?? Regeln.Region(Notfallregeln.Kartennummer(g.Ordner)), jahr)) { Bezahlt = rechnungen is null ? null : rechnungen.Add, Bleibt = tote is null ? null : tote.Add };
}
