#!/bin/sh
# Spielt die genannten Läufe nacheinander, einen nach dem anderen, sonst reicht der Speicher nicht.
cd "$(dirname "$0")/../.."
for n in "$@"; do timeout 1150 python3 spiel/redproto9/spieler.py "$n" >> /tmp/r9/lauf.log 2>&1; echo "FERTIG $n" >> /tmp/r9/lauf.log; done
