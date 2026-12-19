"""Probe zu P250: Welche Vorgabe macht ein Verein 1963? Prestige = Bergwert mal Rekord (P127)."""
import json, os, random, collections
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten');J=lambda n:json.load(open(os.path.join(H,n)))
V=J('geld_auftreiben.json')['verein_vorgabe'];B=J('startansehen_1963.json')['bergwerte']
Z={z['name']:dict(z,land=m['land']) for m in J('massivliste.json') for z in m['ziele']}
ALPEN=('Eiger','Mönch','Matterhorn','Mont Blanc','Grandes Jorasses','Piz Badile','Aiguille du Dru','Barre des Écrins','La Meije','Weisshorn','Piz Bernina','Großglockner','Königspitze','Monte Civetta')
def wert(n):
    h=float(Z[n]['hoehe'] or 0) if n in Z else 0;return max(B.get(n,0),50 if h>=8000 else 25 if h>=7000 else 0)
def ziele(schwerpunkt,unbestiegen,zu=()):
    "Alle Vorgaben, die passen, mit Prestige, beste zuerst. Genehmigung und Geld prüft das Spiel extra"
    E=[]
    for n,z in Z.items():
        h=float(z['hoehe'] or 0);w=wert(n)
        if not w or n in zu or not(('Höhe' in schwerpunkt and h>=7000) or ('Alpen' in schwerpunkt and n in ALPEN)):continue
        r,t=('unbestiegen','') if n in unbestiegen else ('neue Linie',' mit neuer Linie') if 'Neues' in schwerpunkt or 'Alpen' in schwerpunkt else ('schon oft gemacht','')
        E.append((w*V['rekord'][r],n+t))
    return sorted(E,key=lambda e:(-e[0],e[1]))
if __name__=='__main__':
    for n in('Eiger','Mönch'):print(n,'Bergwert',wert(n))
    assert wert('Eiger')>wert('Mönch')
    U=('Shishapangma','Gasherbrum III','Dhaulagiri II','Noshaq')
    for name,s in(('Japan, Alpen',('Alpen',)),('Japan, Höhe und Neues',('Höhe','Neues'))):
        L=ziele(s,U);b=L[0][0];oben=[x for w,x in L if w==b];print(name,'| bestes Prestige',b,'|',oben[:8],'| danach',[(x,w) for w,x in L if w<b][:4])
