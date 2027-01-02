namespace MountainMaster.Kern;

/// <summary>Die Seiten beim neuen Kletterer (P311, im Prototyp ohne "Start" und Beruf, P325).</summary>
public enum NeuerSchritt { Heimat, Aussehen, Talent, Charakter }

/// <summary>Was nicht geht und warum. <see cref="Bezug"/> ist der Textschlüssel für die Lücke {bezug}.</summary>
public sealed record Einwand(NeuerSchritt Schritt, TextRef Text, string? Bezug = null)
{
    public string In(Texte t) => Bezug is null ? t.Hole(Text) : t.Hole(Text.Schluessel, new Dictionary<string, string>(Text.Werte) { ["bezug"] = t.Hole(Bezug, new Dictionary<string, string>()) });
}

public sealed class UngueltigeAngaben : Exception
{
    public IReadOnlyList<Einwand> Einwaende { get; }
    public UngueltigeAngaben(IReadOnlyList<Einwand> e) : base(string.Join("; ", e.Select(x => x.Text.ToString()))) => Einwaende = e;
}

/// <summary>
/// Der Entwurf eines neuen Kletterers. Die Oberfläche setzt die Angaben, der Kern prüft sie (<see cref="Pruefe"/>) und
/// legt erst dann den Kletterer an (<see cref="Fertig"/>). Jede Seite hat einen eigenen Würfel.
/// </summary>
public sealed class NeuerKletterer
{
    public const int NameHoechstens = 30;

    private readonly Anlage _a;
    private readonly Kartei _kartei;
    private string? _liste;

    public int Jahr { get; }

    // Heimat
    public string Land { get; private set; } = "GERMAN";
    public string Heimat { get; private set; }
    public int Alter { get; set; } = 20;
    /// <summary>Nur wirksam, wo es Sherpas gibt. Gewürfelt nach den Anteilen am Ort, der Spieler darf wählen (P310, P334).</summary>
    public bool SherpaGewaehlt { get; set; }

    // Aussehen
    public bool Frau { get; set; }
    public string Vorname { get; set; } = "";
    public string Nachname { get; set; } = "";
    public AussehenWahl Aussehen { get; set; } = new();

    // Talent
    public Talentstufe Talent { get; set; } = Talentstufe.Gut;
    public Schwerpunkt Schwerpunkt { get; set; } = Schwerpunkt.Allrounder;
    public int Punkte { get; set; } = 30;
    public byte[] Werte { get; set; } = { 3, 3, 3, 3, 3, 3, 3, 3, 3, 3 };

    // Charakter
    /// <summary>Kennungen aller gewählten Eigenschaften und Vorlieben.</summary>
    public List<string> Eigenschaften { get; } = new();

    /// <summary>Kommt der Entwurf aus einer Vorlage, zählen keine Punkte, nur die Grenzen des Talents.</summary>
    public Vorlage? Vorlage { get; private set; }

    /// <summary>Für eine einzelne Tour (P323) darf die eigene Figur auch älter sein, mit den Punkten, die Ältere in der Welt haben. In der Karriere bleibt es bei 18 bis 23 (P186).</summary>
    public bool Einzeltour { get; set; }
    /// <summary>Womit der Verschleiß gewürfelt ist, der über 50 dazugehört. 0 heißt ohne, null, dass erst beim Anlegen gewürfelt wird. Derselbe Wurf gibt in jedem Alter dasselbe Leben, nur weiter.</summary>
    public long? Verschleisswurf { get; set; }
    public bool KenntVerschleiss => Alter > _a.Verschleiss.Ab;
    public IReadOnlyList<Dauerschaden> Verschleiss => _a.Verschleiss.FuerNeue(Verschleisswurf ?? 0, Alter);
    public void WuerfleVerschleiss(Zufall r) => Verschleisswurf = r.RandRange(1L << 31) + 1;

