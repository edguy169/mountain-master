"""P309: Wer darf am Berg zusammen oder allein los, und wie teilt man Seilschaften ein?"""
import json,os
N=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','leiten.json'),encoding='utf8'))['nicht_allein']
def darf_los(leute,spalten=False,weg_suchen=False,bekannt=True,fixseile=False,tag=True,gute_sicht=True,gesund=True,spieler_selbst=False,stil_allein=False):
    """Antwort und Grund"""
    if leute>=2 or stil_allein:return True,''
    if weg_suchen:g='niemand sucht allein den Weg'
    elif not gesund:g='krank oder verletzt'
    elif not(tag and gute_sicht):g='Nacht oder schlechte Sicht'
    elif not fixseile and(spalten or not bekannt):g='Spalten' if spalten else 'Weg unbekannt'
    else:return True,''
    return spieler_selbst,g
def seilschaften(gesunde,team):
    """Größen der Seilschaften. Zu zweit, ab sechs Leuten im Team lieber zu dritt. Niemand bleibt übrig, außer es gibt nur einen"""
    if gesunde<2:return [gesunde] if gesunde else []
    if team>=N['lieber_zu_dritt_ab_team']:
        k=gesunde//3;r=gesunde%3;return [3]*k if r==0 else ([3]*(k-1)+[2,2] if r==1 and k else [3]*k+[2])
    k=gesunde//2;return [2]*k if gesunde%2==0 else [2]*(k-1)+[3]
if __name__=='__main__':
    for t in(2,3,4,5,6,8,12):print(t,'Leute, alle gesund',seilschaften(t,t),'| einer krank',seilschaften(t-1,t))
    assert all(sum(seilschaften(n,t))==n and(n<2 or min(seilschaften(n,t))>=2) for t in range(2,21) for n in range(0,t+1))
    assert darf_los(1,spalten=True)==(False,'Spalten') and darf_los(1,fixseile=True)[0] and not darf_los(1,weg_suchen=True,fixseile=True)[0] and darf_los(1,spalten=True,spieler_selbst=True)==(True,'Spalten') and darf_los(2,spalten=True)[0]
    print('ok')
