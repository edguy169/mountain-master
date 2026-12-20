from druck import *
from PIL import ImageDraw,ImageFont
import glob,sys
f=ImageFont.truetype(sorted(glob.glob('/usr/share/fonts/**/*Sans-Bold.ttf',recursive=True))[0],25)
R=[['toni','t70','t80','t90','t00','t10'],['hans','a70','a80','a90','a00','a10']];J=['1960er','1970er','1980er','1990er','2000er','ab 2010']
blatt('l_sepp.png','ocker',seed=3).save('v_sepp.png');blatt('l_lisl.png','ocker',seed=4).save('v_lisl.png')
S=360;W=4*(S+8)+14;G=Image.new('RGB',(W,4200),(30,36,41));d=ImageDraw.Draw(G);y=8
for h in(0,3):
    for c in range(3):
        x=12+c*(int(W/3)-3);s=int(W/3)-12;d.text((x,y+6),J[h+c],font=f,fill=(230,220,198))
        for r in range(2):G.paste(Image.open(f'z_{R[r][h+c]}.png').resize((s,s),Image.LANCZOS),(x,y+42+r*(s+8)))
    y+=42+2*(s+8)+8
for t,N in [('Schnauzer, schmal, normal, fett (selten), dazu Sepp',['w_30','w_31','w_32','v_sepp']),('Gewürfelte Europäer, ganz rechts Lisl',['w_7','w_12','w_6','v_lisl']),('Zwei Asiaten und zwei mit wenig Haar',['w_4','w_10','k_0','k_1'])]:
    d.text((12,y+6),t,font=f,fill=(230,220,198));y+=42
    for i,n in enumerate(N):G.paste(Image.open(n+'.png').resize((S,S),Image.LANCZOS),(10+i*(S+8),y))
    y+=S+8
G.crop((0,0,W,y+4)).save('Gesichter_Probe_v5.jpg',quality=90)
