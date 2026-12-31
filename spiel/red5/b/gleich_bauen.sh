#!/bin/bash
# Baut das Pruefprogramm "Gleich" ausserhalb des Projekts. Aufruf danach: dotnet /home/claude/work/g/bin/Gleich.dll <was> (im Hauptordner, mit MM_KARTEN)
set -e
REPO=$(cd "$(dirname "$0")/../../.." && pwd); Z=${1:-/home/claude/work/g}
rm -rf $Z; mkdir -p $Z/spiel/gleich; cp -r $REPO/spiel/kern $REPO/spiel/kern.tests $REPO/spiel/fenster $Z/spiel/; rm -rf $Z/spiel/kern/{bin,obj} $Z/spiel/kern.tests/{bin,obj}
cp $REPO/spiel/red5/b/gleich/{Gleich.csproj,*.cs} $Z/spiel/gleich/
dotnet build -c Release $Z/spiel/gleich -o $Z/bin 2>&1 | grep -E " error |Elapsed|Warn" | head -20
