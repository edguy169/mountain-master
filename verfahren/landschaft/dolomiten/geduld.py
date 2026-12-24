"""OpenStreetMap mit Geduld: Der Server sagt bei vielen Anfragen „später“ (429, 509). Bisher fehlten diese Kacheln dann ohne Fehler in der Karte. Hier wird gewartet und jede Antwort aufgehoben."""
import os,time,hashlib,requests as R
class Antwort:
    def __init__(s,status,content):s.status_code=status;s.content=content
class Geduld:
    def __init__(s,ordner):s.o=ordner;os.makedirs(ordner,exist_ok=True)
    def __getattr__(s,n):return getattr(R,n)
    def get(s,u,params=None,**k):
        if 'openstreetmap' not in u:return R.get(u,params=params,**k)
        f=os.path.join(s.o,hashlib.md5(params['bbox'].encode()).hexdigest())
        if os.path.exists(f):return Antwort(200,open(f,'rb').read())
        if os.path.exists(f+'.zuviel'):return Antwort(400,b'')
        for i in range(40):
            try:r=R.get(u,params=params,**k)
            except R.RequestException:time.sleep(10);continue
            if r.status_code==200:open(f,'wb').write(r.content);return Antwort(200,r.content)
            if r.status_code==400:open(f+'.zuviel','w').close();return Antwort(400,b'')      # zu viele Punkte, daten.py viertelt die Kachel
            w=int(r.headers.get('Retry-After') or 0) or min(20*(i+1),120);print('OSM',r.status_code,'warte',w,'s',flush=True);time.sleep(min(w,300))
        raise RuntimeError('OSM antwortet nicht')
