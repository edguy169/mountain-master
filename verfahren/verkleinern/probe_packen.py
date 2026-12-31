import gzip,glob,os,random,struct,sys,time
import numpy as np,brotli,lzma
random.seed(3);M='/home/claude/mountain-master-maps/'
L=[p for p in glob.glob(M+'massiv_*/gelaende/*.mmk')];
S=random.sample(L,160);r={k:0 for k in('jetzt','hoehen_gz','ids_gz','brotli11','ids_code_br','hoehen_br','hoehen_q_br')}
t=0
for p in S:
    roh=open(p,'rb').read();d=gzip.decompress(roh);r['jetzt']+=len(roh);n=struct.unpack('<H',d[4:6])[0];h=d[16:16+2*n*n];i=np.frombuffer(d,'<u4',n*n,16+2*n*n).reshape(n,n)
    r['hoehen_gz']+=len(gzip.compress(h,6));r['ids_gz']+=len(gzip.compress(d[16+2*n*n:],6))
    t0=time.time();r['brotli11']+=len(brotli.compress(d,quality=11,lgwin=22));t+=time.time()-t0
    # Nummern als Umriss: gleich links? gleich oben? sonst neu aus kleiner Liste
    u,inv=np.unique(i,return_inverse=True);inv=inv.reshape(n,n).astype(np.int32);li=np.zeros((n,n),bool);ob=li.copy();li[:,1:]=inv[:,1:]==inv[:,:-1];ob[1:]=inv[1:]==inv[:-1]
    c=np.where(li,0,np.where(ob,1,2)).astype(np.uint8);rest=inv[c==2].astype('<u2').tobytes();c2=c.reshape(-1)
    pad=np.pad(c2,(0,(-len(c2))%4)).reshape(-1,4);pk=(pad*np.array([1,4,16,64],np.uint8)).sum(1).astype(np.uint8).tobytes()
    e=brotli.compress(c.tobytes(),quality=11)+brotli.compress(rest+np.diff(u,prepend=0).astype('<u4').tobytes(),quality=11);r['ids_code_br']+=len(e)
    r['hoehen_br']+=len(brotli.compress(h,quality=11))
print({k:round(v/r['jetzt'],3) for k,v in r.items()},r['jetzt']/1e6,'MB', round(t,1),'s brotli')
