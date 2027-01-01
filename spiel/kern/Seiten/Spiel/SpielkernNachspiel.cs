namespace MountainMaster.Kern;

// Die Sätze zu „What happened after“, für die einzelne Tour und für die Karriere
public sealed partial class Spielkern
{
    /// <summary>Rechnet zu Ende, was <see cref="Danach"/> beschreibt, und gibt je Zeile den Tag und den Satz.</summary>
    public IReadOnlyList<(DateOnly? Tag, TextRef Text)> Nachspieltexte(int wer) => Danach(wer).Select(z =>
    {
        string ort = z.Feld >= 0 && Gelaende is not null && Szenen is { } s ? s.Erzaehler.Ortsname(-1 - z.Feld) : "", schluessel = z.Schluessel == "danach.vermisst_bleibt" && ort.Length > 0 && z.Damals is not null ? "danach.vermisst_zuletzt" : z.Schluessel;
        return (z.Tag, TextRef.Von(schluessel, ("wer", z.Wer != 0 && Kartei.Finde(z.Wer) is { } k ? k.Name : Texte.Hole("danach.jemand")), ("zahl", z.Zahl), ("ort", ort), ("tag", z.Damals is { } d ? Formate.TagMonat(d) : "")));
    }).ToArray();
}
