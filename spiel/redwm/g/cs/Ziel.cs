using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Ereignisse;

namespace MountainMaster.Tests.RedWM;

/// <summary>Stellt nur die Lage her. Der Satz kommt aus dem Spiel und wird so ausgegeben, wie der Spieler ihn liest.</summary>
public static partial class Red
{
    static void Ziel(string welche)
    {
        Texte Neu(string sprache) { var b = new LadeBericht(); var t = Texte.Lade(Path.Combine(Directory.GetCurrentDirectory(), "spiel", "texte"), b); typeof(Texte).GetProperty("Sprache")!.SetValue(t, sprache); return t; }
        var de = Neu("de"); var en = Neu("en");
        string Satz(Texte t, TextRef r) { try { return Ruhmtexte.Satz(t, r); } catch (Exception e) { return "FEHLER " + e.Message; } }
        Karrierewelt Welt(long saat = 3) { var k = Weltprobe.Neu(80, saat, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 3); return k; }
        void Zeige() => RedMarke.Zeig = (weg, r) => Console.WriteLine($"    [{weg}] {r.Schluessel}\n        de: {Satz(de, r)}\n        en: {Satz(en, r)}");
        int Einer(Karrierewelt k, bool frau, params int[] nicht) => k.Bestand.Lebende.First(p => p.Nummer != k.Spieler && !nicht.Contains(p.Nummer) && p.Kletterer.Frau == frau && p.Art == Personenart.Kletterer && k.Leute.KannKlettern(p.Nummer) && k.Bestand.Alter(p.Nummer) is > 20 and < 45 && k.Fahrten.Laufende(p.Nummer) is null).Nummer;
        void Ohne(Karrierewelt k) { foreach (var q in k.Fragen.Offen.ToArray()) if (k.Fragen.Finde(q.Nr) is not null) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        int Partner(Karrierewelt k, int jahre, bool heirat, params string[] zuege)
        {
            int ich = k.Spieler; k.Bestand[ich].Kletterer.Frau = false; int f = Einer(k, true); k.Allein(ich, f); k.Bestand.Wechsle(f, Personenart.Angehoeriger); k.Paar(ich, f); k.Mit(f, zuege); k.Beide(ich, f, 80, 90);
            foreach (int w in new[] { ich, f }) { var l = k.Leben(w); Innen.Setze(l, "Seit", k.Heute.DayNumber - 365 * jahre); Innen.Setze(l, "Heirat", heirat ? k.Heute.DayNumber - 300 * jahre : 0); }
            return f;
        }
        var alle = welche.Split(',');
        foreach (string fall in alle)
        {
            Console.WriteLine("== " + fall);
            try
            {
                var k = Welt(); int ich = k.Spieler;
                if (fall == "ein_freund")
                {
                    Partner(k, 3, false); foreach (int w in k.Beziehungen.Freunde(ich).ToArray()) k.Beide(ich, w, 0, 0);
                    int m = Einer(k, false); BekannteTests.Befreunde(k, ich, m, 80, 90); k.Geld.Bekomme(ich, 90000, Einnahme.Sonstiges);
                    Console.WriteLine($"    Freunde: {k.Beziehungen.Freunde(ich).Count}"); Zeige(); Innen.Tue(k, k.Beziehungen, "FragtNachFest");
                    if (k.Fragen.Offen.FirstOrDefault(q => q.Art.EndsWith("hochzeit")) is { } q) k.Fragen.Beantworte(q.Nr, 0);
                }
                else if (fall == "ein_jahr")
                {
                    Partner(k, 8, false); Ohne(k); Innen.Setze(Innen.Feld<object>(k.Beziehungen, "Z"), "WillSeit", k.Heute.DayNumber - 380); Zeige();
                    for (int t = 0; t < 900; t++) { var q = k.Fragen.Offen.FirstOrDefault(q => q.Text.Schluessel.EndsWith("frage_hingehalten")); if (q is not null) break; Ohne(k); k.Weiter(1); }
                }
                else if (fall == "ein_arbeitstag") { Zeige(); k.Verteiler.Schritt(() => k.Verteiler.Melde(new Fehltage(ich, 1, Fehlfolge.Verwarnung))); }
                else if (fall == "beben_einer") { Zeige(); var berg = k.Regeln.Berge.Alle.First(b => b.Id.Contains("NANGA")); k.Verteiler.Schritt(() => k.Verteiler.Melde(new BebenInDerGegend(k.Zeit.Wetterlage(berg.Id), true, 1, Array.Empty<int>(), Array.Empty<int>()))); for (int t = 0; t < 70; t++) { Ohne(k); k.Weiter(1); } foreach (var x in k.Ruhm.Zeitung.SelectMany(z => z.Meldungen).Where(x => x.Text.Schluessel.Contains("beben"))) Console.WriteLine($"    [zeitung] de: {Satz(de, x.Text)}\n        en: {Satz(en, x.Text)}"); }
                else if (fall == "student_profi")
                {
                    int m = Einer(k, false); BekannteTests.Befreunde(k, ich, m, 80, 90); var g = (Geldthema)k.Geld; for (int i = 0; i < 10; i++) k.Bestand[m].Kletterer.Koennen[i] = 9; var n = Innen.Rufe(k.Ruhm, "Aktuell", m)!; foreach (string x in new[] { "Ruhm", "Ruhmeswerk", "Ansehen", "Lebenswerk" }) Innen.Setze(n, x, 3000.0); g.BeginneMit(m, Berufe.Student, 90000); var tab = Innen.Feld<object>(k.Geld, "_geld"); var stand = tab.GetType().GetMethod("Finde")!.Invoke(tab, new object[] { m })!; Innen.Setze(stand, "ProfiJahre", 20); Console.WriteLine($"    vorher: {k.Geld.Beruf(m)}"); Zeige(); bool ging = false; k.Verteiler.Schritt(() => ging = g.WechsleBeruf(m, Berufe.Profi)); Console.WriteLine($"    geht: {ging} {g.DarfBeruf(m, Berufe.Profi)}");
                }
                else if (fall == "strafe_ohne_geld")
                {
                    Zeige(); Innen.Tue(k, k.Expeditionen, "Bestraft", new[] { ich }, ich, "NEPAL", 20000, Beziehungsprobe.Everest, "erwischt");
                    var q = k.Fragen.Offen.First(f => f.Art == "expeditionen/strafe"); Console.WriteLine($"    Konto {k.Geld.Konto(ich)}"); k.Fragen.Beantworte(q.Nr, 0); Console.WriteLine($"    nach Antwort 'zahlen': Konto {k.Geld.Konto(ich)}, Frage noch offen: {k.Fragen.Offen.Any(f => f.Art == "expeditionen/strafe")}");
                }
                else if (fall == "mitkommen")
                {
                    int f = Partner(k, 6, true, "ADVENTUROUS"); k.Geld.Bekomme(ich, 200000, Einnahme.Sonstiges); for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 9; Ohne(k); foreach (var alt in k.Fahrten.Von(ich).ToArray()) k.Fahrten.Heraus(alt, ich, Ausfallgrund.Abgesagt);
                    int m = Einer(k, false, f); Zeige(); string sag = ""; k.Verteiler.Schritt(() => { var e = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", ich, new[] { ich, m }, k.Heute.AddDays(200), 60)); sag = e.Fahrt is null ? "keine Fahrt" : "Fahrt geplant"; });
                    Console.WriteLine($"    {sag}, Partnerin klettert: {k.Leute.KannKlettern(f)}"); for (int t = 0; t < 30 && !k.Fragen.Offen.Any(q => q.Text.Schluessel.Contains("frage_mitkommen")); t++) { Ohne(k); k.Weiter(1); }
                }
                else if (fall == "wort_frau")
                {
                    int f = Einer(k, true); BekannteTests.Befreunde(k, ich, f, 80, 90); Console.WriteLine($"    {k.Bestand[f].Name}, Frau: {k.Bestand[f].Kletterer.Frau}"); Zeige(); k.Verteiler.Schritt(() => k.Beziehungen.HaeltWort(f, ich, false));
                }
                else if (fall == "leiter_nein_geld")
                {
                    int m = Einer(k, false); int m2 = Einer(k, false, m); foreach (int w in new[] { m, m2 }) { k.Geld.Bekomme(w, 500000, Einnahme.Sonstiges); for (int i = 0; i < 10; i++) k.Bestand[w].Kletterer.Koennen[i] = 9; foreach (var alt in k.Fahrten.Von(w).ToArray()) k.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt); }
                    Fahrt? fahrt = null; k.Verteiler.Schritt(() => fahrt = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", m, new[] { m, m2 }, k.Heute.AddDays(200), 60)).Fahrt); Ohne(k);
                    var tab = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp"); if (fahrt is null || !tab.Contains(fahrt.Nr)) { Console.WriteLine($"    Fahrt {fahrt?.Nr}, Aufstellung da: {fahrt is not null && tab.Contains(fahrt.Nr)}"); }
                    else
                    {
                        object x = tab[fahrt.Nr]!; var plan = Innen.Feld<object>(x, "Plan"); Console.WriteLine($"    im Team {fahrt.Leute.Count}, gebraucht {Innen.Feld<int>(plan, "Gebraucht")}, Kasse Leiter {k.Geld.Konto(m)}");
                        var absp = k.Expeditionen.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Expeditionen.Absprache") ?? k.Expeditionen.GetType().Assembly.GetTypes().First(t => t.Name == "Absprache"); var a = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(absp);
                        var wunsch = k.Expeditionen.GetType().GetNestedType("Wunsch", System.Reflection.BindingFlags.NonPublic)!;
                        Zeige(); Innen.Tue(k, k.Expeditionen, "Reagiere", fahrt, x, a, Enum.Parse(wunsch, "Lohn"), false);
                    }
                }
                else if (fall == "kind_verletzt")
                {
                    var kern = KletterHilfe.Neu(4); var ein = KletterHilfe.Neu(7); var f = ein.NeuerKletterer().Fertig(ein.Kartei, ein.Wuerfel); string region = MountainMaster.Kern.Karriere.Leute.Kindheit.Regionen(kern).Keys.First();
                    var kind = kern.BeginneKindheit(new MountainMaster.Kern.Karriere.Leute.Kindheitsangaben(region, MountainMaster.Kern.Karriere.Leute.Kindheit.Regionen(kern)[region][0], "Max", "Muster", ein.NeuerKletterer().Aussehen, Talentstufe.Elite, Schwerpunkt.FelsBigWall, f.Eigenschaften.Select(e => kern.Eigenschaften[e].Code).ToArray(), 1));
                    for (int i = 0; i < 12 && kind.Jetzt is { } j; i++) kind.Antworte(j.Vorschlag);
                    Innen.Tue(k, kind, "NachEigenerTour", Array.Empty<MountainMaster.Kern.Karriere.Fern.Lernstoff>(), 3.0, 4, 1.0, false, true, false, false);
                    if (kind.Jetzt is { } s2) { Console.WriteLine($"    Alter {kind.Alter}, verletzt zurück, nicht oben"); foreach (var t in s2.Text) foreach (bool eng in new[] { false, true }) Console.WriteLine("    " + (eng ? "en: " : "de: ") + kern.Texte.HoleIn(eng, t.Schluessel, t.Werte.Select(w => (w.Key, (object)w.Value)).ToArray())); }
                }
                else if (fall == "schluessel")
                {
                    var asm = typeof(Karrierewelt).Assembly; var texte = k.Kern.Texte;
                    foreach (var (vor, typ, frei) in new[] {
                        ("karriere_planung.nein_", "Neingrund", ""), ("karriere_planung.ja_", "Jagrund", ""), ("karriere_planung.groesse_", "Zielgroesse", ""), ("karriere_planung.bedeutung_", "Bedeutung", ""), ("karriere_planung.vorhaben_", "Vorhabenart", ""), ("karriere_planung.weg_", "Zielweg", ""),
                        ("karriere_planung.versuch_", "Versuchsantwort", ""), ("karriere_planung.angebot_", "Angebotsantwort", ""), ("karriere_planung.ansicht_", "Ansicht", ""), ("karriere_planung.fehlt_", "Fehlt", "Nichts"),
                        ("karriere_ruhm.szenestufe_", "Szenestufe", ""), ("karriere_ruhm.bekanntheit_", "Bekanntheit", ""), ("karriere_ruhm.einstellung_", "Einstellung", ""), ("karriere_ruhm.karrierestand_", "Karrierestand", ""), ("karriere_ruhm.chronikart_", "Chronikart", ""), ("karriere_ruhm.leistungsart_", "Leistungsart", ""),
                        ("karriere_ruhm.tourausgang_", "Tourausgang", ""), ("karriere_ruhm.chronikrolle_", "Chronikrolle", ""), ("karriere_ruhm.ehrenart_", "Ehrenart", ""), ("karriere_ruhm.vermarktung_", "Vermarktung", ""), ("karriere_ruhm.eigener_tod_", "Todesart", ""),
                        ("karriere_beziehungen.getroffen_", "Kennenlernort", "VonFrueher"), ("karriere_beziehungen.ist_", "Freundschaft", "Fremd"), ("karriere_beziehungen.wird_", "Freundschaft", "Fremd Bekannter"), ("karriere_beziehungen.ruf_", "Partnerruf", "Keiner") })
                    {
                        var t = asm.GetTypes().FirstOrDefault(x => x.IsEnum && x.Name == typ && (x.Namespace ?? "").Contains("Karriere")); if (t is null) { Console.WriteLine($"    {vor}: Aufzählung {typ} nicht gefunden"); continue; }
                        var werte = Enum.GetNames(t).Where(n => !frei.Split(' ').Contains(n)).ToArray(); var fehlt = werte.Where(n => !texte.Gibt(vor + n.ToLowerInvariant())).ToArray();
                        Console.WriteLine($"    {vor} ({typ}): {werte.Length - fehlt.Length} von {werte.Length}" + (fehlt.Length > 0 ? ", FEHLT " + string.Join(" ", fehlt) : ""));
                    }
                }
                else if (fall == "bank_spaeter")
                {
                    for (int t = 0; t < 800; t++) { Ohne(k); k.Weiter(1); } Ohne(k); int max = k.Geld.Kreditrahmen(ich).FirstOrDefault(x => x.Jahre == 5)?.Hoechstens ?? 0; Console.WriteLine($"    Beruf {k.Geld.Beruf(ich)}, Rahmen {max}"); k.Verteiler.Schritt(() => Innen.Tue(k, k.Geld, "FragtBank", max, 5)); var q = k.Fragen.Offen.FirstOrDefault(f => f.Art == "geld/bank");
                    k.Verteiler.Schritt(() => k.Geld.NimmKredit(ich, max / 2, 5)); Console.WriteLine($"    dazwischen {max / 2} geliehen, Rahmen jetzt {k.Geld.Kreditrahmen(ich).FirstOrDefault(x => x.Jahre == 5)?.Hoechstens ?? 0}"); Zeige(); if (q is not null) k.Fragen.Beantworte(q.Nr, 0); else Console.WriteLine("    keine Frage");
                }
                else if (fall == "wiederholt")
                {
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); Ohne(k); foreach (var alt in k.Fahrten.Von(ich).ToArray()) k.Fahrten.Heraus(alt, ich, Ausfallgrund.Abgesagt);
                    k.Verteiler.Schritt(() => Innen.Tue(k, k.Expeditionen, "Bestraft", new[] { ich }, ich, "Nepal", 2000, Beziehungsprobe.Everest, "erwischt")); Ohne(k);
                    Fahrt? fahrt = null; k.Verteiler.Schritt(() => fahrt = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", ich, new[] { ich }, k.Heute.AddDays(2000), 60)).Fahrt); Ohne(k);
                    Zeige(); var m = k.Expeditionen.GetType().GetMethod("Ohne", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (fahrt is not null && m is not null) RedMarke.Zeig!("auswahl", (TextRef)m.Invoke(k.Expeditionen, new object[] { fahrt })!);
                    k.Verteiler.Schritt(() => Innen.Tue(k, k.Expeditionen, "Bestraft", new[] { ich }, ich, "Nepal", 2000, Beziehungsprobe.Everest, "erwischt"));
                }
                else if (fall == "monat")
                {
                    int zahl = 0, falsch = 0, figur = 0; long vorher = 0; bool hat = false;
                    RedMarke.Zeig = (weg, r) =>
                    {
                        if (r.Schluessel is not ("karriere_rueckblick.geld" or "karriere_rueckblick.schulden") || weg != "rueckblick") return;
                        long ein = long.Parse(r.Werte["ein"]), aus = long.Parse(r.Werte["aus"]), stand = long.Parse(r.Werte["stand"]) * (r.Schluessel.EndsWith("schulden") ? -1 : 1);
                        if (hat && figur == k.Spieler) { zahl++; if (stand - vorher != ein - aus) { falsch++; if (falsch <= 8) Console.WriteLine($"    {k.Heute:dd.MM.yyyy}: Konto vorher {vorher}, jetzt {stand}, Unterschied {stand - vorher}; Meldung nennt ein {ein} aus {aus}, also {ein - aus}"); } }
                        vorher = stand; figur = k.Spieler; hat = true;
                    };
                    WeiterspielenTests.Laufe(k, 365 * 12);
                    Console.WriteLine($"    Monate verglichen {zahl}, passt nicht {falsch}");
                }
                else if (fall == "material")
                {
                    int Lauf(int wahl, out int sofort, double lager = 0)
                    {
                        var (w, ich, _, fr) = MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe.Lage(300000); var leute = fr.Append(ich).ToArray();
                        var f = MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe.Plane(w, ich, leute, MountainMaster.Tests.Karriere.Expeditionen.EinladungTests.Pumori, Expeditionsart.Selbststaendig, 14); MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe.Raeume(w);
                        if (lager > 0) w.Verteiler.Schritt(() => Innen.Tue(w, w.Expeditionen, "LagereEin", ich, MountainMaster.Tests.Karriere.Expeditionen.EinladungTests.Pumori, lager));
                        Karrierefrage? q = null; for (int i = 0; i < 420 && q is null; i++) { w.Weiter(1); q = w.Fragen.Offen.FirstOrDefault(x => x.Art == "expeditionen/material"); if (q is null) foreach (var x in w.Fragen.Offen.ToArray()) w.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
                        if (wahl == 0 || lager > 0) { Console.WriteLine($"    Lager am Ort: {lager} kg. Team {f.Leute.Count} Leute"); Console.WriteLine("    de: " + Satz(de, q!.Text)); foreach (var a in q.Antworten) Console.WriteLine("      - " + Satz(de, a)); }
                        int vorher = w.Geld.Konto(ich); w.Fragen.Beantworte(q!.Nr, wahl); sofort = vorher - w.Geld.Konto(ich);
                        for (int i = 0; i < 40 && !w.Geld.IstBezahlt(f.Nr); i++) { w.Weiter(1); foreach (var x in w.Fragen.Offen.ToArray()) w.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
                        return -w.Geld.Buchungen(ich).Where(b => b.Was is "Reise").Sum(b => b.Betrag);
                    }
                    RedMarke.Zeig = null;
                    int schiff = Lauf(0, out int s0), luft = Lauf(1, out int s1);
                    Console.WriteLine($"    Schiff gewählt: sofort abgebucht {s0} M, Reisekosten bis zum Zahltag {schiff} M");
                    Console.WriteLine($"    Flugzeug gewählt: sofort abgebucht {s1} M, Reisekosten bis zum Zahltag {luft} M");
                    Lauf(1, out int s2, 150); Console.WriteLine($"    Mit 150 kg im Lager und Flugzeug: sofort abgebucht {s2} M");
                }
                else if (fall == "platzt" || fall == "leiter_wird")
                {
                    int du = k.Spieler; Ohne(k); foreach (var alt in k.Fahrten.Von(du).ToArray()) k.Fahrten.Heraus(alt, du, Ausfallgrund.Abgesagt);
                    int chef = Einer(k, false), dritter = Einer(k, false, chef); BekannteTests.Befreunde(k, du, chef, 80, 90);
                    k.Geld.Bekomme(du, 100000, Einnahme.Sonstiges); k.Geld.Bekomme(dritter, 100000, Einnahme.Sonstiges); k.Geld.Muss(chef, k.Geld.Konto(chef) + 100000, Zahlgrund.Sonstiges); Ohne(k);
                    Fahrt? fahrt = null; k.Verteiler.Schritt(() => fahrt = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, Beziehungsprobe.Everest, "", chef, fall == "leiter_wird" ? new[] { chef, du, dritter, k.Bestand.Lebende.First(p => p.Nummer != du && p.Nummer != chef && p.Nummer != dritter && k.Fahrten.Frei(p.Nummer, k.Heute, k.Heute.AddDays(400))).Nummer } : new[] { chef, du, dritter }, k.Heute.AddDays(200), 10)).Fahrt); Ohne(k);
                    var tb = k.Beziehungen.GetType(); int meldungen = 0;
                    RedMarke.Zeig = (weg, r) => { meldungen++; Console.WriteLine($"    [{weg}] {Satz(de, r)}"); };
                    Console.WriteLine($"    vorher: Stand {fahrt!.Stand}, Leiter {k.Bestand[fahrt.Leiter].Name}, Leute {fahrt.Leute.Count}, Spieler dabei {fahrt.Leute.Contains(du)}");
                    if (fall == "platzt") k.Verteiler.Schritt(() => Innen.Tue(k, k.Planung, "VorDerFrist", fahrt.Nr));
                    else k.Verteiler.Schritt(() => k.Fahrten.Heraus(fahrt, chef, Ausfallgrund.Verletzt));
                    Console.WriteLine($"    nachher: Stand {fahrt.Stand}, Leiter {(fahrt.Leiter == du ? "der Spieler" : k.Bestand[fahrt.Leiter].Name)}, Leute {fahrt.Leute.Count}");
                    Console.WriteLine($"    Meldungen an den Spieler: {meldungen}, offene Fragen: {k.Fragen.Offen.Count}");
                }
                else if (fall == "einladung")
                {
                    int du = k.Spieler; Ohne(k); foreach (var alt in k.Fahrten.Von(du).ToArray()) k.Fahrten.Heraus(alt, du, Ausfallgrund.Abgesagt);
                    var schon = new HashSet<int>(); foreach (var (gut, i0) in new[] { (90, 0), (90, 1), (90, 2), (90, 3), (90, 4), (90, 5), (90, 6), (90, 7) })
                    {
                        int a = k.Bestand.Lebende.First(p => p.Nummer != du && !schon.Contains(p.Nummer) && !k.Beziehungen.Kennt(du, p.Nummer) && p.Kletterer.Frau == false && k.Fahrten.Frei(p.Nummer, k.Heute, k.Heute.AddDays(400))).Nummer; schon.Add(a);
                        BekannteTests.Befreunde(k, du, a, gut, gut); Ohne(k);
                        Fahrt? t = null; k.Verteiler.Schritt(() => t = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, "OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_GERLACHOVSKY_STIT", "", du, new[] { du }, k.Heute.AddDays(120 + i0 * 40), 10)).Fahrt); Ohne(k);
                        if (t is null) { Console.WriteLine("    keine Fahrt"); continue; }
                        var ueber = new List<string>(); RedMarke.Zeig = (weg, r) => { var x = Satz(de, r); if (x.Contains(k.Bestand[a].Name)) ueber.Add($"[{weg}] {x}"); };
                        var m = k.Planung.WasSagtEr(a, du, t.Ziel, t.Route, t.Abreise, t.Rueckkehr); Console.WriteLine($"    Gefragt wird {k.Bestand[a].Name} (seine Antwort laut Programm: {(m.Ja ? "Ja" : "Nein, " + m.Nein)})"); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(t.Nr, a));
                        for (int i = 0; i < 30; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) if (k.Fragen.Finde(q.Nr) is not null) k.Fragen.Beantworte(q.Nr, q.Vorschlag); }
                        Console.WriteLine($"    {k.Bestand[a].Name}: nach 30 Tagen dabei {t.Leute.Contains(a)}, Stand {t.Stand}, Sätze mit seinem Namen: {ueber.Count}");
                        foreach (var x in ueber.Take(5)) Console.WriteLine("      " + x);
                        RedMarke.Zeig = null;
                    }
                }
                else if (fall == "einladung_ja")
                {
                    int du = k.Spieler; Ohne(k); foreach (var alt in k.Fahrten.Von(du).ToArray()) k.Fahrten.Heraus(alt, du, Ausfallgrund.Abgesagt);
                    Fahrt? t = null; k.Verteiler.Schritt(() => t = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, "OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_GERLACHOVSKY_STIT", "", du, new[] { du }, k.Heute.AddDays(150), 10)).Fahrt); Ohne(k);
                    int a = 0;
                    foreach (var p in k.Bestand.Lebende.Where(p => p.Nummer != du && !k.Beziehungen.Kennt(du, p.Nummer) && k.Fahrten.Frei(p.Nummer, k.Heute, k.Heute.AddDays(400))).Take(120).ToArray())
                    {
                        BekannteTests.Befreunde(k, du, p.Nummer, 90, 90);
                        if (k.Planung.WasSagtEr(p.Nummer, du, t!.Ziel, t.Route, t.Abreise, t.Rueckkehr).Ja) { a = p.Nummer; break; }
                    }
                    Ohne(k);
                    if (a == 0) Console.WriteLine("    keiner sagt ja");
                    else
                    {
                        var ueber = new List<string>(); RedMarke.Zeig = (weg, r) => { var x = Satz(de, r); if (x.Contains(k.Bestand[a].Name)) ueber.Add($"[{weg}] {x}"); };
                        k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(t!.Nr, a));
                        for (int i = 0; i < 30; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) if (k.Fragen.Finde(q.Nr) is not null) k.Fragen.Beantworte(q.Nr, q.Vorschlag); }
                        Console.WriteLine($"    {k.Bestand[a].Name} sagt ja: nach 30 Tagen dabei {t!.Leute.Contains(a)}, Stand {t.Stand}, Sätze mit seinem Namen: {ueber.Count}");
                        foreach (var x in ueber.Take(5)) Console.WriteLine("      " + x);
                        RedMarke.Zeig = null;
                    }
                }
                else if (fall == "kili")
                {
                    int du = k.Spieler; Ohne(k);
                    var ziel = Environment.GetEnvironmentVariable("RED_KILI")!;
                    Fahrt? t = null; var tag = new DateOnly(1995, 2, 1);
                    k.Verteiler.Schritt(() => { var e = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, ziel, "", du, new[] { du }, tag, 8)); t = e.Fahrt; Console.WriteLine($"    Antwort: {e}"); }); Ohne(k);
                    if (t is not null) Console.WriteLine($"    {t.Abreise:dd.MM.yyyy} {t.Ziel}: angenommen, Leute {t.Leute.Count}, Kosten " + string.Join(", ", k.Geld.Kosten(du, ziel, Fahrtart.Tour, 1, tag, 8).Posten.Select(x => x.Was + " " + x.Betrag)));
                }
                else if (fall == "genehm")
                {
                    int du = k.Spieler; Ohne(k);
                    foreach (var (ziel, jahr) in new[] { ("OBJ_EAST_AFRICA_KILIMANJARO_MASSIF_KILIMANJARO", 1995), ("OBJ_ANDES_PRINCIPAL_CORDILLERA_ACONCAGUA", 1995), ("OBJ_HIMALAYA_LANGTANG_HIMAL_YALA_PEAK", 2005), ("OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_IMJA_TSE", 2005) })
                        Console.WriteLine($"    {ziel} {jahr}: {k.Expeditionen.Genehmigung(du, ziel, new DateOnly(jahr, 4, 1), 1)}");
                }
                else if (fall == "dauer")
                {
                    int du = k.Spieler; Ohne(k);
                    k.Verteiler.Schritt(() => { var e = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, "OBJ_KARAKORAM_BALTORO_MUZTAGH_K2", "", du, new[] { du }, new DateOnly(2005, 5, 1), 200)); Console.WriteLine(e.Fahrt is { } t ? $"    angenommen: ab {t.Abreise:dd.MM.yyyy}, am Berg {t.BergAb:dd.MM.yyyy} bis {t.BergBis:dd.MM.yyyy}, {t.BergBis.DayNumber - t.BergAb.DayNumber + 1} Tage" : "    abgelehnt"); }); Ohne(k);
                    Console.WriteLine($"    {k.Expeditionen.Genehmigung(du, "OBJ_KARAKORAM_BALTORO_MUZTAGH_K2", new DateOnly(2005, 5, 1), 1)}");
                }
                else if (fall == "staat")
                {
                    var kader = k.Bestand.Lebende.Where(p => k.Geld.Beruf(p.Nummer) == MountainMaster.Kern.Karriere.Geld.Berufe.Staat).ToArray();
                    Console.WriteLine($"    Staatskader: {kader.Length}");
                    foreach (var g in kader.GroupBy(p => k.Geld.Lohn(p.Nummer)).Take(12)) Console.WriteLine($"      Lohn {g.Key} M ({g.Count()} Leute, z. B. Nr {g.First().Nummer})");
                }
                else if (fall == "gross")
                {
                    int du = k.Spieler; Ohne(k);
                    var tag = new DateOnly(2005, 4, 1); string berg = k.Regeln.Berge.Alle.First(b => b.Name == "Imja Tse").Id;
                    var mit = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != du && k.Bestand.Alter(n) is > 20 and < 45 && k.Fahrten.Frei(n, tag, tag.AddDays(60))).Take(15).Prepend(du).ToArray();
                    k.Verteiler.Schritt(() => { var e = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, berg, "", du, mit, tag, 60)); Console.WriteLine(e.Fahrt is { } t ? $"    angenommen mit {t.Leute.Count} Leuten, {t.Abreise:dd.MM.yyyy}" : $"    abgelehnt, verhindert {e.Verhindert.Count}"); }); Ohne(k);
                    Console.WriteLine($"    {mit.Length} angefragt. {k.Expeditionen.Genehmigung(du, berg, tag, mit.Length)}");
                }
                else if (fall == "voll")
                {
                    var gesehen = new HashSet<int>(); int zahlN = 0, offen = 0;
                    for (int t = 0; t < 12 * 14; t++)
                    {
                        Ohne(k); k.Weiter(30);
                        foreach (var f in k.Fahrten.Alle.ToArray())
                        {
                            var b = k.Regeln.Berge.Alle.First(x => x.Id == f.Ziel); int max = b.Laender.Contains("Nepal") || b.Laender.Contains("Pakistan") ? 15 : b.Laender.Contains("Indien") ? 12 : 0;
                            if (max == 0 || f.Art.ToString() != "Expedition" || f.Stand.ToString() == "Geplant" || !gesehen.Add(f.Nr)) continue; zahlN++;
                            if (f.Leute.Count > max && offen++ < 8) Console.WriteLine($"    Fahrt {f.Nr} {b.Name} {f.Abreise:dd.MM.yyyy}: {f.Leute.Count} Leute (höchstens {max}), Stand {f.Stand}, von {f.Von}, {string.Join("/", b.Laender)}");
                        }
                        if (!k.SpielerLebt) break;
                    }
                    Console.WriteLine($"    geprüft {zahlN} Expeditionen nach Nepal, Pakistan, Indien bis {k.Heute:yyyy}, zu groß: {offen}");
                }
                else if (fall == "krieg")
                {
                    var n = k.Kern.Notfallregeln;
                    foreach (var (nr, jahr, id) in new[] { (163, 1988, "SIULA"), (165, 2000, "SLESOV"), (179, 1990, "NOSHAQ"), (180, 1990, "MIR_SAMIR") })
                    {
                        var b = k.Regeln.Berge.Alle.First(x => x.Id.Contains(id)); var d = n.Dienst(n.Region(nr), jahr);
                        Console.WriteLine($"    {b.Name} {jahr}: {k.Zeit.Sicherheit(b.Id, new DateOnly(jahr, 9, 1))}, Rettung {d.Stufe}, Hubschrauber {d.Hubschrauber}");
                    }
                }
                else if (fall == "krieg_partner")
                {
                    Partner(k, 8, false); Ohne(k); var b = k.Regeln.Berge.Alle.First(x => x.Id.Contains("NOSHAQ"));
                    foreach (int jahr in new[] { 1975, 1990 })
                    {
                        var von = new DateOnly(jahr, 7, 1);
                        Console.WriteLine($"    Noshaq {jahr}: {k.Zeit.Sicherheit(b.Id, von)}, Familie sagt {k.Beziehungen.WasSagtDieFamilie(k.Spieler, b.Id, von, von.AddDays(30))}");
                    }
                }
                else if (fall == "lehre")
                {
                    for (int j = 0; j < 8; j++)
                    {
                        var l = k.Bestand.Lebende.Where(p => k.Geld.Beruf(p.Nummer) == MountainMaster.Kern.Karriere.Geld.Berufe.Lehre).ToArray();
                        foreach (var g in l.GroupBy(p => k.Geld.Lohn(p.Nummer))) Console.WriteLine($"    {k.Heute:yyyy}: Lehrlinge mit Lohn {g.Key} M: {g.Count()}");
                        for (int t = 0; t < 36 && k.SpielerLebt; t++) { Ohne(k); k.Weiter(10); }
                    }
                }
                else if (fall == "start")
                {
                    var namen = k.Regeln.Daten["expeditionen_zum_start"].GetProperty("expeditionen").EnumerateArray().ToArray();
                    foreach (long saat in new long[] { 1, 2, 3 })
                    {
                        var w = Weltprobe.Neu(1000, saat);
                        var l = w.Fahrten.Alle.Where(f => w.Leute.Startexpedition(f.Nr) is not null).ToDictionary(f => w.Leute.Startexpedition(f.Nr)!.Nummer);
                        Console.WriteLine($"    Saat {saat}: {l.Count} von {namen.Length} Startexpeditionen");
                        for (int i = 0; i < namen.Length; i++)
                        {
                            var e = namen[i]; int soll = e.GetProperty("kletterer").GetInt32();
                            Console.WriteLine($"      {e.GetProperty("ziele")[0].GetString()} ({e.GetProperty("team").GetString()}): soll {soll}, " + (l.TryGetValue(i, out var f) ? $"hat {f.Leute.Count}" : "fehlt"));
                        }
                    }
                }
                else if (fall == "fund")
                {
                    var w = Weltprobe.Neu(1000, 1); int ver = 0, berg = 0; var orte = new List<string>();
                    w.Verteiler.Hoere<Gestorben>("pruefung", m => { if (m.Art == Todesart.Verschollen) { ver++; if (orte.Count < 8) orte.Add($"{w.Bestand[m.Wer].Name} {w.Regeln.Berge[m.Ziel]?.Name} {w.Heute:MM.yyyy}"); } else if (m.Art == Todesart.AmBerg) berg++; });
                    Weltprobe.Laufe(w, new DateOnly(1978, 1, 1));
                    Console.WriteLine($"    1963 bis 1977: am Berg tot {berg}, davon nicht eingerechnet: verschollen {ver}; im Merkbuch der Liegenden: {w.Kern.Verschollene.Alle.Count}");
                    foreach (var o in orte) Console.WriteLine("      " + o);
                }
                else if (fall == "halt_aus")
                {
                    int du = k.Spieler; Ohne(k); k.Geld.Bekomme(du, 500000, Einnahme.Sonstiges); for (int i = 0; i < 10; i++) k.Bestand[du].Kletterer.Koennen[i] = 9; foreach (var alt in k.Fahrten.Von(du).ToArray()) k.Fahrten.Heraus(alt, du, Ausfallgrund.Abgesagt);
                    var schon = new HashSet<int>();
                    foreach (var (an, i0) in new[] { (true, 0), (false, 1), (true, 2), (false, 3) })
                    {
                        k.Kalender.SetzeHalt(Anhaltegrund.Einladung, an); foreach (var alt in k.Fahrten.Von(du).ToArray()) k.Fahrten.Heraus(alt, du, Ausfallgrund.Abgesagt); k.BisZu(k.Heute); Ohne(k);
                        int a = k.Bestand.Lebende.First(p => p.Nummer != du && !schon.Contains(p.Nummer) && !k.Beziehungen.Kennt(du, p.Nummer) && p.Kletterer.Frau == false && k.Fahrten.Frei(p.Nummer, k.Heute, k.Heute.AddDays(400))).Nummer; schon.Add(a);
                        BekannteTests.Befreunde(k, du, a, 90, 90); k.Geld.Bekomme(a, 500000, Einnahme.Sonstiges); for (int i = 0; i < 10; i++) k.Bestand[a].Kletterer.Koennen[i] = 9; Ohne(k);
                        Fahrt? t = null; k.Verteiler.Schritt(() => t = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", du, new[] { du }, k.Heute.AddDays(200 + i0 * 365), 60)).Fahrt); Ohne(k);
                        if (t is null) { Console.WriteLine("    keine Fahrt, Lage " + k.Lage); continue; }
                        k.BisZu(k.Heute); var texte = new List<string>();
                        k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(t.Nr, a));
                        var bis = k.Heute.AddDays(30);
                        for (int i = 0; i < 80 && (i == 0 || k.Heute < bis); i++) { var v = k.BisZu(bis); foreach (var h in v.Halte) if (h.Text is { } r) { var x = Satz(de, r); texte.Add($"{h.Grund} [{r.Schluessel}] {x}"); } foreach (var q in k.Fragen.Offen.ToArray()) if (k.Fragen.Finde(q.Nr) is not null) k.Fragen.Beantworte(q.Nr, q.Vorschlag); }
                        Console.WriteLine($"    Anhalten bei Einladungen {(an ? "an" : "aus")}: {k.Bestand[a].Name}, dabei {t.Leute.Contains(a)}, gehörte Sätze: {texte.Count}");
                        foreach (var x in texte.Where(t => !t.StartsWith("Frage")).Take(6)) Console.WriteLine("      " + x);
                    }
                }
                else if (fall == "schwindel")
                {
                    Ohne(k); int w = Einer(k, false); k.Geld.Bekomme(w, 100000, Einnahme.Sonstiges); foreach (var alt in k.Fahrten.Von(w).ToArray()) k.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt);
                    Fahrt? t = null; k.Verteiler.Schritt(() => t = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, "OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_GERLACHOVSKY_STIT", "", w, new[] { w }, k.Heute.AddDays(30), 10)).Fahrt); Ohne(k);
                    bool ok = k.Geld.Versichere(w, t!.Nr, 1, false, false);
                    for (int i = 0; i < 80 && k.Fahrten.Laufende(w) is null; i++) { k.Weiter(1); Ohne(k); }
                    int vorher = k.Geld.Konto(w); k.Verteiler.Schritt(() => k.Geld.BezahleRettung(new[] { w }, t.Ziel, 5000)); Ohne(k);
                    Console.WriteLine($"    Versichert mit Stelle 1 und nicht allein: {ok}. Geht allein: {t.Leute.Count == 1}. Unterwegs: {k.Fahrten.Laufende(w) is not null}. Rettung 5000 M, vom Konto weg: {vorher - k.Geld.Konto(w)} M");
                }
                else if (fall == "vorgaben")
                {
                    var asm = typeof(Spielkern).Assembly; var typen = asm.GetTypes();
                    foreach (var i in typen.Where(t => t.IsInterface && t.Namespace?.Contains("Karriere") == true).OrderBy(t => t.Name))
                    {
                        var mit = i.GetMethods().Where(m => !m.IsAbstract && !m.IsStatic).ToArray(); if (mit.Length == 0) continue;
                        foreach (var c in typen.Where(t => !t.IsAbstract && t.IsClass && i.IsAssignableFrom(t)))
                        {
                            var map = c.GetInterfaceMap(i);
                            foreach (var m in mit) { int n = Array.IndexOf(map.InterfaceMethods, m); if (n < 0) continue; Console.WriteLine($"VORGABE\t{i.Name}.{m.Name}({m.GetParameters().Length})\t{c.FullName}\t{(map.TargetMethods[n].DeclaringType == i ? "bleibt Vorgabe" : "eigen")}"); }
                        }
                    }
                }
                else if (fall == "virtuell")
                {
                    var typen = typeof(Spielkern).Assembly.GetTypes().Where(t => t.Namespace?.Contains(".Tests") != true).ToArray();
                    foreach (var b in typen.Where(t => t.Namespace?.EndsWith("Platzhalter") == true && !t.IsInterface))
                    {
                        var kinder = typen.Where(t => t.IsSubclassOf(b) && !t.IsAbstract).ToArray();
                        foreach (var m in b.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly).Where(m => m.IsVirtual && !m.IsFinal))
                        {
                            bool ueber = kinder.Any(k => k.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).Any(n => n.GetBaseDefinition() == m.GetBaseDefinition() && n.DeclaringType != b));
                            Console.WriteLine($"VIRT\t{b.Name}.{m.Name}\t{string.Join(",", kinder.Select(k => k.Name))}\t{(ueber ? "ueberschrieben" : "bleibt")}");
                        }
                    }
                }
                else if (fall == "startnamen")
                {
                    var w = Weltprobe.Neu(1000, 1); var leutenamen = w.Bestand.Alle.Select(x => x.Name).ToHashSet();
                    foreach (var e in w.Regeln.Daten["expeditionen_zum_start"].GetProperty("expeditionen").EnumerateArray())
                    {
                        string name = e.GetProperty("ziele")[0].GetString()!; var b = w.Regeln.Berge.Alle.FirstOrDefault(x => x.Name == name);
                        var fehlen = e.GetProperty("figuren").EnumerateArray().Select(x => x.GetString()!).Where(x => !leutenamen.Contains(x)).ToList();
                        if (e.GetProperty("leiter").GetString() is { } le && !leutenamen.Contains(le)) fehlen.Add("Leiter " + le);
                        string route = e.TryGetProperty("route", out var r) && r.ValueKind == System.Text.Json.JsonValueKind.String ? r.GetString()! : "";
                        bool passt = route.Length == 0 || b is not null && w.Fern.Routen(b.Id).Any(x => x.Name.Contains(route, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine($"START\t{name}\t{(b is null ? "Berg fehlt" : "Berg da")}\t{string.Join(",", fehlen)}\t{route}\t{(passt ? "" : "Route fehlt: " + string.Join(" | ", w.Fern.Routen(b!.Id).Select(x => x.Name).Where(x => x.Length > 0).Take(8)))}");
                    }
                    foreach (var f in w.Fahrten.Alle.Where(f => w.Leute.Startexpedition(f.Nr) is not null))
                    {
                        var st = w.Leute.Startexpedition(f.Nr)!; var rr = w.Fern.Routen(f.Ziel).FirstOrDefault(x => x.Id == f.Route);
                        Console.WriteLine($"FAHRT\t{st.Nummer}\t{w.Regeln.Berge[f.Ziel].Name}\t{st.Team}\t'{f.Route}'\t{rr?.Name}\tbekannt={rr?.Bekannt}\t{f.Stand}\t{string.Join(",", f.Leute.Take(4).Select(x => w.Bestand[x].Name))}");
                    }
                    foreach (var zz in w.Regeln.Daten["planung"].GetProperty("ziele").EnumerateObject().Select(x => x.Value).Where(x => x.ValueKind == System.Text.Json.JsonValueKind.Object))
                    {
                        if (!zz.TryGetProperty("wand", out var wd) || !zz.TryGetProperty("berge", out var bg)) continue; var teile = wd.GetString()!.Split('|');
                        foreach (var id in bg.EnumerateArray().Select(x => x.GetString()!))
                        {
                            var rs = w.Fern.Routen(id).ToArray(); bool da = rs.Any(r => r.Bekannt && teile.Any(t => r.Id.Contains(t, StringComparison.Ordinal)));
                            if (!da) Console.WriteLine($"WAND\t{wd.GetString()}\t{id}\t{string.Join(" ", rs.Where(r => r.Bekannt).Select(r => r.Id))}");
                        }
                    }
                    foreach (var l in w.Regeln.Daten["lebenstraum_1963"].GetProperty("leute").EnumerateArray())
                    {
                        var bg = l.GetProperty("berg"); if (bg.ValueKind != System.Text.Json.JsonValueKind.String) continue; string n = bg.GetString()!.Split(',')[0];
                        if (!w.Regeln.Berge.Alle.Any(x => x.Name == n)) Console.WriteLine($"TRAUM\t{l.GetProperty("name").GetString()}\t{bg.GetString()}");
                        if (!leutenamen.Contains(l.GetProperty("name").GetString()!)) Console.WriteLine($"TRAUMNAME\t{l.GetProperty("name").GetString()}");
                    }
                }
                else if (fall == "heimat")
                {
                    var w = Weltprobe.Neu(1000, 1);
                    foreach (var g in w.Bestand.Alle.GroupBy(x => x.Kletterer.Heimat)) Console.WriteLine($"HEIM\t{g.Key}\t{g.Count()}\t{g.First().Name}");
                }
                else if (fall == "horten")
                {
                    Ohne(k); int w = Einer(k, false); k.Geld.Bekomme(w, 3000000, Einnahme.Sonstiges); for (int i = 0; i < 10; i++) k.Bestand[w].Kletterer.Koennen[i] = 9; foreach (var alt in k.Fahrten.Von(w).ToArray()) k.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt);
                    var zwei = new List<Fahrt>(); foreach (var tag in new[] { new DateOnly(1964, 3, 1), new DateOnly(1964, 9, 25) }) { Fahrt? t = null; k.Verteiler.Schritt(() => t = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", w, new[] { w }, tag, 60)).Fahrt); Ohne(k); if (t is null) Console.WriteLine($"    {tag:d}: nicht geplant"); else zwei.Add(t); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(t!.Nr)); Ohne(k); }
                    for (int i = 0; i < 45; i++) { k.Weiter(1); Ohne(k); }
                    int w2 = Einer(k, false, w); k.Geld.Bekomme(w2, 3000000, Einnahme.Sonstiges); foreach (var alt in k.Fahrten.Von(w2).ToArray()) k.Fahrten.Heraus(alt, w2, Ausfallgrund.Abgesagt);
                    { Fahrt? t = null; k.Verteiler.Schritt(() => t = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", w2, new[] { w2 }, new DateOnly(1964, 9, 25), 60)).Fahrt); Ohne(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(t!.Nr)); for (int i = 0; i < 45; i++) { k.Weiter(1); Ohne(k); } Console.WriteLine($"    Zum Vergleich ein anderer Leiter, gleicher Herbsttermin: Erlaubnis da = {k.Expeditionen.DarfLos(t!.Nr)}"); }
                    foreach (var t in zwei) Console.WriteLine($"    Everest ab {t.Abreise:dd.MM.yyyy}, derselbe Leiter: Erlaubnis da = {k.Expeditionen.DarfLos(t.Nr)}, Stand {t.Stand}");
                }
                else if (fall == "herz")
                {
                    int du = k.Spieler; Ohne(k);
                    var ueber = new List<string>(); RedMarke.Zeig = (weg, r) => ueber.Add($"[{weg}] {Satz(de, r)}");
                    int post = k.Ruhm.Post.Count(); Innen.Tue(k, k.Leute, "HerzOderSchlaganfall", du, MountainMaster.Kern.Zustandsart.Herzinfarkt);
                    Console.WriteLine($"    krank bis {k.Leute.KrankBis(du)}, Sätze an den Spieler: {ueber.Count}, neue Briefe {k.Ruhm.Post.Count() - post}, offene Fragen: {k.Fragen.Offen.Count}");
                    foreach (var x in ueber) Console.WriteLine("      " + x);
                    RedMarke.Zeig = null;
                }
                else Console.WriteLine("    unbekannt");
            }
            catch (Exception e) { Console.WriteLine("    FEHLER " + string.Join("\n", e.ToString().Split('\n').Take(8))); }
            RedMarke.Zeig = null;
        }
    }
}
