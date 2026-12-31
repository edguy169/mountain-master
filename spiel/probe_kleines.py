"""Probe für SPIELTEST-2 Teil C: Listen zum Aufklappen, Alter und Geschlecht, Namen der eigenen Route und der Spielstände, Firmengruppen, Tour auf Zeit. Je Punkt ein Bild."""
F='.fuss .haupt'
async def nimm(s,zeile,text):
    """Klappt die Liste einer Zeile auf und klickt auf einen Eintrag."""
    g=s.g;await s.klick(merk=zeile+'_liste');await g.wait_for_selector('.klappliste')
    if await g.locator('.klappliste input').count():await g.locator('.klappliste input').fill(text)
    await s.klick(css=f'.klappliste .eintrag:text-is("{text}")')
async def wert(s,zeile):return await s.g.evaluate("z=>document.querySelector('[data-merk=\"'+z+'1\"]').closest('.zeile').querySelector('.wert').innerText.trim()",zeile)
async def listen(neu,ok,ordner):
    s=await neu(1600,900);g=s.g;await s.klick(merk='neue_tour',nach='ziel')
    await s.klick(merk='jahr_liste');await s.pruefe('Liste der Jahre');await s.foto('spieltest2_liste_jahr.jpg');await g.keyboard.type('1995');await g.keyboard.press('Enter');await g.wait_for_timeout(300);ok(await wert(s,'jahr')=='1995','Jahr eintippen und Enter')
    vor=await wert(s,'route');await s.klick(merk='route_liste');namen=await g.locator('.klappliste .eintrag').all_inner_texts();await s.foto('spieltest2_liste_route.jpg');await g.locator('.klappliste .eintrag').nth(4).click();await g.wait_for_timeout(300)
    ok(await wert(s,'route')==namen[4] and namen[4]!=vor,f'Route aus der Liste, {len(namen)} stehen darin');await s.klick(merk='route1');ok(await wert(s,'route')==namen[5],'die Pfeile gehen in derselben Reihenfolge weiter')
    await nimm(s,'route',namen[-1]);ok(await wert(s,'route')==namen[-1],'auch die letzte Zeile der Liste geht: '+namen[-1]);await nimm(s,'route',namen[0])
    await s.klick(merk='monat_liste');await g.keyboard.press('Escape');ok(await g.locator('.klappliste').count()==0 and await g.evaluate('document.body.getAttribute("data-steht")')=='ziel','Escape klappt nur die Liste zu')
    await s.klick(merk='monat_liste');await g.mouse.click(300,860);await g.wait_for_timeout(200);ok(await g.locator('.klappliste').count()==0,'ein Klick daneben klappt sie zu')
    await s.klick(css=F,nach='team');await s.klick('Create new',nach='heimat');n=await s.text('.unterschrift h2')
    ok(await g.locator('[data-merk=mann]').count()==1 and await g.evaluate('document.querySelector(".namen").getBoundingClientRect().bottom<document.querySelector(".zeile").getBoundingClientRect().top'),'Geschlecht und Name stehen gleich im ersten Schritt ganz oben')
    await s.klick(merk='frau');ok(await s.text('.unterschrift h2')!=n,'Frau würfelt einen passenden Namen')
    await s.klick(merk='land_liste');await g.keyboard.type('nor');await s.pruefe('Liste der Länder');await s.foto('spieltest2_liste_land.jpg');await g.keyboard.press('Enter');await g.wait_for_timeout(300);ok(await wert(s,'land')=='Norway','Land suchen: '+await wert(s,'land'))
    await g.locator('.namen input').first.fill('Berta');await g.wait_for_timeout(500);await nimm(s,'land','Japan');ok((await s.text('.unterschrift h2')).startswith('Berta'),'ein selbst geschriebener Name bleibt bei anderer Heimat')
    await nimm(s,'alter','37');await s.pruefe('Heimat mit 37');await s.foto('spieltest2_alter.jpg');await s.klick(css=F,nach='aussehen');await s.pruefe('Aussehen');await s.klick(css=F,nach='talent')
    p=set()
    for _ in range(14):
        p.add(await wert(s,'punkte'));await s.klick(merk='punkte1')
    ok({'30','40','50','65','80'}<=p,'mit 37 gibt es die Punkte der Älteren: '+' '.join(sorted(p,key=int)));await s.klick('Random talent')
    for _ in range(25):
        if int(await wert(s,'punkte'))>=65:break
        await s.klick('Random talent')
    await s.pruefe('Talent mit 37');await s.foto('spieltest2_alter_talent.jpg');await s.klick(css=F,nach='charakter');await s.klick(css=F,nach='team');ok(any('37' in x for x in await g.locator('.mitglied .wer').all_inner_texts()),'mit 37 im Team')
    await s.klick(merk='profil0',nach='profil');await s.klick(css='.profil .fuss button',nach='heimat');ok(await wert(s,'alter')!='','auch beim Ändern steht das Alter da')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def suche(s,gegend):
    await s.klick(merk='gebiet_liste',nach='gegend');await s.g.locator('[data-merk=suche]').fill(gegend);await s.klick(css='.gegend >> nth=0',nach='ziel')
