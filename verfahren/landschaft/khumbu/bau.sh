#!/bin/sh
# Baut die Everest-Gegend von vorn bis zur Prüfung: sh verfahren/landschaft/khumbu/bau.sh   (Konfig: verfahren/konfig/massiv_01.json)
# Die beiden Prüfungen sind die gemeinsamen aus verfahren/, unverändert.
set -e
cd "$(dirname "$0")/../../.."
L=verfahren/landschaft/khumbu
gcc -O3 -march=native -fopenmp -shared -fPIC -o $L/kern.so $L/kern.c -lm
gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/kern.so verfahren/kern.c -lm
python3 $L/laden.py 1
python3 $L/hoehen_putzen.py 1
python3 $L/gefahren.py 1
python3 $L/stueck.py 1 einheiten
python3 $L/stueck.py 1 alle neu
python3 $L/stueck.py 1 zusammen
P=0
python3 verfahren/pruefen.py 1 || P=1
python3 verfahren/widerspruch.py 1 --selbst
python3 verfahren/widerspruch.py 1 || P=1
exit $P
