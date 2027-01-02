using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Was der Spieler mit Freunden und Bekannten erlebt, als Ereignis mit Antworten (WM7.3, P87, P196, P239, P268, P271 bis P273, P280, P305)
public sealed partial class Beziehungsthema
{
    /// <summary>Wen er schon einmal wiedergetroffen hat, damit es je Person nur einmal kommt, und ab wann wieder jemand fragt.</summary>
    private readonly SortedSet<int> _wieder = new(); private int _wiederAb;

    private void VerbindeBekannte()
    {
        BeiWahl("schuld", (f, w, _) => { if (w == "widerspricht") Wehrt(f.Von, 1); else if (w == "macht_oeffentlich") Wehrt(f.Von, 2); });
        BeiWahl("wiedergetroffen", (f, w, _) => { if (w == "zusammen_los") GehtMitIhmLos(f.Von); });
        BeiWahl("tour_zu_zweit", (f, w, extra) => { var a = extra.Split('\t'); if (w == "abgemacht" && a.Length == 4 && K.SpielerLebt && Lebt(f.Von)) MachtAus(f.Von, a[0], a[1], DateOnly.FromDayNumber(int.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture)), int.Parse(a[3], System.Globalization.CultureInfo.InvariantCulture)); });
        BeiWahl("freund_getrennt", (f, w, _) => { if (!Lebt(f.Von) || w == "nichts_tun") return; K.Leute.Erholt(f.Von, 1); if (w == "anrufen") { Redet(f.Von); Schreibe(f.Von, TextRef.Von("karriere_beziehungen.angerufen", ("wer", Name(f.Von)))); } else if (w == "mit_ihm_los") { Redet(f.Von); GehtMitIhmLos(f.Von); } });
        BeiWahl("paar_getrennt", (f, w, _) => { if (w != "raushalten") HaeltZu(w == "zu_ihm" ? f.Von : (int)f.Zahl, w == "zu_ihm" ? (int)f.Zahl : f.Von); });
        BeiWahl("traum_weg", (f, w, _) => RaetZumTraum(f.Von, w, (int)f.Zahl));
        BeiWahl("vorschlagen", (f, w, _) => { if (w != "schlaegt_vor") return; bool ja = LegtWortEin(K.Spieler, f.Von, (int)f.Zahl); if (Lebt(f.Von)) Schreibe(f.Von, TextRef.Von(ja ? "karriere_beziehungen.vorschlag_ja" : "karriere_beziehungen.vorschlag_nein", ("wer", Name(f.Von)))); });
        Auf<Umgezogen>(m => { if (Befreundet(m.Wer) && K.Geld.Haushalt(m.Wer).Wohnung != Wohnung.Camping) Schreibe(m.Wer, TextRef.Von("karriere_beziehungen.bekannte_umgezogen", ("wer", Name(m.Wer)), ("ort", Ortsnamen.ImSatz(K.Kern, m.Nach)), ("von", Ortsnamen.ImSatz(K.Kern, m.Von)), ("nah", K.Zeit.WohnenNah(K.Spieler, m.Wer) ? 1 : 0))); });
        Auf<WohnungGewechselt>(m =>
        {
            if (!Befreundet(m.Wer) || (m.Alt == Wohnung.Camping) == (m.Neu == Wohnung.Camping)) return; string grund = K.Geld.Vertraege(m.Wer).Count > 0 ? "sponsor" : Kinder(m.Wer) > 0 ? "kind" : "arbeit";
            Schreibe(m.Wer, TextRef.Von(m.Neu == Wohnung.Camping ? "karriere_beziehungen.bekannte_zelt" : "karriere_beziehungen.bekannte_aus_zelt_" + grund, ("wer", Name(m.Wer)), ("ort", Ortsnamen.ImSatz(K.Kern, Wer(m.Wer).Heimat)), ("grund", grund)));
        });
        // Mit dem ersten Geld vom Sponsor zieht einer in eine Wohnung oder eben nicht (P268). Nach einem Jahr weiß man es
        Auf<VertragGeschlossen>(m => { if (m.Geber is Geberart.Firma or Geberart.Foerderer && Befreundet(m.Wer) && K.Geld.Haushalt(m.Wer).Wohnung == Wohnung.Camping && K.Geld.Vertraege(m.Wer).Count == 1) Merke(K.Heute.AddYears(1).AddDays(1), "beziehungen/zelt_noch", m.Wer, 0, m.Name); });
        Faellig("beziehungen/zelt_noch", v => { if (Befreundet(v.Wer) && K.Geld.Haushalt(v.Wer).Wohnung == Wohnung.Camping) Schreibe(v.Wer, TextRef.Von("karriere_beziehungen.bekannte_bleibt_im_zelt", ("wer", Name(v.Wer)), ("sponsor", v.Angabe))); });
        Auf<BerufGewechselt>(m => { if (m.Neu == Geld.Berufe.Profi && Befreundet(m.Wer)) Schreibe(m.Wer, TextRef.Von(m.Alt == Geld.Berufe.Student ? "karriere_beziehungen.bekannte_profi_studium" : m.Alt is Geld.Berufe.Arbeitslos or Geld.Berufe.Reich or Geld.Berufe.Staat ? "karriere_beziehungen.bekannte_profi_ohne" : "karriere_beziehungen.bekannte_profi", ("wer", Name(m.Wer)), ("war", m.Alt), ("geld", K.Geld.Klettergeld(m.Wer)))); });
        Auf<GeldFehlt>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && Befreundet(m.Wer) && !m.Fahrt.Leute.Contains(K.Spieler)) { int n = Kinder(m.Wer); Schreibe(m.Wer, TextRef.Von(n > 0 ? "karriere_beziehungen.bekannte_geld_kinder" : "karriere_beziehungen.bekannte_geld_fehlt", ("wer", Name(m.Wer)), ("ziel", K.Regeln.Berge[m.Fahrt.Ziel].Name), ("kinder", n), ("betrag", m.Betrag))); } });
        Auf<AndererWarSchneller>(m => { if (Befreundet(m.Wer)) FreundVerliertTraum(m); });
    }
    private bool Befreundet(int wer) => K.SpielerLebt && !IstSpieler(wer) && Lebt(wer) && !Liiert(wer, K.Spieler) && Stufe(K.Spieler, wer) >= Freundschaft.Freund;

    // ---- Zusammen losgehen --------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Man trifft jemanden, den man schon kennt, wieder auf der Hütte, dem Zeltplatz oder im Klettergarten. ANNAHME: Je Person einmal und höchstens einmal im Monat, solange man noch nie zusammen unterwegs war.</summary>
    private void TrifftWieder(int a, int b, Kennenlernort wo)
    {
        int ich = K.Spieler, wer = a == ich ? b : a; if (!K.SpielerLebt || a != ich && b != ich || wo is not (Kennenlernort.Huette or Kennenlernort.Klettergarten) || Tag < _wiederAb || _wieder.Contains(wer) || FindePaar(ich, wer) is { Touren: > 0 } || !K.Leute.KannKlettern(ich) || !K.Leute.KannKlettern(wer) || K.Bestand.Alter(ich) < 18) return;
        _wieder.Add(wer); _wiederAb = Tag + 30;
        FrageMit("wiedergetroffen", TextRef.Von("karriere_beziehungen.frage_wiedergetroffen", ("wer", Name(wer)), ("wo", wo.ToString().ToLowerInvariant())), new[] { "zusammen_los", "ein_andermal" }, Sympathie(ich, wer) >= D.Berg.Grundwert ? "zusammen_los" : "ein_andermal", "ein_andermal", 7, wer, 0, "", Anhaltegrund.Einladung);
    }
    private void GehtMitIhmLos(int wer)
    {
        if (!K.SpielerLebt || !Lebt(wer)) return; int ich = K.Spieler; if (K.Leute.KannKlettern(ich) && K.Leute.KannKlettern(wer) && SucheTour(ich, wer, Math.Min(K.Leute.Koennen(ich, Faehigkeit.Fels), K.Leute.Koennen(wer, Faehigkeit.Fels)), false) is { } t)
        {
            // Erst sagt man, was man vorhat, ausgemacht ist es mit dem Ja (WM-FUNDE 3, S F5)
            var r = K.Zeit.Reise(ich, t.Ziel, t.Ab); int tage = r.TageHin + t.Tage + r.TageZurueck; var u = K.Geld.Urlaub(ich, t.Ab, t.Ab.AddDays(tage - 1)); bool will = K.Planung.KaemeMit(ich, wer, t.Ziel, t.Ab, t.Ab.AddDays(tage)).Grund != Neingrund.MachtErNie && u.Geht && !u.Kuendigung;
            FrageMit("tour_zu_zweit", TextRef.Von(u.VerlorenerLohn > 0 ? "karriere_beziehungen.frage_tour_zu_zweit_lohn" : "karriere_beziehungen.frage_tour_zu_zweit", ("wer", Name(wer)), ("ziel", K.Regeln.Berge[t.Ziel].Name), ("am", Datum(t.Ab.DayNumber)), ("tage", tage), ("m", u.VerlorenerLohn)), new[] { "abgemacht", "doch_nicht_los" }, will ? "abgemacht" : "doch_nicht_los", "doch_nicht_los", 3, wer, 0, string.Join('\t', t.Ziel, t.Route, t.Ab.DayNumber, t.Tage), Anhaltegrund.Einladung); return;
        }
        Schreibe(wer, TextRef.Von("karriere_beziehungen.kein_termin", ("wer", Name(wer))));
    }

    private void MachtAus(int wer, string ziel, string route, DateOnly ab, int tage)
    {
        int ich = K.Spieler; Schreibe(wer, K.Leute.KannKlettern(ich) && K.Leute.KannKlettern(wer) && ab > K.Heute && MachAus(ich, wer, ziel, route, ab, tage) is { } f ? TextRef.Von("karriere_beziehungen.tour_ausgemacht", ("wer", Name(wer)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("am", Datum(f.Abreise.DayNumber))) : TextRef.Von("karriere_beziehungen.kein_termin", ("wer", Name(wer))));
    }

    // ---- Trennungen bei Freunden (P196) --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer sich trennt, erzählt es seinen Freunden. Ist man mit beiden befreundet, will man es keinem von beiden falsch machen. Gibt nein, wenn es kein Freund ist.</summary>
    private bool FreundTrenntSich(int wer, int partner)
    {
        if (!Befreundet(wer)) { if (partner == 0 || !Befreundet(partner)) return false; (wer, partner) = (partner, wer); }
        if (partner != 0 && Befreundet(partner)) { FrageMit("paar_getrennt", TextRef.Von("karriere_beziehungen.frage_paar_getrennt", ("wer", Name(wer)), ("partner", Name(partner))), new[] { "zu_ihm", "zu_ihr", "raushalten" }, "raushalten", "raushalten", 14, wer, partner); return true; }
        FrageMit("freund_getrennt", TextRef.Von("karriere_beziehungen.frage_freund_getrennt", ("wer", Name(wer)), ("kinder", _leben[wer].Fort.Count)), new[] { "anrufen", "mit_ihm_los", "nichts_tun" }, "anrufen", "nichts_tun", 14, wer); return true;
    }
    /// <summary>ANNAHME: Zu einem zu halten zählt für ihn wie ein gehaltenes Wort, der andere nimmt es einem so übel wie einen verlorenen Platz.</summary>
    private void HaeltZu(int wer, int gegen)
    {
        if (Lebt(wer)) { Aendere(wer, K.Spieler, D.WortGehalten.V, D.WortGehalten.S); Schreibe(wer, TextRef.Von("karriere_beziehungen.haelt_zu", ("wer", Name(wer)))); }
        NimmtEsUebel(gegen, K.Spieler);
    }
    public void NimmtEsUebel(int wer, int wem) { if (!Lebt(wer)) return; var (v, s, _) = D.Berg.Werte(Folgeart.PlatzBekommen); Aendere(wer, wem, v, s); }

    // ---- Einem Freund wurde der Traum weggeschnappt (P280) -----------------------------------------------------------------------------------------------------------------------

    private void FreundVerliertTraum(AndererWarSchneller m)
    {
        bool weiter = m.Weg is not (Traumweg.LaesstEs or Traumweg.NurNochNormal);
        FrageMit("traum_weg", TextRef.Von(weiter ? "karriere_beziehungen.frage_traum_weg_weiter" : "karriere_beziehungen.frage_traum_weg_schluss", ("wer", Name(m.Wer)), ("ziel", m.Traum.Berg.Length > 0 ? K.Regeln.Berge[m.Traum.Berg].Name : ""), ("weg", m.Weg.ToString().ToLowerInvariant())), new[] { "mut_machen", "abraten", "raushalten" }, "mut_machen", "raushalten", 14, m.Wer, weiter ? 1 : 0, m.Traum.Nr + ";" + m.Traum.Berg);
    }
    /// <summary>Auf einen Freund hört er, wenn er ihm so vertraut wie ein Leiter einem Mentor, der ein Wort einlegt (60, P273). Sonst bleibt es beim Gespräch.</summary>
    private void RaetZumTraum(int wer, string wahl, int weiter)
    {
        if (!Lebt(wer) || wahl == "raushalten") return; Redet(wer); if (!HoertAufDenSpieler(wer)) { Schreibe(wer, TextRef.Von("karriere_beziehungen.hoert_nicht", ("wer", Name(wer)))); return; }
        if (wahl == "mut_machen" && weiter == 0) { K.Planung.PlaneNeu(wer); K.Leute.Erholt(wer, 1); Schreibe(wer, TextRef.Von("karriere_beziehungen.sucht_neuen_traum", ("wer", Name(wer)))); }
        else if (wahl == "mut_machen") { K.Leute.Erholt(wer, 1); Schreibe(wer, TextRef.Von("karriere_beziehungen.bleibt_dran", ("wer", Name(wer)))); }
        else { K.Planung.GibTraumAuf(wer); Schreibe(wer, TextRef.Von("karriere_beziehungen.laesst_den_traum", ("wer", Name(wer)))); }
    }
    public bool HoertAufDenSpieler(int wer) => K.SpielerLebt && Lebt(wer) && Vertrauen(wer, K.Spieler) >= ((Wesen(wer) & Entscheiden.Wesen.Stur) != 0 ? D.Fuersprache.Kontrollierend : D.Fuersprache.Vertraut);

    // ---- Er ist ganz anders, als man dachte (P305) ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Auf der ersten gemeinsamen Tour merkt man, wenn der andere außerhalb der Spanne liegt, in der man ihn vorher gesehen hat.</summary>
    private void MerktWieGutErIst(int wer)
    {
        int ich = K.Spieler, was = -1; double weit = 0; foreach (int f in KamVor(wer)) { var x = Schaetzt(ich, wer, (Faehigkeit)f); double echt = K.Leute.Koennen(wer, (Faehigkeit)f), d = echt > x.Bis ? echt - x.Bis : echt < x.Von ? echt - x.Von : 0; if (Math.Abs(d) > Math.Abs(weit)) (was, weit) = (f, d); }
        if (was >= 0) Schreibe(wer, TextRef.Von(weit > 0 ? "karriere_beziehungen.besser_als_gedacht" : "karriere_beziehungen.schlechter_als_gedacht", ("wer", Name(wer)), ("worin", ((Faehigkeit)was).ToString().ToLowerInvariant())));
    }

    // ---- Ein Platz für den eigenen Schützling (P273) -----------------------------------------------------------------------------------------------------------------------------------

    private bool FragtNachSchuetzling(Fahrt f)
    {
        int ich = K.Spieler; if (!K.SpielerLebt || Schuetzlinge(ich).Count == 0 || !f.Leute.Contains(ich) && !Kennt(f.Leiter, ich)) return false;
        foreach (int s in Schuetzlinge(ich)) if (PasstAufDenPlatz(ich, s, f)) { FrageMit("vorschlagen", TextRef.Von("karriere_beziehungen.frage_vorschlagen", ("wer", Name(s)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("leiter", Name(f.Leiter))), new[] { "schlaegt_vor", "schlaegt_nicht_vor" }, "schlaegt_vor", "schlaegt_nicht_vor", Math.Min(14, f.Abreise.DayNumber - Tag - 1), s, f.Nr); return true; }
        return false;
    }
}
