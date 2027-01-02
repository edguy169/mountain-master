using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Wie jemand an einer Stelle steht: seine Summe (Können minus Schwere, mit allem, was dazukommt und abgeht) und das Feld, an dem es für ihn am schwersten ist.</summary>
/// <param name="Fels">Summe nur für den Fels, NaN wenn keiner da ist.</param>
/// <param name="Eis">Summe nur für das Eis, NaN wenn keines da ist.</param>
public readonly record struct Punktstand(double Summe, int Feld, double Fels, double Eis)
{
    /// <summary>Dieselbe Stelle mit so vielen Punkten mehr oder weniger.</summary>
    public Punktstand Plus(double punkte) => this with { Summe = Summe + punkte };
}

/// <summary>
/// Summe, Chance und Zeit an einer Stelle (S3.1, P44, P58, P71, P96, P97). Hier wird nie gewürfelt und nichts verändert, deshalb kann jeder auch nur fragen.
/// </summary>
public sealed class Stellenrechnung
{
    public Bewegungsregeln R { get; }
    public Verhaeltnisse V { get; }
    public Gelaende G { get; }
    public int Jahr { get; }
    private readonly bool[] _kraftForm, _duennForm, _dach;
    private readonly int[] _rissForm;
    private readonly int _fels, _geroell, _sand, _firn, _eis, _moraene, _felsgrat, _firngrat, _platte, _quergang, _bruch;

    public Stellenrechnung(Bewegungsregeln regeln, Verhaeltnisse v)
    {
        R = regeln; V = v; G = v.Welt.Gelaende; Jahr = v.Welt.Jahr.Jahr;
        _kraftForm = G.Bausteine.Select(regeln.BrauchtKraft).ToArray(); _duennForm = G.Bausteine.Select(regeln.DuennesEis).ToArray(); _rissForm = G.Bausteine.Select(regeln.Sichern.RissOhneAngabe).ToArray(); _dach = G.Bausteine.Select(b => b == "Dach und Überhang").ToArray();
        int B(string n) => Stelle(G.Boeden, n);
        int S(string n) => Stelle(G.Bausteine, n);
        _fels = B("Fels"); _geroell = B("Geröll"); _sand = B("Sand"); _firn = B("Firn"); _eis = B("Eis"); _moraene = B("Moräne"); _felsgrat = S("Felsgrat"); _firngrat = S("Firngrat"); _platte = S("Platte"); _quergang = S("Quergang"); _bruch = S("Gletscherbruch");
    }
    private static int Stelle(IReadOnlyList<string> l, string n) { for (int i = 0; i < l.Count; i++) if (l[i] == n) return i; return -1; }

    // ---- Was für ein Feld ist das ----------------------------------------------------------------------------------------------------------

