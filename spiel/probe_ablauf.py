"""Was die Probe der Oberfläche klickt. Jeder Abschnitt bekommt neu(breite,hoehe) für ein Fenster, ok(ja,text) und den Ordner des Spielers."""
import os,json
RUHE=None      # setzt probe_oberflaeche.py
from probe_berg3d import BERG3D
from probe_nachtraege import NACHTRAEGE
from probe_abenteuer import ABENTEUER
from probe_kindheit import KINDHEIT
from probe_spieltest import SPIELTEST
from probe_rettung import RETTUNG
from probe_alter import ALTER
from probe_malen import MALEN
from probe_wm_leute import WM_LEUTE
from probe_kleines import KLEINES
from probe_fix13 import FIX13
from probe_fix14 import FIX14
from probe_karriere import KARRIERE
from probe_welt import WELT
from probe_touren import TOUREN,VORAB,OHNE_MALEN
VOR=[('start','prototype_start'),('ziel','prototype_climb'),('team','prototype_team'),('heimat','prototype_home'),('aussehen','prototype_look'),('talent','prototype_talent'),('charakter','prototype_character'),('packliste','prototype_packing'),('menue','prototype_menu'),('einstellungen','prototype_settings'),('profil',None)]

async def sprache(s,deutsch):
    await s.klick(merk=None,css='[data-merk=einstellungen]',nach='einstellungen')
    jetzt=await s.text('.zeile .wert')
    if (jetzt=='Deutsch')!=deutsch:await s.klick(merk='sprache1');await s.g.wait_for_timeout(100)
    await s.klick(css='.fuss button >> nth=0',nach='start')

async def vor_der_tour(s,ok,wie,foto):
    """Einmal von Start bis zur Packliste, jede Seite prüfen."""
    async def seite(n):
        await s.pruefe(f'{wie} {n}')
        if foto:await s.foto(foto(n))
    await seite('start')
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await seite('ziel')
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
    await s.klick(css='.menue .gross >> nth=3',nach='einstellungen');await seite('einstellungen')
    await s.klick(css='.fuss button',nach='packliste')

