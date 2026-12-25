# Schlussprüfung, wenn alle Karten fertig sind

Vom Auftraggeber am 25.12.2026 gewünscht: alles sammeln und in einem Rutsch erledigen. Neue Punkte unten anhängen.

1. **Zacken in Routen** am oberen Rand eines Wandnetzes (Fund Spitzkoppe, `berichte/PROGRAMM_FUNDE.md`). Programm berichtigen, alle Karten absuchen, nur die Routen neu rechnen.
2. **Funde der Lageprüfung** in den alten Karten (`berichte/BP.md`). Für Eiger, Blüemlisalp, Écrins und Rax ist die Vorarbeit fertig, neue Lagen in `nacht/altkarten_E/`, Stand in `berichte/NACHT_E.md`.
3. **Fehlende Höhenkacheln** in den alten Karten (`berichte/PROBE.md`, Frage 1).
4. **Pendel eintragen** auf den 31 Bergen aus `spiel/BERICHT_PENDELN.md`, mit `routen_nachtragen.py`.
5. **Yosemite, links und rechts vertauscht?** Grape Race zwischen Länge 4 und 11 und Mediterraneo prüfen, danach alle Routen der Nose-Gegend.
6. **Namen von Routen** (aus S6.4): Notizen aus dem Namen trennen, englische Namen ergänzen.
7. **„Später nachsehen“** aus allen Berichten `berichte/NACHT_*.md`.
8. Etappenblätter danach neu schreiben (WM-E), einmal für alle.

## Nachtrag aus Liste M (25.12.2026)

- 134.1 Rakaposhi, Nordsporn: Auf dem Bild `beispielbilder/w17/Rakaposhi_Nordwand.jpg` macht die Linie etwa auf halber Höhe einen Zacken hinauf und wieder herunter. Nachsehen.
- 134.1: Lage des Nordgipfels des Malubiting. 2.5: Lage des Basislagers. 145.1: Welche von zwei Spitzen der Cerro Kishtwar ist (OpenStreetMap nennt eine 800 m nördlicher).
- Streifen ohne Karte zwischen 134.1 und 134.2.
- 134.2 lässt sich nicht allein aus der Konfig neu bauen, siehe `berichte/PROGRAMM_FUNDE.md` (Landzunge am Rand von Hand entfernt).

## Nachtrag aus WM-E und den Nachtberichten (25.12.2026)

- **Wetter fehlt bei 52 Karten**, dort kann niemand klettern. Liste in `spiel/BERICHT_WM_E.md`, Funde in den Daten, Nr 1. Je Berg eine Gegend in `daten/wetter.json` eintragen. Zuerst machen.
- 16 Ziele fehlen in der Liste der Berge (Karten 145, 146, 148, 152, 154, 157), ebenda Nr 2.
- Falsche Hakenwerte auf sieben Karten, ebenda Nr 3. Woher Hochträger in Bhutan kommen, ebenda Nr 4.
- Leere Rechtecke im Satellitenbild (Fund Marmolada, `berichte/NACHT_L.md`): alle Karten absuchen, die vor dem 25.12., 01:50 Uhr gebaut wurden.
- [x] Peak District, Cornwall, Nideggen und Krakauer Jura mit feinen Höhen neu gebaut am 25.12.2026 (`berichte/SCHLUSS_ROUTEN_WELT.md`).

## Reihenfolge (Auftraggeber, 25.12.2026: berühmte Berge zuerst)

1. Wetter für die 52 Karten, sonst kann man dort nicht klettern. Dazu die 16 fehlenden Ziele.
2. Programm gegen Zacken berichtigen, an Eiger, Spitzkoppe und Mont Blanc proben.
3. **Berühmte Berge:** Everest, K2 und die übrigen Achttausender, Eiger, Matterhorn, Mont Blanc, Yosemite, Fitz Roy und Cerro Torre, Drei Zinnen und Marmolada, Denali. Je Karte alles auf einmal: Zacken, Lagen der Routen, Pendel, Bilder ansehen.
4. Übriges Grundspiel, dann nach Zahl der Zacken.
5. Rest nur mit Programm, Bilder nur bei Auffälligem. Zum Schluss alle Etappenblätter neu.

