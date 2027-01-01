"""Prüfer 9: Dauerspieler. Spielt über die echten Knöpfe, misst jede Seite nach und macht von jeder neuen Ansicht ein Bild.
Aufruf: python3 spiel/redproto9/spieler.py NAME [NAME ...]   (Namen siehe LAEUFE unten, Ergebnis in $R9/lauf/NAME/)"""
import sys,os,json,asyncio,subprocess,tempfile,time,random,re,hashlib,traceback,shutil
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.dirname(HIER))
R9=os.environ.get('R9','/tmp/r9')
# New career steht erst im Menü, wenn der World Mode fertig ist
if any('kind' in a for a in sys.argv[1:]):os.environ['MM_KARRIERE']='1'
import probe_oberflaeche as P
from probe_touren import VORAB
from playwright.async_api import async_playwright

# Läuft in der Seite: alles, was man gerade drücken kann, und der sichtbare Zustand
SEHEN=r'''()=>{
 const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U,B=document.getElementById('buehne');
 const s=B.getBoundingClientRect(),f=s.width/1600;
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const extra=[...document.querySelectorAll('.lehrblatt:not([hidden]) button, .klappliste button')];
 const K=[...new Set([...W.querySelectorAll('button,.teil,input'),...extra])].filter(sicht).map(e=>{const r=e.getBoundingClientRect();
   return {merk:e.getAttribute('data-merk')||'',kl:e.className,text:(e.textContent||e.value||'').trim().replace(/\s+/g,' ').slice(0,70),name:e.getAttribute('aria-label')||'',aus:!!e.disabled,aussen:(r.bottom>s.bottom+1||r.top<s.top-1)}});
 // Rollkästen mit verstecktem Inhalt
 const rollt=[];for(const e of W.querySelectorAll('*')){if(!sicht(e))continue;const c=getComputedStyle(e);if(/auto|scroll/.test(c.overflowY)&&e.scrollHeight>e.clientHeight+4)rollt.push({wo:(e.id||e.className)+'',sieht:e.clientHeight,ist:e.scrollHeight,balken:e.offsetWidth-e.clientWidth})}
 // Verkleinerte Schrift (Zeichnung gestaucht) und abgeschnittene Zeilen mit Auslassung
 const klein=[],punkte=[];for(const e of W.querySelectorAll('*')){if(e.children.length||!e.textContent.trim()||!sicht(e)||e.closest('svg'))continue;const g=parseFloat(getComputedStyle(e).fontSize),r=e.getBoundingClientRect();
   let m=1;for(let p=e;p&&p!==B;p=p.parentElement){const t=getComputedStyle(p).transform;if(t&&t!=='none'){const v=t.match(/matrix\(([^,]+)/);if(v)m*=parseFloat(v[1])}}
   if(g*m<12.5)klein.push({text:e.textContent.trim().slice(0,40),px:Math.round(g*m*10)/10,kl:(e.closest('[class]')||{}).className+''});
   if(e.scrollWidth>e.clientWidth+1&&getComputedStyle(e).textOverflow==='ellipsis')punkte.push(e.textContent.trim().slice(0,60))}
 const text=W.innerText;
 const klassen=[...new Set([...W.querySelectorAll('[class]')].filter(sicht).map(e=>typeof e.className==='string'?e.className:'').filter(x=>x&&!/gesicht|rundbild|zeichnung/.test(x)))].sort();
 return {seite:document.body.getAttribute('data-steht'),ueber:!U.hidden,knoepfe:K,rollt,klein,punkte,text,klassen,lehre:document.body.getAttribute('data-lehre')||''}}'''

M=lambda m:f'[data-merk="{m}"]';F='.fuss .haupt'

