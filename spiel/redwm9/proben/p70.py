import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def offen(fe,st,pfad,extra=None):
    await fe.laden(st);s0=await fe.speicher();await fe.weg(pfad);return s0
async def merks(fe):return [(k['merk'],k['text'],k['aus']) for k in (await fe.sehen())['knoepfe']]
async def tun(fe):
    for st in [sys.argv[1]]:
        for seite in sys.argv[2].split(','):
            try:s0=await offen(fe,st,WEGE[seite])
            except Exception as e:print(st,seite,'weg fehlt',str(e)[:80]);continue
            alle=await merks(fe)
            kand=[(i,m,t) for i,(m,t,a) in enumerate(alle) if not a and m and not m.startswith(('nav','reiter','ich','menue','tag','woche','bis','fragen','zurueck','alle','halle','mentor'))]
            print(st,seite,[m for _,m,_ in kand][:30])
            for _,m,t in kand:
                if not re.search(r'kuend|kabsagen|tun|trenn|ende|aufhoer|split|part|beend',m+t,re.I) and not re.search(r'Quit|Cancel|Split|Part ways|Stop|Propose|child|Break',t):continue
                await offen(fe,st,WEGE[seite])
                try:await fe.klick(m)
                except Exception as e:print('  ',m,t,'klick ging nicht');continue
                n=await merks(fe);nein=[(a,b) for a,b,c in n if a=='nein' or b in('No','Keep it','Not yet','Back')]
                jetzt=(await fe.sehen())['text']
                if await fe.g.locator('[data-merk=nein]').count():
                    await fe.klick('nein',zu=False);s1=await fe.speicher();print('  ',m,repr(t),'Nachfrage, Nein ->',gleich(s0,s1) or 'Stand gleich')
                else:
                    zus=[(a,b) for a,b,c in n if (a,b,c) not in alle and not c]
                    print('  ',m,repr(t),'ohne Nein-Knopf; neu:',zus[:6],'ueber',await fe.ueber())
asyncio.run(mit_browser(tun))
