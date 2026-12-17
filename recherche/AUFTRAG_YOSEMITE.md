# Schritt 3, Yosemite-Tal fertig machen

Freigegeben am 17.12.2026. Erst die zwei Kleinigkeiten aus `verfahren/NACHARBEIT.md` abschließen, dann das hier.

## 1. Routen recherchieren
Die übrigen 37 Einträge aus `daten/routen.json` nach `recherche/FORMAT_RECHERCHE.md`, je Ziel eine Datei in `recherche/massiv_09/`.

| Ziel | Einträge |
|---|---|
| Half Dome | 15, davon einer ein Versuch von 1954 |
| Middle Cathedral Rock | 6 |
| Washington Column | 4 |
| Lost Arrow Spire | 3 |
| Mount Watkins | 3 |
| Sentinel Rock | 3 |
| Leaning Tower | 3 |

- Mehr Routen nicht. Ausnahme sind die leichteste Route und der übliche Abstieg, die braucht jedes Ziel. Fehlt einer davon in der Liste, kommt er dazu, zum Beispiel der Weg mit den Stahlseilen am Half Dome. Den Abstieg auch für den El Capitan nachtragen.
- Je Abschnitt `haken` angeben, je Route `rang_bis_1962` und `frei_bis_1962`.
- Höhen gleich gegen das Höhenmodell prüfen, damit der Fehler vom El Capitan (Wegpunkte zu tief) nicht noch einmal vorkommt.

## 2. Was 1963 im Tal stand
Nur was im Spiel gebraucht wird, also Straßen, Wanderwege, Zeltplätze (Camp 4), Unterkünfte, Rettung und wo man einkauft. Mit Baujahr, in `orte.json`.

## 3. Neu bauen
- Auf den Feldern der Routen zählt der echte Grad. Der Vergleichswert jeder Wand kommt danach aus ihrer leichtesten echten Route. Der von Hand eingetragene Wert für Half Dome in `verfahren/konfig/massiv_09.json` fällt weg.
- Wände mit recherchierten Routen brauchen ein gutes Netz. Verläuft eine Route am Rand oder über zwei Netze, muss sie trotzdem durchgehend sein.
- Wände ohne Route behalten die Schätzung aus der Steilheit.
- **Abseilen hat nichts mit der Kletterschwierigkeit zu tun (Nachtrag 2, 17.12.2026).** Auf den fünf Abstiegen East Ledges, North Dome Gully, Kat Walk, Sentinel Rock (Rinne auf der Südostseite) und Leaning Tower stehen steile Felder mit Fels 2, am East Ledges zum Beispiel vier Felder mit 71 bis 84 Grad. Im Spiel könnte man dort leicht hinaufklettern. Richtig ist beides getrennt:
  1. Das Feld behält seine echte Schwierigkeit. Gibt es dort keinen belegten Klettergrad, zählt die Schätzung aus der Steilheit wie bei jeder anderen Wand.
  2. Die Abseilstelle steht als eigener Abschnitt an der Route, mit `"abseilen": true` und der Höhe in Metern. Abseilen kann man von jeder Stelle, egal wie schwer sie ist. Im Wert der Route (`wert_fels`) zählen Abseilabschnitte nicht mit.
  3. Die Regel gegen zu leichte Wände in `widerspruch.py` gilt dann ohne Ausnahme, auch für Felder auf Abstiegen. Neue Prüfung dazu: Ein Abseilabschnitt braucht ein Feld, das steil genug ist (ab 50 Grad), und Anfang und Ende liegen übereinander.
  Das gilt auch für alle späteren Massive, also in `FORMAT.md` und `verfahren/BAUPLAN.md` eintragen und den Satz in `offen.md` streichen.
- **Plattenrouten am Half Dome (Nachtrag 17.12.2026).** Auf Snake Dike, Southwest Face, Autobahn und Blond Ike stehen fast alle Felder auf Gehgelände mit Fels 0, obwohl die Abschnitte Fels 4 bis 8 haben. Am Dike selbst sind es 6 von 6 Feldern. Der Wert des Abschnitts muss im Feld stehen. Dazu eine neue Prüfung in `widerspruch.py`: In einem Abschnitt ab Fels 3 dürfen keine Gehfelder liegen, außer ein Band oder Lagerplatz ist ausdrücklich eingetragen.

## Fertig
Alle 62 Einträge sind im Modell, `pruefen.py 9` meldet `FERTIG: ja` und `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja`. Jede neue Route einmal auf einem Bild angesehen. Ansicht im selben Artifact aktualisieren, `STAND.md` pflegen, hochladen, kurz berichten, anhalten. Schritt 4 (Eiger, Mönch und Jungfrau) ist nicht freigegeben.
