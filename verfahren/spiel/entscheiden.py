# Entscheiden am Berg (P170). Ein Ablauf für alle Lagen, für Spieler, Partner und alle anderen gleich.
# 1 Lage erkannt?  2 was geht überhaupt  3 jeder schätzt jede Möglichkeit  4 jeder hat einen Wunsch
# 5 die Gruppe einigt sich  6 wer macht mit  7 teilen oder zusammenschließen
import json,os
W=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/entscheiden_am_berg.json'),encoding='utf8'))
KOENNEN=('fels','eis','ausdauer','kraft','hoehe','risiko','ueberleben','orientierung','nerven','fuehrung')

class Person:
    def __init__(s,name,eig=(),energie=80,verfassung=80,verletzt=0,kalt=0,hoehenkrank=0,macht_nie=(),**k):
        s.name=name;s.eig=set(eig);s.energie=energie;s.verfassung=verfassung;s.verletzt=verletzt;s.kalt=kalt
        s.hoehenkrank=hoehenkrank;s.macht_nie=set(macht_nie);s.k={x:5 for x in KOENNEN};s.k.update(k)
        s.vertrauen={};s.naehe={}                      # zu anderen Personen, nach Namen
    def v(s,o): return s.vertrauen.get(o.name,50)

class Moeglichkeit:
    """Was wäre wenn. Das Spiel füllt die Werte aus Gelände, Wetter und Wissen dessen, der schätzt."""
    def __init__(s,art,stunden=0,chance=0.,summe=None,fehlversuche=0,wetter='gut',rueckweg=9.,nacht=False,
                 vorrat_knapp=False,weg_weit=False,zum_ziel=True,allein=False,stilbruch=False):
        s.__dict__.update({k:v for k,v in locals().items() if k!='s'})

def stufe(tab,x):
    for g,p in tab:
        if x>=g: return p
    return tab[-1][1] if tab[-1][0]<0 else 0

def schlimmer(p):                                      # wer fertig ist, dem kommt alles schlimmer vor
    return 1+stufe(W['faktor_energie'],p.energie)+stufe(W['faktor_verfassung'],p.verfassung)+W['faktor_verletzung'][p.verletzt]

def gefahr(p,m,gruppe=()):
    """Wie gefährlich kommt p die Möglichkeit m vor, 0 bis 100."""
    g=W['grundgefahr']+stufe(W['chance_stufen'],m.chance)
    if m.summe is not None: g+=W['je_punkt_zu_schwer']*max(0,-m.summe)+W['je_fehlversuch']*m.fehlversuche
    hoff=.85 if 'optimistisch' in p.eig else 1.15 if 'pessimistisch' in p.eig else 1
    rw=40 if m.rueckweg<W['rueckweg'][-1][0] else stufe(W['rueckweg'],m.rueckweg)
    g+=hoff*(W['wetter'][m.wetter]+rw+(W['nacht'] if m.nacht else 0))
    g+=W['verletzung'][p.verletzt]+W['kaelte'][p.kalt]+W['hoehe'][p.hoehenkrank]
    g+=max([W['andere'][min(3,max(o.verletzt,o.kalt,o.hoehenkrank))] for o in gruppe if o is not p] or [0])
    g+=W['vorrat_knapp']*m.vorrat_knapp+W['weg_weit']*m.weg_weit
    return min(100.,g*schlimmer(p))

def stunden_bis_leer(p,flasche=None):
    """So viele Stunden hält er noch durch: Energie geteilt durch den normalen Verbrauch (Leer nach), mit Flasche höchstens so lange, wie sie reicht."""
    L=((1,10),(2,11),(4,15),(6,18),(8,22),(10,27));a=min(10,max(1,p.k['ausdauer']));x,y=next((u,v) for u,v in zip(L,L[1:]) if a<=v[0])
    t=(x[1]+(y[1]-x[1])*(a-x[0])/(y[0]-x[0]))*p.energie/100;return t if flasche is None else min(t,flasche)

