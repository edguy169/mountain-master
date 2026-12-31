"""Packt die Ansicht mit allen Massiven fuer das Artifact nach .artifact/ im Projekt (wird nicht hochgeladen).
Das Artifact liefert nur Seiten, Skripte, JSON und Bilder aus. Binaerdateien (.bin, .mmk, .mmw, .mmf, .mmn) werden deshalb verlustfrei
als PNG verpackt (3 Byte je Bildpunkt, die ersten 4 Byte sind die Laenge) und heissen dann zusaetzlich .png. Die Ansicht liest beides."""
import os,sys,gzip,shutil,json,struct,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));Z=os.path.join(H,'..','.artifact')+'/';shutil.rmtree(Z,ignore_errors=True);L=[]
TEIL=20*1024*1024;TEILE={}      # das Artifact nimmt hoechstens 32 MiB je Datei: grosse Dateien werden in Teile zerlegt, die Zahl der Teile steht in teile.json
def ein_png(b,ziel):
    d=struct.pack('<I',len(b))+b;w=2048 if len(d)>3*1024*1024 else 1024;h=-(-len(d)//(3*w));a=np.zeros(h*w*3,'u1');a[:len(d)]=np.frombuffer(d,'u1');cv2.imwrite(ziel,a.reshape(h,w,3)[...,::-1],[cv2.IMWRITE_PNG_COMPRESSION,6])
def als_png(b,name):
    if len(b)<=TEIL:ein_png(b,Z+name+'.png');L.append({'as':name+'.png','path':Z+name+'.png'});return
    n=-(-len(b)//TEIL);TEILE[name]=n
    for i in range(n):ein_png(b[i*TEIL:(i+1)*TEIL],Z+'%s.%d.png'%(name,i));L.append({'as':'%s.%d.png'%(name,i),'path':Z+'%s.%d.png'%(name,i)})
def rein(quelle,name):
    os.makedirs(os.path.dirname(Z+name),exist_ok=True)
    if name.endswith(('.mmk','.mmw','.mmf','.mmn')):als_png(gzip.decompress(open(quelle,'rb').read()),name)      # .mmf und .mmn seit Schritt 4c
    elif name.endswith('.bin'):als_png(open(quelle,'rb').read(),name)
    else:shutil.copy(quelle,Z+name);L.append({'as':name,'path':Z+name})
for f in ('index.html','app.js','berg.js','texte.js'):rein(os.path.join(H,f),f)
M=os.path.join(H,'..','massive');rein(os.path.join(M,'index.json'),'massive/index.json')
for d,_,fs in os.walk(M):
    for f in sorted(fs):
        if d==M or f.endswith(('.md','.txt')) or f in ('maske.png','gebiet.png') and os.path.exists(os.path.join(d,'maske_ansicht.png')):continue      # die volle Maske braucht nur die Pruefung
        p=os.path.join(d,f);rein(p,'massive/'+os.path.relpath(p,M))
# Grosse Stuecke kommen ohne die feinste Stufe des Gelaendes ins Artifact (10 m statt 5 m), sonst sind es zu viele und zu grosse Dateien. Felder, Wandnetze und Routen bleiben vollstaendig
for o in sorted(os.listdir(Z+'massive')):
    mj=Z+'massive/'+o+'/massiv.json'
    if not os.path.exists(mj):continue
    K=json.load(open(mj));py=K['pyramide'];f=str(py['stufen'][-1]['stufe'])
    if len(py['vorhanden'][f])>200:
        weg='massive/%s/gelaende/%s_'%(o,f);L[:]=[e for e in L if not e['as'].startswith(weg)];py['stufen']=py['stufen'][:-1];del py['vorhanden'][f];K['artifact_ohne_stufe']=int(f);json.dump(K,open(mj,'w'),ensure_ascii=False)
json.dump(TEILE,open(Z+'teile.json','w'));L.append({'as':'teile.json','path':Z+'teile.json'});json.dump(L,open('/tmp/mm_artifact_dateien.json','w'));print(len(L),'Dateien',round(sum(os.path.getsize(e['path']) for e in L)/1e6,1),'MB',sorted(set(e['as'].rsplit('.',1)[-1] for e in L)))
