"""Die Rettung über die echten Knöpfe (RETTUNG): als Helfer, als Opfer, nach dem eigenen Tod und die Suche am Everest.
Damit nicht hunderte Touren nötig sind, stellt das Testprogramm die Notlage her (kern.tests/Rettung/Notprobe.cs), danach wird nur geklickt.
python3 spiel/probe_oberflaeche.py --nur rettung --fotos spiel/fotos/rettung"""
from probe_spieltest import zum_ziel,bis,wo
F='.fuss .haupt'
W=".antworten .moeglich:not([disabled])"

async def team(s,zahl):
    g=s.g
    while await g.locator('.mensch, .teamzeile').count()<0:pass
    while await g.locator('[data-merk=weg1]').count():await s.klick(merk='weg1')
    for _ in range(9):
        if 'Elite' in await s.text('[data-merk=aus_vorlage]'):break
        await s.klick(merk='vorlage1')
    for _ in range(zahl-1):await s.klick(merk='aus_vorlage')
async def dahin(s):
    """Start der Tour. Sagt das Spiel, dass niemand vorsteigen kann, bleibt man trotzdem hier."""
    await s.irgendwohin(css=F)
    if await wo(s)=='frage':await s.irgendwohin(merk='antwort0')
async def los(s,gegend,route,jahr,monat,stil,zahl):
    await zum_ziel(s,gegend,route,jahr,monat,stil,'No');await s.klick(css=F,nach='team');await team(s,zahl);await s.klick(css=F,nach='packliste');await dahin(s)
async def waehle(s,*worte):
    """Nimmt die erste Antwort, in der eines der Worte steht, sonst die erste, die geht."""
    l=await s.g.locator(W+' .was').all_inner_texts()
    for w in worte:
        for i,t in enumerate(l):
            if w.lower() in t.split(' (')[0].lower():await s.irgendwohin(css=f'{W} >> nth={i}');return t
    if not l:return None
    await s.irgendwohin(css=f'{W} >> nth=0');return l[0]
async def bis_berg(s):
    for _ in range(12):
        if await wo(s)=='berg':return
        if await wo(s)=='frage':await s.irgendwohin(merk='antwort0');continue      # allein vor der Dämmerung oder niemand kann vorsteigen: trotzdem los
        l=s.g.locator('.jetzt .tinte');await s.irgendwohin(css='.jetzt .tinte >> nth=0' if await l.count() else '[data-merk="tag"]')
    raise Exception('kommt nicht los')
async def zeige(s,wann):print(f'     {wann}: {await wo(s)} | '+(await s.g.evaluate("(document.querySelector('.einsatzziel')||{innerText:''}).innerText"))+' | '+' / '.join(await s.g.locator('.antworten .moeglich .was').all_inner_texts()))

async def helfer(neu,ok,ordner):
    """Zwei gehen voraus, einer bricht sich das Bein. Der Spieler hört es, geht hin, versorgt ihn und bringt ihn hinunter."""
    s=await neu(1600,900,.5);g=s.g;await los(s,'Eiger','West',1966,'July','Alpine style',5);await s.malen(False);await bis_berg(s)
    for _ in range(4):await waehle(s,'on','up')
    s.kern.an('!not voraus');ziele=[];bilder=set()
    for i in range(120):
        if await wo(s)!='berg':break
        z=await g.evaluate("(document.querySelector('.einsatzziel')||{innerText:''}).innerText")
        if z and (not ziele or ziele[-1]!=z):ziele.append(z);await s.pruefe('Einsatz, '+z)
        art=z.split(' ')[1] if ' ' in z else ''
        if z and art not in bilder:bilder.add(art);await s.malen(True);await s.foto(f'einsatz_{len(bilder)}.jpg');await s.malen(False)
        if i<40:await zeige(s,i)
        await waehle(s,'Go and help','Everyone','Take everything','Treat','Take care','Carry','Bring','Climb down','Go on')
    print('     '+' > '.join(ziele));ok(len(ziele)>=3,'das Ziel steht oben und wechselt mit jedem Schritt');ok(await wo(s) in('bericht','expedition'),'der Einsatz geht zu Ende')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def spiele(s,ok,name,worte,bilder=3,hoechstens=150):
    """Klickt bis zum Ende, prüft jede Seite mit einem neuen Ziel und macht die ersten Bilder."""
    g=s.g;ziele=[]
    for i in range(hoechstens):
        if await wo(s)!='berg':break
        z=await g.evaluate("(document.querySelector('.einsatzziel')||{innerText:''}).innerText")
        if z and (not ziele or ziele[-1]!=z):
            if z not in ziele and len(set(ziele))<bilder:await s.pruefe(name+', '+z);await s.malen(True);await s.foto(f'{name}_{len(set(ziele))+1}.jpg');await s.malen(False)
            ziele.append(z)
        if z and len(ziele)<12:await zeige(s,i)
        await waehle(s,*worte)
    print('     '+' > '.join(ziele[:12]));return ziele

