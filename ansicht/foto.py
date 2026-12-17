"""Bildschirmfotos der Ansicht: python3 ansicht/foto.py  (legt Bilder nach /tmp/fotos/, Server muss laufen)"""
import sys,os,json,asyncio
from playwright.async_api import async_playwright
BILDER=json.loads(sys.argv[1]) if len(sys.argv)>1 else [dict(name='start')]
async def main():
    os.makedirs('/tmp/fotos',exist_ok=True)
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        for B in BILDER:
            pg=await b.new_page(viewport=dict(width=B.get('w',1400),height=B.get('h',860)));log=[]
            pg.on('console',lambda m:log.append(m.text) if m.type in('error','warning') else None);pg.on('pageerror',lambda e:log.append('FEHLER '+str(e)))
            await pg.goto('http://127.0.0.1:8765/index.html?foto=1&massiv=%d'%B.get('massiv',9));await pg.wait_for_function('window.MM&&MM.S.bereit',timeout=180000)
            if B.get('js'):await pg.evaluate(B['js'])
            r=await pg.evaluate('MM.bild()');
            if B.get('js2'):
                await pg.evaluate(B['js2']);r=await pg.evaluate('MM.bild()')
            await pg.screenshot(path='/tmp/fotos/%s.png'%B['name']);print(B['name'],r,[l[:300] for l in log[:6]],flush=True);await pg.close()
        await b.close()
asyncio.run(main())
