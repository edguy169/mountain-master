#!/bin/sh
# Spielt Karrieren und liest jeden gezeigten Satz in beiden Sprachen mit, dazu Änderungen ohne Satz. Aufruf: lesen.sh SAAT...
export MM_KARTEN=${MM_KARTEN:-/home/claude/edguy169/mountain-master-maps} DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
mkdir -p /tmp/redwm_lauf
for s in "$@"; do
  timeout 1180 dotnet /tmp/redwmbau2/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll red lesen --repo /home/claude/redwm --saat $s --jahre 38 --nach /tmp/redwm_lauf/les_$s.json > /tmp/redwm_lauf/les_$s.log 2>&1
done
