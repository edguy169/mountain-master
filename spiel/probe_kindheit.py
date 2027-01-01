"""Die Kindheit in der echten Oberfläche (WM-KIND): spielt die festen Touren so, wie der Mentor es zeigt, und macht von jedem Schritt ein Bild.
Aufruf: python3 spiel/probe_oberflaeche.py --nur kindheit --fotos ORDNER, dazu in der Umgebung KIND_REGION (0 bis 6), KIND_BIS (Alter), KIND_AB (vorher überspringen), KIND_SPRACHE (en, de) und KIND_GROESSE (1920x1080)"""
import os,sys
if any("kindheit" in a for a in sys.argv):os.environ["MM_KARRIERE"]="1"      # New career steht erst im Menü, wenn der World Mode fertig ist

RING="""()=>{const b=window.__bild,A=Berg3D.ansicht,F=A.S.F,c=document.querySelector('#ansicht canvas.gl,.bergfeld canvas.gl')||document.querySelector('canvas.gl');if(!b||!b.ringe.length)return null;
const r=c.getBoundingClientRect(),weg=new Set(b.marken.filter(m=>m.nr<0).map(m=>m.feld)),l=[];for(const f of b.ringe){if(weg.has(f))continue;const v=A.kam.position.clone().set(F.x[f],F.z[f],F.y[f]).project(A.kam);l.push([r.left+(v.x*.5+.5)*r.width,r.top+(-v.y*.5+.5)*r.height,F.z[f]])}
l.sort((a,b)=>b[2]-a[2]);return l}"""
async def zeichne(s,g,ok):
    """Klickt das höchste Feld neben dem Ende der Linie wirklich mit der Maus an."""
    for x,y,_ in await g.evaluate(RING) or []:
        await g.mouse.click(x,y);await g.wait_for_timeout(500)
        if await g.locator('[data-merk="undo"].leuchtet').count():await s.klick(merk='undo');continue
        if await g.locator('[data-merk="fertig"]').count():ok(True,'ein Feld dazugezeichnet');return
    ok(False,'kein Feld ließ sich anklicken')

async def kindheit(neu,ok,ordner):
    region=int(os.environ.get('KIND_REGION','0'));bis=int(os.environ.get('KIND_BIS','18'));ab=int(os.environ.get('KIND_AB','0'));deutsch=os.environ.get('KIND_SPRACHE','en')=='de';w,h=map(int,os.environ.get('KIND_GROESSE','1920x1080').split('x'));alle=os.environ.get('KIND_ALLE')=='1'
    from probe_ablauf import sprache
    s=await neu(w,h);g=s.g;n=0;kurz=f'{"de" if deutsch else "en"}_{w}';await sprache(s,deutsch);await g.evaluate("Bruecke.auf('berg3d','bild',d=>{window.__bild=d})")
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
        if x=='talent':
            for _ in range(12):
                if 'Elite' in await g.evaluate('document.querySelector("[data-merk=talent1]").closest(".zeile").innerText'):break
                await s.klick(merk='talent1')
        await s.irgendwohin(css='.fuss .haupt')
    alter=0;eigene=0;oft=0;zuviel=0
    while True:
        x=await seite()
        if x=='kindheit':
            alter=int(''.join(c for c in await s.text('.kopf h1') if c.isdigit()) or 0)
            if alter>bis:break
            tour=await g.locator('.auslassen[data-merk=antwort1]').count()
            if alter>=ab:await bild(f'{alter}_geschichte')
            if await g.locator('.wochenplan').count():
                for i in range(19):await s.klick(merk=('fels','ausdauer','kraft','fels','eis')[i%5]+'1')
                if alter>=ab:await bild(f'{alter}_plan')
                await s.irgendwohin(merk='antwort0');continue
            if await g.locator('[data-merk=eigene]').count() and alter>=ab and eigene<1:eigene+=1;await s.irgendwohin(merk='eigene');continue
            text=await s.text('.erzaehlt');oft_hier=await g.locator('[data-merk=eigene]').count()>0
            if not tour and alter>18 or await g.locator('.erzaehlt .ergebniszeile').count():break
            await s.irgendwohin(merk='antwort1' if tour and alter<ab else 'antwort2' if oft_hier else 'antwort0')
        elif x=='berg':
            if await g.locator('.moeglich:not([disabled])').count()==0:
                await s.berg();await bild(f'{alter}_drehen');r=await g.locator('#ansicht canvas.gl').bounding_box();await g.mouse.move(r['x']+r['width']/2,r['y']+r['height']/2);await g.mouse.down();await g.mouse.move(r['x']+r['width']/2+120,r['y']+r['height']/2,steps=4);await g.mouse.up()
                await g.wait_for_function('!!document.querySelector(".moeglich:not([disabled])")',timeout=60000);ok(True,'die Karte ist gedreht');continue
            await bild(f'{alter}_berg');await s.irgendwohin(css='.moeglich:not([disabled])')
        elif x=='expedition':await bild(f'{alter}_tour');await s.irgendwohin(css='.papier.jetzt .tinte >> nth=0')
        elif x=='ziel':
            zuviel+=1;await bild(f'{alter}_ziel');
            for z in('berg1','route1'):
                if await g.locator(f'[data-merk={z}]').is_enabled():await s.klick(merk=z)
            await bild(f'{alter}_ziel_anders');await s.irgendwohin(css='.ziel .fuss .haupt')
        elif x=='packliste' and await g.locator('.lehrblatt .sagt').count() and not await g.locator('.leuchtet').count():await bild(f'{alter}_zu_lang');await s.irgendwohin(css='.packen .fuss .gross >> nth=1')
        elif x=='packliste':
            await bild(f'{alter}_packen');await s.klick(css='#pack0 .teil >> nth=0');await s.klick(css='.kasten.pack >> nth=1');await bild(f'{alter}_gepackt');await s.irgendwohin(css='.packen .fuss .haupt' if await g.locator('.packen .fuss .haupt').count() else '.packen .fuss .gross >> nth=1')      # zu lang für die Ferien: zurück und etwas Kürzeres
        elif x=='linie' and await g.locator('#vorschlaege').count():
            await s.berg();await bild(f'{alter}_neue_route');await s.irgendwohin(merk='planen')
        elif x=='linie':
            await s.berg();await bild(f'{alter}_linie');await s.klick(merk='loeschen');await g.wait_for_timeout(400);await bild(f'{alter}_linie_weg')
            await zeichne(s,g,ok);await bild(f'{alter}_linie_gezeichnet');await s.klick(merk='fertig');await g.wait_for_timeout(400);await bild(f'{alter}_linie_fertig');await s.irgendwohin(merk='planen')
        elif x=='bericht':await bild(f'{alter}_bericht');await s.irgendwohin(css='.fuss .haupt')
        else:ok(False,'unbekannte Seite '+str(x));break
        ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]));s.fehler.clear()
    await g.close()

KINDHEIT=[('kindheit',kindheit)]
