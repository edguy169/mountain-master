#!/bin/sh
# beide gemeinsamen Prüfungen (nicht kopiert), das Ergebnis ist nur gut, wenn beide gut sind
cd "$(dirname "$0")/../../.."; P=0
python3 verfahren/pruefen.py 8 || P=1
python3 verfahren/widerspruch.py 8 --selbst
python3 verfahren/widerspruch.py 8 || P=1
exit $P
