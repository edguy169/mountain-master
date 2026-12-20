from belichte import *
m='macrodetails/'
AUGEN=dict(afrika={**{f'eyes/{l}-eye-{n}':v for l in'lr' for n,v in {'epicanthus-in':.7,'eyefold-concave':.8,'height1-incr':.2}.items()},'nose/nose-width2-incr':.2,'forehead/forehead-nubian-incr':.25},europa={**{f'eyes/{l}-eye-{n}':v for l in'lr' for n,v in {'epicanthus-in':.9,'eyefold-concave':.9,'corner2-down':.45,'height1-incr':.25,'push1-in':.2}.items()},'nose/nose-scale-depth-incr':.35,'nose/nose-greek-incr':.4,'nose/nose-width1-decr':.35,'head/head-scale-depth-incr':.3},asien={**{f'eyes/{l}-eye-{n}':v for l in'lr' for n,v in {'eyefold-convex':.6,'eyefold-down':.35,'corner2-up':.35,'epicanthus-out':.12}.items()},'nose/nose-scale-depth-decr':.35,'nose/nose-greek-decr':.3,'nose/nose-width2-incr':.3,'cheek/l-cheek-bones-incr':.35,'cheek/r-cheek-bones-incr':.35})
KANTIG={'eyebrows/eyebrows-trans-forward':.55,'eyebrows/eyebrows-trans-down':.45,'chin/chin-width-incr':.30,'chin/chin-bones-incr':.40,'chin/chin-prominent-incr':.30,'chin/chin-height-incr':.15,'nose/nose-scale-vert-incr':.15,'nose/nose-scale-depth-incr':.25,'nose/nose-width2-incr':.2,'mouth/mouth-upperlip-volume-decr':.45,'mouth/mouth-lowerlip-volume-decr':.40,'mouth/mouth-scale-horiz-incr':.25,'neck/neck-scale-horiz-incr':.35,'eyes/l-eye-scale-decr':.15,'eyes/r-eye-scale-decr':.15}
def mk(ges='male',rasse='caucasian',alt=0,mager=.15,**z):
    R_=rasse if isinstance(rasse,dict) else {rasse:1};w={}
    for q,t in R_.items():w[f'{m}{q}-{ges}-young']=t*(1-alt);w[f'{m}{q}-{ges}-old']=t*alt
    eu,af,as_=(R_.get(q,0) for q in('caucasian','african','asian'))
    for a,g in(('young',1-alt),('old',alt)):
        w[f'{m}universal-{ges}-{a}-averagemuscle-minweight']=g*mager;w[f'{m}universal-{ges}-{a}-averagemuscle-averageweight']=g*(1-mager)
    if ges=='male':
        for a,g in(('young',1-alt),('old',alt)):
            for q in('minweight','averageweight'):
                k=f'{m}universal-{ges}-{a}-averagemuscle-{q}';w[f'{m}universal-{ges}-{a}-maxmuscle-{q}']=w[k]*.55;w[k]*=.45
        w.update({k:v*(1-(.55*as_ if 'brow' in k or 'nose' in k or 'bones' in k else 0)-(af if 'lip-volume' in k or 'nose' in k else 0)) for k,v in KANTIG.items()})
    for n,t in(('europa',eu),('asien',as_),('afrika',af)):
        for k,v in AUGEN[n].items():w[k]=w.get(k,0)+v*t
    for k,v in z.items():
        k=k.replace('__','/').replace('_','-');w[k]=w.get(k,0)+v
    return w
E_='expression/units/caucasian/'
MIENE=dict(
 ruhig={'mouth-corner-puller':.18,'eyebrows-left-up':.1},
 laechelt={'mouth-corner-puller':.75,'eye-left-slit':.08,'eye-right-slit':.08,'nose-left-elevation':.1},
 lacht={'mouth-corner-puller':1.0,'mouth-open':.14,'mouth-upward-retraction':.45,'eye-left-slit':.5,'eye-right-slit':.5,'eyebrows-left-extern-up':.3,'eyebrows-right-extern-up':.3},
 grimmig={'eyebrows-left-down':.7,'eyebrows-right-down':.7,'mouth-compression':.5,'eye-left-slit':.15,'eye-right-slit':.15,'mouth-depression':.25},
 muede={'eye-left-closure':.28,'eye-right-closure':.32,'eyebrows-left-inner-up':.5,'eyebrows-right-inner-up':.5,'mouth-depression':.35},
 skeptisch={'eyebrows-left-up':.8,'eyebrows-right-down':.4,'mouth-corner-puller':.3,'mouth-compression':.2})
def mit(p,miene,f=1.0):
    q=copy.deepcopy(p);q['frau']=any('female' in k for k in q['form'])
    for k,v in MIENE[miene].items():q['form'][E_+k]=v*f
    return q
