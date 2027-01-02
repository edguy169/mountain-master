using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Bewegung;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

// Wer mitgeht, dazu weitere Teams (P323, P328, P334), und das Profil
public sealed partial class Spielwerte
{
    private TeamStand Gezeigt => _z.Teams[Math.Clamp(_z.GezeigtesTeam, 0, _z.Teams.Count - 1)];
    private bool Eigenes => _z.GezeigtesTeam == 0;
    private const int HoechstensLeute = 20, HoechstensTeams = 6;           // so viele Kletterer hat die größte Belagerung (P29). Sechs Teams sind eine Annahme, mehr passen nicht nebeneinander

    public JsonObject Team()
    {
        Sicher(); var t = Gezeigt; int leeres = _z.Teams.FindIndex(x => x.Leute.Count == 0);
        return new JsonObject
        {
            ["teams"] = _z.Teams.Count < 2 ? new JsonArray() : Texteliste(_z.Teams.Select((_, i) => i == 0 ? T("seite.spiel_eigenes_team") : T("seite.spiel_team_nr", ("nr", i + 1)))),
            ["gezeigt"] = _z.GezeigtesTeam,
            ["ziel"] = Eigenes ? new JsonArray() : Liste(_z.BergOffen ? new[] { Bergauswahl(Berg, Berge(Gebiet)), Ausgangszeile() } : new[] { Bergzeile(Zielberg(t), Berge(Gebiet)), Zeile("route", "seite.ziel_route", Routenname(t.Route) ?? "", Routen(Zielberg(t)).Select(r => Routenname(r.Id) ?? r.Name), Routen(Zielberg(t)).ToList().FindIndex(r => r.Id == t.Route)) }),
            ["leute"] = Liste(t.Leute.Select((n, i) =>
            {
                var k = K(n); bool ich = Eigenes && i == 0; int woher = _z.Woher.GetValueOrDefault(n);
                return new JsonObject
                {
                    ["nr"] = i, ["name"] = k.Name, ["wer"] = T(ich ? "seite.spiel_du" : "seite.spiel_alter_ort", ("alter", k.Alter(Anfang)), ("ort", Ortsname(k.Heimat))),
                    ["woher"] = woher == 0 ? T("seite.spiel_selbst_erstellt") : T(woher > 0 ? "seite.spiel_aus_vorlage" : "seite.spiel_gewuerfelt", ("vorlage", ImSatz(T(Bezeichnungen.Schluessel((Vorlagenstufe)Math.Abs(woher)))))),
                    ["ich"] = ich, ["leitet"] = WaehltLeiter && n == Leiternummer, ["kann_leiten"] = WaehltLeiter && n != Leiternummer, ["werte"] = Faehigkeitsliste(k), ["gesicht"] = Gesicht(k),
                };
            })),
            ["abenteuer"] = IstAbenteuer, ["vorlage"] = T(Bezeichnungen.Schluessel(Stufen[_z.Vorlage])), ["stufenwahl"] = _z.StufeFest ? T("seite.team_stufe_fest", ("vorlage", T(Bezeichnungen.Schluessel(Stufen[_z.Vorlage])))) : T("seite.team_stufe_passend"), ["kann_weiter"] = leeres < 0, ["grund"] = leeres < 0 ? "" : T("seite.spiel_team_leer", ("nr", leeres + 1)),
        };
    }
    /// <summary>Einen Leiter gibt es nur bei einer Expedition mit Lagern und mehr als einem Menschen.</summary>
    private bool WaehltLeiter => Eigenes && !IstAbenteuer && Kind is null && Lehre is null && MitLagern && _z.Teams[0].Leute.Count > 1;
    private int Leiternummer => _z.Teams[0].Leute.Contains(_z.Leitet) ? _z.Leitet : _z.Teams[0].Leute[0];
    public void LeiterWaehlen(int nr) { if (!_t.Laeuft && WaehltLeiter && nr >= 0 && nr < _z.Teams[0].Leute.Count) _z.Leitet = _z.Teams[0].Leute[nr]; }
    private static readonly Vorlagenstufe[] Stufen = Enum.GetValues<Vorlagenstufe>();
    private Reiseberg Zielberg(TeamStand t) => ReferenceEquals(t, _z.Teams[0]) ? Berg : Gebiet.Berge.FirstOrDefault(b => b.Id == t.Berg) ?? Berg;

