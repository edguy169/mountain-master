namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Die Texte des Themas für die Seiten. Zu jeder Kennung gibt es einen in spiel/texte/karriere_geld.en.json und .de.json, eine Prüfung achtet darauf.</summary>
public static class Geldtexte
{
    private static readonly HashSet<string> Alle = new(StringComparer.Ordinal)
    {
        "karriere_geld.beruf_unemployed", "karriere_geld.beruf_student", "karriere_geld.beruf_apprentice", "karriere_geld.beruf_professional_climber", "karriere_geld.beruf_general_worker",
        "karriere_geld.beruf_factory_industrial", "karriere_geld.beruf_office_admin", "karriere_geld.beruf_tradesperson", "karriere_geld.beruf_teacher", "karriere_geld.beruf_engineer",
        "karriere_geld.beruf_camera", "karriere_geld.beruf_doctor", "karriere_geld.beruf_lawyer", "karriere_geld.beruf_construction", "karriere_geld.beruf_ski_work", "karriere_geld.beruf_forestry",
        "karriere_geld.beruf_mountain_guide", "karriere_geld.beruf_part_time_5", "karriere_geld.beruf_part_time_11", "karriere_geld.beruf_part_time_16", "karriere_geld.beruf_state_climber",
        "karriere_geld.beruf_wealthy", "karriere_geld.nein_zujung", "karriere_geld.nein_kannzuwenig", "karriere_geld.nein_gibteshiernicht", "karriere_geld.nein_keinabitur",
        "karriere_geld.nein_kannnichtdavonleben", "karriere_geld.nein_staatskader", "karriere_geld.nein_nochnichtanerkannt", "karriere_geld.rat_vomkletternleben", "karriere_geld.rat_bergfuehrer",
        "karriere_geld.rat_mehrfreietage", "karriere_geld.rat_geldreichtnicht", "karriere_geld.fehlt_nurderlohn", "karriere_geld.fehlt_spruch", "karriere_geld.fehlt_verwarnung",
        "karriere_geld.fehlt_kuendigung", "karriere_geld.buchung_lohn", "karriere_geld.buchung_verein", "karriere_geld.buchung_firma", "karriere_geld.buchung_stiftung",
        "karriere_geld.buchung_foerderer", "karriere_geld.buchung_buch", "karriere_geld.buchung_vortrag", "karriere_geld.buchung_film", "karriere_geld.buchung_fuehren",
        "karriere_geld.buchung_verkauf", "karriere_geld.buchung_sonstiges", "karriere_geld.buchung_presse", "karriere_geld.buchung_werbung", "karriere_geld.buchung_kredit",
        "karriere_geld.buchung_familie", "karriere_geld.buchung_zurueck", "karriere_geld.buchung_erbe", "karriere_geld.buchung_reise", "karriere_geld.buchung_ausruestung", "karriere_geld.buchung_genehmigung",
        "karriere_geld.buchung_traeger", "karriere_geld.buchung_essen", "karriere_geld.buchung_wohnen", "karriere_geld.buchung_rettung", "karriere_geld.buchung_umzug",
        "karriere_geld.buchung_lernen", "karriere_geld.buchung_fahrzeug", "karriere_geld.buchung_kreditrate", "karriere_geld.buchung_versicherung", "karriere_geld.buchung_wetter", "karriere_geld.buchung_nachschub", "karriere_geld.wohnung_camping",
        "karriere_geld.wohnung_klein", "karriere_geld.wohnung_gross", "karriere_geld.wohnung_haus", "karriere_geld.lebensart_sparsam", "karriere_geld.lebensart_normal",
        "karriere_geld.lebensart_gut", "karriere_geld.fahrzeug_keins", "karriere_geld.fahrzeug_motorrad", "karriere_geld.fahrzeug_kleinesauto", "karriere_geld.fahrzeug_grossesauto",
        "karriere_geld.versicherung_zugefaehrlich", "karriere_geld.versicherung_ohneseil", "karriere_geld.versicherung_kriegsgebiet", "karriere_geld.versicherung_niemandkommt",
        "karriere_geld.versicherung_zuvielerettungen", "karriere_geld.ja", "karriere_geld.nein", "karriere_geld.angebot_firma", "karriere_geld.angebot_foerderer", "karriere_geld.angebot_foerderer_leben", "karriere_geld.angebot_foerderer_berge", "karriere_geld.vertragsende",
        "karriere_geld.stiftung_ja", "karriere_geld.stiftung_zuwenig", "karriere_geld.stiftung_niemandausdemland", "karriere_geld.stiftung_passtnicht", "karriere_geld.stiftung_schonbezahlt",
        "karriere_geld.stiftung_zuweitweg", "karriere_geld.stiftung_abgesagtohnegrund", "karriere_geld.stiftung_zuspaet", "karriere_geld.stiftung_schongefragt", "karriere_geld.rechte_jederalles",
        "karriere_geld.rechte_erstderleiter", "karriere_geld.rechte_allesdemleiter", "karriere_geld.medium_buch", "karriere_geld.medium_exklusivrechte", "karriere_geld.medium_film",
        "karriere_geld.medienvertrag_nurfuerdietour", "karriere_geld.medienvertrag_erstdietour", "karriere_geld.medienvertrag_frei", "karriere_geld.ziel_talente", "karriere_geld.ziel_alpen",
        "karriere_geld.ziel_hoehe", "karriere_geld.ziel_grossewaende", "karriere_geld.ziel_neues", "karriere_geld.ziel_saubererstil", "karriere_geld.ziel_frauen", "karriere_geld.bild_ja",
        "karriere_geld.bild_hatkeins", "karriere_geld.bild_magnicht", "karriere_geld.bild_hatselbstetwasvor", "karriere_geld.geldfehlt", "karriere_geld.verlag_buch",
        "karriere_geld.verlag_exklusivrechte", "karriere_geld.verlag_film", "karriere_geld.stiftung_plannichtfertig",
    };

