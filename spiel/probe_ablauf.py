"""Was die Probe der Oberfläche klickt. Jeder Abschnitt bekommt neu(breite,hoehe) für ein Fenster, ok(ja,text) und den Ordner des Spielers."""
import os,json
from probe_berg3d import BERG3D
VOR=[('start','prototype_start'),('ziel','prototype_climb'),('team','prototype_team'),('heimat','prototype_home'),('aussehen','prototype_look'),('talent','prototype_talent'),('charakter','prototype_character'),('packliste','prototype_packing'),('menue','prototype_menu'),('einstellungen','prototype_settings'),('profil',None)]

async def sprache(s,deutsch):
    await s.klick(merk=None,css='.start button >> nth=2',nach='einstellungen')
    jetzt=await s.text('.zeile .wert')
    if (jetzt=='Deutsch')!=deutsch:await s.klick(merk='sprache1');await s.g.wait_for_timeout(100)
    await s.klick(css='.fuss button >> nth=0',nach='start')

async def vor_der_tour(s,ok,wie,foto):
    """Einmal von Start bis zur Packliste, jede Seite prüfen."""
    async def seite(n):
        await s.pruefe(f'{wie} {n}')
        if foto:await s.foto(foto(n))
    await seite('start')
    await s.klick(css='.start .gross.haupt',nach='ziel');await seite('ziel')
    await s.klick(merk='menue',nach='menue');await seite('menue')
    await s.klick(css='.kreuz',nach='ziel')
    await s.klick(css='.fuss .haupt',nach='team');await seite('team')
    await s.klick(merk='profil0',nach='profil');await seite('profil')
    await s.klick(css='.profil .fuss button',nach='heimat');await seite('heimat')
    await s.klick(css='.fuss .haupt',nach='aussehen');await seite('aussehen')
    await s.klick(css='.fuss .haupt',nach='talent');await seite('talent')
    await s.klick(css='.fuss .haupt',nach='charakter');await seite('charakter')
    await s.klick(css='.fuss .haupt',nach='team')
    await s.klick(css='.fuss .haupt',nach='packliste');await seite('packliste')
    await s.klick(merk='menue',nach='menue')
    await s.klick(css='.menue .gross >> nth=2',nach='einstellungen');await seite('einstellungen')
    await s.klick(css='.fuss button',nach='packliste')

