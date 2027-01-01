"""Prüfer 9: (a) sehr lange Namen tippen und damit durch die Seiten, je Seite Überlauf messen und Bild.
(b) Tour mit Selbstspeichern, Fenster oder Frage offen, neu starten, Laden: dieselbe Ansicht?
Aufruf aus spiel/: python3 -u redproto9/lang_laden.py"""
import json,sys,os,asyncio,subprocess,tempfile,shutil,re,json
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A
from playwright.async_api import async_playwright
AUS=K.R9+'/lang';os.makedirs(AUS,exist_ok=True)
VOR,NACH='Maximiliano-Wolfgang Bartholomew','Wolkenstein-Trostburg-Hohenau'
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def klick(sel,n=0):
            await fe.g.locator(sel).nth(n).click(timeout=15000);await fe.ruhe()
        async def messen(name):
            x=await fe.sehen();aus=await fe.g.evaluate(P.PRUEF);await fe.g.screenshot(path=f'{AUS}/{name}.jpg',type='jpeg',quality=75)
            print('LANG',name,x['seite'],x['ueber'],aus[:5],flush=True)
        # (a)
        async def lange():
            s=await fe.neu('3');await klick('[data-merk=neue_tour]');await klick('.fuss .haupt');await klick('button:has-text("Create new")')
            v=fe.g.locator('[data-merk=vorname]');await v.fill(VOR);await v.blur();await fe.ruhe();n=fe.g.locator('[data-merk=nachname]');await n.fill(NACH);await n.blur();await fe.ruhe()
            print('angenommen',await v.input_value(),'|',await n.input_value(),flush=True)
            await messen('heimat')
            for x in('aussehen','talent','charakter','team'):await klick('.fuss .haupt');await messen(x)
            print((await fe.sehen())['text'][:300].replace('\n',' / '),flush=True)
            await klick('.fuss .haupt');await messen('packliste')
            await klick('.fuss .haupt');await fe.g.wait_for_timeout(1500);await fe.ruhe()
            for _ in range(4):
                if (await fe.sehen())['seite']=='frage':await messen('frage');await klick('[data-merk=antwort0]')
            await messen('expedition')
            async def versuche(name,*sels):
                try:
                    for q in sels:await klick(q)
                    await messen(name)
                except Exception as e:print('LANG',name,'nicht erreicht',str(e)[:120],flush=True)
            await versuche('planung','[data-merk=navplanung]');await versuche('frage_absagen','[data-merk=absagen]');await versuche('planung2','#ueber .kreuz');await versuche('profil','[data-merk=ich]');await versuche('zu','#ueber .kreuz','[data-merk=navexpedition]')
            await versuche('berg','[data-merk=jetzt0_0]')
            for i in range(6):
                try:
                    l=fe.g.locator('#seite [data-merk^=wahl]:not([disabled])')
                    if not await l.count():l=fe.g.locator('#seite [data-merk=weiter]')
                    await l.first.click(timeout=8000);await fe.ruhe();await messen(f'berg{i}')
                except Exception:break
            await versuche('ganze_tour','#seite button:has-text("Whole trip")');await versuche('ende','#ueber .kreuz','[data-merk=spiel2]');await fe.g.wait_for_timeout(2000);await fe.ruhe();await messen('nach_ende')
        if not os.environ.get('NUR'):await lange()
        # (b)
        async def auto(s,art):      # Tod ist endgültig (Vorgabe): das Spiel speichert selbst
            await A.losgehen(s,2,5,9) if art=='gross' else await A.losgehen(s)
        async def probe(name,art,*sels):
            if os.environ.get('NUR') and name not in os.environ['NUR'].split(','):return
            s=await fe.neu('1');await auto(s,art);await fe.ruhe()
            try:
                for q in sels:await klick(q)
            except Exception as e:print('LADEN',name,'nicht erreicht',str(e)[:150],flush=True);return
            await fe.g.wait_for_timeout(800);a=await fe.sehen()
            # beenden wie beim Schließen des Fensters: dann speichert das Spiel den Stand, wie er gerade dasteht
            await fe.g.evaluate("Bruecke.senden('menue','beenden')");await fe.g.wait_for_timeout(1500);f=A.stand(fe.ordner)
            if os.path.exists(f):
                J=json.load(open(f));print('    im Stand: seite',J['stand'].get('seite'),'ueber',J['stand'].get('ueber'),flush=True)
            await fe.g.screenshot(path=f'{AUS}/davor_{name}.jpg',type='jpeg',quality=75)
            if not os.path.exists(f):print('LADEN',name,'kein Spielstand',flush=True);return
            d=tempfile.mkdtemp(prefix='r9l_');shutil.copy(f,d);s=await fe.neu('1',ordner=d)
            k=fe.g.locator('[data-merk=laden]:not([disabled])')
            if not await k.count():print('LADEN',name,'Laden grau',flush=True);return
            await k.click();await fe.ruhe();await fe.g.wait_for_timeout(3000);z=await fe.sehen()
            if name=='Ganze Tour offen':
                print('    Beschriftungen hinter dem Fenster:',await fe.g.evaluate("[...document.querySelectorAll('#seite button, #seite h2, #seite h3')].map(e=>e.textContent.trim()+'|'+getComputedStyle(e).color+'|'+Math.round(e.getBoundingClientRect().width)).slice(0,20)"),flush=True)
                await klick('#ueber .kreuz');await fe.g.wait_for_timeout(1500);await fe.g.screenshot(path=f'{AUS}/laden_zu.jpg',type='jpeg',quality=80)
            gl=(a['seite'],a['ueber'],a['text'])==(z['seite'],z['ueber'],z['text'])
            print('LADEN',name,'davor',a['seite'],a['ueber'],'danach',z['seite'],z['ueber'],'gleich' if gl else 'VERSCHIEDEN',flush=True)
            if not gl:
                await fe.g.screenshot(path=f'{AUS}/laden_{name}.jpg',type='jpeg',quality=75)
                x,y=a['text'].split('\n'),z['text'].split('\n');print('    nur davor',[q for q in x if q not in y][:6],'nur danach',[q for q in y if q not in x][:6],flush=True)
        await probe('Expedition','klein')
        await probe('Frage Absagen offen','klein','[data-merk=navplanung]','[data-merk=absagen]')
        await probe('Vorräte offen','klein','#seite .weiter:has-text("All")')
        await probe('Profil offen','klein','[data-merk=ich]')
        await probe('Morgen offen','gross','[data-merk=gruppe0]')
        await probe('Rollen offen','gross','[data-merk=navplanung]','[data-merk=rollen]')
        await probe('Planung','gross','[data-merk=navplanung]')
        await probe('Lagerwahl','gross','[data-merk=navplanung]','[data-merk=lager]')
        await probe('Route','klein','[data-merk=navplanung]','[data-merk=route]')
        await probe('Berg','klein','[data-merk=jetzt0_0]')
        await probe('Berg nach Wahl','klein','[data-merk=jetzt0_0]','#seite [data-merk=weiter], #seite [data-merk=wahl0]')
        await probe('Ganze Tour offen','klein','[data-merk=jetzt0_0]','#seite button:has-text("Whole trip")')
        await probe('Rucksäcke am Berg','klein','[data-merk=jetzt0_0]','#seite button:has-text("Backpacks")')
        await probe('Menü offen','klein','[data-merk=menue]')
        await fe.zu();await b.close()
asyncio.run(main())
