import sys
from PIL import Image
N=sys.argv[2:];G=Image.new('RGB',(4*365+5,-(-len(N)//4)*365+5),(30,36,41))
for i,n in enumerate(N):
    try:G.paste(Image.open(n+'.png').resize((360,360),Image.LANCZOS),(i%4*365+5,i//4*365+5))
    except FileNotFoundError:pass
G.save(sys.argv[1],quality=92)