**Erste Suche nach Zacken** (`programm/zacken_suchen.py`, Ergebnis `nacht/zacken.json`, 319 Karten): 1.060 von 7.304 Routen auf 180 Karten haben eine verdächtige Stelle. Das ist eine Obergrenze, echte Umwege sind dabei. Umgekehrt findet die Suche Zacken nicht, die nahe an einem Wegpunkt liegen (INXS an der Spitzkoppe). Die Suche erst daran nachstellen. Am meisten: Mont Blanc 83, Everest 52, Eiger 50, Fitz Roy 43, K2 35.
- Zum Schluss einmal `nachbar.py eintragen` für alle Karten (2.1, 2.3 und 2.5 fehlen die neuen Nachbarn).
- Basislager Malana (139.1) und Manalsu (140.1) stehen am Rand 600 bis 1.000 m zu hoch.

## Stand (25.12.2026, vormittags)

- [x] Wetter: 24 neue Zonen aus Messdaten (`werkzeug/wetterzonen_neu.py`), alle 975 Ziele der Karten haben eine Zone. Prüfungen Wetter 18 von 18 grün.
- [x] 16 fehlende Ziele: acht standen mit anderer Schreibweise da, acht sind neu in der Liste.
- [x] Hakenwerte in der Recherche: 273 Abschnitte nannten die Zahl der Haken statt der Stufe 0 bis 4, berichtigt (Regel nach A-Grad, sonst Art der Stelle). In die Karten kommen sie mit dem Nachtragen der Routen: 05, 74, 81, 88, 99, 104, 108, 113, 125, 130, 199, 248.
- [ ] Bhutan, Hochträger: `Hochtraeger.cs`, Liste `Herkunft`, nach der Coding-Pause.
- [x] Zacken und Pendel im Grundspiel und an den berühmten Bergen, Stand je Karte in `berichte/SCHLUSS_ROUTEN.md`.

## Bilder, Lagen, Orte und Nachbarn (25.12.2026)

- [x] **Leere Rechtecke im Satellitenbild:** alle 320 Karten mit `programm/bild_leer_suchen.py` abgesucht. Neu gebaut sind 118.1 Huayna Potosí (75 km² leer) und 205.1 Mount Lucania (51 km²). Nur das Bild gefüllt an 2.2 K2 und 8.1 Dhaulagiri (schmale Streifen). Sonst sind die dunklen Stellen Seen, Meer und Schatten.
- [x] **Lagen in den alten Karten:** alle Funde aus `BP.md` durchgesehen, Stand je Karte in `berichte/SCHLUSS_LAGEN.md`. El Capitan war neben der Nose wirklich links und rechts vertauscht, 165 Punkte in 34 Routen sind versetzt. In die Karten kommen die Linien mit dem Nachrechnen der Routen.
- [x] **Hütten und Pässe in den Karten:** 1.1, 1.2, 2.2, 3.1, 3.2, 3.3 und 127.1.
- [x] **Nachbarn:** 2.1, 2.3, 2.5, 3.2 und 134.1.
- [x] Nachbarn noch einmal für alle 320 Karten durchgesehen: Bei allen, die sich berühren, sind sie eingetragen. 2.4 mit 2.5 und 134.1 mit 134.2 berühren sich nicht (Streifen ohne Karte dazwischen), dort gibt es nichts einzutragen.
- [ ] 43.1 mit 43.2 und 173.1 mit 173.2 stehen als Nachbarn in der Liste, ihre Gebiete berühren sich aber nicht. Eintragen geht dort nicht. Vorschlag: die Nachbarschaft in `daten/karten.json` streichen.
- [x] Erledigt am 25.12.2026 (`berichte/NACHTRAG_JAHRE_BILDER.md`). 205.1: Der Süden des Bilds stammt aus dem Winter (blaue Schatten), der Norden aus dem Sommer. Man sieht eine Kante. Vorschlag: später mit Sommeraufnahmen neu.
- [ ] 8.1 Dhaulagiri: Unter dem gefüllten Streifen (120 m breit) gilt der Boden der Felder noch als Fels oder Geröll, auch wo Schnee liegt.

## Abschluss (25.12.2026, nachmittags)

- [x] Zacken in Routen, Pendel, Haken: `berichte/SCHLUSS_ROUTEN.md`. Dazu 54 Routen auf 21 Karten mit einem gezeichneten Abstecher neben dem Weg berichtigt (`routen_abstecher.py`), darunter der Südwestpfeiler am Everest (blaue Linie 10). Dort lag kein Wegpunkt, es waren drei übrig gebliebene Punkte der Linie.
- [x] Prüfungen, die nur wegen der neuen Karten rot waren, an die neuen Werte angepasst.
- [x] Etappenblätter für alle Karten neu geschrieben.
- [ ] Offen bleibt, was in `berichte/SCHLUSS_ROUTEN.md` unter „Später nachsehen“ steht.
