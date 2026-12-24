"""Fertige Karte ins Kartenprojekt legen: python3 veroeffentlichen.py NN [PROTOKOLL]   (die Nummer der Kartenliste steht als nummer in der Konfig, geführt wird index.json nach dem Ordner)
Laeuft nur durch, wenn pruefen.py und widerspruch.py ja sagen. Kopiert den Ordner, schreibt pruefung.txt und den Eintrag in index.json. Hochladen von Hand."""
import sys,os,json,shutil,subprocess,glob
H=os.path.dirname(os.path.abspath(__file__));V=os.path.join(H,'..','..');M=os.path.join(V,'..','massive');Z=os.environ.get('MM_KARTEN',os.path.join(V,'..','..','himalaya_karten'))
nr=int(sys.argv[1]);K_=json.load(open(os.path.join(V,'konfig','massiv_%02d.json'%nr),encoding='utf8'));num=K_.get('nummer',nr);e=dict(next(x for x in json.load(open(M+'/index.json',encoding='utf8')) if x['ordner']==K_['ordner']))
lg=sys.argv[2] if len(sys.argv)>2 else None      # Protokoll von bau.sh: gilt, wenn es jünger ist als die Karte, dann laufen die Prüfungen nicht noch einmal
if lg and os.path.getmtime(lg)>os.path.getmtime(os.path.join(M,e['ordner'],'massiv.json')):t=open(lg,encoding='utf8').read();i=t.index('1. Felder');aus=[t[i:t.index('Selbsttest')],t]
else:aus=[subprocess.run([sys.executable,os.path.join(V,p),str(nr)],capture_output=True,text=True).stdout for p in ('pruefen.py','widerspruch.py')]
if 'FERTIG: ja' not in aus[0] or 'WIDERSPRUCHSFREI: ja' not in aus[1]:sys.exit('Prüfung sagt nein, nichts kopiert')
q=os.path.join(M,e['ordner']);z=os.path.join(Z,e['ordner']);alt=open(z+'/offen.md',encoding='utf8').read() if os.path.exists(z+'/offen.md') else None
shutil.rmtree(z,ignore_errors=True);shutil.copytree(q,z);open(z+'/pruefung.txt','w',encoding='utf8').write(aus[0])
if alt and not os.path.exists(z+'/offen.md'):open(z+'/offen.md','w',encoding='utf8').write(alt)
k=json.load(open(z+'/massiv.json',encoding='utf8'));k['nr']=num;json.dump(k,open(z+'/massiv.json','w',encoding='utf8'),ensure_ascii=False)
gross=[f for f in glob.glob(z+'/**',recursive=True) if os.path.isfile(f) and os.path.getsize(f)>50e6];assert not gross,gross
I=json.load(open(Z+'/index.json',encoding='utf8'));e['nr']=num;I=[x for x in I if x['ordner']!=e['ordner']]
i=next((i for i,x in enumerate(I) if x['nr']>num or x['art']!='Massiv'),len(I));I.insert(i,e);open(Z+'/index.json','w',encoding='utf8').write(json.dumps(I,ensure_ascii=False,indent=1));print(e)
