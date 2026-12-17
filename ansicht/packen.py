"""Packt die Ansicht mit allen Massiven fuer das Artifact nach .artifact/ im Projekt (wird nicht hochgeladen).
Das Artifact liefert nur Seiten, Skripte, JSON und Bilder aus. Binaerdateien (.bin, .mmk, .mmw) werden deshalb verlustfrei
als PNG verpackt (3 Byte je Bildpunkt, die ersten 4 Byte sind die Laenge) und heissen dann zusaetzlich .png. Die Ansicht liest beides."""
import os,sys,gzip,shutil,json,struct,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));Z=os.path.join(H,'..','.artifact')+'/';shutil.rmtree(Z,ignore_errors=True);L=[]
def als_png(b,ziel):
    d=struct.pack('<I',len(b))+b;w=2048 if len(d)>3*1024*1024 else 1024;h=-(-len(d)//(3*w));a=np.zeros(h*w*3,'u1');a[:len(d)]=np.frombuffer(d,'u1');cv2.imwrite(ziel,a.reshape(h,w,3)[...,::-1],[cv2.IMWRITE_PNG_COMPRESSION,6])
def rein(quelle,name):
    os.makedirs(os.path.dirname(Z+name),exist_ok=True)
    if name.endswith(('.mmk','.mmw')):als_png(gzip.decompress(open(quelle,'rb').read()),Z+name+'.png');name+='.png'
    elif name.endswith('.bin'):als_png(open(quelle,'rb').read(),Z+name+'.png');name+='.png'
    else:shutil.copy(quelle,Z+name)
    L.append({'as':name,'path':Z+name})
for f in ('index.html','app.js','texte.js'):rein(os.path.join(H,f),f)
M=os.path.join(H,'..','massive');rein(os.path.join(M,'index.json'),'massive/index.json')
for d,_,fs in os.walk(M):
    for f in sorted(fs):
        if d==M or f.endswith(('.md','.txt')):continue
        p=os.path.join(d,f);rein(p,'massive/'+os.path.relpath(p,M))
json.dump(L,open('/tmp/mm_artifact_dateien.json','w'));print(len(L),'Dateien',round(sum(os.path.getsize(e['path']) for e in L)/1e6,1),'MB',sorted(set(e['as'].rsplit('.',1)[-1] for e in L)))
