# Probe A6: Geld einmal im Ganzen durchrechnen (Konzept v200, P162). Alle Preise aus dem Konzept, Annahmen stehen dabei.
J=[1963,1970,1980,1990,2000,2010,2020]
FLUG=dict(zip(J,[1,.8,.4,.35,.28,.2,.15])); LUFT=dict(zip(J,[8,6.4,3.2,2.8,2.2,1.6,1.2]))
MAT=dict(zip(J,[125,119,106,94,88,81,75])); MED=dict(zip(J,[20,19,18,17,17,17,17])); O2=dict(zip(J,[100,90,80,72,68,65,65]))
FUNK=dict(zip(J,[250,238,213,188,163,150,138])); HAND=dict(zip(J,[100,95,85,75,65,60,55]))
def flug(km,j,selten=True):
    p=100+15*min(km,6000)/100+9*max(0,km-6000)/100
    return p*FLUG[j]*((1.6 if j<1980 else 1.2) if selten else 1)
PERMIT={ # Nepal: Everest, 8000er, 7000er
 1963:(4000,3000,2000),1970:(4000,3000,2000),1980:(4000,3000,2000),1990:(5000,3000,2000),2000:(6000,3500,2000),2010:(7000,3500,2000),2020:(8000,2500,1250)}
def permit(art,j,n):
    p=PERMIT[j][{'E':0,'8':1,'7':2}[art]]
    g={2000:4,2010:4,2020:1}.get(j)
    return p*(-(-n//g) if g else 1)
def klein(km,j,bus=False,art='7',n=4):
    # 4 Leute, 60 Tage am Berg, 12 Schlafplätze, 8 Fixseile, 10 Medizin, Funk; 80 kg Übergepäck im Flugzeug; Träger 2.000 M
    weg=n*2*((km*1.3/100*(10 if j<1970 else 4.5)) if bus else flug(km,j) if km>400 else 10)
    fracht=0 if bus or km<400 else 80*LUFT[j]
    vor=n*60*2+20*MAT[j]+10*MED[j]+FUNK[j]+2*HAND[j]
    return (weg+fracht+vor+2000+permit(art,j,n))/n
def gross(km,j,hp_zahlt=True):
    # Everest, 12 Kletterer, 20 Hochträger: Summen aus dem Konzept 1963 (44.000/52.000/4.000/23.000), Reise und Vorräte mit den Werten nach Jahr
    reise=12*2*flug(km,j); fr=max(0,(44000-12*2*flug(6600,1963)))/8*LUFT[j]
    vor=23000*(MAT[j]/125*.7+.3*O2[j]/100)
    return reise,fr,52000,4000,vor,permit('E',j,17 if hp_zahlt else 12)  # 4 Hochträger zählen wie 1 Kletterer (P162)
if __name__=='__main__':
    print('Kosten je Kopf, 7.000er Nepal, 4 Leute'); ORT={'München':6600,'Denver':12500,'Tokio':5200,'Buenos Aires':16500,'Delhi':800,'Kathmandu':0}
    print('%-14s'%'',*['%7d'%j for j in J])
    for o,km in ORT.items(): print('%-14s'%o,*['%7d'%klein(km,j) for j in J])
    print('%-14s'%'München Bus',*['%7d'%klein(6600,j,True) for j in J[:2]])
    print('Alpin 8.000er',*['%7d'%klein(6600,j,False,'8') for j in J])
    print('Everest Belagerung ab München, gesamt'); 
    for hz in (True,False): print('Hochträger zahlen ein Viertel ' if hz else 'ohne Hochträger            ',*['%7d'%sum(gross(6600,j,hz)) for j in J])
    print(' Genehmigung davon',*['%7d'%gross(6600,j)[-1] for j in J])
    # Berufe in Deutschland: Jahreslohn, Monate Arbeit, Lohn weg je Monat Tour
    B={'Teilzeit 11 Tage':(300,12),'Hilfsarbeit':(600,12),'Lehrer':(900,12),'Kameramann':(1000,12),'Ingenieur':(1200,12),'Arzt':(2000,12),'Anwalt':(2250,12),
       'Ski':(1500,4),'Wald':(1320,5),'Bau':(950,7),'Ski und Bau':(12650/11,11),'Bergführer neu':(9000/12,12),'Bergführer gut':(14400/12,12),'Bergführer Elite':(27000/12,12),
       'Staat Polen':(900,12),'Reich':(3000,12),'Talent mit Förderer':(5000/12,12),'Star, Firma+Förderer':(8500/12,12)}
    HOBBY=700 # Wochenenden mit der Bahn 350, zwei Wochen Alpen 200, Ersatz Ausrüstung 100, Alpenverein 50
    def rechne(lohn,mon,leben,miete,tour,dauer,urlaub_monate,verlust):
        jahr=lohn*mon-12*leben-HOBBY
        weg=dauer-urlaub_monate
        netto=tour+(lohn*max(0,weg) if verlust else 0)-(leben-miete)*dauer
        return jahr,netto
    for j,dauer,tour,txt in [(1963,5,klein(6600,1963,True),'mit Bus, 5 Monate'),(1963,3,klein(6600,1963),'mit Flug, 3 Monate'),(1980,2.5,klein(6600,1980),'Flug'),(2000,2,klein(6600,2000),'Flug'),(2020,2,klein(6600,2020),'Flug')]:
        print('\n',j,txt,'Tour je Kopf',round(tour)); url={1963:17,1980:28,2000:30,2020:30}[j]/21.7
        print('%-22s %8s %8s %8s | %s'%('Beruf','frei/J','Tour net','Touren/10J','sparsam'))
        for b,(l,m) in B.items():
            verl=b not in('Ski','Wald','Bau','Staat Polen','Reich','Talent mit Förderer','Star, Firma+Förderer')
            u=url if b in('Hilfsarbeit','Ingenieur','Kameramann') else 1.4 if b=='Lehrer' else url/2 if 'Teilzeit' in b else 0
            vl=verl
            a=rechne(l,m,340,60,tour,dauer,u,vl); s=rechne(l,m,160,60,tour,dauer,u,vl)
            f=lambda x:min(99,10*x[0]/x[1]) if x[0]>0 else 0
            print('%-22s %8d %8d %8.1f | %8d %6.1f'%(b,a[0],a[1],f(a),s[0],f(s)))
    print('\nLänder, Hilfsarbeiter, Jahre Sparen bis zum ersten 7.000er in Nepal, sparsam')
    ST={'Reich':(1.2,1.2),'Normal':(1,1),'Mittel':(.75,.85),'Niedrig':(.5,.65),'Arm':(.35,.5)}
    for land,st,km,j,bus in [('USA 1963','Reich',12500,1963,0),('Deutschland 1963','Normal',6600,1963,1),('Japan 1963','Mittel',5200,1963,0),('Spanien 1963','Niedrig',7800,1963,1),('Südkorea 1963','Arm',4100,1963,0),('Indien 1963','Arm',800,1963,0),('Nepal 1963','Arm',0,1963,0),('Argentinien 1963','Mittel',16500,1963,0),
        ('Japan 1980','Normal',5200,1980,0),('Südkorea 1980','Niedrig',4100,1980,0),('Polen 1990','Niedrig',6000,1990,0),('Nepal 2000','Arm',0,2000,0),('Peru 2000','Niedrig',16500,2000,0),('Deutschland 2020','Normal',6600,2020,0)]:
        w,c=ST[st]; t=klein(km,j,bool(bus)); d=5 if bus else 3 if j<1980 else 2
        frei_n=(600*w-340*c)*12-700; frei_s=(600*w-160*c)*12-(700 if c>=.85 else 350); n=t+600*w*(d-.6)-100*c*d
        print('%-18s Tour %6d  netto %6d  normal %5.1f J  sparsam %5.1f J'%(land,t,n,n/frei_n if frei_n>0 else 99,n/frei_s))
    print('\nProfi: Einnahmen je Jahr (10 M je Ruhm + 20 M je Geschichte)')
    for R,G in [(50,400),(300,0),(440,0),(440,400),(1000,0),(1000,800),(2000,0),(3000,0),(3000,2700),(5000,0),(8000,0)]:
        wert=10*R+20*G; werb=10*R if R>=300 else 0; vort=40*(10*R+20*G)/60; ext=5*R if R>=2000 else 0
        buch=wert if G else 0; itv=wert/15 if G else 0; film=wert*2/3 if R>=2000 and G else 0
        print('Ruhm %5d Geschichte %5d: ohne neue Tour %7d (Monat %5d), dazu Buch %6d Interviews %5d Film %6d -> %7d'%(R,G,werb+10*R*40/60+ext,(werb+10*R*40/60+ext)/12,buch,itv,film,werb+vort+ext+buch+itv+film))
    print('\nGeldgeber 1963 je Jahr:',dict(Vereine=13*60+24*15,Stiftungen=8*50,Foerderer=7*15+40+3*15+9*5,Ministerien=80,Staat=300),'Tausend M')
    print('Kader Gehalt im Jahr: SU 30 Leute',30*900*12,'China 20',22*900*12)
