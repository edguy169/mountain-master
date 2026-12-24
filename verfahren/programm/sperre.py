"""Platz auf dem Rechner teilen, damit mehrere Karten zugleich bauen, ohne dass der Speicher ausgeht.
Jeder schwere Schritt läuft als eigenes Programm. Vorher trägt er in ein gemeinsames Buch (/tmp/mm_platz.json) ein, wie viel Speicher er braucht. Er beginnt erst, wenn ein Kern frei ist und der Speicher
für alle reicht, die gerade laufen. Ein Wächter schaut jede Sekunde nach: Wird es trotzdem eng, hält er den jüngsten schweren Schritt an, und der läuft später allein noch einmal.
Beendet das System selbst einen Schritt wegen Speicher, wird er genauso wiederholt, mit mehr Platz. Nach drei Fehlschlägen gilt er als gescheitert.
Einstellen: MM_KERNE (sonst Zahl der Kerne), MM_SPEICHER (MB, sonst 88 Prozent des Rechners)."""
import os,sys,json,time,fcntl,signal,subprocess
BUCH='/tmp/mm_platz.json'
def meminfo():return {l.split(':')[0]:int(l.split()[1])//1024 for l in open('/proc/meminfo')}
def cgroup():
    """Grenze des Behälters, falls kleiner als der Rechner"""
    for p in ('/sys/fs/cgroup/memory.max','/sys/fs/cgroup/memory/memory.limit_in_bytes'):
        try:
            v=open(p).read().strip()
            if v.isdigit() and int(v)<1<<45:return int(v)>>20
        except OSError:pass
    return 1<<30
GANZ=min(meminfo()['MemTotal'],cgroup());SPEICHER=int(os.environ.get('MM_SPEICHER',GANZ*.88));KERNE=int(os.environ.get('MM_KERNE',os.cpu_count() or 1))
def lebt(p,start):
    """läuft das Programm noch, das sich eingetragen hat (Nummern werden wieder vergeben, deshalb zählt auch der Beginn)"""
    try:return open('/proc/%d/stat'%p).read().rsplit(')',1)[1].split()[19]==start
    except OSError:return False
def beginn(p):return open('/proc/%d/stat'%p).read().rsplit(')',1)[1].split()[19]
class buch:
    def __enter__(s):
        s.f=open(BUCH+'.sperre','a+');fcntl.flock(s.f,fcntl.LOCK_EX)
        try:s.L=json.load(open(BUCH))
        except (OSError,ValueError):s.L=[]
        s.L=[e for e in s.L if lebt(e['pid'],e['start'])];return s.L
    def __exit__(s,*a):q=BUCH+'.%d'%os.getpid();json.dump(s.L,open(q,'w'));os.replace(q,BUCH);fcntl.flock(s.f,fcntl.LOCK_UN);s.f.close()
def baum(p):
    """Speicher eines Programms mit allen Unterprogrammen in MB"""
    K={}
    for d in os.listdir('/proc'):
        if d.isdigit():
            try:K.setdefault(int(open('/proc/%s/stat'%d).read().rsplit(')',1)[1].split()[1]),[]).append(int(d))
            except (OSError,IndexError):pass
    s=0;L=[p]
    while L:
        q=L.pop();L+=K.get(q,[])
        try:s+=int(next(l for l in open('/proc/%d/status'%q) if l.startswith('RssAnon')).split()[1])//1024
        except (OSError,StopIteration):pass
    return s
def frei_fuer(L,mb,allein,kern=1.):
    """kern: wie viel eines Kerns der Schritt braucht. Laden wartet meist auf das Netz und zählt nur ein Drittel"""
    L=[e for e in L if not e.get('wartet')]
    if not L:return True
    if allein or any(e.get('allein') for e in L) or sum(e.get('kern',1.) for e in L)+kern>KERNE+.35:return False
    return sum(max(e['mb'],0) for e in L)+mb<=SPEICHER and meminfo()['MemAvailable']-sum(max(e['mb']-baum(e['pid']),0) for e in L)>=mb*.9
def viele(auftraege,log=print):
    """auftraege: Liste aus dict(name, befehl, mb, log). Läuft so viele zugleich wie möglich, große zuerst. Rückgabe: Liste der gescheiterten Namen"""
    offen=sorted([dict(a,lauf=0,allein=False) for a in auftraege],key=lambda a:-a['mb']);da={};schlecht=[];melde=0
    while offen or da:
        if offen:
            with buch() as L:
                gestartet=False;ich=os.getpid();vor=[e for e in L if e.get('wartet') and e['pid']!=ich];seit=next((e['zeit'] for e in L if e.get('wartet') and e['pid']==ich),time.time())
                for a in list(offen):
                    kern=a.get('kern',1.)
                    if a.get('nicht_vor',0)>time.time() or any(e['zeit']<seit and (kern>=1 or e['allein']) for e in vor) or not frei_fuer(L,a['mb'],a['allein'],kern):continue      # wer länger wartet, kommt zuerst dran, sonst käme eine Karte neben zwei anderen nie zum Zug
                    p=subprocess.Popen(a['befehl'],stdout=open(a['log'],'w' if a['lauf']==0 else 'a'),stderr=subprocess.STDOUT,start_new_session=True,env=dict(os.environ,OMP_NUM_THREADS='1',OPENBLAS_NUM_THREADS='1',PYTHONUNBUFFERED='1'));L.append(dict(pid=p.pid,kern=a.get('kern',1.),start=beginn(p.pid),mb=a['mb'],name=a['name'],zeit=time.time(),allein=a['allein']))
                    offen.remove(a);da[p.pid]=(p,a,time.time());a['spitze']=0;a['gekillt']=False;gestartet=True
                L[:]=[e for e in L if not(e.get('wartet') and e['pid']==ich)]
                if any(a.get('kern',1.)>=1 and a.get('nicht_vor',0)<=time.time() for a in offen):L.append(dict(pid=ich,start=beginn(ich),mb=0,name=offen[0]['name'],zeit=time.time() if gestartet else seit,wartet=True,allein=any(a['allein'] for a in offen)))
            if not da and time.time()-melde>300:log('wartet auf Platz:',', '.join(a['name'] for a in offen[:3]),flush=True);melde=time.time()
        time.sleep(1)
        for pid,(p,a,t) in list(da.items()):
            r=p.poll()
            if r is None:a['spitze']=max(a['spitze'],baum(pid));continue
            del da[pid]
            with buch() as L:L[:]=[e for e in L if e['pid']!=pid]
            try:ende=open(a['log'],errors='replace').read()[-4000:]
            except OSError:ende=''
            if r==0:log('  %-28s %5d s, %5d MB'%(a['name'],time.time()-t,a['spitze']),flush=True);a['fertig']and a['fertig'](a,time.time()-t) if a.get('fertig') else None;continue
            speicher=a['gekillt'] or r in (-9,137) or 'MemoryError' in ende or 'Unable to allocate' in ende or 'Cannot allocate memory' in ende;a['lauf']+=1
            if speicher and a['lauf']<4:a['mb']=min(int(max(a['mb'],a['spitze'])*1.3),SPEICHER);a['allein']=a['lauf']>=2;a['nicht_vor']=time.time()+15;offen.insert(0,a);log('  %s: Speicher war zu knapp (%d MB), läuft gleich noch einmal'%(a['name'],a['spitze']),flush=True)
            else:schlecht.append(a['name']);log('  %s FEHLER %d, siehe %s\n%s'%(a['name'],r,a['log'],'\n'.join(ende.strip().split('\n')[-6:])),flush=True)
        if da and meminfo()['MemAvailable']<GANZ*.05:      # eng: der jüngste Schritt im ganzen Rechner hört auf, jeder kümmert sich nur um seine eigenen
            with buch() as L:L_=[e for e in L if not e.get('wartet')];j=max(L_,key=lambda e:e['zeit']) if len(L_)>1 else None
            if j and j['pid'] in da and not da[j['pid']][1]['gekillt']:da[j['pid']][1]['gekillt']=True;os.killpg(j['pid'],signal.SIGKILL)
    return schlecht
def einer(name,befehl,mb,log,**k):return viele([dict(name=name,befehl=befehl,mb=mb,log=log,**k)])
if __name__=='__main__':
    with buch() as L:print('Speicher',SPEICHER,'MB, Kerne',KERNE);[print(e['name'],e['mb'],'MB geplant',baum(e['pid']),'MB jetzt',round(time.time()-e['zeit']),'s') for e in L]
