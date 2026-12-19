"""Probe zu P273: Wer würde Mentor, wer legt ein Wort ein, und wer bezahlt für seinen Schützling?"""
import json,os,random
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','mentor.json')))
def will(e,talent='normal',halbrente=False):
    return not any(x in e for x in D['nie']) and 2*sum(x in e for x in D['plus_2'])+sum(x in e for x in D['plus'])-sum(x in e for x in D['minus'])+D['talent_des_schuelers'].get(talent,0)+D['halbrente']*halbrente>=D['braucht_punkte']
def passt(besser,aelter,sympathie,schueler,halbrente=False):
    m=D['muss_passen'];return besser>=m['punkte_besser_im_schwerpunkt_des_schuelers'] and aelter>=m['jahre_aelter'] and sympathie>=m['sympathie_ab'] and schueler<m['schueler_hoechstens']['halbrente' if halbrente else 'aktiv']
def leiter_sagt_ja(vertrauen,platz,kann_aufgabe,kontrollierend=False):
    f=D['fuersprache'];return platz and kann_aufgabe and vertrauen>=(f['kontrollierend_ab'] if kontrollierend else f['leiter_vertraut_ihm_ab'])
def zahlt(e,fehlt,erspartes,eigener_traum=0):
    b=D['bezahlt_fuer_ihn'];return any(x in e for x in b['wer']) and fehlt<=b['hoechstens_anteil_erspartes']*erspartes and erspartes-fehlt>=eigener_traum
if __name__=='__main__':
    r=random.Random(4);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(8000)];n=len(L)
    for h in(False,True):
        for t in('normal','elite','aussergewoehnlich'):
            W=[e for e in L if will(e,t,h)];print('Halbrente' if h else 'Aktiv','| Schüler',t,'| würden es machen %d %%'%(100*len(W)/n),'| davon würden zahlen, wenn sie es haben %d %%'%(100*sum(zahlt(e,1,10) for e in W)/len(W)))
    S=3700                                                     # Selbstkosten Everest (P149)
    print('Everest, es fehlen 3.700 M:',{k:zahlt({'aufopfernd'},S,v) for k,v in(('Handwerker mit 3.000 M',3000),('Lehrer mit 4.800 M',4800),('Arzt mit 9.000 M',9000))})
    assert zahlt({'aufopfernd'},S,9000) and not zahlt({'aufopfernd'},S,9000,8000) and not zahlt({'stolz'},S,9000) and not leiter_sagt_ja(59,True,True)
