"""Probe für FIX-13 Teil C über die echten Knöpfe: neue Zeilen auf Wo und wann, Packen, Ansehen ändert nichts, innerer Fehler, Laden mit Rückfrage, gemerkte Linie, derselbe Weg, Bericht, Abenteuer."""
from probe_kleines import F,nimm,wert,suche,bis_bericht,bild
async def inhalt(s):return await s.g.evaluate('document.querySelector("#seite").innerText')
async def steht(s):return await s.g.evaluate('document.body.getAttribute("data-steht")')
async def zeilen(s):return dict(await s.g.evaluate('[...document.querySelectorAll("#seite .zeile")].map(z=>[(z.querySelector(".name")||z.children[0]).innerText.trim(),(z.querySelector(".wert")||z.children[1]||z).innerText.trim()])'))
async def auf_wert(s,zeile,soll):
    for _ in range(14):
        if (await wert(s,zeile)).startswith(soll):return True
        await s.klick(merk=zeile+'1')
    return False
async def planen(neu,ok,ordner):
    s=await neu(1600,900);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await suche(s,'Eiger');await nimm(s,'jahr','1985');await nimm(s,'monat','January');await auf_wert(s,'stil','Alpine style')
    t=await inhalt(s);ok('Hardest spot' in t and 'Counts as winter' in t and 'Set out' in t,'auf Wo und wann stehen Schwierigkeit, Winter und Losgehzeit');await s.pruefe('Wo und wann im Januar');await s.foto('fix13c_wo_und_wann.jpg')
    await s.klick(merk='los_liste');await s.foto('fix13c_losgehzeit.jpg');await g.keyboard.press('Escape');await g.wait_for_timeout(200);await nimm(s,'monat','July');ok('Counts as winter' not in await inhalt(s),'im Juli steht nichts vom Winter')
    await s.klick(css=F,nach='team');await s.klick(merk='aus_vorlage');vor=await g.locator('.mitglied .wer').all_inner_texts();await s.klick(merk='profil0',nach='profil');await s.klick(css='.profil .fuss button',nach='heimat')
    for n in ('aussehen','talent','charakter','team'):await s.klick(css=F,nach=n)
    ok(vor==await g.locator('.mitglied .wer').all_inner_texts(),'ein Profil nur angesehen, niemand ist älter: '+' / '.join(vor));await s.klick(css=F,nach='packliste');a=await inhalt(s)
    await s.klick(css='.fuss button:has-text("Back")',nach='team');await s.klick(css='.fuss button:has-text("Back")',nach='ziel');r=await wert(s,'route');await s.klick(merk='route1');await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste');await s.klick(css='.fuss button:has-text("Back")',nach='team');await s.klick(css='.fuss button:has-text("Back")',nach='ziel')
    await nimm(s,'route',r);await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste');ok(a==await inhalt(s),'eine andere Route angesehen und zurück, der Rucksack ist derselbe')
    await s.klick(css=F,nach='expedition');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def flaschen(neu,ok,ordner):
    s=await neu(1600,900);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await suche(s,'Everest');await nimm(s,'jahr','1990');await nimm(s,'monat','May');await auf_wert(s,'stil','Alpine style');await auf_wert(s,'flaschen','Yes');await s.klick(css=F,nach='team');await s.klick(merk='aus_vorlage');await s.klick(css=F,nach='packliste')
    ok(await g.locator('[data-merk=flaschenplan1]').count()==1,'auf der Packseite steht, wann man die Flasche aufsetzt');await s.pruefe('Packseite mit Flaschen');await s.foto('fix13c_flaschenplan.jpg');w=await wert(s,'flaschenplan');await s.klick(merk='flaschenplan1');ok(await wert(s,'flaschenplan')!=w,'und lässt sich ändern: '+w+', '+await wert(s,'flaschenplan'))
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def meldungen(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await suche(s,'Eiger');await nimm(s,'jahr','1985');await nimm(s,'monat','July');await auf_wert(s,'stil','Alpine style');await auf_wert(s,'tod','No')
    vor=await wert(s,'monat');await g.evaluate("Bruecke.senden('ziel','zeile_waehlen',{zeile:'monat',nr:'kein Monat'})");await g.wait_for_selector('#innen');ok(await wert(s,'monat')==vor,'innerer Fehler: kurzer Satz, die alte Wahl bleibt: '+await s.text('#innen'));await s.foto('fix13c_innerer_fehler.jpg');await g.locator('#innen').click();s.fehler.clear()
    await s.klick(merk='in_3d',nach='route');await s.berg();await s.malen(False);await s.klick(merk='vorschlagen',nach='linie');await s.klick(merk='merken',nach='route');ok('Saved: ' in await inhalt(s),'gemerkt und gemeldet: '+await s.text('#linie-gemerkt'));await s.pruefe('Route mit gemerkter Linie');await bild(s,'fix13c_linie_gemerkt.jpg')
    await s.klick(merk='zurueck',nach='ziel');await s.klick(css=F,nach='team');await s.klick(merk='aus_vorlage');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach='expedition')
    await s.klick(merk='menue',nach='menue');await s.klick(css='#ueber button:text-is("Save")');await s.klick(css='#ueber .kreuz',nach='expedition');tag=await s.text('.leiste .datum') if await g.locator('.leiste .datum').count() else ''
    await s.klick('Wait a day');await g.wait_for_timeout(300);await s.klick(merk='menue',nach='menue');await s.klick(css='#ueber button:text-is("Load")');await g.wait_for_timeout(400);t=await g.evaluate('document.querySelector("#ueber").innerText');ok('Load without saving?' in t,'Laden fragt erst: '+t.replace('\n',' '));await s.pruefe('Rückfrage beim Laden');await s.foto('fix13c_laden_fragt.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def tour(neu,ok,ordner):
    s=await neu(1600,900,.5);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await suche(s,'El Capitan');await nimm(s,'jahr','1995');await nimm(s,'monat','June');await auf_wert(s,'stil','Alpine style');await nimm(s,'route',next(n for n in [await wert(s,'route')]));namen=[]
    await s.klick(merk='route_liste');namen=await g.locator('.klappliste .eintrag').all_inner_texts();await g.keyboard.press('Escape');await g.wait_for_timeout(200);await nimm(s,'route',next(n for n in namen if 'Nose' in n));await s.klick(css=F,nach='team');await s.klick(merk='aus_vorlage');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach='expedition');await s.malen(False)
    viele=0;geaendert=None
    async def merke(w,i):
        nonlocal viele,geaendert
        if w=='berg' and await g.locator('#ueber').is_hidden():
            n=await g.locator('.erzaehlung p, .text p').count();viele=max(viele,n)
            if geaendert is None and i>6 and await g.locator('[data-merk=umplanen]:not([disabled])').count():
                titel=await s.text('.unterschrift h2') if await g.locator('.unterschrift h2').count() else '';await s.irgendwohin(merk='umplanen')
                if await steht(s)=='linie':await s.berg();await bild(s,'fix13c_umplanen.jpg');await s.irgendwohin(merk='planen')
                geaendert=(titel,await s.text('.unterschrift h2') if await g.locator('.unterschrift h2').count() else '')
    fertig=await bis_bericht(s,merke,hoechstens=500);ok(fertig,'die Tour geht bis zum Bericht');ok(geaendert is None or geaendert[0]==geaendert[1],f'derselbe Weg, derselbe Name: {geaendert}')
    if fertig:
        t=await inhalt(s);ok('your own line' not in t.lower(),'im Bericht heißt die Route beim Namen');await s.pruefe('Bericht der Tour');await bild(s,'fix13c_bericht_tour.jpg');print('     ',t[:900].replace('\n',' | '))
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def abenteuer(neu,ok,ordner):
    s=await neu(1600,900);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await s.klick(merk='art1');await s.klick(css=F,nach='team');await s.klick('Random team');await s.klick(css=F,nach='proviant')
    for _ in range(40):
        if 'Enough to get there?' in await inhalt(s):break
        await s.klick(css='.zeile >> nth=0 >> button >> nth=0')
    ok('Enough to get there?' in await inhalt(s),'mit weniger Essen steht beim Packen, dass es nicht reicht');await s.pruefe('Vorräte');await s.foto('fix13c_vorraete.jpg');await s.klick('Pack again');await s.klick(css=F,nach='abenteuer');n=0
    async def merke(w,i):
        nonlocal n
        if i==12:await s.foto('fix13c_abenteuer.jpg')
    ok(await bis_bericht(s,merke,vorn=('.dock .haupt','.fuss .haupt')),'das Abenteuer geht bis zum Bericht');await s.pruefe('Bericht des Abenteuers');await s.foto('fix13c_bericht_abenteuer.jpg');ok(await g.locator('path.offen').count()>0 and await g.locator('path.gegangen').count()>0,'auf der Karte sieht man, wie weit sie kamen')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
FIX13=[('fix13_planen',planen),('fix13_flaschen',flaschen),('fix13_meldungen',meldungen),('fix13_tour',tour),('fix13_abenteuer',abenteuer)]
