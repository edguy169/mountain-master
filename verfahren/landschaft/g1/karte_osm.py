"""OpenStreetMap über die normale Schnittstelle, aber mit Geduld: bei 429 (zu viel auf einmal) nennt der Server eine Wartezeit, die wird abgewartet. werkzeug/daten.py ließ solche Kacheln stillschweigend weg."""
import time,re,requests
_get=requests.get
def geduldig(u,**k):
    if 'openstreetmap.org' not in u:return _get(u,**k)
    for i in range(40):
        r=_get(u,**k)
        if r.status_code not in (429,509):time.sleep(1.5);return r
        m=re.search(r'(\d+)\s*sec',r.text);w=min(int(r.headers.get('Retry-After') or (m.group(1) if m else 20+10*i))+3,600);print('OSM wartet',w,'s',flush=True);time.sleep(w)
    return r
