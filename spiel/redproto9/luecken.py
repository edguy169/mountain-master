"""Prüfer 9: füllt die letzten Felder der Liste „Seiten und Zustände“: Abenteuer, Bericht, Linie und Frage mit langen Namen, Toten und allein.
Lange Namen und die Toten bei Abenteuer und Frage sind in den Spielstand geschrieben (künstlich), nur fürs Aussehen der Seite."""
import sys,os,json,asyncio,subprocess,tempfile,glob,shutil
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER));sys.argv=[sys.argv[0],'en']
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A,masse as M
from playwright.async_api import async_playwright
AUS=K.R9+'/luecken';os.makedirs(AUS,exist_ok=True)
V=['Maximiliano-Wolfgang Bartholom','Theodora-Annemarie Konstantinia','Christopher-Sebastian Aloisius'];N=['Wolkenstein-Trostburg-Hohenau','Vandenberghe-Schwarzenfeld','Oberhollenzer-Pietrasanta']
def lang(datei,tot=False):
    J=json.load(open(datei));J.pop('summe',None);L=J['stand']['kletterer']['liste']
    for i,k in enumerate(L):k['vor']=V[i%3];k['nach']=N[i%3]
    J['angaben']['name']=V[0]+' '+N[0]
    if tot:
        nr=str(L[-1]['nr']);J['stand']['koerper'].setdefault(nr,{})['tot']=3
    d=tempfile.mkdtemp(prefix='r9u_');json.dump(J,open(d+'/spielstand.json','w'));return d
