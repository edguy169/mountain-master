"""Probe zu P271: Wann kündigt jemand und lebt vom Klettern, und wann muss er zurück in den Job?"""
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','bedeutung_des_kletterns.json')))['profi_werden']
def jahre(b,e):
    e=set(e);return max(D['mindestens_jahre'],D['jahre_hintereinander'][b]+bool(e&set(D['ein_jahr_mehr']))-bool(e&set(D['ein_jahr_weniger'])))
def name(ruhm):return 0 if ruhm<300 else 10*ruhm+40*10*ruhm/60      # Werbung und 40 Vorträge ohne neue Geschichte (P143, P162)
def leben(b,e,lohn,kosten,einnahmen,gespart=0,sparsam=None):
    """Alles im Jahr. Gibt zurück, nach welchem Jahr er kündigt und nach welchem er wieder arbeitet."""
    soll=lohn if b=='hobby' else (sparsam or kosten) if b=='lebensinhalt' else kosten
    n=0;raus=None;k=gespart;wandel=[]
    for j,x in enumerate(einnahmen,1):
        c=(sparsam or kosten) if b=='lebensinhalt' else kosten
        k+=x-c+(lohn if raus is None else 0);n=n+1 if x>=soll else 0
        if raus is None and n>=jahre(b,e):raus=j;wandel.append(('kündigt nach Jahr',j))
        elif raus is not None and k+x/2<c*D['zurueck_in_den_job_wenn_geld_reicht_unter_monaten']/12:raus=None;n=0;wandel.append(('arbeitet wieder nach Jahr',j))
    return wandel or 'behält den Job'
if __name__=='__main__':
    einmal=[6200]+[0]*9;gut=[20000]*10
    ruhm=[max(315,630*.9**i) for i in range(10)]                       # Vorbild Simpson, Ruhm 630 (P191), sinkt 10 % im Jahr bis zur Hälfte (P86)
    drama=[12300+8200+820+name(ruhm[0])*.6]+[name(x) for x in ruhm[1:]]
    F=[('Lebensinhalt, Skigebiet und Zelt, ein Buchvertrag','lebensinhalt',(),6000,4080,einmal,0,1440),
       ('Sehr wichtig, Handwerker, ein Buchvertrag','sehr_wichtig',(),7200,4080,einmal,0,None),
       ('Hobby, Büro, ein Buchvertrag','hobby',(),7200,4080,einmal,0,None),
       ('Hobby, Büro, jedes Jahr 20.000 M','hobby',(),7200,4080,gut,0,None),
       ('Hobby, Büro, vorsichtig, jedes Jahr 20.000 M','hobby',('vorsichtig',),7200,4080,gut,0,None),
       ('Hobby, Arzt, jedes Jahr 20.000 M','hobby',(),24000,4080,gut,0,None),
       ('Sehr wichtig, Arzt, jedes Jahr 20.000 M','sehr_wichtig',(),24000,4080,gut,0,None),
       ('Sehr wichtig, zwei Kinder, Frau zuhause, jedes Jahr 10.000 M','sehr_wichtig',(),7200,11520,[10000]*10,0,None),
       ('Hobby, Büro, überlebt ein großes Drama','hobby',(),7200,4080,drama,0,None)]
    E={n:leben(*x) for n,*x in F}
    for n,x in E.items():print('%-62s'%n,x)
    print('Einnahmen nach dem Drama:',[round(x) for x in drama]);print('nötiger Ruhm für Lohn im Jahr:',{l:round(l/name(1000)*1000) for l in(7200,10800,14400,24000)})
    assert E['Hobby, Büro, ein Buchvertrag']=='behält den Job' and E['Hobby, Büro, jedes Jahr 20.000 M']==[('kündigt nach Jahr',2)]
