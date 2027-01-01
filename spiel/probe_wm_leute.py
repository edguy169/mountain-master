"""Die Seiten zu den Leuten im World Mode über die echten Knöpfe (WM-SEITEN Teil C).
Vorher die Spielstände schreiben: dotnet spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll wm-leute-stand ORDNER
Aufruf: WM_STAND=ORDNER python3 spiel/probe_oberflaeche.py --nur wm_leute --fotos spiel/fotos/wm"""
import os,sys,shutil
if any("wm_" in a for a in sys.argv):os.environ["MM_KARRIERE"]="1"
STAND=os.environ.get('WM_STAND','/tmp/wm')
GROESSEN=((False,1920,1080),(False,1280,720),(True,1920,1080),(True,1280,720))

async def jede(neu,ok,ordner,stand,tun):
    """In beiden Sprachen und Größen: Spielstand hinlegen, laden, alles durchklicken. Ein Bild je Seite auf Englisch in groß, der Rest liegt in pruefung/."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True)
    for deutsch,w,h in GROESSEN:
        shutil.rmtree(ordner,ignore_errors=True);os.makedirs(ordner,exist_ok=True)      # sonst läge noch der Stand vom Lauf davor da
        if stand:shutil.copy(f'{STAND}/{stand}.json',ordner+'/spielstand.json')
        s=await neu(w,h);await sprache(s,deutsch);wie=f'{"de" if deutsch else "en"}_{w}'
        g=s.g
        async def bild(name):
            await g.wait_for_timeout(120);await s.pruefe(f'{wie} {name}');gross=not deutsch and w==1920
            await s.foto(f'wm_{name}.jpg' if gross else f'pruefung/wm_{name}_{wie}.jpg')
        await tun(s,s.g,ok,bild,wie);ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await s.g.close()

async def lade(s,nach):
    """Laden. Läuft im Spiel noch der Stand vom Lauf davor, fragt es vorher nach."""
    await s.klick(merk='laden')
    for n in range(300):
        if await s.g.evaluate('document.body.getAttribute("data-steht")')==nach:return
        for wort in('Load','Laden'):
            ja=s.g.locator('#ueber button',has_text=wort)
            if n>3 and await ja.count():
                try:await ja.last.click(timeout=1500)
                except Exception:pass
        await s.g.wait_for_timeout(200)
    await s.g.screenshot(path='/tmp/haengt.png');print('     hängt auf '+str(await s.g.evaluate('document.body.getAttribute("data-steht")')))
    await s.steht(nach)

async def leben(neu,ok,ordner):
    async def tun(s,g,ok,bild,wie):
        await lade(s,'karriere_zuhause');await s.klick(merk='navkarriere_person',nach='karriere_person');await bild('climbers_you')
        ok(await g.locator('.balken .voll').count()>0,f'{wie}: eigenes Können mit Balken')
        await s.klick(merk='zahlen');await bild('climbers_numbers');await s.klick(merk='zahlen')
        await s.klick(merk='reiter_geschichte');await bild('your_history');await s.klick(merk='nur_tagebuch');await bild('diary');await s.klick(merk='nur_leben');await bild('your_life');await s.klick(merk='nur_alles');await s.klick(merk='umdrehen')
        if await g.locator('[data-merk^="lesen"]').count():await g.locator('[data-merk^="lesen"]').first.click();await g.wait_for_timeout(300);await bild('your_climb');await s.klick(merk='zu')
        await s.klick(merk='reiter_reden');await bild('private_life');await s.klick(merk='tu_aufhoeren');ok(await g.locator('[data-merk=ja]').count()==1,f'{wie}: Aufhören fragt nach');await bild('stop_asks');await s.klick(merk='nein')
        # Partner, Freund, jemand Fremdes
        leute=g.locator('.einer');await g.wait_for_timeout(300);n=await leute.count();ok(n>4,f'{wie}: {n} Leute links')
        for i,name in((1,'partner'),(3,'friend')):
            await leute.nth(i).click();await g.wait_for_timeout(400);await bild(f'climbers_{name}');ok(await g.locator('.balken').count()==0,f'{wie}: bei {name} keine Balken');await s.klick(merk='reiter_geschichte');await bild(f'{name}_history');await s.klick(merk='reiter_reden');await bild(f'{name}_talk')
        if await g.locator('[data-merk="tu_plan"]:not([disabled])').count():await s.klick(merk='tu_plan');ok(await g.locator('.antwort').count()==1,f'{wie}: die Antwort steht da');await bild('friend_answer')
        if await g.locator('[data-merk="tu_einladen"]:not([disabled])').count():
            freund=await s.text('.wertext h1');await s.klick(merk='tu_einladen',nach='karriere_tour');await bild('invite_where');ok(freund.split()[0] in await g.locator('#seite main').inner_text(),f'{wie}: für {freund}');await g.locator('[data-merk=suche]').fill('Eiger');await g.wait_for_timeout(900);await s.klick(merk='kberg0');ok(freund in await g.locator('#seite main').inner_text(),f'{wie}: {freund} ist im Team');await bild('invite_planned')
            await s.klick(merk='navkarriere_zuhause');await s.klick(merk='kzu_familie',nach='karriere_familie');await bild('family');await s.klick(merk='navkarriere_person')
        else:ok(False,f'{wie}: einladen geht nicht')
        await g.locator('[data-merk=suche]').fill('hil');await g.wait_for_timeout(900);await bild('find')
        await s.klick(merk='alle',nach='karriere_alle');await bild('all_climbers')
        for f in('aktiv','aufgehoert','tot','hall','bekannt','alle'):await s.klick(merk='nur_'+f);await s.pruefe(f'{wie} nur {f}')
        for f in('name','geboren','land','bekannt_fuer','jetzt','lebenswerk'):await s.klick(merk='nach_'+f);await s.pruefe(f'{wie} nach {f}')
        await s.klick(merk='land_liste');await bild('all_country');await s.klick(merk='eintrag1');await s.klick(merk='land_liste');await s.klick(merk='eintrag0')
        if await g.locator('[data-merk=naechste]').count():await s.klick(merk='naechste');await s.klick(merk='vorige')
        await g.locator('.azeilen .az:not(.oben)').nth(1).click();await s.steht('karriere_person');await bild('climbers_famous');await s.klick(merk='alle',nach='karriere_alle')
        await s.klick(merk='nur_tot');await g.locator('.azeilen .az:not(.oben)').first.click();await s.steht('karriere_person');await bild('climber_dead_profile');await s.klick(merk='reiter_geschichte');await bild('climber_dead_history')
        await s.klick(merk='ich');ok(await s.text('.wertext h1')==await s.text('.nav .ich span:last-child'),f'{wie}: das eigene Bild führt zu einem selbst')
        vorher=await s.text('.datum');await s.klick(merk='tag');ok(await s.text('.datum')!=vorher,f'{wie}: ein Tag weiter');await s.klick(merk='bis');await bild('stopped')
        await s.klick(merk='menue',nach='menue');await s.pruefe(f'{wie} Menü')
    await jede(neu,ok,ordner,'leben',tun)

async def ende(neu,ok,ordner):
    async def tun(s,g,ok,bild,wie):
        await lade(s,'karriere_ende');await bild('career_end');ok(await g.locator('[data-merk=danach]').count()==0,f'{wie}: What happened after steht noch nicht da');ok(await g.locator('[data-merk^=kind]').count()==1,f'{wie}: das Kind kann weiterspielen')
        await g.evaluate('(e=>{if(e)e.scrollTop=9999})(document.getElementById("rueckblick"))');await s.foto('pruefung/wm_career_end_unten_'+wie+'.jpg')
        await s.klick(merk='ich',nach='karriere_person');await bild('climber_dead_you');await s.klick(merk='rueckblick',nach='karriere_ende')
        await s.klick(merk='beenden');await bild('end_asks');await s.klick(merk='nein')
        # Jemand Neues in derselben Welt, und der Alte bleibt zum Nachlesen
        if wie.endswith('1920'):
            await s.klick(merk='neu',nach='heimat');await bild('new_climber')
            for x in('aussehen','talent','charakter','karriere_zuhause'):
                await s.klick(css='.fuss .haupt',nach=x)
                if x!='karriere_zuhause':await s.pruefe(f'{wie} {x}')      # Zuhause hat seine eigene Probe
            await s.klick(merk='ich',nach='karriere_person');await bild('new_in_old_world')
        else:
            await s.klick(merk='beenden');await s.klick(merk='ja');await bild('ended');await s.klick(merk='danach');await bild('what_happened_after');await s.klick(merk='danach');await s.klick(merk='start',nach='start')
    await jede(neu,ok,ordner,'tot',tun)

async def kind(neu,ok,ordner):
    async def tun(s,g,ok,bild,wie):
        if not wie.endswith('1280'):return
        await lade(s,'karriere_ende');await g.evaluate('document.body.removeAttribute("data-steht")');await g.locator('[data-merk^=kind]').first.click();await g.wait_for_timeout(2500);await g.screenshot(path='/tmp/kind.png');await s.steht('karriere_zuhause');await s.klick(merk='ich',nach='karriere_person');await bild('as_your_child')
    await jede(neu,ok,ordner,'tot',tun)

async def anfang(neu,ok,ordner):
    async def tun(s,g,ok,bild,wie):
        await s.klick(merk='karriere',nach='karriere');ok(await g.locator('.anfang').count()==2,f'{wie}: zwei Anfänge');await bild('new_career');await s.klick(merk='tod_ja');ok(await g.locator('[data-merk=tod_ja][aria-pressed=true]').count()==1,f'{wie}: endgültiger Tod gewählt');await s.klick(merk='erwachsen',nach='heimat')
        if not await g.locator('[data-merk=beruf1]').count():await bild('state_squad')
        for _ in range(30):
            if await g.locator('[data-merk=beruf1]').count():break
            await s.klick(merk='land1')
        await s.klick(merk='beruf1');ok(await g.locator('[data-merk=geld1]').count()==0,f'{wie}: Geld sucht man sich nicht aus');await bild('start_as_adult')
        for x in('aussehen','talent','charakter','karriere_zuhause'):
            await s.klick(css='.fuss .haupt',nach=x)
            if x!='karriere_zuhause':await s.pruefe(f'{wie} {x}')
        await s.klick(merk='ich',nach='karriere_person');await bild('first_day');await s.klick(merk='woche')
    await jede(neu,ok,ordner,None,tun)

async def tod(neu,ok,ordner):
    """Ein echter Tod am Berg: packen, losgehen, abstürzen, Bericht, Rückblick, Beenden und What happened after, in einem zweiten Lauf weiter als eigenes Kind."""
    import probe_karriere as pk
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS,exist_ok=True)
    for als_kind in(False,True):
        w=await pk.welt(neu,ok,'tod','tod');g=w.g
        async def bild(name):
            await g.wait_for_timeout(150);await w.s.pruefe('tod '+name);await w.s.foto(f'wm_{name}.jpg')
        s=await pk.unterwegs(w,'tod_hin','packliste');ok(s=='packliste','nach der Reise wird gepackt, es steht '+str(s))
        s=await pk.oben(w);ok(s=='bericht','der Bericht steht da, es steht '+str(s));await bild('death_report')
        await g.locator('.fuss .haupt').first.click();await w.warte()
        for _ in range(20):
            s=await w.seite()
            if s=='karriere_ende':break
            if s=='karriere_frage':await w.klick('antwort0')
            elif await w.da('tag'):await w.klick('tag')
            else:await w.klick('kbis_da')
        ok(s=='karriere_ende','dann kommt der Rückblick, es steht '+str(s));await bild('death_career_end');schluss=await g.locator('#seite main').inner_text();ok('the Eiger' in schluss,'mit Artikel')
        await w.klick('ich');await w.klick('reiter_geschichte');await g.locator('[data-merk^="lesen"]').first.click();await g.wait_for_timeout(300);ok(await g.locator('.tourbuch .lesezeile').count()>3,'der Bericht der letzten Tour ist aufgehoben');await bild('death_climb_to_read');await w.klick('rueckblick')
        if als_kind:
            kind=(await g.locator('[data-merk^=kind]').first.inner_text()).split(',')[0].split()[-1];await g.locator('[data-merk^=kind]').first.click();await w.warte();await w.fragen();ok(kind in await g.locator('.nav .ich').inner_text(),f'man ist {kind}');ok((await w.seite())=='karriere_zuhause','zuhause als eigenes Kind');await bild('death_as_your_child')
        else:
            await w.klick('beenden');await w.klick('ja');await w.klick('danach');ok(await g.locator('.danachzeile, #danach *').count()>0,'What happened after steht da');await bild('death_what_happened_after')
        ok(not w.s.fehler,'keine Fehler '+' | '.join(w.s.fehler[:3]));await g.close()

WM_LEUTE=[('wm_leute_tod',tod),('wm_leute_leben',leben),('wm_leute_ende',ende),('wm_leute_kind',kind),('wm_leute_anfang',anfang)]