    public bool IstFirn(int f) => G.Boden[f] == _firn;
    public bool IstEis(int f) => G.Boden[f] == _eis;
    public bool Felsgrat(int f) => G.Baustein[f] == _felsgrat || (G.Grat[f] != 0 && G.Boden[f] == _fels);
    public bool Firngrat(int f) => G.Baustein[f] == _firngrat || (G.Grat[f] != 0 && G.Boden[f] == _firn);
    public bool Platte(int f) => G.Baustein[f] == _platte;
    public bool Quergang(int f) => G.Baustein[f] == _quergang;
    public bool Gletscherbruch(int f) => G.Baustein[f] == _bruch;
    /// <summary>Firn, der gerade noch Firn ist. Ist er bis aufs blanke Eis weggeschmolzen, gilt dort, was für Eis gilt.</summary>
    public bool NochFirn(int f, DateOnly tag, double uhr) => IstFirn(f) && !V.Ausgeapert(f, tag, uhr);
    /// <summary>Welcher Teil des Felds gerade Eis ist, 0 reiner Fels bis 1 reines Eis (P97).</summary>
    public double Eisanteil(int f, DateOnly tag, double uhr) => G.Eis[f] == 0 ? 0 : G.Fels[f] == 0 ? 1 : V.Eisanteil(f, tag, uhr);
    /// <summary>Ist das Eis hier weich? Dann halten auch die Schrauben schlecht. Beim Firn zählt, ob er in der Sonne weich wurde.</summary>
    public bool EisIstWeich(int f, DateOnly tag, double uhr) => NochFirn(f, tag, uhr) ? V.Schnee(tag, uhr).Weich(f) : V.Um(f, tag, uhr).Grad > 0;
    /// <summary>Wert im Fels, 0 wenn dort kein Fels ist. Ebenso im Eis.</summary>
    /// <summary>Welcher Teil dieser Stelle Kraft kostet wie Gehen. Nur auf Firn und Eis bis Wert 4.</summary>
    public double GehAnteil(Stelle st)
    {
        if (!st.Klettern) return 1; if (st.Wert > R.FirnBis) return 0; foreach (var g in st.Glieder) if (Schwerster(g.Feld) >= 3 && !(IstFirn(g.Feld) || IstEis(g.Feld))) return 0; return R.GehAnteil(st.LaengeM, st.Hoehenmeter);
    }
    public int Schwerster(int f) => Math.Max(G.Fels[f], G.Eis[f]);
    /// <summary>Festigkeit 0 fest bis 3 sehr brüchig. Nach Frost und Tauen im Frühling eine Stufe schlechter.</summary>
    public int Festigkeit(int f, DateOnly tag) => Math.Min(3, G.Fest[f] + (G.Fels[f] > 0 && V.Welt.Schnee.FelsBruechiger(f, tag) ? 1 : 0));
    /// <summary>Risse im Fels: 1 gute, 2 dünne, 3 kaum, 4 nur Bohrhaken. Sagt die Karte nichts, entscheidet der Baustein (Annahme).</summary>
    public int Risse(int f) => G.Haken[f] > 0 ? G.Haken[f] : _rissForm[G.Baustein[f]];

    /// <summary>Welche Haken in den Routen schon stecken (P337). Ohne Angabe keine.</summary>
    public Steckend? Stecken { get; init; }
    /// <summary>Welcher Teil eines Felds schon steckt und wie gut das hält, 0 wenn nichts.</summary>
    public (double Anteil, double Haelt) Steckt(int f, bool eigene, bool neuBohren = false) => Stecken?.Brauchbar(f, eigene, neuBohren) ?? (0, 0);

    /// <summary>Geht man hier auf Firn, Eis oder Schnee?</summary>
    public bool AufSchnee(int f, DateOnly tag, Schneestufe tief) => IstFirn(f) || IstEis(f) || G.Gletscher[f] != 0 || tief > Schneestufe.Keiner || V.FesterSchnee(f, tag);

    public Untergrund Boden(int f, DateOnly tag, double uhr) =>
        IstFirn(f) && V.Ausgeapert(f, tag, uhr) ? Untergrund.Blankeis : V.FesterSchnee(f, tag) || IstFirn(f) ? V.Bruchharsch(f, tag, uhr) ? Untergrund.Bruchharsch : Untergrund.Fest : IstEis(f) ? Untergrund.Blankeis : G.Boden[f] == _geroell || G.Boden[f] == _moraene ? Untergrund.Schutt : G.Boden[f] == _sand ? Untergrund.Sand : Untergrund.Fest;