async def stark(s):
    """Man selbst wird 37 und richtig gut, dazu ein starker Partner."""
    g=s.g;await s.klick(merk='profil0',nach='profil');await s.klick(css='.profil .fuss button',nach='heimat');await nimm(s,'alter','37');await s.klick(css=F,nach='aussehen');await s.klick(css=F,nach='talent')
    for _ in range(9):
        if await wert(s,'talent') in('Elite','Exceptional'):break
        await s.klick(merk='talent1')
    for _ in range(90):      # aus einer Vorlage zählen keine Punkte, dann geht es bis an die Grenze des Talents
        if not await g.locator('.punkt .plus:nth-child(4):not([disabled])').count():break
        await s.klick(css='.punkt .plus:nth-child(4):not([disabled]) >> nth=0')
    await s.klick(css=F,nach='charakter');await s.klick(css=F,nach='team')
    for _ in range(9):
        if 'Elite' in await g.locator('[data-merk=aus_vorlage]').inner_text():break
        await s.klick(merk='vorlage1')
    await s.klick(merk='aus_vorlage')
async def bis_bericht(s,merke=None,hoechstens=900,vorn=()):
    """Drückt sich ohne Umwege durch, bis der Bericht dasteht."""
    g=s.g
    for i in range(hoechstens):
        w=await g.evaluate('document.body.getAttribute("data-steht")')
        if w=='bericht':return True
        if merke:await merke(w,i)
        for c in tuple(vorn)+('#ueber:not([hidden]) .antworten button','#ueber:not([hidden]) [data-merk^=antwort]','#ueber:not([hidden]) .ende .haupt','#ueber:not([hidden]) .kreuz','.jetzt .tinte','.antworten .moeglich','.spulen','[data-merk=navberg]','.fuss .haupt'):
            l=g.locator(c+':not([disabled])')
            if await l.count():
                await s.irgendwohin(css=c+':not([disabled])');break
        else:return False
    return False
async def bild(s,name):
    """Ein Foto von einer Seite mit 3D-Ansicht. Dazwischen wird nicht gemalt, sonst dauert ohne Grafikkarte alles ewig."""
    await s.malen(True);await s.foto(name);await s.malen(False)
