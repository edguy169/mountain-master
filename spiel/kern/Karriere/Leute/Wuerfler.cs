namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was bei jemandem schon feststeht, der sonst gewürfelt wird.</summary>
internal sealed record Vorgabe(int? Alter = null, int? Punkte = null, int Hoechstens = 10, int Fuehrung = 0, bool KlettertNicht = false, string? Ort = null, string? Nachname = null, string? Liste = null, Schwerpunkt? Feld = null, Talentstufe? Talent = null, byte[]? Werte = null, bool? Frau = null, string? Vorname = null);

/// <summary>Würfelt Leute, so wie sie das Konzept beschreibt (Kapitel Wie viel Können jemand bekommt, P82, P203, P206, P310). Für den Start, den Nachwuchs, Verwandte und die Kindheit derselbe.</summary>
internal sealed class Wuerfler
{
    private readonly Anlage _a; private readonly Kartei _kartei; private readonly Leuteregeln _r;
    public Wuerfler(Anlage a, Kartei kartei, Leuteregeln r) => (_a, _kartei, _r) = (a, kartei, r);

    /// <summary>Jemand Gewürfeltes, mit Alter, Können und Talent nach den Tabellen im Konzept. Das Land steht schon fest, den Rest bestimmt der Würfel.</summary>
    public Kletterer Wuerfle(Zufall r, DateOnly heute, string land, bool nachwuchs, Vorgabe? v = null)
    {
        var a = _a;
        int jahr = heute.Year;
        v ??= new Vorgabe();
        var (gruppe, alter) = v.Alter is { } fest ? (fest < 20 ? 0 : fest < 24 ? 1 : fest < 27 ? 2 : 3, fest) : _r.Alter(r, nachwuchs, Startregeln.Staatskader(land, jahr));
        var n = new NeuerKletterer(a, _kartei, jahr) { Frau = v.Frau ?? r.Random() < _r.Frauenanteil(jahr), Alter = alter };
        string vor = "", nach = "";
        for (int versuch = 0; ; versuch++)
        {
            var (ort, sherpa) = v.Ort is { } o ? (o, v.Liste == Namen.Sherpa) : a.WuerfleHeimat(r, land);
            n.SetzeHeimat(land, ort);
            n.SherpaGewaehlt = sherpa ?? SherpaAmOrt(r, n);
            if (v.Nachname is { } familie)
            {
                if (v.Vorname is { Length: > 0 } ruf && !_kartei.Namen.Contains((ruf + " " + familie).Trim())) { (vor, nach) = (ruf, familie); break; }
                try { var name = a.Namen.Wuerfle(r.RandRange(1L << 31), v.Liste!, n.Frau, jahr - alter, land, x => _kartei.Namen.Contains(x) || a.Figurennamen.Contains(x), familie); (vor, nach) = (name.Vorname, name.Nachname); break; }
                catch (NamenAusgegangen) { v = v with { Nachname = null, Ort = null }; continue; }      // dann heißt das Kind eben anders
            }
            if (n.WuerfleName(r)) { (vor, nach) = (n.Vorname.Trim(), n.Nachname.Trim()); break; }
            if (versuch > 100) throw new NamenAusgegangen(n.Namensliste);
        }
        n.WuerfleAussehen(r);
        var talent = v.Talent ?? a.WuerfleTalentstufe(r, land, n.Sherpa, alter, jahr);
        string region = Startregeln.TalentRegion(land, n.Namensliste);
        var feld = v.Fuehrung > 0 ? Schwerpunkt.Expeditionsleitung : v.Feld ?? a.Eigenschaften.WuerfleSchwerpunkt(r, region);
        var werte = v.Werte ?? Verteile(r, land, n, alter, gruppe, talent, feld, v);
        var eig = a.Eigenschaften.Wuerfle(r, region, feld);
        if (v.KlettertNicht) eig.Add(a.Eigenschaften.Finde("NO_CLIMBING")!.Nr);
        // Geboren irgendwann in dem Jahr vor heute, das zum Alter passt
        var geboren = heute.AddYears(-alter).AddDays(-(int)r.RandRange(365));
        return Lege(n, jahr, vor, nach, geboren, talent, feld, werte, eig);
    }

    private byte[] Verteile(Zufall r, string land, NeuerKletterer n, int alter, int gruppe, Talentstufe talent, Schwerpunkt feld, Vorgabe v)
    {
        var a = _a;
        int punkte = v.Punkte ?? (gruppe < 2 ? a.WuerflePunkte(r, land, n.Sherpa, alter, n.Jahr) : _r.Punkte(r, gruppe));
        var hoechstens = Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(i => Math.Min(v.Hoechstens, Startregeln.Hoechstwert(punkte, talent, feld, (Faehigkeit)i))).ToArray();
        var mindestens = Enumerable.Repeat(1, Begriffe.AnzahlFaehigkeiten).ToArray();
        if (v.Fuehrung > 0) hoechstens[(int)Faehigkeit.Fuehrung] = mindestens[(int)Faehigkeit.Fuehrung] = v.Fuehrung;
        for (int versuch = 0; ; versuch++)
        {
            string profil = v.Fuehrung > 0 ? "EXPEDITION_LEADER" : a.Profile.Wuerfle(r, Startregeln.ProfilRegion(land, n.Heimat), feld);
            var w = Profile.Verteile(r, punkte, Profile.Gewichte(profil), hoechstens, mindestens);
            if (v.Fuehrung > 0 || Hoechstwerte.Passt(talent, feld, w)) return w;
            if (versuch > 20) hoechstens = hoechstens.Select(h => Math.Min(h, Hoechstwerte.FuerAlle)).ToArray();     // ein Elite-Allrounder hat höchstens vier Neunen
        }
    }

    private bool SherpaAmOrt(Zufall r, NeuerKletterer n)
    {
        if (!n.SherpaMoeglich) return false;
        var teile = _a.Namen.Anteile(n.Land, n.Heimat, Math.Max(Startregeln.ErstesJahr, n.Jahr - n.Alter + 18));
        return teile.TryGetValue(Namen.Sherpa, out double s) && r.Random() * teile.Values.Sum() < s;
    }

    public Kletterer Lege(NeuerKletterer n, int jahr, string vor, string nach, DateOnly geboren, Talentstufe talent, Schwerpunkt feld, byte[] werte, List<byte> eig)
    {
        var a = _a;
        long zahl = a.Gesicht(n.Aussehen.Typ, n.Frau, n.Aussehen.Gesicht).Zahl;
        return _kartei.Nimm(new Kletterer
        {
            Vorname = vor, Nachname = nach, Frau = n.Frau, Geburtstag = geboren, Land = n.Land, Heimat = n.Heimat, Namensliste = n.Namensliste, Talent = talent, Schwerpunkt = feld, Koennen = werte, Eigenschaften = eig,
            Zahl = zahl, Wahl = n.Aussehen, Entstanden = jahr, Miene = a.Gesichter.Miene(zahl, eig.Select(e => a.Eigenschaften[e].Code).ToList(), Gesichter.Jahrzehnt(jahr)),
        });
    }
}