    // ---- Summe ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Summe an einem Feld: Können minus Schwere und alles, was dazukommt oder abgeht. Nicht dabei sind das Seil von oben, das Ziehen und die Nerven ohne Seil.</summary>
    public Punktstand Summe(Geher wer, int f, DateOnly tag, double uhr, bool abwaerts = false, bool spur = false, double lastAnteil = 0, string? linie = null, int? pendel = null)
    {
        var w = V.Um(f, tag, uhr); var p = R.Punkte;
        int fels = pendel ?? G.Fels[f], eis = fels > 0 && Eisanteil(f, tag, uhr) <= 0 ? 0 : G.Eis[f], wert = Math.Max(fels, eis);
        bool vereist = w.Vereist && fels > 0;
        if (vereist) eis = Math.Max(eis, fels);                       // Vereister Fels wird zu Fels mit Eis, das Eiskönnen zählt mit
        double sf = double.NaN, se = double.NaN;
        var a = wer.Ausstattung;
        if (fels > 0)
        {
            var m = pendel is null && _kraftForm[G.Baustein[f]] ? R.KoennenFelsKraft : R.KoennenFels;
            sf = m.Fels * wer.Koennen(Faehigkeit.Fels, fels) + m.Kraft * wer.Koennen(Faehigkeit.Kraft, fels) - R.Schwere(fels);
            if (vereist)
            {
                // Mit einem Notbehelf geht es auch, der kostet seinen Punkt dazu
                bool eisen = a.Hat(Teil.Steigeisen), pickel = a.Hat(Teil.Pickel) || a.Hat(Teil.Eisgeraete);
                sf += (eisen || Behelf(wer, Teil.Steigeisen)) && (pickel || Behelf(wer, Teil.Pickel)) ? Math.Max(p.VereistOhneEisen, p.Vereist + (eisen ? 0 : p.Notbehelf) + (pickel ? 0 : p.Notbehelf)) : p.VereistOhneEisen;
            }
            else sf += p.Nass * w.Nass;
            if (Festigkeit(f, tag) >= 2) sf += p.Bruechig;
            if (w.Grad < p.GrosseKaelte) sf += p.KlammeFinger;
        }
        if (eis > 0)
        {
            se = R.KoennenEis.Eis * wer.Koennen(Faehigkeit.Eis, eis) + R.KoennenEis.Kraft * wer.Koennen(Faehigkeit.Kraft, eis) - R.Schwere(eis);
            if (!vereist) se += ImEis(wer, f, eis, w, tag, uhr, spur);
        }
        double s = double.IsNaN(sf) ? double.IsNaN(se) ? 10 : se : double.IsNaN(se) ? sf : R.SchwaechereSeite * Math.Min(sf, se) + (1 - R.SchwaechereSeite) * Math.Max(sf, se);
        s -= wer.Koerper.Stellenabzug(G.Z[f]);
        if (w.Gefroren && wer.Koerper.HandschuhWeg) s += wer.Koennen(Faehigkeit.Ueberleben) >= p.NotbehelfAb ? p.Notbehelf : p.TeilFehlt;       // eine nackte Hand am kalten Fels
        s += R.WindPunkte(w);
        if (w.Dunkel) s += wer.KenntWeg || IstFirn(f) ? p.DunkelBekannt : p.Dunkel;
        if (lastAnteil > R.LastSchwerAb) s += p.LastSchwer;
        s += Math.Min(Math.Max(wer.Eingeuebt, linie is not null && wer.Geuebt.TryGetValue(linie, out var geuebt) ? p.Geuebt(geuebt) : 0), wert <= 6 ? p.EinuebenBis6 : p.EinuebenMax);
        if (abwaerts) s += R.AbkletternPunkte;
        return new Punktstand(s, f, sf, se);
    }

    /// <summary>
    /// Kann er sich für dieses Teil notdürftig behelfen? Nur, wenn es ihm kaputtging oder herunterfiel, und nur mit etwas Überleben. Für verlorene Steigeisen gibt es keinen Ersatz.
    /// </summary>
    public bool Behelf(Geher wer, string teil) => wer.Koennen(Faehigkeit.Ueberleben) >= R.Punkte.NotbehelfAb && (wer.Ausstattung.Kaputt(teil) || teil != Teil.Steigeisen && wer.Ausstattung.Verloren.Contains(teil));

