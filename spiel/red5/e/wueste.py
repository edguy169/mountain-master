#!/usr/bin/env python3
"""Zaehlt Flussquerungen, Regen und Ertrunkene in mitgeschriebenen Wuestendurchquerungen.
Vorher: dotnet <Tests.dll> abenteuer --nur sahara_nord_sued --koennen 8 --zahl 1 --saat N --text > ORDNER/s_N.txt (N = 1..60)
Aufruf: python3 spiel/red5/e/wueste.py ORDNER"""
import glob, re, sys
FLUSS = re.compile(r"river|There is water in the way|look for a bridge|other side looks|water pushes at your hips|throw a stick in|walk along the bank|small fish|over your knees|comes up to your knees", re.I)
laeufe = sorted(glob.glob(sys.argv[1] + "/s_*.txt"))
mit, summe, ertr, kalt, beispiele = 0, 0, 0, 0, []
for f in laeufe:
    text = open(f).read()
    tage = [z for z in text.splitlines() if z.startswith("Tag ")]
    fl = [z for z in tage if FLUSS.search(z)]
    mit += bool(fl); summe += len(fl)
    kalt += "lips are turning blue" in text
    if re.search(r"drown", text, re.I): ertr += 1; beispiele.append(f)
print(f"Touren {len(laeufe)}, mit Fluss {mit}, Tage mit Fluss {summe} (im Mittel {summe/max(1,len(laeufe)):.1f}), mit 'blauen Lippen' {kalt}, mit Ertrinken {ertr} {beispiele[:5]}")
