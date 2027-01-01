using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Wie eine Tour gemacht wird (P140).</summary>
public enum Stil : byte { AlleinOhneSeil, Allein, Alpinstil, Selbststaendig, Unterstuetzt, Belagerung }

/// <summary>Was die Packliste von einem Feld der Linie wissen muss, so wie man es kennt oder glaubt. Wer sich bei der Route irrt, packt falsch.</summary>
/// <param name="Hoehe">Höhenmeter in diesem Feld.</param>
/// <param name="Risse">Wie gut Haken halten, 0 unbekannt, 1 gut bis 4 nur Bohrhaken.</param>
public readonly record struct Packfeld(int Steil, double Hoehe, int Fels = 0, int Eis = 0, int Risse = 0, int Lager = 0, int Spalten = 0, double Stein = 0, bool Lawine = false, bool Schnee = false, bool Klettern = true);

/// <summary>Eine Zeile der Packliste.</summary>
/// <param name="Teil">Kennung wie in <see cref="Ausruestung"/>, dazu fixseil und abseilhaken.</param>
/// <param name="Reserve">Nur für alle Fälle, nicht nötig.</param>
/// <param name="Grund">Schlüssel des Textes, warum es auf der Liste steht.</param>
/// <param name="FuerHochtraeger">Gehört den Hochträgern, jeder trägt und behält seins (P140).</param>
public sealed record Packzeile(string Teil, Modell? Modell, int Menge, double Preis, double Kg, bool Reserve, string Grund, bool FuerHochtraeger = false);

public sealed record Packergebnis(double Stunden, int Naechte, IReadOnlyList<Packzeile> Zeilen)
{
    public double Preis => Zeilen.Sum(z => z.Preis);
    public double Kg => Wetter.AufZehntel(Zeilen.Sum(z => z.Kg));
    /// <summary>Die Zeile der Kletterer zu diesem Teil. Was die Hochträger bekommen, steht in eigenen Zeilen.</summary>
    public Packzeile? this[string teil] => Zeilen.FirstOrDefault(z => z.Teil == teil && !z.FuerHochtraeger);
}

/// <summary>Welche Teile ein Team für eine Linie, einen Stil und ein Jahr braucht (P140). Gegenstück zu verfahren/spiel/packliste.py.</summary>
public sealed class Packliste
{
    public const string Fixseil = "fixseil", Abseilhaken = "abseilhaken", Schlafsack = "schlafsack", Biwaksack = "biwaksack", Schlafplatz = "schlafplatz", Zelt = "zelt";

    private readonly Ausruestung _markt;
    /// <summary>Alle Teile und Modelle, aus denen die Liste wählt.</summary>
    public Ausruestung Markt => _markt;
    private readonly Dictionary<int, double> _aid;
    private readonly double _platzKg, _gesichert, _ohneSichern, _gehen, _steckt, _tag, _draussen, _abFels, _abGrad, _abMeter, _hakenPreis, _hakenKg, _fixFels, _fixEis, _fixWert, _fixM, _fixKg, _eisenGrad, _pickelGrad, _wandGrad, _sackAb;
    private readonly int _eisgeraete, _helm, _suchgeraet;
    private readonly (int[] Jahre, double[] Werte) _material;

    public Packliste(Ausruestung markt, JsonElement lager)
    {
        _markt = markt;
        var d = lager.GetProperty("packen"); _platzKg = lager.GetProperty("schlafplatz_kg").GetDouble();
        double Z(string n) => d.GetProperty(n).GetDouble();
        _aid = d.GetProperty("stunden_je_100_m_mit_haken").EnumerateObject().ToDictionary(p => int.Parse(p.Name, CultureInfo.InvariantCulture), p => p.Value.GetDouble());
        _gesichert = Z("frei_gesichert"); _ohneSichern = Z("ohne_sichern"); _gehen = Z("gehen"); _steckt = Z("steckt"); _tag = Z("std_tag"); _draussen = Z("nacht_draussen_mal"); _abFels = Z("abseilen_ab_fels"); _abGrad = Z("abseilen_ab_grad"); _abMeter = Z("abseilen_m"); _hakenPreis = Z("haken_preis"); _hakenKg = Z("haken_kg");
        var f = d.GetProperty("fixseil"); _fixFels = f.GetProperty("fels_grad").GetDouble(); _fixEis = f.GetProperty("eis_grad").GetDouble(); _fixWert = f.GetProperty("ab_wert").GetDouble(); _fixM = f.GetProperty("m").GetDouble(); _fixKg = f.GetProperty("kg").GetDouble();
        _eisenGrad = Z("steigeisen_grad"); _pickelGrad = Z("pickel_grad"); _eisgeraete = d.GetProperty("eisgeraete_ab").GetInt32(); _helm = d.GetProperty("helm_ab").GetInt32(); _wandGrad = Z("wand_grad"); _suchgeraet = d.GetProperty("suchgeraet_ab_jahr").GetInt32(); _sackAb = Z("biwaksack_ab_stunden");
        _material = Jahreswerte.Tabelle(d.GetProperty("material_preis"));
    }