class Lauf:
    def __init__(s,name,b,adr):
        s.name=name;s.b=b;s.adr=adr;s.aus=f'{R9}/lauf/{name}';shutil.rmtree(s.aus,ignore_errors=True);os.makedirs(s.aus+'/b')
        s.sig={};s.funde={};s.texte={};s.knoepfe={};s.wege={};s.nr=0;s.bilder=0;s.log=open(s.aus+'/schritte.jsonl','w');s.letzte=None
    async def start(s,saat=1,sprache='en',fuss=False,w=1600,h=900):
        s.ordner=tempfile.mkdtemp(prefix='r9s_')
        json.dump({'version':1,'sprache':sprache,'einheiten':'fuss' if fuss else 'meter','anzeige':'vollbild'},open(s.ordner+'/einstellungen.json','w'))
        P.SAAT=str(saat);s.sprache=sprache;s.fuss=fuss;s.saat=saat;s.kern=P.Kern();await s.kern.start(s.ordner)
        g=await s.b.new_page(viewport=dict(width=w,height=h));s.fehler=[];s.tot=False
        g.on('pageerror',lambda e:s.fehler.append(str(e)));g.on('console',lambda m:s.fehler.append(m.text) if m.type=='error' else None)
        g.on('response',lambda r:s.fehler.append(f'{r.status} {r.url}') if r.status==404 else None)
        await g.expose_function('__anKern',lambda n:s.kern.an(n))
        await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
        await g.add_init_script(VORAB)
        s.kern.seiten=[g];await g.goto(s.adr+'spiel/oberflaeche/index.html?bildpunkte=.5');s.g=g;s.s=P.Seite(g,s.kern);await s.s.steht('start');await s.s.malen(False)
    async def wo(s):return await s.g.evaluate('document.body.getAttribute("data-steht")')
    async def klick(s,css=None,merk=None,text=None,warte=True):
        """Ein echter Mausklick. Wartet, bis der Kern geantwortet hat."""
        l=s.g.locator(css or M(merk)) if not text else s.g.locator('button:visible',has_text=text)
        await l.first.click(timeout=15000)
        await s.ruhe()
    async def ruhe(s):
        await s.g.wait_for_function('!!document.body.getAttribute("data-steht")',timeout=120000)
        for _ in range(3):await s.g.evaluate(P.RUHE)      # Klick, dann "zeige", dann die Werte der neuen Seite
        await s.g.wait_for_function('!!(document.getElementById("seite").children.length||document.getElementById("ueber").children.length)',timeout=120000)
        await s.g.wait_for_timeout(15)
    async def sieh(s,tat='',bild=None):
        x=await s.g.evaluate(SEHEN);s.nr+=1
        stamm=lambda m:re.sub(r'[-_]?\d+','#',m.split('_ROUTE')[0])
        merks=sorted({stamm(k['merk']) for k in x['knoepfe'] if k['merk'] and not k['merk'].startswith(('eintrag','massiv','region_','berg_','ort','taufe'))})
        kl=sorted({re.sub(r'\d+','',c) for c in x['klassen']})
        sig=(x['seite'],x['ueber'],tuple(merks),tuple(kl))
        h=hashlib.md5(repr(sig).encode()).hexdigest()[:8]
        neu=h not in s.sig
        a=await s.g.evaluate(P.PRUEF)
        probleme=[('pruef',p) for p in a]
        probleme+=[('rollt',f"{r['wo']} zeigt {r['sieht']} von {r['ist']}, Balken {r['balken']}") for r in x['rollt']]
        probleme+=[('klein',f"{k['kl']} {k['px']}px: {k['text']}") for k in x['klein']]
        probleme+=[('punkte',p) for p in x['punkte']]
        probleme+=[('aussen',f"{k['merk']} {k['text']}") for k in x['knoepfe'] if k['aussen']]
        luecke=re.search(r'.{0,30}(\{[a-z_]+\}|\[[a-z0-9]+\.[a-z_0-9.]+\]|undefined|NaN).{0,30}',x['text'])
        if luecke:probleme.append(('luecke',luecke.group(0)))
        if s.fehler:probleme+=[('konsole',e) for e in s.fehler];s.fehler.clear()
        neue_probleme=[]
        for art,p in probleme:
            schl=art+' '+x['seite']+' '+re.sub(r'\d+','#',p)[:90]
            if schl not in s.funde:s.funde[schl]=dict(art=art,seite=x['seite'],was=p,schritt=s.nr,bild=None);neue_probleme.append(schl)
            s.funde[schl]['n']=s.funde[schl].get('n',0)+1
        for k in x['knoepfe']:
            schl=f"{x['seite']}|{stamm(k['merk']) or k['kl']}"
            e=s.knoepfe.setdefault(schl,dict(texte={},an=0,aus=0,schritt=s.nr))
            e['aus' if k['aus'] else 'an']+=1
            if len(e['texte'])<40:e['texte'].setdefault(k['text'] or k['name'],1)
        for z in x['text'].split('\n'):
            z=z.strip()
            if len(z)>1:s.texte.setdefault(z,(x['seite'],s.nr))
        if s.letzte:s.wege.setdefault(f"{s.letzte}>{x['seite']}",[tat,s.nr])
        s.letzte=x['seite']
        datei=None
        if neu or bild or [p for p in neue_probleme if not p.startswith('aussen')]:
            if s.bilder<500:
                datei=f'b/{s.nr:05d}_{x["seite"]}{"_"+bild if bild else ""}.jpg'
                try:
                    await s.s.malen(True);await s.s.foto_in(f'{s.aus}/{datei}');await s.s.malen(False)
                except Exception as e:print('  Bild ging nicht',s.nr,str(e)[:150],flush=True);datei=None
                s.bilder+=1
            for p in neue_probleme:s.funde[p]['bild']=datei
        if neu:s.sig[h]=dict(seite=x['seite'],ueber=x['ueber'],merks=merks,klassen=kl,schritt=s.nr,bild=datei)
        s.log.write(json.dumps(dict(nr=s.nr,tat=tat,seite=x['seite'],sig=h,bild=datei,text=x['text'],aus=[(k['merk'],k['text']) for k in x['knoepfe'] if k['aus']]),ensure_ascii=False)+'\n')
        return x
    def ende(s):
        json.dump(dict(sig=s.sig,funde=s.funde,knoepfe=s.knoepfe,wege=s.wege,schritte=s.nr,saat=s.saat,sprache=s.sprache,fuss=s.fuss),open(s.aus+'/ergebnis.json','w'),ensure_ascii=False,indent=0)
        json.dump(s.texte,open(s.aus+'/texte.json','w'),ensure_ascii=False);s.log.close()