async def fotos_vorher(neu,ok,ordner):
    for deutsch in(False,True):
        for w,h in((1920,1080),(1280,720)):
            s=await neu(w,h);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"} {w}'
            await vor_der_tour(s,ok,wie,lambda n:f'{n}.jpg' if not deutsch and w==1920 else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
            ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await s.g.close()

async def durchklicken(neu,ok,ordner):
    """Alles, was auf den Seiten vor der Tour einen Knopf hat, und ob es wirkt."""
    s=await neu(1600,900);g=s.g;F='.fuss .haupt'
    ok(await g.locator('.start button').nth(1).is_disabled() and await s.text('.start button >> nth=1')=='No saved game','ohne Spielstand ist Laden grau und sagt warum')
    await s.klick(css='.start .gross.haupt',nach='ziel')
    async def werte():return [x.strip() for x in await g.locator('.zeile .wert').all_inner_texts()]
    await s.klick(merk='jahr-1');ok((await werte())[3]=='1974','Pfeil links am Jahr')
    e=g.locator('[data-merk="jahr-1"]');await e.hover();await g.mouse.down();await g.wait_for_timeout(900);await g.mouse.up();await g.wait_for_timeout(150);j=int((await werte())[3]);ok(j<1970,f'gedrückt halten blättert weiter, jetzt {j}')
    await g.wait_for_timeout(300);ok(int((await werte())[3])==j,'und hört beim Loslassen auf')
    for _ in range(j-1963):await s.klick(merk='jahr-1')
    r=set()
    for _ in range(12):await s.klick(merk='route1');r.add((await werte())[5])
    ok('The Nose' in r and 'Zodiac' not in r and 'North America Wall' not in r,f'1963 gibt es nur Routen bis 1963: {sorted(r)}')
    await s.klick(merk='jahr-1');ok((await werte())[3]=='2020','vor 1963 geht es bei 2020 weiter')
    for z in('gebiet','berg','start','monat','stil','tempo','frei','tod'):
        a=await werte();await s.klick(merk=z+'1');ok(await werte()!=a,'Zeile '+z+' ändert sich')
    bilder=set();await s.pruefe('andere Gegend')
    for _ in range(3):
        for _ in range(3):
            bilder.add(await g.evaluate('document.querySelector(".bergbild").getAttribute("src")||"ohne"'));ok(await g.evaluate('(async()=>{const b=document.querySelector("img.bergbild");if(!b)return true;await b.decode();return b.naturalWidth>300})()'),'Bild lädt');await s.klick(merk='berg1')
        await s.klick(merk='gebiet1')
    ok(len(bilder)>=6 and 'ohne' in bilder,f'Bilder der Berge: {sorted(bilder)}')
    for _ in range(25):
        await s.klick('Random climb')
        a=await g.evaluate('document.querySelector(".zeilen,.kasten").innerText');
        if 'undefined' in a:ok(False,'Zufall')
    await s.pruefe('nach 25 mal würfeln')
    # Team
    await s.klick(css=F,nach='team');leute=lambda:g.locator('.mitglied h2').all_inner_texts()
    ok(len(await leute())==2,'zwei Leute am Anfang')
    await s.klick(merk='weg1');ok(await leute()==['Toni Berger'],'Entfernen');ok(await g.locator('[data-merk="weg0"]').count()==0,'sich selbst kann man nicht entfernen')
    await s.klick('Random',css='.dazu .gross >> nth=1');await s.klick(merk='vorlage1');await s.klick(merk='aus_vorlage');L=await leute();ok(len(L)==3 and len(set(L))==3,f'gewürfelt und aus Vorlage dazu: {L}')
    w=await g.locator('.mitglied').nth(2).inner_text();ok('Template, top in the country' in w and w.count('\n7')==2 and w.count('\n5')==8,'Vorlage im Land vorn hat zwei Werte auf 7 und acht auf 5')
    for _ in range(4):await s.klick(merk='aus_vorlage')
    await s.pruefe('Team mit sieben Leuten');await s.foto('pruefung/team_sieben.jpg')
    await s.klick('Random team');ok(2<=len(await leute())<=4 and (await leute())[0]=='Toni Berger','Team würfeln behält einen selbst')
    await s.klick('Another team');ok(await g.locator('.reiter button').count()==2 and await g.locator(F).count()==0 and 'nobody' in await s.text('.grund'),'weiteres Team, ohne Leute geht es nicht weiter und das steht da')
    await s.klick(merk='berg1');await s.klick(css='.dazu .gross >> nth=1');await s.pruefe('weiteres Team');await s.foto('team_weiteres.jpg');ok(await g.locator(F).count()==1,'mit Leuten geht es weiter')
    await s.klick('Another team');await s.klick('Remove this team');ok(await g.locator('.reiter button').count()==2,'weiteres Team wieder weg')
    # New climber
    await s.klick('Create new',nach='heimat');n=await s.text('.unterschrift h2')
    for _ in range(9):await s.klick(merk='land1')
    ok('Namche' in await s.text('.zeile:nth-child(2) .wert') and await s.text('.unterschrift h2')!=n,'Land ändert Wohnort und Name')
    await s.klick(css=F,nach='aussehen');ok(await s.text('.zeile .wert')=='Central Asian','die Heimat schlägt das Aussehen vor')
    await g.locator('.namen input').first.fill('Ł<b>ucja');await g.locator('.namen input').nth(1).fill('Żółć');await g.keyboard.press('Enter');await g.wait_for_timeout(150);ok(await s.text('.unterschrift h2')=='Ł<b>ucja Żółć','geschriebener Name kommt an, auch mit Sonderzeichen')
    a=await g.evaluate('kopfzeiten.length');await g.locator('.namen input').first.fill('Otto');await s.klick(css=F,nach='talent');ok(await s.text('.unterschrift h2')=='Otto Żółć','Name schreiben und gleich auf Weiter, der Klick geht nicht verloren');await s.klick('Back',nach='aussehen')
    await s.klick(merk='frau');z=await g.locator('.zeile').count();ok(z==6,'bei Frauen fehlt die Zeile Bart');await s.pruefe('Frau');await s.klick(merk='mann')
    k=[await g.evaluate('(document.querySelector(".portraet img")||{}).src||""')]
    for z in('gesicht','haar','haarfarbe','bart','brille','kopf'):
        await s.klick(merk=z+'1');await g.wait_for_function('a=>{const i=document.querySelector(".portraet img");return i&&i.src!==a}',arg=k[-1],timeout=60000);k.append(await g.evaluate('document.querySelector(".portraet img").src'))
    ok(len(set(k))==7,'jede Zeile ändert das Bild')
    a=await g.evaluate('kopfzeiten.length');await s.klick(merk='kopf-1');await g.wait_for_timeout(400);ok(await g.evaluate('kopfzeiten.length')==a,'ein schon gezeichneter Kopf wird nicht noch einmal gezeichnet')
    print('     Zeit je Kopf hier ohne Grafikkarte, ms:',await g.evaluate('kopfzeiten'),'davon Zusammensetzen',await g.evaluate('kopfbauzeiten'))
    for _ in range(3):await s.klick('Random look')
    await s.klick(css=F,nach='talent');frei=lambda:s.text('.faehigkeiten .titelzeile span:last-child')
    ok(await frei()=='0 points left' and await g.locator('.plus:not([disabled])').count()<=10,'ohne Punkte ist Plus grau')
    await s.klick(css='.punkt .plus:not([disabled]) >> nth=0');ok(await frei()!='0 points left','Minus gibt Punkte frei: '+await frei());await s.klick('Random talent');await s.pruefe('Talent gewürfelt')
    await s.klick(css=F,nach='charakter');an=g.locator('.wahl button[aria-pressed="true"]');ok(await an.count()==0 and await g.locator(F).count()==0 and await s.text('.grund')=='Choose 3 more','ohne Charakter geht es nicht weiter und das steht da')
    await s.klick(merk='FEARLESS');ok(await g.locator('[data-merk="NERVOUS"]').is_disabled(),'ein Gegensatz wird grau')
    for q in('PATIENT','LOYAL','PROUD','HUMBLE','DECISIVE','VISIONARY'):
        if await g.locator(f'[data-merk="{q}"]').is_enabled():await s.klick(merk=q)
    ok(await an.count()==6 and await g.locator('[data-merk="FEMINIST"]').is_disabled(),'höchstens sechs');await s.klick('Random character')
    await s.klick(css=F,nach='team');ok(len(await leute())>=2,'der neue Kletterer ist im Team');await s.pruefe('Team danach')
    # Packliste
    await s.klick(css=F,nach='packliste');gew=lambda:g.locator('.pack .gewicht').all_inner_texts();a=await gew();n=await g.locator('#pack0 .teil').count()
    await g.locator('#pack0 .teil').first.drag_to(g.locator('.pack').last);await g.wait_for_timeout(200);b=await gew();ok(b[0]!=a[0] and b[-1]!=a[-1] and await g.locator('#pack0 .teil').count()==n-1,f'Teil gezogen, Gewicht {a[0]} auf {b[0]}, unten {a[-1]} auf {b[-1]}')
    await g.locator('#pack0 .teil').first.click();await g.locator('.pack').nth(1).locator('h2').click();await g.wait_for_timeout(150);ok(await g.locator('#pack0 .teil').count()==n-2,'Teil auch mit zwei Klicks verschoben')
    await s.klick('Pack again');ok(await gew()==a,'neu packen stellt alles zurück')
    # Einstellungen und Spielstand
    await s.klick(merk='menue',nach='menue');await s.klick(merk='speichern');await g.wait_for_timeout(600);ok(await s.text('.menue .haupt')=='Saved' and os.path.exists(ordner+'/spielstand.json'),'Speichern schreibt den Spielstand');ok(os.path.exists(ordner+'/koepfe.json'),'und die Köpfe daneben')
    team=json.load(open(ordner+'/spielstand.json'))['stand'];ok(team['seite']=='packliste','der Spielstand kennt die Seite')
    await s.klick('Settings',nach='einstellungen');await s.klick(merk='einheiten1');await s.klick(merk='anzeige1');ok((await werte())[1:]==['Feet and Fahrenheit','Window'],'Einheiten und Anzeige');await s.pruefe('Einstellungen');ok(json.load(open(ordner+'/einstellungen.json'))=={'version':1,'sprache':'en','einheiten':'fuss','anzeige':'fenster'},'werden gemerkt');await s.klick(merk='einheiten1')
    await s.klick(css=F,nach='packliste');await s.klick('Back',nach='team');await s.klick('Back',nach='ziel');await s.klick('Back',nach='start')
    await s.klick(css='.start .gross.haupt',nach='ziel');await s.klick('Back',nach='start');await s.klick('Load',nach='packliste');ok(await gew()==a,'Laden bringt alles zurück, Seite und Gewichte')
    await s.klick(merk='menue',nach='menue');await g.evaluate('document.body.removeAttribute("data-steht")');await g.keyboard.press('Escape');await s.steht('packliste');ok(True,'Escape schließt das Menü')
    open(ordner+'/spielstand.json','w').write('{kaputt');await s.klick(merk='menue',nach='menue');await s.klick('Load');ok('broken' in await s.text('.menue p'),'ein kaputter Spielstand wird gemeldet');await s.pruefe('Meldung im Menü')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def tempo_vorher(neu,ok,ordner):
    s=await neu(1600,900);F='.fuss .haupt';Z='.fuss .knoepfe:last-child .gross:first-of-type'
    for runde in range(3):
        for c,n in(('.start .haupt','ziel'),(F,'team'),('[data-merk="profil0"]','profil'),('.profil .fuss button','heimat'),(F,'aussehen'),(F,'talent'),(F,'charakter'),(F,'team'),(F,'packliste'),('.menueknopf','menue'),('.menue .gross:nth-child(4)','einstellungen'),('.fuss button','packliste'),(Z,'team'),(Z,'ziel'),(Z,'start')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()

async def halten(neu,ok,ordner):
    """Ein Pfeil blättert nur, solange man ihn hält, egal wie das Halten endet (RED-C, C8)."""
    s=await neu(1600,900);g=s.g;await s.klick(css='.start .gross.haupt',nach='ziel');c=await g.context.new_cdp_session(g)
    jahr=lambda:g.evaluate('[...document.querySelectorAll(".zeile .wert")].map(e=>+e.textContent.trim()).find(z=>z>1900)')
    async def finger(art,p=None):await c.send('Input.dispatchTouchEvent',dict(type=art,touchPoints=[dict(x=p[0],y=p[1])] if p else []))
    async def ort():
        b=await g.locator('[data-merk="jahr1"]').bounding_box();return b['x']+b['width']/2,b['y']+b['height']/2
    async def blaettern(was,anfang,ende):
        a=await jahr();await anfang();await g.wait_for_timeout(1000);m=await jahr();await ende();await g.wait_for_timeout(250);x=await jahr();await g.wait_for_timeout(700);y=await jahr()
        ok((m-a)%58>=3,f'{was}, gehalten blättert der Pfeil, {a} nach {m}');ok(x==y,f'{was}, danach steht er still, {x} und {y}');await g.mouse.up();await g.mouse.click(800,30);await g.wait_for_timeout(100)
    x,y=await ort()
    async def maus():await g.mouse.move(x,y);await g.mouse.down()
    async def tipp():await finger('touchStart',(x,y))
    await blaettern('Maus losgelassen',maus,lambda:g.mouse.up())
    await blaettern('Finger weg',tipp,lambda:finger('touchEnd'))
    await blaettern('Finger abgebrochen, etwa beim Wischen',tipp,lambda:finger('touchCancel'))
    await blaettern('Fenster verliert den Fokus',maus,lambda:g.evaluate('window.dispatchEvent(new Event("blur"))'))
    async def weg():await g.evaluate('Object.defineProperty(document,"hidden",{get:()=>true,configurable:true});document.dispatchEvent(new Event("visibilitychange"))')
    await blaettern('Fenster verkleinert',maus,weg);await g.evaluate('delete document.hidden')
    # Ein langsamer Klick direkt nach dem Schreiben geht nicht verloren, obwohl die Seite dazwischen neue Werte bekommt
    await s.klick(css='.fuss .haupt',nach='team');await s.klick('Create new',nach='heimat');await s.klick(css='.fuss .haupt',nach='aussehen')
    await g.locator('input').first.fill('Ludwig');b=await g.locator('.fuss .haupt').bounding_box();await g.mouse.move(b['x']+20,b['y']+20);await g.mouse.down();await g.wait_for_timeout(300);await g.mouse.up()
    try:await g.wait_for_function('document.body.getAttribute("data-steht")==="talent"',timeout=3000);da=True
    except Exception:da=False
    ok(da and 'Ludwig' in await g.evaluate('document.body.innerText'),'langsamer Klick auf Weiter direkt nach dem Schreiben zählt')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def spielstand(neu,ok,ordner):
    """Die zwei Modi (P22) und alle Fragen, die das Spiel selbst stellt, in beiden Sprachen und Größen."""
    F='.fuss .haupt';datei=ordner+'/spielstand.json'
    for deutsch in(False,True):
        for w,h in((1920,1080),(1280,720)):
            s=await neu(w,h);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"} {w}'
            async def seite(n,wo='rueckfrage'):
                await s.pruefe(f'{wie} {n}');await s.foto(f'{n}.jpg' if not deutsch and w==1920 else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
            async def los(frei,nach):
                await s.klick(css='.start .gross.haupt',nach='ziel')
                if frei:await s.klick(merk='tod1')
                await s.pruefe(f'{wie} ziel, {"frei speichern" if frei else "endgültig"}');await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach=nach)
            if os.path.exists(datei):os.remove(datei)
            # Endgültiger Tod, das Spiel speichert von selbst
            await los(False,'berg');await s.g.wait_for_timeout(300);ok(os.path.exists(datei),f'{wie}, nach dem Losgehen steht der Spielstand da');vorher=open(datei).read()
            await s.klick(merk='menue',nach='menue');await seite('menue_von_selbst');ok(await s.g.locator('.menue .gross:not(:disabled)').count()==2,'nur Einstellungen und Beenden gehen');await s.klick(css='.kreuz',nach='berg')
            # Der Ordner ist gesperrt, das Spiel sagt es
            weg=ordner+'_weg';os.rename(ordner,weg);open(ordner,'w').write('x')
            await s.klick(merk='wahl1',nach='rueckfrage');await seite('rueckfrage_nicht_gespeichert');os.remove(ordner);os.rename(weg,ordner);await s.klick(merk='antwort0',nach='berg');ok(open(datei).read()!=vorher,'noch einmal versuchen speichert')
            # Neu geladene Oberfläche fängt am Start an, dort wartet noch die gespeicherte Tour
            await s.klick(merk='wahl0',nach='bericht');await s.klick(css=F,nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start')
            open(datei,'w').write(vorher);await s.klick(css='.start button >> nth=1',nach='berg');ok(True,'laden')
            # Freies Speichern, Beenden fragt
            await s.klick(merk='wahl0',nach='berg');await s.klick(merk='wahl0',nach='bericht');await s.klick(css=F,nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start')
            await los(True,'berg');await s.klick(merk='menue',nach='menue');await s.klick(css='.menue .gross >> nth=3',nach='rueckfrage');await seite('rueckfrage_beenden')
            await s.g.evaluate('document.body.removeAttribute("data-steht")');await s.g.keyboard.press('Escape');await s.steht('berg');await s.klick(merk='menue',nach='menue');await s.klick(merk='speichern');await s.g.wait_for_timeout(300);await s.klick(css='.kreuz',nach='berg')
            # Eine andere Tour ginge verloren
            await s.klick(merk='wahl0',nach='berg');await s.klick(merk='wahl0',nach='bericht');await s.klick(css=F,nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start')
            await los(False,'rueckfrage');await seite('rueckfrage_andere_tour');await s.klick(merk='antwort1',nach='packliste');await s.klick(css=F,nach='rueckfrage');await s.klick(merk='antwort0',nach='berg')
            ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]))
            await s.klick(merk='wahl0',nach='berg');await s.klick(merk='wahl0',nach='bericht');await s.klick(css=F,nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start');await s.g.close()

async def tempo_tour(neu,ok,ordner):
    s=await neu(1600,900);await s.g.evaluate('Berg3D.ansicht.R.render=()=>{}')      # hier gibt es keine Grafikkarte, gemessen wird alles außer dem Malen des Bergs
    F='.fuss .haupt';M=lambda m:f'[data-merk="{m}"]'
    for runde in range(3):
        for c,n in(('.start .haupt','ziel'),(F,'team'),(F,'packliste'),(F,'berg'),('.seil .weiter','packliste'),(F,'berg'),('.heute .weiter','blatt'),('.kreuz','berg'),(M('navplanung'),'planung'),(M('zurueck'),'berg'),(M('wahl0'),'berg'),(M('wahl0'),'bericht'),(F,'ziel')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()
        await s.klick(merk='gebiet1');await s.klick(merk='gebiet1')
        for c,n in((F,'team'),(F,'packliste'),(F,'expedition'),(M('gruppe1'),'morgen'),(M('werner'),'morgen'),(M('zu_lager1'),'morgen'),('.ende .haupt','expedition'),(M('navplanung'),'planung'),(M('bis'),'frage'),('.kreuz','planung'),(M('zurueck'),'expedition'),(M('tag'),'berg'),(M('wahl0'),'expedition'),(M('ereignis'),'frage'),(M('antwort0'),'expedition'),(M('navplanung'),'planung'),(M('absagen'),'frage'),(M('antwort0'),'bericht'),(F,'ziel'),('.fuss .gross:first-of-type','start')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()

async def auf_tour(s,ok,wie,foto):
    """Beide Beispieltouren einmal durch, jede Seite prüfen."""
    F='.fuss .haupt'
    async def seite(n):
        await s.pruefe(f'{wie} {n}')
        if foto:await s.foto(foto(n))
    async def start(gebiet):
        await s.klick(css='.start .gross.haupt',nach='ziel')
        for _ in range(gebiet):await s.klick(merk='gebiet1')
        await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste')
    # The Nose
    await start(0);await s.klick(css=F,nach='berg');await seite('berg')
    await s.klick(css='.seil .weiter',nach='packliste');await seite('rucksaecke');await s.klick(css=F,nach='berg')
    await s.klick(css='.heute .weiter',nach='blatt');await seite('ganze_tour');await s.klick(css='.kreuz',nach='berg')
    await s.klick(merk='navexpedition',nach='expedition');await seite('expedition_wand');await s.klick(css='.vorrat .weiter >> nth=0',nach='blatt');await s.pruefe(f'{wie} vorraete an der Nose');await s.klick(css='.kreuz',nach='expedition');await s.klick(merk='jetzt-1_0',nach='berg')
    await s.klick(merk='navplanung',nach='planung');await s.pruefe(f'{wie} planung an der Nose');await s.klick(merk='zurueck',nach='berg')
    await s.klick(merk='wahl0',nach='berg');await seite('notfall');await s.klick(merk='wahl0',nach='bericht');await s.pruefe(f'{wie} bericht nach dem Notfall')
    await s.klick(css=F,nach='ziel');await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach='berg');await s.klick(merk='wahl1',nach='berg');await s.pruefe(f'{wie} berg am Morgen');await s.klick(merk='wahl0',nach='bericht');await seite('bericht')
    await s.klick(css=F,nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start')
    # Everest
    await start(2);await s.klick(css=F,nach='expedition');await seite('expedition')
    await s.klick(merk='gruppe1',nach='morgen');await s.klick(merk='werner');await seite('morgen');await s.klick(merk='zu_lager1');await s.klick(merk='ruhig');await s.pruefe(f'{wie} morgen gewählt');await s.klick(css='.ende .haupt',nach='expedition');await s.pruefe(f'{wie} drei Seilschaften')
    await s.klick(css='.vorrat .weiter >> nth=0',nach='blatt');await seite('vorraete');await s.klick(css='.kreuz',nach='expedition')
    await s.klick(merk='navplanung',nach='planung');await seite('planung');await s.klick(merk='bis',nach='frage');await s.pruefe(f'{wie} frage im Plan');await s.klick(css='.kreuz',nach='planung')
    await s.klick(merk='zurueck',nach='expedition');await s.klick(merk='tag',nach='berg');await s.pruefe(f'{wie} berg im Eisbruch');
    if foto:await s.foto(foto('berg_everest'))
    await s.klick(merk='navexpedition',nach='expedition');await seite('expedition_eisbruch');await s.klick(merk='navberg',nach='berg');await s.klick(merk='wahl0',nach='expedition');await s.pruefe(f'{wie} expedition, alle verteilt');await s.klick(merk='ereignis',nach='frage');await seite('frage');await s.klick(merk='antwort0',nach='expedition')
    await s.klick(merk='navplanung',nach='planung');await s.klick(merk='absagen',nach='frage');await s.pruefe(f'{wie} frage absagen');await s.klick(merk='antwort0',nach='bericht');await s.pruefe(f'{wie} bericht vom Everest');await s.klick(css=F,nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start')

async def fotos_tour(neu,ok,ordner):
    for deutsch in(False,True):
        for w,h in((1920,1080),(1280,720)):
            s=await neu(w,h,0 if not deutsch and w==1920 else .6);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"} {w}'
            await auf_tour(s,ok,wie,lambda n:f'{n}.jpg' if not deutsch and w==1920 else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
            ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await s.g.close()

ABLAUF=[('durchklicken',durchklicken),('halten',halten),('spielstand',spielstand),('tempo_vorher',tempo_vorher),('fotos_vorher',fotos_vorher),('tempo_tour',tempo_tour),('fotos_tour',fotos_tour)]+BERG3D