    /// <summary>Gewürfelte Mitkletterer kommen nach den Länderanteilen (P82), der Spieler würfelt jedes Land gleich oft.</summary>
    private bool _wieAndere;

    public NeuerKletterer(Anlage anlage, Kartei kartei, int jahr = Startregeln.ErstesJahr)
    {
        _a = anlage;
        _kartei = kartei;
        Jahr = jahr;
        Heimat = anlage.Namen.Orte(Land).First();
    }

    /// <summary>Ein vollständig gewürfelter Entwurf, so geht die erste Seite auf.</summary>
    public static NeuerKletterer Gewuerfelt(Anlage anlage, Kartei kartei, Zufall r, int jahr = Startregeln.ErstesJahr, bool wieAndere = false)
    {
        var n = new NeuerKletterer(anlage, kartei, jahr) { _wieAndere = wieAndere };
        n.WuerflePerson(r, false);
        n.WuerfleTalent(r);
        n.WuerfleCharakter(r);
        return n;
    }

    /// <summary>
    /// Ein Entwurf aus einer Vorlage (P323): das Können steht fest, Talent und Charakter sind gewürfelt wie bei jedem
    /// neuen Kletterer. Ändern kann man danach alles.
    /// </summary>
    public static NeuerKletterer AusVorlage(Anlage anlage, Kartei kartei, Zufall r, Vorlage vorlage, int jahr = Startregeln.ErstesJahr, bool frau = false, bool wieAndere = false)
    {
        var n = new NeuerKletterer(anlage, kartei, jahr) { Vorlage = vorlage, _wieAndere = wieAndere };
        n.WuerflePerson(r, frau);
        n.Schwerpunkt = vorlage.Schwerpunkt;
        n.WuerfleTalent(r);
        n.WuerfleCharakter(r);
        return n;
    }

    /// <summary>
    /// Ein Hochträger (P163): entsteht wie jeder andere, mit Namen, Charakter und Aussehen. Punkte und Profil kommen aus seiner Stufe, Höhe, Kraft und Ausdauer haben einen Mindestwert.
    /// Für ihn zählen weder die Altersgrenzen der Neuen noch die Aufnahme in den Staatskader.
    /// </summary>
    internal static Kletterer AlsHochtraeger(Anlage anlage, Kartei kartei, Zufall r, Hochtraegerstufe stufe, string land, bool sherpa, int punkte, string profil, Schwerpunkt schwerpunkt, int hoehe, int kraft, int ausdauer, int jahr)
    {
        var n = new NeuerKletterer(anlage, kartei, jahr) { _hochtraeger = true };
        for (int versuch = 0; ; versuch++)
        {
            n.Alter = (int)r.RandInt(Hochtraegerregeln.AlterVon, Hochtraegerregeln.AlterBis);
            var (ort, ist) = sherpa ? (anlage.WuerfleSherpaOrt(r), true) : anlage.WuerfleHeimat(r, land);
            n.SetzeHeimat(land, ort);
            n.SherpaGewaehlt = ist ?? n.WuerfleSherpaAmOrt(r);
            if (n.WuerfleName(r)) break;
            if (versuch == 100) throw new NamenAusgegangen(n.Namensliste);
        }
        n.WuerfleAussehen(r);
        double[] anteile = { n.Sherpa ? 0 : 40, 30, 20, 9, 1 };
        n.Talent = r.Choices(Enum.GetValues<Talentstufe>(), anteile)[0];
        n.Schwerpunkt = schwerpunkt; n.Punkte = punkte;
        var hoechstens = Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(i => n.Hoechstwert((Faehigkeit)i)).ToArray();
        var mindestens = Enumerable.Repeat(1, Begriffe.AnzahlFaehigkeiten).ToArray(); mindestens[(int)Faehigkeit.Hoehe] = hoehe; mindestens[(int)Faehigkeit.Kraft] = kraft; mindestens[(int)Faehigkeit.Ausdauer] = ausdauer;
        n.Werte = Profile.Verteile(r, punkte, Profile.Gewichte(profil), hoechstens, mindestens);
        n.WuerfleCharakter(r);
        var k = n.Fertig(kartei, r);
        k.Hochtraeger = stufe;
        return Teams.MitEigenemGesicht(anlage, k, r);
    }
    private bool _hochtraeger;

