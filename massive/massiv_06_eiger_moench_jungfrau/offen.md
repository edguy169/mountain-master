# Offen und geschätzt: Stück 3.2, Eiger, Mönch und Jungfrau (Massiv 6)

Stand 21.12.2026. `pruefen.py 6` meldet `FERTIG: ja`, `widerspruch.py 6` meldet `WIDERSPRUCHSFREI: ja` (37 Regeln, Selbsttest 35 von 35).

## Zahlen

| Was | Wert |
|---|---|
| Fläche des Stücks | 1.481 km² (Kartenliste 1.193 km²), mit 2 km Streifen rund 1.900 km² |
| Felder | 748.514, davon 614.992 im Gelände und 133.522 in 5.835 Wandnetzen |
| Nachbarpaare | 2.163.608 |
| Bauzeit | 50 Minuten für die 18 Einheiten, dazu 5 Minuten Zusammensetzen. Größter Speicherbedarf 5,7 GB |
| Datenmenge | 318 MB in 660 Dateien, größte Datei `felder.bin` mit 65 MB |
| Prüfzeit | `pruefen.py` 10 Minuten, `widerspruch.py` 4 Sekunden |
| Gletscher | 383 km², 92.091 Felder |
| Nebengipfel | 246, davon 235 mit Namen |
| Randfelder | 4.208 (zu Stück 3.3 1.132, zu 3.5 243, zu 3.6 724, ohne Nachbarstück 2.109) |
| Routen | 67 Einträge, 50 mit eigener Linie, 4 teilen die Linie des Normalwegs, 13 ohne Felder |

## Zu entscheiden

1. **Größe des Stücks.** Die Grenze liegt streng im Tal (Rhonetal, Haslital bis Grimsel, Grindelwald über die Grosse Scheidegg, Kiental). Dadurch gehören die Schilthorn-Kette bis zum Thunersee und der Männlichen dazu, das Stück hat 1.481 statt 1.193 km². Vorschlag: so lassen, die Regel ist einfach und die Grenzen der Nachbarn passen dann von selbst.
2. **Lawinen.** 65 % aller Felder haben die höchste Stufe der Anzeige, auch Talböden. Die Ausläufe aus `gefahren.py` (Werte aus `referenz/rechnung/lawine.py`) reichen schon bei Stufe 1 über drei Viertel der Fläche. Das ist zu viel und muss geeicht werden, bevor die Zahlen im Spiel gelten. Vorschlag: beim Everest mit eichen, weil dort Unfallzahlen vorliegen.
3. **Drei Routen mit Wegpunkten, die nicht zum Gelände passen.** Lauper-Route am Eiger (Nordostwand), Nollen und Lauper-Route am Mönch. Die Linie zwischen den Wegpunkten führt im Modell zwischendurch rund 500 m bergab. Sie stehen ohne Felder im Datensatz. Vorschlag: die Recherche bessert die Wegpunkte nach (Einstieg auf der richtigen Seite, Höhen passend zum Ort), dann die Einheit 1 neu bauen (8 Minuten).
4. **Reine Felsrouten über Eis.** 13 Routen der Eiger-Nordwand nennen keinen Wert für Eis, ihre Linie führt im Modell aber über Firn oder Eis (bis Eis 5). Sie haben den Wert des Modells bekommen, mit Vermerk in `offen` der Route. Vorschlag: so lassen, bis genauere Linien vorliegen.

## Routen ohne Felder (13)

