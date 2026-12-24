"""Ein Nachbarstück ist erst fertig geworden, als dieses Stück schon gebaut war: python3 nachbar_anpassen.py NN STUECK
Seine Grenze gilt, Lücken bis 800 m kommen zu diesem Stück, und die Höhen am Rand gehen über 150 m weich in seine gespeicherten Höhen über.
Die berührten Einheiten werden gelöscht und müssen neu gebaut werden."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from scipy import ndimage as ndi
import laden as L,packung as PK
from stueck import inseln
nr=int(sys.argv[1]);sn=sys.argv[2];K=L.konfig(nr);A=L.arbeit(nr);g=json.load(open(A+'gitter.json'));zi=g['ziel'];form=tuple(g['form']);res=float(K['res']);NB=L.nachbar_gebaut(K);k=[x[0] for x in NB].index(sn)+1
nm=L.nachbar_maske(K,zi,form);dom=np.load(A+'dom.npy');E0=np.load(A+'einheit.npy');E=E0.copy();ub=(nm==k)&(dom==1);E[nm>0]=0
q=4;n4=nm[::q,::q]==k;d4=E[::q,::q]>0;dn,de=[ndi.distance_transform_edt(~m)*q*res for m in (n4,d4)];l4=(dn<=800)&(de<=800)&(dn+de<=900)
# nur Lücken, die ringsum zwischen den beiden Stücken liegen, nicht das offene Tal am Ende der gemeinsamen Grenze
zu=ndi.binary_closing(np.pad(n4|d4,60),ndi.generate_binary_structure(2,1),iterations=22)[60:-60,60:-60];l4&=zu
lu=np.kron(l4,np.ones((q,q),bool));m=np.zeros(form,bool);m[:min(form[0],lu.shape[0]),:min(form[1],lu.shape[1])]=lu[:form[0],:form[1]];m&=(nm==0)&(E==0)
ix=ndi.distance_transform_edt(~d4,return_distances=False,return_indices=True);i,j=np.nonzero(m);v=E[::q,::q][ix[0][np.minimum(i//q,d4.shape[0]-1),np.minimum(j//q,d4.shape[1]-1)],ix[1][np.minimum(i//q,d4.shape[0]-1),np.minimum(j//q,d4.shape[1]-1)]];E[i,j]=v
E=inseln(E);E[nm>0]=0
# kleine Löcher zwischen beiden Stücken schließen
lab,n=ndi.label((E==0)&(nm==0));gr=np.bincount(lab.ravel());kl=np.flatnonzero(gr<40000);kl=kl[kl>0];loch=np.isin(lab,kl);nah_=np.zeros(form,bool);n_=np.kron(dn<=900,np.ones((q,q),bool))[:form[0],:form[1]];nah_[:n_.shape[0],:n_.shape[1]]=n_;loch&=nah_
if loch.any():
    l_=np.nonzero(loch);sl=(slice(max(0,l_[0].min()-200),l_[0].max()+200),slice(max(0,l_[1].min()-200),l_[1].max()+200));e_=E[sl];ix=ndi.distance_transform_edt(e_==0,return_distances=False,return_indices=True);lo_=loch[sl];e_[lo_]=e_[ix[0][lo_],ix[1][lo_]]
dn_=np.where(E>0,1,np.where((dom>0)|(nm>0)&(dom>0),2,0)).astype('u1')
print('an den Nachbarn abgegeben km²',round(ub.sum()*res*res/1e6,2),'Lücken übernommen km²',round(((E>0)&(E0==0)).sum()*res*res/1e6,2))
# Höhen
_,O,M=NB[k-1];Kl=PK.Kacheln(O+'/',M);st=M['pyramide']['stufen'][-1]['stufe'];dj=int(round((M['ursprung'][0]-res/2-zi[2])/res));di=int(round((zi[5]-(M['ursprung'][1]+res/2))/res));z=np.load(A+'z.npy');zn=np.full(form,np.nan,'f4')
for X,Y in M['pyramide']['vorhanden'][str(st)]:
    i0,j0=di+Y*512,dj+X*512
    if i0+513<=0 or j0+513<=0 or i0>=form[0] or j0>=form[1]:continue
    zk,fk=Kl(st,X,Y);a0,a1=max(0,i0),min(form[0],i0+513);b0,b1=max(0,j0),min(form[1],j0+513);zn[a0:a1,b0:b1]=zk[a0-i0:a1-i0,b0-j0:b1-j0]
da=np.isfinite(zn);d=np.where(da,zn-z,0);r=ndi.binary_dilation(nm==k,iterations=2)&(E>0)&da;print('Höhen am Rand, eigene gegen Nachbar: Mittel %.2f, Hälfte unter %.2f, 95 %% unter %.2f m'%(float(d[r].mean()),*np.percentile(np.abs(d[r]),[50,95])))
if '--nur' in sys.argv:raise SystemExit
del lab;zi_,sp_=np.nonzero((nm[::q,::q]==k));sl=(slice(max(0,zi_.min()*q-60),zi_.max()*q+64),slice(max(0,sp_.min()*q-60),sp_.max()*q+64))
w=np.zeros(form,'f4');w[sl]=(np.clip(1-ndi.distance_transform_edt(nm[sl]!=k).astype('f4')*res/150.,0,1)*da[sl]).astype('f4');z+=w*d;np.save(A+'z.npy',z);np.save(A+'nachbar.npy',nm);np.save(A+'dom.npy',dn_);np.save(A+'einheit.npy',E)
neu=sorted(set(np.unique(E0[(E0!=E)]).tolist()+np.unique(E[(E0!=E)]).tolist()+np.unique(E[(w>0)&(E>0)]).tolist())-{0});inf=json.load(open(A+'einheiten.json'))
for q_ in inf:
    ii,jj=np.nonzero(E==q_['nr']);q_['zeilen']=[int(ii.min()),int(ii.max())+1];q_['spalten']=[int(jj.min()),int(jj.max())+1];q_['km2']=round(len(ii)*res*res/1e6,1)
json.dump(inf,open(A+'einheiten.json','w'))
for e in neu:
    if os.path.exists(A+'einheit_%02d.pkl'%e):os.remove(A+'einheit_%02d.pkl'%e)
print('neu zu bauen',neu,[x['km2'] for x in inf if x['nr'] in neu])