    /// <summary>Heimat, Name und Aussehen. Sind am Ort alle Namen vergeben, wird eine andere Heimat gewürfelt.</summary>
    private void WuerflePerson(Zufall r, bool frau)
    {
        Frau = frau;
        for (int versuch = 0; ; versuch++)
        {
            WuerfleHeimat(r);
            if (WuerfleName(r)) break;
            if (versuch == 100) throw new NamenAusgegangen(Namensliste);
        }
        WuerfleAussehen(r);
    }

    /// <summary>Trägt den Namen schon jemand? Die Vorgefertigten gibt es in jeder Welt.</summary>
    private bool Vergeben(string name) => _kartei.Namen.Contains(name) || _a.Figurennamen.Contains(name);

    public void SetzeHeimat(string land, string ort)
    {
        if (land != Land || ort != Heimat) _liste = null;
        Land = land;
        Heimat = ort;
    }

    private bool HeimatGibtEs => _a.Namen.GibtOrt(Land, Heimat);

    /// <summary>Kann man hier Sherpa sein?</summary>
    public bool SherpaMoeglich => HeimatGibtEs && _a.Namen.Anteile(Land, Heimat, Math.Max(Startregeln.ErstesJahr, Jahr - Alter + 18)).ContainsKey(Namen.Sherpa);
    public bool Sherpa => SherpaGewaehlt && SherpaMoeglich;

