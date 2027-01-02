import time, re
async def leben(bis, sek=360, nein=(), zeig=True):
    """Spielt von selbst weiter (Mitfahrer: sagt zu allem ja, außer Stichworten in `nein`). Fragen und Zustandsänderungen ins Protokoll."""
    t0=time.time(); LOG=ORDNER+'/leben.log'
    def log(s):
        with open(LOG,'a') as f: f.write(s+'\n')
    fest=0; vorher=None
    H.setdefault('tour',0)
    while time.time()-t0<sek:
        H['zaehl']=H.get('zaehl',0)+1
        if H['zaehl']%45==0: await H['ns']['frisch']()
        if H['zaehl']%15==0: H['kern'].an(json.dumps({"seite":"menue","art":"speichern","daten":{}})); await asyncio.sleep(1.5)
        x=await roh(); s=x['steht']; txt=x['text'].replace('\n',' · ')
        merk_text(s,txt)
        kn=[k_ for k_ in x['knoepfe'] if not k_['aus']]; m=[k_['m'] for k_ in kn]
        st=await stand(); tag=st.get('heute')
        if tag and tag>=bis: break
        sig=(s,txt[:600],x['oben'])
        fest=fest+1 if sig==vorher else 0; vorher=sig
        if fest>=4:
            log('FEST '+str(tag)+' '+s+' '+txt[:900]); print('FEST',tag,s,txt[:900],m); break
        try:
            if s=='karriere_frage' or (s=='frage' and x['oben']):
                aw=[k_ for k_ in kn if k_['m'].startswith('antwort')]
                i=0
                for vor in (H.get('wunsch','Yes, men'),'Yes, let us','Yes','Marry','Ask ','Move in','We want a child','Love to'):
                    t=[j for j,a in enumerate(aw) if a['t'].startswith(vor)]
                    if t: i=t[0]; break
                if any(w.lower() in txt.lower() for w in nein) and len(aw)>1: i=len(aw)-1
                sparen=H.get('jede',1)
                if sparen>1 and ('do you do next' in txt or 'want to come along' in txt or 'asks if you want to come' in txt or 'moving on right away' in txt or 'go home or move on' in txt):
                    H['einl']=H.get('einl',0)+1
                    if H['einl']%sparen:
                        t=[j for j,a in enumerate(aw) if a['t'].startswith(('I plan it myself','Say no','Not this time','Go home'))]
                        if t: i=t[-1]
                if H.get('nie') and any(a['t'].startswith(("I'm in","Say yes","I'm coming","Plan a tour","I plan it")) for a in aw):
                    t=[j for j,a in enumerate(aw) if a['t'].startswith(('I plan it myself','Say no','Not this time','Some other time','No thanks','No.','No,'))]
                    if t: i=t[-1]
                log(f"FRAGE {tag} | {txt[:500]} || Antworten: {[a['t'] for a in aw]} -> {i}")
                if H.get('halt') and H['halt'] in txt: print('HALT',tag,txt[:500],[a['t'] for a in aw]); break
                if aw: await k(aw[min(i,len(aw)-1)]['m'])
                if 'meet again' in txt: H['date']=1
                elif 'schliessen' in m: await k('schliessen')
                else: await k(m[-1])
            elif s in('karriere_zuhause',) and not x['oben'] and H.get('date'):
                H['date']=0; await k('kzu_woche'); await warte(); await k('kfeld6_0'); await asyncio.sleep(1)
                d=H['g'].locator('[data-merk^="kw"]:visible:has-text("Dinner")')
                if await d.count():
                    log(f'DATE {tag} | '+await d.first.inner_text()); await d.first.click(); await asyncio.sleep(1.5)
                    if await H['g'].locator('[data-merk="kbehalten"]:visible').count(): await k('kbehalten')
                else: log(f'DATE {tag} | kein Knopf Date with')
                await warte(); await k('navkarriere_zuhause')
            elif s in('karriere_zuhause',) and not x['oben']:
                if 'bis' in m: await k('bis'); await asyncio.sleep(1.0)
                else: await k('navkarriere_reise')
            elif s=='karriere_reise':
                z=[k_ for k_ in m if k_ in('kzum_berg','kankommen','kpacken','kbis_da','kda')]
                if z: await k(z[0])
                elif 'bis' in m: await k('bis'); await asyncio.sleep(1.0)
                else: await k('navkarriere_zuhause')
            elif s=='packliste':
                log(f'PACK {tag} | {txt[:400]}'); await k('Start climb'); await asyncio.sleep(1.5)
            elif s=='expedition':
                if 'Back where you started' in txt and 'Go home' in txt: await klick('button:visible:has-text("Go home")',0)
                elif 'jetzt0_0' in m: log(f'EXP {tag} | {txt[:400]}'); await k('jetzt0_0'); await asyncio.sleep(2)
                elif 'ereignis' in m: log(f'BASIS {tag} | {txt[:500]}'); await k('ereignis'); await asyncio.sleep(2)
                else: log('EXP? '+txt[:600]); await k(m[-1])
            elif s=='berg':
                H['tour']+=1
                await H['ns']['klettern'](60,druck=False,wahl_ix=H['tour']%2)
            elif s=='planung' and 'zurueck' in m: await k('zurueck')
            elif s=='linie' and 'navexpedition' in m: await k('navexpedition'); await asyncio.sleep(2)
            elif s=='route' and ('planen' in m or 'vorschlagen' in m): await k('planen' if 'planen' in m else 'vorschlagen'); await asyncio.sleep(2)
            elif s=='bericht':
                log(f'BERICHT {tag} | {txt[:900]}'); await k('Next')
            elif s.startswith('karriere_'):
                log(f'SEITE {tag} {s} | {txt[:400]}'); await k('navkarriere_zuhause')
            else:
                log(f'UNBEKANNT {tag} {s} | {txt[:900]} {m}'); print('UNBEKANNT',tag,s,txt[:900],m); break
            await warte()
            await neu_seit(leise=True)
        except Exception as e:
            log(f'FEHLER {tag} {s} {e!r}'); print('FEHLER',tag,s,repr(e)[:300])
            if 'crash' in repr(e).lower() or 'Timeout' in repr(e):
                H['crash']=H.get('crash',0)+1
                if H['crash']<8: await H['ns']['frisch'](); continue
            break
    st=await stand()
    print('Stand',st.get('heute'),st.get('alter'),st.get('konto'),st.get('partner'),st.get('kinder'),st.get('beruf'),st.get('mentor'),'touren',st.get('touren'),'lebt',st.get('lebt'),'in',int(time.time()-t0),'s')
H['ns']['leben']=leben

async def frisch():
    """Speichern, Browserseite neu (gibt Speicher frei), laden; meldet, ob der Stand gleich blieb."""
    g=H['g']
    H['kern'].an(json.dumps({"seite":"menue","art":"speichern","daten":{}})); await asyncio.sleep(2)
    vor=await stand()
    br=g.context.browser; url=g.url
    g2=await br.new_page(viewport=dict(width=1280,height=720))
    await g2.expose_function('__anKern',lambda n:H['kern'].an(n))
    await g2.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
    H['kern'].g=g2; H['g']=g2; H['ns']['g']=g2
    try: await g.close()
    except Exception: pass
    await g2.goto(url); await g2.wait_for_function('document.body.getAttribute("data-steht")',timeout=120000); await warte()
    await k('laden'); await warte()
    nach=await stand()
    d={n:(vor[n],nach[n]) for n in vor if vor[n]!=nach.get(n)}
    x=await roh()
    with open(ORDNER+'/leben.log','a') as f: f.write(f"NEUGELADEN {vor.get('heute')} steht={x['steht']} Unterschiede: {str(d)[:600]}\n")
    return d
H['ns']['frisch']=frisch
