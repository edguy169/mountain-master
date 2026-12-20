from druck import *
from PIL import ImageDraw,ImageFont
import glob
f=ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/'+'ofl/barlow/Barlow-SemiBold.ttf' if glob.glob('/usr/share/fonts/truetype/google-fonts/ofl/barlow/Barlow-SemiBold.ttf') else sorted(glob.glob('/usr/share/fonts/**/*Sans-Bold.ttf',recursive=True))[0],27)
R=[['toni','t70','t80','t90','t00','t10'],['hans','a70','a80','a90','a00','a10']];J=['1960er','1970er','1980er','1990er','2000er','ab 2010'];Z=[('werner','moos'),('sepp','ocker'),('lisl','ocker'),('pasang','blau'),('kurt','rost'),('ray','moos')]
G=Image.new('RGB',(3*480+20,2*1030+560),(30,36,41));d=ImageDraw.Draw(G)
for c in range(6):
    x=c%3*480+15;y=c//3*1030+10;d.text((x+2,y+10),J[c],font=f,fill=(230,220,198))
    for r in range(2):G.paste(Image.open(f'z_{R[r][c]}.png').resize((470,470),Image.LANCZOS),(x,y+50+r*480))
d.text((17,2070),'Mehr Leute aus den 1960ern',font=f,fill=(230,220,198))
G2=Image.new('RGB',(1460,2060+50+2*370),(30,36,41));G2.paste(G.crop((0,0,1460,2110)),(0,0))
for i,(n,c) in enumerate(Z[:4]):G2.paste(blatt(f'l_{n}.png',c,seed=i).resize((350,350),Image.LANCZOS),(15+i*360,2112))
G2.crop((0,0,1460,2475)).save('Gesichter_Probe_v3.jpg',quality=92)
