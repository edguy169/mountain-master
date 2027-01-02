#!/bin/sh
# eine Spielrunde: Server starten, laden, bis Datum $1 spielen, Server beenden
cd /home/claude/mm-redwm
MM_HEAP=${MM_HEAP:-0x140000000} MM_OHNE3D=1 setsid spiel/redwm/b1/start.sh 8765 13 ${MM_SPIEL:-/home/claude/b1/k3b} > /home/claude/b1/server.log 2>&1 &
S=$!
sleep 9
python3 spiel/redwm/b1/tu.py 8765 'exec(open("/home/claude/b1/hilfen.py").read(), globals()); exec(open("/home/claude/b1/leben.py").read(), globals()); await k("laden"); await asyncio.sleep(25); await warte()'
echo "Kern nach Laden (KB): $(ps -o rss= -p $(pgrep -f Wirt.dll | head -1))"
python3 spiel/redwm/b1/tu.py 8765 'H["jede"]=1000; H["einl"]=1; H["halt"]="child"; await H["ns"]["leben"]("'$1'", sek='${2:-280}'); H["kern"].an(json.dumps({"seite":"menue","art":"speichern","daten":{}})); await asyncio.sleep(10)' 2>&1 | grep -v "KEIN KNOPF" | tail -8 | cut -c1-600
echo "Kern am Ende (KB): $(ps -o rss= -p $(pgrep -f Wirt.dll | head -1))"
${3:+python3 spiel/redwm/b1/tu.py 8765 "$3"}
kill -- -$S 2>/dev/null; sleep 2
ls -l ${MM_SPIEL:-/home/claude/b1/k3b}/spiel/*.json | grep -v koepfe | cut -c20-
