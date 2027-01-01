"""Prüfer 9: die restlichen Knöpfe gezielt. Tragtiere und Packzeilen (Aconcagua), Lager in der Zeichnung setzen, Beenden, Menüzeichen."""
import sys,os,asyncio,subprocess,json,collections
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A
from probe_spieltest import zum_ziel
from playwright.async_api import async_playwright
AUS=K.R9+'/rest';os.makedirs(AUS,exist_ok=True);os.makedirs(K.R9+'/posts',exist_ok=True)
z=collections.Counter();alt=P.Kern.an
def an(s,n):
    try:q=json.loads(n) if isinstance(n,str) else n;z[f"{q.get('seite')}/{q.get('art')}"]+=1
    except Exception:pass
    json.dump(z,open(f'{K.R9}/posts/rest.json','w'));return alt(s,n)
P.Kern.an=an
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def bild(n):
            x=await fe.sehen();await fe.g.screenshot(path=f'{AUS}/{n}.jpg',type='jpeg',quality=75);aus=await fe.g.evaluate(P.PRUEF);print('==',n,x['seite'],x['ueber'],aus[:4],flush=True);return x
        async def klick(sel,n=0):await fe.g.locator(sel).nth(n).click(timeout=20000);await fe.ruhe()
        async def teil(name,f):
            try:await f()
            except Exception as e:print('NICHT ERREICHT',name,str(e)[:300],flush=True)
        async def tiere():
            s=await fe.neu('1');await zum_ziel(s,'Aconcagua','',1985,'January','Camps and fixed ropes','No');await bild('acon_ziel');await s.klick(css='.fuss .haupt',nach='team')
            for _ in range(5):
                if await fe.g.locator('.mitglied').count()<6:await klick('.dazu .gross >> nth=1')
            await s.klick(css='.fuss .haupt',nach='packliste');x=await bild('acon_pack');print(x['text'][-900:].replace('\n',' / '))
            t=fe.g.locator('#tragtiere button:not([disabled])')
            print('Tragtierknöpfe',await t.count())
            if await t.count():
                vor=await fe.g.locator('#tragtiere').first.inner_text();await t.first.click();await fe.ruhe();nach=await fe.g.locator('#tragtiere').first.inner_text();print('TIER',vor.replace('\n',' '),'>',nach.replace('\n',' '));await bild('acon_tier')
            pf=fe.g.locator('#seite .zeile button.pfeil:not([disabled]), #seite [data-merk$="1"].pfeil:not([disabled])')
            print('Pfeile an Zeilen',await pf.count(),[await pf.nth(i).get_attribute('data-merk') for i in range(min(8,await pf.count()))])
            if await pf.count():
                await pf.last.click();await fe.ruhe();await bild('acon_zeile')
                wert=fe.g.locator('#seite .zeile button.wert, #seite [data-merk$="_liste"]')
                print('Listen',await wert.count())
                if await wert.count():await wert.first.click();await fe.ruhe();await bild('acon_liste');e=fe.g.locator('.klappliste button');print('Einträge',await e.count());await e.last.click();await fe.ruhe();await bild('acon_liste_gewaehlt')
            await klick('.fuss .haupt');await fe.g.wait_for_timeout(1500);await fe.ruhe()
        async def lager():
            s=await fe.neu('1');await A.losgehen(s,2,5,9,frei=True);await s.klick(merk='navplanung',nach='planung');await klick('[data-merk=lager]');x=await bild('lager_wahl')
            w=fe.g.locator('.waehlbar');print('wählbar',await w.count())
            if await w.count():
                await w.first.click();await fe.ruhe();y=await bild('lager_gesetzt');a,b_=x['text'].split('\n'),y['text'].split('\n');print('neu',[q for q in b_ if q not in a][:5],'weg',[q for q in a if q not in b_][:5])
        async def ende():
            s=await fe.neu('1');await klick('[data-merk=beenden]');await fe.g.wait_for_timeout(500);await bild('start_beenden')
            s=await fe.neu('1');await A.losgehen(s);await klick('[data-merk=menue]');await bild('menue');await klick('#ueber [data-merk=beenden]');await bild('menue_beenden')
        await teil('tiere',tiere);await teil('lager',lager);await teil('ende',ende)
        print('Fehler',fe.fehler[:5]);await fe.zu();await b.close()
asyncio.run(main())
