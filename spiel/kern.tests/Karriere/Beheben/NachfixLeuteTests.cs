using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Expeditionen;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Beheben.LueckenBTests;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-NACHFIX, Leiten und Leute. Die Kürzel sind die der Prüfer (5B, 5E, 5I).</summary>
public static class NachfixLeuteTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER";
    private static void Treu(Karrierewelt k, int w) { var treu = k.Kern.Eigenschaften.Finde("LOYAL")!; typeof(Kletterer).GetProperty("Eigenschaften")!.SetValue(k.Bestand[w].Kletterer, k.Bestand[w].Kletterer.Eigenschaften.Append(treu.Nr).Distinct().ToList()); }
    private static (Karrierewelt K, int Ich, Fahrt F) Firma()
    {
        var (k, ich, _, _) = Lage(20000); foreach (var x in k.Fahrten.Alle.ToArray()) if (x.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter)); VereinTests.Am(k, new DateOnly(1996, 1, 2)); var name = Feld<object>(k.Ruhm, "_name"); Setze(name.GetType().GetProperty("Item")!.GetValue(name, new object[] { ich })!, "Lebenswerk", 5000.0); ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Bergfuehrer, 1000);
        Tue(k, k.Expeditionen, "FirmenImJanuar"); Raeumen(k, "expeditionen/firma"); Antworte(k, Offen(k, "firma"), "firma_ja"); return (k, ich, k.Fahrten.Von(ich).Single(x => k.Expeditionen.Firmenfahrt(x.Nr)));
    }
    private static void Raeumen(Karrierewelt k, string ausser) { foreach (var q in k.Fragen.Offen.Where(q => q.Art != ausser).ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }

    [Pruefung]
    public static void E_N4_bei_einer_Firma_regelt_die_Firma_alles()
    {
        var (k, ich, f) = Firma(); string[] nie = { "expeditionen/art", "expeditionen/wen", "expeditionen/fehlt", "expeditionen/material", "expeditionen/antrag", "expeditionen/leer", "expeditionen/gast" }; var kam = new List<string>();
        while (f.Stand == Fahrtstand.Geplant) { kam.AddRange(k.Fragen.Offen.Where(q => q.Zahl == f.Nr).Select(q => q.Art)); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Weiter(1); } Ist.Gleich("", string.Join(" ", kam.Where(nie.Contains).Distinct()), "nichts davon wird gefragt"); Ist.Gleich(1, f.Leute.Count, "er sucht niemanden"); Ist.Wahr(f.Stand != Fahrtstand.Geplatzt, "er fährt");
        Ist.Gleich(0, k.Planung.WasKostetEs(ich, f).Kasse + k.Planung.WasKostetEs(ich, f).Ausruestung + k.Planung.WasKostetEs(ich, f).Reise, "und zahlt nichts");
    }

    [Pruefung]
    public static void E_N4_einer_Firma_ohne_Grund_absagen_hat_Folgen()
    {
        foreach (bool krank in new[] { false, true })
        {
            var (k, ich, f) = Firma(); if (krank) k.Verteiler.Schritt(() => k.Leute.Verletze(ich, f.Abreise.AddMonths(2), 3)); if (f.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Abgesagt)); var b = Feld<IDictionary>(k.Expeditionen, "_bilanz")[ich] as IList; Ist.Gleich(krank ? 0 : 1, b?.Count ?? 0, "zählt einmal als schlechte Tour, mit gutem Grund nicht");
            var teil = new System.Text.Json.Nodes.JsonObject(); Rufe(k.Expeditionen, "SchreibeEinladen", teil); Feld<IDictionary>(k.Expeditionen, "_firmaPause").Clear(); Rufe(k.Expeditionen, "LiesEinladen", teil); Ist.Gleich(!krank, (bool)Rufe(k.Expeditionen, "FirmaFragtNicht", ich, 1997)!, "im nächsten Januar fragt ihn keine, auch nach dem Laden"); Ist.Wahr(!(bool)Rufe(k.Expeditionen, "FirmaFragtNicht", ich, 1998)!, "danach wieder");
        }
    }

    [Pruefung]
    public static void E_N4_die_Fahrtseite_zeigt_was_die_Firma_zahlt()
    {
        Karrierewelt k = null!; int ich = 0; Fahrt f = null!; var t = Auf(kern =>
        {
            k = Karrierestart.Bringe(kern, "heim"); ich = k.Spieler; foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter)); string ziel = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Everest").Id, route = k.Fern.Routen(ziel).First(r => r.Bekannt).Id; k.Verteiler.Schritt(() => Ist.Wahr((bool)Rufe(k.Expeditionen, "FuehrtFirma", ich, ziel, route, k.Heute.AddDays(120))!, "er führt")); f = k.Fahrten.Von(ich).Single(x => k.Expeditionen.Firmenfahrt(x.Nr)); return k;
        });
        t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().EndsWith(f.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal))["id"]!.GetValue<string>()); Ist.Gleich(Karriereseitennamen.Fahrt, t.Seite, "die Fahrt"); string s = Zeilen(t); Console.WriteLine("       " + s.Replace("\n", "\n       ")); Ist.Wahr(!s.Contains("alone"), "allein ist er mit den Kunden nicht"); Ist.Wahr(s.Contains("Your pay") && s.Contains("The company pays"), "Lohn und wer zahlt"); Ist.Wahr(!Knoepfe(t.Werte).Any(x => x["id"]!.GetValue<string>() is "leiten" or "jahr" || x["id"]!.GetValue<string>().StartsWith("lade", StringComparison.Ordinal)), "nichts zu leiten und niemand einzuladen");
        Druecke(t, "absagen"); Ist.Wahr(t.Werte.ToJsonString().Contains("no company will ask you"), "die Folge steht vorher da"); Ist.Gleich(Fahrtstand.Geplant, f.Stand, "noch nicht abgesagt"); Druecke(t, "absagen"); Ist.Gleich(Fahrtstand.Geplatzt, f.Stand, "jetzt");
    }

    [Pruefung]
    public static void E_C28_auch_nach_der_Rueckkehr_schweigt_wer_dabei_war()
    {
        var k = Griffe.Welt(405); var l = k.Freie(3); foreach (int a in l) foreach (int b in l) if (a != b) k.Beziehungen.LerntKennen(a, b, Kennenlernort.Tour); Treu(k, l[2]); var f = k.Fahrt(Eiger, 30, 5, Fahrtart.Tour, l[0], l); int auf = 0; k.Verteiler.Hoere<TrickAufgeflogen>("t", _ => auf++); k.Verteiler.Schritt(() => k.Expeditionen.GehHeimlich(f.Nr)); if (!f.Leute.Contains(l[2])) k.Verteiler.Schritt(() => k.Fahrten.Dazu(f, l[2]));
        var h = Feld<IDictionary>(k.Expeditionen, "_heimlich"); int nr = f.Nr; for (int i = 0; i < 90 && k.Fahrten.Finde(nr) is { Stand: not Fahrtstand.Vorbei }; i++) k.Weiter(1); var still = Feld<IDictionary>(k.Expeditionen, "_still"); if (!still.Contains(nr)) { var typ = typeof(Kern.Karriere.Expeditionen.Expeditionsthema).GetNestedType("Verschwiegen", System.Reflection.BindingFlags.NonPublic)!; still[nr] = Activator.CreateInstance(typ, nr, Eiger, "", l[0], l, Array.Empty<int>(), 0, 0, 0, 0, false, false, Enum.ToObject(typ.GetProperty("Wo")!.PropertyType, 0), 0, "Schweiz", Fahrtart.Tour); }
        Ist.Wahr(k.Expeditionen.IstHeimlich(nr), "die Tour ist geheim"); k.Verteiler.Schritt(() => k.Beziehungen.MerkeTrick(l[0], l[1], Trick.OpferBeschuldigen, new[] { l[2] }, nr)); Ist.Gleich(0, auf, "er sagt nichts"); Tue(k, k.Beziehungen, "MitwisserReden"); Ist.Gleich(0, auf, "auch nicht am 1. Januar"); still.Remove(nr); Tue(k, k.Beziehungen, "MitwisserReden"); Ist.Gleich(1, auf, "ist die Tour bekannt, sagt er es");
    }

    [Pruefung]
    public static void E_N12_wen_man_von_seiner_Seite_einlaedt_der_steht_beim_Planen_da()
    {
        Karrierewelt k = null!; var t = Auf(kern => k = Karrierestart.Bringe(kern, "heim")); int ich = k.Spieler; foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter)); int mal = 0, antwort = 0;
        foreach (int w in k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != ich && !k.Beziehungen.Kennt(ich, p.Nummer)).Select(p => p.Nummer).Take(12))
        {
            var plan = new Tourplan { Gast = w }; plan.Nimm(k, Eiger, ""); var l = plan.WerKaemeMit(k); var m = l.Single(x => x.Wer == w); mal++; if (!m.Ja && k.Kern.Texte.Hole(Planungstexte.Sagt(k, m)).Length > 3 || m.Ja) antwort++;
        }
        Ist.Gleich((12, 12), (mal, antwort), "jeder steht da, mit Ja oder mit dem Grund");
    }

    [Pruefung]
    public static void E_C21_ein_grosser_Leiter_sieht_sich_eine_neue_Linie_erst_an()
    {
        var k = Griffe.Welt(423, 300); int w = k.Freie(1, x => !k.ImKader(x))[0]; k.Hat(w, 400000); foreach (var x in Enum.GetValues<Faehigkeit>()) k.Bestand[w].Kletterer[x] = 9; string berg = k.Regeln.Berge.Alle.First(b => b.Name == "Yalung Kang").Id; var r = k.Fern.Routen(berg).First(x => !x.Bekannt && !x.InDerWand).Id; var kopf = Feld<IDictionary>(k.Planung, "_kopf")[w]!;
        int tage = k.Planung.NachsehenTage(berg); Ist.Wahr(tage > 14 && tage < k.Planung.Bergtage(berg, r), "kürzer als die Expedition, und lange genug zum Zuschauen"); Ist.Wahr(!k.Planung.KenntGenug(w, berg, r), "er weiß zu wenig"); double Offen() => (double)Rufe(k.Planung, "Unbekannt", w, Rufe(k.Planung, "Wesen", w), Rufe(Feld<object>(k.Planung, "R"), "Berg", berg), k.Fern.Routen(berg).First(x => x.Id == r))!;
        double vorher = Offen(); Feld<List<string>>(kopf, "Angesehen").Add(r); Ist.Wahr(Offen() < vorher / 2, "danach weiß er viel mehr"); var n = Weltprobe.NachDemLaden(k); Ist.Wahr(Feld<List<string>>(Feld<IDictionary>(n.Planung, "_kopf")[w]!, "Angesehen").Contains(r), "nach dem Laden noch");
    }

    [Pruefung]
    public static void B_N4_auf_dem_Knopf_steht_der_Gast()
    {
        var (k, ich, _, fr) = Lage(60000); int gast = Mensch(k, 2, 90000); k.Bestand.Wechsle(gast, Personenart.Gast); Feld<SortedSet<int>>(k.Expeditionen, "_gaeste").Add(gast); Freunde(k, ich, gast); var f = Plane(k, ich, fr.Append(ich).ToArray(), Karrierestart.Pumori, Expeditionsart.Selbststaendig, 14); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.SuchtGaeste(f.Nr, 8000)); var q = Offen(k, "gast"); foreach (var a in q.Antworten) { string s = k.Kern.Texte.Hole(a); Console.WriteLine("       " + s); Ist.Wahr(!s.Contains('{'), s); }
    }

    [Pruefung]
    public static void I_N42_die_Anteile_ergeben_dieselbe_Summe()
    {
        Karrierewelt k = null!; Fahrt f = null!; var t = Auf(kern => { var (k0, ich, fr) = Karrierestart.Welt(kern, geld: 200000); k = k0; f = Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); return k; }); int mal = 0;
        for (int i = 0; i < 6; i++)
        {
            k.Geld.SetzeKosten(f.Nr, Zahlgrund.Genehmigung, 2001 + i); var g = k.Geld.GeldFuer(f.Nr)!; if (g.Teile.Values.Sum() != g.Summe) mal++; t.Zeig(Karriereseitennamen.Leiten); var z = Zeilen(t).Split('\n'); int Zahl(string s) => int.Parse(new string(s[(s.LastIndexOf(':') + 1)..].Where(char.IsDigit).ToArray())); var je = z.First(x => x.Contains(" each")); var all = z.First(x => x.StartsWith("All together")); if (i == 0) Console.WriteLine("       " + je + " / " + all); Ist.Gleich(Zahl(all), Zahl(je), je + " gegen " + all);
        }
        Ist.Wahr(mal > 0, "und aufgerundet wird auch");
    }

    [Pruefung]
    public static void I_N3_nach_einem_Tod_zaehlt_was_die_anderen_noch_zu_essen_haben()
    {
        Karrierewelt k = null!; var t = Auf(kern => k = Karrierestart.Bringe(kern, "tour_zweit")); var werte = (Kern.Seiten.Spiel.Spielwerte)t.Kern.Werte; t.Zeig(Karriereseitennamen.Reise); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1)); Druecke(t, "zum_berg"); t.Klick("los"); for (int i = 0; i < 9 && t.Drueber is not null; i++) { if (t.Drueber == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else t.Klick("schliessen"); }
        var g = (Kern.Entscheiden.Berggruppe)Rufe(werte, "get_Gruppe")!; string Satz() => (string)Rufe(werte, "Bereitsatz", g)!; Console.WriteLine("       " + Satz()); int soll = Feld<int>(werte, "_esstage"); var tot = g.Leute.First(x => x.Nummer != k.Spieler); tot.Koerper.GetType().GetProperty("Ursache")!.SetValue(tot.Koerper, Enum.ToObject(tot.Koerper.GetType().GetProperty("Ursache")!.PropertyType, 1)); Ist.Wahr(!tot.Lebt, "er ist tot"); foreach (var l in g.Lebende) l.Rationen = soll; Console.WriteLine("       " + Satz()); Ist.Wahr(!Satz().Contains("Food"), "sie haben genug"); foreach (var l in g.Lebende) l.Rationen = Math.Max(0, soll - 1); Console.WriteLine("       " + Satz()); Ist.Wahr(Satz().Contains("1 day."  ) || Satz().Contains("1 day"), "es fehlt genau ein Tag");
    }
}