    public void TeamZeigen(int team) { if (team >= 0 && team < _z.Teams.Count) _z.GezeigtesTeam = team; }
    public void TeamDazu() { Sicher(); if (_t.Laeuft || IstAbenteuer || _z.Teams.Count >= HoechstensTeams) return; var t = new TeamStand { Berg = _z.Berg }; PasseZielAn(t); _z.Teams.Add(t); _z.GezeigtesTeam = _z.Teams.Count - 1; }
    public void TeamWeg() { if (Eigenes || _t.Laeuft) return; foreach (int n in Gezeigt.Leute.ToArray()) Weg(Gezeigt, n); _z.Teams.RemoveAt(_z.GezeigtesTeam); _z.GezeigtesTeam = 0; }
    public void TeamZielAendern(string zeile, int richtung)
    {
        if (Eigenes || _t.Laeuft) return; var t = Gezeigt; if (zeile == "berg") { t.Berg = Naechstes(Berge(Gebiet), Zielberg(t), richtung).Id; t.Route = Routen(Zielberg(t))[0].Id; } else if (zeile == "route" && Routen(Zielberg(t)) is var r) t.Route = r[Kreis(Math.Max(0, r.ToList().FindIndex(x => x.Id == t.Route)), richtung, r.Count)].Id;
    }

    /// <summary>Alle neu, passend zur Route, so viele wie der Stil üblicherweise hat (P29). Man selbst bleibt.</summary>
    public void TeamWuerfeln()
    {
        Sicher(); if (_t.Laeuft && !_t.Umbesetzen) return; var t = Gezeigt; foreach (int n in t.Leute.Skip(Eigenes ? 1 : 0).ToArray()) Weg(t, n); if (Eigenes) SchickeGeparkteHeim(); if (Eigenes && Allein && !IstAbenteuer) SetzeStil(Expeditionsart.Alpinstil);
        var (von, bis) = !Eigenes || IstAbenteuer ? (2, 4) : _z.Stil switch { Expeditionsart.Belagerung => (8, 12), Expeditionsart.Unterstuetzt => (2, 8), Expeditionsart.Selbststaendig => (2, 6), _ => (2, 4) };
        int zahl = (int)W.RandInt(von, bis) - (Eigenes ? 1 : 0); foreach (var k in Gewuerfelt(t, zahl, WuerfelStufe)) Nimm(t, k, -(WuerfelStufe is { } f ? (int)f : VorlageVon(k)));
    }
    private static int VorlageVon(Kletterer k) => k.Koennen.Max() + (k.Schwerpunkt == Schwerpunkt.Allrounder ? 1 : 0) is var s ? Math.Clamp(s, (int)Vorlagenstufe.Amateur, (int)Vorlagenstufe.Elite) : 0;

