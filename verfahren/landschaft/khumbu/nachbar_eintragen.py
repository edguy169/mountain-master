"""Traegt in einem fertigen Stueck die Felder des neuen Nachbarn ein (P312): python3 nachbar_eintragen.py ORDNER_FERTIG STUECK_NEU
Geaendert werden dort nur rand.bin (Nachbarfeld) und rand.json (gebaut, Zahl der Felder). Felder, Gelaende und Routen bleiben, wie sie sind."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import nachbar
def eintragen(ordner,neu):
    O=ordner.rstrip('/')+'/';K=json.load(open(O+'massiv.json',encoding='utf8'));res=K['raster']['res'];form=(K['raster']['ny'],K['raster']['nx']);aff=[res,0,K['ursprung'][0]-res/2,0,-res,K['ursprung'][1]+res/2]
    ich=nachbar.lesen(K['stueck']['nr'],aff,form,K['epsg'],('gebiet','feld'));an=nachbar.lesen(neu,aff,form,K['epsg'],('gebiet','feld'));z={}
    g=ich['gebiet'];n=an['gebiet'];print('Ueberschneidung Punkte',int((g&n).sum()))
    for a,b in (((slice(None),slice(None,-1)),(slice(None),slice(1,None))),((slice(None),slice(1,None)),(slice(None),slice(None,-1))),((slice(None,-1),slice(None)),(slice(1,None),slice(None))),((slice(1,None),slice(None)),(slice(None,-1),slice(None)))):
        m=g[a]&n[b]
        for f,q in zip(ich['feld'][a][m].tolist(),an['feld'][b][m].tolist()):z.setdefault(f,{});z[f][q]=z[f].get(q,0)+1
    R=np.frombuffer(open(O+'rand.bin','rb').read(),[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]).copy();J=json.load(open(O+'rand.json',encoding='utf8'));k=[x['stueck'] for x in J['nachbarn']].index(neu)+1
    alt=int((R['stueck']==k).sum());R['stueck'][R['stueck']==k]=0;R['nachbarfeld'][R['stueck']==0]=0xFFFFFFFF;wo={int(f):i for i,f in enumerate(R['feld'])};fehlt=[f for f in z if f not in wo]
    for f,q in z.items():
        if f in wo:R['stueck'][wo[f]]=k;R['nachbarfeld'][wo[f]]=max(q,key=q.get)
    J['nachbarn'][k-1].update(gebaut=True,felder=int((R['stueck']==k).sum()))
    for i,x in enumerate(J['nachbarn']):x['felder']=int((R['stueck']==i+1).sum())
    J['felder_ohne_nachbarstueck']=int((R['stueck']==0).sum());open(O+'rand.bin','wb').write(R.tobytes());json.dump(J,open(O+'rand.json','w',encoding='utf8'),ensure_ascii=False)
    print('Felder am neuen Nachbarn vorher',alt,'jetzt',J['nachbarn'][k-1]['felder'],'nicht als Randfeld gefuehrt',len(fehlt))
if __name__=='__main__':eintragen(sys.argv[1],sys.argv[2])
