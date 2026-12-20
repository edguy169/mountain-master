P_=__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'..','..','daten','')
import pickle,json,math,collections
Z,R=pickle.load(open('teile.pkl','rb'));D=json.load(open(P_+'massivliste.json'));M={x['nr']:x for x in D}
def km(a,b):
    p=math.radians;x=math.sin(p(b[0]-a[0])/2)**2+math.cos(p(a[0]))*math.cos(p(b[0]))*math.sin(p(b[1]-a[1])/2)**2
    return 12742*math.asin(min(1,x**.5))
VN={frozenset(a.split('|')):b for a,b in {
'Cho Oyu und Gyachung Kang|Khumbu mit Everest|Rolwaling Himal':'Everest und Rolwaling','Baltoro mit K2|Masherbrum Mountains|Saltoro Mountains|Siachen Muztagh|Trango':'Baltoro, Saltoro und Siachen','Berner Alpen|Mont Blanc|Urner Alpen|Walliser Alpen':'Westalpen vom Mont Blanc bis Uri','High Sierra|Tuolumne|Yosemite-Tal':'Yosemite und Tuolumne','Karwendel|Wetterstein':'Wetterstein und Karwendel','Allgäuer Alpen|Lechtaler Alpen':'Allgäuer und Lechtaler Alpen','Glocknergruppe|Hohe Tauern|Rieserfernergruppe|Stubaier Alpen|Zillertaler Alpen|Ötztaler Alpen':'Ötztal bis Hohe Tauern','Adamello und Presanella|Brenta|Ortler-Alpen':'Ortler, Adamello und Brenta','Bergell|Bernina':'Bernina und Bergell','Hida-Gebirge|Hida-Gebirge, Tateyama':'Hida-Gebirge, Norden','Akaishi-Gebirge|Yatsugatake|Übrige Berge in Japan':'Akaishi und Yatsugatake','Fiordland|Neuseeländische Alpen':'Fiordland','Glencoe / Etive|Lochaber / Ben Nevis':'Ben Nevis und Glencoe','Pillar / Ennerdale|Scafell Massif':'Lake District','Glyderau|Snowdon Massif':'Snowdonia','Bow Valley|Kanadische Rockies':'Banff und Bow Valley','Garhwal Himalaya|Kumaon Himalaya':'Nanda Devi und Kumaon','Kangchenjunga / Janak Himal|Kangchenjunga Himal':'Kangchenjunga und Janak','Hispar Muztagh|Rakaposhi-Haramosh Mountains|Spantik-Sosbun Mountains':'Hispar, Rakaposhi und Spantik','Jugal Himal|Langtang Himal':'Langtang und Jugal','Kashmir Himalaya|Kishtwar Himalaya':'Kishtwar','Baffin Island|Baffin Island / Auyuittuq':'Baffin Island, Auyuittuq','Ganesh Himal|Sringi Himal':'Ganesh und Sringi','Tasermiut Fjord|Torsukattak Fjord':'Südgrönland, Tasermiut'}.items()}
PR={'A':0,'B':1,'C':2}
def haupt(l):return min(l,key=lambda z:(PR.get(z['wich'],3),-(z['r'] or 0),-(z['h'] or 0)))
A=[]
for n,(v,T,f) in enumerate(R):
    st=[dict(art='Massiv',ziele=[Z[i] for i in t['ziele']],km2=t['km2'],grenzen=t['grenzen'],key=t['key'],nb=t['nachbar']) for t in T]
    A.append(dict(st=st,fehlt=bool(f)))
# Klettergaerten: gleiche 30-km-Regel, immer ein eigenes kleines Stueck
for x in D:
    if x['art']!='Klettergarten':continue
    P=[dict(id=z['id'],name=z['name'],h=z['hoehe'],p=(z['lat'],z['lon']),nr=x['nr'],w=x['welle'],wich=z['wichtig'],k=z['koord'],r=z['routen']) for z in x['ziele']];G=[]
    for z in P:
        t=[g for g in G if any(km(z['p'],y['p'])<=30 for y in g)];neu=[z]+[y for g in t for y in g];G=[g for g in G if g not in t]+[neu]
    for g in G:
        s=dict(art='Klettergarten',ziele=g,km2=None,grenzen=None,key=('k',x['nr'],g[0]['name']),nb=[])
        nah=[(km(a['p'],b['p']),q,s2) for q in A for s2 in q['st'] for a in g for b in s2['ziele']];m=min(nah,key=lambda t:t[0])
        if m[0]<=30:s['nb']=[(m[2]['key'],None)];m[2]['nb']=m[2]['nb']+[(s['key'],None)];m[1]['st'].append(s)
        else:A.append(dict(st=[s],fehlt=False))
