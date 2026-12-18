"""Probe zum eigenen Projekt in einer fremden Expedition (P196)."""
AB={'normal':60,'kontrollierend':75,'gelassen':50}
def letztes_wort(auftrag,grosser_leiter):return 'Leiter' if auftrag or grosser_leiter else 'Stimmen'
def leiter_sagt_ja(vertrauen,chance_verlust,fehlt_geld=0,bringt_geld=0,art='normal',sonst_abgesagt=False):
    """chance_verlust in Prozentpunkten für das Ziel des Leiters."""
    deckt=fehlt_geld>0 and bringt_geld>=fehlt_geld
    if vertrauen<40:return False
    if vertrauen<AB[art] and not deckt:return False
    if chance_verlust>5:return deckt and sonst_abgesagt
    return True
if __name__=='__main__':
    J=leiter_sagt_ja
    assert not J(39,0,5000,9000) and not J(55,0) and J(55,0,5000,5000) and not J(55,0,5000,4000)
    assert J(60,5) and not J(60,6) and not J(60,6,5000,5000) and J(60,6,5000,5000,sonst_abgesagt=True)
    assert J(50,0,art='gelassen') and not J(70,0,art='kontrollierend') and J(75,0,art='kontrollierend')
    assert letztes_wort(False,False)=='Stimmen' and letztes_wort(True,False)==letztes_wort(False,True)=='Leiter'
    print('Alle Fälle stimmen')
