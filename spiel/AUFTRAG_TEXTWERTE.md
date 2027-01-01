# Auftrag TEXTWERTE, das Spiel gibt den Texten mit, was es weiß (01.01.2027, freigegeben, Chat S4c)

Vorarbeit für die neuen Texte. Geschrieben werden sie danach vom Chat TEXTE. **Regeln und Zahlen am Berg bleiben gleich:** Dieselbe Tour mit derselben Saat endet vorher und nachher gleich.

1. **Werte mitgeben.** `spiel/TEXTLISTE.md` Teil A bis D Zeile für Zeile. „Wert nachreichen“ (165): Das Ereignis bekommt den Wert aus der Stelle, an der das Spiel ihn rechnet, nicht neu geraten. Reihenfolge nach „Vorrang“ in der Liste.
2. **Erst nachsehen (28).** Gibt es den Wert, mitgeben. Gibt es ihn nicht, in die Liste schreiben, keine neue Regel nur für einen Text.
3. **Orte aus der Karte** (Merkliste 48): Jedes Ereignis am Berg kennt den besten vorhandenen Ort in drei Stufen: Name, Geländeart des eigenen und des nächsten Abschnitts, Gemessenes (Höhe, Meter bis zum nächsten Platz, Meter über dem Partner, links oder rechts, Gipfel gegenüber). Die fertigen Wendungen (wo, wohin, von wo, darüber, darunter) liest es aus einer Datei, in der beide Sprachen stehen. Die Form dafür baust du, mit den Beispielen aus `spiel/TEXTPROBEN_2.md`. Den Rest füllt TEXTE.
4. **Merken innerhalb einer Tour** (`spiel/TEXTREGELN.md` Abschnitt 10): Ein Text darf verlangen, dass auf dieser Tour vorher etwas Bestimmtes geschah, mit derselben Person, und wie lange es her ist. Wird gespeichert und geladen. Vorbild ist `mit` in `spiel/kern/Bergtexte.cs`.
5. **Höchstens einmal je Tour:** ein Kennzeichen für auffällige Fassungen.
6. **Verluste:** Ein Text kann einen kleinen Verlust auslösen, den das Spiel wirklich abzieht (Hammer, Essen, Brennstoff), aber nur über das, was es dafür schon gibt. Gibt es keinen Weg, in den Bericht, nicht neu erfinden.
7. **Alle bekommen dasselbe:** einzelne Tour, Expedition, Abenteuer und World Mode, soweit dort dieselben Ereignisse laufen.
8. **Verzeichnis für den Schreiber:** `spiel/TEXTWERTE.md`, aus dem Programm erzeugt. Je Ereignis: wann es kommt, wie oft in 1.000 Touren, welche Werte und Bedingungen es hat, welche Werte immer da sind und welche fehlen können.
9. **Prüfung, die jeder Text bestehen muss:** nur bekannte Werte, kein leerer Platzhalter, in jeder vorkommenden Lage passt mindestens eine Fassung.
10. **Alte Texte laufen weiter,** bis die neuen da sind.

**Bericht:** `spiel/BERICHT_TEXTWERTE.md`.
