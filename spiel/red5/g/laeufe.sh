#!/bin/sh
# Spielt die Saaten $1 bis $2 mit je $3 Klicks in allen vier Einstellungen. Ausgaben in $4.
for n in $(seq $1 $2); do for s in en de; do for e in meter fuss; do
  timeout 600 dotnet spiel/red5/g/lauf/bin/Release/net10.0/lauf.dll . $s $e $n $3 alles $4/${s}_${e}_$n.tsv | cut -c1-200
done; done; done
