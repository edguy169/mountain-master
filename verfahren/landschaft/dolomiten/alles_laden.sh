#!/bin/sh
# lädt alles für das ganze Stück 4.2 (Konfig 8), rechnet die Gefahren und teilt in Einheiten
cd "$(dirname "$0")" && gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm && python3 laden.py 8 && { [ -f ~/mm_arbeit/08/gefahr.npz ] || python3 gefahren.py 8; } && python3 stueck.py 8 einheiten
