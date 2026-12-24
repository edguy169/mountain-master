#!/bin/sh
# Wadi Rum von vorn bis zur Prüfung: sh alles.sh 128 [neu: Höhen neu rechnen]
set -e
cd "$(dirname "$0")"
gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm
[ "$2" = neu ] && rm -f ~/mm_arbeit/$1/z.npy
python3 laden.py $1 | grep -v '^S2'
python3 routen_lage.py $1
python3 gefahren.py $1
python3 stueck.py $1 einheiten
python3 stueck.py $1 alle neu
python3 stueck.py $1 zusammen
mkdir -p ../../konfig && cp konfig/massiv_$1.json ../../konfig/massiv_$1.json
[ -f ../../kern.so ] || gcc -O3 -march=native -fopenmp -shared -fPIC -o ../../kern.so ../../kern.c -lm
P=0
python3 ../../pruefen.py $1 || P=1
python3 ../../widerspruch.py $1 --selbst || P=1
python3 ../../widerspruch.py $1 || P=1
exit $P
