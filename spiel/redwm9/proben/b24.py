"""Drücken, während gerechnet wird: erster Knopf, 60 ms später ein zweiter anderer."""
import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
FAELLE=[('heim','bis','tag'),('heim','woche','navkarriere_welt'),('heim','bis','menue'),('heim','woche','kzu_arbeit'),('leben_1985','woche','woche'),('leben_1985','bis','navkarriere_vorhaben')]
async def tun(fe):
    for st,a,b in FAELLE:
        try:
            await fe.laden(st)
            await fe.fragen_zu();ziele={}
            for m in (a,b):
                bx=await fe.g.locator(f'[data-merk="{m}"]').first.bounding_box();ziele[m]=(bx['x']+bx['width']/2,bx['y']+bx['height']/2)
            fe.post.clear()
            await fe.g.mouse.click(*ziele[a]);await fe.g.wait_for_timeout(60);await fe.g.mouse.click(*ziele[b])
            await fe.g.wait_for_timeout(4000);await fe.ruhe();await fe.ruhe();z=await fe.sehen()
            print('==',st,a,'+',b,'gesendet',[(p['art'],p['daten']) for p in fe.post if p['art']!='start_fragen'][:6])
            print('   nach',z['seite'],z['ueber'],z['text'].replace('\n',' | ')[60:260],flush=True)
        except Exception as e:print(st,a,b,'Fehler',str(e)[:200])
    print('Konsole',fe.fehler[:3])
asyncio.run(mit_browser(tun))
