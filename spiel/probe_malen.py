"""Malen und 3D-Ansicht (SPIELTEST-2 Teil A), alles über die echten Knöpfe und mit der Maus. Macht die Bilder für den Bericht.
python3 spiel/probe_oberflaeche.py --nur malen_muster"""
from probe_spieltest import bis,wert,wo
K="(()=>{const A=Berg3D.ansicht,k=A.kam.position,t=A.strg.target;return [k.x,k.y,k.z,t.x,t.y,t.z]})()"

async def zur_route(s,gegend,route,jahr=1985,monat='August',stil=None):
    """Startseite, Wo und wann, dann die Seite mit den Routen in 3D."""
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(merk='gebiet_liste',nach='gegend')
    await s.g.evaluate("w=>{const e=document.querySelector('[data-merk=suche]');e.value=w;e.dispatchEvent(new Event('input'))}",gegend);await s.klick(css='.gegend >> nth=0',nach='ziel')
    await bis(s,'jahr',lambda w:w==str(jahr));await bis(s,'monat',lambda w:w==monat)
    if route:await bis(s,'route',lambda w:route in w)
    if stil:await bis(s,'stil',lambda w:w==stil)
    await s.klick(css='.in3d',nach='route');await s.berg()
async def maus(s,von,nach,taste='left'):
    b=await s.g.locator('.berg3d .bild').bounding_box();P=[(b['x']+b['width']*x,b['y']+b['height']*y) for x,y in(von,nach)]
    await s.g.mouse.move(*P[0]);await s.g.mouse.down(button=taste);await s.g.mouse.move(*P[1],steps=8);await s.g.mouse.up(button=taste);await s.g.wait_for_timeout(1200);await s.berg()
async def zeit(s,was):
    import time;t=time.time();print(f"     {t-getattr(s,'uhr',t):.0f} s bis {was}",flush=True);s.uhr=t
async def rad(s,wo,dreh):
    b=await s.g.locator('.berg3d .bild').bounding_box();await s.g.mouse.move(b['x']+b['width']*wo[0],b['y']+b['height']*wo[1])
    for _ in range(abs(dreh)):await s.g.mouse.wheel(0,-120 if dreh>0 else 120);await s.g.wait_for_timeout(60)
    await s.g.wait_for_timeout(700);await s.berg()

