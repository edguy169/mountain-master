using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 7. Ansehen von 1963 aus daten/startansehen_1963.json (P212), jeder Gipfel gibt Punkte nach seiner Höhe. In der Chronik stehen nur Erstbesteigungen.</summary>
public class RuhmPlatzhalter : Thema, IRuhm
{
    public override string Kennung => "ruhm";

    private sealed class Name { public double Ansehen, Ruhm, Lebenswerk; public int Jahr; }
    private Angaben<Name> _name = null!;
    private readonly List<Chronikeintrag> _chronik = new();
    private readonly HashSet<string> _oben = new(StringComparer.Ordinal);
    private readonly HashSet<string> _frei1962 = new(StringComparer.Ordinal);
    private readonly Dictionary<string, System.Text.Json.JsonElement> _start = new(StringComparer.Ordinal);

    /// <summary>So viel bleibt hier vom Ansehen nach einem Jahr. Der echte Rückgang gehört zu WM6.1.</summary>
    private const double BleibtImJahr = .95;

    protected override void Verbinde()
    {
        _name = NeueAngaben("name", (Name n) => new JsonArray(Math.Round(n.Ansehen, 2), Math.Round(n.Ruhm, 2), Math.Round(n.Lebenswerk, 2), n.Jahr),
            n => new Name { Ansehen = n[0]!.GetValue<double>(), Ruhm = n[1]!.GetValue<double>(), Lebenswerk = n[2]!.GetValue<double>(), Jahr = n[3]!.GetValue<int>() });
        foreach (var p in K.Regeln.Daten["startansehen_1963"].GetProperty("leute").EnumerateArray()) _start[p.GetProperty("name").GetString()!] = p;
        foreach (var p in K.Regeln.Daten["erstbesteigungen"].GetProperty("ziele").EnumerateArray()) if (p.GetProperty("frei_ende_1962").ValueKind == System.Text.Json.JsonValueKind.True) _frei1962.Add(p.GetProperty("ziel").GetString()!);
        Auf<Gipfel>(m =>
        {
            var b = K.Regeln.Berge[m.Fahrt.Ziel];
            bool erste = !SchonGeschafft(b.Id);
            double wert = (b.Hoehe >= 8000 ? 400 : b.Hoehe >= 6500 ? 100 : 10) * (erste ? 5 : 1);
            foreach (int w in m.Oben)
            {
                if (!K.Bestand.Lebt(w)) continue;
                var n = _name[w];
                (n.Ansehen, n.Ruhm, n.Jahr) = (Math.Round(Ansehen(w) + wert, 2), Math.Round(Ruhm(w) + wert / 10, 2), K.Heute.Year);
                n.Lebenswerk += wert;
            }
            if (!erste) return;
            var e = new Chronikeintrag(m.Ergebnis.Gipfeltag ?? K.Heute, Chronikart.Erstbesteigung, b.Id, m.Ergebnis.Route, m.Oben.Order().ToArray());
            _chronik.Add(e);
            _oben.Add(b.Id);
            Melde(new RekordGeschafft(e));
        });
    }

    protected override void Kommt(Mensch p)
    {
        var n = new Name { Jahr = K.Heute.Year };
        if (_start.TryGetValue(p.Name, out var s)) (n.Ansehen, n.Ruhm, n.Lebenswerk) = (s.GetProperty("ansehen").GetDouble(), s.GetProperty("ruhm").GetDouble(), s.GetProperty("lebenswerk").GetDouble());
        _name[p.Nummer] = n;
    }

    protected override void Schreibe(JsonObject teil) =>
        teil["chronik"] = new JsonArray(_chronik.Select(e => (JsonNode?)new JsonArray(e.Tag.DayNumber, (int)e.Art, e.Ziel, e.Route, new JsonArray(e.Wer.Select(w => (JsonNode?)w).ToArray()), e.Name)).ToArray());

    protected override void Lies(JsonObject teil)
    {
        foreach (var n in teil["chronik"]!.AsArray())
            _chronik.Add(new Chronikeintrag(DateOnly.FromDayNumber(n![0]!.GetValue<int>()), (Chronikart)n[1]!.GetValue<int>(), n[2]!.GetValue<string>(), n[3]!.GetValue<string>(), n[4]!.AsArray().Select(w => w!.GetValue<int>()).ToArray(), n[5]!.GetValue<string>()));
        foreach (var e in _chronik) _oben.Add(e.Ziel);
    }

    private double Heute(double wert, int seit) => wert * Math.Pow(BleibtImJahr, K.Heute.Year - seit);
    public virtual double Ansehen(int wer) => Heute(_name[wer].Ansehen, _name[wer].Jahr);
    public virtual double Ruhm(int wer) => Heute(_name[wer].Ruhm, _name[wer].Jahr);
    public virtual double Lebenswerk(int wer) => _name[wer].Lebenswerk;
    public virtual Karrierestand Stand(int wer) => K.Bestand[wer].Art is Personenart.Organisator or Personenart.Gast or Personenart.Legende ? Karrierestand.Halbrente : K.Bestand.Alter(wer) > 70 ? Karrierestand.Rente : Karrierestand.Aktiv;
    /// <summary>Wer Ende 1962 noch unbestiegen war, steht in daten/erstbesteigungen.json. Nach Routen wird hier nicht unterschieden.</summary>
    public virtual bool SchonGeschafft(string ziel, string route = "") => _oben.Contains(ziel) || !_frei1962.Contains(ziel);
    public virtual IReadOnlyList<Chronikeintrag> ChronikAm(string ziel) => _chronik.Where(e => e.Ziel == ziel).ToArray();
    public virtual IReadOnlyList<Chronikeintrag> ChronikVon(int wer) => _chronik.Where(e => e.Wer.Contains(wer)).ToArray();
    public virtual int ChronikAnzahl => _chronik.Count;
}
