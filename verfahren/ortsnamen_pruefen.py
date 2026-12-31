"""Prüfung der Ortsnamen aller Karten (KARTEN-S 6): kein Ort mit zwei Höhen, kein Lagerplatz mit Nummer, Jahr, Nation, Klammer oder Quelle im Namen.
    python3 verfahren/ortsnamen_pruefen.py [KARTE ...] [--projekt DIR]      ohne Karte alle, Rückgabe 1 bei Fehlern
Zwei Gipfel dürfen gleich heißen, wenn die Höhe in Klammern dabeisteht (Rothorn (2275 m) und Rothorn (3103 m)), das sind verschiedene Berge."""
import sys,os,re,json,glob
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from ortsnamen_liste import gruppen
from lagernamen import NATION,JAHR
ERLAUBT=re.compile(r'^(Camp (4|7|11|12|14|15|IV|V|VI)$|Terrasse T4$|.*\bK2-|.*45-Grad-Stück|.*Punkts \d+|Bivak I{1,3}V? )')      # richtige Namen und Orte, die so heißen
NR=re.compile(r'\b\d+\b|\b[IVX]+\b')
DEUTSCH=re.compile(r'\b(der|dem|den|am|auf|beim|im|mit|über|unter|und|vom|zum|zur|zwischen|Lager|Basislager|Hochlager|Biwak|Fuß)\b|[a-zäöü]+(grat|wand|pfeiler|gipfel|sattel|gletscher|kamin)s?\b')
def karte(d):
    O=json.load(open(os.path.join(d,'orte.json'),encoding='utf8'));f=[]
    for k,I in gruppen(O).items():
        for n,i in enumerate(I):
            for j in I[n+1:]:
                a,b=O[i],O[j];g=a['art']==b['art']=='gipfel'
                if g and a['name']!=b['name']:continue
                if abs(a['z']-b['z'])>30:f.append('ein Name mit zwei Höhen: %s %s (%s) und %s %s (%s)'%(a['name'],a['z'],a['art'],b['name'],b['z'],b['art']))
    L=[o for o in O if o['art']=='lager'];namen={}
    for o in O:
        if o['art']=='biwak' and re.search(r'\b'+JAHR+r'\b',o['name']):f.append('Biwak mit Jahr: '+o['name'])
    for o in L:
        n=o['name'];ohne=re.sub(r', [\d.]+ m$','',n);was=[]
        if not ERLAUBT.match(n):
            if re.search(r'\b'+JAHR+r'\b',ohne):was.append('Jahr')
            elif NR.search(re.sub(r'\b(Gasherbrum|Kangri|Annapurna|Dhaulagiri) [IV]+( und [IV]+)?','',ohne)):was.append('Nummer')
            if re.search(r'\b(?:der|den|von) '+NATION+r'\b',ohne) or re.search(r'\b(Japaner|Briten|Russen|Sowjets|Franzosen|Amerikaner|Italiener|Deutschen)\b',ohne):was.append('Nation')
        if re.search(r'[()]|http|\?\?\?|–',n):was.append('Klammer oder Quelle')
        if n in namen:was.append('heißt wie ein anderer Lagerplatz')
        namen[n]=1
        if not all(o.get(e) for e in('name_en','lage','lage_en')):was.append('ohne englischen Namen oder Wendung')
        elif DEUTSCH.search(o['name_en']+' '+o['lage_en']):was.append('deutsch im englischen Namen: '+o['name_en'])
        if was:f.append('Lagerplatz %s %s: %s'%(n,o['z'],', '.join(was)))
    for i,o in enumerate(O):
        if o['art']=='verweis' and not(isinstance(o.get('verweis'),int) and o['verweis']<len(O) and O[o['verweis']]['art']!='verweis' and O[o['verweis']]['name']==o['name']):f.append('Verweis %d zeigt nicht auf seinen Ort: %s'%(i,o['name']))
    return f,len(L),sum(o['art']=='verweis' for o in O)
if __name__=='__main__':
    a=sys.argv[1:];P=a[a.index('--projekt')+1] if '--projekt' in a else os.path.join(H,'..','..','mountain-master-maps');K=[os.path.basename(x.rstrip('/')) for x in a if os.path.basename(x.rstrip('/')).startswith('massiv_')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(P,'massiv_*')) if os.path.exists(x+'/orte.json'))
    n=l=v=0
    for k in K:
        f,x,y=karte(os.path.join(P,k));n+=len(f);l+=x;v+=y
        for z in f:print(k,z)
    print('%d Karten, %d Lagerplätze, %d Verweise, %d Fehler'%(len(K),l,v,n));sys.exit(1 if n else 0)
