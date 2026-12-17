"""Trägt je Route rang_bis_1962 und frei_bis_1962 nach (Konzept P126, recherche/FORMAT_RECHERCHE.md).
Nur aus dem, was schon in der Datei steht (Jahr der Erstbegehung, Jahr der ersten freien Begehung im Grad), ohne neue Suche.
Routen, die erst nach 1962 begangen wurden, bekommen null. Der Rang der vier älteren Routen stammt aus allgemein bekanntem Wissen
über diese Begehungen und nicht aus einer gelesenen Quelle, das steht bei der Route unter offen."""
import json,os
P=os.path.join(os.path.dirname(os.path.abspath(__file__)),'OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN.json')
# Rang: 3 selbstständig (eigene Fixseile, keine Hochträger), 4 Alpinstil (in einem Zug ohne Fixseile)
WISSEN={'ROUTE_EL_CAPITAN_THE_NOSE':(4,False,'Erstbegehung 1958 mit eigenen Fixseilen über viele Wochen, die zweite Begehung 1960 ging in einem Zug ohne Fixseile.'),
        'ROUTE_EL_CAPITAN_SALATH_WALL':(4,False,'Erstbegehung 1961 mit eigenen Fixseilen im unteren Teil, die zweite Begehung 1962 ging in einem Zug.'),
        'ROUTE_EL_CAPITAN_DIHEDRAL_WALL':(3,False,'Erstbegehung 1962 mit eigenen Fixseilen über viele Wochen, bis Ende 1962 keine weitere Begehung bekannt.'),
        'ROUTE_EL_CAPITAN_EAST_BUTTRESS':(None,None,'Wie die Erstbegehung 1953 ablief und ob die Route bis 1962 frei geklettert wurde, steht in keiner gelesenen Quelle.')}
D=json.load(open(P,encoding='utf8'))
for r in D['routen']:
    rang,frei,grund=(None,None,None)
    if r.get('jahr') and r['jahr']<=1962:rang,frei,grund=WISSEN.get(r['id'],(None,None,'Ablauf der Begehungen bis 1962 nicht recherchiert.'))
    neu={}
    for k,v in r.items():
        if k in('rang_bis_1962','frei_bis_1962'):continue
        neu[k]=v
        if k=='erstbegeher':neu['rang_bis_1962']=rang;neu['frei_bis_1962']=frei
    if grund:
        z='Rang und frei bis 1962: '+grund+' Aus allgemein bekanntem Wissen eingetragen, nicht aus einer gelesenen Quelle.'
        if 'Rang und frei bis 1962' not in neu.get('offen',''):neu['offen']=(neu.get('offen','')+' '+z).strip()
    r.clear();r.update(neu)
json.dump(D,open(P,'w',encoding='utf8'),ensure_ascii=False,indent=1)
print({r['name']:(r['rang_bis_1962'],r['frei_bis_1962']) for r in D['routen'] if r['rang_bis_1962'] is not None or r['frei_bis_1962'] is not None})
