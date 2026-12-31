"""Was die Probe an der 3D-Ansicht klickt (S6.3). Dieselben Bausteine wie probe_ablauf.py, ohne Grafikkarte dauert ein Bild hier Sekunden."""
F='.fuss .haupt'

async def ziehe(s,punkte,taste='left'):
    """Zieht mit gedrückter Taste über das Bild, punkte sind Anteile von Breite und Höhe."""
    b=await s.g.locator('canvas.gl').bounding_box();P=[(b['x']+b['width']*x,b['y']+b['height']*y) for x,y in punkte]
    await s.g.mouse.move(*P[0]);await s.g.mouse.down(button=taste)
    for p in P[1:]:await s.g.mouse.move(*p,steps=6)
    await s.g.mouse.up(button=taste);await s.g.wait_for_timeout(400);await s.berg()

async def setze(s,punkte):
    """Setzt mit kurzen Klicks Punkt für Punkt eine Linie, punkte sind Anteile von Breite und Höhe."""
    for x,y in punkte:
        b=await s.g.locator('.berg3d .bild').bounding_box();await s.g.mouse.click(b['x']+b['width']*x,b['y']+b['height']*y);await s.g.wait_for_timeout(700);await s.berg()

async def wie_viele(s):return int((await s.text('.werte .kastenkopf .leise >> nth=-1')).split()[0] or 0)

async def berg3d_klicken(neu,ok,ordner):
    """Ansehen, Feld anklicken, drehen, Farben, Wand von vorn, Linie ziehen, Umweg, Zurücknehmen, fertig machen, merken, vorschlagen, planen."""
    s=await neu(1600,900);g=s.g
    await s.klick(merk='neue_tour',nach='ziel');await s.klick(merk='in_3d',nach='route');await s.berg();await s.pruefe('Routen')
    ok(await g.locator('.route').count()>10,'Liste der bekannten Routen')
    b=await g.locator('canvas.gl').bounding_box()
    await g.mouse.click(b['x']+b['width']*.5,b['y']+b['height']*.5);await g.wait_for_timeout(700);z=await g.locator('.feldkarte .paar').all_inner_texts();ok(len(z)>0 and not await g.locator('.feldkarte').is_hidden(),f'Klick auf ein Feld zeigt {len(z)} Zeilen')
    A='(()=>{const k=Berg3D.ansicht.kam.position;return [k.x,k.y,k.z].map(Math.round).join()})()'
    k=await g.evaluate(A);await ziehe(s,[(.5,.5),(.65,.5)]);await g.wait_for_timeout(1500);ok(await g.evaluate(A)!=k,'Ziehen dreht den Berg')
    for n in('Danger','Rockfall','Places to sleep','Difficulty'):await s.klick(n);await s.berg();await s.pruefe('Farbe '+n)
    await s.klick(css='.route >> nth=2');await s.berg();ok('Plan ' in await s.text('.gross.blau'),'eine andere Route gewählt')
    await s.klick(merk='zeichnen',nach='linie');await s.berg();await s.pruefe('Linie leer')
    await s.klick(css='.steuer .knopfreihe button >> nth=0');await s.berg();await setze(s,[(.45,.8),(.47,.66),(.48,.5)]);n=await wie_viele(s);ok(n>8,f'mit drei Klicks gemalt, {n} Felder');await s.pruefe('Linie gezogen');ok(len((await g.evaluate('(document.querySelector(".ende-hier")||document.querySelector("[data-merk=planen]")).innerText')).strip())>5,'noch nicht oben, und das steht da: '+await g.evaluate('(document.querySelector(".ende-hier")||document.querySelector("[data-merk=planen]")).innerText'))
    k=await g.evaluate(A);await ziehe(s,[(.5,.5),(.45,.5)]);await g.wait_for_timeout(1200);ok(await g.evaluate(A)!=k and await wie_viele(s)==n,'Ziehen dreht auch beim Malen und zeichnet nicht')
    # Marken stehen als Dreieck auf der Linie, ein Klick zeigt Umwege
    gefunden=False
    for i in range(6):
        p=await g.evaluate('i=>{const t=Berg3D.ansicht.treffer()[i];return t?[t[0],t[1]]:null}',i)
        if not p:break
        await g.mouse.click(b['x']+p[0],b['y']+p[1]);await g.wait_for_timeout(500);await s.berg()
        if await g.locator('.meinung h3').count() and await g.locator('.meinung .moeglich').count():gefunden=True;await s.pruefe('Umwege');await s.klick(css='.meinung .moeglich >> nth=0');await s.berg();break
    ok(gefunden and await g.locator('.meinung h3').count()==0,'Klick auf eine Stelle zeigt Umwege, ein Klick übernimmt einen')
    n=await wie_viele(s);await s.klick(merk='undo');await s.berg();ok(await wie_viele(s)<n,'Zurücknehmen')
    await s.klick(merk='fertig');await s.berg();ok(await g.locator('[data-merk="planen"]').is_enabled(),'der Kletterer macht sie fertig, Planen geht');await s.pruefe('Linie fertig')
    await s.klick('Wall from the front');await s.berg();await g.wait_for_timeout(600);await s.pruefe('Wand von vorn');n=await wie_viele(s)
    await s.klick(merk='loeschen');await s.berg();ok(await g.locator('.werte .paar').count()==0 or 'field' not in await s.text('.werte .kastenkopf .leise >> nth=-1'),'Löschen')
    await setze(s,[(.5,.8),(.5,.55),(.52,.35)]);ok(await wie_viele(s)>5,'in der Wand von vorn gemalt');await s.klick(merk='fertig');await s.berg()
    await s.klick(merk='merken',nach='route');await s.berg();ok(await g.locator('.gemerkt > div').count()==1,'gemerkte Linie steht neben den Routen');await s.pruefe('Routen mit gemerkter Linie')
    await s.klick(merk='vorschlagen',nach='linie');await s.berg();v=await g.locator('#vorschlaege .route').count();ok(1<=v<=3,f'{v} Vorschläge');await s.pruefe('Vorschläge')
    await s.klick(merk='planen',nach='ziel');ok('Your line' in await s.text('.unterschrift h2'),'die eigene Linie ist geplant')
    await s.klick(merk='gebiet1');await s.klick(merk='gebiet1');await s.klick(merk='in_3d',nach='route');await s.berg();ok(await g.locator('.route').count()>=3,'der Everest in 3D mit seinen Routen');await s.pruefe('Routen am Everest')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

