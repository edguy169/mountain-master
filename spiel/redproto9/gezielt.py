"""Prüfer 9: gezielte Nachstellungen über echte Knöpfe, je Fall ein Bild. `python3 gezielt.py FALL...`"""
import asyncio,sys,subprocess,json,os,shutil,tempfile
sys.path.insert(0,os.path.dirname(__file__));sys.path.insert(0,os.path.dirname(__file__)+'/..')
import knoepfe as K
A=K.A;BILD=os.path.dirname(os.path.abspath(__file__))+'/bilder';AUS='/tmp/r9/gz';os.makedirs(AUS,exist_ok=True)

def sag(*a):print(*a,flush=True)
async def text(fe,css='#seite'):return (await fe.g.locator(css).first.inner_text()).replace('\n',' / ')
async def doppelt(fe,css):
    b=await fe.g.locator(css).first.bounding_box();x,y=b['x']+b['width']/2,b['y']+b['height']/2
    await fe.g.mouse.click(x,y);await fe.g.mouse.click(x,y);await fe.ruhe();await fe.g.wait_for_timeout(300);await fe.ruhe()
async def foto(fe,name):await fe.g.screenshot(path=f'{AUS}/{name}.jpg',type='jpeg',quality=80);sag('BILD',f'{AUS}/{name}.jpg')

async def aendern_doppelt(fe):
    s=await fe.neu('1');await A.losgehen(s,frei=True);await s.klick(merk='navplanung',nach='planung')
    await s.klick(merk='ausruestung',nach='packliste');await foto(fe,'aendern_einmal');sag(await text(fe))
    await s.klick(css=K.F);await fe.ruhe()
    s=await fe.neu('1');await A.losgehen(s,frei=True);await s.klick(merk='navplanung',nach='planung')
    await doppelt(fe,'[data-merk=ausruestung]');await foto(fe,'aendern_doppelt');sag(await text(fe))

async def route_doppelt(fe):
    s=await fe.neu('1');await K._route(s);await foto(fe,'route_vorher');sag(await text(fe,'.fuss') if await fe.g.locator('#seite .fuss').count() else '')
    t0=await text(fe)
    await s.klick(merk='ROUTE_EL_CAPITAN_THE_NOSE');await fe.ruhe();await foto(fe,'route_einmal');sag('einmal',(await text(fe))[-400:])
    s=await fe.neu('1');await K._route(s);await doppelt(fe,'[data-merk=ROUTE_EL_CAPITAN_THE_NOSE]');await foto(fe,'route_doppelt');sag('doppelt',(await text(fe))[-400:])

async def einteilen(fe):
    s=await fe.neu('1');await A.losgehen(s,2,5,9,frei=True);await foto(fe,'einteilen_figur');sag(await text(fe))
    await s.klick(merk='einteilen',nach='expedition');await fe.ruhe();await foto(fe,'einteilen_selbst');sag(await text(fe))

async def ansehen_dann_beenden(fe):
    """Speichern, Profil ansehen, Menü, Beenden: fragt das Spiel nach Ungespeichertem?"""
    s=await fe.neu('1');await A.losgehen(s,frei=True);t=await fe.speicher();sag('gespeichert',t is not None)
    await s.klick(merk='ich',nach='profil');await s.klick(css='#ueber .kreuz');await fe.ruhe()
    await s.klick(merk='menue',nach='menue');fe.post.clear();await s.klick('Quit');await fe.ruhe();sag(fe.post[:2],await fe.g.evaluate('document.body.getAttribute("data-steht")'))
    sag(await text(fe,'#ueber') if await fe.g.evaluate('!document.getElementById("ueber").hidden') else 'kein Fenster')

async def beenden_ungespeichert(fe):
    s=await fe.neu('1');await A.losgehen(s,frei=True);await fe.speicher();await s.klick(merk='tag');await fe.ruhe()
    await s.klick(merk='menue',nach='menue');await s.klick('Quit',nach='rueckfrage');await foto(fe,'beenden_frage');sag(await text(fe,'#ueber'))
    await s.klick(css='#ueber .kreuz');await fe.ruhe();sag('nach Kreuz',await fe.g.evaluate('document.body.getAttribute("data-steht")'))
    await s.klick(merk='menue',nach='menue');await s.klick('Load',nach='rueckfrage');await foto(fe,'laden_frage');sag(await text(fe,'#ueber'))
    await s.klick('Back');await fe.ruhe();sag('Zurück →',await fe.g.evaluate('document.body.getAttribute("data-steht")'),(await text(fe,'#ueber'))[:200] if await fe.g.evaluate('!document.getElementById("ueber").hidden') else '',(await text(fe))[:200])

