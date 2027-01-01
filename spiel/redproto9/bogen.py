"""Legt Bilder eines Laufs als Bogen nebeneinander, damit man sie schnell ansehen kann. python3 bogen.py ORDNER ZIEL [spalten zeilen]"""
import sys,os,glob
from PIL import Image,ImageDraw
l=sorted(glob.glob(sys.argv[1]+'/*.jpg'));z=sys.argv[2];sp=int(sys.argv[3]) if len(sys.argv)>3 else 3;ze=int(sys.argv[4]) if len(sys.argv)>4 else 4;W=int(os.environ.get('BW','620'))
for n in range(0,len(l),sp*ze):
    t=l[n:n+sp*ze];H=int(W*9/16)
    b=Image.new('RGB',(sp*W,ze*(H+16)),'white');d=ImageDraw.Draw(b)
    for i,f in enumerate(t):
        x,y=(i%sp)*W,(i//sp)*(H+16);b.paste(Image.open(f).convert('RGB').resize((W,H)),(x,y+16));d.text((x+4,y+2),os.path.basename(f),fill='red')
    b.save(f'{z}_{n//(sp*ze):02d}.jpg',quality=82)
print((len(l)+sp*ze-1)//(sp*ze),'Bogen')
