# Bericht FIX-13 Teil A, Am Berg entscheiden und Abstieg

Stand 01.01.2027. Auftrag `spiel/AUFTRAG_FIX13.md`, Funde aus `spiel/RED5_FUNDE.md`, dazu Punkt 50 der Merkliste. Chat WM-ZEIT.

## Kurz gesagt

- **Alle 33 Funde sind behoben oder mit Beleg abgehakt.** Abgehakt ohne Änderung sind 50 und 58, schon durch FIX-12 behoben war ein Teil von 4, 35 und 60.
- **Umkehren heißt umkehren.** Weigert sich jemand, wird vorher gefragt.
- **Jeder Abstieg kommt aus einer einzigen Rechnung,** für alle Routen und alle Teams. Er endet im Tal oder dort, wo man losging.
- **Gipfel und Route werden getrennt gewertet.** Endet die Route knapp daneben, geht man das Stück noch hinauf.
- **Vier Fragen** stehen am Ende. Der Vorschlag ist jeweils schon eingebaut.

## Die Funde

| Nr. | Stand | Was der Spieler jetzt sieht | Wo noch gefunden | Prüfung |
|---|---|---|---|---|
| 1 | Behoben | „Umkehren“ gilt für ihn immer. Weigern sich die anderen, kommt vorher die Frage, ob er mit ihnen geht oder allein umkehrt | Auch beim Abstieg, und die Rückfrage ging beim Speichern verloren | `Fix13Tests.Wer_umkehren_waehlt`, `Was_der_Spieler_waehlt`, `Fix13KnoepfeTests.Umkehren_ueber_den_Knopf` |
| 3 | Behoben | Auch eine gekürzte oder gemalte Route führt beim Abstieg hinunter, nicht erst hinauf | Routenwechsel unterwegs, andere Teams, Etappenblätter der fernen Berge | `Fix13WegeTests`, dazu alle Routen und 418 neue Linien (unten) |
| 4 | Zum Teil schon behoben (FIX-12), Rest behoben | Wer allein ein Seil dabeihat, sichert sich in steilem, schwerem Gelände immer, auch der Beste | Die schnelle Rechnung für ferne Touren | `Fix13Tests.Allein_mit_Seil`, `Fix13RestTests.Auch_der_Beste` |
| 7 | Behoben | Wer sich trennt, behält Umkehrzeit, halbe Rationen, Ziel und alles andere | Abenteuer | `Fix13Tests.Wer_sich_trennt`, `Auch_im_Abenteuer` |
| 10 | Behoben | Beim Überspringen schläft und entscheidet seine Gruppe wie jede andere | Nachtplan nach dem Laden | `Fix13Tests.Uebersprungen_ist_die_Tour_dieselbe` |
| 13 | Behoben | Im Abenteuer haben alle Gruppen dieselbe Auswahl, auch beim Wasser | Zwei Stellen | Messung vorher und nachher, siehe unten |
| 14 | Behoben | Hört die Route weit unter dem Gipfel auf, steht im Bericht „Ende der Route“, und gewertet wird nur die Route | Expedition, ferne Touren, Rekorde | `Fix13WegeTests.Weit_unter_dem_Gipfel`, `Fix13KnoepfeTests.Die_Nose` |
| 15 | Behoben | Endet die Route knapp neben dem Gipfel, geht man das Stück noch hinauf, war oben und bekommt das Ansehen | Gipfel ohne Wert, weil die Höhe nicht passte. Jetzt hat jedes Ziel einen Wert | `Fix13WegeTests.Knapp_neben_dem_Gipfel`, `Das_Stueck_zum_Gipfel_uebersteht` |
| 21 | Behoben | Nach der Nose geht es über die East Ledges ins Tal, nach der Eiger-Nordwand über die Westflanke zur Bahn | Alle Wände mit leichtem Weg | `Fix13WegeTests.Vom_El_Capitan`, `Eiger_Abstieg` |
| 23 | Behoben | Vor jeder langen Pause wird gefragt. Kein Klick kostet mehr ungefragt Tage | Nach jedem Zusammenbruch | `Fix13KleineTests.Vor_langen_Pausen` |
| 25 | Behoben | Allein ohne Seil geht es los, wenn es dämmert | Gilt für alle Teams | `Fix13KleineTests.Allein_ohne_Seil_beginnt` |
| 35 | Tour schon behoben (FIX-12), Expedition behoben | Auch auf der Expedition lernt man, was neben dem Weg liegt | Beim Tragen eines Verletzten fehlt es noch, das liegt im Ordner der Bergrettung (Anfrage an S4c) | `Fix13RestTests.Auf_der_Expedition_lernt_man` |
| 38 | Behoben | Wollen die anderen wegen Essen oder Krankheit umkehren, ist das ihr Rat, er wird gefragt | Tote und Kranke in der Gruppe | `Fix13Tests.Was_der_Spieler_waehlt` |
| 47 | Behoben | Auch auf Expedition und Abenteuer gehen Handschuhe und Brillen verloren, mit Folgen für Finger und Augen. Man wärmt sich dort auch die Füße | Ersatz im Basislager und im Dorf | `Fix13KleineTests.Verloren_wird_ueberall`, `Auch_am_Pol` |
| 48 | Behoben | Zur Umkehrzeit rät die eigene Figur, was abgemacht ist | „Bei Gefahr fragen“ und Überspringen | `Fix13Tests.Zur_Umkehrzeit` |
| 49 | Behoben | Wer heim will, vergleicht den ganzen Weg zurück mit dem ganzen Weg oben drüber und nimmt den sichereren | Siehe Messung 49 | Messung |
| 50 | Mit Beleg abgehakt | Nichts geändert | Siehe Messung 50 | Messung |
| 51 | Behoben | Kurz über dem Start gehen sie heim, statt tagelang zu warten | | `Fix13KleineTests.Angeboten_wird_nur` |
| 52 | Behoben | Andere Seilschaften gehen vormittags weiter, wenn es sich bei Tag ausgeht | | `Fix13RestTests.Vormittags` |
| 54 | Behoben | Unten an Straße oder Bahn ist die Tour zu Ende, auch wenn sie woanders begann | Andere Teams, ferne Touren, geladene Spielstände | `Fix13WegeTests`, `EreignisTests` |
| 58 | Mit Beleg abgehakt | Fixseile verlangt die Packliste nur im Expeditionsstil, und dort legt sie, wer den Weg vorbereitet | Frage 2 | `Fix13RestTests.Fixseile` |
| 60 | Tour schon behoben (FIX-12), Rest behoben | Auch auf Expedition und Abenteuer hilft man zuerst, der Schreck kommt am Abend oder am nächsten Morgen | Unfälle in der Nacht | `Fix13RestTests.Der_Schreck` |
| 63 | Behoben | Der Satz nennt die abgemachte Zeit | Beide genannten Stellen | `Fix13Tests.Zur_Umkehrzeit` |
| 68 | Behoben | Am Haken hochziehen gibt es nur, wo es frei wirklich schwer ist | | `Fix13KleineTests.Haken_nur` |
| 78 | Behoben | Es heißt „kurz bleiben“ und „eine Weile bleiben“ | | über die Knöpfe gesehen |
| 79 | Behoben | „Biwak bis morgen“ erst gegen Abend oder wenn jemand am Ende ist | | `Fix13KleineTests.Angeboten_wird_nur` |
| 85 | Behoben | „Halbe Rationen“ nur, solange etwas da ist | | `Fix13KleineTests.Halbe_Rationen` |
| 101 | Behoben | Der Satz sagt jetzt, was gemeint ist: Zurück wäre schlimmer als weiter | | Text |
| 103 | Behoben | An einem Grenzberg kommt die Rettung von der Seite, auf der man ist | Auch die Expedition | `Fix13KleineTests.Die_Rettung` |
| 107 | Behoben | „Daran arbeiten sie noch ungefähr N Tage. Ruhetage und schlechtes Wetter kommen dazu“ | | Text |
| 108 | Behoben | Erzählt wird nach der Uhr | Tour, Expedition, Abenteuer | `Fix13RestTests.Erzaehlt_wird` |
| 109 | Behoben | Jeder Berg hat das Wetter seiner eigenen Gegend | 20 Karten, auch nach dem Laden und auf fernen Touren | `Fix13KleineTests.Das_Wetter` |
| 113 | Behoben | Kein „du bist an der Hütte“ beim Losgehen | | `Fix13KleineTests.Angeboten_wird_nur` |

