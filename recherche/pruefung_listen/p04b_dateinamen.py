"""Pruefung 4b: Dateinamen (Windows-Zeichen, Gross/Klein, Unicode, Laenge). Nur lesen."""
from laden import *
import unicodedata, collections
alle=[]
for n in LISTEN: alle+=parse(n)[0]
bad=collections.Counter(); ex={}
for i in alle:
    b=os.path.basename(i['pfad'])
    for ch in '<>:"|?*\\':
        if ch in b: bad[ch]+=1; ex.setdefault(ch,b)
print('verbotene Zeichen unter Windows:',dict(bad),ex)
neu=[i for i in alle if zid(i['pfad']).startswith('NEU|')]
print('NEU-Dateien',len(neu),'je Liste',collections.Counter(i['liste'] for i in neu))
low=collections.defaultdict(set)
for i in alle: low[unicodedata.normalize('NFC',i['pfad']).lower()].add(i['pfad'])
print('Pfade die sich nur in Gross/Klein/Unicode unterscheiden:',[v for v in low.values() if len(v)>1])
print('nicht NFC:',[i['pfad'] for i in alle if unicodedata.normalize('NFC',i['pfad'])!=i['pfad']][:5])
print('laengster Dateiname',max(len(os.path.basename(i['pfad'])) for i in alle),'laengster Pfad',max(len(i['pfad']) for i in alle))
# Namen mit Komma im Listennamen (Parser-Falle)
print('Listenname mit Komma:',sum(',' in i['name'] for i in alle))
# gleiche NEU-Namen in verschiedenen Stuecken
c=collections.Counter(i['name'].split(' (')[0] for i in alle)
print('gleiche Anzeigenamen mehrfach:',{k:v for k,v in c.items() if v>1})
