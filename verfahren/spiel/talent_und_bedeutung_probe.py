"""Probe zu P267: Wie weit kommt ein Talent, je nachdem was ihm das Klettern bedeutet? Rechnet mit den normalen Lernregeln (P55, P56)."""
import random
import jugend_probe as J, bedeutung_probe as B, eigenschaften_probe as P
TAGE={k:v for k,v in B.B['bergtage_im_jahr'].items() if k!='quelle'}
TRAIN={'hobby':40,'sehr_wichtig':100,'lebensinhalt':110}      # volle Trainingstage im Jahr, Abende umgerechnet
JUGEND={'hobby':'wenig','sehr_wichtig':'normal','lebensinhalt':'alles'}
DECKEL=dict(niedrig=8,normal=8,gut=8,elite=9,aussergewoehnlich=10)   # P55, Hauptfeld
STUNDEN=dict.fromkeys(TAGE,.9)                                # schwerer Fels je Bergtag, auf die Tabelle im Konzept geeicht
def verlauf(stand,talent,bis=40):
    v=J.jugend(JUGEND[stand],talent)['fels'];W={}
    for a in range(18,bis+1):
        W[a]=v
        for _ in range(50):
            schwer=v+.8 if stand!='hobby' else v                # wer ernst macht, sucht schwere Stellen
            f=J.TALENT[talent]*1.18*(1 if v<=4 else 1-.045*(v-4))
            p=TAGE[stand]/50*STUNDEN[stand]*J.SATZ['fels']*J.passung(schwer-v)
            if v<6:p+=TRAIN[stand]/50*J.TRAINING*J.TEILE['fels']
            v=min(DECKEL[talent],v+p*f/J.NOETIG[min(9,int(v))])
    return W
def erreicht(stand,talent,wert,bis=75):
    return next((a for a,v in verlauf(stand,talent,bis).items() if v>=wert),None)
if __name__=='__main__':
    print('Eichung, Konzept sagt 52, 32, 37 Jahre:',erreicht('sehr_wichtig','normal',8),erreicht('lebensinhalt','elite',9),erreicht('lebensinhalt','aussergewoehnlich',10))
    for t in J.TALENT:
        print('%-18s'%t,' | '.join('%s: 25 J. %.1f, 30 J. %.1f, 40 J. %.1f'%(s,*(verlauf(s,t)[a] for a in(25,30,40))) for s in TAGE))
    r=random.Random(7);n=20000;A=dict(niedrig=40,normal=30,gut=20,elite=9,aussergewoehnlich=1)
    L=[({x.lower() for x in P.kletterer(r,'Westeuropa')[1]},r.choices(list(A),list(A.values()))[0]) for _ in range(n)]
    S=['hobby','sehr_wichtig','lebensinhalt'];V={(s,t):verlauf(s,t) for s in S for t in A}
    def stufe(p):return 'lebensinhalt' if p>=2 else 'sehr_wichtig' if p>=0 else 'hobby'
    def rechnen(name,f):
        E=[(stufe(f(B.pkt(e,B.B),t)),t) for e,t in L];top=[s for s,t in E if t in('elite','aussergewoehnlich')]
        print(name,'| Spitzentalente in %:',{s:round(100*top.count(s)/len(top)) for s in S},'| von 620 haben mit 35 Fels ab 8: %.0f, ab 9: %.1f'%tuple(620*sum(V[x][35]>=w for x in E)/n for w in(8,8.95)))
    rechnen('nur Charakter          ',lambda p,t:p)
    rechnen('Spitze nie Hobby       ',lambda p,t:max(0,p) if t in('elite','aussergewoehnlich') else p)
    rechnen('Elite +1, Ausnahme +2  ',lambda p,t:p+{'elite':1,'aussergewoehnlich':2}.get(t,0))
    rechnen('beides                 ',lambda p,t:max(0,p+{'elite':1,'aussergewoehnlich':2}[t]) if t in('elite','aussergewoehnlich') else p)
    assert erreicht('sehr_wichtig','normal',8) in range(49,56) and erreicht('lebensinhalt','elite',9) in range(30,35) and B.bedeutung({'ohne ehrgeiz','ängstlich','gesellig'},'elite')=='sehr_wichtig'