async def muster(neu,ok,ordner):
    """Punkt 33: dieselbe Stelle vor und nach dem Drehen. Die Punkte und Striche müssen auf denselben Stellen im Fels bleiben."""
    s=await neu(1600,900,.5);await zeit(s,"Start");await zur_route(s,"Eiger","Heckmair");await zeit(s,"Karte")
    await rad(s,(.5,.5),6);await zeit(s,"Rad");await s.g.evaluate("Berg3D.ansicht.zustand(1)");await s.foto('spieltest2_muster_1.jpg');await maus(s,(.5,.5),(.53,.5));await s.foto('spieltest2_muster_2.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def felder(s):return await s.g.evaluate("Berg3D.ansicht.S.route?[...Berg3D.ansicht.S.route.felder]:[]")
async def klick_feld(s,f):
    """Ein kurzer Klick auf dieses Feld, dort, wo es gerade im Bild ist. Nein, wenn es nicht zu sehen ist."""
    p=await s.g.evaluate("f=>{const A=Berg3D.ansicht,p=A.ort(f),b=document.querySelector('.berg3d .bild').getBoundingClientRect();if(!p||p[0]<8||p[1]<64||p[0]>b.width-8||p[1]>b.height-8)return null;if(!A.S.vorn){const t=A.tippe(p[0],p[1]);if(!t||t.id!==f)return null}return [b.x+p[0],b.y+p[1]]}",f)
    if not p:return False
    await s.g.mouse.move(*p);await s.g.mouse.click(*p);await s.g.wait_for_timeout(250);await s.berg();await s.g.wait_for_timeout(750);await s.berg();return True
async def male(s,route,teil=0):
    """Malt die Linie einer bekannten Route Punkt für Punkt nach, ohne die Kamera selbst zu bewegen: der Blick muss von allein mitwandern."""
    l=await s.g.evaluate("r=>Berg3D.ansicht.S.routen.find(x=>x.name.includes(r)&&x.felder.length>1).felder",route);h=len(l)*3//5;l=l[:h] if teil==0 else l[h:];gut=fehl=0;k=0;schritt=5 if h>16 else 3
    while k<len(l):
        if await klick_feld(s,l[k]):gut+=1;k=len(l)-1 if k<len(l)-1<k+schritt else k+schritt
        else:
            fehl+=1;k+=1
            if k==len(l):      # der letzte Punkt ist verdeckt, dann einer der Felder gleich davor
                for j in range(2,5):
                    if await klick_feld(s,l[-j]):gut+=1;break
    return l,gut,fehl
async def kopf(s):return await s.text('.werte .kastenkopf .leise >> nth=-1')

async def wand_malen(s,ok,name,route,bild):
    """In der Wand von vorn vom Fuß bis oben, dann dasselbe am Berg in 3D."""
    g=s.g
    await s.klick(merk='zeichnen',nach='linie');await s.berg();await g.wait_for_timeout(1500);await s.pruefe(name+', Malen leer')
    ok(await g.evaluate('Berg3D.ansicht.S.vorn'),name+': beim Malen ist die Wand von vorn gleich offen');await s.foto(f'spieltest2_{bild}_wand_leer.jpg')
    l,gut,fehl=await male(s,route);await s.foto(f'spieltest2_{bild}_wand_mitte.jpg');await zeit(s,'erste Punkte')
    l,gut2,fehl2=await male(s,route,1);da=await felder(s);ok(gut+gut2>4 and l[-1] in da,f'{name}: in der Wand von vorn {gut+gut2} Klicks bis oben, {fehl+fehl2} Felder lagen verdeckt oder am Rand, {await kopf(s)}');await s.pruefe(name+', Wand gemalt');await s.foto(f'spieltest2_{bild}_wand_oben.jpg');await zeit(s,'Wand')
    await s.klick(merk='loeschen');await s.klick(css='.steuer .knopfreihe button >> nth=0');await s.berg()
    await s.foto(f'spieltest2_{bild}_3d_leer.jpg');l,gut,fehl=await male(s,route);await s.foto(f'spieltest2_{bild}_3d_mitte.jpg')
    l,gut2,fehl2=await male(s,route,1);da=await felder(s);ok(gut+gut2>4 and any(f in da for f in l[-4:]),f'{name}: am Berg {gut+gut2} Klicks bis oben, {fehl+fehl2} Felder nicht zu treffen, {await kopf(s)}');await s.pruefe(name+', am Berg gemalt');await s.foto(f'spieltest2_{bild}_3d_oben.jpg');await zeit(s,'am Berg')
async def el_cap(neu,ok,ordner):
    s=await neu(1600,900,.5);await zur_route(s,'El Capitan','Nose');await zeit(s,'Karte');await wand_malen(s,ok,'El Capitan','Nose','elcap');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def half_dome(neu,ok,ordner):
    s=await neu(1600,900,.5);await zur_route(s,'Half Dome','Regular Northwest');await zeit(s,'Karte');await wand_malen(s,ok,'Half Dome','Regular Northwest','halfdome');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def eiger(neu,ok,ordner):
    s=await neu(1600,900,.5);await zur_route(s,'Eiger','Heckmair');await zeit(s,'Karte');await wand_malen(s,ok,'Eiger','Heckmair','eiger');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

GRENZE="""(()=>{const A=Berg3D.ansicht,k=A.kam.position,t=A.strg.target,[W,H]=A.S.K.groesse;return {boden:k.y-A.boden(k.x,k.z),drin:k.x>0&&k.z>0&&k.x<W&&k.z<H&&t.x>0&&t.z>0&&t.x<W&&t.z<H,weit:k.distanceTo(t)/A.weitest(),hoch:Math.asin((t.y-k.y)/k.distanceTo(t))*57.3}})()"""
async def grenze(s,ok,was):
    g=await s.g.evaluate(GRENZE);ok(g['boden']>15 and g['drin'] and g['weit']<1.01,f"{was}: {g['boden']:.0f} m über dem Boden, {'in der Karte' if g['drin'] else 'AUSSERHALB'}, {g['weit']*100:.0f} % der größten Entfernung, Blick {g['hoch']:.0f} Grad hinauf")
async def kamera(neu,ok,ordner):
    """Punkte 12, 5 und 17: Die Maus bewegt die Kamera beim Malen wie sonst, an der Wand hinauf, auf die Stelle unter der Maus zu, und nie über den Rand oder in den Boden."""
    s=await neu(1600,900,.5);g=s.g;await zur_route(s,'El Capitan','Nose');await s.klick(merk='zeichnen',nach='linie');await s.berg();await g.wait_for_timeout(800);await s.klick(css='.steuer .knopfreihe button >> nth=0');await s.berg()
    k=await g.evaluate(K);await maus(s,(.5,.5),(.6,.5));n=await g.evaluate(K);ok(abs(n[0]-k[0])+abs(n[2]-k[2])>100 and await g.locator('.werte .paar').count()==0,'Ziehen mit der linken Taste dreht auch beim Malen und malt nicht');await maus(s,(.6,.5),(.5,.5))
    await rad(s,(.5,.62),7);k=await g.evaluate(K);await s.foto('spieltest2_kamera_unten.jpg')
    for _ in range(3):await maus(s,(.5,.4),(.5,.8),'right')
    n=await g.evaluate(K);ok(n[1]-k[1]>200,f'Schieben mit der rechten Taste geht die Wand hinauf, {n[1]-k[1]:.0f} m');await s.foto('spieltest2_kamera_oben.jpg');await grenze(s,ok,'an der Wand')
    b=await g.locator('.berg3d .bild').bounding_box();f="([x,y])=>Berg3D.ansicht.tippe(x,y).punkt.toArray()";vor=await g.evaluate(f,[b['width']*.35,b['height']*.6]);await rad(s,(.35,.6),4);nach=await g.evaluate(f,[b['width']*.35,b['height']*.6]);w=sum((a-c)**2 for a,c in zip(vor,nach))**.5;ok(w<25,f'das Mausrad geht auf die Stelle unter der Maus zu, sie verschiebt sich {w:.0f} m')
    for _ in range(4):await maus(s,(.5,.75),(.5,.3))
    await grenze(s,ok,'von unten an der Wand hinauf geschaut');await s.foto('spieltest2_kamera_hinauf.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
def rand(gegend,bild):
    async def f(neu,ok,ordner):
        s=await neu(1600,900,.4);await zur_route(s,gegend,'');await zeit(s,'Karte');await grenze(s,ok,gegend+' am Anfang');await s.foto(f'spieltest2_rand_{bild}_1.jpg')
        await rad(s,(.5,.6),-22);await grenze(s,ok,gegend+' ganz weit weg');await s.foto(f'spieltest2_rand_{bild}_2.jpg')
        for _ in range(5):await maus(s,(.2,.5),(.9,.5),'right')
        await grenze(s,ok,gegend+' zur Seite geschoben')
        for _ in range(3):await maus(s,(.5,.7),(.5,.3))
        await grenze(s,ok,gegend+' flach geschaut');await s.foto(f'spieltest2_rand_{bild}_3.jpg');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
    return f

async def gipfel(neu,ok,ordner):
    """Punkte 26 und 29: Die Linie geht bis ganz oben auf den Half Dome, und am Ende zeigt der Bericht die gekletterte Route, den Abstieg nur schwach."""
    from probe_spieltest import zum_ziel
    s=await neu(1600,900,.5);g=s.g;await zum_ziel(s,'Half Dome','Regular Northwest',1985,'August','One push','No');await s.klick(css='.in3d',nach='route');await s.berg();await s.foto('spieltest2_gipfel_route.jpg')
    await s.klick(merk='zurueck',nach='ziel');await s.klick(css='.fuss .haupt',nach='team')
    for _ in range(9):
        if 'Elite' in await s.text('[data-merk=aus_vorlage]'):break
        await s.klick(merk='vorlage1')
    await s.klick(merk='aus_vorlage');await s.klick(css='.fuss .haupt',nach='packliste');await s.klick(css='.fuss .haupt',nach='expedition');await s.foto('spieltest2_gipfel_wand.jpg')
    for k in range(260):
        n=await wo(s)
        if n=='bericht':break
        if k and k%60==0:print('     ',k,n,flush=True)
        if n=='berg':await s.irgendwohin(merk='spiel2')
        elif n=='frage':await s.irgendwohin(merk='antwort0')
        elif n=='expedition' and await g.locator('[data-merk^="jetzt0"]').count():await s.irgendwohin(css='[data-merk^="jetzt0"] >> nth=0')
        elif n=='expedition':await s.irgendwohin(merk='tag')
        else:print('     steht auf',n);break
    ok(await wo(s)=='bericht','die Tour läuft bis zum Bericht');await s.berg();await s.pruefe('Bericht');await s.foto('spieltest2_bericht.jpg')
    e=await g.evaluate("(()=>{const E=Berg3D.ansicht.S,l=E.route.felder;return l.length})()");ok(e>10,f'der Bericht zeigt die Route, {e} Felder');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def lager(neu,ok,ordner):
    """Fixseile, Lager und Lasten in der 3D-Karte: The Nose zu zweit mit Lagern, nach ein paar Tagen."""
    from probe_spieltest import zum_ziel
    s=await neu(1600,900,.5);g=s.g;await zum_ziel(s,'El Capitan','Nose',1968,'June','Camps and fixed ropes','No');await s.klick(css='.fuss .haupt',nach='team')
    for _ in range(9):
        if 'Elite' in await s.text('[data-merk=aus_vorlage]'):break
        await s.klick(merk='vorlage1')
    await s.klick(merk='aus_vorlage');await s.klick(css='.fuss .haupt',nach='packliste');await s.klick(css='.fuss .haupt',nach='expedition')
    for _ in range(5):
        if await wo(s)=='expedition' and await g.locator('[data-merk=tag]').count():await s.klick(merk='tag')
    await s.klick(text='See it in 3D',nach='route');await s.berg();await s.pruefe('Lager in 3D');await s.foto('spieltest2_lager_3d.jpg');arten=await g.evaluate("[...document.querySelectorAll('.berg3d .ort')].map(e=>e.className+' '+e.textContent)");print('     ',[a for a in arten if 'eigen' in a or 'depot' in a or 'geplant' in a])
    ok(any('art-eigen' in a for a in arten),'die eigenen Lager stehen in der 3D-Karte');ok(await g.locator('.seilmuster').count()==1,'die Fixseile sind zu sehen und stehen in der Legende')
    await s.klick(merk='zeichnen',nach='linie');await s.berg();await g.wait_for_timeout(800);await s.pruefe('Lager in der Wand von vorn');await s.foto('spieltest2_lager_wand.jpg');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def everest(neu,ok,ordner):
    """Punkt 15: Am Berg mit wenigen Wegpunkten planen, Gefahr als Zone, links oder rechts herum."""
    s=await neu(1600,900,.5);g=s.g;await zur_route(s,'Everest','South Col');await zeit(s,'Karte');await s.klick(merk='zeichnen',nach='linie');await s.berg();await g.wait_for_timeout(500);await s.pruefe('Everest, Malen leer');await s.foto('spieltest2_everest_leer.jpg')
    ok(not await g.evaluate('Berg3D.ansicht.S.vorn') and await g.evaluate('Berg3D.ansicht.S.zustand')==4,'am Everest plant man am Berg, ohne einzelne Felder')
    l=await g.evaluate("Berg3D.ansicht.S.routen.find(x=>/EVEREST/.test(x.ziel)&&(x.name.includes('South Col')||x.name.includes('Südsattel'))).felder");n=0
    for teil in(0,.3,.5,.68,.85,1):
        k=int(teil*(len(l)-1))
        for d in range(12):      # ist das Feld verdeckt, eins daneben
            j=max(0,min(len(l)-1,k+(d+1)//2*(1 if d%2 else -1)))
            if await klick_feld(s,l[j]):n+=1;break
        if await g.locator('[data-merk=mitten_durch]').count():
            if n<3:await s.pruefe('Zone angeklickt')
            await s.klick(merk='mitten_durch');await s.berg()
    da=await felder(s);ok(n>=5 and len(da)>50,f'Everest: {n} Klicks, {await kopf(s)}');await s.pruefe('Everest gemalt');await s.foto('spieltest2_everest_wegpunkte.jpg');await zeit(s,'Everest gemalt')
    if await g.locator('[data-merk=fertig]').count():await s.klick(merk='fertig');await s.berg();ok(await g.locator('[data-merk=fertig]').count()==0,'die Figur macht den Rest bis zum Gipfel')
    # eine Zone auf der Linie anklicken und links herum gehen
    p=await g.evaluate("(()=>{const A=Berg3D.ansicht,S=A.S,l=S.route.felder,b=document.querySelector('.berg3d .bild').getBoundingClientRect();const aus=[],da=new Set(l),fl=S.zonen.filter(z=>z.felder.some(f=>da.has(f))).flatMap(z=>z.felder);for(const f of fl){const p=A.ort(f);if(!p||p[2]||p[0]<20||p[1]<80||p[0]>b.width-20||p[1]>b.height-20)continue;const t=A.tippe(p[0],p[1]);if(t&&S.zoneVon.has(t.id)&&aus.length<30)aus.push([b.x+p[0],b.y+p[1]])}return aus})()");gut=False
    for x,y in p[::3]:
        await g.mouse.click(x,y);await g.wait_for_timeout(500);await s.berg()
        if await g.locator('[data-merk^=seitenweg]').count():
            gut=True;await s.pruefe('Zone mit zwei Wegen');await s.foto('spieltest2_everest_zone.jpg');vor=await felder(s);await s.klick(css='[data-merk^=seitenweg] >> nth=0');await s.berg();ok(await felder(s)!=vor,'außen herum ändert die Linie');await s.foto('spieltest2_everest_links.jpg');break
        if await g.locator('[data-merk=zone_zu]').count():await s.klick(merk='zone_zu')
    ok(gut,f'ein Klick auf eine Zone zeigt links und rechts herum ({len(p)} Stellen von Zonen auf der Linie sind zu sehen)')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

MALEN=[('malen_muster',muster),('malen_elcap',el_cap),('malen_halfdome',half_dome),('malen_eiger',eiger),('malen_kamera',kamera),('malen_rand_alpstein',rand('Alpstein','alpstein')),('malen_rand_everest',rand('Everest','everest')),('malen_rand_denali',rand('Denali','denali')),('malen_gipfel',gipfel),('malen_lager',lager),('malen_everest',everest)]
