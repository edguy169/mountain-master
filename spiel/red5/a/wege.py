"""Alle Karten: Abschnitte, die laut Route Weg oder höchstens 1 sind, deren Felder aber klettern verlangen.
python3 -I wege.py <Ordner der Karten> <massive-Ordner des Spiels>"""
import json,sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from mmf import felder
def karten():
    seen=set()
    for wurzel in sys.argv[1:]:
        for o in sorted(os.listdir(wurzel)):
            d=os.path.join(wurzel,o)
            if o not in seen and os.path.exists(d+'/routen.json') and os.path.exists(d+'/felder.json') and os.path.exists(d+'/felder.mmf'):
                seen.add(o);yield o,d
gesamt=routen=betroffen=0;liste=[]
for o,d in karten():
    f,n,S=felder(d);fels,eis=S['fels'],S['eis']
    R=json.load(open(d+'/routen.json'))
    if not isinstance(R,list):continue
    gesamt+=1
    for r in R:
        fk=r.get('felder') or []
        ab=r.get('abschnitte') or []
        if not ab or not fk:continue
        routen+=1
        weg=[];
        for a in ab:
            if a.get('baustein')=='Weg und Geröll' and (a.get('fels') or 0)<=1 and (a.get('eis') or 0)<=1:
                weg+=fk[a.get('felder_von',0):a.get('felder_bis',-1)+1]
        if not weg:continue
        hart=[x for x in weg if 0<=x<n and max(fels[x],eis[x])>=4]
        if hart:
            betroffen+=1
            ganz=all(a.get('baustein')=='Weg und Geröll' for a in ab)
            liste.append((max(max(fels[x],eis[x]) for x in hart),len(hart),len(weg),o,r['id'],ganz,r.get('grad_uiaa')))
print(f'{gesamt} Karten, {routen} Routen mit Abschnitten, {betroffen} Routen mit Weg-Abschnitten, deren Felder 4 und mehr verlangen')
print('davon mit Feld 6 und mehr:',sum(1 for x in liste if x[0]>=6),'| reine Wege-Routen:',sum(1 for x in liste if x[5]))
for x in sorted([x for x in liste if x[5]],reverse=True)[:25]:print('  max %d, %d von %d Feldern, %s %s, Grad laut Route %s'%(x[0],x[1],x[2],x[3],x[4],x[6]))
json.dump(liste,open('/home/claude/lauf/wege.json','w'))
