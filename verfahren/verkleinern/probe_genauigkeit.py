import sys,glob,os,json,numpy as np
from PIL import Image,ImageDraw
sys.path.insert(0,'/home/claude/mountain-master/verfahren');import packung as P,brotli,gzip
M='/home/claude/mountain-master-maps/';bilder=[]
for o,ziel in(('massiv_06_eiger_moench_jungfrau','Eiger'),('massiv_01_everest','Mount Everest'),('massiv_156_ogawayama_yaneiwa',None)):
    K=P.Kacheln(M+o);py=K.kopf['pyramide'];st=len(py['stufen'])-1;res=py['stufen'][st]['res'];O=json.load(open(M+o+'/orte.json'));g=next((x for x in O if x['name']==ziel),O[0])
    X,Y=int(g['x']/res)//512,int(g['y']/res)//512
    def neu(s,X,Y,f,mem={}):
        k=(o,s,X,Y,f)
        if k in mem:return mem[k]
        q,z0,zs,ids=K.roh(s,X,Y);q=np.asarray(q)
        if s==0:mem[k]=q;return q
        e=neu(s-1,X//2,Y//2,f);h0=(X&1)*256;v0=(Y&1)*256;pr=P.hoch(e[v0:v0+257,h0:h0+257]);r=q-pr;x=np.sign(r)*((np.abs(r)+f//2)//f);mem[k]=pr+x*f;return mem[k]
    alt=K(st,X,Y)[0]
    def hell(z):
        a,b=np.gradient(z,res);n=np.sqrt(1+a*a+b*b);return np.uint8(np.clip((( -a*-.5+ -b*-.5+.707)/n)*235,0,255))
    for f in(3,):
        z=neu(st,X,Y,f)*K.kopf['pyramide'].get('zschritt',.1)+K.kopf['pyramide']['z0'];d=z-alt;print(o,'Stufe',st,res,'m  Fehler max',round(float(np.abs(d).max()),2),'Mittel',round(float(np.abs(d).mean()),3))
        a=Image.fromarray(np.hstack([hell(alt),np.full((alt.shape[0],8),255,np.uint8),hell(z)]));bilder.append(a)
w=max(b.width for b in bilder);h=sum(b.height+8 for b in bilder);I=Image.new('L',(w,h),255);y=0
for b in bilder:I.paste(b,(0,y));y+=b.height+8
I.save('/home/claude/werk/klein.png')