| Berg | Route | Grund |
|---|---|---|
| Eiger | Toni-Hiebeler-Gedächtnisroute | nur der Name ist belegt |
| Eiger | Russische Direttissima (Krasnojarsk) | nur der Name ist belegt |
| Eiger | Rotstock-Klettersteig | nur der Name ist belegt |
| Eiger | Nordostwand, Lauper-Route | Wegpunkte passen nicht zum Gelände (499 m bergab) |
| Jungfrau | Guggi-Route | nur der Name ist belegt |
| Jungfrau | Ostwand, Route Rubi | nur der Name ist belegt |
| Jungfrau | Nordwestrippe (Fischer-Rippe) | nur der Name ist belegt |
| Mönch | Nordwand, Siegrist-Steck (Mönchexpress) | nur der Name ist belegt |
| Mönch | Nordwand, Renshaw-Wilkinson (Winter) | nur der Name ist belegt |
| Mönch | Nordwestwand, Hutton-Inäbnit-Rubi (1934) | nur der Name ist belegt |
| Mönch | Nordwestbollwerk (Nollen) | Wegpunkte passen nicht zum Gelände (546 m bergab) |
| Mönch | Nordwand, Lauper-Route (Nordwandrippe) | Wegpunkte passen nicht zum Gelände (469 m bergab) |
| Mönch | Nordostarm des Ostgrates | im Modell nicht vom Normalweg zu trennen, die schwerste Stelle hat dort keinen Platz |

## Geschätzt oder vereinfacht

- **Wegpunkte.** Alle Wegpunkte der Recherche sind geschätzt. Bei 37 Routen lagen Wegpunkte mehr als 40 m neben ihrer Höhe und sind an die nächste Stelle mit dieser Höhe gerückt, bei 4 Routen fielen einzelne weg. Zwischen den Wegpunkten läuft die Linie gerade. Das Gelände ist dabei nie geändert worden.
- **Wand am Mönch.** Durch die „Mönch, Nordwand“ führt frei ein Weg mit 4. Die Prüfung schätzt aus der Steilheit mindestens 5. In der Konfig steht deshalb `leichteste_frei` 4 mit Grund: die Lauper-Route (4 und 4) führt durch diese Wand, verlässt das Netz aber knapp unter dem oberen Rand, und der obere Teil ist Eis um 55 Grad, also Eis 4 nach der Tabelle im Konzept. Die Regel selbst ist nicht geändert.
- **Gestein.** Kalk nördlich, Gneis südlich einer geschätzten Linie vom Kiental über Stechelberg, Jungfraujoch und Grindelwald zum Haslital. Granit im Süden ist noch nicht unterschieden.
- **Gletscher.** Umrisse aus dem Gletscherarchiv (RGI). Eis unter 2.900 m, Firn darüber. Helle Flächen im Bild darüber gelten als Firn.
- **Spalten, Randkluft, Seracs, Wechten.** Aus `werkzeug/spalten.py`, P102 und `werkzeug/wind.py`, Hauptwind aus 283 Grad. Wechten stehen nur auf Gratfeldern.
- **Orte neben ihrer Höhe.** Station Eismeer (liegt im Berg, Modell 3.534 statt 3.159 m), Mittellegihütte (3.248 statt 3.355 m), Nollen (2.882 statt 3.550 m). Die Koordinaten der Recherche sind dort ungenau.
- **Namen der Wände.** Selbst gefundene Wände heißen nach dem nächsten Ziel und der Himmelsrichtung, sonst nur nach der Richtung mit Nummer (zum Beispiel „Nordwand 213“).
- **Randlinie.** Sie stammt aus den groben Höhen (30 m). Die Felder folgen ihr auf 5 m, an Klippen und Flussufern ist die Grenze um bis zu 45 m verlegt, damit keine Wand und kein Uferstreifen zerschnitten wird. Kleine Inseln mit zusammen 1,2 ha, die danach abseits lagen, gehören nicht mehr zum Stück.
- **Höhen.** swissALTI3D, gerechnet auf 5 m. Außerhalb des Stücks sind 166 km² der Ecken des Rasters aus den groben Höhen gefüllt.
- **Ansicht.** Die Wand von vorn zeigt noch keine Muster. Namen der 246 Nebengipfel stehen alle gleichzeitig am Berg, das ist aus der Ferne zu voll.

## Blindprobe

An den 20 Bergen ohne Recherche stehen nur Gipfel, Gelände und geschätzte Werte. Sie sind ein vorläufiger Stand, bis die echten Routen eingebaut sind (P136).