def grenze(p,ziel,neuland=False,halb=False,rivale=False,zuschauer=False,familie=1.,gescheitert=False):
    """Wie viel nimmt p für dieses Ziel in Kauf."""
    x=W['ziel'][ziel];f=W['grenze'];e=p.eig
    for n in('waghalsig','vorsichtig'):
        if n in e:x*=f[n]
    if ziel in('gross','traum'):
        for n in('ehrgeizig','ohne_ehrgeiz'):
            if n in e:x*=f[n]
    if neuland and 'abenteuerlustig' in e:x*=f['abenteuerlustig']
    if halb and 'stur' in e:x*=f['stur']
    if rivale and 'wetteifernd' in e:x*=f['wetteifernd']
    if zuschauer and 'stolz' in e:x*=f['stolz']
    if zuschauer and 'bescheiden' in e:x*=.9            # P297
    if gescheitert and 'unsicher' in e:x*=.9
    x*=familie                                          # 0,7 bis 1 nach P269
    return min(W['deckel'],x)

def grenze_rettung(p,naehe,ziel,aussicht='gut'):
    """Wie viel nimmt p in Kauf, um jemandem zu helfen. Team, Freunde und Familie lässt man nicht liegen,
    solange es eine Aussicht gibt. Bei Fremden zählen Charakter und eigenes Ziel stärker."""
    nah=naehe in('team','freund','eng');m=1.
    for n,f in W['helfen_nahe_menschen' if nah else 'helfen'].items():
        if n in p.eig:m*=f
    if not nah:
        lo,hi=W['helfen_spanne'];m=min(hi,max(lo,m))
        for n in('waghalsig','vorsichtig'):
            if n in p.eig:m*=W['grenze'][n]
    elif p.eig&{'aufopfernd','treu'}:return 100
    x=W['rettung'][naehe]*m-W['rettung_abzug_ziel'][ziel]*W['rettung_abzug_naehe'][naehe]
    return min(100,x-(W['rettung_geringe_aussicht'][naehe] if aussicht=='gering' else 0))

def helfen(p,naehe,ziel,formen,aussicht='gut',gruppe=(),dableiben=None):
    """formen: Liste (Name, Möglichkeit), die wirksamste zuerst, nur was wirklich geht. aussicht: gut, gering, keine.
    Er macht das Wirksamste, was er sich traut. Rufen oder funken kostet nichts und geht immer."""
    if aussicht=='keine':                              # dableiben, bis er tot ist, oder gehen. dableiben: Möglichkeit mit der Reserve danach
        ja=naehe in('team','freund','eng') and dableiben and gefahr(p,dableiben,gruppe)<=W['dableiben_anteil_der_grenze']*grenze_rettung(p,naehe,ziel)
        return 'bleibt, bis er tot ist' if ja else 'geht'
    gr=grenze_rettung(p,naehe,ziel,aussicht)
    for n,m in formen:
        if gefahr(p,m,gruppe)<=gr:return n
    return 'ruft Hilfe'

def verboten(p,m,schock=False):                        # das macht kein anderer Kletterer freiwillig
    if m.art in p.macht_nie: return True
    if not m.zum_ziel or m.art in('warten','biwak'): return False
    return m.wetter in('sturm','gewitter') or p.verfassung<W['verfassung_unter_geht_nicht_weiter_hoch'] or p.verletzt>=3 or schock or m.rueckweg<W['rueckweg'][-1][0] \
        or (m.summe is not None and m.summe<=-W['zu_schwer_ab'])