async def route_name(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel');da=False
    for versuch,(ort,nr) in enumerate([('Alpstein',0),('Alpstein',1),('El Capitan',0),('Rätikon',0),('El Capitan',1),('Alpstein',2)]):
        if versuch:await s.klick(css='.fuss .haupt',nach='ziel')
        await suche(s,ort);await nimm(s,'jahr','1985');await nimm(s,'monat','July');await s.klick(merk='in_3d',nach='route');await s.berg();await s.malen(False);await s.klick(merk='vorschlagen',nach='linie')
        if await g.locator(f'[data-merk=vorschlag{nr}]').count():await s.klick(merk=f'vorschlag{nr}')
        if not await g.locator('[data-merk=planen]:not([disabled])').count():print('     keine Linie in',ort,nr);await s.klick(merk='zurueck',nach='route');await s.klick(merk='zurueck',nach='ziel');continue
        await g.locator('[data-merk=linienname]').fill('Project Lunch');await g.wait_for_timeout(700)
        if not versuch:await s.pruefe('Arbeitsname');await bild(s,'spieltest2_route_arbeitsname.jpg')
        await s.klick(merk='planen',nach='ziel');ok('Project Lunch' in await wert(s,'route') and 'Project Lunch' in await s.text('.unterschrift h2'),'der Arbeitsname steht auf der Seite Wo und wann: '+await s.text('.unterschrift h2'));await s.klick(css=F,nach='team')
        if not versuch:await stark(s)
        elif await g.locator('.mitglied').count()<2:await s.klick(merk='aus_vorlage')
        await s.klick(css=F,nach='packliste');await s.klick(css=F,nach='expedition')
        fertig=await bis_bericht(s);print('     ',ort,nr,fertig,(await g.locator('.kasten.ergebnis').inner_text())[:300].replace('\n',' ') if fertig else await g.evaluate('document.body.getAttribute("data-steht")'))
        if not fertig:break
        if await g.locator('.taufe').count():da=True;break
    ok(da,'nach der ersten Begehung kommt die Frage nach dem Namen')
    if da:
        v=await g.locator('.taufnamen .klein').all_inner_texts();ok(len(set(v))==3,'drei Vorschläge: '+', '.join(v));await s.pruefe('Bericht mit Frage');await s.klick(merk='taufwuerfel');v2=await g.locator('.taufnamen .klein').all_inner_texts();ok(len(v2)==3 and not set(v)&set(v2),'neu gewürfelt: '+', '.join(v2))
        await s.klick(merk='taufe1');ok(v2[1] in await s.text('.unterschrift h2'),'der Name steht im Titel: '+await s.text('.unterschrift h2'));await bild(s,'spieltest2_route_name.jpg')
        await g.locator('[data-merk=taufname]').fill('Aunt Olga');await g.wait_for_timeout(800);ok('Aunt Olga' in await s.text('.unterschrift h2'),'ein eigener Name geht auch')
    await s.klick(css='.fuss .haupt',nach='ziel');await s.klick(merk='in_3d',nach='route');await s.malen(True);await s.berg();x=await g.evaluate('document.querySelector("#seite").innerText');ok('Aunt Olga' in x or not da and 'Project Lunch' in x,'bei der nächsten Tour steht sie mit ihrem Namen neben der Karte');await s.pruefe('Routen mit eigener');await s.foto('spieltest2_route_auf_karte.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

MENGE="(()=>window.Berg3D&&Berg3D.ansicht.E?Berg3D.ansicht.E.leute.map(l=>[l.name,l.menge?l.menge.length:0]):[])()"
async def los(s):
    """Losgehen. Liegt noch eine andere Tour im Spielstand, fragt das Spiel, ob sie weg darf."""
    await s.irgendwohin(css=F)
    if await s.g.evaluate('document.body.getAttribute("data-steht")')=='rueckfrage':await s.klick(merk='antwort0',nach='expedition')
async def zur_tour(s,ort,route,jahr,monat,stil,partner=0):
    g=s.g;await suche(s,ort);await nimm(s,'jahr',str(jahr));await nimm(s,'monat',monat)
    if route:
        await s.klick(merk='route_liste');namen=await g.locator('.klappliste .eintrag').all_inner_texts();await s.klick(css=f'.klappliste .eintrag >> nth={next(i for i,n in enumerate(namen) if route in n)}')
    for _ in range(5):
        if await wert(s,'stil')==stil:break
        await s.klick(merk='stil1')
    await s.klick(css=F,nach='team')
    if partner:await stark(s)
    for _ in range(partner-1):await s.klick(merk='aus_vorlage')
    await s.klick(css=F,nach='packliste');await los(s)
async def firmen(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel')
    for ort,route,jahr,monat in(('Cho Oyu','Northwest Ridge',2005,'September'),):
        await zur_tour(s,ort,route,jahr,monat,'With porters',6);gesehen=None;await s.malen(False)
        for tag in range(30):
            if await g.evaluate('document.body.getAttribute("data-steht")')!='expedition' or not await g.locator('[data-merk=tag]').count():
                await s.klick(css='#ueber:not([hidden]) .antworten button >> nth=0') if await g.locator('#ueber:not([hidden]) .antworten button').count() else await s.klick(css='.antworten .moeglich >> nth=0') if await g.locator('.antworten .moeglich').count() else await s.klick(css='.jetzt .tinte >> nth=0');continue
            await s.klick(merk='tag')
            if tag>1 and await g.locator('[data-merk=in_3d]').count() and await g.evaluate('document.body.getAttribute("data-steht")')=='expedition':
                await s.klick(merk='in_3d',nach='route');await s.berg();l=[x for x in await g.evaluate(MENGE) if x[1]];stau=any('Queue' in x[0] for x in l);print('     ',ort,'Tag',tag+1,l,flush=True)
                if l and (gesehen is None or stau):
                    gesehen=l;await s.malen(True);await s.berg();await s.pruefe(ort+', Menge in 3D');await s.foto(f'spieltest2_firmen_{"everest" if ort=="Everest" else "cho_oyu"}.jpg')
                await s.malen(False);await s.klick(merk='zurueck',nach='expedition')
                if stau:break
        ok(gesehen,f'{ort} {jahr}: die Leute der Firmen sind als Menge zu sehen, {gesehen}')
        await g.close();s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def hobby(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await suche(s,'Matterhorn');gut=False
    for ort,route in(('Matterhorn','rnli'),('Matterhorn','rnli'),('Mont Blanc','')):
        await zur_tour(s,ort,route,1995,'July','Alpine style',1);da=[]
        async def merke(w,i):
            if w!='berg' or da and len(da)>3:return
            if i%25<2 and await g.locator('[data-merk=spiel0]').count():await s.klick(merk='spiel0')
            await s.berg();l=await g.evaluate(MENGE)
            if l and (not da or len(l)>len(da[-1])):
                da.append(l);await s.berg();await s.malen(True);await s.berg();await s.foto(f'spieltest2_hobby_{"matterhorn" if route else "mont_blanc"}.jpg');await s.malen(False)
        await s.malen(False);fertig=await bis_bericht(s,merke);print('     ',ort,da[-1][:4] if da else None,flush=True);gut=gut or bool(da);ok(ort!='Mont Blanc' or gut,f'{ort}: andere Gruppen sind auf der Karte zu sehen, {da[-1][:4] if da else None}, Bericht {fertig}')
        await g.close();s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def uhr(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel');gelungen=0
    for versuch,(ort,route,jahr) in enumerate((('Matterhorn','rnli',2016),('Matterhorn','rnli',2016),('Eiger','Heckmair',1980))):
        await suche(s,ort);await nimm(s,'jahr',str(jahr));await nimm(s,'monat','August');await s.klick(merk='route_liste');namen=await g.locator('.klappliste .eintrag').all_inner_texts();await s.klick(css=f'.klappliste .eintrag >> nth={next(i for i,n in enumerate(namen) if route in n)}')
        for _ in range(5):
            if await wert(s,'stil') in('Alpine style','One push'):break
            await s.klick(merk='stil1')
        if await wert(s,'zeit')!='Yes':await s.klick(merk='zeit1')
        beste=await g.evaluate("[...document.querySelectorAll('.ziel .zeile')].map(e=>e.innerText).find(x=>x.startsWith('Best time'))");print('     ',ort,(beste or '').replace('\n',' '));ok(beste and (versuch==0)==('none' in beste) or versuch==1,'auf der Seite Wo und wann steht die beste Zeit: '+(beste or '').replace('\n',' '))
        if versuch in(0,2):await s.pruefe('Gegen die Uhr');await s.foto(f'spieltest2_uhr_wahl_{ort.lower()}.jpg')
        await s.klick(css=F,nach='team')
        if not versuch:await stark(s)
        while await g.locator('[data-merk=weg1]').count():await s.klick(merk='weg1')      # allein ist man am schnellsten
        await s.klick(css=F,nach='packliste');ok(versuch==2 or 'light' in await s.text('.packsatz'),'die Packliste sagt, dass leicht gepackt ist: '+await s.text('.packsatz'));print('     ',await g.locator('.pack .gewicht').all_inner_texts())
        if not versuch:await s.foto('spieltest2_uhr_packliste.jpg')
        await los(s);staende=[]
        async def merke(w,i):
            if w!='berg':return
            await s.berg();u=await g.evaluate("(()=>{const e=document.querySelector('.zeituhr');return e&&!e.hidden?e.innerText.replace(/\\n/g,' | '):''})()")
            if u and (not staende or staende[-1]!=u):
                staende.append(u)
                if len(staende)==1:await s.malen(True);await s.berg();await s.pruefe('Uhr am Berg');await s.foto(f'spieltest2_uhr_{ort.lower()}{versuch}.jpg');await s.malen(False)
        await s.malen(False);fertig=await bis_bericht(s,merke,vorn=('[data-merk=spiel2]',) if versuch==2 else ('.antworten .moeglich:has-text("Rush")','.antworten .moeglich:has-text("on")'));z=(await g.locator('.kasten.ergebnis').inner_text()).replace('\n',' ') if fertig else await g.evaluate('document.body.getAttribute("data-steht")');print('     ',staende[:12],z[-260:])
        ok(versuch==2 or len(staende)>0,'die Uhr läuft am Berg mit');gelungen+='Time to the top' in z
        if 'Time to the top' in z:await s.malen(True);await s.pruefe('Bericht mit Zeit');await s.foto(f'spieltest2_uhr_bericht{versuch}.jpg');await s.malen(False)
        await s.klick(css=F,nach='ziel')
    ok(gelungen>0,'im Bericht steht die Zeit');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

KLEINES=[('kleines_uhr',uhr),('kleines_firmen',firmen),('kleines_hobby',hobby),('kleines_listen',listen),('kleines_name',route_name)]