    private double ImEis(Geher wer, int f, int eis, Wetterlage w, DateOnly tag, double uhr, bool spur)
    {
        var p = R.Punkte; var a = wer.Ausstattung; double s = 0;
        double Fehlt(string teil, double ohne) => Behelf(wer, teil) ? p.Notbehelf : ohne;
        if (G.Steil[f] >= p.SteigeisenAb) s += a[Teil.Steigeisen] is { } st ? st.Angeschlagen ? p.Angeschlagen : 0 : Fehlt(Teil.Steigeisen, p.OhneSteigeisen);
        var geraete = eis >= R.EisgeraeteAb ? a[Teil.Eisgeraete] : null;
        if (geraete is not null) s += geraete.Werte.EisAbzug(eis) + (geraete.Angeschlagen ? p.Angeschlagen : 0);
        else if (eis >= R.EisgeraeteAb) s += p.EisOhneGeraete(eis) + Fehlt(Teil.Eisgeraete, p.TeilFehlt);                  // wie mit geraden Geräten, und das Teil fehlt
        else s += a[Teil.Pickel] is { } pi ? pi.Angeschlagen ? p.Angeschlagen : 0 : a.Hat(Teil.Eisgeraete) ? 0 : Fehlt(Teil.Pickel, p.OhnePickel);
        if (!NochFirn(f, tag, uhr)) s += p.EisKalt(w.Grad);          // nur Eis splittert in großer Kälte, Firn wird hart (EICHEN-C)
        if (_duennForm[G.Baustein[f]]) s += p.EisDuenn;
        var schnee = V.Schnee(tag, uhr);
        if (NochFirn(f, tag, uhr))
        {
            if (schnee.Weich(f)) s += p.SchneeWeich;
            else if (schnee.Stufe(f) == Schneestufe.Keiner)
            {
                if (V.Bruchharsch(f, tag, uhr)) s += p.Bruchharsch;
                else if (w.Gefroren && !spur && a.Hat(Teil.Steigeisen)) s += p.FirnGriffig;      // die Zacken greifen, und die Tritte halten
            }
        }
        else
        {
            if (IstFirn(f)) s += p.BlankeisStattFirn;
            if (w.Grad > 0) s += p.EisWeich;
            if (!spur && schnee.Stufe(f) > Schneestufe.Keiner) s += p.NeuschneeAufEis;
        }
        return spur ? s + p.GuteStufen : s;
    }

    /// <summary>Die Summe an einer Stelle. Es zählt das Feld, an dem es für ihn am schwersten ist. In einer Stelle, in der geklettert wird, zählen nur die Kletterfelder.</summary>
    public Punktstand Summe(Geher wer, Stelle st, DateOnly tag, double uhr, bool abwaerts = false, bool spur = false, double lastAnteil = 0)
    {
        if (st.Pendel is not null) return Pendeln(wer, st, tag, uhr, lastAnteil);
        var b = new Punktstand(double.PositiveInfinity, st.FeldVon, double.NaN, double.NaN);
        foreach (var g in st.Glieder)
            if (!st.Klettern || Schwerster(g.Feld) >= 3) { var x = Summe(wer, g.Feld, tag, uhr, abwaerts, spur, lastAnteil, st.Linie); if (x.Summe < b.Summe) b = x; }
        return b;
    }

    /// <summary>Die Summe beim Pendeln (P346): wie an einer Stelle im Fels, nur dass die Schwere von der Weite kommt.</summary>
    public Punktstand Pendeln(Geher wer, Stelle st, DateOnly tag, double uhr, double lastAnteil = 0) => Summe(wer, st.Pendel!.Nach, tag, uhr, false, false, lastAnteil, st.Linie, st.Wert);

    /// <summary>Die Summe beim Klettern mit Haken: 55 % Fels, 30 % Risikoeinschätzung, 15 % Ausdauer gegen den Wert mit Haken.</summary>
    /// <param name="eigene">Haben sie selbst Haken dabei? Dann nutzen sie angeschlagene nicht.</param>
    public Punktstand MitHaken(Geher wer, Stelle st, DateOnly tag, double uhr, bool eigene = true, bool neuBohren = false)
    {
        var h = R.Haken; var p = R.Punkte;
        var b = new Punktstand(double.PositiveInfinity, st.FeldVon, double.NaN, double.NaN);
        foreach (var g in st.Glieder)
        {
            int f = g.Feld, wert = h.Wert(Steckt(f, eigene, neuBohren).Anteil >= 1 - 1e-9 ? 0 : Risse(f));       // leicht ist es erst, wenn überall einer steckt
            if (G.Fels[f] < 3) continue;
            var w = V.Um(f, tag, uhr);
            double s = h.Fels * wer.Koennen(Faehigkeit.Fels, wert) + h.Risiko * wer.Koennen(Faehigkeit.Risiko, wert) + h.Ausdauer * wer.Koennen(Faehigkeit.Ausdauer, wert) - wert - wer.Koerper.Stellenabzug(G.Z[f]);
            if (Festigkeit(f, tag) >= 2) s += p.Bruechig;
            if (w.Grad < p.GrosseKaelte) s += p.KlammeFinger;
            s += R.WindPunkte(w);
            if (w.Dunkel) s += wer.KenntWeg ? p.DunkelBekannt : p.Dunkel;
            if (s < b.Summe) b = new Punktstand(s, f, s, double.NaN);
        }
        return b;
    }

