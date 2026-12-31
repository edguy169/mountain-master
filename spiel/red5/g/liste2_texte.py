#!/usr/bin/env python3
"""Liste 2 Teil B: jeder Text ohne Karriere. Wo wird er ausgelöst? Gezeigt?
Gesucht wird der ganze Schlüssel in kern (ohne Karriere), oberflaeche und daten, sonst ein Anfang davon, der im Programm mit etwas zusammengesetzt wird
("seite.x_" + ...), sonst der letzte Teil des Schlüssels neben dem Anfang. Aufruf: liste2_texte.py <Wurzel> <gezeigte.txt>"""
import sys,re,json,glob,os
w,saetze=sys.argv[1:3]
def flat(d,p=''):
    o={}
    for k,v in d.items():
        if isinstance(v,dict) and 'text' not in v: o.update(flat(v,p+k+'.'))
        else: o[p+k]=v.get('text') if isinstance(v,dict) else v
    return o
T={}
for f in ('en.json','gegenden.en.json'): T.update(flat(json.load(open(f'{w}/spiel/texte/{f}'))))
def lies(muster,ohne=('Karriere','/bin/','/obj/','red5','fremd','kern.tests')):
    for f in glob.glob(muster,recursive=True):
        if os.path.isfile(f) and not any(x in f for x in ohne): yield f,open(f,encoding='utf-8',errors='ignore').read()
code=list(lies(f'{w}/spiel/kern/**/*.cs'))+list(lies(f'{w}/spiel/oberflaeche/**/*.js'))+list(lies(f'{w}/spiel/oberflaeche/**/*.html'))+list(lies(f'{w}/spiel/oberflaeche/**/*.cs'))+list(lies(f'{w}/spiel/fenster/**/*.cs'))+list(lies(f'{w}/daten/*.json',()))
alles='\n'.join(c for _,c in code)
literale=set(re.findall(r'"([A-Za-z0-9_.]{2,80})"',alles))|set(re.findall(r"'([A-Za-z0-9_.]{2,80})'",alles))|set(re.findall(r'`([A-Za-z0-9_.]{2,80})`',alles))
# Anfänge, an die etwas angehängt wird
anfaenge={m for m in re.findall(r'"([a-z]+\.[a-z0-9_]*)"\s*\+',alles)}|{m for m in re.findall(r'\$"([a-z]+\.[a-z0-9_]*)\{',alles)}|{m for m in re.findall(r"'([a-z]+\.[a-z0-9_]*)'\s*\+",alles)}|{m for m in re.findall(r'`([a-z]+\.[a-z0-9_]*)\$\{',alles)}
blob=open(saetze,encoding='utf-8').read().lower()
for k,v in sorted(T.items()):
    if k.startswith(('karriere','kind')) or not isinstance(v,str): continue
    teile=re.split(r'\{[a-z_]+\}',v); lang=max(teile,key=len).lower()
    gez='zu kurz' if len(lang)<8 else 'ja' if lang in blob else 'nein'
    kurz=k.split('.',1)[1] if '.' in k else k
    if k in literale: wie='wörtlich'
    elif re.sub(r'\.\d+$','',k) in literale: wie='wörtlich (Fassung)'
    elif any(k.startswith(a) for a in anfaenge if len(a.split('.',1)[1])>0): wie='zusammengesetzt '+max((a for a in anfaenge if k.startswith(a)),key=len)+'…'
    elif kurz in literale or re.sub(r'(_eins|_\d+)$','',k) in literale: wie='nur Namensteil'
    elif any(k.startswith(a) for a in anfaenge): wie='nur Gruppe '+k.split('.')[0]+'.…'
    else: wie='nirgends'
    print('\t'.join([k,wie,gez,v.replace('\t',' ').replace('\n',' ')]))
