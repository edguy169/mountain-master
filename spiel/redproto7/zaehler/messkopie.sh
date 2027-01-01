#!/bin/sh
# Aufruf im Hauptordner des Repos: sh spiel/redproto7/zaehler/messkopie.sh /pfad/zur/kopie
set -e
R=$(pwd); M=$1; mkdir -p $M/spiel
for d in daten massive verfahren referenz konzept; do ln -sfn $R/$d $M/$d; done
for d in oberflaeche fotos; do ln -sfn $R/spiel/$d $M/spiel/$d; done
for d in kern kern.tests texte fenster; do rm -rf $M/spiel/$d; (cd spiel && tar --exclude=bin --exclude=obj -cf - $d) | (cd $M/spiel && tar -xf -); done
mkdir -p $M/spiel/redproto7; rm -rf $M/spiel/redproto7/lauf; (cd spiel/redproto7 && tar --exclude=bin --exclude=obj -cf - lauf) | (cd $M/spiel/redproto7 && tar -xf -)
dotnet run -c Release --project spiel/redproto7/zaehler -- $M/spiel/kern spiel/redproto7/zaehler/stellen.tsv > $M/ohne.txt
cp spiel/redproto7/zaehler/Zaehl.cs.txt $M/spiel/kern/Zaehl.cs
cp spiel/redproto7/zaehler/Bestand.cs.txt $M/spiel/kern/Bestand.cs
cp spiel/redproto7/zaehler/Bilanz.cs.txt $M/spiel/redproto7/lauf/Bilanz.cs
sed -i 's/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/' $M/spiel/kern/kern.csproj
sed -i 's|    case "gleich":|    case "bilanz": Bilanz.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), args[4]); return 0;\n&|' $M/spiel/redproto7/lauf/Program.cs
sed -i 's|    public LadeBericht Starte(string? gegend = null)$|&|; /public LadeBericht Starte(string? gegend = null)/{n;s/{/{ Zaehl.Kern = this;/}' $M/spiel/kern/Spielkern.cs
grep -q "Zaehl.Kern = this" $M/spiel/kern/Spielkern.cs || echo "KERN NICHT GESETZT"
dotnet build -c Release $M/spiel/redproto7/lauf/Werkzeug.csproj 2>&1 | grep -E " error |rror\(s\)" | sort -u | head -8
