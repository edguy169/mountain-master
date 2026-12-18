"""Probe zum Glauben an Machbares (P195)."""
SCHRITT_M=350
BERGE={'Dhaulagiri':8167,'Makalu':8485,'Lhotse':8516,'Kangchendzönga':8586,'K2':8611,'Everest':8848}
def denkbar_bis(hoechster_ohne):return hoechster_ohne+SCHRITT_M
def geht_hin(koennen_reicht,risiko_wert,geblockt,visionaer,ist_spieler=False):
    """Drei Hürden: Können, Risiko, Glaube. Der Spieler hat keinen Block."""
    return ist_spieler or (koennen_reicht and risiko_wert and (not geblockt or visionaer))
if __name__=='__main__':
    for jahr,b in((1963,'Dhaulagiri'),(1975,'Makalu'),(1977,'Lhotse'),(1978,'Everest')):
        g=denkbar_bis(BERGE[b]);print(jahr,b,'denkbar bis',g,[n for n,h in BERGE.items() if h<=g])
    assert denkbar_bis(BERGE['Dhaulagiri'])<BERGE['K2'] and BERGE['K2']<=denkbar_bis(BERGE['Makalu'])<BERGE['Everest']<=denkbar_bis(BERGE['Lhotse'])
    assert not geht_hin(True,True,True,False) and geht_hin(True,True,True,True) and geht_hin(True,True,False,False)
