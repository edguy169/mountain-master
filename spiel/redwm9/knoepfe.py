"""Listen 2, 3 und 6: jeden Knopf jeder Seite einmal drücken (je Sorte bis zu drei), sehen was geschieht, Stand vergleichen.
Aufruf: python3 spiel/redwm9/knoepfe.py STAND [SEITE,SEITE]   Ergebnis $R9/kn/STAND.json, schon Gedrücktes wird übersprungen."""
from wm import *
os.makedirs(R+'/kn',exist_ok=True)
def sorte(k):return re.sub(r'\d+','#',k['merk']) or (k['kl'].split()[0] if k['kl'] else k['text'][:12])
KNOPF=r'''i=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const K=[...W.querySelectorAll('button,a.wort,input'),...document.querySelectorAll('.klappliste button')].filter(sicht);const e=K[i];e.scrollIntoView({block:'nearest'});const r=e.getBoundingClientRect();return [r.left+r.width/2,r.top+r.height/2]}'''
def gemeinsam(k):return k['merk'].startswith('navkarriere') or k['merk'] in('ich','menue','tag','woche','bis','fragen')
async def tun(fe):
    st=sys.argv[1];nur=sys.argv[2].split(',') if len(sys.argv)>2 else None;datei=f'{R}/kn/{st}.json'
    erg=json.load(open(datei)) if os.path.exists(datei) else {};a=time.time()
    await fe.laden(st);basis=await fe.speicher()
    async def hin(pfad,neu=False):
        if neu:await fe.laden(st)
        await fe.weg(pfad)
    erstes=True
    for name,pfad in WEGE.items():
        if nur and name not in nur:continue
        if erg.get(name,{}).get('fertig'):continue
        e=erg.setdefault(name,dict(knoepfe={}))
        try:await hin(pfad,True)
        except Exception as x:e.update(weg_fehlt=str(x).split('\n')[0][:150],fertig=True);continue
        try:
         z=await fe.sehen()
         if z['ueber']:
            c=fe.g.locator('#ueber .kreuz, #ueber [data-merk=schliessen]')
            if await c.count():await c.first.click();await fe.ruhe()
            s0=await fe.speicher();await hin(pfad,True)
         else:s0=await fe.speicher()
        except Exception as x:e.update(ansehen_fehler=str(x).split('\n')[0][:150]);z=await fe.sehen();s0=None;await fe.laden(st);await hin(pfad)
        e['ansehen']=gleich(basis,s0) if s0 and basis else ['nicht gespeichert'];e['seite']=z['seite']
        je={};liste=[]
        for i,k in enumerate(z['knoepfe']):
            so=sorte(k);je[so]=je.get(so,0)+1;key=f"{i}:{k['merk'] or so}"
            r=e['knoepfe'].setdefault(key,dict(merk=k['merk'],text=k['text'] or k['name'],sorte=so,aus=k['aus'],grund=k['grund'],an=k['an']))
            if k['aus'] or 'seite_danach' in r or 'ausgelassen' in r:continue
            if gemeinsam(k) and name not in('zuhause','berg','alle'):r['ausgelassen']='Rahmen, auf anderer Seite gedrückt';continue
            if je[so]>(2 if len(z['knoepfe'])>45 else 3):r['ausgelassen']='gleiche Sorte';continue
            if k['text'] in('Quit','Open the folder with saved games'):r['ausgelassen']='eigene Prüfung';continue
            liste.append((i,k,r))
        frisch=True
        for i,k,r in liste:
            if time.time()-a>1080:json.dump(erg,open(datei,'w'),ensure_ascii=False);print(st,'Zeit um bei',name);return
            try:
                if not frisch:await hin(pfad,True)
                vor=await fe.sehen()
                if len(vor['knoepfe'])<=i or (vor['knoepfe'][i]['merk']!=k['merk']):r['fehler']='Lage nicht gleich';frisch=False;continue
                x,y=await fe.g.evaluate(KNOPF,i);fe.post.clear();fe.fehler.clear()
                await fe.s.einzeln();await fe.g.mouse.click(x,y);await fe.ruhe();n=await fe.sehen()
                r['post']=[f"{p.get('art')} {json.dumps(p.get('daten'),ensure_ascii=False)[:60]}" for p in fe.post if p.get('art')!='start_fragen'][:3]
                r['seite_danach']=n['seite'];r['ueber']=n['ueber']
                va=vor['text'].split('\n');na=n['text'].split('\n');r['neu']=[l for l in na if l not in va][:8];r['weg']=[l for l in va if l not in na][:5]
                r['knoepfe_anders']=[(q['merk'],q['aus'],q['an']) for q in n['knoepfe']]!=[(q['merk'],q['aus'],q['an']) for q in vor['knoepfe']]
                if fe.fehler:r['konsole']=fe.fehler[:3]
                if n['seite']=='start' or n['seite']=='menue':r['stand']=[];frisch=False
                else:
                    sp=None
                    if not n['ueber']:sp=await fe.speicher()
                    else:
                        r['ueber_text']=n['text'][:400]
                        c=fe.g.locator('#ueber .kreuz, #ueber [data-merk=schliessen]')
                        if await c.count():
                            await c.first.click();await fe.ruhe();await fe.fragen_zu()
                            if not await fe.ueber():sp=await fe.speicher()
                    r['stand']=gleich(basis,sp) if sp else None
                    frisch=not r['stand'] and r['stand'] is not None and n['seite']==vor['seite'] and n['text']==vor['text'] and not r['knoepfe_anders'] and not n['ueber']
            except Exception as x:r['fehler']=f'{type(x).__name__}: {str(x)[:200]}';frisch=False
        e['fertig']=True;json.dump(erg,open(datei,'w'),ensure_ascii=False)
        print(st,name,len(e['knoepfe']),'Knöpfe,',sum('seite_danach' in r for r in e['knoepfe'].values()),'gedrückt,',round(time.time()-a),'s',flush=True)
    json.dump(erg,open(datei,'w'),ensure_ascii=False);print(st,'FERTIG',round(time.time()-a))
asyncio.run(mit_browser(tun))
