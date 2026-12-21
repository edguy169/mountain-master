"""Pruefung 2: Abenteuer (P331). Nur lesen."""
from laden import *
import glob
adv=[(m['nr'],z) for m in massiv if m['art']=='Durchquerung' for z in m['ziele']]
print('Abenteuer-Ziele in massivliste:',len(adv),'; gestrichen:',[z['name'] for _,z in adv if 'gestrichen' in z])
akt=[(n,z) for n,z in adv if 'gestrichen' not in z]
print('ohne gestrichene:',len(akt),'; Soll nach P331: 21; also zu viel:',len(akt)-21)
print('mit doppelt_von markiert:',[z['name'] for _,z in akt if 'doppelt_von' in z])
print('in karten.json (Stuecke):',sum(1 for s in stuecke.values() for zi in s['ziele'] if zi.startswith('ADV_')))
inlist=set()
for n in LISTEN: inlist|={zid(i['pfad']) for i in parse(n)[0]}
print('in einer der drei Listen:',[z['name'] for _,z in adv if z['id'] in inlist])
print('Dateien/Listen fuer Block L:',glob.glob(os.path.join(R,'recherche','*LISTE*')), [os.path.basename(p) for p in glob.glob(os.path.join(R,'recherche','massiv_25*'))+glob.glob(os.path.join(R,'recherche','massiv_26*'))])
for nr,z in akt:
    print(nr,z['name'],'| Eintraege',len(routen.get(z['id'],[])),'|',[r['name'] for r in routen.get(z['id'],[])][:3], '| nur:' + z['nur'] if 'nur' in z else '')
