"""Die Abenteuer ohne Klettern über die Oberfläche (S8.2).
Fotos jeder Seite in beiden Sprachen und Größen: python3 spiel/probe_oberflaeche.py --nur fotos_abenteuer
Ganze Abenteuer, jedes der 20 einmal und 100 gewürfelte, jedes zweite mit Zumachen und Laden: --nur abenteuer_1   (bis abenteuer_4)"""
import os,time,random,shutil
from probe_touren import SPIELER,OHNE_MALEN,VORAB
ALLE=20
M=lambda m:f'[data-merk="{m}"]';F='.fuss .haupt'

async def aufschlagen(s,teil):
    """Auf der Seite Ort und Zeit ein Abenteuer aus der Liste nehmen."""
    if not await s.g.locator('#seite .relief').count():await s.klick(merk='art1')
    await s.klick(merk='gebiet_liste',nach='gegend')
    for r in await s.g.locator('.region').all():
        await r.click()
        for k in await s.g.locator('.gegend').all():
            m=await k.get_attribute('data-merk')
            if teil in m:return m
    raise Exception('kein Abenteuer '+teil)

def fotos(deutsch,w,h):
    async def lauf(neu,ok,ordner):
        from probe_ablauf import sprache,zum_start
        s=await neu(w,h);g=s.g;wie=f'{"de" if deutsch else "en"} {w}';await sprache(s,deutsch);da=lambda m:g.locator(M(m)).count()
        async def seite(n):
            await s.pruefe(f'{wie} {n}');await s.foto(f'abenteuer_{n}.jpg' if not deutsch and w==1920 else f'pruefung/abenteuer_{n}_{"de" if deutsch else "en"}_{w}.jpg')
        async def schritt():
            if await da('wahl0'):await s.klick(merk='wahl0',nach='abenteuer');return True
            if await da('ereignis'):await s.klick(merk='ereignis',nach='abenteuer');return True
            return False
        async def los(teil,jahre=0,alles=False):
            if await g.evaluate('document.body.getAttribute("data-steht")')=='start':await s.klick(merk='neue_tour',nach='ziel')
            k=await aufschlagen(s,teil)
            if alles:await seite('auswahl')
            await s.klick(merk=k,nach='ziel')
            for _ in range(jahre):await s.klick(merk='jahr1')
            await s.klick(merk='tod1')
            if alles:await seite('ziel')
            await s.klick(css=F,nach='team');await s.klick(css='.fuss .gross >> nth=0')
            if alles:await seite('team')
            await s.klick(css=F,nach='proviant')
        await los('SKI_TO_THE_SOUTH_POLE',5,True);await seite('vorraete');await s.klick(css=F,nach='abenteuer');await seite('los')
        for i in range(30):
            if i>8 and await da('ereignis') or not await schritt():break
        await seite('unterwegs')
        if await da('karte1'):await s.klick(merk='karte1');await seite('umgebung');await s.klick(merk='karte0')
        await s.klick(merk='ganze_tour',nach='blatt');await seite('tagebuch');await s.klick(css='.kreuz',nach='abenteuer')
        if await da('sonst_umkehren'):await s.klick(merk='sonst_umkehren',nach='frage');await seite('umkehren');await s.klick(css='.kreuz',nach='abenteuer')
        for i in range(600):
            if not await schritt():break
        await s.klick(merk='bericht',nach='bericht');await seite('bericht');await s.klick(css=F,nach='ziel')
        await los('TAKLAMAKAN');await seite('vorraete_wueste');await s.klick(css=F,nach='abenteuer')
        for i in range(12):
            if not await schritt():break
        await seite('wueste');await zum_start(s);await los('NEW_ZEALAND');await s.klick(css=F,nach='abenteuer')      # hier liegen Flüsse im Weg
        for i in range(80):
            if await da('wahl0') or not await schritt():break
        ok(await da('wahl0'),f'{wie}, unterwegs wird gefragt');await seite('frage')
        if await da('karte1'):await s.klick(merk='karte1');await seite('umgebung_meer')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]))
    return lauf

