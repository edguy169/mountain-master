#!/bin/sh
# Baut ein Massiv von vorn bis zur Pruefung: sh verfahren/landschaft/g2/bau.sh NN
set -e
cd "$(dirname "$0")/../../.."
gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/landschaft/g2/kern.so verfahren/landschaft/g2/kern.c -lm
gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/kern.so verfahren/kern.c -lm      # für die beiden Prüfungen
[ -f ~/mm_daten/g2_z.npy ] || python3 verfahren/landschaft/g2/hoehen.py
python3 verfahren/landschaft/g2/laden.py "$1"
# Gefahren für das ganze Massiv, auch ohne Stücke (Lawinen geeicht in Schritt 4c, A18)
python3 verfahren/landschaft/g2/gefahren.py "$1"
if python3 -c "import json,sys;sys.exit(0 if json.load(open('verfahren/konfig/massiv_%02d.json'%int(sys.argv[1]))).get('kachel_km') else 1)" "$1"; then
  # grosses Stueck (P312): Einheit fuer Einheit bauen und zusammensetzen
  python3 verfahren/landschaft/g2/stueck.py "$1" einheiten
  python3 verfahren/landschaft/g2/stueck.py "$1" alle neu
  python3 verfahren/landschaft/g2/stueck.py "$1" zusammen
else
  python3 verfahren/landschaft/g2/bau.py "$1"
  # Nebengipfel (P215) und Randlinie (P312) wie beim Nachtrag, sonst fehlen sie nach einem Neubau
  python3 verfahren/landschaft/g2/nachtrag.py "$1"
fi
# beide Pruefungen laufen immer, das Ergebnis ist nur gut, wenn beide gut sind
P=0
python3 verfahren/pruefen.py "$1" || P=1
python3 verfahren/widerspruch.py "$1" --selbst
python3 verfahren/widerspruch.py "$1" || P=1
exit $P
