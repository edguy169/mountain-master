"""Baut spiel/BERICHT_REDWM_K1.md aus urteile.txt, funde.md und der Regelliste."""
import re,os
W=os.path.dirname(os.path.abspath(__file__));S=os.path.join(W,'..','..')
kat={}
for z in open(os.path.join(S,'RED_K_LISTE_WM.md'),encoding='utf-8'):
    m=re.match(r'\|\s*K(\d+)\s*\|',z)
    if m and int(m[1])<=331:
        t=[x.strip() for x in z.strip().strip('|').split('|')];kat[int(m[1])]=t
u={}
for z in open(os.path.join(W,'urteile.txt'),encoding='utf-8'):
    if not z.strip():continue
    k,r,s,n=z.rstrip('\n').split('|',3);u[int(k)]=(r,s,n)
offen=[k for k in range(1,332) if k not in u]
funde=open(os.path.join(W,'funde.md'),encoding='utf-8').read()
kopf=open(os.path.join(W,'kopf.md'),encoding='utf-8').read().replace('{gepr}',str(len(u))).replace('{offen}',str(len(offen)))
kopf=kopf.replace('{A}',str(len(re.findall(r'^### F\d+ \(A\)',funde,re.M)))).replace('{B}',str(len(re.findall(r'^### F\d+ \(B\)',funde,re.M)))).replace('{C}',str(len(re.findall(r'^### F\d+ \(C\)',funde,re.M))))
zeilen=['| Regel | Rechnet | Auf der Seite wählbar und gesagt | Befund |','|---|---|---|---|']
zeilen+=[f'| K{k} | {u[k][0]} | {u[k][1]} | {u[k][2]} |' for k in sorted(u)]
open(os.path.join(S,'BERICHT_REDWM_K1.md'),'w',encoding='utf-8').write(kopf+'\n## Funde\n\n'+funde+'\n## Alle geprüften Zeilen\n\n"entfällt" heißt: hier gibt es nichts zu wählen oder zu zeigen.\n\n'+'\n'.join(zeilen)+'\n')
print('geprüft',len(u),'offen',len(offen))
