"""Probe für FIX-14 Teil A: Bilder mit langen Namen, vielen Leuten und deutschem Text, der Doppelklick, und die Seite hinter einem Fenster nach dem Laden.
Die Werte kommen vom Kern, hier werden nur Namen, Zustände und Mengen übertrieben. So sieht man in Sekunden, was sonst erst nach vielen Spielen auftritt."""
import sys,json
LANG=['Maximiliano-Wolfgang','Jean-Christophe','Stanisława','Bartholomäus','Guoqiang','Ngawang Tenzing','Krzysztof','Alejandro','Sebastian-Alexander','Friedrich-Wilhelm','Mitsuo','Per']
NACH=['Oberhollenzer-Krautwurst','Fernández de la Vega','Brzęczyszczykiewicz']
ZUSTAND=[('ausgeruht','ok'),('Verletzung an Gesicht oder Auge, Lungenentzündung','achtung'),('Verletzung an Hand oder Finger','achtung'),('Beinbruch, erfrorene Zehen','achtung')]
MERKE="window.__w={};window.__h.push(e=>{const d=e.data;if(d&&d.art==='werte')window.__w[d.seite]=JSON.parse(JSON.stringify(d.daten))})"
async def steht(s):return await s.g.evaluate('document.body.getAttribute("data-steht")')
async def zeig(s,seite,werte,ueber=False):
    """Zeigt eine Seite mit diesen Werten, ohne dass der Kern etwas davon weiß."""
    await s.g.evaluate("""([n,w,u])=>{const an=m=>window.__h.slice().forEach(f=>f({data:m}));const p=window.chrome.webview.postMessage;window.chrome.webview.postMessage=()=>{};an({seite:'start',art:'zeige',daten:{seite:n,ueber:u}});window.chrome.webview.postMessage=p;an({seite:n,art:'werte',daten:w})}""",[seite,werte,ueber]);await s.g.wait_for_timeout(150)
def kopie(x):return json.loads(json.dumps(x))
def leute(muster,n,lang=True):
    l=[]
    for i in range(n):
        m=kopie(muster[i%len(muster)]);m['name']=LANG[i%len(LANG)]
        if 'text' in m:m['text'],m['art']=ZUSTAND[i%4] if lang else ZUSTAND[0]
        l.append(m)
    return l
async def bilder(neu,ok,ordner):
    from probe_ablauf import sprache,losgehen
    for deutsch in(True,False):
        s=await neu(1600,900,.5);g=s.g;await g.evaluate(MERKE);await sprache(s,deutsch);wie='de' if deutsch else 'en'
        async def bild(n):await s.pruefe(f'{wie} {n}');await s.foto(f'fix14_{n}_{wie}.jpg')
        w=lambda n:g.evaluate('n=>window.__w[n]',n)
        await losgehen(s,2,5,9);await s.malen(False);e=await w('expedition');await bild('expedition')
        d=kopie(e);ding=d['jetzt'][0];k=['Losgehen','Einen Tag warten','Zum Anpassen auf 20.374 Fuß schlafen (5 Tage)','Die Route mit dem Fernglas ansehen','Zuschauen, was herunterkommt','Route ändern']
        d['jetzt']=[dict(ding,nr=0,titel='Zurück am Ausgangspunkt. Was noch?',grund='',knoepfe=['Ein anderer Berg hier','Mit anderen Leuten','Heimfahren']),dict(ding,nr=1,titel='Alles ist gepackt. Los ginge es gegen 7 Uhr.',grund='Heute ist das Wetter gut, aber unterwegs kommt ein Sturm, ab dem 12. Juni wird es schlecht.',knoepfe=k)]
        gr=d['gruppen'][0];d['gruppen']=[dict(gr,leute=leute(gr['leute'],12))];d['berg']['titel']='Gunnbjørn Fjeld, Südseite und Südostgrat über die lange Rampe, erste Besteigung';await zeig(s,'expedition',d);await bild('expedition_voll')
        ok(await g.evaluate("""()=>{const m=document.querySelector('.expedition .mitte').getBoundingClientRect(),b=document.querySelector('#buehne').getBoundingClientRect();return m.height>240&&document.querySelector('.expedition .unten').getBoundingClientRect().bottom<=b.bottom}"""),f'{wie} Höhenbild und Team behalten ihren Platz')
        ok(await g.evaluate("""()=>{const r=s=>document.querySelector(s).getBoundingClientRect(),h=r('.bergkarte h2');return ![...document.querySelectorAll('.lagerschild')].some(e=>{const a=e.getBoundingClientRect();return a.top<h.bottom-2&&a.bottom>h.top&&a.left<h.right&&a.right>h.left})}"""),f'{wie} nichts steht in der Überschrift')
        ok(await g.locator('.kastenkopf [data-merk^=gruppe]').is_visible(),f'{wie} der Knopf zum Einteilen steht oben')
        d['abend']=['Lager 1 steht.','Nach Lager 1 getragen: 36 kg Lasten, 24 Tagesrationen.']*4;d['heute']='Der Wind wollte das Zelt für sich haben. Du hast es am Ende bekommen. '*4;d['gruppen']=[dict(gr,leute=leute(gr['leute'],3)),dict(gr,nr=1,leute=leute(gr['leute'],5))];await zeig(s,'expedition',d);await bild('expedition_abend')
        await zeig(s,'expedition',e);await s.klick(merk='gruppe0',nach='morgen');m=await w('morgen');await bild('morgen');m=kopie(m);m['am_berg']=[];m['leute']=leute(m['leute'],12);await zeig(s,'morgen',m,True);await bild('morgen_leer');ok(len(await g.locator('.zwei > div:first-child p').inner_text())>10,f'{wie} links steht, warum es nichts zu tun gibt')
        await zeig(s,'expedition',e);await s.klick(merk='navplanung',nach='planung');p=kopie(await w('planung'));await bild('planung');r=next(z for z in p['zeilen'] if z['id']=='rollen');ok('(' in r['wert'],f"{wie} bei den Rollen stehen Namen: {r['wert'][:80]}")
        if await g.locator('[data-merk=rollen]').count():
            await s.klick(merk='rollen',nach='rollen');q=kopie(await w('rollen'))
            for i,z in enumerate(q['zeilen']):z['wert']=LANG[i%8]+' '+NACH[i%3]
            await zeig(s,'rollen',q,True);await bild('rollen')
        fr=dict(name='',gesicht={},titel='9 kommen nicht mit' if deutsch else '9 of them are not coming',gedanke='',gruende=[', '.join(LANG[:9])+(' kommen nicht mit: Das kann kein Mensch schaffen.' if deutsch else ' are not coming: Nobody can do that.'),LANG[9]+' sagt: Das ist mir zu gefährlich.'],antworten=['Ohne '+', '.join(LANG[:9])+' losgehen','Noch einmal planen']);await g.evaluate("Bruecke.senden('frage','start_fragen')");await g.wait_for_timeout(300);await zeig(s,'frage',fr,True);await bild('frage')
        ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]));await g.close()
