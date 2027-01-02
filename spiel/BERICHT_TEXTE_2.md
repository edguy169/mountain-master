# Bericht TEXTE 2: Rest vom Prototyp, dann World Mode (02.01.2027)

Auftrag `spiel/AUFTRAG_TEXTE_2.md`. **Punkte 1 bis 3 (Prototyp) sind fertig.** World Mode und Namen laufen.

## 1. Rote Prüfungen

| Prüfung | Was war | Behoben |
|---|---|---|
| `Jedes_Ereignis_bekommt_einen_Satz` | Punkte ohne nennbaren Namen hatten keinen Satz | Drei Sätze ohne Namen |
| `F34_F35_F45` | Aufreißender Himmel bei trübem Wetter | Nur noch bei klarem Himmel |
| `Abenteuer14Tests.Saetze_passen_zu_Gegend` | Sand im Dschungel und im Schnee | Umgeschrieben |
| `F30_F31_F62_Knoepfe_sagen_etwas` | Zweimal derselbe Knopf „Auf besseres Wetter warten“ | Drei Knöpfe: besseres Wetter, bis sich der Schnee gesetzt hat, noch länger warten |
| Fund F27 (um 4 Uhr früh „Ich muss mich hinlegen“) | Sätze über Müdigkeit ohne Bedingung | Nur noch, wenn die Kraft der Grund ist |

Offen und nicht von den Texten: `SaetzeTests.F75_Die_Naechte_sind_ueberall_gleich` (Everest, South Col, 30 und 17). Das ist eine Frage an die Karte oder an die Nächte.

## 2. Rest vom Prototyp

- Allgemeine Texte: rund 90 Sätze neu (Fragen am Berg, Nachrichten im Lager, „es geht langsam“, Sturm, Höhle, Seil). Das übrige Englisch spricht jetzt wie Leute reden.
- Kindheit: rund 160 Sätze neu. Vergleiche und Pointen sind weg, was man dabei lernt, steht noch genauso da.
- **Erst der Treffpunkt, dann allein weiter.** Trennt sich die Gruppe, machen sie zuerst den Treffpunkt aus.
- **Eigene Sätze, wenn der Spieler der Handelnde ist.** Hält er jemanden am Seil, gibt er die Medizin oder wird er vorn abgelöst, steht das jetzt da („Du wirfst dich nach hinten, und das Seil hält ihn“). 50 neue Fassungen. In den Textdateien heißt die Bedingung `"helfer": "du"`, ebenso bei allen anderen Personen.

## 3. Ganz gelesen, mit Karten

Zwei Expeditionen am Everest, dazu Südpol und Grönland von Anfang bis Ende, von der Sahara die ersten 149 und vom Amazonas die ersten 109 Tage. Dafür gibt es jetzt den Befehl `lesen --nur everest --saat 3 --sprache de` in `kern.tests`.

| Gefunden | Geändert |
|---|---|
| „Du bist auf 6.590 m, beim Schuhausziehen ...“ bei jeder Ankunft im Lager | Ein Fehler im Spiel: Alle anderen Fassungen fielen weg, weil das Lager keinen Namen auf der Karte hat. Jetzt kommen alle elf vor |
| „Lager 1, im oberen Westlichen Cwm“ in jedem Satz | Die Lage steht nur noch, wenn das Lager neu oder weg ist |
| „Hinauf geht niemand, Charles ist tot“ stand vor der Nachricht, dass Charles tot ist | Ein Tag im Lager geht jetzt der Reihe nach, zuerst die Nachricht. Der Name kommt nur einmal |
| Streit und Versöhnung derselben zwei am selben Tag | Fällt weg |
| Im Lager 3 kommt die Nachricht, dass Lager 3 weg ist | Kommt nicht mehr, wenn man selbst dort ist |
| „Lager drei“ und „Lager 3“ durcheinander | Immer „Lager 3“ |
| In der Sahara 13 Tagessätze für 200 Tage, immer in derselben Reihenfolge | 114 neue Sätze für Abenteuer, zehn für Ruhetage, und die Reihenfolge wechselt |
| Bei Regen vier Sätze hintereinander, wer alles nass ist | Ein Satz am Tag, wenn möglich über den Spieler |
| Steigeisen schleifen und Handschuhe auswringen in der Wüste | Umgeschrieben |
