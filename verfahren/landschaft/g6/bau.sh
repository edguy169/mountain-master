#!/bin/sh
# Baut eine Karte von G6 von vorn bis zur Pruefung: sh verfahren/landschaft/g6/bau.sh SCHLUESSEL   (38_mount_whitney, 38_temple_crag, 39_tuolumne)
set -e
G="$(cd "$(dirname "$0")" && pwd)";cd "$G"
gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm
python3 laden.py "$1"
python3 gefahren.py "$1"
python3 stueck.py "$1" einheiten
python3 stueck.py "$1" alle neu
python3 stueck.py "$1" zusammen
if [ "$1" = 39_tuolumne ]; then python3 nachbar.py "$1"; fi
P=0
python3 pruefen.py "$1" || P=1
python3 widerspruch.py "$1" --selbst
python3 widerspruch.py "$1" || P=1
exit $P