def wunsch(p,moegl,gr,gruppe=(),abstieg=False,schock=False):
    """Was p am liebsten täte. Gibt (Möglichkeit, Haltung, Gefahr)."""
    ab=next((W['abstand'][n] for n in('entschlossen','unentschlossen') if n in p.eig),W['abstand']['normal'])
    if abstieg:                                        # im Abstieg gibt es kein Umkehren
        r=sorted(((m.stunden,gefahr(p,m,gruppe),i) for i,m in enumerate(moegl)))
        for h,g,i in r:
            if g<=gr-ab:return moegl[i],'gern',g
        g,i=min((g,i) for h,g,i in r);return moegl[i],'bleibt nichts anderes',g
    hin=[(m.stunden,gefahr(p,m,gruppe),i) for i,m in enumerate(moegl) if m.zum_ziel and not m.allein and not m.stilbruch and not verboten(p,m,schock)]
    # 1 das Schnellste, bei dem er sich wohlfühlt. Ungeduldige warten nicht, Starre nehmen nur den geplanten Weg
    for h,g,i in sorted(hin):
        a=moegl[i].art
        if g<=gr-ab and not(a in('warten','biwak') and 'ungeduldig' in p.eig) and not(a in('umweg','haken') and 'starr' in p.eig):return moegl[i],'gern',g
    # 2 sonst das Ungefährlichste, wenn es gerade noch geht
    rest=sorted((g,h,i) for h,g,i in hin if moegl[i].art not in('warten','biwak'))
    if rest and rest[0][0]<=gr:return moegl[rest[0][2]],'mit Bedenken',rest[0][0]
    # 3 sonst warten, wenn es hilft
    for h,g,i in sorted(hin):
        if moegl[i].art in('warten','biwak') and g<=gr:return moegl[i],'wartet',g
    # 4 sonst das Ungefährlichste von allem, auch Haken oder Flasche, die er eigentlich nicht wollte. Meist heißt das zurück, manchmal biwakieren oder nach oben heraus
    z=sorted((gefahr(p,m,gruppe),m.zum_ziel,i) for i,m in enumerate(moegl) if not verboten(p,m,schock) and not m.allein)
    g,x,i=z[0];return moegl[i],'kehrt um' if not x else 'Notlösung',g

def stimme(p,gruppe,lage,fuehrer=None,art='freunde',rolle=None,wissen=1.,feld='fels'):
    """Wie viel zählt, was p sagt."""
    S=W['stimme'];k=sum(w*p.k[feld if n=='fels_oder_eis' else n] for n,w in W['koennen_je_lage'][lage].items())
    an=[o for o in gruppe if o is not p]
    s=S['koennen']*k/10+S['fuehrung']*p.k['fuehrung']/10+S['wissen']*wissen
    s+=S['vertrauen']*(sum(o.v(p) for o in an)/len(an)/100 if an else .5)
    if fuehrer is p:s+=S['fuehrer_'+art]
    if rolle is p:s+=S['rolle']
    return s*stufe(W['stimme_energie'],p.energie)*stufe(W['stimme_energie'],p.verfassung)

def zuschlag(p,fuer,fuehrer=None,auftrag=False):
    """Wie weit p jemandem folgt, obwohl er es selbst anders sieht. fuer = die Leute, die dafür sind."""
    M=W['mitgehen'];an=[o for o in fuer if o is not p]
    if not an:return 0
    wort=fuehrer if fuehrer in an else max(an,key=lambda o:o.k['fuehrung'])
    z=(sum(p.v(o) for o in an)/len(an)-50)/M['vertrauen_je']+(wort.k['fuehrung']-5)*M['fuehrung_je']
    if 'geborener_anfuehrer' in wort.eig:z+=M['geborener_anfuehrer']
    if auftrag:z+=M['auftrag']*(2 if 'verantwortungsbewusst' in p.eig else 0 if 'verantwortungslos' in p.eig else 1)
    for n in('unabhaengig','unsicher','selbstsicher'):
        if n in p.eig:z+=M[n]
    return z

def haltung(p,plan,gr,gruppe,fuer,fuehrer=None,auftrag=False,schock=False):
    """Geht p bei einem Plan mit, den er nicht wollte?"""
    if verboten(p,plan,schock):return 'weigert sich'
    a=gr-gefahr(p,plan,gruppe)+zuschlag(p,fuer,fuehrer,auftrag)
    if a>=W['mitgehen']['murrt']:return 'geht mit'
    if a>=W['mitgehen']['widerspricht']:return 'murrt'
    if a>=W['mitgehen']['weigert']:return 'murrt' if 'konfliktscheu' in p.eig else 'widerspricht'
    return 'weigert sich'

