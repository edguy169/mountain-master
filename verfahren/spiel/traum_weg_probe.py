"""Ein anderer war schneller (P280). Was wird aus dem Traum?"""
import json,os
H=os.path.dirname(os.path.abspath(__file__));D=json.load(open(os.path.join(H,'..','..','daten','ziele.json')));R=D['ein_anderer_war_schneller']
def danach(schritte,eig=(),offen=False,als_erster=True,eigene_art_geht=True):
    """schritte: wie groß das Ziel vorher war. offen: irgendwo der Erste sein. eigene_art_geht: neue Route oder Winter ist dort noch frei und er hält es für möglich"""
    if not als_erster:return 'nichts ändert sich',0,schritte
    if offen:return 'derselbe Traum, nächster freier Berg',0,schritte
    n=max(0,schritte-R['schritte_weniger'])
    if 'leicht entmutigt' in eig:return 'lässt es, sucht neuen Traum',R['verfassung'],0
    art='dasselbe Ziel'
    if {'wetteifernd','ehrgeizig'}&set(eig) and eigene_art_geht:n+=1;art='neue Route oder Winter'
    return art+(', bleibt Lebenstraum' if n>=3 else ', großes Projekt, dazu neuer Traum' if n else ', normale Tour, neuer Traum'),R['verfassung'],n
if __name__=='__main__':
    for t,a in (('Alle 14, ein anderer hat sie zuerst',dict(schritte=4,eig=('ehrgeizig',),als_erster=False)),('Irgendwo der Erste sein',dict(schritte=4,offen=True)),
      ('Als Erster auf den Cerro Torre, 4 Schritte',dict(schritte=4)),('Dasselbe mit 3 Schritten',dict(schritte=3)),('3 Schritte, ehrgeizig',dict(schritte=3,eig=('ehrgeizig',))),
      ('3 Schritte, ehrgeizig, nichts mehr frei',dict(schritte=3,eig=('ehrgeizig',),eigene_art_geht=False)),('1 Schritt',dict(schritte=1)),('4 Schritte, leicht entmutigt',dict(schritte=4,eig=('leicht entmutigt',)))):print('%-42s'%t,danach(**a))
    assert danach(4,als_erster=False)[1]==0 and 'Lebenstraum' in danach(4)[0] and 'großes Projekt' in danach(3)[0] and 'Lebenstraum' in danach(3,('wetteifernd',))[0] and danach(1)[2]==0
    L=json.load(open(os.path.join(H,'..','..','daten','lebenstraum_1963.json')))['leute'];E={25,26,27,28,69};n=[p for p in L if p['nr'] in E]
    assert len(L)==139 and not any(p['nr']==24 for p in L)
    print(len(n),'von 139 wollen 1963 irgendwo der Erste sein, davon mit festem Berg',[p['name']+', '+p['berg'] for p in n if p['berg']])
