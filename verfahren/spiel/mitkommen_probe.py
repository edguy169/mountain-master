"""Probe zu P149, P233: Wer zahlt was, und was verlangt ein Pro?"""
import json, os
M=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','mitkommen.json')))
P=M['pro'];L=['keine','normal','gross','traum']
def verkauft(charakter=(),familie=False):
    if 'vorsichtig' in charakter or('verantwortungsbewusst' in charakter and familie):return 0
    return 2 if 'waghalsig' in charakter or 'verantwortungslos' in charakter else 1
def preis(lohn,monate,lust,gefahr,charakter=(),braucht_geld=False,familie=False):
    """Sein echter Preis in M, oder None, wenn er es für kein Geld macht"""
    mal=1.4 if 'waghalsig' in charakter else .77 if 'vorsichtig' in charakter else 1
    i=L.index(lust);s=0
    while P['gefahr_punkte'][L[i]]*mal<gefahr:
        i+=1;s+=1
        if i>L.index(P['hoechste_verkaufte_stufe']):return None
    if s and(not braucht_geld or s>verkauft(charakter,familie)):return None
    return P['lohn_mal'][lust]*lohn*monate+s*P['stufe_kostet_monatsloehne']*lohn
def forderung(lohn,monate,lust,gefahr,**k):
    """Er tut so, als hätte er eine Stufe weniger Lust"""
    echt=preis(lohn,monate,lust,gefahr,**k)
    if echt is None:return None
    tut=L[max(0,L.index(lust)-(2 if lust=='traum' else 1))]
    return echt+(P['lohn_mal'][tut]-P['lohn_mal'][lust])*lohn*monate
def kasse(kosten,geldgeber,pros,kletterer,frei,selbst):
    """Gibt (Beitrag je zahlendem Kletterer, Gäste, Art)"""
    fehlt=kosten+pros-geldgeber;n=kletterer-frei
    if not geldgeber:return round(kosten/kletterer),0,'geteilt'
    if fehlt<=0:return 0,0,'alle frei'
    if fehlt<=n*selbst:return round(fehlt/n),0,'höchstens Selbstkosten'
    for g in(1,2):
        if fehlt-g*M['arten']['gast']['x_hoechstens_m']<=n*selbst:return selbst,g,'Selbstkosten und Gast'
    return round((fehlt-20000)/n),2,'geteilt, was dann noch fehlt'
def gipfelteam(leiter,leute,plaetze,schwer):
    """leute: Liste aus name, hoehe, ausdauer, technik, energie, verletzt, versprochen, sympathie. leiter: name, klettert, ziel, art"""
    fit=lambda p:p['energie']>=70 and p['verletzt']<=1 and schwer-p['technik']<=2
    gut=lambda p:(p['hoehe']+p['ausdauer']+p['technik'])/3*p['energie']/100
    F=[p for p in leute if fit(p)]
    T=[p for p in F if p['versprochen']][:plaetze]
    T+=[p for p in F if p['name']==leiter['name'] and leiter['klettert'] and leiter['ziel'] in('gross','traum') and p not in T][:plaetze-len(T)]
    freunde=leiter['klettert'] and leiter['art'] in('egoistisch','verantwortungslos')
    for p in sorted([p for p in F if p not in T and p['name']!=leiter['name']],key=(lambda p:p['sympathie']) if freunde else gut,reverse=True):
        if len(T)<plaetze:T.append(p)
    if T and not any(p['technik']>=schwer for p in T):    # einer muss die schwerste Stelle vorsteigen können
        v=[p for p in F if p['technik']>=schwer]
        e=[p for p in T if not p['versprochen'] and p['name']!=leiter['name']]
        if v and e:T[T.index(e[-1])]=max(v,key=gut)
    return [p['name'] for p in T]
def gruppe(gelaende,lagerplaetze,vorrat,fit):
    """P237: Größe der ersten Gipfelgruppe. vorrat: so viele, dass der Plan höchstens ein Zehntel länger dauert (gipfelgruppe.py)"""
    g=M['gipfelgruppe']['gelaende'][gelaende]
    if gelaende.startswith('steil oder') and fit!=3:g=2     # zu dritt nur, wenn sonst einer allein übrig bleibt
    return min(x for x in(g,lagerplaetze,vorrat,fit) if x is not None)
