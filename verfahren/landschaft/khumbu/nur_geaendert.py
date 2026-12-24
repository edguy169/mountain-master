"""Kopiert von einer neu ausgegebenen Karte nur die Dateien ins Kartenprojekt, deren Inhalt sich wirklich geändert hat (gepackte Dateien tragen sonst nur eine neue Uhrzeit): python3 nur_geaendert.py NN"""
import sys,os,gzip,shutil,json
from laden import konfig,H
K=konfig(int(sys.argv[1]));Q=os.path.join(H,'..','..','..','massive',K['ordner']);Z=os.path.join(os.environ.get('MM_KARTEN',os.path.join(H,'..','..','..','..','himalaya_karten')),K['ordner']);n=0;m=0
def inhalt(p):
    d=open(p,'rb').read()
    return gzip.decompress(d) if d[:2]==b'\x1f\x8b' else d
for w,_,F in os.walk(Q):
    for f in F:
        a=os.path.join(w,f);b=os.path.join(Z,os.path.relpath(a,Q))
        if f=='massiv.json':
            k=json.load(open(a));k['nr']=K.get('nummer',K['nr']);alt=json.load(open(b));k['bau']=alt['bau']
            if k!=alt:json.dump(k,open(b,'w'),ensure_ascii=False);n+=1
            continue
        if not os.path.exists(b) or inhalt(a)!=inhalt(b):shutil.copy(a,b);n+=1;m+=os.path.getsize(a);print('  ',os.path.relpath(a,Q))
print('geändert',n,'Dateien, MB',round(m/1e6,2))
