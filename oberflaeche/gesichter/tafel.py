import sys
from druck import *
from PIL import ImageDraw
N=sys.argv[1:];c=4;r=-(-len(N)//c);G=Image.new('RGB',(c*400,r*400+120),(30,36,41));Fb=['blau','ocker','rost','moos']
FA=dict(toni='blau',toni45='blau',toni65='blau',hans='rost',hanseis='rost',werner='moos',sepp='ocker',lisl='ocker',pasang='blau',kurt='rost',ray='moos')
for i,n in enumerate(N):
    im=blatt(f'l_{n}.png',FA[n],seed=i);im.save(f'h_{n}.png');G.paste(im.resize((392,392),Image.LANCZOS),(i%c*400+4,i//c*400+4))
    if i<8:
        x=i*200
        for k,s in enumerate((104,52,36)):
            ma=Image.new('L',(s*4,s*4));ImageDraw.Draw(ma).ellipse((0,0,s*4-1,s*4-1),fill=255);G.paste(im.crop((90,40,934,884)).resize((s,s),Image.LANCZOS),(x+[2,110,165][k],r*400+8),ma.resize((s,s)))
G.save('/tmp/t.png')
