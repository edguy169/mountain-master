import asyncio,json,sys
from playwright.async_api import async_playwright
r=[x for x in json.load(open('/home/claude/mountain-master/massive/massiv_09_yosemite/routen.json')) if x['name']=='The Nose'][0]
W,H=1666,1632
aus="document.querySelectorAll('.leiste,#karte,#liste,#summe,#quellen,#lade,#schild,.ort').forEach(e=>e.style.setProperty('display','none','important'));"
pr="""(Q)=>{const k=MM.kam;k.updateMatrixWorld();const m=k.matrixWorldInverse.elements,q=k.projectionMatrix.elements;return Q.map(([x,y,z])=>{const v=[x,z,y,1],u=[0,1,2,3].map(r=>m[r]*v[0]+m[r+4]*v[1]+m[r+8]*v[2]+m[r+12]),w=[0,1,2,3].map(r=>q[r]*u[0]+q[r+4]*u[1]+q[r+8]*u[2]+q[r+12]*u[3]);return [(w[0]/w[3]+1)/2*%d,(1-w[1]/w[3])/2*%d]})}"""%(W,H)
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        pg=await b.new_page(viewport=dict(width=W,height=H));await pg.goto('http://127.0.0.1:8765/index.html?foto=1&massiv=9');await pg.wait_for_function('window.MM&&MM.S.bereit',timeout=180000)
        out={}
        for n,bl in json.loads(sys.argv[1]).items():
            await pg.evaluate(f"MM.zustand(2);MM.route('The Nose');MM.blick({','.join(map(str,bl))});");await pg.evaluate('MM.bild()');await pg.evaluate(aus)
            out[n]=dict(linie=await pg.evaluate(pr,r['linie']),orte=[[w['name'],w['z'],*q] for w,q in zip(r['wegpunkte'],await pg.evaluate(pr,[[w['x'],w['y'],w['z']] for w in r['wegpunkte']]))])
            await pg.screenshot(path=f'/tmp/fotos/{n}.png')
        json.dump(out,open('/tmp/fotos/amberg.json','w'));await b.close()
asyncio.run(main())
