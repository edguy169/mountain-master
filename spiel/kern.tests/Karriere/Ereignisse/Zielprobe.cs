using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>
/// Was in zehn Leben selten oder nie vorkommt, in einer laufenden Karriere mit allen echten Themen herbeigeführt (ereignisse --gezielt alle --nach datei --proben ordner).
/// Hergestellt wird nur die Lage. Das Ereignis selbst kommt aus dem Spiel, und jede seiner Antworten wird durchprobiert.
/// </summary>
public static class Zielprobe
{
    private const string Nanga = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT", Everest = Beziehungsprobe.Everest;
    private sealed class Lage
    {
        public Karrierewelt K = null!; public int Ich, Mann, Frau; public Action<Lage>? Taeglich;
        /// <summary>Verheiratet oder nur zusammen, seit so vielen Jahren.</summary>
        public void Zusammen(int jahre, bool heirat, params string[] zuege)
        {
            K.Allein(Ich, Frau); if (!heirat) { } K.Bestand.Wechsle(Frau, Personenart.Angehoeriger); K.Paar(Ich, Frau); K.Mit(Frau, zuege); K.Beide(Ich, Frau, 80, 90); foreach (int w in new[] { Ich, Frau }) { var l = K.Leben(w); Innen.Setze(l, "Seit", K.Heute.DayNumber - 365 * jahre); Innen.Setze(l, "Heirat", heirat ? K.Heute.DayNumber - 300 * jahre : 0); }
        }
        public int Einer(bool frau, int nicht = 0) => K.Bestand.Lebende.First(p => p.Nummer != Ich && p.Nummer != Mann && p.Nummer != Frau && p.Nummer != nicht && p.Kletterer.Frau == frau && p.Art == Personenart.Kletterer && K.Leute.KannKlettern(p.Nummer) && K.Bestand.Alter(p.Nummer) is > 20 and < 50 && K.Fahrten.Laufende(p.Nummer) is null).Nummer;
        public void Traum(string berg) { K.Verteiler.Schritt(() => K.Planung.SetzeTraum(Ich, new Vorsatz(4, berg))); Ohne(); }
        public void Kann(byte wie, params int[] wer) { foreach (int w in wer) for (int i = 0; i < 10; i++) K.Bestand[w].Kletterer.Koennen[i] = wie; }
        public void Ohne() { foreach (var q in K.Fragen.Offen.ToArray()) if (K.Fragen.Finde(q.Nr) is not null) K.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        public void Beruehmt(int wer, double wie) { var n = Innen.Rufe(K.Ruhm, "Aktuell", wer)!; foreach (string f in new[] { "Ruhm", "Ruhmeswerk", "Ansehen", "Lebenswerk" }) Innen.Setze(n, f, wie); }
        public int Frei(params int[] leute) { foreach (int w in leute) foreach (var alt in K.Fahrten.Von(w).ToArray()) if (alt.Leute.Contains(w)) K.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt); return leute[0]; }
        /// <summary>Eine echte Fahrt, die am Berg gerade läuft.</summary>
        public Fahrt AmBerg(string ziel, Fahrtart art, int leiter, params int[] leute)
        {
            foreach (int w in leute) { K.Geld.Bekomme(w, 60000, Einnahme.Sonstiges); foreach (var alt in K.Fahrten.Von(w).ToArray()) K.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt); } Fahrt? f = null;
            K.Verteiler.Schritt(() => f = K.Fahrten.Plane(new Fahrtplan("pruefung", art, ziel, "", leiter, leute, K.Heute.AddDays(1), art == Fahrtart.Expedition ? 45 : 4)).Fahrt); if (f is null) throw new InvalidOperationException("keine Fahrt"); for (int i = 0; i < 120 && f.Stand != Fahrtstand.AmBerg; i++) { Ohne(); K.Weiter(1); } return f;
        }
    }
    private static readonly (string Name, string[] Will, int Tage, Action<Lage> Tun)[] Alle =
    {
        ("schuld", new[] { "karriere_beziehungen.frage_schuld" }, 40, l => { l.Kann(8, l.Ich, l.Mann, l.Frau); l.K.Verteiler.Schritt(() => Innen.Rufe(l.K.Beziehungen, "Beschuldige", l.Mann, l.Ich, 0, new[] { l.Ich, l.Mann, l.Frau }, true)); }),
        ("unglueck", new[] { "karriere_planung.frage_noch_unglueck" }, 90, l => { l.K.Mit(l.Ich, "NERVOUS", "CAUTIOUS", "EMPATHETIC"); l.Traum(Everest); var f = l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, l.Mann, l.Ich, l.Mann, l.Frau); l.K.Leute.Stirbt(l.Frau, Todesart.AmBerg, f.Ziel, Todesursache.Sturz); }),
        ("schaden", new[] { "karriere_planung.frage_noch_schaden" }, 90, l => { l.Traum(Everest); Innen.Tue(l.K, l.K.Planung, "FragtSich", l.Ich, "schaden"); }),
        ("gescheitert", new[] { "karriere_planung.frage_noch_gescheitert" }, 90, l => { l.Traum(Everest); Innen.Tue(l.K, l.K.Planung, "FragtSich", l.Ich, "gescheitert"); }),
        ("kind", new[] { "karriere_planung.frage_noch_kind", "karriere_beziehungen.frage_kindname" }, 90, l => { l.Zusammen(4, true); l.Traum(Everest); l.Kann(1, l.Ich); l.K.Mit(l.Ich, "NERVOUS", "CAUTIOUS"); int mutter = l.K.Bestand[l.Ich].Kletterer.Frau ? l.Ich : l.Frau; l.K.Schwanger(mutter, 5); }),
        ("antrag", new[] { "karriere_beziehungen.frage_antrag" }, 500, l => l.Zusammen(9, false, "DECISIVE", "CONFIDENT", "IMPATIENT", "CONFRONTATIONAL")),
        ("andeutung", new[] { "karriere_beziehungen.frage_andeutung" }, 500, l => l.Zusammen(9, false, "INSECURE", "NERVOUS")),
        ("hingehalten", new[] { "karriere_beziehungen.frage_hingehalten" }, 900, l => { l.Zusammen(8, false); Innen.Setze(Z(l), "WillSeit", l.K.Heute.DayNumber - 380); }),
        ("mehr_verdient", new[] { "karriere_beziehungen.frage_mehr_verdient" }, 200, l => { l.Zusammen(6, true, "AMBITIOUS"); var g = (Geldthema)l.K.Geld; g.BeginneMit(l.Ich, "GENERAL_WORKER", 20000); l.K.Verteiler.Schritt(() => g.SetzeLebensart(l.Ich, Lebensart.Sparsam)); l.K.Weiter(35); l.Ohne(); g.BeginneMit(l.Ich, "GENERAL_WORKER", 20000); Innen.Setze(Z(l), "Lohn", 300); Innen.Setze(Z(l), "Fehlte", 0); l.K.Beide(l.Ich, l.Frau, 70, 70); Innen.Tue(l.K, g, "SetzeBeruf", l.Ich, Stand(l, l.Ich), "ENGINEER"); if (l.K.Geld.FehltAmLeben(l.Ich, l.K.Bestand[l.Frau].Kletterer.Eigenschaften.Select(n => n.ToString()).ToArray(), 70) == 0) throw new InvalidOperationException("ihr fehlt nichts, Lohn " + l.K.Geld.Lohn(l.Ich)); }),
        ("zu_wenig_leben", new[] { "karriere_beziehungen.frage_zu_wenig_leben" }, 400, l => { l.Zusammen(6, true, "AMBITIOUS"); l.K.Beide(l.Ich, l.Frau, 75, 75); Innen.Setze(Z(l), "WohntSeit", l.K.Heute.DayNumber - 100); var g = (Geldthema)l.K.Geld; g.BeginneMit(l.Ich, "GENERAL_WORKER", 60000); Innen.Tue(l.K, g, "SetzeBeruf", l.Ich, Stand(l, l.Ich), "ENGINEER"); l.Taeglich = x => { if (g.Haushalt(x.Ich).Lebensart != Lebensart.Sparsam) x.K.Verteiler.Schritt(() => g.SetzeLebensart(x.Ich, Lebensart.Sparsam)); }; }),
        ("wieder_gut", new[] { "karriere_beziehungen.wieder_gut" }, 300, l => { l.Zusammen(6, true); l.K.Beide(l.Ich, l.Frau, 95, 98); Innen.Setze(Z(l), "Gewarnt", true); }),
        ("paar_getrennt", new[] { "karriere_beziehungen.frage_paar_getrennt" }, 30, l => { foreach (int w in new[] { l.Mann, l.Frau }) BekannteTests.Befreunde(l.K, l.Ich, w, 70, 80); l.K.Allein(l.Mann, l.Frau); l.K.Paar(l.Mann, l.Frau); l.K.Trenne(l.Mann); }),
        ("freund_getrennt", new[] { "karriere_beziehungen.frage_freund_getrennt" }, 30, l => { int sie = l.Einer(true); BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 100, 100); l.K.Allein(l.Mann, sie); l.K.Paar(l.Mann, sie); l.K.Trenne(l.Mann); }),
        ("mentor_angebot", new[] { "karriere_beziehungen.frage_mentor_angebot" }, 60, l => { l.Kann(3, l.Ich); l.Kann(9, l.Mann); l.K.Mit(l.Mann, "SELF_SACRIFICING", "EMPATHETIC", "NATURAL_LEADER"); l.K.Mit(l.Ich); l.K.Bestand[l.Mann].Kletterer.Geburtstag = l.K.Heute.AddYears(-42); l.K.Bestand[l.Ich].Kletterer.Geburtstag = l.K.Heute.AddYears(-20); BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 85, 90); l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, l.Mann, l.Ich, l.Mann); }),
        ("probetour_nichts", new[] { "karriere_beziehungen.probetour_nichts" }, 60, l => { var f = l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, l.Mann, l.Ich, l.Mann); Innen.Setze(l.K.Beziehungen, "_probe", f.Nr); Innen.Setze(l.K.Beziehungen, "_probeMit", l.Mann); l.K.Leute.Verletze(l.Ich, l.K.Heute.AddDays(60), 3); }),
        ("anderer_schneller", new[] { "karriere_planung.frage_schneller" }, 20, l => { l.K.Verteiler.Schritt(() => l.K.Planung.SetzeTraum(l.Ich, new Vorsatz(4, Nanga))); l.Ohne(); Innen.Tue(l.K, l.K.Planung, "AndererWarSchneller", l.Ich, Nanga); }),
        ("freund_verliert_traum", new[] { "karriere_beziehungen.frage_traum_weg_weiter", "karriere_beziehungen.frage_traum_weg_schluss" }, 20, l => { BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 85, 85); BekannteTests.Befreunde(l.K, l.Ich, l.Frau, 85, 85); l.K.Mit(l.Frau, "DEMORALIZED_EASILY"); l.K.Mit(l.Mann, "STUBBORN"); foreach (int w in new[] { l.Mann, l.Frau }) { l.K.Verteiler.Schritt(() => l.K.Planung.SetzeTraum(w, new Vorsatz(4, Nanga))); Innen.Tue(l.K, l.K.Planung, "AndererWarSchneller", w, Nanga); } }),
        ("traum_gesperrt", new[] { "karriere_ruhm.news_traum_gesperrt" }, 2600, l => { l.K.Verteiler.Schritt(() => l.K.Planung.SetzeTraum(l.Ich, new Vorsatz(4, Everest))); l.Taeglich = x => { if (x.K.Planung.Lebenstraum(x.Ich)?.Berg != Everest) { x.K.Verteiler.Schritt(() => x.K.Planung.SetzeTraum(x.Ich, new Vorsatz(4, Everest))); } }; }),
        ("comeback", new[] { "karriere_ruhm.frage_comeback" }, 20, l => { BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 85, 85); Innen.Tue(l.K, l.K.Ruhm, "Wechsle", l.Mann, Karrierestand.Halbrente); Innen.Tue(l.K, l.K.Ruhm, "WillZurueck", l.Mann, Nanga); }),
        ("tod_alter", new[] { "karriere_ruhm.eigener_tod_alter" }, 3, l => l.K.Leute.Stirbt(l.Ich, Todesart.Alter)),
        ("tod_krankheit", new[] { "karriere_ruhm.eigener_tod_krankheit" }, 3, l => l.K.Leute.Stirbt(l.Ich, Todesart.Krankheit)),
        ("tod_unfall", new[] { "karriere_ruhm.eigener_tod_unfall" }, 3, l => l.K.Leute.Stirbt(l.Ich, Todesart.Unfall)),
        ("tod_am_berg", new[] { "karriere_ruhm.eigener_tod_amberg" }, 3, l => { var f = l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, l.Mann, l.Ich, l.Mann); l.K.Leute.Stirbt(l.Ich, Todesart.AmBerg, f.Ziel, Todesursache.Sturz); }),
        ("verschollen", new[] { "karriere_ruhm.eigener_tod_verschollen" }, 3, l => { var f = l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, l.Mann, l.Ich, l.Mann); l.K.Leute.Stirbt(l.Ich, Todesart.Verschollen, f.Ziel, Todesursache.Sturz); }),
        ("partner_tot", new[] { "karriere_beziehungen.partner_tot" }, 10, l => { l.Zusammen(6, true); l.K.Leute.Stirbt(l.Frau, Todesart.Alter); }),
        ("neue_stelle", new[] { "karriere_geld.er_neue_stelle" }, 200, l => { var g = (Geldthema)l.K.Geld; g.BeginneMit(l.Ich, "GENERAL_WORKER", 3000); Innen.Tue(l.K, g, "VerliertStelle", l.Ich, Stand(l, l.Ich)); }),
        ("lawine_vorn", new[] { "karriere_beziehungen.lawine_du_gingst_vor", "karriere_beziehungen.frage_lawine_tot" }, 90, l => Lawine(l, l.Ich, true, true)),
        ("lawine_leicht", new[] { "karriere_beziehungen.frage_lawine" }, 90, l => Lawine(l, l.Ich, true, false)),
        ("lawine_er", new[] { "karriere_beziehungen.lawine_er_ging_vor" }, 90, l => Lawine(l, l.Mann, true, true)),
        ("lawine_pech", new[] { "karriere_beziehungen.lawine_vorwuerfe_tot" }, 90, l => Lawine(l, l.Ich, false, true)),
        ("lawine_pech_leicht", new[] { "karriere_beziehungen.lawine_vorwuerfe" }, 90, l => Lawine(l, l.Ich, false, false)),
        ("beben_dort", new[] { "karriere_beziehungen.frage_beben_melden" }, 30, l => { l.Zusammen(6, true); l.AmBerg(Nanga, Fahrtart.Expedition, l.Mann, l.Ich, l.Mann); Beben(l, Nanga, true); }),
        ("beben_gehoert", new[] { "karriere_beziehungen.beben_stark", "karriere_beziehungen.beben_gut" }, 60, l => { BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 85, 85); l.AmBerg(Nanga, Fahrtart.Expedition, l.Mann, l.Mann, l.Einer(false)); Beben(l, Nanga, true); }),
        ("beben_verletzt", new[] { "karriere_beziehungen.beben_mittel", "karriere_beziehungen.beben_verletzt" }, 60, l => { BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 85, 85); l.AmBerg(Nanga, Fahrtart.Expedition, l.Mann, l.Mann, l.Einer(false)); Beben(l, Nanga, false); l.K.Leute.Verletze(l.Mann, l.K.Heute.AddDays(90), 3); }),
        ("firma", new[] { "karriere_geld.angebot_firma" }, 380, l => { Schnee(l); l.K.Mit(l.Ich, "SOCIABLE"); l.Taeglich = x => x.Beruehmt(x.Ich, 9000); }),
        ("auftritt", new[] { "karriere_geld.frage_auftritt" }, 300, l => Vertrag(l)),
        ("auftritt_passt_nicht", new[] { "karriere_geld.er_auftritt_passt_nicht" }, 300, l => { Vertrag(l); l.Taeglich = x => { for (int i = 1; i <= 125; i++) if (!x.K.Kalender.Einzeln(x.K.Heute.AddDays(i))) x.K.Kalender.SetzeTag(x.K.Heute.AddDays(i), new Tagesplan(new Kern.Karriere.Tat("erholung"))); }; }),
        ("verlaengern", new[] { "karriere_geld.frage_verlaengern" }, 380, l => { Vertrag(l); foreach (object v in Innen.Feld<System.Collections.IDictionary>(l.K.Geld, "_vertraege").Values) if (Innen.Feld<int>(v, "Wer") == l.Ich) Innen.Setze(v, "Bis", new DateOnly(l.K.Heute.Year, 12, 31)); l.Taeglich = x => { x.Beruehmt(x.Ich, 9000); foreach (object v in Innen.Feld<System.Collections.IDictionary>(x.K.Geld, "_vertraege").Values) if (Innen.Feld<int>(v, "Wer") == x.Ich) Innen.Setze(v, "Tage", 60.0); }; }),
        ("verlag", new[] { "karriere_geld.verlag_buch|karriere_geld.verlag_exklusivrechte|karriere_geld.verlag_film" }, 120, l => { l.Beruehmt(l.Ich, 9000); l.K.Geld.Bekomme(l.Ich, 90000, Einnahme.Sonstiges); l.K.Geld.Bekomme(l.Mann, 90000, Einnahme.Sonstiges); foreach (int w in new[] { l.Ich, l.Mann }) foreach (var alt in l.K.Fahrten.Von(w).ToArray()) l.K.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt); ZuhauseTests.Plane(l.K, l.Ich, new[] { l.Ich, l.Mann }, ab: 300); }),
        ("kind_dabei", new[] { "karriere_beziehungen.kind_spass|karriere_beziehungen.kind_naja" }, 30, l => { l.Zusammen(12, true); int mutter = l.K.Bestand[l.Ich].Kletterer.Frau ? l.Ich : l.Frau; l.K.Kind(mutter); l.K.Beziehungen.GetType(); foreach (object kind in Innen.Feld<System.Collections.IEnumerable>(l.K.Leute, "_kinder")) Innen.Setze(kind, "Geboren", l.K.Heute.DayNumber - 365 * 8); l.Taeglich = x => x.K.Kalender.SetzeTag(x.K.Heute.AddDays(1), new Tagesplan(new Kern.Karriere.Tat("kind", "1"))); }),
        ("reise_verschoben", new[] { "karriere_planung.verschoben" }, 20, l => { foreach (int w in new[] { l.Ich, l.Mann }) { l.K.Geld.Bekomme(w, 90000, Einnahme.Sonstiges); foreach (var alt in l.K.Fahrten.Von(w).ToArray()) l.K.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt); } var f = ZuhauseTests.Plane(l.K, l.Mann, new[] { l.Mann, l.Ich }, ab: 200); l.Ohne(); l.K.Verteiler.Schritt(() => l.K.Planung.VerschiebeUmEinJahr(f.Nr)); }),
        ("beben_haus", new[] { "karriere_beziehungen.frage_beben_haus" }, 30, l => { l.AmBerg(Nanga, Fahrtart.Expedition, l.Mann, l.Mann, l.Einer(false)); for (int i = 0; i < 80; i++) { l.Ohne(); l.K.Weiter(1); } l.K.Bestand.Wechsle(l.Mann, Personenart.Hochtraeger); BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 60, 60); l.K.Geld.Bekomme(l.Ich, 30000, Einnahme.Sonstiges); for (int i = 0; i < 6 && l.K.Offen("beziehungen/beben_haus") is null; i++) { l.K.Weiter(1); Beben(l, Nanga, true); } }),
        ("trennung_brief", new[] { "karriere_beziehungen.frage_trennung_brief" }, 60, l => { l.Zusammen(6, true); l.K.Geld.Bekomme(l.Ich, 60000, Einnahme.Sonstiges); l.AmBerg(Nanga, Fahrtart.Expedition, l.Ich, l.Ich, l.Mann); Innen.Setze(Z(l), "Gewarnt", true); l.K.Setze(l.Frau, l.Ich, 70, 3); Innen.Tue(l.K, l.K.Beziehungen, "PruefeTrennung", true); }),
        ("alpinstil", new[] { "karriere_ruhm.news_ersteralpinstil|karriere_ruhm.news_alpinstil" }, 70, l => { l.Beruehmt(l.Mann, 5000); var f = l.AmBerg(Nanga, Fahrtart.Expedition, l.Mann, l.Mann, l.Einer(false)); Innen.Tue(l.K, l.K.Ruhm, "TourInDieNews", f, new Toureintrag(l.K.Heute, Nanga, "", l.Mann, f.Leute.ToArray(), Array.Empty<int>(), Array.Empty<int>(), Tourausgang.Oben, 4, false, false, false, false, false, 8000, 0, 3000), Array.Empty<Chronikeintrag>(), Array.Empty<int>()); }),
        ("kinderwunsch", new[] { "karriere_beziehungen.frage_kinderwunsch" }, 500, l => { l.Zusammen(9, true); Innen.Setze(Z(l), "PartnerWill", true); Innen.Setze(Z(l), "Kinderwunsch", false); Innen.Setze(Z(l), "Angesprochen", false); }),
        ("schuetzling_geld", new[] { "karriere_beziehungen.frage_mentor_zahlt" }, 10, l => { Schueler(l); l.K.Verteiler.Melde(new GeldFehlt(l.Mann, ZuhauseTests.Plane(l.K, l.Mann, new[] { l.Mann, l.Frei(l.Einer(false)) }, ab: 90), 800)); }),
        ("schuetzling_vorschlagen", new[] { "karriere_beziehungen.frage_vorschlagen" }, 10, l => { Schueler(l); l.Kann(10, l.Mann); int dritter = l.Frei(l.Einer(false)); l.K.Geld.Bekomme(dritter, 60000, Einnahme.Sonstiges); var f = ZuhauseTests.Plane(l.K, l.Ich, new[] { l.Ich, dritter }, ab: 150); l.Ohne(); Innen.Tue(l.K, l.K.Beziehungen, "PlatzFrei", f); }),
        ("geteilt", new[] { "karriere_ruhm.news_geteilt" }, 70, l => { foreach (int w in new[] { l.Mann, l.Frau }) l.Beruehmt(w, 9000); int d = l.Einer(false); var f = l.AmBerg(Nanga, Fahrtart.Expedition, l.Mann, l.Mann, d); var g = l.AmBerg(Nanga, Fahrtart.Expedition, l.Frau, l.Frau, l.Einer(false, d)); l.K.Verteiler.Melde(new KonkurrenzAmBerg(f, g, true)); Innen.Tue(l.K, l.K.Ruhm, "TourInDieNews", f, new Toureintrag(l.K.Heute, Nanga, "", l.Mann, f.Leute.ToArray(), Array.Empty<int>(), Array.Empty<int>(), Tourausgang.Oben, 2, true, false, false, false, false, 8000, 0, 9000), new[] { new Chronikeintrag(l.K.Heute, Chronikart.Erstbesteigung, Nanga, "", f.Leute.ToArray()) }, Array.Empty<int>()); }),
    };
    /// <summary>Er war schon in Schnee und Eis unterwegs, und bei einer Firma wird ein Platz frei. 1963 gibt es auf der ganzen Welt nur neun (P157).</summary>
    private static void Schnee(Lage l) { var g = Stand(l, l.Ich); var f = g.GetType().GetField("Gemacht")!; f.SetValue(g, Enum.ToObject(f.FieldType, -1 & 0xFF)); foreach (object v in Innen.Feld<System.Collections.IDictionary>(l.K.Geld, "_vertraege").Values.Cast<object>().Where(v => Innen.Feld<string>(v, "Geber") == "firma_04" && Innen.Feld<int>(v, "Wer") != l.Ich).Take(1).ToArray()) Innen.Tue(l.K, l.K.Geld, "Beende", v, "aufgehoert"); }
    /// <summary>Er wird berühmt, bekommt im Januar ein Angebot einer Firma und unterschreibt.</summary>
    private static void Vertrag(Lage l)
    {
        Schnee(l); l.K.Mit(l.Ich, "SOCIABLE"); for (int i = 0; i < 380; i++) { l.Beruehmt(l.Ich, 9000); l.K.Weiter(1); if (l.K.Fragen.Offen.FirstOrDefault(q => q.Text.Schluessel == "karriere_geld.angebot_firma") is { } a) { l.K.Fragen.Beantworte(a.Nr, 0); return; } l.Ohne(); } { var frei = Innen.Feld<System.Collections.IDictionary>(l.K.Geld, "_vertraege").Values.Cast<object>().Where(v => Innen.Feld<string>(v, "Geber").StartsWith("firma")).Select(v => $"{Innen.Feld<string>(v, "Geber")} an {Innen.Feld<int>(v, "Wer")} bis {Innen.Feld<DateOnly?>(v, "Bis")} Ansehen {l.K.Ruhm.Ansehen(Innen.Feld<int>(v, "Wer")):0}"); throw new InvalidOperationException("keine Firma, ich " + l.Ich + ", Ansehen " + l.K.Ruhm.Ansehen(l.Ich) + "; " + string.Join("; ", frei)); }
    }
    private static void Schueler(Lage l) { l.Kann(9, l.Ich); l.Kann(5, l.Mann); BekannteTests.Befreunde(l.K, l.Ich, l.Mann, 85, 85); l.K.Geld.Bekomme(l.Ich, 60000, Einnahme.Sonstiges); Innen.Tue(l.K, l.K.Beziehungen, "Nimm", l.Ich, l.Mann, false); l.Frei(l.Ich, l.Mann); l.Ohne(); }
    private static object Z(Lage l) => Innen.Feld<object>(l.K.Beziehungen, "Z");
    private static object Stand(Lage l, int wer) { var a = Innen.Feld<object>(l.K.Geld, "_geld"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }
    private static void Beben(Lage l, string berg, bool stark) { var typ = typeof(Kern.Karriere.Beziehungen.Beziehungsthema).Assembly.GetTypes().First(t => t.Name == "Bebentag"); Innen.Tue(l.K, l.K.Beziehungen, "BebenIst", Activator.CreateInstance(typ, l.K.Zeit.Wetterlage(berg), l.K.Heute, stark)); }
    private static void Lawine(Lage l, int vorn, bool gewarnt, bool tot)
    {
        int dritter = l.Einer(false), opfer = l.Frau; l.K.Allein(opfer, dritter); int witwer = l.Einer(false, dritter); l.K.Paar(witwer, opfer);
        var f = l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, vorn, l.Ich, l.Mann, dritter, opfer); l.K.Verteiler.Melde(new LawineAmBerg(f, l.K.Heute, 3, vorn, vorn, new[] { opfer }, new[] { vorn }, gewarnt ? new[] { dritter } : Array.Empty<int>(), "zusammen")); if (tot) l.K.Leute.Stirbt(opfer, Todesart.AmBerg, f.Ziel, Todesursache.Lawine); else l.K.Leute.Verletze(opfer, l.K.Heute.AddDays(40), 3);
    }

    /// <summary>Eine ganze Kindheit, mit 15 jedes Mal ein anderer Weg.</summary>
    private static void Kindheit(Mitschrift m, int wahl)
    {
        var kern = KletterHilfe.Neu(7); var x = kern.NeuerKletterer(); var f = x.Fertig(kern.Kartei, kern.Wuerfel); string region = Kern.Karriere.Leute.Kindheit.Regionen(kern).Keys.First(); var k = kern.BeginneKindheit(new Kern.Karriere.Leute.Kindheitsangaben(region, Kern.Karriere.Leute.Kindheit.Regionen(kern)[region][0], "Max", "Muster", x.Aussehen, Talentstufe.Gut, Schwerpunkt.Allrounder, f.Eigenschaften.Select(e => kern.Eigenschaften[e].Code).ToArray(), 1));
        while (k.Jetzt is { } s) { int w = s.Vorschlag; if (s.Text.FirstOrDefault(t => t.Schluessel == "karriere_leute.szene_beruf") is { } t0) { w = Math.Min(wahl, s.Antworten.Count - 1); var e = m.Nimm("weg", t0); foreach (var a in s.Antworten) e.Antworten.TryAdd(a.Schluessel, 0); e.Antworten[s.Antworten[w].Schluessel]++; } k.Antworte(w); }
    }

    public static void Lauf(string welche, string nach, TextWriter aus, string proben)
    {
        Ereignisprobe._proben = proben; Ereignisprobe._aus = aus; var m = new Mitschrift { Karriere = 99 }; int gut = 0;
        foreach (var (name, will, tage, tun) in Alle)
        {
            if (welche != "alle" && !welche.Split(',').Contains(name)) continue; var fehlt = will.ToHashSet(); string sagt = "";
            try
            {
                var k = Weltprobe.Neu(80, 3, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 3); int ich = k.Spieler; int Einer(bool frau) => k.Bestand.Lebende.First(p => p.Nummer != ich && p.Kletterer.Frau == frau && p.Art == Personenart.Kletterer && k.Leute.KannKlettern(p.Nummer) && k.Bestand.Alter(p.Nummer) is > 20 and < 45 && k.Fahrten.Laufende(p.Nummer) is null).Nummer;
                var l = new Lage { K = k, Ich = ich, Mann = Einer(false), Frau = Einer(true) }; k.Bestand[ich].Kletterer.Frau = false; if (((Geldthema)k.Geld).ImKader(ich)) k.Bestand[ich].Kletterer.Land = "GERMAN"; l.Kann(7, ich, l.Mann, l.Frau); l.Ohne(); m.Horche(k); tun(l); var z = new Random(5);
                for (int t = 0; t <= tage && fehlt.Count > 0; t++)
                {
                    m.Schau(); foreach (var q in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(q.Nr) is not null) { if (will.Any(x => x.Split('|').Contains(q.Text.Schluessel))) Ereignisprobe.Pruefe(k, q); m.Beantworte(q, z); } m.Schau();
                    fehlt.RemoveWhere(x => x.Split('|').Any(m.Alles.ContainsKey)); if (fehlt.Count == 0 || !k.SpielerLebt) break; l.Taeglich?.Invoke(l); m.Schau(k.Weiter(1).Halte);
                }
            }
            catch (Exception e) when (e is not PruefungFehlt) { sagt = " " + e.ToString().Split('\n')[0] + " " + string.Join(" ", e.ToString().Split('\n').Where(x => x.Contains("Zielprobe")).Take(2)); }
            catch (PruefungFehlt e) { sagt = " " + e.Message; }
            if (fehlt.Count == 0) gut++; else aus.WriteLine($"{name}: es fehlt {string.Join(", ", fehlt)}{sagt}"); aus.Flush();
            if (nach.Length > 0) File.WriteAllText(nach, m.Als().ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        }
        if (welche == "alle" || welche.Contains("mit_fuenfzehn")) { for (int w = 0; w < 3; w++) Kindheit(m, w); if (m.Alles.TryGetValue("karriere_leute.szene_beruf", out var e) && e.Antworten.Values.Count(x => x > 0) == 3) gut++; else aus.WriteLine("mit_fuenfzehn: es fehlt eine Antwort"); if (nach.Length > 0) File.WriteAllText(nach, m.Als().ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })); }
        aus.WriteLine(gut + " Lagen gekommen");
    }
}