## Alle Abstiege

(Zahlen folgen, Zwischenstand)

## Gipfel oder Route, einmal durchgezählt

(Zahlen folgen, Zwischenstand)

## Messungen

(Zahlen folgen, Zwischenstand)

## Alle Stellen, die nach dem Spieler fragen

Ich habe jede Stelle im Kern angesehen, die wissen will, ob der Spieler dabei ist. Entschieden wird jetzt überall danach, ob er hier gerade gefragt wird. Wird er es nicht, entscheidet seine Figur wie jede andere.

- **Geändert:** Übernachten, Umkehren, Umkehrzeit, Essen knapp, Wasser und Auswahl im Abenteuer, Nachtplan.
- **Bleibt so:** Stellen, die nur erzählen, speichern oder eine Frage stellen. Und solche, an denen er vorher auf einer Seite gefragt wird, zum Beispiel ob man sich die Route erst ansieht oder wer auf der Expedition was tut.
- **Bei der Bergrettung** (S4c) nur gelesen, dort wird schon so gefragt.

## Über die echten Knöpfe gespielt

(Zahlen folgen, Zwischenstand)

## Offen und weitergegeben

Alles steht in `spiel/BRUECKE.md`.

- **S6:** Der Auftrag sagt, wer beim Alleingang eine andere Zeit will, stellt sie ein. Der Kern kann das, auf der Seite fehlt noch die Zeile dafür.
- **S4c:** Wer einen Verletzten trägt, lernt nur den Weg, nicht was daneben liegt. Und dem Ereignis „ausgegraben“ fehlt ein Satz, deshalb ist eine Textprüfung rot.
- **P323 im Konzept** muss noch angepasst werden. Vorschlag für den Inhalt: Eine Tour endet unten im Tal, an Straße, Bahn oder Ort, auf dem sinnvollen Weg, oder dort, wo man losging, wenn das kaum länger ist. Die Heimfahrt ist ein Satz. Ich habe das Konzept nicht selbst geändert.

## Fragen

1. **Oben drüber statt zurück (Fund 49).** Wer hoch in der Wand umkehren will, geht jetzt über den Gipfel, wenn der ganze Weg so sicherer ist. Als Spieler bekommst du das als Rat, und drückst du auf umkehren, kehrst du um. Vorschlag: so lassen.
2. **Fixseile (Fund 58).** Auf Touren ohne Lager gibt es keine, nur auf Expeditionen. Der Fund schlug vor, sie überall als Wahl anzubieten. Vorschlag: so lassen, weil man Seile nur hängen lässt, wenn man denselben Weg öfter geht.
3. **Wann ist es knapp neben dem Gipfel?** Zu Fuß höchstens 250 m höher und 1 km weit, kletternd eine Seillänge. Vorschlag: so lassen.
4. **Zurück zum Start oder ins nächste Tal?** Sie gehen zum Ausgangspunkt zurück, wenn das höchstens ein Viertel mehr kostet. Vorschlag: so lassen.

Alle neuen Zahlen stehen als Startwert in `spiel/ZAHLEN_OFFEN.md`. Geeicht wurde nichts.
