"""Die Seiten des World Mode aus Teil B in der echten Oberfläche: Zuhause, Fragen, Planung, Tour planen, Fahrt, Reise, zum Berg und zurück, Führung.
Aufruf: python3 spiel/probe_oberflaeche.py --nur karriere_ --fotos ORDNER (Teile karriere_heim, karriere_tour, karriere_expedition, karriere_fuehrung, karriere_firma), dazu in der Umgebung WM_SPRACHE (en, de), WM_GROESSE (1920x1080) und WM_FOTO=0 ohne das Foto aus der 3D-Ansicht"""
import os
DEUTSCH=os.environ.get('WM_SPRACHE','en')=='de';W,H=map(int,os.environ.get('WM_GROESSE','1920x1080').split('x'));FOTO=os.environ.get('WM_FOTO','1')=='1'

class Welt:
    def __init__(w,s,ok,teil):w.s=s;w.g=s.g;w.ok=ok;w.teil=teil;w.gemacht=set()
    async def seite(w):return await w.g.evaluate("(()=>{const u=document.getElementById('ueber');return u.hidden||!u.firstElementChild?document.body.getAttribute('data-steht'):'karriere_frage'})()")
    async def warte(w):
        from probe_ablauf import RUHE
        await w.g.evaluate(RUHE);await w.g.wait_for_timeout(30);await w.g.evaluate(RUHE);await w.g.wait_for_timeout(40);await w.g.wait_for_function("document.getElementById('seite').firstElementChild!==null",timeout=60000)      # der Kern nennt erst die Seite, dann kommen auf Nachfrage ihre Werte
    async def spaeter(w):
        """Eine Frage, die gerade aufgeht, bleibt liegen, wenn das geht."""
        for _ in range(20):
            if await w.seite()!='karriere_frage':return
            await w.bild('frage');m='schliessen' if await w.g.locator('#ueber [data-merk=schliessen]').count() else 'antwort0';await w.g.locator(f'#ueber [data-merk={m}]').click();await w.warte()
    async def klick(w,merk):
        if not merk.startswith('antwort'):await w.spaeter()
        e=w.g.locator(f'[data-merk="{merk}"]:not([disabled])').last
        if not await e.count():w.ok(False,f'Knopf {merk} fehlt auf {await w.seite()}');raise RuntimeError('Knopf '+merk)
        await e.click(timeout=60000);await w.warte()
    async def da(w,merk):return await w.g.locator(f'[data-merk="{merk}"]:not([disabled])').count()>0
    async def bild(w,name,einmal=True):
        if einmal and name in w.gemacht:return
        if not name.startswith('frage'):await w.spaeter()
        w.gemacht.add(name)
        if FOTO and await w.g.locator('.foto').count():
            try:await w.g.wait_for_function("[...document.querySelectorAll('.foto')].every(f=>f.querySelector('img'))",timeout=90000)
            except Exception:print('     ohne Foto: '+name)
        await w.s.pruefe(f'{w.teil} {name}');await w.s.foto(f'{name}_{"de" if DEUTSCH else "en"}_{W}.jpg')
        w.ok(not w.s.fehler,f'{name} ohne Fehler '+' | '.join(w.s.fehler[:3]));w.s.fehler.clear()
    async def fragen(w,nr=0):
        """Offene Fragen ansehen und beantworten."""
        for _ in range(30):
            if await w.seite()!='karriere_frage':return
            await w.bild('frage')
            n=await w.g.locator('#ueber [data-merk^=antwort]').count();await w.klick(f'antwort{min(nr,n-1)}')
        w.ok(False,'die Fragen hören nicht auf')

async def welt(neu,ok,teil,start):
    from probe_ablauf import sprache
    s=await neu(W,H);await sprache(s,DEUTSCH);await s.g.evaluate('document.body.removeAttribute("data-steht")');s.kern.an('!karriere '+start);await s.g.wait_for_function('document.body.getAttribute("data-steht")',timeout=180000)
    w=Welt(s,ok,teil);await w.warte();return w

async def knoepfe(w):print('     '+str(await w.seite())+': '+' '.join(await w.g.evaluate("[...document.querySelectorAll('#seite main [data-merk]')].map(e=>e.getAttribute('data-merk')+(e.disabled?'!':''))")))

