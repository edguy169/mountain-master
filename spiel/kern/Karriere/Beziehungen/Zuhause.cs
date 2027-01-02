using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Was zwischen dem Spieler und seinem Partner passiert, als Ereignis mit Antworten (WM7.3, P255 bis P266, P306, P307). Die Regeln dahinter stehen in Privatleben
public sealed partial class Beziehungsthema
{
    // ---- Fragen mit benannten Antworten ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Fragt den Spieler. Welche Antworten es gibt, hängt von der Lage ab, deshalb steht bei der Frage, wie sie heißen. Dahinter kann noch etwas Eigenes stehen.</summary>
    private void FrageMit(string art, TextRef text, string[] antworten, string vorschlag, string ohne, int tage, int von = 0, long zahl = 0, string extra = "", Anhaltegrund grund = Anhaltegrund.Frage, string endung = "") =>
        Fragt(art, text, antworten.Select(a => TextRef.Von("karriere_beziehungen.antwort_" + a + (endung.Length > 0 && K.Kern.Texte.Gibt("karriere_beziehungen.antwort_" + a + endung) ? endung : ""), text.Werte.Select(w => (w.Key, (object)w.Value)).ToArray())).ToArray(), Array.IndexOf(antworten, vorschlag), Array.IndexOf(antworten, ohne), K.Heute.AddDays(Math.Max(0, tage)), von, zahl, string.Join(',', antworten) + "|" + extra, grund);
    private void BeiWahl(string art, Action<Karrierefrage, string, string> tun) => K.Fragen.BeiAntwort("beziehungen/" + art, (f, w) => { int i = f.Angabe.IndexOf('|'); if (i > 0) tun(f, f.Angabe[..i].Split(',')[w], f.Angabe[(i + 1)..]); });
    /// <summary>Bei jeder Frage steht dabei, wie nah einem der ist, der fragt. Danach suchen sich die Texte ihre Fassung.</summary>
    private Karrierefrage Fragt(string art, TextRef text, IReadOnlyList<TextRef> antworten, int vorschlag, int ohne, DateOnly bis, int von = 0, long zahl = 0, string angabe = "", Anhaltegrund grund = Anhaltegrund.Frage) =>
        K.Fragen.Stelle("beziehungen/" + art, MitNaehe(text, von), antworten, vorschlag, ohne, bis, von, zahl, angabe, grund);

    public void Notiere(int wer, TextRef text) => Schreibe(wer, text);
    public void NotiereAm(DateOnly tag, int wer, TextRef text) => Schreibe(wer, text, tag);
    public string Naehe(int wer)
    {
        int ich = K.Spieler; if (ich == 0 || wer == 0 || wer == ich || K.Bestand.Finde(wer) is null) return "";
        if (Liiert(ich, wer)) return "partner"; if (IstRivale(ich, wer) || IstRivale(wer, ich)) return "rivale"; if (IstMentor(wer, ich)) return "mentor"; if (IstMentor(ich, wer)) return "schuetzling";
        return FindePaar(ich, wer) is { Familie: true } ? "familie" : Stufe(ich, wer) switch { Freundschaft.BesterFreund => "bester", Freundschaft.EngerFreund => "eng", Freundschaft.Freund => "freund", Freundschaft.Bekannter => "bekannt", _ => "fremd" };
    }
    private TextRef MitNaehe(TextRef t, int wer) => Naehe(wer) is { Length: > 0 } n && !t.Werte.ContainsKey("naehe") ? new TextRef(t.Schluessel, new Dictionary<string, string>(t.Werte) { ["naehe"] = n }) : t;

    /// <summary>Der Partner redet nur über eine Sache auf einmal.</summary>
    private bool PartnerFragt => K.Fragen.Offen.Any(f => f.Von == Er && f.Art.StartsWith("beziehungen/", StringComparison.Ordinal) && f.Art != "beziehungen/gefahr" && f.Art != "beziehungen/mitkommen");
    private (string, object) Wer2 => ("wer", Er > 0 ? Name(Er) : "");
    private bool WuerdeVerheimlichen(int gegen) => D.Trickst(Zuege(K.Spieler), Trick.PlanVerheimlichen, Sympathie(K.Spieler, gegen), false, false, false);

