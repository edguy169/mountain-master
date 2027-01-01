async def lies(max_n=60, stopp_bei_wahl=True, zeichen=600):
    """Klickt durch Seiten mit nur einem Weg, druckt jeden neuen Text, hält bei einer echten Wahl."""
    letzter=None
    for i in range(max_n):
        x=await roh(); s=x['steht']; txt=x['text'].replace('\n',' · ')
        if txt!=letzter: print(f"[{s}] {txt[:zeichen]}"); letzter=txt
        kn=[k_ for k_ in x['knoepfe'] if not k_['aus'] and k_['m'] not in('menue','')]
        if s=='kindheit':
            a=[k_ for k_ in kn if k_['m'].startswith('antwort')]
            if len(a)>1 and stopp_bei_wahl: print('   WAHL: '+' ; '.join(f"{k_['m']}={k_['t']}" for k_ in a)); return
            if a: await k(a[0]['m']); continue
        print('   Knöpfe: '+' ; '.join(f"{k_['m']}={k_['t']}" for k_ in kn)[:1500]); return
H['ns']['lies']=lies
async def dreh():
    await g.mouse.move(600,450); await g.mouse.down(); 
    for i in range(1,9): await g.mouse.move(600+i*30,450,steps=2)
    await g.mouse.up(); await asyncio.sleep(1); await warte()
H['ns']['dreh']=dreh

H.setdefault('saetze',[])
def merk_text(s,txt):
    with open(ORDNER+'/texte.txt','a') as f: f.write(f"[{s}] {txt}\n")
async def klettern(max_n=400, druck=True, wahl_ix=0, voll=False):
    """Spielt eine Tour über die Knöpfe zu Ende. Jeder Bildschirm kommt nach texte.txt, neue Zeilen werden gedruckt."""
    gesehen=set(H.setdefault('gesehen',set())); letzte=None
    for i in range(max_n):
        x=await roh(); s=x['steht']
        if s not in('berg','expedition','packliste','frage','bericht','morgen','rueckfrage','blatt','profil','rollen','planung','linie','route') and not (x['oben']): return print('   jetzt Seite',s)
        txt=x['text'].replace('\n',' · ')
        if txt!=letzte:
            merk_text(s,txt); letzte=txt
            if druck:
                for z in x['text'].split('\n'):
                    z=z.strip()
                    if len(z)>25 and z not in gesehen: gesehen.add(z); print('   ',z)
        if s=='bericht': return print('BERICHT:',txt[:900])
        kn=[k_ for k_ in x['knoepfe'] if not k_['aus']]
        m={k_['m'] for k_ in kn}
        if x['oben']:
            c=[k_ for k_ in kn if k_['m'] not in('menue','')]
            if not c: return print('oben ohne Knopf',txt[:300])
            await k(c[min(wahl_ix,len(c)-1)]['m'] if s=='frage' else c[-1]['m']); continue
        if 'spiel2' in m and not voll and not any(k_['m']=='spiel2' and k_['an'] for k_ in kn): await k('spiel2'); continue
        w=sorted([k_ for k_ in kn if k_['m'].startswith('wahl')],key=lambda k_:int(k_['m'][4:] or 0))
        if w: await k(w[min(wahl_ix,len(w)-1)]['m']); continue
        for sel in ['.antworten .moeglich:not([disabled])','.papier.jetzt .tinte.haupt','[data-merk="ereignis"]','.papier.jetzt .tinte','.ende .haupt','.fuss .haupt','.kreuz']:
            if await g.locator('#seite '+sel).count():
                await klick('#seite '+sel,0); break
        else:
            if 'Back to you' in m: await k('Back to you'); continue
            await asyncio.sleep(3); await warte()
            if i%10==9: print('   nichts zu drücken auf',s,txt[:300]); return
    print('zu viele Klicks')
H['ns']['klettern']=klettern

