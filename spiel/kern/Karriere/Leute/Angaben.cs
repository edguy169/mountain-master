using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was das Thema Leute sich zu jemandem merkt, das sich selten ändert.</summary>
internal sealed class Person
{
    public Leuterolle Rolle;
    public string Stelle = "", Beruf = "";
    public Karrierestand Stand;
    /// <summary>Fester Partner und kletternder Elternteil, 0 ohne.</summary>
    public int Partner, Eltern;
    /// <summary>Klettern beide Eltern, der andere.</summary>
    public int Eltern2;
    /// <summary>Tag, seit dem er an seinem Ort wohnt, 0 heißt seit immer.</summary>
    public int WohntSeit;
    /// <summary>Tag, an dem ein Leiter sie zuletzt nicht mitnehmen wollte, 0 nie (P274).</summary>
    public int Abgelehnt;
    /// <summary>Bis zu diesem Tag ist sein Alltag schon gerechnet (P145).</summary>
    public int Gerechnet;
    /// <summary>Tage auf Fahrten, die von den Bergtagen im Alltag noch abgehen.</summary>
    public int Unterwegs;
    /// <summary>Tage und Abende, die er für Bücher und Vorträge gebraucht hat, die schon fertig sind, und wie viel davon im Alltag schon abgezogen ist (Anfrage 51).</summary>
    public double Geschrieben, Abgezogen;

    public JsonNode Schreibe()
    {
        var a = new JsonArray(Gerechnet, Unterwegs, Partner);
        if (Rolle != 0 || Stelle.Length > 0 || Beruf.Length > 0 || Stand != 0 || Eltern != 0 || WohntSeit != 0 || Abgelehnt != 0 || Eltern2 != 0 || Geschrieben != 0 || Abgezogen != 0) { a.Add((int)Rolle); a.Add(Stelle); a.Add(Beruf); a.Add((int)Stand); a.Add(Eltern); a.Add(WohntSeit); a.Add(Abgelehnt); if (Eltern2 != 0 || Geschrieben != 0 || Abgezogen != 0) a.Add(Eltern2); if (Geschrieben != 0 || Abgezogen != 0) { a.Add((JsonNode)Geschrieben); a.Add((JsonNode)Abgezogen); } }
        return a;
    }
    public static Person Lies(JsonNode n)
    {
        var a = n.AsArray(); int Z(int i) => a[i]!.GetValue<int>();
        var p = new Person { Gerechnet = Z(0), Unterwegs = Z(1), Partner = Z(2) };
        if (a.Count > 3) { p.Rolle = (Leuterolle)Z(3); p.Stelle = a[4]!.GetValue<string>(); p.Beruf = a[5]!.GetValue<string>(); p.Stand = (Karrierestand)Z(6); p.Eltern = Z(7); p.WohntSeit = Z(8); p.Abgelehnt = Z(9); if (a.Count > 10) p.Eltern2 = Z(10); if (a.Count > 12) (p.Geschrieben, p.Abgezogen) = (a[11]!.GetValue<double>(), a[12]!.GetValue<double>()); }
        return p;
    }
}

/// <summary>Wie weit jemand in jeder Fähigkeit schon zum nächsten Wert ist, und seine Form.</summary>
internal sealed class Lernstand
{
    /// <summary>0 bis unter 1, der Anteil zum nächsten ganzen Wert. Der Wert selbst steht am Kletterer.</summary>
    public readonly double[] Rest = new double[Begriffe.AnzahlFaehigkeiten];
    public readonly Form[] Form = new Form[4];

    public JsonNode Schreibe()
    {
        var r = new JsonArray(); foreach (double x in Rest) r.Add((JsonNode)x);
        var f = new JsonArray(); foreach (var x in Form) { f.Add((JsonNode)x.Fehlt); f.Add((JsonNode)x.Am); f.Add((JsonNode)x.Haelt); }
        return new JsonArray(r, f);
    }
    public static Lernstand Lies(JsonNode n)
    {
        var l = new Lernstand(); var r = n[0]!.AsArray(); var f = n[1]!.AsArray();
        for (int i = 0; i < l.Rest.Length; i++) l.Rest[i] = r[i]!.GetValue<double>();
        for (int i = 0; i < l.Form.Length; i++) l.Form[i] = new Form(f[i * 3]!.GetValue<double>(), f[i * 3 + 1]!.GetValue<int>(), f[i * 3 + 2]!.GetValue<int>());
        return l;
    }
}

