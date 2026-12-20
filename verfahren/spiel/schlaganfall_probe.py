"""Probe zu P210: Wie gefährlich sind Touren nach einem Schlaganfall? Start: python3 verfahren/spiel/schlaganfall_probe.py"""
import json
import os
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/')
D=json.load(open(H+'schlaganfall.json'))
def je_tag(h):return 0 if h<D['ab_m'] else D['chance_je_tag_bei_ab_m']*2**((h-D['ab_m'])/D['verdoppelt_je_m'])
T={'Mont Blanc, ein Tag über 4.300 m':[4600],'Kilimandscharo, drei Tage':[4600,4600,5500],'Trekking, acht Tage auf 4.500 bis 5.000 m':[4500]*4+[5000]*4,'Everest leiten, 45 Tage im Basislager':[5300]*45,'Everest mit Gipfel':[5300]*32+[6100]*5+[6500]*8+[7300]*3+[8000]*2+[8700]}
for h in(4300,5300,6300,7300,8300):print(h,'m',round(je_tag(h)*100,1),'% je Tag')
for n,l in T.items():
    q=1
    for h in l:q*=1-je_tag(h)
    print(n,round((1-q)*100),'%')
F=json.load(open(H+'figuren_neu.json'))['figuren'];x=[f for f in F if f.get('vorgeschichte')]
print([(f['name'],f['skills']['altitude'],f['vorgeschichte']) for f in x])