async def heim(neu,ok,ordner):
    """Zuhause: Zeit, Fragen, Traum, Plan, eine neue Route malen, Fahrt ansehen, verschieben und absagen."""
    w=await welt(neu,ok,'heim','heim');await w.fragen();await w.bild('zuhause')
    await w.klick('navkarriere_vorhaben')
    if await w.da('ktraum0'):await w.bild('planung_traum');await w.klick('ktraum0')
    await w.bild('planung');await w.klick('navkarriere_zuhause')
    await w.klick('tag');await w.fragen();await w.klick('woche');await w.fragen()
    for _ in range(4):await w.klick('bis');await w.fragen()
    await w.bild('zuhause_spaeter');await w.klick('navkarriere_vorhaben');await w.bild('planung_spaeter')
    await w.klick('kneu');await w.bild('tour_planen');await w.g.locator('[data-merk=suche]').fill('Matterhorn');await w.g.wait_for_timeout(500);await w.warte();await w.bild('tour_suchen');await w.klick('kberg0')
    await w.bild('tour_auskunft');await w.klick('kin_3d');await w.s.steht('route');await w.bild('tour_routen')
    await w.klick('zurueck')
    for m in('kmit0','kplanen'):
        if await w.da(m):await w.klick(m)
    await knoepfe(w);await w.bild('fahrt')
    for m in('ab1','kabsagen','kabsagen'):
        if await w.da(m):await w.klick(m)
        if m=='kabsagen':await w.bild('fahrt_absagen')
    ok((await w.seite()).startswith('karriere_'),'abgesagt, es steht '+await w.seite());await w.g.close()

AM_BERG={'packliste':['.packen .fuss .haupt'],'expedition':['.papier.jetzt .tinte.haupt','[data-merk="ereignis"]','.papier.jetzt .tinte','[data-merk="navberg"]'],'berg':['.antworten .moeglich:not([disabled])','.nav .navknopf:not(.an)'],'morgen':['.ende .haupt'],'rollen':['.kreuz'],'planung':['[data-merk="zurueck"]'],'linie':['[data-merk="planen"]','[data-merk="zurueck"]'],'route':['[data-merk="zurueck"]'],'profil':['.kreuz'],'blatt':['.kreuz'],'rueckfrage':['[data-merk="antwort0"]'],'frage':['.antworten button']}
async def oben(w):
    """Am Berg gelten die Seiten der einzelnen Tour. Immer der erste Knopf, bis der Bericht da steht oder man wieder unterwegs ist."""
    g=w.g;gepackt=0
    for n in range(1500):
        x=await g.evaluate("(()=>{const u=document.getElementById('ueber');return [u.hidden||!u.firstElementChild?'':u.innerText.slice(0,60),document.body.getAttribute('data-steht')]})()");s=await w.seite();steht=x[1]
        if s=='karriere_frage':await w.bild('frage_am_berg');await w.klick('antwort0');continue
        if s and (s.startswith('karriere_') or s=='bericht'):return s
        if steht in('packliste','expedition','berg'):await w.bild(w.teil+'_'+steht)
        if os.environ.get('WM_SPUR'):print(f'     {n} {steht} '+(await g.evaluate("(document.querySelector('.datum')||{innerText:''}).innerText+' | '+(document.querySelector('#seite .papier')||{innerText:''}).innerText.slice(0,90).replace(/\\s+/g,' ')")),flush=True)
        gepackt+=steht=='packliste';knoepfe=AM_BERG.get(steht,['.ende .haupt','.fuss .haupt','.kreuz'])
        if steht=='expedition' and gepackt>2:knoepfe=knoepfe[1:]      # die Warnung, dass etwas fehlt, steht immer vorn
        for c in knoepfe:
            e=g.locator((('#ueber ' if x[0] else '#seite ')+c)+':not([disabled])')
            if await e.count():
                try:await e.first.click(timeout=90000)
                except Exception as f:w.ok(False,f'{steht}: {c} lässt sich nicht drücken '+str(f)[-700:]);return steht
                break
        else:w.ok(False,f'auf {steht} gibt es nichts zu drücken');return steht
        await w.warte()
    w.ok(False,'am Berg hört es nicht auf');return steht