    /// <summary>Darf und kann man hier mit Haken klettern? Fels ab Wert 3, Seil, Felssicherung und Trittleitern dabei. Ob man es tut, entscheidet S4.</summary>
    public bool HakenMoeglich(IReadOnlyList<Geher> leute, Stelle st) =>
        st.Glieder.Any(g => G.Fels[g.Feld] >= 3) && Ausstattung.Beste(leute, Teil.Seil) is not null && Ausstattung.Beste(leute, Teil.Trittleitern) is not null
        && (Ausstattung.Beste(leute, Teil.Felssicherung) is not null || st.Glieder.All(g => G.Fels[g.Feld] < 3 || Steckt(g.Feld, false).Anteil >= 1 - 1e-9));

    /// <summary>
    /// Ohne den Schalter Frei nehmen sie an jeder Stelle den schnelleren Weg, frei oder mit Haken (entschieden am 28.12.2026, vorher gab es Haken erst, wenn es frei nur noch jedes zweite Mal klappte).
    /// </summary>
    public bool DarfHaken(IReadOnlyList<Geher> leute, Stelle st) { foreach (var x in leute) if (x.NurFrei) return false; return HakenMoeglich(leute, st); }

    /// <summary>So viele Punkte über der Stelle ist sie für sie leicht (ANNAHME).</summary>
    public const double LeichtAbPunkte = 2;

    /// <summary>An leichten Stellen ist frei schneller als mit Haken: So viele Stunden je 100 m braucht man dort mit Haken mindestens, sonst 0. ANNAHME: ein Fünftel länger als frei gesichert.</summary>
    public double HakenMindestens(Stelle st, double frei)
    {
        if (!(frei >= LeichtAbPunkte) || st.LaengeM <= 0) return 0; double je = 0;
        foreach (var g in st.Glieder) je += g.LaengeM / st.LaengeM * R.KletterMinuten(Seilart.Gesichert, Math.Max(3, (int)G.Fels[g.Feld]));
        return je * R.JahrMal(Jahr) / 60 * 1.2;
    }

    /// <summary>Lohnt sich ein Hochziehen nur, wo es frei schwer ist (Linienplanung, Gefahr, steckende Haken).</summary>
    public bool HakenErlaubt(Punktstand frei, Gangart g = Gangart.Normal) => R.Klappt(frei.Summe, g) <= R.Haken.ErlaubtBis;

    /// <summary>
    /// Nehmen sie Trittleitern mit? Ohne den Schalter Frei ja, sobald auf dem Weg hinauf Kletterfels liegt (entschieden am 28.12.2026).
    /// </summary>
    public bool BrauchtHaken(Weg auf) => auf.Stellen.Any(st => st.Klettern && st.Glieder.Any(g => G.Fels[g.Feld] >= 3));

