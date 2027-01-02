import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
SEITEN=['zuhause','vorhaben','fahrt','tour','kalender','familie','genehmigung','leiten','reise','person','arbeit','ausruestung','woche','welt','berg','person_reden','mentor','verein']
async def tun(fe):
    for st in sys.argv[1:]:
        erg={};await fe.laden(st);s0=await fe.speicher()
        for n in SEITEN:
            try:await fe.weg(WEGE[n]);z=await fe.sehen();erg[n]=z['text'];await fe.foto(f'{R}/p73_{st}_{n}.jpg')
            except Exception as e:erg[n]='WEG FEHLT';await fe.laden(st)
            if await fe.ueber():
                c=fe.g.locator('#ueber .kreuz')
                if await c.count():await c.first.click();await fe.ruhe()
        json.dump(erg,open(f'{R}/p73_{st}.json','w'),ensure_ascii=False)
        print(st,'gelesen',sum(v!='WEG FEHLT' for v in erg.values()),'fehlt',[k for k,v in erg.items() if v=='WEG FEHLT'],flush=True)
        # Absagen und Nein
        try:
            await fe.laden(st);await fe.weg(WEGE['fahrt']);await fe.klick('kabsagen')
            hat=await fe.g.locator('[data-merk=kbleibt]').count();print('  absagen: Nein-Knopf',hat,[(k['merk'],k['text']) for k in (await fe.sehen())['knoepfe'] if 'absag' in k['merk'] or 'bleibt' in k['merk']])
            if hat:
                await fe.klick('kbleibt');s1=await fe.speicher();print('  Nein: Stand',gleich(s0,s1)[:4] or 'gleich')
        except Exception as e:print('  absagen geht nicht',str(e)[:90])
asyncio.run(mit_browser(tun))
