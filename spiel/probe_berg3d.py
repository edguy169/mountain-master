"""Was die Probe an der 3D-Ansicht klickt (S6.3). Dieselben Bausteine wie probe_ablauf.py."""
import json,time

async def da(s,seite,sekunden=240):
    """Wartet, bis die 3D-Ansicht auf dieser Seite fertig gezeichnet ist."""
    await s.steht(seite)
    await s.g.wait_for_function('n=>document.body.getAttribute("data-berg")===n',arg=seite,timeout=sekunden*1000)
    await s.g.evaluate('window.Berg3D.ansicht.fertig(300)')

async def versuch(neu,ok,ordner):
    s=await neu(1600,900,.35);g=s.g;t=time.time();z=lambda w:print(f'  {time.time()-t:6.1f} {w}',flush=True)
    await s.klick(css='.start .gross.haupt',nach='ziel')
    await s.klick(merk='in_3d',nach='route');await da(s,'route');z('route')
    await s.pruefe('route');await s.foto('v_route.jpg')
    await s.klick(merk='zeichnen',nach='linie');await da(s,'linie');z('linie');await s.foto('v_linie.jpg');await s.pruefe('linie')
    b=await g.locator('canvas.gl').bounding_box();x,y=b['x']+b['width']*.49,b['y']+b['height']
    await g.mouse.move(x,y*.86);await g.mouse.down();await g.mouse.move(x+20,y*.6,steps=6);await g.mouse.move(x+30,y*.45,steps=5);await g.mouse.up();await g.wait_for_timeout(2500);z('strich')
    await s.foto('v_strich.jpg');await s.pruefe('strich')
    await s.klick(merk='fertig');await g.wait_for_timeout(2500);z('fertig');await s.foto('v_fertig.jpg');await s.pruefe('fertig')
    await s.klick(text='Wall from the front');await g.wait_for_timeout(2500);z('wand');await s.foto('v_wand.jpg')
    print(s.fehler)
async def tour(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;t=time.time();z=lambda w:print(f'  {time.time()-t:6.1f} {w}',flush=True)
    await s.klick(css='.start .gross.haupt',nach='ziel');await s.klick(css='.fuss .haupt',nach='team');await s.klick(css='.fuss .haupt',nach='packliste')
    await s.klick(css='.fuss .haupt',nach='berg');await da(s,'berg');z('berg');await s.foto('t_turm.jpg');await s.pruefe('turm')
    await s.klick(merk='wahl0',nach='berg');await da(s,'berg');await g.wait_for_timeout(5000);z('sturz');await s.foto('t_sturz.jpg');await s.pruefe('sturz')
    await s.klick(merk='umplanen',nach='linie');await da(s,'linie');z('umplanen');await s.foto('t_umplanen.jpg');await s.pruefe('umplanen')
    await s.klick(merk='zurueck',nach='berg');await da(s,'berg')
    await s.klick(merk='spiel2',nach='bericht');await da(s,'bericht');z('bericht');await s.foto('t_bericht.jpg');await s.pruefe('bericht')
    print(s.fehler)
VERSUCH=[('versuch',versuch),('tour',tour)]
