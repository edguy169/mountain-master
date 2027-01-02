#!/bin/sh
# Server starten, laden, Code $1 ausfuehren, Server beenden
cd /home/claude/mm-redwm
MM_HEAP=0x140000000 MM_OHNE3D=1 setsid spiel/redwm/b1/start.sh 8765 13 ${MM_SPIEL:-/home/claude/b1/k3b} > /home/claude/b1/server.log 2>&1 &
S=$!
sleep 9
python3 spiel/redwm/b1/tu.py 8765 'exec(open("/home/claude/b1/hilfen.py").read(), globals()); exec(open("/home/claude/b1/leben.py").read(), globals()); await k("laden"); await asyncio.sleep(25); await warte()'
python3 spiel/redwm/b1/tu.py 8765 "$(cat $1)"
kill -- -$S 2>/dev/null; sleep 2
