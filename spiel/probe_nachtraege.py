"""Nachträge zu S6: Gegend wählen, Rollen im Team, Frage im Sturm, Abstieg, Pendeln, allein weiter, und zehn Karten aus der ganzen Welt.
Die seltenen Stellen sucht der Kern selbst: Er spielt Touren ohne Fenster, bis der gesuchte Text auf einer Seite steht, und speichert dort."""
import os,sys,shutil,asyncio,time,json
DLL=os.environ.get('MM_DLL',os.path.dirname(os.path.abspath(__file__))+'/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll')
F='.fuss .haupt';GRENZE_GEGEND=5
STELLEN=dict(abstieg=('The way down',2,100),sturm=('pulling at the tents',2,100),pendel=('Swing across',0,2000))
KARTEN=[('massiv_24_grossglockner_zillertal','die größte'),('massiv_54_fuji','ein Vulkan'),('massiv_169_sentinel_range','Antarktis'),('massiv_47_saechsische_schweiz','eine Kletterwand'),('massiv_03_k2','Karakorum'),
    ('massiv_10_fitz_roy_cerro_torre','Patagonien'),('massiv_89_mount_kenya','Afrika'),('massiv_88_cordillera_blanca_huascaran_sur','Anden'),('massiv_60_ben_nevis_und_glencoe','Schottland'),('massiv_14_denali','Alaska')]

async def suche(name):
    """Der Spielstand zu einer Stelle, None wenn sie in 5 Minuten nicht vorkommt. MM_STELLEN merkt sich gefundene in einem Ordner."""
    if name=='allein':      # kommt in tausend Touren einmal vor. Deshalb wird im Spielstand aus dem Sturm vermerkt, dass gefragt ist
        if not(a:=await suche('sturm')):return None
        z=json.load(open(a));z['stand']['expedition']['allein']=1;z['stand']['werte']['tour']['Frage']='allein';nach=a.replace('sturm','allein');json.dump(z,open(nach,'w'));return nach
    halt,gebiet,ab=STELLEN[name];o=os.environ.get('MM_STELLEN') or '/tmp/mm_stellen';os.makedirs(o,exist_ok=True);nach=f'{o}/{name}.json'
    if not os.path.exists(nach):
        p=await asyncio.create_subprocess_exec('timeout','300','dotnet',DLL,'ganze','--ab',str(ab),'--zahl','3000','--halt',halt,'--nach',nach,*(['--gebiet',str(gebiet)] if gebiet is not None else []),stdout=asyncio.subprocess.DEVNULL);await p.wait()
    return nach if os.path.exists(nach) else None

def fotos_nachtraege(deutsch,w,h,nur_stellen=False):
    async def lauf(neu,ok,ordner):
        from probe_ablauf import sprache,losgehen
        s=await neu(w,h);g=s.g;k=f'{"de" if deutsch else "en"}_{w}';wie=k.replace('_',' ');await sprache(s,deutsch)
        async def seite(n):await s.pruefe(f'{wie} {n}');await s.foto(f'{n}.jpg' if k=='en_1920' else f'pruefung/{n}_{k}.jpg')
        async def lade(name):
            """Beendet das Spiel, legt den Spielstand hin und fängt neu an."""
            datei=await suche(name);ok(bool(datei),f'{wie}, Stelle {name} gefunden')
            if not datei:return False
            await s.kern.ende();os.makedirs(ordner,exist_ok=True);shutil.copy(datei,ordner+'/spielstand.json');await s.kern.start(ordner);s.kern.seiten=[g];await g.reload();await s.steht('start');await s.irgendwohin(merk='laden');await g.wait_for_timeout(300);return True
        if not nur_stellen:
            # Gegend wählen
            await s.klick(merk='neue_tour',nach='ziel');await s.klick(merk='gebiet_liste',nach='gegend');await seite('gegend');feld=g.locator('[data-merk="suche"]')
            await g.locator('[data-merk="region_himalaya"]').click();await g.wait_for_timeout(100);await s.pruefe(f'{wie} gegend, ein anderer Teil der Welt')
            await feld.fill('mön');await g.wait_for_timeout(100);await seite('gegend_suche');ok('nch' in await s.text('.gegenden button'),f'{wie}, die Suche findet den Mönch')
            await feld.fill('xyz');await g.wait_for_timeout(100);await s.pruefe(f'{wie} nichts gefunden');ok(await g.locator('.gegenden button').count()==0,f'{wie}, unbekannter Name')
            await feld.fill('fuji');await g.keyboard.press('Enter');await s.steht('ziel');ok('Fuji' in await s.text('.unterschrift h2'),f'{wie}, Suche und Eingabetaste führen zum Fuji');await s.klick(css='.fuss .gross >> nth=1',nach='start')
            # Rollen im Team
            await losgehen(s,0,3,6,vorher=lambda:s.waehle('massiv_01_everest'));await s.klick(merk='navplanung',nach='planung');await seite('planung_rollen');await s.klick(merk='rollen',nach='rollen');await seite('rollen')
            wert=lambda:g.locator('.dialog.rollen .wert').all_inner_texts();a=await wert();await s.klick(css='.dialog.rollen .pfeil:not([disabled]) >> nth=1');b=await wert();ok(a!=b,f'{wie}, ein Pfeil gibt die Rolle weiter');await s.klick(merk='vorschlagen');ok(await wert()==a,f'{wie}, der Vorschlag nimmt wieder die Besten')
            await s.klick(merk='fertig',nach='planung')
        # Seltene Stellen
        if await lade('abstieg'):
            await seite('abstieg');n=0
            while await g.locator('[data-merk="ereignis"]').count() and await g.evaluate('document.body.getAttribute("data-steht")')=='expedition' and n<30:await s.irgendwohin(merk='ereignis');n+=1
            ok(await g.evaluate('document.body.getAttribute("data-steht")')=='bericht',f'{wie}, nach dem Abbrechen führen {n} Klicks bis hinunter zum Bericht');await s.pruefe(f'{wie} Bericht nach dem Abstieg')
        if await lade('sturm'):await seite('sturm');await s.irgendwohin(merk='antwort0');await s.pruefe(f'{wie} nach dem Sturm')
        if await lade('allein'):await seite('allein');await s.irgendwohin(merk='antwort0');await s.pruefe(f'{wie} allein weiter')
        if await lade('pendel'):
            await seite('pendeln');n=t='Hinüberpendeln' if deutsch else 'Swing across';ok(await g.locator('button',has_text=t).count()==1,f'{wie}, ein Knopf zum Hinüberpendeln');zeit=await s.text(f'button:has-text("{t}") .zeit');oben=await s.text('.bisziel');ok(any(x in zeit for x in(('Minuten','eine Stunde') if deutsch else('minutes','an hour'))) and ('bis oben' if deutsch else 'to the top') in oben and not any(('bis oben' if deutsch else 'to the top') in x for x in await g.locator('.antworten .zeit').all_inner_texts()),f'{wie}, am Knopf "{zeit}", einmal darüber "{oben}"');await s.irgendwohin(css=f'button:has-text("{t}")');await seite('gependelt')
        ok(not s.fehler,f'{wie}, keine Fehler '+' | '.join(s.fehler[:3]));await g.close()
    return lauf

