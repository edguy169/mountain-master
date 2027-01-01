"""Liste 1 Seiten und Zustände: jede Seite in jedem Spielstand öffnen, fotografieren, auf Überlauf prüfen, Text ablegen.
Aufruf: python3 spiel/redwm9/seiten.py [-g BxH] [-de] [-fuss] STAND [STAND ...]"""
from wm import *
GR=(1600,900);DE=False;FUSS=None;NUR=None
args=sys.argv[1:]
while args and args[0].startswith('-'):
    a=args.pop(0)
    if a=='-g':GR=tuple(map(int,args.pop(0).split('x')))
    elif a=='-de':DE=True
    elif a=='-fuss':FUSS='fuss'
    elif a=='-nur':NUR=args.pop(0).split(',')
wie=f"{'de' if DE else 'en'}{'_fuss' if FUSS else ''}_{GR[0]}"
async def tun(fe):
    for st in args:
        d=f'{R}/seiten/{st}';os.makedirs(d,exist_ok=True);erg={};t=time.time()
        try:await fe.laden(st,w=GR[0],h=GR[1],deutsch=DE,fuss=FUSS)
        except Exception as e:print(st,'laden geht nicht',str(e)[:300]);continue
        erg['_start']=await fe.seite()
        for name,pfad in WEGE.items():
            if NUR and name not in NUR:continue
            try:
                try:await fe.weg(pfad)
                except Exception as e:
                    erg[name]=dict(weg_fehlt=str(e).split('\n')[0][:200]);await fe.laden(st,w=GR[0],h=GR[1],deutsch=DE,fuss=FUSS);continue
                z=await fe.sehen();z['pruef']=await fe.g.evaluate(P.PRUEF);z['fehler']=fe.fehler[:];fe.fehler.clear()
                await fe.foto(f'{d}/{name}_{wie}.jpg',berg=True);erg[name]=z
                if z['ueber']:
                    c=fe.g.locator('#ueber .kreuz, #ueber [data-merk=schliessen]')
                    if await c.count():await c.first.click();await fe.ruhe()
                    await fe.fragen_zu()
                    if await fe.ueber():await fe.laden(st,w=GR[0],h=GR[1],deutsch=DE,fuss=FUSS)
            except Exception as e:
                erg[name]=dict(abbruch=str(e)[:300]);await fe.laden(st,w=GR[0],h=GR[1],deutsch=DE,fuss=FUSS)
        json.dump(erg,open(f'{d}/{wie}.json','w'),ensure_ascii=False,indent=0)
        print(st,wie,round(time.time()-t),'s',erg['_start'],'fehlt:',[n for n,v in erg.items() if n!='_start' and ('weg_fehlt' in v or 'abbruch' in v)],'pruef:',sum(len(v.get('pruef',[])) for v in erg.values() if isinstance(v,dict)),'konsole:',sum(len(v.get('fehler',[])) for v in erg.values() if isinstance(v,dict)),flush=True)
asyncio.run(mit_browser(tun))