import copy
def sei(n,v):return {f'{a}__{b}_{n}'.replace('-','_'):v for a,b in()} 
L1=dict(himmel=.22,sonne=7,von=(-35,38));L2=dict(himmel=.2,sonne=7.5,von=(28,46));L3=dict(himmel=.28,sonne=6.5,von=(-48,30));L4=dict(himmel=.25,sonne=7,von=(50,34))
auf={'eyes__l_eye_height2_incr':.6,'eyes__r_eye_height2_incr':.6,'eyes__l_eye_height3_incr':.4,'eyes__r_eye_height3_incr':.4,'eyes__l_eye_height1_incr':.1,'eyes__r_eye_height1_incr':.1}
P={
'toni':dict(seed=11,form=mk(alt=.02,nose__nose_hump_incr=.45,head__head_oval=.5,asym__asym_nose_1_l=.4,asym__asym_jaw_1_l=.3,chin__chin_width_decr=.35,cheek__l_cheek_bones_incr=.3,cheek__r_cheek_bones_incr=.3,**auf),haar=.50,seiten=.22,scheitel=.36,nachvorn=-.35,licht=L1,dreh=22,kragen='roll',pulli=.10,jacke=.16),
'hans':dict(seed=12,form=mk(alt=.22,mager=.2,head__head_square=.5,nose__nose_volume_incr=.6,nose__nose_scale_horiz_incr=.4,**auf),haar=.3,bart=.24,kopfbedeckung='muetze',licht=L2,dreh=-26,falten=.9,kragen='jacke',jacke=.35,hutton=.06),
'werner':dict(seed=13,form=mk(alt=.08,mager=.15,head__head_oval=.6,nose__nose_point_up=.4,chin__chin_height_incr=.4,asym__asym_mouth_1_r=.5,**auf),haar=.42,seiten=.2,scheitel=-.34,haarton=.16,brille='duenn',licht=L3,dreh=14,kragen='jacke',jacke=.12,pulli=.4),
'sepp':dict(seed=14,form=mk(alt=.62,mager=.2,nose__nose_hump_incr=.7,nose__nose_scale_vert_incr=.5,ears__l_ear_scale_incr=.6,ears__r_ear_scale_incr=.6,mouth__mouth_laugh_lines_in=.6),haar=.2,seiten=.3,haarton=.35,bartton=.10,bart=.060,bartart='normal',bartdichte=6000,kopfbedeckung='hut',licht=dict(himmel=.3,sonne=6,von=(62,24)),dreh=-16,falten=2.2,kragen='jacke',jacke=.2),
'lisl':dict(seed=15,form=mk('female',alt=.03,mager=.15,cheek__l_cheek_bones_incr=.5,cheek__r_cheek_bones_incr=.5,head__head_oval=.4,nose__nose_point_up=.3,**auf),haar=.62,seiten=.8,wirr=.05,zurueck=1,haarton=.10,kopfbedeckung='stirnband',brauen=700,licht=L1,dreh=30,falten=.25,kragen='roll',pulli=.5,jacke=.08,schwere=.1),
'pasang':dict(seed=16,form=mk(rasse='asian',alt=.2,mager=.15,cheek__l_cheek_bones_incr=.7,cheek__r_cheek_bones_incr=.7,head__head_square=.3),haar=.34,seiten=.45,scheitel=.1,nachvorn=-.8,haarton=.015,haut=.26,licht=L2,dreh=-20,falten=1.0,kragen='jacke',jacke=.45,pulli=.06,ansatz=-.04),
'kurt':dict(seed=17,form=mk(alt=.16,mager=.1,chin__chin_prominent_incr=.6,chin__chin_cleft_incr=.8,nose__nose_curve_convex=.6,head__head_triangular=.3),haar=.45,seiten=.3,scheitel=.3,haarton=.22,brille='stirn',bart=.028,bartdichte=16000,licht=L3,dreh=32,falten=.9,kragen='jacke',jacke=.06,pulli=.3),
'ray':dict(seed=18,form=mk(alt=.1,mager=.2,nose__nose_scale_vert_incr=.4,head__head_diamond=.4,asym__asym_brown_1_l=.6),haar=.50,seiten=.6,wirr=.07,scheitel=.3,bart=.14,brille='auf',licht=L4,dreh=-30,falten=.6,kragen='roll',pulli=.35,jacke=.3),
}
import copy
def alter(p,alt,**z):
    q=copy.deepcopy(p);f=q['form'];mg=.6;W=dict(mk(alt=alt,mager=.1))
    for k in list(f):
        if k.startswith('macrodetails'):del f[k]
    f.update(W);q.update(z);return q
