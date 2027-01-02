using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Die zwanzig großen Fahrten, die am 1. Januar 1963 schon unterwegs oder fertig geplant waren (P230). Wie sie ausgehen, ist offen.</summary>
public sealed partial class Leutethema
{
    private readonly SortedDictionary<int, Startexpedition> _startfahrten = new();
    public Startexpedition? Startexpedition(int fahrtNr) => _startfahrten.GetValueOrDefault(fahrtNr);

    private void SchreibeFahrten(JsonObject teil)
    {
        if (_startfahrten.Count > 0) teil["startfahrten"] = new JsonArray(_startfahrten.Values.Select(s => (JsonNode?)new JsonArray(s.FahrtNr, s.Team, s.Stand, s.Hochtraeger, s.Fortschritt, s.Nummer)).ToArray());
    }
    private void LiesFahrten(JsonObject teil)
    {
        foreach (var n in teil["startfahrten"]?.AsArray() ?? new JsonArray()) _startfahrten[n![0]!.GetValue<int>()] = new(n[0]!.GetValue<int>(), n[1]!.GetValue<string>(), n[2]!.GetValue<string>(), n[3]!.GetValue<int>(), n[4]!.GetValue<string>(), n[5]!.GetValue<int>());
    }

    private void PlaneStartexpeditionen()
    {
        int nr = 0;
        var gleich = new Dictionary<string, List<string>>(StringComparer.Ordinal) { ["Sowjetunion"] = new() { "RUSSIAN", "KAZAKH", "GEORGIAN", "KYRGYZ" } };
        string[] Land(string team) => team.Split(" und ").SelectMany(t => gleich.TryGetValue(t, out var l) ? l : R.Laender.Where(x => K.Regeln.LandDeutsch(x) == t)).ToArray();
        var alle = K.Bestand.Lebende.Where(p => p.Nummer != K.Spieler).ToArray();
        var nach = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var p in alle) nach.TryAdd(p.Name, p.Nummer);
        // Die genannten Leute aller Fahrten stehen fest, die holt sich niemand anderes ins Team
        var fahrten = K.Regeln.Daten["expeditionen_zum_start"].GetProperty("expeditionen").EnumerateArray().ToArray();
        var vergeben = fahrten.SelectMany(e => e.GetProperty("figuren").EnumerateArray()).Select(x => nach.GetValueOrDefault(x.GetString()!)).ToHashSet();
        var dabei = new HashSet<int>();
        foreach (var e in fahrten)
        {
            string name = e.GetProperty("ziele")[0].GetString()!;
            var laender = Land(e.GetProperty("team").GetString()!);
            if (K.Regeln.Berge.Alle.FirstOrDefault(b => b.Name == name) is not { } berg) { nr++; continue; }
            var team = e.GetProperty("figuren").EnumerateArray().Select(x => nach.GetValueOrDefault(x.GetString()!)).Where(x => x > 0).ToList();
            int leiter = e.GetProperty("leiter").GetString() is { } l && nach.TryGetValue(l, out int c) ? c : 0;
            // Der Rest kommt aus demselben Land: wer am besten zum Berg passt und den Leiter kennt (P84)
            int soll = e.GetProperty("kletterer").GetInt32(), chef = leiter != 0 ? leiter : team.FirstOrDefault();
            bool hoch = berg.Hoehe >= Anspruch.HoherBergAbM;
            // Wer schon auf einer dieser Fahrten ist, hat für eine zweite im selben Jahr weder Urlaub noch Geld. Der Leiter sucht sich ein Team, das zusammenpasst, und holt nicht das ganze Land zusammen
            foreach (var p in alle.Where(p => laender.Contains(p.Kletterer.Land) && KannKlettern(p.Nummer) && !team.Contains(p.Nummer) && !vergeben.Contains(p.Nummer) && !dabei.Contains(p.Nummer))
                .OrderByDescending(p => Eignung(p.Nummer, hoch) + (chef != 0 && K.Beziehungen.Kennt(chef, p.Nummer) ? 1.5 : 0) + Fest("startfahrt", p.Nummer, new DateOnly(nr + 1, 1, 1)) * 1.5).ThenBy(p => p.Nummer))
            {
                if (team.Count >= soll) break;
                team.Add(p.Nummer);
            }
            if (leiter == 0 && team.Count > 0) leiter = team.OrderByDescending(x => Wer(x)[Faehigkeit.Fuehrung]).ThenBy(x => x).First();
            dabei.UnionWith(team);
            Trage(e, nr++, berg, leiter, team);
        }
    }

    private double Eignung(int wer, bool hoch) { double M(Faehigkeit f) => MitAlter(wer, f); double klettern = Math.Max(M(Faehigkeit.Fels), M(Faehigkeit.Eis)); return hoch ? M(Faehigkeit.Hoehe) + .5 * M(Faehigkeit.Ausdauer) + .3 * klettern : klettern + .4 * M(Faehigkeit.Ausdauer); }

    private void Trage(JsonElement e, int nr, Berginfo berg, int leiter, List<int> team)
    {
        if (leiter == 0) return;
        string stand = e.GetProperty("stand").GetString()!, ab = e.GetProperty("ab").GetString()!;
        var monat = DateOnly.ParseExact(ab + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        // Bekannt ist nur der Monat, in dem sie am Berg ankommen. ANNAHME: in den ersten drei Wochen
        var amBerg = monat < K.Heute ? K.Heute : monat.AddDays((int)(Fest("startfahrt_tag", nr) * 20));
        var abreise = amBerg.AddDays(-K.Zeit.Reise(leiter, berg.Id, amBerg).TageHin);
        if (abreise < K.Heute) abreise = K.Heute;
        int tage = K.Zeit.Bergtage(berg.Id, Fahrtart.Expedition);
        if (stand == "erkundung") tage = Math.Max(10, tage / 2);       // ANNAHME: Wer nur erkundet, bleibt halb so lang
        // Die Route steht mit ihrer Kennung in den Daten, denn bevor sie jemand geklettert ist, hat sie hier noch keinen Namen (REDWM 47). Fehlt sie auf der Karte, steht das in den Meldungen vom Start
        string route = e.TryGetProperty("route_id", out var r) && r.ValueKind == JsonValueKind.String ? r.GetString()! : ""; if (route.Length > 0 && K.Fern.HatBlatt(berg.Id) && K.Fern.Routen(berg.Id).All(x => x.Id != route)) { K.Kern.Bericht.Warnung("expeditionen_zum_start.json", "laden.route_fehlt", ("ziel", berg.Name), ("route", route)); route = ""; }
        // Wer im Dezember angekommen ist, hat schon einen Teil seiner Zeit hinter sich
        bool schonDort = stand == "am_berg";
        if (schonDort) { abreise = K.Heute; tage = Math.Max(10, tage - (K.Heute.DayNumber - monat.DayNumber - (int)(Fest("startfahrt_tag", nr) * 20))); }
        for (int versuch = 0; versuch < 3 && team.Contains(leiter); versuch++)
        {
            var g = K.Fahrten.Plane(new Fahrtplan(Kennung, Fahrtart.Expedition, berg.Id, route, leiter, team, abreise, tage), schonDort);
            if (g.Fahrt is { } f)
            {
                _startfahrten[f.Nr] = new(f.Nr, e.GetProperty("team").GetString()!, stand, e.TryGetProperty("hochtraeger", out var h) ? h.GetInt32() : 0, e.TryGetProperty("fortschritt", out var x) ? x.GetString() ?? "" : "", nr);
                // Sie wissen seit Monaten voneinander
                for (int i = 0; i < team.Count; i++) for (int j = 0; j < i; j++) Kennen(team[i], team[j], R.Bekannte.V, R.Bekannte.S);
                return;
            }
            team = team.Except(g.Verhindert).ToList();
        }
    }

    /// <summary>Wer eine Route vor 1963 geklettert ist, kennt sie (P71).</summary>
    private void ErfolgeEintragen()
    {
        var nach = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var p in K.Bestand.Lebende) nach.TryAdd(p.Name, p.Nummer);
        foreach (var l in K.Regeln.Daten["erfolge_bis_1962"].GetProperty("leistungen").EnumerateArray())
            if (l.TryGetProperty("route_id", out var r) && r.ValueKind == JsonValueKind.String)
                foreach (var w in l.GetProperty("wer").EnumerateObject())
                    if (nach.TryGetValue(w.Name, out int nr) && !w.Value.GetString()!.Contains("nicht oben", StringComparison.Ordinal)) Uebt(nr, r.GetString()!, 0);
    }
}