async def foto_in(s,datei):
    await s.g.evaluate('document.fonts.ready')
    try:await s.g.wait_for_function('[...document.querySelectorAll(".gesicht")].every(e=>e.querySelector("img"))',timeout=1500)
    except Exception:pass
    try:await s.berg(60)
    except Exception:pass
    await s.g.screenshot(path=datei,type='jpeg',quality=72)
P.Seite.foto_in=foto_in

# ---------- Wählen auf der Seite Ort und Zeit ----------
async def nimm(L,zeile,text):
    await L.klick(merk=zeile+'_liste')
    alle=await L.g.locator('.klappliste .eintrag').all_inner_texts()
    if await L.g.locator('.klappliste input').count():await L.g.locator('.klappliste input').fill(text)
    l=L.g.locator(f'.klappliste .eintrag:text-is("{text}")')
    if await l.count():await l.first.click(timeout=8000);await L.ruhe()
    else:
        print(f'  {L.name}: {zeile} {text} gibt es nicht, zur Wahl {alle[:12]}',flush=True);await L.g.keyboard.press('Escape')
async def wert(L,zeile):
    return await L.g.evaluate("z=>{const e=document.querySelector('[data-merk=\"'+z+'1\"]');return e?e.closest('.zeile').querySelector('.wert').innerText.trim():''}",zeile)
async def bis_wert(L,zeile,passt,n=40):
    for _ in range(n):
        w=await wert(L,zeile)
        if passt(w):return w
        if not await L.g.locator(M(zeile+'1')+':not([disabled])').count():break
        await L.klick(merk=zeile+'1')
    return await wert(L,zeile)
async def gebiet(L,wort):
    await L.klick(merk='gebiet_liste');await L.sieh('Liste der Gegenden')
    await L.g.locator('[data-merk=suche]').fill(wort);await L.g.wait_for_timeout(80)
    await L.klick(css='.gegend >> nth=0')

