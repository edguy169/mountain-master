using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Neue Kletterer je Land und Jahrzehnt (WM1.2, P82, P152), die zehn Vorgefertigten, die erst später kommen, und wer auf freie Stellen folgt (P161).</summary>
public sealed partial class Leutethema
{
    /// <summary>Aus diesen Ländern fällt der nächste Neue weg, weil schon ein Kind oder Geschwister gekommen ist. So wird die Welt nicht voller (P197).</summary>
    private readonly SortedDictionary<string, int> _ersetzt = new(StringComparer.Ordinal);

    private void VerbindeNachwuchs()
    {
        Auf<JahrBeginnt>(m => PlaneNeue(m.Jahr));
        Auf<KarriereGeaendert>(m =>
        {
            // Wer ganz aufhört, gibt sein Amt ab (P152)
            if (m.Neu == Karrierestand.Rente && _person.Finde(m.Wer) is { Rolle: Leuterolle.Organisator or Leuterolle.Gast } p) { StelleIstFrei(p, Wer(m.Wer).Land); if (p.Rolle == Leuterolle.Gast) p.Rolle = Leuterolle.Legende; }
        });
        Faellig("leute/neu", v => NeuerKletterer(v.Angabe));
        Faellig("leute/figur", v => SpaetereFigur(v.Angabe));
        Faellig("leute/gast", _ => ErsteKontakte(NimmGast(false)));
        Faellig("leute/stelle", v => { var t = v.Angabe.Split('|'); ErsteKontakte(NimmOrganisator(t[0], t[1], false)); });
    }

    private void SchreibeNachwuchs(JsonObject teil)
    {
        teil["groesse"] = _groesse;
        if (_ersetzt.Count > 0) { var o = new JsonObject(); foreach (var (l, z) in _ersetzt) o[l] = z; teil["ersetzt"] = o; }
    }
    private void LiesNachwuchs(JsonObject teil)
    {
        _groesse = teil["groesse"]!.GetValue<double>();
        foreach (var (l, z) in teil["ersetzt"]?.AsObject() ?? new JsonObject()) _ersetzt[l] = z!.GetValue<int>();
    }

    /// <summary>Verteilt die Neuen eines Jahres auf seine Tage: 37 bis 47, zwölf davon aus Ländern, die sonst aussterben würden.</summary>
    private void PlaneNeue(int jahr)
    {
        int tage = new DateOnly(jahr, 12, 31).DayNumber - Tag + 1;
        int Ganz(double z) => (int)z + (Wuerfel.Random() < z - (int)z ? 1 : 0);
        void Neu(string land) => Merke(K.Heute.AddDays((int)Wuerfel.RandRange(tage)), "leute/neu", 0, 0, land);
        int fest = 0;
        foreach (var (laender, zahl) in R.Fest) { fest += zahl; for (int i = Ganz(zahl * _groesse); i > 0; i--) Neu(R.EinesVon(Wuerfel, laender, jahr)); }
        foreach (var l in R.ImWechsel) { fest++; for (int i = Ganz(_groesse); i > 0; i--) Neu(l[(jahr + i) % l.Length]); }
        for (int i = Ganz((Wuerfel.RandInt(R.NeueVon, R.NeueBis) - fest) * _groesse); i > 0; i--) Neu("");
    }

    private void NeuerKletterer(string land)
    {
        int jahr = K.Heute.Year;
        if (land.Length == 0) land = R.LandDanach(Wuerfel, jahr);
        if (!Startregeln.Aufnahme(land, jahr)) return;      // China nimmt von 1966 bis 1972 niemanden auf
        if (_ersetzt.TryGetValue(land, out int z)) { if (z <= 1) _ersetzt.Remove(land); else _ersetzt[land] = z - 1; return; }
        var k = Nimm(Wuerfle(Wuerfel, land, true), new Person());
        ErsteKontakte(k);
        if (Wuerfel.Random() < VerwandteJe / 2 && Verwandter(k) is { } b) { ErsteKontakte(b); Ersetzt(land); }
        foreach (var (x, y, was) in _verwandt) VerbindeVerwandte(x, y, was);
        _verwandt.Clear();
    }
    private void Ersetzt(string land) => _ersetzt[land] = _ersetzt.GetValueOrDefault(land) + 1;

    private void SpaetereFigur(string name)
    {
        if (!K.Regeln.Figuren.TryGetValue(name, out var f) || K.Kern.Kartei.Namen.Contains(name)) return;
        NimmFigur(name, f);
        int ich = K.Kern.Kartei.Alle[^1].Nummer; bool kennt = false;
        // Wen er nach der Liste schon kennt, den kennt er, wenn es beide gibt
        foreach (var p in K.Regeln.Daten["beziehungen_1963"].GetProperty("paare").EnumerateArray())
        {
            string a = p.GetProperty("a").GetString()!, b = p.GetProperty("b").GetString()!;
            if (a != name && b != name) continue;
            foreach (int j in _alle) if (Wer(j).Name == (a == name ? b : a)) { var w = p.GetProperty("a_zu_b"); Kennen(ich, j, w[0].GetDouble(), w[1].GetDouble()); kennt = true; break; }
        }
        if (!kennt) ErsteKontakte(Wer(ich));
    }
}
