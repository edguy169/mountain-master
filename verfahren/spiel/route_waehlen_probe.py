"""Route aussuchen, Ideen und Kredit (P219, P220)."""
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','route_aussuchen.json')));G=D['gefallen'];K=D['kredit']
def art(mag,charakter):
    if 'neue Routen' not in mag:return 'andere'
    return 'sucher' if {'abenteuerlustig','visionär'}&set(charakter) else 'mag_neue_routen'
def art_spieler(charakter,neue_routen_in_chronik):return art(['neue Routen'] if neue_routen_in_chronik else [],charakter)
def gefaellt(r,mag,charakter=()):
    """r: merkmale, idee, neu, erstes, freund, schliesst_luecke (Anteil 0 bis 1). Nur Routen, die gehen, kommen hier an"""
    w=r.get('luecke',1.)
    for m in r['merkmale']:
        if m in mag:w*=G['vorliebe']
    for c in r.get('reizt',[]):
        if c in charakter:w*=G['eigenschaft']
    if r.get('erstes'):w*=G['erstes']
    if r.get('freund'):w*=G['freund']
    if r.get('idee') and r.get('neu') and 'neue Routen' in mag:w*=G['eigene_idee_und_mag_neues']
    return w
def waehle(routen,mag,charakter=()):return max(routen,key=lambda r:gefaellt(r,mag,charakter))
def kredit(bank,ziel,charakter=()):
    a={'grosses projekt':K['anteil_grosses_projekt'],'lebenstraum':K['anteil_lebenstraum']}.get(ziel,0)
    for c in('waghalsig','vorsichtig'):
        if c in charakter:a*=K[c]
    return bank*min(a,K['hoechstens'])
def bezahlen(fehlt,bank,ziel,charakter=(),ein_jahr_reicht=False,verfaellt=False):
    """fehlt: was nach Erspartem und Geldgebern noch fehlt"""
    if fehlt<=0:return 'fahren'
    reicht=kredit(bank,ziel,charakter)>=fehlt
    if not reicht:return 'sparen'
    if ein_jahr_reicht and 'ungeduldig' not in charakter and('geduldig' in charakter or not verfaellt):return 'sparen'
    return 'kredit'
if __name__=='__main__':
    R=[dict(name='Freier Pfeiler, vor zwei Jahren gesehen',merkmale=['neue Routen','Fels'],idee=1,neu=1,erstes=1),dict(name='Bekannteste Eiswand',merkmale=['Eis','berühmte Ziele']),dict(name='Normalweg mit Freunden',merkmale=['Belagerung'],freund=1)]
    for n,m,soll in(('Mag neue Routen',['neue Routen'],0),('Mag Eis und berühmte Ziele',['Eis','berühmte Ziele'],1),('Gesellig, mag Belagerung',['Belagerung'],2)):
        x=waehle(R,m);print('%-30s %s'%(n,x['name']));assert x is R[soll]
    assert art(['neue Routen'],['visionär'])=='sucher' and art(['neue Routen'],['stur'])=='mag_neue_routen' and art([],['abenteuerlustig'])=='andere'
    assert art_spieler(['visionär'],1)=='sucher' and art_spieler(['stur'],1)=='mag_neue_routen' and art_spieler(['visionär'],0)=='andere'
    for c in((),('vorsichtig',),('waghalsig',)):print('Kredit, Bank gibt 7.100 M',c or 'normal',[round(kredit(7100,z,c),-2) for z in('normale tour','grosses projekt','lebenstraum')])
    assert round(kredit(7100,'lebenstraum'))==4970 and kredit(7100,'normale tour')==0
    f=lambda *c,**k:bezahlen(3400,7100,'grosses projekt',c,**k)
    print('Hindukusch 3.400 M fehlen',dict(normal=f(),vorsichtig=f('vorsichtig'),geduldig=f('geduldig',ein_jahr_reicht=True,verfaellt=True),ungeduldig=f('ungeduldig',ein_jahr_reicht=True)))
    assert [f(),f('vorsichtig'),f('geduldig',ein_jahr_reicht=True,verfaellt=True),f('ungeduldig',ein_jahr_reicht=True),f(ein_jahr_reicht=True),f(ein_jahr_reicht=True,verfaellt=True)]==['kredit','sparen','sparen','kredit','sparen','kredit']
