"""Baut eine Karte von vorn bis zur Prüfung mit einem einzigen Befehl:
    python3 verfahren/programm/karte.py KARTE            KARTE ist Schlüssel (05), Ordner (massiv_05_mont_blanc) oder Stück (3.1)
    python3 verfahren/programm/karte.py KARTE ab SCHRITT beginnt bei einem Schritt: laden, gefahren, einheiten, bau, routen, zusammen, pruefen
    python3 verfahren/programm/karte.py KARTE bis SCHRITT
    python3 verfahren/programm/karte.py KARTE stand      sagt, wie weit sie ist
Nach einem Abbruch denselben Befehl noch einmal: Fertiges bleibt. Drei Karten zugleich: den Befehl dreimal starten, sperre.py teilt Kerne und Speicher.
Alles liegt in ~/mm_arbeit/SCHLUESSEL/, je Schritt ein Protokoll (SCHRITT.log), Zeiten und Speicher in zeiten.jsonl, das Ergebnis in massive/ORDNER/."""
import sys,os,json,time,subprocess,glob
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit,schluessel,MASSIVE,V,probe
SCHRITTE=('laden','gefahren','einheiten','bau','zusammen','pruefen')
def kerne_bauen():
    import fcntl
    with open('/tmp/mm_kern.sperre','w') as s:
        fcntl.flock(s,fcntl.LOCK_EX)
        for o in (H,V):
            q,z=os.path.join(o,'kern.c'),os.path.join(o,'kern.so')
            if not os.path.exists(z) or os.path.getmtime(z)<os.path.getmtime(q):subprocess.run(['gcc','-O3','-march=native','-fopenmp','-shared','-fPIC','-o',z,q,'-lm'],check=True)
