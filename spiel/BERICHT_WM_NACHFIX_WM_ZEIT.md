# Bericht WM-NACHFIX, Chat WM-ZEIT (Ablauf, Tod, Berg, Speichern), 02.01.2027

Auftrag `AUFTRAG_WM_NACHFIX.md`, Zeile 1. Die Nummern nennen den Prüfer.

## Schwere A

| Nummer | Ergebnis | Was jetzt gilt |
|---|---|---|
| 5E N1 Ab April 1965 kommt keine fremde Tour mehr zurück | **behoben** | Wartet ein Team auf eine große Expedition, hält das die anderen nicht mehr an. Alte Spielstände, in denen die Welt schon steht, laufen nach der nächsten fremden Tour von selbst weiter |
| 5B N1 Stand mit laufender Expedition lädt nach neuen Karten nicht | **behoben** | Läuft die Route auf der neuen Karte anders, gilt die neue. Die Lager stehen an der nächsten passenden Stelle. Auch für andere Teams am Berg |
| 5B N2 Nach dem eigenen Tod am Meru tut „Next“ nichts | **behoben** | Neue Linie geklettert, aber niemand auf einem Gipfel: das Spiel wusste nicht, wem die Linie gehört, und blieb hängen. Jetzt gehört sie denen, die sie geklettert sind, und es geht zum Endbild |

## Die übrigen

| Nummer | Ergebnis | Was jetzt gilt |
|---|---|---|
| 5B F17 Tod einen Tag später im Lebenstagebuch | **behoben** | Überall der Tag am Berg |
| 5B F26 Höchster Punkt unter dem Start | **behoben** | Hütten und Lager zählen mit der Höhe, die auch dransteht. Das gilt auch für die Kindheitstouren |
| 5B F43 7 oder 8 Stunden, „7,530 m to go“ | **behoben** | Vor dem ersten Schritt am Gipfeltag steht dieselbe Dauer wie im Lager. Bei den Metern steht jetzt, dass der Weg gemeint ist |
| 5E N5, 5I N38 Knopf „Nach Hause“ tut nichts | **behoben** | Auf dem Heimweg steht „Du bist auf dem Heimweg“ und der Tag der Ankunft, der Knopf ist weg |
| 5E N6 Frage, Woche und Zeile im Krankenhaus | **behoben** | Im Krankenhaus fragt niemand mehr, ob man heim will. Die Zeile dazu steht ganz vorn. In der Woche stehen Krankenhaus und Heimreise, und der Wochenplan sagt, ab wann er wieder gilt |
| 5E N7 Sterben auf dem Weg ins Krankenhaus | **behoben** | Wer sehr schwer verletzt ist und getragen werden muss, hält versorgt 6 Tage durch (Tabelle bei P178). Dauert der Weg bis zur Straße länger, stirbt er. Gilt für alle |
| 5E N10 Zwei Rechnungen für einen Notfall | **behoben** | Suche und Rettung zusammen sind ein Einsatz, dazu kommen nur noch die Flüge. Dass umsonst gerufen wurde, war schon gespeichert |
| 5I F22 Letzter Knopf am Berg abgeschnitten | **behoben** | Die rechte Spalte ist breiter und der Zettel darf höher werden |
| 5I N18 Tabletten sehen gesperrt aus | **behoben** | Heller Rand und weiße Schrift |
| 5I N30 Graue Zeitknöpfe ohne Grund | **behoben** | Statt der Knöpfe steht dort der Grund |
| 5I N31 „Am Berg“ und „Ihr“ beim Abenteuer allein | **behoben** | „Du bist angekommen“ und „Du bist da“ |
| 5I N37 „Go home“ im Fenster tut nichts | **behoben** | Der Tourvorschlag kommt erst, wenn man wieder zuhause ist |
| 5I N39 Langer Ortsname schiebt die Knöpfe hinaus | **behoben** | Der Ort wird gekürzt, die Knöpfe bleiben. Im Krankenhaus steht dort kurz „Im Krankenhaus“ |
| 5I N40 Frage beginnt klein | **behoben** | Gilt für alle Sätze, die mit einem eingesetzten Wort beginnen |

## Fragen, schon so eingebaut

| Frage | Vorschlag, so eingebaut |
|---|---|
| Welche Tage zählen auf dem Weg ins Krankenhaus? | Nur die vom Berg bis zur Straße, höchstens so viele, wie er die Verletzung schon hat |
| Und wer schwer, aber nicht sehr schwer verletzt ist? | Versorgt hält er durch, solange es zu essen gibt. Er stirbt auf dem Weg nicht |

## Was ich nicht nachstellen konnte

Die Spielstände von 5B (`stand_haengt_heimgehen.json`, `stand_chimborazo_basislager.json`, `s7_vor.json`) liegen nicht im Projekt. 5B N1 und N2 sind deshalb mit nachgebauten Lagen geprüft. Bitte lade sie bei 5B noch einmal.

## Feste Prüfungen und Klickprobe

Neu sind `NachfixTests` (4) und in `KrankenhausTests` der Weg ins Krankenhaus. Dazu grün: Notfall, Rettung auf Tour und Expedition, Suche, Ablauf, Tod, Gesundheit, Texte. Die Klickprobe `karriere_krankenhaus` ist neu (Deutsch 1600 mal 900, Englisch 1366 mal 768), dazu liefen eine Tour und eine Expedition durch, alles ohne Fehler. 5I F22 habe ich nur an einer nachgebauten Seite gemessen, nicht an der Eigerroute aus dem Fund.