async def opfer(neu,ok,ordner):
    """Der Spieler ist allein und bricht sich das Bein. Jemand weiß, wann er zurück sein wollte."""
    s=await neu(1600,900,.5);g=s.g;await los(s,'Eiger','West',1985,'July','Alpine style',1);await s.malen(False);await bis_berg(s)
    for _ in range(5):await waehle(s,'Go on','Climb')
    s.kern.an('!not ich');z=await spiele(s,ok,'opfer',('Shout','Take shelter','Go on'));ok(any('You need help' in x for x in z),'oben steht, dass er Hilfe braucht');ok(await wo(s)=='bericht','die Tour geht zu Ende, '+await wo(s));await s.pruefe('Bericht danach');await s.malen(True);await s.foto('opfer_bericht.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

def abbrechen(wann):
  async def lauf(neu,ok,ordner):
    """Mitten im Einsatz bricht der Spieler ab."""
    s=await neu(1600,900,.5);g=s.g;await los(s,'Eiger','West',1966,'July','Alpine style',5);await s.malen(False);await bis_berg(s)
    for _ in range(4):await waehle(s,'Go on','Climb')
    s.kern.an('!not voraus');ab=False
    for i in range(60):
        if await wo(s)!='berg':break
        z=await g.evaluate("(document.querySelector('.einsatzziel')||{innerText:''}).innerText")
        if i<25:await zeige(s,i)
        if not ab and wann in z:await s.pruefe('Abbrechen steht da');await s.malen(True);await s.foto('abbrechen.jpg');await s.malen(False);await s.irgendwohin(merk='einsatz_abbrechen');ab=True;continue
        await waehle(s,'Go and help','Everyone','Travel light','Treat','Stay with',"Don't go",'Climb down','Go on')
    ok(ab,'Abbrechen steht als Knopf da');ok(await wo(s) in('bericht','expedition'),'die Tour geht zu Ende');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
  return lauf

def danach(bescheid):
  async def lauf(neu,ok,ordner):
    """Nach dem eigenen Tod: der Bericht, und der Knopf „What happened after“."""
    if True:
        s=await neu(1600,900,.5);g=s.g;await zum_ziel(s,'Eiger','West',1985,'July','Alpine style','No')
        if not bescheid:await bis(s,'bescheid',lambda w:w=='No')
        else:await s.pruefe('Wo und wann, mit Bescheid');await s.foto('bescheid.jpg')
        await s.klick(css=F,nach='team');await team(s,1);await s.klick(css=F,nach='packliste');await dahin(s);await s.malen(False);await bis_berg(s)
        for _ in range(4):await waehle(s,'Go on','Climb')
        s.kern.an('!not alle_tot')
        for _ in range(6):
            if await wo(s)!='berg':break
            await waehle(s,'Go on')
        ok(await wo(s)=='bericht','nach dem Tod kommt der Bericht');await s.klick(merk=None,text='What happened after');await g.wait_for_selector('#danach');t=await s.text('#danach');print('     '+t.replace('\n',' | '));await s.pruefe('What happened after');await s.malen(True);await s.foto(f'danach_{"bescheid" if bescheid else "ohne"}.jpg')
        ok(('Nobody knew' in t)!=bescheid,'nur was die anderen wissen');await s.klick(text='The climb');ok(await g.locator('#ergebnis').count()==1,'zurück zum Ergebnis');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
  return lauf

async def suche(neu,ok,ordner):
    """Am Everest kommen zwei nicht zurück. Der Spieler wird gefragt und geht selbst."""
    s=await neu(1600,900,.5);g=s.g;await los(s,'Everest','',1963,'April','Camps and fixed ropes',6);await s.malen(False)
    async def tag():
        n=await wo(s)
        if n=='expedition':await s.irgendwohin(merk='tag')
        elif n=='berg':await s.irgendwohin(css='.umschalter button >> nth=2')
        elif n=='frage':print('     Frage: '+(await g.evaluate("document.getElementById('ueber').innerText")).replace('\n',' | '));await s.irgendwohin(merk='antwort0')
        else:raise Exception('steht auf '+n)
    for _ in range(9):await tag()
    while await wo(s)!='expedition':await tag()
    s.kern.an('!not fehlt')
    async def gesucht():return await wo(s)=='frage' and await g.locator('#ueber button:has-text("Send nobody")').count()>0      # andere Fragen, etwa zum Sturm, kommen dazwischen
    for i in range(12):
        if await gesucht():break
        await tag();print('     ',i,await wo(s))
    ok(await wo(s)=='frage','er wird gefragt');t=await g.evaluate("document.getElementById('ueber').innerText");print('     '+t.replace('\n',' | '));await s.pruefe('Suchfrage');await s.foto('suche_frage.jpg')
    for _ in range(5):
        if 'yourself' in t:break
        await s.irgendwohin(css='#ueber button:has-text("Send nobody")')
        for _ in range(12):
            if await gesucht():break
            await tag()
        t=await g.evaluate("document.getElementById('ueber').innerText");print('     '+t.replace('\n',' | '));await s.foto('suche_frage.jpg')
    ok('yourself' in t,'selbst gehen steht da');await s.irgendwohin(merk='antwort0');ok(await wo(s)=='berg','er geht los');await zeige(s,'los');z=await spiele(s,ok,'suche',('Everyone','Treat','Help bring','Stay with','Go on','Climb down'),4)
    ok(any('find' in x for x in z),'oben steht, dass er sie sucht');ok(await wo(s) in('expedition','frage','bericht'),'danach geht die Expedition weiter, '+await wo(s));await s.pruefe('Expedition danach');await s.foto('suche_danach.jpg');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
async def verschuettet(neu,ok,ordner):
    """Eine Lawine hat einen Partner verschüttet. Erst die Lage, dann die Frage, dann das Ergebnis."""
    s=await neu(1600,900,.5);g=s.g;await los(s,'Eiger','West',1985,'July','Alpine style',4);await s.malen(False);await bis_berg(s)
    for _ in range(4):await waehle(s,'Go on','Climb')
    s.kern.an('!not verschuettet');da=False
    for i in range(90):
        if await wo(s)!='berg':break
        l=await g.locator(W+' .was').all_inner_texts()
        if any('dig' in t for t in l) and not da:da=True;await zeige(s,'Frage');await s.pruefe('Verschüttet');await s.malen(True);await s.foto('verschuettet.jpg');await s.malen(False);await waehle(s,'Search and dig');print('     '+(await s.text('.szene .inhalt'))[:300].replace('\n',' '));await s.foto('verschuettet_danach.jpg');continue
        await waehle(s,'Go on','Climb down')
    ok(da,'er wird gefragt, bevor jemand gräbt');ok(await wo(s) in('bericht','expedition'),'die Tour geht zu Ende, '+await wo(s));ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def fest(neu,ok,ordner):
    """Allein und ohne Seil in der Wand, die nächste Stelle ist zu schwer."""
    s=await neu(1600,900,.5);g=s.g;await zum_ziel(s,'El Capitan','Freerider',2010,'June','One push','Yes');await bis(s,'solo',lambda w:'olo' in w or 'lone' in w);await bis(s,'freisolo',lambda w:w=='Yes')
    await s.klick(css=F,nach='team');await team(s,1);await s.klick(css=F,nach='packliste');await dahin(s);await s.malen(False);await bis_berg(s);s.kern.an('!not fest');gerufen=False;da=False
    for i in range(60):
        if await wo(s)!='berg':break
        l=await g.locator(W+' .was').all_inner_texts()
        if i<15:await zeige(s,i)
        if any('call for help' in t for t in l) and not gerufen:gerufen=True;await s.pruefe('Steht fest');await s.malen(True);await s.foto('fest_1.jpg');await s.malen(False);await waehle(s,'call for help');continue
        if any('Shout' in t for t in l) and not da:da=True;await s.pruefe('Ruft um Hilfe');await s.malen(True);await s.foto('fest_2.jpg');await s.malen(False)
        await waehle(s,'Shout','call for help','Go on')
    ok(gerufen,'stehen bleiben und rufen steht da');ok(da,'dann geht es als Notfall weiter');ok(await wo(s)=='bericht','die Tour geht zu Ende');await s.foto('fest_bericht.jpg');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def klein_de(neu,ok,ordner):
    """Dieselben Seiten auf Deutsch in einem kleinen Fenster, dort ist am wenigsten Platz: Not, eigener Tod und was danach geschah."""
    from probe_ablauf import sprache
    s=await neu(1280,720,.5);g=s.g;await sprache(s,True);await zum_ziel(s,'Eiger','West',1985,'Juli','Alpinstil','Nein');await s.pruefe('de, Wo und wann');await s.klick(css=F,nach='team')
    while await g.locator('[data-merk=weg1]').count():await s.klick(merk='weg1')
    for _ in range(4):await s.klick(merk='aus_vorlage')
    await s.klick(css=F,nach='packliste');await dahin(s);await s.malen(False);await bis_berg(s)
    for _ in range(4):await waehle(s,'Weitergehen','Weiter')
    s.kern.an('!not voraus');gesehen=set()
    for i in range(12):
        if await wo(s)!='berg':break
        if await g.locator('.einsatzziel').count():
            z=await s.text('.einsatzziel span')
            if z not in gesehen:gesehen.add(z);await s.pruefe('de, '+z);await s.foto(f'de_einsatz_{len(gesehen)}.jpg')
        if len(gesehen)>=5:break
        await zeige(s,i);await waehle(s,'Hingehen und','Alle gehen')
    ok(len(gesehen)>=3,'die Schritte stehen auf Deutsch da');s.kern.an('!not ich_tot')
    for _ in range(8):
        if await wo(s)!='berg':break
        await waehle(s,'Weiter')
    ok(await wo(s)=='bericht','der Bericht kommt');await s.klick(text='Was danach geschah');await g.wait_for_selector('#danach');print('     '+(await s.text('#danach')).replace('\n',' | '));await s.pruefe('de, was danach geschah');await s.foto('de_danach.jpg');ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))
RETTUNG=[('rettung_helfer',helfer),('rettung_opfer',opfer),('rettung_abbrechen_unterwegs',abbrechen('reach')),('rettung_abbrechen_dort',abbrechen('bring')),('rettung_danach_bescheid',danach(True)),('rettung_danach_ohne',danach(False)),('rettung_suche',suche),('rettung_verschuettet',verschuettet),('rettung_fest',fest),('rettung_klein',klein_de)]
