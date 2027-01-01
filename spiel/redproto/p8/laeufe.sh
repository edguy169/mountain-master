#!/bin/sh
# REDPROTO-8: viele Spiele in allen Einstellungen. Aufruf im Wurzelordner: laeufe.sh <von> <bis> <ausgabeordner>
export MM_KARTEN=${MM_KARTEN:-/home/claude/edguy169/mountain-master-maps} DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
D=spiel/redproto/p8/lauf/bin/Release/net10.0/lauf.dll
mkdir -p "$3"
for n in $(seq $1 $2); do
  for art in alles expedition abenteuer kindheit; do
    case $((n % 4)) in 0) s=en e=meter;; 1) s=de e=meter;; 2) s=en e=fuss;; 3) s=de e=fuss;; esac
    k=1200; [ $art = kindheit ] && k=3000
    echo "$s $e $n $k $art $3/${art}_${s}_${e}_$n.tsv"
  done
done | xargs -P 2 -n 6 sh -c 'timeout 1180 dotnet '"$D"' . "$0" "$1" "$2" "$3" "$4" "$5" > "$5.log" 2>&1 || echo "ABBRUCH $5 $?"'
echo FERTIG
