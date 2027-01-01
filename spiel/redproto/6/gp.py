"""RED Prototyp, Gegenprüfer: spielt ohne Fenster über die Brücke. Aufruf eigener Proben: siehe proben_6.py.
GP_REPO zeigt auf den gebauten Stand (Standard: Wurzel dieses Zweigs)."""
import json,os,subprocess,tempfile
REPO=os.environ.get('GP_REPO') or os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))))
DLL=REPO+'/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll'
class Spiel:
    def __init__(s,saat=1,sprache='en',einheiten='meter',ordner=None):
        s.ordner=ordner or tempfile.mkdtemp(prefix='gp_')
        f=s.ordner+'/einstellungen.json'
        if not os.path.exists(f):json.dump({'version':1,'sprache':sprache,'einheiten':einheiten},open(f,'w'))
        s.p=subprocess.Popen(['dotnet',DLL,'bruecke-stdio','--repo',REPO,'--einstellungen',s.ordner,'--saat',str(saat)],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True,bufsize=1)
        s.seite='start';s.w={};s.log=[];s.alle={}
    def roh(s,zeile):
        """Schickt eine Zeile und sammelt alle Antworten bis zu einer Marke."""
        s.p.stdin.write(zeile+'\n');s.p.stdin.write('{"seite":"marke","art":"x","daten":{}}\n');s.p.stdin.flush();aus=[]
        while True:
            z=s.p.stdout.readline()
            if not z:raise RuntimeError('Kern beendet')
            if not z.startswith('{'):aus.append({'art':'text','daten':z.strip()});continue
            n=json.loads(z)
            if n['seite']=='bruecke' and 'marke' in json.dumps(n['daten']):return aus
            aus.append(n)
    def k(s,art,seite=None,**d):
        a=s.roh(json.dumps({'seite':seite or s.seite,'art':art,'daten':d},ensure_ascii=False))
        for n in a:
            if n['art']=='zeige':s.seite=n['daten']['seite']
        for n in a:
            if n['seite']=='bruecke':s.log.append(('FEHLER',seite or s.seite,art,d,n['daten']))
        s.frag();return a
    def frag(s):
        for n in s.roh(json.dumps({'seite':s.seite,'art':'start_fragen','daten':{}})):
            if n['art']=='werte':s.w=n['daten'];s.alle[n['seite']]=n['daten']
    def zeile(s,i):
        for z in s.w.get('zeilen',[]):
            if z.get('id')==i:return z
    def nimm(s,i,*soll):
        for _ in range(90):
            z=s.zeile(i)
            if z is None:return False
            if any(x in str(z['wert']) for x in soll):return True
            s.k('zeile_aendern',zeile=i,richtung=1)
        return False
    def ende(s):
        try:s.p.stdin.close();s.p.wait(20)
        except Exception:s.p.kill()
