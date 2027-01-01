"""Prüfer 9: drückt zufällig, aber gezielt Richtung Tour, auf echten Knöpfen und merkt sich jede Textzeile, die das Spiel zeigt.
Dazu je neuer Ansicht: Lücken im Text, Überlauf, Überlappung, Fehler in der Konsole.
Aufruf (aus spiel/): python3 -u redproto9/affe.py SAAT en|de SEKUNDEN     Ergebnis in $R9/affe/SAAT_SPRACHE.json"""
import sys,os,json,asyncio,subprocess,tempfile,time,random,re
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
SAAT,SPR,DAUER=int(sys.argv[1]),sys.argv[2],int(sys.argv[3]);sys.argv=[sys.argv[0]]
if SAAT%5==0:os.environ['MM_KARRIERE']='1'
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
AUS=K.R9+'/affe';os.makedirs(AUS,exist_ok=True)
WAEHLE='''()=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const L=[...new Set([...W.querySelectorAll('button,[data-merk],input,label,[role=button]'),...document.querySelectorAll('.klappliste button, .lehrblatt:not([hidden]) button')])].filter(e=>sicht(e)&&!e.disabled);
 document.querySelectorAll('[data-a]').forEach(x=>x.removeAttribute('data-a'));
 return L.map((e,i)=>{e.setAttribute('data-a',i);return [e.getAttribute('data-merk')||'',e.className&&e.className.baseVal===undefined?e.className:'',(e.textContent||'').trim().replace(/\\s+/g,' ').slice(0,60),!!e.closest('.fuss'),!!e.closest('#ueber')]})}'''
TEXT='''()=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;return [document.body.getAttribute('data-steht'),!U.hidden,W.innerText+'\\n'+[...document.querySelectorAll('#innen,.klappliste,.lehrblatt:not([hidden])')].map(e=>e.innerText).join('\\n')]}'''
QUIT=re.compile(r'^(Quit|Save and quit|Quit without saving|Beenden|Speichern und beenden|Ohne Speichern beenden|Open the folder.*|Den Ordner.*)$')
def gewicht(m,kl,t,fuss,ueber,seite):
    if QUIT.match(t):return 0
    if m.startswith(('jetzt','wahl','antwort')):return 14
    if m in('tag','woche','ereignis','weiter','fertig'):return 9
    if 'haupt' in kl:return 10
    if m=='menue':return .25
    if m.startswith('nav'):return .6
    if m in('ich','laden','speichern'):return .3
    if m in('absagen','sonst_umkehren'):return .4
    if m=='spiel2':return 2
    if ueber and m=='' and t in('Cancel','Abbrechen','Back','Zurück'):return 2
    if 'kreuz' in kl:return 2
    return 1.5 if seite in('ziel','team','charakter','packliste','berg','expedition','abenteuer','planung','heimat','talent') else 1
