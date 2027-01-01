"""Trägt die Lagerplätze aller Karten mit ihrem englischen Namen in daten/namen_am_berg.json ein, für die Texte am Berg (KARTEN-S 6). Nach jeder Änderung an lagernamen.py oder doppelte_orte.py und nach jeder neuen Karte laufen lassen.
    python3 verfahren/lagernamen_liste.py [--kartenprojekt DIR]
Im Satz heißt ein Platz mit eigenem Hauptwort so ("the snow ledge on the west ridge"), einer, der nur mit einer Lage beschrieben ist, "the campsite below House's Chimney". Andere Einträge bleiben, alte Namen von Lagerplätzen fallen weg, und wer umbenannt wurde, behält sein Englisch."""
import sys,os,json,glob,re
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import lagersprache as S
Z=os.path.join(H,'..','daten','namen_am_berg.json')
def im_satz(o):
    n=o['name'];we=o['lage_en']
    if n.startswith(('Basislager','Vorgeschobenes Basislager')):e=o['name_en'];return 'the '+re.sub(r', ([\d,]+ m)$',r' at \1',e)
    if S.VORAN.match(n):return 'the campsite '+we
    m=re.match(r'^(?:on|in|at|by|near) (.*)$',we);return m.group(1) if m else o['name_en']
def lauf(P):
    t=open(Z,encoding='utf8').read();a=t.index('\n "karten": ')+1;b=t.index('\n "regel_muster"');K=json.loads(t)['karten'];assert t[a:b].rstrip(',')==json.dumps(dict(karten=K),ensure_ascii=False,indent=1)[2:-2],'Schreibweise der Liste hat sich geändert'
    n=weg=0
    for d in sorted(glob.glob(os.path.join(P,'massiv_*'))):
        k=os.path.basename(d);O=json.load(open(os.path.join(d,'orte.json'),encoding='utf8'));q=K.get(k,{}).get('orte',{});da={o['name'] for o in O};neu={}
        for o in O:
            alt=(o.get('geschichte') or '').split(' | ') if o['art'] in('lager','verweis') else o.get('auch') or []
            for x in alt:
                if x in q and x not in da:
                    if o['art']!='lager' and o['name'] not in q and o['name'] not in neu:neu[o['name']]=q[x]
                    del q[x];weg+=1
        for o in O:
            if o['art']=='lager':
                e=im_satz(o);neu[o['name']]=q[o['name']] if o['name'] in q and not o.get('geschichte') else e;n+=1
        for x,e in neu.items():q[x]=e
        if q:K.setdefault(k,{'orte':{},'routen':{}});K[k]['orte']=q
    s=t[:a]+json.dumps(dict(karten=K),ensure_ascii=False,indent=1)[2:-2]+','+t[b:];json.loads(s)
    open(Z+'.neu','w',encoding='utf8').write(s);os.replace(Z+'.neu',Z);return n,weg
if __name__=='__main__':
    a=sys.argv[1:];print('%d Lagerplätze eingetragen, %d alte Namen entfernt'%lauf(a[a.index('--kartenprojekt')+1] if '--kartenprojekt' in a else os.path.join(H,'..','..','mountain-master-maps')))
