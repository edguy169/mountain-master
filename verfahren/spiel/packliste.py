"""Packliste: welche Teile braucht ein Team fuer eine Linie, einen Stil und ein Jahr (Konzept P140).
Eingabe sind nur Feldwerte (steil, fels, eis, haken, lager, spalten, stein, law), Koennen und Stil.
Aufruf: python3 verfahren/spiel/packliste.py  (Selbsttest an echten Routen im Yosemite und drei Musterbergen)"""
import sys as _s,os as _o;_s.path.insert(0,_o.path.join(_o.path.dirname(_o.path.abspath(__file__)),'..'));import packung as PK      # gepackte Kartendateien (Schritt 4c)
import json,os,math
W=os.path.dirname(os.path.abspath(__file__))+'/../..'
MARKT=json.load(open(W+'/daten/ausruestung.json',encoding='utf8'))['teile']
TEIL={t['teil']:t for t in MARKT}
FIXSTIL=('Selbstständig','Unterstützt','Belagerung')   # nur diese Arten legen Fixseile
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
    def braucht_haken(f):
        # Wie im Spiel (EICHEN-F): bei Fels mit Eis zaehlt die schwaechere Seite zwei Drittel, alte Eisgeraete ziehen ab
        if g(f,'fels')<=0:return False
        abzug=0;ger=modelle('Eisgeräte, ein Paar',jahr)
        if g(f,'eis')>=5 and ger:abzug=(ger[-1]['werte'].get('abzug') or {}).get(str(min(g(f,'eis'),7)),0)
        def vor(k):
            sf=k['fels']-g(f,'fels')
            if g(f,'eis')<=0:return sf
            se=k['eis']-g(f,'eis')+abzug;return (2*min(sf,se)+max(sf,se))/3
        return max(vor(k) for k in koennen)<=-1+1e-9
    aid=[] if frei or ohne_seil else [f for f in auf if braucht_haken(f)]
    # Zeit, grob: frei gesichert 2 Stunden je 100 m, mit Haken nach Tabelle, beides mal Faktor des Jahres
    tempo=1.3 if jahr<1970 else 1.15 if jahr<1980 else 1.05 if jahr<1990 else 1
    fm=modelle('Felssicherung',jahr)[-1]['werte'];h=0
    for f in auf:
        m=g(f,'hoehe')/100
        if f in aid:h+=m*(2 if haken_stecken else AID.get(g(f,'haken') or 2,10)*fm['haken_dauer'])
        elif g(f,'fels') or g(f,'eis'):h+=m*(2*tempo if not ohne_seil and (f in sichern_f or f in sichern_e) else .6)
        else:h+=m*.25
    if h>2*std_tag and not ohne_seil:h*=1.5
    naechte=max(0,math.ceil(h/std_tag)-1)
    abseil=sum(f['hoehe'] for f in ab if g(f,'fels')>=4 or (g(f,'fels') and f['steil']>=60));abseilen=abseil>0
    seil=not ohne_seil and (sichern_f or sichern_e or any(g(f,'spalten') for f in weg) or abseilen)
    # Fixseile: Fels ab 45 und Eis ab 40 Grad, 50 m Seil mit Haken und Ankern sind eine Einheit Material (4 kg)
    fix=math.ceil(sum(f['hoehe']/math.sin(math.radians(max(40,min(89,f['steil'])))) for f in auf if f['steil']>=45 and g(f,'fels')>=3 or f['steil']>=40 and g(f,'eis')>=3)/50) if art in FIXSTIL else 0
    staende=0 if haken_stecken else math.ceil(abseil/40)
    paare=max(1,math.ceil(n/2));vorsteiger=min(paare,3) if art=='Belagerung' else paare   # bei der Belagerung geht nur eine Gruppe voraus
    if seil:nimm('Seil',paare,'Stellen, an denen jemand stürzen kann, Spalten oder Abseilen')
    elif ohne_seil and abseilen:nimm('Seil',1,'Nur zum Abseilen im Abstieg')
    st=[f for f in weg if g(f,'schnee') and f['steil']>=35]
    if st:nimm('Steigeisen',n,'Firn oder Eis ab 35 Grad'+(', auch im Abstieg' if any(f in st for f in ab) else ''))
    if eis or any(g(f,'schnee') and f['steil']>=25 or g(f,'spalten') for f in weg):nimm('Eispickel',n,'Schnee, Eis oder Gletscher')
    if any(g(f,'eis')>=5 for f in auf):nimm('Eisgeräte, ein Paar',n,'Eis ab Wert 5')
    if sichern_f and not ohne_seil:nimm('Felssicherung',vorsteiger,'Fels, an dem gesichert wird')
    if not frei and not ohne_seil and (aid or any(g(f,'fels')>=3 for f in auf)):   # ohne Schalter Frei sind Leitern dabei (EICHEN-H)
        nimm('Trittleitern und großer Hakenvorrat',vorsteiger,f'{len(aid)} Felder sind für den Besten frei zu schwer' if aid else 'Ohne den Schalter Frei sind Leitern dabei')
    if fix or aid:nimm('Steigklemmen',n,'Fixseile' if fix else 'Der Zweite steigt am Seil nach')
    if naechte and not lager_aus_material:
        hart=[f for f in auf if f['steil']>=60]
        if len(hart)>len(auf)/2 and not ohne_seil:
            nimm('Nachzugsystem',paare,f'{naechte} Nächte in der Wand, das Gepäck ist zu schwer zum Klettern')
            liegen=sum(1 for f in auf if g(f,'lager')>=2)
            if liegen<naechte:nimm('Schlafplatz in der Wand',n,f'{naechte} Nächte, aber nur {liegen} gute Plätze zum Liegen')
        nimm('Schlafsack für Biwaks',n,f'{naechte} Nächte draußen');nimm('Biwaksack',n,'Nächte draußen')
    elif h>=6 or lager_aus_material:nimm('Biwaksack',n,'Falls man nicht rechtzeitig zurück ist','Reserve')
    if fels and max(g(f,'fels') for f in fels)>=3 or any(g(f,'stein')>1e-5 for f in weg):nimm('Helm',n,'Steinschlag oder Kletterei')
    if jahr>=1980 and n>1 and any(g(f,'law') for f in weg):nimm('Suchgerät für Lawinen',n,'Lawinenhänge auf dem Weg')
    mat=next((v for j,v in ((2020,75),(2010,81),(2000,88),(1990,94),(1980,106),(1970,119),(1963,125)) if jahr>=j))
    for t,x in L.items():
        m=modelle(t,jahr)[-1 if not t.startswith('Schlafsack') else 0];menge=x['menge']
        menge=math.ceil(menge/m['werte'].get('personen',1)) if t.startswith('Schlafplatz') else menge
        x.update(menge=menge,modell=m['name'],preis=preis(m,jahr)*menge,kg=round(m['kg']*menge,1))
    if fix:L['Fixseil']=dict(menge=fix,modell='Fixseil 50 m mit Haken und Ankern',preis=fix*mat,kg=fix*4.0,stufe='nötig',warum='Fels ab 45 oder Eis ab 40 Grad, wird gelegt und bleibt hängen')
    if staende:L['Abseilhaken']=dict(menge=staende,modell='Haken für Abseilstände',preis=staende*4,kg=round(staende*.15,1),stufe='nötig',warum='Einer je Seillänge, bleibt stecken')
    return dict(stunden=round(h),naechte=naechte,teile=L,preis=sum(x['preis'] for x in L.values()),kg=round(sum(x['kg'] for x in L.values()),1))
