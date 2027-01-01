"""Prüfer 9, Liste 7: jeder Text des Programms, und ob er in einem meiner Läufe auf dem Bildschirm stand."""
import json,glob,re,os,collections
HIER=os.path.dirname(os.path.abspath(__file__));SPIEL=os.path.dirname(HIER);R9=os.environ.get('R9','/tmp/r9')
def gesehen():
    s=[]
    for f in glob.glob(R9+'/lauf/*/schritte.jsonl'):
        for l in open(f):s+=json.loads(l).get('text','').split('\n')
    for f in glob.glob(R9+'/affe/*.json'):s+=list(json.load(open(f))['zeilen'])
    for f in glob.glob(R9+'/kn/*.json'):
        if 'stand' in os.path.basename(f):continue
        d=json.load(open(f))
        s+=str(d.get('text','')).split('\n')
        for z in d.get('knoepfe',[]):s+=(z.get('neu') or [])+str(z.get('nach_text','')).split('\n')+[z.get('text','')]
    for f in glob.glob(R9+'/zust/*.json'):
        for e in json.load(open(f)):s+=str(e.get('text','')).split('\n')
    for f in (R9+'/luecken.json',R9+'/einzel.json',R9+'/kaputt.json'):
        if not os.path.exists(f):continue
        d=json.load(open(f))
        for e in (d.values() if isinstance(d,dict) else d):s+=str(e.get('text','')).split('\n')
    norm=lambda x:re.sub(r'\s+',' ',x).strip()
    return '\n'.join(sorted({norm(x) for x in s if x.strip()}))
def texte(spr):
    aus={}
    for datei in('',"berg.",'abenteuer.'):
        p=f'{SPIEL}/texte/{datei}{spr}.json'
        if not os.path.exists(p):continue
        for k,v in json.load(open(p)).items():
            if isinstance(v,str):aus[k]=v
            else:
                for i,x in (v.items() if isinstance(v,dict) else enumerate(v)):
                    aus[f'{k}#{i}']=x['text'] if isinstance(x,dict) else x
    return aus
def muster(t):
    teile=[p for p in re.split(r'\{[^{}]*\}',t)]
    fest=sum(len(p.strip()) for p in teile)
    return fest,teile
def stellen(t,zeilen,blob,merk={}):
    """ja, wenn jeder Absatz mit seinem festen Wortlaut in dieser Reihenfolge in einer gesehenen Zeile steht"""
    if muster(t)[0]<3:return None
    for absatz in [a for a in t.split('\n') if a.strip()]:
        f,teile=muster(absatz)
        if f<3:continue
        teile=[re.sub(r'\s+',' ',p).lower() for p in teile];lang=max(teile,key=len)
        if lang not in blob:return False
        pat='.*?'.join(re.escape(p) for p in teile)
        if f<14:pat='(?<!\\w)'+pat+'(?!\\w)'
        r=re.compile(pat);i=blob.find(lang);ok=False;n=0
        while i>=0 and n<60:
            a=blob.rfind('\n',0,i)+1;e=blob.find('\n',i);e=len(blob) if e<0 else e
            if r.search(blob,a,e):ok=True;break
            i=blob.find(lang,e);n+=1
        if not ok:return False
    return True
def auswerten():
    blob=gesehen().lower()
    en=texte('en');de=texte('de');aus={}
    for k,t in en.items():
        a=stellen(t,None,blob);b=stellen(de[k],None,blob) if k in de else False
        aus[k]=dict(en=t,de=de.get(k),gesehen_en=a,gesehen_de=b)
    return aus
if __name__=='__main__':
    a=auswerten();json.dump(a,open(R9+'/meldungen.json','w'),ensure_ascii=False)
    c=collections.defaultdict(collections.Counter)
    for k,v in a.items():
        g=k.split('.')[0];x='nur Platzhalter' if v['gesehen_en'] is None else ('gesehen' if v['gesehen_en'] or v['gesehen_de'] else 'nicht gesehen')
        c[g][x]+=1;c['ALLE'][x]+=1
    for g,v in sorted(c.items(),key=lambda x:-sum(x[1].values())):print(g,dict(v))
    K=collections.defaultdict(list)
    for k,v in a.items():K[k.split('#')[0]].append(v)
    ja=sum(1 for v in K.values() if any(x['gesehen_en'] or x['gesehen_de'] for x in v))
    print('Meldungen',len(K),'gesehen',ja,'nicht',len(K)-ja,'Fassungen',len(a),'gesehen',c['ALLE']['gesehen'])
    p=lambda t:sorted(re.findall(r'\{[a-z_0-9]+\}',t or ''))
    v=[k for k,x in a.items() if x['de'] is not None and set(p(x['en']))!=set(p(x['de']))];print('Platzhalter verschieden',v)
