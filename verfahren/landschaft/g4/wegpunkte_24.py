"""Wegpunkte von Stück 18.2 auf ihre wahre Stelle: python3 wegpunkte_24.py   schreibt wegpunkte_korrektur und abschnitt_korrektur in verfahren/konfig/massiv_24.json.
Die Recherche nennt die Lage fast überall nur geschätzt (oft 100 bis 700 m daneben), die Höhen aber gut. Hier steht je Punkt die Lage aus OpenStreetMap (Hütten, Scharten, Gipfel, eingezeichnete Wege)
oder die Stelle auf dem Grat, in der Rinne oder in der Wand, die im 1-m-Laserscan diese Höhe hat. Werte als Länge und Breite oder in km im Gitter der Karte (kleiner als 100, zuerst nach Osten, dann nach Süden)."""
import sys,json,os,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit
from pyproj import Transformer
OSM='OpenStreetMap';LS='Laserscan, Höhe aus der Recherche'
# Name, Höhe in der Recherche, Lage, Quelle, neue Höhe (nur wo die der Recherche nicht stimmt)
P=[
 ('Stüdlhütte',2801,(47.05483,12.68113),OSM),('Beginn des Ködnitzkeeses',2900,(93.63,21.04),OSM),('Kampl am Fuß des Klettersteigs',3250,(94.41,19.865),OSM),('Erzherzog-Johann-Hütte',3454,(47.06999,12.70157),OSM),('Erzherzog-Johann-Hütte',3451,(47.06999,12.70157),OSM),
 ('Fuß des Glocknerleitls',3550,(94.36,19.28),OSM),('Sattele über dem Glocknerleitl',3680,(94.20,19.295),OSM),('Kleinglockner',3770,(47.07418,12.69468),OSM),('Gipfel Kleinglockner',3770,(47.07418,12.69468),OSM),('Obere Glocknerscharte',3756,(47.07428,12.69451),OSM),
 ('Großglockner',3798,(47.07455,12.69388),OSM),('Gipfel Großglockner',3798,(47.07455,12.69388),OSM),('Glockner-Biwak',3205,(47.08265,12.69432),OSM),
 ('Gletscher westlich des Luisengrats',3000,(93.165,20.80),OSM),('Luisenscharte',3175,(93.49,19.94),OSM),('Frühstücksplatzl',3450,(93.785,19.49),LS),('Kanzel',3520,(93.838,19.435),LS),('Große Stufe',3640,(93.927,19.345),LS),('Oberer Aufschwung Klapfl',3740,(93.993,19.265),LS),
 ('Einstieg Pallavicinirinne',3250,(94.368,18.953),LS),('Flaschenhals',3350,(94.322,19.045),LS),('Mitte der Pallavicinirinne',3500,(94.222,19.135),LS),('Abzweig zum Fels unter dem Grat',3690,(94.110,19.232),LS),
 ('Einstieg Berglerrinne',3250,(94.097,18.880),LS),('Berglerrinne oben',3520,(93.998,19.046),LS),('Grögerschneid',3660,(47.07564,12.69189),OSM),
 ('Einstiegswand rechts der Berglerrinne',3250,(93.965,18.840),LS),('Beginn der Rampe',3450,(93.955,18.965),LS),
 ('Bergschrund unter der Nordwand',3280,(94.140,18.920),LS),('Wandmitte',3520,(94.100,19.055),LS),('Obere Nordwand',3690,(94.080,19.160),LS),
 ('Teischnitzkees',3100,(93.33,20.26),LS),('Untere Glocknerscharte',3598,(47.07724,12.6894),OSM),('Unterer Nordwestgrat',3650,(47.07564,12.69189),'OpenStreetMap, Grögerschneid'),
 ('Ködnitzkees unter der Südwand',3200,(94.00,19.70),LS),('Pillwaxrinne unten',3450,(94.058,19.47),LS),('Pillwaxrinne oben',3650,(94.030,19.33),LS),
 ('Einstieg links der Pallavicinirinne',3250,(94.450,18.975),LS),('Fuß der Eismauer',3290,(94.450,19.010),LS),('Oberkante der Eismauer',3390,(94.460,19.080),LS),('Flacher Firn über dem Hängegletscher',3440,(94.480,19.135),LS),
 ('Fuß des Smaragdpfeilers',3300,(94.400,19.010),LS),('Pfeilermitte',3500,(94.375,19.155),LS),('Ausstieg auf den Glocknerkamp',3680,(94.200,19.275),LS),
 ('Heinrich-Schwaiger-Haus',2802,(47.16266,12.73885),OSM),('Unterer Fochezkopf',3022,(47.16352,12.74314),OSM),('Oberer Fochezkopf',3159,(47.16141,12.74655),OSM),('Kaindlgrat',3300,(97.80,9.83),OSM),('Kaindlkees',3380,(97.96,9.95),OSM),('Südwestgrat am Schlusshang',3450,(98.05,9.935),OSM),
 ('Großes Wiesbachhorn',3564,(47.1567,12.75495),OSM),('Gipfel Großes Wiesbachhorn',3564,(47.1567,12.75495),OSM),
 ('Einstieg Nordwestwand',3160,(97.965,9.615),LS),('Felsgewirr in Wandmitte',3320,(98.07,9.72),LS),('Oberes Firnfeld',3420,(98.125,9.785),LS),('Ausstiegsfelsen',3500,(98.18,9.84),LS),
 ('Schwarzenberghütte',2271,(47.13556,12.76418),OSM),('Bratschen',2900,(98.18,11.33),OSM),('Wielingerscharte',3265,(47.15331,12.74544),OSM,3228),
 ('Großvenediger',3657,(47.10927,12.34534),OSM),('Gipfel Großvenediger',3657,(47.10927,12.34534),OSM),('Neue Prager Hütte',2796,(47.12313,12.39235),OSM),('Anseilplatz am Schlatenkees',2850,(70.12,15.33),OSM),('Über der Spaltenzone',3150,(69.28,15.83),OSM),('Unter der Venedigerscharte',3380,(68.37,16.56),OSM),('Fuß des Schlusshangs',3550,(67.79,16.59),OSM),('Oberer Grat',3620,(67.56,16.605),OSM),
 ('Defreggerhaus',2963,(47.08367,12.36221),OSM),('Oberer Einstieg am Mullwitzaderl',3244,(47.09063,12.3676),OSM),('Inneres Mullwitzkees',3200,(68.54,17.93),OSM),('Rainertörl',3421,(47.1030,12.3550),OSM),('Oberer Keesboden am Gipfelaufbau',3500,(67.80,16.95),OSM),('Südgrat',3610,(67.58,16.70),OSM),
 ('Kürsingerhütte',2558,(47.12276,12.29991),OSM),('Obersulzbachkees',2750,(64.82,14.80),OSM),('Zwischensulzbachtörl',2917,(47.12812,12.3414),OSM),('Venedigerscharte',3413,(47.11178,12.35726),OSM),('Bogen über den oberen Gletscher',3550,(67.77,16.62),OSM),
 ('Holzpfahl am Beginn des Nordgrats',3295,(66.86,15.69),LS,3266),('Turm mit Abseilstelle',3360,(66.92,15.75),LS,3292),('Keidelscharte',3340,(47.11534,12.34081),OSM,3281),('Torwächter',3465,(67.11,16.06),LS,3356),('Meynowscharte',3400,(47.11363,12.34204),OSM,3375),('Fuß der Schlüsselstelle',3540,(67.315,16.463),LS),('Über der Schlüsselstelle',3565,(67.337,16.488),LS),
 ('Gletscherrand',2750,(65.683,15.973),LS),('Felsrippe unter dem Nordgrat',2800,(65.80,16.028),LS),('Randkluft beim Weißen Zahn',3380,(66.84,16.64),LS),('Westgratfelsen',3440,(66.88,16.685),LS),('Westgratscharte',3458,(66.96,16.70),LS,3428),
 ('Einstieg Nordostflanke',3350,(67.45,16.33),LS),('Ausstieg auf den Nordgrat',3500,(67.275,16.415),LS),
 ('Großer Möseler',3480,(46.99247,11.78178),OSM),('Gipfel Großer Möseler',3480,(46.99247,11.78178),OSM),('Furtschaglhaus',2295,(47.00098,11.74735),OSM),('Erster Anseilplatz am Gletscher',2730,(23.69,31.08),OSM),('Felsköpfl',2985,(24.35,31.12),OSM),('Fuß der Schuttrinne',3025,(24.43,31.10),OSM),('Oberkante der Rinne',3100,(24.51,31.09),OSM),('Zweiter Anseilplatz',3250,(24.70,31.11),OSM),
 ('Anstieg von Süden',2600,(24.902,33.498),LS),('Neveser Ferner',3000,(24.83,32.32),LS),('Südgrat',3300,(25.17,31.74),LS),
 ('Nevesstausee',1860,(25.31,35.56),LS),('Steilhang beim Möselekopf',2400,(25.18,33.83),LS),('Becken des östlichen Nevesferners',2900,(25.92,32.47),OSM),('Scharte zum Kleinen Möseler',3400,(25.25,31.27),OSM),
 ('Waxeggkees',2600,(25.60,28.68),LS),('Bergschrund',3100,(24.99,30.67),LS),('Absatz über der Wand',3333,(25.02,30.885),LS),('Einstieg Himmelsleiter',3150,(24.78,30.87),LS),('Firnbecken',3380,(24.99,31.05),LS),
 ('Hochfeiler',3509,(46.9724,11.72759),OSM),('Gipfel Hochfeiler',3509,(46.9724,11.72759),OSM),('Hochfeilerhütte',2710,(46.96218,11.70847),OSM),('Oben an der Felsstufe',2800,(19.53,34.575),OSM),('Fuß der steilen Flanke',3100,(20.22,34.20),OSM),('Grat vom höchsten Punkt',3250,(20.62,33.92),OSM),('Beginn der Firnschneide',3450,(20.98,33.635),OSM),
 ('Schlegeiskees',2800,(21.575,32.85),LS),('Einstieg der Nordwand',3150,(21.25,33.37),LS),('Ausstieg am oberen Grat',3480,(21.11,33.605),LS),
 ('Olperer',3476,(47.05331,11.65872),OSM),('Gipfel Olperer',3476,(47.05331,11.65872),OSM),('Olpererhütte',2389,(47.04202,11.68832),OSM),('Geraer Hütte',2324,(47.0434,11.62805),OSM),('Wildlahnerscharte',3220,(47.05626,11.65725),OSM),('Wildlahnerscharte',3230,(47.05626,11.65725),OSM),
 ('Abzweig unter dem Riepenkopf',2860,(16.38,25.57),OSM),('Ende der Felswand mit Eisenstiften',3050,(16.155,25.15),OSM),('Wand links vom markanten Turm',3330,(15.69,24.85),OSM),('Über der Steilstufe',3350,(15.665,24.84),OSM),
 ('Beginn des Olpererferners',2900,(14.67,24.83),OSM),('Fuß der Schlüsselstelle',3390,(15.49,24.695),LS),('Über der Schlüsselstelle',3405,(15.49,24.72),LS),
 ('Hochgall',3436,(46.91085,12.14025),OSM),('Gipfel Hochgall',3436,(46.91085,12.14025),OSM),('Kasseler Hütte',2276,(46.92911,12.10312),OSM),('Barmer Hütte',2610,(46.91716,12.16892),OSM),('Abzweig vom Hartdegen-Weg',2311,(50.45,37.875),OSM),('See in der Geröllmulde',2560,(51.06,38.74),OSM),('Westgrat des Grauen Nöckls',2900,(51.91,38.955),OSM),('Graues Nöckl',3084,(46.91443,12.13251),OSM),
 ('Scharte hinter dem Grauen Nöckl',3050,(52.18,38.91),LS),('Beginn der Platten',3330,(52.57,39.195),LS),('Flacher oberer Grat',3410,(52.65,39.24),LS),
 ('Kurz vor der Riepenscharte',2900,(53.75,38.93),LS),('Randkluft unter der großen Rinne',3050,(53.345,38.955),LS),('Ende der Rinne links von Punkt 3354',3354,(52.945,38.965),LS),('Erste Erhebung im Firngrat',3400,(52.83,39.165),LS),('Tiefe schmale Scharte',3380,(52.808,39.186),LS),
 ('Spaltenzone unter der Wand',2900,(52.38,38.64),LS),('Einstieg der Nordwand',3100,(52.555,38.955),LS),('Ausstiegsrinne am oberen Grat',3400,(52.705,39.225),LS)]