async def fotos_vorher(neu,ok,ordner):
    for deutsch in(False,True):
        for w,h in((1920,1080),(1280,720)):
            s=await neu(w,h);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"} {w}'
            await vor_der_tour(s,ok,wie,lambda n:f'{n}.jpg' if not deutsch and w==1920 else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
            ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await s.g.close()

def staende(ordner):
    import glob;o=glob.escape(ordner);return [f for f in glob.glob(o+'/* (1).json')+[ordner+'/spielstand.json']+glob.glob(o+'/spielstaende/*.json') if os.path.exists(f)]
def stand(ordner):
    """Die Datei des zuletzt gespeicherten Spielstands. Sie heißt nach Kletterer, Berg und Tag, am Ende steht ihre Nummer."""
    l=staende(ordner);return max(l,key=os.path.getmtime) if l else ordner+'/spielstand.json'

async def durchklicken(neu,ok,ordner):
    """Alles, was auf den Seiten vor der Tour einen Knopf hat, und ob es wirkt."""
    s=await neu(1600,900);g=s.g;F='.fuss .haupt'
    ok(await g.locator('[data-merk=laden]').is_disabled() and await s.text('[data-merk=laden]')=='No saved game','ohne Spielstand ist Laden grau und sagt warum')
    await s.klick(css='[data-merk=neue_tour]',nach='ziel')
    async def werte():return [x.strip() for x in await g.locator('.zeile .wert').all_inner_texts()]
    jahr=lambda w:int(next(x for x in w if x.isdigit() and 1960<int(x)<2030));a=jahr(await werte());await s.klick(merk='jahr-1');ok(jahr(await werte())==a-1,'Pfeil links am Jahr')
    e=g.locator('[data-merk="jahr-1"]');await e.hover();await g.mouse.down();await g.wait_for_timeout(900);await g.mouse.up();await g.wait_for_timeout(150);j=jahr(await werte());ok((a-j)%58>3,f'gedrückt halten blättert weiter, jetzt {j}')
    await g.wait_for_timeout(300);ok(jahr(await werte())==j,'und hört beim Loslassen auf')
    while jahr(await werte())!=1963:await s.klick(merk='jahr-1')
    r=set()
    route=lambda:g.evaluate('document.querySelector("[data-merk=route1]").closest(".zeile").querySelector(".wert").innerText')
    for _ in range(12):await s.klick(merk='route1');r.add((await route()).strip())
    ok('The Nose' in r and 'Zodiac' not in r and 'North America Wall' not in r,f'1963 gibt es nur Routen bis 1963: {sorted(r)}')
    await s.klick(merk='jahr-1');ok(jahr(await werte())==2020,'vor 1963 geht es bei 2020 weiter')
    for z in('gebiet','berg','monat','stil','frei','tod'):
        a=await werte();await s.klick(merk=z+'1');ok(await werte()!=a,'Zeile '+z+' ändert sich')
    bilder=set();await s.pruefe('andere Gegend')
    for karte in('massiv_09_yosemite','massiv_06_eiger_moench_jungfrau','massiv_01_everest'):
        await s.waehle(karte)
        for _ in range(3):
            bilder.add(await g.evaluate('document.querySelector(".bergbild").getAttribute("src")||"ohne"'));ok(await g.evaluate('(async()=>{const b=document.querySelector("img.bergbild");if(!b)return true;await b.decode();return b.naturalWidth>300})()'),'Bild lädt');await s.klick(merk='berg1')
    ok(len(bilder)>=5 and 'ohne' in bilder,f'Bilder der Berge: {sorted(bilder)}')
    for _ in range(25):
        await s.klick('Random climb')
        a=await g.evaluate('document.querySelector(".zeilen,.kasten").innerText');
        if 'undefined' in a:ok(False,'Zufall')
    await s.pruefe('nach 25 mal würfeln')
    # Team
    stil=lambda:g.evaluate('document.querySelector("[data-merk=stil1]").closest(".zeile").querySelector(".wert").innerText')
    while (await stil()).strip()!='Alpine style':await s.klick(merk='stil1')
    await s.klick(css=F,nach='team');leute=lambda:g.locator('.mitglied h2').all_inner_texts()
    await s.klick('Random team');ok(2<=len(await leute())<=4,'ein gewürfeltes Team für den Alpinstil');ich=(await leute())[0]
    while len(await leute())>1:await s.klick(merk='weg1')
    ok(await leute()==[ich],'Entfernen');ok(await g.locator('[data-merk="weg0"]').count()==0,'sich selbst kann man nicht entfernen')
    await s.klick('Random',css='.dazu .gross >> nth=1');await s.klick(merk='vorlage1');await s.klick(merk='aus_vorlage');L=await leute();ok(len(L)==3 and len(set(L))==3,f'gewürfelt und aus Vorlage dazu: {L}')
    w=await g.locator('.mitglied').nth(2).inner_text();ok('Template' in w,'aus der Vorlage steht dabei')
    for _ in range(4):await s.klick(merk='aus_vorlage')
    await s.pruefe('Team mit sieben Leuten');await s.foto('pruefung/team_sieben.jpg')
    await s.klick('Random team');ok(2<=len(await leute())<=4 and (await leute())[0]==ich,'Team würfeln behält einen selbst')
    await s.klick('Another team');ok(await g.locator('.reiter button').count()==2 and await g.locator(F).count()==0 and 'nobody' in await s.text('.grund'),'weiteres Team, ohne Leute geht es nicht weiter und das steht da')
    await s.klick(merk='berg1');await s.klick(css='.dazu .gross >> nth=1');await s.pruefe('weiteres Team');await s.foto('team_weiteres.jpg');ok(await g.locator(F).count()==1,'mit Leuten geht es weiter')
    await s.klick('Another team');await s.klick('Remove this team');ok(await g.locator('.reiter button').count()==2,'weiteres Team wieder weg')
    # New climber
    await s.klick('Create new',nach='heimat');n=await s.text('.unterschrift h2')
    for _ in range(80):
        if 'Nepal' in await s.text('.zeile:nth-child(1) .wert'):break
        await s.klick(merk='land1')
    ok('Nepal' in await s.text('.zeile:nth-child(1) .wert') and len(await s.text('.zeile:nth-child(2) .wert'))>2 and await s.text('.unterschrift h2')!=n,'Land ändert Wohnort und Name')
    await g.locator('.namen input').first.fill('Ł<b>ucja');await g.wait_for_timeout(500);ok(await g.locator(F).count()==0 and 'symbols' in await s.text('.grund'),'Zeichen im Namen gehen nicht, und das steht da');await g.locator('.namen input').first.fill('Łucja');await g.locator('.namen input').nth(1).fill('Żółć');await g.keyboard.press('Enter');await g.wait_for_timeout(400);ok(await s.text('.unterschrift h2')=='Łucja Żółć','geschriebener Name kommt an, auch mit Sonderzeichen: '+await s.text('.unterschrift h2'))
    await g.locator('.namen input').first.fill('Otto');await s.klick(css=F,nach='aussehen');ok(await s.text('.unterschrift h2')=='Otto Żółć','Name schreiben und gleich auf Weiter, der Klick geht nicht verloren');ok('Asian' in await s.text('.zeile .wert'),'die Heimat schlägt das Aussehen vor: '+await s.text('.zeile .wert'));await s.klick('Back',nach='heimat')
    await s.klick(merk='frau');await s.klick(css=F,nach='aussehen');z=await g.locator('.zeile').count();ok(z==6,'bei Frauen fehlt die Zeile Bart');await s.pruefe('Frau');await s.klick('Back',nach='heimat');await s.klick(merk='mann');await s.klick(css=F,nach='aussehen')
    k=[await g.evaluate('(document.querySelector(".portraet img")||{}).src||""')]
    for z in('gesicht','haar','haarfarbe','bart','brille','kopf'):
        await s.klick(merk=z+'1');await g.wait_for_function('a=>{const i=document.querySelector(".portraet img");return i&&i.src!==a}',arg=k[-1],timeout=60000);k.append(await g.evaluate('document.querySelector(".portraet img").src'))
    ok(len(set(k))==7,'jede Zeile ändert das Bild')
    a=await g.evaluate('kopfzeiten.length');await s.klick(merk='kopf-1');await g.wait_for_timeout(400);ok(await g.evaluate('kopfzeiten.length')==a,'ein schon gezeichneter Kopf wird nicht noch einmal gezeichnet')
    print('     Zeit je Kopf hier ohne Grafikkarte, ms:',await g.evaluate('kopfzeiten'),'davon Zusammensetzen',await g.evaluate('kopfbauzeiten'))
    for _ in range(3):await s.klick('Random look')
    await s.klick(css=F,nach='talent');frei=lambda:s.text('.faehigkeiten .titelzeile span:last-child')
    await s.klick('Random talent');ok(await frei()=='0 points left' and await g.locator('.plus:not([disabled])').count()<=10,'ohne Punkte ist Plus grau')
    await s.klick(css='.punkt .plus:not([disabled]) >> nth=0');ok(await frei()!='0 points left','Minus gibt Punkte frei: '+await frei());await s.klick('Random talent');await s.pruefe('Talent gewürfelt')
    await s.klick(css=F,nach='charakter');K='.wahl >> nth=0 >> button';an=g.locator(K+'[aria-pressed="true"]');n=await an.count();ok(3<=n<=6 and await g.locator(F).count()==1,f'der Charakter ist vorgeschlagen, {n} Eigenschaften')
    while await an.count():await an.first.click();await g.evaluate(RUHE);await g.wait_for_timeout(40)
    ok(await g.locator(F).count()==0 and len(await s.text('.grund'))>5,'ohne Charakter geht es nicht weiter und das steht da: '+await s.text('.grund'))
    await s.klick(merk='FEARLESS');ok(await g.locator('[data-merk="NERVOUS"]').is_disabled(),'ein Gegensatz wird grau')
    while await g.locator(K+'[aria-pressed="false"]:not([disabled])').count():await g.locator(K+'[aria-pressed="false"]:not([disabled])').first.click();await g.evaluate(RUHE);await g.wait_for_timeout(40)
    ok(await an.count()==6,'höchstens sechs');await s.klick('Random character')
    await s.klick(css=F,nach='team');ok(len(await leute())>=2,'der neue Kletterer ist im Team');await s.pruefe('Team danach')
    # Packliste
    while len(await leute())>2:await s.klick(merk='weg1')      # so stehen alle Rucksäcke nebeneinander
    await s.klick(css=F,nach='packliste');gew=lambda:g.locator('.pack .gewicht').all_inner_texts();a=await gew();n=await g.locator('#pack0 .teil').count()
    await g.locator('#pack0 .teil').first.drag_to(g.locator('.pack').last);await g.wait_for_timeout(200);b=await gew();ok(b[0]!=a[0] and b[-1]!=a[-1] and await g.locator('#pack0 .teil').count()==n-1,f'Teil gezogen, Gewicht {a[0]} auf {b[0]}, unten {a[-1]} auf {b[-1]}')
    await g.locator('#pack0 .teil').first.click();await g.locator('.pack').nth(1).locator('h2').click();await g.wait_for_timeout(150);ok(await g.locator('#pack0 .teil').count()==n-2,'Teil auch mit zwei Klicks verschoben')
    await s.klick('Pack again');ok(await gew()==a,'neu packen stellt alles zurück')
    # Einstellungen und Spielstand
    await s.klick(merk='menue',nach='menue');await s.klick(merk='speichern');await g.wait_for_timeout(600);ok(await s.text('.menue .haupt')=='Saved' and os.path.exists(stand(ordner)),'Speichern schreibt den Spielstand');ok(os.path.exists(ordner+'/koepfe.json'),'und die Köpfe daneben')
    team=json.load(open(stand(ordner)))['stand'];ok(team['seite']=='packliste','der Spielstand kennt die Seite')
    await s.klick('Settings',nach='einstellungen');await s.klick(merk='einheiten1');await s.klick(merk='anzeige1');ok((await werte())[1:]==['Feet and Fahrenheit','Window'],'Einheiten und Anzeige');await s.pruefe('Einstellungen');ok(json.load(open(ordner+'/einstellungen.json'))=={'version':1,'sprache':'en','einheiten':'fuss','anzeige':'fenster'},'werden gemerkt');await s.klick(merk='einheiten1')
    await s.klick(css=F,nach='packliste');await s.klick('Back',nach='team');await s.klick('Back',nach='ziel');await s.klick('Back',nach='start')
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick('Back',nach='start');await s.klick('Load',nach='packliste');ok(await gew()==a,'Laden bringt alles zurück, Seite und Gewichte')
    await s.klick(merk='menue',nach='menue');await g.evaluate('document.body.removeAttribute("data-steht")');await g.keyboard.press('Escape');await s.steht('packliste');ok(True,'Escape schließt das Menü')
    open(stand(ordner),'w').write('{kaputt');await s.klick(merk='menue',nach='menue');await s.klick('Load');ok('damaged' in await s.text('.menue p'),'ein kaputter Spielstand wird gemeldet: '+await s.text('.menue p'));await s.pruefe('Meldung im Menü')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def tempo_vorher(neu,ok,ordner):
    s=await neu(1600,900);await s.g.add_init_script(VORAB);await s.g.reload();await s.steht('start');F='.fuss .haupt';Z='.fuss .knoepfe:last-child .gross:first-of-type'
    for runde in range(3):
        for c,n in(('[data-merk=neue_tour]','ziel'),(F,'team'),('[data-merk="profil0"]','profil'),('.profil .fuss button','heimat'),(F,'aussehen'),(F,'talent'),(F,'charakter'),(F,'team'),(F,'packliste'),('.menueknopf','menue'),('.menue .gross:nth-child(4)','einstellungen'),('.fuss button','packliste'),(Z,'team'),(Z,'ziel'),(Z,'start')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()

async def halten(neu,ok,ordner):
    """Ein Pfeil blättert nur, solange man ihn hält, egal wie das Halten endet (RED-C, C8)."""
    s=await neu(1600,900);g=s.g;await s.klick(css='[data-merk=neue_tour]',nach='ziel');c=await g.context.new_cdp_session(g)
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
    F='.fuss .haupt'
    for deutsch in(False,True):
        for w,h in((1920,1080),(1280,720)):
            s=await neu(w,h);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"} {w}'
            async def seite(n,wo='rueckfrage'):
                await s.pruefe(f'{wie} {n}');await s.foto(f'{n}.jpg' if not deutsch and w==1920 else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
            async def los(frei,nach):await losgehen(s,frei=frei,nach=nach,vorher=lambda:s.pruefe(f'{wie} ziel, {"frei speichern" if frei else "endgültig"}'))
            for f in staende(ordner):os.remove(f)
            # Endgültiger Tod, das Spiel speichert von selbst
            await los(False,'expedition');await s.g.wait_for_timeout(300);ok(os.path.exists(stand(ordner)),f'{wie}, nach dem Losgehen steht der Spielstand da');vorher=open(stand(ordner)).read()
            await s.klick(merk='menue',nach='menue');await seite('menue_von_selbst');ok(await s.g.locator('.menue .gross:not(:disabled)').count()==3,'nur Ordner, Einstellungen und Beenden gehen');await s.klick(css='.kreuz',nach='expedition')
            # Der Ordner ist gesperrt, das Spiel sagt es
            weg=ordner+'_weg';os.rename(ordner,weg);open(ordner,'w').write('x')
            await s.klick(merk='jetzt0_1',nach='rueckfrage');await seite('rueckfrage_nicht_gespeichert');os.remove(ordner);os.rename(weg,ordner);await s.klick(merk='antwort0',nach='expedition');ok(open(stand(ordner)).read()!=vorher,'noch einmal versuchen speichert')
            # Neu geladene Oberfläche fängt am Start an, dort wartet noch die gespeicherte Tour
            await zum_start(s);open(stand(ordner),'w').write(vorher);await s.klick(css='[data-merk=laden]',nach='expedition');ok(True,'laden')
            # Freies Speichern, Beenden fragt
            await zum_start(s);await los(True,'expedition');await s.klick(merk='menue',nach='menue');await s.klick(css='.menue .gross >> nth=4',nach='rueckfrage');await seite('rueckfrage_beenden')
            await s.g.evaluate('document.body.removeAttribute("data-steht")');await s.g.keyboard.press('Escape');await s.steht('expedition');await s.klick(merk='menue',nach='menue');await s.klick(merk='speichern');await s.g.wait_for_timeout(300);await s.klick(css='.kreuz',nach='expedition')
            # Jede Tour hat ihren eigenen Spielstand, und Laden zeigt dann die Liste
            await zum_start(s);await los(True,'expedition');await s.klick(merk='menue',nach='menue');await s.klick(merk='speichern');await s.g.wait_for_timeout(300);await s.klick(css='.kreuz',nach='expedition');await s.g.reload();await s.steht('start');await los(False,'expedition');ok(len(staende(ordner))>1,f'{wie}, die neue Tour hat ihren eigenen Spielstand');await s.g.reload();await s.steht('start');await s.klick(css='[data-merk=laden]',nach='staende');await seite('saved_games')
            await s.klick(css='.spielstand:not(.jetzt) .wichtig >> nth=0',nach='expedition');ok(True,'ein anderer Spielstand geht auf')
            ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]))
            await zum_start(s);await s.g.close()