    /// <summary>Die Namensliste: bei Sherpas die ihre, sonst die zuletzt gewürfelte, sonst die häufigste am Ort.</summary>
    public string Namensliste
    {
        get
        {
            if (Sherpa) return Namen.Sherpa;
            if (_liste is not null && _liste != Namen.Sherpa) return _liste;
            if (!HeimatGibtEs) return "DEUTSCH";
            return _a.Namen.Anteile(Land, Heimat, Math.Max(Startregeln.ErstesJahr, Jahr - Alter + 18))
                .Where(x => x.Key != Namen.Sherpa).OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).First().Key;
        }
        internal set => _liste = value;          // aus dem Spielstand oder von dem, den man ändert (FIX-13, Fund 116)
    }

    /// <summary>Welches Alter geht: beim eigenen neuen Kletterer 18 bis 23, bei einer einzelnen Tour bis 80, bei Vorlagen 20 bis 80, Elite ab 25.</summary>
    public IReadOnlyList<int> AlterWahl => Vorlage is null ? Einzeltour ? Startregeln.AlterEinzeltour(Land, Jahr) : Startregeln.Alter(Land, Jahr) : Startregeln.AlterNachVorlage(Land, Jahr, Vorlage.Stufe);

    public IReadOnlyList<int> PunkteWahl => Alter > Startregeln.AlterBis && Einzeltour ? Startregeln.PunkteAeltere(Alter).Where(p => p <= Hoechstpunkte(p)).ToArray() : Startregeln.Punkte(Land, Sherpa, Alter, Jahr);
    /// <summary>So viele Punkte lassen sich mit diesem Talent überhaupt ausgeben.</summary>
    private int Hoechstpunkte(int punkte)
    {
        var w = Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(i => Startregeln.Hoechstwert(punkte, Talent, Schwerpunkt, (Faehigkeit)i)).ToArray(); while (!Hoechstwerte.Passt(Talent, Schwerpunkt, w.Select(x => (byte)x).ToArray()) && w.Max() >= 9) w[Array.IndexOf(w, w.Max())] = 8;
        return w.Sum(Startregeln.Kosten);
    }
    public int Hoechstwert(Faehigkeit f) =>
        Vorlage is null ? Startregeln.Hoechstwert(Punkte, Talent, Schwerpunkt, f) : Hoechstwerte.Fuer(Talent, Schwerpunkt, f);
    /// <summary>Die Werte der Vorlage. Das Alter zieht erst beim Benutzen davon ab.</summary>
    public byte[] Vorlagenwerte() => Vorlage!.Werte().Select(w => (byte)w).ToArray();
    public int PunkteVerbraucht => Startregeln.Kosten(Werte);

    /// <summary>Was das Spiel vor dem Start deutlich sagt (P186).</summary>
    public IEnumerable<TextRef> Hinweise()
    {
        if (Startregeln.Staatskader(Land, Jahr)) yield return TextRef.Von("kletterer.hinweis_staatskader");
    }

    // ---- Zufall je Seite ---------------------------------------------------------------------------------------------

    /// <summary>Land, Ort und Alter. Der Spieler bekommt jedes Land mit gleicher Chance, der Ort nach P82.</summary>
    public void WuerfleHeimat(Zufall r)
    {
        string land = _wieAndere ? _a.WuerfleLandNachAnteil(r, Jahr) : r.Choice(_a.Laender.Where(l => Startregeln.Aufnahme(l, Jahr)).ToList());
        var (ort, sherpa) = _a.WuerfleHeimat(r, land);
        SetzeHeimat(land, ort);
        Alter = r.Choice(AlterWahl.Where(a => a <= Startregeln.VorlageAlterBis).ToList());      // wählen kann man alles, gewürfelt wird niemand über 40
        SherpaGewaehlt = sherpa ?? WuerfleSherpaAmOrt(r);
    }

    private bool WuerfleSherpaAmOrt(Zufall r)
    {
        var anteile = _a.Namen.Anteile(Land, Heimat, Math.Max(Startregeln.ErstesJahr, Jahr - Alter + 18));
        return anteile.TryGetValue(Namen.Sherpa, out double s) && r.Random() * anteile.Values.Sum() < s;
    }

    /// <summary>
    /// Ein Name aus der Heimat. Nie einer, den schon jemand trägt. Sind alle vergeben, bleibt der alte Name stehen und
    /// es kommt false.
    /// </summary>
    public bool WuerfleName(Zufall r)
    {
        long zahl = r.RandRange(1L << 31);
        int geboren = Jahr - Alter;
        _liste = Sherpa ? Namen.Sherpa : _a.Namen.Kultur(zahl, Land, Heimat, geboren, l => l != Namen.Sherpa);
        try
        {
            var n = _a.Namen.Wuerfle(zahl, _liste, Frau, geboren, Land, Vergeben);
            Vorname = n.Vorname;
            Nachname = n.Nachname;
            return true;
        }
        catch (NamenAusgegangen)
        {
            return false;
        }
    }

    public void WuerfleAussehen(Zufall r) => Aussehen = _a.WuerfleAussehen(r, Namensliste, Frau, Jahr);

    /// <summary>Stufe, Schwerpunkt, Punkte und wie sie verteilt sind.</summary>
    public void WuerfleTalent(Zufall r)
    {
        Talent = _a.WuerfleTalentstufe(r, Land, Sherpa, Alter, Jahr);
        if (Vorlage is not null) { Werte = Vorlagenwerte(); return; }
        Schwerpunkt = _a.Eigenschaften.WuerfleSchwerpunkt(r, Startregeln.TalentRegion(Land, Namensliste));
        Punkte = Alter > Startregeln.AlterBis && Einzeltour ? r.Choices(PunkteWahl, PunkteWahl.Select(p => Startregeln.AnteilAeltere(p, Alter)).ToList())[0] : _a.WuerflePunkte(r, Land, Sherpa, Alter, Jahr);
        VerteilePunkte(r);
    }

    /// <summary>Verteilt die gewählten Punkte nach einem Profil, das zu Region und Talent passt.</summary>
    public void VerteilePunkte(Zufall r)
    {
        if (Vorlage is not null) { Werte = Vorlagenwerte(); return; }
        string profil = _a.Profile.Wuerfle(r, Startregeln.ProfilRegion(Land, Heimat), Schwerpunkt);
        var grenzen = Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(i => Hoechstwert((Faehigkeit)i)).ToArray();
        Werte = Profile.Verteile(r, Punkte, Profile.Gewichte(profil), grenzen);
    }

    /// <summary>Körper, Charakter und Vorlieben, wie sie jeder andere beim Entstehen bekommt (P206).</summary>
    public void WuerfleCharakter(Zufall r)
    {
        var e = _a.Eigenschaften;
        Eigenschaften.Clear();
        Eigenschaften.AddRange(e.Wuerfle(r, Startregeln.TalentRegion(Land, Namensliste), Schwerpunkt).Select(nr => e[nr].Code));
    }

    /// <summary>Der Würfel fürs Talent darf die Figur nicht ungültig machen: Was nur zum Felstalent passt, wird gegen eine andere Eigenschaft derselben Art getauscht (WM-FUNDE 2, S F41).</summary>
    public void TauscheUnpassende(Zufall r)
    {
        var e = _a.Eigenschaften; if (Schwerpunkt == Schwerpunkt.FelsBigWall) return;
        foreach (string code in Eigenschaften.Where(c => e.Finde(c) is { } x && e.NurMitFelstalent(x)).ToArray())
        {
            var art = e.Finde(code)!.Art; Eigenschaften.Remove(code); var hat = Eigenschaften.Select(e.Finde).Where(x => x is not null).ToList();
            var frei = e.Alle.Where(x => x.Art == art && x.Code != "NO_CLIMBING" && x.Code != code && !Eigenschaften.Contains(x.Code) && !e.NurMitFelstalent(x) && !hat.Any(h => e.Gegensatz(h!, x))).ToArray();
            if (frei.Length > 0) Eigenschaften.Add(r.Choice(frei).Code);
        }
    }

    // ---- Prüfen --------------------------------------------------------------------------------------------------------

    public List<Einwand> Pruefe()
    {
        var l = new List<Einwand>();
        PruefeHeimat(l);
        PruefeName(l);
        PruefeAussehen(l);
        PruefeTalent(l);
        PruefeCharakter(l);
        return l;
    }

    private void PruefeHeimat(List<Einwand> l)
    {
        void Nein(TextRef t) => l.Add(new Einwand(NeuerSchritt.Heimat, t));
        if (!_a.Laender.Contains(Land)) { Nein(TextRef.Von("kletterer.fehler_land")); return; }
        if (!HeimatGibtEs) Nein(TextRef.Von("kletterer.fehler_ort"));
        if (_hochtraeger) return;
        if (!Startregeln.Aufnahme(Land, Jahr)) Nein(TextRef.Von("kletterer.fehler_china_zu"));
        else if (!AlterWahl.Contains(Alter))
        {
            var a = AlterWahl;
            Nein(TextRef.Von("kletterer.fehler_alter", ("von", a[0]), ("bis", a[^1])));
        }
    }

    /// <summary>Den Namen wählt man gleich im ersten Schritt.</summary>
    private void PruefeName(List<Einwand> l)
    {
        void Nein(string schluessel) => l.Add(new Einwand(NeuerSchritt.Heimat, TextRef.Von(schluessel)));
        string vor = Vorname.Trim(), nach = Nachname.Trim();
        if (vor.Length == 0) Nein("kletterer.fehler_vorname");
        else if (!NameGehtSo(vor) || (nach.Length > 0 && !NameGehtSo(nach))) Nein("kletterer.fehler_name_zeichen");
        else
        {
            string ganz = (vor + " " + nach).Trim();
            if (Vergeben(ganz)) Nein("kletterer.fehler_name_vergeben");
            else if (_a.Namen.Echt(ganz)) Nein("kletterer.fehler_name_echt");
        }
    }

    private void PruefeAussehen(List<Einwand> l)
    {
        void Nein(string schluessel) => l.Add(new Einwand(NeuerSchritt.Aussehen, TextRef.Von(schluessel)));
        var w = Aussehen;
        if (!_a.GibtGesicht(w.Typ, Frau, w.Gesicht)) Nein("kletterer.fehler_gesicht");
        if (!_a.Frisuren(Frau, Jahr).Contains(w.Frisur)) Nein("kletterer.fehler_frisur");
        if (!_a.Haarfarben.Contains(w.Haarfarbe)) Nein("kletterer.fehler_haarfarbe");
        if (!AussehenWahl.Baerte.Contains(w.Bart) || (Frau && w.Bart.Length > 0)) Nein("kletterer.fehler_bart");
        if (!AussehenWahl.Koepfe.Contains(w.Kopf)) Nein("kletterer.fehler_kopf");
    }

    private static bool NameGehtSo(string n) => n.Length <= NameHoechstens && char.IsLetter(n[0]) && n.All(c => char.IsLetter(c) || c is ' ' or '-' or '\'' or '’' or '.');

    private void PruefeTalent(List<Einwand> l)
    {
        void Nein(TextRef t, string? bezug = null) => l.Add(new Einwand(NeuerSchritt.Talent, t, bezug));
        if (!Enum.IsDefined(Talent) || !Enum.IsDefined(Schwerpunkt)) { Nein(TextRef.Von("kletterer.fehler_talent")); return; }
        if (!_hochtraeger && !Startregeln.TalentErlaubt(Land, Jahr, Talent, Alter)) Nein(TextRef.Von("kletterer.fehler_talent_kader"));
        if (Vorlage is null && !_hochtraeger && !PunkteWahl.Contains(Punkte)) { Nein(TextRef.Von("kletterer.fehler_punkte", ("punkte", Punkte))); return; }
        if (Werte.Length != Begriffe.AnzahlFaehigkeiten) { Nein(TextRef.Von("kletterer.fehler_talent")); return; }
        bool werteGehen = true;
        for (int i = 0; i < Werte.Length; i++)
        {
            var f = (Faehigkeit)i;
            if (Werte[i] < 1 || Werte[i] > Hoechstwert(f))
            {
                Nein(TextRef.Von("kletterer.fehler_wert", ("max", Hoechstwert(f))), Bezeichnungen.Schluessel(f));
                werteGehen = false;
            }
        }
        if (!werteGehen) return;
        if (!Hoechstwerte.Passt(Talent, Schwerpunkt, Werte)) Nein(TextRef.Von("kletterer.fehler_neunen", ("max", Hoechstwerte.AllrounderEliteNeunen)));
        if (Vorlage is null && PunkteVerbraucht != Punkte) Nein(TextRef.Von("kletterer.fehler_summe", ("ist", PunkteVerbraucht), ("soll", Punkte)));
    }

    private void PruefeCharakter(List<Einwand> l)
    {
        void Nein(TextRef t, string? bezug = null) => l.Add(new Einwand(NeuerSchritt.Charakter, t, bezug));
        var e = _a.Eigenschaften;
        var hat = new List<Eigenschaft>();
        foreach (string code in Eigenschaften)
        {
            var x = e.Finde(code);
            if (x is null || code == "NO_CLIMBING" || hat.Contains(x)) Nein(TextRef.Von("kletterer.fehler_eigenschaft"));
            else hat.Add(x);
        }
        foreach (var x in hat)
            if (e.NurMitFelstalent(x) && Schwerpunkt != Schwerpunkt.FelsBigWall)
                Nein(TextRef.Von("kletterer.fehler_nur_fels"), Bezeichnungen.Schluessel(x));
        for (int i = 0; i < hat.Count; i++)
            for (int j = i + 1; j < hat.Count; j++)
                if (e.Gegensatz(hat[i], hat[j])) Nein(TextRef.Von("kletterer.fehler_gegensatz"), Bezeichnungen.Schluessel(hat[j]));
        int Zahl(EigenschaftArt art) => hat.Count(x => x.Art == art);
        if (Zahl(EigenschaftArt.Charakter) is < Startregeln.CharakterVon or > Startregeln.CharakterBis)
            Nein(TextRef.Von("kletterer.fehler_charakter", ("von", Startregeln.CharakterVon), ("bis", Startregeln.CharakterBis)));
        if (Zahl(EigenschaftArt.Koerper) > Startregeln.KoerperHoechstens) Nein(TextRef.Von("kletterer.fehler_koerper", ("max", Startregeln.KoerperHoechstens)));
        if (Zahl(EigenschaftArt.Mag) > Startregeln.MagHoechstens) Nein(TextRef.Von("kletterer.fehler_mag", ("max", Startregeln.MagHoechstens)));
        if (Zahl(EigenschaftArt.MachtNie) > Startregeln.MachtNieHoechstens) Nein(TextRef.Von("kletterer.fehler_nie", ("max", Startregeln.MachtNieHoechstens)));
        if (Zahl(EigenschaftArt.Gegend) > Startregeln.GegendHoechstens) Nein(TextRef.Von("kletterer.fehler_gegend", ("max", Startregeln.GegendHoechstens)));
    }

    // ---- Anlegen -------------------------------------------------------------------------------------------------------

    /// <summary>Wer geändert wird, behält seinen Tag. Ein anderes Alter verschiebt nur das Jahr.</summary>
    internal DateOnly? Geburtstag { get; set; }
    /// <summary>An diesem Tag ist er so alt, wie es dasteht. Ohne Angabe am 1. Januar seines Jahrs.</summary>
    internal DateOnly? Stichtag { get; set; }
    /// <summary>Legt den Kletterer an. Passt etwas nicht, kommt <see cref="UngueltigeAngaben"/> und nichts ändert sich.</summary>
    public Kletterer Fertig(Kartei kartei, Zufall r)
    {
        if (!ReferenceEquals(kartei, _kartei)) throw new InvalidOperationException("Der Entwurf gehört zu einer anderen Kartei");
        var einwaende = Pruefe();
        if (einwaende.Count > 0) throw new UngueltigeAngaben(einwaende);

        // Am 1. Januar ist man so alt wie gewählt. Der Tag ist gewürfelt.
        var tag = Stichtag ?? new DateOnly(Jahr, 1, 1); var spaet = tag.AddYears(-Alter); var frueh = spaet.AddYears(-1).AddDays(1);
        var k = new Kletterer
        {
            Vorname = Vorname.Trim(), Nachname = Nachname.Trim(), Frau = Frau,
            Geburtstag = Geburtstag is { } g ? g.AddYears(spaet.Year - g.Year + (g.DayOfYear == 1 ? 0 : -1)) : DateOnly.FromDayNumber((int)r.RandInt(frueh.DayNumber, spaet.DayNumber)),
            Land = Land, Heimat = Heimat, Namensliste = Namensliste,
            Talent = Talent, Schwerpunkt = Schwerpunkt, Koennen = (byte[])Werte.Clone(),
            Eigenschaften = Eigenschaften.Select(c => _a.Eigenschaften.Finde(c)!.Nr).ToList(),
            Zahl = _a.Gesicht(Aussehen.Typ, Frau, Aussehen.Gesicht).Zahl,
            Wahl = Aussehen,
            Entstanden = Jahr,
        };
        k.Miene = _a.Gesichter.Miene(k.Zahl, Eigenschaften, Gesichter.Jahrzehnt(Jahr));
        // Wer über 50 ist, hat schon ein Leben hinter sich
        if (KenntVerschleiss) { if (Verschleisswurf is null) WuerfleVerschleiss(r); (k.Verschleisswurf, k.Verschleiss) = (Verschleisswurf, Verschleiss); }
        return kartei.Nimm(k);
    }
}
