"""Die Seiten des World Mode aus WM-SEITEN Teil D. Der Startweg ist nur für Prüfungen, im Menü bleibt der World Mode gesperrt."""
import os
async def auf(s,was,nach):
    await s.g.evaluate('document.body.removeAttribute("data-steht")');s.kern.an('!karriere '+was);await s.g.wait_for_function('document.body.getAttribute("data-steht")!==null',timeout=900000)
    for _ in range(20):
        if await s.g.evaluate('document.body.getAttribute("data-steht")')!='karriere_frage':break
        await s.klick(merk='schliessen')
    if nach:await s.steht(nach)
async def spaeter(s):
    for _ in range(9):
        if not await s.g.evaluate('!!document.querySelector(".karrierefrage")'):return
        await s.klick(merk='schliessen')
async def zeig(s,seite):
    await s.g.evaluate('document.body.removeAttribute("data-steht")');s.kern.an('!karriere seite '+seite);await s.steht(seite);await spaeter(s)
async def wm_entwurf(neu,ok,ordner):
    """Schnell nur ansehen: MM_SEITEN=karriere_x,karriere_y und MM_LAGE=leben 1973"""
    s=await neu(1600,900);await auf(s,os.environ.get('MM_LAGE','leben 1973'),None)
    for n in os.environ.get('MM_SEITEN','karriere_ausruestung').split(','):
        n,*k=n.split('+');await zeig(s,n)
        for m in k:await s.klick(merk=m);await spaeter(s)
        await s.pruefe(n)
        if await s.g.evaluate('!!document.querySelector(".foto")'):
            try:await s.g.wait_for_function('!!document.querySelector(".foto img")',timeout=90000)
            except Exception:print('     kein Foto')
        await s.foto('_'.join([n]+k)+'.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:5]))
async def wm_welt(neu,ok,ordner):
    """Alle Seiten aus Teil D über die echten Knöpfe, in beiden Sprachen und Größen. Ein Bild je Seite in groß auf Englisch, der Rest in pruefung/."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True)
    for deutsch,w,h in((False,1920,1080),(True,1280,720),(True,1920,1080),(False,1280,720)):
        s=await neu(w,h);await sprache(s,deutsch);g=s.g;wie=f'{"de" if deutsch else "en"}_{w}';H='karriere_'
        async def bild(name):
            if await g.evaluate('!!document.querySelector(".foto")'):
                try:await g.wait_for_function('[...document.querySelectorAll(".foto")].every(f=>f.querySelector("img"))',timeout=90000)
                except Exception:print('     kein Foto auf '+name)
            await g.wait_for_timeout(120);await s.pruefe(f'{wie} {name}');await s.foto(f'wm_{name}.jpg' if not deutsch and w==1920 else f'pruefung/wm_{name}_{wie}.jpg')
        async def k(merk,nach=None):await s.klick(merk=merk,nach=nach and H+nach);await g.wait_for_timeout(60);await spaeter(s)
        async def erster(css):await g.locator(css).first.click();await g.wait_for_timeout(250)
        async def zurueck(nach):await k('zurueck',nach)
        await auf(s,'leben 1973',H+'zuhause');await bild('home')
        await k('kzu_woche','woche');await k('kfeld3_0');await k('kw1');await bild('week');await k('kteilen');await k('kbehalten');await k('keinzeln');await bild('week_one_day');await zurueck('zuhause')
        await k('kzu_kalender','kalender');await bild('calendar');await zurueck('zuhause')
        await k('kzu_post','post');brief='.b-liste .hin';await erster(brief);await bild('mail');await k('knur_angebot');await erster(brief);await bild('mail_offer');await k('knur_antwort');await erster(brief);await bild('mail_answer');await k('knur_einladung');await erster(brief);await k('kantwort1');ok(await g.locator('.b-brief').count()==0,f'{wie}: die Einladung ist beantwortet');await zurueck('zuhause')
        await k('kzu_tagebuch','tagebuch');await bild('diary_book');await zurueck('zuhause')
        await k('kzu_ausruestung','ausruestung');await k('kteil_helm');await bild('gear');await k('kwo_lager');await bild('gear_stored');await k('kwo_dabei');await bild('gear_with_you');await zurueck('zuhause')
        await k('kzu_wohnung','wohnung');await bild('flat');await k('kort0');await bild('moving');await zurueck('zuhause')
        await k('kzu_arbeit','arbeit');await bild('work');await k('kkredit','kredit');await bild('loan');await k('schliessen');await k('kbuecher','buecher');await bild('books')
        await g.locator('.weltblatt .b-moeglich .tinte:not([disabled]) >> nth=1').click();await g.wait_for_timeout(250);await bild('books_deal');await k('schliessen');await bild('work_deal');await zurueck('zuhause')
        await k('kzu_familie','familie');await bild('family');await zurueck('zuhause')
        await k('nav'+H+'welt','welt');await bild('world');await k('knur_freunde');await bild('world_friends');await k('knur_alle');await g.fill('.suche','Eiger');await g.wait_for_timeout(700);await bild('world_search');await erster('.b-gegend .hin');await s.steht(H+'berg');await bild('mountain');await k('kblatt_touren');await bild('mountain_climbs');await k('kblatt_zeitung');await bild('mountain_news');await zurueck('welt')
        await g.fill('.suche','');await g.wait_for_timeout(700);await k('kzur_zeitung','zeitung');await bild('news');await g.locator('.wort').first.click();await g.wait_for_timeout(400);ok(await g.evaluate('document.body.getAttribute("data-steht")') in(H+'berg',H+'person'),f'{wie}: ein Name in der Zeitung führt weiter')
        await k('nav'+H+'person','person');await k('halle','halle');await bild('hall_of_fame');await erster('.b-liste .reihe:nth-child(6) .hin');await bild('hall_of_fame_early');await zurueck('person');await k('mentor','mentor');await bild('mentors');await zurueck('person')
        await k('nav'+H+'vorhaben','vorhaben');await bild('planning');await k('kgenehmigung','genehmigung');await bild('permits');await zurueck('vorhaben');await k('kverein','verein');await bild('clubs');await zurueck('vorhaben')
        await erster('.b-geplant .reihe .klein');await s.steht(H+'fahrt');await k('kleiten','leiten');await bild('lead');await k('kfragen');await bild('lead_ask');await zurueck('fahrt');await zurueck('vorhaben')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close()
async def wm_reise(neu,ok,ordner):
    """Womit man fährt, über die echten Knöpfe vom Berg zum Plan und zurück. Große Bilder auf Englisch, der Rest in pruefung/."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True);H='karriere_'
    for deutsch,w,h in ((False,1920,1080),(True,1280,720),(False,1280,720)):
        s=await neu(w,h);await sprache(s,deutsch);g=s.g;wie=f'{"de" if deutsch else "en"}_{w}'
        async def bild(name):await g.wait_for_timeout(150);await s.pruefe(f'{wie} {name}');await s.foto(f'wm_{name}.jpg' if not deutsch and w==1920 else f'pruefung/wm_{name}_{wie}.jpg')
        async def k(merk,nach=None):await s.klick(merk=merk,nach=nach and H+nach);await g.wait_for_timeout(60);await spaeter(s)
        for lage,berge in (('heim',('Mont Blanc','El Capitan')),('leben 1973',('Mount Everest',))):
            await auf(s,lage,H+'zuhause')
            for berg in berge:
                name=berg.split()[-1].lower();await k('nav'+H+'welt','welt');await g.fill('.suche',berg);await g.wait_for_timeout(700);await g.locator('.b-gegend .hin').first.click();await s.steht(H+'berg');await k('kplanen','tour')
                await k('kanreise','anreise');await bild('travel_'+name);vor=await g.inner_text('.b-ergebnis')
                await g.locator('.b-zurueck .hin:not([disabled]):not(.gilt)').last.click();await g.wait_for_timeout(300)
                if await g.locator('.b-berg .hin:not([disabled]):not(.gilt)').count():await g.locator('.b-berg .hin:not([disabled]):not(.gilt)').first.click();await g.wait_for_timeout(300)
                ok(await g.inner_text('.b-ergebnis')!=vor,f'{wie} {berg}: eine andere Art ändert Preis und Tage');await bild('travel_'+name+'_changed');await k('zurueck','tour');await bild('plan_'+name);await k('zurueck')
        await k('nav'+H+'vorhaben','vorhaben');await g.locator('.b-geplant .reihe .klein').first.click();await s.steht(H+'fahrt');await bild('trip');await k('kanreise','anreise');await bild('travel_planned')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close()
async def wm_mitlauf(neu,ok,ordner):
    """Mit eigenem Team bei einer großen Expedition (P235): fragen, jeden Punkt ändern, abschicken, und die Frage eines anderen Teams. Alles über die echten Knöpfe."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True);H='karriere_'
    for deutsch,w,h in ((False,1920,1080),(True,1280,720)):
        s=await neu(w,h);await sprache(s,deutsch);g=s.g;wie=f'{"de" if deutsch else "en"}_{w}'
        async def bild(name):await g.wait_for_timeout(200);await s.pruefe(f'{wie} {name}');await s.foto(f'wm_{name}.jpg' if not deutsch and w==1920 else f'pruefung/wm_{name}_{wie}.jpg')
        async def antwort(nr):await g.locator('.karrierefrage .antworten button:not([disabled])').nth(nr).click();await g.wait_for_timeout(350)
        await auf(s,'mitlauf frage',H+'zuhause');await s.klick(merk='nav'+H+'vorhaben',nach=H+'vorhaben');await s.klick(merk='kgenehmigung',nach=H+'genehmigung');await g.fill('.suche','Pumori');await g.wait_for_timeout(700);await g.locator('.b-fahrten .hin').last.click();await g.wait_for_timeout(300);await bild('permit_holders')
        await g.locator('[data-merk^="kteam"]:not([disabled])').first.click();await g.wait_for_timeout(500);await bild('own_team_ask');zahl=await g.locator('.karrierefrage .antworten button').count();ok(zahl==6,f'{wie}: sechs Antworten, gefunden {zahl}');await antwort(2);await antwort(2);await antwort(4);await bild('own_team_terms');await antwort(0);ok(await g.locator('.karrierefrage').count()==0,f'{wie}: die Anfrage ist weg')
        await auf(s,'mitlauf_leiter frage',None);await zeig_frage(s);await bild('own_team_asked_by_others')
        await auf(s,'mitlauf plan',H+'zuhause');await s.klick(merk='nav'+H+'vorhaben',nach=H+'vorhaben');await g.locator('.b-geplant .reihe .klein').first.click();await s.steht(H+'fahrt');await bild('own_team_trip')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close()
async def zeig_frage(s):await s.g.evaluate('document.body.removeAttribute("data-steht")');s.kern.an('!karriere seite karriere_zuhause');await s.g.wait_for_timeout(800);await s.klick(merk='fragen') if not await s.g.evaluate('!!document.querySelector(".karrierefrage")') else None;await s.g.wait_for_timeout(500)
async def wm_unterwegs(neu,ok,ordner):
    """Eingeladen, eine Expedition vorbereiten, unterwegs und auf dem Marsch. Je Lage ein frisches Spiel, sonst wird der Speicher knapp."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True);H='karriere_'
    for deutsch,w,h in ((False,1920,1080),(True,1280,720)):
        s=await neu(w,h);await sprache(s,deutsch);g=s.g;wie=f'{"de" if deutsch else "en"}_{w}'
        async def bild(name):await g.wait_for_timeout(150);await s.pruefe(f'{wie} {name}');await s.foto(f'wm_{name}.jpg' if not deutsch and w==1920 else f'pruefung/wm_{name}_{wie}.jpg')
        async def k(merk,nach=None):await s.klick(merk=merk,nach=nach and H+nach);await g.wait_for_timeout(60);await spaeter(s)
        await auf(s,'geplant',H+'zuhause');await g.wait_for_timeout(800);await spaeter(s);await k('nav'+H+'welt');await g.wait_for_timeout(800);await k('nav'+H+'vorhaben','vorhaben')
        for i,name in enumerate(('invited','expedition')):
            await g.wait_for_timeout(500);await spaeter(s);await g.locator('.b-geplant .reihe .klein').nth(i).click();await s.steht(H+'fahrt');await bild('trip_'+name);await k('kanreise','anreise');await bild('travel_'+name);await k('zurueck','fahrt');await k('zurueck','vorhaben')
        await k('kneu','tour');await bild('plan_ideas')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close();s=await neu(w,h);await sprache(s,deutsch);g=s.g
        await auf(s,'unterwegs',H+'reise');await bild('on_the_way')
        await g.close();s=await neu(w,h);await sprache(s,deutsch);g=s.g
        await auf(s,'expedition',H+'reise');await k('kzum_berg');await bild('march')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close()
async def wm_funde3(neu,ok,ordner):
    """Die Seiten aus WM-FUNDE Teil 3: alle Ziele, Plan mit Fragen, Gepäck zum Berg, Tagebuch und Ausrüstung."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True);H='karriere_'
    for deutsch,w,h in ((False,1920,1080),(True,1280,720)):
        s=await neu(w,h);await sprache(s,deutsch);g=s.g;wie=f'{"de" if deutsch else "en"}_{w}'
        async def bild(name):await g.wait_for_timeout(150);await s.pruefe(f'{wie} {name}');await s.foto(f'wm_{name}.jpg' if not deutsch else f'pruefung/wm_{name}_{wie}.jpg')
        async def k(merk,nach=None):await s.klick(merk=merk,nach=nach and H+nach);await g.wait_for_timeout(60);await spaeter(s)
        await auf(s,'leben 1973',H+'zuhause');await bild('f3_home')
        await zeig(s,H+'ausruestung');breit=await g.evaluate('[...document.querySelectorAll(".b-reise .reihen")].map(e=>e.scrollWidth-e.clientWidth)');ok(all(x<=1 for x in breit),f'{wie} der Kasten passt in die Breite {breit}');await bild('f3_gear')
        await zeig(s,H+'tagebuch');await bild('f3_diary')
        await zeig(s,H+'vorhaben');await bild('f3_planning')
        if await g.locator('[data-merk="ktraum_anders"]').count():await k('ktraum_anders')
        await k('kalle');await bild('f3_goals');await g.fill('.suche','K2');await g.wait_for_timeout(700);await bild('f3_goals_search');await g.evaluate('document.activeElement.blur()')
        await auf(s,'heim',H+'zuhause')
        for berg in ('Zugspitze','Ama Dablam'):
            name=berg.split()[-1].lower();await k('nav'+H+'welt','welt');await g.fill('.suche',berg);await g.wait_for_timeout(700);await g.locator('.b-gegend .hin').first.click();await s.steht(H+'berg');await k('kplanen','tour');await bild('f3_plan_'+name)
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close()

async def wm_nachfix6(neu,ok,ordner,sprachen=(False,)):
    """Die Seiten aus WM-NACHFIX, Zeile S6: Genehmigungen, Zusage, Plan am Wochenende, Ankunft mit anderem Team."""
    from probe_ablauf import sprache
    from probe_oberflaeche import FOTOS
    os.makedirs(FOTOS+'/pruefung',exist_ok=True);H='karriere_'
    for deutsch,w,h in [x for x in ((False,1920,1080),(True,1280,720)) if x[0] in sprachen]:
        s=await neu(w,h);await sprache(s,deutsch);g=s.g;wie=f'{"de" if deutsch else "en"}_{w}'
        async def bild(name):await g.wait_for_timeout(150);await s.pruefe(f'{wie} {name}');await s.foto(f'wm_{name}.jpg' if not deutsch else f'pruefung/wm_{name}_{wie}.jpg')
        async def k(merk,nach=None):await s.klick(merk=merk,nach=nach and H+nach);await g.wait_for_timeout(60);await spaeter(s)
        await auf(s,'mitlauf planen',H+'zuhause');await spaeter(s);await zeig(s,H+'genehmigung')
        drueber=await g.evaluate('[...document.querySelectorAll(".b-fahrten .hin")].map(e=>{const a=e.querySelector(".was").getBoundingClientRect(),b=e.querySelector(".wert");return !b||b.getBoundingClientRect().top>=a.bottom-1})');ok(len(drueber)>0 and all(drueber),f'{wie} Name und Stand stehen untereinander {drueber}');await bild('n6_permits')
        await zeig(s,H+'vorhaben');await k('kneu','tour');await k('kwoche0');await bild('n6_weekend')
        await auf(s,'mitlauf',H+'reise');await bild('n6_arrival');await k('kzum_berg');await bild('n6_walk')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:5]));await g.close()

async def wm_nachfix6_de(neu,ok,ordner):
    """Dasselbe auf Deutsch, für sich allein, sonst wird der Speicher knapp."""
    await wm_nachfix6(neu,ok,ordner,(True,))

WELT=[('wm_entwurf',wm_entwurf),('wm_welt',wm_welt),('wm_reise',wm_reise),('wm_unterwegs',wm_unterwegs),('wm_mitlauf',wm_mitlauf),('wm_funde3',wm_funde3),('wm_nachfix6',wm_nachfix6),('wm_nachfix6_de',wm_nachfix6_de)]
