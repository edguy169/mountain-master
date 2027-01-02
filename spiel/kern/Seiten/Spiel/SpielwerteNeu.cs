using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Spiel;

// New climber in vier Schritten (P186, P311, P323). Gerechnet und geprüft wird im Entwurf des Kerns
public sealed partial class Spielwerte
{
    private NeuerKletterer? _neu; private int _neuNummer, _neuStufe; private bool _nameSelbst;      // selbst geschrieben: Eine andere Heimat würfelt ihn nicht weg
    private NeuerKletterer Neu { get { if (_neu is null) NeuBeginnen(); return _neu!; } }

    public void NeuBeginnen() { Sicher(); _neu = _kern.NeuerKletterer(_z.Jahr); _neu.Einzeltour = true; (_neuNummer, _neuStufe, _nameSelbst) = (0, 0, false); (_vorher, _geburtstag, _eigenesGesicht) = ("", null, false); }

    /// <summary>Denselben Menschen ändern. Kam er aus einer Vorlage, zählen auch jetzt keine Punkte.</summary>
    public void NeuBearbeiten()
    {
        Sicher(); var k = Profilperson; int woher = Math.Abs(_z.Woher.GetValueOrDefault(k.Nummer)); var e = _kern.Eigenschaften;
        _neu = Entwurf(new Entwurfstand
        {
            Land = k.Land, Heimat = k.Heimat, Alter = k.Alter(new DateOnly(_z.Jahr, 1, 1)), Sherpa = k.Namensliste == Namen.Sherpa, Frau = k.Frau, Vorname = k.Vorname, Nachname = k.Nachname, Aussehen = k.Wahl ?? new AussehenWahl(), Talent = k.Talent, Schwerpunkt = k.Schwerpunkt,
            Punkte = Startregeln.Kosten(k.Koennen), Werte = k.Koennen.ToArray(), Eigenschaften = k.Eigenschaften.Select(n => e[n].Code).ToList(), Nummer = k.Nummer, Stufe = woher, NameSelbst = woher == 0, Verschleiss = k.Verschleisswurf,
        });
        _neu.Namensliste = k.Namensliste; _geburtstag = k.Geburtstag; _eigenesGesicht = k.Wahl is null; if (_eigenesGesicht) _neu.WuerfleAussehen(new Zufall(k.Nummer));           // gewürfelte Leute haben ein eigenes Gesicht, zur Auswahl stehen nur die fertigen. Ansehen würfelt nichts am Spiel
        if (_neu.AlterWahl is { Count: > 0 } wahl && !wahl.Contains(_neu.Alter)) _neu.Alter = _neu.AlterWahl.MinBy(a => Math.Abs(a - _neu.Alter));
        _vorher = Fassung(_neu);
    }