# Sollwerte aus dem Konzept („Die 20 Vergleichsrouten“): Stüdlgrat 4 und 0, Pallavicinirinne 3 und 4
R=[dict(route='ROUTE_GROSSGLOCKNER_ST_DLGRAT',setze=dict(wert_fels=4,grad_uiaa='IV'),grund='Konzept, Vergleichsrouten: Stüdlgrat III+ bis IV, Wert 4 im Fels. Die Recherche nennt selbst Stellen bis IV minus'),
   dict(route='ROUTE_GROSSGLOCKNER_PALLAVICINI_COULOIR',setze=dict(wert_eis=4),grund='Konzept, Vergleichsrouten: Pallavicinirinne 3 im Fels und 4 im Eis (55 Grad)')]
A=[dict(route='ROUTE_GROSSGLOCKNER_ST_DLGRAT',abschnitt='Große Stufe mit Platte',setze=dict(fels=4)),
   dict(route='ROUTE_GROSSGLOCKNER_PALLAVICINI_COULOIR',abschnitt='Oberes Drittel',setze=dict(eis=4)),
   dict(route='ROUTE_GROSSGLOCKNER_PALLAVICINI_COULOIR',abschnitt='Breiter werdende Rinne',setze=dict(eis=3))]
def main(nr,P,R,A):
    K=konfig(nr);G=json.load(open(arbeit(nr)+'gitter.json'));z=np.load(arbeit(nr)+('z.npy' if os.path.exists(arbeit(nr)+'z.npy') else 'z_vor.npy'),mmap_mode='r');x0,y1=G['ziel'][2],G['ziel'][5];res=G['ziel'][0];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);O=[];weit=0
    for n,zr,p,q,*neu in P:
        if p is None:continue
        if p[1]<18.0 and p[0]>46.5 and p[0]<47.4 and (abs(p[0]*1e5-round(p[0]*1e5))<1e-4) and p[0]*100%1>1e-6:la,lo=p;x,y=T.transform(lo,la)
        else:
            x,y=x0+p[0]*1000,y1-p[1]*1000;lo,la=Ti.transform(x,y)
        h=float(z[int((y1-y)/res),int((x-x0)/res)]);zs=neu[0] if neu else zr
        if abs(h-zs)>25:print('Höhe daneben',n,zs,round(h));weit+=1
        e=dict(name=n,z=zr,lat=round(la,6),lon=round(lo,6),grund=q)
        if neu:e['z_neu']=neu[0]
        O.append(e)
    f=os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr);K=json.load(open(f,encoding='utf8'));K['wegpunkte_korrektur']=O;K['routen_korrektur']=R;K['abschnitt_korrektur']=A;json.dump(K,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1);print(len(O),'Punkte, davon nicht auf ihrer Höhe',weit)
if __name__=='__main__':main(24,P,R,A)
