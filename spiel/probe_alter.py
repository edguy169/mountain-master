"""Einen älteren Kletterer über die echten Knöpfe anlegen (Auftrag ALTER): Alter wählen, Verschleiß sehen, neu würfeln, weglassen, fertig, Profil, wieder ändern.
python3 spiel/probe_oberflaeche.py --nur alter --fotos spiel/fotos/alter"""
F='.fuss .haupt'
async def wert(s,z):return await s.text(f'.zeile:has([data-merk="{z}1"]) .wert')
async def kann(s,nr):return await s.text(f'.faehigkeiten .punkt >> nth={nr}')
async def anlegen(neu,ok,ordner):
    for deutsch,breite,hoehe in((False,1600,900),(True,1280,720)):
        import probe_ablauf
        s=await neu(breite,hoehe);g=s.g;await probe_ablauf.sprache(s,deutsch);wie='de' if deutsch else 'en'
        await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(css=F,nach='team');await s.klick('Neu erstellen' if deutsch else 'Create new',nach='heimat')
        for _ in range(90):
            if await wert(s,'alter')=='50':break
            await s.klick(merk='alter1')
        ok(await wert(s,'alter')=='50',f'{wie}: Alter 50');await s.klick(css=F,nach='aussehen');await s.klick(css=F,nach='talent');ok(await g.locator('[data-merk="verschleiss1"]').count()==0,f'{wie}: mit 50 steht noch nichts da')
        await s.klick(css='.fuss button >> nth=1',nach='aussehen');await s.klick(css='.fuss button >> nth=1',nach='heimat')
        for _ in range(90):
            if await wert(s,'alter')=='74':break
            await s.klick(merk='alter1')
        await s.klick(css=F,nach='aussehen');await s.klick(css=F,nach='talent');ok(await g.locator('[data-merk="verschleiss1"]').count()==1 and await g.locator('[data-merk="verschleiss_neu1"]').count()==1,f'{wie}: mit 74 stehen beide Zeilen da');await s.pruefe(f'{wie} Talent mit 74')
        gesehen=set()
        for _ in range(25):gesehen.add(await wert(s,'verschleiss_neu'));await s.klick(merk='verschleiss_neu1')
        ok(len(gesehen)>3,f'{wie}: neu würfeln gibt Verschiedenes: '+' / '.join(sorted(gesehen)))
        nichts='Nichts' if deutsch else 'Nothing'
        for _ in range(200):
            if ',' in await wert(s,'verschleiss_neu') and ('Knie' if deutsch else 'knees') in await wert(s,'verschleiss_neu'):break
            await s.klick(merk='verschleiss_neu1')
        was=await wert(s,'verschleiss_neu');mit=await g.locator('.faehigkeiten').inner_text();await s.pruefe(f'{wie} Talent mit Verschleiß');await s.foto(f'alter_{wie}_mit.jpg')
        await s.klick(merk='verschleiss1');ohne=await g.locator('.faehigkeiten').inner_text();ok(mit!=ohne and await g.locator('[data-merk="verschleiss_neu1"]').count()==0,f'{wie}: ohne stehen andere Werte da');await s.foto(f'alter_{wie}_ohne.jpg')
        await s.klick(merk='verschleiss1')
        for _ in range(300):
            if await wert(s,'verschleiss_neu')==was:break
            await s.klick(merk='verschleiss_neu1')
        ok(await wert(s,'verschleiss_neu')==was,f'{wie}: wieder {was}')
        await s.klick(css=F,nach='charakter');await s.klick(css=F,nach='team');await s.pruefe(f'{wie} Team');n=await g.locator('[data-merk^="profil"]').count();await s.klick(css=f'[data-merk="profil{n-1}"]',nach='profil');t=await g.locator('.profil').inner_text();ok(was in t,f'{wie}: im Profil steht {was}');await s.pruefe(f'{wie} Profil');await s.foto(f'alter_{wie}_profil.jpg')
        await s.klick(css='.profil .fuss button',nach='heimat');await s.klick(css=F,nach='aussehen');await s.klick(css=F,nach='talent');ok(await wert(s,'verschleiss_neu')==was,f'{wie}: beim Ändern noch dasselbe')
ALTER=[('alter_anlegen',anlegen)]
