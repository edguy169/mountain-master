"""Prüfer 9: letzte Knöpfe. Name tippen, Liste auf der Packseite, gemerkte Linie weitermachen, bekannte Route beim Umplanen,
Zone anklicken, Wochenplan in der Kindheit."""
import sys,os,asyncio,subprocess,json,collections
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
os.environ['MM_KARRIERE']='1';sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A
from probe_spieltest import zum_ziel
from playwright.async_api import async_playwright
AUS=K.R9+'/rest';os.makedirs(AUS,exist_ok=True)
z=collections.Counter();alt=P.Kern.an
def an(s,n):
    try:q=json.loads(n) if isinstance(n,str) else n;z[f"{q.get('seite')}/{q.get('art')}"]+=1
    except Exception:pass
    json.dump(z,open(f'{K.R9}/posts/rest2.json','w'));return alt(s,n)
P.Kern.an=an
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def bild(n):
            x=await fe.sehen();await fe.g.screenshot(path=f'{AUS}/{n}.jpg',type='jpeg',quality=75);aus=await fe.g.evaluate(P.PRUEF);print('==',n,x['seite'],x['ueber'],aus[:3],flush=True);return x
        async def klick(sel,n=0):await fe.g.locator(sel).nth(n).click(timeout=20000);await fe.ruhe()
        async def teil(name,f):
            try:await f()
            except Exception as e:print('NICHT ERREICHT',name,str(e)[:300],flush=True);await fe.g.screenshot(path=f'{AUS}/x_{name}.jpg',type='jpeg')
        async def name():
            s=await fe.neu('1');await klick('[data-merk=neue_tour]');await klick('.fuss .haupt');await klick('button:has-text("Create new")')
            v=fe.g.locator('[data-merk=vorname]');await v.fill('Anna');await v.blur();await fe.ruhe();x=await bild('name_getippt');print('Karte zeigt Anna',"Anna" in x['text'])
            await v.fill('');await v.blur();await fe.ruhe();x=await bild('name_leer');print(x['text'][:300].replace('\n',' / '),await fe.g.locator('.fuss .haupt').is_enabled())
        async def liste():
            s=await fe.neu('1');await zum_ziel(s,'Everest','',1990,'May','Alpine style','No') if False else None
            await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(merk='gebiet_liste',nach='gegend')
            await fe.g.locator('[data-merk=suche]').fill('Everest');await klick('.gegend')
            from probe_fix13 import nimm,auf_wert
            await nimm(s,'jahr','1990');await nimm(s,'monat','May');await auf_wert(s,'stil','Alpine style');await auf_wert(s,'flaschen','Yes');await s.klick(css='.fuss .haupt',nach='team');await s.klick(merk='aus_vorlage');await s.klick(css='.fuss .haupt',nach='packliste')
            await klick('[data-merk=flaschenplan_liste]');await bild('flaschen_liste');await klick('.klappliste button',0);x=await bild('flaschen_gewaehlt')
        async def linie():
            from probe_berg3d import zum_berg
        async def gemerkt():
            s=await fe.neu('1');await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(merk='in_3d',nach='route');await s.berg();await s.malen(False)
            await s.klick(merk='vorschlagen',nach='linie');await s.klick(merk='merken',nach='route');await s.klick(merk='weiter0',nach='linie');await bild('weiter_gemerkt')
        async def umplanen():
            s=await fe.neu('1');await A.losgehen(s,frei=True);await s.klick(merk='jetzt0_0',nach='berg');await s.klick(merk='umplanen');await fe.ruhe();await s.berg();await s.malen(False);x=await bild('umplanen')
            if x['seite']=='route':await s.klick(merk='zeichnen',nach='linie');await s.berg();await bild('umplanen_linie')
            bek=fe.g.locator('[data-merk^=bekannte]');print('bekannte',await bek.count())
            if await bek.count():
                vor=await fe.sehen();await bek.first.click();await fe.ruhe();await s.berg();y=await bild('bekannte_genommen');a,b_=vor['text'].split('\n'),y['text'].split('\n');print('neu',[q for q in b_ if q not in a][:8],'weg',[q for q in a if q not in b_][:8])
        async def zone():
            s=await fe.neu('1');await zum_ziel(s,'Everest','South',1990,'May','Camps and fixed ropes','No');await s.klick(merk='in_3d',nach='route');await s.berg();await s.klick(merk='zeichnen',nach='linie');await s.berg()
            g=fe.g;J="(()=>{const A=Berg3D.ansicht,S=A.S,b=document.querySelector('.berg3d .bild').getBoundingClientRect();const aus=[];for(const f of S.zonen.flatMap(z=>z.felder)){const p=A.ort(f);if(!p||p[2]||p[0]<20||p[1]<80||p[0]>b.width-20||p[1]>b.height-20)continue;const t=A.tippe(p[0],p[1]);if(t&&S.zoneVon.has(t.id))aus.push([b.x+p[0],b.y+p[1]]);if(aus.length>400)break}return aus})()"
            pts=await g.evaluate(J);print('Zonenstellen',len(pts));gesehen=set()
            for x,y in pts[::max(1,len(pts)//14)]:
                await g.mouse.click(x,y);await g.wait_for_timeout(500);await s.berg()
                for m in('mitten_durch','zone_zu'):
                    if m not in gesehen and await g.locator(f'[data-merk={m}]').count():
                        v=await fe.sehen();await bild('zone_'+m);await klick(f'[data-merk={m}]');await s.berg();w=await bild('nach_'+m);a,b_=v['text'].split('\n'),w['text'].split('\n');print(m,'neu',[q for q in b_ if q not in a][:6],'weg',[q for q in a if q not in b_][:6]);gesehen.add(m);break
                if len(gesehen)==2:break
        async def plan():
            s=await fe.neu('1');await s.klick(merk='karriere',nach='karriere');await s.klick(merk='kindheit',nach='heimat')
            for _ in range(4):await s.irgendwohin(css='.fuss .haupt')
            for i in range(60):
                if await fe.g.locator('[data-merk=zum_plan]').count():break
                k=fe.g.locator('#seite .antworten button, #seite [data-merk^=antwort]')
                if not await k.count():break
                await k.first.click();await fe.ruhe()
            await bild('kind_vor_plan');await klick('[data-merk=zum_plan]');x=await bild('kind_plan');print(x['text'][:600].replace('\n',' / '))
        for n,f in [('name',name),('liste',liste),('gemerkt',gemerkt),('umplanen',umplanen),('zone',zone),('plan',plan)]:
            if not TEILE or n in TEILE:await teil(n,f)
        print('Fehler',fe.fehler[:5]);await fe.zu();await b.close()
TEILE=os.environ.get('TEILE','').split(',') if os.environ.get('TEILE') else []
asyncio.run(main())
