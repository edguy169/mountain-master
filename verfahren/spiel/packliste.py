"""Packliste: welche Teile braucht ein Team fuer eine Linie, einen Stil und ein Jahr (Konzept P140).
Eingabe sind nur Feldwerte (steil, fels, eis, haken, lager, spalten, stein, law), Koennen und Stil.
Aufruf: python3 verfahren/spiel/packliste.py  (Selbsttest an echten Routen im Yosemite und drei Musterbergen)"""
import json,os,math
W=os.path.dirname(os.path.abspath(__file__))+'/../..'
MARKT=json.load(open(W+'/daten/ausruestung.json',encoding='utf8'))['teile']
TEIL={t['teil']:t for t in MARKT}
AID={1:6,2:10,3:15,4:37}   # Stunden je 100 m mit Haken 1963
def modelle(teil,jahr):return [m for m in TEIL[teil]['modelle'] if m['kaufbar_ab']<=jahr<=(m['kaufbar_bis'] or 9999)]
def preis(m,jahr):return m['auslauf_preis'] if m['auslauf_ab'] and jahr>=m['auslauf_ab'] else m['preis']
def packliste(auf,ab,koennen,jahr,frei=False,art='Alpinstil',haken_stecken=False,lager_aus_material=False,std_tag=10):
    """auf, ab: Listen von Feldern als dict. koennen: Liste je Kletterer mit fels und eis."""
    n=len(koennen);weg=auf+ab;L={};g=lambda f,k:f.get(k) or 0
    ohne_seil=art=='Allein ohne Seil';bester=max(k['fels'] for k in koennen);schw=min(k['fels'] for k in koennen);schwe=min(k['eis'] for k in koennen)
    def nimm(t,menge,warum,stufe='nötig'):
        if t not in L:L[t]=dict(menge=menge,warum=warum,stufe=stufe)
    fels=[f for f in weg if g(f,'fels')>0];eis=[f for f in weg if g(f,'eis')>0]
    sichern_f=[f for f in auf if g(f,'fels') and schw-g(f,'fels')<3]
    sichern_e=[f for f in weg if g(f,'eis') and schwe-g(f,'eis')<3]
    aid=[] if frei or ohne_seil else [f for f in auf if g(f,'fels') and bester-g(f,'fels')<=-1]
    # Zeit, grob: frei gesichert 2 Stunden je 100 m, mit Haken nach Tabelle, beides mal Faktor des Jahres
    tempo=1.3 if jahr<1970 else 1.15 if jahr<1980 else 1.05 if jahr<1990 else 1
    fm=modelle('Felssicherung',jahr)[-1]['werte'];h=0
    for f in auf:
        m=g(f,'hoehe')/100
        if f in aid:h+=m*(2 if haken_stecken else AID.get(g(f,'haken') or 2,10)*fm['haken_dauer'])
        elif g(f,'fels') or g(f,'eis'):h+=m*(2*tempo if f in sichern_f or f in sichern_e else .6)
        else:h+=m*.25
    if h>2*std_tag and not ohne_seil:h*=1.5
    naechte=max(0,math.ceil(h/std_tag)-1)
    seil=not ohne_seil and (sichern_f or sichern_e or any(g(f,'spalten') for f in weg) or any(g(f,'fels')>=4 for f in ab))
    paare=max(1,math.ceil(n/2));vorsteiger=min(paare,3) if art=='Belagerung' else paare   # bei der Belagerung geht nur eine Gruppe voraus
    if seil:nimm('Seil',paare,'Stellen, an denen jemand stürzen kann, Spalten oder Abseilen')
    elif ohne_seil and any(g(f,'fels')>=4 for f in ab):nimm('Seil',1,'Abseilen im Abstieg')
    st=[f for f in weg if g(f,'schnee') and f['steil']>=35]
    if st:nimm('Steigeisen',n,'Firn oder Eis ab 35 Grad'+(', auch im Abstieg' if any(f in st for f in ab) else ''))
    if eis or any(g(f,'schnee') and f['steil']>=25 or g(f,'spalten') for f in weg):nimm('Eispickel',n,'Schnee, Eis oder Gletscher')
    if any(g(f,'eis')>=5 for f in auf):nimm('Eisgeräte, ein Paar',n,'Eis ab Wert 5')
    if sichern_f and not ohne_seil:nimm('Felssicherung',vorsteiger,'Fels, an dem gesichert wird')
    if aid:nimm('Trittleitern und großer Hakenvorrat',vorsteiger,f'{len(aid)} Felder sind für den Besten frei zu schwer')
    if art=='Belagerung' or aid:nimm('Steigklemmen',n,'Fixseile' if art=='Belagerung' else 'Der Zweite steigt am Seil nach')
    if naechte and not lager_aus_material:
        hart=[f for f in auf if f['steil']>=60]
        if len(hart)>len(auf)/2:
            nimm('Nachzugsystem',paare,f'{naechte} Nächte in der Wand, das Gepäck ist zu schwer zum Klettern')
            liegen=sum(1 for f in auf if g(f,'lager')>=2)
            if liegen<naechte:nimm('Schlafplatz in der Wand',n,f'{naechte} Nächte, aber nur {liegen} gute Plätze zum Liegen')
        nimm('Schlafsack für Biwaks',n,f'{naechte} Nächte draußen');nimm('Biwaksack',n,'Nächte draußen')
    elif h>=6 or lager_aus_material:nimm('Biwaksack',n,'Falls man nicht rechtzeitig zurück ist','Reserve')
    if fels and max(g(f,'fels') for f in fels)>=3 or any(g(f,'stein')>1e-5 for f in weg):nimm('Helm',n,'Steinschlag oder Kletterei')
    if jahr>=1980 and n>1 and any(g(f,'law') for f in weg):nimm('Suchgerät für Lawinen',n,'Lawinenhänge auf dem Weg')
    for t,x in L.items():
        m=modelle(t,jahr)[-1 if not t.startswith('Schlafsack') else 0];menge=x['menge']
        menge=math.ceil(menge/m['werte'].get('personen',1)) if t.startswith('Schlafplatz') else menge
        x.update(menge=menge,modell=m['name'],preis=preis(m,jahr)*menge,kg=round(m['kg']*menge,1))
    return dict(stunden=round(h),naechte=naechte,teile=L,preis=sum(x['preis'] for x in L.values()),kg=round(sum(x['kg'] for x in L.values()),1))
