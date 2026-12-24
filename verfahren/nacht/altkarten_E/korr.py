import sys,json,os,copy,math,numpy as np
H='/root/nacht/altk/mountain-master/verfahren';sys.path.insert(0,H)
import routen_nachtragen as RN
nr={'06':6,'303':303,'33':33}[sys.argv[1]];k=sys.argv[1]
def vor():
    D=json.load(open('/root/nacht/altk/re_%s.json'%k));return D
def stamm(n):return (n or '').split(' (')[0].replace(' SAC','').strip()
def hoehe(S,la,lo):
    x,y=S.lokal(la,lo);z,f,g=S.gelaende(x-40,y-40,x+40,y+40)[:3];return x,y,z,f,g
if __name__=='__main__':
    S=RN.Karte(nr);lp=json.load(open('/tmp/lp_%s.json'%{'06':'06_eiger_moench_jungfrau','303':'06_bluemlisalp','33':'33_ecrins'}[k]))[0]
    for o in lp['orte']:
        if o['urteil'] in('FALSCH','PRÜFEN'):
            x,y,z,f,g=hoehe(S,*o['dort']);z=np.asarray(z);print(o['urteil'][:2],o['ort'][:34],'soll z',o['z'],'neu im Gelände',round(float(z[z.shape[0]//2,z.shape[1]//2])),'alt',round(float(np.asarray(hoehe(S,o['lat'],o['lon'])[2])[8,8])),z.shape)