async def main():
    rnd=random.Random(SAAT*7+ (SPR=='de'))
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    zeilen={};pruef={};fehler={};seiten={};wege=set();posts={};n=0;laeufe=0;klemmt=[];t0=time.time()
    def sichern():
        json.dump({'saat':SAAT,'sprache':SPR,'schritte':n,'laeufe':laeufe,'zeilen':zeilen,'pruef':pruef,'fehler':fehler,'seiten':seiten,'wege':sorted(wege),'posts':posts,'klemmt':klemmt},open(f'{AUS}/{SAAT}_{SPR}.json','w'),ensure_ascii=False)
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        while time.time()-t0<DAUER:
            laeufe+=1;saat=SAAT*100+laeufe
            d=tempfile.mkdtemp(prefix='r9f_');json.dump({"version":1,"sprache":SPR,"einheiten":"fuss" if SPR=='de' else "meter","anzeige":"vollbild"},open(d+'/einstellungen.json','w'))
            try:await fe.neu(saat,ordner=d)
            except Exception as e:klemmt.append(f'Start {saat} {e}'[:300]);continue
            g=fe.g;gleich=0;letzt=None;schritt=0;gesehen_pruef=set();spur=[];leer=0
            while schritt<450 and time.time()-t0<DAUER:
                try:
                    L=await g.evaluate(WAEHLE);seite,ueber,txt=await g.evaluate(TEXT)
                    sig=(seite,ueber,tuple((x[0],x[2][:20]) for x in L))
                    if sig not in gesehen_pruef:
                        gesehen_pruef.add(sig)
                        for a in await g.evaluate(P.PRUEF):
                            k=f'{seite}{"+Fenster" if ueber else ""}: '+re.sub(r'[\d.,]+','#',a)
                            if k not in pruef:pruef[k]=[a,saat,schritt,1];await g.screenshot(path=f'{AUS}/p_{SAAT}_{SPR}_{len(pruef)}.jpg',type='jpeg',quality=60);pruef[k].append(f'p_{SAAT}_{SPR}_{len(pruef)}.jpg')
                            else:pruef[k][3]+=1
                    seiten[seite]=seiten.get(seite,0)+1
                    for z in txt.split('\n'):
                        z=z.strip()
                        if z and z not in zeilen:zeilen[z]=[seite,ueber,saat,schritt]
                    gleich=gleich+1 if txt==letzt else 0;letzt=txt
                    if not L and leer<20:leer+=1;await g.wait_for_timeout(200);continue
                    leer=0
                    W=[gewicht(m,kl,t,f,u,seite) for m,kl,t,f,u in L]
                    if not L or not sum(W) or gleich>60 or seite=='start' and schritt>30:
                        klemmt.append(f'saat {saat} Schritt {schritt} {seite} ueber={ueber} Knöpfe={len(L)} gleich={gleich} zuletzt {spur[-6:]}');break
                    i=rnd.choices(range(len(L)),W)[0];m,kl,t=L[i][:3]
                    spur.append((seite,m or t[:20]));schritt+=1;n+=1
                    await g.locator(f'[data-a="{i}"]').first.click(timeout=4000,force=False)
                    try:await g.wait_for_function('document.body.getAttribute("data-steht")',timeout=30000)
                    except Exception:klemmt.append(f'saat {saat} Schritt {schritt}: 30 s keine Seite nach {spur[-4:]}');await g.screenshot(path=f'{AUS}/k_{saat}_{schritt}.jpg',type='jpeg');break
                    await g.evaluate(P.RUHE);await g.wait_for_timeout(15)
                    neu_seite=await g.evaluate('document.body.getAttribute("data-steht")')
                    if neu_seite!=seite:wege.add(f'{seite} -> {neu_seite} über {m or t[:25]}')
                    for f in fe.fehler:
                        k=re.sub(r'\d+','#',f)[:200]
                        if k not in fehler:fehler[k]=[f[:600],saat,schritt,spur[-6:]]
                    fe.fehler.clear()
                    for q in fe.post:
                        d_=q.get('daten') or {};k=f"{q.get('seite')}/{q.get('art')}"+(f"/{d_['name']}" if isinstance(d_,dict) and 'name' in d_ and q.get('art')!='name_schreiben' else '');posts[k]=posts.get(k,0)+1
                    fe.post.clear()
                    if n%200==0:sichern()
                except Exception as e:
                    s=str(e)
                    if 'Timeout' not in s:klemmt.append(f'saat {saat} Schritt {schritt} {s[:200]}')
                    if 'closed' in s:break
                    schritt+=1
        sichern();await fe.zu();await b.close()
    print(f'{SAAT} {SPR}: {n} Klicks, {laeufe} Läufe, {len(zeilen)} Zeilen, Seiten {seiten}');print('Fehler',len(fehler),'Prüfung',len(pruef),'Klemmt',len(klemmt))
    for k,v in list(fehler.items())[:10]:print('  F',v[0][:300],v[1],v[2],v[3])
    for k in klemmt[:10]:print('  K',k[:300])
asyncio.run(main())
