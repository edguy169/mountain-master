"""Die Seiten des World Mode aus WM-SEITEN Teil D. Der Startweg ist nur für Prüfungen, im Menü bleibt der World Mode gesperrt."""
import os
async def auf(s,was,nach):
    await s.g.evaluate('document.body.removeAttribute("data-steht")');s.kern.an('!karriere '+was);await s.g.wait_for_function('document.body.getAttribute("data-steht")!==null',timeout=900000)
    for _ in range(20):
        if await s.g.evaluate('document.body.getAttribute("data-steht")')!='karriere_frage':break
        await s.klick(merk='schliessen')
    if nach:await s.steht(nach)
async def spaeter(s):
    for _ in range(9):
        if not await s.g.evaluate('!!document.querySelector(".karrierefrage")'):return
        await s.klick(merk='schliessen')
async def zeig(s,seite):
    await s.g.evaluate('document.body.removeAttribute("data-steht")');s.kern.an('!karriere seite '+seite);await s.steht(seite);await spaeter(s)
async def wm_entwurf(neu,ok,ordner):
    """Schnell nur ansehen: MM_SEITEN=karriere_x,karriere_y und MM_LAGE=leben 1973"""
    s=await neu(1600,900);await auf(s,os.environ.get('MM_LAGE','leben 1973'),None)
    for n in os.environ.get('MM_SEITEN','karriere_ausruestung').split(','):
        n,*k=n.split('+');await zeig(s,n)
        for m in k:await s.klick(merk=m);await spaeter(s)
        await s.pruefe(n)
        if await s.g.evaluate('!!document.querySelector(".foto")'):
            try:await s.g.wait_for_function('!!document.querySelector(".foto img")',timeout=90000)
            except Exception:print('     kein Foto')
        await s.foto('_'.join([n]+k)+'.jpg')
    ok(not s.fehler,'keine Fehler '+' | '.join(s.fehler[:5]))
WELT=[('wm_entwurf',wm_entwurf)]
