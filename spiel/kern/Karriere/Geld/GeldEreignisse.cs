using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

// Was der Spieler mit Geld, Beruf und Verträgen erlebt, als Ereignis mit Antworten (WM7.3, P79, P138, P249 bis P254, P270, P271, P300). Die Regeln dahinter stehen in den anderen Dateien
public sealed partial class Geldthema
{
    /// <summary>Zu welchem Rat er schon Nein gesagt hat, und wann er zuletzt wegen Geld oder Arbeit gefragt wurde. Nur für den Spieler.</summary>
    private readonly SortedSet<string> _ratNein = new(StringComparer.Ordinal); private int _sorgeAm, _arbeitAm;

    private void VerbindeEreignisse()
    {
        Wahl("stelle", (f, w) => { if (w == "stelle_nehmen") { WechsleBeruf(K.Spieler, f.Angabe.Split('|')[1]); _ratNein.Clear(); } else _ratNein.Add(f.Angabe.Split('|')[1]); });
        Wahl("haus_trennung", Haus);
        Wahl("auszug", SuchtAus);
        Wahl("alpenverein", (f, w) => { if (w == "verein_ja") SetzeAlpenverein(K.Spieler, true); });
        Auf<FahrtGeplant>(m => FragtVorDenAlpen(m.Fahrt));
        Wahl("arbeit", (f, w) => { if (w == "arbeit_suchen") SuchtMitListe(); });
        Wahl("geldsorgen", (f, w) => { if (w == "grosse_tour") K.Planung.SchlagVor(K.Spieler); else if (w == "sparsam_leben") SetzeLebensart(K.Spieler, Lebensart.Sparsam); else if (w == "bergfuehrer_werden") WechsleBeruf(K.Spieler, Berufe.Bergfuehrer); else SuchtMitListe(); });
        Wahl("nach_der_schule", (f, w) => { if (w == "studium") FragtWas("studium_was", Studium); else if (w == "lehre") FragtWas("lehre_was", Lehren); else FragtWas("arbeit_was", JobsHier(false)); });
        foreach (string art in new[] { "studium_was", "lehre_was", "arbeit_was" }) Wahl(art, (f, w) => WechsleBeruf(K.Spieler, w["beruf_".Length..].ToUpperInvariant()));
        Wahl("ausgelernt", (f, w) => { var g = _geld[K.Spieler]; if (w == "im_beruf") SetzeBeruf(K.Spieler, g, f.Angabe.Split('|')[1]); else FragtWas("arbeit_was", JobsHier(true).Where(b => b != f.Angabe.Split('|')[1]).ToArray()); });
        Wahl("geld_fehlt", (f, w) => { if (w == "bank_fragen") FragtBank((int)f.Zahl, 5); else if (w == "haus_beleihen") FragtBank((int)f.Zahl, Kreditrahmen(K.Spieler).Select(x => x.Jahre).LastOrDefault()); else if (w == "fahrt_kleiner") K.Expeditionen.MachKleiner(Fahrtnummer(f)); else if (w == "fahrt_jahr") K.Planung.VerschiebeUmEinJahr(Fahrtnummer(f)); else if (w == "fahrt_absagen" && K.Fahrten.Finde(int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture)) is { Stand: Fahrtstand.Geplant } x && x.Leute.Contains(K.Spieler)) K.Fahrten.Heraus(x, K.Spieler, Ausfallgrund.Abgesagt); });
        Wahl("bank", (f, w) => { if (w == "unterschreiben" && KreditAufsHaus(K.Spieler, (int)f.Zahl, int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture)).PartnerSagtNein) K.Beziehungen.NimmtGemeinsamesGeld(K.Spieler, Geldstufe.KreditAufsHaus, false); if (w == "unterschreiben" && !KreditAufsHaus(K.Spieler, (int)f.Zahl, int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture)).PartnerSagtNein && !NimmKredit(K.Spieler, (int)f.Zahl, int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture))) SagtBankNein((int)f.Zahl, Kreditrahmen(K.Spieler).FirstOrDefault(x => x.Jahre == int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture))?.Hoechstens ?? 0); });
        Wahl("versicherung", NachVersicherungsfrage);
        Wahl("verlaengern", (f, w) => { if (!_vertraege.TryGetValue((int)f.Zahl, out var v)) return; if (w == "verlaengern") Unterschrieben(v); else if (w == "wechseln") WechsleFirma(v); else Beende(v, "selbst"); });
        Wahl("auftritt", (f, w) => { if (w == "hingehen") LegeAuftritte((int)f.Zahl); });
        Wahl("buch_knapp", (f, w) => { if (w == "aufschub") { if (BitteUmAufschub((int)f.Zahl) && _medien.TryGetValue((int)f.Zahl, out var m)) { MerkeKnapp(m); Sage("aufschub_ja_" + m.Was.ToString().ToLowerInvariant(), ("bis", Tagwort(m.Frist))); } } else if (w == "mehr_schreiben") SchreibtMehr(); else if (w == "erzaehlen" && K.Ruhm.Vermarktungsarbeiten(K.Spieler).FirstOrDefault(x => x.VertragNr == f.Zahl) is { } a) LegeTage((int)Math.Ceiling(a.Resttage), "interviews", "erzaehlen_passt_nicht"); });
        Faellig("geld/buch_knapp", v => { if (_medien.TryGetValue((int)v.Zahl, out var m) && IstSpieler(m.Wer) && K.SpielerLebt) BuchWirdKnapp(m); });
        Faellig("geld/auftritt", v => { if (K.SpielerLebt) StehtAuftrittAn(v.Zahl == 2); });
        Auf<GeldFehlt>(m => { if (IstSpieler(m.Wer) && m.Fahrt.Stand == Fahrtstand.Geplant && m.Fahrt.AbreiseNach(K.Heute) > 1) GeldFehltIhm(m); });
        Auf<StiftungEntschieden>(m => { if (K.SpielerLebt && K.Fahrten.Finde(m.FahrtNr) is { } f && f.Leiter == K.Spieler) StiftungSagt(m, f); });
        Auf<GeldAus>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) Sage("geld_aus"); });
        Auf<Fehltage>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) K.Beziehungen.Notiere(0, Geldtexte.Von(m)); });
        Auf<PaketDa>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) Sage("paket_da", ("modell", m.Modell)); });
        Auf<PostVomBerg>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) K.Beziehungen.Notiere(m.VonWem, TextRef.Von(m.Seite.Length == 0 ? "karriere_geld.buch_berg_da" : m.VonWem > 0 ? "karriere_geld.bild_von" : "karriere_geld.bild_da", ("ziel", K.Regeln.Berge[m.Ziel].Name), ("wer", m.VonWem > 0 ? K.Bestand[m.VonWem].Name : ""), ("seite", m.Seite))); });
        Auf<WohnungGewechselt>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt && m.WegenSchulden) Sage("wohnung_weg", ("alt", m.Alt.ToString().ToLowerInvariant()), ("neu", m.Neu.ToString().ToLowerInvariant())); });
        Auf<Umgezogen>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) Sage("umgezogen", ("ort", Ortsnamen.ImSatz(K.Kern, m.Nach)), ("von", Ortsnamen.ImSatz(K.Kern, m.Von))); });
        Auf<BerufGewechselt>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt && m.Neu != Berufe.Arbeitslos) _arbeitAm = 0; });
    }

    // ---- Kurz und schlicht --------------------------------------------------------------------------------------------------------------------------------------

    private void Sage(string was, params (string, object)[] werte) => K.Beziehungen.Notiere(0, TextRef.Von("karriere_geld.er_" + was, werte));
    private static string Tagwort(DateOnly t) => t.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    private void Wahl(string art, Action<Karrierefrage, string> tun) => K.Fragen.BeiAntwort("geld/" + art, (f, w) => tun(f, f.Angabe.Split('|')[0].Split(',')[w]));
    private void Frage(string art, string[] antworten, string vorschlag, string ohne, int tage, long zahl, string extra, params (string, object)[] werte) =>
        K.Fragen.Stelle("geld/" + art, TextRef.Von("karriere_geld.frage_" + (art == "stelle" ? "stelle_neu" : art) + (art == "versicherung" || art == "buch_knapp" && extra.Length > 0 ? "_" + extra.ToLowerInvariant() : ""), werte), antworten.Select(a => a.StartsWith("beruf_", StringComparison.Ordinal) ? Geldtexte.Beruf(a[6..]) : TextRef.Von("karriere_geld.antwort_" + a, werte)).ToArray(), Array.IndexOf(antworten, vorschlag), Array.IndexOf(antworten, ohne), K.Heute.AddDays(Math.Max(0, tage)), 0, zahl, string.Join(',', antworten) + "|" + extra);
    private bool Offen(string art) => K.Fragen.Offen.Any(f => f.Art == "geld/" + art);

    // ---- Beruf (P228, P270, P271, P300, P320) ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Am Geburtstag fragt er sich, ob es mit dem Beruf noch passt. Sagt er zu etwas Nein, kommt es erst wieder, wenn sich sein Beruf geändert hat.</summary>
    private void JahresfrageSpieler()
    {
        if (!K.SpielerLebt || Offen("stelle") || Rat(K.Spieler) is not { } r || r.Grund == Berufsgrund.GeldReichtNicht || _ratNein.Contains(r.Beruf)) return; var g = _geld[K.Spieler];
        Frage("stelle", new[] { "stelle_nehmen", "stelle_lassen" }, "stelle_nehmen", "stelle_lassen", 30, 0, r.Beruf, ("grund", r.Grund.ToString().ToLowerInvariant()), ("beruf", r.Beruf), ("klettergeld", g.KletterJahr), ("jahre", g.ProfiJahre), ("was", WelcheStelle(r.Beruf)));
    }
    /// <summary>Welche Arbeit, mit welchem Lohn oder wie lange Lernen, damit man weiß, wozu man Ja sagt (WM-FUNDE O F12, S F11).</summary>
    private string WelcheStelle(string beruf)
    {
        if (beruf == Berufe.Profi) return "@karriere_geld.stelle_profi";
        string job = "@" + Geldtexte.Beruf(beruf).Schluessel; int jahre = Lernjahre(K.Spieler, beruf);
        return jahre > 0 ? $"@karriere_geld.stelle_lernen|job={job}|jahre_lernen={jahre}" : $"@karriere_geld.{(beruf == Berufe.Bergfuehrer ? "stelle_bis" : "stelle_lohn")}|job={job}|lohn={LohnAls(K.Spieler, beruf)}";
    }
    /// <summary>Einmal im Monat ein Blick aufs Konto: Reicht es ohne Stelle kein halbes Jahr mehr (P271), oder mit Familie kein ganzes (P270)?</summary>
    private void SorgenDesSpielers(int ich, Geldstand g)
    {
        if (K.Bestand.Alter(ich) < 18 || K.Heute.DayNumber - _arbeitAm < 183) return;
        if (Rat(ich) is { Grund: Berufsgrund.GeldReichtNicht } r)
        {
            _arbeitAm = K.Heute.DayNumber; double kosten = Kosten(ich, g, Lebensart.Sparsam);
            Frage("arbeit", new[] { "arbeit_suchen", "weitermachen" }, "arbeit_suchen", "weitermachen", 30, 0, "", ("monate", Math.Max(0, (int)(Konto(ich) / Math.Max(1, kosten)))), ("beruf", r.Beruf), ("war", Beruf(ich))); return;
        }
        if (!HatFamilie(ich) || K.Heute.DayNumber - _sorgeAm < 365 || Offen("geldsorgen")) return; double bleibt = Ueberschuss(ich, g); if (bleibt >= 0 || Konto(ich) + 12 * bleibt >= 0) return; _sorgeAm = K.Heute.DayNumber;
        var antworten = new List<string> { "grosse_tour" }; bool fuehrer = Beruf(ich) != Berufe.Bergfuehrer && DarfBeruf(ich, Berufe.Bergfuehrer) == Berufshindernis.Keins; if (fuehrer) antworten.Add("bergfuehrer_werden"); else if (SucheArbeit(ich, g) != Beruf(ich)) antworten.Add("andere_arbeit"); if (g.Lebensart != Lebensart.Sparsam) antworten.Add("sparsam_leben");
        Frage("geldsorgen", antworten.ToArray(), antworten[^1], antworten[^1], 30, 0, "", ("monate", Math.Max(0, (int)(Konto(ich) / -bleibt))), ("rate", Raten(g)), ("kinder", K.Beziehungen.Kinder(ich)), ("fehlt", (int)-bleibt));
    }

    private static readonly string[] Studium = { Berufe.Lehrer, Berufe.Ingenieur, Berufe.Arzt, Berufe.Anwalt }, Lehren = { Berufe.Handwerk, Berufe.Buero };
    private string[] JobsHier(bool gelernt) => (gelernt ? _geld[K.Spieler].Gelernt : Enumerable.Empty<string>()).Concat(new[] { Berufe.Hilfsarbeit, Berufe.Fabrik, Berufe.Bau, Berufe.Ski, Berufe.Wald, Berufe.Teilzeit11 }).Where(b => DarfBeruf(K.Spieler, b) == Berufshindernis.Keins).ToArray();
    private void FragtWas(string art, string[] berufe) { if (berufe.Length > 0) Frage(art, berufe.Select(b => "beruf_" + b.ToLowerInvariant()).ToArray(), "beruf_" + berufe[0].ToLowerInvariant(), "beruf_" + berufe[0].ToLowerInvariant(), 30, 0, ""); }
    /// <summary>Wer Arbeit sucht, sieht, was es gibt, und wählt selbst (WM-FUNDE S F10). Oben steht, was das Spiel genommen hätte.</summary>
    private void SuchtMitListe()
    {
        string rat = SucheArbeit(K.Spieler, _geld[K.Spieler]);
        FragtWas("arbeit_was", JobsHier(true).Prepend(rat).Where(b => b != Beruf(K.Spieler) && DarfBeruf(K.Spieler, b) == Berufshindernis.Keins).Distinct().ToArray());
    }
    /// <summary>Mit 18 ist das Abitur da. Bis er sich entscheidet, zählt er als Student auf Lehramt, wie jeder Student ohne Fach.</summary>
    private void NachDerSchule(int wer, Geldstand g)
    {
        if (!IstSpieler(wer) || !K.SpielerLebt || g.Beruf != Berufe.Student || g.BerufSeit < K.Heute.AddDays(-1) && K.Heute > Karriereangaben.Beginn.AddDays(1) || K.Bestand.Alter(wer) != 18 || !g.Abitur) return;
        Frage("nach_der_schule", new[] { "studium", "lehre", "arbeiten" }, "studium", "studium", 30, 0, "");
    }
    /// <summary>Lehre oder Studium sind fertig. Gibt ja, wenn der Spieler gefragt wird.</summary>
    private bool Ausgelernt(int wer, string neu)
    {
        if (!IstSpieler(wer) || !K.SpielerLebt) return false; Frage("ausgelernt", new[] { "im_beruf", "etwas_anderes" }, "im_beruf", "im_beruf", 30, 0, neu, ("beruf", neu), ("lohn", (int)Math.Round(R.Durchschnittslohn(neu, Land(wer), K.Heute.Year, K.Ruhm.Lebenswerk(wer))))); return true;
    }

    // ---- Geld für die Tour (P138, P220, P251, P252) --------------------------------------------------------------------------------------------------------------------------

    private void GeldFehltIhm(GeldFehlt m)
    {
        if (Offen("geld_fehlt")) return; bool traum = K.Planung.Lebenstraum(m.Wer)?.Berg == m.Fahrt.Ziel;
        var wahl = new List<string> { "bank_fragen", "noch_warten", "fahrt_absagen" };
        // Wem etwas gehört, der kann es beleihen, wenn die Bank darauf genug gibt (P259)
        if (_geld[m.Wer].Eigen > 0 && Kreditrahmen(m.Wer).LastOrDefault() is { Jahre: > 5 } haus && haus.Hoechstens >= m.Betrag) wahl.Insert(1, "haus_beleihen");
        // Wer leitet, kann auch kleiner gehen oder die Fahrt um ein Jahr schieben (P133)
        if (m.Fahrt.Leiter == m.Wer) { if (K.Expeditionen.GehtKleiner(m.Fahrt.Nr)) wahl.Add("fahrt_kleiner"); if (K.Planung.GehtEinJahrSpaeter(m.Fahrt.Nr)) wahl.Add("fahrt_jahr"); }
        Frage("geld_fehlt", wahl.ToArray(), TrautSichKredit(m.Wer, traum) >= m.Betrag ? "bank_fragen" : "noch_warten", "noch_warten", Math.Min(14, m.Fahrt.AbreiseNach(K.Heute) - 2), m.Betrag, m.Fahrt.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), ("betrag", m.Betrag), ("ziel", K.Regeln.Berge[m.Fahrt.Ziel].Name), ("bis", Tagwort(m.Fahrt.Abreise.AddDays(-1))));
    }

    private static int Fahrtnummer(Karrierefrage f) => int.Parse(f.Angabe.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture);
    private void SagtBankNein(int betrag, int rahmen) { if (rahmen > 0) Sage("bank_nein_lohn", ("betrag", betrag), ("hoechstens", rahmen)); else Sage("bank_nein_garnichts"); }
    /// <summary>Der Spieler fragt die Bank. Sagt sie Ja, liegt der Vertrag zum Unterschreiben da, sonst steht im Tagebuch, warum nicht.</summary>
    public bool FragtBank(int betrag, int jahre)
    {
        int ich = K.Spieler; if (!K.SpielerLebt || betrag <= 0) return false; var g = _geld[ich];
        if (K.Bestand.Alter(ich) < 18) { Sage("bank_nein_jung"); return false; } if (g.RatenSeit is not null) { Sage("bank_nein_raten", ("offen", g.RatenOffen)); return false; }
        int rahmen = Kreditrahmen(ich).FirstOrDefault(x => x.Jahre == jahre)?.Hoechstens ?? 0; if (rahmen < betrag) { SagtBankNein(betrag, rahmen); return false; }
        Frage("bank", new[] { "unterschreiben", "nicht_unterschreiben" }, "unterschreiben", "nicht_unterschreiben", 14, betrag, jahre.ToString(System.Globalization.CultureInfo.InvariantCulture), ("betrag", betrag), ("rate", R.Rate(betrag, jahre)), ("jahre", jahre)); return true;
    }

    private void StiftungSagt(StiftungEntschieden m, Fahrt f)
    {
        string name = R.Gib(m.Kennung).Name, ziel = K.Regeln.Berge[f.Ziel].Name; if (m.Betrag > 0) { Sage("stiftung_ja", ("name", name), ("ziel", ziel), ("betrag", m.Betrag)); return; }
        Sage("stiftung_nein_" + (m.Nein == Stiftungsnein.Keins ? "zuwenig" : m.Nein.ToString().ToLowerInvariant()), ("name", name), ("ziel", ziel), ("grund", m.Nein.ToString().ToLowerInvariant()));
    }

    // ---- Verträge (P148, P253) --------------------------------------------------------------------------------------------------------------------------------------------------

    private void VertragVorbei(Geberangabe g, string grund, int wer) => Sage("vertrag_" + grund, ("name", g.Name), ("geber", g.Art), ("grund", grund), ("wer", K.Bestand.Finde(wer)?.Name ?? ""));
    private void FragtNachVerlaengerung(Vertrag v, Geberangabe g, int altFixum, int altBeitrag) =>
        Frage("verlaengern", new[] { "verlaengern", "wechseln", "aufhoeren" }, "verlaengern", "aufhoeren", 30, v.Nr, "", ("name", g.Name), ("jahr", v.Bis!.Value.Year), ("fixum", v.Fixum), ("beitrag", v.Beitrag), ("alt_fixum", altFixum), ("alt_beitrag", altBeitrag), ("tage", Firmentage(g)));
    /// <summary>Er sieht sich nach einer anderen Firma derselben Art um. Hat keine einen Platz frei, steht er ohne da.</summary>
    private void WechsleFirma(Vertrag alt)
    {
        var g = R.Gib(alt.Geber); Beende(alt, "selbst"); var frei = R.Geber.Where(x => x.FuerLeute && x.Gibt(K.Heute.Year)).ToDictionary(x => x.Id, Plaetze); foreach (var v in _vertraege.Values) frei[v.Geber]--; frei[g.Id] = 0;
        int vorher = _naechsterVertrag; SuchtFirma(K.Spieler, frei, Extern(g)); if (_naechsterVertrag == vorher) Sage("keine_andere_firma", ("name", g.Name));
    }

    /// <summary>ANNAHME: Die Firma ruft im April und im September an, jedes Mal wegen der Hälfte der Tage. Im September ist es die letzte Gelegenheit, danach endet der Vertrag im Januar.</summary>
    private void MerkeAuftritte(int jahr) { foreach (var (monat, mal) in new[] { (4, 1), (9, 2) }) if (new DateOnly(jahr, monat, 1) is var t && t > K.Heute && !K.Vormerkliste.Fuer(K.Spieler).Any(v => v.Art == "geld/auftritt" && v.Tag == t)) Merke(t, "geld/auftritt", K.Spieler, mal); }
    private void StehtAuftrittAn(bool letzter)
    {
        MerkeAuftritte(K.Heute.Year + 1); var l = VertraegeVon(K.Spieler).Where(v => Firmentage(R.Gib(v.Geber)) > v.Tage).ToArray(); if (l.Length == 0 || !K.Kalender.Angebot.Contains("firma") || Offen("auftritt")) return;
        double fehlt = l.Sum(v => Firmentage(R.Gib(v.Geber)) - v.Tage); int tage = (int)Math.Ceiling(letzter ? fehlt : fehlt / 2);
        Frage("auftritt", new[] { "hingehen", "sausen_lassen" }, "hingehen", "sausen_lassen", 14, tage, "", ("name", R.Gib(l[0].Geber).Name), ("tage", tage), ("fehlt", (int)Math.Ceiling(fehlt)), ("letzter", letzter ? 1 : 0));
    }
    private void LegeAuftritte(int tage) => LegeTage(tage, "firma", "auftritt_passt_nicht");
    private void LegeTage(int tage, string was, string passtNicht)
    {
        int ich = K.Spieler, n = tage; for (int i = 1; n > 0 && i <= 120; i++) { var t = K.Heute.AddDays(i); if (K.Kalender.Einzeln(t) || Arbeitet(ich, t) || !K.Fahrten.Frei(ich, t, t.AddDays(1))) continue; K.Kalender.SetzeTag(t, new Tagesplan(new Karriere.Tat(was))); n--; }
        if (n > 0) Sage(passtNicht, ("tage", n));
    }

    // ---- Das Buch (P142, P254) ------------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Der Verlag meldet sich ein halbes Jahr vor der Frist. So lange wie bei den Lesungen, und so lange schreibt man neben der Arbeit ungefähr an einem Buch.</summary>
    private void MerkeKnapp(Medienvertrag m) { if (IstSpieler(m.Wer)) Merke(m.Frist.AddMonths(-6) is var t && t > K.Heute ? t : K.Heute.AddDays(1), "geld/buch_knapp", m.Wer, m.Nr); }
    private void BuchWirdKnapp(Medienvertrag m)
    {
        if (m.Frist > K.Heute.AddMonths(7)) return; var a = K.Ruhm.Vermarktungsarbeiten(K.Spieler).FirstOrDefault(x => x.VertragNr == m.Nr);
        if (m.Was != Medium.Buch)
        {
            if (m.Was == Medium.Film && a is not null) return;      // der Film wird ohne ihn fertig
            var l = new List<string>(); if (m.Was == Medium.Exklusivrechte && a is not null && K.Kalender.Angebot.Contains("interviews")) l.Add("erzaehlen"); if (!m.Aufschub) l.Add("aufschub"); if (l.Count == 0) return; l.Add("nicht_schreiben");
            Frage("buch_knapp", l.ToArray(), l[0], "nicht_schreiben", 30, m.Nr, m.Was.ToString(), ("bis", Tagwort(m.Frist)), ("vorschuss", m.Vorschuss), ("tage", (int)Math.Ceiling(a?.Resttage ?? 0))); return;
        }
        string[] antworten = m.Aufschub ? new[] { "mehr_schreiben", "nicht_schreiben" } : new[] { "mehr_schreiben", "aufschub", "nicht_schreiben" };
        Frage("buch_knapp", antworten, a is { Fertig: > .5 } || m.Aufschub ? "mehr_schreiben" : "aufschub", "nicht_schreiben", 30, m.Nr, "", ("bis", Tagwort(m.Frist)), ("fertig", (int)Math.Round(100 * (a?.Fertig ?? 0))), ("vorschuss", m.Vorschuss));
    }
    /// <summary>Fünf Abende und ein Tag am Wochenende, wie in der Tabelle bei P254.</summary>
    private void SchreibtMehr()
    {
        if (!K.Kalender.Angebot.Contains("schreiben")) return; var t = new Karriere.Tat("schreiben");
        foreach (DayOfWeek d in Enum.GetValues<DayOfWeek>()) { if (d == DayOfWeek.Sunday) continue; var alt = K.Kalender.Woche[d == DayOfWeek.Sunday ? 6 : (int)d - 1]; K.Kalender.SetzeWochentag(d, d == DayOfWeek.Saturday || alt.Erste.Was != "arbeit" ? new Tagesplan(t) : alt with { Zweite = t }); }
        Sage("schreibt_mehr");
    }

    partial void SchreibeEreignisse(JsonObject teil) { if (_ratNein.Count > 0 || _sorgeAm > 0 || _arbeitAm > 0) teil["ereignisse"] = new JsonArray(_sorgeAm, _arbeitAm, new JsonArray(_ratNein.Select(x => (JsonNode?)x).ToArray())); }
    partial void LiesEreignisse(JsonObject teil) { _ratNein.Clear(); (_sorgeAm, _arbeitAm) = (0, 0); if (teil["ereignisse"] is JsonArray a) { (_sorgeAm, _arbeitAm) = (a[0]!.GetValue<int>(), a[1]!.GetValue<int>()); foreach (var x in a[2]!.AsArray()) _ratNein.Add(x!.GetValue<string>()); } }
}
internal static class Fahrtzeit { public static int AbreiseNach(this Fahrt f, DateOnly heute) => f.Abreise.DayNumber - heute.DayNumber; }
