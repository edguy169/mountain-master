#!/bin/sh
# baut alle Einheiten des Stücks, zwei zugleich, danach Grenzen, Wandwerte und das fertige Stück
cd "$(dirname "$0")"; A=~/mm_arbeit/08; rm -f $A/einheit_[0-9]*.pkl
N=$(python3 -c "import json;print(len(json.load(open('$A/einheiten.json'))))")
seq 1 $N | OMP_NUM_THREADS=1 xargs -P2 -I{} sh -c 'python3 stueck.py 8 bau {} > '$A'/bau_$(printf %02d {}).log 2>&1 && echo Einheit {} gebaut || echo Einheit {} FEHLER'
python3 stueck.py 8 alle && python3 stueck.py 8 zusammen
