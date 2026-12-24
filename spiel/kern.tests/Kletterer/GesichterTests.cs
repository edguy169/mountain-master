using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class GesichterTests
{
    private static readonly DateOnly Start = new(1963, 1, 1);

    private static Kletterer Spieler(Spielkern kern, string frisur = "Side parting", string bart = "schnauz_normal")
    {
        var n = kern.NeuerKletterer();
        n.SetzeHeimat("GERMAN", "München");
        n.Alter = 20;
        n.Frau = false;
        n.Vorname = "Anton";
        n.Nachname = "Beispielmann" + kern.Kartei.Anzahl;
        n.Nachname = new string(n.Nachname.Where(char.IsLetter).ToArray()) + new string('a', kern.Kartei.Anzahl);
        n.WuerfleTalent(kern.Wuerfel);
        n.WuerfleCharakter(kern.Wuerfel);
        n.Aussehen = new AussehenWahl { Typ = "anden", Gesicht = 7, Frisur = frisur, Haarfarbe = "RED", Bart = bart, Brille = true, Kopf = "hut" };
        return n.Fertig(kern.Kartei, kern.Wuerfel);
    }

    [Pruefung]
    public static void Die_Wahl_des_Spielers_geht_vor_dem_Wuerfel()
    {
        var kern = KletterHilfe.Neu(51);
        var k = Spieler(kern);
        var b = kern.Bild(k, Start);
        Ist.Gleich("anden", (string)b["typ"]!, "Herkunft des Gesichts");
        Ist.Gleich("braun", (string)b["haut"]!, "Hautton dazu");
        Ist.Gleich("Side parting", (string)b["frisur"]!, "Frisur");
        Ist.Gleich(0.4, (double)b["haar"]!, "Haarlänge der Frisur");
        Ist.Gleich("schnauz_normal", (string)b["bart"]!, "Bart");
        Ist.Gleich("hut", (string)b["kopf"]!, "auf dem Kopf");
        Ist.Wahr((bool)b["brille"]!, "Brille");
        Ist.Wahr((bool)b["rot"]!, "rote Haare");
        Ist.Wahr(Math.Abs((double)b["haarton"]! - 0.12) < 1e-9, "mit 20 noch nicht grau");
        Ist.Gleich(kern.Anlage.Gesicht("anden", false, 7).Zahl, (long)b["zahl"]!, "das gewählte Gesicht");
        Ist.Gleich(kern.Anlage.Gesicht("anden", false, 7).Mager, (double)b["mager"]!, "samt mager");
        Ist.Gleich("schale", (string)b["helmart"]!, "1963 glatte Helmschale");
    }

    [Pruefung]
    public static void Neues_Jahrzehnt_neues_Bild_dazwischen_bleibt_alles()
    {
        var kern = KletterHilfe.Neu(52);
        var k = Spieler(kern);
        string Bild(int jahr) => kern.Bild(k, new DateOnly(jahr, 5, 1)).ToJsonString();
        Ist.Gleich(Bild(1963), Bild(1969), "1963 bis 1969 dasselbe Bild");
        Ist.Wahr(Bild(1969) != Bild(1970), "1970 ein neues");
        Ist.Gleich(Bild(1970), Bild(1979), "die ganzen Siebziger");
        var alt = kern.Bild(k, new DateOnly(2020, 3, 1));
        Ist.Gleich("Side parting", (string)alt["frisur"]!, "die Frisur bleibt");
        Ist.Gleich("hut", (string)alt["kopf"]!, "der Hut auch");
        Ist.Gleich("modern", (string)alt["helmart"]!, "Helm mit Schlitzen");
        Ist.Wahr((double)alt["haarton"]! > 0.3, "mit 77 grau oder weiß");
        var jung = kern.Bild(k, Start);
        Ist.Gleich(jung["form"]!.ToJsonString(), alt["form"]!.ToJsonString(), "der Kopf bleibt ein Leben lang");
    }

    [Pruefung]
    public static void Unterwegs_wachsen_Bart_und_Haare_und_zu_Hause_gilt_wieder_die_Wahl()
    {
        var kern = KletterHilfe.Neu(53);
        var k = Spieler(kern, bart: "");
        JsonObject Nach(int tage) => kern.Bild(k, Start, new Befinden(tage));
        Ist.Wahr(Nach(3)["bart"] is null, "bis Tag 3 wie zu Hause");
        Ist.Gleich("stoppeln", (string)Nach(4)["bart"]!, "ab Tag 4 Stoppeln");
        Ist.Gleich("kurz", (string)Nach(14)["bart"]!, "ab Tag 14 kurz");
        Ist.Gleich("vollbart", (string)Nach(40)["bart"]!, "ab Tag 40 Vollbart");
        Ist.Gleich(0.14, (double)Nach(40)["bartLaenge"]!, "Länge aus den Daten");
        Ist.Wahr(Math.Abs((double)Nach(60)["haar"]! - 0.45) < 1e-9, "Haare 5 mehr in zwei Monaten");
        Ist.Wahr(Nach(0)["bart"] is null && Math.Abs((double)Nach(0)["haar"]! - 0.4) < 1e-9, "wieder zu Hause");
        var muede = kern.Bild(k, Start, new Befinden(Energie: 10));
        Ist.Gleich("muede", (string)muede["miene"]!, "müde");
        Ist.Gleich(k.Miene, (string)Nach(0)["miene"]!, "sonst die vom Entstehen");
    }

    [Pruefung]
    public static void Gewuerfelte_Leute_haben_eigene_Gesichter_und_Frisuren_ihrer_Zeit()
    {
        var kern = KletterHilfe.Neu(54);
        var team = Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 400);
        Ist.Gleich(400, team.Select(k => k.Zahl).Distinct().Count(), "jeder sein eigenes Gesicht");
        foreach (var k in team)
            foreach (int jahr in new[] { 1963, 1975, 1984, 1999, 2004, 2020 })
            {
                var b = kern.Bild(k, new DateOnly(jahr, 1, 1));
                int jz = Gesichter.Jahrzehnt(Gesichter.BildJahr(k.Entstanden, jahr));
                Ist.Wahr(kern.Anlage.Frisuren(k.Frau, jz).Contains((string)b["frisur"]!), $"Frisur passt nicht zu {jz}");
                Ist.Wahr(!k.Frau || b["bart"] is null, "Frauen ohne Bart");
                Ist.Wahr(Bezeichnungen.Koepfe.ContainsKey((string)b["kopf"]!), "bekannte Kopfbedeckung");
                Ist.Wahr(Bezeichnungen.Frisuren.ContainsKey((string)b["frisur"]!), "Frisur hat einen Namen");
            }
        var neu = KletterHilfe.Neu(1);
        neu.Uebernehme(kern.Speicherstand());
        foreach (var k in team.Take(20))
            Ist.Gleich(kern.Bild(k, Start).ToJsonString(), neu.Bild(neu.Kartei[k.Nummer], Start).ToJsonString(), "nach dem Laden dasselbe Bild");
    }
}
