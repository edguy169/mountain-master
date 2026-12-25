"""Die Kindheit in der echten Oberfläche (WM-KIND): spielt die festen Touren so, wie der Mentor es zeigt, und macht von jedem Schritt ein Bild.
Aufruf: python3 spiel/probe_oberflaeche.py --nur kindheit --fotos ORDNER, dazu in der Umgebung KIND_REGION (0 bis 6), KIND_BIS (Alter), KIND_AB (vorher überspringen), KIND_SPRACHE (en, de) und KIND_GROESSE (1920x1080)"""
import os

async def kindheit(neu,ok,ordner):
    region=int(os.environ.get('KIND_REGION','0'));bis=int(os.environ.get('KIND_BIS','18'));ab=int(os.environ.get('KIND_AB','0'));deutsch=os.environ.get('KIND_SPRACHE','en')=='de';w,h=map(int,os.environ.get('KIND_GROESSE','1920x1080').split('x'));alle=os.environ.get('KIND_ALLE')=='1'
    from probe_ablauf import sprache
    s=await neu(w,h);g=s.g;n=0;kurz=f'{"de" if deutsch else "en"}_{w}';await sprache(s,deutsch)
    async def seite():return await g.evaluate('document.body.getAttribute("data-steht")')
    async def bild(name):
        nonlocal n
        n+=1;await s.pruefe(f'{n} {name}');await s.foto(f'kind_{region}_{n:03d}_{name}_{kurz}.jpg')
    if alle:await bild('start')
    await s.klick(merk='karriere',nach='karriere')
    if alle:await bild('karriere')
    await s.klick(merk='kindheit',nach='heimat')
    for _ in range(region):await s.klick(merk='region1')
    for x in('heimat','aussehen','talent','charakter'):
        if alle:await bild(x)
        await s.irgendwohin(css='.fuss .haupt')
    alter=0
    while True:
        x=await seite()
        if x=='kindheit':
            alter=int(''.join(c for c in await s.text('.kopf h1') if c.isdigit()) or 0)
            if alter>bis:break
            tour=await g.locator('.auslassen[data-merk=antwort1]').count()
            if alter>=ab:await bild(f'{alter}_geschichte')
            await s.irgendwohin(merk='antwort1' if tour and alter<ab else 'antwort0')
        elif x=='berg':
            if await g.locator('.moeglich:not([disabled])').count()==0:
                await s.berg();await bild(f'{alter}_drehen');r=await g.locator('#ansicht canvas.gl').bounding_box();await g.mouse.move(r['x']+r['width']/2,r['y']+r['height']/2);await g.mouse.down();await g.mouse.move(r['x']+r['width']/2+120,r['y']+r['height']/2,steps=4);await g.mouse.up()
                await g.wait_for_function('!!document.querySelector(".moeglich:not([disabled])")',timeout=60000);ok(True,'die Karte ist gedreht');continue
            await bild(f'{alter}_berg');await s.irgendwohin(css='.moeglich:not([disabled])')
        elif x=='bericht':await bild(f'{alter}_bericht');await s.irgendwohin(css='.fuss .haupt')
        else:ok(False,'unbekannte Seite '+str(x));break
        ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]));s.fehler.clear()
    await g.close()

KINDHEIT=[('kindheit',kindheit)]