    private NeuerKletterer Entwurf(Entwurfstand s)
    {
        // Mit einer eigenen Startzahl, denn beim Laden darf der Würfel des Spiels nicht weiterlaufen
        var n = s.Stufe > 0 ? NeuerKletterer.AusVorlage(_kern.Anlage, _kern.Kartei, new Zufall(1), new Vorlage(s.Schwerpunkt, (Vorlagenstufe)s.Stufe), _z.Jahr) : new NeuerKletterer(_kern.Anlage, _kern.Kartei, _z.Jahr); (_neuNummer, _neuStufe, _nameSelbst) = (s.Nummer, s.Stufe, s.NameSelbst); n.Einzeltour = _z.Kindheit.Length == 0 && !FuerKarriere; n.Verschleisswurf = s.Verschleiss;
        n.SetzeHeimat(s.Land, s.Heimat); (n.Alter, n.SherpaGewaehlt, n.Frau, n.Vorname, n.Nachname, n.Aussehen, n.Talent, n.Schwerpunkt, n.Punkte, n.Werte) = (s.Alter, s.Sherpa, s.Frau, s.Vorname, s.Nachname, s.Aussehen, s.Talent, s.Schwerpunkt, s.Punkte, s.Werte.ToArray());
        n.Eigenschaften.Clear(); n.Eigenschaften.AddRange(s.Eigenschaften); if (s.Liste.Length > 0) n.Namensliste = s.Liste; (_vorher, _geburtstag, _eigenesGesicht) = (s.Vorher, s.Geburtstag, s.EigenesGesicht); return n;
    }
    /// <summary>Wer gerade geändert wird, wie er vorher war, wann er Geburtstag hat, und ob er noch sein gewürfeltes Gesicht trägt.</summary>
    private string _vorher = ""; private DateOnly? _geburtstag; private bool _eigenesGesicht;
    private static string Gesichtsteil(NeuerKletterer n) => JsonSerializer.Serialize(new { n.Aussehen, n.Frau });
    private static string Fassung(NeuerKletterer n) => Gesichtsteil(n) + JsonSerializer.Serialize(new { n.Land, n.Heimat, n.Alter, n.SherpaGewaehlt, n.Vorname, n.Nachname, n.Talent, n.Schwerpunkt, n.Werte, n.Eigenschaften });
    private bool BehaeltGesicht(NeuerKletterer n) => _eigenesGesicht && _neuNummer > 0 && _vorher.StartsWith(Gesichtsteil(n), StringComparison.Ordinal) && _kern.Kartei.Finde(_neuNummer) is not null;
    private void MerkeEntwurf() => _z.Neu = _neu is not { } n ? null : new Entwurfstand { Land = n.Land, Heimat = n.Heimat, Alter = n.Alter, Sherpa = n.SherpaGewaehlt, Frau = n.Frau, Vorname = n.Vorname, Nachname = n.Nachname, Aussehen = n.Aussehen, Talent = n.Talent, Schwerpunkt = n.Schwerpunkt, Punkte = n.Punkte, Werte = n.Werte.ToArray(), Eigenschaften = n.Eigenschaften.ToList(), Nummer = _neuNummer, Stufe = _neuStufe, NameSelbst = _nameSelbst, Verschleiss = n.Verschleisswurf, Liste = n.Namensliste, Vorher = _vorher, Geburtstag = _geburtstag, EigenesGesicht = _eigenesGesicht };

    /// <summary>Was noch nicht passt. Der eigene Name darf bleiben, wenn man jemanden ändert.</summary>
    private List<Einwand> Einwaende(NeuerSchritt? schritt = null)
    {
        var alt = _neuNummer > 0 ? _kern.Kartei.Finde(_neuNummer) : null; return Neu.Pruefe().Where(e => (schritt is null || e.Schritt == schritt) && !(e.Text.Schluessel == "kletterer.fehler_name_vergeben" && alt?.Name == (Neu.Vorname.Trim() + " " + Neu.Nachname.Trim()).Trim())).ToList();
    }

    public void NeuFertig()
    {
        if (_neu is not { } n || Einwaende().Count > 0) return; var t = _z.Teams.FirstOrDefault(x => _neuNummer > 0 && x.Leute.Contains(_neuNummer)) ?? Gezeigt; int stelle = _neuNummer > 0 ? t.Leute.IndexOf(_neuNummer) : -1; int woher = _neuNummer > 0 ? _z.Woher.GetValueOrDefault(_neuNummer) : 0;
        if (_neuNummer > 0 && _vorher == Fassung(n) && _kern.Kartei.Finde(_neuNummer) is not null) { _neu = null; _neuNummer = _neuStufe = 0; return; }          // nur angesehen, er bleibt genau derselbe (FIX-13, Fund 90)
        var altesGesicht = BehaeltGesicht(n) ? K(_neuNummer) : null; if (_neuNummer > 0) n.Geburtstag = _geburtstag;
        if (_neuNummer > 0 && _kern.Kartei.Finde(_neuNummer) is { } alt) { _kern.Kartei.Entferne(alt); _z.Woher.Remove(_neuNummer); }
        var k = n.Fertig(_kern.Kartei, W); if (altesGesicht is { } ag) (k.Zahl, k.Wahl, k.Miene) = (ag.Zahl, null, ag.Miene); if (stelle >= 0) { t.Leute[stelle] = k.Nummer; _z.Woher[k.Nummer] = woher; } else if (t.Leute.Count < HoechstensLeute) Nimm(t, k, 0); else _kern.Kartei.Entferne(k);
        if (_z.Profil == _neuNummer) _z.Profil = k.Nummer; _neu = null; _neuNummer = _neuStufe = 0;
    }

