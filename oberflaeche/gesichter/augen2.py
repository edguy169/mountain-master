from wuerfel import *
L=[(31,'GERMAN',0,'ruhig'),(5,'ITALIAN',0,'laechelt'),(3,'FRENCH',1,'laechelt'),(10,'JAPANESE',0,'ruhig')]
for i,(z,l,f,m) in enumerate(L):
    a=aussehen(z,1933,1963,l,bool(f));a.update(bart=None,kopf='nichts',brille=False,miene=m);bild(a,f'/home/claude/kopf/e_{i}',gr=560,samples=16)
