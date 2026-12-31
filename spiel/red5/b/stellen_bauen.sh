#!/bin/bash
# Baut "Gleich" mit einzeln abschaltbaren Spieler-Abfragen nach /home/claude/work/s
set -e
REPO=$(cd "$(dirname "$0")/../../.." && pwd); Z=${1:-/home/claude/work/s}
rm -rf $Z; mkdir -p $Z/spiel/gleich; cp -r $REPO/spiel/kern $REPO/spiel/kern.tests $REPO/spiel/fenster $Z/spiel/; rm -rf $Z/spiel/kern/{bin,obj} $Z/spiel/kern.tests/{bin,obj}
sed -i 's/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/' $Z/spiel/kern/kern.csproj
python3 -I $REPO/spiel/red5/b/stellen.py $Z/spiel/kern $Z/stellen.tsv
# Stelle 90: diese Abfrage erkennt stellen.py nicht, darum von Hand
sed -i "s/!Von(p.Nummer).M.Spieler \&\& /!MountainMaster.Kern.__S.P(Von(p.Nummer).M.Spieler, 90) \&\& /" $Z/spiel/kern/Leiten/ExpeditionTag.cs
cp $REPO/spiel/red5/b/gleich/{Gleich.csproj,*.cs} $Z/spiel/gleich/
dotnet build -c Release $Z/spiel/gleich -o $Z/bin -p:DefineConstants=STELLEN 2>&1 | grep -E " error |Elapsed" | head -20