    /// <summary>So viele Stunden ist man am Tag unterwegs.</summary>
    public double Bergtag => _tag;
    /// <summary>
    /// Wo die Liste damit rechnet, dass sie mit Haken gehen: Der Beste schafft das Feld frei nur zu 50 % oder weniger. Das ist ein Punkt darunter oder mehr.
    /// Bei Fels mit Eis zählt die schwächere Seite zwei Drittel, und alte Eisgeräte ziehen ab (EICHEN-F, vorher zählte nur der Fels). Reines Eis hat keine Risse für Haken.
    /// </summary>
    public bool BrauchtHaken(Packfeld f, IReadOnlyList<(double Fels, double Eis)> koennen, int jahr)
    {
        if (f.Fels <= 0) return false;
        double abzug = f.Eis >= _eisgeraete && Neuestes(Teil.Eisgeraete, jahr) is { } g && g.Werte.TryGetProperty("abzug", out var a) ? a.GetProperty(Math.Min(f.Eis, 7).ToString(CultureInfo.InvariantCulture)).GetDouble() : 0;
        return koennen.Max(k => { double sf = k.Fels - f.Fels; if (f.Eis <= 0) return sf; double se = k.Eis - f.Eis + abzug; return (2 * Math.Min(sf, se) + Math.Max(sf, se)) / 3; }) <= -1 + 1e-9;
    }

    /// <summary>Was eine Einheit Material in diesem Jahr kostet.</summary>
    public double MaterialPreis(int jahr) => Jahreswerte.InStufen(_material.Jahre, _material.Werte, jahr);