F='.fuss .haupt'
async def art(s,name):
    """Die Art der Tour, in beiden Sprachen über die Stelle in der Reihe: 0 Alpinstil, 1 allein, 2 allein ohne Seil, 3 selbstständig, 4 mit Hochträgern, 5 Belagerung (nur wo es Hochträger gibt)."""
    for _ in range(name):await s.klick(merk='stil1')
async def losgehen(s,gebiet=0,stil=0,leute=0,frei=False,nach='expedition',vorher=None):
    """Vom Start bis dahin, wo die Tour läuft. Gebiet 0 Yosemite, 1 Eiger, 2 Everest."""
    await s.klick(css='[data-merk=neue_tour]',nach='ziel')
    for _ in range(gebiet):await s.klick(merk='gebiet1')
    await art(s,stil)
    if frei:await s.klick(merk='tod1')
    if vorher:await vorher()
    await s.klick(css=F,nach='team')
    n=await s.g.locator('.mitglied').count()
    while n<leute:
        n+=1;await s.klick(css='.dazu .gross >> nth=1');await s.g.wait_for_function('n=>document.querySelectorAll(".mitglied").length>=n',arg=n,timeout=180000)
    await s.klick(css=F,nach='packliste');await s.klick(css=F)
    # Die anderen sagen vor dem Start, wenn ihnen etwas nicht passt. Machen sie gar nicht mit, geht man allein
    await s.g.wait_for_function('n=>[n,"frage"].includes(document.body.getAttribute("data-steht"))',arg=nach,timeout=180000)
    if nach!='frage' and await s.g.evaluate('document.body.getAttribute("data-steht")')=='frage':
        if await s.g.locator('[data-merk^=antwort]').count()>1:await s.klick(merk='antwort0',nach=nach);return
        await s.klick(merk='antwort0',nach='ziel');await art(s,1);await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach=nach)