SICHT2=r"""()=>{
 const u=document.getElementById('ueber'),oben=!u.hidden&&u.firstElementChild,w=oben?u:document.getElementById('seite');
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'&&c.display!=='none'};
 const kn=[];for(const e of w.querySelectorAll('[data-merk],button,input,[role=button]')){if(!sicht(e))continue;kn.push({m:e.getAttribute('data-merk')||'',t:(e.innerText||e.value||e.getAttribute('aria-label')||'').trim().replace(/\s+/g,' ').slice(0,70),aus:!!e.disabled||e.classList.contains('aus')||e.getAttribute('aria-disabled')==='true',an:e.classList.contains('an')})}
 return {steht:document.body.getAttribute('data-steht'),oben:!!oben,text:(w.innerText||'').replace(/\n{2,}/g,'\n').replace(/[ \t]+/g,' '),knoepfe:kn}}"""
async def roh2(): return await g.evaluate(SICHT2)
H['ns']['roh']=roh2
roh=roh2

async def kind(max_n=80, auto=None):
    """Kindheit: ein Weg wird geklickt, Touren werden gespielt, bei einer Wahl wird gehalten."""
    letzter=None
    for i in range(max_n):
        x=await roh(); s=x['steht']
        if s=='kindheit':
            txt=x['text'].replace('\n',' · ')
            if txt!=letzter: merk_text(s,txt); print('K:',txt[:700]); letzter=txt
            a=[k_ for k_ in x['knoepfe'] if k_['m'].startswith('antwort') and not k_['aus']]
            if len(a)==1: await k(a[0]['m']); continue
            if len(a)>1 and auto is not None:
                w=auto(a,txt)
                if w: print('   -> ',w['t']); await k(w['m']); continue
            print('   WAHL: '+' ; '.join(f"{k_['m']}={k_['t']}" for k_ in a)); return
        elif s in ('berg','expedition','packliste','morgen','bericht','frage'):
            if s=='bericht':
                print('BERICHT:',x['text'].replace('\n',' · ')[:600]); merk_text(s,x['text'].replace('\n',' · '))
                w=[k_ for k_ in x['knoepfe'] if k_['m'] in ('neue_tour',)]
                await klick('#seite .fuss .haupt',0) if not w else await k('neue_tour'); continue
            if any(k_['m']=='wahl0' and k_['aus'] for k_ in x['knoepfe']): await dreh(); await asyncio.sleep(20); await warte()
            if s=='packliste': print('   PACKSEITE:',x['text'].replace('\n',' · ')[:1500]); return
            await klettern(max_n=200, druck=False)
        else:
            print('   Seite',s,x['text'].replace('\n',' · ')[:700]); print('   Knöpfe:',' ; '.join(f"{k_['m']}={k_['t']}" for k_ in x['knoepfe'] if not k_['aus'])); return
H['ns']['kind']=kind
def spielen(a,txt):
    for k_ in a:
        if k_['t'] in ("Let's go",): return k_
H['ns']['spielen']=spielen

def alltag(a,txt):
    for k_ in a:
        if k_['t'] in ("Let's go","Now and then","Routes that suit me","Go with Alois"): return k_
H['ns']['alltag']=alltag

async def seiten(liste,pre='s'):
    for i,m in enumerate(liste):
        await k('navkarriere_zuhause'); await asyncio.sleep(.5)
        if not await k(m): continue
        await warte(); await foto(f'{pre}_{m}'); await sicht(knoepfe=True,zeichen=1800)
H['ns']['seiten']=seiten

async def weiter(n=1, z=700):
    """'Until something happens' n mal. Hält an, sobald nicht mehr die Zuhause-Seite steht."""
    for i in range(n):
        x=await roh()
        if x['steht']!='karriere_zuhause': await k('navkarriere_zuhause'); await warte()
        await k('bis'); await asyncio.sleep(1.5); await warte()
        x=await roh(); txt=x['text'].replace('\n',' · ')
        merk_text(x['steht'],txt)
        kopf=txt.find('Until something happens')
        print(f"== {x['steht']}{' (oben)' if x['oben'] else ''}: {txt[kopf+23 if kopf>=0 else 0:][:z]}")
        await neu_seit()
        if x['steht']!='karriere_zuhause' or x['oben']:
            print('   Knöpfe: '+' ; '.join(f"{k_['m']}={k_['t']}" for k_ in x['knoepfe'] if not k_['aus'] and not k_['m'].startswith('nav') and k_['m'] not in('tag','woche','menue','ich','bis'))[:900]); return
H['ns']['weiter']=weiter
