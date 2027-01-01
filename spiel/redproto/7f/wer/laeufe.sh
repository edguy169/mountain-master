cd /tmp/f/wer
export MM_KARTEN=/home/claude/edguy169/mountain-master-maps DOTNET_GCHeapHardLimit=0x60000000
lauf() { art=$1; s=$2; extra=""; [ $s = s ] && extra=schicksal; WER_AUS=/tmp/f/w_${art}_$s.tsv dotnet spiel/red5/f/werkzeug/bin/Release/net10.0/Werkzeug.dll spiele $art 0 240 $extra > /tmp/f/w_${art}_$s.log 2>&1; }
for art in knopf expedition abenteuer szene; do lauf $art n & lauf $art s & wait; done
