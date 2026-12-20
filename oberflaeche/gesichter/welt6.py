from wuerfel import *
T=[('afrika',501,0,1938,1963),('gemischt',502,0,1945,1963),('afrika',503,0,1946,1975),('afrika',504,1,1960,1985),('suedasien',505,0,1930,1963),('anden',506,0,1935,1963),('zentralasien',507,0,1955,1993),('afrika',508,0,1975,2015)]
if __name__=='__main__':
    from gesichter import G
    for i,(t,z,f,g,j) in enumerate(T):
        if len(sys.argv)>1 and str(i) not in sys.argv[1:]:continue
        G['typ_je_land']={'X':{'1963':{t:100}}};a=aussehen(z,g,j,'X',bool(f));a.update(kopf='nichts',brille=False)
        if a['miene']=='grimmig':a['miene']='ruhig'
        print('##',i,t,a['bart'],a['miene'],flush=True);bild(a,f'/home/claude/kopf/g_{i}')