    // ---- Zeit -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Last geteilt durch das, was er an dieser Stelle tragen kann. Es zählt das Gelände, in dem er am wenigsten trägt.</summary>
    public double LastAnteil(Geher wer, Stelle st, DateOnly tag, double uhr)
    {
        if (wer.LastKg <= 0) return 0;
        double kraft = wer.Koennen(Faehigkeit.Kraft), kann = double.PositiveInfinity;
        var schnee = V.Schnee(tag, uhr);
        foreach (var g in st.Glieder)
        {
            int f = g.Feld;
            var wo = Schwerster(f) >= 3 ? G.Fels[f] >= 3 && G.Wand[f] > 0 && G.Steil[f] >= R.BigwallAb ? Bewegungsregeln.Lastgelaende.Bigwall : Bewegungsregeln.Lastgelaende.Steil
                : AufSchnee(f, tag, schnee.Stufe(f)) ? Bewegungsregeln.Lastgelaende.Schnee : Bewegungsregeln.Lastgelaende.Weg;
            kann = Math.Min(kann, R.KannTragen(kraft, G.Z[f], wo));
        }
        return kann <= 0 ? double.PositiveInfinity : wer.LastKg / kann;
    }

    /// <summary>Stunden zu Fuß für eine Stelle bis Wert 2, für einen allein. In der Gruppe zählt der Langsamste.</summary>
    /// <param name="spur">Je Glied, ob er in einer fertigen Spur geht, ohne Angabe nirgends.</param>
    public double GehStunden(Geher wer, Stelle st, DateOnly tag, double uhr, Gangart gang = Gangart.Normal, IReadOnlyList<Spurstand>? spur = null, double? last = null)
    {
        double t = 0, la = R.LastZeit(last ?? LastAnteil(wer, st, tag, uhr)); var schnee = V.Schnee(tag, uhr); bool flasche = wer.Koerper.Flasche;
        double au = wer.Koennen(Faehigkeit.Ausdauer), ei = wer.Koennen(Faehigkeit.Eis), ori = wer.Koennen(Faehigkeit.Orientierung);
        for (int i = 0; i < st.Glieder.Length; i++)
        {
            var g = st.Glieder[i]; int f = g.Feld;
            var (tief, fertig) = Tiefe(schnee.Stufe(f), spur?[i] ?? Spurstand.Keine);
            double m = R.GehMischung(au, ei, ori, AufSchnee(f, tag, tief));
            t += R.GehStunden(m, g.LaengeM, g.Hoehenmeter) * R.BodenMal(Schwerster(f), Boden(f, tag, uhr), tief, fertig) * R.GangartZeit(gang, m, G.Z[f]) * R.HoeheMal(G.Z[f], flasche, g.Hoehenmeter < 0) * R.WindGehen(V.Um(f, tag, uhr).AmMann);
        }
        return t * la * wer.Koerper.Gehen.Zeit;
    }

    /// <summary>Wie tief man wirklich spurt. In einer Spur, die man nur noch ahnt, ist es knöcheltief.</summary>
    public static (Schneestufe Tief, bool Fertig) Tiefe(Schneestufe schnee, Spurstand spur) =>
        schnee == Schneestufe.Keiner ? (schnee, false) : spur switch { Spurstand.Gut => (schnee, true), Spurstand.ZuAhnen => (Schneestufe.Knoecheltief, false), _ => (schnee, false) };

    /// <summary>Kann ihn hier der Orkan umwerfen? Auf Graten immer, an ausgesetzten Stellen, wenn es steil genug zum Abrutschen ist (WETTER Punkt 1).</summary>
    public bool OrkanWirftUm(int f, DateOnly tag, double uhr) => R.WirftUmJe100 > 0 && (Felsgrat(f) || Firngrat(f) || G.Steil[f] >= R.WirftUmAb && V.Welt.Talwind.Seite(G, f) > 0) && V.Um(f, tag, uhr).AmMann == Windstufe.Orkan;

