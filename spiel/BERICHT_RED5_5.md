# Bericht Prüfer 5 (Verstand)

Zwischenstand. Die Seite für den Auftraggeber kommt ganz nach oben, wenn alle Arten durch sind.

Prüfprogramm: `spiel/red5/e/Lauf` (ändert nichts am Spiel). Einmal bauen:
`export MM_KARTEN=<Karten>; dotnet build -c Release spiel/red5/e/Lauf`, danach
`L=spiel/red5/e/Lauf/bin/Release/net10.0/Lauf.dll`.

## Funde

### E1. Wer weit unter dem Gipfel aufhört, hat den Berg trotzdem bestiegen
- Art 27 und 12. Schwere A.
- **Was der Spieler erlebt:** Er wählt eine kurze Route, die weit unter dem Gipfel endet. Oben heißt es „Du warst oben“, und Ansehen und Ruhm zählen für den ganzen Berg.
- **Nachstellen:**
  - `dotnet $L tour --karte massiv_06_eiger_moench_jungfrau --route MM_NEU_EIGER_ROTSTOCK_KLETTERSTEIG --wer FelsBigWall --stufe 6 --jahr 2005 --saat 2`
    Ein Klettersteig, Ende bei 2680 m. Wertung: **Eiger 3967 m**, Ansehen 43.
  - `dotnet $L kurz --karte massiv_14_denali --route ROUTE_DENALI_RIDGE_OF_NO_RETURN --wer Hoehe --stufe 8 --jahr 2000 --zahl 12 --wertung`
    Ende 1599 m unter dem Gipfel. Wertung: **Denali 6190 m**, Ansehen 44, bei Saat 1 und 12 Ruhm 20.
  - `dotnet $L kurz --karte massiv_12_dhaulagiri --route ROUTE_DHAULAGIRI_I_SOUTHEAST_RIDGE_AMERICAN_1973_OBJECTIVE --wer Hoehe --stufe 8 --jahr 2000 --monat 5 --zahl 16 --wertung`
    Saat 15: Ende 1619 m unter dem Gipfel, in der Wand. Wertung: **Dhaulagiri I 8167 m**, Ansehen 250.
  - Ebenso Eiger `ROUTE_EIGER_NORTH_FACE_KNEZ_ROUTE` und `..._YETI` (enden in der Wand, Wertung Eiger 3967 m).
- **Erwartet:** Konzept beim Absatz „Routen, die in der Wand enden“ (P340): Sie zählen als Route, bringen aber keinen Gipfel.
- **Bekommen:** Gipfel in der Wertung, am Berg „You are up“, im Bericht „Du warst oben und bist wieder unten“.
- **Ursache:** `kern/Wert/Tourwertung.cs` (Ankunft aus dem Routenende: `An(...)` und `Geplant(...)` setzen immer den Gipfel des Routenziels ein, auch wenn die Route in der Wand endet). `kern/Entscheiden/Bergtour.cs` `Angekommen` setzt „oben“ für jedes Routenende. Die Angabe `endet_unter_gipfel` aus den Karten liest das Spiel nirgends (`kern/Daten/Massiv.cs`).
- **Wo noch:** 6718 wählbare Routen mit Linie. 386 enden mehr als 250 m unter dem Gipfel ihres Berges (852 mehr als 100 m, 106 mehr als 500 m, 24 mehr als 1000 m). Liste: `spiel/red5/e/routen_unter_gipfel.txt`. Das Spiel selbst hält von den 386 nur 57 für „in der Wand“, 313 für ein normales Ende oben, 16 für einen Gipfel. Die Karten markieren 342 der wählbaren Routen mit mehr als 250 m Abstand als „endet unter dem Gipfel“. Ein kleiner Teil der Liste kann richtig sein (Vorgipfel, Überschreitung).
- **Vorschlag:** Endet eine Route deutlich unter dem Gipfel, gilt dieselbe Regel wie bei Routen in der Wand: Route ja, Gipfel nein, Text „Ende der Route“. Ob sie das tut, steht schon in den Karten.
- Nicht geprüft: Karriere.

## Art 27 Eingangsdaten
(in Arbeit)
