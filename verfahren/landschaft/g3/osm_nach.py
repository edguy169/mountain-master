"""Holt eine fehlende OSM-Kachel nach und haengt sie an osm.json: python3 osm_nach.py NN lo0 la0 lo1 la1"""
import sys,json,time,types,requests as rq,laden
import daten as d
def holen(*a,**k):
    for v in range(20):
        r=rq.get(*a,**k)
        if r.status_code!=429:return r
        time.sleep(20)
    return r
d.requests=types.SimpleNamespace(get=holen,post=rq.post,RequestException=rq.RequestException)
nr=int(sys.argv[1]);lo0,la0,lo1,la1=map(float,sys.argv[2:6]);n=d.osm_alles(la0,lo0,la1,lo1,teile=2);p=laden.arbeit(nr)+'osm.json';o=json.load(open(p))
for k in o:
    da={json.dumps(x,sort_keys=True) for x in o[k]};z=[x for x in json.loads(json.dumps(n[k])) if json.dumps(x,sort_keys=True) not in da];o[k]+=z;print(k,'dazu',len(z))
json.dump(o,open(p,'w'))