async def zum_start(s):
    """Zurück auf die erste Seite, egal wie die Tour gerade steht."""
    for _ in range(400):
        n=await s.g.evaluate('document.body.getAttribute("data-steht")')
        if n=='start':return
        if n=='berg':await s.irgendwohin(merk='spiel2')
        elif n=='abenteuer':await s.irgendwohin(css='[data-merk="bericht"], [data-merk="wahl0"], [data-merk="ereignis"]')
        elif n=='expedition' and await s.g.locator('[data-merk="ereignis"]').count() and not await s.g.locator('[data-merk="tag"]').count():await s.irgendwohin(merk='ereignis')      # abgesagt, es geht nur noch hinunter
        elif n in('expedition','rucksaecke'):await s.klick(merk='navplanung',nach='planung');await s.klick(merk='absagen',nach='frage');await s.irgendwohin(merk='antwort0')
        elif n=='planung':await s.irgendwohin(merk='zurueck') if await s.g.locator('[data-merk="absagen"]').count()==0 else await s.klick(merk='absagen',nach='frage')
        elif n=='frage':await s.irgendwohin(merk='antwort0')
        elif n=='bericht':await s.klick(css=F,nach='ziel')
        elif n=='ziel':await s.klick(css='.fuss .gross >> nth=1',nach='start')
        else:raise Exception('kein Weg zurück von '+str(n))
