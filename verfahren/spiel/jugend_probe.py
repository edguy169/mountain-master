# Rechnet die Jugend (P188) mit den normalen Lernregeln (P55, P56) durch und prüft, ob mit 18 das Richtige herauskommt.
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/kindheit.json'),encoding='utf8'))
NOETIG={1:45,2:60,3:80,4:110,5:155,6:300,7:600,8:700,9:850}
SATZ=dict(fels=.8,eis=1.2,ausdauer=.3,kraft=.3,ueberleben=1,orientierung=.4,risiko=.4,nerven=.45)
TALENT=dict(niedrig=.72,normal=1,gut=1.22,elite=1.46,aussergewoehnlich=1.72)
KOSTEN={1:1,2:2,3:3,4:4,5:5,6:6,7:8,8:10,9:13,10:16}
def passung(d):return 0 if d<=-3 else .1 if d<=-2 else .6 if d<=-1 else .82 if d<=.5 else 1 if d<=1.5 else .72 if d<=2.5 else .32
def jugend(einsatz,talent,bis=18,haupt=('fels','nerven')):
    """Alle Werte mit dem Alter bis. Höhe und Führung fehlen, sie zählen zusammen 3 Punkte."""
    e=D['einsatz'][einsatz];S={k:1. for k in SATZ}
    for a in range(7,bis):
        i=0 if a<11 else 1 if a<15 else 2
        t=e[('tage_7_bis_10','tage_11_bis_14','tage_15_bis_17')[i]];h=(1.5,2.5,3.5)[i];sw=e['schwere'][i];g=i==2
        J=dict(fels=(t*h,sw),eis=(e['eisstunden'][i],min(sw,5)),ausdauer=(t*6,min(6,3+(a-6)/3)),kraft=(t*4,min(4,1+(a-6)/3)),
               orientierung=(t*(1.5 if g else .5),sw-1),risiko=(t*h*(.6 if g else .2),sw),nerven=(t*h*(.7 if g else .3),sw),ueberleben=(e['biwaknaechte'][i]*1.5,3))
        q=1 if a>=15 else D['lernen_bis_14_mal']
        for _ in range(20):
            for k,(x,s) in J.items():
                v=S[k];S[k]=min(10,v+x/20*SATZ[k]*q*passung(min(s,v+1)-v)*TALENT[talent]*(1.18 if k in haupt else 1)*(1 if v<=4 else 1-.045*(v-4))/NOETIG[int(v)])
    return S
def punkte(S):return 3+sum(KOSTEN[int(v)] for v in S.values())
if __name__=='__main__':
    for e in D['einsatz']:
        for t in TALENT:
            S=jugend(e,t);m=jugend(e,t,16)
            print('%-9s%-18s mit 18 Fels %.1f Nerven %.1f Ausdauer %.1f, %2d Punkte | mit 16 Fels %.1f %s'%(e,t,S['fels'],S['nerven'],S['ausdauer'],punkte(S),m['fels'],'zweiter Mentor' if m['fels']>=5 else ''))
    m=jugend('alles','aussergewoehnlich')                      # Vorbild ist Reinhold mit 18, Fels 7 und 50 Punkte
    assert 7<=m['fels']<8 and 42<=punkte(m)<=52
    assert punkte(jugend('nebenbei','normal'))<=20
