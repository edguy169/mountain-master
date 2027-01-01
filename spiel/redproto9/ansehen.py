"""Prüfer 9: die Wege, die knoepfe.py nicht zurückgegangen ist: öffnen, zurück oder abbrechen, Stand vergleichen.
Dazu: drücken, während gerechnet wird."""
import sys,os,asyncio,subprocess,tempfile,shutil,re
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A
from playwright.async_api import async_playwright
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def stand_von(lage):
            s=await fe.neu('1');await lage(s);await fe.ruhe();t=await fe.speicher();d=tempfile.mkdtemp();f=d+'/'+os.path.basename(A.stand(fe.ordner));open(f,'w').write(t);return f
        async def laden(f):
            d=tempfile.mkdtemp(prefix='r9a_');shutil.copy(f,d);s=await fe.neu('1',ordner=d);await s.klick(css='[data-merk=laden]');await fe.ruhe();return s
        async def druck(sel):
            k=fe.g.locator(sel).first;await k.click(timeout=15000);await fe.ruhe()
        async def zurueck(seite):
            for _ in range(4):
                x=await fe.sehen()
                if x['seite']==seite and not x['ueber']:return True
                m=[k['merk'] for k in x['knoepfe'] if not k['aus']]
                if x['ueber']:
                    c=fe.g.locator('#ueber button',has_text=re.compile('^(Cancel|Back)$'))
                    if not await c.count():c=fe.g.locator('#ueber .kreuz')
                    await c.first.click(timeout=8000)
                elif 'zurueck' in m:await druck('[data-merk=zurueck]')
                elif await fe.g.locator('#seite .seil .weiter, #seite button:text-is("Back")').count():await fe.g.locator('#seite .seil .weiter, #seite button:text-is("Back")').first.click()
                else:
                    nav=[n for n in m if n in('nav'+seite,'navexpedition','navberg')]
                    if not nav:return False
                    await druck(f'[data-merk={nav[0]}]')
                await fe.ruhe()
            return False
        async def pruefe(name,f,*wege):
            await laden(f);start=(await fe.sehen())['seite'];u=await fe.speicher()
            try:
                weg=[]
                for sel in wege:
                    await druck(sel);x=await fe.sehen();weg.append(x['seite']+('+Fenster' if x['ueber'] else ''))
                ok=await zurueck(start);t=await fe.speicher()
                print(f'ANSEHEN {name}: über {weg}, zurück {ok}, Stand',('gleich' if not K.gleich(u,t) else 'GEÄNDERT '+str(K.gleich(u,t)[:3])),flush=True)
            except Exception as e:print(f'ANSEHEN {name}: nicht erreicht {type(e).__name__} {str(e)[:150]}',flush=True)
        klein=await stand_von(lambda s:A.losgehen(s,2,5,9,frei=True))
        await pruefe('Vorräte All',klein,'#seite .weiter:has-text("All")')
        await pruefe('Ausrüstung ändern aus Planung',klein,'[data-merk=navplanung]','[data-merk=ausruestung]')
        await pruefe('Morgen öffnen, Abbrechen',klein,'[data-merk=gruppe0]')
        await pruefe('Morgen öffnen, andere Aufgabe, Abbrechen',klein,'[data-merk=gruppe0]','#ueber button:has-text("Talk to someone")')
        for m in ['[data-merk=navplanung]']:
            await laden(klein);await druck(m);x=await fe.sehen();aend=[k['merk'] for k in x['knoepfe'] if k['merk'] and not k['aus']]
            print('Planung Knöpfe',aend,flush=True)
            for a in [a for a in aend if a not in('navexpedition','navplanung','ich','menue','zurueck','absagen','route','ausruestung')]:
                await pruefe('Planung '+a,klein,m,f'[data-merk={a}]')
        eins=await stand_von(lambda s:A.losgehen(s,frei=True))
        async def amberg(s):await A.losgehen(s,frei=True);await s.klick(merk='jetzt0_0',nach='berg')
        berg=await stand_von(amberg)
        await pruefe('Rucksäcke am Berg',berg,'#seite .weiter:has-text("Backpacks")')
        await pruefe('Beenden, Rückfrage, Zurück',eins,'[data-merk=menue]','#ueber button:has-text("Quit")')
        # Drücken, während gerechnet wird
        for erst,dann in [('[data-merk=ereignis]','[data-merk=navplanung]'),('[data-merk=woche]','[data-merk=menue]'),('[data-merk=ereignis]','[data-merk=tag]')]:
            s=await laden(klein);fe.post.clear()
            x=await fe.g.locator(erst).bounding_box();y=await fe.g.locator(dann).bounding_box()
            await fe.g.mouse.click(x['x']+5,x['y']+5);await fe.g.mouse.click(y['x']+5,y['y']+5);await fe.ruhe();await fe.g.wait_for_timeout(1500);await fe.ruhe()
            z=await fe.sehen()
            print('WÄHREND',erst,'dann',dann,'->',z['seite'],z['ueber'],[f"{q.get('seite')}/{q.get('art')}" for q in fe.post],z['text'][:120].replace('\n',' / '),'Fehler',fe.fehler[:2],flush=True)
        await fe.zu();await b.close()
asyncio.run(main())
