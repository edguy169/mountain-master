"""Liste 5: die fünf Auffangstellen der Oberfläche auslösen (Chrome, ohne Kern). Aufruf im Projektordner: python3 spiel/red5/g/liste5_js.py"""
import asyncio, functools, http.server, threading, os, json
from playwright.async_api import async_playwright
class Still(http.server.SimpleHTTPRequestHandler):
    def log_message(s, *a): pass
srv = http.server.ThreadingHTTPServer(('127.0.0.1', 0), functools.partial(Still, directory=os.getcwd()))
threading.Thread(target=srv.serve_forever, daemon=True).start()
URL = f'http://127.0.0.1:{srv.server_address[1]}/spiel/oberflaeche/index.html'
OHNE_GRAFIK = "const g=HTMLCanvasElement.prototype.getContext;HTMLCanvasElement.prototype.getContext=function(a,...r){return /webgl/.test(a)?null:g.call(this,a,...r)}"
async def main():
    async with async_playwright() as p:
        b = await p.chromium.launch(args=['--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'])
        async def seite(skript=None):
            s = await b.new_page(); log = []
            s.on('console', lambda m: log.append(f'{m.type}: {m.text[:150]}') if m.type in ('error', 'warning') else None)
            s.on('pageerror', lambda e: log.append(f'pageerror: {str(e)[:150]}'))
            if skript: await s.add_init_script(skript)
            await s.goto(URL); await s.wait_for_timeout(2500)
            await s.evaluate('t=>Bau.setzeTexte(t)', json.load(open('spiel/texte/de.json', encoding='utf-8-sig'))); return s, log
        def aus(name, log, extra=''): print(name + '\t' + (' | '.join(x.split(chr(10))[0] for x in log) or 'keine Meldung') + ('\tsichtbar: ' + extra if extra else ''))
        s, log = await seite(); aus('zum Vergleich: Seite ohne Fehler', log)
        log.clear(); await s.evaluate("Bruecke.ankunft('kein json')"); await s.wait_for_timeout(300); aus('67 bruecke.js kein JSON', log)
        log.clear(); await s.evaluate("Koepfe.hole({schluessel:'x'},()=>{}); Bruecke.ankunft({seite:'gesicht',art:'bild',daten:{schluessel:'x'}})"); await s.wait_for_timeout(2000); aus('69 kopfzeichner.js Kopf ohne Angaben', log)
        log.clear(); await s.evaluate("Bruecke.ankunft({seite:'berg3d',art:'gegend',daten:{ordner:'gibt_es_nicht',ziel:'',route:'',nebenan:false}})"); await s.wait_for_timeout(5000)
        aus('66 berg3d.js Gelände fehlt', log, await s.evaluate("(()=>{const k=Berg3D.stelle('linie',null);return (k.querySelector('.kartelaedt')||k).textContent.slice(0,300)})()"))
        await s.close()
        s, log = await seite(OHNE_GRAFIK); aus('65 und 68 ohne Grafikkarte', log, await s.evaluate("(()=>{const k=window.Berg3D&&Berg3D.stelle('linie',null);return k?k.textContent.slice(0,300):'kein Berg3D'})()"))
        await b.close()
asyncio.run(main())