def gruppe_entscheidet(gruppe,moegl,grenzen,lage,fuehrer=None,art='freunde',rolle=None,wissen=None,auftrag=False,feld='fels',abstieg=False,fest=None,letztes_wort=True):
    """letztes_wort: False, wenn der Führer nur die Punkte bekommt, aber abgestimmt wird (P182). moegl: dict Name -> Liste von Möglichkeiten aus seiner Sicht (gleiche Reihenfolge). fest: Wahl des Spielers {Person: Index}."""
    fest=fest or {};wissen=wissen or {};W_={};pkt={}
    for p in gruppe:
        ms=moegl[p.name]
        m,h,g=(ms[fest[p]],'Spieler',0) if p in fest else wunsch(p,ms,grenzen[p.name],gruppe,abstieg)
        # ein guter Führer rechnet mit dem, der am schlechtesten dran ist
        if p is fuehrer and p not in fest and not p.eig&{'egoistisch','verantwortungslos'} and m.zum_ziel:
            i=ms.index(m)
            if any(verboten(o,moegl[o.name][i]) for o in gruppe): m,h,g=wunsch(p,[x for j,x in enumerate(ms) if j!=i],grenzen[p.name],gruppe,abstieg)
        W_[p.name]=(ms.index(m),h,g);pkt[ms.index(m)]=pkt.get(ms.index(m),0)+stimme(p,gruppe,lage,fuehrer,art,rolle,wissen.get(p.name,1.),feld)
    plan=max(pkt,key=lambda i:(pkt[i],-i))               # ohne Führer zählen alle Stimmen zusammen
    if fuehrer and letztes_wort and fuehrer not in fest:                  # ein Führer hat das letzte Wort, lässt sich aber umstimmen
        w0=W_[fuehrer.name][0];st=lambda p:stimme(p,gruppe,lage,fuehrer,art,rolle,wissen.get(p.name,1.),feld)
        stur=sum(W['umstimmen'].get(n,0) for n in fuehrer.eig);best=(st(fuehrer)+stur,w0)
        for i in pkt:
            d=[st(p) for p in gruppe if W_[p.name][0]==i]
            z=max(d)+min(W['umstimmen_hoechstens'],W['umstimmen_je_weitere']*(len(d)-1))
            if i!=w0 and z>best[0]:best=(z,i)
        plan=best[1]
    if fuehrer in fest:plan=fest[fuehrer]                 # führt der Spieler, gilt seine Wahl als Vorschlag
    fuer=[p for p in gruppe if W_[p.name][0]==plan]
    R={}
    for p in gruppe:
        if p in fest or W_[p.name][0]==plan:R[p.name]='dafür';continue
        m=moegl[p.name][plan];w=moegl[p.name][W_[p.name][0]]
        if not m.zum_ziel and w.zum_ziel:                # er wollte weiter, die anderen wollen zurück
            al=next((x for x in moegl[p.name] if x.allein),None)
            a=-999 if al is None or verboten(p,al) else grenzen[p.name]-gefahr(p,al,())-W['abstand']['normal']-max(0,zuschlag(p,fuer,fuehrer,auftrag))
            R[p.name]='geht allein weiter' if a>0 and not p.eig&{'teamspieler','treu'} else 'kehrt mit um'
        else:R[p.name]=haltung(p,m,grenzen[p.name],gruppe,fuer,fuehrer,auftrag)
    return dict(plan=plan,wunsch=W_,punkte=pkt,haltung=R)

def darf_teilen(teile,wege,sachen_reichen=True):
    """teile: Listen von Personen. wege: je Teil Dict(summe_bester, allein_gefahr, grenze, sicherer_platz)."""
    for t,w in zip(teile,wege):
        krank=[p for p in t if max(p.verletzt,p.hoehenkrank,p.kalt)>=2]
        if krank and len(krank)==len(t) and not w.get('sicherer_platz'):return False,'ein Kranker wäre ohne Hilfe'
        if len(t)==1 and not w.get('sicherer_platz') and w['allein_gefahr']>w['grenze']-W['abstand']['normal']:return False,'allein zu gefährlich'
        if w.get('summe_bester',9)<0 and not w.get('sicherer_platz'):return False,'keiner kann dort vorsteigen'
    return (True,'') if sachen_reichen else (False,'Ausrüstung reicht nicht für zwei Teile')

