"""Ein Programm spielt ganze Touren über die Oberfläche (S6.4): Es drückt zufällig auf das, was gerade zu sehen ist, vom Start bis zum Bericht, und macht mittendrin das Spiel zu und wieder auf.
200 Touren in vier Teilen zu 50, jeder Teil für sich:  python3 spiel/probe_oberflaeche.py --nur touren_1   (bis touren_4)
Berg und Köpfe werden dabei nicht gemalt, hier gibt es keine Grafikkarte. Alles andere läuft wie im Spiel."""
import os,time,random,re

# Läuft in der Seite. Wählt einen Knopf, drückt ihn, wartet bis wieder etwas steht, und gibt zurück, was danach zu sehen ist.
SPIELER='''(()=>{
 const S=()=>document.body.getAttribute('data-steht'),U=()=>document.getElementById('ueber'),W=()=>U().hidden?document.getElementById('seite'):U();
 const zu=e=>e&&!e.disabled&&e.getClientRects().length>0;
 function warte(ms){return new Promise((f,r)=>{if(S())return f();const o=new MutationObserver(()=>{if(S()){o.disconnect();clearTimeout(t);f()}}),t=setTimeout(()=>{o.disconnect();r(new Error('nach dem Klick kommt keine Seite'))},ms);o.observe(document.body,{attributes:true})})}
 window.__finde=w=>[...W().querySelectorAll(w)].filter(zu).length;
 // Der Kern antwortet der Reihe nach. Kommt die Antwort auf diese Frage, ist alles davor erledigt und nichts mehr unterwegs
 let nr=0;const ruhe=()=>new Promise(f=>{const k='ruhe'+(++nr),h=e=>{if(e.data&&e.data.seite==='gesicht'&&e.data.daten.schluessel===k){window.__h.splice(window.__h.indexOf(h),1);f()}};window.__h.push(h);Bruecke.senden('gesicht','holen',{schluessel:k})});
 window.__klick=async(w,z)=>{await ruhe();const l=[...W().querySelectorAll(w)].filter(zu);if(!l.length)return null;const e=l[Math.floor(z*l.length)];const text=(e.getAttribute('data-merk')||e.className)+' '+e.textContent.trim().slice(0,30);document.body.removeAttribute('data-steht');const a=performance.now();e.click();await warte(60000);return {text,ms:performance.now()-a}};
 window.__sieh=()=>{const t=W().innerText;return {seite:S(),ueber:!U().hidden,luecke:(t.match(/.{0,30}(\\{[a-z_]+\\}|\\[[a-z0-9]+\\.[a-z_0-9.]+\\]|undefined|NaN).{0,30}/)||[''])[0]}};
 window.__text=()=>{const b=[...document.querySelectorAll('#seite .berg3d, #seite .berg3d-wartet')];b.forEach(e=>e.style.display='none');const t=document.getElementById('seite').innerText;b.forEach(e=>e.style.display='');return t};
})()'''
OHNE_MALEN='''(async()=>{while(!window.Berg3D||!window.__zeichner)await new Promise(f=>setTimeout(f,50));Berg3D.ansicht.R.render=()=>{}})()'''
VORAB='''(()=>{let k;Object.defineProperty(window,'Koepfe',{get:()=>k,set:v=>{const f=v.setzeZeichner;v.setzeZeichner=()=>{window.__zeichner=true;f(()=>Promise.resolve({bild:'data:image/jpeg;base64,/9j/4AAQSkZJRgABAQEASABIAAD/2wBDAP//////////////////////////////////////////////////////////////////////////////////////wgALCAABAAEBAREA/8QAFBABAAAAAAAAAAAAAAAAAAAAAP/aAAgBAQABPxA=',ms:1}))};k=v}})})()'''
GEBIETE=('El Capitan','Eiger','Everest')

