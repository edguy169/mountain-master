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
async def male(s,route,schritt=5,von=0,bis=None):
    """Malt die Linie einer bekannten Route Punkt für Punkt nach, ohne die Kamera selbst zu bewegen: der Blick muss von allein mitwandern."""
    l=await s.g.evaluate("r=>Berg3D.ansicht.S.routen.find(x=>x.name.includes(r)&&x.felder.length>1).felder",route);l=l[von:bis];gut=fehl=0;k=0
    while k<len(l):
        if await klick_feld(s,l[k]):gut+=1;k=len(l)-1 if k<len(l)-1<k+schritt else k+schritt
        else:fehl+=1;k+=1
    return l,gut,fehl
async def kopf(s):return await s.text('.werte .kastenkopf .leise >> nth=-1')

async def wand_malen(s,ok,name,route,bild):
    """In der Wand von vorn vom Fuß bis oben, dann dasselbe am Berg in 3D."""
    g=s.g
    await s.klick(merk='zeichnen',nach='linie');await s.berg();await g.wait_for_timeout(1500);await s.pruefe(name+', Malen leer')
    ok(await g.evaluate('Berg3D.ansicht.S.vorn'),name+': beim Malen ist die Wand von vorn gleich offen');await s.foto(f'spieltest2_{bild}_wand_leer.jpg')
    l,gut,fehl=await male(s,route,bis=24);await s.foto(f'spieltest2_{bild}_wand_mitte.jpg');await zeit(s,'erste Punkte')
    l,gut2,fehl2=await male(s,route,von=24);da=await felder(s);ok(gut+gut2>4 and l[-1] in da,f'{name}: in der Wand von vorn {gut+gut2} Klicks bis oben, {fehl+fehl2} Felder lagen verdeckt oder am Rand, {await kopf(s)}');await s.pruefe(name+', Wand gemalt');await s.foto(f'spieltest2_{bild}_wand_oben.jpg');await zeit(s,'Wand')
    await s.klick(merk='loeschen');await s.klick(css='.steuer .knopfreihe button >> nth=0');await s.berg()
    await s.foto(f'spieltest2_{bild}_3d_leer.jpg');l,gut,fehl=await male(s,route,bis=30);await s.foto(f'spieltest2_{bild}_3d_mitte.jpg')
    l,gut2,fehl2=await male(s,route,von=30);da=await felder(s);ok(gut+gut2>4 and any(f in da for f in l[-4:]),f'{name}: am Berg {gut+gut2} Klicks bis oben, {fehl+fehl2} Felder nicht zu treffen, {await kopf(s)}');await s.pruefe(name+', am Berg gemalt');await s.foto(f'spieltest2_{bild}_3d_oben.jpg');await zeit(s,'am Berg')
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

MALEN=[('malen_muster',muster),('malen_elcap',el_cap),('malen_halfdome',half_dome),('malen_eiger',eiger),('malen_kamera',kamera),('malen_rand_alpstein',rand('Alpstein','alpstein')),('malen_rand_everest',rand('Everest','everest')),('malen_rand_denali',rand('Denali','denali'))]
