#!/bin/bash
# Baut eine Kopie des Spiels mit Zaehlern in spiel/kern/Karriere und dazu das Pruefprogramm Wm. Aufruf: ./zaehler_bauen.sh [Ziel]
set -e
ZIEL=${1:-/home/claude/work/inst}; REPO=$(cd "$(dirname "$0")/../../.." && pwd); Z=/home/claude/work/zaehler-bin
dotnet build -c Release -o $Z "$REPO/spiel/redwm/b/zaehler" >/dev/null
rm -f $ZIEL.aus; touch $ZIEL.aus
for runde in 1 2 3 4 5 6 7 8 9 10; do
  rm -rf $ZIEL; mkdir -p $ZIEL/spiel/wm
  cp -r $REPO/spiel/kern $REPO/spiel/kern.tests $REPO/spiel/fenster $ZIEL/spiel/; rm -rf $ZIEL/spiel/kern/{bin,obj} $ZIEL/spiel/kern.tests/{bin,obj}
  cp $REPO/spiel/redwm/b/wm/{Wm.csproj,*.cs} $ZIEL/spiel/wm/
  sed -i "s/public int Spieler { get; }/public int Spieler { get; set; }/" $ZIEL/spiel/kern/Karriere/Geruest/Karrierewelt.cs
  sed -i 's/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/' $ZIEL/spiel/kern/kern.csproj
  $Z/Zaehler $ZIEL/spiel/kern $ZIEL.liste.tsv $ZIEL.aus
  if dotnet build -c Release $ZIEL/spiel/wm -o $ZIEL/bin > $ZIEL.build.log 2>&1; then echo "gebaut in Runde $runde"; exit 0; fi
  grep -oE "$ZIEL/spiel/kern/[^(]+\([0-9]+,[0-9]+\): error" $ZIEL.build.log | sort -u | while IFS= read -r l; do
    f=${l%%(*}; z=${l#*(}; z=${z%%,*}; sed -n "${z}p" "$f" | grep -oE "__M\.[A-Z](<[^(]*>)?\([0-9]+" | grep -oE "[0-9]+$" >> $ZIEL.aus || true; done
  sort -un -o $ZIEL.aus $ZIEL.aus; echo "Runde $runde: $(wc -l < $ZIEL.aus) ausgelassen, $(grep -c ' error ' $ZIEL.build.log) Fehler"
done
exit 1