async def berg(neu,ok,ordner):
    from probe_ablauf import sprache,losgehen
    for deutsch in(True,False):
        s=await neu(1600,900,.5);g=s.g;await g.evaluate(MERKE);await sprache(s,deutsch);wie='de' if deutsch else 'en'
        async def bild(n):await s.pruefe(f'{wie} {n}');await s.foto(f'fix14_{n}_{wie}.jpg')
        w=lambda n:g.evaluate('n=>window.__w[n]',n)
        await s.klick(css='[data-merk=neue_tour]',nach='ziel');await bild('ziel');await s.klick(css='.fuss .haupt',nach='team');t=kopie(await w('team'));await bild('team')
        z=kopie((await w('ziel'))['zeilen'][1]);z['wert']='South Gully to the Scerscenscharte and West-Southwest Ridge, Route of the First Ascent';t['ziel']=[z]
        for i,m in enumerate(t['leute']):m['name']=LANG[i]+' '+NACH[i%3]
        await zeig(s,'team',t);await bild('team_lang');await g.evaluate("Bruecke.senden('start','start_fragen')");await s.steht('team')
        await g.evaluate("window.__h.slice().forEach(f=>f({data:{seite:'start',art:'zeige',daten:{seite:'team',ueber:false}}}))");await g.wait_for_timeout(400);await s.klick(css='.fuss .haupt',nach='packliste');pa=kopie(await w('packliste'));await bild('packliste');pa['grund']='Das dauert länger als deine Ferien.'
        for i,x in enumerate(pa['spalten'][:-1]):x['name']=LANG[i]+' '+NACH[i%3];x['zu_viel']=True
        await zeig(s,'packliste',pa);await bild('packliste_grau');ok(await g.locator('.fuss button:disabled').count()==1,f'{wie} der Knopf zum Losgehen ist grau und nennt den Grund')
        await g.evaluate("window.__h.slice().forEach(f=>f({data:{seite:'start',art:'zeige',daten:{seite:'packliste',ueber:false}}}))");await g.wait_for_timeout(400);await s.klick(css='.fuss .haupt');await g.wait_for_timeout(1500)
        if await steht(s)=='frage':await bild('frage_echt');await s.klick(merk='antwort0');await g.wait_for_timeout(1500)
        ok(await steht(s)=='expedition',f'{wie} es geht los');await s.klick(merk='jetzt0_0',nach='berg');await s.malen(False)
        await s.klick(css='.heute .weiter',nach='blatt');ok(len(await g.locator('.teile').inner_text())>8,f'{wie} das leere Tagebuch sagt etwas');await bild('blatt_leer')
        # Prüfer 9, Fund 57: Die Seite hinter dem Fenster neu gebaut, ihre Wörter sind noch da
        await g.evaluate("window.__h.slice().forEach(f=>f({data:{seite:'berg',art:'werte',daten:window.__w.berg}}))");ok(all(x.strip() for x in await g.locator('#seite .umschalter button, #seite .kastenkopf').all_inner_texts()),f'{wie} hinter dem Fenster fehlt kein Wort');await s.klick(css='.kreuz',nach='berg')
        # Punkt 28: zwei Klicks auf dieselbe Stelle sind eine Entscheidung
        for art in('zweimal','doppelklick'):
            await g.evaluate("()=>{window.__an=0;if(!window.__zaehlt){window.__zaehlt=1;const p=window.chrome.webview.postMessage;window.chrome.webview.postMessage=n=>{if(n.art==='wahl')window.__an++;p(n)}}}");x=await g.locator('.moeglich:not([disabled])').first.bounding_box();mitte=(x['x']+80,x['y']+x['height']/2);await g.wait_for_timeout(500)
            if art=='zweimal':await g.mouse.click(*mitte);await g.mouse.click(*mitte)
            else:await g.mouse.dblclick(*mitte)
            await g.wait_for_timeout(900);n=await g.evaluate('window.__an');ok(n==1,f'{wie} {art}: {n} Entscheidung');
            if await steht(s)!='berg':break
        if await steht(s)=='berg':
            b=kopie(await w('berg'));b['leute']=leute(b['leute'],6)
            for x in b['wahl']:x['meinung']='Mir wird das zu heiß, aber es könnte gehen. So lange reicht unser Essen nicht.';x['art']='achtung'
            await zeig(s,'berg',b);await bild('berg_voll');t=await g.evaluate("""()=>[...document.querySelectorAll('.seil .mensch')].every(e=>{const n=e.querySelector('.name'),z=e.querySelector('.stand'),k=e.closest('.kasten').getBoundingClientRect();return n.scrollWidth<=n.clientWidth+1&&n.clientWidth>20&&z.getBoundingClientRect().right<=k.right})""");ok(t,f'{wie} jeder Name und jeder Zustand ist ganz zu lesen')
        ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]));await g.close()
