# Rechnet die Jugend (P188) mit den normalen Lernregeln (P55, P56) und dem normalen Training (P77) durch.
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/kindheit.json'),encoding='utf8'))
G=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/lernen_grenzen.json'),encoding='utf8'))
def hoechster_wert(haerteste):
    """So weit kommen Fels und Eis (P189). Wer nie etwas Schweres geschafft hat, bleibt stehen."""
    w=G['frei_bis_wert']
    for ziel in range(w+1,11):
        if haerteste>=G['fuer_wert_geklettert'][str(ziel)]:w=ziel
        else:break
    return 10 if w==10 else w
NOETIG={1:45,2:60,3:80,4:110,5:155,6:300,7:600,8:700,9:850}
SATZ=dict(fels=.8,eis=1.2,ausdauer=.3,kraft=.3,ueberleben=1,orientierung=.4,risiko=.4,nerven=.45)
TALENT=dict(niedrig=.72,normal=1,gut=1.22,elite=1.46,aussergewoehnlich=1.72)
KOSTEN={1:1,2:2,3:3,4:4,5:5,6:6,7:8,8:10,9:13,10:16}
TRAINING=1.15;TEILE=dict(fels=.4,eis=.1,ausdauer=.25,kraft=.25);DAHEIM=dict(fels=6,eis=6,ausdauer=10,kraft=10)
def passung(d):return 0 if d<=-3 else .1 if d<=-2 else .6 if d<=-1 else .82 if d<=.5 else 1 if d<=1.5 else .72 if d<=2.5 else .32
def tour(t,a,sw):
    h=1.5 if a<11 else 2.5 if a<15 else 3.5;g=a>=15
    return dict(fels=(t*h*.85,sw),eis=(t*h*.15 if a>=12 else 0,min(sw,5)),ausdauer=(t*6,min(6,3+(a-6)/3)),kraft=(t*4,min(4,1+(a-6)/3)),
                orientierung=(t*(1.5 if g else .5),sw-1),risiko=(t*h*(.6 if g else .2),sw),nerven=(t*h*(.7 if g else .3),sw),ueberleben=(t/5*1.5,3))
def jugend(art,talent,bis=18,haupt=('fels','nerven')):
    """Alle Werte mit dem Alter bis. Höhe und Führung fehlen, sie zählen zusammen 3 Punkte."""
    e=D['beispiele'][art];S={k:1. for k in SATZ};v_=D['von_selbst'];m=D['mentor_touren_im_jahr']
    hart=0
    for a in range(7,bis):
        if a<13:t=(v_['tage_7_bis_10'] if a<11 else v_['tage_11_bis_12'])+(m['9_bis_12'] if a>=9 else 0);J=tour(t,a,2 if a<9 else 3);tr=0
        else:
            tr=e['training_tage_im_monat']*12
            J=tour(m['13_bis_14'],a,4) if a<15 else tour(e['touren_tage_im_jahr'],a,e['schwere'])
        q=1 if a>=15 else D['lernen_bis_14_mal']
        for _ in range(20):
            for k in S:
                v=S[k];x,s=J[k];f=q*TALENT[talent]*(1.18 if k in haupt else 1)*(1 if v<=4 else 1-.045*(v-4))
                p=x/20*SATZ[k]*passung(min(s,v+1)-v)
                if tr and k in TEILE and v<DAHEIM[k]:p+=tr/20*TRAINING*TEILE[k]
                if v>=D['frueh_gut']['voll_bis_wert'][talent]:f*=D['frueh_gut']['darueber_mal']
                S[k]=min(10,v+p*f/NOETIG[int(v)])
                if k in G['gilt_fuer']:S[k]=min(S[k],hoechster_wert(max(hart,s)))
            hart=max(hart,e['schwere'] if a>=15 else 4)
    return S
def punkte(S):return 3+sum(KOSTEN[int(v)] for v in S.values())
if __name__=='__main__':
    for e in D['beispiele']:
        assert D['beispiele'][e]['training_tage_im_monat']+D['beispiele'][e]['touren_tage_im_jahr']/12<=30-D['schule_tage_im_monat']
        for t in TALENT:
            S=jugend(e,t);m=jugend(e,t,16)
            print('%-8s%-18s mit 18 Fels %.1f Eis %.1f Nerven %.1f Ausd %.1f Kraft %.1f, %2d Punkte | mit 16 Fels %.1f %s'%(e,t,S['fels'],S['eis'],S['nerven'],S['ausdauer'],S['kraft'],punkte(S),m['fels'],'zweiter Mentor' if max(m['fels'],m['eis'])>=5 else ''))
    m=jugend('alles','aussergewoehnlich')                      # Vorbild ist Reinhold Falkner mit 18, Fels 7 und 50 Punkte
    assert 7<=m['fels']<8 and 42<=punkte(m)<=52
    for t in('niedrig','normal','gut','elite'):assert jugend('alles',t)['fels']<6.5 and punkte(jugend('alles',t))<punkte(m)
    assert [hoechster_wert(x) for x in(4,5,6,7,8)]==[6,6,7,8,10]          # nie über 5 geklettert heißt höchstens 6
    assert punkte(jugend('wenig','normal'))<=22
