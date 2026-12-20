"""Seite New climber, die ihre Köpfe selbst zeichnet (Versuch zu Thema 10)"""
import sys,json,re,base64,shutil,gzip
sys.argv=['x'];exec(open('/home/claude/kopf_js/export.py').read().split('L=[')[0])
from gesichter import form,G,NAMEN
from wuerfel import HAUT,TON,KL
Dk=json.loads(gzip.open('kopf.bin.gz').read()[4:4+int.from_bytes(gzip.open('kopf.bin.gz').read()[:4],'little')]);RN=list(Dk['regler']);RI={n:i for i,n in enumerate(RN)}
AUSWAHL=json.load(open('/home/claude/mountain-master/daten/gesichter_auswahl.json'))['gesichter']  # 30 je Herkunft und Geschlecht, ausgesucht nach Verschiedenheit
TY=[('European','europa'),('South Asian','suedasien'),('East Asian','ostasien'),('Central Asian','zentralasien'),('Andean','anden'),('African','afrika'),('Mixed','gemischt')];GE={}
for n,t in TY:
    for fr in(0,1):
        L=[]
        for q in AUSWAHL[f'{t}{fr}']:
            f=mk('female' if fr else 'male',G['typen'][t]['kopf'],alt=0,mager=q['mager'])
            for k,v in form(q['seed'],bool(fr)).items():f[k]=f.get(k,0)+v
            for k,v in ((f'eyes/{l}-eye-height{q}-incr',(.6 if fr else .38)) for l in 'lr' for q in(2,3)):f[k]=v
            L.append([x for k,v in f.items() if abs(v)>.01 and k in RI for x in(RI[k],round(v,2))])
        GE[f'{t}{fr}']=L
daten=dict(regler=RN,gesichter=GE,typen=[dict(name=n,id=t,haut=HAUT[G['typen'][t]['haut']],ton=TON[G['typen'][t]['haut']],kraus=G['typen'][t].get('haar')=='kraus',herkunft=G['typen'][t]['kopf']) for n,t in TY],jacken=KL,miene=MIENE,E=E_)
open('live/daten.js','w').write('export const KOPF="'+base64.b64encode(open('kopf.bin.gz','rb').read()).decode()+'";\nexport const D='+json.dumps(daten,separators=(',',':'))+';\n')
for f in('kopf.js','licht.js','druck.js','three.js'):shutil.copy(f,'live/'+f)
for f in('papier.jpg','schiefer.jpg'):shutil.copy('/home/claude/ui/neu/bild/'+f,'live/'+f)
h=open('live/roh.html').read().replace('bild/papier','papier').replace('bild/schiefer','schiefer')
h=re.sub(r'<link rel="stylesheet"[^>]*>','<meta name=viewport content="width=device-width,initial-scale=1"><title>Mountain Master, New climber live</title><style>'+''.join(f"@font-face{{font-family:'Barlow';font-weight:{w};src:url(barlow-latin-{w}-normal.woff2)}}" for w in(400,500,600))+''.join(f"@font-face{{font-family:'Barlow Condensed';font-weight:{w};src:url(barlow-condensed-latin-{w}-normal.woff2)}}" for w in(600,700))+'html,body{margin:0;background:#14181b;overflow-x:hidden}#buehne{position:relative;width:1600px;height:900px;transform-origin:0 0;overflow:hidden}button{cursor:pointer}button:hover{filter:brightness(1.15)}#probe{position:absolute;left:0;right:0;bottom:0;height:64px;background:#0f1214;border-top:1px solid #3A444B;display:flex;align-items:center;gap:22px;padding:0 56px;box-sizing:border-box;font:500 17px Barlow,sans-serif;color:#C3CBCF}#probe input{width:560px;accent-color:#E6DCC6}#probe b{color:#F3F1EA;font-weight:600}</style>',h)
h=re.sub(r'<img alt="Portrait as a woodcut"[^>]*>','<canvas id="bild" role="img" aria-label="Portrait" width="984" height="984" style="width:596px;height:596px;display:block;background:#6F858E"></canvas>',h)
h=h.replace('>20, from Munich<',' id="wer">20, from Munich<')
m=re.search(r'</style>(?!.*</style>)',h,re.S);h=h[:m.end()]+'<div id="rahmen"><div id="buehne" style="height:964px"><div style="position:relative;height:900px;overflow:hidden">'+h[m.end():]+'</div><div id="probe"><span>Nur zum Testen</span><input id="jahr" type="range" min="1947" max="2020" value="1963" aria-label="Jahr"><b id="wann"></b><span id="zeit" style="margin-left:auto"></span></div></div></div><script type="module" src="seite.js"></script>'
open('live/index.html','w').write(h)
