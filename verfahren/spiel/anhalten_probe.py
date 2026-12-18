# Probe: Wie oft hält das Spiel an, wenn es nur bei Ereignissen und echten Entscheidungen hält?
import random,statistics as S
from etappen_probe import HAND,teile,stellen
P1={3:1,2:.995,1:.97,0:.85,-1:.5,-2:.15,-3:.03}
BEINAHE={0:.0005,1:.005,2:.10,3:.45}    # Stein, Eis oder Schnee kommt merklich nah, je Stunde (geschätzt, rund 10 bis 20 mal Trefferchance)
TEMPO={'gut':.55}
def tour(st,k,rng,risiko=5):
    erk={3:.5,5:.67,8:.89}.get(risiko,.67)
    h=0.;halt={'passiert':0,'wahl':0,'ort':0};gef=False;wetter=False;energie=100;gemeldet=False;klettern=False
    letzte=-9;vor=99
    for s in st:
        summe=k-s['w'] if s['w']>=3 else 3
        # 1. echte Wahl vor der Stelle
        w=False
        if s['w']>=3 and not klettern: w=True              # Seil raus oder nicht
        klettern=s['w']>=3
        if s['w']>=3 and summe<=0 and summe<vor: w=True    # schwer für ihn, gleich schwere Stellen danach fragen nicht noch einmal
        vor=summe if summe<=0 else 99
        if s['g']>=2 and not gef and rng.random()<erk and rng.random()<.6: w=True   # Gefahr erkannt und es gibt eine andere Möglichkeit (60 %)
        gef=s['g']>=2
        dauer=s['min']/60*(.55 if summe>=3 else .75 if summe>=1 else 1.1)
        if w: halt['wahl']+=1;letzte=h
        # 2. es passiert etwas
        p=0
        if rng.random()<1-(1-BEINAHE[s['g']])**dauer: p+=1
        if s['w']>=3 and rng.random()>P1[max(-3,min(3,summe))]: p+=1
        if not wetter and rng.random()<1-(1-.04)**dauer: wetter=True;p+=1
        if rng.random()<1-(1-.02)**dauer: p+=1             # Ausrüstung, Partner, Weg verloren
        energie-=dauer*(6 if s['w']>=3 else 5)
        if energie<30 and not gemeldet: gemeldet=True;p+=1
        halt['passiert']+=p; h+=dauer
        if s['p']: halt['ort']+=1; energie=min(100,energie+(45 if 'ager' in s['p'] or 'iwak' in s['p'] or 'sattel' in s['p'] else 10)); gemeldet=False
    return halt,h
if __name__=='__main__':
    rng=random.Random(1)
    print('%-28s %-4s %6s | %8s %6s %5s | %6s  %s'%('Route','Kann','Stunden','passiert','Wahl','Orte','zusammen','Bereich'))
    for n,f in HAND.items():
        st=stellen(teile(f))
        for k in {'Matterhorn, Hörnligrat':(3,5,8),'Eiger, Heckmair-Route':(5,6,8),'Everest, Südsattel':(3,5,8)}[n]:
            R=[tour(st,k,rng) for _ in range(3000)]
            z=sorted(sum(x[0].values()) for x in R)
            print('%-28s %-4d %6.1f | %8.1f %6.1f %5.1f | %6.1f  %d bis %d von %d Stellen'%(n,k,S.mean(x[1] for x in R),*[S.mean(x[0][a] for x in R) for a in('passiert','wahl','ort')],S.mean(z),z[150],z[2850],len(st)))
