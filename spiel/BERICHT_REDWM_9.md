# RED World Mode mit Seiten, Prüfer 9 (Oberfläche)

Zwischenbericht vom 1. Januar 2027, 23:55 Uhr. Die Prüfung läuft noch. Stand des Spiels: `redwm`, 307b44a2.

## In einfachen Worten

Bisher gefunden und nachgestellt sind fünf Fehler. Am schwersten wiegt der erste: Vor dem Losgehen zur Pumori steht "7 Tage zu Fuß", danach dauert der Marsch bis zum 1. Mai, also 27 Tage.

Noch nicht fertig sind alle acht Listen. Die Zahlen dazu kommen am Ende.

## Funde

### F1, Art 9 (falsche Zahl), Schwere A: Anmarsch 7 Tage angekündigt, 27 Tage gelaufen
- **Was der Spieler erlebt:** Auf der Reiseseite steht "On foot from here: 7 days". Nach "Start walking" steht "You arrive on Friday, 1 May 1964". Heute ist der 4. April, das sind 27 Tage. Start ist Banepa, nicht Lukla.
- **Nachstellen:** `!karriere expedition` (Pumori 1964), Saat 1, Seite Trip. Bild `redwm9/bilder/F02_anmarsch_7_tage.jpg`.
- **Erwartet:** Dieselbe Zahl und derselbe Weg. Wer den Flug zum Berg bezahlt, fliegt auch.
- **Bekommen:** 7 Tage angezeigt, 27 Tage Marsch. Auch "At the mountain 4 April to 2 June" stimmt dann nicht.
- **Ursache:** `Zeit/ZeitthemaReisen.cs` (`Plan`) wählt ab 1964 den Flug nach Lukla (7 Tage, Preis inbegriffen). `Expeditionen/Marschieren.cs` fragt `Anmarsch(ziel, jahr)` ohne Flug und geht ab Banepa.
- **Wo noch:** jedes Ziel mit `flug` in `daten/anmarsch.json`, ab dem Jahr des Flugs. `FahrtSeite.cs` ("Walk in") und `LeitenSeite.cs` rechnen ebenfalls ohne Flug.
- **Hinweis:** Teil D (Reiseart selbst wählen) berührt das, beschreibt diesen Widerspruch aber nicht.
- **Vorschlag:** Die Wahl aus `Plan` an der Fahrt speichern. Marsch und alle Seiten nehmen genau diese.

### F2, Art 7 (Anzeige), Schwere B: Auswahl "Route" ist zusammengequetscht
- **Was der Spieler erlebt:** Beim Planen steht der Routenname in vier Zeilen in einem winzigen Kasten, die letzte Zeile ist abgeschnitten.
- **Nachstellen:** `!karriere tour`, Planning, New plan, Matterhorn. Bild `redwm9/bilder/F01_route_gequetscht.jpg`.
- **Erwartet:** Der Name ist ganz lesbar.
- **Bekommen:** "North Face, Schmid Route" abgeschnitten.
- **Ursache:** Knopf "Routes in 3D" und der Grund "You are already on your way." stehen in derselben Zeile und nehmen den Platz.
- **Wo noch:** wird noch geprüft (andere Größen, Deutsch, lange Namen).
- **Vorschlag:** Den Grund unter die Zeile setzen.

### F3, Art 18 (Grund), Schwere C: "Du kannst nicht so lange weg", obwohl Urlaub geht
- **Was der Spieler erlebt:** Unter "What Anton thinks" steht "You cannot be away that long.", in derselben Ansicht "Time off: You can go". Der wahre Grund ist die laufende Tour.
- **Nachstellen:** `!karriere tour`, Planning, New plan, Matterhorn (oder Eiger). Bild `redwm9/bilder/F05_cannot_be_away.jpg`. Ab Juni verschwindet der Satz.
- **Erwartet:** "Du bist dann schon unterwegs", wie beim Knopf.
- **Ursache:** `Planung/PlanungSpieler.cs:92` wirft "Fahrt nicht frei" und "darf nicht fehlen" in denselben Grund.
- **Wo noch:** jede neue Planung während einer Fahrt. Bei Familie oder Hobbykletterern derselbe Satz ist Verdacht, noch nicht nachgestellt.
- **Vorschlag:** Zwei Gründe, zwei Sätze. Als ersten Termin einen nach der Rückkehr vorschlagen.

### F4, Art 9, Schwere C: "Du hast nichts geplant" mitten in der Tour
- **Was der Spieler erlebt:** Zuhause steht "You have nothing planned." mit Knopf "Plan a trip", darunter die Woche voll mit "Matterhorn".
- **Nachstellen:** `!karriere tour`, Home. Bild `redwm9/bilder/F04_nichts_geplant.jpg`.
- **Ursache:** `Geruest/Fahrten.cs:94` (`Naechste`) zählt nur geplante Fahrten, nicht die laufende.
- **Vorschlag:** Während einer Fahrt die laufende Fahrt zeigen.

### F5, Art 9, Schwere C: Lebensgeschichte "Alles" ist leer, "Tagebuch" hat 9 Einträge
- **Was der Spieler erlebt:** Climbers, eigenes Profil, History: "Everything" sagt "Nothing here yet.". Der Reiter "Diary" daneben zeigt 9 Einträge.
- **Nachstellen:** `!karriere expedition`, eigenes Profil, History, nacheinander Everything und Diary.
- **Ursache:** `Seiten/Karriere/PersonGeschichte.cs:55-70`: "Everything" enthält das Tagebuch nicht.
- **Wo noch:** nur das eigene Profil (nur dort gibt es "Diary").
- **Vorschlag:** "Everything" zeigt auch das Tagebuch.

## Noch nicht nachgeprüft
- Blasse Schrift "Pay back in" und "Amount" im Kreditfenster (`redwm9/bilder/F03_kredit_schrift.jpg`).
- Zeitknöpfe am Berg grau ohne Grund.
- "9490 M" ohne Tausenderzeichen in "What happened".
