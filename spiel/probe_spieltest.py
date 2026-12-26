"""Die Tour des Auftraggebers über die Oberfläche (SPIELTEST-1): The Nose allein mit Lagern, November 1968. Macht die Bilder für den Bericht.
python3 spiel/probe_oberflaeche.py --nur spieltest"""

async def wert(s,zeile):return await s.g.evaluate("z=>{const e=document.querySelector(`[data-merk=\"${z}1\"]`);return e?e.closest('.zeile').querySelector('.wert').innerText.trim():''}",zeile)
async def bis(s,zeile,gut):
    for _ in range(80):
        if gut(await wert(s,zeile)):return
        await s.klick(merk=zeile+'1')
    raise Exception(f'{zeile} geht nicht auf den Wert, steht auf {await wert(s,zeile)}')
async def zum_ziel(s,gegend,route,jahr,monat,stil,frei):
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(merk='gebiet_liste',nach='gegend')
    await s.g.evaluate("w=>{const e=document.querySelector('[data-merk=suche]');e.value=w;e.dispatchEvent(new Event('input'))}",gegend);await s.klick(css='.gegend >> nth=0',nach='ziel')
    await bis(s,'jahr',lambda w:w==str(jahr));await bis(s,'monat',lambda w:w==monat);await bis(s,'route',lambda w:route in w);await bis(s,'stil',lambda w:w==stil);await bis(s,'frei',lambda w:w==frei)
async def wo(s):return await s.g.evaluate('document.body.getAttribute("data-steht")||""')

async def spieltest(neu,ok,ordner):
    s=await neu(1600,900,0);g=s.g
    await zum_ziel(s,'El Capitan','Nose',1968,'November','On our own','Yes');await s.foto('spieltest_route.jpg')
    await s.klick(css='.fuss .haupt',nach='team')
    while await g.locator('[data-merk=weg1]').count():await s.klick(merk='weg1')
    await s.klick(css='.fuss .haupt',nach='packliste');await s.pruefe('Packliste');await s.foto('spieltest_packliste.jpg')
    ok('packed this' in await s.text('.packsatz'),'die Packliste sagt, wer gepackt hat');await g.locator('.teil',has_text='Nylon rope').first.hover();ok('rappel' in await s.text('.packsatz'),'zeigt man auf das Seil, steht dort, wofür es ist')
    ok(await g.locator('.packlager .zeile2').count()>0,'was für die Lager bereitliegt, steht da')
    await g.locator('.teil',has_text='Nylon rope').first.click();await s.klick(css='.pack >> nth=1');ok('Nylon rope' in await s.text('.packfehlt'),'das Seil fehlt, wenn es unten bleibt');await s.pruefe('Packliste ohne Seil');await s.foto('spieltest_packliste_fehlt.jpg')
    await s.klick(css='.fuss button >> nth=0');ok(await g.locator('.packfehlt').count()==0,'neu gepackt fehlt nichts')
    await s.klick(css='.fuss .haupt',nach='expedition');await s.pruefe('Expedition, Tag 1');await s.foto('spieltest_tag1.jpg')
    ok(len((await s.text('.jetzt')).split())>12,'unter „Was jetzt?“ steht ein Grund')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def wand(neu,ok,ordner):
    s=await neu(1600,900,0);g=s.g;await zum_ziel(s,'El Capitan','Nose',1968,'June','On our own','No');await s.klick(css='.fuss .haupt',nach='team')
    while await g.locator('[data-merk=weg1]').count():await s.klick(merk='weg1')
    for _ in range(9):
        if 'Elite' in await s.text('[data-merk=aus_vorlage]'):break
        await s.klick(merk='vorlage1')
    await s.klick(merk='aus_vorlage');await s.klick(css='.fuss .haupt',nach='packliste');await s.klick(css='.fuss .haupt',nach='expedition')
    for tag in range(9):
        if await wo(s)!='expedition':break
        if tag==4:await s.pruefe('Wand mit Seilen');await s.foto('spieltest_wand.jpg')
        await s.klick(merk='tag')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def ohne_route(neu,ok,ordner):
    s=await neu(1600,900,0);g=s.g;await zum_ziel(s,'Eiger','Look at it first',1985,'August','Alpine style','No');await s.pruefe('Ziel ohne Route');await s.foto('spieltest_erst_ansehen.jpg')
    await s.klick(css='.fuss .haupt',nach='team');await s.klick(css='.fuss .haupt',nach='expedition');await s.pruefe('Ausgangspunkt ohne Route');await s.foto('spieltest_ohne_route.jpg')
    ok("haven't chosen" in await s.text('.jetzt'),'dort steht, dass noch keine Route gewählt ist')
    await s.klick(text='Choose a route',nach='route');await g.locator('.route, [data-merk^="ROUTE"], [data-merk^="MM_"]').first.click();await g.evaluate('new Promise(f=>setTimeout(f,400))');await s.foto('spieltest_route_waehlen.jpg')
    await s.klick(merk='planen',nach='packliste');await s.pruefe('Packen für die neue Route');await s.klick(css='.fuss .haupt',nach='expedition');await s.pruefe('mit Route am Ausgangspunkt');await s.foto('spieltest_start.jpg')
    ok(await g.locator('button',has_text='Change the route').count()>0,'die Route lässt sich noch wechseln');await s.klick(css='.vorrat >> nth=1 >> .weiter',nach='planung');await s.pruefe('Planung');await s.foto('spieltest_planung.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
SPIELTEST=[('ohne_route',ohne_route),('spieltest',spieltest),('steile_wand',wand)]
