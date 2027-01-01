#!/bin/sh
# start.sh PORT SAAT ORDNER
export MM_KARTEN="${MM_KARTEN:-/home/claude/mm-maps}" DOTNET_GCHeapHardLimit="${MM_HEAP:-0x100000000}"
HIER=$(cd "$(dirname "$0")" && pwd); export MM_WIRT="$HIER/wirt/bin/Release/net10.0/Wirt.dll"
exec python3 "$HIER/spieler.py" "$@"
