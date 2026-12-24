using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class VorlagenTests
{
    [Pruefung]
    public static void Die_Werte_jeder_Vorlage_stimmen()
    {
        Ist.Gleich(35, Vorlage.Alle.Count, "sieben Typen, fünf Stufen");
        Ist.Folge(new[] { 4, 5, 6, 7, 8 }, Enum.GetValues<Vorlagenstufe>().Select(s => (int)s).ToArray(), "die Stufen");
        Ist.Folge(new byte[] { 8, 6, 6, 8, 6, 6, 6, 6, 6, 6 }, new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.Elite).Werte(), "Elite Fels");
        Ist.Folge(new byte[] { 2, 2, 4, 2, 4, 2, 2, 2, 2, 2 }, new Vorlage(Schwerpunkt.Hoehe, Vorlagenstufe.Amateur).Werte(), "Amateur große Höhe");
        Ist.Folge(Enumerable.Repeat((byte)4, 10).ToArray(), new Vorlage(Schwerpunkt.Allrounder, Vorlagenstufe.GuterAmateur).Werte(), "Allrounder");
    }

    [Pruefung("gegend")]
    public static void Zehntausend_gewuerfelte_halten_jede_Grenze()
    {
        var kern = KletterHilfe.Neu(41);
        var r = new Zufall(17);
        var e = kern.Anlage.Eigenschaften;
        int frauen = 0, sherpas = 0;
        const int Anzahl = 10000;
        for (int i = 0; i < Anzahl; i++)
        {
            var v = Vorlage.Alle[i % Vorlage.Alle.Count];
            int jahr = new[] { 1963, 1968, 1985, 1995, 2020 }[i % 5];
            var n = NeuerKletterer.AusVorlage(kern.Anlage, kern.Kartei, r, v, jahr, frau: i % 4 == 0);
            var einwaende = n.Pruefe();
            Ist.Wahr(einwaende.Count == 0, $"{n.Land} {n.Heimat} {jahr}: " + string.Join("; ", einwaende.Select(x => x.Text.ToString())));
            var k = n.Fertig(kern.Kartei, r);
            var haupt = Hoechstwerte.Hauptfeld(v.Schwerpunkt);
            for (int f = 0; f < 10; f++)
            {
                int soll = v.Schwerpunkt == Schwerpunkt.Allrounder ? (int)v.Stufe - 1 : haupt.Contains((Faehigkeit)f) ? (int)v.Stufe : (int)v.Stufe - 2;
                Ist.Gleich(Math.Max(1, soll), (int)k.Koennen[f], $"{v} Fähigkeit {f}");
            }
            Ist.Wahr(Hoechstwerte.Passt(k.Talent, k.Schwerpunkt, k.Koennen), "Grenzen des Talents");
            int alter = k.Alter(new DateOnly(jahr, 1, 1));
            Ist.Wahr(Startregeln.TalentErlaubt(k.Land, jahr, k.Talent, alter), "Talent im Staatskader");
            Ist.Wahr(alter >= (v.Stufe == Vorlagenstufe.Elite ? 25 : 20) && alter <= 40, $"{v.Stufe} mit {alter}");
            var hat = k.Eigenschaften.Select(nr => e[nr]).ToList();
            Ist.Wahr(hat.Count(x => x.Art == EigenschaftArt.Charakter) is >= 3 and <= 6, "Charakter");
            Ist.Wahr(hat.Count(x => x.Art == EigenschaftArt.Koerper) <= 2, "Körper");
            foreach (var a in hat)
                foreach (var b in hat) Ist.Wahr(a == b || !e.Gegensatz(a, b), "Gegensätze");
            if (k.Frau) frauen++;
            if (k.Namensliste == Namen.Sherpa) sherpas++;
        }
        Ist.Gleich(Anzahl, kern.Kartei.Alle.Select(k => k.Name).Distinct().Count(), "kein Name doppelt");
        Ist.Wahr(frauen > 2000 && sherpas > 20, "Frauen und Sherpas kommen vor");
    }

    [Pruefung]
    public static void Ein_Zufallsteam_ist_gueltig_und_uebersteht_das_Speichern()
    {
        var kern = KletterHilfe.Neu(42);
        var team = Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 60);
        Ist.Gleich(60, team.Count, "so viele wie verlangt");
        Ist.Gleich(60, kern.Kartei.Anzahl, "alle in der Kartei");
        foreach (var k in team) Ist.Wahr(Hoechstwerte.Passt(k.Talent, k.Schwerpunkt, k.Koennen), "Grenzen");
        var neu = KletterHilfe.Neu(1);
        neu.Uebernehme(kern.Speicherstand());
        foreach (var k in team) KletterHilfe.Gleich(k, neu.Kartei[k.Nummer]);
    }

    [Pruefung]
    public static void Mitkletterer_kommen_nach_den_Laenderanteilen()
    {
        var kern = KletterHilfe.Neu(44);
        Ist.Gleich(12.79, kern.Anlage.LandAnteil("SWISS", 1963), "Schweiz 1963");
        Ist.Wahr(Math.Abs(kern.Anlage.LandAnteil("SPANISH", 1975) - (1.46 + 2.2) / 2) < 1e-9, "zwischen den Jahren gleichmäßig");
        var team = Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 3000);
        double schweiz = team.Count(k => k.Land == "SWISS") / 30.0;
        Ist.Wahr(schweiz is > 10 and < 16, $"Schweizer {schweiz:0.0} %");
    }

    [Pruefung]
    public static void Jedes_Jahrzehnt_ergibt_hundert_Prozent_mit_Suedkorea()
    {
        var a = KletterHilfe.Kern.Anlage;
        foreach (int jahr in new[] { 1963, 1970, 1980, 1990, 2000, 2010, 2020 })
        {
            Ist.Wahr(Math.Abs(a.Laender.Sum(l => a.LandAnteil(l, jahr)) - 100) < 1e-6, $"Summe {jahr}");
            Ist.Gleich(jahr == 1963 ? 1.61 : 2.38, a.LandAnteil("SOUTH_KOREAN", jahr), $"Südkorea {jahr}");
        }
    }

    [Pruefung]
    public static void Aus_einer_Vorlage_laesst_sich_noch_alles_aendern()
    {
        var kern = KletterHilfe.Neu(43);
        var n = kern.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, Vorlagenstufe.Elite));
        n.Werte[(int)Faehigkeit.Kraft] = 2;
        n.Werte[(int)Faehigkeit.Fels] = 7;
        n.Vorname = "Anton";
        n.Nachname = "Beispielmann";
        Ist.Wahr(n.Pruefe().Count == 0, "ohne Punktesumme: " + string.Join("; ", n.Pruefe().Select(x => x.Text.ToString())));
        n.Werte[(int)Faehigkeit.Eis] = 10;
        n.Talent = Talentstufe.Gut;
        Ist.Wahr(n.Pruefe().Any(x => x.Text.Schluessel == "kletterer.fehler_wert"), "über die Grenze des Talents geht es nicht");
    }
}