    /// <param name="koennen">Fels und Eis je Person.</param>
    /// <param name="frei">Der Schalter Frei: Es wird nicht mit Haken geklettert.</param>
    /// <param name="leitern">Am Weg nachgerechnet: Sie brauchen Trittleitern (<see cref="Stellenrechnung.BrauchtHaken"/>).</param>
    /// <param name="hakenStecken">Haken und Abseilstände stecken schon.</param>
    /// <param name="lagerAusMaterial">Expedition mit Lagern, dann schlafen alle dort.</param>
    /// <param name="hochtraeger">So viele Hochträger kommen mit. Jeder bekommt seine Ausrüstung, und auch sie gehen zu zweit am Seil.</param>
    public Packergebnis Baue(IReadOnlyList<Packfeld> auf, IReadOnlyList<Packfeld> ab, IReadOnlyList<(double Fels, double Eis)> koennen, int jahr, Stil stil = Stil.Alpinstil, bool frei = false, bool hakenStecken = false, bool lagerAusMaterial = false, int hochtraeger = 0, int naechteMindestens = 0, bool leitern = false)
    {
        int n = koennen.Count;
        bool ohneSeil = stil == Stil.AlleinOhneSeil;
        double bester = koennen.Max(k => k.Fels), schwach = koennen.Min(k => k.Fels), schwachEis = koennen.Min(k => k.Eis);
        var weg = auf.Concat(ab).ToArray();
        bool SichernFels(Packfeld f) => f.Fels > 0 && schwach - f.Fels < 3;
        bool SichernEis(Packfeld f) => f.Eis > 0 && schwachEis - f.Eis < 3;
        bool MitHaken(Packfeld f) => !frei && !ohneSeil && BrauchtHaken(f, koennen, jahr);
        bool sichernFels = auf.Any(SichernFels), sichernEis = weg.Any(SichernEis);
        int haken = auf.Count(MitHaken);

        // Zeit, grob: frei gesichert 2 Stunden je 100 m, mit Haken nach Tabelle, beides mal Faktor des Jahres
        double tempo = jahr < 1970 ? 1.3 : jahr < 1980 ? 1.15 : jahr < 1990 ? 1.05 : 1, dauer = Neuestes(Teil.Felssicherung, jahr)!.Werte.GetProperty("haken_dauer").GetDouble(), h = 0;
        foreach (var f in auf)
        {
            double m = f.Hoehe / 100;
            if (MitHaken(f)) h += m * (hakenStecken ? _steckt : _aid.GetValueOrDefault(f.Risse == 0 ? 2 : f.Risse, 10) * dauer);
            else if (f.Fels > 0 || f.Eis > 0) h += m * (!ohneSeil && (SichernFels(f) || SichernEis(f)) ? _gesichert * tempo : _ohneSichern);
            else h += m * _gehen;
        }
        if (h > 2 * _tag && !ohneSeil) h *= _draussen;
        int naechte = Math.Max(naechteMindestens, (int)Math.Ceiling(h / _tag) - 1);
        double abseil = 0;
        foreach (var f in ab) if (f.Fels >= _abFels || (f.Fels > 0 && f.Steil >= _abGrad)) abseil += f.Hoehe;
        bool abseilen = abseil > 0;
        double fixMeter = 0;
        foreach (var f in auf) if (!f.Klettern) continue; else if ((f.Steil >= _fixFels && f.Fels >= _fixWert) || (f.Steil >= _fixEis && f.Eis >= _fixWert)) fixMeter += f.Hoehe / Math.Sin(Math.Max(40, Math.Min(89, f.Steil)) * (Math.PI / 180));
        int fix = stil >= Stil.Selbststaendig ? (int)Math.Ceiling(fixMeter / _fixM) : 0, staende = hakenStecken ? 0 : (int)Math.Ceiling(abseil / _abMeter);
        // Bei der Belagerung geht nur eine Gruppe voraus
        int paare = Math.Max(1, (n + 1) / 2), seile = Math.Max(1, (n + hochtraeger + 1) / 2), vorsteiger = stil == Stil.Belagerung ? Math.Min(paare, 3) : paare;

        var l = new List<Packzeile>();
        void Nimm(string teil, int menge, string grund, bool reserve = false, bool traeger = false)
        {
            var m = teil == Schlafsack ? _markt.Teil(teil).Modelle.First(x => x.GibtEs(jahr)) : Neuestes(teil, jahr)!;
            if (teil == Schlafplatz) menge = (int)Math.Ceiling(menge / (double)m.Werte.GetProperty("personen").GetInt32());
            l.Add(new Packzeile(teil, m, menge, Preis(m, jahr) * menge, Wetter.AufZehntel(m.Kg * menge), reserve, grund, traeger));
        }
        if (!ohneSeil && (sichernFels || sichernEis || abseilen || weg.Any(f => f.Spalten > 0))) Nimm(Teil.Seil, seile, "lager.grund_seil");
        else if (ohneSeil && abseilen) Nimm(Teil.Seil, 1, "lager.grund_seil_abseilen");
        if (weg.Any(f => f.Schnee && f.Steil >= _eisenGrad)) Nimm(Teil.Steigeisen, n, "lager.grund_steigeisen");
        if (weg.Any(f => f.Eis > 0 || (f.Schnee && f.Steil >= _pickelGrad) || f.Spalten > 0)) Nimm(Teil.Pickel, n, "lager.grund_pickel");
        if (auf.Any(f => f.Eis >= _eisgeraete)) Nimm(Teil.Eisgeraete, n, "lager.grund_eisgeraete");
        if (sichernFels && !ohneSeil) Nimm(Teil.Felssicherung, vorsteiger, "lager.grund_felssicherung");
        if (!frei && !ohneSeil && (haken > 0 || leitern || auf.Any(f => f.Fels >= 3))) Nimm(Teil.Trittleitern, vorsteiger, "lager.grund_trittleitern");
        // Ohne Fixseile steigt nur der Zweite am Seil damit nach. Wer allein ist, kann sie nicht brauchen (FIX-14 E, alter Fund 58)
        if (fix > 0 || haken > 0 && n > 1) Nimm(Teil.Steigklemmen, n, fix > 0 ? "lager.grund_steigklemmen_fixseil" : "lager.grund_steigklemmen");
        if (naechte > 0 && !lagerAusMaterial)
        {
            if (auf.Count(f => f.Steil >= _wandGrad) > auf.Count / 2.0 && !ohneSeil)
            {
                Nimm(Teil.Nachzug, paare, "lager.grund_nachzug");
                if (auf.Count(f => f.Lager >= 2) < naechte) Nimm(Schlafplatz, n, "lager.grund_schlafplatz");
            }
            Nimm(Schlafsack, n, "lager.grund_nacht");
            Nimm(Biwaksack, n, "lager.grund_nacht");
        }
        else if (h >= _sackAb || lagerAusMaterial) Nimm(Biwaksack, n, "lager.grund_biwaksack_reserve", true);
        if (weg.Any(f => f.Fels >= _helm || f.Stein > 1e-5)) Nimm(Teil.Helm, n, "lager.grund_helm");
        if (jahr >= _suchgeraet && n > 1 && weg.Any(f => f.Lawine)) Nimm(Teil.Suchgeraet, n, "lager.grund_suchgeraet");
        if (hochtraeger > 0) foreach (string teil in Hochtraegerregeln.Ausruestung) Nimm(teil, hochtraeger, "lager.grund_hochtraeger", traeger: true);
        if (fix > 0) l.Add(new Packzeile(Fixseil, null, fix, fix * MaterialPreis(jahr), fix * _fixKg, false, "lager.grund_fixseil"));
        if (staende > 0) l.Add(new Packzeile(Abseilhaken, null, staende, staende * _hakenPreis, Wetter.AufZehntel(staende * _hakenKg), false, "lager.grund_abseilhaken"));
        return new Packergebnis(h, naechte, l);
    }

