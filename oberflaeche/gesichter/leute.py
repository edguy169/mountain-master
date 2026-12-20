from belichte import *
m='macrodetails/'
def mk(ges='male',rasse='caucasian',alt=0,mager=.6,**z):
    w={f'{m}{rasse}-{ges}-young':1-alt,f'{m}{rasse}-{ges}-old':alt}
    for a,g in(('young',1-alt),('old',alt)):
        w[f'{m}universal-{ges}-{a}-averagemuscle-minweight']=g*mager;w[f'{m}universal-{ges}-{a}-averagemuscle-averageweight']=g*(1-mager)
    for k,v in z.items():w[k.replace('__','/').replace('_','-')]=v
    return w
def sei(n,v):return {f'{a}__{b}_{n}'.replace('-','_'):v for a,b in()} 
L1=dict(himmel=.22,sonne=7,von=(-35,38));L2=dict(himmel=.2,sonne=7.5,von=(28,46));L3=dict(himmel=.28,sonne=6.5,von=(-48,30));L4=dict(himmel=.25,sonne=7,von=(50,34))
auf={'eyes__l_eye_height2_incr':.5,'eyes__r_eye_height2_incr':.5,'eyes__l_eye_height3_incr':.35,'eyes__r_eye_height3_incr':.35}
P={
'toni':dict(seed=11,form=mk(alt=.02,nose__nose_hump_incr=.45,head__head_rectangular=.4,asym__asym_nose_1_l=.4,asym__asym_jaw_1_l=.3,chin__chin_width_incr=.4,**auf),haar=.50,seiten=.22,scheitel=.36,nachvorn=-.35,licht=L1,dreh=22,kragen='roll',pulli=.10,jacke=.16),
'hans':dict(seed=12,form=mk(alt=.22,mager=.2,head__head_square=.5,nose__nose_volume_incr=.6,nose__nose_scale_horiz_incr=.4,**auf),haar=.3,bart=.24,kopfbedeckung='muetze',licht=L2,dreh=-26,falten=.9,kragen='jacke',jacke=.35,hutton=.06),
'werner':dict(seed=13,form=mk(alt=.08,mager=.9,head__head_oval=.6,nose__nose_point_up=.4,chin__chin_height_incr=.4,asym__asym_mouth_1_r=.5,**auf),haar=.42,seiten=.2,scheitel=-.34,haarton=.16,brille='duenn',licht=L3,dreh=14,kragen='jacke',jacke=.12,pulli=.4),
'sepp':dict(seed=14,form=mk(alt=.62,mager=.6,nose__nose_hump_incr=.7,nose__nose_scale_vert_incr=.5,ears__l_ear_scale_incr=.6,ears__r_ear_scale_incr=.6,mouth__mouth_laugh_lines_in=.6),haar=.2,seiten=.3,haarton=.35,bartton=.10,bart=.11,bartart='schnauz',bartdichte=9000,kopfbedeckung='hut',licht=dict(himmel=.3,sonne=6,von=(62,24)),dreh=-16,falten=2.2,kragen='jacke',jacke=.2),
'lisl':dict(seed=15,form=mk('female',alt=.03,mager=.5,cheek__l_cheek_bones_incr=.5,cheek__r_cheek_bones_incr=.5,head__head_oval=.4,nose__nose_point_up=.3,**auf),haar=.62,seiten=.8,wirr=.05,zurueck=1,haarton=.10,kopfbedeckung='stirnband',brauen=700,licht=L1,dreh=30,falten=.25,kragen='roll',pulli=.5,jacke=.08,schwere=.1),
'pasang':dict(seed=16,form=mk(rasse='asian',alt=.2,mager=.5,cheek__l_cheek_bones_incr=.7,cheek__r_cheek_bones_incr=.7,head__head_square=.3),haar=.34,seiten=.45,scheitel=.1,nachvorn=-.8,haarton=.015,haut=.26,licht=L2,dreh=-20,falten=1.0,kragen='jacke',jacke=.45,pulli=.06,ansatz=-.04),
'kurt':dict(seed=17,form=mk(alt=.16,mager=.4,chin__chin_prominent_incr=.6,chin__chin_cleft_incr=.8,nose__nose_curve_convex=.6,head__head_triangular=.3),haar=.45,seiten=.3,scheitel=.3,haarton=.22,brille='stirn',bart=.028,bartdichte=16000,licht=L3,dreh=32,falten=.9,kragen='jacke',jacke=.06,pulli=.3),
'ray':dict(seed=18,form=mk(alt=.1,mager=.7,nose__nose_scale_vert_incr=.4,head__head_diamond=.4,asym__asym_brown_1_l=.6),haar=.50,seiten=.6,wirr=.07,scheitel=.3,bart=.14,brille='auf',licht=L4,dreh=-30,falten=.6,kragen='roll',pulli=.35,jacke=.3),
}
import copy
def alter(p,alt,**z):
    q=copy.deepcopy(p);f=q['form'];mg=.6;W=dict(mk(alt=alt,mager=mg))
    for k in list(f):
        if k.startswith('macrodetails'):del f[k]
    f.update(W);q.update(z);return q
P['toni45']=alter(P['toni'],.34,haarton=.07,falten=1.2,ansatz=.06,bart=.02,bartdichte=12000,dreh=-20,licht=L2,kragen='jacke',jacke=.4)
P['toni65']=alter(P['toni'],.72,haarton=.5,falten=2.2,ansatz=.14,haar=.36,dreh=24,licht=L1,kragen='roll',pulli=.3,jacke=.1)
P['hanseis']=copy.deepcopy(P['hans']);P['hanseis'].update(bartton=.75,hutton=.35,falten=1.6,haarton=.4,dreh=-26);P['hanseis']['form'].update({'eyes/l-eye-height2-incr':-.2,'eyes/r-eye-height2-incr':-.3,'eyes/l-eye-bag-incr':1,'eyes/r-eye-bag-incr':1,'cheek/l-cheek-volume-decr':.7,'cheek/r-cheek-volume-decr':.7,'mouth/mouth-angles-down':.6})
P['anna']=dict(seed=21,form=mk('female',alt=.02,mager=.25,head__head_round=.35,nose__nose_point_up=.5,mouth__mouth_angles_up=.5,mouth__mouth_lowerlip_volume_incr=.4,**auf),haar=.85,seiten=1.0,wirr=.05,scheitel=.3,haarton=.05,brauen=600,licht=L4,dreh=-24,falten=.15,kragen='roll',pulli=.5,jacke=.12)
if __name__=='__main__':
    for n in sys.argv[1:] or P:person(P[n],f'/home/claude/kopf/l_{n}.png',gr=640,samples=24)
