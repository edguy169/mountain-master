#!/usr/bin/env python3
"""Kopie nach /tmp/kopie7 mit einer Zählmarke in jeder Auffangstelle (nur zählen, nichts ändern). Aufruf im Wurzelordner."""
import subprocess,shutil,os,re
ziel='/tmp/kopie7'
shutil.rmtree(ziel,ignore_errors=True)
shutil.copytree('.',ziel,symlinks=True,ignore=shutil.ignore_patterns('.git','bin','obj','massive'))
# Echte Kopie einer Karte, weil die Proben sie beschädigen
os.makedirs(ziel+'/massive'); shutil.copy('massive/index.json',ziel+'/massive')
shutil.copytree('massive/massiv_09_yosemite',ziel+'/massive/massiv_09_yosemite')
liste=subprocess.run(['python3','spiel/red5/g/fehlerstellen.py'],capture_output=True,text=True).stdout.splitlines()
je={}
for z in liste:
    nr,ort,_=z.split('\t',2); f,l=ort.rsplit(':',1); je.setdefault(f,[]).append((int(l),int(nr)))
gesetzt=0
for f,stellen in je.items():
    if not f.endswith('.cs') or '/fenster/' in f: continue
    z=open(ziel+'/'+f,encoding='utf-8').read().split('\n')
    for l,nr in sorted(stellen,reverse=True):
        i=l-1; j=z[i].index('catch')
        while '{' not in z[i][j:]: i+=1; j=0
        k=z[i].index('{',j)+1
        z[i]=z[i][:k]+f' System.IO.File.AppendAllText(System.Environment.GetEnvironmentVariable("G_FANG") ?? "/dev/null", "{nr}\\n"); '+z[i][k:]; gesetzt+=1
    open(ziel+'/'+f,'w',encoding='utf-8').write('\n'.join(z))
print('Marken',gesetzt,'von',len(liste))
