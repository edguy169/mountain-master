"""Probe zu P275 bis P279: Wie lange hält sich ein Organisator, warum geht er, und wer kommt danach?"""
import json,os,random
from collections import Counter
import eigenschaften_probe as P,bedeutung_probe as B
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','vereine_und_leiter.json')));Q=D['bilanz']['punkte'];K=D['kletterer_wird_organisator'];V=D['verein_tauscht_aus']
def bilanz(touren):return sum(touren[-D['bilanz']['letzte_touren']:])
def urteil(b):return 'bleibt' if b>=V['bleibt_ab'] else 'nur wenn es einen Besseren gibt' if b>=V['nur_wenn_es_einen_besseren_gibt_ab'] else 'muss gehen'
def will(e):
    return not any(x in e for x in K['nie']) and 2*any(x in e for x in K['plus_2'])+sum(x in e for x in K['plus'])-sum(x in e for x in K['minus'])+K['lebensinhalt']*(B.bedeutung(e)=='lebensinhalt')>=K['braucht']
def gefragt(k):
    """k: spieler, halbrente, fuehrung, alter. Kommt er als Kandidat infrage?"""
    G=K['gefragt_wird'];return k['fuehrung']>=G['fuehrung_ab'] and k['alter']<=G['alter_hoechstens'] and (k['spieler'] or k['halbrente'])
def tour(r,gross,f):
    """Angenommen: große Touren schaffen ihre Vorgabe je nach Führung zu 20 bis 40 %, kleine zu 50 bis 70 %. Bei jeder siebten großen stirbt jemand."""
    p=(.2 if gross else .5)+.05*(f-5);x=r.random();b=Q['vorgabe_geschafft'] if x<p else Q['anderer_gipfel_oder_nur_ein_teil'] if x<p+.2 else Q['ohne_gipfel']
    if r.random()<(.15 if gross else .04):
        for _ in range(r.choices((1,2,3),(70,20,10))[0]):b+=Q['toter_schlecht_gefuehrt'] if r.random()<.5-.1*(f-5) else Q['toter_ohne_schuld']
    return b
LAND={'USA':(2,2,90),'Deutschland':(2,2,45),'Japan':(2,3,46),'Österreich':(1,3,54),'Schweiz':(1,2,58),'Großbritannien':(1,2,37),'Frankreich':(1,2,34),'Italien':(1,2,32),'Kanada':(1,1,45),'Indien':(1,0,20),'Spanien':(0,1,8),'Neuseeland':(0,1,9),'Argentinien':(0,1,9),'Slowenien':(0,1,5),'Südkorea':(0,1,10)}
def lauf(r,jahre=40):
    S=[];G=Counter();N=Counter();dauer=[];frei={l:[r.randint(5,9)] for l,(g,k,n) in LAND.items() if g}
    def neu(l,j,mindest=0):
        """Erst die Freien und die Kletterer in Halbrente, der Beste zuerst, höchstens drei werden gefragt"""
        C=[(f,'freier Organisator') for f in frei.get(l,[]) if r.random()<.5]
        for _ in range(int(LAND[l][2]*.3)):                       # so viele sind dort in Halbrente oder haben aufgehört
            f=r.choices((3,4,5,6,7,8),(20,30,25,15,7,3))[0]
            if f>=K['gefragt_wird']['fuehrung_ab'] and r.random()<.4:C.append((f,'Kletterer'))      # 40 % passen zum Schwerpunkt und sind jung genug
        for f,a in sorted((c for c in C if c[0]>=mindest),key=lambda c:-c[0])[:K['hoechstens_gefragt']]:
            if a=='Kletterer' and not will({x.lower() for x in P.kletterer(r,'Westeuropa')[1]}):continue
            if a!='Kletterer':frei[l]=[r.randint(5,8)]
            return dict(f=f,a=r.randint(48,62) if a=='Kletterer' else r.randint(35,55),seit=j,t=[],art=a)
        return None if mindest else dict(f=r.randint(5,8),a=r.randint(35,50),seit=j,t=[],art='neu ins Spiel')
    for l,(g,k,n) in LAND.items():
        for i in range(g+k):S.append(dict(l=l,gross=i<g,o=dict(f=r.randint(5,9),a=r.randint(35,60),seit=0,t=[],art='Start')))
    for j in range(jahre):
        for s in S:
            o=s['o'];o['a']+=1
            if r.random()<(.4 if s['gross'] else .8):o['t'].append(tour(r,s['gross'],o['f']))
            b=bilanz(o['t']);u=urteil(b);w=None
            if o['a']>=66+r.randint(-3,6):w,z='Alter',neu(s['l'],j)
            elif u=='muss gehen':w,z='muss gehen',neu(s['l'],j)
            elif u!='bleibt':
                z=neu(s['l'],j,o['f'])
                if z:w='ein Besserer kam'
            if w:G[w]+=1;N[z['art']]+=1;dauer.append(j-o['seit']);s['o']=z
    return G,N,dauer
if __name__=='__main__':
    G,N,A=Counter(),Counter(),[]
    for s in range(60):g,n,d=lauf(random.Random(s));G+=g;N+=n;A+=d
    print('Wechsel bei 37 Vereinen im Jahr: %.1f | im Schnitt %.0f Jahre im Amt'%(sum(G.values())/60/40,sum(A)/len(A)))
    print('Warum:',{k:'%d %%'%(100*v/sum(G.values())) for k,v in G.most_common()});print('Wer kommt:',{k:'%d %%'%(100*v/sum(N.values())) for k,v in N.most_common()},'| Kletterer werden Organisator, im Jahr %.1f'%(N['Kletterer']/60/40))
    r=random.Random(4);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(8000)];print('So viele Kletterer würden es machen: %d %%, mit geborener Anführer %d %%'%(100*sum(map(will,L))/8000,100*sum(will(e) for e in L if 'geborener anführer' in e)/sum('geborener anführer' in e for e in L)))
    assert urteil(bilanz([-1]))=='bleibt' and urteil(bilanz([-1,-1]))!='bleibt' and urteil(bilanz([-1-4]))=='muss gehen' and bilanz([3,-1,-1,-1])==-3
    Z=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','ziele.json')))['ziele'];O=[z for z in Z if z['nr'] in D['grosse_leiter']['ziele']]
    assert len(O)==6 and all(z['traum']=='Ja, als Organisator' and z['zaehlt'].startswith('als Leiter') for z in O)
    assert gefragt(dict(spieler=True,halbrente=False,fuehrung=8,alter=34)) and not gefragt(dict(spieler=False,halbrente=False,fuehrung=8,alter=34)) and not gefragt(dict(spieler=True,halbrente=False,fuehrung=4,alter=50))
