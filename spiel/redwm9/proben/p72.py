import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def texte(fe):return [(k['merk'],k['text']) for k in (await fe.sehen())['knoepfe']]
async def beruf(fe):
    t=(await fe.sehen())['text'];return t.split('\n')[t.split('\n').index('Back')+2:][:4] if 'Back' in t.split('\n') else t[:80]
async def tun(fe):
    # 1: Nachfrage bleibt scharf
    await fe.laden('heim');await fe.weg(WEGE['arbeit']);print('vorher',await beruf(fe))
    await fe.klick('kkuendigen');print('nach 1. Druck',[x for x in await texte(fe) if x[0]=='kkuendigen'])
    await fe.weg(WEGE['welt']);await fe.weg(WEGE['zuhause']);await fe.klick('tag');await fe.fragen_zu();await fe.weg(WEGE['arbeit'])
    print('nach Welt, 1 Tag, zurueck',[x for x in await texte(fe) if x[0]=='kkuendigen'])
    await fe.klick('kkuendigen');print('nach EINEM Druck',await beruf(fe),[x for x in await texte(fe) if x[0]=='kkuendigen']);await fe.foto(R+'/p72_1.jpg')
    for seite,knopf in [('person_reden','tu_frage_trennen'),('familie','ktrennen'),('mentor','kende_254'),('person_reden','tu_frage_heiraten')]:
        await fe.laden('leben_1973');s0=await fe.speicher();await fe.weg(WEGE[seite]);alle=await texte(fe)
        await fe.klick(knopf);n=await texte(fe);print(seite,knopf,'neu',[x for x in n if x not in alle][:4],'ueber',await fe.ueber(),flush=True)
        await fe.foto(f'{R}/p72_{knopf}.jpg')
        if await fe.g.locator('[data-merk=nein]').count():
            await fe.klick('nein',zu=False);s1=await fe.speicher();print('  Nein: Stand',gleich(s0,s1)[:4] or 'gleich')
        else:
            await fe.weg(WEGE['zuhause']);await fe.weg(WEGE[seite]);s1=await fe.speicher();print('  ohne Nein-Knopf, weggegangen: Stand',gleich(s0,s1)[:4] or 'gleich','noch scharf',[x for x in await texte(fe) if x not in alle][:4])
asyncio.run(mit_browser(tun))
