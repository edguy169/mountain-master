"""Endfelder der leichtesten Wege gegen das Ausstiegsfeld einer Route. python3 -I abstieg_dist.py <Kartenordner> <Route-ID>"""
import json,sys,os,re
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from mmf import felder
d=sys.argv[1]+'/';f,n,S=felder(d);x,y,z=S['x'],S['y'],S['z']
R=json.load(open(d+'routen.json'))
me=[r for r in R if r['id']==sys.argv[2]][0];oben=me['felder'][-1]
N=re.compile(r'Normalweg|[Ll]eichteste[rn]? (Weg|Route)|[Üü]bliche[rn]? Abstieg');B=re.compile(r'(^|\. )(Leichteste Route|Leichtester Weg|Üblicher Abstieg)(?! (der|des|in|durch) )')
print('Ausstieg Feld',oben,'Höhe',round(z[oben]))
for r in R:
    if r.get('art')=='ROUTE' and r['ziel']==me['ziel'] and len(r['felder'])>1 and (N.search(r.get('name') or '') or B.search(r.get('offen') or '')):
        e=r['felder'][-1];print(r['id'],'endet Feld',e,'Luftlinie',round(((x[e]-x[oben])**2+(y[e]-y[oben])**2)**.5),'m','gleiches Feld',e==oben)
