#!/bin/sh
# Aufruf im Hauptordner des Repos: sh spiel/redproto7/wer/messkopie.sh /pfad/zur/kopie
set -e
R=$(pwd); M=$1; mkdir -p $M/spiel/redproto7
for d in daten massive verfahren referenz konzept; do ln -sfn $R/$d $M/$d; done
for d in oberflaeche fotos; do ln -sfn $R/spiel/$d $M/spiel/$d; done
for d in kern kern.tests texte fenster; do rm -rf $M/spiel/$d; (cd spiel && tar --exclude=bin --exclude=obj -cf - $d) | (cd $M/spiel && tar -xf -); done
rm -rf $M/spiel/redproto7/lauf; (cd spiel/redproto7 && tar --exclude=bin --exclude=obj -cf - lauf) | (cd $M/spiel/redproto7 && tar -xf -)
mkdir -p $M/spiel/kern/obj; cp -r spiel/kern/obj/Release $M/spiel/kern/obj/ 2>/dev/null || true
dotnet run -c Release --project spiel/redproto7/wer -- $M/spiel/kern $M/stellen.tsv umbauen | head -1
rm -rf $M/spiel/kern/obj
cp spiel/redproto7/lauf/WerDa.cs.txt $M/spiel/kern/WerDa.cs
cp spiel/redproto7/lauf/Spiele.cs.txt $M/spiel/redproto7/lauf/Spiele.cs
sed -i 's/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/' $M/spiel/kern/kern.csproj
sed -i 's|    case "gleich":|    case "spiele": Spiele.Wild = args.Length > 4 \&\& args[4] == "wild"; Spiele.Hart = Spiele.Wild \|\| args.Length > 4 \&\& args[4] == "hart"; Spiele.Lauf(args[1], int.Parse(args[2]), int.Parse(args[3]), args.Length > 4); return 0;\n&|' $M/spiel/redproto7/lauf/Program.cs
dotnet build -c Release $M/spiel/redproto7/lauf/Werkzeug.csproj 2>&1 | grep -E " error |rror\(s\)" | sort -u | head -8