    private void VerbindeZuhause()
    {
        BeiWahl("zu_lange_weg", (f, w, _) => ZuLangeWeg(w));
        BeiWahl("luege", (f, w, x) => LuegeHeraus(w, (int)f.Zahl, x));
        BeiWahl("heimlich", (f, w, _) => HeimlichHeraus(w, (int)f.Zahl));
        BeiWahl("geld_berg", (f, w, x) => GeldFuerDenBerg(w, (int)f.Zahl, x));
        BeiWahl("angst", (f, w, _) => Angst(w, (int)f.Zahl));
        BeiWahl("andeutung", (f, w, _) => { if (w == "darauf_eingehen") Frage(Privatfrage.Heiraten); });
        BeiWahl("antrag", (f, w, _) => { if (!HabPartner) return; if (w == "heiraten_ja") Heirate(K.Spieler, Ich); else if (w == "heiraten_nein") WillNichtHeiraten(); });
        BeiWahl("hingehalten", (f, w, _) => Hingehalten(w, (int)f.Zahl));
        BeiWahl("hochzeit", (f, w, _) => Feiert(w));
        BeiWahl("kindname", (f, w, x) => { int i = "abc".IndexOf(w[^1]); K.Leute.NenneKind(K.Spieler, (int)f.Zahl, x.Split(';')[i]); });
        BeiWahl("pause_vorbei", (f, w, _) => { if (HabPartner) Frage(w.StartsWith("mutter_bleibt", StringComparison.Ordinal) ? Privatfrage.MutterBleibtZuhause : w.StartsWith("mutter_arbeitet", StringComparison.Ordinal) ? Privatfrage.MutterArbeitetWieder : Privatfrage.VaterBleibtZuhause); });
        BeiWahl("zu_wenig_leben", (f, w, _) => ZuWenigLeben(w, (int)f.Zahl));
        BeiWahl("mehr_verdient", (f, w, _) => { if (w == "besser_leben") LebtBesser(); });
        BeiWahl("kaufen", (f, w, _) => Kaufen(w));
        BeiWahl("kredit", (f, w, _) => Kredit(f, w));
        BeiWahl("trennung", (f, w, _) => TrennungGefragt(w)); BeiWahl("trennung_brief", (f, w, _) => TrennungGefragt(w));
        BeiWahl("umzug", (f, w, _) => UmzugGefragt(w));
        BeiWahl("reise_steht_an", (f, w, _) => VersprocheneReise(w));
        BeiWahl("polizei", (f, w, _) => Polizei(w));
        Auf<AmBergAngekommen>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler)) HatAngst(m.Fahrt); });
        Auf<UmzugBeschlossen>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) PartnerUndUmzug(m.Nach, m.Am); });
        Auf<BerufGewechselt>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) VerdientMehr(m); });
        Faellig("beziehungen/reise_bald", v => { if (K.SpielerLebt && HabPartner && Z.ReiseBis == (int)v.Zahl) ReiseStehtAn(); });
        Faellig("beziehungen/termin", v => { if (K.SpielerLebt && HabPartner && Z.TerminBis == (int)v.Zahl) { Z.TerminBis = 0; if (Ich.Heirat == 0) BrichtVersprechen("karriere_beziehungen.termin_vergessen"); } });
        Faellig("beziehungen/pause", v => { if (K.SpielerLebt && HabPartner && v.Zahl == Er) PauseVorbei(); });
        Faellig("beziehungen/durchhalten", _ => DurchgehaltenVorbei());
    }

    // ---- Zu lange weg, heimkommen (P255) -------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Zuhören ist ein gutes Gespräch, kürzer fahren ist ein Versprechen wie bei der Aussprache.</summary>
    private void ZuLangeWeg(string wahl)
    {
        if (!HabPartner) return;
        if (wahl == "zuhoeren") Redet(Er); else if (wahl == "kuerzer_fahren") VersprichtZuhause();
    }
    public void Redet(int wer) { var (v, s, _) = D.Berg.Werte(Folgeart.Geredet); Wirkt(wer, K.Spieler, v, s); Wirkt(K.Spieler, wer, v, s); Pruefe(wer, K.Spieler); }
    private void VersprichtZuhause() { Z.ZuhauseBis = K.Heute.AddMonths(6).DayNumber; Merke(DateOnly.FromDayNumber(Z.ZuhauseBis), "beziehungen/daheim", K.Spieler, Z.ZuhauseBis); Schreibe(Er, TextRef.Von("karriere_beziehungen.versprichst_zuhause", Wer2, ("bis", Datum(Z.ZuhauseBis)))); }
    private static string Datum(int tag) => DateOnly.FromDayNumber(tag).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Nach mehr als vier Wochen wieder zuhause. Wie der Empfang ausfällt, hängt daran, wie es zwischen ihnen steht.</summary>
    private void KommtHeim(string ziel, int tage)
    {
        if (!HabPartner || tage / 7.0 <= D.Mitkommen.Wochen) return;
        double punkt = D.Punkt(Zuege(Er), Ich.Heirat > 0 ? DateOnly.FromDayNumber(Ich.Heirat).Year : null, KinderDaheim(Ich) > 0);
        string wie = ErMag >= 80 ? "freut" : ErMag >= punkt + D.WiederGut ? "gut" : "kuehl";
        Schreibe(Er, TextRef.Von("karriere_beziehungen.heimkommen_" + wie, Wer2, ("tage", tage), ("ziel", ziel), ("kinder", KinderDaheim(Ich))));
    }

    // ---- Angst um ihn (P257) ----------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Auf dem Anmarsch kommt noch Post an. Der Partner schreibt, wenn die Tour gefährlicher klingt, als er aushält, oder wenn er ängstlich ist.
    /// ANNAHME: Umkehren kann nur anbieten, wer selbst leitet, denn allein heimfahren gibt es am Berg nicht.
    /// </summary>
    private void HatAngst(Fahrt f)
    {
        if (!HabPartner || f.Art != Fahrtart.Expedition || IstDabei(f, Er)) return; bool bang = (Wesen(Er) & Entscheiden.Wesen.Aengstlich) != 0;
        int stufe = Klingt(f); var (_, was) = Z.Gesagt.GetValueOrDefault(f.Nr, (stufe, Gesagt.Wahrheit)); if (!bang && (stufe <= RuhigBis(Ich) || was != Gesagt.Wahrheit)) return;
        var antworten = f.Leiter == K.Spieler ? new[] { "beruhigen", "keine_antwort", "umkehren" } : new[] { "beruhigen", "keine_antwort" };
        FrageMit("angst", TextRef.Von("karriere_beziehungen.frage_angst", Wer2, ("ziel", K.Regeln.Berge[f.Ziel].Name), ("stufe", stufe), ("grund", bang ? "aengstlich" : "gefaehrlich"), ("weg", K.Heute.Year < 1990 ? "brief" : "anruf")), antworten, "beruhigen", "keine_antwort", 14, Er, f.Nr);
    }
    private void Angst(string wahl, int nr)
    {
        if (!HabPartner) return; int er = Er;
        if (wahl == "beruhigen") { Redet(er); return; }
        if (wahl == "keine_antwort") { var (v, s, _) = D.Berg.Werte(Folgeart.Verschwiegen); Wirkt(er, K.Spieler, v, s); Schreibe(er, TextRef.Von("karriere_beziehungen.wartet_auf_antwort", Wer2)); return; }
        if (KehrtUm(nr)) { HaeltWort(K.Spieler, er, true); Schreibe(er, TextRef.Von("karriere_beziehungen.umgekehrt_fuer", Wer2)); }
    }
    /// <summary>Er bricht die eigene Expedition ab, bevor es am Berg richtig losgeht.</summary>
    private bool KehrtUm(int nr) { if (K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.AmBerg } f || f.Leiter != K.Spieler) return false; if (K.Seiten.BringtHeim(f)) return true; if (!K.Fern.BrichAb(f)) K.Zeit.BeendeBerg(f, Bergergebnis.Umgekehrt); return true; }

    // ---- Wenn etwas herauskommt (P257, P259), gerechnet wie jeder andere Vorwurf (P130, P240) ---------------------------------------------------------------------------------------

    /// <summary>Gibt er es zu, zählt das gebrochene Wort, und er kann sich entschuldigen. Streitet er es ab, glaubt es ihm der Partner nur, wenn er ihm noch vertraut, sonst kommt das Leugnen dazu.</summary>
    private bool Gestellt(string wahl)
    {
        int ich = K.Spieler, er = Er; if (wahl == "streitet_ab" && Vertrauen(er, ich) >= D.Berg.UnschuldigAb) { Schreibe(er, TextRef.Von("karriere_beziehungen.glaubt_dir", Wer2)); return false; }
        HaeltWort(ich, er, false); if (wahl == "gibt_zu") { Entschuldige(ich, er); return true; }
        var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); Wirkt(er, ich, v, s); Schreibe(er, TextRef.Von("karriere_beziehungen.glaubt_dir_nicht", Wer2)); return true;
    }
    private void LuegeFliegtAuf(int stufe, string grund, string ziel)
    {
        FrageMit("luege", TextRef.Von("karriere_beziehungen.frage_luege", Wer2, ("ziel", ziel.Length > 0 ? K.Regeln.Berge[ziel].Name : ""), ("grund", grund), ("stufe", stufe)), new[] { "gibt_zu", "streitet_ab" }, WuerdeVerheimlichen(Er) ? "streitet_ab" : "gibt_zu", "gibt_zu", 14, Er, stufe, grund);
    }
    private void LuegeHeraus(string wahl, int stufe, string grund)
    {
        if (!HabPartner || !Gestellt(wahl)) return; (Z.Ruhig, Z.Gute) = (D.RuhigBis(Zuege(Er)), 0); Sorge(stufe);
    }
    private void HeimlichHeraus(string wahl, int ueber) { if (HabPartner && Gestellt(wahl)) Anlass(D.ZuTeuer(ueber), "heimlich"); }

    // ---- Gemeinsames Geld für den Berg (P259) ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Eine geplante Expedition kostet mehr vom gemeinsamen Geld, als der Partner mitmacht. Überreden heißt offen nehmen, dann gilt der Ärger aus der Tabelle.
    /// Weniger nehmen heißt, für diese Fahrt nur so viel anzufassen, wie er mitmacht. Der Rest muss anderswo herkommen, sonst fehlt das Geld am Stichtag.
    /// </summary>
    public void WillGemeinsamesGeld(int fahrtNr, int kosten, Geldstufe stufe, bool lebenstraum)
    {
        int ich = K.Spieler; if (!HabPartner || !Ich.HatPartner || K.Fahrten.Finde(fahrtNr) is not { } f) return; int ueber = (int)stufe - GeldGrenze(ich, lebenstraum); if (ueber <= 0) return; for (int s = (int)stufe; s <= 5; s++) if (Z.Geld[s] > Tag - 365) return;
        int erlaubt = GeldGrenze(ich, lebenstraum) switch { <= 0 => 0, 1 => Math.Max(0, K.Geld.Konto(ich)) / 2, _ => Math.Max(0, K.Geld.Konto(ich)) };
        FrageMit("geld_berg", TextRef.Von("karriere_beziehungen.frage_geld_berg", Wer2, ("ziel", K.Regeln.Berge[f.Ziel].Name), ("geld", kosten), ("erlaubt", erlaubt), ("stufe", (int)stufe), ("traum", lebenstraum ? 1 : 0)),
            erlaubt > 0 ? new[] { "ueberreden", "weniger_nehmen", "heimlich_nehmen", "geld_lassen" } : new[] { "ueberreden", "heimlich_nehmen", "geld_lassen" }, WuerdeVerheimlichen(Er) && stufe is not (Geldstufe.GeldFuersHaus or Geldstufe.KreditAufsHaus) ? "heimlich_nehmen" : "ueberreden", "ueberreden", Math.Min(14, f.Abreise.DayNumber - Tag - 1), Er, fahrtNr, (int)stufe + ";" + erlaubt + ";" + (lebenstraum ? 1 : 0));
    }
    private void GeldFuerDenBerg(string wahl, int fahrtNr, string extra)
    {
        if (!HabPartner) return; var t = extra.Split(';').Select(x => int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); int ich = K.Spieler;
        switch (wahl)
        {
            case "ueberreden": NimmtGemeinsamesGeld(ich, (Geldstufe)t[0], t[2] != 0); break;
            case "heimlich_nehmen": NimmtGemeinsamesGeld(ich, (Geldstufe)t[0], t[2] != 0, true); break;
            case "weniger_nehmen": Z.Nur[fahrtNr] = t[1]; Redet(Er); break;
            case "geld_lassen": if (K.Fahrten.Finde(fahrtNr) is { Stand: Fahrtstand.Geplant } f) K.Fahrten.Heraus(f, ich, Ausfallgrund.Abgesagt); break;
        }
    }
    /// <summary>So viel vom gemeinsamen Konto hat er für diese Fahrt freigegeben. Nichts heißt, es gibt keine Abmachung.</summary>
    public int? FuerDieFahrt(int wer, int fahrtNr) => IstSpieler(wer) && Z.Nur.TryGetValue(fahrtNr, out int m) ? m : null;

    // ---- Heiraten (P261) -----------------------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Ein klares Nein kostet so viel wie das erste Jahr Hinhalten, dafür fragt er erst nach einem Jahr wieder, wie beim Zusammenziehen (P260).</summary>
    private void WillNichtHeiraten() { (Z.WillSeit, Z.Hingehalten, Z.NeinHeirat) = (0, 0, Tag); Anlass(D.Hinhalten(Zuege(Er), 1), "will_nicht_heiraten"); }
    private void Hingehalten(string wahl, int jahre)
    {
        if (!HabPartner || Ich.Heirat > 0) return;
        // Ein Termin beruhigt ihn für dieses Jahr. Hält man ihn nicht, ist es ein gebrochenes Wort
        if (wahl == "termin_versprechen") { Z.TerminBis = K.Heute.AddMonths(12).DayNumber; Merke(DateOnly.FromDayNumber(Z.TerminBis), "beziehungen/termin", K.Spieler, Z.TerminBis); Schreibe(Er, TextRef.Von("karriere_beziehungen.termin_steht", Wer2, ("bis", Datum(Z.TerminBis)))); return; }
        if (wahl == "ehrlich_sein") Wirkt(Er, K.Spieler, D.WortGehalten.V, 0);
        Anlass(D.Hinhalten(Zuege(Er), jahre), "hingehalten", null, "", ("jahre", jahre));
    }
    /// <summary>ANNAHME: Zu einem großen Fest kommen alle Freunde, je Gast so teuer wie ein Tag Urlaub, und mit jedem kommt man sich näher. Klein heißt ein Wochenende zu zweit.</summary>
    private void FragtNachFest()
    {
        int gaeste = Freunde(K.Spieler).Count, geld = (int)Math.Round((gaeste + 2) * D.Urlaub.JeTag); if (gaeste == 0 || K.Geld.Konto(K.Spieler) < geld) { Feiert("klein_feiern"); return; }      // ohne Freunde oder Geld gibt es nichts zu wählen
        FrageMit("hochzeit", TextRef.Von("karriere_beziehungen.frage_hochzeit", Wer2, ("gaeste", gaeste), ("geld", geld)), new[] { "gross_feiern", "klein_feiern" }, gaeste > 0 && K.Geld.Konto(K.Spieler) > geld && (Wesen(K.Spieler) & Entscheiden.Wesen.Verschlossen) == 0 ? "gross_feiern" : "klein_feiern", "klein_feiern", 14, Er, geld);
    }
    private void Feiert(string wahl)
    {
        if (!HabPartner) return; int ich = K.Spieler;
        if (wahl == "gross_feiern" && Freunde(ich) is var gaeste && K.Geld.Zahle(ich, (int)Math.Round((gaeste.Count + 2) * D.Urlaub.JeTag), Zahlgrund.Familie)) { foreach (int g in gaeste) Redet(g); Schreibe(Er, TextRef.Von("karriere_beziehungen.hochzeit_gross", Wer2, ("gaeste", gaeste.Count))); return; }
        GemeinsameZeit(2); Schreibe(Er, TextRef.Von("karriere_beziehungen.hochzeit_klein", Wer2));
    }

    // ---- Kinder (P263) ----------------------------------------------------------------------------------------------------------------------------------------------------------------------

    private void KindIstDa(int nummer)
    {
        Schreibe(Er, TextRef.Von(HabPartner ? "karriere_beziehungen.kind_da" : "karriere_beziehungen.kind_da_allein", Wer2, ("nummer", nummer)));
        // Ist die Pause der Mutter vorbei, kann man umstellen. Vorher bleibt es, wie es damals war
        if (HabPartner && KannKinder) Merke(K.Heute.AddMonths(D.Geburt.PauseBis).AddDays(1), "beziehungen/pause", K.Spieler, Er);
        var namen = K.Leute.Kindernamen(K.Spieler, nummer); if (namen.Count < 3) return;
        FrageMit("kindname", TextRef.Von("karriere_beziehungen.frage_kindname", Wer2, ("a", namen[0]), ("b", namen[1]), ("c", namen[2])), new[] { "kindname_a", "kindname_b", "kindname_c" }, "kindname_a", "kindname_a", 30, 0, nummer, string.Join(';', namen.Take(3)));
    }
    private void PauseVorbei()
    {
        if (!KannKinder || Kinder(K.Spieler) == 0 || _leben[Mutter].Pause > Tag) return; bool ich = Mutter == K.Spieler; string du = ich ? "_du" : "", erDu = ich ? "" : "_du";
        // Mit Namen statt Mutter und Vater. Was seine Figur täte: Wer mehr verdient, arbeitet, wenn das Geld sonst nicht reicht
        string vorschlag = K.Geld.Ueberschuss(K.Spieler) >= 0 ? "mutter_bleibt" + du : "mutter_arbeitet" + du;
        FrageMit("pause_vorbei", TextRef.Von(ich ? "karriere_beziehungen.frage_pause_vorbei_du" : "karriere_beziehungen.frage_pause_vorbei", Wer2, ("fehlt", Math.Max(0, -K.Geld.Ueberschuss(K.Spieler)))), new[] { "mutter_bleibt" + du, "mutter_arbeitet" + du, "vater_bleibt" + erDu }, vorschlag, "mutter_bleibt" + du, 30, Er);
    }

    // ---- Das gemeinsame Leben (P264) ----------------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wann er von der letzten geplanten Fahrt zurück ist. Ohne Fahrt gibt es nichts, bis zu dem der Partner durchhalten könnte.</summary>
    private DateOnly? NaechsteHeimkehr => K.Fahrten.Von(K.Spieler).Where(f => f.Stand == Fahrtstand.Geplant && f.Rueckkehr > K.Heute).Select(f => (DateOnly?)f.Rueckkehr).Max();
    private void ZuWenigLeben(string wahl, int fehlt)
    {
        if (!HabPartner) return;
        if (wahl == "mehr_goennen") { if (!LebtBesser()) Anlass(5 * fehlt, "zu_wenig_leben"); return; }
        // Bis zur nächsten Heimkehr hält er still. Hat sich dann nichts geändert, war es ein leeres Versprechen
        if (wahl == "durchhalten" && NaechsteHeimkehr is { } bis) { Z.Durchhalten = fehlt; Merke(bis.AddDays(1), "beziehungen/durchhalten", K.Spieler); return; }
        Anlass(5 * fehlt, "zu_wenig_leben", null, "", ("stufen", fehlt));
    }
    private void DurchgehaltenVorbei()
    {
        int fehlte = Z.Durchhalten; Z.Durchhalten = 0; if (!K.SpielerLebt || !HabPartner || fehlte == 0) return; int fehlt = K.Geld.FehltAmLeben(K.Spieler, Zugnamen(Er), ErMag, Z.Kaufwunsch > 0);
        if (fehlt == 0) { HaeltWort(K.Spieler, Er, true); return; } Schreibe(Er, TextRef.Von("karriere_beziehungen.nichts_geaendert", Wer2)); HaeltWort(K.Spieler, Er, false); PruefeTrennung(true);
    }
    /// <summary>Eine Stufe besser bei Food und Lifestyle, ab dem nächsten Monat. Gibt nein, wenn sie schon gut leben.</summary>
    private bool LebtBesser()
    {
        var h = K.Geld.Haushalt(K.Spieler); if (h.Lebensart == Lebensart.Gut || h.Schulden) return false; K.Geld.SetzeLebensart(K.Spieler, h.Lebensart + 1);
        Schreibe(Er, TextRef.Von("karriere_beziehungen.leben_besser", Wer2, ("art", (h.Lebensart + 1).ToString().ToLowerInvariant()))); return true;
    }
    /// <summary>Wer mehr verdient, von dem wird auch mehr erwartet. ANNAHME: Deutlich mehr ist es, wenn dem Partner deshalb jetzt eine Stufe am gemeinsamen Leben fehlt, die vorher nicht fehlte.</summary>
    private void VerdientMehr(BerufGewechselt m)
    {
        if (!HabPartner || !Ich.HatPartner || PartnerFragt) return; int lohn = K.Geld.Lohn(K.Spieler), vorher = Z.Lohn; Z.Lohn = lohn; if (vorher == 0 || lohn <= vorher || K.Geld.FehltAmLeben(K.Spieler, Zugnamen(Er), ErMag, Z.Kaufwunsch > 0) is not (> 0 and var fehlt) || fehlt <= Z.Fehlte) return;
        FrageMit("mehr_verdient", TextRef.Von("karriere_beziehungen.frage_mehr_verdient", Wer2, ("lohn", lohn), ("vorher", vorher)), new[] { "besser_leben", "alles_sparen" }, K.Planung.Bedeutung(K.Spieler) == Bedeutung.Lebensinhalt ? "alles_sparen" : "besser_leben", "alles_sparen", 30, Er);
    }
    private void FragtNachKauf(Wohnung w)
    {
        Z.Kaufwunsch = Tag; int preis = K.Geld.Kaufpreis(K.Spieler, w);
        FrageMit("kaufen", TextRef.Von("karriere_beziehungen.frage_kaufen", Wer2, ("wohnung", w.ToString().ToLowerInvariant()), ("preis", preis)), new[] { "kaufen_ja", "kaufen_warten", "erst_der_berg" }, K.Planung.Bedeutung(K.Spieler) == Bedeutung.Hobby ? "kaufen_ja" : "kaufen_warten", "kaufen_warten", 30, Er);
    }
    /// <summary>Warten heißt, das Geld bleibt fürs Haus gedacht (Stufe 3). „Erst der Berg“ sagt es ihm gleich: Der Ärger kommt sofort, dafür ist das Geld ein Jahr lang frei.</summary>
    private void Kaufen(string wahl)
    {
        if (!HabPartner) return; int ich = K.Spieler;
        if (wahl == "erst_der_berg") { NimmtGemeinsamesGeld(ich, Geldstufe.GeldFuersHaus, false); Z.Geld[(int)Geldstufe.GeldFuersHaus] = Tag; return; }
        if (wahl != "kaufen_ja") return; var h = K.Geld.Haushalt(ich); if (h.Eigen) return;
        // Das Größte, das die Bank mitmacht. Wie viel sie dafür leihen, entscheidet er (P138, WM-LÜCKEN F15)
        if (K.Geld.KannKaufen(ich) is { } w) FragtNachKredit(w); else Schreibe(Er, TextRef.Von("karriere_beziehungen.kauf_geplatzt", Wer2));
    }
    /// <summary>Alles leihen, die Hälfte oder nichts, jeweils mit Rate, Rest im Monat und was auf dem Konto bleibt. Was nicht reicht, steht nicht da.</summary>
    private void FragtNachKredit(Wohnung w)
    {
        int ich = K.Spieler, voll = K.Geld.Kaufkredit(ich, w); var wahl = new List<(string Art, int Kredit)>();
        foreach (var (art, kredit) in new[] { ("kredit_voll", voll), ("kredit_halb", voll / 2), ("kredit_ohne", 0) }) if (wahl.All(x => x.Kredit != kredit) && K.Geld.KaufVorschau(ich, w, kredit).Bleibt >= 0) wahl.Add((art, kredit));
        if (wahl.Count == 0) { Schreibe(Er, TextRef.Von("karriere_beziehungen.kauf_geplatzt", Wer2)); return; }
        var antworten = wahl.Select(x => { var v = K.Geld.KaufVorschau(ich, w, x.Kredit); return x.Kredit > 0 ? TextRef.Von("karriere_beziehungen.antwort_mit_kredit", ("kredit", v.Kredit), ("rate", v.Rate), ("monat", v.ImMonatUebrig), ("konto", v.Bleibt)) : TextRef.Von("karriere_beziehungen.antwort_kredit_ohne", ("monat", v.ImMonatUebrig), ("konto", v.Bleibt)); }).Append(TextRef.Von("karriere_beziehungen.antwort_doch_nicht")).ToArray();
        Fragt("kredit", TextRef.Von("karriere_beziehungen.frage_kredit", Wer2, ("wohnung", w.ToString().ToLowerInvariant()), ("preis", K.Geld.Kaufpreis(ich, w))), antworten, 0, antworten.Length - 1, K.Heute.AddDays(14), Er, (int)w, string.Join(",", wahl.Select(x => x.Kredit.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append("nein")) + "|" + w);
    }
    private void Kredit(Karrierefrage f, string wahl)
    {
        int ich = K.Spieler; if (!HabPartner || wahl == "nein" || K.Geld.Haushalt(ich).Eigen) return; var w = (Wohnung)f.Zahl; int kredit = int.Parse(wahl, System.Globalization.CultureInfo.InvariantCulture);
        if (K.Geld.KaufeWohnung(ich, w, kredit)) Schreibe(Er, TextRef.Von(K.Geld.Hauskredit(ich) > 0 ? "karriere_beziehungen.gekauft" : "karriere_beziehungen.gekauft_bar", Wer2, ("wohnung", w.ToString().ToLowerInvariant()), ("rate", K.Geld.Haushalt(ich).Raten))); else Schreibe(Er, TextRef.Von("karriere_beziehungen.kauf_geplatzt", Wer2));
    }

    // ---- Er geht (P265) ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Er will gehen. Auf einer Expedition erfährt man es aus einem Brief. Ist man nur kurz weg, sagt er es zuhause. Gibt nein, wenn er danach schon weg ist.</summary>
    private bool WillGehen()
    {
        int er = Er; var f = K.Fahrten.Laufende(K.Spieler); if (f is not null && f.Art != Fahrtart.Expedition) return true; Z.Geht = true;
        var text = TextRef.Von(f is null ? "karriere_beziehungen.frage_trennung" : "karriere_beziehungen.frage_trennung_brief", Wer2, ("grund", Z.Grund), ("kinder", KinderDaheim(Ich)), ("jahre", (int)((Tag - Ich.Seit) / Jahr)), ("ziel", f is null ? "" : K.Regeln.Berge[f.Ziel].Name));
        bool redet = Beziehungsregeln.EntschuldigtSich(Wesen(K.Spieler), Sympathie(K.Spieler, er));
        if (f is null) FrageMit("trennung", text, new[] { "gehen_lassen", "noch_einmal_reden" }, redet ? "noch_einmal_reden" : "gehen_lassen", "gehen_lassen", 14, er);
        else FrageMit("trennung_brief", text, f.Leiter == K.Spieler && f.Stand == Fahrtstand.AmBerg ? new[] { "weitermachen", "zurueckschreiben", "heimfahren" } : new[] { "weitermachen", "zurueckschreiben" }, redet ? "zurueckschreiben" : "weitermachen", "weitermachen", 14, er, f.Nr);
        return HabPartner && !Z.Geht;
    }
    private void TrennungGefragt(string wahl)
    {
        if (!HabPartner) return; int er = Er; Z.Geht = false;
        // Wer umkehrt, meint es ernst, das zählt wie ein gehaltenes Wort
        if (wahl == "heimfahren" && K.Fahrten.Laufende(K.Spieler) is { } f && KehrtUm(f.Nr)) { HaeltWort(K.Spieler, er, true); wahl = "noch_einmal_reden"; }
        if (wahl is "noch_einmal_reden" or "zurueckschreiben" or "heimfahren" && !Z.Geredet && Vertrauen(er, K.Spieler) >= D.Entschuldigung.Ab)
        {
            Z.Geredet = true; var (v, s, _) = D.Berg.Werte(Folgeart.StreitGeklaert); Wirkt(er, K.Spieler, v, s);
            if (ErMag >= Trennpunkt) { Schreibe(er, TextRef.Von("karriere_beziehungen.bleibt_doch", Wer2)); return; }
        }
        Schreibe(er, TextRef.Von("karriere_beziehungen.verlaesst_dich", Wer2, ("grund", Z.Grund), ("antwort", wahl))); TrenneSpieler();
    }
    private double Trennpunkt => D.Punkt(Zuege(Er), Ich.Heirat > 0 ? DateOnly.FromDayNumber(Ich.Heirat).Year : null, KinderDaheim(Ich) > 0);

    // ---- Umziehen (P264, P266) -------------------------------------------------------------------------------------------------------------------------------------------------------------------

    private void PartnerUndUmzug(string nach, DateOnly am)
    {
        if (!HabPartner || !Ich.HatPartner) return; if (ZiehtMit(K.Spieler, nach)) { Schreibe(Er, TextRef.Von("karriere_beziehungen.zieht_mit", Wer2, ("ort", Ortsnamen.ImSatz(K.Kern, nach)), ("am", Datum(am.DayNumber)))); return; }
        string hier = Wohnland(K.Spieler), dort = LandVon(nach, Wer(K.Spieler).Land); bool schulkind = Ich.Kinder.Any(t => !Ich.Fort.Contains(t) && (Tag - t) / Jahr is >= 6 and < 18);
        FrageMit("umzug", TextRef.Von("karriere_beziehungen.frage_umzug", Wer2, ("ort", Ortsnamen.ImSatz(K.Kern, nach)), ("grund", schulkind ? "schulkind" : hier == dort ? "will_nicht" : D.SelbeSprache(hier, dort) ? "ausland" : "sprache")), new[] { "hier_bleiben", "allein_ziehen", "sich_trennen" }, "hier_bleiben", "hier_bleiben", Math.Min(30, am.DayNumber - Tag - 1), Er);
    }
    private void UmzugGefragt(string wahl)
    {
        if (!HabPartner) return; if (wahl == "hier_bleiben") { K.Leute.SageUmzugAb(K.Spieler); Schreibe(Er, TextRef.Von("karriere_beziehungen.ihr_bleibt", Wer2)); } else if (wahl == "sich_trennen") Frage(Privatfrage.Trennen);
    }
    /// <summary>Mit ins Zelt zieht nur, wer mindestens zwei Punkte hat (P264). Sein Job muss einer sein, den man überall findet.</summary>
    public bool KommtInsZelt(int wer)
    {
        if (_leben.Finde(wer) is not { HatPartner: true, Partner: > 0 and var p }) return true; if (!IstSpieler(wer)) return K.Geld.ZeltPunkte(Zugnamen(p), Sympathie(p, wer));
        bool ja = K.Geld.ZeltPunkte(Zugnamen(p), ErMag); Schreibe(p, TextRef.Von(ja ? "karriere_beziehungen.zelt_ja" : "karriere_beziehungen.zelt_nein", ("wer", Name(p)))); return ja;
    }

    // ---- Die versprochene Reise (P306) ------------------------------------------------------------------------------------------------------------------------------------------------------------------

    private void VersprichtReise(DateOnly bis) { Z.ReiseBis = bis.DayNumber; Merke(bis, "beziehungen/versprochen", K.Spieler, Z.ReiseBis); if (bis.AddDays(-30) > K.Heute) Merke(bis.AddDays(-30), "beziehungen/reise_bald", K.Spieler, Z.ReiseBis); }
    private void ReiseStehtAn()
    {
        var antworten = Z.Verschoben ? new[] { "reise_fahren", "reise_brechen" } : new[] { "reise_fahren", "reise_verschieben", "reise_brechen" };
        FrageMit("reise_steht_an", TextRef.Von("karriere_beziehungen.frage_reise_steht_an", Wer2, ("bis", Datum(Z.ReiseBis)), ("tage", D.Urlaub.Versprochen)), antworten, "reise_fahren", "reise_brechen", 7, Er);
    }
    private void VersprocheneReise(string wahl)
    {
        if (!HabPartner || Z.ReiseBis == 0) return; if (wahl == "reise_brechen") { Z.ReiseBis = 0; BrichtVersprechen("karriere_beziehungen.reise_vergessen"); return; }
        // ANNAHME: Einmal lässt er sich auf nächstes Jahr vertrösten
        if (wahl == "reise_verschieben") { Z.Verschoben = true; VersprichtReise(DateOnly.FromDayNumber(Z.ReiseBis).AddMonths(12)); Schreibe(Er, TextRef.Von("karriere_beziehungen.reise_verschoben", Wer2, ("bis", Datum(Z.ReiseBis)))); return; }
        for (int t = 1; Tag + t + D.Urlaub.Versprochen <= Z.ReiseBis; t++) if (FahrtZusammenWeg(K.Heute.AddDays(t), D.Urlaub.Versprochen)) { Schreibe(Er, TextRef.Von("karriere_beziehungen.reise_geplant", Wer2, ("am", Datum(Tag + t)))); return; }
        Schreibe(Er, TextRef.Von("karriere_beziehungen.reise_geht_nicht", Wer2, ("grund", K.Geld.Konto(K.Spieler) < D.Urlaub.JeTag * D.Urlaub.Versprochen * 2 ? "geld" : "zeit")));
    }

    /// <summary>
    /// Bis 1973 durften in der Bundesrepublik nur Verheiratete ein Zelt teilen. ANNAHME: Die Polizei kommt beim ersten gemeinsamen Urlaub einmal vorbei. Wer es zugibt, fährt am nächsten Tag heim, das zweite Zelt kostet so viel wie ein Platz im Monat,
    /// und wer sich verheiratet stellt, bringt einen Partner in Verlegenheit, der ohne Trauschein nicht zusammenziehen würde (P260).
    /// </summary>
    private void KommtDiePolizei()
    {
        if (Z.PolizeiWar || !HabPartner || Ich.Heirat > 0 || K.Heute.Year > 1973 || Wohnland(K.Spieler) != "Deutschland") return; Z.PolizeiWar = true;
        FrageMit("polizei", TextRef.Von("karriere_beziehungen.frage_polizei", Wer2, ("jahr", K.Heute.Year)), new[] { "verheiratet_stellen", "zugeben_unverheiratet", "zweites_zelt" }, KopfReicht(Er) ? "verheiratet_stellen" : "zweites_zelt", "zugeben_unverheiratet", 0, Er);
    }
    private void Polizei(string wahl)
    {
        if (!HabPartner) return; int ich = K.Spieler;
        if (wahl == "verheiratet_stellen") { if (!KopfReicht(Er)) { var (v, s, _) = D.Berg.Werte(Folgeart.UnfaireAuswahl); Wirkt(Er, ich, v, s); Schreibe(Er, TextRef.Von("karriere_beziehungen.polizei_peinlich", Wer2)); } else Schreibe(Er, TextRef.Von("karriere_beziehungen.polizei_geglaubt", Wer2)); return; }
        if (wahl == "zweites_zelt" && K.Geld.Zahle(ich, (int)D.Urlaub.JeTag, Zahlgrund.Familie)) { Schreibe(Er, TextRef.Von("karriere_beziehungen.polizei_zelt", Wer2, ("geld", (int)D.Urlaub.JeTag))); return; }
        // Der Urlaub ist vorbei, es zählen nur die Tage bis heute
        int war = Math.Max(0, Tag - Z.UrlaubAb); for (var t = K.Heute; t.DayNumber < Z.UrlaubBis; t = t.AddDays(1)) K.Kalender.SetzeTag(t, null); (Z.UrlaubTage, Z.UrlaubBis) = (war, Tag); K.Vormerkliste.StreicheAlle("beziehungen/urlaub"); Schreibe(Er, TextRef.Von("karriere_beziehungen.polizei_heim", Wer2)); UrlaubVorbei();
    }
}