async def zehn_karten(neu,ok,ordner):
    """Zehn Karten aus verschiedenen Gegenden: vor der Tour wählen, in 3D ansehen, losgehen, die ersten Szenen am Berg. Mit karten_fotos im Aufruf gibt es von jeder ein Bild."""
    from probe_touren import VORAB
    # Ohne Grafikkarte dauert allein das Malen Sekunden. Gemessen wird deshalb ohne Malen, danach wird für das Foto gemalt
    WARTEN='(async()=>{while(!window.Berg3D||!window.__zeichner)await new Promise(f=>setTimeout(f,50));const R=Berg3D.ansicht.R;R.__malt=R.render;R.render=()=>{}})()'
    for karte,was in KARTEN:
        s=await neu(1920,1080);g=s.g;kurz=karte.split('_',2)[2]
        try:
            await g.add_init_script(VORAB);await g.reload();await s.steht('start');await g.evaluate(WARTEN)
            await s.klick(merk='neue_tour',nach='ziel');await s.waehle(karte);titel=await s.text('.unterschrift h2');await s.pruefe(f'{kurz}, Ort und Zeit')
            a=time.time();await s.klick(merk='in_3d',nach='route');await g.wait_for_function('document.body.getAttribute("data-berg")!==null&&!!window.Berg3D',timeout=120000);t=time.time()-a;await s.pruefe(f'{kurz} in 3D')
            routen=await g.locator('.route').count();await s.klick(merk='zurueck',nach='ziel');await s.klick(css=F,nach='team');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach='expedition');n=0
            await s.klick(merk='jetzt0_0',nach='berg')
            while n<8 and await g.evaluate('document.body.getAttribute("data-steht")')=='berg':await s.irgendwohin(css='.antworten .moeglich:not([disabled]) >> nth=0');n+=1
            print(f'     {karte} ({was}): {titel}, {routen} Routen, in 3D nach {t:.1f} s',flush=True);ok(routen>0 and n>0 and not s.fehler,f'{kurz}, man sieht die Karte und geht los, {n} Szenen '+' | '.join(s.fehler[:2]));ok(t<GRENZE_GEGEND,f'{kurz}, die Karte ist nach {t:.1f} s da')
            if 'karten_fotos' in ' '.join(sys.argv):
                await s.kern.ende();shutil.rmtree(ordner,ignore_errors=True);await s.kern.start(ordner);await g.close();s=await neu(1920,1080,0);g=s.g;await s.klick(merk='neue_tour',nach='ziel');await s.waehle(karte);await s.klick(merk='in_3d',nach='route');await s.foto(f'karte_{kurz}.jpg')
        except Exception as e:
            ok(False,f'{karte}: {type(e).__name__} {str(e)[:300]}');await g.screenshot(path=f'/tmp/abbruch_{kurz}.jpg',type='jpeg')
        await s.kern.ende();shutil.rmtree(ordner,ignore_errors=True);await s.kern.start(ordner);await g.close()

NACHTRAEGE=[(f'fotos_nachtraege_{"de" if d else "en"}_{w}',fotos_nachtraege(d,w,h)) for d in(False,True) for w,h in((1920,1080),(1280,720))]+[(f'fotos_stellen_{"de" if d else "en"}_{w}',fotos_nachtraege(d,w,h,True)) for d,w,h in((False,1920,1080),(True,1280,720))]+[('zehn_karten',zehn_karten)]
