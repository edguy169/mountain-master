#!/bin/sh
# Baut eine Karte des Auftrags G8 mit dem Programm für Klettergärten: sh verfahren/landschaft/g8/bau.sh NN ZAHL_DER_FELSEN [ohneladen]
cd "$(dirname "$0")/../../.."
V=verfahren/landschaft/g8
for o in $V verfahren; do [ -f $o/kern.so ] || gcc -O3 -march=native -fopenmp -shared -fPIC -o $o/kern.so $o/kern.c -lm; done
[ "$3" = ohneladen ] || python3 $V/klettergarten.py $1 laden
python3 $V/klettergarten.py $1 wege
seq 1 $2 | xargs -P 2 -I{} sh -c "python3 $V/stueck.py $1 bau {} > ~/mm_arbeit/$1/bau_{}.log 2>&1"
python3 $V/stueck.py $1 zusammen
