#!/bin/sh
# schickt die Zeilen von der Standardeingabe an den Treiber
curl -s --noproxy 127.0.0.1 --max-time 1150 --data-binary @- http://127.0.0.1:8931/
