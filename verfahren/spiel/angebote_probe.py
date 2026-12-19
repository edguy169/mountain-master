"""Probe zu P253: Wer unterschreibt bei einer Firma?"""
import json, os
A=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','geld_auftreiben.json')))['angebote']
def unterschreibt(wer,eigenschaften,braucht_geld=False):
    if wer in A['helfen_nur']:return True
    n=sum(e.lower() in A['mag_das_nicht'] for e in eigenschaften);return n==0 or (n==1 and braucht_geld)
if __name__=='__main__':
    import random, io, contextlib
    with contextlib.redirect_stdout(io.StringIO()):
        from eigenschaften_probe import kletterer
    r=random.Random(1);Z=[0,0,0];N=20000
    for _ in range(N):
        e={str(x).lower() for x in kletterer(r,'Westeuropa')[1]};Z[min(2,sum(a in e for a in A['mag_das_nicht']))]+=1
    print('Westeuropa: immer %.0f %%, nur wenn er es braucht %.0f %%, nie %.1f %%'%tuple(100*z/N for z in Z))
    zelt=('unabhängig','verschlossen','ohne ehrgeiz')
    assert not unterschreibt('firma',zelt,True) and unterschreibt('förderer',zelt) and unterschreibt('stiftung',zelt)
