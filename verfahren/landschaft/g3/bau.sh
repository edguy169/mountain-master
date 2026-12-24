#!/bin/sh
# Baut ein Stueck von vorn bis zur Pruefung: sh verfahren/landschaft/g3/bau.sh NN   (303 Bluemlisalp, 35 Gran Paradiso, 33 Ecrins)
set -e
cd "$(dirname "$0")/../../.."
V=verfahren/landschaft/g3
gcc -O3 -march=native -fopenmp -shared -fPIC -o $V/kern.so $V/kern.c -lm
gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/kern.so verfahren/kern.c -lm
python3 $V/laden.py "$1"
python3 $V/gefahren.py "$1"
python3 $V/stueck.py "$1" einheiten
python3 $V/stueck.py "$1" alle neu
python3 $V/stueck.py "$1" zusammen
P=0
python3 verfahren/pruefen.py "$1" || P=1
python3 verfahren/widerspruch.py "$1" --selbst
python3 verfahren/widerspruch.py "$1" || P=1
exit $P