    public string NachNeu() { if (_z.Kindheit.Length > 0) return Einwaende().Count > 0 ? Seitennamen.Charakter : KindheitFertig(); if (FuerKarriere) return Einwaende().Count > 0 ? Seitennamen.Charakter : LebensbeginnFertig(); NeuFertig(); return Seitennamen.Team; }

    private JsonObject NeuWerte(NeuerSchritt schritt, IEnumerable<JsonNode?>? zeilen = null, bool mitName = false)
    {
        var n = Neu; var e = Einwaende(schritt); var o = new JsonObject { ["name"] = (n.Vorname + " " + n.Nachname).Trim(), ["wer"] = _z.Kindheit.Length > 0 ? T("karriere_kindheit.neu_wer", ("ort", Wohnort(_z.Kindheitsort))) : T("seite.spiel_alter_aus", ("alter", n.Alter), ("ort", Ortsname(n.Heimat))), ["gesicht"] = NeuesGesicht(n), ["kann_weiter"] = e.Count == 0, ["grund"] = e.Count == 0 ? "" : e[0].In(_kern.Texte) };
        if (zeilen is not null) o["zeilen"] = Liste(zeilen); if (mitName) { o["frau"] = n.Frau; o["fest"] = _z.Kindheit.Length > 0; o["vorname"] = n.Vorname; o["nachname"] = n.Nachname; } return o;
    }
    private JsonObject NeuesGesicht(NeuerKletterer n)
    {
        var a = _kern.Anlage; if (!a.GibtGesicht(n.Aussehen.Typ, n.Frau, n.Aussehen.Gesicht)) return new JsonObject(); var codes = n.Eigenschaften.Select(a.Eigenschaften.Finde).Where(e => e is not null).ToList(); long zahl = a.Gesicht(n.Aussehen.Typ, n.Frau, n.Aussehen.Gesicht).Zahl;
        var k = new Kletterer { Vorname = n.Vorname, Nachname = n.Nachname, Frau = n.Frau, Geburtstag = new DateOnly(_z.Jahr - n.Alter, 1, 1), Land = n.Land, Heimat = n.Heimat, Namensliste = n.Namensliste, Eigenschaften = codes.Select(e => e!.Nr).ToList(), Zahl = zahl, Wahl = n.Aussehen, Entstanden = _z.Jahr }; if (BehaeltGesicht(n)) { var g = K(_neuNummer); zahl = k.Zahl = g.Zahl; k.Wahl = null; } k.Miene = a.Gesichter.Miene(zahl, codes.Select(e => e!.Code).ToList(), Gesichter.Jahrzehnt(_z.Jahr));
        return _kopf.Kopf(_kern.Bild(k, Anfang), Zustandsfarbe.Gruen);
    }

    // ---- Heimat ---------------------------------------------------------------------------------------------------------------------

