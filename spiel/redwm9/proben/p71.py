import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def texte(fe):return [(k['merk'],k['text']) for k in (await fe.sehen())['knoepfe']]
async def tun(fe):
    async def auf(st,seite):
        await fe.laden(st);s0=await fe.speicher();await fe.weg(WEGE[seite]);return s0
    for st,seite,m,weg in [('heim','arbeit','kkuendigen',1),('heim','arbeit','kberuf_PART_TIME_5',1),('leben_1973','fahrt','kabsagen',1),('leben_1973','familie',None,1),('leben_1973','person_reden',None,1),('leben_1973','mentor',None,1)]:
        try:s0=await auf(st,seite)
        except Exception as e:print(st,seite,'weg fehlt',str(e)[:80]);continue
        alle=await texte(fe)
        if m is None:
            print(st,seite,[x for x in alle if not x[0].startswith(('nav','einer','offen','ich','menue','tag','woche','bis','fragen','suche','reiter'))],flush=True);continue
        try:await fe.klick(m)
        except Exception as e:print(st,seite,m,'Knopf fehlt oder grau');continue
        n=await texte(fe);print(st,seite,m,'neu:',[x for x in n if x not in alle][:5],'ueber',await fe.ueber(),flush=True)
        if await fe.ueber():print('  Text',(await fe.sehen())['text'][:300].replace('\n',' | '))
        if await fe.g.locator('[data-merk=nein]').count():await fe.klick('nein',zu=False);print('  Nein gedrueckt')
        s1=await fe.speicher();print('  Stand',gleich(s0,s1)[:4] or 'gleich')
        await fe.weg(WEGE['zuhause']);await fe.weg(WEGE[seite]);z=await texte(fe);print('  nach Weggehen noch Nachfrage:',[x for x in z if x[1] in('Really?','Yes, cancel it')],flush=True)
asyncio.run(mit_browser(tun))
