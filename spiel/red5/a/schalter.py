"""RED5-A. Drückt jeden Pfeil auf den Aufbauseiten einmal und prüft, ob sich der Bildschirm ändert. Läuft im Treiber (treiber.py)."""
import json as J
JS="()=>document.body.innerText+'|'+[...document.querySelectorAll('[aria-pressed],.an,.gewaehlt,[aria-current]')].map(e=>e.outerHTML.slice(0,120)).join()"
erg={"klicks":0,"ohne":[]}
async def stand(): return await G["g"].evaluate(JS)
async def merks(): return await G["g"].evaluate("()=>[...document.querySelectorAll('[data-merk]')].filter(e=>e.getClientRects().length&&!e.disabled).map(e=>e.dataset.merk)")
async def seite(): return await G["g"].evaluate("()=>document.body.getAttribute('data-steht')")
async def feg(wo):
    for m in await merks():
        if not re.search(r'-?1$',m) or m.startswith('profil') or m.startswith('weg'): continue
        if m not in await merks(): continue
        vor=await stand(); await c(m); await ruhe(); nach=await stand(); erg["klicks"]+=1
        if vor==nach: erg["ohne"].append((wo,m,await seite()))
for art in range(3):
    await neu('sweep%d'%art,130+art)
    await c("neue_tour");await ruhe()
    for i in range(art): await c("art1");await ruhe()
    print(art,await seite(),await merks())
    await feg("art%d %s"%(art,await seite()))
    for schritt in range(3):
        m=await merks()
        w="Next" if "Next" in m else ("planen" if "planen" in m else None)
        if not w: break
        await c(w);await ruhe();print(' ',await seite(),(await merks())[:40])
        await feg("art%d %s"%(art,await seite()))
print(erg["klicks"],len(erg["ohne"]))
for o in erg["ohne"]: print(o)