async def fotos_berg3d(neu,ok,ordner):
    for deutsch in(False,True):
        for w,h in((1920,1080),(1280,720)):
            haupt=not deutsch and w==1920;s=await neu(w,h,0 if haupt else .5);g=s.g;wie=f'{"de" if deutsch else "en"} {w}'
            from probe_ablauf import sprache,losgehen,wo,zum_start
            await sprache(s,deutsch)
            async def seite(n):
                await s.berg();await s.pruefe(f'{wie} {n}');await s.foto(f'{n}.jpg' if haupt else f'pruefung/{n}_{"de" if deutsch else "en"}_{w}.jpg')
            await s.klick(merk='neue_tour',nach='ziel');await s.klick(merk='in_3d',nach='route');await seite('route')
            await s.klick(merk='zeichnen',nach='linie');await s.berg();await s.klick(css='.steuer .knopfreihe button >> nth=0');await setze(s,[(.45,.8),(.47,.66),(.48,.5)]);await seite('linie')
            await s.klick(css='.steuer .knopfreihe button >> nth=1');await g.wait_for_timeout(600);await seite('linie_wand')
            await s.klick(css='.steuer .knopfreihe button >> nth=0');await s.klick(merk='zurueck',nach='route');await s.klick(merk='vorschlagen',nach='linie');await seite('linie_vorschlaege')
            await s.klick(merk='zurueck',nach='route');await s.klick(merk='zurueck',nach='ziel');await s.klick(merk='gebiet1')
            await s.klick(merk='in_3d',nach='route');await seite('route_eiger')
            await s.klick(css='.steuer .knopfreihe >> nth=1 >> button >> nth=1');await s.klick(merk='zeichnen',nach='linie');await seite('linie_eiger_gefahr')
            await s.klick(merk='zurueck',nach='route');await s.klick(merk='zurueck',nach='ziel');await s.klick(merk='gebiet1');await s.klick(merk='in_3d',nach='route');await seite('route_everest')
            # Am Berg umplanen
            await s.klick(merk='zurueck',nach='ziel');await s.klick(css='.fuss .gross >> nth=1',nach='start');await losgehen(s,frei=True);await s.klick(merk='jetzt0_0',nach='berg')
            for _ in range(4):
                if await wo(s)=='berg':await s.irgendwohin(css='.antworten .moeglich:not([disabled]) >> nth=0')
            if await wo(s)=='berg' and await g.locator('[data-merk="umplanen"]').count():await s.klick(merk='umplanen',nach='linie');await seite('umplanen');await s.klick(merk='zurueck',nach='berg')
            await zum_start(s)
            ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await g.close()