async def andere_tour(fe):
    """Eine Tour mit Laden speichern, dann eine zweite mit endgültigem Tod beginnen und eine dritte mit Laden."""
    s=await fe.neu('1');await A.losgehen(s,frei=True);await fe.speicher()
    d=fe.ordner
    s=await fe.neu('2',ordner=d);await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(css=K.F,nach='team')
    for _ in range(3):
        w=await fe.g.evaluate('document.body.getAttribute("data-steht")')
        if w=='rueckfrage':break
        await s.irgendwohin(css=K.F);await fe.ruhe()
    await foto(fe,'andere_tour_los');sag(await fe.g.evaluate('document.body.getAttribute("data-steht")'),(await text(fe,'#ueber'))[:400] if await fe.g.evaluate('!document.getElementById("ueber").hidden') else (await text(fe))[:300])
    sag('Dateien',os.listdir(d),os.listdir(d+'/spielstaende') if os.path.isdir(d+'/spielstaende') else '')
    s=await fe.neu('3',ordner=d);await A.losgehen(s,frei=True);import time,glob;t1=time.time();await s.klick(merk='menue',nach='menue');fe.post.clear();await s.klick(merk='speichern');await fe.ruhe()
    sag('post',fe.post[:2],[(os.path.relpath(f,d),os.path.getmtime(f)>t1) for f in glob.glob(d+'/**/*',recursive=True)])
    await foto(fe,'andere_tour_speichern');sag(await fe.g.evaluate('document.body.getAttribute("data-steht")'),(await text(fe,'#ueber'))[:400] if await fe.g.evaluate('!document.getElementById("ueber").hidden') else '')
    sag('Dateien',os.listdir(d),os.listdir(d+'/spielstaende') if os.path.isdir(d+'/spielstaende') else '')

async def essen_naechte(fe):
    """Über viele Berge: gepackte Essenstage gegen die angesagten Nächte (Umgebung EG von-bis, EB Berge je Gebiet)."""
    import re
    von,bis=map(int,os.environ.get('EG','0-8').split('-'));eb=int(os.environ.get('EB','4'))
    for g in range(von,bis):
        for bg in range(eb):
            try:
                s=await fe.neu('1');await s.klick(css='[data-merk=neue_tour]',nach='ziel')
                for _ in range(g):await s.klick(merk='gebiet1')
                for _ in range(bg):await s.klick(merk='berg1')
                kopf=(await text(fe,'.unterschrift h2'))
                await s.klick(css=K.F,nach='team')
                for _ in range(2):
                    if await fe.g.evaluate('document.body.getAttribute("data-steht")')=='packliste':break
                    await s.irgendwohin(css=K.F);await fe.ruhe()
                pk=await text(fe);tage=sorted(set(re.findall(r'Food and gas, ([\d.]+) day',pk)))
                await s.klick(css=K.F);await fe.ruhe();w=await fe.g.evaluate('document.body.getAttribute("data-steht")')
                for _ in range(3):
                    if w!='frage':break
                    await s.irgendwohin(merk='antwort0');await fe.ruhe();w=await fe.g.evaluate('document.body.getAttribute("data-steht")')
                x=await text(fe);m=re.search(r'Nights on the way / (\w+)',x)
                sag(f'E|{g}|{bg}|{kopf}|Essen {tage}|Nächte {m.group(1) if m else "-"}|{w}')
                if m and m.group(1).isdigit() and tage and float(tage[0])<int(m.group(1))+1 and not os.path.exists(f'{AUS}/essen.jpg'):await foto(fe,'essen')
            except Exception as e:sag('E|',g,bg,'ABBRUCH',str(e)[:150])

async def los_geht_nicht(fe):
    """EG/EB: Gebiet und Berg, Bilder vor und nach „Start climb“ und was die Frage anbietet."""
    for g,bg in [tuple(map(int,x.split(':'))) for x in os.environ.get('GB','6:1,2:0,7:1').split(',')]:
        s=await fe.neu('1');await s.klick(css='[data-merk=neue_tour]',nach='ziel')
        for _ in range(g):await s.klick(merk='gebiet1')
        for _ in range(bg):await s.klick(merk='berg1')
        await foto(fe,f'los_{g}_{bg}_a_ziel');sag((await text(fe))[:500])
        await s.klick(css=K.F,nach='team')
        for _ in range(2):
            if await fe.g.evaluate('document.body.getAttribute("data-steht")')=='packliste':break
            await s.irgendwohin(css=K.F);await fe.ruhe()
        await foto(fe,f'los_{g}_{bg}_b_pack')
        fe.post.clear();await s.klick(css=K.F);await fe.ruhe();w=await fe.g.evaluate('document.body.getAttribute("data-steht")');sag('nach Start:',w,fe.post[:3],await fe.g.locator(K.F).first.is_enabled() if await fe.g.locator(K.F).count() else None)
        await foto(fe,f'los_{g}_{bg}_c_nach')
        if w=='frage':
            sag((await text(fe,'#ueber'))[:500])
            await s.irgendwohin(merk='antwort0');await fe.ruhe();w=await fe.g.evaluate('document.body.getAttribute("data-steht")');sag('nach Antwort 1:',w);await foto(fe,f'los_{g}_{bg}_d')

FAELLE={f.__name__:f for f in(los_geht_nicht,essen_naechte,aendern_doppelt,route_doppelt,einteilen,ansehen_dann_beenden,beenden_ungespeichert,andere_tour)}
async def main():
    sv=subprocess.Popen(['dotnet',K.P.DLL,'dateien','--repo',K.P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with K.async_playwright() as p:
        for n in sys.argv[1:]:
            sag('=====',n)
            b=await p.chromium.launch(executable_path=K.P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
            fe=K.Fenster(b,adr)
            try:await asyncio.wait_for(FAELLE[n](fe),1150)
            except Exception as e:sag('ABBRUCH',type(e).__name__,str(e)[:400])
            await fe.zu();await b.close()
asyncio.run(main())
