"""Probe zu P285: Zwei Gruppen wollen als Erste hinauf. Tun sie sich zusammen?"""
import json,os
from zufall import Zufall
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','am_selben_berg.json')))
def punkte(eig,wichtig,symp=50,lage=()):
    return D['grundwert']+(symp-50)/2+D['erster_sein_ist_ihm'][wichtig]+sum(D['lage'][x] for x in lage)+sum(D['eigenschaften'].get(x,0) for x in eig)
def ja(*a,**k):return punkte(*a,**k)>=D['ja_ab']
def konkurrent(ziel,gleiches_land=False):
    return {'hinauf':False,'erster':True,'allein':True,'schneller':True,'erster des landes':gleiches_land}[ziel]
def zusammen(z1,z2,p1,p2,gleiches_land=False):
    """p1 und p2 sind die Punkte der beiden Führer"""
    if {'allein','schneller'}&{z1,z2}:return 'nein'
    if konkurrent(z1,gleiches_land) or konkurrent(z2,gleiches_land):return 'ja, geteilt' if min(p1,p2)>=D['ja_ab'] else 'nein'
    return 'normal nach P170'
if __name__=='__main__':
    r=Zufall(5);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(12000)]
    S=('allein zu gefährlich oder zu schwer',);F=('der andere braucht bis oben höchstens 80 % seiner Zeit',)
    for n,w in (('nicht wichtig','nicht wichtig'),('normal','normal'),('großes Projekt','gross'),('Lebenstraum','traum')):
        z=[]
        for t,s,a,b in (('Fremde',50,(),()),('Freunde (70)',70,(),()),('Fremde, allein zu schwer',50,S,S),('einer schneller, einem zu schwer',50,F,S),('Rivalen',50,('rivale',),('rivale',)),('Rivalen, allein zu schwer',50,S+('rivale',),S+('rivale',)),('Freunde, allein zu schwer',70,S,S)):
            z.append('%s %.0f %%'%(t,100*sum(ja(p,w,s,a) and ja(q,w,s,b) for p,q in zip(L[::2],L[1::2]))/(len(L)/2)))
        print('%-15s'%n,' | '.join(z))
    assert zusammen('hinauf','hinauf',-9,-9)=='normal nach P170' and zusammen('allein','hinauf',9,9)=='nein' and zusammen('erster','erster',3,0)=='ja, geteilt' and zusammen('erster','erster',3,-1)=='nein'
    assert zusammen('erster des landes','erster des landes',-5,-5)=='normal nach P170' and zusammen('erster des landes','erster des landes',-5,-5,True)=='nein'
