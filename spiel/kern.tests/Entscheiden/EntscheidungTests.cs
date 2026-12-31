using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using static MountainMaster.Kern.Entscheiden.Was;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>Feste Lagen aus dem Konzept (P170, Proben): Was drei verschiedene Leute darin tun.</summary>
public static class EntscheidungTests
{
    private static Entscheidung E => EntscheidenProbe.Regeln.Value;
    private static Moeglichkeit M(Was a, double h = 0, double c = 0, double? summe = null, Bergwetter w = Bergwetter.Gut, double rueck = 9, bool nacht = false, bool knapp = false) => new(a) { Stunden = h, Chance = c, Summe = summe, Wetter = w, Rueckweg = rueck, Nacht = nacht, VorratKnapp = knapp, ZumZiel = a != Umkehren };

    [Pruefung]
    public static void Die_Lagen_aus_dem_Konzept()
    {
        var wer = new[] { Wesen.Keines, Wesen.Vorsichtig, Wesen.Waghalsig };
        void Lage(string name, Zielgewicht ziel, Moeglichkeit[] was, Was[] soll, Action<Person>? wie = null, Person? partner = null)
        {
            for (int i = 0; i < 3; i++)
            {
                var p = new Person { Wesen = wer[i] }; wie?.Invoke(p);
                var w = E.Will(p, was, E.Grenze(p, new(ziel)), partner is null ? null : new[] { p, partner });
                Ist.Gleich(soll[i], was[w.Nr].Art, $"{name}, {wer[i]}");
            }
        }
        Lage("Hausberg, Gewitter zieht auf", Zielgewicht.Normal, new[] { M(Weiter, 3, .006, w: Bergwetter.Wind), M(Warten, 5), M(Umkehren, 1, w: Bergwetter.Wind) }, new[] { Warten, Warten, Weiter });
        Lage("Lawinenhang erkannt", Zielgewicht.Normal, new[] { M(Weiter, 1, .02), M(Umweg, 3, .001), M(Warten, 30), M(Umkehren) }, new[] { Umweg, Umweg, Umweg });
        Lage("Derselbe Hang, nicht erkannt", Zielgewicht.Normal, new[] { M(Weiter, 1), M(Warten, 30), M(Umkehren) }, new[] { Weiter, Weiter, Weiter });
        Lage("Steinschlag am Nachmittag", Zielgewicht.Gross, new[] { M(Weiter, 1, .012), M(Schnell, .6, .008, -1), M(Warten, 12, .0006), M(Umkehren, 0, .012) }, new[] { Schnell, Warten, Schnell });
        Lage("Schneesturm kommt, Partner verletzt", Zielgewicht.Gross, new[] { M(Weiter, 12, .012, -1, Bergwetter.WindSchnee, knapp: true), M(Umkehren, 14, .004, w: Bergwetter.WindSchnee) }, new[] { Umkehren, Umkehren, Umkehren }, p => p.Kalt = 1, new Person { Verletzt = 2 });
        Lage("Grad 6 ohne Seil oder mit", Zielgewicht.Gross, new[] { M(Weiter, .3, .03, 0), M(Seil, 1, .0003, 0), M(Umkehren, 0, .005) }, new[] { Seil, Seil, Weiter });
        Lage("Zwei Punkte zu schwer, Haken dabei", Zielgewicht.Normal, new[] { M(Weiter, 1, .005, -2), M(Haken, 2, .0006, 2), M(Umkehren) }, new[] { Haken, Haken, Weiter });
        Lage("Erschöpft im Dunkeln", Zielgewicht.Normal, new[] { M(Weiter, 2, .004, nacht: true, rueck: 1.1), M(Biwak, 10, .0006, rueck: 1.3), M(Umkehren, 5, .004, nacht: true) }, new[] { Biwak, Biwak, Biwak }, p => p.Energie = 20);
        Lage("Everest auf 8.500 m um 15 Uhr", Zielgewicht.Traum, new[] { M(Weiter, 3, .002, rueck: 1.1, nacht: true), M(Umkehren) }, new[] { Umkehren, Umkehren, Weiter }, p => { p.Hoehenkrank = 1; p.Energie = 40; });
        // Im Sturm geht niemand freiwillig weiter hinauf, auch der Waghalsige nicht. Allein geht nicht, wer nie allein geht
        Ist.Wahr(E.Verboten(new Person { Wesen = Wesen.Waghalsig }, M(Weiter, w: Bergwetter.Sturm)), "Sturm"); Ist.Wahr(!E.Verboten(new Person(), M(Biwak, w: Bergwetter.Sturm)), "warten darf man"); Ist.Wahr(E.Verboten(new Person(), M(Weiter, summe: -3)), "drei Punkte zu schwer");
        Ist.Wahr(E.Verboten(new Person { Schock = true }, M(Weiter)), "im Schock"); Ist.Wahr(E.Verboten(new Person { Wesen = Wesen.NieAllein }, M(Allein) with { Allein = true }), "nie allein");
        // Wo keine Rettung hinkommt, sehen es Vorsichtige zehn Punkte schlimmer, andere nicht
        double Dazu(Wesen w) => E.Gefahr(new Person { Wesen = w }, M(Weiter) with { KeineRettung = true }) - E.Gefahr(new Person { Wesen = w }, M(Weiter)); Ist.Gleich(10.0, Dazu(Wesen.Vorsichtig), "vorsichtig"); Ist.Gleich(0.0, Dazu(Wesen.Waghalsig), "waghalsig");
    }