async def unterwegs(w,name,ziel):
    """Auf der Reiseseite immer weiter, bis eine andere Seite steht."""
    for n in range(400):
        s=await w.seite()
        if s=='karriere_frage':await w.bild('frage_'+name);await w.klick('antwort0');continue
        if s!='karriere_reise':return s
        m=None
        for x in('kwahl0','kda','kpacken','kzum_berg','kankommen','kbis_da','ktag_gehen','kein_tag','knachhause','kheim'):
            if await w.da(x):m=x;break
        if await w.g.locator('.marschweg').count():await w.bild(name+'_marsch')
        else:await w.bild(name+'_reise')
        if m in('kwahl0','kda','kpacken'):await w.bild(name+'_'+m[1:])
        if not m:await knoepfe(w);w.ok(False,'auf der Reise geht nichts weiter');return s
        await w.klick(m)
    w.ok(False,'die Reise hört nicht auf');return s

def fahrt(was,name):
    async def lauf(neu,ok,ordner):
        w=await welt(neu,ok,name,was);await w.bild(name+'_ankunft');await knoepfe(w)
        if was=='fuehrer':await w.klick('kfuehren')
        else:
            s=await unterwegs(w,name+'_hin','packliste');ok(s=='packliste','nach dem Anmarsch wird gepackt, es steht '+str(s))
        s=await oben(w)
        if s=='bericht':await w.bild(name+'_bericht');await w.g.locator('.fuss .haupt').first.click();await w.warte()
        s=await unterwegs(w,name+'_zurueck','karriere_zuhause');await w.fragen();await w.bild(name+'_daheim');ok(await w.seite() in('karriere_zuhause','karriere_ende'),'wieder zuhause, oder die Karriere ist zu Ende, weil er am Berg starb, es steht '+str(await w.seite()));await w.g.close()
    return lauf

async def nachschub(neu,ok,ordner):
    """Was Nachschub auf einem Abenteuer kostet, beim Planen, auf der Seite der Fahrt und beim Packen."""
    w=await welt(neu,ok,'nachschub','heim');await w.fragen();await w.klick('navkarriere_vorhaben')
    if await w.da('ktraum0'):await w.klick('ktraum0')
    await w.klick('kneu');await w.g.locator('[data-merk=suche]').fill('Grönland längs' if DEUTSCH else 'Greenland, end to end');await w.g.wait_for_timeout(500);await w.warte();await knoepfe(w)
    await w.klick('kberg0');await w.bild('nachschub_planen');await w.klick('kplanen');await w.bild('nachschub_fahrt');await w.klick('knachschub');await w.bild('nachschub_fahrt_ohne');await w.g.close()
    for ort in('groenland_laengs','amazonas_fuss'):
        w=await welt(neu,ok,ort,'abenteuer '+ort);s=await unterwegs(w,'nachschub_'+ort,'proviant');ok(s=='proviant','am Start wird gepackt, es steht '+str(s));await w.bild('nachschub_packen_'+ort);await w.g.close()

async def krankenhaus(neu,ok,ordner):
    """Im Krankenhaus und auf dem Heimweg: die Startseite, die Woche und die Leiste mit langem Ortsnamen (WM-NACHFIX)."""
    w=await welt(neu,ok,'abenteuer','abenteuer suedgeorgien');await w.bild('abenteuer_da');ok(await w.g.locator('.zeitgrund').count()==1,'die Leiste sagt, warum die Zeit steht');await w.g.close()
    for was in('krankenhaus','krankenhaus_heim'):
        w=await welt(neu,ok,was,was)
        if was=='krankenhaus':await w.bild('krankenhaus_frage')
        await w.fragen();await w.klick('navkarriere_zuhause');await w.bild(was);ok(not await w.da('kheim'),was+': kein Knopf zum Heimfahren');ok(await w.g.evaluate("(()=>{const m=document.querySelector('[data-merk=menue]').getBoundingClientRect();return m.right<=innerWidth})()"),was+': das Menü ist ganz zu sehen')
        await w.klick('kzu_woche');await w.bild(was+'_woche');await w.g.close()

KARRIERE=[('karriere_krankenhaus',krankenhaus),('karriere_nachschub',nachschub),('karriere_heim',heim),('karriere_tour',fahrt('tour','tour')),('karriere_expedition',fahrt('expedition','expedition')),('karriere_fuehrung',fahrt('fuehrer','fuehrung')),('karriere_firma',fahrt('firma','firma'))]
