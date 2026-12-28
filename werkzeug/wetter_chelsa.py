"""Niederschlag je Wetterzone aus den CHELSA-Rohwerten in spiel/wetter/ (EICHEN-I). Ersetzt den bisherigen Wert aus GPCP in daten/wetter.json.
Aufruf: python3 werkzeug/wetter_chelsa.py [--schreiben]

Höhenkorrektur (ANNAHME, geprüft an Khumbu, Annapurna und Pamir): CHELSA ist über rund 2.500 m zu nass. Faktor je Höhe in HOEHE.
Geprüft (gemessen / gerechnet in mm je Jahr): Namche 3.500 m 992/1.035, Pheriche 4.260 m 463/1.126, Pyramide 5.035 m 446/1.050,
Rambrong (Annapurna) 4.435 m 3.497/2.500, Abramov (Pamir) 3.837 m 750/650. Keine Kurve trifft Khumbu und Annapurna zugleich, diese liegt dazwischen.
Die Werte ändern nur die Menge (schnee_mal je Monat), nicht wie oft es schlecht ist oder stürmt (das ist eigens gemessen).
Je Zone gilt der Wert für die Bezugshöhe (übliche Höhe der Ziele, höchstens 4.500 m). Im Spiel wird der Schnee mit derselben Tabelle höher weniger und tiefer mehr.
Je Massiv zählen die 9 Punkte am nächsten an jedem seiner Ziele, nicht die ganze Karte."""
import json,os,re,sys
import numpy as np
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')+'/'
text=open(R+'daten/wetter.json',encoding='utf-8-sig').read();W=json.loads(text);Z=W['zonen']
M=json.load(open(R+'daten/massivliste.json',encoding='utf-8-sig'));P=json.load(open(R+'spiel/wetter/massive_punkte.json'))
HOEHE=[[2500,1],[3500,0.8],[4500,0.6],[5500,0.45],[6500,0.35],[8000,0.3]];BEZUG_HOECHSTENS=4500
hf=lambda h:float(np.interp(h,[a for a,b in HOEHE],[b for a,b in HOEHE]))
massiv={}
for k,v in P.items():massiv.setdefault(int(k.split('_')[1]),[]).extend(v)
mm,hoehen={},{}
for m in M:
    for z in m['ziele']:
        k=W['berge'].get(z['id'])
        if not k:continue
        if z.get('hoehe'):hoehen.setdefault(k,[]).append(float(z['hoehe']))
        if m['nr'] not in massiv:continue
        p=np.array(massiv[m['nr']],float)
        if z.get('lat') not in (None,''):
            d=(p[:,0]-float(z['lat']))**2+((p[:,1]-float(z['lon']))*np.cos(np.radians(float(z['lat']))))**2;p=p[np.argsort(d)[:9]]
        mm.setdefault(k,[]).append(p[:,2:].mean(0))
sys.path.insert(0,R+'verfahren/spiel');import wetter as V;from datetime import date
def gerechnet(k,h,jahre=4):
    """mm je Monat, wie das Spiel sie ohne Faktor würfelt"""
    z=V.Z[k];z.pop('schnee_mal',None);z.pop('hoehe_bezug',None);s=np.zeros(12)
    for d,_,x in V.verlauf(k,h,date(1963,1,1),365*jahre,7):s[d.month-1]+=x['regen_mm']+x['schnee_cm']
    return s/jahre
neu={}
for k,v in mm.items():
    bezug=min(BEZUG_HOECHSTENS,float(np.percentile(hoehen.get(k,[2000]),60)));bezug=int(round(bezug,-1));soll=np.mean(v,0)*hf(bezug);ist=gerechnet(k,bezug)
    mal=[round(float(np.clip(soll[m]/max(ist[m],1),.03,12)),3) for m in range(12)]
    neu[k]=(mal,bezug,soll,ist)
print(len(neu),'von',len(Z),'Zonen neu')
for k in ['KHUMBU_MAHALANGUR_HIMAL','ANNAPURNA_HIMAL','MANASLU_HIMAL','DHAULAGIRI_HIMAL','BALTORO_MUZTAGH','TRANS_ALAY_RANGE','BERNESE_ALPS','CHALTEN_MASSIF']:
    if k in neu:mal,h,soll,ist=neu[k];print(k,h,'alt',int(ist.sum()),'neu',int(soll.sum()),mal)
if '--schreiben' in sys.argv:
    zeilen=text.split('\n');zone=None
    for i,l in enumerate(zeilen):
        a=re.match(r'\s*"([A-Z0-9_]+)": \{',l)
        if a and a[1] in Z:zone=a[1]
        if zone not in neu:continue
        l=re.sub(r'"_?schnee_mal":\s*(\[[^\]]*\]|"(?:[^"\\]|\\.)*"),?\s*',"",l)
        if '"niederschlag":' in l:
            mal,h=neu[zone][:2];l=re.sub(r'("niederschlag":\s*\[[^\]]*\]),',lambda x:x[1]+f', "hoehe_bezug": {h}, "schnee_mal": {json.dumps(mal)},',l,count=1)
        zeilen[i]=l
    neu_text='\n'.join(zeilen)
    neu_text=neu_text.replace('"schnee_unter_grad": 1,','"schnee_unter_grad": 1, "hoehenfaktor": '+json.dumps(HOEHE)+',',1) if '"hoehenfaktor"' not in neu_text else neu_text
    json.loads(neu_text);open(R+'daten/wetter.json','w',encoding='utf-8').write(neu_text)
