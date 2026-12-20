from wuerfel import *
n=0
for z in range(200,400):
    a=aussehen(z,1908,1963,'GERMAN',False)
    if a['kahl']>.45 and a['kopf']=='nichts' and n<2:print('##',z,a['kahl'],a['bart'],a['alter'],flush=True);bild(a,f'/home/claude/kopf/k_{n}');n+=1
