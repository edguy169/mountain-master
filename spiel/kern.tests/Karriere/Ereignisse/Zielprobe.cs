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
    };
    private static object Z(Lage l) => Innen.Feld<object>(l.K.Beziehungen, "Z");
    private static object Stand(Lage l, int wer) { var a = Innen.Feld<object>(l.K.Geld, "_geld"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }
    private static void Beben(Lage l, string berg, bool stark) { var typ = typeof(Kern.Karriere.Beziehungen.Beziehungsthema).Assembly.GetTypes().First(t => t.Name == "Bebentag"); Innen.Tue(l.K, l.K.Beziehungen, "BebenIst", Activator.CreateInstance(typ, l.K.Zeit.Wetterlage(berg), l.K.Heute, stark)); }
    private static void Lawine(Lage l, int vorn, bool gewarnt, bool tot)
    {
        int dritter = l.Einer(false), opfer = l.Frau; l.K.Allein(opfer, dritter); int witwer = l.Einer(false, dritter); l.K.Paar(witwer, opfer);
        var f = l.AmBerg(Beziehungsprobe.Eiger, Fahrtart.Tour, vorn, l.Ich, l.Mann, dritter, opfer); l.K.Verteiler.Melde(new LawineAmBerg(f, l.K.Heute, 3, vorn, vorn, new[] { opfer }, new[] { vorn }, gewarnt ? new[] { dritter } : Array.Empty<int>(), "zusammen")); if (tot) l.K.Leute.Stirbt(opfer, Todesart.AmBerg, f.Ziel, Todesursache.Lawine); else l.K.Leute.Verletze(opfer, l.K.Heute.AddDays(40), 3);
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
                var l = new Lage { K = k, Ich = ich, Mann = Einer(false), Frau = Einer(true) }; k.Bestand[ich].Kletterer.Frau = false; l.Kann(7, ich, l.Mann, l.Frau); l.Ohne(); m.Horche(k); tun(l); var z = new Random(5);
                for (int t = 0; t <= tage && fehlt.Count > 0; t++)
                {
                    m.Schau(); foreach (var q in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(q.Nr) is not null) { fehlt.Remove(q.Text.Schluessel); if (will.Contains(q.Text.Schluessel)) Ereignisprobe.Pruefe(k, q); m.Beantworte(q, z); } m.Schau();
                    fehlt.RemoveWhere(x => m.Alles.ContainsKey(x)); if (fehlt.Count == 0 || !k.SpielerLebt) break; l.Taeglich?.Invoke(l); m.Schau(k.Weiter(1).Halte);
                }
            }
            catch (Exception e) when (e is not PruefungFehlt) { sagt = " " + e.ToString().Split('\n')[0] + " " + string.Join(" ", e.ToString().Split('\n').Where(x => x.Contains("Zielprobe")).Take(2)); }
            catch (PruefungFehlt e) { sagt = " " + e.Message; }
            if (fehlt.Count == 0) gut++; else aus.WriteLine($"{name}: es fehlt {string.Join(", ", fehlt)}{sagt}"); aus.Flush();
            if (nach.Length > 0) File.WriteAllText(nach, m.Als().ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        }
        aus.WriteLine(gut + " Lagen gekommen");
    }
}
