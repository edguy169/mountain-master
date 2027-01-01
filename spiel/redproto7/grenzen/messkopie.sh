#!/bin/sh
# Aufruf im Hauptordner des Repos: sh spiel/redproto7/grenzen/messkopie.sh /pfad/zur/kopie
set -e
R=$(pwd); M=$1; mkdir -p $M/spiel
for d in daten massive verfahren referenz konzept; do ln -sfn $R/$d $M/$d; done
for d in oberflaeche fotos; do ln -sfn $R/spiel/$d $M/spiel/$d; done
for d in kern kern.tests texte fenster; do rm -rf $M/spiel/$d; (cd spiel && tar --exclude=bin --exclude=obj -cf - $d) | (cd $M/spiel && tar -xf -); done
mkdir -p $M/spiel/redproto7; rm -rf $M/spiel/redproto7/lauf; (cd spiel/redproto7 && tar --exclude=bin --exclude=obj -cf - lauf) | (cd $M/spiel/redproto7 && tar -xf -)
mkdir -p $M/spiel/kern/obj; cp -r spiel/kern/obj/. $M/spiel/kern/obj/
dotnet run -c Release --project spiel/redproto7/grenzen -- $M/spiel/kern $M/ids.tsv spiel/redproto7/grenzen/ohne.txt
cp spiel/redproto7/grenzen/Vgl.cs.txt $M/spiel/kern/Vgl.cs
sed -i "s/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/" $M/spiel/kern/kern.csproj
rm -rf $M/spiel/kern/obj $M/spiel/kern/bin
dotnet build -c Release $M/spiel/redproto7/lauf/Werkzeug.csproj 2>&1 | grep -E "error|Warn|Elapsed" | head -20
