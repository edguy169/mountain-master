"""P308: Was man über einen Toten weiß, und wann ein Verschollener wieder auftaucht."""
import json,os,random
V=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','verschollen.json'),encoding='utf8'))
def bekannt(gesehen,gefunden):
    """gesehen: jemand war dabei oder hat es gesehen. gefunden: bei der Suche geborgen oder erkannt"""
    return 'Ursache bekannt' if gesehen or gefunden else 'verschollen'
def taucht_auf(r,jahr,verdeckt):
    """Jahr, in dem der Gletscher ihn freigibt. Wer offen liegt, wird nur gefunden, wenn jemand das Feld betritt"""
    a,b=V['spaeter_gefunden']['unter_lawine_oder_in_spalte']['gibt_der_gletscher_frei_nach_jahren'];return jahr+r.randint(a,b) if verdeckt else None
def feld_betreten(r,neuschnee=False,nacht=False,nebel=False):return not(neuschnee or nacht or nebel) and r.random()<V['spaeter_gefunden']['liegt_frei']['wer_das_feld_betritt_findet_ihn']
if __name__=='__main__':
    r=random.Random(3);assert bekannt(False,False)=='verschollen' and bekannt(True,False)=='Ursache bekannt' and not feld_betreten(r,nacht=True)
    J=[taucht_auf(r,j,True) for j in range(1963,2021) for _ in range(100)];print('Von den 1963 bis 2020 unter Schnee Verschollenen tauchen bis 2020 wieder auf: %d %%'%round(100*sum(j<=2020 for j in J)/len(J)))
    print('Echte Fälle liegen dazwischen:',{n:b-a for n,a,b in(('Weisshorn 1888',1888,1956),('Everest 1924',1924,1999),('Aletsch 1926',1926,2012))});print('ok')
