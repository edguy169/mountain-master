using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Kern.Karriere.Ruhm;

/// <summary>Thema 7, Ruhm (WM6.1 bis WM6.5): Ansehen in der Szene, Ruhm in der Öffentlichkeit, Chronik, News, Karriereende und Vermarktung. Jeder Teil steht in einer eigenen Datei, hier ist, was sie zusammenhält.</summary>
public sealed partial class Ruhmthema : Thema, IRuhm
{
    public override string Kennung => "ruhm";
    public override int Version => 1;

    private Ruhmregeln R = null!;
    private readonly Kennungen _id = new();
    private Angaben<Name> _name = null!;

    protected override void Verbinde()
    {
        R = Ruhmregeln.Von(K.Regeln, K.Kern.Wertregeln);
        _name = NeueAngaben("name", (Name n) => n.Schreibe(), Name.Lies);
        VerbindePrivat(); VerbindeTouren(); VerbindeGeschichte(); VerbindeStellen(); VerbindeNews(); VerbindePost(); VerbindeKarriere(); VerbindeEhrung(); VerbindeRueckblick(); VerbindeVermarktung(); VerbindeEreignisse();
    }

    protected override void Kommt(Mensch p) => NameKommt(p);

    protected override void Schreibe(JsonObject teil) { teil["id"] = _id.Speichern(); SchreibeChronik(teil); }
    protected override void Lies(JsonObject teil) { _id.Laden(teil["id"]!.AsArray()); LiesChronik(teil); }

    private static double Rund(double x) => Math.Round(x, 2);
    private string Land(int wer) => K.Bestand[wer].Kletterer.Land;
}
