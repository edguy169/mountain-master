"""Prüfer 9, Liste 2 (Fehlerart 20): jeder Pfeil einmal rechts, dann links. Man muss wieder beim alten Wert sein, Zahlen müssen steigen."""
import sys,os,asyncio,subprocess,json,re
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv_lagen=sys.argv[1:];sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
J='''()=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;const a=[];
 for(const e of W.querySelectorAll('button[data-merk]')){const m=e.getAttribute('data-merk');if(/-1$/.test(m)&&e.getBoundingClientRect().width>0)a.push(m.slice(0,-2))}return a}'''
WERT='''n=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;const e=W.querySelector(`[data-merk="${n}1"]`)||W.querySelector(`[data-merk="${n}-1"]`);
 const z=e&&(e.closest('.zeile')||e.parentElement);return z?z.innerText.replace(/\\s+/g,' ').trim():null}'''
AUS=[]
async def _zielexp(s):
    await K.zu_ziel(s);await s.klick(merk='gebiet_liste',nach='gegend');await s.g.locator('[data-merk=suche]').fill('Everest');await s.klick(css='.gegend >> nth=0',nach='ziel')
    from probe_fix13 import auf_wert
    await auf_wert(s,'stil','Camps and fixed ropes')
async def _packflaschen(s):
    await _zielexp(s)
    from probe_fix13 import nimm,auf_wert
    await nimm(s,'jahr','1990');await auf_wert(s,'flaschen','Yes');await s.klick(css=K.F,nach='team');await s.klick(merk='aus_vorlage');await s.klick(css=K.F,nach='packliste')
async def _rollen(s):
    import probe_ablauf as A
    await A.losgehen(s,2,5,9,frei=True);await s.klick(merk='navplanung',nach='planung');await s.klick(merk='rollen',nach='rollen')
K.VOR.update({'zielexp':_zielexp,'packflaschen':_packflaschen,'rollen_fenster':_rollen})
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        for lage in(sys.argv_lagen or ['ziel','abenteuerziel','proviant','einstellungen','heimat','aussehen','talent','team','team_zwei','packliste']):
            try:await K.herstellen(fe,lage,None,'1')
            except Exception as e:print(lage,'nicht hergestellt',str(e)[:100]);continue
            for n in dict.fromkeys(await fe.g.evaluate(J)):
                async def druck(r):
                    k=fe.g.locator(f'[data-merk="{n}{r}"]').first
                    if not await k.count() or not await k.is_enabled():return False
                    await k.click(timeout=8000);await fe.ruhe();await fe.g.wait_for_timeout(100);return True
                try:
                    v0=await fe.g.evaluate(WERT,n);rechts=await druck('1')
                    if rechts:
                        v1=await fe.g.evaluate(WERT,n);links=await druck('-1');v2=await fe.g.evaluate(WERT,n)
                    else:
                        links=await druck('-1');v1=await fe.g.evaluate(WERT,n);await druck('1');v2=await fe.g.evaluate(WERT,n)
                    z=lambda s:[int(x) for x in re.findall(r'\d+',s or '')]
                    stimmt=v2==v0 and v1!=v0
                    if stimmt and rechts and len(z(v0))==1 and len(z(v1))==1 and z(v1)[0]<z(v0)[0]:stimmt='Zahl fällt bei rechts'
                    AUS.append(dict(lage=lage,zeile=n,vor=v0,danach=v1,zurueck=v2,rechts=rechts,ergebnis='stimmt' if stimmt is True else str(stimmt)))
                    if stimmt is not True:print(lage,n,'|',v0,'|',v1,'|',v2,'|',stimmt,flush=True)
                except Exception as e:AUS.append(dict(lage=lage,zeile=n,ergebnis='nicht geprüft: '+str(e)[:80]));print(lage,n,'FEHLT',str(e)[:80])
            print('==',lage,sum(1 for a in AUS if a['lage']==lage),flush=True)
            json.dump(AUS,open(K.R9+'/richtung'+('_2' if sys.argv_lagen else '')+'.json','w'),ensure_ascii=False)
        await fe.zu();await b.close()
asyncio.run(main())
