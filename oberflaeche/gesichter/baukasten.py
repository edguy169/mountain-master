"""Bausteine für die Seite New climber. Macht alle Kombinationen aus 4 Gesichtern, 4 Frisuren und 5 Bärten für die Vorschau"""
from wuerfel import *
import os,time
from druck import blatt
from PIL import Image
GES=[30,31,7,32]
FRI=[('Side parting',dict(haar=.40,seiten=.22,scheitel=.34,nachvorn=-.2,wirr=.06)),('Crew cut',dict(haar=.09,seiten=.8,scheitel=.1,nachvorn=-.3,wirr=.05)),('Tousled',dict(haar=.46,seiten=.42,scheitel=-.2,nachvorn=-.7,wirr=.13)),('Long',dict(haar=.70,seiten=.80,scheitel=.28,nachvorn=-.2,wirr=.06))]
BA=[('Clean shaven',{}),('Stubble',dict(bart=.028,bartdichte=15000)),('Thin moustache',dict(bartart='schmal',bart=.030,bartdichte=2600)),('Thick moustache',dict(bartart='fett',bart=.10,bartdichte=9000)),('Full beard',dict(bart=.14))]
def p_(g,f,b):
    a=aussehen(GES[g],1943,1963,'BAYERN');a.update(bart=None,kopf='nichts',brille=False,miene='ruhig',rot=False,haarton=.035,kahl=0,alter=20,dreh=17,kipp=0,kragen='roll');p=bau(a);p.update(FRI[f][1]);p.update(BA[b][1]);p.update(licht=dict(himmel=.24,sonne=7,von=(-36,38)),jacke=(.14,.14,.14),pulli=(.10,.10,.10),dichte=30000,iris=.06)
    return p
if __name__=='__main__':
    os.makedirs('bk',exist_ok=True);n=int(sys.argv[1]) if len(sys.argv)>1 else 999
    for g in range(4):
        for f in range(4):
            for b in range(5):
                z=f'bk/{g}{f}{b}'
                if os.path.exists(z+'.jpg') or n<=0:continue
                n-=1;person(p_(g,f,b),f'/home/claude/kopf/{z}.png',gr=440,samples=12);blatt(z+'.png','blau',seed=7).crop((40,0,1024,984)).resize((900,900),Image.LANCZOS).save(z+'.jpg',quality=80)
    print('##fertig')
