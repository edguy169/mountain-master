#!/bin/sh
# Baut die Karte Front Range von vorn bis zur Prüfung: sh verfahren/landschaft/g8_front_range/bau.sh   (Schlüssel 76)
# Vorher die Kacheln des Laserscans (Konfig, laserscan) nach ~/mm_arbeit/usgs/ laden, Adresse in laden.py, laser1m
set -e
G="$(cd "$(dirname "$0")" && pwd)";cd "$G";N="${1:-76}"
gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm
(cd ../..;gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm)      # für die gemeinsamen Prüfungen
python3 laden.py "$N"
python3 gefahren.py "$N"
python3 stueck.py "$N" einheiten
python3 stueck.py "$N" alle neu
python3 stueck.py "$N" zusammen
P=0
python3 ../../pruefen.py "$N" || P=1
python3 ../../widerspruch.py "$N" --selbst
python3 ../../widerspruch.py "$N" || P=1
exit $P
