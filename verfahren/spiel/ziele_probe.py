"""Ziele und Lebenstraum (P216). Wie groß ist ein Ziel für jemanden, gezählt in Schritten über das, was er schon kann."""
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','ziele.json')));S=D['schritte'];T=D['traum'];Z=D['ziele']
def schritte(kann_stufe,war_hoch,stufe,hoehe,erstes_mal=0,niemand=False,unmoeglich=False):
    n=max(0,stufe-kann_stufe)*S['je_stufe']+max(0,int((hoehe-war_hoch)//1000))*S['je_1000_m']+erstes_mal*S['je_erstes_mal']
    return n+(S['gilt_als_unmoeglich'] if unmoeglich else S['noch_niemand'] if niemand else 0)
def groesse(n,kann_stufe,war_hoch,stufe,hoehe):
    if n==0:return 'Lockere Tour' if kann_stufe-stufe>=2 or war_hoch-hoehe>=1000 else 'Normale Tour'
    return 'Großes Projekt' if n<=2 else 'Lebenstraum'
def als_traum(n,ehrgeiz=0):
    return T['von']<=n<=(T['bis_ehrgeizig'] if ehrgeiz>0 else T['bis_ohne_ehrgeiz'] if ehrgeiz<0 else T['bis'])
def gewicht(ziel,mag,charakter):
    w=1.
    for m in ziel['mag']:w*=D['faktor']['mag'] if m in mag else 1
    for c in ziel['charakter']:w*=D['faktor']['charakter'] if c in charakter else 1
    return w
P=[('Nur Alpen, 6.000er in Nepal',(6,4810,5,6100,1),'Großes Projekt'),('Nur Alpen, 7.000er in Nepal',(6,4810,6,7100,1),'Lebenstraum'),
 ('Profi mit 8.000ern, derselbe 7.000er',(8,8126,6,7100,0),'Lockere Tour'),('Profi, noch ein 8.000er wie die anderen',(8,8126,7,8035,0),'Normale Tour'),
 ('Mit 16, Eiger-Nordwand',(5,3900,8,3967,0),'Lebenstraum'),('Nach dem Eiger, Nanga Parbat',(8,4800,8,8126,1),'Lebenstraum'),
 ('Nach dem Nanga Parbat, Everest ohne Sauerstoff',(9,8126,9,8849,0,False,True),'Lebenstraum'),('Guter Alpinist, Walkerpfeiler',(7,4810,8,4208,0),'Großes Projekt')]
if __name__=='__main__':
    for n,a,soll in P:
        s=schritte(*a);g=groesse(s,*a[:4]);print('%-50s %d Schritte, %s'%(n,s,g));assert g==soll
    s=schritte(5,3900,8,8126,1);print('Mit 16, Nanga Parbat',s,'zu weit:',not als_traum(s,1));assert not als_traum(s,1)
    assert len(Z)==173 and all(z['mag'] and z['charakter'] and z['geschafft'] for z in Z)
    for n,m,c in(('Ehrgeizig, wetteifernd, mag berühmte Ziele und große Höhe',['berühmte Ziele','große Höhe'],['ehrgeizig','wetteifernd']),('Ohne Ehrgeiz, gesellig, mag die Alpen',['Alpen'],['ohne Ehrgeiz','gesellig']),('Visionär, unabhängig, mag allein und Alpinstil',['allein','Alpinstil'],['visionär','unabhängig'])):
        l=sorted([z for z in Z if z['traum']=='Ja'],key=lambda z:-gewicht(z,m,c))[:5];print(n,'|',', '.join(z['ziel'] for z in l))
