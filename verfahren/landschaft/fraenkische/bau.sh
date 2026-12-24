#!/bin/sh
# Baut die Karte Fränkische Schweiz von vorn bis zur Prüfung: sh verfahren/landschaft/fraenkische/bau.sh
# Mit "ohneladen" bleiben die Rohdaten in ~/mm_arbeit/48/, wie sie sind.
set -e
cd "$(dirname "$0")/../../.."
V=verfahren/landschaft/fraenkische
for o in $V verfahren; do gcc -O3 -march=native -fopenmp -shared -fPIC -o $o/kern.so $o/kern.c -lm; done
[ "$1" = ohneladen ] || python3 $V/klettergarten.py 48 laden
python3 $V/klettergarten.py 48 wege
for e in 1 2 3 4 5; do python3 $V/stueck.py 48 bau $e; done
python3 $V/stueck.py 48 zusammen
P=0
python3 verfahren/pruefen.py 48 || P=1
python3 verfahren/widerspruch.py 48 --selbst
python3 verfahren/widerspruch.py 48 || P=1
exit $P
