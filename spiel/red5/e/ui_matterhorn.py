#!/usr/bin/env python3
"""Spielt eine Tour ueber die echte Oberflaeche (Chrome, echter Kern) und drueckt immer das Empfohlene.
Aufruf: MM_KARTEN=... python3 spiel/red5/e/ui_matterhorn.py [--saat N] [--profil N] [--schritte N] [--erkunden]"""
import sys,os,asyncio,tempfile,functools,subprocess,json
SPIEL=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0,SPIEL)
import probe_oberflaeche as P
from playwright.async_api import async_playwright
arg=lambda n,s=None:sys.argv[sys.argv.index(n)+1] if n in sys.argv else s
WAHLEN='''()=>{const u=document.getElementById('ueber'),w=u.hidden?document.getElementById('seite'):u;return [...w.querySelectorAll('button,[data-merk]')].filter(e=>!e.disabled&&e.getClientRects().length).map((e,i)=>[e.getAttribute('data-merk')||'',e.className||'',e.textContent.trim().slice(0,90)])}'''
TEXT='''()=>{const u=document.getElementById('ueber'),w=u.hidden?document.getElementById('seite'):u;const b=[...document.querySelectorAll('#seite .berg3d, #seite .berg3d-wartet')];b.forEach(e=>e.style.display='none');const t=w.innerText;b.forEach(e=>e.style.display='');return [document.body.getAttribute('data-steht'),t]}'''

async def main():
    tmp=tempfile.mkdtemp();P.SAAT=arg('--saat','1')
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        kern=P.Kern();await kern.start(tmp+'/u')
        g=await b.new_page(viewport=dict(width=1600,height=900))
        await g.expose_function('__anKern',lambda n:kern.an(n))
        await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
        kern.seiten=[g];await g.add_init_script(P.__dict__.get('KEIN','')+'window.addEventListener("load",()=>{const t=setInterval(()=>{if(window.Berg3D&&Berg3D.ansicht){Berg3D.ansicht.R.render=()=>{};clearInterval(t)}},20)})');await g.goto(adr+'spiel/oberflaeche/index.html');s=P.Seite(g,kern);await s.steht('start')
        skript=[a for a in sys.argv[1:]]
        # Befehle von der Standardeingabe: z (Text und Knoepfe zeigen), k MERK, c CSS, n N (N-mal das Empfohlene)
        for zeile in sys.stdin.read().split('\n'):
            if not zeile.strip():continue
            was,_,rest=zeile.partition(' ')
            try:
                if was=='z':
                    seite,t=await g.evaluate(TEXT);print(f'--- {seite}\n{t}');print(await g.evaluate(WAHLEN))
                elif was=='t':
                    seite,t=await g.evaluate(TEXT);print(f'--- {seite}\n{t}')
                elif was in('k','c'):
                    sel=f'[data-merk="{rest}"]' if was=='k' else rest
                    await g.evaluate('document.body.removeAttribute("data-steht")');await g.locator(sel).last.click(timeout=30000)
                    await g.evaluate(P.RUHE);await g.wait_for_timeout(150);await g.wait_for_function('document.body.getAttribute("data-steht")',timeout=180000)
                elif was=='n':
                    for i in range(int(rest)):
                        seite,t=await g.evaluate(TEXT);w=await g.evaluate(WAHLEN)
                        if seite!='berg':print(f'--- {seite}\n{t}');print(w[:14]);break
                        z=t.split('\n');kopf=' | '.join(z[4:7]);a=z.index('Skip to the end')+1 if 'Skip to the end' in z else 7
                        e=next((j for j,x in enumerate(z) if x in('Rope team','Team')),len(z))
                        print(f'[{i}] {kopf}\n      '+' / '.join(x for x in z[a:e] if x))
                        wahl=[x for x in w if x[0].startswith('wahl')];weiter=[x for x in wahl if 'rat' in x[1] or 'empf' in x[1] or 'haupt' in x[1]] or wahl
                        if not wahl:print(w);break
                        if len(wahl)>1:print('      Wahlen:',[(x[1],x[2]) for x in wahl],'-> nehme',weiter[0][2])
                        await g.evaluate('document.body.removeAttribute("data-steht")');await g.locator(f'[data-merk="{weiter[0][0]}"]').last.click(timeout=30000)
                        await g.evaluate(P.RUHE);await g.wait_for_timeout(120);await g.wait_for_function('document.body.getAttribute("data-steht")',timeout=180000)
                elif was=='w':
                    await s.waehle(rest)
            except Exception as e:print('!!',zeile,str(e)[:300])
        await kern.ende();await b.close();sv.kill()
asyncio.run(main())