def lade():
    import numpy as np
    M=W+'/massive/massiv_09_yosemite/';J=json.load(open(M+'felder.json'));b=PK.felder_roh(M);T=dict(u1='u1',u2='<u2',u4='<u4',i2='<i2',f4='<f4')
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
    k7=[dict(fels=7,eis=4)]
    eigerabs=[E(60,40,fels=4,eis=2,schnee=1)]*6+[E(38,80,fels=2,eis=2,schnee=1)]*10
    F=[('The Nose 1963, Alpinstil, 2 Leute, Können 7',nr('The Nose'),nr('East Ledges'),k7*2,1963,{}),
       ('The Nose 1963, Selbstständig mit Fixseilen, 4 Leute, Können 7',nr('The Nose'),nr('East Ledges'),k7*4,1963,dict(art='Selbstständig')),
       ('The Nose 2000, frei, 2 Leute, Können 10',nr('The Nose'),nr('East Ledges'),[dict(fels=10,eis=4)]*2,2000,dict(frei=True)),
       ('Freerider 2017, allein ohne Seil, Können 10',nr('Freerider'),nr('East Ledges'),[dict(fels=10,eis=4)],2017,dict(art='Allein ohne Seil')),
       ('Eiger-Nordwand 1963, Alpinstil, 2 Leute, Können 6 (Muster)',eigerwand,eigerab,[dict(fels=6,eis=6)]*2,1963,{}),
       ('Eiger-Nordwand 2010, allein ohne Seil, Können 9 (Muster)',eigerwand,eigerab,[dict(fels=9,eis=9)],2010,dict(art='Allein ohne Seil')),
       ('Eiger-Nordwand 2010, allein ohne Seil, Abstieg mit Abseilen (Muster)',eigerwand,eigerabs,[dict(fels=9,eis=9)],2010,dict(art='Allein ohne Seil')),
       ('Eiger-Nordwand 1966, Unterstützt mit Fixseilen, 8 Leute, Können 6 (Muster)',eigerwand,eigerab,[dict(fels=6,eis=6)]*8,1966,dict(art='Unterstützt')),
       ('Everest 1963, Belagerung, 12 und 20 Hochträger (Muster)',everest,everest,[dict(fels=5,eis=5)]*32,1963,dict(art='Belagerung',lager_aus_material=True))]
    for name,a,b,k,j,o in F:
        x=packliste(a,b,k,j,**o);print(f"\n## {name}: {x['stunden']} Stunden, {x['naechte']} Nächte, {x['preis']} M, {x['kg']} kg")
        for t,y in x['teile'].items():print(f"   {y['menge']:2} x {y['modell']:38} {y['preis']:5} M {y['kg']:6} kg  {y['stufe']:7} {y['warum']}")