async def fotos_bauliste(neu,ok,ordner):
    """Was die Beispieltour nicht zeigt, wird der Ansicht so geschickt, wie es der Kern schickt (geprüft in BergansichtTests): Nebel, Neuschnee, andere Leute, verirrt, Lager, Seil und Spur."""
    s=await neu(1600,900,0);g=s.g
    await g.evaluate("window.__b=null;Bruecke.auf('berg3d','bild',d=>{window.__b=d})")
    from probe_ablauf import losgehen,wo
    await losgehen(s,frei=True);await s.klick(merk='jetzt0_0',nach='berg')
    for _ in range(30):      # so weit hinauf, dass unter und über ihnen Platz ist
        if await wo(s)!='berg' or await g.evaluate('window.__b&&window.__b.ich.glied>=9'):break
        await s.irgendwohin(css='.antworten .moeglich:not([disabled]) >> nth=0')
    ok(await wo(s)=='berg','noch am Berg');await s.berg()
    async def zeig(name,js):
        await g.evaluate("js=>{const d=JSON.parse(JSON.stringify(window.__b0||(window.__b0=window.__b)));const f=d.ich.felder,i=d.ich.glied;new Function('d','f','i',js)(d,f,i);d.blick.nr='probe|'+Math.random();Bruecke.ankunft({seite:'berg3d',art:'bild',daten:d})}",js)
        await s.berg();await s.foto(f'bauliste_{name}.jpg')
    await zeig('nebel',"d.licht.halb=50;d.licht.weg=300")
    await zeig('leute',"d.leute=[{name:'Dan',feld:f[Math.max(0,i-6)],blass:false},{name:'Pete, 9 am',feld:f[Math.min(f.length-1,i+9)],blass:true}];d.linien=[{art:'seil',felder:f.slice(0,i-3),route:''}];d.blick.felder=f.slice(Math.max(0,i-9),i+12);const F=Berg3D.ansicht.S.F,k=f[i-3];d.schilder.push({name:'Camp 1',art:'lager',feld:k,x:F.x[k],y:F.y[k],z:F.z[k],wichtig:true})")
    await zeig('verirrt',"d.frage=f[i-2]")
    await zeig('gefunden',"d.ich.irr=[[f[i-2],f[Math.min(f.length-1,i+3)],f[Math.min(f.length-1,i+8)],f[i]]]")
    await g.evaluate("(()=>{const A=Berg3D.ansicht,n=A.S.n,b=new Uint8Array(n);for(let k=0;k<n;k++)b[k]=A.S.F.z[k]>1900?230:A.S.F.z[k]>1500?120:0;A.schnee(b)})()")
    await zeig('schnee',"d.blick.felder=f;d.linien=[{art:'spur',felder:f.slice(0,5),route:''}]")
    await zeig('abend',"d.licht.hoch=1.5;d.licht.richtung=285;d.blick.felder=f")
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:3]))

BERG3D=[('berg3d_klicken',berg3d_klicken),('fotos_berg3d',fotos_berg3d),('fotos_bauliste',fotos_bauliste)]