# ---------- Der Zufallsspieler ----------
def gewicht(seite,k,ueber,o):
    m=k['merk'];c=k['kl'];t=k['text']
    if k['aus'] or t in('Quit','Beenden') or m in('ordner','tod1','tod-1') or 'Open the folder' in t or 'Ordner' in t or 'Quit' in t or 'Spiel beenden' in t:return 0
    if m.startswith(('wahl','antwort')):
        if re.search(r'Turn back|Umkehren|Give up|Aufgeben|Abbrechen',t):return o.get('umkehren',.4)
        return 30
    if seite=='berg':
        if m=='spiel2':return o.get('ende',.05)
        if m.startswith('spiel'):return .3
        if m=='umplanen':return o.get('umplanen',.5)
        if 'weiter' in c or m.startswith('nav') or m in('ich','menue'):return .4
        if m.startswith('abstand'):return 1
        if m=='einsatz_abbrechen':return .2
        return .3
    if seite=='expedition':
        if c.startswith('tinte') and m.startswith('jetzt'):return 14
        if m=='ereignis':return 16
        if m=='woche':return 2
        if m=='tag':return 3
        if m.startswith('gruppe') or m=='einteilen':return o.get('einteilen',3)
        if m=='navberg':return 10
        if 'lagerschild' in c or 'wandschild' in c:return 1
        return .7
    if seite=='abenteuer':
        if m=='ereignis':return 20
        if m=='tag':return 5
        if m=='bericht':return 40
        return 1
    if seite=='morgen':
        if 'haupt' in c:return 6
        if m.startswith('aufgabe') or 'aufgabe' in c:return 4
        if 'person' in c:return 2
        return .7
    if seite=='frage':return 10 if 'moeglich' in c else .3
    if seite=='planung':
        if m=='zurueck':return 12
        if m=='absagen':return o.get('absagen',.2)
        return 1
    if seite=='linie':
        if m=='planen':return 6
        if m=='zurueck':return 4
        if m in('fertig',):return 5
        return 1
    if seite=='route':return 6 if m=='zurueck' else 2
    if seite=='bericht':
        if m.startswith(('New','Neue')) or 'haupt' in c:return 0
        return 3
    if seite=='packliste':
        if 'haupt' in c:return 8
        return .3
    if seite in('blatt','profil','menue','rollen','einstellungen','rueckfrage'):
        if 'kreuz' in c:return 8
        if seite=='menue' and m=='speichern':return 2
        if seite=='menue':return .1
        if seite=='einstellungen':return 6 if 'haupt' in c else 0
        if seite=='profil' and ('Edit' in t or 'Ändern' in t):return 0
        return 2
    if seite=='kindheit':return 12 if 'gross' in c else 2
    if seite in('ziel','team','proviant'):return 10 if 'haupt' in c else .2
    return 1

async def spiele(L,r,o,hoechstens=350,dauer=900,bis=('bericht',)):
    a=time.time();gleich=0;vorher=None
    for i in range(hoechstens):
        if time.time()-a>dauer:break
        x=await L.g.evaluate(SEHEN)
        seite=x['seite'];ks=x['knoepfe']
        if seite in bis:break
        w=[gewicht(seite,k,x['ueber'],o) for k in ks]
        if seite=='kindheit' or x['lehre']:
            pass
        if not any(w):
            print('  Sackgasse?',seite,[k['merk'] or k['text'] for k in ks],flush=True);await L.sieh('Sackgasse','sack');break
        n=r.choices(range(len(ks)),w)[0];k=ks[n]
        tat=f"{seite}: {k['merk'] or k['kl']} «{(k['text'] or k['name'])[:40]}»"
        try:
            if k['merk']:
                loc=L.g.locator(M(k['merk']))
                if await loc.count()>1:loc=L.g.locator(M(k['merk'])+':visible')
                await loc.last.click(timeout=8000)
            else:
                idx=sum(1 for j in ks[:n] if not j['merk'] and j['kl']==k['kl'] and j['text']==k['text'])
                sel='button.'+'.'.join(k['kl'].split()) if k['kl'] else 'button'
                loc=L.g.locator(sel+':visible',has_text=k['text']) if k['text'] else L.g.locator(sel+':visible')
                await loc.nth(idx).click(timeout=8000)
            await L.ruhe()
        except Exception as e:
            L.funde.setdefault('klick '+tat[:80],dict(art='klick',seite=seite,was=tat+' :: '+str(e).split('\n')[0][:200],schritt=L.nr,bild=None,n=1));await L.sieh(tat+' GING NICHT','klick')
            continue
        y=await L.sieh(tat)
        if y['text']==x['text'] and y['seite']==seite and y['ueber']==x['ueber'] and 'aria' not in tat:
            schl=f"wirkungslos {seite} {re.sub(r'[0-9]+','#',k['merk'] or k['text'])}"
            L.funde.setdefault(schl,dict(art='wirkungslos',seite=seite,was=tat,schritt=L.nr,bild=None,n=0))['n']+=1
        gleich=gleich+1 if y['text']==vorher else 0;vorher=y['text']
        if gleich>25:print('  steht still auf',y['seite'],flush=True);await L.sieh('steht still','still');break
    return await L.wo()