    private IReadOnlyList<string> Laender => _kern.Anlage.Laender.Where(l => Startregeln.Aufnahme(l, _z.Jahr)).OrderBy(l => T(Bezeichnungen.Laender[l]), StringComparer.Ordinal).ToArray();
    public JsonObject Heimat()
    {
        if (_z.Kindheit.Length > 0) return Kinderheimat();
        var n = Neu; var orte = _kern.Anlage.Namen.Orte(n.Land).ToArray(); var z = new List<JsonNode?> { Zeile("land", "seite.heimat_land", Landname(n.Land, n.Heimat), Laender.Select(l => l == n.Land ? Landname(l, n.Heimat) : Landname(l, _kern.Anlage.Namen.Orte(l).First())), Stelle(Laender, n.Land)), Zeile("ort", "seite.heimat_ort", Ortsname(n.Heimat), orte.Select(Ortsname), Stelle(orte, n.Heimat)), Zeile("alter", "seite.heimat_alter", n.Alter.ToString(), n.AlterWahl.Select(a => a.ToString()), Stelle(n.AlterWahl, n.Alter)) };
        if (n.SherpaMoeglich) z.Add(Zeile("sherpa", "seite.heimat_sherpa", JaNein(n.SherpaGewaehlt))); if (FuerKarriere) z.AddRange(Karrierezeilen(n)); var o = NeuWerte(NeuerSchritt.Heimat, z, true); if (FuerKarriere && ImKader(n) && (bool)o["kann_weiter"]!) o["grund"] = T("karriere_start.kader"); return o;
    }
    public void HeimatAendern(string zeile, int richtung)
    {
        if (_z.Kindheit.Length > 0) { KinderheimatAendern(zeile, richtung); return; } if (KarrierezeileAendern(zeile, richtung)) return; var n = Neu; string liste = n.Namensliste;
        switch (zeile)
        {
            case "land": string land = Naechstes(Laender, n.Land, richtung); n.SetzeHeimat(land, _kern.Anlage.Namen.Orte(land).First()); n.SherpaGewaehlt = false; break;
            case "ort": n.SetzeHeimat(n.Land, Naechstes(_kern.Anlage.Namen.Orte(n.Land).ToArray(), n.Heimat, richtung)); break;
            case "alter": bool wieVorlage = OhnePunkte && n.Werte.SequenceEqual(n.Vorlagenwerte()); n.Alter = Naechstes(n.AlterWahl, n.Alter, richtung); if (wieVorlage) n.Werte = n.Vorlagenwerte(); break;
            case "sherpa": if (n.SherpaMoeglich) n.SherpaGewaehlt = !n.SherpaGewaehlt; break;
            default: return;
        }
        NachHeimat(liste, zeile != "alter");
    }
    /// <summary>Die Heimat schlägt Namen und Aussehen vor (P311), dazu gelten je Land andere Punkte.</summary>
    private void NachHeimat(string liste, bool name)
    {
        var n = Neu; if (!n.AlterWahl.Contains(n.Alter)) n.Alter = n.AlterWahl[0]; if (name && !_nameSelbst) n.WuerfleName(W);
        if (name && _kern.Anlage.Namen.Typ(n.Namensliste) is var typ && typ != _kern.Anlage.Namen.Typ(liste)) n.Aussehen = n.Aussehen with { Typ = typ }; PassePunkteAn();
    }
    public void HeimatWuerfeln() { if (_z.Kindheit.Length > 0) { _z.Kindheitsregion = W.Choice(Regionen.Keys.ToList()); NimmHeimat(W.Choice(Regionen[_z.Kindheitsregion].ToList())); return; } var n = Neu; string l = n.Namensliste; n.WuerfleHeimat(W); NachHeimat(l, true); }

    // ---- Aussehen --------------------------------------------------------------------------------------------------------------------