async def wo(s):return await s.g.evaluate('document.body.getAttribute("data-steht")')

async def tempo_tour(neu,ok,ordner):
    s=await neu(1600,900);await s.g.add_init_script(VORAB);await s.g.reload();await s.steht('start');await s.g.evaluate(OHNE_MALEN)      # hier gibt es keine Grafikkarte, gemessen wird alles außer dem Malen von Berg und Köpfen
    M=lambda m:f'[data-merk="{m}"]'
    for runde in range(3):
        for c,n in(('[data-merk=neue_tour]','ziel'),(F,'team'),(F,'packliste')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()
        await s.klick(css=F,nach='expedition');await s.miss(M('navplanung'),'planung');await s.miss(M('zurueck'),'expedition');await s.klick(merk='jetzt0_0',nach='berg')
        for c,n in(('.seil .weiter','packliste'),(F,'berg'),('.heute .weiter','blatt'),('.kreuz','berg'),(M('navplanung'),'planung'),(M('zurueck'),'berg'),(M('navexpedition'),'expedition'),(M('navberg'),'berg')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()
        await zum_start(s);await losgehen(s,2,3,6)
        for c,n in((M('gruppe0'),'morgen'),('.ende .haupt','expedition'),(M('navplanung'),'planung'),(M('absagen'),'frage'),('.kreuz','planung'),(M('zurueck'),'expedition'),(M('All'),'blatt'),('.kreuz','expedition')):
            await s.miss(c,n)
            if runde==0:await s.koepfe()
        await zum_start(s)

async def auf_tour(s,ok,wie,foto):
    """Eine kleine Tour am El Capitan und eine Belagerung am Everest, jede Seite prüfen."""
    async def seite(n):
        await s.pruefe(f'{wie} {n}')
        if foto:await s.malen(True);await s.foto(foto(n));await s.malen(False)
    await s.malen(False);await losgehen(s,frei=True);await seite('expedition_start');await s.klick(css='.vorrat .weiter >> nth=0',nach='blatt');await s.pruefe(f'{wie} vorraete am Ausgangspunkt');await s.klick(css='.kreuz',nach='expedition')
    await s.klick(merk='jetzt0_1',nach='expedition');await s.pruefe(f'{wie} einen Tag gewartet');await s.klick(merk='jetzt0_0',nach='berg');await s.pruefe(f'{wie} berg am Anfang')
    # Weiter, bis sie in der Wand sind, dann alle Seiten ansehen
    not_da=False;bilder=False
    for i in range(150):
        n=await wo(s)
        if n!='berg':break
        if await s.g.locator('.papier.szene .notfall').count() and not not_da:not_da=True;await seite('notfall')
        elif i==3:
            bilder=True;await seite('berg');await s.klick(css='.seil .weiter',nach='packliste');await seite('rucksaecke');await s.klick(css=F,nach='berg')
            await s.klick(css='.heute .weiter',nach='blatt');await seite('ganze_tour');await s.klick(css='.kreuz',nach='berg')
            await s.klick(merk='navexpedition',nach='expedition');await seite('expedition_wand');await s.klick(merk='navberg',nach='berg');await s.klick(merk='navplanung',nach='planung');await seite('planung');await s.klick(merk='zurueck',nach='berg')
        elif i%5==0:await s.pruefe(f'{wie} berg, Szene {i}')
        await s.irgendwohin(css='.antworten .moeglich:not([disabled]) >> nth=0')
    if await wo(s)=='expedition':await s.klick(merk='jetzt0_2',nach='bericht')      # wieder am Ausgangspunkt, heimfahren
    ok(bilder and await wo(s)=='bericht',f'{wie}, die Tour am El Capitan geht bis zum Bericht');await seite('bericht');await s.klick(css='.fuss .gross >> nth=0',nach='blatt');await s.pruefe(f'{wie} Tagebuch');await s.klick(css='.kreuz',nach='bericht');await zum_start(s)
    # Everest
    await losgehen(s,2,5,9,frei=True);await seite('expedition')
    await s.klick(merk='gruppe0',nach='morgen');await seite('morgen');await s.klick(merk='ruhig');await s.pruefe(f'{wie} morgen gewählt');await s.klick(merk='ruhig');await s.klick(css='.zwei > div:first-child .aufgabe >> nth=0');await s.klick(css='.ende .haupt',nach='expedition')
    await s.klick(css='.vorrat .weiter >> nth=0',nach='blatt');await seite('vorraete');await s.klick(css='.kreuz',nach='expedition')
    await s.klick(merk='navplanung',nach='planung');await s.pruefe(f'{wie} planung am Everest');await s.klick(merk='absagen',nach='frage');await seite('frage');await s.klick(css='.kreuz',nach='planung');await s.klick(merk='zurueck',nach='expedition')
    berg=False
    for i in range(60):
        n=await wo(s)
        if n=='berg':
            if not berg:berg=True;await seite('berg_everest');await s.klick(merk='navexpedition',nach='expedition');await seite('expedition_unterwegs');await s.klick(merk='navberg',nach='berg')
            await s.irgendwohin(css='.antworten .moeglich:not([disabled]) >> nth=0')
        elif n=='expedition':
            if i in(3,20,45):await s.pruefe(f'{wie} expedition, Schritt {i}')
            k=await s.g.locator('.jetzt .tinte').count();await s.irgendwohin(css='.jetzt .tinte >> nth=0' if k and i%2==0 else '[data-merk="ereignis"]')
        elif n=='frage':await s.pruefe(f'{wie} frage unterwegs');await s.irgendwohin(merk='antwort0')
        else:break
        if i==40 and await wo(s)=='expedition':await seite('expedition_lager')
    ok(berg,f'{wie}, am Everest geht man selbst los')
    await zum_start(s)

def fotos_tour(deutsch,w,h):
    async def lauf(neu,ok,ordner):
        s=await neu(w,h,0 if not deutsch and w==1920 else .6);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"} {w}'
        await auf_tour(s,ok,wie,lambda n:f'{n}.jpg' if not deutsch and w==1920 else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await s.g.close()
    return lauf
FOTOS_TOUR=[(f'fotos_tour_{"de" if d else "en"}_{w}',fotos_tour(d,w,h)) for d in(False,True) for w,h in((1920,1080),(1280,720))]

ABLAUF=KARRIERE+FIX13+FIX14+[('durchklicken',durchklicken),('halten',halten),('spielstand',spielstand),('tempo_vorher',tempo_vorher),('fotos_vorher',fotos_vorher),('tempo_tour',tempo_tour)]+FOTOS_TOUR+BERG3D+NACHTRAEGE+ABENTEUER+KINDHEIT+SPIELTEST+ALTER+RETTUNG+MALEN+KLEINES+WM_LEUTE+WELT+TOUREN
