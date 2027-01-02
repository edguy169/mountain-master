"""Klickt im echten Spiel (Chrome, echter Kern) die Seiten durch und schreibt je Seite alle Knöpfe auf.
Aufruf aus dem Projekt: MM_KARTEN=<Ordner> python3 spiel/redproto/k1/knoepfe.py tour|belagerung|... """
import sys,os,asyncio
hier=os.path.dirname(os.path.abspath(__file__));SPIEL=os.path.dirname(os.path.dirname(hier));sys.path.insert(0,SPIEL)
TEIL=sys.argv[1];sys.argv=[sys.argv[0],'--fotos','/tmp/k1/kn']
import probe_oberflaeche as P, probe_ablauf as A

LIES="""()=>{const w=document.getElementById('ueber').hidden?document.getElementById('seite'):document.getElementById('ueber');
 const s=e=>{const r=e.getBoundingClientRect();return r.width>0&&r.height>0};
 const k=[...w.querySelectorAll('button,[data-merk],.moeglich,.gross,.aufgabe,.teil')].filter(s).map(e=>(e.getAttribute('data-merk')||'')+'='+(e.innerText||e.getAttribute('aria-label')||'').trim().replace(/\\s+/g,' ').slice(0,60)+(e.disabled?' (grau)':''));
 return {knoepfe:[...new Set(k)],text:w.innerText.replace(/\\n+/g,' | ')}}"""
async def lies(s,was,text=False):
    d=await s.g.evaluate(LIES);print(f'## {was} [{await A.wo(s)}]\n  '+' ; '.join(d['knoepfe']));
    if text:print('  TEXT: '+d['text'][:2500])

async def los(s,gebiet,stil,leute):
    await s.klick(css='[data-merk=neue_tour]',nach='ziel')
    for _ in range(gebiet):await s.klick(merk='gebiet1')
    await A.art(s,stil)
    if os.environ.get('ROUTE'):
        from probe_spieltest import bis
        await bis(s,'route',lambda w:os.environ['ROUTE'] in w)
    await s.klick(css=A.F,nach='team')
    from probe_rettung import team
    await team(s,leute)
    await s.klick(css=A.F,nach='packliste');await s.irgendwohin(css=A.F)
    for _ in range(5):
        if await A.wo(s)!='frage':break
        await lies(s,'Rueckfrage vor dem Start',True);await s.irgendwohin(merk='antwort0')

