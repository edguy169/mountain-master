"""Prüfer 9: Nachsehen zu den Stellen aus ansehen.py: Rucksäcke aus der Tour, Fenster Morgen nach Abbrechen, Lagerwahl, Anpassung."""
import sys,os,asyncio,subprocess,tempfile,shutil
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A
from playwright.async_api import async_playwright
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def klick(sel):
            await fe.g.locator(sel).first.click(timeout=15000);await fe.ruhe()
        async def zeig(name):
            x=await fe.sehen();await fe.g.screenshot(path=f'/tmp/r9/an_{name}.jpg',type='jpeg',quality=80)
            print(name,x['seite'],x['ueber'],[(k['merk'],k['text'][:25],k['aus']) for k in x['knoepfe']],flush=True);print('   ',x['text'][:600].replace('\n',' / '),flush=True)
        await A.losgehen(await fe.neu('1'),2,5,9,frei=True);await fe.ruhe()
        t=await fe.speicher();d=tempfile.mkdtemp();f=d+'/'+os.path.basename(A.stand(fe.ordner));open(f,'w').write(t)
        async def laden():
            d=tempfile.mkdtemp(prefix='r9a_');shutil.copy(f,d);s=await fe.neu('1',ordner=d);await s.klick(css='[data-merk=laden]');await fe.ruhe()
        await laden();await klick('[data-merk=navplanung]');await zeig('planung');await klick('[data-merk=ausruestung]');await zeig('packliste_planung')
        await laden();await klick('[data-merk=gruppe0]');await zeig('morgen1')
        await klick('#ueber button:has-text("Talk to someone")');await zeig('morgen2');await klick('#ueber button:text-is("Cancel")');await klick('[data-merk=gruppe0]');await zeig('morgen3')
        await laden();await klick('[data-merk=navplanung]');await klick('[data-merk=lager]');await zeig('lagerwahl')
        await klick('[data-merk=navplanung]');await klick('[data-merk=navexpedition]');await zeig('lagerwahl_zurueck')
        await laden();await klick('[data-merk=navplanung]');await klick('[data-merk=anpassung]');await zeig('anpassung')
        await fe.zu();await b.close()
asyncio.run(main())
