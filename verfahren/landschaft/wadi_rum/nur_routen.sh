#!/bin/sh
# Nur Routen neu setzen, Felder bleiben (rund 20 Sekunden): sh nur_routen.sh 128
set -e
cd "$(dirname "$0")"
python3 routen_lage.py $1 >/dev/null; python3 stueck.py $1 routen; for i in 1 2 3; do python3 stueck.py $1 wandwerte; python3 stueck.py $1 routen; done
python3 stueck.py $1 zusammen; cp konfig/massiv_$1.json ../../konfig/
python3 ../../pruefen.py $1; python3 ../../widerspruch.py $1 --selbst; python3 ../../widerspruch.py $1
