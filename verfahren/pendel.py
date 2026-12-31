"""Hinüberpendeln (Konzept P346) in den Karten. Schreibweise in FORMAT.md, Abschnitt routen.json.
In der Recherche steht je Route eine Liste pendel mit den Namen der beiden Wegpunkte (von, nach), in der Karte das Glied der Kette, an dem der Stand liegt.
Zwischen den beiden Feldern eines Pendels darf eine Lücke sein, sonst nirgends."""
WAND_AB=60;SEITLICH=30.
def spruenge(r):
    """Glieder einer Route der Karte, hinter denen gependelt wird"""
    return {p['glied'] for p in r.get('pendel') or []}
def paare(r):
    """Namen der Wegpunkte (von, nach) aus der Recherche, zwischen denen gependelt wird"""
    return {(p['von'],p['nach']):p for p in r.get('pendel') or [] if 'von' in p}      # nur Höhe bekannt (hoehe, seite): das sucht routen_glatt.py auf der fertigen Karte aus
def fehler(r,F):
    """was an den Pendeln einer Route nicht zu den Regeln passt: steile Wand, höchstens 30 m seitlich, das Ziel liegt tiefer"""
    aus=[];k=r['felder']
    for p in r.get('pendel') or []:
        g=p.get('glied',-1);n='Pendel %s in %s'%(p.get('name') or 'nach Glied %d'%g,r['name'])
        if not 0<=g<len(k)-1:aus.append(n+': das Glied gibt es nicht');continue
        a,b=k[g],k[g+1]
        if F['steil'][a]<WAND_AB:aus.append(n+': die Wand am Stand hat nur %d Grad'%F['steil'][a])
        if not 0<p.get('seitlich_m',0)<=SEITLICH:aus.append(n+': %s m seitlich'%p.get('seitlich_m'))
        if not p.get('tiefer_m',0)>0 or F['z'][b]>=F['z'][a]:aus.append(n+': das Ziel liegt nicht tiefer')
        if (float(F['x'][a]-F['x'][b])**2+float(F['y'][a]-F['y'][b])**2)**.5>2*SEITLICH:aus.append(n+': die Felder liegen %d m auseinander'%(float(F['x'][a]-F['x'][b])**2+float(F['y'][a]-F['y'][b])**2)**.5)
    return aus
