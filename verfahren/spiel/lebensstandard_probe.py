"""Probe zu P264: Wie viel vom Einkommen fließt ins Leben, und wem reicht das?"""
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','lebensstandard.json')))
F,W,A=D['food_und_lifestyle'],D['wohnen'],D['anteil_ins_leben_nach_punkten']
def punkte(e,liebt=False,eigen=False):
    e={x.lower() for x in e};lieber=bool(e&set(D['lebt_lieber']))
    return sum(x in e for x in D['plus'])-sum(x in e for x in D['minus'])+liebt+(eigen and not lieber),lieber
def anteil(lohn,wohnung,stufe,kinder=0,auto=0,rate=0,eigen=False,lieber=False,sparen=0):
    st='normal' if stufe=='gut' and wohnung=='Kleine Wohnung' and not lieber else stufe
    wohnen=max(W[wohnung]['miete'],rate+W[wohnung]['instandhaltung']) if eigen else W[wohnung]['miete']
    return (wohnen+F[st]['m']*(2+kinder*D['kind_anteil'])+auto+sparen)/lohn
def fehlt(p,a,wohnung='',stufe=''):
    if wohnung=='Haus' and stufe=='gut':return 0
    return int(max(0,A[str(max(-2,min(2,p)))]-a)/D['je_prozentpunkte']+1e-9)
def jahre(stufen,weg=3):
    s=80
    for m in range(1,361):
        if (m-1)%12>=weg:s=min(80,s+1)
        if m>D['frei_monate'] and m%6==0:s-=D['sympathie_je_halbjahr']*stufen
        if s<45:return m/12
if __name__=='__main__':
    T=[('Ein Hilfsarbeiter, klein, sparsam',600,'Kleine Wohnung','sparsam'),('Zwei Hilfsarbeiter, klein, sparsam',1200,'Kleine Wohnung','sparsam'),('Zwei Hilfsarbeiter, klein, normal',1200,'Kleine Wohnung','normal'),('Arzt, klein, normal',2000,'Kleine Wohnung','normal'),('Arzt, Haus, gut',2000,'Haus','gut')]
    R=[]
    for n,l,w,s in T:
        a=anteil(l,w,s);R.append([fehlt(p,a,w,s) for p in(0,-1,-2)]);print('%-36s %3.0f %%'%(n,100*a),R[-1])
    print('Hält Jahre:',{k:jahre(k) for k in(1,2,3)})
    assert R==[[0,0,1],[1,2,3],[0,0,1],[0,1,2],[0,0,0]] and jahre(1) is None and jahre(2)==3.5 and jahre(3)==2
    # Abbezahltes Haus zählt wie die Miete, und der Häusliche ist einen Punkt zufriedener
    assert anteil(2000,'Haus','normal',eigen=True)==anteil(2000,'Haus','normal') and punkte(['Starr'],eigen=True)[0]==0 and punkte(['Starr','Gesellig'],eigen=True)[0]==-1
