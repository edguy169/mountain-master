from wuerfel import *
def beide(**k):return {f'eyes/{l}-eye-{n.replace("_","-")}':v for n,v in k.items() for l in'lr'}
NASE={'nose/nose-scale-depth-incr':.5,'nose/nose-greek-incr':.5,'nose/nose-width1-decr':.4}
VAR=[{},beide(epicanthus_in=.9,eyefold_concave=.8,corner2_down=.5),beide(epicanthus_out=.9,eyefold_concave=.8,corner2_down=.5),{**beide(epicanthus_out=.9,eyefold_up=.9,eyefold_concave=.6,height1_incr=.5,height2_incr=.4,corner2_down=.6,push1_in=.4,push2_in=.4),**NASE,'cheek/l-cheek-bones-decr':.5,'cheek/r-cheek-bones-decr':.5}]
if __name__=='__main__':
    for i,v in enumerate(VAR):
        a=aussehen(31,1925,1963,'GERMAN');a.update(bart=None,kopf='nichts',alter=30,miene='ruhig');p=bau(a)
        for k,x in v.items():p['form'][k]=p['form'].get(k,0)+x
        person(p,f'/home/claude/kopf/e_{i}_roh.png',gr=560,samples=16);zeit(f'/home/claude/kopf/e_{i}_roh.png',1960,farbe='blau').save(f'/home/claude/kopf/e_{i}.png')