    /// <summary>Ein Zelt ist für zwei. Ein Schlafplatz darin wiegt und kostet so viel wie überall am Berg (P69), der Schlafsack kommt dazu (EICHEN-O Punkt 4).</summary>
    public Packzeile Schlafzelt(int leute, int jahr) { int zelte = (leute + 1) / 2; return new Packzeile(Zelt, null, zelte, zelte * 2 * MaterialPreis(jahr), zelte * 2 * _platzKg, false, "lager.grund_zelt"); }

    private Modell? Neuestes(string teil, int jahr) => _markt.Teil(teil).Modelle.LastOrDefault(m => m.GibtEs(jahr));
    public static double Preis(Modell m, int jahr) => m.AuslaufAb is int a && jahr >= a && m.AuslaufPreis is double p ? p : m.Preis;

    /// <summary>Die Felder eines Wegs, wie sie wirklich sind. Wer sich irren kann, nimmt stattdessen, was auf seiner Karte steht.</summary>
    public static Packfeld[] Felder(Weg weg, Stellenrechnung s, DateOnly tag)
    {
        var g = weg.Gelaende;
        return weg.Stellen.SelectMany(st => st.Glieder.Select(x => (Glied: x, st.Klettern))).Select(y =>
        {
            var x = y.Glied; int f = x.Feld;      // Fixseile hängen nur, wo geklettert wird
            return new Packfeld(g.Steil[f], Math.Max(8, Math.Abs(x.Hoehenmeter)), g.Fels[f], g.Eis[f], g.Haken[f], g.Lager[f], g.Spalten[f], g.Stein[f], g.LawinenHang[f] != 0, s.AufSchnee(f, tag, Schneestufe.Keiner), y.Klettern);
        }).ToArray();
    }

    /// <summary>
    /// Verteilt alles auf die Rucksäcke, das Schwerste zuerst und immer zu dem, der im Verhältnis zu seiner Kraft am wenigsten trägt. Eigene Sachen trägt jeder selbst.
    /// Gibt je Person die Kilo. Was nicht mehr hineinpasst, steht in <paramref name="bleibt"/>.
    /// </summary>
    /// <param name="kannTragen">Was jeder voll beladen trägt (P66). Bis zu einem Drittel mehr geht.</param>
    public double[] Verteile(Packergebnis p, double zusatzKg, double stueckKg, IReadOnlyList<double> kannTragen, out double bleibt, double hoechstens = 4.0 / 3)
    {
        int n = kannTragen.Count;
        var last = new double[n];
        var gemeinsam = new List<double>();
        foreach (var z in p.Zeilen)
        {
            if (z.FuerHochtraeger) continue;        // Jeder Hochträger hat seine Sachen an
            double je = z.Kg / z.Menge;
            bool eigen = z.Modell is not null && _markt.Teil(z.Teil).FuerJeden && z.Menge == n && z.Teil != Teil.Seil;
            for (int i = 0; i < z.Menge; i++) if (eigen) last[i] += je; else gemeinsam.Add(je);
        }
        for (double kg = zusatzKg; kg > 1e-9; kg -= stueckKg) gemeinsam.Add(Math.Min(stueckKg, kg));
        bleibt = 0;
        foreach (double kg in gemeinsam.OrderByDescending(x => x))
        {
            int wer = -1;
            for (int i = 0; i < n; i++) if (last[i] + kg <= kannTragen[i] * hoechstens + 1e-9 && (wer < 0 || (last[i] + kg) / kannTragen[i] < (last[wer] + kg) / kannTragen[wer])) wer = i;
            if (wer < 0) bleibt += kg; else last[wer] += kg;
        }
        return last;
    }
}
