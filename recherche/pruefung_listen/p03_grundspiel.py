"""Pruefung 3: Grundspiel (P329, 47 Karten) und Flaechen. Nur lesen."""
from laden import *
W1=parse('WELLE1')[1]; GS=parse('GRUNDSPIEL')[1]
w1=[s for s,v in stuecke.items() if v['welle']==1]
print('Welle 1 in karten.json',len(w1),sorted(w1,key=lambda x:[float(y) for y in x.split('.')]))
print('Welle1-Stuecke nicht in LISTE_WELLE1 (ausser 3.2, 5.1):',[s for s in w1 if s not in W1])
print('in LISTE_WELLE1 aber nicht Welle 1:',[s for s in W1 if stuecke[s]['welle']!=1])
alle47=set(W1)|set(GS)|{'3.2','5.1'}
print('Karten gesamt',len(alle47))
km=lambda ss: sum((stuecke[s]['km2'] or 0) for s in ss)
print('km2 Welle1 (20)',km(set(W1)|{'3.2','5.1'}),'soll 15438')
print('km2 Achtt.',km(['108.1','127.1','137.1']),'soll 2236')
haus=['14.1','15.1','16.1','39.1','18.1','20.1','21.1','23.1','26.1','32.1','30.1','27.1','28.1','29.1','77.1','183.1','5.2','33.1','34.1','166.1','187.1']
print('km2 None:',[s for s in haus if stuecke[s]['km2'] is None]);print('Hausberge',len(haus),km(haus),'soll 5969')
print('Glockner/Ortler/Bernina',km(['18.2','24.1','25.1']),'soll 2854')
print('GS-Liste ohne die genannten:',set(GS)-set(haus)-{'108.1','127.1','137.1','18.2','24.1','25.1'})
print('Welle in karten fuer GS-Stuecke',{s:stuecke[s]['welle'] for s in GS})
