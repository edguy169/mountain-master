"""Probe zu P243: Wie viele Leute braucht man? Tage aus dem Planer (P98, Median aus 200 Läufen)."""
import json, os
T=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','organisieren.json')))['team']
HT=(0,2,4,8,12,20,30,40)
EVEREST={4:(84,61,75,55,48,43,39,38),6:(61,75,64,51,45,42,40,39),8:(75,64,55,48,44,41,40,38),10:(64,55,51,45,43,41,39,38),12:(55,51,48,44,43,40,38,40),19:(45,44,42,42,41,41,39,40)}
SIEBEN={2:(33,23,18,21,18),3:(31,21,17,20,17),4:(23,18,20,17,18),6:(18,20,21,18,17),8:(20,21,17,18,18),10:(21,17,18,17,17)}
def bedarf(tage,stil):
    a,b,c,d=T['grenzen'][stil];M=[(t,k+h,k,h) for k,r in tage.items() if a<=k<=b for h,t in zip(HT,r) if c<=h<=d]
    g=min(M)[0]*T['laenger_hoechstens'];t,_,k,h=min((m for m in M if m[0]<=g),key=lambda m:(m[1],m[0]));return k,h,t
def reserve(k,stil,charakter=()):
    if stil not in T['reserve_ab_stil']:return 0
    r=next((T['reserve_anteil'][c] for c in charakter if c in T['reserve_anteil']),T['reserve_anteil']['sonst']);return int(k*r)
def hochtraeger(tage,leute):
    "Unterstützt: erst die Leute, dann so viele Hochträger wie noch fehlen"
    M=[(d,h) for h,d in zip(HT,tage[leute]) if h<=T['grenzen']['unterstützt'][3]];g=min(M)[0]*T['laenger_hoechstens'];return min(h for d,h in M if d<=g)
if __name__=='__main__':
    for n,t in(('Everest 1963',EVEREST),('7.000er',SIEBEN)):
        for s in('selbstständig','unterstützt','belagerung'):
            if n[0]=='7' and s=='belagerung':continue
            k,h,d=bedarf(t,s);print('%-13s %-14s braucht %2d Kletterer und %2d Hochträger, %d Tage, Reserve %d'%(n,s,k,h,d,reserve(k,s)))
    k,h,d=bedarf(EVEREST,'belagerung');print('Belagerung insgesamt, waghalsig, normal, vorsichtig:',[k+reserve(k,'belagerung',c) for c in(('waghalsig',),(),('vorsichtig',))],'in echt',{n:v[0] for n,v in T['echt'].items()})
    assert [k+reserve(k,'belagerung',c) for c in(('waghalsig',),(),('vorsichtig',))]==[10,12,14]
    u=len(T['posten_im_basislager']['posten']);alle=[k+reserve(k,'belagerung',c)+u for c in(('waghalsig',),(),('vorsichtig',))];print('Mit den Posten im Basislager:',alle,'kosten rund',u*3700,'M mehr');assert alle==[13,15,17]
    print('Unterstützt, Hochträger je nach Zahl der Freunde: Everest',{k:hochtraeger(EVEREST,k) for k in(4,6,8)},'7.000er',{k:hochtraeger(SIEBEN,k) for k in(2,4)});assert hochtraeger(EVEREST,8)==8 and hochtraeger(SIEBEN,4)==2 and reserve(4,'unterstützt')==0
