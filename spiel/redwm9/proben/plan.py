from drv import *
import shutil,json
def lade(st):
    d=tempfile.mkdtemp(prefix='k_',dir='/tmp/r9wm');shutil.copy(f'/tmp/r9wm/st/{st}.json',d+'/spielstand.json');k=K(d);k.seite='start';k.send('start_fragen');k.send('laden');zu_fragen(k);k.auf();return k
def block(w,i):return next((b for b in w['bloecke'] if b['id']==i),None)
def zeilen(b):return [(z['name'],z['wert']) for z in b['zeilen']]
