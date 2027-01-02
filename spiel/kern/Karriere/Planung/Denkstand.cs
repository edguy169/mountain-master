using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Planung;

/// <summary>Ein Ziel, an dem jemand arbeitet, und wie weit er damit ist (P216).</summary>
internal sealed class Vorsatzstand
{
    public required int Nr; public string Berg = "", Route = ""; public int Schritte, Seit, Gescheitert, Zahl = 1;
    /// <summary>Er will es auf seine eigene Art schaffen, weil ein anderer schneller war (P280): 1 neue Route, 2 im Winter.</summary>
    public int EigeneArt;
    public List<(string Was, int Tag)> Geschafft = new();
    public Vorsatz Vorsatz => new(Nr, Berg, Route);
}

/// <summary>Etwas in seinem Plan. Solange <see cref="Fahrt"/> 0 ist, weiß noch niemand davon.</summary>
internal sealed class Planstand
{
    public required long Nr; public Vorhabenart Art; public string Ziel = "", Route = ""; public int Ab, Tage, Fahrt, Verschoben, Kosten; public long Vormerkung;
    /// <summary>In welcher Art die Expedition gehen soll (P243), -1 ohne Festlegung.</summary>
    public int Stil = -1;
    /// <summary>Er versucht es ohne Genehmigung (P281).</summary>
    public bool Heimlich;
    public Entscheiden.Zielgewicht Gewicht => Art switch { Vorhabenart.Traum => Entscheiden.Zielgewicht.Traum, Vorhabenart.Projekt => Entscheiden.Zielgewicht.Gross, _ => Entscheiden.Zielgewicht.Normal };
}

/// <summary>Was in jemandes Kopf ist: was er schon geschafft hat, was er will und was er vorhat.</summary>
internal sealed class Denkstand
{
    /// <summary>Seine schwerste Tour (P127), sein höchster Punkt und was er schon einmal gemacht hat.</summary>
    public int Stufe, Hoch; public Erstmal Kennt;
    public Vorsatzstand? Traum; public List<Vorsatzstand> Kleine = new(); public List<Planstand> Plaene = new();
    public List<(string Ziel, string Route, int Gescheitert)> Merkliste = new();
    /// <summary>Neue Linien, die er sich vom Fuß der Wand in Ruhe angesehen hat (P221, P231).</summary>
    public List<string> Angesehen = new();
    /// <summary>Die Berge, auf denen er war, der letzte zuletzt.</summary>
    public List<string> Oben = new();
    /// <summary>Von hier fährt er gleich weiter (P226), leer sonst.</summary>
    public string Dort = "";
    public long Naechste; public bool Aufgegeben; public int GefragtAm;
    /// <summary>Wie viele Ziele er in Halbrente schon hinter sich hat (P290), und der Traum, den er zuletzt aufgegeben hat.</summary>
    public int Halb, Zuletzt;
    /// <summary>Er kann es nicht selbst leiten und sucht jemanden, der ihn dorthin mitnimmt (P241), leer sonst.</summary>
    public string Sucht = "";
    /// <summary>Wen er bei der nächsten Tour zuerst fragt, 0 für niemand Bestimmtes.</summary>
    public int Zuerst;

    // Kennungen von Bergen und Routen stehen im Spielstand nur einmal, hier nur ihre Nummer
    public JsonArray Schreibe(Func<string, int> nr)
    {
        JsonArray Vs(Vorsatzstand v) => new(v.Nr, nr(v.Berg), nr(v.Route), v.Schritte, v.Seit, v.Gescheitert, v.Zahl, v.EigeneArt, new JsonArray(v.Geschafft.SelectMany(g => new JsonNode?[] { nr(g.Was), g.Tag }).ToArray()));
        return new JsonArray(Stufe, Hoch, (int)Kennt, Traum is null ? null : Vs(Traum), new JsonArray(Kleine.Select(v => (JsonNode?)Vs(v)).ToArray()),
            new JsonArray(Plaene.Select(p => (JsonNode?)new JsonArray(p.Nr, (int)p.Art, nr(p.Ziel), nr(p.Route), p.Ab, p.Tage, p.Fahrt, p.Verschoben, p.Kosten, p.Vormerkung, p.Stil + (p.Heimlich ? 100 : 0))).ToArray()),
            new JsonArray(Merkliste.SelectMany(m => new JsonNode?[] { nr(m.Ziel), nr(m.Route), m.Gescheitert }).ToArray()), new JsonArray(Oben.Select(o => (JsonNode?)nr(o)).ToArray()), nr(Dort), Naechste, Aufgegeben ? 1 : 0, GefragtAm, Halb, Zuletzt, nr(Sucht), Zuerst, new JsonArray(Angesehen.Select(o => (JsonNode?)nr(o)).ToArray()));
    }

    public static Denkstand Lies(JsonArray a, IReadOnlyList<string> namen)
    {
        int I(JsonNode? n) => n!.GetValue<int>(); string N(JsonNode? n) => namen[I(n)];
        Vorsatzstand Vs(JsonArray v) => new() { Nr = I(v[0]), Berg = N(v[1]), Route = N(v[2]), Schritte = I(v[3]), Seit = I(v[4]), Gescheitert = I(v[5]), Zahl = I(v[6]), EigeneArt = I(v[7]), Geschafft = v[8]!.AsArray().Chunk(2).Select(g => (N(g[0]), I(g[1]))).ToList() };
        return new Denkstand
        {
            Stufe = I(a[0]), Hoch = I(a[1]), Kennt = (Erstmal)I(a[2]), Traum = a[3] is JsonArray t ? Vs(t) : null, Kleine = a[4]!.AsArray().Select(v => Vs(v!.AsArray())).ToList(),
            Plaene = a[5]!.AsArray().Select(p => new Planstand { Nr = p![0]!.GetValue<long>(), Art = (Vorhabenart)I(p[1]), Ziel = N(p[2]), Route = N(p[3]), Ab = I(p[4]), Tage = I(p[5]), Fahrt = I(p[6]), Verschoben = I(p[7]), Kosten = I(p[8]), Vormerkung = p[9]!.GetValue<long>(), Stil = p.AsArray().Count <= 10 ? -1 : I(p[10]) is var st && st >= 99 ? st - 100 : st, Heimlich = p.AsArray().Count > 10 && I(p[10]) >= 99 }).ToList(),
            Merkliste = a[6]!.AsArray().Chunk(3).Select(m => (N(m[0]), N(m[1]), I(m[2]))).ToList(), Oben = a[7]!.AsArray().Select(N).ToList(), Dort = N(a[8]), Naechste = a[9]!.GetValue<long>(), Aufgegeben = I(a[10]) == 1, GefragtAm = I(a[11]), Halb = I(a[12]), Zuletzt = I(a[13]), Sucht = N(a[14]), Zuerst = a.Count > 15 ? I(a[15]) : 0, Angesehen = a.Count > 16 ? a[16]!.AsArray().Select(N).ToList() : new(),
        };
    }
}