    /// <summary>Leute, die zur Route passen (P334). Ist die Gegend schon betreten, sieht der Kern dafür die ganze Route an, sonst zählt ihre schwerste Stelle.</summary>
    private List<Kletterer> Gewuerfelt(TeamStand t, int zahl, Vorlagenstufe? stufe)
    {
        if (IstAbenteuer) return AbenteuerGewuerfelt(zahl, stufe); return stufe is null && ReferenceEquals(t, _z.Teams[0]) && Pruefer(t) is { } traut ? MitZutrauen(t, zahl, traut) : Passende(t, zahl, stufe);
    }
    /// <summary>Ob sich einer die gewählte Route mit ihm zutraut, null mit Lagern, dort teilt der Leiter ein, und solange die Route nicht feststeht. Vor der Seite Team wird dafür noch nichts geladen.</summary>
    private Func<Kletterer, bool>? Pruefer(TeamStand t)
    {
        if (!_z.TeamGesehen || MitLagern || _t.Laeuft || _z.ErstAnsehen || t.Leute.Count == 0 || !Betritt() || _kern.Gelaende?.Ordner != _z.Gebiet || Planlinie is not { } plan) return null;
        // Gewürfelte Partner trauen sich die gewählte Route zu (P334). Wird sie danach geändert, dürfen sie immer noch absagen (P182)
        var linie = _kern.Ansicht.LinieAus(plan); var wann = Anfang.ToDateTime(new TimeOnly(9, 0)); var teile = new[] { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, Teil.Nachzug, Teil.Trittleitern, "biwaksack", "schlafsack", "schlafplatz" }; var gp = _kern.Gruppenplan; var packt = Ausstattung.Neueste(_kern.Welt!.Jahr, teile);
        Mitglied Als(int nr, bool ich) => _kern.MitgliedMit(new Spielkern.Rucksack(nr, packt, 7.5, 0), ich); var ideeVon = Als(t.Leute[0], true);
        var traut = gp.Zutrauen(ideeVon, linie, wann, !_z.Frei); return k => traut(Als(k.Nummer, false));
    }
    /// <summary>Findet sich für den Ersten auch nach allen Versuchen niemand, will diese Route keiner gehen. Für die anderen wird dann nicht noch einmal so lange gesucht (EICHEN-Q, das Würfeln dauerte bis zu drei Sekunden).</summary>
    private List<Kletterer> MitZutrauen(TeamStand t, int zahl, Func<Kletterer, bool> traut)
    {
        var l = new List<Kletterer>(); bool niemand = false; foreach (var k in Passende(t, zahl, null)) { if (niemand) { l.Add(k); continue; } var neu = BisSichEinerTraut(t, k, traut); niemand = !traut(neu); l.Add(neu); } return l;
    }
    private Kletterer BisSichEinerTraut(TeamStand t, Kletterer k, Func<Kletterer, bool> traut)
    {
        int s = VorlageVon(k); for (int i = 1; i <= Partnerversuche && !traut(k); i++) { _kern.Kartei.Entferne(k); if (i % HoehereStufeNach == 0) s = Math.Max(s, Math.Min(s + 1, (int)Vorlagenstufe.ImLandVorn)); k = Passende(t, 1, (Vorlagenstufe)s)[0]; } return k;
    }
    /// <summary>Das Team, das am Anfang dasteht, ist gewürfelt, bevor es ein Ziel gibt. Geht es zum ersten Mal zur Seite Team, wird jeder ausgetauscht, der sich die Route nicht zutraut. Danach kennt er sie, und wer nicht mitwill, sagt ab.</summary>
    public void TeamZurRoute()
    {
        if (_z.TeamGesehen || _z.Bewaehrt || IstAbenteuer || _t.Laeuft || _z.Teams.Count == 0) return; _z.TeamGesehen = true; var t = _z.Teams[0]; if (t.Leute.Count < 2 || Pruefer(t) is not { } traut) return;
        for (int i = 1; i < t.Leute.Count; i++) if (_z.Woher.GetValueOrDefault(t.Leute[i]) < 0 && _kern.Kartei.Finde(t.Leute[i]) is { } k && !traut(k)) { Weg(t, k.Nummer); var neu = BisSichEinerTraut(t, Passende(t, 1, null)[0], traut); t.Leute.Insert(i, neu.Nummer); _z.Woher[neu.Nummer] = -VorlageVon(neu); }
    }
    /// <summary>ANNAHME: So oft wird höchstens neu gewürfelt, und traut es sich nach so vielen auf dieser Stufe keiner zu, kommt die nächste.</summary>
    private const int Partnerversuche = 75, HoehereStufeNach = 12;
    private List<Kletterer> Passende(TeamStand t, int zahl, Vorlagenstufe? stufe)
    {
        var route = ReferenceEquals(t, _z.Teams[0]) ? Zielroute : Zielberg(t).Routen.FirstOrDefault(r => r.Id == t.Route);
        if (route is not null && _kern.Gelaende?.Ordner == _z.Gebiet && _kern.Welt?.Jahr.Jahr == _z.Jahr) return _kern.Zufallsteam(route.Id, zahl, _z.Jahr, stufe, _z.Frei);
        return Teams.Gewuerfelt(_kern.Anlage, _kern.Kartei, W, Verlangt(t), zahl, _z.Jahr, stufe);
    }
    private Anspruch Verlangt(TeamStand t)
    {
        var b = Zielberg(t); var route = ReferenceEquals(t, _z.Teams[0]) ? Zielroute : b.Routen.FirstOrDefault(r => r.Id == t.Route); if (route is not null) return Anspruch.Aus(route, b.Hoehe, _z.Frei);
        // Eine eigene Linie: was auf ihren Feldern steht, sonst die leichteste Route am Berg
        if (_kern.Gelaende is { } g && g.Ordner == _z.Gebiet && _z.Linien.Gewaehlt is { } l) return Anspruch.Aus(l.Felder.Max(f => g.Fels[f]), l.Felder.Max(f => g.Eis[f]), b.Hoehe); return Anspruch.Aus(Routen(b)[0], b.Hoehe, _z.Frei);
    }

