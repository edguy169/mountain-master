#!/bin/bash
# Baut das Prüfprogramm "Wm" außerhalb des Projekts: ./bauen.sh [Ziel]. Aufruf im Hauptordner: dotnet <Ziel>/bin/Wm.dll <was>, mit MM_KARTEN
set -e
REPO=$(cd "$(dirname "$0")/../../.." && pwd); Z=${1:-/home/claude/work/wm}
rm -rf $Z; mkdir -p $Z/spiel/wm; cp -r $REPO/spiel/kern $REPO/spiel/kern.tests $REPO/spiel/fenster $Z/spiel/; rm -rf $Z/spiel/kern/{bin,obj} $Z/spiel/kern.tests/{bin,obj}
cp $REPO/spiel/redwm/b/wm/{Wm.csproj,*.cs} $Z/spiel/wm/
# Nur in der Kopie: die eigene Figur lässt sich nach dem Bauen der Welt abschalten (Prüfer 4)
sed -i "s/public int Spieler { get; }/public int Spieler { get; set; }/" $Z/spiel/kern/Karriere/Geruest/Karrierewelt.cs
dotnet build -c Release $Z/spiel/wm -o $Z/bin 2>&1 | grep -E " error |Warn" | head -20
