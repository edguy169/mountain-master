"""Prüfer 9: misst auf jeder Ausgangslage, ob Text aus seinem Kasten läuft, in Englisch mit Metern und in Deutsch mit Fuß,
und ob die Seite in allen Größen aus dem Protokoll gleich aufgebaut ist. Aufruf: masse.py en|de LAGE [LAGE ...]"""
import sys,os,json,asyncio,subprocess,tempfile,time
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.dirname(HIER));sys.path.insert(0,HIER)
SPRACHE=sys.argv[1];LAGEN=sys.argv[2:]
if any(a.startswith(('karriere','kindheit','start')) for a in LAGEN):os.environ['MM_KARRIERE']='1'
sys.argv=[sys.argv[0]]+LAGEN
import knoepfe as K, probe_oberflaeche as P
from playwright.async_api import async_playwright
AUS=K.R9+'/masse';os.makedirs(AUS,exist_ok=True)
SPIEL=os.path.dirname(HIER)
if SPRACHE=='de':
    en=json.load(open(SPIEL+'/texte/en.json'));de=json.load(open(SPIEL+'/texte/de.json'))
    um={v:de.get(k,v) for k,v in en.items() if isinstance(v,str)}
    alt=P.Seite.klick
    async def klick(s,text=None,*a,**k):
        return await alt(s,um.get(text,text),*a,**k) if isinstance(text,str) else await alt(s,text,*a,**k)
    P.Seite.klick=klick
# Läuft Text seitlich aus einem Knopf oder Kasten, oder ist er mit Punkten abgeschnitten?
LAUF=r'''()=>{const aus=[],W=document.getElementById('ueber').hidden?document.body:document.getElementById('ueber');let n=0;
 const T=document.createTreeWalker(W,NodeFilter.SHOW_TEXT);let x;
 while(x=T.nextNode()){const s=x.textContent.trim();if(!s)continue;const e=x.parentElement;if(!e||e.closest('[hidden]'))continue;
  const c=getComputedStyle(e);if(c.visibility==='hidden')continue;const r=document.createRange();r.selectNodeContents(x);const R=[...r.getClientRects()].filter(q=>q.width>0);if(!R.length)continue;n++;
  if(e.scrollWidth>e.clientWidth+1&&c.textOverflow==='ellipsis'){aus.push(['punkte',s.slice(0,70)]);continue}
  for(let a=e;a&&a!==document.body;a=a.parentElement){const st=getComputedStyle(a);const kasten=a.tagName==='BUTTON'||st.overflowX!=='visible'||st.borderRightWidth!=='0px'||st.backgroundColor!=='rgba(0, 0, 0, 0)';
   if(!kasten)continue;const b=a.getBoundingClientRect();const rechts=Math.max(...R.map(q=>q.right)),links=Math.min(...R.map(q=>q.left));
   // Kästen zum Schieben dürfen mehr enthalten, als man auf einmal sieht
   if((rechts>b.right+1.5||links<b.left-1.5)&&!(a.scrollWidth>a.clientWidth+1&&st.overflowX!=='visible'&&st.overflowX!=='hidden'))aus.push(['seitlich',s.slice(0,70),a.tagName+'.'+String(a.className).slice(0,30),Math.round(Math.max(rechts-b.right,b.left-links))]);
   break}}
 return {texte:n,aus:aus.slice(0,40)}}'''
# Aufbau relativ zur Bühne, damit Größen vergleichbar sind
AUFBAU=r'''()=>{const B=document.getElementById('buehne')||document.body.firstElementChild,b=B.getBoundingClientRect(),f=b.width/1600;
 return [...B.querySelectorAll('button,h1,h2,h3,p,img,.wert')].map(e=>{const r=e.getBoundingClientRect();return [(r.left-b.left)/f,(r.top-b.top)/f,r.width/f,r.height/f].map(v=>Math.round(v))})}'''
GROESSEN=[(1280,720),(1920,1080),(2560,1440),(1536,864),(2048,1152),(1707,960)]

async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        for name in LAGEN:
            a=time.time();erg=dict(lage=name,sprache=SPRACHE)
            b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
            fe=K.Fenster(b,adr)
            try:
                d=tempfile.mkdtemp(prefix='r9m_')
                if SPRACHE=='de':json.dump({'version':1,'sprache':'de','einheiten':'fuss','anzeige':'vollbild'},open(d+'/einstellungen.json','w'))
                async def los():
                    s=await fe.neu('1',ordner=d);await (K.VOR.get(name) or K.TOUR[name])(s);await fe.ruhe();return s
                await asyncio.wait_for(los(),600)
                erg['seite']=(await fe.sehen())['seite']
                erg['lauf']=await fe.g.evaluate(LAUF)
                await fe.g.screenshot(path=f'{AUS}/{name}_{SPRACHE}.jpg',type='jpeg',quality=80)
                if True:   # Größen in beiden Sprachen
                    basis=await fe.g.evaluate(AUFBAU);erg['groessen']={}
                    for w,h in GROESSEN:
                        await fe.g.set_viewport_size(dict(width=w,height=h));await fe.g.wait_for_timeout(250)
                        x=await fe.g.evaluate(AUFBAU)
                        erg['groessen'][f'{w}x{h}']=dict(teile=len(x),anders=sum(1 for u,v in zip(basis,x) if any(abs(i-j)>3 for i,j in zip(u,v)))+abs(len(x)-len(basis)))
            except Exception as e:erg['fehler']=f'{type(e).__name__}: {str(e)[:200]}'
            json.dump(erg,open(f'{AUS}/{name}_{SPRACHE}.json','w'),ensure_ascii=False)
            print(name,SPRACHE,erg.get('seite'),'Läufe',len(erg.get('lauf',{}).get('aus',[])),'Texte',erg.get('lauf',{}).get('texte'),'Größen anders',sum(v['anders'] for v in erg.get('groessen',{}).values()),erg.get('fehler',''),f'{time.time()-a:.0f}s',flush=True)
            await fe.zu();await b.close()
asyncio.run(main())
