"""Probe zum Ruhm in der Öffentlichkeit (P191). Ruhm = (Berg mal Rekorde plus ein Zehntel der Preise) mal Anteil mal Vermarktung."""
from ansehen_probe import ANTEIL
ANKOMMEN={'schlecht':.35,'normal':.5,'sehr gut':.75,'bestseller':1.5}
def vermarktung(interviews=0,vortraege=0,buch=None,film=None):
    return .1+.2*interviews+.3*vortraege+(ANKOMMEN[buch] if buch else 0)+(ANKOMMEN[film] if film else 0)
def ruhm(punkte,rolle,**v):return punkte*ANTEIL[rolle]*vermarktung(**v)
alles=dict(interviews=1,vortraege=1,buch='normal',film='normal');buch=dict(interviews=1,vortraege=1,buch='normal')
P={'Messner 1978':(200+2500,'chef_gipfelteam',alles,3456),'Habeler 1978':(2700,'teilnehmer_oben',buch,1188),'Herzog 1950':(2500,'chef_von_beidem',alles,4000),
 'Lachenal 1950':(2500,'teilnehmer_oben',dict(interviews=1),300),'Herrligkoffer 1953':(1500,'leiter_unten',alles,600),
 'Whittaker 1963':(100*5,'chef_gipfelteam',buch,440),'Tabei 1975':(100*5,'chef_gipfelteam',buch,440),
 'Simpson 1985':(300,'chef_von_beidem',dict(interviews=1,vortraege=1,buch='bestseller'),630)}
if __name__=='__main__':
    for n,(p,r,v,soll) in P.items():
        x=ruhm(p,r,**v);print('%-20s %5.0f'%(n,x));assert abs(x-soll)<1,n
