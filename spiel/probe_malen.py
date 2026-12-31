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

MALEN=[('malen_muster',muster)]
