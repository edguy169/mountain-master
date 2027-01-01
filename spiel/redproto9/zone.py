"""Prüfer 9: „Doch durch die Zone“ und „Zone schließen“. Aufbau wie probe_malen.everest."""
import sys,os,asyncio,subprocess,json,collections,tempfile,functools
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import probe_oberflaeche as P
import probe_malen as M
P_posts=collections.Counter();alt=P.Kern.an
def an(s,n):
    try:q=json.loads(n) if isinstance(n,str) else n;P_posts[f"{q.get('seite')}/{q.get('art')}"]+=1
    except Exception:pass
    json.dump(P_posts,open('/tmp/r9/posts/zone.json','w'));return alt(s,n)
P.Kern.an=an
quelle=open(M.__file__).read()
teil=quelle[quelle.index('async def everest('):quelle.index('MALEN=[')]
alt_zeile="if await g.locator('[data-merk^=seitenweg]').count():"
assert alt_zeile in teil
teil=teil.replace(alt_zeile,"""if await g.locator('[data-merk=mitten_durch]').count() and 'm' not in getan:
            getan.add('m');await s.foto('zone_vorher.jpg');a=await s.text('body');await s.klick(merk='mitten_durch');await s.berg();await s.foto('zone_mitten.jpg');b_=await s.text('body');print('mitten_durch neu',[q for q in b_.split(chr(10)) if q not in a.split(chr(10))][:8]);continue
        if await g.locator('[data-merk=zone_zu]').count() and 'z' not in getan:
            getan.add('z');await s.klick(merk='zone_zu');await s.foto('zone_zu.jpg');print('zone_zu, Zonenkasten noch da:',await g.locator('[data-merk=zone_zu]').count());continue
        """+alt_zeile)
M.getan=set();exec(teil,M.__dict__)
P.ABLAUF=[('zone_everest',M.everest)]
sys.argv=['x','--nur','zone_everest','--fotos','/tmp/r9/probe'];P.NUR=['zone_everest'];P.arg=lambda n:{'--nur':'zone_everest','--fotos':'/tmp/r9/probe'}.get(n)
P.FOTOS='/tmp/r9/probe'
asyncio.run(P.main())
