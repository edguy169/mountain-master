# FIX-18 Teil B (Chat 5G, 02.01.2027)

## Was jetzt geht

| Punkt | Stand |
|---|---|
| Durch eigene Fehler gescheitert | Wird gemeldet und gelesen, das Vertrauen sinkt. |
| Ein Unglück verhindert | Wird gemeldet, wenn ein Lager getroffen wird, aus dem der Leiter jemanden herausgehalten hat. Das Vertrauen steigt. |
| Aufgabe verpatzt | Wird gemeldet, wenn eine aufgetragene Last nicht ankommt. Das Vertrauen sinkt. |
| Der Leiter redet hinein | Wird gemeldet, wenn dadurch Arbeit liegen bleibt. Das Vertrauen sinkt stark. |
| Hochträger entdeckt | War in der Laufbahn schon eingebaut (samt Frage und Satz). Nichts geändert. |
| Verlassene Zelte | Lawinen und Eis treffen sie wie bewohnte, auch nachts und wenn die Gruppe anderswo ist. |

Die Werte stehen wie im Konzept, neue Zahlen gibt es keine.

## Gut zu wissen

- Beim Durchspielen von acht Expeditionen kam die verpatzte Aufgabe je nach Stand der übrigen Regeln 2 bis 9 mal vor. Die anderen drei Anlässe kamen nicht vor: ein guter Leiter gibt kaum ab, die meisten Fehlschläge enden, weil die Zeit um ist, und ein getroffenes Lager genau am Tag eines Verbots ist selten. Ihre Wirkung ist mit gestellten Lagen geprüft.
- Ein Doppelfehler ist mit weg: Nach einer Expedition zählte „am Wetter gescheitert“ zweimal (Berg und Laufbahn). Jetzt rechnet es nur noch der Berg.
- Steinschlag zerstört nach dem Konzept keine Zelte, auch keine bewohnten. Darum bleibt ein Lager dabei stehen.
- Alte Spielstände laden weiter.

## Fragen mit Vorschlag

1. **Nur bei gutem Leiter selten:** Soll „der Leiter redet hinein“ öfter kommen? Vorschlag: nein, erst beim Eichen ansehen.
2. **Zu spät fertig:** Zählt „die Zeit ist um“ als eigener Fehler des Leiters? Vorschlag: nein, so wie bisher in der Laufbahn.
3. **Aufgabe gut erledigt und Aufgabe zugetraut:** Beide stehen im Konzept mit Werten, am Berg ändern auch sie noch kein Vertrauen. Das stand nicht in diesem Auftrag. Vorschlag: vor dem Eichen mit anschließen, sonst wirken nur die schlechten Seiten.

## Geprüft

Nur die betroffenen Prüfungen. Neu: `kern.tests/Fix18BTests.cs`. Schon vorher rot und nicht von diesem Auftrag: zwei Prüfungen in `Fix15LeiterTests` (Frage am Gipfeltag, beschädigtes Seil nach dem Laden), auch ohne meine Änderungen rot.
