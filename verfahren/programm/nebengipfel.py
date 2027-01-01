"""Nebengipfel nach P215: jeder Gipfel im Stück wird ein eigenes Ziel. Gemessen wird die Höhe über der Scharte zum nächsten höheren Gipfel.
Mit Namen auf der Landkarte (OpenStreetMap, höchstens 150 m entfernt) reichen 30 m, ohne Namen müssen es 100 m sein, er heißt dann nach
seiner Höhe (Punkt 3.812). Gerechnet wird auf 10 m (der höchste Punkt je Zelle), die Stelle des Gipfels ist der höchste Punkt des feinen Gitters."""
import os,ctypes,numpy as np
H=os.path.dirname(os.path.abspath(__file__));NAME_M=150.;MIT_NAME=30.;OHNE_NAME=100.;HAUPT_M=250.
def punktname(z):
    return 'Punkt '+('%d.%03d'%(int(round(z))//1000,int(round(z))%1000) if z>=999.5 else '%d'%round(z))
def finden(z,res,gebiet,namen,haupt):
    """z: Höhen (ny,nx), gebiet: wo Ziele liegen dürfen, namen: [(x,y,name,ele)] in Metern des Gitters, haupt: [(x,y,id,name)] der Ziele, die es schon gibt.
    Zurück: Liste aus dict(i,j,x,y,z,name,schartenhoehe,benannt,von) mit von = id des nächstgelegenen Ziels."""
    L=ctypes.CDLL(os.path.join(H,'kern.so'));k=max(1,int(round(10/res)));ny,nx=z.shape;h,w=ny//k,nx//k
    zz=np.ascontiguousarray(z[:h*k,:w*k].reshape(h,k,w,k).max((1,3)),'f4')
    # Am Rand des Rasters geht das Gelaende weiter, vielleicht hoeher. Deshalb gilt der Rand als hoeher als alles: ein Gipfel, dessen Weg zum naechsthoeheren
    # aus dem Raster fuehrt, zaehlt nur mit der Hoehe ueber der Stelle, an der dieser Weg den Rand erreicht (das ist nie zu viel)
    zp=np.full((h+2,w+2),1e5,'f4');zp[1:-1,1:-1]=zz;o=np.argsort(-zp.ravel(),kind='stable').astype(np.int32);prp=np.zeros((h+2)*(w+2),'f4');elp=np.zeros((h+2)*(w+2),np.int32)
    L.prominenz(ctypes.c_int(h+2),ctypes.c_int(w+2),zp.ctypes.data_as(ctypes.c_void_p),o.ctypes.data_as(ctypes.c_void_p),prp.ctypes.data_as(ctypes.c_void_p),elp.ctypes.data_as(ctypes.c_void_p));pr=np.ascontiguousarray(prp.reshape(h+2,w+2)[1:-1,1:-1]).ravel()
    c=np.flatnonzero(pr>=MIT_NAME);c=c[np.argsort(-pr[c])];R=[];stelle={}
    for q in c.tolist():      # genaue Stelle im feinen Gitter
        r,s=divmod(q,w);sub=z[r*k:r*k+k,s*k:s*k+k];a,b=np.unravel_index(int(np.argmax(sub)),sub.shape);stelle[q]=(r*k+int(a),s*k+int(b))
    hz={}      # Zelle eines Hauptgipfels: der hoechste Gipfel mit Schartenhoehe im Umkreis
    for x,y,i_,nm in haupt:
        kand=[q for q in c.tolist() if (stelle[q][1]*res-x)**2+(stelle[q][0]*res-y)**2<=HAUPT_M**2]
        if kand:hz[max(kand,key=lambda q:zz.ravel()[q])]=i_
        else:      # kein eigener Gipfel im Raster (Hoechster des Ausschnitts oder flache Kuppe): die Zelle selbst
            hz[min(h-1,int(y/res)//k)*w+min(w-1,int(x/res)//k)]=i_
    frei=[n_ for n_ in namen if not str(n_[2]).replace('.','').strip().isdigit()];ha=np.array([[x,y] for x,y,_,_ in haupt]) if haupt else np.zeros((0,2))
    zh={i_:float(zz.ravel()[q]) for q,i_ in hz.items()};hh=np.array([zh.get(i_,0.) for _,_,i_,_ in haupt])
    for q in c.tolist():
        if q in hz:continue
        i,j=stelle[q];x,y=j*res,i*res
        if not gebiet[i,j]:continue
        if len(ha) and ((ha[:,0]-x)**2+(ha[:,1]-y)**2).min()<=HAUPT_M**2 and pr[q]<OHNE_NAME:continue      # Zacken am Hauptgipfel
        nm=None
        if frei:
            d=[(nx_-x)**2+(ny_-y)**2 for nx_,ny_,_,_ in frei];m=int(np.argmin(d))
            hk=frei[m][3];nah=pr[q]>=OHNE_NAME and d[m]<=300**2 and (not hk or not str(hk).replace('.','').isdigit() or abs(float(hk)-float(z[i,j]))<=60)      # G9: die Karte von Alaska setzt Gipfel bis 250 m daneben, bei gleicher Höhe ist es derselbe Berg
            if d[m]<=NAME_M**2 or nah:nm=frei.pop(m)
            else:      # flache Kuppen: der Name steht bis 250 m daneben, wenn die Höhe der Landkarte auf 10 m passt
                def passt(n_):
                    try:return abs(float(str(n_[3]).replace(',','.'))-float(z[i,j]))<=10
                    except (TypeError,ValueError):return False
                w=[k for k in np.argsort(d)[:5] if d[k]<=250**2 and passt(frei[k])]
                if w:nm=frei.pop(int(w[0]))
        if nm is None and pr[q]<OHNE_NAME:continue
        von=None
        if len(ha):von=haupt[int(np.argmin((ha[:,0]-x)**2+(ha[:,1]-y)**2))][2]      # gehoert zum naechstgelegenen Ziel
        R.append(dict(i=i,j=j,x=x,y=y,z=float(z[i,j]),name=nm[2] if nm else punktname(float(z[i,j])),schartenhoehe=round(float(pr[q])),benannt=nm is not None,hoehe_karte=nm[3] if nm else None,von=von))
    namen_zahl={}
    for r in R:namen_zahl[r['name']]=namen_zahl.get(r['name'],0)+1
    for r in R:      # derselbe Name zweimal im Stueck: die Hoehe dazu
        if namen_zahl[r['name']]>1:r['name']='%s (%d m)'%(r['name'],round(r['z']))
    import importlib.util;_s=importlib.util.spec_from_file_location('gipfelnamen',os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','gipfelnamen.py'));G=importlib.util.module_from_spec(_s);_s.loader.exec_module(G)
    for i,n in G.neue_namen([(r['name'],r['z'],r['x'],-r['y']) for r in R]).items():R[i]['name']=n      # auch dann noch gleich: die Himmelsrichtung dazu (FIX-13 E)
    return R