/// <summary>Die Form in einer der vier Fähigkeiten, die einrosten (P62).</summary>
/// <param name="Fehlt">So viele Punkte fehlten am Tag <paramref name="Am"/>.</param>
/// <param name="Haelt">Bis zu diesem Tag tut er genug dafür, so lange kommt sie zurück. Danach rostet er ein.</param>
internal readonly record struct Form(double Fehlt, int Am, int Haelt)
{
    public const int Immer = int.MaxValue;
}

/// <summary>Eine Verletzung oder Krankheit, die zuhause heilt.</summary>
/// <param name="Rest">So viel von ihr war am ersten Tag noch da, 1 heißt alles.</param>
internal sealed record Heilung(Zustandsart Art, Stufe Stufe, int Ab, int Tage, double Rest)
{
    public int Bis => Ab + Tage;
    /// <summary>Er hat sich daheim auskuriert statt im Krankenhaus (P121).</summary>
    public bool OhneKrankenhaus { get; init; }
    public double Noch(int tag) => tag >= Bis ? 0 : Rest * (Bis - Math.Max(tag, Ab)) / Math.Max(1, Tage);
}

/// <summary>Alles, was an jemandem nicht gesund ist. Wer nichts hat, hat keinen Eintrag.</summary>
internal sealed class Gesundheit
{
    /// <summary>Bis zu diesem Tag fällt er aus, 0 gar nicht.</summary>
    public int KrankBis;
    public readonly List<Heilung> Leiden = new();
    public readonly List<Dauerschaden> Dauer = new();
    public bool Schlaganfall, Infarkt, Herzschaden;
    /// <summary>Verfassung und Trauer an dem Tag, der dabeisteht (P54).</summary>
    public double Kopf = 100, Trauer; public int KopfAm, TrauerAm;
    /// <summary>So voll konnte die Energie an dem Tag noch werden (P60).</summary>
    public double Zehrt = 100; public int ZehrtAm;
    /// <summary>Die Fahrt, die beim Losfahren sein großes Projekt war. Nach einem Erfolg ist das Ziel bei der Heimkehr schon gestrichen.</summary>
    public int Projekt;

    public bool Leer(int heute) => KrankBis < heute && Leiden.Count == 0 && Dauer.Count == 0 && !Schlaganfall && !Infarkt && !Herzschaden && Kopf >= 100 && Trauer <= 0 && Zehrt >= 100;

    public JsonNode Schreibe() => new JsonObject
    {
        ["bis"] = KrankBis, ["leiden"] = new JsonArray(Leiden.Select(l => (JsonNode?)(l.OhneKrankenhaus ? new JsonArray((int)l.Art, (int)l.Stufe, l.Ab, l.Tage, l.Rest, 1) : new JsonArray((int)l.Art, (int)l.Stufe, l.Ab, l.Tage, l.Rest))).ToArray()),
        ["dauer"] = new JsonArray(Dauer.Select(d => (JsonNode?)new JsonArray((int)d.Art, (int)d.Stufe)).ToArray()),
        ["herz"] = (Schlaganfall ? 1 : 0) + (Infarkt ? 2 : 0) + (Herzschaden ? 4 : 0), ["kopf"] = Zehrt >= 100 ? new JsonArray(Kopf, KopfAm, Trauer, TrauerAm) : new JsonArray(Kopf, KopfAm, Trauer, TrauerAm, Zehrt, ZehrtAm), ["projekt"] = Projekt,
    };
    public static Gesundheit Lies(JsonNode n)
    {
        var g = new Gesundheit { KrankBis = n["bis"]!.GetValue<int>() }; int h = n["herz"]!.GetValue<int>(); (g.Schlaganfall, g.Infarkt, g.Herzschaden) = ((h & 1) != 0, (h & 2) != 0, (h & 4) != 0);
        foreach (var l in n["leiden"]!.AsArray()) g.Leiden.Add(new((Zustandsart)l![0]!.GetValue<int>(), (Stufe)l[1]!.GetValue<int>(), l[2]!.GetValue<int>(), l[3]!.GetValue<int>(), l[4]!.GetValue<double>()) { OhneKrankenhaus = l.AsArray().Count > 5 });
        foreach (var d in n["dauer"]!.AsArray()) g.Dauer.Add(new((Zustandsart)d![0]!.GetValue<int>(), (Stufe)d[1]!.GetValue<int>()));
        var k = n["kopf"]!; (g.Kopf, g.KopfAm, g.Trauer, g.TrauerAm) = (k[0]!.GetValue<double>(), k[1]!.GetValue<int>(), k[2]!.GetValue<double>(), k[3]!.GetValue<int>());
        if (k.AsArray().Count > 4) (g.Zehrt, g.ZehrtAm) = (k[4]!.GetValue<double>(), k[5]!.GetValue<int>());
        g.Projekt = n["projekt"]?.GetValue<int>() ?? 0;
        return g;
    }
}
