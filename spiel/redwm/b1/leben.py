import time, re
async def leben(bis, sek=360, nein=(), zeig=True):
    """Spielt von selbst weiter (Mitfahrer: sagt zu allem ja, außer Stichworten in `nein`). Fragen und Zustandsänderungen ins Protokoll."""
    t0=time.time(); LOG=ORDNER+'/leben.log'
    def log(s):
        with open(LOG,'a') as f: f.write(s+'\n')
    fest=0; vorher=None
    H.setdefault('tour',0)
    while time.time()-t0<sek:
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
                if any(w.lower() in txt.lower() for w in nein) and len(aw)>1: i=len(aw)-1
                log(f"FRAGE {tag} | {txt[:500]} || Antworten: {[a['t'] for a in aw]} -> {i}")
                if aw: await k(aw[min(i,len(aw)-1)]['m'])
                elif 'schliessen' in m: await k('schliessen')
                else: await k(m[-1])
            elif s in('karriere_zuhause',) and not x['oben']:
                if 'bis' in m: await k('bis'); await asyncio.sleep(1.0)
                else: await k('navkarriere_reise')
            elif s=='karriere_reise':
                z=[k_ for k_ in m if k_ in('kzum_berg','kankommen','kpacken')]
                if z: await k(z[0])
                elif 'bis' in m: await k('bis'); await asyncio.sleep(1.0)
                else: await k('navkarriere_zuhause')
            elif s=='packliste':
                log(f'PACK {tag} | {txt[:400]}'); await k('Start climb'); await asyncio.sleep(1.5)
            elif s=='expedition':
                if 'Back where you started' in txt and 'Go home' in txt: await klick('button:visible:has-text("Go home")',0)
                elif 'jetzt0_0' in m: log(f'EXP {tag} | {txt[:400]}'); await k('jetzt0_0'); await asyncio.sleep(2)
                else: log('EXP? '+txt[:600]); await k(m[-1])
            elif s=='berg':
                H['tour']+=1
                await H['ns']['klettern'](60,druck=False,wahl_ix=H['tour']%2)
            elif s=='bericht':
                log(f'BERICHT {tag} | {txt[:900]}'); await k('Next')
            elif s.startswith('karriere_'):
                log(f'SEITE {tag} {s} | {txt[:400]}'); await k('navkarriere_zuhause')
            else:
                log(f'UNBEKANNT {tag} {s} | {txt[:900]} {m}'); print('UNBEKANNT',tag,s,txt[:900],m); break
            await warte()
            await neu_seit(leise=True)
        except Exception as e:
            log(f'FEHLER {tag} {s} {e!r}'); print('FEHLER',tag,s,repr(e)[:300]); break
    st=await stand()
    print('Stand',st.get('heute'),st.get('alter'),st.get('konto'),st.get('partner'),st.get('kinder'),st.get('beruf'),st.get('mentor'),'touren',st.get('touren'),'lebt',st.get('lebt'),'in',int(time.time()-t0),'s')
H['ns']['leben']=leben
