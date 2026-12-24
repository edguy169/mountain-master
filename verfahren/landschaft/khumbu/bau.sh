#!/bin/sh
# Baut eine Karte im Himalaya oder Karakorum: sh verfahren/landschaft/khumbu/bau.sh NN [daten|gefahren|einheiten|zusammen|pruefen]   (Konfig: verfahren/konfig/massiv_NN.json, Everest ist 1)
# Mit einem Schritt beginnt der Lauf dort und geht bis zum Ende durch. Die beiden Prüfungen sind die gemeinsamen aus verfahren/, unverändert.
# Alles nacheinander: Gefahren und Einheiten brauchen je bis 3 GB. MM_PAR=1 baut nur eine Einheit gleichzeitig.
set -e
frei(){ until [ "$(awk '/MemAvailable/{print int($2/1024)}' /proc/meminfo)" -gt $1 ]; do sleep 10; done; }      # warten, bis genug Speicher frei ist (andere Arbeiten auf demselben Rechner)
cd "$(dirname "$0")/../../.."
L=verfahren/landschaft/khumbu
N=${1:-1}
S=${2:-daten}
[ -f $L/kern.so ] || gcc -O3 -march=native -fopenmp -shared -fPIC -o $L/kern.so $L/kern.c -lm
[ -f verfahren/kern.so ] || gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/kern.so verfahren/kern.c -lm
if [ $S = daten ]; then frei 4500; python3 $L/laden.py $N; frei 4000; python3 $L/hoehen_putzen.py $N; S=gefahren; fi
if [ $S = gefahren ]; then frei 5000; python3 $L/gefahren.py $N; python3 $L/stueck.py $N einheiten; python3 $L/stueck.py $N alle neu; S=zusammen; fi
if [ $S = einheiten ]; then python3 $L/stueck.py $N alle; S=zusammen; fi
if [ $S = zusammen ]; then frei 2800; python3 $L/stueck.py $N zusammen; S=pruefen; fi
P=0
frei 3500
python3 verfahren/pruefen.py $N || P=1
python3 verfahren/widerspruch.py $N --selbst
python3 verfahren/widerspruch.py $N || P=1
exit $P
