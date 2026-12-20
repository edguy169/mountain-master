# Eine ganze Expedition Tag für Tag, nur um zu sehen, ob alle Entscheidungen zusammenpassen (P170 bis P181).
# Bauzeit, Krankheit, Unfälle und Wetter sind grobe Startwerte. Im Spiel kommen sie aus dem Planer (P98), dem Körper (P60 bis P65) und dem Gelände.
import random,sys,collections,statistics as st
from entscheiden import Person,Moeglichkeit
import entscheiden as E,krise as KR
from leiten import *
from leiten_probe import zp
def lauf(r,ziel='traum',leiter=None,tage=62,nK=12,nH=20,schreib=None):
    S=schreib or (lambda *a:None);C=collections.Counter();L=leiter or zp('Leiter',r,fuehrung=r.randint(5,8),ueberleben=7);K=[zp('K%d'%i,r,eis=r.randint(5,8)) for i in range(nK-1)];H=[zp('H%d'%i,r) for i in range(nH)]
    for p in K+H:p.vertrauen={'Leiter':r.gauss(60,11)};L.vertrauen[p.name]=r.gauss(58,10)
    arzt=max(K,key=lambda p:p.k['ueberleben']);V={p.name:r.gauss(78,7) for p in K};Of={p.name:100. for p in K};krank={p.name:0. for p in K};weiss=set();zu={};runter={}
    zk={p.name:r.choice(['normal','gross','gross','traum']) for p in K};bau=0.;noetig=r.gauss(33,3);seil=0;gut=True;oben=set();tot=0;versuche=0;pausebis=0;weg=set();fl=30;ende='Zeit vorbei';funkaus=0
    auserwaehlt=None;team=None;gipfeltag=None;letztes=0;kr=None
    WE=[True]
    for _ in range(tage+20):WE.append(r.random()<(.75 if WE[-1] else .2))
    for tag in range(1,tage+1):
        gut=WE[tag];sturm=not gut and r.random()<.3;da=[p for p in K if p.name not in weg]
        for p in da:
            V[p.name]=max(0,V[p.name]-max(0,r.gauss(.45,.6)));Of[p.name]=max(30,Of[p.name]-.35)
            if krank[p.name]==0 and r.random()<.006:krank[p.name]=r.uniform(24,40)
            elif krank[p.name]>0:
                k=krank[p.name];
                if p.name in runter:krank[p.name]=max(0,k-14);runter.pop(p.name) if krank[p.name]==0 else None;continue
                krank[p.name]=min(100,k+r.gauss(3,4))
                if p.name not in weiss:
                    if verschweigt(p,k,zk[p.name],L):
                        C['verschwiegen']+=1;a=faellt_auf(k,arzt if arzt is not p else None,r.choice(da),'team',r)
                        if a:weiss.add(p.name);p.vertrauen['Leiter']-=0;L.vertrauen[p.name]+=Z['verschweigen']['aufgeflogen_vertrauen'];C['aufgeflogen']+=1;S(tag,p.name,'hat Kopfweh verschwiegen,',a,'merkt es')
                    else:weiss.add(p.name);S(tag,p.name,'meldet sich krank')
                if p.name in weiss:
                    x=kranker(L,krank[p.name],k,arzt=arzt)
                    if x in('runter','sofort runter'):runter[p.name]=tag;weiss.discard(p.name);C['runtergeschickt']+=1;S(tag,p.name,x)
                if krank[p.name]>=90 and r.random()<.25:weg.add(p.name);tot+=1;C['tot']+=1;kr=('tod',p.name,'krankheit',1);S(tag,p.name,'stirbt an der Höhe')
        for was,w in mit_wem_reden(L,[p for p in da],V,{},zu,tag,r):
            zu[w]=tag;C[was]+=1
            if was=='Mut machen':V[w]+=2
        fit=[p for p in da if p.name not in runter and krank[p.name]<24];s_,an,li=abgeben(L,9,da);C['liegen geblieben']+=li
        if tag>pausebis and not kr and bau<noetig and not sturm:
            m=Moeglichkeit('weiter',6,chance=.0015 if gut else .006,summe=2,wetter='gut' if gut else 'schnee')
            w=weigerung([p for p in H if p.name not in weg],L,m)[0];C['Hochträger '+w]+=1
            if w!='bleiben unten':bau+=(1 if gut else .55)*(1-.05*li)*min(1,len(fit)/6)
        if not kr and r.random()<(.010 if not sturm else .03) and bau>5:
            if r.random()<.45:
                n=r.choice([1,1,1,2,3]);kr=('tod',None,'route',n)
                for _ in range(n):
                    q=r.choice([p for p in K+H if p.name not in weg]);weg.add(q.name);tot+=1;C['tot']+=1
                S(tag,'Eisschlag,',n,'Tote')
            else:kr=('lager',)
        if kr and kr[0]=='lager':
            rest=noetig-bau;x,_=KR.leiter_waehlt(L,KR.Stand(tage-tag,len(fit),nH),[KR.Ausweg('reparieren',rest+8+10,38,4),KR.Ausweg('weniger Lager',rest+3+10,46,4),KR.Ausweg('schneller Versuch',12,54,2)],ziel,r.gauss(0,1));kr=None;C['Krise '+(x.name if x else 'Schluss')]+=1;S(tag,'Lager zerstört, Leiter:',x.name if x else 'Schluss')
            if not x:ende='nach Krise abgebrochen';break
            noetig+={'reparieren':8,'weniger Lager':3,'schneller Versuch':0}[x.name]
            if x.name=='schneller Versuch':bau=noetig
        elif kr:
            _,wer,urs,n=kr;kr=None;pausebis=tag+KR.pause();lw,_=KR.nach_tod(L,ziel,'team',urs,n,30,[])
            for p in [p for p in K if p.name not in weg]:
                x,_=KR.nach_tod(p,zk[p.name],r.choice(['team','team','team','freund']),urs,n,30,[L],L)
                if x=='geht heim':
                    if kann_heim(p,16,True,40,r.gauss(2500,900),1700)[0]:weg.add(p.name);C['heimgegangen']+=1
                    else:C['will heim, kann nicht']+=1
            hw=KR.hochtraeger_machen_weiter([KR.nach_tod(p,'normal','bekannter',urs,n,30,[L],L,hochtraeger=True)[0] for p in H if p.name not in weg])
            S(tag,'nach dem Unglück: Leiter',lw,'| Hochträger',hw)
            if lw!='macht weiter' or not hw or len([p for p in K if p.name not in weg])<2:ende='nach Todesfall abgebrochen';break
        if bau>=noetig and team is None and tag>pausebis and tag>=letztes:
            vh=[('gut' if WE[tag+d]==(r.random()<(.71 if d<=3 else .6)) else 'schlecht') for d in range(8)];x=gipfelstart(L,vh,5,tage-tag,8)
            if x=='zu spät':ende='Zeit vorbei';break
            if x=='los' or x=='warten' and False:
                kand=sorted([p for p in fit if Of[p.name]>=70 and p.name not in oben and KR and macht_noch_mit(p,L)=='macht mit'],key=lambda p:-(p.k['eis']+p.k['hoehe']+p.k['ausdauer'])/3*Of[p.name]/10)     # P236
                if len(kand)<2:ende='keine Leute mehr für den Gipfel';break
                team=kand[:2];gipfeltag=gipfeltag0=tag+5;versuche+=1;S(tag,'Gipfelteam geht los:',[p.name for p in team])
        if team and tag==gipfeltag:
            lst=[p for p in fit if p not in team and r.random()<.35]
            gef=sum(1 for p in lst if alleingang(p,zk[p.name],Moeglichkeit('weiter',11,chance=.004,summe=p.k['eis']-4,rueckweg=1.25,allein=True,wetter='gut' if gut else 'schnee'),L,krank[p.name],r.random()<.5,'freund' if r.random()<.15 else None));C['auf eigene Faust']+=gef
            if not gut and tag<gipfeltag0+wie_lange_warten(7900,3,2 if fl>=12 else 0):gipfeltag+=1;C['wartet oben einen Tag']+=1;continue
            if not gut:C['Gipfelteam wartet oder dreht um']+=1;S(tag,'oben schlechtes Wetter, zurück');ok=False
            else:
                f=gruppenfuehrer(team,4,L);spaet=r.random()<.45;ok=not spaet
                if spaet:
                    h=r.choice([1,1,2,4]);halt=freie_hand(L,f) or haelt_absprache(f,L,zk[f.name],h)
                    m=Moeglichkeit('weiter',h,chance=.002,summe=2,rueckweg=1.1,nacht=h>2,wetter='gut');traut=E.gefahr(f,m)<=E.grenze(f,zk[f.name],halb=True)
                    if halt and not freie_hand(L,f):C['hält Umkehrzeit']+=1
                    elif traut:
                        C['geht trotz Umkehrzeit weiter']+=1;ok=True
                        if r.random()<.04:q=r.choice(team);weg.add(q.name);tot+=1;C['tot']+=1;S(tag,q.name,'kommt im Abstieg um')
            if ok:oben|={p.name for p in team};S(tag,'GIPFEL',[p.name for p in team])
            zurueck=set(p.name for p in team);team=None;fl-=8;frisch=[p for p in fit if p.name not in oben|zurueck and Of[p.name]>=70];letztes=tag+(0 if len(frisch)>=2 else Z['zweiter_versuch']['ruhe_tage'])
            if not zweiter_versuch(L,KR.Stand(tage-tag,9,9,fl),8,8,[(p,Of[p.name]) for p in fit if p.name not in oben],len(frisch)>=2):ende='fertig' if oben else 'nach Fehlversuch Schluss';break
    return dict(oben=len(oben),tot=tot,ende=ende if not oben else 'Gipfel',versuche=versuche,tag=tag,C=C)
if __name__=='__main__':
    print('BEISPIEL');r=random.Random(11);lauf(r,schreib=lambda t,*a:print('   Tag %2d'%t,*a))
    for e in((),('vorsichtig',),('waghalsig',),('stur',)):
        r=random.Random(5);N=1000;R=[lauf(r,leiter=Person('Leiter',e,fuehrung=6,ueberleben=7)) for _ in range(N)];en=collections.Counter(x['ende'] for x in R);C=sum((x['C'] for x in R),collections.Counter())
        print('\nLeiter',e[0] if e else 'normal','| Gipfel %d %%'%(100*en['Gipfel']/N),'| mindestens ein Toter %d %%'%(100*sum(x['tot']>0 for x in R)/N),'| Versuche %.1f'%st.mean(x['versuche'] for x in R),'| Ende sonst',{k:'%.0f %%'%(100*v/N) for k,v in en.most_common() if k!='Gipfel'})
        if not e:print('   je Expedition:',{k:round(v/N,2) for k,v in sorted(C.items())})