    private static TextRef T(string gruppe, string name, params (string, object)[] werte)
    {
        string s = string.Concat("karriere_geld", ".", gruppe, "_", name.ToLowerInvariant());
        return Alle.Contains(s) ? TextRef.Von(s, werte) : throw new KeyNotFoundException("Kein Text für " + s);
    }

    /// <summary>Der Beruf. Ohne Angabe ist der des Spielers gemeint, bei jemand anderem muss dabeistehen, ob es eine Frau ist (TEXTE 3).</summary>
    public static TextRef Beruf(string kennung) => T("beruf", kennung);
    public static TextRef Beruf(string kennung, bool frau) => T("beruf", kennung, ("frau", frau ? 1 : 0));
    public static TextRef Von(Berufshindernis h) => T("nein", h.ToString());
    public static TextRef Von(Berufsgrund g) => T("rat", g.ToString());
    public static TextRef Von(Fehltage f) => T("fehlt", f.Folge.ToString(), ("tage", f.Tage));
    public static TextRef Von(Buchung b) => T("buchung", b.Was);
    public static TextRef Von(Wohnung w) => T("wohnung", w.ToString());
    public static TextRef Von(Lebensart a) => T("lebensart", a.ToString());
    public static TextRef Von(Fahrzeug f) => T("fahrzeug", f.ToString());
    public static TextRef Von(Versicherungsnein n) => T("versicherung", n.ToString());

    public static TextRef Ja => TextRef.Von("karriere_geld.ja");
    public static TextRef Nein => TextRef.Von("karriere_geld.nein");
    internal static TextRef Angebot(Geberangabe g, Vertrag v, int tage) => g.Art == "firma"
        ? T("angebot", "firma", ("name", g.Name), ("jahr", v.Bis!.Value.Year.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("fixum", v.Fixum), ("beitrag", v.Beitrag), ("tage", tage))
        : T("angebot", v.Beitrag <= 0 ? "foerderer_leben" : v.Fixum <= 0 ? "foerderer_berge" : "foerderer", ("name", g.Name), ("fixum", v.Fixum), ("beitrag", v.Beitrag));
    public static TextRef Von(VertragBeendet b) => TextRef.Von("karriere_geld.vertragsende", ("name", b.Name));
    public static TextRef Von(StiftungEntschieden s, string name) => s.Nein != Stiftungsnein.Keins ? Von(s.Nein) : T("stiftung", s.Betrag > 0 ? "ja" : "zuwenig", s.Betrag > 0 ? new (string, object)[] { ("name", name), ("betrag", s.Betrag) } : new (string, object)[] { ("name", name) });
    public static TextRef Von(Stiftungsnein n) => T("stiftung", n.ToString());
    public static TextRef Von(Rechtestufe r) => T("rechte", r.ToString());
    public static TextRef Von(Medium m) => T("medium", m.ToString());
    public static TextRef Von(Medienangebot a, string berg) => T("verlag", a.Was.ToString(), ("berg", berg), ("vorschuss", a.Vorschuss));
    public static TextRef Von(Medienvertragsart a) => T("medienvertrag", a.ToString());
    public static TextRef Von(Foerderziel z) => T("ziel", z.ToString());
    public static TextRef Von(Bildantwort b) => T("bild", b.ToString());
    public static TextRef Von(GeldFehlt g) => TextRef.Von("karriere_geld.geldfehlt", ("betrag", g.Betrag));
}