zahl=collections.Counter()
for a in A:
    L=[z for s in a['st'] for z in s['ziele']];a['w']=min(z['w'] for z in L);g=frozenset(M[z['nr']]['gebiet'] for z in L);a['g']=g;a['h']=haupt(L);a['n']=min(z['nr'] for z in L if z['w']==a['w'])
    a['name']=VN.get(g) or (next(iter(g)) if len(g)==1 else max(g,key=lambda q:sum(M[z['nr']]['gebiet']==q for z in L)));zahl[a['name']]+=1
vor=collections.Counter(q for a in A for q in a['g'])
for a in A:
    if (zahl[a['name']]>1 or len(a['g'])==1 and vor[a['name']]>1) and a['name'] not in VN.values():a['name']=a['h']['name'] if a['name'].split(' ')[0]==a['h']['name'].split(' ')[0] or a['h']['name'] in a['name'] else f"{a['name']}, {a['h']['name']}"
A.sort(key=lambda a:(a['w'],a['n'],-len(a['st'])))
out=[]
for i,a in enumerate(A,1):
    a['st'].sort(key=lambda s:(min(z['w'] for z in s['ziele']),min(z['nr'] for z in s['ziele']),-len(s['ziele'])))
    for j,s in enumerate(a['st'],1):s['nr']=f'{i}.{j}'
    K={s['key']:s['nr'] for s in a['st']};ss=[]
    for s in a['st']:
        gz=collections.Counter(M[z['nr']]['gebiet'] for z in s['ziele']);ha=haupt(s['ziele'])
        nm=a['name'] if len(a['st'])==1 else ('Yosemite-Tal' if any(z['nr']==9 for z in s['ziele']) else 'Khumbu mit Everest' if any(z['nr']==1 for z in s['ziele']) else 'Mont Blanc' if any(z['nr']==5 for z in s['ziele']) else 'Eiger, Mönch und Jungfrau' if any(z['name']=='Eiger' for z in s['ziele']) else ha['name'] if gz.most_common(1)[0][0].split(' ')[0] in ha['name'] else f"{gz.most_common(1)[0][0]}, {ha['name']}")
        nb=[]
        for k,h in s['nb']:nb.append(dict(stueck=K[k],uebergang_m=h))
        P=s['ziele'];gr=s['grenzen'] or [round(min(z['p'][0] for z in P)-.01,3),round(min(z['p'][1] for z in P)-.015,3),round(max(z['p'][0] for z in P)+.01,3),round(max(z['p'][1] for z in P)+.015,3)]
        ss.append(dict(nr=s['nr'],name=nm,art=s['art'],welle=min(z['w'] for z in P),massivliste=sorted({z['nr'] for z in P}),km2=s['km2'],grenzen=gr,ziele=[z['id'] for z in sorted(P,key=lambda z:-(z['h'] or 0))],nachbarn=sorted(nb,key=lambda b:b['stueck']),stand='gebaut' if any(z['nr']==9 for z in P) else 'offen'))
    out.append(dict(nr=i,name=a['name'],welle=a['w'],stuecke=ss))
json.dump(dict(stand='v421, P312',regel='Ziele bis 30 km Luftlinie gehören zu einem Gebiet. Ein Stück hat höchstens so viel Gelände wie 40 mal 40 km. Grenzen im Tal, beim Bauen genau gezogen. km2 und grenzen sind geschätzt.',gebiete=out),open(P_+'karten.json','w'),ensure_ascii=False,indent=1)
S=[s for a in out for s in a['stuecke']]
print(len(out),'Gebiete',len(S),'Stücke',sum(s['art']=='Massiv' for s in S),'Bergstücke',sum(len(s['ziele']) for s in S),'Ziele')
print('mit nur einem Stück',sum(len(a['stuecke'])==1 for a in out),'| >500 km2',sum((s['km2'] or 0)>500 for s in S),'| <=150',sum((s['km2'] or 999)<=150 for s in S if s['art']=='Massiv'),'| km2',sum(s['km2'] or 0 for s in S))
print(collections.Counter(s['welle'] for s in S))
n=collections.Counter(s['name'] for s in S);print([k for k,c in n.items() if c>1]);n=collections.Counter(a['name'] for a in out);print([k for k,c in n.items() if c>1])
for a in out[:34]:print(a['nr'],a['name'],'|',[(s['nr'],s['name'],s['km2'],len(s['ziele']),[b['stueck'] for b in s['nachbarn']]) for s in a['stuecke']])