def sieht_ein(schwere,vertrauen,charakter=(),traum=False):
    """P234: schwere 1 leicht oder nur zu schwach, 2 mittel, 3 schwer oder kann nicht mehr gehen"""
    V=M['versprechen_brechen'];x=any(c in V['schwierig'] for c in charakter)
    if schwere>=3:return True
    if schwere==2:return not(x and traum)
    return vertrauen>=V['vertrauen_ab'] and not x and not traum
if __name__=='__main__':
    assert sieht_ein(3,10,('stolz',),True) and not sieht_ein(2,80,('stur',),True) and sieht_ein(2,30,('stur',)) and not sieht_ein(1,80,(),True) and sieht_ein(1,60)
    for wo,a,echt in(('Everest 1953, kleiner Platz, unbekannter Grat',('steil oder unbekannt, ohne Fixseil',2,4,4),2),
        ('Dhaulagiri 1960, ohne Flaschen',('Grat und Firn',6,8,8),6),
        ('Shishapangma 1964, leichter Schnee, riesiges Team',('leichter Schnee',None,None,10),10),
        ('Everest-Südwestwand 1975, erste Gruppe',('steil oder unbekannt, ohne Fixseil',4,6,10),2),
        ('Everest-Südwestwand 1975, zweite Gruppe, Seile liegen',('steil mit Fixseil',4,6,8),4)):
        r=gruppe(*a);print('%-58s Regel %s, in echt %s'%(wo,r,echt));assert r==echt
    K=lambda n,h,a,t,e=90,v=0,vs=False,s=50:dict(name=n,hoehe=h,ausdauer=a,technik=t,energie=e,verletzt=v,versprochen=vs,sympathie=s)
    R=[K('Leiter',6,6,6,s=100),K('Star',9,9,9,s=30),K('Guter',8,8,7,s=45),K('Freund',6,7,5,s=80),K('Kranker',9,9,9,e=60),K('Versprochen',6,6,6,vs=True)]
    for nm,L_ in(('klettert, ist sein Traum',dict(klettert=True,ziel='traum',art='normal')),('plant nur',dict(klettert=False,ziel='gross',art='normal')),('egoistisch',dict(klettert=True,ziel='traum',art='egoistisch'))):
        print('Gipfelteam, Leiter',nm,gipfelteam(dict(name='Leiter',**L_),R,4,7))
    assert 'Leiter' not in gipfelteam(dict(name='Leiter',klettert=False,ziel='gross',art='normal'),R,4,7)
    for nm,a,k in(('will da sowieso hin',(600,3,'gross',50),{}),('hätte schon Lust',(600,3,'normal',35),{}),('keine Lust',(600,3,'keine',20),{}),('keine Lust, eine Stufe',(600,3,'keine',35),dict(braucht_geld=True)),
        ('keine Lust, zwei Stufen, normal',(600,3,'keine',50),dict(braucht_geld=True)),('dasselbe, verantwortungslos',(600,3,'keine',50),dict(braucht_geld=True,charakter=('verantwortungslos',))),('dasselbe, waghalsig',(600,3,'keine',50),dict(braucht_geld=True,charakter=('waghalsig',))),
        ('vorsichtig',(600,3,'keine',35),dict(braucht_geld=True,charakter=('vorsichtig',))),('Arzt ohne Lust',(2000,3,'keine',20),{}),('Arzt mit Lust',(2000,3,'normal',20),{})):
        print('%-34s echt %s, verlangt %s'%(nm,preis(*a,**k),forderung(*a,**k)))
    assert preis(600,3,'keine',50,braucht_geld=True,charakter=('verantwortungslos',))==18000 and preis(600,3,'keine',35,braucht_geld=True)==10800
    assert preis(600,3,'keine',35) is None and preis(600,3,'keine',60,braucht_geld=True,charakter=('verantwortungslos',)) is None
    for v in(127000,110000,60000,40000,0):print('Everest 127.000 M, Geldgeber',v,kasse(127000,v,5000 if v else 0,12,1 if v else 0,3700))