# ---------- Läufe ----------
async def tour(L,r,gegend=None,route=None,berg=None,jahr=None,monat=None,stil=0,leute=None,o={},vorlage=None,zeit=False,zeilen={},**kw):
    await L.sieh('Start');await L.klick(merk='neue_tour');await L.sieh('Single climb')
    if gegend:await gebiet(L,gegend)
    if jahr:await nimm(L,'jahr',str(jahr))
    if berg:await nimm(L,'berg',berg)
    if monat:await nimm(L,'monat',monat)
    if route:await nimm(L,'route',route)
    for _ in range(stil):await L.klick(merk='stil1')
    for z,n in zeilen.items():
        for _ in range(n):
            if await L.g.locator(M(z+'1')+':not([disabled])').count():await L.klick(merk=z+'1')
    await L.sieh('Ort und Zeit gewählt','ziel')
    await L.klick(css=F);await L.sieh('Team')
    if leute is not None:
        for _ in range(12):
            n=await L.g.locator('.mitglied').count()
            if n>leute and await L.g.locator(M(f'weg{n-1}')).count():await L.klick(merk=f'weg{n-1}')
            elif n<leute:
                if vorlage:await bis_vorlage(L,vorlage);await L.klick(merk='aus_vorlage')
                else:await L.klick(css='.dazu .gross >> nth=1')
            else:break
        await L.sieh(f'Team mit {leute}','team')
    if await L.g.locator(F).count()==0:await L.sieh('Weiter gesperrt','gesperrt');return
    await L.klick(css=F);await L.sieh('Packliste')
    await L.klick(css=F);await L.sieh('Los')
    await spiele(L,r,o,**kw)
    await nachher(L,r)
async def bis_vorlage(L,name):
    for _ in range(9):
        if name in await L.g.locator(M('aus_vorlage')).inner_text():return
        await L.klick(merk='vorlage1')
async def nachher(L,r):
    if await L.wo()!='bericht':return
    await L.sieh('Bericht','bericht')
    for t in('What happened after','Was danach geschah'):
        if await L.g.locator('button:visible',has_text=t).count():
            await L.klick(text=t);await L.sieh(t,'danach')
    await L.klick(css='.fuss .gross >> nth=0');await L.sieh('Nachlesen','tagebuch')
    if await L.g.locator('#ueber .kreuz').count():await L.klick(css='#ueber .kreuz')

async def abenteuer(L,r,nr=0,o={},**kw):
    await L.sieh('Start');await L.klick(merk='neue_tour')
    await L.klick(merk='art1');await L.sieh('Abenteuer wählen','art')
    await L.klick(merk='gebiet_liste');await L.sieh('Liste')
    alle=[]
    for i in range(await L.g.locator('.region').count()):
        await L.g.locator('.region').nth(i).click();alle+=[(i,m) for m in await L.g.evaluate("[...document.querySelectorAll('.gegend')].map(e=>e.getAttribute('data-merk'))")]
    reg,m=sorted(set(alle),key=lambda x:x[1])[nr%len({a for _,a in alle})]
    await L.g.locator('.region').nth(reg).click();await L.klick(merk=m);await L.sieh(m,'ziel')
    await L.klick(css=F);await L.sieh('Team')
    for _ in range(r.randint(0,3)):
        if await L.g.locator('.dazu .gross').count():await L.klick(css='.dazu .gross >> nth=1')
    await L.sieh('Team','team')
    if not await L.g.locator(F).count():await L.klick(css='.dazu .gross >> nth=1')
    await L.klick(css=F);await L.sieh('Vorräte','proviant')
    await L.klick(css=F);await L.sieh('Los')
    await spiele(L,r,o,**kw);await nachher(L,r)