    /// <summary>Die Stufe für "Random", null heißt passend zur Route (P334).</summary>
    private Vorlagenstufe? WuerfelStufe => _z.StufeFest ? Stufen[_z.Vorlage] : null;
    public void StufeUmschalten() => _z.StufeFest = !_z.StufeFest;
    public void VorlageAendern(int richtung) => _z.Vorlage = Kreis(_z.Vorlage, richtung, Stufen.Length);
    public void AusVorlage() { Sicher(); Dazu(Gezeigt, false); }
    public void GewuerfeltDazu() { Sicher(); Dazu(Gezeigt, true); }
    private void Dazu(TeamStand t, bool gewuerfelt)
    {
        if (_t.Laeuft && !_t.Umbesetzen || t.Leute.Count >= HoechstensLeute) return; var k = Gewuerfelt(t, 1, gewuerfelt ? WuerfelStufe : Stufen[_z.Vorlage])[0]; Nimm(t, k, !gewuerfelt ? (int)Stufen[_z.Vorlage] : -(WuerfelStufe is { } f ? (int)f : VorlageVon(k)));
    }
    private void Nimm(TeamStand t, Kletterer k, int woher) { t.Leute.Add(k.Nummer); _z.Woher[k.Nummer] = woher; if (ReferenceEquals(t, _z.Teams[0]) && t.Leute.Count > 1 && Allein) { SchickeGeparkteHeim(); SetzeStil(Expeditionsart.Alpinstil); } }
    private void Weg(TeamStand t, int nummer) { if (!t.Leute.Remove(nummer)) return; if (_t.Umbesetzen && _t.TeamVorher.Contains(nummer)) return; _z.Woher.Remove(nummer); if (_kern.Kartei.Finde(nummer) is { } k) _kern.Kartei.Entferne(k); }

    public void PersonWeg(int nr) { if (_t.Laeuft && !_t.Umbesetzen || nr < 0 || nr >= Gezeigt.Leute.Count || nr == 0 && Eigenes) return; Weg(Gezeigt, Gezeigt.Leute[nr]); }     // sich selbst kann man nicht wegschicken

    // ---- Profil -------------------------------------------------------------------------------------------------------------------

    public void ProfilWaehlen(int nr) { _t.ProfilVon = 0; if (nr >= 0 && nr < Gezeigt.Leute.Count) _z.Profil = Gezeigt.Leute[nr]; }
    public void EigenesProfil() => _t.ProfilVon = _t.Ich;
    private Kletterer Profilperson { get { int n = _t.Laeuft && _t.ProfilVon > 0 ? _t.ProfilVon : _z.Profil; return _kern.Kartei.Finde(n) is { } k && _z.Teams.Any(t => t.Leute.Contains(n)) ? k : K(_z.Teams[0].Leute[0]); } }

    public JsonObject Profil()
    {
        Sicher(); var k = Profilperson; var e = _kern.Eigenschaften; JsonArray Von(params EigenschaftArt[] arten) => Texteliste(k.Eigenschaften.Select(n => e[n]).Where(x => arten.Contains(x.Art)).Select(x => T(Bezeichnungen.Schluessel(x))));
        return new JsonObject
        {
            ["name"] = k.Name, ["wer"] = T("seite.spiel_alter_aus", ("alter", k.Alter(Heute)), ("ort", Ortsname(k.Heimat))),
            ["angaben"] = Liste(new[] { new JsonObject { ["name"] = T("seite.profil_talent"), ["wert"] = T(Bezeichnungen.Schluessel(k.Talent)) }, new JsonObject { ["name"] = T("seite.profil_schwerpunkt"), ["wert"] = T(Bezeichnungen.Schluessel(k.Schwerpunkt)) } }.Concat(k.Verschleiss.Count == 0 ? Array.Empty<JsonObject>() : new[] { new JsonObject { ["name"] = T("seite.talent_verschleiss"), ["wert"] = Verschleisstext(k.Verschleiss) } })),
            ["gesicht"] = Gesicht(k.Nummer), ["werte"] = Faehigkeitsliste(k),
            ["gruppen"] = Liste(new[]
            {
                new JsonObject { ["name"] = T("seite.charakter_charakter"), ["eigenschaften"] = Von(EigenschaftArt.Charakter) }, new JsonObject { ["name"] = T("seite.charakter_koerper"), ["eigenschaften"] = Von(EigenschaftArt.Koerper) },
                new JsonObject { ["name"] = T("seite.charakter_vorlieben"), ["eigenschaften"] = Von(EigenschaftArt.Mag, EigenschaftArt.MachtNie, EigenschaftArt.Gegend) },
            }),
            ["kann_aendern"] = !_t.Laeuft && _t.Bericht is null,
        };
    }
}
