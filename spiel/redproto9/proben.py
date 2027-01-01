"""Prüfer 9: lässt Abschnitte der fertigen Proben laufen und schreibt mit, welche Auswahlen dabei wirklich gedrückt wurden.
Aufruf aus spiel/: python3 -u redproto9/proben.py NAME TEIL,TEIL     Ergebnis in $R9/posts/NAME.json"""
import sys,os,json,asyncio,collections,atexit
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.dirname(HIER))
NAME,TEILE=sys.argv[1],sys.argv[2];R9=os.environ.get('R9','/tmp/r9');os.makedirs(R9+'/posts',exist_ok=True);os.makedirs(R9+'/probe',exist_ok=True)
sys.argv=['probe_oberflaeche.py','--nur',TEILE,'--fotos',R9+'/probe']
import probe_oberflaeche as P
z=collections.Counter();alt=P.Kern.an
def an(s,n):
    try:
        q=json.loads(n) if isinstance(n,str) else n;z[f"{q.get('seite')}/{q.get('art')}"]+=1
    except Exception:pass
    json.dump(z,open(f'{R9}/posts/{NAME}.json','w'));return alt(s,n)
P.Kern.an=an
asyncio.run(P.main())