async def kindheit(L,r,region=0,o={},**kw):
    await L.sieh('Start');await L.klick(merk='karriere');await L.sieh('Karriere')
    await L.klick(merk='kindheit');await L.sieh('Heimat')
    for _ in range(region):await L.klick(merk='region1')
    for x in range(4):
        await L.sieh('neu');await L.klick(css=F)
    for i in range(500):
        x=await L.wo()
        await L.sieh('Kindheit')
        if x=='kindheit':
            if await L.g.locator('.wochenplan').count():
                for j in range(6):await L.klick(merk=('fels','ausdauer','kraft','eis')[j%4]+'1') if await L.g.locator(M(('fels','ausdauer','kraft','eis')[j%4]+'1')+':not([disabled])').count() else None
                await L.sieh('Plan','plan')
            n=await L.g.locator('.wege button:not([disabled])').count()
            if not n:await L.sieh('Sackgasse','sack');break
            await L.klick(css=f'.wege button:not([disabled]) >> nth={0 if r.random()<.8 else r.randrange(n)}')
        elif x=='berg':
            if not await L.g.locator('.moeglich:not([disabled])').count():
                await L.s.malen(True);await L.s.berg();box=await L.g.locator('#ansicht canvas.gl').bounding_box();cx,cy=box['x']+box['width']/2,box['y']+box['height']/2
                await L.g.mouse.move(cx,cy);await L.g.mouse.down();await L.g.mouse.move(cx+120,cy,steps=4);await L.g.mouse.up();await L.s.malen(False);await L.ruhe();continue
            await L.klick(css=f'.moeglich:not([disabled]) >> nth=0')
        elif x=='expedition':await L.klick(css='.papier.jetzt .tinte >> nth=0')
        elif x in('ziel','packliste'):await L.klick(css=F)
        elif x=='linie':
            if await L.g.locator(M('planen')+':not([disabled])').count():await L.klick(merk='planen')
            else:await L.klick(merk='fertig')
        elif x=='bericht':await L.klick(css=F)
        elif x in('frage','morgen'):await L.klick(css='#ueber button >> nth=1')
        elif x in('team','start'):break
        else:await L.sieh('unbekannt','unbekannt');break

async def rettung(L,r,not_='voraus',team=5,gegend='Eiger',route=None,jahr=1966,monat='July',stil=0,vorher=4,o={},pfeile=(),**kw):
    await L.sieh('Start');await L.klick(merk='neue_tour')
    await gebiet(L,gegend);await nimm(L,'jahr',str(jahr));await nimm(L,'monat',monat)
    if route:await nimm(L,'route',route)
    for _ in range(stil):await L.klick(merk='stil1')
    for m in pfeile:await L.klick(merk=m)
    await L.klick(css=F)
    for _ in range(12):
        if await L.g.locator(M('weg1')).count():await L.klick(merk='weg1')
    await bis_vorlage(L,'Elite' if L.sprache=='en' else 'Elite')
    for _ in range(team-1):await L.klick(merk='aus_vorlage')
    await L.klick(css=F);await L.klick(css=F)
    for _ in range(20):
        x=await L.wo()
        if x=='berg':break
        if x=='frage':await L.klick(css='#ueber .moeglich >> nth=0')
        elif await L.g.locator('.jetzt .tinte').count():await L.klick(css='.jetzt .tinte >> nth=0')
        elif await L.g.locator(M('tag')).count():await L.klick(merk='tag')
    await L.sieh('am Berg')
    for _ in range(vorher):
        if await L.g.locator('.antworten .moeglich:not([disabled])').count():await L.klick(css='.antworten .moeglich:not([disabled]) >> nth=0')
    L.kern.an('!not '+not_);await L.g.wait_for_timeout(300);await L.ruhe();await L.sieh('Notlage '+not_,'not')
    await spiele(L,r,o,**kw);await nachher(L,r)