    public JsonObject Aussehen()
    {
        var n = Neu; var a = n.Aussehen; var frisuren = _kern.Anlage.Frisuren(n.Frau, _z.Jahr); string Name(IReadOnlyDictionary<string, string> d, string k) => d.TryGetValue(k, out var s) ? T(s) : "";
        var z = new List<JsonNode?> { Zeile("typ", "seite.aussehen_typ", Name(Bezeichnungen.Typen, a.Typ), Typen.Count), Zeile("gesicht", "seite.aussehen_gesicht", T("seite.spiel_nr_von", ("nr", a.Gesicht + 1), ("zahl", AussehenWahl.Gesichter))), Zeile("haar", "seite.aussehen_haar", Name(Bezeichnungen.Frisuren, a.Frisur), frisuren.Count), Zeile("haarfarbe", "seite.aussehen_haarfarbe", Name(Bezeichnungen.Haarfarben, a.Haarfarbe)) };
        if (!n.Frau) z.Add(Zeile("bart", "seite.aussehen_bart", Name(Bezeichnungen.Baerte, a.Bart))); z.Add(Zeile("brille", "seite.aussehen_brille", JaNein(a.Brille))); z.Add(Zeile("kopf", "seite.aussehen_kopf", Name(Bezeichnungen.Koepfe, n.Frau && a.Kopf == "hut" ? "muetze" : a.Kopf)));
        return NeuWerte(NeuerSchritt.Aussehen, z);
    }
    private IReadOnlyList<string> Typen => _kern.Anlage.GesichtsTypen.ToArray();
    public void AussehenAendern(string zeile, int richtung)
    {
        var n = Neu; var a = n.Aussehen; n.Aussehen = zeile switch
        {
            "typ" => a with { Typ = Naechstes(Typen, a.Typ, richtung) }, "gesicht" => a with { Gesicht = Kreis(a.Gesicht, richtung, AussehenWahl.Gesichter) }, "haar" => a with { Frisur = Naechstes(_kern.Anlage.Frisuren(n.Frau, _z.Jahr), a.Frisur, richtung) }, "haarfarbe" => a with { Haarfarbe = Naechstes(_kern.Anlage.Haarfarben.ToArray(), a.Haarfarbe, richtung) },
            "bart" when !n.Frau => a with { Bart = Naechstes(AussehenWahl.Baerte, a.Bart, richtung) }, "brille" => a with { Brille = !a.Brille }, "kopf" => a with { Kopf = Naechstes(n.Frau ? AussehenWahl.Koepfe.Where(x => x != "hut").ToArray() : AussehenWahl.Koepfe, n.Frau && a.Kopf == "hut" ? "muetze" : a.Kopf, richtung) }, _ => a,
        };
    }
    public void AussehenWuerfeln() => Neu.WuerfleAussehen(W);
    public void GeschlechtWaehlen(bool frau) { var n = Neu; if (n.Frau == frau || _z.Kindheit.Length > 0) return; n.Frau = frau; n.Aussehen = n.Aussehen with { Bart = "", Frisur = _kern.Anlage.Frisuren(frau, _z.Jahr)[0] }; if (!_nameSelbst) n.WuerfleName(W); }
    public void NameSchreiben(string vorname, string nachname)
    {
        static string Sauber(string s) => new string(s.Where(c => !char.IsControl(c)).ToArray()).Trim() is var t && t.Length > NeuerKletterer.NameHoechstens ? t[..NeuerKletterer.NameHoechstens] : t; var (v, f) = (Sauber(vorname), Sauber(nachname)); if ((v, f) == (Neu.Vorname, Neu.Nachname)) return; (Neu.Vorname, Neu.Nachname) = (v, f); _nameSelbst = v.Length > 0;
    }
    public void NameWuerfeln() { _nameSelbst = false; Neu.WuerfleName(W); }

    // ---- Talent (P186) ---------------------------------------------------------------------------------------------------------------------

    private bool OhnePunkte => Neu.Vorlage is not null;
    private int Uebrig => Neu.Punkte - Neu.PunkteVerbraucht;
    private bool KannMehr(int i) => Neu.Werte[i] < Neu.Hoechstwert((Faehigkeit)i) && (OhnePunkte || Startregeln.Kosten(Neu.Werte[i] + 1) - Startregeln.Kosten(Neu.Werte[i]) <= Uebrig);

    /// <summary>Passt die Punktzahl nicht mehr zu Land und Alter, gilt die nächste, die geht. Zu hohe Werte kommen herunter.</summary>
    private void PassePunkteAn()
    {
        var n = Neu; if (!OhnePunkte && !n.PunkteWahl.Contains(n.Punkte)) n.Punkte = n.PunkteWahl.MinBy(p => Math.Abs(p - n.Punkte)); if (!Startregeln.TalentErlaubt(n.Land, _z.Jahr, n.Talent, n.Alter)) n.Talent = Talente[0];
        for (int i = 0; i < n.Werte.Length; i++) n.Werte[i] = (byte)Math.Min((int)n.Werte[i], n.Hoechstwert((Faehigkeit)i)); while (!OhnePunkte && Uebrig < 0 && n.Werte.Max() > 1) n.Werte[Array.IndexOf(n.Werte, n.Werte.Max())]--;
    }
    private IReadOnlyList<Talentstufe> Talente => Enum.GetValues<Talentstufe>().Where(t => Startregeln.TalentErlaubt(Neu.Land, _z.Jahr, t, Neu.Alter)).ToArray();

