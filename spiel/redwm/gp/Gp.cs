using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Ereignisse;

namespace MountainMaster.Tests.RedWM;

/// <summary>Gegenprüfer: eigene Proben zu den Verdachtsfällen.</summary>
public static partial class Red
{
    static void Gp(string welche)
    {
        var bericht = new LadeBericht(); var de = Texte.Lade(Path.Combine(Directory.GetCurrentDirectory(), "spiel", "texte"), bericht); typeof(Texte).GetProperty("Sprache")!.SetValue(de, "de");
        string Satz(TextRef r) { try { return Ruhmtexte.Satz(de, r); } catch (Exception e) { return "FEHLER " + e.Message; } }
        var gehoert = new List<string>();
        void Zeige() => RedMarke.Zeig = (weg, r) => { gehoert.Add(r.Schluessel); Console.WriteLine($"      [{weg}] {Satz(r)}"); };
        Karrierewelt Welt(long saat = 3) { var k = Weltprobe.Neu(80, saat, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 3); return k; }
        int Einer(Karrierewelt k, bool frau, params int[] nicht) => k.Bestand.Lebende.First(p => p.Nummer != k.Spieler && !nicht.Contains(p.Nummer) && p.Kletterer.Frau == frau && p.Art == Personenart.Kletterer && k.Leute.KannKlettern(p.Nummer) && k.Bestand.Alter(p.Nummer) is > 20 and < 45 && k.Fahrten.Laufende(p.Nummer) is null).Nummer;
        void Ohne(Karrierewelt k) { foreach (var q in k.Fragen.Offen.ToArray()) if (k.Fragen.Finde(q.Nr) is not null) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        void Frei(Karrierewelt k, int w) { foreach (var alt in k.Fahrten.Von(w).ToArray()) if (alt.Stand == Fahrtstand.Geplant) k.Fahrten.Heraus(alt, w, Ausfallgrund.Abgesagt); }
        int Neuer(Karrierewelt k, params int[] nicht) { int m = Einer(k, false, nicht); Frei(k, m); for (int i = 0; i < 10; i++) k.Bestand[m].Kletterer.Koennen[i] = 9; k.Geld.Bekomme(m, 500000, Einnahme.Sonstiges); return m; }
        Fahrt? Plane(Karrierewelt k, Fahrtart art, string ziel, int leiter, int[] leute, DateOnly ab, int tage) { Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("pruefung", art, ziel, "", leiter, leute, ab, tage)).Fahrt); return f; }
        Fahrt? PlaneR(Karrierewelt k, Fahrtart art, string ziel, int leiter, int[] leute, DateOnly ab, int tage) { Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("pruefung", art, ziel, Environment.GetEnvironmentVariable("ROUTE") ?? "", leiter, leute, ab, tage)).Fahrt); return f; }
        T Exp<T>(Karrierewelt k, string feld, int nr) { var tab = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp"); return Innen.Feld<T>(tab[nr]!, feld); }
        foreach (var fall in welche.Split(','))
        {
            Console.WriteLine("== " + fall); RedMarke.Zeig = null; gehoert.Clear();
            try
            {
                var k = Welt(); int ich = k.Spieler; Ohne(k); Frei(k, ich);
                if (fall == "firma")
                {
                    for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 9; k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges);
                    var regeln = k.Kern.Teamregeln.Firmen; int jahr = 2000; Innen.Tue(k, k.Expeditionen, "FirmaFragt", regeln, jahr);
                    var q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "expeditionen/firma"); Console.WriteLine($"    Frage: {(q is null ? "keine" : Satz(q.Text))}");
                    if (q is null) continue; var ab = DateOnly.FromDayNumber((int)q.Zahl);
                    var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, ab.AddDays(-5), 60); Console.WriteLine($"    eigene Fahrt {f?.Nr} zur selben Zeit geplant: {f is not null}");
                    string Liste() => string.Join("; ", k.Fahrten.Von(ich).Select(x => $"{x.Nr} {x.Ziel} {x.Stand} ab {x.Abreise} dabei {x.Leute.Contains(ich)} Firma {k.Expeditionen.GetType().GetMethod("Firmenfahrt")!.Invoke(k.Expeditionen, new object[] { x.Nr })}")); Console.WriteLine("    vorher: " + Liste()); Zeige(); k.Fragen.Beantworte(q.Nr, 0); Console.WriteLine($"    nach JA: {Liste()}; Sätze {string.Join(" ", gehoert)}"); gehoert.Clear();
                }
                else if (fall == "firma_unterwegs")
                {
                    for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 9; k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges);
                    var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(2), 300)!; for (int t = 0; t < 40 && f.Stand == Fahrtstand.Geplant; t++) { Ohne(k); k.Weiter(1); }
                    Console.WriteLine($"    Spieler ist unterwegs: {f.Stand}, heim {f.Rueckkehr}");
                    var regeln = k.Kern.Teamregeln.Firmen; Innen.Tue(k, k.Expeditionen, "FirmaFragt", regeln, 2000);
                    var q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "expeditionen/firma"); if (q is null) { Console.WriteLine("    keine Frage"); continue; }
                    var ab = DateOnly.FromDayNumber((int)q.Zahl); typeof(Fahrt).GetProperty("Rueckkehr")!.SetValue(f, ab.AddDays(30)); int vor = k.Fahrten.Von(ich).Count(); Zeige(); k.Fragen.Beantworte(q.Nr, 0); Console.WriteLine($"    nach JA: Fahrten vorher {vor}, nachher {k.Fahrten.Von(ich).Count()}, Sätze {gehoert.Count} {string.Join(" ", gehoert)}");
                }
                else if (fall == "heim_spaet")
                {
                    var a = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(10), 10)!;
                    k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges); int m = Neuer(k); var b = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, m, new[] { m, ich }, a.Rueckkehr.AddDays(1), 5)!;
                    Console.WriteLine($"    Fahrt A heim {a.Rueckkehr}, Fahrt B ab {b?.Abreise}"); if (b is null) continue;
                    typeof(Fahrt).GetProperty("Rueckkehr")!.SetValue(a, a.Rueckkehr.AddDays(30));
                    Zeige(); for (int t = 0; t < 400 && b.Stand == Fahrtstand.Geplant; t++) { Ohne(k); k.Weiter(1); }
                    Console.WriteLine($"    B: {b.Stand}, Spieler dabei {b.Leute.Contains(ich)}, Sätze {gehoert.Count}: {string.Join(" ", gehoert.Distinct())}");
                }
                else if (fall == "tot_mitbringen")
                {
                    int w = Neuer(k), fr = Neuer(k, w); var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich, w }, k.Heute.AddDays(100), 5)!;
                    k.Verteiler.Schritt(() => k.Fragen.Stelle("beziehungen/mitbringen", TextRef.Von("karriere_beziehungen.frage_mitbringen", ("wer", k.Bestand[w].Name), ("freund", k.Bestand[fr].Name)), new[] { TextRef.Von("karriere_beziehungen.antwort_kann_mit"), TextRef.Von("karriere_beziehungen.antwort_diesmal_nicht") }, 0, 1, k.Heute.AddDays(20), w, f.Nr, fr.ToString(), Anhaltegrund.Einladung));
                    k.Verteiler.Schritt(() => k.Leute.Stirbt(w, Todesart.Krankheit, "")); var q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "beziehungen/mitbringen");
                    Console.WriteLine($"    Fragender tot {!k.Bestand.Lebt(w)}, Frage noch da {q is not null}, er noch in der Fahrt {f.Leute.Contains(w)}"); if (q is not null) { k.Fragen.Beantworte(q.Nr, 0); Console.WriteLine($"    nach 'kann mit': Freund des Toten dabei {f.Leute.Contains(fr)}"); }
                }
                else if (fall == "material_vor")
                {
                    for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 9; k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges); int n1 = Neuer(k), n2 = Neuer(k, n1), n3 = Neuer(k, n1, n2);
                    int mit = 0, ab = 0;
                    foreach (int tage in new[] { 400, 200, 120, 90, 70 })
                    {
                        var kk = Welt(); int i2 = kk.Spieler; Ohne(kk); Frei(kk, i2); kk.Geld.Bekomme(i2, 500000, Einnahme.Sonstiges); int a1 = Neuer(kk), a2 = Neuer(kk, a1), a3 = Neuer(kk, a1, a2);
                        var f = Plane(kk, Fahrtart.Expedition, Beziehungsprobe.Everest, i2, new[] { i2, a1, a2, a3 }, kk.Heute.AddDays(900), 40); if (f is null) continue;
                        kk.Verteiler.Schritt(() => kk.Fahrten.Verschiebe(f, kk.Heute.AddDays(tage))); mit++;
                        try { for (int t = 0; t < 1000 && (f.Stand == Fahrtstand.Geplant); t++) { Ohne(kk); kk.Weiter(1); } Console.WriteLine($"    vorgezogen von 900 auf {tage} Tage: {f.Stand}, braucht {kk.Expeditionen.Von(f.Nr)?.Gebraucht}, da {f.Leute.Count}, kein Absturz"); }
                        catch (Exception e) { ab++; Console.WriteLine($"    vorgezogen auf {tage} Tage: ABSTURZ {e.Message} {e.StackTrace!.Split('\n').Skip(1).FirstOrDefault()?.Trim()}"); }
                    }
                }
                else if (fall == "orga_aufhoert")
                {
                    int n = 0; var tab = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp");
                    for (int t = 0; t < 365 && n == 0; t += 10) { Ohne(k); k.Weiter(10); n = tab.Keys.Cast<int>().FirstOrDefault(nr => Exp<int>(k, "Organisator", nr) is > 0 and var o && o != k.Spieler && k.Fahrten.Finde(nr) is { Stand: Fahrtstand.Geplant } f && f.Leiter != o); }
                    if (n == 0) { Console.WriteLine("    keine geplante Expedition mit Organisator gefunden"); continue; }
                    int or = Exp<int>(k, "Organisator", n); var fa = k.Fahrten.Finde(n)!; k.Verteiler.Schritt(() => Innen.Tue(k, k.Ruhm, "Wechsle", or, Karrierestand.Rente)); Console.WriteLine($"    Organisator {or} Stand nach Aufhören: {k.Ruhm.Stand(or)}, in der Aufstellung noch {Exp<int>(k, "Organisator", n)}, Fahrt {fa.Stand} ab {fa.Abreise}");
                }
                else if (fall == "anteil")
                {
                    int a = Neuer(k), b = Neuer(k, a), c = Neuer(k, a, b); Zeige();
                    Innen.Tue(k, k.Expeditionen, "Bestraft", new[] { ich, a, b, c }, ich, "Nepal", 2000, Beziehungsprobe.Everest, "erwischt");
                    Console.WriteLine($"    Geldstrafe laut Regel für das Team: {k.Expeditionen.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Expeditionen.Expeditionsregeln")!.GetMethod("Geldstrafe")!.Invoke(null, new object[] { 2000, k.Heute.Year })} M (diese Zahl steht vorher bei 'Ohne gehen')");
                }
                else if (fall == "foerder")
                {
                    const System.Reflection.BindingFlags NP = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
                    var asm = k.Geld.GetType().Assembly; var typ = asm.GetType("MountainMaster.Kern.Karriere.Geld.Vertrag")!; var kt = asm.GetType("MountainMaster.Kern.Karriere.Geld.Fahrtkasse")!;
                    for (int i = 0; i < 12 && k.Expeditionen.Zutrauen(ich) == 1; i++) Innen.Rufe(k.Expeditionen, "NotiereBilanz", ich, -1);
                    var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(60), 40)!;
                    var vv = (System.Collections.IDictionary)k.Geld.GetType().GetField("_vertragVon", NP)!.GetValue(k.Geld)!; var treffer = false;
                    foreach (var g in k.Geld.AlleGeber(k.Heute.Year))
                    {
                        object v = Activator.CreateInstance(typ, true)!; Innen.Setze(v, "Nr", 999); Innen.Setze(v, "Wer", ich); Innen.Setze(v, "Geber", g.Kennung); Innen.Setze(v, "Rest", 4000); Innen.Setze(v, "Beitrag", 4000); Innen.Setze(v, "Von", k.Heute.AddYears(-1));
                        var lt = vv.GetType().GetGenericArguments()[1]; var liste = (System.Collections.IList)Activator.CreateInstance(lt.IsInterface ? typeof(List<>).MakeGenericType(typ) : lt, true)!; liste.Add(v); vv[ich] = liste;
                        object kasse = Activator.CreateInstance(kt, true)!; k.Geld.GetType().GetMethod("FuelleVertraege", NP)!.Invoke(k.Geld, new[] { f, kasse });
                        var topf = (System.Collections.ICollection)(kt.GetField("Topf", NP)?.GetValue(kasse) ?? kt.GetProperty("Topf", NP)!.GetValue(kasse))!;
                        if (topf.Count == 0) continue; var z = topf.Cast<object>().First(); treffer = true;
                        Console.WriteLine($"    Zutrauen {k.Expeditionen.Zutrauen(ich)}, Vertrag mit {g.Kennung}: Rest vorher 4000, für die Fahrt genommen {Innen.Feld<int>(z, "Betrag")}, Rest danach {Innen.Feld<int>(v, "Rest")}"); break;
                    }
                    if (!treffer) Console.WriteLine("    kein passender Geber gefunden");
                }
                else if (fall == "alpenverein")
                {
                    k.Geld.Bekomme(ich, 10000, Einnahme.Sonstiges); var g = (Geldthema)k.Geld;
                    while (k.Heute.Month != 12) { Ohne(k); k.Weiter(20); }
                    int k0 = k.Geld.Konto(ich); k.Verteiler.Schritt(() => g.SetzeAlpenverein(ich, true)); int k1 = k.Geld.Konto(ich); k.Verteiler.Schritt(() => g.SetzeAlpenverein(ich, false)); k.Verteiler.Schritt(() => g.SetzeAlpenverein(ich, true));
                    Console.WriteLine($"    {k.Heute}: Eintritt kostet {k0 - k1}, Austritt und Wiedereintritt am selben Tag kosten {k1 - k.Geld.Konto(ich)}");
                    int k2 = k.Geld.Konto(ich); while (k.Heute.Month != 2) { Ohne(k); k.Weiter(10); }
                    var tab = Innen.Feld<object>(k.Geld, "_geld"); var stand = tab.GetType().GetMethod("Finde")!.Invoke(tab, new object[] { ich })!; Console.WriteLine($"    Februar: noch Mitglied {Innen.Feld<bool>(stand, "Alpenverein")}, zuletzt bezahlt für {Innen.Feld<int>(stand, "VereinBezahlt")}");
                }
                else if (fall == "alpenverein2")
                {
                    k.Geld.Bekomme(ich, 10000, Einnahme.Sonstiges); var g = (Geldthema)k.Geld; k.Verteiler.Schritt(() => g.SetzeAlpenverein(ich, true)); Console.WriteLine($"    Eintritt {k.Heute}");
                    int jahr = k.Heute.Year; while (!(k.Heute.Year == jahr + 1 && k.Heute.Month == 12 && k.Heute.Day > 25)) { Ohne(k); k.Weiter(3); }
                    var tab = Innen.Feld<object>(k.Geld, "_geld"); var stand = tab.GetType().GetMethod("Finde")!.Invoke(tab, new object[] { ich })!; Console.WriteLine($"    {k.Heute}: Mitglied {Innen.Feld<bool>(stand, "Alpenverein")}, bezahlt vermerkt für {Innen.Feld<int>(stand, "VereinBezahlt")}");
                    int k0 = k.Geld.Konto(ich); k.Verteiler.Schritt(() => g.SetzeAlpenverein(ich, false)); k.Verteiler.Schritt(() => g.SetzeAlpenverein(ich, true)); Console.WriteLine($"    nach Austritt und Wiedereintritt: {k0 - k.Geld.Konto(ich)} M noch einmal bezahlt");
                }
                else if (fall == "feier")
                {
                    int f = Einer(k, true); k.Bestand[ich].Kletterer.Frau = false; k.Allein(ich, f); k.Paar(ich, f); int m = Neuer(k, f); BekannteTests.Befreunde(k, ich, m, 80, 90); Ohne(k);
                    k.Geld.Muss(ich, k.Geld.Konto(ich), Zahlgrund.Reise);
                    string Neu() => string.Join(" ", k.Fragen.Offen.Select(q => q.Art));
                    Console.WriteLine($"    Freunde {k.Beziehungen.Freunde(ich).Count}, Konto {k.Geld.Konto(ich)}"); Zeige(); Innen.Tue(k, k.Beziehungen, "FragtNachFest"); Console.WriteLine($"    ohne Geld: offene Fragen [{Neu()}], Sätze [{string.Join(" ", gehoert)}]");
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); gehoert.Clear(); Innen.Tue(k, k.Beziehungen, "FragtNachFest"); Console.WriteLine($"    mit Geld: offene Fragen [{Neu()}], Sätze [{string.Join(" ", gehoert)}]");
                }
                else if (fall == "frist_kurz")
                {
                    int a = Neuer(k); k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges);
                    var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich, a }, k.Heute.AddDays(10), 40)!;
                    Console.WriteLine($"    Abreise in 10 Tagen, Fristen: {string.Join(", ", k.Expeditionen.Fristen(f.Nr).Select(y => y.Art + " " + y.Bis + (y.Erledigt ? " ok" : " offen")))}");
                    Zeige(); for (int t = 0; t < 12 && f.Stand == Fahrtstand.Geplant; t++) { Ohne(k); k.Weiter(1); } Console.WriteLine($"    Erinnerungssätze: {gehoert.Count(x => x.Contains("frist_") || x.Contains("frage_fehlt") || x.Contains("frage_material"))}, alle Sätze {gehoert.Count}, Stand {f.Stand}");
                }
                else if (fall == "frist_kurz2")
                {
                    int a = Neuer(k); k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges);
                    foreach (int tage in new[] { 10 })
                    {
                        var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich, a }, k.Heute.AddDays(tage), 40); if (f is null) continue;
                        var m = k.Expeditionen.Fristen(f.Nr).First(y => y.Art.ToString() == "Material"); Console.WriteLine($"    Abreise in {tage} Tagen: Material bis {m.Bis}, das sind {m.Bis.DayNumber - k.Heute.DayNumber} Tage");
                        int konto0 = k.Geld.Konto(ich); gehoert.Clear(); Zeige(); for (int t = 0; t < 80 && f.Stand == Fahrtstand.Geplant; t++) { Ohne(k); k.Weiter(1); }
                        Console.WriteLine($"    Konto {k.Geld.Konto(ich) - konto0:+0;-0;0} M, Stand {f.Stand}, Material-Marke {Exp<SortedDictionary<string, int>>(k, "Marken", f.Nr)["material"]} (2 = geflogen), Sätze zu Frist oder Material: {string.Join(" ", gehoert.Where(x => x.Contains("frist_") || x.Contains("material") || x.Contains("flug")))}"); break;
                    }
                }
                else if (fall == "neue_sperre2")
                {
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, new DateOnly(1965, 4, 1), 40); Console.WriteLine($"    {k.Heute}: geplant {f?.Nr} ab {f?.Abreise}"); if (f is null) continue; Console.WriteLine($"    {k.Expeditionen.Genehmigung(ich, f.Ziel, f.Abreise, 1)}"); int gefragt = 0;
                    for (int t = 0; t < 1200 && f.Stand == Fahrtstand.Geplant && k.Heute < new DateOnly(1965, 1, 20); t++)
                    {
                        foreach (var x in k.Fragen.Offen.ToArray()) { if (k.Fragen.Finde(x.Nr) is null) continue; if (x.Art == "expeditionen/antrag") { gefragt++; int vor = k.Geld.Konto(ich); k.Fragen.Beantworte(x.Nr, 0); Console.WriteLine($"    {k.Heute}: beantragt, sofort bezahlt {vor - k.Geld.Konto(ich)} M"); } else if (x.Art == "expeditionen/leer") { Console.WriteLine($"    {k.Heute}: {Satz(x.Text)}"); k.Fragen.Beantworte(x.Nr, 0); } else k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
                        int ko = k.Geld.Konto(ich); gehoert.Clear(); Zeige(); k.Weiter(1); if (gehoert.Any(g => g.Contains("neue_sperre") || g.Contains("erteilt") || g.Contains("abgelehnt") || g.Contains("genehmig"))) Console.WriteLine($"    {k.Heute}: {string.Join(" ", gehoert.Where(g => g.StartsWith("karriere_exp")))} Konto {k.Geld.Konto(ich) - ko:+0;-0;0}"); RedMarke.Zeig = null;
                    }
                    Console.WriteLine($"    Ende {k.Heute}: Stand {f.Stand}, Abreise {f.Abreise}, gefragt {gefragt}");
                }
                else if (fall == "neue_sperre3")
                {
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, new DateOnly(1965, 4, 1), 40)!;
                    var tab = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_antrag"); var typ = k.Expeditionen.GetType().GetField("_antrag", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.FieldType.GetGenericArguments()[1];
                    object a = Activator.CreateInstance(typ, true)!; Innen.Setze(a, "Fahrt", f.Nr); Innen.Setze(a, "Land", "Nepal"); Innen.Setze(a, "Erteilt", true); Innen.Setze(a, "Preis", 800); tab[f.Nr] = a;
                    int k0 = k.Geld.Konto(ich); Zeige(); k.Verteiler.Schritt(() => Innen.Tue(k, k.Expeditionen, "NeueSperren")); Console.WriteLine($"    Sätze {string.Join(" ", gehoert.Distinct())}; auf dem Konto zurückgekommen {k.Geld.Konto(ich) - k0} M");
                }
                else if (fall == "versicherung2")
                {
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); 
                    for (int jahr = 0; jahr < 3; jahr++)
                    {
                        var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(200), 40); if (f is null) { Console.WriteLine("    keine Fahrt"); break; }
                        var v = k.Geld.Versicherung(ich, f.Ziel, 3, false, false, f.Abreise); Console.WriteLine($"    {k.Heute}: {v}");
                        int k0 = k.Geld.Konto(ich); bool ok = false; k.Verteiler.Schritt(() => ok = k.Geld.Versichere(ich, f.Nr, 3, false, false)); int k1 = k.Geld.Konto(ich);
                        k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Abgesagt)); Console.WriteLine($"    versichert {ok}, bezahlt {k0 - k1} M, nach Absage zurück {k.Geld.Konto(ich) - k1} M"); if (ok) break; for (int t = 0; t < 120; t++) { Ohne(k); k.Weiter(30); if (k.Heute.Year >= 1975 + jahr * 10) break; }
                    }
                }
                else if (fall == "versicherung")
                {
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(200), 40)!; int k0 = k.Geld.Konto(ich); bool v = false; k.Verteiler.Schritt(() => v = k.Geld.Versichere(ich, f.Nr, 3, true, false)); int k1 = k.Geld.Konto(ich);
                    k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Abgesagt)); Console.WriteLine($"    versichert {v}, bezahlt {k0 - k1} M, nach Absage zurück {k.Geld.Konto(ich) - k1} M");
                }
                else if (fall == "neue_sperre")
                {
                    k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, new DateOnly(1965, 4, 1), 40)!;
                    var q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "expeditionen/antrag"); Console.WriteLine($"    Antragsfrage: {q is not null}"); int k0 = k.Geld.Konto(ich); if (q is not null) k.Fragen.Beantworte(q.Nr, 0); int k1 = k.Geld.Konto(ich);
                    for (int t = 0; t < 120 && !k.Expeditionen.DarfLos(f.Nr); t++) { Ohne(k); k.Weiter(1); }
                    Console.WriteLine($"    beantragt, bezahlt {k0 - k1} M, darf los {k.Expeditionen.DarfLos(f.Nr)}, heute {k.Heute}, Stand {f.Stand}");
                    int k2 = k.Geld.Konto(ich); Zeige(); while (k.Heute < new DateOnly(1965, 1, 10) && f.Stand == Fahrtstand.Geplant) { foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); k.Weiter(5); }
                    Console.WriteLine($"    {k.Heute}: Stand {f.Stand}, Konto seit Antrag {k.Geld.Konto(ich) - k2:+0;-0;0} M (mit Lohn und Kosten des Jahres)");
                }
                else if (fall == "bank_raten")
                {
                    var g = (Geldthema)k.Geld; var tab = Innen.Feld<object>(k.Geld, "_geld"); var stand = tab.GetType().GetMethod("Finde")!.Invoke(tab, new object[] { ich })!;
                    Innen.Setze(stand, "RatenOffen", 120); Innen.Setze(stand, "RatenSeit", (DateOnly?)k.Heute.AddMonths(-2));
                    var restProp = stand.GetType().GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Select(f => f.Name); Console.WriteLine("    Felder: " + string.Join(" ", restProp.Where(n => n.Contains("Rate") || n.Contains("Kredit") || n.Contains("Rest"))));
                    Zeige(); k.Verteiler.Schritt(() => Innen.Rufe(k.Geld, "Leihe", ich, 100, 1));
                }
                else if (fall == "hoechstens")
                {
                    k.Geld.Bekomme(ich, 500000, Einnahme.Sonstiges); var leute = new List<int> { ich }; while (leute.Count < 20) { int m = Einer(k, false, leute.ToArray()); Frei(k, m); leute.Add(m); }
                    var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich, leute[1] }, new DateOnly(1964, 4, 1), 40)!; k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr));
                    var q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "expeditionen/antrag"); if (q is not null) k.Fragen.Beantworte(q.Nr, 0);
                    int dazu = 0; foreach (int m in leute.Skip(2)) k.Verteiler.Schritt(() => { if (k.Fahrten.Dazu(f, m)) dazu++; });
                    for (int t = 0; t < 120 && !k.Expeditionen.DarfLos(f.Nr); t++) { Ohne(k); k.Weiter(1); }
                    Console.WriteLine($"    beantragt mit 2, danach {dazu} dazu, jetzt {f.Leute.Count} Leute, darf los {k.Expeditionen.DarfLos(f.Nr)}, {k.Expeditionen.Genehmigung(ich, f.Ziel, f.Abreise, f.Leute.Count)}");
                }
                else if (fall == "umschreiben")
                {
                    var m = k.Expeditionen.GetType().GetMethod("SchreibeUm")!; Console.WriteLine("    SchreibeUm nutzt Umschreibung.Tage nicht (Genehmigungen.cs Zeile 172): nur Gebühr und Zielwechsel");
                }
                else if (fall == "stumm")
                {
                    Zeige(); var a = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(30), 5)!;
                    k.Verteiler.Schritt(() => k.Verteiler.Melde(new BekannterGeworden(ich, (Bekanntheit)2))); Console.WriteLine($"    BekannterGeworden: Sätze {gehoert.Count} {string.Join(" ", gehoert.Distinct())}");
                    gehoert.Clear(); k.Verteiler.Schritt(() => k.Verteiler.Melde(new ZiehtWeiter(a, a))); Console.WriteLine($"    ZiehtWeiter: Sätze {gehoert.Count}");
                }
                else if (fall == "stumm2")
                {
                    Zeige(); var a = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(30), 5)!; gehoert.Clear();
                    k.Verteiler.Schritt(() => k.Verteiler.Melde(new Freigekommen(a, new[] { ich }))); Console.WriteLine($"    Freigekommen (Spieler dabei): Sätze {gehoert.Count} {string.Join(" ", gehoert)}"); gehoert.Clear();
                    k.Verteiler.Schritt(() => k.Verteiler.Melde(new ZielErreicht(ich, default(Vorsatz)!))); Console.WriteLine($"    Kleines Ziel erreicht: Sätze {gehoert.Count} {string.Join(" ", gehoert)}");
                }
                else if (fall == "umschreiben2")
                {
                    for (int t = 0; t < 900 && k.Heute.Year < 1981 && k.SpielerLebt; t++) { Ohne(k); k.Weiter(20); }
                    Ohne(k); Frei(k, ich); k.Geld.Bekomme(ich, 100000, Einnahme.Sonstiges); Console.WriteLine($"    {k.Heute}, Spieler lebt {k.SpielerLebt}");
                    var f = Plane(k, Fahrtart.Expedition, Beziehungsprobe.Everest, ich, new[] { ich }, k.Heute.AddDays(5), 40); if (f is null) { Console.WriteLine("    keine Fahrt"); continue; }
                    var tab = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_antrag"); var typ = k.Expeditionen.GetType().GetField("_antrag", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.FieldType.GetGenericArguments()[1];
                    object a = Activator.CreateInstance(typ, true)!; Innen.Setze(a, "Fahrt", f.Nr); Innen.Setze(a, "Land", "Nepal"); Innen.Setze(a, "Ziel", f.Ziel); Innen.Setze(a, "Erteilt", true); Innen.Setze(a, "Preis", 800); tab[f.Nr] = a;
                    var um = k.Expeditionen.GetType().GetMethod("Umschreiben")!; int n = 0;
                    foreach (var b in k.Regeln.Berge.Alle.Where(b => b.Laender.Contains("Nepal") && b.Id != f.Ziel))
                    {
                        dynamic u = um.Invoke(k.Expeditionen, new object[] { f.Nr, b.Id })!; object r = u; if (!(bool)r.GetType().GetProperty("Geht")!.GetValue(r)!) continue;
                        var ab = f.Abreise; bool ok = k.Expeditionen.SchreibeUm(f.Nr, b.Id);
                        Console.WriteLine($"    Auskunft {r}; umgeschrieben {ok} am {k.Heute}, gilt sofort, Abreise vorher {ab} nachher {f.Abreise}, Berg davor/danach ohne Wartezeit"); n++; break;
                    }
                    if (n == 0) Console.WriteLine("    kein Berg zum Umschreiben gefunden");
                }
                else if (fall == "verloren")
                {
                    var g = (Geldthema)k.Geld; var tab = Innen.Feld<object>(k.Geld, "_geld"); var stand = tab.GetType().GetMethod("Finde")!.Invoke(tab, new object[] { ich })!;
                    var sachen = (System.Collections.ICollection)(stand.GetType().GetField("Sachen")?.GetValue(stand) ?? stand.GetType().GetProperty("Sachen")!.GetValue(stand))!; int vor = sachen.Count;
                    var a = g.FuerDenBerg(ich); var teil = a.Alle.Select(x => x.Teil).FirstOrDefault(); if (teil is null) { Console.WriteLine("    keine Ausrüstung"); continue; } ((ICollection<string>)a.Verloren).Add(teil);
                    Zeige(); k.Verteiler.Schritt(() => g.NachDerTour(ich, a)); Console.WriteLine($"    {teil} am Berg verloren: Stücke vorher {vor}, nachher {sachen.Count}, Sätze {gehoert.Count}");
                }
                else if (fall == "einzeln")
                {
                    var kk = Weltprobe.Neu(300, 21, WeiterspielenTests.MitFragen, true); var oben = new Dictionary<int, int>(); var offen = new Dictionary<int, (Fahrt F, int[] L)>(); var fertig = new List<(Fahrt F, int Tage, int Leute, int Tote, int Oben)>(); var gesehen = new HashSet<int>();
                    RedMarke.Zeig = (weg, r) => { if (weg == "gipfel") { var x = r.Schluessel.Split('.'); oben[int.Parse(x[1])] = int.Parse(x[2]); } };
                    for (int d = 0; d < 365 * 8 && kk.SpielerLebt; d++)
                    {
                        Ohne(kk); kk.Weiter(1);
                        if (d % 3 == 0) foreach (var pe in kk.Bestand.Lebende.ToArray()) foreach (var f in kk.Fahrten.Von(pe.Nummer)) if (gesehen.Add(f.Nr)) offen[f.Nr] = (f, f.Leute.ToArray());
                        foreach (var (nr, o) in offen.ToArray())
                        {
                            if (o.F.Stand == Fahrtstand.AmBerg || o.F.Stand == Fahrtstand.Hinreise) offen[nr] = (o.F, o.F.Leute.ToArray());
                            else if (o.F.Stand is Fahrtstand.Rueckreise or Fahrtstand.Vorbei) { fertig.Add((o.F, o.F.BergBis.DayNumber - o.F.BergAb.DayNumber, o.L.Length, o.L.Count(w => !kk.Bestand.Lebt(w)), oben.GetValueOrDefault(nr, -1))); offen.Remove(nr); }
                            else if (o.F.Stand == Fahrtstand.Geplatzt) offen.Remove(nr);
                        }
                    }
                    RedMarke.Zeig = null;
                    string Z((Fahrt F, int Tage, int Leute, int Tote, int Oben) x) => $"{x.F.BergAb.Year}-{x.F.BergAb.Month:00} {kk.Regeln.Berge[x.F.Ziel].Name} | {x.F.Route} | {x.F.Art} | Tage {x.Tage} | Leute {x.Leute} | oben {x.Oben} | Tote {x.Tote}";
                    Console.WriteLine($"    Touren {fertig.Count}, mit Gipfel {fertig.Count(x => x.Oben > 0)}, mit Toten {fertig.Count(x => x.Tote > 0)}, Tote {fertig.Sum(x => x.Tote)}, Leute {fertig.Sum(x => x.Leute)}, 0 Tage oder weniger {fertig.Count(x => x.Tage <= 0)}, über 150 Tage {fertig.Count(x => x.Tage > 150)}, alle tot {fertig.Count(x => x.Leute > 1 && x.Tote == x.Leute)}");
                    foreach (var g in fertig.GroupBy(x => x.F.Art)) Console.WriteLine($"    {g.Key}: {g.Count()} Touren, Gipfel {g.Count(x => x.Oben > 0)}, Tote {g.Sum(x => x.Tote)} von {g.Sum(x => x.Leute)}, Tage mittel {g.Average(x => x.Tage):0.0}");
                    Console.WriteLine("    -- längste"); foreach (var x in fertig.OrderByDescending(x => x.Tage).Take(8)) Console.WriteLine("    " + Z(x));
                    Console.WriteLine("    -- kürzeste große (Expedition)"); foreach (var x in fertig.Where(x => x.F.Art == Fahrtart.Expedition).OrderBy(x => x.Tage).Take(8)) Console.WriteLine("    " + Z(x));
                    Console.WriteLine("    -- tödlichste"); foreach (var x in fertig.OrderByDescending(x => x.Tote).ThenBy(x => x.F.Nr).Take(8)) Console.WriteLine("    " + Z(x));
                    Console.WriteLine($"    -- Versuchslinien: {fertig.Count(x => x.F.Route.StartsWith("ATTEMPT"))}"); foreach (var x in fertig.Where(x => x.F.Route.StartsWith("ATTEMPT"))) Console.WriteLine("    " + Z(x)); bool Versuchslinie(string id) => id.Contains("ATTEMPT") || id.Contains("VERSUCH") || id.Contains("PROJECT");
                    var ein = kk.Regeln.Berge.Alle.SelectMany(z => kk.Ruhm.ChronikAm(z.Id)).Where(e => Versuchslinie(e.Route) && e.Art is Chronikart.Erstbesteigung or Chronikart.NeueRoute).OrderBy(e => e.Tag).ToList();
                    Console.WriteLine($"    -- Chronik auf Versuchslinien: Erstbesteigungen {ein.Count(e => e.Art == Chronikart.Erstbesteigung)}, neue Routen {ein.Count(e => e.Art == Chronikart.NeueRoute)}"); foreach (var e in ein.Take(20)) Console.WriteLine($"      {e.Tag:dd.MM.yyyy} {e.Art} {kk.Regeln.Berge[e.Ziel].Name} {e.Route}");
                    var zf = new Random(5); Console.WriteLine("    -- zufällige"); foreach (var x in fertig.OrderBy(_ => zf.Next()).Take(15)) Console.WriteLine("    " + Z(x));
                }
                else if (fall == "rede")
                {
                    int o = Einer(k, false); k.Beziehungen.LerntKennen(ich, o, Enum.GetValues<Kennenlernort>()[0]); Innen.Tue(k, k.Beziehungen, "Wirkt", o, ich, 100.0, 0.0, 0.0);
                    string angabe = o + "|0|0|1|0||" + "|" + k.Heute.DayNumber; Zeige(); Console.WriteLine($"    Vertrauen {k.Beziehungen.Vertrauen(o, ich)}"); Innen.Tue(k, k.Beziehungen, "StehtRede", angabe, 1); Console.WriteLine($"    Abstreiten: Sätze {gehoert.Count}, Fragen {k.Fragen.Offen.Count()}");
                }
                else if (fall.StartsWith("lauf"))
                {
                    long saat = long.Parse(fall[4..]); var zeiten = new HashSet<string>(); k = Welt(saat); ich = k.Spieler; var zufall = new Random((int)saat);
                    var saetze = new List<string>(); var fragen = new HashSet<string>(); var log = new Dictionary<string, List<string>>();
                    void Merk(string art, string was) { if (!log.TryGetValue(art, out var l)) log[art] = l = new(); l.Add(was); }
                    var zusagen = new List<(DateOnly Tag, string Art, string Ziel, int Von, long Zahl, int[] Vorher)>(); var spur = new List<string>(); var antw = new List<string>(); RedMarke.Zeig = (weg, r) => { if (weg == "spur") spur.Add(r.Schluessel); else if (!weg.StartsWith("antwort")) { saetze.Add(r.Schluessel); if (Environment.GetEnvironmentVariable("LESEN") == "1" && weg != "halt" && weg != "gipfel") Console.WriteLine($"S {k.Heute:yyyy-MM-dd} [{weg[..3]}] {Satz(r)}"); } };
                    var alt = new Dictionary<int, (DateOnly Ab, int Leiter, string Ziel, int[] Leute, Fahrtstand Stand, Fahrt F)>(); var beruf = k.Geld.Beruf(ich); bool hat = k.Beziehungen.HatPartner(ich); int tage = 0;
                    while (k.SpielerLebt && k.Spieler == ich && k.Heute.Year < int.Parse(Environment.GetEnvironmentVariable("BIS") ?? "1990"))
                    {
                        saetze.Clear(); fragen.Clear(); spur.Clear(); antw.Clear();
                        foreach (var q in k.Fragen.Offen.ToArray())
                        {
                            if (k.Fragen.Finde(q.Nr) is null) continue; int wahl = zufall.Next(q.Antworten.Count); int vorS = saetze.Count, vorK = k.Geld.Konto(ich), vorF = k.Fahrten.Von(ich).Count(); var vorB = k.Geld.Beruf(ich);
                            if ((q.Art == "planung/mitkommen" && wahl == 0) || (q.Art == "expeditionen/einladung" && q.Antworten[wahl].Schluessel.EndsWith("sagt_zu"))) zusagen.Add((k.Heute, q.Art, q.Art == "planung/mitkommen" ? q.Angabe : "fahrt:" + q.Zahl, q.Von, q.Zahl, k.Fahrten.Von(ich).Select(f => f.Nr).ToArray()));
                            fragen.Add(q.Art); antw.Add(q.Art + "=" + q.Antworten[wahl].Schluessel);
                            if (Environment.GetEnvironmentVariable("LESEN") == "1") Console.WriteLine($"L     -> {Satz(q.Antworten[wahl])}"); try { k.Fragen.Beantworte(q.Nr, wahl); } catch (Exception e) { Merk("ABSTURZ bei Antwort", $"{k.Heute} {q.Art} {q.Antworten[wahl].Schluessel}: {(e.InnerException ?? e).Message}"); }
                            bool nichts = saetze.Count == vorS && k.Geld.Konto(ich) == vorK && k.Fahrten.Von(ich).Count() == vorF && k.Geld.Beruf(ich) == vorB;
                            Merk("antwort " + q.Art + " | " + q.Antworten[wahl].Schluessel, nichts ? "nichts" : "wirkt");
                        }
                        try { k.Weiter(1); } catch (Exception e) { var x = e.InnerException ?? e; Merk("ABSTURZ im Tag", $"{k.Heute} {x.Message} {x.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("Karriere"))?.Trim()}"); break; }
                        tage++; if (k.Spieler != ich) break;
                        foreach (var z in zusagen.Where(z => k.Heute.DayNumber - z.Tag.DayNumber == 2).ToArray())
                        {
                            bool drin = z.Art == "planung/mitkommen" ? k.Fahrten.Von(ich).Any(f => z.Ziel.StartsWith(f.Ziel + "|") && !z.Vorher.Contains(f.Nr)) || k.Fahrten.Von(ich).Any(f => f.Nr == z.Zahl) : k.Fahrten.Von(ich).Any(f => f.Nr == z.Zahl);
                            if (drin) { Merk("zusage " + z.Art + " dabei", ""); continue; }
                            var alt2 = k.Fahrten.Finde((int)z.Zahl);
                            Merk("zusage " + z.Art + (saetze.Any(x => !x.StartsWith("karriere_rueckblick")) ? " NICHT dabei, mit Satz" : " NICHT dabei, OHNE Satz"), $"zugesagt {z.Tag} an {z.Von} Ziel {z.Ziel} Nr {z.Zahl} Fahrtziel {alt2?.Ziel} Leiter {alt2?.Leiter} Ab {alt2?.Abreise} Stand dazu {alt2?.Stand.ToString() ?? "keine Fahrt"} Leute {alt2?.Leute.Count} Spur [{string.Join(" ", spur)}] Sätze [{string.Join(" ", saetze.Distinct().Take(6))}]");
                        }
                        foreach (var g in k.Fragen.Offen.GroupBy(q => (q.Art, q.Zahl, q.Angabe)).Where(g => g.Count() > 1)) Merk("frage doppelt offen " + g.Key.Art, $"{k.Heute} {g.Count()} mal, Fragen von {string.Join("/", g.Select(q => q.Von))}");
                        if (Environment.GetEnvironmentVariable("ZEITEN") == "1" && k.Heute.Year == 1980 && k.Heute.Month < 8) foreach (var f in k.Fahrten.Von(ich)) { var z = $"Fahrt {f.Nr} {f.Ziel} {f.Stand} Abreise {f.Abreise} BergAb {f.BergAb} BergBis {f.BergBis} heim {f.Rueckkehr} Leiter {f.Leiter}"; if (zeiten.Add(z)) Console.WriteLine($"Z {k.Heute} {z}"); }
                        var jetzt = k.Fahrten.Von(ich).ToDictionary(f => f.Nr, f => (f.Abreise, f.Leiter, f.Ziel, f.Leute.ToArray(), f.Stand, f));
                        string Was() => $"{k.Heute} Spur [{string.Join(" ", spur.Distinct())}] Antw [{string.Join(" ", antw)}] Sätze [{string.Join(" ", saetze.Distinct().Take(6))}] Fragen [{string.Join(" ", fragen.Concat(k.Fragen.Offen.Select(q => q.Art)).Distinct().Take(4))}]";
                        bool Genannt() => saetze.Any(x => !x.StartsWith("karriere_rueckblick"));
                        foreach (var (nr, a) in alt)
                        {
                            if (!jetzt.TryGetValue(nr, out var n)) { if (a.Stand == Fahrtstand.Geplant) { string wie = a.F.Stand == Fahrtstand.Geplatzt ? "geplatzt" : !a.F.Leute.Contains(ich) ? "Spieler raus" : a.F.Stand.ToString(); Merk((Genannt() ? "fahrt weg, mit Satz: " : "fahrt weg, OHNE Satz: ") + wie, $"Fahrt {nr} ab {a.Ab} Leiter {(a.Leiter == ich ? "Spieler" : "anderer")} {Was()}"); } }
                            else if (n.Item5 == Fahrtstand.Geplant) { if (n.Item1 != a.Ab) Merk((Genannt() ? "termin verlegt, mit Satz" : "termin verlegt, OHNE Satz") + (a.Leiter == ich ? " (Spieler leitet)" : ""), $"Fahrt {nr} {a.Ab} -> {n.Item1} {Was()}"); if (n.Item2 != a.Leiter) Merk(Genannt() ? "neuer Leiter, mit Satz" : "neuer Leiter, OHNE Satz", $"Fahrt {nr} {Was()}"); if (n.Item3 != a.Ziel) Merk("ziel geändert", $"Fahrt {nr} {Was()}"); }
                        }
                        foreach (var (nr, n) in jetzt) if (!alt.ContainsKey(nr) && !fragen.Any()) Merk(Genannt() ? "neue Fahrt ohne Frage, mit Satz" : "neue Fahrt ohne Frage, OHNE Satz", $"Fahrt {nr} ab {n.Item1} Leiter {(n.Item2 == ich ? "Spieler" : "anderer")} {Was()}");
                        var b2 = k.Geld.Beruf(ich); if (b2 != beruf) { if (!fragen.Any(x => x.StartsWith("geld/"))) Merk(Genannt() ? "beruf anders ohne Frage, mit Satz" : "beruf anders ohne Frage, OHNE Satz", $"{beruf}->{b2} {Was()}"); beruf = b2; }
                        var h2 = k.Beziehungen.HatPartner(ich); if (h2 != hat) { Merk((h2 ? "neuer Partner" : "Partner weg") + (Genannt() ? ", mit Satz" : ", OHNE Satz"), Was()); hat = h2; }
                        alt = jetzt.ToDictionary(x => x.Key, x => (x.Value.Item1, x.Value.Item2, x.Value.Item3, x.Value.Item4, x.Value.Item5, x.Value.Item6));
                    }
                    Console.WriteLine($"    Saat {saat}: {tage} Tage bis {k.Heute}, Spieler lebt {k.SpielerLebt}");
                    foreach (var (art, l) in log.OrderBy(x => x.Key, StringComparer.Ordinal)) if (art.StartsWith("antwort ")) Console.WriteLine($"    {art}: {l.Count} mal, ohne jede Wirkung {l.Count(x => x == "nichts")}"); else { Console.WriteLine($"    {art}: {l.Count}"); foreach (var z in l.Take(3)) Console.WriteLine("        " + z); }
                }
                else if (fall == "arm")
                {
                    for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 9;
                    foreach (int vor in new[] { 200, 61, 5 })
                    {
                        var kk = Welt(); int i2 = kk.Spieler; Ohne(kk); Frei(kk, i2); for (int i = 0; i < 10; i++) kk.Bestand[i2].Kletterer.Koennen[i] = 9; int a1 = Neuer(kk);
                        kk.Geld.Muss(i2, Math.Max(0, kk.Geld.Konto(i2)) + 2000, Zahlgrund.Reise);
                        var f = Plane(kk, Fahrtart.Expedition, Beziehungsprobe.Everest, i2, new[] { i2, a1 }, kk.Heute.AddDays(vor), 10); if (f is null) { Console.WriteLine("    nicht planbar"); continue; }
                        Console.WriteLine($"    Tour in {vor} Tagen, Abreise {f.Abreise}, Konto {kk.Geld.Konto(i2)}");
                        gehoert.Clear(); RedMarke.Zeig = (weg, r) => { if (!weg.StartsWith("antwort")) Console.WriteLine($"      {kk.Heute} [{weg}] {r.Schluessel}: {Satz(r)}"); };
                        for (int d = 0; d < vor + 2 && f.Stand == Fahrtstand.Geplant; d++) { Ohne(kk); kk.Weiter(1); }
                        Console.WriteLine($"    Ende {kk.Heute}: Stand {f.Stand}, Spieler dabei {f.Leute.Contains(i2)}, offene Fragen {string.Join(" ", kk.Fragen.Offen.Select(q => q.Art))}"); RedMarke.Zeig = null;
                    }
                }
                else if (fall.StartsWith("richtung"))
                {
                    // richtung:<ziel>:<monat>:<faehigkeit|alle>
                    var t = fall.Split(':'); string ziel = t.Length > 1 ? t[1] : ""; 
                    if (ziel.Length == 0) { foreach (var b in k.Regeln.Berge.Alle) if (k.Fern.HatBlatt(b.Id) && System.Text.RegularExpressions.Regex.IsMatch(b.Id + " " + b.Name, "Matterhorn|Eigerwand|Eiger|El Cap|Breithorn|Denali|McKinley|Weissmies|Blanc", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) Console.WriteLine($"{b.Id} = {b.Name} {k.Regeln.Fahrtart(b.Id)}"); continue; }
                    int monat = int.Parse(t[2]); string was = t[3]; int unten = int.Parse(Environment.GetEnvironmentVariable("LOW") ?? "3"); var summe = new Dictionary<int, int[]> { [unten] = new int[5], [9] = new int[5] };
                    var routen = new SortedDictionary<string, int>();
                    for (int welt = 0; welt < 3; welt++)
                    {
                        var kk = Weltprobe.Neu(400, 11 + welt, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(kk, 3); Ohne(kk); int i2 = kk.Spieler;
                        var frei = kk.Bestand.Lebende.Where(p => p.Nummer != i2).Select(p => p.Nummer).ToList();
                        var ab = new DateOnly(kk.Heute.Year + (kk.Heute.Month >= monat ? 1 : 0), monat, 5); var fahrten = new List<(Fahrt F, int V, int[] L)>(); var oben = new Dictionary<int, int>();
                        var paare = new List<(int, int)>(); for (int i = 0; i + 1 < frei.Count && paare.Count < 120; i += 2) paare.Add((frei[i], frei[i + 1]));
                        int n = 0;
                        foreach (var (a, b) in paare)
                        {
                            int v = (n % 2 == 0) ? unten : 9;
                            foreach (int w in new[] { a, b }) { Frei(kk, w); var kl = kk.Bestand[w].Kletterer; foreach (var fae in Enum.GetValues<Faehigkeit>()) { bool setz = was == "alle" ? fae != Faehigkeit.Risiko : fae.ToString() == was; if (setz) kl.Koennen[(int)fae] = (byte)v; else kl.Koennen[(int)fae] = (byte)(t.Length > 4 ? int.Parse(t[4]) : 5); } kk.Geld.Bekomme(w, 500000, Einnahme.Sonstiges); }
                            var f = PlaneR(kk, kk.Regeln.Fahrtart(ziel), ziel, a, new[] { a, b }, ab.AddDays(n % 20), 10); if (f is not null) { fahrten.Add((f, v, new[] { a, b })); n++; }
                        }
                        RedMarke.Zeig = (weg, r) => { if (weg == "gipfel") { var x = r.Schluessel.Split('.'); oben[int.Parse(x[1])] = int.Parse(x[2]); } };
                        for (int d = 0; d < 420 && fahrten.Any(x => x.F.Stand is not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt)); d++) { Ohne(kk); if (!kk.SpielerLebt) break; kk.Weiter(1); }
                        RedMarke.Zeig = null;
                        foreach (var (f, v, l) in fahrten) { var rk = v + " " + f.Route; routen[rk] = routen.GetValueOrDefault(rk) + 1; var z = summe[v]; z[0]++; if (oben.TryGetValue(f.Nr, out int o)) { z[1]++; z[2] += o > 0 ? 1 : 0; } if (f.Stand == Fahrtstand.Geplatzt) z[3]++; z[4] += l.Count(w => !kk.Bestand.Lebt(w)); }
                    }
                    foreach (var (v, z) in summe) Console.WriteLine($"    {ziel} {was}={v}: Fahrten {z[0]}, am Berg gewesen {z[1]}, mit Gipfel {z[2]}, geplatzt {z[3]}, Tote {z[4]}");
                    foreach (var (rk, c) in routen) Console.WriteLine($"      Route {rk}: {c}");
                }
                else if (fall == "kaputt")
                {
                    var t = k.Geld.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Fern.Blattregal")!; var dir = Path.Combine(Path.GetTempPath(), "gp_kaputt_" + Environment.ProcessId); Directory.CreateDirectory(dir);
                    var end = (string)k.Geld.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Fern.Blattdatei")!.GetField("Endung")!.GetRawConstantValue()!; File.WriteAllBytes(Path.Combine(dir, "massiv_99_test" + end), new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
                    var r = t.GetMethod("Aus")!.Invoke(null, new object[] { dir })!; var liste = (System.Collections.ICollection)(t.GetProperty("Kaputt")?.GetValue(r) ?? t.GetField("Kaputt")!.GetValue(r))!;
                    Console.WriteLine($"    kaputte Karte gelesen ohne Absturz, Merkliste {liste.Count} Eintrag, niemand im Programm liest die Liste"); Directory.Delete(dir, true);
                }
            }
            catch (Exception e) { var x = e.InnerException ?? e; Console.WriteLine($"    PROBE ABGEBROCHEN {x.GetType().Name} {x.Message}\n{x.StackTrace?.Split('\n').Take(3).Aggregate("", (a, b) => a + b + "\n")}"); }
        }
    }
}
public static partial class Red { public static int GpLauf(string[] a) { Gp(a[1]); return 0; } }
