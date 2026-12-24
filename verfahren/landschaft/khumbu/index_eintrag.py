"""Eintrag einer Karte in index.json des Kartenprojekts nach dem Ordnernamen: python3 index_eintrag.py NN   (nach git pull, auch bei einem Konflikt in index.json: dann gilt die Liste der anderen, der eigene Eintrag kommt dazu)"""
import sys,os,json,subprocess
from laden import konfig,H
Z=os.environ.get('MM_KARTEN',os.path.join(H,'..','..','..','..','himalaya_karten'));K=konfig(int(sys.argv[1]));e=dict(next(x for x in json.load(open(os.path.join(H,'..','..','..','massive','index.json'))) if x['ordner']==K['ordner']),nr=K.get('nummer',K['nr']))
I=json.loads(subprocess.run(['git','-C',Z,'show','origin/main:index.json'],capture_output=True,text=True,check=True).stdout);I=[x for x in I if x['ordner']!=e['ordner']];i=next((i for i,x in enumerate(I) if x['nr']>e['nr'] or x['art']=='Abenteuer'),len(I));I.insert(i,e);open(Z+'/index.json','w',encoding='utf8').write(json.dumps(I,ensure_ascii=False,indent=1));print(len(I),e)