    public JsonObject Talent()
    {
        var n = Neu; var z = new List<JsonNode?> { Zeile("talent", "seite.talent_talent", T(Bezeichnungen.Schluessel(n.Talent)), Talente.Count), Zeile("schwerpunkt", "seite.talent_schwerpunkt", T(Bezeichnungen.Schluessel(n.Schwerpunkt))) }; if (!OhnePunkte) z.Add(Zeile("punkte", "seite.talent_punkte", n.Punkte.ToString(), n.PunkteWahl.Count));
        if (_z.Kindheit.Length > 0) { z = z.Take(2).ToList(); var kind = NeuWerte(NeuerSchritt.Talent, z); kind["hinweis"] = Talenthinweis(); kind["erklaerung"] = T("seite.talent_erklaerung_vorlage"); kind["faehigkeiten"] = new JsonArray(); kind["uebrig"] = ""; return kind; }      // was man kann, lernt man erst noch
        // Über 50 hat man schon etwas hinter sich (Auftrag ALTER). Man sieht es, kann neu würfeln oder es weglassen
        if (n.KenntVerschleiss) { if (n.Verschleisswurf is null) n.WuerfleVerschleiss(W); z.Add(Zeile("verschleiss", "seite.talent_verschleiss", T(n.Verschleisswurf == 0 ? "seite.talent_verschleiss_ohne" : "seite.talent_verschleiss_mit"))); if (n.Verschleisswurf != 0) z.Add(Zeile("verschleiss_neu", "seite.talent_verschleiss_was", Verschleisstext(n.Verschleiss))); }
        var o = NeuWerte(NeuerSchritt.Talent, z); o["hinweis"] = string.Join(" ", new[] { n.Einzeltour || n.Vorlage is not null ? "" : string.Join(" ", n.Hinweise().Select(h => T(h.Schluessel))), Talenthinweis() }.Where(x => x.Length > 0)); o["erklaerung"] = T(OhnePunkte ? "seite.talent_erklaerung_vorlage" : "seite.talent_erklaerung"); o["faehigkeiten"] = Liste(Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(i => new JsonObject { ["id"] = ((Faehigkeit)i).Code(), ["name"] = T(Bezeichnungen.Schluessel((Faehigkeit)i)), ["wert"] = Koennenswert((Faehigkeit)i, n.Werte[i], n.Alter, n.KenntVerschleiss ? n.Verschleiss : Array.Empty<Dauerschaden>()), ["mehr"] = KannMehr(i), ["weniger"] = n.Werte[i] > 1 }));
        o["uebrig"] = OhnePunkte ? "" : T(Uebrig == 1 ? "seite.spiel_ein_punkt_uebrig" : "seite.spiel_punkte_uebrig", ("zahl", Uebrig)); return o;
    }
    /// <summary>Warum Talentstufen fehlen (FIX-15, F03). Leer, wenn alle da sind.</summary>
    private string Talenthinweis() => Startregeln.Staatskader(Neu.Land, _z.Jahr) && Talente.Count < Enum.GetValues<Talentstufe>().Length ? T("kletterer.fehler_talent_kader") : "";
    public void TalentAendern(string zeile, int richtung)
    {
        var n = Neu; switch (zeile) { case "talent": n.Talent = Naechstes(Talente, n.Talent, richtung); break; case "schwerpunkt": n.Schwerpunkt = (Schwerpunkt)Kreis((int)n.Schwerpunkt, richtung, Enum.GetValues<Schwerpunkt>().Length); break; case "punkte" when !OhnePunkte: n.Punkte = Naechstes(n.PunkteWahl, n.Punkte, richtung); break; case "verschleiss" when n.KenntVerschleiss: if (n.Verschleisswurf == 0) n.WuerfleVerschleiss(W); else n.Verschleisswurf = 0; return; case "verschleiss_neu" when n.KenntVerschleiss: n.WuerfleVerschleiss(W); return; default: return; }
        PassePunkteAn();
    }
    public void TalentWuerfeln() { Neu.WuerfleTalent(W); Neu.TauscheUnpassende(W); if (Neu.KenntVerschleiss && Neu.Verschleisswurf != 0) Neu.WuerfleVerschleiss(W); }
    public void FaehigkeitAendern(string id, int richtung) { int i = Begriffe.FaehigkeitCodes.ToList().IndexOf(id); if (i < 0) return; if (richtung > 0 && KannMehr(i)) Neu.Werte[i]++; else if (richtung < 0 && Neu.Werte[i] > 1) Neu.Werte[i]--; }

