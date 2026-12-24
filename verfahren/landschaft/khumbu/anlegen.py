"""Legt die Einstellungsdatei einer Karte im Himalaya oder Karakorum an: python3 anlegen.py SCHLUESSEL   (Werte in KARTEN, Ziele aus daten/karten.json und daten/massivliste.json)
SCHLUESSEL ist die Zahl im Dateinamen der Konfig und im Arbeitsordner. Hat ein anderes Stück dieselbe alte Nummer, bekommt eines eine eigene Zahl (903), veröffentlicht wird immer die Nummer der Kartenliste (nummer)."""
import sys,os,json
H=os.path.dirname(os.path.abspath(__file__));W=os.path.join(H,'..','..','..');sys.path.insert(0,os.path.join(W,'werkzeug'))
HO=["Höhen: High Mountain Asia 8-meter DEM Mosaics V1 (D. Shean, NASA NSIDC DAAC, 2017)","Höhen in den Lücken: Copernicus DEM GLO-30, © DLR e.V. 2010-2014 und © Airbus Defence and Space GmbH 2014-2018, bereitgestellt durch die ESA im Copernicus-Programm","Gletscher: Randolph Glacier Inventory (CC BY 4.0)","Fließgeschwindigkeit: NASA ITS_LIVE","Wind: NOAA/NCEP Reanalysis"]
TROCKEN="Annahme wie im Khumbu: von Oktober bis Mai trocken und windig, der meiste Schnee fällt im Monsun, wenn niemand steigt. Gilt nur für die Stufe der Anzeige, die Zahl der Hänge je Feld bleibt"
KARTEN={
 2:dict(stueck='1.2',name='Rolwaling und Cho Oyu',ordner='massiv_02_rolwaling_cho_oyu',epsg=32645,rgi=15,baumgrenze=4000,schneegrenze=5600,schnee_ab=4800,gestein='Gneis'),
 3:dict(stueck='2.2',name='Baltoro, K2',ordner='massiv_03_k2',epsg=32643,rgi=14,baumgrenze=3500,schneegrenze=5200,schnee_ab=4600,gestein='Gneis',monate=[7,8,9]),
 903:dict(stueck='2.1',nummer=3,name='Baltoro, Broad Peak und Gasherbrum',ordner='massiv_03_broad_peak',epsg=32643,rgi=14,baumgrenze=3500,schneegrenze=5200,schnee_ab=4600,gestein='Kalk',monate=[7,8,9]),
 13:dict(stueck='9.1',name='Nanga Parbat',ordner='massiv_13_nanga_parbat',epsg=32643,rgi=14,baumgrenze=3800,schneegrenze=4800,schnee_ab=4000,gestein='Gneis',monate=[7,8,9]),
 11:dict(stueck='7.1',name='Annapurna',ordner='massiv_11_annapurna',epsg=32644,rgi=15,baumgrenze=3900,schneegrenze=5300,schnee_ab=4200,gestein='Kalk'),
 12:dict(stueck='8.1',name='Dhaulagiri',ordner='massiv_12_dhaulagiri',epsg=32644,rgi=15,baumgrenze=3900,schneegrenze=5300,schnee_ab=4200,gestein='Kalk'),
 101:dict(stueck='127.1',name='Manaslu',ordner='massiv_101_manaslu',epsg=32645,rgi=15,baumgrenze=3900,schneegrenze=5200,schnee_ab=4200,gestein='Granit'),
 95:dict(stueck='108.1',name='Kangchenjunga und Janak',ordner='massiv_95_kangchenjunga',epsg=32645,rgi=15,baumgrenze=4000,schneegrenze=5400,schnee_ab=4400,gestein='Gneis'),
 107:dict(stueck='137.1',name='Shishapangma, Langtang und Jugal',ordner='massiv_107_shishapangma',epsg=32645,rgi=15,baumgrenze=4000,schneegrenze=5500,schnee_ab=4600,gestein='Gneis')}
def anlegen(nr):
    import daten as d,wind
    q=KARTEN[nr];KA=json.load(open(W+'/daten/karten.json'));ML=json.load(open(W+'/daten/massivliste.json'));s=next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==q['stueck']);zi={z['id']:z for m in ML for z in m['ziele'] if 'id' in z};b=s['grenzen'];G=[zi[i] for i in s['ziele']]
    kach=sorted({int(u.split('tile-')[1].split('.')[0]) for u in d.hma_kachel(b[0]-.06,b[1]-.06,b[2]+.06,b[3]+.06)});hw=wind.hauptwind((b[0]+b[2])/2,(b[1]+b[3])/2,6500);hw=int(round(float(hw[0] if isinstance(hw,(tuple,list)) else hw.get('woher') if isinstance(hw,dict) else hw)))
    K=dict(nr=nr,name=q['name'],ordner=q['ordner'],stueck=q['stueck'],art='Massiv',welle=s.get('welle',1),nummer=q.get('nummer',nr),recherche=s['massivliste'],massivliste_nr=q.get('nummer',nr),grenzen=None,epsg=q['epsg'],res=10,hoehen='hma',hoehen_name='NASA HMA 8 m (Kacheln %s, 2002 bis 2016), Lücken Copernicus GLO-30, gerechnet auf 10 m'%', '.join(map(str,kach)),rgi=q['rgi'],bild_monate=q.get('monate',[10,11]),bild_res=10,halbkugel='N',hauptwind_grad=hw,baumgrenze=q['baumgrenze'],schneegrenze=q['schneegrenze'],kachel_km=10,kachel_rand_km=2.5,
        gestein=dict(standard=q['gestein'],fest=1,flaechen=[],gebiete=[]),gipfel=[dict(name=z['name'],lat=z['lat'],lon=z['lon'],z=int(round(z['hoehe'])),id=z['id'],suche_m=150) for z in G],waende=[],markant=[],leichteste_frei={},grob_rand=[.12,.14,.12,.14],grenze_aussen=[],grenze_dazu=[],ziel_nah_m=2500,bild_teile=12,bild_anzahl=4,hma_kacheln=kach,grat_nachformen=[],einheit_klein_km2=50,einheit_gross_km2=170,einheit_km2=170,
        wegpunkte_berichtigt={},orte_zusatz=[],lager_ohne_wert=2,schnee_ab=q['schnee_ab'],waende_auto=dict(steil=65,hoch=80,stueck=12),hinweise_hoehen=HO,zwischenpunkte=[],lawine_faktor=.5,lawine_faktor_grund=TROCKEN,luecke_glatt=[],wege_bis_z=5200,namen_umschrift={},eisbruch_ab_grad=11,eisbruch_wert=3)
    f=os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr);assert not os.path.exists(f) or 'neu' in sys.argv,f;json.dump(K,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1);print(f,'Kacheln',kach,'Wind',hw,'Ziele',len(G))
if __name__=='__main__':anlegen(int(sys.argv[1]))
