"""Proben zur Verteilung des Ansehens im Team (P189).
Wert = Berg mal Stufe mal Rekorde mal Rang plus Preis (P127). Die Stufen sind geschätzt, bis die Berge gebaut sind."""
MAL={5:.5,6:1,7:2,8:3,9:5,10:7,11:10,12:15,13:23}
ANTEIL={'chef_von_beidem':1,'chef_gipfelteam':.8,'teilnehmer_oben':.4,'leiter_unten':.25,'team_unten':.10,'ohne_chef_oben':1}
import json,os
Z8=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','achttausender_zuschlag.json'),encoding='utf8'))
def oben_zuschlag(bisher_oben,hauptgipfel_8000=True,eigener_rekord=1):
    """P318. Zuschlag, solange erst wenige auf einem Achttausender waren. Er wird mit einem Rekord auf dem Berg oder der Route nicht malgenommen, es zählt der höhere"""
    z=next((x['mal'] for x in Z8['stufen'] if bisher_oben<x['bisher_oben_unter']),1) if hauptgipfel_8000 else 1
    return max(z,eigener_rekord)
def summe(l):return sum(x*.95**i for i,x in enumerate(sorted(l,reverse=True)))
def w(stelle,hoehe,gefahr,gescheitert,mal=1,preis=0,berg=100):return berg*MAL[stelle+hoehe+gefahr+gescheitert]*mal+preis
N53=w(4,2,2,1,5*2,5000); N62=w(5,2,2,0,3*1.75); N70=w(6,2,2,1,3*1.5)          # Nanga Parbat
LEUTE={                                                                    # nur Touren, auf denen sie oben waren, aber nicht Chef
 'Lachenal, Annapurna 1950':[w(4,2,2,0,5*2,5000+10000)],
 'Lacedelli, K2 1954':[w(5,1,2,1,5,15000)],
 'Löw und Mannhardt, Nanga Parbat 1962':[N62],
 'Kuen und Scholz, Nanga Parbat 1970':[N70],
 'Cichy, Everest im Winter 1980':[w(4,1,1,2,2,1500)],                  # 2.100 wie im Beispiel im Konzept
 'Kammerlander, 7 Achttausender mit Messner':[w(6,2,2,0,3*1.5*1.25),w(5,2,1,0,2*1.5*1.25),w(5,2,1,0,1.5*1.25)]+[w(5,2,1,0,1.5*1.25)]*4,
 'Habeler, Hidden Peak 1975 und Everest 1978':[w(5,2,1,0,3*1.5*2*1.25,5000),26050],
}
def hoechster_punkt(voll,hoehe_anteil,bisher):
    """P190. voll = Wert der Erstbegehung ohne Preise, hoehe_anteil 0 bis 1 vom Einstieg bis oben, bisher = höchster Punkt anderer oder None."""
    if hoehe_anteil>=1 or (bisher is not None and hoehe_anteil<=bisher):return 0
    if hoehe_anteil>=.9:return voll*.25
    if hoehe_anteil>=2/3:return voll*.10
    return voll*.03 if bisher is not None else 0
if __name__=='__main__':
    for a in(.5,.25):print('Herrligkoffer mit %d %%: Anfang 1963 %d, nach 1970 %d'%(a*100,summe([N53*a,N62*a]),summe([N53*a,N62*a,N70*a])))
    print('Buhl 1953',N53*ANTEIL['chef_gipfelteam'],'| Herzog 1950',w(4,2,2,0,5*2,5000+10000),'| Hilliard und Norbu 1953 je',w(4,2,1,0,5,40000)*.8)
    # P212: Der Everest 1953 bleibt die größte einzelne Leistung, erst alle 14 sind mehr
    e=w(4,2,1,0,5,40000)*.8;assert 26050<e<58600
    for n,l in LEUTE.items():print('%-46s voll %6d | 60 %% %6d | 40 %% %6d | 30 %% %6d'%(n,summe(l),*[summe(l)*a for a in(.6,.4,.3)]))
    h=summe([N53*.25,N62*.25]);assert 3000<=h<N53*.8/2
    for n,l in LEUTE.items():
        v=summe(l)*ANTEIL['teilnehmer_oben']
        assert (v>3700) if any(k in n for k in('Habeler','Lachenal','Lacedelli')) else 300<=v<3000,(n,v)
    k2=hoechster_punkt(w(5,2,2,1,5*2),(8371-5000)/(8611-5000),.8);ev=hoechster_punkt(w(4,3,1,0,5*2),(8573-5150)/(8848-5150),.86)
    print('Höchster Punkt: Wiessner %d, Norton %d'%(k2,ev))
    assert k2==1750 and ev==750 and hoechster_punkt(900,.05,None)==0 and hoechster_punkt(900,.7,.8)==0 and hoechster_punkt(900,.5,.4)==27
    for n,o,stufe in(('Everest 1963',9,7),('Everest mit 120 Leuten',120,6),('Everest heute',6000,6)):print(n,[round(100*MAL[stufe]*oben_zuschlag(o)*a) for a in(1,.8,.4)])
    assert [oben_zuschlag(9),oben_zuschlag(49),oben_zuschlag(50),oben_zuschlag(199),oben_zuschlag(200),oben_zuschlag(9,False),oben_zuschlag(9,True,3),oben_zuschlag(0,True,5)]==[2,2,1.5,1.5,1,1,3,5]
    # Winter und ohne Sauerstoff, nur Achttausender: voller Wert wie in den Beispielen von P127, ohne Preis
    wi=hoechster_punkt(100*MAL[11]*2*1.1,.95,.8);os_=hoechster_punkt(100*MAL[9]*2*1.05,.95,.925)
    print('K2 im Winter %d, Everest ohne Sauerstoff %d'%(wi,os_))
    assert round(wi)==550 and 255<os_<270
