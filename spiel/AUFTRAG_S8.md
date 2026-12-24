# Auftrag S8, Abenteuer ohne Klettern

Stand 24.12.2026, freigegeben ist S8.1. S8.2 (Seiten) folgt, wenn S6.4 und S8.1 abgenommen sind.

## S8.1 Abenteuer im Kern

Konzept v450, Abschnitt „Abenteuer ohne Klettern“ (P46, P331, P339, P344), dazu alles, worauf dort verwiesen wird. Ordner `spiel/kern/Abenteuer/`, Prüfungen in `spiel/kern.tests/Abenteuer/`, Zahlen in `daten/abenteuer.json` (neu, Startwerte als solche markiert).

- **Laden.** Karten `abenteuer_*` aus dem Kartenprojekt (`karte.json`, `gelaende.mma`, `route.json`). Es sind 20, `abenteuer_amazonas_fluss` ist gestrichen und wird nicht geladen, auch nicht aus `massivliste.json` und `routen.json`. Bei Grönland quer endet die Route am Ende von Austmannadalen bei km 480.
- **Tage.** Gespielt wird in Tagen. Tempo, Last, Energie, Erholung, Höhe, Wetter, Kälte, Hitze, Durst, Krankheiten und Verletzungen kommen aus den vorhandenen Regeln des Kerns, nichts davon doppelt bauen. Neu sind nur die Regeln aus P344: 8 Stunden am Tag, Pausentage, Packeis, Dschungel, Schlitten, Wasser und Brunnen, Kamele, bestellter Nachschub, Essen in Dörfern.
- **Gefahren** je Abschnitt aus `route.json` (Spalten, Wind, Kälte und so weiter), mit den vorhandenen Regeln verbinden, wo es sie gibt. Sturmtage sitzt man aus.
- **Entscheiden.** Weiter, Pause, umkehren, Hilfe rufen, Vorräte einteilen, jemanden zurücklassen, mit denselben Regeln wie am Berg (P170, Charakter, Gruppe). Auch andere Kletterer und Teams können ein Abenteuer machen, ohne Spieler.
- **Notfall** über die Schnittstelle von S4c, wo es dort Rettung gibt. Sonst hilft nur, wer dabei ist.
- **Wert.** Feste Werte aus P344 mal Rekorde (Erster, Schnellster, Winter, allein). Wer Erster ist, steht in `route.json` und muss vor dem Startjahr liegen, sonst ist der Platz frei. Fahrten mit Motor zählen nicht.
- **Szenen.** Ein ruhiger Tag ist ein Satz, eine Szene gibt es, wenn sich etwas ändert (P39). Ereignisse melden wie am Berg, vorhandene Sätze benutzen. Welche Sätze fehlen, als Liste in den Bericht.
- **Speichern und Laden** mitten in einem Abenteuer geht genau gleich weiter.

**Rechnen und vergleichen.** Je Abenteuer 200 Durchläufe mit zwei Teams (Können 5 und 8): Tage, wie viele ankommen, Tote. Zum Vergleich Südpol 45 bis 69 Tage, Nordpol 58, Grönland quer 25 bis 49, Taklamakan 59, Amazonas zu Fuß rund 860, Patagonien längs 53 bis 98 mit vielen Sturmtagen. Was nicht passt, in `spiel/EICHEN.md`, nicht an den Zahlen drehen.

**Fertig heißt:** Südpol, Taklamakan und Amazonas laufen als Text ganz durch, alle 20 lassen sich starten und beenden, Beispiele im Bericht `spiel/BERICHT_S8.md`. Regeln, die im Konzept fehlen, nicht erfinden, sondern als Frage mit Vorschlag vorlegen.
