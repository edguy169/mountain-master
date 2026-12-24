#!/bin/sh
# Baut die Karte Cotopaxi von vorn bis zur Prüfung: sh verfahren/landschaft/cotopaxi/bau.sh 96
# Die beiden Prüfungen sind die gemeinsamen in verfahren/, unverändert.
set -e
cd "$(dirname "$0")/../../.."
V=verfahren/landschaft/cotopaxi
gcc -O3 -march=native -fopenmp -shared -fPIC -o $V/kern.so $V/kern.c -lm
gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/kern.so verfahren/kern.c -lm      # braucht die Prüfung
python3 $V/laden.py "$1"
python3 $V/gefahren.py "$1"
python3 $V/bau.py "$1"
python3 $V/nachtrag.py "$1"
P=0
python3 verfahren/pruefen.py "$1" || P=1
python3 verfahren/widerspruch.py "$1" --selbst || echo "Selbsttest: siehe BERICHT.md (keine Wand ab 150 m ohne echte Route)"
python3 verfahren/widerspruch.py "$1" || P=1
exit $P
