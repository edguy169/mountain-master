from belichte import *
m='macrodetails/';ML=dict(himmel=.22,sonne=7,von=(-35,38))
A={m+'caucasian-male-young':1,m+'universal-male-young-averagemuscle-minweight':.6,m+'universal-male-young-averagemuscle-averageweight':.4}
if __name__=='__main__':
    person(dict(seed=1,form={**A,'nose/nose-hump-incr':.5,'head/head-rectangular':.5,'asym/asym-nose-1-l':.4,'asym/asym-jaw-1-l':.4,'cheek/l-cheek-bones-incr':.6,'cheek/r-cheek-bones-incr':.6},haar=.55,haarton=.03,bart=.03,licht=ML,dreh=24),'/home/claude/kopf/a.png')
    person(dict(seed=2,form={**A,'head/head-age-incr':.6,'nose/nose-scale-vert-incr':.6},haar=.3,bart=.22,kopfbedeckung='muetze',licht=dict(himmel=.2,sonne=7.5,von=(28,46)),dreh=-28,falten=1.2,kragen='jacke'),'/home/claude/kopf/b.png')