async def ein_abenteuer(s,r,nr,kern,ordner,zeiten,log):
    g=s.g;weg=[];lade=r.randint(1,r.choice((3,4,25))) if nr%2 else -1;geladen=n=0
    async def sieh():
        x=await g.evaluate('window.__sieh()')
        if x['luecke']:raise Exception('Lücke im Text: '+x['luecke'])
        if s.fehler:raise Exception('Fehler in der Seite: '+s.fehler[0])
        return x
    da=lambda w:g.evaluate('w=>window.__finde(w)',w)
    async def klick(wahl,muss=True):
        vorher=(await sieh())['seite'];k=await g.evaluate('([w,z])=>window.__klick(w,z)',[wahl,r.random()])
        if k is None:
            if muss:raise Exception(f'auf {vorher} gibt es nichts zu drücken für {wahl}')
            return False
        weg.append(vorher+': '+k['text']);zeiten.append((k['ms']/1000,vorher,k['text']));await sieh();return True
    try:
        await klick('.start .haupt')
        if not await da('#seite .relief'):await klick(M('art1'))
        if nr<ALLE:      # zuerst jedes einmal
            await klick(M('gebiet_liste'));l=[]
            for i in range(await g.locator('.region').count()):
                await g.locator('.region').nth(i).click();l+=await g.evaluate("i=>[...document.querySelectorAll('.gegend')].map(e=>[i,e.getAttribute('data-merk')])",i)
            l=sorted({m:i for i,m in l}.items())
            if len(l)!=ALLE:raise Exception(f'{len(l)} Abenteuer in der Auswahl statt {ALLE}')
            await g.locator('.region').nth(l[nr][1]).click();await klick(M(l[nr][0]))
        else:
            for _ in range(r.randint(1,3)):await klick(M('Random adventure'))
        for z in('jahr1','monat1','tod1'):
            while r.random()<.4 and await da(M(z)):await klick(M(z))
        frei='Not final' in await g.evaluate('window.__text()');log.append(await g.evaluate('document.querySelector(".unterschrift").innerText.replace(/\\n/g,", ")'));await klick(F)
        if (await sieh())['seite']!='team':raise Exception('nach dem Ziel kommt nicht das Team')
        for _ in range(r.randint(0,3)):await klick('.dazu .gross, [data-merk="aus_vorlage"], [data-merk="Random team"]',False)
        for _ in range(30):
            w=(await sieh())['seite']
            if w=='team':
                if await da(F):break
                await klick('.dazu .gross');continue
            await klick(F if await da(F) else '.fuss .knoepfe:first-child .gross, .wahl button[aria-pressed="false"]')
        await klick(F)
        if (await sieh())['seite']!='proviant':raise Exception('nach dem Team kommen nicht die Vorräte')
        for _ in range(r.randint(0,5)):await klick('#vorraete button')
        await klick(F)
        while True:
            x=await sieh();w=x['seite'];n+=1;z=r.random()
            if n>3000:raise Exception('hört nicht auf')
            if 0<lade<=n and w=='abenteuer':      # auch bei offener Frage: zu, neu auf, laden
                lade=-1
                if frei:
                    await klick(M('menue'));await klick(M('speichern'))
                    if (await sieh())['seite']=='rueckfrage':await klick(M('antwort0'))
                    while (await sieh())['ueber']:await klick('.kreuz')
                vorher=await g.evaluate('window.__text()')
                if not frei:kern.an('{"seite":"menue","art":"beenden","daten":{}}')
                await kern.ende();await kern.start(ordner);kern.seiten=[g];await g.reload();await s.steht('start');await g.evaluate(SPIELER);await g.evaluate(OHNE_MALEN);await klick(M('laden'))
                if await da('.staende'):      # die Liste aller Spielstände, der zuletzt gespeicherte steht oben
                    await klick('.staende .spielstand:first-child .wichtig')
                while (await sieh())['ueber']:await klick('.kreuz, button')
                jetzt=await g.evaluate('window.__text()');geladen+=1;weg.append('NEU GELADEN')
                if jetzt!=vorher:raise Exception(f'nach dem Laden steht etwas anderes da: {vorher[:300]!r} statt {jetzt[:300]!r}')
            elif w=='bericht':break
            elif w=='abenteuer':
                if await da(M('bericht')):await klick(M('bericht'))
                elif z<.04 and await da('.nebenbei button'):await klick('.nebenbei button')
                elif z<.07:await klick('.umschalter button, .einteilen button, .seil .weiter',False)
                elif await da('.antworten .moeglich'):await klick('.antworten .moeglich')
                else:await klick(M('tag') if z<.25 else M('ereignis'))
            elif w=='rueckfrage':await klick(M('antwort0'))      # eine andere Tour war noch gespeichert
            elif w=='frage':await klick('.antworten button, [data-merk^="antwort"]')
            elif w in('blatt','profil','menue'):await klick('.kreuz, .fuss button')
            else:raise Exception('unerwartete Seite '+w)
        log[-1]+=' -> '+(await g.evaluate('(document.querySelector(".ergebniszeile .wert, .ergebniszeile .stand")||{innerText:"?"}).innerText'));await klick(F)
        for _ in range(6):
            if (await sieh())['seite']=='start':break
            await klick(M('Back'))
        return n,geladen
    except Exception as e:raise Exception(f'{e}\n       Weg: '+' | '.join(weg[-14:])) from None

def teil(nr,zahl=30):
    async def lauf(neu,ok,ordner):
        kern=neu.args[0];s=await neu(1600,900);zeiten=[];schritte=geladen=rot=0;a=time.time()
        async def bereit():await s.g.add_init_script(VORAB);await s.g.reload();await s.steht('start');await s.g.evaluate(SPIELER);await s.g.evaluate(OHNE_MALEN)
        await bereit();nur=os.environ.get('TOUR')
        for i in range(int(nur.split('-')[0]),int(nur.split('-')[-1])+1) if nur else range((nr-1)*zahl,nr*zahl):
            r=random.Random(i);log=[];b=time.time()
            try:n,l=await ein_abenteuer(s,r,i,kern,ordner,zeiten,log);schritte+=n;geladen+=l;print(f'     Abenteuer {i}: {log[-1]}, {n} Schritte, {l} mal neu geladen, {time.time()-b:.0f} s',flush=True)
            except Exception as e:
                rot+=1;ok(False,f'Abenteuer {i} {log[-1:]}: {str(e)[:1600]}')
                if rot>3:break
                await kern.ende();shutil.rmtree(ordner,ignore_errors=True);await kern.start(ordner);await s.g.close();s=await neu(1600,900);await bereit()
        z=sorted(zeiten,reverse=True);ok(rot==0,f'ganze Abenteuer, {schritte} Schritte, {geladen} mal zugemacht und wieder geladen, {time.time()-a:.0f} s, kein Abbruch und keine Sackgasse')
        ok(sum(x[0]>1 for x in z)<=len(z)/200,f'{len(z)} Klicks, Mitte {z[len(z)//2][0]*1000:.0f} ms, über 1 s {sum(x[0]>1 for x in z)}, die langsamsten '+', '.join(f'{t:.2f} s {w} {k}' for t,w,k in z[:4]))
    return lauf
ABENTEUER=[(f'fotos_abenteuer_{"de" if d else "en"}_{w}',fotos(d,w,h)) for d in(False,True) for w,h in((1920,1080),(1280,720))]+[(f'abenteuer_{i}',teil(i)) for i in(1,2,3,4)]