    [Pruefung]
    public static void Anna_und_Carl()
    {
        // Das Beispiel aus dem Konzept: Anna führt mit Führung 8 und hat 84, unter Freunden 71. Carl kennt sich mit Wetter viel besser aus und hat 61
        var anna = new Person(6, 6, 6, 6, 6, 6, 6, 6, 6, 8) { Nummer = 0 }; var carl = new Person(5, 5, 5, 5, 5, 9, 5, 9, 5, 4) { Nummer = 1 }; var ben = new Person { Nummer = 2 }; var dora = new Person { Nummer = 3 }; var g = new[] { anna, carl, ben, dora };
        double Anna(Gruppenart a) => E.Stimme(anna, g, Lagenart.Wetter, anna, a);
        double c = E.Stimme(carl, g, Lagenart.Wetter, anna);
        Ist.Wahr(Math.Abs(Anna(Gruppenart.Expedition) - 81) < 4 && Math.Abs(Anna(Gruppenart.Expedition) - Anna(Gruppenart.Freunde) - 13) < 1e-9, "Anna"); Ist.Wahr(Math.Abs(c - 61) < 5, $"Carl {c:0}");
        var weiter = M(Weiter, 4, .002); var um = M(Umkehren, 2); IReadOnlyList<Moeglichkeit> ja = new[] { weiter, um }, nein = new[] { M(Weiter, 4, .03, w: Bergwetter.WindSchnee), um };
        // Allein stimmt er sie nicht um. Halten zwei weitere zu ihm, reicht es unter Freunden knapp, in einer Expedition nicht
        Beschluss B(Gruppenart a, params int[] beiCarl) => E.Einigen(g, g.Select(p => beiCarl.Contains(p.Nummer) ? nein : ja).ToArray(), g.Select(_ => 55.0).ToArray(), Lagenart.Wetter, anna, a);
        Ist.Gleich(0, B(Gruppenart.Freunde, 1).Plan, "Carl allein"); Ist.Gleich(0, B(Gruppenart.Expedition, 1, 2, 3).Plan, "in der Expedition setzt sie sich durch");
        carl.Koennen[(int)Faehigkeit.Fuehrung] = 6; Ist.Gleich(1, B(Gruppenart.Freunde, 1, 2, 3).Plan, "unter Freunden stimmen drei sie um"); Ist.Wahr(B(Gruppenart.Freunde, 1, 2, 3).Umgestimmt, "und das wird gemerkt");
        // Ein Bergführer mit Gästen entscheidet allein, und die Wahl des Spielers gilt, wenn er führt
        Ist.Gleich(0, B(Gruppenart.Bergfuehrer, 1, 2, 3).Plan, "Bergführer"); Ist.Gleich(1, E.Einigen(g, g.Select(_ => ja).ToArray(), g.Select(_ => 55.0).ToArray(), Lagenart.Wetter, anna, spieler: (anna, 1)).Plan, "der Spieler führt");
        // Wer sich weigert, kommt auch dann nicht mit, wenn der Spieler darauf besteht
        var schwer = E.Einigen(g, g.Select(p => p == anna ? ja : new[] { M(Weiter, 4, .06, -3), um }).ToArray(), g.Select(_ => 40.0).ToArray(), Lagenart.NeueStelle, anna, spieler: (anna, 0)); Ist.Wahr(schwer.Haltungen.Skip(1).All(h => h == Haltung.WeigertSich), "drei Punkte zu schwer, alle weigern sich");
    }
}
