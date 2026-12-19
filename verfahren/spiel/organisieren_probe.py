"""Probe zu P241 und P242: Selbst organisieren, mitgehen oder sich erst in Position bringen?"""
import json, os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','organisieren.json')))
def denkbar_alpin(hoehe,hoechster=D['alpinstil_block']['hoechster_1963']['hoehe'],visionaer=False,vertraut_visionaer=0):
    return hoehe<=hoechster+D['alpinstil_block']['denkbar_bis_hoeher_als_hoechster'] or visionaer or vertraut_visionaer>=60
def jahre(kosten,gespart,spart_im_jahr,schritte=0,darf=2,ansehen=0,braucht=0,ansehen_je_jahr=0):
    """Es zählt, was am längsten dauert"""
    g=max(0,kosten-gespart)/spart_im_jahr if spart_im_jahr>0 else (0 if kosten<=gespart else 99)
    a=0 if ansehen>=braucht else (braucht-ansehen)/ansehen_je_jahr if ansehen_je_jahr>0 else 99
    return max(g,max(0,schritte-darf)*D['je_fehlender_schritt_jahre'],a)
def kann_organisieren(art,fuehrung,charakter=()):
    return fuehrung>=D['fuehrung_noetig'][art]+sum(D['traut_sich'].get(c,0) for c in charakter)
def weg(selbst,mit,charakter=(),eigene_route=False,fuehrung_knapp=False):
    """selbst und mit: Jahre oder None, wenn er es so nicht für möglich hält oder nicht organisieren kann"""
    g=D['grenze_jahre'];s=selbst is not None and selbst<=g;m=mit is not None and mit<=g
    if s and m:
        p=sum(c in D['beides_geht']['selbst'] for c in charakter)+eigene_route-sum(c in D['beides_geht']['mit'] for c in charakter)-fuehrung_knapp
        return 'selbst' if p>0 or p==0 and selbst<=mit else 'mitgehen'
    return 'selbst' if s else 'mitgehen' if m else 'in Position bringen'
if __name__=='__main__':
    assert not denkbar_alpin(8035) and denkbar_alpin(7760) and denkbar_alpin(8080,visionaer=True) and denkbar_alpin(8080,vertraut_visionaer=60) and denkbar_alpin(8035,7700)
    H=dict(gespart=1000,spart_im_jahr=2420)      # Hilfsarbeiter, normales Leben
    f=lambda x:'geht nicht' if x is None else '%.1f Jahre'%x
    F=[('Hilfsarbeiter, Everest, Belagerung, Führung 3',None if not kann_organisieren('Belagerung',3) else jahre(127490,**H),jahre(4190,**H,ansehen=50,braucht=600,ansehen_je_jahr=40),()),
       ('Derselbe, findet eine Expedition gegen Selbstkosten',None,jahre(4190,**H),()),
       ('Hilfsarbeiter, 7.000er zu viert, Führung 5, Teamspieler',jahre(5930,**H),jahre(4190,**H),('teamspieler',)),
       ('Derselbe, unabhängig',jahre(5930,**H),jahre(4190,**H),('unabhängig',)),
       ('Arzt, Everest, Führung 8, zahlt allein',jahre(127490,6000,19220),jahre(4190,6000,19220),('geborener anführer',)),
       ('Reicher, Everest, Führung 7, zahlt allein',jahre(127490,60000,30000),jahre(4190,60000,30000),('geborener anführer',))]
    for n,s,m,c in F:print('%-58s selbst %-11s mit %-11s -> %s'%(n,f(s),f(m),weg(s,m,c)))
    assert [weg(s,m,c) for _,s,m,c in F]==['in Position bringen','mitgehen','mitgehen','selbst','mitgehen','selbst']
