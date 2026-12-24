#!/bin/sh
# Holt die fertigen Karten aus edguy169/mountain-master-maps in den Ordner massive/.
# sh werkzeug/karten_holen.sh              alle Karten
# sh werkzeug/karten_holen.sh ORDNER ...   nur diese Karten (dazu immer index.json)
set -e
cd "$(dirname "$0")/.."
Q=https://github.com/edguy169/mountain-master-maps
if [ -n "$(git ls-files massive | head -1)" ]; then echo "massive/ gehoert hier noch zum Projekt, es ist nichts zu holen."; exit 0; fi
if [ ! -d massive/.git ]; then git clone --depth 1 --filter=blob:none --no-checkout "$Q" massive; fi
cd massive
if [ $# -gt 0 ]; then git sparse-checkout set "$@"; else git sparse-checkout disable 2>/dev/null || true; fi
git checkout -q main
git pull -q --ff-only || true
ls
