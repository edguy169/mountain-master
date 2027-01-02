import subprocess,json,os,time,tempfile,sys
REPO='/home/claude/mm-redwm';DLL=REPO+'/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll'
class K:
    def __init__(s,ordner=None,saat=1):
        s.ordner=ordner or tempfile.mkdtemp(prefix='k_',dir='/tmp/r9wm')
        s.p=subprocess.Popen(['dotnet',DLL,'bruecke-stdio','--repo',REPO,'--einstellungen',s.ordner,'--saat',str(saat)],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE,text=True,env={**os.environ,'MM_KARRIERE':'1','MM_DEUTSCH':'1'})
        s.seite=None;s.unter=None;s.werte={};s.texte={};s.log=[]
    def _lies(s,bis):
        while True:
            z=s.p.stdout.readline()
            if not z:raise RuntimeError('Kern tot: '+s.p.stderr.read()[-3000:])
            n=json.loads(z)
            if n['seite']=='bruecke':print('BRUECKE',n['daten'],flush=True)
            if n['seite']=='gesicht' and n['daten'].get('schluessel')==bis:return
            if n['art']=='zeige':
                if n['daten']['ueber']:s.unter=s.seite;s.seite=n['daten']['seite']
                else:s.seite=n['daten']['seite'];s.unter=None
            if n['art']=='werte':s.werte[n['seite']]=n['daten']
            if n['art']=='texte':s.texte[n['seite']]=n['daten']
            s.log.append(n)
    def roh(s,zeile):
        k='x%d'%time.time_ns()
        s.p.stdin.write(zeile+'\n');s.p.stdin.write(json.dumps({'seite':'gesicht','art':'holen','daten':{'schluessel':k}})+'\n');s.p.stdin.flush()
        s._lies(k)
    def send(s,art,seite=None,**d):
        seite=seite or s.seite
        s.roh(json.dumps({'seite':seite,'art':art,'daten':d}))
    def auf(s,wie='seite'):
        s.send('start_fragen');return s.werte.get(s.seite)
    def karriere(s,was):
        s.roh('!karriere '+was);return s.auf()
    def zu(s):
        try:s.p.stdin.close();s.p.wait(20)
        except Exception:s.p.kill()

def zu_fragen(k):
    for _ in range(30):
        if k.seite!='karriere_frage':return
        w=k.auf()
        if w.get('spaeter'):k.send('schliessen')
        else:k.send('antwort',nr=max(0,w.get('vorschlag',0)))
        k.auf()
def speichern(k,name):
    zu_fragen(k)
    unten=k.seite
    k.send('menue');k.send('speichern',seite='menue');m=k.werte.get('menue');k.send('schliessen',seite='menue')
    f=[x for x in os.listdir(k.ordner) if x.endswith('.json') and x!='einstellungen.json']
    if not f:print('kein Stand',name,m,k.seite);return
    f=max(f,key=lambda x:os.path.getmtime(k.ordner+'/'+x))
    import shutil;shutil.copy(k.ordner+'/'+f,'/tmp/r9wm/st/'+name+'.json');print(name,'gespeichert',unten,flush=True)
