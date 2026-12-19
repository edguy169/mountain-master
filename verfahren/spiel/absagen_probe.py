"""Probe zu P247: Es fehlt etwas, fährt der Leiter trotzdem oder sagt er ab?"""
import json, os
A=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','absagen.json')))
def faehrt_trotzdem(weg,monatslohn,wie=(),staat=False):
    "weg: eigenes Geld, das verloren wäre. Nur gefragt, wenn kein Ersatz, kein kleinerer Plan hilft"
    if staat:return 'Staat entscheidet'
    m=weg/monatslohn;s=0 if m<A['stufen']['1'] else 1 if m<=A['stufen']['2'] else 2
    return s>0 and s+sum(A['punkte'].get(w,0) for w in wie)>=A['faehrt_trotzdem_ab']
if __name__=='__main__':
    F=[('Hilfsarbeiter, 100 M',100,580,('stur',),0),('Hilfsarbeiter, 3.400 M',3400,580,(),0),('Hilfsarbeiter, 3.400 M, stur',3400,580,('stur',),1),('Hilfsarbeiter, 3.400 M, Lebenstraum, vorsichtig',3400,580,('lebenstraum','vorsichtig'),0),('Hilfsarbeiter, Everest geteilt, 10.600 M',10600,580,(),1),('Dasselbe, vorsichtig',10600,580,('vorsichtig',),0),('Reicher, 10.600 M, stur',10600,20000,('stur',),0),('Reicher zahlt 100.000 M allein',100000,20000,('lebenstraum',),1)]
    for n,w,l,c,soll in F:
        r=faehrt_trotzdem(w,l,c);print('%-52s %5.1f Monatslöhne  %s'%(n,w/l,'fährt trotzdem' if r else 'sagt ab'));assert r==bool(soll)
    print('Sowjetischer Leiter 1975:',faehrt_trotzdem(0,900,staat=True))
