#!/bin/sh
# Baut die Karte 166.1 Tahquitz von vorn bis zur Pruefung: sh verfahren/landschaft/g8_tahquitz/bau.sh 132_tahquitz   (SCHWER=... stellt eine Sperre vor jeden Schritt)
set -e
G="$(cd "$(dirname "$0")" && pwd)";cd "$G"
gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm
$SCHWER python3 laden.py "$1"
$SCHWER python3 gefahren.py "$1"
$SCHWER python3 stueck.py "$1" einheiten
$SCHWER python3 stueck.py "$1" alle neu
$SCHWER python3 stueck.py "$1" zusammen
P=0
$SCHWER python3 pruefen.py "$1" || P=1
$SCHWER python3 widerspruch.py "$1" --selbst
$SCHWER python3 widerspruch.py "$1" || P=1
exit $P
