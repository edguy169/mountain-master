#!/bin/bash
# Baut eine Kopie des Spiels mit Zaehlern nach $1. Stellen, die dabei nicht bauen, werden ausgelassen.
set -e
ZIEL=${1:-/home/claude/work/inst}; REPO=$(cd "$(dirname "$0")/../../.." && pwd); Z=${ZAEHLER:-/home/claude/work/zaehler-bin}
[ -x $Z/Zaehler ] || dotnet build -c Release -o $Z "$REPO/spiel/red5/b/zaehler" >/dev/null
rm -f $ZIEL.aus; touch $ZIEL.aus
for runde in 1 2 3 4 5 6 7 8; do
  rm -rf $ZIEL; mkdir -p $ZIEL/spiel
  cp -r $REPO/spiel/kern $REPO/spiel/kern.tests $REPO/spiel/fenster $ZIEL/spiel/; rm -rf $ZIEL/spiel/kern/{bin,obj} $ZIEL/spiel/kern.tests/{bin,obj}
  sed -i 's/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/' $ZIEL/spiel/kern/kern.csproj
  "$REPO/spiel/red5/b/laeufer_flicken.sh" $ZIEL/spiel
  $Z/Zaehler $ZIEL/spiel/kern $ZIEL.liste.tsv $ZIEL.aus
  if dotnet build -c Release $ZIEL/spiel/kern.tests -o $ZIEL/bin > $ZIEL.build.log 2>&1; then echo "gebaut in Runde $runde"; exit 0; fi
  # Zeilen mit Fehlern: alle Zaehler in diesen Zeilen auslassen
  grep -oE "$ZIEL/spiel/kern/[^(]+\([0-9]+,[0-9]+\): error" $ZIEL.build.log | sort -u | while IFS= read -r l; do
    f=${l%%(*}; z=${l#*(}; z=${z%%,*}; sed -n "${z}p" "$f" | grep -oE "__M\.[A-Z](<[^(]*>)?\([0-9]+" | grep -oE "[0-9]+$" >> $ZIEL.aus || true; done
  sort -un -o $ZIEL.aus $ZIEL.aus; echo "Runde $runde: $(wc -l < $ZIEL.aus) ausgelassen, $(grep -c ' error ' $ZIEL.build.log) Fehler"
done
exit 1