async def bericht(neu,ok,ordner):
    from probe_ablauf import sprache
    for deutsch in(True,False):
        s=await neu(1600,900,.5);g=s.g;await g.evaluate(MERKE);await sprache(s,deutsch);wie='de' if deutsch else 'en'
        async def bild(n):await s.pruefe(f'{wie} {n}');await g.wait_for_timeout(300);await g.screenshot(path=f'{sys.modules["__main__"].FOTOS}/fix14_{n}_{wie}.jpg',type='jpeg',quality=85)
        w=lambda n:g.evaluate('n=>window.__w[n]',n)
        z=[]
        for i,(wo,wie_) in enumerate((('Eiger, Normalweg über die Westflanke','Du warst oben und bist wieder unten'),('Mönch, Nordwestbollwerk','Du warst verletzt, bist umgekehrt und wieder unten'),('Jungfrau, Südostflanke vom Rottalsattel','Du bist vom Berg gerettet worden'))):
            z+=[dict(name=f'{i+1}. Ziel',wert=wo,art='ziel'),dict(name='Ausgang',wert=wie_,art=''),dict(name='Linie',wert=wo,art=''),dict(name='Dauer',wert='1 Tag und 4 Stunden',art=''),dict(name='Gipfel',wert='Eiger, 12. Juli, 14 Uhr',art='ok'),dict(name='Verletzungen und Erfrierungen',wert='; '.join(f'{n} (Beinbruch, erfrorene Zehen)' for n in LANG[:3]),art=''),dict(name='Unfall',wert='Du (schwer verletzt, 12. Juli, 16 Uhr, auf 3.208 m bei Eigergletscher. Ein Griff brach aus. Sturz über 12 m)',art='')]
        await g.evaluate("Bruecke.senden('bericht','start_fragen')");await g.wait_for_timeout(300);s.fehler.clear();await zeig(s,'bericht',dict(titel='Jungfrau, Südostflanke vom Rottalsattel',zeit='Juli 1966',karte=False,abenteuer=False,relief={},geschichte=False,taufe={},danach={'geht':False,'offen':False,'zeilen':[]},zeilen=z));await bild('bericht_ziele')
        ok(await g.locator('.kasten.ziele .route').count()==3,f'{wie} oben steht je Ziel eine Zeile');await s.klick(css='.kasten.ziele .route >> nth=2');ok(await g.evaluate("document.getElementById('ergebnis').scrollTop>100"),f'{wie} ein Druck springt zum Ziel');await bild('bericht_ziel3')
        ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]));await g.close()
FIX14=[('fix14_bilder',bilder),('fix14_berg',berg),('fix14_bericht',bericht)]