P['toni45']=alter(P['toni'],.34,haarton=.07,falten=1.2,ansatz=.06,bart=.02,bartdichte=12000,dreh=-20,licht=L2,kragen='jacke',jacke=.4)
P['toni65']=alter(P['toni'],.72,haarton=.5,falten=2.2,ansatz=.14,haar=.36,dreh=24,licht=L1,kragen='roll',pulli=.3,jacke=.1)
P['hanseis']=copy.deepcopy(P['hans']);P['hanseis'].update(bartton=.75,hutton=.35,falten=1.6,haarton=.4,dreh=-26);P['hanseis']['form'].update({'eyes/l-eye-height2-incr':-.2,'eyes/r-eye-height2-incr':-.3,'eyes/l-eye-bag-incr':1,'eyes/r-eye-bag-incr':1,'cheek/l-cheek-volume-decr':.7,'cheek/r-cheek-volume-decr':.7,'mouth/mouth-angles-down':.6})
P['anna']=dict(seed=21,form=mk('female',alt=.02,mager=.25,head__head_round=.35,nose__nose_point_up=.5,mouth__mouth_angles_up=.5,mouth__mouth_lowerlip_volume_incr=.4,**auf),haar=.85,seiten=1.0,wirr=.05,scheitel=.3,haarton=.05,brauen=600,licht=L4,dreh=-24,falten=.15,kragen='roll',pulli=.5,jacke=.12)
HT=(.55,.33,.23);HD=(.42,.23,.15);BR=(.045,.022,.012);GR=(.36,.34,.32);W_=(.75,.73,.70)
P['t70']=alter(P['toni'],.12,seed=11,haut=HT,haarton=BR,haar=.62,seiten=.75,nachvorn=-.5,wirr=.07,bart=.11,bartton=BR,falten=.6,dreh=-22,licht=L2,kragen='jacke',jacke=(.75,.20,.03),pulli=(.75,.55,.25))
P['t80']=alter(P['toni'],.30,haut=HT,haarton=BR,haar=.46,seiten=.5,wirr=.06,bart=.028,bartton=BR,bartdichte=15000,falten=1.1,kopfbedeckung='stirnband',hutton=(.85,.05,.25),dreh=24,licht=L1,kragen='jacke',jacke=(.02,.42,.50),pulli=(.85,.65,.05),brille=None)
P['t90']=alter(P['toni'],.46,haut=HT,haarton=(.13,.10,.08),haar=.34,seiten=.3,ansatz=.08,falten=1.6,dreh=-18,licht=L2,kragen='roll',pulli=(.28,.05,.30),jacke=(.05,.20,.16))
P['t00']=alter(P['toni'],.62,haut=HT,haarton=GR,haar=.28,seiten=.3,ansatz=.12,bart=.028,bartton=GR,bartdichte=14000,falten=2.0,dreh=22,licht=L3,kragen='jacke',jacke=(.45,.04,.03),pulli=(.10,.10,.11))
P['t10']=alter(P['toni'],.80,haut=HT,haarton=W_,haar=.26,seiten=.3,ansatz=.16,bart=.10,bartton=W_,falten=2.4,dreh=-24,licht=L2,kragen='jacke',jacke=(.10,.12,.14),pulli=(.5,.5,.5))
P['a70']=dict(copy.deepcopy(P['lisl']),haut=HT,haarton=(.25,.11,.03),hutton=(.8,.35,.05),pulli=(.5,.12,.05),jacke=(.30,.18,.08))
P['a80']=dict(copy.deepcopy(P['kurt']),haut=HT,haarton=(.30,.16,.05),bartton=(.25,.13,.05),jacke=(.65,.03,.35),pulli=(.05,.35,.7),kopfbedeckung=None)
P['a90']=dict(copy.deepcopy(P['pasang']),haut=HD,haarton=.012,jacke=(.65,.45,.03),pulli=(.03,.12,.35))
P['a00']=dict(seed=33,form=mk('female',rasse='asian',alt=.06,mager=.15,head__head_oval=.4,**auf),haut=HT,haar=.6,seiten=.8,wirr=.05,zurueck=1,haarton=.012,kopfbedeckung='muetze',hutton=(.05,.25,.45),licht=L3,dreh=-24,falten=.3,kragen='jacke',jacke=(.12,.42,.10),pulli=.1)
P['a10']=dict(copy.deepcopy(P['ray']),haut=HT,haarton=(.10,.05,.025),bartton=(.12,.06,.03),jacke=(.03,.14,.30),pulli=(.7,.3,.03),brille='auf')
if __name__=='__main__':
    M=dict(toni='laechelt',hans='lacht',werner='skeptisch',sepp='laechelt',lisl='laechelt',pasang='lacht',kurt='grimmig',ray='ruhig',t70='lacht',t80='laechelt',t90='skeptisch',t00='laechelt',t10='laechelt',a70='laechelt',a80='grimmig',a90='laechelt',a00='laechelt',a10='ruhig',hanseis='muede')
    for n in sys.argv[1:] or P:person(mit(P[n],M.get(n,'ruhig')),f'/home/claude/kopf/l_{n}.png',gr=640,samples=24)
