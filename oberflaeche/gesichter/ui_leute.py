from wuerfel import *
from druck import blatt
from PIL import Image
Z='/home/claude/ui/neu/bild/'
def ab(q,ziel,f,ton=1):blatt(q,f,seed=3,ton=ton).crop((90,40,934,884)).resize((512,512),Image.LANCZOS).save(Z+ziel,quality=92)
if __name__=='__main__':
    for n,m_ in(('werner','skeptisch'),('kurt','grimmig'),('anna','laechelt'),('ray','ruhig')):person(mit(P[n],m_),f'/home/claude/kopf/l_{n}.png',gr=640,samples=24)
    a=aussehen(9,1940,1963,'ENGLISCH');a.update(kopf='nichts',brille=False,bart=None,alter=23,miene='laechelt');person(bau(a),'/home/claude/kopf/l_jack.png',gr=640,samples=24)
    Image.open('bk/000.jpg').crop((60,20,800,760)).resize((512,512),Image.LANCZOS).save(Z+'eu_01.webp',quality=92)
    ab('l_hans.png','eu_02.webp','rost');ab('l_werner.png','eu_03.webp','moos');ab('l_jack.png','jack.webp','rost')
    for n,f in(('anna','sand'),('sepp','ocker'),('lisl','ocker'),('kurt','rost'),('ray','moos')):ab(f'l_{n}.png',n+'.webp',f)
    print('##fertig')