def ordner_von(datei):
    d=tempfile.mkdtemp(prefix='r9u_');shutil.copy(datei,d+'/spielstand.json');return d
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    aus=json.load(open(K.R9+'/luecken.json')) if os.environ.get('NUR') else []
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def bild(n,tags):
            await fe.ruhe();x=await fe.sehen();l=await fe.g.evaluate(M.LAUF);aus.append(dict(was=n,seite=x['seite'],tags=tags,text=x['text'][:900],lauf=l['aus'][:10]));await fe.g.screenshot(path=f'{AUS}/{n}.jpg',type='jpeg',quality=75)
            print(n,x['seite'],l['aus'][:3],flush=True);json.dump(aus,open(K.R9+'/luecken.json','w'),ensure_ascii=False);return x
        async def klick(sel):
            await fe.g.locator(sel).first.click(timeout=10000);await fe.ruhe()
        async def laden(ordner):
            await fe.neu('1',ordner=ordner);await klick('[data-merk=laden]');await fe.g.wait_for_timeout(600)
        async def fall(name,f):
            try:await asyncio.wait_for(f(),150)
            except Exception as e:print(name,'nicht erreicht',type(e).__name__,str(e)[:150],flush=True)
        ab=glob.glob(K.R9+'/kn/abenteuer_stand/*.json')[0]
        async def f1():
            await laden(lang(ab));await bild('abenteuer_lang',['lang']);await klick('#seite button:has-text("Whole trip")');await bild('abenteuer_lang_tour',['lang'])
        async def f2():
            await laden(lang(ab,tot=True));await bild('abenteuer_tot',['tot','lang'])
        async def f3():
            await laden(lang(ab));await klick('button:has-text("Go on alone")')
            if await fe.g.evaluate('!document.getElementById("ueber").hidden'):await bild('abenteuer_allein_frage',['lang']);await klick('#ueber button:not(.kreuz)')
            await bild('abenteuer_allein',['eins','lang'])
        async def f4():
            await laden(lang(K.R9+'/halt/2.json',tot=True));await klick('[data-merk=navplanung]');await klick('[data-merk=route]');await klick('button:has-text("Draw a line")');await bild('linie_lang_tot',['tot','lang','zwoelf'])
        async def f5():
            await laden(lang(K.R9+'/halt/1.json'))
            for i in range(60):
                if (await fe.sehen())['seite']=='bericht':break
                q=fe.g.locator('#ueber [data-merk=antwort0], #seite [data-merk=jetzt0_0]:not([disabled]), #seite [data-merk=ereignis]:not([disabled]), #seite [data-merk=weiter]:not([disabled]), #seite [data-merk=wahl0]:not([disabled]), [data-merk=jetzt0_0]:not([disabled])')
                if not await q.count():break
                await q.first.click(timeout=10000);await fe.ruhe()
            await bild('bericht_lang_tot',['tot','lang','zwoelf'])
        async def f6():
            await laden(lang(K.R9+'/mm_sturm.json',tot=True));await bild('frage_tot',['tot','lang','zwoelf'])
        async def f7():
            s=await fe.neu('4');await s.klick(css='[data-merk=neue_tour]',nach='ziel');await klick('.fuss .haupt')
            for _ in range(8):
                q=fe.g.locator('button:has-text("Remove")')
                if not await q.count():break
                await q.first.click(timeout=10000);await fe.ruhe()
            await bild('team_allein',['eins']);await klick('.fuss .haupt');await bild('packliste_allein',['eins']);await klick('.fuss .haupt')
            await fe.g.wait_for_timeout(1500);await fe.ruhe()
            for _ in range(3):
                if (await fe.sehen())['seite']=='frage':await bild('frage_allein',['eins']);await klick('[data-merk=antwort0]')
            await bild('expedition_allein',['eins']);shutil.copy(A.stand(fe.ordner),K.R9+'/halt/solo.json')
            await klick('[data-merk=navplanung]');await klick('[data-merk=route]');await klick('button:has-text("Draw a line")');await bild('linie_allein',['eins'])
            await klick('[data-merk=navplanung]');await klick('[data-merk=absagen]');await bild('abbruch_allein',['eins']);await klick('[data-merk=antwort0]');await fe.g.wait_for_timeout(1500);await fe.ruhe();await bild('bericht_allein',['eins'])
        async def f8():
            s=await fe.neu('6');await s.klick(css='[data-merk=neue_tour]',nach='ziel');await klick('[data-merk=gebiet_liste]')
            await fe.g.locator('[data-merk="suche"]').fill('Antarctic Peninsula');await fe.g.wait_for_timeout(300);await klick('.gegenden button');await bild('ziel_ohne_route',['leer'])
            await klick('[data-merk=in_3d]');await fe.g.wait_for_timeout(1500);await bild('route_ohne_route',['leer'])
        async def bis_bericht(n=120):
            for i in range(n):
                if (await fe.sehen())['seite']=='bericht':return
                q=fe.g.locator('#ueber [data-merk=antwort0], #ueber .kreuz, [data-merk=jetzt0_0]:not([disabled]), [data-merk=weiter]:not([disabled]), [data-merk=ereignis]:not([disabled]), [data-merk=wahl0]:not([disabled]), [data-merk=sonst0]:not([disabled])')
                if not await q.count():break
                await q.first.click(timeout=10000);await fe.ruhe()
        async def f9():
            await laden(ordner_von(K.R9+'/halt/solo.json'));await bis_bericht();await bild('bericht_eins',['eins','ende'])
        async def f10():
            await laden(lang(K.R9+'/halt/1.json'));await klick('[data-merk=navplanung]');await bild('planung_tot',['tot','lang']);await klick('[data-merk=route]');await bild('route_tot',['tot','lang'])
        async def f11():
            await laden(ordner_von('/tmp/mm_stellen/abstieg.json'));await klick('[data-merk=navplanung]');await bild('planung_ende',['ende']);await klick('[data-merk=route]');await bild('route_ende',['ende'])
        async def f12():
            await laden(ordner_von(ab));await bis_bericht(300);x=await fe.sehen();await bild('abenteuer_ende',['ende'])
        async def f13():
            s=await fe.neu('6');await s.klick(css='[data-merk=neue_tour]',nach='ziel');await klick('[data-merk=art1]');await klick('[data-merk=gebiet_liste]')
            alle={}
            for i in range(await fe.g.locator('.region').count()):
                await fe.g.locator('.region').nth(i).click();await fe.ruhe()
                for m,t in await fe.g.evaluate("[...document.querySelectorAll('.gegend')].map(e=>[e.getAttribute('data-merk'),e.textContent])"):alle[t]=(i,m)
            def km(t):
                import re;z=re.findall(r'([\d,]+) km',t);return float(z[-1].replace(',','')) if z else 0
            t=max(alle,key=km);i,m=alle[t];print('längste',t,flush=True)
            await fe.g.locator('.region').nth(i).click();await klick(f'[data-merk="{m}"]');await bild('ziel_lang_weit',['hoch']);await klick('.fuss .haupt')
            for _ in range(8):
                q=fe.g.locator('.dazu .gross').nth(1)
                if not await fe.g.locator('.dazu .gross').count() or not await q.is_enabled():break
                await q.click();await fe.ruhe()
            await bild('team_abenteuer_voll',['voll']);await klick('.fuss .haupt');await bild('proviant_hoch',['hoch','voll'])
        async def f14():
            await laden(lang(K.R9+'/halt/2.json',tot=True));await klick('[data-merk=navplanung]');await klick('[data-merk=route]');await bild('route_tot',['tot','lang'])
        async def f15():
            await laden(ordner_von(K.R9+'/halt/solo.json'));await bis_bericht();x=await fe.sehen();print('vorher',x['seite'],flush=True)
            await klick('[data-merk=navmenue], [data-merk=menue]');await bild('bericht_menue',['ende']);
            await klick('#ueber button:has-text("Save")');await fe.g.wait_for_timeout(600);await bild('bericht_gespeichert',['ende'])
            q=fe.g.locator('#ueber button:has-text("Load")')
            if not await q.count():print('Menü ist nach Speichern zu',flush=True);return
            print('laden geht',await q.is_enabled(),flush=True)
            if await q.is_enabled():
                await q.click();await fe.ruhe()
                if await fe.g.locator('#ueber button:has-text("Load")').count():await bild('bericht_laden_frage',['ende']);await klick('#ueber button:has-text("Load")')
                await fe.g.wait_for_timeout(800);y=await bild('bericht_nach_laden',['ende']);print('gleich',y['seite']==x['seite'],y['text']==x['text'],flush=True)
        async def f16():          # alter Fund 132: Einstellungen lassen sich nicht speichern
            d=tempfile.mkdtemp(prefix='r9u_');os.mkdir(d+'/einstellungen.json.neu')
            s=await fe.neu('1',ordner=d);await klick('[data-merk=einstellungen]');await klick('#seite button.pfeil >> nth=3') if await fe.g.locator('#seite button.pfeil').count()>3 else await klick('#seite button[data-merk$="1"]');await bild('einst_nicht_gespeichert',['normal'])
        async def f17():          # alter Fund 74: eine Karte ist kaputt (Kopie des Projekts mit einer kaputten Datei)
            alt=P.REPO;P.REPO=K.R9+'/wz/mountain-master'
            try:await fe.neu('1');await bild('karte_kaputt',['normal'])
            finally:P.REPO=alt
        async def f18():          # alter Fund 34: früh aufgegebenes Abenteuer, zeigt die Karte nur den gegangenen Teil?
            await laden(ordner_von(ab));await klick('[data-merk=sonst_umkehren]')
            if await fe.g.evaluate('!document.getElementById("ueber").hidden'):await klick('#ueber button:not(.kreuz)')
            await bis_bericht(300);await bild('abenteuer_aufgegeben',['ende'])
        for n,f in (('f1',f1),('f2',f2),('f3',f3),('f4',f4),('f5',f5),('f6',f6),('f7',f7),('f8',f8),('f9',f9),('f10',f10),('f11',f11),('f12',f12),('f13',f13),('f14',f14),('f15',f15),('f16',f16),('f17',f17),('f18',f18)):
            if not os.environ.get('NUR') or n in os.environ['NUR'].split():await fall(n,f)
        await fe.zu();await b.close()
asyncio.run(main())
