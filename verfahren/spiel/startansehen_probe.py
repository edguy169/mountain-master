"""Startansehen (P212). Rechnet Lebenswerk, Ansehen und Ruhm aus den Touren neu und vergleicht mit den Daten."""
import json,os,collections
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','startansehen_1963.json')))
def werk(l):return sum(v*.95**i for i,v in enumerate(sorted(l,reverse=True)))
def stand(ev,bis=1963):
    """Ansehen oder Ruhm am 1. Januar, Regeln aus P86 und P88"""
    d=collections.defaultdict(list);A=0.;b=[]
    for j,v in ev:d[j].append(v)
    if not d:return 0,0
    for j in range(min(d),bis+1):
        L=werk(b)
        if L>=300:
            if A>L/2:A=L/2+(A-L/2)*.9
        else:
            A*=.8
            if A<10:A=0
        if j==bis:break
        b+=d[j] if j in d else [];L=werk(b);A=min(L,A+sum(d[j] if j in d else []))
        if L>=300:A=max(A,L/2)
    return werk(b),A
f=0
for x in D['leute']:
    l,a=stand([(t['jahr'],t['ansehen']) for t in x['touren']]+[tuple(u) for u in x['uebliche_touren']])
    r,s=stand([(t['jahr'],t['ruhm_basis']*t['vermarktung']) for t in x['touren'] if t['ruhm_basis']>0])
    for n,v in(('lebenswerk',l),('ansehen',a),('ruhm_lebenswerk',r),('ruhm',s)):
        if abs(v-x[n])>2:f+=1;print('Weicht ab',x['name'],n,round(v,1),x[n])
    assert all(t['jahr']<=1962 for t in x['touren']),x['name']
h=[x for x in D['leute'] if x['art']=='Hall of Fame'];o=[x for x in D['leute'] if x['art']!='Hall of Fame']
print(len(h),'in der Hall of Fame,',len(o),'Aktive, Abweichungen',f)
for g in(300,500,750,1000,1500,2000):print('Lebenswerk ab',g,'Hall of Fame',sum(x['lebenswerk']>=g for x in h),'Aktive',sum(x['lebenswerk']>=g for x in o))
# P212: Jeder, der bei einer Erstbesteigung eines Achttausenders oben war, ist Kandidat für die Hall of Fame
L={x['name']:x for x in D['leute']};A8=('Mount Everest','Annapurna I,','Annapurna,','K2','Nanga Parbat','Cho Oyu','Makalu','Kangchenjunga','Manaslu','Lhotse','Gasherbrum II,','Broad Peak','Gasherbrum I,','Dhaulagiri')
oben=[x['name'] for x in D['leute'] if any('Erstbesteigung' in t['art']+t['tour'] and t['tour'].startswith(A8) and t['rolle'] in('Voll','Leiter und oben','Chef im Gipfelteam','Teilnehmer oben') for t in x['touren'])]
print(len(oben),'waren bei einer solchen Erstbesteigung oben, niedrigstes Lebenswerk',min(L[n]['lebenswerk'] for n in oben));assert all(L[n]['lebenswerk']>=2000 for n in oben)
H_,b,d=L['Edward Hilliard'],L['Hermann Buchler'],L['Konrad Dürnberger']
print('Ruhm Hilliard',H_['ruhm'],'| Buchler',b['ruhm'],'und Dürnberger',d['ruhm'],'| Lebenswerk',H_['lebenswerk'],b['lebenswerk'],d['lebenswerk'])
assert H_['ruhm']>b['ruhm']+d['ruhm'] and H_['ruhm_lebenswerk']>b['ruhm_lebenswerk']+d['ruhm_lebenswerk']
# Wer die Ehrung Anfang 1963 schon hat: genug Lebenswerk und tot, aufgehört oder 45
e=[x for x in o if x['ehrung_1963']=='Hall of Fame'];p=[x for x in o if x['ehrung_1963'] and x not in e]
print('Aktive schon in der Hall of Fame',[x['name'] for x in e],'| Preis',[x['name'] for x in p])
assert len(e)==9 and all(x['lebenswerk']>=2000 for x in e) and all(1000<=x['lebenswerk']<2000 for x in p)
