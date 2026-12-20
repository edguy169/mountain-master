import json,math,numpy as np,cv2,cairocffi as cairo
from scipy.ndimage import distance_transform_edt as edt
D='/home/claude/mountain-master/daten/'
W,H=1332,484;S=2;k=W/352.;LON0=-172.;LAT0=79.
X=lambda lo:(((lo-LON0)%360))*k
def Y(la):  # leicht gestreckt wie auf alten Karten (Miller, gestaucht)
    m=lambda a:1.25*math.log(math.tan(math.pi/4+.4*math.radians(a)))*180/math.pi
    return (m(LAT0)-m(la))*k*.765
def land():
    f=cairo.ImageSurface(cairo.FORMAT_A8,W*S,H*S);c=cairo.Context(f);c.scale(S,S)
    for ft in json.load(open('grenze.json'))['features']:
        g=ft['geometry'];P=[g['coordinates']] if g['type']=='Polygon' else g['coordinates']
        for p in P:
            for r in p:
                v=None
                for lo,la in r:
                    x,y=(lo-LON0)*k,Y(max(-84,min(83,la)))
                    c.line_to(x,y)
                c.close_path()
        c.set_fill_rule(cairo.FILL_RULE_EVEN_ODD);c.fill()
    s=f.get_stride();a=np.frombuffer(bytes(f.get_data()),np.uint8).reshape(H*S,s)[:,:W*S].astype(float)/255;return a
def bild():
    a=land();da=a>.5;z=edt(~da);i=edt(da);im=np.zeros((H*S,W*S,4));ink=np.array([46,55,62]) # BGR
    yy=np.arange(H*S)[:,None]
    # See: waagrechte Striche an der Küste
    see=(~da)&(z<15)&((yy%5)<1.6);al=np.where(see,np.clip(1-z/15,0,1)*.62,0)
    al=np.maximum(al,np.where(da,.10+.10*np.clip(1-i/7,0,1),0))
    rand=np.where(da&(i<=2.2),.85,0);al=np.maximum(al,rand)
    al=cv2.GaussianBlur(al,(3,3),.6)
    im[...,:3]=ink;im[...,3]=al*255;cv2.imwrite('bild/welt.png',im.astype('uint8'))
def gut():
    R=json.load(open(D+'reisezeit.json'))['klima'];return {z:v['gute_monate'] for v in R.values() for z in v['zonen']}
def punkte(monat=3,abst=15):
    B=json.load(open(D+'wetter.json'))['berge'];G=gut();L=[]
    for m in json.load(open(D+'massivliste.json')):
        if not m.get('mitte'):continue
        zs=[B.get(z['id']) for z in m['ziele']];zs=[z if isinstance(z,str) else (z or {}).get('zone') for z in zs];zs=[z for z in zs if z]
        g=monat in G.get(max(set(zs),key=zs.count),[]) if zs else False
        L.append([X(m['mitte'][1]),Y(m['mitte'][0]),1,g,m['gebiet'],len(m['ziele'])])
    r=lambda n:9 if n<8 else 12 if n<25 else 15 if n<80 else 19
    C=[dict(x=p[0],y=p[1],n=p[5],g=p[3]*p[5],name=[p[4]],gr=p[5]) for p in L]
    while True:   # die zwei, die sich am stärksten überdecken, zusammenlegen
        b=(1,None)
        for i in range(len(C)):
            for j in range(i):
                q=math.hypot(C[i]['x']-C[j]['x'],C[i]['y']-C[j]['y'])/(r(C[i]['n'])+r(C[j]['n'])+1)
                if q<b[0]:b=(q,(i,j))
        if not b[1]:break
        i,j=b[1];A,B2=(C[i],C[j]) if C[i]['n']>=C[j]['n'] else (C[j],C[i]);n=A['n']+B2['n']
        A['x']=(A['x']*A['n']+B2['x']*B2['n'])/n;A['y']=(A['y']*A['n']+B2['y']*B2['n'])/n;A['n']=n;A['g']+=B2['g'];A['name']+=B2['name'];C.remove(B2)
    return C
if __name__=='__main__':
    bild();C=punkte();print(len(C),sum(c['n'] for c in C),[(c['name'][0],c['n'],round(c['g']/c['n'],2),round(c['x']),round(c['y'])) for c in C][:90])
    W0=json.load(open(D+'wetter.json'));print(list(W0['berge'].items())[:2]);G=gut();print(G.get('VALAIS_ALPS') or [z for z in G if 'PENNINE' in z or 'VALAIS' in z or 'ALPS' in z])
    for m in json.load(open(D+'massivliste.json')):
        if any('Matterhorn'==z['name'] for z in m['ziele']):print(m['nr'],m['gebiet'],[(z['name'],z['hoehe'],z['routen'],W0['berge'].get(z['id'])) for z in m['ziele']])
