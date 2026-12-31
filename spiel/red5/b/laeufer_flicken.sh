#!/bin/bash
# Macht den Laeufer fuer ganze Touren in einer KOPIE ($1 = Ordner mit kern.tests) so, dass er die Seiten "andere Route" und "kein Packzettel" kennt.
set -e
f="$1/kern.tests/Seiten/GanzeTouren.cs"
sed -i 's|default: throw new PruefungFehlt("Unerwartete Seite " + Hier);|case Seitennamen.Route: case Seitennamen.Linie: Klick("zurueck"); break;\n                default: throw new PruefungFehlt("Unerwartete Seite " + Hier);|' "$f"
sed -i 's|Ist.Gleich(Seitennamen.Packliste, Seite, "Packliste");|if (Seite != Seitennamen.Packliste) { _aus?.WriteLine("    OHNEPACK " + Seite); } else {|; s|Klick("los"); if (Hier == Seitennamen.Frage) Klick("antwort", ("nr", 0));|Klick("los"); if (Hier == Seitennamen.Frage) Klick("antwort", ("nr", 0)); }|' "$f"