async def eine_tour(s,r,nr,kern,ordner,zeiten,log):
    g=s.g;weg=[]
    async def sieh():
        x=await g.evaluate('window.__sieh()')
        if x['luecke']:raise Exception('Lücke im Text: '+x['luecke'])
        if s.fehler:raise Exception('Fehler in der Seite: '+s.fehler[0])
        return x
    async def klick(wahl,muss=True):
        vorher=(await g.evaluate('window.__sieh()'))['seite'];k=await g.evaluate('([w,z])=>window.__klick(w,z)',[wahl,r.random()])
        if k is None:
            if muss:raise Exception(f'auf {vorher} gibt es nichts zu drücken für {wahl}')
            return False
        weg.append(vorher+': '+k['text']);zeiten.append((k['ms']/1000,vorher,k['text']));await sieh();return True
    M=lambda m:f'[data-merk="{m}"]';F='.fuss .haupt';geladen=0
    async def neustart(frei):
        """Speichern, das ganze Spiel zu, ein neues auf, Laden. Danach steht dasselbe da."""
        nonlocal geladen
        if (await sieh())['ueber']:return
        if frei:
            await klick(M('menue'));await klick(M('speichern'))
            if (await sieh())['seite']=='rueckfrage':await klick(M('antwort0'))       # eine andere Tour war noch gespeichert
            while (await sieh())['ueber']:await klick('.kreuz')
        vorher=await g.evaluate('window.__text()');wo=(await sieh())['seite']
        if not frei:kern.an('{"seite":"menue","art":"beenden","daten":{}}')      # mit endgültigem Tod speichert Beenden von selbst
        await kern.ende();await kern.start(ordner);kern.seiten=[g];await g.reload();await s.steht('start');await g.evaluate(SPIELER);await g.evaluate(OHNE_MALEN)
        await klick(M('laden'));x=await sieh()
        while x['ueber']:await klick('.kreuz, button');x=await sieh()
        jetzt=await g.evaluate('window.__text()');weg.append('NEU GELADEN');geladen+=1
        if x['seite']!=wo or jetzt!=vorher:
            i=next((i for i,(a,b) in enumerate(zip(vorher,jetzt)) if a!=b),min(len(vorher),len(jetzt)));raise Exception(f'nach dem Laden steht auf {wo} etwas anderes: {vorher[max(0,i-60):i+60]!r} statt {jetzt[max(0,i-60):i+60]!r} ({x["seite"]})')
    try:
        await klick('.start .haupt')
        for _ in range(3):
            if r.random()<.7:await klick(M('Random climb'))
        ziel=GEBIETE[(nr//9)%3]
        # Jede zweite Tour geht in eine der drei gut geprüften Gegenden, sonst irgendwohin auf der Welt
        if nr%2==0:
            await klick(M('gebiet_liste'));await g.evaluate("w=>{const e=document.querySelector('[data-merk=suche]');e.value=w;e.dispatchEvent(new Event('input'))}",ziel);await klick('.gegend:first-child')
        elif r.random()<.5:await klick(M('gebiet_liste'));await g.evaluate("z=>{const l=document.querySelectorAll('.region');l[Math.floor(z*l.length)].click()}",r.random());await klick('.gegend')
        for z,p in(('berg1',.4),('route1',.6),('stil1',.8),('frei1',.3),('monat1',.3),('jahr1',.3),('tod1',.5),('traeger1',.3),('flaschen1',.3)):
            while r.random()<p and await g.evaluate('w=>window.__finde(w)',M(z)):
                await klick(M(z));p*=.8
        if r.random()<.12 and await g.evaluate('w=>window.__finde(w)',M('in_3d')):
            # Eine eigene Linie: vorschlagen lassen und planen, geht es nicht, zurück
            await klick(M('in_3d'));await klick(M('vorschlagen'));await klick(M('planen'),False)
            for _ in range(4):
                if (await sieh())['seite']=='ziel':break
                await klick(M('zurueck'))
        text=await g.evaluate('window.__text()');frei='Not final' in text;titel=await g.evaluate('(document.querySelector(".unterschrift")||document.body).innerText+", "+[...document.querySelectorAll(".zeile")].filter(e=>e.querySelector("[data-merk=stil1]")).map(e=>e.querySelector(".wert").innerText)');log.append(titel.replace('\n',', '))
        await klick(F)
        for _ in range(r.randint(0,4)):await klick('.dazu .gross, [data-merk="aus_vorlage"], [data-merk="vorlage1"]',False)
        for _ in range(30):
            n=(await sieh())['seite']
            if n=='team':
                if not await g.evaluate('w=>window.__finde(w)',F):await klick('.dazu .gross');continue
                break
            await klick(F if await g.evaluate('w=>window.__finde(w)',F) else '.fuss .knoepfe:first-child .gross, .wahl button[aria-pressed="false"]')
        await klick(F)
        if (await sieh())['seite']!='packliste':raise Exception('nach dem Team kommt nicht die Packliste')
        await klick(F);n=0;lade=r.randint(1,22) if r.random()<.5 else -1;ende=r.random()<.12
        while True:
            x=await sieh();w=x['seite'];n+=1
            if n>4000:raise Exception('hört nicht auf')
            if 0<lade<=n and w in('berg','expedition','planung') and not x['ueber']:lade=-1;await neustart(frei);continue
            z=r.random()
            if w=='bericht':break
            elif w=='rueckfrage':await klick(M('antwort0'))
            elif w=='frage':await klick('.antworten button, [data-merk^="antwort"]')
            elif w=='berg':
                if ende and z<.15:await klick(M('spiel2'))
                elif z<.02:await klick(M('spiel1'))
                elif z<.04:await klick('.nav .navknopf:not(.an), .ich')
                elif z<.05:await klick('.seil .weiter, .heute .weiter')
                elif z<.052 and await g.evaluate('w=>window.__finde(w)',M('umplanen')):await klick(M('umplanen'))
                else:await klick('.antworten .moeglich')
            elif w=='expedition':
                if z<.5:
                    if not await klick('.jetzt .tinte',False):await klick('.spulen, [data-merk="navberg"]')
                elif z<.85:await klick('.spulen, [data-merk="navberg"]')
                elif z<.95:await klick('.gruppe button, .vorrat .weiter')
                else:await klick('.nav .navknopf:not(.an), .ich')
            elif w=='morgen':await klick(r.choice(('.aufgabe','.ende .haupt','.ende .haupt','.kreuz, .ende button')))
            elif w=='rollen':await klick('.dialog .pfeil, .dialog .tinte, .kreuz')
            elif w=='planung':
                if z<.04:await klick(M('absagen'),False) or await klick(M('zurueck'))
                elif z<.2:await klick('.papier button, .kasten button')
                else:await klick(M('zurueck'))
            elif w=='linie':await klick(M('fertig') if z<.3 and await g.evaluate('w=>window.__finde(w)',M('fertig')) else M('planen') if z<.6 and await g.evaluate('w=>window.__finde(w)',M('planen')) else M('zurueck'))
            elif w=='route':await klick(M('zurueck'))
            elif w=='packliste':await klick('.fuss .haupt, .fuss .gross')
            elif w=='team':await klick(F)
            elif w in('profil','blatt','menue'):await klick('.kreuz, .fuss button')
            elif w=='ziel':log[-1]+=' (abgesagt)';await klick(M('Back'));break
            else:raise Exception('unerwartete Seite '+w)
        if (await sieh())['seite']=='bericht':
            log[-1]+=' -> '+(await g.evaluate('(document.querySelector(".ergebniszeile .wert, .ergebniszeile .stand")||{innerText:"?"}).innerText'));
            if r.random()<.3:await klick('.fuss .gross:not(.haupt)');await klick('.kreuz')
            await klick(F)
        for _ in range(6):
            if (await sieh())['seite']=='start':break
            await klick(M('Back'))
        return n,geladen
    except Exception as e:raise Exception(f'{e}\n       Weg: '+' | '.join(weg[-14:])) from None

def teil(nr,zahl=50):
    async def touren(neu,ok,ordner):
        kern=neu.args[0];s=await neu(1600,900);zeiten=[];schritte=geladen=0;rot=0;a=time.time()
        async def bereit():await s.g.add_init_script(VORAB);await s.g.reload();await s.steht('start');await s.g.evaluate(SPIELER);await s.g.evaluate(OHNE_MALEN)
        await bereit()
        nur=os.environ.get('TOUR')      # TOUR=57 spielt nur diese eine
        for i in range(int(nur.split('-')[0]),int(nur.split('-')[-1])+1) if nur else range((nr-1)*zahl,nr*zahl):
            r=random.Random(i);log=[];b=time.time()
            try:n,l=await eine_tour(s,r,i,kern,ordner,zeiten,log);schritte+=n;geladen+=l;print(f'     Tour {i}: {log[-1]}, {n} Schritte, {l} mal neu geladen, {time.time()-b:.0f} s',flush=True)
            except Exception as e:
                rot+=1;ok(False,f'Tour {i} {log[-1:]}: {str(e)[:1600]}');import shutil
                if rot>5:break
                await kern.ende();shutil.rmtree(ordner,ignore_errors=True);await kern.start(ordner);await s.g.close();s=await neu(1600,900);await bereit()
        z=sorted(zeiten,reverse=True);ok(rot==0,f'{zahl} ganze Touren, {schritte} Schritte, {geladen} mal zugemacht und wieder geladen, {time.time()-a:.0f} s, kein Abbruch und keine Sackgasse');ist_szene=lambda w,k:w in('berg','expedition','frage') or 'Start climb' in k;rest=[x for x in z if not ist_szene(x[1],x[2]) and 'laden' not in x[2]];sz=[x for x in z if ist_szene(x[1],x[2])]
        zeig=lambda l:', '.join(f'{t:.2f} s {w} {k}' for t,w,k in l[:6])
        print(f'     Am Berg und im Lager {len(sz)} Schritte, Mitte {sz[len(sz)//2][0]*1000:.0f} ms, über 1 s {sum(x[0]>1 for x in sz)}: {zeig(sz)}');print(f'     Alle anderen Seiten {len(rest)} Schritte, Mitte {rest[len(rest)//2][0]*1000:.0f} ms, über 0,2 s {sum(x[0]>.2 for x in rest)}: {zeig(rest)}')
        ok(time.time()-a<1200,'unter 20 Minuten')
    return touren
TOUREN=[(f'touren_{i}',teil(i)) for i in(1,2,3,4)]
