using System.Linq;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.WmFunde;

/// <summary>Was auf den Seiten steht, während einer Fahrt, nach dem Aufhören und nach dem Tod (AUFTRAG_WM_FUNDE, Teil 1).</summary>
public static class AblaufSeitenTests
{
    private static string Seite(GanzeTour t, string seite) { t.Zeig(seite); return t.Werte.ToJsonString(); }

    /// <summary>O F4, S F28: Mitten in der Fahrt steht auf der Startseite die Fahrt, mit einem Knopf dorthin. S F25: Auf dem Heimweg ist niemand mehr am Berg.</summary>
    [Pruefung]
    public static void Unterwegs_steht_die_laufende_Fahrt_da()
    {
        using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "tour")); var k = t.Kern.Karrierewelt!; string s = Seite(t, Karriereseitennamen.Zuhause); Ist.Wahr(!s.Contains("haven't planned anything") && !s.Contains("Nothing to do"), "nicht: nichts geplant"); Ist.Wahr(AblaufTests.Knopf(t, "zur_reise") is not null, "ein Knopf zur Fahrt"); AblaufTests.Druecke(t, "zur_reise"); Ist.Gleich(Karriereseitennamen.Reise, t.Seite, "dorthin");
        Ist.Wahr(!Seite(t, Karriereseitennamen.Genehmigung).Contains("haven't planned anything"), "auch bei den Genehmigungen"); var f = k.SpielerAmBerg!; t.Kern.KarriereVomBerg(Bergergebnis.Umgekehrt); Ist.Gleich(Fahrtstand.Rueckreise, f.Stand, "auf dem Heimweg"); Ist.Wahr(!Seite(t, Karriereseitennamen.Zuhause).Contains("Pack your things, and you can go"), "nicht mehr am Berg");
    }

    /// <summary>O F23: Was einem Freund passiert ist, steht da, und der Satz führt zu ihm.</summary>
    [Pruefung]
    public static void Der_Satz_zum_Unglueck_sagt_was_war()
    {
        using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "heim")); var k = t.Kern.Karrierewelt!; var fr = k.Bestand.Lebende.Select(p => p.Nummer).Where(w => w != k.Spieler && k.Beziehungen.Kennt(k.Spieler, w)).Take(2).ToArray(); k.Verteiler.Schritt(() => { k.Leute.Verletze(fr[0], k.Heute.AddDays(40), 3); k.Leute.Stirbt(fr[1], Todesart.Unfall); });
        string a = t.Kern.Texte.Hole(k.Haltsatz(Anhaltegrund.UnfallBeiFreunden, fr[0])), b = t.Kern.Texte.Hole(k.Haltsatz(Anhaltegrund.UnfallBeiFreunden, fr[1])); System.Console.WriteLine($"  {a} / {b}"); Ist.Wahr(a.Contains("hurt") && b.Contains("dead"), "verletzt und gestorben");
    }

    /// <summary>S F17: Der Todestag ist der Tag, an dem es war, nicht der, an dem die anderen heimkommen.</summary>
    [Pruefung]
    public static void Der_Todestag_ist_der_Tag_am_Berg()
    {
        using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "heim")); var k = t.Kern.Karrierewelt!; var fr = k.Bestand.Lebende.Select(p => p.Nummer).Where(w => w != k.Spieler && k.Beziehungen.Kennt(k.Spieler, w)).Take(2).ToArray(); var tag = k.Heute.AddDays(-10);
        k.Verteiler.Schritt(() => { k.Leute.Stirbt(fr[0], Todesart.AmBerg, Karrierestart.Eiger, Kern.Todesursache.Sturz, tag); k.Leute.Stirbt(fr[1], Todesart.AmBerg, Karrierestart.Eiger, Kern.Todesursache.Sturz, k.Heute.AddDays(3)); }); Ist.Gleich(tag, k.Bestand[fr[0]].Todestag!.Value, "zehn Tage her"); Ist.Gleich(k.Heute, k.Bestand[fr[1]].Todestag!.Value, "nie in der Zukunft");
    }

    /// <summary>O F25 und O F33: Nach dem Aufhören gibt es nur noch etwas anzusehen, nach dem Tod steht auf jeder Seite das Ende.</summary>
    [Pruefung]
    public static void Nach_dem_Ende_aendert_kein_Knopf_mehr_etwas()
    {
        string[] seiten = typeof(Karriereseitennamen).GetFields().Where(x => x.IsLiteral).Select(x => (string)x.GetValue(null)!).Where(s => s is not (Karriereseitennamen.Frage or Karriereseitennamen.Ende or Karriereseitennamen.Leute or Karriereseitennamen.Alle)).ToArray();
        using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "heim")); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; HoertAuf(k, ich); Ist.Gleich(Karrierestand.Rente, k.Ruhm.Stand(ich), "aufgehört"); int knoepfe = 0;
        foreach (string s in seiten)
        {
            t.Zeig(s); if (t.Werte["bloecke"] is not JsonArray b) continue; var ids = b.SelectMany(x => x!["knoepfe"]!.AsArray().Concat(x["zeilen"]!.AsArray().SelectMany(z => z!["knoepfe"]!.AsArray()))).Select(x => x!["id"]!.GetValue<string>()).ToArray(); Ist.Wahr(b.SelectMany(x => x!["zeilen"]!.AsArray()).All(z => !z!["pfeile"]!.GetValue<bool>()), s + ": keine Pfeile");
            foreach (string id in ids) { t.Zeig(s); long vorher = k.Verteiler.Schritte; if (t.Werte["bloecke"] is not JsonArray || AblaufTests.Knopf(t, id) is null) continue; t.Klick("knopf", ("id", id)); knoepfe++; Ist.Gleich(vorher, k.Verteiler.Schritte, $"{s}/{id} ändert nichts"); }
        }
        System.Console.WriteLine($"  {knoepfe} Knöpfe gedrückt"); k.Verteiler.Schritt(() => k.Leute.Stirbt(ich, Todesart.Alter)); foreach (string s in new[] { Karriereseitennamen.Vorhaben, Karriereseitennamen.Zuhause, Karriereseitennamen.Arbeit }) Ist.Wahr(Seite(t, s).Contains("The end"), s + ": das Ende steht da");
    }
    private static void HoertAuf(Karrierewelt k, int ich) => k.Verteiler.Schritt(() => k.Ruhm.HoereAuf());

    /// <summary>S F15 und O F37: Verletzt darf man los. Beim Planen, auf der Fahrt und am Berg steht, bis wann, und am Tag vorher fragt das Spiel. Wer daheim bleibt, liest es.</summary>
    [Pruefung]
    public static void Verletzt_fragt_das_Spiel_vor_der_Abfahrt()
    {
        foreach (bool los in new[] { true, false })
        {
            using var t = new GanzeTour(1, k => Karrierestart.Bringe(k, "heim")); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; var f = Karrierestart.Plane(k, ich, Karrierestart.Matterhorn, Fahrtart.Tour, ich); int nr = f.Nr; while (k.Heute < f.Abreise.AddDays(-20)) { k.Weiter(1); Karrierestart.Antworte(k); }
            k.Verteiler.Melde(new AmBergVerletzt(ich, Kern.Zustandsart.Knie, Kern.Stufe.Mittel, 60)); k.Leute.Verletze(ich, f.Abreise.AddDays(30), 2); t.Zeig(Karriereseitennamen.Vorhaben); AblaufTests.Druecke(t, "fahrt" + nr); Ist.Wahr(t.Werte.ToJsonString().Contains("Not fit until"), "auf der Fahrt steht es");
            Karrierefrage? q = null; while (k.Heute < f.Abreise && (q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "leute/verletzt_los")) is null) { k.Weiter(1); foreach (var x in k.Fragen.Offen.Where(x => x.Art != "leute/verletzt_los").ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
            Ist.Wahr(q is not null, "das Spiel fragt"); Ist.Gleich(f.Abreise.AddDays(-1), k.Heute, "am Tag vorher"); k.Fragen.Beantworte(q!.Nr, los ? 0 : 1); for (int i = 0; i < 8 && k.SpielerAmBerg is null && k.SpielerLebt; i++) { k.Weiter(1); Karrierestart.Antworte(k); } Ist.Gleich(los, k.SpielerAmBerg is not null, "los oder nicht"); if (los) Ist.Wahr(Seite(t, Karriereseitennamen.Reise).Contains("Not fit until"), "auch am Berg");
        }
    }
}
