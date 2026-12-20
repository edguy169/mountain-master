import sys
from druck import *
N=sys.argv[1:];G=Image.new('RGB',(len(N)*480,960),(150,160,170))
for i,n in enumerate(N):
    a=Image.open(f'l_{n}.png').resize((480,480));G.paste(a,(i*480,0),a);G.paste(blatt(f'l_{n}.png','blau',seed=i).resize((480,480),Image.LANCZOS),(i*480,480))
G.save('/tmp/r.png')