def zusammenschliessen(a,b,ga_allein,ga_zus,gb_allein,gb_zus,tempo_ab=1.,schwaechste_summe=0,rivalen=False,grenze_a=55,grenze_b=55,naehe_ab='fremder',naehe_ba='fremder',ziel='normal'):
    """a und b sind die beiden Führer. ga, gb: Gefahr allein und zusammen aus ihrer Sicht. tempo_ab: Tempo von b gegenüber a.
    Kommt eine Gruppe allein nicht mehr heil weiter oder zurück, ist es Hilfe und es zählt die Grenze fürs Retten."""
    def will(p,o,al,zu,tempo,o_allein,o_grenze,naehe):
        if o_allein>o_grenze:return zu<=grenze_rettung(p,naehe,ziel)
        if rivalen or p.v(o)<(40 if 'misstrauisch' in p.eig else 30):return False
        if tempo<.8 or schwaechste_summe<=-2:return False
        return al-zu+(p.v(o)-50)/5-(5 if 'unabhaengig' in p.eig else 0)+(5 if p.eig&{'gesellig','teamspieler'} else 0)>=5
    x=will(a,b,ga_allein,ga_zus,tempo_ab,gb_allein,grenze_b,naehe_ab) or ga_allein>grenze_a
    y=will(b,a,gb_allein,gb_zus,1/tempo_ab,ga_allein,grenze_a,naehe_ba) or gb_allein>grenze_b
    return x and y,('beide wollen' if x and y else 'a will nicht' if y else 'b will nicht' if x else 'keiner will')

def findet_weg(orient,bekannt=0,stunden=1,wetter='gut',nacht=False):
    S=W['suche_verirrt'];return max(.04,min(.96,S['grund']+S['orientierung']*orient+S['bekannt']*min(8,bekannt)+S['stunde']*stunden-S['wetter'][wetter]-S['nacht']*nacht))
def findet_vermissten(orient,ueberl,ort=0.,stunden=2,wetter='gut'):
    S=W['suche_vermisst'];return max(.015,min(.94,S['grund']+S['orientierung']*orient+S['ueberleben']*ueberl+S['ort_bekannt']*ort+S['stunde']*min(S['stunden_max'],stunden)-S['wetter'][wetter]))

def weigerung_aufloesen(gruppe,erg,wege_weiter,wege_zurueck,sachen_reichen=True,abstieg=False,moegl=None):
    """Nach gruppe_entscheidet: Weigert sich jemand, wird geteilt, wenn beide Teile heil wegkommen. Sonst kehren alle um.
    Im Abstieg, oder wenn er gerade das Umkehren nicht will, nehmen alle das Ungefährlichste aus seiner Sicht, moegl je Name. Gibt ('alle',plan), ('teilen',[weiter],[zurück]) oder ('alle kehren um',Grund)."""
    weg=[p for p in gruppe if erg['haltung'][p.name]=='weigert sich'];allein=[p for p in gruppe if erg['haltung'][p.name]=='geht allein weiter']
    if not weg and not allein:return ('alle',erg['plan'])
    if weg:weiter,zurueck=[p for p in gruppe if p not in weg],weg
    else:weiter,zurueck=allein,[p for p in gruppe if p not in allein]
    ok,grund=darf_teilen([weiter,zurueck],[wege_weiter,wege_zurueck],sachen_reichen)
    if ok:return ('teilen',weiter,zurueck)
    if weg and moegl and (abstieg or not moegl[weg[0].name][erg['plan']].zum_ziel):
        ms=moegl[weg[0].name];return ('zusammen das Ungefährlichste',min((i for i,m in enumerate(ms) if not m.allein),key=lambda i:gefahr(weg[0],ms[i],gruppe)))
    return ('alle kehren um',grund)
