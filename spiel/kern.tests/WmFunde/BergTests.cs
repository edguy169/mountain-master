using System;
using System.Linq;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.WmFunde.AblaufTests;

namespace MountainMaster.Tests.WmFunde;

/// <summary>Was die Prüfer am Berg fanden (AUFTRAG_WM_FUNDE, Teil 1).</summary>
public static class AmBergFundeTests
{
    private static void Stirbt(GanzeTour t, int wer) => Karriere.Fix11.Innen.Setze(t.Kern.Koerper(wer), "<Ursache>k__BackingField", Todesursache.Sturz);

    /// <summary>S F43: Der Anmarsch endet in derselben Höhe, in der das Basislager steht. S F38: Die Wetterquelle ist die aus dem Plan.</summary>
    [Pruefung]
    public static void Basislager_und_Wetterquelle_stimmen_mit_dem_Plan()
    {
        double marsch = 0; using var t = new GanzeTour(4, k => Karrierestart.Bringe(k, "expedition")); t.Klick("seite", ("id", Kern.Seiten.Karriere.Karriereseitennamen.Reise)); Druecke(t, "zum_berg"); for (int i = 0; i < 300 && t.Seite == Kern.Seiten.Karriere.Karriereseitennamen.Reise; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } if (t.Kern.Marsch is { } m) marsch = m.Weg.Hoehe; Druecke(t, new[] { "wahl0", "da", "packen", "bis_da", "tag_gehen", "ein_tag" }.First(id => Knopf(t, id) is not null)); }
        t.Klick("los"); var x = t.Kern.Expedition!; Ist.Wahr(Math.Abs(marsch - x.Lager[0].Hoehe) < 1, $"eine Höhe, {marsch:0} und {x.Lager[0].Hoehe:0}"); foreach (var (q, wort) in new[] { (Wetterquelle.NurHimmel, "sky"), (Wetterquelle.Radio, "radio"), (Wetterquelle.EigenerDienst, "service") }) { x.Quelle = q; t.Zeig(Seitennamen.Expedition); Ist.Wahr(t.Werte["wetterquelle"]!.GetValue<string>().Contains(wort), $"{q}: {t.Werte["wetterquelle"]}"); }
    }

    /// <summary>Genehmigung abgelaufen: Am Tag danach ist Schluss, auch ohne eine Frage, und es steht dabei.</summary>
    [Pruefung]
    public static void Nach_dem_Ende_der_Genehmigung_geht_es_hinunter()
    {
        using var t = AmFuss(4, "expedition"); var x = t.Kern.Expedition!; for (int i = 0; i < 4 && Hier(t) == Seitennamen.Expedition; i++) t.Klick("vorspulen", ("wie", "tag")); Karriere.Fix11.Innen.Setze(x, "<GiltBis>k__BackingField", x.Heute.AddDays(3)); var bis = x.GiltBis!.Value; t.Zeig(Seitennamen.Expedition); Ist.Wahr(t.Werte["plan"]!.ToJsonString().Contains("Permit ends"), "der letzte Tag steht im Plan");
        var s = JsonNode.Parse(x.Speichern(m => new JsonObject()).ToJsonString())!; Ist.Gleich(bis.DayNumber, s["willen"]![4]!.GetValue<int>(), "gespeichert");
        for (int i = 0; i < 60 && Hier(t) != Seitennamen.Bericht; i++) { if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0)); if (x.Heute <= bis) Ist.Wahr(!x.ZiehtAb, "vorher nicht"); else if (x.Heute > bis.AddDays(1)) Ist.Wahr(x.ZiehtAb || x.Stand != Expeditionsstand.Laeuft, "danach hinunter"); }
        Ist.Gleich(Expeditionsstand.GenehmigungVorbei, x.Stand, "deswegen"); Ist.Wahr(t.Werte["zeilen"]!.ToJsonString().Contains("permit"), "im Bericht");
    }

    /// <summary>S F40: Ist im Basislager das Essen aus und niemand mehr zum Gipfel unterwegs, bleibt niemand dort und hungert.</summary>
    [Pruefung]
    public static void Ohne_Essen_im_Basislager_ist_Schluss()
    {
        using var t = AmFuss(4, "expedition_mit"); var x = t.Kern.Expedition!; for (int i = 0; i < 60 && !(x.Da.Any(l => l.Wo > 0) && x.Da.Any(l => l.Wo == 0)); i++) if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0)); Ist.Wahr(x.Da.Any(l => l.Wo > 0), "einer ist oben");
        Karriere.Fix11.Innen.Setze(x.Lager[0], "<Rationen>k__BackingField", 0.0); var ab = x.Heute; for (int i = 0; i < 12 && !x.ZiehtAb && x.Stand == Expeditionsstand.Laeuft; i++) if (Hier(t) == Seitennamen.Expedition) { t.Klick("vorspulen", ("wie", "tag")); } else t.Klick("antwort", ("nr", 0)); Ist.Wahr(x.Heute.DayNumber - ab.DayNumber <= 3, $"nicht wochenlang, {x.Heute.DayNumber - ab.DayNumber} Tage"); Ist.Wahr(x.ZiehtAb || x.Stand != Expeditionsstand.Laeuft, "sie brechen ab");
    }

    /// <summary>O F17 und O F19: Stirbt der Partner beim Warten unten, hält das Spiel an und sagt es, und niemand vermisst danach seine Ausrüstung. S F17: Der Tag stimmt auch zuhause.</summary>
    [Pruefung]
    public static void Ein_Unglueck_beim_Warten_bleibt_nicht_ohne_Wort()
    {
        using var t = AblaufTests.ZuZweitAmFuss(); var k = t.Kern.Karrierewelt!; int ich = k.Spieler, er = k.SpielerAmBerg!.Leute.First(w => w != ich); string name = k.Bestand[er].Name; var b = t.Kern.Bergtour!; var tag = b.Verlauf.Beginn; Stirbt(t, er);
        int vorher = b.Verlauf.Vorfaelle.Count; b.Verlauf.Vorfaelle.Add(new Tourvorfall(er, Vorfallart.Tot, b.Gruppen[0].Feld, tag, 20.5, Todesursache.Eisschlag)); var w = (Kern.Seiten.Spiel.Spielwerte)t.Kern.Werte; Ist.Wahr((bool)Karriere.Fix11.Innen.Rufe(w, "UnglueckUnten", b, vorher)!, "das Spiel hält an"); Karriere.Fix11.Innen.Rufe(w, "Frage", "unglueck_unten");
        t.Zeig(Seitennamen.Frage); string satz = t.Werte["gruende"]!.ToJsonString(); Console.WriteLine($"  {t.Werte["titel"]} {satz}"); Ist.Wahr(satz.Contains(name), "wer und wodurch"); t.Klick("antwort", ("nr", 0)); t.Zeig(Seitennamen.Expedition); string jetzt = t.Werte["jetzt"]!.ToJsonString(); Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(jetzt, "is missing[^.]*" + name.Split(' ')[0]), "niemand vermisst seine Sachen: " + jetzt); Ist.Gleich(1, t.Kern.Bergtour!.Gruppen[0].Leute.Count, "allein");
        for (int i = 0; i < 5; i++) { if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0)); } t.Klick("seite", ("id", Seitennamen.Planung)); t.Klick("absagen"); t.Klick("antwort", ("nr", 0)); Ist.Gleich(Seitennamen.Bericht, Hier(t), "der Bericht"); Ist.Wahr(t.Werte["zeilen"]!.ToJsonString().Contains(name), "im Bericht steht er"); t.Klick("neue_tour"); Ist.Wahr(!k.Bestand.Lebt(er), "die Welt weiß es"); Ist.Gleich(tag, k.Bestand[er].Todestag!.Value, "am richtigen Tag");
    }

    /// <summary>FIX-15 C, F24: Die eigene Expedition ist ein Team in der Welt. Ihre Seile gehören ihr, andere müssen fragen, die eigenen Leute nicht, und im Spielstand steht sie nur einmal.</summary>
    [Pruefung]
    public static void Die_eigene_Expedition_ist_ein_Team_in_der_Welt()
    {
        using var t = AmFuss(4, "expedition"); var x = t.Kern.Expedition!; for (int i = 0; i < 90 && !t.Kern.Unterwegs.Fixseile.Felder.Any(f => t.Kern.Gemeinschaft?.SeilBesitzer(f) == -2) && Hier(t) != Seitennamen.Bericht; i++) if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("antwort", ("nr", 0));
        var g = t.Kern.Gemeinschaft!; var ich = g.Teams.Single(q => ReferenceEquals(q.Expedition, x)); Ist.Wahr(t.Kern.Unterwegs.Fixseile.Felder.Any(f => g.SeilBesitzer(f) == -2), "Seile liegen: " + t.Kern.Unterwegs.Fixseile.Anzahl + ", Tag " + x.Heute); int feld = t.Kern.Unterwegs.Fixseile.Felder.First(f => g.SeilBesitzer(f) == -2); Ist.Gleich(ich.Nr, g.SeilBesitzer(feld)!.Value, "die Seile gehören der Expedition"); Ist.Gleich(x.Heute, g.Heute, "ein Tag ist ein Tag, nicht zwei");
        var route = t.Kern.Gelaende!.Routen.First(r => r.Felder.Length > 1 && r.Ziel == ich.Ziel); var fremd = t.Kern.LegeTeamAn(t.Kern.Kartei.Alle.Where(w => x.Leute.All(l => l.Nummer != w.Nummer) && g.Teams.All(q => q.Leute.All(l => l.Nummer != w.Nummer)) && t.Kern.Karrierewelt!.Bestand.Finde(w.Nummer) is { Lebt: true }).Take(2).Select(w => w.Nummer).ToArray(), route.Id, x.Heute);
        Ist.Wahr(g.Leihfrage is null, "noch fragt niemand"); Karriere.Fix11.Innen.Rufe(g, "Darf", ich, fremd); Ist.Wahr(g.Leihfrage is { } f && ReferenceEquals(f.Von, ich) && f.Wer == fremd, "sie fragen"); t.Zeig(Seitennamen.Expedition); Ist.Wahr(t.Werte["jetzt"]!.ToJsonString().Contains(fremd.Sprecher().Wer.Name.Split(' ')[0]), "und der Spieler hört es: " + t.Werte["jetzt"]!.ToJsonString());
        t.Lade(); var neu = t.Kern.Gemeinschaft!; Ist.Gleich(1, neu.Teams.Count(q => ReferenceEquals(q.Expedition, t.Kern.Expedition)), "nach dem Laden einmal da"); Ist.Gleich(neu.Teams.Count, g.Teams.Count, "gleich viele Teams"); Ist.Gleich(-2, neu.SeilBesitzer(feld)!.Value, "die Seile gehören ihr weiter"); t.Klick("vorspulen", ("wie", "tag")); Ist.Gleich(t.Kern.Expedition!.Heute, neu.Heute, "sie gehen zusammen weiter");
    }

    /// <summary>K C12: Doppelter Lohn kostet den Leiter Geld, und wer es nicht hat, kann ihn nicht bieten.</summary>
    [Pruefung]
    public static void Doppelter_Lohn_kostet_den_Leiter_Geld()
    {
        using var t = AmFuss(4, "expedition"); var x = t.Kern.Expedition!; var k = t.Kern.Karrierewelt!; var traeger = new[] { x.Leute.First(l => l.Nummer != x.Leiter).M.Wer }; var geld = (Func<Expedition, IReadOnlyList<Kletterer>, bool, bool>)typeof(Expedition).GetProperty("DoppelterLohn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(x)!;
        k.Geld.Bekomme(x.Leiter, 20000, Einnahme.Sonstiges); int vorher = k.Geld.Konto(x.Leiter); Ist.Wahr(geld(x, traeger, false), "er hat genug"); Ist.Gleich(vorher, k.Geld.Konto(x.Leiter), "gefragt ist nicht gezahlt"); geld(x, traeger, true); Ist.Wahr(k.Geld.Konto(x.Leiter) < vorher, "gezahlt");
        k.Geld.Muss(x.Leiter, k.Geld.Konto(x.Leiter), Zahlgrund.Sonstiges); Ist.Wahr(!geld(x, traeger, false), "ohne Geld geht es nicht");
    }
}