class Karte:
    def __init__(s,k):s.k=schluessel(k);s.A=arbeit(k);s.K=konfig(k);s.p=s.A+'stand.json';s.S=json.load(open(s.p)) if os.path.exists(s.p) else {}
    def sag(s,*a,**k):print(time.strftime('%H:%M:%S'),s.k+probe(),*a,flush=True)
    def merke(s,n,v):s.S[n]=v;json.dump(s.S,open(s.p+'.neu','w'),ensure_ascii=False);os.replace(s.p+'.neu',s.p)
    def mio(s):
        """Millionen Punkte im Raster"""
        G=json.load(open(s.A+'gitter.json'));return G['form'][0]*G['form'][1]/1e6
    def lauf(s,name,befehl,mb,mit_k=True):
        import sperre
        def fertig(a,t):open(s.A+'zeiten.jsonl','a').write(json.dumps(dict(schritt=name,name=a['name'],sekunden=round(t),mb=a['spitze'],geplant=a['mb']))+'\n')
        ok=not sperre.viele([dict(name='%s%s %s'%(s.k,probe(),name),befehl=[sys.executable,os.path.join(H,befehl[0])]+([s.k] if mit_k else [])+list(befehl[1:]),mb=int(mb),log=s.A+name+'.log',fertig=fertig,kern=.34 if name.startswith('laden') or name in ('einheiten','widerspruch','selbst','lagepruefung') else 1.)],log=lambda *a,**k:s.sag(*a))
        try:W=[t.strip() for t in open(s.A+name+'.log',errors='replace') if t.startswith('ACHTUNG') or 'fehlen im Gebiet' in t]
        except OSError:W=[]
        for t in W[:6]:s.sag('  !',t[:300])      # was still schiefgehen kann, gehört ins Hauptprotokoll
        return ok
    def laden(s):
        if s.K.get('felsen'):return s.lauf('laden',['laden.py'],4000)
        if not os.path.exists(s.A+'gitter.json') and not s.lauf('laden_grenze',['laden.py','nichts'],1500):return False
        n=s.mio();return s.lauf('laden_hoehen',['laden.py','z'],700+38*n) and s.lauf('laden_bild',['laden.py','bild'],2200) and s.lauf('laden_eis_osm',['laden.py','eis','osm'],700+10*n)
    def gefahren(s):return True if s.K.get('felsen') else s.lauf('gefahren',['gefahren.py'],900+28*s.mio())
    def einheiten(s):return True if s.K.get('felsen') else s.lauf('einheiten',['stueck.py','einheiten'],700+26*s.mio())
    def bau(s):return subprocess.run([sys.executable,os.path.join(H,'stueck.py'),s.k,'alle']+([] if s.S.get('bau_begonnen') else ['neu']),env=dict(os.environ,PYTHONUNBUFFERED='1')).returncode==0
    def zusammen(s):
        if not s.lauf('zusammen',['stueck.py','zusammen'],900+34*s.mio()):return False
        if s.K.get('felsen') or probe():return True
        s.lauf('glatt',['../routen_glatt.py',s.K['ordner'],MASSIVE],900+25*s.mio(),False)      # Zacken in den Routen glätten. Gelingt es nicht, bleibt die Karte, wie sie ist
        s.lauf('linien_gefahr',['../linien_gefahr.py',s.K['ordner'],'--projekt',MASSIVE],900+25*s.mio(),False)      # auf einem Sporn läuft die Linie auf der Rippe, nicht in der Rinne daneben (KARTEN-S 2)
        s.lauf('linien_verlauf',['../linien_verlauf.py',s.K['ordner'],'--projekt',MASSIVE],900+25*s.mio(),False)      # von Hand festgelegte Verläufe aus verfahren/verlauf (KARTEN-S 3)
        s.lauf('stellen',['../stellen.py','richte',s.K['ordner'],'--projekt',MASSIVE],900+25*s.mio(),False)      # Bänder und berühmte Stellen (KARTEN-S). Gelingt es nicht, bleibt die Karte ohne sie gültig
        s.lauf('angaben',['../karten_angaben.py',s.K['ordner'],'--projekt',MASSIVE],900,False)      # unbekannter Verlauf, Baujahre jüngerer Hütten (KARTEN-S 5)
        s.lauf('wanderwege',['../wanderwege.py','richte',s.K['ordner'],'--projekt',MASSIVE],1800,False)      # auf einem Weg geht man, man klettert nicht (FIX-13 E)
        for w in('gipfelnamen','doppelte_orte','lagernamen','ortsnamen_pruefen'):s.lauf(w,['../%s.py'%w,s.K['ordner'],'--projekt',MASSIVE],900,False)      # jeder Ort einmal, Lagerplätze heißen nach dem Ort (KARTEN-S 6)
        s.lauf('menschenstellen',['../menschenstellen.py','richte',s.K['ordner']],900,False)      # Stellen, die nach Menschen heißen, mit Jahr und Namen nach der Lage (KARTEN-S 7)
        t=open(s.A+'ortsnamen_pruefen.log',errors='replace').read().strip().split('\n');s.sag('Ortsnamen:',' / '.join(t[-6:])[:600]);return True
    def pruefen(s):
        r={}
        for w in ('pruefen','widerspruch','selbst'):
            r[w]=s.lauf(w,['pruefen_karte.py',w],600+22*s.mio());t=open(s.A+w+'.log',errors='replace').read().strip().split('\n');s.sag(w,'JA' if r[w] else 'NEIN',t[-1][:200])
        if s.K.get('stueck'):s.lauf('lagepruefung',['lagepruefung.py'],700+10*s.mio());t=open(s.A+'lagepruefung.log',errors='replace').read().strip().split('\n');s.sag('Bergseiten und Hütten:',t[-1][:300])
        s.merke('pruefungen',r);return r['pruefen'] and r['widerspruch']
    def bauen(s,ab=None,bis=None):
        import fcntl
        s.allein=open(s.A+'laeuft.sperre','w')
        try:fcntl.flock(s.allein,fcntl.LOCK_EX|fcntl.LOCK_NB)      # dieselbe Karte nie zweimal zugleich
        except OSError:s.sag('diese Karte wird schon gebaut');return False
        t0=time.time();kerne_bauen();L=list(SCHRITTE);ab='bau' if ab=='routen' else ab
        if ab:
            for q in L[L.index(ab):]:s.S.pop(q,None)
            if ab in ('laden','gefahren','einheiten','bau'):s.S.pop('bau_begonnen',None)
        for q in L:
            if s.S.get(q):
                if q==bis:break      # der gewünschte Schritt war schon fertig, nicht weiterbauen
                continue
            s.sag(q);t=time.time()
            if q=='bau':
                ok=s.bau_mit_merker()
            else:ok=getattr(s,q)()
            if not ok:s.sag('bleibt stehen bei',q);return False
            s.merke(q,round(time.time()-t))
            if q==bis:break
        s.sag('fertig in',round((time.time()-t0)/60),'Minuten');return True
    def bau_mit_merker(s):
        if not s.S.get('bau_begonnen'):      # von vorn: alte Einheiten weg, danach darf ein zweiter Anlauf Fertiges behalten
            nur=len(s.K.get('felsen') or []) or 999      # im Klettergarten sind die Wege schon beim Laden gebaut
            for f in glob.glob(s.A+'einheit_*.pkl')+glob.glob(s.A+'roh_*.pkl')+glob.glob(s.A+'einheit_*.json'):
                if int(''.join(c for c in os.path.basename(f) if c.isdigit()) or 0) in range(1,nur+1):os.remove(f)
            s.merke('bau_begonnen',1)
        return s.bau()
if __name__=='__main__':
    print('ACHTUNG: Keine Webseiten öffnen (kein WebFetch, WebSearch, Browser), jede müsste der Auftraggeber von Hand erlauben. Unklares mit OpenStreetMap und Gelände klären, als geschätzt kennzeichnen, weiterbauen.',file=sys.stderr,flush=True)
    k=Karte(sys.argv[1]);a=sys.argv[2:]
    if a[:1]==['stand']:print(json.dumps(k.S,ensure_ascii=False));sys.exit()
    if 'routen' in a:      # Felder bleiben, nur Routen und Sperren neu
        kerne_bauen();import stueck;[k.S.pop(q,None) for q in ('zusammen','pruefen')]
        if not stueck.nebeneinander(k.k,'routen',range(1,len(json.load(open(k.A+'einheiten.json')))+1)):sys.exit(1)
        sys.exit(0 if k.bauen('zusammen') else 1)
    w=dict(zip(a[::2],a[1::2]));sys.exit(0 if k.bauen(w.get('ab'),w.get('bis')) else 1)
