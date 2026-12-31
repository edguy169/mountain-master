#!/usr/bin/env python3
# Liste 1, Teil B: jeder Text (en/de), in dem eine Zahl, eine Zahlenlücke oder eine Einheit steht.
import json,re,sys
ROOT='spiel/texte'
def lade(f):
    try: return json.load(open(f'{ROOT}/{f}.json'))
    except FileNotFoundError: return {}
en=lade('en'); de=lade('de')
for f in ['gegenden']:
    en.update(lade(f+'.en')); de.update(lade(f+'.de'))
def varianten(f):
    d=lade(f); out={}
    for k,v in d.items():
        for n,x in v.items():
            out[f'{k}.{n}']=x if isinstance(x,str) else x.get('text','')
    return out
for f in ['berg','abenteuer']:
    en.update(varianten(f+'.en')); de.update(varianten(f+'.de'))
ZAHL_LUECKE=re.compile(r'\{(zahl|km|kg|tage|tag|stunden|uhr|hoehe|meter|strecke|laenge|ganz|gewicht|braucht|kann|von|bis|frei|haken|nr|grad|betrag|zeit|datum|jahr|alter|mal|anzahl|lager|n|wie_viele|wert|prozent|seil|flaschen|essen|leute|min|max|links|rechts)\}')
ZIFFER=re.compile(r'\d')
EINHEIT=re.compile(r'(?<![A-Za-z])(metres?|meters?|Metern?|kilomet\w*|Kilometern?|miles?|Meilen?|feet|foot|Fuß|kg|kilos?|Kilo\w*|pounds?|Pfund|degrees?|Grad|hours?|Stunden?|minutes?|Minuten?|days?|Tage?n?|nights?|Nächte?|Nacht|weeks?|Wochen?|litres?|liters?|Liter|percent|Prozent|°|%)(?![A-Za-z])')
ZAHLWORT=re.compile(r'(?<![A-Za-zÄÖÜäöüß])(two|three|four|five|six|seven|eight|nine|ten|eleven|twelve|fifteen|twenty|thirty|forty|fifty|sixty|hundred|thousand|zwei|drei|vier|fünf|sechs|sieben|acht|neun|zehn|elf|zwölf|fünfzehn|zwanzig|dreißig|vierzig|fünfzig|hundert\w*|tausend\w*)(?![A-Za-zÄÖÜäöüß])',re.I)
rows=[]
for k in sorted(en):
    if k.startswith(('karriere_',)) or 'kindheit' in k or k.startswith('gegenden.'): continue
    e=en[k]; d=de.get(k,'')
    gr=[]
    for spr,t in (('en',e),('de',d)):
        if not t: continue
        if ZAHL_LUECKE.search(t): gr.append(spr+':Luecke')
        if ZIFFER.search(re.sub(r'\{[a-z_0-9]+\}','',t)): gr.append(spr+':Ziffer')
        a=EINHEIT.search(t); b=ZAHLWORT.search(t)
        if a and (b or ZIFFER.search(t)): gr.append(spr+':ZahlUndEinheit')
    if gr: rows.append((k,','.join(gr),e,d))
if __name__=='__main__':
    for r in rows: print('\t'.join(r))
    print(len(rows),file=sys.stderr)
