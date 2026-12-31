#!/bin/sh
# Spielt Karrieren 1963 bis 2000 (jede Saat ein anderes Leben) und zählt jeden gebauten Text. Aufruf: deckung.sh SAAT...
export MM_KARTEN=${MM_KARTEN:-/home/claude/edguy169/mountain-master-maps} DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
mkdir -p /tmp/redwm_lauf
for s in "$@"; do
  timeout 1180 dotnet /tmp/redwmbau/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll red deckung --repo /home/claude/redwm --saat $s --jahre 38 --nach /tmp/redwm_lauf/deck_$s.json > /tmp/redwm_lauf/deck_$s.log 2>&1
done
