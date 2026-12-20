import sys
sys.path.insert(0,'/home/claude/kopf')
from PIL import Image
N=sys.argv[1:];G=Image.new('RGB',(len(N)*480,960),(150,160,170))
for i,n in enumerate(N):
    a=Image.open(n+'_roh.png').convert('RGBA').resize((1024,1024));b=Image.new('RGBA',a.size,(150,160,170,255));b.alpha_composite(a);G.paste(b.crop((300,400,780,880)).convert('RGB'),(i*480,0));G.paste(Image.open(n+'.png').convert('RGB').resize((1024,1024)).crop((300,400,780,880)),(i*480,480))
G.save('/tmp/n.png')
