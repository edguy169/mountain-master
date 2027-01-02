from plan import *
import glob,os,json,hashlib
def neu(k):return max((f for f in glob.glob(k.ordner+'/*.json') if not f.endswith(('einstellungen.json','koepfe.json'))),key=os.path.getmtime)
def h(k):return os.path.basename(neu(k))[:30]+' '+hashlib.md5(open(neu(k),'rb').read()).hexdigest()[:6]
# 1: Verkaufen mit endgültigem Tod
k=lade('heim_perma');k.auf();zu_fragen(k);a=h(k)
k.send('seite',id='karriere_zuhause');k.auf();k.send('knopf',seite='karriere_zuhause',id='zu_ausruestung');k.auf();k.send('knopf',seite=k.seite,id='verkaufen_trittleitern');k.auf()
print('Verkaufen: Datei danach neu?',h(k)!=a);k.zu()
# 2: Reise absagen mit endgültigem Tod
k=lade('tour_tot_perma');k.auf();a=h(k);print('tour',k.seite,a)
k.send('seite',seite=k.seite,id='planung');k.send('absagen',seite='planung');k.send('antwort',nr=0);k.auf();print('nach Absagen',k.seite,'Datei neu?',h(k)!=a,h(k))
k.send('menue');k.send('beenden',seite='menue');k.auf();print('Beenden ->',k.seite,k.unter,'Datei neu?',h(k)!=a,h(k));k.zu()
shutil.copy(neu(k),'st/perma_nach.json')
k=lade('perma_nach');w=k.auf();print('neu geladen:',k.seite,w.get('kopf',{}).get('ort'),w.get('kopf',{}).get('datum'),w.get('kopf',{}).get('zustand'))
if k.seite=='karriere_reise':
    k.send('knopf',seite='karriere_reise',id='packen');w=k.auf();print(k.seite,[(s['name'],len(s['teile'])) for s in w.get('spalten',[])])
