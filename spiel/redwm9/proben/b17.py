import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.neu(None)
    for m in ['karriere','erwachsen','Next','Next','Next']:await fe.klick(m,zu=False)
    z=await fe.sehen();print('AUS',[(k['text'],k['grund']) for k in z['knoepfe'] if k['aus']])
    print('TITEL',await fe.g.evaluate('''[...document.querySelectorAll('button:disabled,.gesperrt')].map(e=>[e.textContent.trim(),e.title||e.parentElement.title||'',e.getAttribute('data-tipp')||'']).filter(x=>x[0])'''))
    b=fe.g.locator('#seite button:has-text("Rock purist")').first;await b.scroll_into_view_if_needed();await b.hover(force=True);await fe.g.wait_for_timeout(700);await fe.foto(R+'/neu/char_hover.jpg')
    await fe.klick('Done',zu=False)
    for i in range(6):
        await fe.ruhe();z=await fe.sehen();print(i,z['seite'],[(k['merk'],k['text'][:20]) for k in z['knoepfe']][:12],flush=True);await fe.foto(f'{R}/neu/nach_{i}.jpg')
        K=[k['merk'] for k in z['knoepfe'] if not k['aus']]
        m=next((x for x in ['Next','weiter','antwort0','kweiter'] if x in K),None)
        if not m:break
        await fe.klick(m,zu=False)
    print('Fehler',fe.fehler[:3])
asyncio.run(mit_browser(tun))
