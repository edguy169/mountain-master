#!/bin/sh
# Baut eine Karte von G9 von vorn bis zur Pruefung: sh verfahren/landschaft/g9/bau.sh SCHLUESSEL   (14_denali, 14_deborah, 14_russell)
set -e
G="$(cd "$(dirname "$0")" && pwd)";cd "$G"
gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm
python3 laden.py "$1"
python3 gefahren.py "$1"
python3 stueck.py "$1" einheiten
python3 stueck.py "$1" alle neu
python3 stueck.py "$1" zusammen
P=0
python3 pruefen.py "$1" || P=1
python3 pruefen.py "$1" widerspruch --selbst
python3 pruefen.py "$1" widerspruch || P=1
exit $P
