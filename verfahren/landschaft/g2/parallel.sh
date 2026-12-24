#!/bin/sh
# Einheiten eines Stücks zu zweit nebeneinander bauen, danach der gemeinsame Rest (Zipfel, Wandwerte): sh parallel.sh NN
cd "$(dirname "$0")"; A=~/mm_arbeit/$(printf %02d "$1"); N=$(python3 -c "import json;print(len(json.load(open('$A/einheiten.json'))))")
seq 1 "$N" | xargs -P 2 -I{} sh -c 'E=$(printf %02d {}); [ -f "$1/einheit_$E.pkl" ] || { OMP_NUM_THREADS=1 python3 stueck.py "$2" bau {} > "$1/bau_$E.log" 2>&1 && echo "Einheit {} gebaut" || echo "Einheit {} FEHLER"; }' _ "$A" "$1"
python3 stueck.py "$1" alle
