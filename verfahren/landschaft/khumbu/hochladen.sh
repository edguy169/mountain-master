#!/bin/sh
# Fertige Karte veröffentlichen und beide Projekte hochladen: sh hochladen.sh NN PROTOKOLL "Name der Karte"
# Schreibt offen.md und STAND.md, prüft die Ergebnisse der beiden Prüfungen, lädt nichts unter massive/ nach mountain-master
set -e
L=$(cd "$(dirname "$0")" && pwd)
Z=${MM_KARTEN:-$L/../../../../himalaya_karten}
python3 $L/offen.py $1 > /dev/null
git -C $Z pull -q --rebase
python3 $L/veroeffentlichen.py $1 $2 | tail -1
git -C $Z add -A
git -C $Z commit -qm "$3"
for v in 1 2 3 4 5; do
  git -C $Z push -q && break
  git -C $Z pull -q --rebase || { python3 $L/index_eintrag.py $1; git -C $Z add -A; GIT_EDITOR=true git -C $Z rebase --continue; }
done
git -C $Z fetch -q; git -C $Z status -sb | head -1
cd $L/../../..
python3 $L/stand.py $1 | cut -c1-200
git add STAND.md daten/karten.json verfahren beispielbilder
git commit -qm "$3: Programm, Konfig, Bilder, STAND" || true
for v in 1 2 3 4 5; do git pull -q --rebase --autostash && git push -q && break; done
git fetch -q; git status -sb | head -1
