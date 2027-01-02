"""Fünf Aufgaben, vom Startbild der Karriere aus, nur über Sichtbares."""
import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
os.makedirs(R+'/auf',exist_ok=True)
async def bild(fe,n):
    await fe.ruhe();z=await fe.sehen();await fe.foto(f'{R}/auf/{n}.jpg');print(n,z['seite'],[(k['merk'],k['text'][:18]) for k in z['knoepfe'] if not k['aus']][8:34],'|',z['text'].replace('\n',' | ')[60:500],flush=True);return z
async def tun(fe):
    await fe.laden('heim',zu=False);await fe.fragen_zu();await bild(fe,'0heim')
    await fe.klick('navkarriere_vorhaben');await bild(fe,'1a');await fe.klick('kneu');await bild(fe,'1planen')
    i=fe.g.locator('#seite input').first
    await i.fill('Eiger');await fe.g.wait_for_timeout(2500);await bild(fe,'2suche')
    await fe.klick('kberg0');z=await bild(fe,'3eiger')
    t=[k for k in z['knoepfe'] if k['text'].startswith('Take along') and not k['aus']]
    await fe.klick(t[0]['merk']);await bild(fe,'4mit')
    await fe.klick('kplanen',zu=False);await bild(fe,'5geplant')
    await fe.fragen_zu();z=await bild(fe,'6danach')
    for n,m in [('6danach',None),('7heim','navkarriere_zuhause'),('8plan','navkarriere_vorhaben'),('9heim','navkarriere_zuhause'),('10kal','kzu_kalender'),('11z','zurueck'),('12arbeit','kzu_arbeit')]:
        if m:await fe.klick(m)
        z=await bild(fe,n)
        t=z['text']
        print('ZAHL',n,re.findall(r'[^\n]{0,30}(?:\d[\d,]* M\b|\bMay\b|\d+ days)[^\n]{0,20}',t)[:24],flush=True)
    await fe.foto(R+'/auf/13.jpg')
asyncio.run(mit_browser(tun))