    /// <summary>
    /// Stunden zum Klettern einer Stelle ab Wert 3, für einen Kletterer mit dieser Summe. Es zählt das schwerste Feld, die Zeit läuft nach Metern (P105). Bei Fels mit Eis zählt der Anteil (P97).
    /// Nicht dabei sind drei am Seil, das Nachziehen, Sichern über das Übliche hinaus und Fehlversuche.
    /// </summary>
    public double KletterStunden(Geher wer, Stelle st, Punktstand s, Seilart art, DateOnly tag, double uhr, bool abwaerts = false, Gangart gang = Gangart.Normal, bool spur = false, double lastAnteil = 0)
    {
        int f = s.Feld, fels = G.Fels[f], eis = G.Eis[f]; double an = Eisanteil(f, tag, uhr);
        double min = 0;
        if (an < 1) min += (1 - an) * R.KletterMinuten(art, fels) * R.JahrMal(Jahr) * R.GangartZeit(gang, R.MischFels.Fels * wer.Koennen(Faehigkeit.Fels) + R.MischFels.Ausdauer * wer.Koennen(Faehigkeit.Ausdauer), G.Z[f]);
        if (an > 0)
        {
            // Ab Eiswert 5 bestimmen die Eisgeräte die Zeit, nicht das Jahr
            double geraet = eis >= R.EisgeraeteAb ? wer.Ausstattung[Teil.Eisgeraete]?.Werte.EisZeit ?? R.OhneEisgeraeteZeit : R.JahrMal(Jahr);
            double m = R.KletterMinuten(art, eis) * geraet * R.GangartZeit(gang, R.MischEis.Eis * wer.Koennen(Faehigkeit.Eis) + R.MischEis.Ausdauer * wer.Koennen(Faehigkeit.Ausdauer), G.Z[f]);
            if (IstFirn(f) || IstEis(f)) m *= R.SchneeMal(V.Schnee(tag, uhr).Stufe(f), spur); if (NochFirn(f, tag, uhr)) m *= R.FirnMal(eis, abwaerts); if (IstFirn(f) || IstEis(f)) m *= R.FlachMal(eis, abwaerts, st.LaengeM, st.Hoehenmeter);
            min += an * m;
        }
        return min / 60 * st.LaengeM / 100 * R.SummeZeit(s.Summe) * R.HoeheMal(G.Z[f], wer.Koerper.Flasche, true) * R.LastZeit(lastAnteil) * (abwaerts ? R.AbkletternZeit : 1) * wer.Koerper.Klettern.Zeit;
    }

    /// <summary>
    /// Wer mit Haken geht, nagelt nur, was er frei nicht schafft, den Rest klettert er normal (P126, EICHEN-F). Stunden je 100 m frei, unendlich wo das Feld dafür zu schwer ist.
    /// Frei heißt: leichter als die schwerste Stelle im Stück, und es klappt öfter als jedes zweite Mal. ANNAHME: Es dauert wie gesichert im Fels dieses Jahres.
    /// </summary>
    /// <param name="frei">Seine Summe an der schwersten Stelle, wenn er sie frei ginge.</param>
    public double FreiStatt(int feld, Stelle st, double frei)
    {
        if (double.IsNegativeInfinity(frei) || G.Eis[feld] >= R.EisgeraeteAb) return double.PositiveInfinity;
        int schwerste = 0; foreach (var x in st.Glieder) schwerste = Math.Max(schwerste, G.Fels[x.Feld]);
        int hier = Math.Max(3, (int)G.Fels[feld]);
        if (hier >= schwerste || R.Klappt(frei + R.Schwere(schwerste) - R.Schwere(hier)) <= R.Haken.ErlaubtBis) return double.PositiveInfinity;
        return R.KletterMinuten(Seilart.Gesichert, hier) * R.JahrMal(Jahr) / 60;
    }

    /// <summary>Stunden mit Haken, gesichert, samt Setzen. Neues Material ist schneller (P139).</summary>
    public double HakenStunden(Geher wer, Stelle st, Punktstand s, Geraet? sicherung, Geraet leitern, bool neueLinie = false, bool neuBohren = false, double frei = double.NegativeInfinity)
    {
        double je = 0; int f = s.Feld;
        foreach (var g in st.Glieder)
        {
            // Jeder Meter zählt für sich: Wo einer steckt, hängt man ihn ein, sonst schlägt man selbst
            double steckt = Steckt(g.Feld, sicherung is not null, neuBohren).Anteil;
            je += g.LaengeM / st.LaengeM * Math.Min(FreiStatt(g.Feld, st, frei), steckt * R.Haken.Stunden(0, 1) + (1 - steckt) * R.Haken.Stunden(Risse(g.Feld), sicherung?.Werte.HakenDauer ?? 1));
        }
        je = Math.Max(je, HakenMindestens(st, frei));
        return je * st.LaengeM / 100 * R.SummeZeit(s.Summe) * (leitern.Angeschlagen ? R.LeiternAltZeit : 1) * (neueLinie ? R.Haken.NeueLinie : 1) * R.HoeheMal(G.Z[f], wer.Koerper.Flasche, true) * wer.Koerper.Klettern.Zeit;
    }

