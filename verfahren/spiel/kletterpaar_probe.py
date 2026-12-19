"""Probe zu P196: Wie entstehen Kletterpaare? Jeder hat seinen Lebenslauf, beim Alter 'zusammen' wird einmal geschaut, ob ein enger Freund passt."""
import random
from familie_probe import D,plan,stand
K=D['kletterpaar']
def passt(a,b,jahr):
    return b['plan'] is not a['plan'] and all(stand(x['plan'],jahr-x['geb'])[0] in('allein',) or x is a for x in(a,b)) and a['frau']!=b['frau'] and abs(a['geb']-b['geb'])<=10
def verbinden(a,b,jahr):
    "a ist der, bei dem es so weit war. Danach haben beide denselben Lebenslauf, nur im eigenen Alter"
    frau=a if a['frau'] else b;v=a['plan'];k=[x+frau['geb'] for x in frau['plan']['kinder'] if x+frau['geb']>jahr] if frau is a or frau['plan']['kinder'] else []
    trennt=v['getrennt']+a['geb'] if v['getrennt'] else None
    for x in(a,b):
        f=lambda alter:None if alter is None else alter+a['geb']-x['geb']
        x['plan']=dict(zusammen=jahr-x['geb'],heirat=f(v['heirat']),getrennt=f(v['getrennt']),kinder=[j-x['geb'] for j in k if not trennt or j<trennt]);x['paar']=id(v)
def lauf(n=620,frauen=.05,freunde=6,r=None):
    L=[dict(geb=1963-r.randint(18,45),frau=r.random()<frauen) for _ in range(n)]
    for x in L:x['plan']=plan(x['geb'],x['frau'],r)
    for x in L:x['freunde']=r.sample(L,freunde)
    paare=0
    for jahr in range(1963,1983):
        for x in L:
            z=x['plan']['zusammen']
            if z is None or 'paar' in x or int(z+x['geb'])!=jahr:continue
            M=[y for y in x['freunde'] if 'paar' not in y and passt(x,y,jahr)]
            if M and r.random()<K['chance']:verbinden(x,M[0],jahr);paare+=1
    for x in L:
        if 'paar' in x:y=next(y for y in L if y is not x and y.get('paar')==x['paar']);assert [k+x['geb'] for k in x['plan']['kinder']]==[k+y['geb'] for k in y['plan']['kinder']] and (x['plan']['heirat'] is None)==(y['plan']['heirat'] is None)
    return paare
if __name__=='__main__':
    r=random.Random(1)
    for f in(.05,.15,.3):print('Frauenanteil %d %%: Kletterpaare in 20 Jahren unter 620 Leuten im Schnitt %.1f'%(100*f,sum(lauf(frauen=f,r=r) for _ in range(40))/40))
