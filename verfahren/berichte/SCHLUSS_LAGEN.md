# Schlussprüfung, Lagen in der Recherche

Berichtigt ist nur die Recherche (`recherche/`). Die Karten ziehen danach nach, Routen mit `routen_nachtragen.py`, Hütten und Orte am Ende in einem Durchgang. **fertig** heißt, die Routen dieser Karte dürfen gerechnet werden.

| Karte | Stand | Was |
|---|---|---|
| 3.2 Eiger, Mönch, Jungfrau (06) | fertig | 101 Punkte in 77 Routen, 39 Hütten und Pässe, nach OpenStreetMap. Rottalsattel und Südostgrat der Jungfrau sind dabei |
| 3.3 Blüemlisalp (303) | fertig | 20 Punkte in 18 Routen, Hütten und Pässe dazu. Im Probelauf fanden Wildstrubel (von der Wildstrubelhütte) und Wildhorn Normalweg von Süden keinen Platz für ihre schwerste Stelle |
| 3.1 Mont Blanc (05) | fertig | Aiguille du Peigne, Normalweg: Brèche und Block lagen auf der Nordwestseite, jetzt am Südwestgrat (3 Routen, geschätzt). Col des Dômes 330 m gerückt (3 Routen). Brèche de Blaitière, Col supérieur du Plan und Col du Mont Maudit angesehen und gelassen, die Landkarte meint andere Stellen oder die Höhe passt |
| 3.4 Matterhorn (07) | fertig | Nichts falsch. Die Meldung am Breithorn stimmt nicht, der Weg kommt wirklich von Westen |
| 1.1 Everest (01) | fertig | Sherpani Col und Mera La nach der Landkarte (5 Routen). Lingtren Nordwand und Cholatse Nordostwand liefen auf der falschen Seite, je ein Punkt in der Wand dazu (geschätzt). Chamlang Nordsporn stimmt, der Versuch endete am Wandfuß |
| 2.2 K2 (03) | fertig | Negrotto-Sattel 690 m gerückt (Magic Line). Der Versuch von 1902 liegt richtig auf dem Nordostgrat |
| 6.1 Fitz Roy und Cerro Torre (10) | fertig | Nichts geändert. Die gemeldeten Versuche enden unter der Wand, Cumbre Sur und Cresta Sur beginnen wirklich in der Westwand, bei den Türmen liegen die Punkte zu eng für die Messung |
| 5.1 Yosemite (09) | fertig | El Capitan: 165 Punkte in 34 Routen neben der Nose versetzt, im Mittel 35 m. Oben waren links und rechts wirklich vertauscht, siehe unten. Mount Watkins, Northwest Face: Lage bleibt geschätzt |
| 4.2 Drei Zinnen (08) | fertig | Nichts falsch |
| 27.1 Écrins (33) | fertig | Nichts falsch, die Meldung an der Aiguille Dibona misst den Zustieg mit |
| 23.1 Rax | fertig | Keine Funde |
| 1.2 Cho Oyu (02) | fertig | Nangpa La lag 7,3 km falsch (Versuch 1952) |
| 127.1 Manaslu (101) | fertig | Naike-Col 590 m gerückt (4 Routen) |
| 10.1 Denali, 24.1 Ortler und Brenta, 25.1 Bernina, 38 Whitney und Temple Crag, Combin (3.1, 3.4) | fertig | Hütten und Pässe stimmten in den Karten schon, jetzt auch in der Recherche (Silverthrone Col, Chamanna Coaz, Whitney Russell Col, Winchell Col, Col d’Amiante). Campanile Basso: Punkte zu eng für die Messung, bleibt. Piz Morteratsch: der Grat kommt wirklich von der Fuorcla Prievlusa |

## Lagen stehen auch in den Konfigs

Bei 6.584 von 9.153 Routen liegt die Karte anders als die rohe Recherche, weil die Berichtigung in der Konfig steht (`wegpunkte_berichtigt`, `massiv_05_wege.json`, `wegpunkte_*.json` und andere). Wer Routen neu rechnet, muss sie über `programm/recherche.py` holen, sonst rutschen sie auf die alte Lage zurück. Wo beides da ist, sind beide berichtigt.

## El Capitan, links und rechts

Die Punkte waren als Abstand zur Nose am Wandfuß angegeben und senkrecht zur Wand nach oben übertragen. An der vorspringenden Kante laufen diese Linien zusammen und kreuzen sich. Ab rund 1.600 m lagen deshalb Routen von links auf der Kante oder rechts davon (Muir Wall, The Shield, Gray Ledges, Grape Race ab Länge 8, Mediterraneo oben 50 m rechts statt links) und Routen von rechts links davon (New Dawn, Genesis, Tribal Rite, Disorderly Conduct). Jetzt gilt der Abstand entlang der Wand auf der jeweiligen Höhe, die Reihenfolge stimmt auf allen geprüften Höhen. Die Abstände selbst bleiben geschätzt und sind oben kleiner als in Wirklichkeit, weil die Kante im Höhenmodell zu stumpf ist. Die Nose selbst und die Punkte an den Pendeln sind unverändert.