    /// <summary>
    /// Stunden am Fixseil (P2). Hinauf zählt es bis 60 Grad wie Gehen bergauf mit Wert 2, steiler gilt die Zeit ohne Seil der Stelle. Hinunter geht es halb so lang.
    /// Fürs Tempo zählen Ausdauer und Kraft.
    /// </summary>
    /// <summary>Welcher Teil der Zeit am Fixseil wirklich Klettern ist. Nur den macht gute Ausdauer nicht schneller (EICHEN-D, Punkt 20).</summary>
    public double FixseilKletterAnteil(Geher wer, Stelle st)
    {
        double m = R.SeilMischung(wer.Koennen(Faehigkeit.Ausdauer), wer.Koennen(Faehigkeit.Kraft)), ganz = 0, klettern = 0;
        foreach (var g in st.Glieder)
        {
            int f = g.Feld, w = Schwerster(f); bool geht = G.Steil[f] <= R.Fixseil.SteilAb || w < 3;
            double x = geht ? R.GehStunden(m, g.LaengeM, Math.Abs(g.Hoehenmeter)) * R.BodenMal(2, Untergrund.Fest, Schneestufe.Keiner, false) * R.HoeheMal(G.Z[f], wer.Koerper.Flasche, false) : R.KletterMinuten(Seilart.OhneSeil, w) / 60 * g.LaengeM / 100 * R.HoeheMal(G.Z[f], wer.Koerper.Flasche, true);
            ganz += x; if (!geht) klettern += x;
        }
        return ganz <= 0 ? 0 : klettern / ganz;
    }
    public double FixseilStunden(Geher wer, Stelle st, DateOnly tag, double uhr, bool abwaerts, double? last = null)
    {
        double m = R.SeilMischung(wer.Koennen(Faehigkeit.Ausdauer), wer.Koennen(Faehigkeit.Kraft)), t = 0;
        // Wem die Stelle leicht fällt, der ist am Seil nicht langsamer als ohne: Er klettert einfach und hängt sich nur ein (EICHEN-H, wie beim Haken)
        // Der Wind bremst ihn am Seil genauso wie ohne (WETTER Punkt 1)
        double leicht = 1; if (st.Klettern) { var s = Summe(wer, st, tag, uhr, abwaerts); double wind = R.WindPunkte(V.Um(s.Feld, tag, uhr)), ohne = R.SummeZeit(s.Summe - wind); leicht = Math.Min(1, ohne * R.JahrMal(Jahr)) * R.SummeZeit(s.Summe) / ohne; }
        foreach (var g in st.Glieder)
        {
            int f = g.Feld, w = Schwerster(f);
            double x = G.Steil[f] <= R.Fixseil.SteilAb || w < 3 ? R.GehStunden(m, g.LaengeM, Math.Abs(g.Hoehenmeter)) * R.BodenMal(2, Untergrund.Fest, Schneestufe.Keiner, false) * R.HoeheMal(G.Z[f], wer.Koerper.Flasche, false) * R.WindGehen(V.Um(f, tag, uhr).AmMann)
                : R.KletterMinuten(Seilart.OhneSeil, w) * leicht / 60 * g.LaengeM / 100 * R.HoeheMal(G.Z[f], wer.Koerper.Flasche, true);
            t += x;
        }
        return t * (abwaerts ? R.Fixseil.HinunterMal : 1) * R.LastZeit(last ?? LastAnteil(wer, st, tag, uhr)) * wer.Koerper.Klettern.Zeit + (abwaerts ? 0 : st.Seilarbeit);
    }
}