def lade():
    import numpy as np
    M=W+'/massive/massiv_09_yosemite/';J=json.load(open(M+'felder.json'));b=open(M+'felder.bin','rb').read();T=dict(u1='u1',u2='<u2',u4='<u4',i2='<i2',f4='<f4')
    S={s['name']:np.frombuffer(b,T[s['typ']],J['n'],s['von']) for s in J['spalten'] if s['name'] in('steil','fels','eis','haken','lager','spalten','stein','law_2','zmin','zmax','z','art')}
    def f(i,vor):
        return dict(steil=int(S['steil'][i]),fels=int(S['fels'][i]),eis=int(S['eis'][i]),haken=int(S['haken'][i]),lager=int(S['lager'][i]),spalten=int(S['spalten'][i]),stein=float(S['stein'][i]),law=0,schnee=0,hoehe=max(8,float(S['z'][i])-vor))
    R=json.load(open(M+'routen.json'));return R,S,f
def kette(r,f,S):
    vor=float(S['z'][r['felder'][0]])-15;a=[]
    for i in r['felder']:a.append(f(i,vor));vor=float(S['z'][i])
    return a
if __name__=='__main__':
    R,S,f=lade();nr=lambda n,z='':kette(next(r for r in R if r['name']==n and z in r['ziel']),f,S)
    def E(steil,hoehe,**k):return dict(dict(steil=steil,hoehe=hoehe,fels=0,eis=0,haken=0,lager=0,spalten=0,stein=0,law=0,schnee=0),**k)
    eigerwand=[E(50,100,fels=3,stein=1e-3,lager=1)]*4+[E(55,90,eis=4,schnee=1,stein=1e-3)]*6+[E(65,60,fels=5,eis=4,haken=1,stein=1e-3,lager=1)]*7+[E(50,80,eis=4,schnee=1)]*3
    eigerab=[E(38,80,fels=2,eis=2,schnee=1)]*10
    everest=[E(25,120,eis=3,schnee=1,spalten=3)]*5+[E(10,60,schnee=1,spalten=1)]*4+[E(42,100,eis=3,schnee=1,law=1)]*11+[E(35,90,eis=2,schnee=1)]*8+[E(50,15,fels=4,eis=3,schnee=1)]
    F=[('The Nose, 2 Leute, Können 7, mit Haken, 1963',nr('The Nose'),nr('East Ledges'),[dict(fels=7,eis=4)]*2,1963,{}),
       ('The Nose, frei, Können 10, 2000',nr('The Nose'),nr('East Ledges'),[dict(fels=10,eis=4)]*2,2000,dict(frei=True)),
       ('Snake Dike, 2 Leute, Können 5, 1970',nr('Snake Dike'),nr('Weg mit den Stahlseilen (Cable Route)'),[dict(fels=5,eis=3)]*2,1970,{}),
       ('Snake Dike, allein ohne Seil, Können 8, 1990',nr('Snake Dike'),nr('Weg mit den Stahlseilen (Cable Route)'),[dict(fels=8,eis=3)],1990,dict(art='Allein ohne Seil')),
       ('Eiger-Nordwand, 2 Leute, Können 6, 1963 (Muster)',eigerwand,eigerab,[dict(fels=6,eis=6)]*2,1963,{}),
       ('Eiger-Nordwand, allein ohne Seil, Können 9, 2010 (Muster)',eigerwand,eigerab,[dict(fels=9,eis=9)],2010,dict(art='Allein ohne Seil')),
       ('Everest Normalweg, 12 und 20 Hochträger, 1963 (Muster)',everest,everest,[dict(fels=5,eis=5)]*32,1963,dict(art='Belagerung',lager_aus_material=True))]
    for name,a,b,k,j,o in F:
        x=packliste(a,b,k,j,**o);print(f"\n## {name}: {x['stunden']} Stunden, {x['naechte']} Nächte, {x['preis']} M, {x['kg']} kg")
        for t,y in x['teile'].items():print(f"   {y['menge']:2} x {y['modell']:38} {y['preis']:5} M {y['kg']:6} kg  {y['stufe']:7} {y['warum']}")
