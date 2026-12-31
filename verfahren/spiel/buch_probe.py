"""Probe zu P254: Wie lange schreibt man an einem Buch, und wie viele Lesungen verlangt der Verlag?"""
import json, os
B=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','geld_auftreiben.json')))['buch']
def monate(freie_tage,abende=0,abend=1/3):return B['schreibtage']/(freie_tage+abende*abend)/4.33
def lesungen(vorschuss):return next((n for g,n in B['lesungen']['nach_vorschuss_bis'] if vorschuss<=g),B['lesungen']['darueber'])
def honorar(ruhm,wert):return wert/60 if ruhm>=B['lesungen']['bezahlt_ab_ruhm'] else 0
if __name__=='__main__':
    for n,a in(('Profi, 5 Tage in der Woche',(5,)),('Hilfsarbeiter, 5 Abende und ein Tag am Wochenende',(1,5)),('Hilfsarbeiter, nur 5 Abende',(0,5)),('Arzt, 5 Abende und ein Tag am Wochenende',(1,5,1/8)),('Lehrer, 5 Abende und ein Tag',(1,5,1/2))):print('%-52s %.1f Monate'%(n,monate(*a)))
    print('Seiten am Tag %.1f'%(B['seiten']/B['schreibtage']))
    for n,r,w in(('Unbekannt, Ruhm 50, große Erstbesteigung',50,8500),('Im ganzen Land bekannt',440,12400),('Weltstar',3000,84000)):print('%-42s Vorschuss %5d M, %d Lesungen, je %d M'%(n,w/2,lesungen(w/2),honorar(r,w)))
    assert 3.5<monate(5)<4 and monate(0,5)<36
