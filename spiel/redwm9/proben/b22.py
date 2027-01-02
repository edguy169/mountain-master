"""Doppelklick: zwei echte Klicks ohne Warten. Was kommt beim Kern an, was steht danach da."""
import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
FAELLE=[('heim','tag',[]),('heim','woche',[]),('heim','bis',[]),('leben_1985','kplanen',['navkarriere_vorhaben','kidee0']),('leben_1985','kkaufen',['navkarriere_vorhaben','kidee0']),('heim','kkuendigen',['kzu_arbeit']),('heim','kberuf_PART_TIME_5',['kzu_arbeit']),('leben_1985','menue',[])]
async def tun(fe):
    for st,merk,weg in FAELLE:
        try:
            await fe.laden(st)
            for m in weg:await fe.klick(m)
            await fe.fragen_zu();z=await fe.sehen();vor=z['text'].replace('\n',' | ')
            fe.post.clear();b=fe.g.locator(f'[data-merk="{merk}"]').first
            if not await b.count():print(st,merk,'kein Knopf',[k['merk'] for k in z['knoepfe']][:20]);continue
            box=await b.bounding_box();x,y=box['x']+box['width']/2,box['y']+box['height']/2
            await fe.g.mouse.click(x,y);await fe.g.wait_for_timeout(120);await fe.g.mouse.click(x,y)
            await fe.g.wait_for_timeout(1500);await fe.ruhe();await fe.ruhe();z=await fe.sehen()
            print('==',st,merk,'gesendet',[(p['seite'],p['art'],p['daten']) for p in fe.post if p['art'] not in('start_fragen',)][:6])
            print('  vor ',vor[60:260]);print('  nach',z['seite'],z['text'].replace('\n',' | ')[60:420],flush=True)
        except Exception as e:print(st,merk,'Fehler',str(e)[:200])
    print('Konsole',fe.fehler[:3])
asyncio.run(mit_browser(tun))
