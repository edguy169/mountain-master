"""Probe zu P246: Welche Jahreszeit ist wo, und was zählt als Winterbegehung?"""
import json, os
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
J=json.load(open(os.path.join(H,'jahreszeiten.json')))
def teil(breite):return 'tropen' if abs(breite)<=J['tropen_bis_breite'] else 'norden' if breite>0 else 'sueden'
def jahreszeit(breite,monat):
    t=teil(breite);return None if t=='tropen' else next(k for k,v in J['jahreszeiten'][t].items() if monat in v)
def winterbegehung(breite,tag):
    r=J['winterbegehung'][teil(breite)]
    if not r:return False
    d=tag[5:];return r[0]<=d<=r[1] if r[0]<r[1] else d>=r[0] or d<=r[1]
if __name__=='__main__':
    F=[('Everest',27.99,'1980-02-17',1),('Dhaulagiri, zu früh',28.70,'1982-12-13',0),('Dhaulagiri',28.70,'1985-01-21',1),('Eiger-Nordwand',46.58,'1961-03-12',1),('Lhotse',27.96,'1988-12-31',1),('Broad Peak',35.81,'2013-03-05',1),('K2',35.88,'2021-01-16',1),('Fitz Roy im Juli',-49.27,'1985-07-27',1),('Huascarán im Juli',-9.12,'1970-07-10',0)]
    for n,b,t,soll in F:
        w=winterbegehung(b,t);print('%-22s %s %-10s Winterbegehung %s'%(n,t,jahreszeit(b,int(t[5:7])),'ja' if w else 'nein'));assert w==bool(soll)
    Z=[z for x in json.load(open(os.path.join(H,'massivliste.json'))) for z in x['ziele']]
    c={}
    for z in Z:
        try:c[teil(float(z['lat']))]=c.get(teil(float(z['lat'])),0)+1
        except(ValueError,TypeError,KeyError):c['ohne Lage']=c.get('ohne Lage',0)+1
    print('Ziele der Massivliste',c)
