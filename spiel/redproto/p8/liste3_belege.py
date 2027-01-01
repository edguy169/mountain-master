#!/usr/bin/env python3
"""Zu jedem verdächtigen Satz: wie oft erschien er in den Probespielen, wie oft in einer Lage, die ihm widerspricht.
Aufruf: liste3_belege.py <saetze.tsv> <Läufe.tsv ...>"""
import sys,re,collections
S={int(z.split('\t')[0]):z.rstrip('\n').split('\t') for z in open(sys.argv[1],encoding='utf-8')}
rows=collections.defaultdict(list); erster={}
for f in sys.argv[2:]:
    for z in open(f,encoding='utf-8'):
        p=z.rstrip('\n').split('\t')
        if p[0]!='S' or len(p)<8: continue
        sit=dict(x.split('=',1) for x in p[6].split(';') if '=' in x)
        lauf=p[1]; tag=sit.get('tag','')
        if lauf not in erster or tag<erster[lauf]: erster[lauf]=tag
        rows[p[5]].append((lauf,p[2],sit,p[7]))
def leute(l,s):
    m=re.search(r'leute=(\d+)',l); n=int(m.group(1)) if m else 9
    g=s.get('gruppe','')
    return int(g) if g.isdigit() else n
def uhr(s):
    try: return float(s.get('uhr','12'))
    except: return 12.0
allein=lambda l,s:leute(l,s)==1
zeit=lambda ok:(lambda l,s:not ok(uhr(s)))
morgens=zeit(lambda u:u<12); nachts=zeit(lambda u:u<7 or u>=18)
P={69:allein,80:allein,503:allein,697:allein,721:allein,1541:allein,1559:allein,1621:allein,2126:allein,2117:allein,2112:allein,2149:allein,1991:allein,2341:allein,2401:lambda l,s:leute(l,s)<3,
 370:zeit(lambda u:u<14),383:zeit(lambda u:u>=11),451:zeit(lambda u:u<9),950:nachts,1015:nachts,1016:zeit(lambda u:u<9 or u>=20),1024:morgens,1151:morgens,1163:zeit(lambda u:u<9 or u>=19),
 1597:zeit(lambda u:14<=u<16),1686:zeit(lambda u:u>=16),1696:zeit(lambda u:u>=18),2825:zeit(lambda u:u>=12),2710:zeit(lambda u:u>=16),
 1445:lambda l,s:s.get('tag')==erster[l],1666:lambda l,s:s.get('tag')==erster[l],671:lambda l,s:s.get('tag')==erster[l] and uhr(s)<12}
for n in [int(x) for x in open('/tmp/l3/nr.txt').read().split()]:
    k=re.sub(r'\.(\d+)$',r'_\1',S[n][2]); r=rows.get(k,[])
    v=[x for x in r if n in P and P[n](x[0],x[2])]
    ex=(v or r or [None])[0]
    print(n,k,len(r),len(v) if n in P else '-', (f'{ex[0]} | {ex[1]} | uhr={ex[2].get("uhr")} tag={ex[2].get("tag")} gruppe={ex[2].get("gruppe")}' if ex else ''),sep='\t')
print('--- Geschehnis (alle Fassungen) in der widersprechenden Lage')
for n in sorted(P):
    k=re.sub(r'\.\d+$','',S[n][2]); r=[x for kk,v in rows.items() if re.sub(r'_\d+$','',kk)==k for x in v]
    v=[x for x in r if P[n](x[0],x[2])]
    print(n,k,len(r),len(v),(f'{v[0][0]} | {v[0][1]} | uhr={v[0][2].get("uhr")}' if v else ''),sep='\t')
