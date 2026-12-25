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
        "karriere_geld.buchung_familie", "karriere_geld.buchung_zurueck", "karriere_geld.buchung_reise", "karriere_geld.buchung_ausruestung", "karriere_geld.buchung_genehmigung",
        "karriere_geld.buchung_traeger", "karriere_geld.buchung_essen", "karriere_geld.buchung_wohnen", "karriere_geld.buchung_rettung", "karriere_geld.buchung_umzug",
        "karriere_geld.buchung_lernen", "karriere_geld.buchung_fahrzeug", "karriere_geld.buchung_kreditrate", "karriere_geld.buchung_versicherung", "karriere_geld.wohnung_camping",
        "karriere_geld.wohnung_klein", "karriere_geld.wohnung_gross", "karriere_geld.wohnung_haus", "karriere_geld.lebensart_sparsam", "karriere_geld.lebensart_normal",
        "karriere_geld.lebensart_gut", "karriere_geld.fahrzeug_keins", "karriere_geld.fahrzeug_motorrad", "karriere_geld.fahrzeug_kleinesauto", "karriere_geld.fahrzeug_grossesauto",
        "karriere_geld.versicherung_zugefaehrlich", "karriere_geld.versicherung_ohneseil", "karriere_geld.versicherung_kriegsgebiet", "karriere_geld.versicherung_niemandkommt",
        "karriere_geld.versicherung_zuvielerettungen",
    };

    private static TextRef T(string gruppe, string name, params (string, object)[] werte)
    {
        string s = string.Concat("karriere_geld", ".", gruppe, "_", name.ToLowerInvariant());
        return Alle.Contains(s) ? TextRef.Von(s, werte) : throw new KeyNotFoundException("Kein Text für " + s);
    }

    public static TextRef Beruf(string kennung) => T("beruf", kennung);
    public static TextRef Von(Berufshindernis h) => T("nein", h.ToString());
    public static TextRef Von(Berufsgrund g) => T("rat", g.ToString());
    public static TextRef Von(Fehltage f) => T("fehlt", f.Folge.ToString(), ("tage", f.Tage));
    public static TextRef Von(Buchung b) => T("buchung", b.Was);
    public static TextRef Von(Wohnung w) => T("wohnung", w.ToString());
    public static TextRef Von(Lebensart a) => T("lebensart", a.ToString());
    public static TextRef Von(Fahrzeug f) => T("fahrzeug", f.ToString());
    public static TextRef Von(Versicherungsnein n) => T("versicherung", n.ToString());
}