async def tour(neu,ok,ordner):
    s=await neu(1600,900,0)
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await lies(s,'Ziel')
    await s.klick(css=A.F,nach='team');await lies(s,'Team')
    await s.klick(merk='profil1' if await s.g.locator('[data-merk=profil1]').count() else 'profil0',nach='profil');await lies(s,'Profil eines anderen (oder eigenes)',True)
    await s.klick(css='.kreuz',nach='team')
    await s.klick(css=A.F,nach='packliste');await lies(s,'Packliste')
    await s.klick(text='Back',nach='team')
    await s.klick(text='Back',nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start')
    await los(s,int(os.environ.get('GEBIET','1')),0,3);await lies(s,'Tour beginnt',True)
    if await A.wo(s)=='expedition':await s.irgendwohin(merk='jetzt0_0')
    gesehen=set()
    for i in range(160):
        if await A.wo(s)!='berg':break
        t=tuple((await s.g.locator('.antworten .moeglich .was').all_inner_texts()))
        schluessel=tuple(x.split(' (')[0] for x in t)
        if schluessel not in gesehen:gesehen.add(schluessel);await lies(s,f'am Berg, Schritt {i}')
        if i==3:
            await s.klick(css='.seil .weiter',nach='packliste');await lies(s,'Rucksaecke unterwegs');await s.klick(css=A.F,nach='berg')
            await s.klick(merk='navplanung',nach='planung');await lies(s,'Planung unterwegs',True);await s.klick(merk='zurueck',nach='berg')
        w=[x.split(' (')[0].lower() for x in await s.g.locator('.antworten .moeglich:not([disabled]) .was').all_inner_texts()]
        if not w:await lies(s,f'ohne Antwort {i}',True);break
        gut=[j for j,x in enumerate(w) if not any(b in x for b in ('turn back','wait','rest here','bivouac','descend','climb down','go down'))]
        print('  WAHL',i,w,'->',w[gut[0] if gut else 0],'|',(await s.g.evaluate("(document.querySelector('.jetzt, .szene, .papier')||{innerText:''}).innerText")).replace(chr(10),' ')[:300])
        await s.irgendwohin(css=f'.antworten .moeglich:not([disabled]) >> nth={gut[0] if gut else 0}')
    await lies(s,'Ende',True)
    if await s.g.locator('.fuss .gross').count():
        await s.klick(css='.fuss .gross >> nth=0',nach='blatt')
        print('TAGEBUCH: '+await s.g.evaluate("document.getElementById('ueber').innerText.replace(/\\n+/g,' | ')"))

async def belagerung(neu,ok,ordner):
    s=await neu(1600,900,0)
    await A.losgehen(s,2,5,9,frei=True);await lies(s,'Expedition Tag 1',True)
    await s.klick(merk='navplanung',nach='planung');await lies(s,'Planung',True);await s.klick(merk='zurueck',nach='expedition')
    for m in ('anpassung','reserve','funk','lager','rollen'):
        await s.klick(merk='navplanung',nach='planung');await s.klick(merk=m);await s.g.wait_for_timeout(600);await lies(s,'Change '+m,True)
        for _ in range(3):
            if await A.wo(s)=='expedition':break
            if await s.g.locator('.kreuz').count():await s.irgendwohin(css='.kreuz')
            else:await s.irgendwohin(merk='zurueck')

async def talent(neu,ok,ordner):
    s=await neu(1600,900,0)
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(css=A.F,nach='team')
    await s.klick(merk='profil0',nach='profil');await s.klick(css='.profil .fuss button',nach='heimat');await lies(s,'Heimat')
    for _ in range(40):
        t=await s.g.evaluate("document.getElementById('seite').innerText")
        if any(w in t for w in ('China','Soviet','USSR','Russia','Georgia','Kazakh')):break
        await s.klick(merk='land1')
    await lies(s,'Heimat gewaehlt',True)
    await s.klick(css=A.F,nach='aussehen');await s.klick(css=A.F,nach='talent');await lies(s,'Talent',True)

async def route(neu,ok,ordner):
    s=await neu(1600,900,0)
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await lies(s,'Ziel',True)
    await s.klick(merk='route_liste');await s.g.wait_for_timeout(1500);await lies(s,'Routenliste',True)

async def kind(neu,ok,ordner):
    s=await neu(1600,900,0);g=s.g
    await s.klick(merk='karriere',nach='karriere');await s.klick(merk='kindheit',nach='heimat')
    for x in range(4):await s.irgendwohin(css='.fuss .haupt')
    gesehen=set()
    for i in range(320):
        x=await A.wo(s)
        alter=int(''.join(c for c in (await s.text('.kopf h1') if await g.locator('.kopf h1').count() else '0') if c.isdigit()) or 0)
        if alter>14:break
        tour=await g.locator('.auslassen[data-merk=antwort1]').count()
        plan=x=='kindheit' and await g.locator('.wochenplan').count()
        if x=='kindheit' and (alter,'g',bool(plan)) not in gesehen:gesehen.add((alter,'g',bool(plan)));await lies(s,f'Alter {alter} Geschichte',True)
        if x in ('berg','expedition') and (alter,x) not in gesehen:gesehen.add((alter,x));await lies(s,f'Alter {alter} gespielt',True)
        if x=='kindheit':
            if plan:
                for k in range(19):await s.klick(merk=('fels','ausdauer','kraft','fels','eis')[k%5]+'1')
                await s.irgendwohin(merk='antwort0');continue
            await s.irgendwohin(merk='antwort1' if tour and alter>7 else 'antwort0')
        elif x=='berg':
            await lies(s,f'Alter {alter} am Berg {i}')
            if await g.locator('.moeglich:not([disabled])').count()==0:
                await s.berg();r=await g.locator('#ansicht canvas.gl').bounding_box();await g.mouse.move(r['x']+r['width']/2,r['y']+r['height']/2);await g.mouse.down();await g.mouse.move(r['x']+r['width']/2+120,r['y']+r['height']/2,steps=5);await g.mouse.up()
                await g.wait_for_function('!!document.querySelector(".moeglich:not([disabled])")',timeout=60000);continue
            await s.irgendwohin(css='.moeglich:not([disabled])')
        elif x=='expedition':await s.irgendwohin(css='.papier.jetzt .tinte >> nth=0')
        elif x=='bericht':await s.irgendwohin(css='.fuss .haupt')
        elif x=='ziel':await s.irgendwohin(css='.ziel .fuss .haupt')
        elif x=='packliste' and await g.locator('.lehrblatt .sagt').count() and not await g.locator('.leuchtet').count():await s.irgendwohin(css='.packen .fuss .gross >> nth=1')
        elif x=='packliste':
            await s.klick(css='#pack0 .teil >> nth=0');await s.klick(css='.kasten.pack >> nth=1');await s.irgendwohin(css='.packen .fuss .haupt')
        elif x=='linie':
            await lies(s,'Linie');break
        else:await lies(s,'unbekannt '+x);break

LISTE={'kind':kind,'route':route,'talent':talent,'tour':tour,'belagerung':belagerung}
P.ABLAUF=[(TEIL,LISTE[TEIL])];P.NUR=[TEIL]
asyncio.run(P.main())
