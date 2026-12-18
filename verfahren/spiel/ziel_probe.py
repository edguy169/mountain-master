import random
from entscheiden import Person
from krise import *
from leiten import *
F=[('Everest, Hauptsache hinauf','traum','normal'),('Eiger-Nordwand, der Gipfel ist nebensächlich','normal','gross'),('Neue Route auf einen bekannten 8.000er, beides wichtig','gross','gross'),('Normaler Viertausender, lieber der schöne Grat','normal','normal'),('Training','training','training'),('Großer Gipfel, Route egal','gross','training'),('Großer Gipfel auf schöner Route','gross','normal')]
W=lambda:[Ausweg('reparieren',22,35,4),Ausweg('andere Route',12,38,4,andere_route=True),Ausweg('weniger Lager',13,42,4)]
for n,g,r in F:
    print('%-56s'%n,'Route wechseln:',route_wechseln(g,r),'|',', '.join(aenderungen(g,r)))
    for t in(40,21,16.5):
        x,nein=leiter_waehlt(Person('L',fuehrung=10),Stand(t,9,9),W(),g,0,route=r);print('      noch',t,'Tage:',x.name if x else 'Schluss, später wiederkommen')
a=Person('a',('ehrgeizig',));print('Erstbesteigung weg:',erste_verloren(a,'traum','normal','gipfel',True),'Erstbegehung der Route weg:',erste_verloren(a,'normal','gross','route',True))
for n,k in(('Everest 1963, Rest 1.500 kg',dict(gehtage=22,rest_kg=1500)),('5 Tage zu früh fertig',dict(gehtage=22,rest_kg=1500,tage_bis_bestellt=5)),('30 Tage zu früh, ohne Funk',dict(gehtage=22,rest_kg=1500,tage_bis_bestellt=30)),('ein Verletzter muss getragen werden',dict(gehtage=22,rest_kg=1500,verletzt_getragen=1)),('zu viert, 60 kg, Nanga Parbat',dict(gehtage=2,rest_kg=60))):print('%-38s Träger %d, warten und packen %d Tage, gehen %d Tage'%((n,)+rueckmarsch(**k)))
print('\nK2 geht nicht mehr, 24 Tage übrig, gut angepasst, Geld 3.000')
S=Stand(24,6,6,0,3000)
M=lambda bp='gross',ge=True:[('K2 über eine andere Route','normal',20,44,True,0),('Broad Peak',bp,12,40,ge,1000),('kleiner Gipfel beim Basislager','training',4,22,True,0)]
for n,a in (('will schon lange auf den Broad Peak',dict(m=M())),('Broad Peak ist ihm nur normal wichtig',dict(m=M('normal'))),('keine Genehmigung für den Broad Peak',dict(m=M('gross',False))),('völlig fertig',dict(m=M(),v=30)),('vorsichtig, ohne Genehmigung',dict(m=M('gross',False),e=('vorsichtig',))),('abenteuerlustig und waghalsig, ohne Genehmigung',dict(m=M('gross',False),e=('waghalsig',)))):
    print('  %-50s'%n,was_jetzt(Person('p',a.get('e',())),S,a['m'],a.get('v',70)))
