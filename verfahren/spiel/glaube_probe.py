"""Probe zum Glauben an Machbares (P195)."""
SCHRITT_M=350
BERGE={'Dhaulagiri':8167,'Makalu':8485,'Lhotse':8516,'Kangchendzönga':8586,'K2':8611,'Everest':8848}
def denkbar_bis(hoechster_ohne):return hoechster_ohne+SCHRITT_M
VERTRAUEN_AB=60
def glaubt_daran(geblockt,leiter_visionaer,ist_leiter,vertrauen,leiter_ist_spieler=False):
    """Der Leiter muss visionär sein (der Spieler zählt immer so), die anderen müssen ihm vertrauen."""
    if not geblockt:return True
    return (leiter_visionaer or leiter_ist_spieler) and (ist_leiter or vertrauen>=VERTRAUEN_AB)
def geht_hin(koennen_reicht,risiko_wert,**glaube):
    return koennen_reicht and risiko_wert and glaubt_daran(**glaube)
if __name__=='__main__':
    for jahr,b in((1963,'Dhaulagiri'),(1975,'Makalu'),(1977,'Lhotse'),(1978,'Everest')):
        g=denkbar_bis(BERGE[b]);print(jahr,b,'denkbar bis',g,[n for n,h in BERGE.items() if h<=g])
    assert denkbar_bis(BERGE['Dhaulagiri'])<BERGE['K2'] and BERGE['K2']<=denkbar_bis(BERGE['Makalu'])<BERGE['Everest']<=denkbar_bis(BERGE['Lhotse'])
    g=lambda k=True,r=True,**x:geht_hin(k,r,**{**dict(geblockt=True,leiter_visionaer=True,ist_leiter=False,vertrauen=60),**x})
    assert g() and not g(vertrauen=59) and not g(leiter_visionaer=False)
    assert not g(k=False) and not g(r=False)
    assert g(leiter_visionaer=False,leiter_ist_spieler=True)
    assert g(geblockt=False,leiter_visionaer=False,vertrauen=0)
    print('Alle Fälle stimmen')
