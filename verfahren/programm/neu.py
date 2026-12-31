"""Legt die Einstellungsdatei (Konfig) einer neuen Karte an, danach reicht karte.py: python3 neu.py STUECK [LANDSCHAFT] [schalter=wert ...]
STUECK ist die Nummer aus daten/karten.json (zum Beispiel 48.1). Ohne LANDSCHAFT wählt das Programm nach Lage und Höhenquellen, ohne hoehen= die besten freien Höhen der Gegend.
Was nur geschätzt ist (Baumgrenze, Schneegrenze, Gestein), steht in der Datei unter zu_pruefen und wird aus Recherche, OpenStreetMap und Gelände geschätzt, nicht im Netz gesucht, zum Beispiel gestein=Granit fest=0 schneegrenze=3100.
Schon fertige Nachbarstücke geben das Koordinatennetz und die Rasterweite vor, damit die Karten genau aneinander passen."""
import sys,os,json,re,unicodedata,numpy as np
import laden,quellen,nachbar
RGI=[(1,(51,-180,71.5,-130)),(2,(35,-141,66,-100)),(6,(63,-25,67,-13)),(7,(76,9,81,36)),(3,(74,-125,84,-61)),(4,(59,-90,74,-61)),(5,(59,-75,84,-10)),(8,(59,4,71,30)),(12,(35,38,44.5,55)),(11,(41,-1,48.5,16)),(13,(37.0,67,37.5,73.9)),(13,(37.5,67,39.7,77.6)),(14,(34.6,68,39.6,77.6)),(14,(32,71,37.5,77)),(15,(26,77.6,32.5,97)),(15,(26,97,32.5,104)),(13,(27,67,45.5,104)),(10,(45,60,75,180)),(16,(-24,-82,24,41)),(16,(15,-106,22,-90)),(17,(-56,-76,-24,-66)),(18,(-47,166,-39,176)),(19,(-90,-180,-56,180))]
def rgi(la,lo):return next((n for n,(s,w,o,e) in RGI if s<=la<=o and w<=lo<=e),None)
def schaetze(la,T):return int(round(np.interp(abs(la),*zip(*T))/50)*50)
def slug(t):return re.sub('[^a-z0-9]+','_',unicodedata.normalize('NFKD',t.lower().replace('ä','ae').replace('ö','oe').replace('ü','ue').replace('ß','ss')).encode('ascii','ignore').decode()).strip('_')
def anlegen(st,land=None,zu={}):
    s=laden.stueck_daten(st);key=str(st).replace('.','_')
    for k,f in laden._dateien().items():
        if str(json.load(open(f,encoding='utf8')).get('stueck'))==str(st):raise SystemExit('Das Stück %s hat schon eine Konfig: %s'%(st,f))
    if s.get('art')=='Klettergarten':import kletter;return kletter.anlegen(st,zu)      # Umrisse der Felsen kommen danach von Hand dazu (kletter.py)
    b=json.loads(s['grenzen']) if isinstance(s['grenzen'],str) else s['grenzen'];la,lo=(b[0]+b[2])/2,(b[1]+b[3])/2;zi=laden.ziele({'stueck':st});ML=json.load(open(os.path.join(laden.P,'daten','massivliste.json'),encoding='utf8'));Z={z['id']:z for m in ML for z in (json.loads(m['ziele']) if isinstance(m['ziele'],str) else m['ziele']) if 'id' in z}
    nr=s['massivliste'];nr=json.loads(nr) if isinstance(nr,str) else nr;hoehen=zu.pop('hoehen',None) or (['nasa_hma','copernicus'] if land=='himalaya' else quellen.vorschlag(*b));hoehen=[hoehen] if isinstance(hoehen,str) else hoehen;fein=hoehen[0]!='copernicus'
    R={}
    for n_ in nr:
        for f in __import__('glob').glob(os.path.join(laden.P,'recherche','massiv_%02d'%int(n_),'*.json')):
            try:D=json.load(open(f,encoding='utf8'))
            except ValueError:continue
            if isinstance(D,dict) and D.get('ziel') in zi:R[D['ziel']]=D
    gt=[re.sub('basaltg[aä]ng|(etwas|wenig) vulkan','',str(D.get('gestein')).lower()) for D in R.values()];vulkan=bool(gt) and all(any(w in g for w in('vulkan','andesit','basalt','lava')) for g in gt)      # nur wenn alle Ziele Vulkangestein haben, sonst wird das ganze Stück falsch
    if not land:land='alaska' if hoehen[0]=='alaska' else 'sierra' if hoehen[0]=='usa' else 'alpen' if fein and hoehen[0]!='spanien' else 'grob'
    L=laden.LS['landschaften'][land];k0=dict(nr=int(nr[0]),name=s['name'],ordner='massiv_%02d_%s'%(int(nr[0]),slug(s['name'])),stueck=str(st),art=s.get('art','Massiv'),welle=int(s.get('welle',1)),recherche=[int(n) for n in nr],landschaft=land,grenzen=None,epsg=(32600 if la>=0 else 32700)+int((lo+180)//6)+1)
    K=dict(k0,hoehen=hoehen,rgi=rgi(la,lo) if land!='wueste' else None,halbkugel='N' if la>=0 else 'S')
    if la<-20 or abs(la)<20:K['bild_monate']=[1,2,3] if la<-25 else [5,6,7,8] if la<=0 else [12,1,2]
    if abs(la)<5:K['bild_monate']=list(range(1,13))      # am Äquator gibt es keine sichere trockene Zeit, die klarsten Aufnahmen des ganzen Jahres
    if land in('alpen','sierra','grob','dolomit') and 20<=la:K['bild_monate']=[7,8,9]
    for n in nachbar.nummern(dict(stueck=st)):      # Netz des fertigen Nachbarn
        o=nachbar.ordner(n)
        if o:K['epsg']=o[1]['epsg'];K['res']=o[1]['raster']['res'];break
    if la<-60:K['bild_monate']=[12,1];K['rgi']=19;K['eis_antarktis']=True
    if land!='wueste':K['baumgrenze']=schaetze(la,((0,3700),(15,3900),(30,3800),(38,3000),(46,2100),(60,900),(68,400),(75,0)));K['schneegrenze']=schaetze(la,((0,4900),(15,5400),(30,5300),(38,4000),(46,2900),(60,1600),(70,900),(80,300),(90,0)))
    if la<-60:K['baumgrenze']=-500;K['gras_bis']=-100      # Antarktis: weder Wald noch Wiese
    if land!='wueste' and abs(la)<12:K['gras_bis']=K['baumgrenze']+900      # Páramo und Puna reichen in den Tropen bis rund 4.600 m, geschätzt
    try:
        import wind;K['hauptwind_grad']=int(round(wind.hauptwind(la,lo,float(np.median([Z[i]['hoehe'] for i in zi if i in Z] or [3000])))[0]))
    except Exception as e:K['hauptwind_grad']=270;print('Wind nicht gefunden, 270 Grad angenommen:',str(e)[:90])
    if vulkan and land in('sierra','grob','alpen'):      # Gestein laut Recherche: Vulkan dazu. Dessen Vorgaben gelten für die Tropen, weiter weg vom Äquator gibt es eine Schattenseite und gemessenes Eis
        K['landschaft']=[land,'vulkan'];K['res']=K.get('res',L['res']);K['bild_res']=L.get('bild_res',2*K['res']);L=dict(L,gestein=laden.LS['landschaften']['vulkan']['gestein']);print('Vulkan laut Recherche, Landschaft',K['landschaft'])
        if abs(la)>23.5:K['schattenseite']='Nord' if la>0 else 'Süd';K['spalten_geschaetzt']=None
    fern_=max((float(np.hypot((Z[p]['lat']-Z[q]['lat'])*111.3,(Z[p]['lon']-Z[q]['lon'])*111.3*np.cos(np.radians(la)))) for p in zi for q in zi if p in Z and q in Z),default=0)      # zwei Ziele weit auseinander brauchen auch das Gelände dazwischen
    if len(zi)<=2 and fern_<6 and not L.get('grenze_ring'):K['grenze_ring']=dict(kern_m=1500,schliessen_m=3000,weit_m=3000)      # ein einzelner Berg: Tallinie in einem Ring um Gipfel, Routen und Hütten, sonst läuft die Grenze bis ins ferne Vorland
    K['gestein']=dict(L.get('gestein') or dict(standard='Gneis',fest=1,flaechen=[]))
    K['gipfel']=[dict(name=Z[i]['name'],lat=Z[i]['lat'],lon=Z[i]['lon'],z=int(round(float(Z[i]['hoehe']))),id=i,suche_m=150) for i in zi if i in Z];fehlt=[i for i in zi if i not in Z];K['waende']=[];K['leichteste_frei']={}
    for g in K['gipfel']:      # Kartenliste gegen Recherche. Am Illimani lag die Liste 2,5 km daneben, das Heben des Gipfels hätte dort den falschen Berg verformt
        D=R.get(g['id']) or {}
        if D.get('lat') is None or D.get('lon') is None:continue
        w=float(np.hypot((D['lat']-g['lat'])*111320,(D['lon']-g['lon'])*111320*np.cos(np.radians(g['lat']))))
        if w>300:print('ACHTUNG, %s: Kartenliste (%.5f, %.5f) und Recherche (%.5f, %.5f) liegen %d m auseinander. Genommen ist die Recherche, mit „lagen.py %s gipfel“ und am Bild prüfen'%(g['name'],g['lat'],g['lon'],D['lat'],D['lon'],w,st));g['lat'],g['lon']=float(D['lat']),float(D['lon'])
        if w>3000:print('   Bei diesem Abstand stimmt vielleicht auch der Kasten des Stücks in daten/karten.json nicht')
    if hoehen[0] in('copernicus','nasa_hma'):K['gipfel_heben']=True      # Radarhöhen kappen spitze Gipfel um 20 bis 80 m
    if any(q in('copernicus','nasa_hma') for q in hoehen):K['hinweise_hoehen']=['Copernicus DEM GLO-30, © DLR e.V. 2010-2014 und © Airbus Defence and Space GmbH 2014-2018, bereitgestellt durch die ESA im Copernicus-Programm']
    if 'nasa_hma' in hoehen:      # ohne die Nummern der Kacheln säubert hoehen_putzen.py nichts
        from quellen.basis import d
        K['hma_kacheln']=sorted({int(re.search(r'tile-(\d+)',u).group(1)) for u in d.hma_kachel(*b)});K['luecke_glatt']=[]
        print('NASA-Kacheln',K['hma_kacheln'] or 'keine, es gilt Copernicus','' if os.path.exists(d.KEY) else '| ACHTUNG, der Schlüssel (~/.nasa.hdr) fehlt auf diesem Rechner')
    K['zu_pruefen']=[q for q in ('gestein','baumgrenze','schneegrenze') if q in K and q not in zu]
    for a,v in zu.items():
        if a=='gestein' and isinstance(v,str):K['gestein']['standard']=v
        elif a=='fest':K['gestein']['fest']=v
        else:K[a]=v
    rb_=K.get('bild_res',L.get('bild_res'));rs_=K.get('res',L.get('res'))
    if rb_ and rs_ and abs(rb_/rs_-round(rb_/rs_))>.01:K['bild_res']=2*rs_;print('Bildraster auf %s m gesetzt, es muss ein ganzes Vielfaches von %s m sein'%(2*rs_,rs_))      # sonst liegt der Boden verschoben auf dem Berg
    f=os.path.join(laden.V,'konfig','massiv_%s.json'%key);json.dump(K,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1);n=sum(len(D['routen']) for D in __import__('recherche').recherche(laden.konfig(key),True))
    print('Angelegt',os.path.relpath(f),'| Landschaft',land,'| Höhen',hoehen,'| Netz',K['epsg'],'| Ziele',len(K['gipfel']),'ohne Eintrag',fehlt,'| Routen in der Recherche',n,'| bitte prüfen:',', '.join(K['zu_pruefen']));return key
if __name__=='__main__':
    print('ACHTUNG: Keine Webseiten öffnen (kein WebFetch, WebSearch, Browser), jede müsste der Auftraggeber von Hand erlauben. Unklares mit OpenStreetMap und Gelände klären, als geschätzt kennzeichnen, weiterbauen.',file=sys.stderr,flush=True)
    if len(sys.argv)<2:raise SystemExit(__doc__)
    a=sys.argv[2:];land=a.pop(0) if a and '=' not in a[0] else None;zu={}
    for q in a:
        n,v=q.split('=',1)
        try:zu[n]=json.loads(v)
        except ValueError:zu[n]=v
    anlegen(sys.argv[1],land,zu)