    // ---- Charakter, Körper und Vorlieben -----------------------------------------------------------------------------------------------------

    private static readonly (EigenschaftArt Art, string Name, int Von, int Bis)[] Eigenschaftsgruppen =
    {
        (EigenschaftArt.Charakter, "seite.charakter_charakter", Startregeln.CharakterVon, Startregeln.CharakterBis), (EigenschaftArt.Koerper, "seite.charakter_koerper", 0, Startregeln.KoerperHoechstens), (EigenschaftArt.Mag, "seite.charakter_mag", 0, Startregeln.MagHoechstens),
        (EigenschaftArt.MachtNie, "seite.charakter_nie", 0, Startregeln.MachtNieHoechstens), (EigenschaftArt.Gegend, "seite.charakter_gegend", 0, Startregeln.GegendHoechstens),
    };
    private const string KlettertNicht = "NO_CLIMBING";
    private bool Frei(Eigenschaft e)
    {
        var alle = _kern.Eigenschaften; var hat = Neu.Eigenschaften.Select(alle.Finde).Where(x => x is not null).ToList(); if (hat.Contains(e)) return true;
        return hat.Count(x => x!.Art == e.Art) < Eigenschaftsgruppen.First(g => g.Art == e.Art).Bis && !hat.Any(x => alle.Gegensatz(x!, e)) && (Neu.Schwerpunkt == Schwerpunkt.FelsBigWall || !alle.NurMitFelstalent(e));
    }
    /// <summary>Warum eine Eigenschaft grau ist (FIX-14, Punkt 102).</summary>
    private string Nichtgrund(Eigenschaft e, bool voll)
    {
        var alle = _kern.Eigenschaften; if (Neu.Eigenschaften.Select(alle.Finde).FirstOrDefault(x => x is not null && alle.Gegensatz(x, e)) is { } gegen) return T("seite.charakter_passt_nicht", ("was", T(Bezeichnungen.Schluessel(gegen)))); return T(voll ? "seite.charakter_voll" : "seite.charakter_nur_fels");
    }
    public JsonObject Charakter()
    {
        var n = Neu; var alle = _kern.Eigenschaften; var o = NeuWerte(NeuerSchritt.Charakter); o["gruppen"] = Liste(Eigenschaftsgruppen.Select(g =>
        {
            var da = alle.Alle.Where(e => e.Art == g.Art && e.Code != KlettertNicht).ToArray(); int zahl = da.Count(e => n.Eigenschaften.Contains(e.Code));
            return new JsonObject { ["name"] = T(g.Name), ["stand"] = g.Von > 0 ? T("seite.spiel_von_bis", ("zahl", zahl), ("von", g.Von), ("bis", g.Bis)) : T("seite.spiel_hoechstens", ("zahl", zahl), ("bis", g.Bis)), ["eigenschaften"] = Liste(da.Select(e => new JsonObject { ["id"] = e.Code, ["name"] = T(Bezeichnungen.Schluessel(e)), ["an"] = n.Eigenschaften.Contains(e.Code), ["frei"] = Frei(e), ["grund"] = Frei(e) ? "" : Nichtgrund(e, zahl >= g.Bis) })) };
        })); return o;
    }
    public void EigenschaftUmschalten(string id) { if (Neu.Eigenschaften.Remove(id)) return; if (id != KlettertNicht && _kern.Eigenschaften.Finde(id) is { } e && Frei(e)) Neu.Eigenschaften.Add(id); }
    public void CharakterWuerfeln() => Neu.WuerfleCharakter(W);
}
