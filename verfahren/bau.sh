#!/bin/sh
# Baut ein Massiv von vorn bis zur Pruefung: sh verfahren/bau.sh NN
set -e
cd "$(dirname "$0")/.."
gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/kern.so verfahren/kern.c -lm
python3 verfahren/laden.py "$1"
python3 verfahren/bau.py "$1"
# beide Pruefungen laufen immer, das Ergebnis ist nur gut, wenn beide gut sind
P=0
python3 verfahren/pruefen.py "$1" || P=1
python3 verfahren/widerspruch.py "$1" --selbst
python3 verfahren/widerspruch.py "$1" || P=1
exit $P