LAEUFE={
 'tour_klein':(tour,dict(),1,'en',False),
 'tour_nose':(tour,dict(route='The Nose',leute=2),2,'en',False),
 'tour_nose_de':(tour,dict(route='The Nose',leute=3),3,'de',True),
 'tour_eiger':(tour,dict(gegend='Eiger',jahr=1966,monat='July',leute=4),4,'en',False),
 'tour_eiger_de':(tour,dict(gegend='Eiger',jahr=1938,monat='März',leute=2,o=dict(umplanen=3)),5,'de',False),
 'tour_allein':(tour,dict(gegend='Eiger',stil=1,o=dict(umplanen=2)),6,'en',True),
 'tour_allein_ohne':(tour,dict(stil=2,zeilen={}),7,'de',True),
 'tour_zwoelf':(tour,dict(route='The Nose',leute=12),8,'en',False),
 'tour_zwoelf_de':(tour,dict(gegend='Mont Blanc',leute=12),9,'de',True),
 'tour_uhr':(tour,dict(route='The Nose',leute=2,zeilen=dict(zeit=1,funk=1,radio=1)),10,'en',False),
 'exp_everest':(tour,dict(gegend='Everest',stil=5,leute=12,o=dict(einteilen=6)),11,'en',False),
 'exp_everest_de':(tour,dict(gegend='Everest',stil=4,leute=12,o=dict(einteilen=8)),12,'de',True),
 'exp_klein':(tour,dict(gegend='Everest',stil=0,leute=2),13,'en',True),
 'exp_k2':(tour,dict(gegend='K2',stil=5,leute=8,o=dict(einteilen=8)),14,'de',False),
 'exp_nanga':(tour,dict(gegend='Nanga',stil=4,leute=6,o=dict(einteilen=8,absagen=.6)),15,'en',False),
 'abt_0':(abenteuer,dict(nr=0),20,'en',False),
 'abt_1':(abenteuer,dict(nr=5),21,'de',True),
 'abt_2':(abenteuer,dict(nr=10),22,'en',True),
 'abt_3':(abenteuer,dict(nr=15),23,'de',False),
 'abt_4':(abenteuer,dict(nr=17),24,'en',False),
 'abt_5':(abenteuer,dict(nr=3),25,'de',True),
 'kind_0':(kindheit,dict(),30,'en',False),
 'kind_1_de':(kindheit,dict(region=3),31,'de',True),
 'ret_voraus':(rettung,dict(not_='voraus'),40,'en',False),
 'ret_voraus_de':(rettung,dict(not_='voraus'),41,'de',True),
 'ret_ich':(rettung,dict(not_='ich',team=1,jahr=1985),42,'en',False),
 'ret_alle_tot':(rettung,dict(not_='alle_tot',team=1,jahr=1985),43,'de',False),
 'ret_ich_tot':(rettung,dict(not_='ich_tot',team=4),44,'en',True),
 'ret_versch':(rettung,dict(not_='verschuettet',team=4,jahr=1985),45,'de',True),
 'ret_fest':(rettung,dict(not_='fest',team=1,jahr=2010,gegend='El Capitan',monat='June',route='Freerider',pfeile=('solo1','freisolo1')),46,'en',False),
 'ret_suche':(rettung,dict(not_='fehlt',team=6,gegend='Everest',jahr=1963,monat='April',stil=5,vorher=0),47,'en',False),
 'ret_partner':(rettung,dict(not_='partner',team=2),48,'de',False),
}

async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        for name in sys.argv[1:]:
            b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
            f,kw,saat,spr,fuss=LAEUFE[name];L=Lauf(name,b,adr);a=time.time()
            try:
                await L.start(saat,spr,fuss);await asyncio.wait_for(f(L,random.Random(saat),**kw),1050)
            except Exception as e:
                print(name,'ABBRUCH',type(e).__name__,str(e).split('\n')[0][:300],flush=True);traceback.print_exc(limit=-3)
                try:await L.sieh('Abbruch','abbruch')
                except Exception:pass
            L.ende();print(f'{name}: {L.nr} Schritte, {len(L.sig)} Ansichten, {len(L.funde)} Messmeldungen, {L.bilder} Bilder, {time.time()-a:.0f} s',flush=True)
            try:await L.g.close();await L.kern.ende()
            except Exception:pass
            await b.close()
asyncio.run(main())
