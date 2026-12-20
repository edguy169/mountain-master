from druck import *
from PIL import ImageDraw
R=[['toni','t70','t80','t90','t00','t10'],['hans','a70','a80','a90','a00','a10']];J=[1963,1973,1983,1993,2003,2013]
G=Image.new('RGB',(6*400+10,2*400+130),(30,36,41))
for r,Z in enumerate(R):
    for c,(n,j) in enumerate(zip(Z,J)):
        im=zeit(f'l_{n}.png',j,seed=c,farbe='blau' if r==0 else 'rost');im.save(f'z_{n}.png');G.paste(im.resize((390,390),Image.LANCZOS),(c*400+10,r*400+10))
        if r==0:
            for k,s in enumerate((104,52,36)):
                ma=Image.new('L',(s*4,s*4));ImageDraw.Draw(ma).ellipse((0,0,s*4-1,s*4-1),fill=255);G.paste(im.crop((90,40,934,884)).resize((s,s),Image.LANCZOS),(c*400+[40,160,230][k],815),ma.resize((s,s)))
G.save('/tmp/z.png')
