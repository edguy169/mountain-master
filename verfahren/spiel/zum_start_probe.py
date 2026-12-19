"""Probe zu P230: Sind die zum Start geplanten Expeditionen mit unseren Regeln möglich?"""
import json, os, collections
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
J=lambda n:json.load(open(os.path.join(D,n)))
E=J('expeditionen_zum_start.json')['expeditionen']
B={z['name']:m for m in J('massivliste.json') for z in m['ziele']}
F={p['name'] for p in J('lebenstraum_1963.json')['leute']}|{o['name'] for o in J('organisatoren_und_gaeste.json')['organisatoren']['vorgefertigt']}
G=J('genehmigungen.json')['laender']; f=[]
wann=collections.defaultdict(list); platz={}
for e in E:
    f+= [f'Berg fehlt: {z}' for z in e['ziele'] if z not in B]
    f+= [f'Figur fehlt: {p}' for p in e['figuren'] if p not in F]
    if len(e['figuren'])>e['kletterer']: f.append('mehr Figuren als Plätze')
    if e['kletterer']<5 and e['stand']!='erkundung': f.append('zu klein: '+e['ziele'][0])
    for p in e['figuren']: wann[p].append(e['ab'])
    g=[x for x in G if x['land']==e['land'] and x['von']<=1963<=x['bis']]
    for x in g:
        if x['art']=='zu' and e['team']!=e['land']: f.append('Land ist zu: '+e['land'])
        for z in e['ziele']:
            if x['platz']=='team_je_berg_und_saison': k=(z,e['saison'])
            elif 'gruppe' in x['platz']: k=(B[z]['nr'],e['ab'])
            else: continue
            if k in platz: f.append(f'Platz doppelt: {z}')
            platz[k]=1
        if e['stand'] in('bezahlt','erkundung') and x['vorlauf_monate']:
            m=int(e['ab'][5:]); v=x['vorlauf_monate']-(m-1)
            if v>0: print(f"{e['ziele'][0]:20} Antrag lief schon {v} Monate vor dem Start")
f+=[f'doppelt verplant: {p}' for p,w in wann.items() if len(w)>1]
L=collections.Counter()
for e in E: L[e['team']]+=e['kletterer']-len(e['figuren'])
# gewürfelte Kletterer zum Start: 450 nach alten Anteilen plus die 170 aus P152
HAT={'Deutschland':45,'Österreich':54,'Großbritannien':37,'Spanien':8,'Italien':32,'Polen':28,'Sowjetunion':29,'China':18,'Japan':46,'Neuseeland und USA':99,'USA':90,'Kanada':45,'Argentinien':9}
f+=[f'zu wenige Kletterer in {k}' for k,v in L.items() if v>HAT[k]]
print('Plätze für gewürfelte Kletterer:',dict(L),'zusammen',sum(L.values()))
print(len(E),'Expeditionen,',sum(len(e['figuren']) for e in E),'Figuren,',sum(e['kletterer'] for e in E),'Plätze')
print('Fehler:',f or 'keine'); assert not f
