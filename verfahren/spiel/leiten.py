# Leiten einer Expedition (P175, P176, P177, P178, P180, P181). Baut auf entscheiden.py (P170), krise.py (P178) und karte.py (P179) auf.
# Gewürfelt wird nur, wo jemand etwas bemerken muss. Sonst gibt die Lage die Antwort.
import json,os,math,copy
import entscheiden as E, krise as KR
Z=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/leiten.json'),encoding='utf8'))
def nach_stufe(tab,x):return next(v for g,v in tab if x>=g)
def mal(p,tab):
    m=1.
    for n,f in tab.items():
        if n in p.eig:m*=f
    return m
def plus(p,tab):return sum(f for n,f in tab.items() if n in p.eig and isinstance(f,(int,float)))
def schwelle(p,tab,name):return next((tab[n] for n in('kontrollierend','gelassen') if n in p.eig),tab[name])

# ---------- Leute fit machen (P175)
def darf_trainieren(p,hoehe,krank=0,aufgabe=False):return hoehe<=Z['training']['hoechstens_m'] and p.energie>=Z['training']['energie_ab'] and krank<24 and p.verletzt==0 and not aufgabe
def kranker(leiter,krank,nacht_vorher=None,oedem=False,arzt=None):
    """Was der Leiter mit einem Höhenkranken macht. krank 0 bis 100 (P64), soweit er davon weiß. arzt: Person oder None."""
    T=Z['krank_runter']
    if oedem or krank>=T['sofort_ab']:return 'sofort runter'
    if krank<T['nicht_hoeher_ab']:return 'nichts'
    x=krank+((leiter.v(arzt)-50)/T['arzt_vertrauen_je']+T['arzt_koennen_je']*(arzt.k['ueberleben']-5) if arzt else 0)
    gr=T['grenze']*mal(leiter,{n:v for n,v in T.items() if n in('waghalsig','vorsichtig','egoistisch','verantwortungslos','verantwortungsbewusst','mitfuehlend')})
    if x>=gr or (nacht_vorher is not None and krank>=nacht_vorher and x>=gr-10):return 'runter'
    return 'nicht höher'
def verschweigt(p,krank,ziel,leiter,platz_in_gefahr=True):
    T=Z['verschweigen']
    if krank>=T['sichtbar_ab'] or krank<24 or not platz_in_gefahr:return False
    return T['ziel'][ziel]+plus(p,T)-(p.v(leiter)-50)/T['vertrauen_je']-(krank-24)/T['krank_je']>=T['ab']
def faellt_auf(krank,arzt,nachbar,naehe,zufall):
    """Ein Tag. Gibt, wer es dem Leiter sagt, oder None."""
    T=Z['verschweigen']
    if krank>=T['sichtbar_ab']:return 'jeder sieht es'
    if arzt and zufall.random()<.1*arzt.k['ueberleben']:return 'Arzt'
    if nachbar and zufall.random()<T['nachbar_je_punkt']*nachbar.k['ueberleben']:
        ab=24 if 'verantwortungsbewusst' in nachbar.eig else 46 if 'konfliktscheu' in nachbar.eig else T['freund_sagt_ab'] if naehe in('freund','eng') else 24
        if krank>=ab:return 'Zeltnachbar'
    return None
def mit_wem_reden(leiter,leute,verfassung,sympathie,zuletzt,tag,zufall):
    """Mit wem der Leiter heute redet. verfassung je Name, sympathie {(a,b)}, zuletzt je Name der Tag des letzten Gesprächs."""
    T=Z['reden'];n=nach_stufe(T['je_tag'],leiter.k['fuehrung'])+('gesellig' in leiter.eig)-('verschlossen' in leiter.eig);wo=[]
    sieht=lambda:zufall.random()<T['merkt_je_punkt']*leiter.k['fuehrung']
    for (a,b),s in sympathie.items():
        if s<T['streit_sympathie_unter'] and sieht():wo.append((0,s,'Streit klären',(a,b)))
    for p in leute:
        if tag-zuletzt.get(p.name,-99)<7:continue
        if verfassung[p.name]<T['verfassung_unter'] and sieht():wo.append((1,verfassung[p.name],'Mut machen',p.name))
        elif p.v(leiter)<T['vertrauen_unter'] and sieht():wo.append((2,p.v(leiter),'reden',p.name))
    return [x[2:] for x in sorted(wo,key=lambda x:(x[0],x[1]))[:max(0,n)]]

# ---------- Aufbauen (P176)
def gruppenfuehrer(gruppe,schwerste,leiter,feld='eis',streit=()):
    T=Z['gruppenfuehrer'];kann=[p for p in gruppe if p.k[feld]>=schwerste] or [max(gruppe,key=lambda p:p.k[feld])]
    def w(p):
        an=[o for o in gruppe if o is not p];x=T['fuehrung']*p.k['fuehrung']+T['leiter_vertrauen']*(leiter.v(p)-50)+plus(p,{n:T[n] for n in('geborener_anfuehrer','verantwortungslos')})
        if an:x+=T['vertrauen']*(sum(o.v(p) for o in an)/len(an)-50)
        return x+T['streit']*any(p.name in s and any(o.name in s for o in an) for s in streit)
    return max(kann,key=w)
def aufbruch(p,stunden,gefroren_bis_stunde_wege=None,ankunft=None):
    """Uhrzeit zum Losgehen, unter 0 heißt am Abend davor. gefroren...: Gehstunden bis hinter die letzte Stelle, die gefroren sein muss. None: Es geht sich an einem Tag nicht aus."""
    T=Z['aufbruch'];f=1+KR.reserve(p);t=(ankunft or T['ankunft_spaetestens'])-stunden*f
    if gefroren_bis_stunde_wege:t=min(t,T['gefroren_bis']-gefroren_bis_stunde_wege*f)
    if t<T['frueheste']:return None
    t=min(t,7.);return math.floor(t*2)/2+T['undiszipliniert_spaeter']*('undiszipliniert' in p.eig)
def depot(p,stunden_mit_last,stunden_ohne,bis_dunkel,kehrt_um=False):
    return kehrt_um or p.energie<Z['depot']['energie_unter'] or (stunden_mit_last>bis_dunkel>=stunden_ohne)
def seile_pruefen(tage_seit,sturm=False,lawine=False,neuschnee_cm=0,vorjahr=False):return vorjahr or sturm or lawine or neuschnee_cm>=30 or tage_seit>=Z['seile_pruefen_alle_tage']
def weigerung(hochtraeger,leiter,moegl,andere_wege=(),geld=True):
    """Der Leiter versucht es der Reihe nach: anderer Weg, mehr Lohn, lassen. moegl: geplante Möglichkeit (P170)."""
    def geht(m,mehr=0):
        a=[E.grenze(p,'normal')-E.gefahr(p,m)+E.zuschlag(p,[leiter],leiter,True)+mehr for p in hochtraeger];return sum(x<Z['hochtraeger_weigern_unter'] for x in a)<len(a)/2     # ab der Hälfte bleiben alle unten, ein Einzelner bleibt allein unten
    if geht(moegl):return 'gehen',moegl
    for m in andere_wege:
        if geht(m):return 'gehen den anderen Weg',m
    if geld and geht(moegl,KR.K['tod']['mehr_lohn']):return 'gehen für doppelten Lohn',moegl
    return 'bleiben unten',None
def abgeben(leiter,aufgaben,leute):
    """Wie viele Aufgaben am Tag er selbst schafft, wer den Rest bekommt und was liegen bleibt."""
    T=Z['abgeben'];selbst=int(T['grund']+T['je_fuehrung']*leiter.k['fuehrung']);gut=sorted((p for p in leute if leiter.v(p)>=schwelle(leiter,T,'vertrauen_ab')),key=lambda p:-leiter.v(p))
    rest=max(0,aufgaben-selbst);an=gut[:rest];return selbst,[p.name for p in an],rest-len(an)
def sauerstoff(p_leiter,leute):
    """leute: Liste (Stunden Steigen mit Flasche, Nächte mit Flasche). Gibt volle Flaschen mit Reserve."""
    T=Z['sauerstoff'];t=sum(s*T['steigen']+n*T['schlaf_stunden']*T['schlaf'] for s,n in leute);return math.ceil(t*(1+KR.reserve(p_leiter))/T['flasche'])

# ---------- Warten und Gipfel (P177)
def gipfelstart(p,vorhersage,tage_hin,tage_uebrig,tage_rest):
    """vorhersage[d]: 'gut','schlecht' oder 'sturm' für heute+d. tage_hin: heute los, Gipfel an Tag tage_hin. tage_rest: Tage, die der ganze Gipfelgang samt Abstieg braucht."""
    T=Z['gipfelstart'];luft=tage_uebrig-tage_rest
    if luft<0:return 'zu spät'
    n=next((T['fenster'][x] for x in('waghalsig','vorsichtig') if x in p.eig),T['fenster']['normal'])+('geduldig' in p.eig)*T['geduldig']+('ungeduldig' in p.eig)*T['ungeduldig'];n=max(1,n)
    if luft<=T['eng_ab_reserve_tage']:n=1                # es wird eng, jetzt reicht der Gipfeltag
    tage=[tage_hin-(1 if n>=2 else 0)+i for i in range(n)]  # ab 2 Tagen zählt der Tag davor mit, ab 3 auch der Abstieg
    v=[vorhersage[d] if d<len(vorhersage) else '?' for d in tage]
    if all(x in('gut','?') for x in v) and v.count('?')<len(v):return 'los'
    return 'los' if luft==0 and 'sturm' not in v else 'warten'
def wie_lange_warten(hoehe,essen_tage,sauerstoff_tage=0,abstieg_gefaehrlicher=False):
    if abstieg_gefaehrlicher:return 'bis es geht'
    t=next(v for h,v in Z['warten'] if hoehe<=h)
    if 7500<hoehe<=8100 and sauerstoff_tage>=2:t=Z['warten_mit_sauerstoff_8000']
    return min(t,essen_tage)
def umkehrzeit(p,dunkel,abstieg_stunden):return math.floor((dunkel-abstieg_stunden*(1+KR.reserve(p)))*2)/2
def zweiter_versuch(leiter,stand,tage_rest,flaschen,leute,frisch=False):
    """frisch: Die nächsten waren nicht mit oben und brauchen keine Pause. leute: (Person, Energie-Obergrenze). Gibt die Leute, mit denen es noch einmal geht, oder []."""
    T=Z['zweiter_versuch'];f=1+KR.reserve(leiter)
    if tage_rest+(0 if frisch else T['ruhe_tage'])>stand.tage or flaschen*f>stand.flaschen:return []
    ok=[p for p,o in leute if o>=T['energie_grenze_ab'] and p.verletzt<=T['verletzt_hoechstens']];return ok if len(ok)>=2 else []
def freie_hand(leiter,fuehrer):return leiter.v(fuehrer)>=schwelle(leiter,Z['freie_hand'],'vertrauen_ab') and fuehrer.k['risiko']>=Z['freie_hand']['risiko_ab']
def haelt_absprache(p,leiter,ziel,stunden_bis_gipfel,rivale=False):
    """Hält er sich an Umkehrzeit und Nachfragen? Bricht er sie, entscheidet danach immer noch P170, ob er sich das traut."""
    if leiter and 'treu' in p.eig and p.naehe.get(leiter.name) in('freund','eng'):return True      # P297
    T=Z['absprache'];b=T['grund']+((p.v(leiter)-50)/T['vertrauen_je'] if leiter else 0)+plus(p,{n:T[n] for n in('diszipliniert','undiszipliniert','verantwortungsbewusst','verantwortungslos','unabhaengig','stur','egoistisch','treu')})
    z=T['ziel'][ziel]+(T['noch_1_stunde'] if stunden_bis_gipfel<=1 else T['noch_2_stunden'] if stunden_bis_gipfel<=2 else 0)+T['ehrgeizig']*('ehrgeizig' in p.eig)+T['rivale']*rivale
    return b>=z
def alleingang(p,ziel,allein,leiter,krank=0,enttaeuscht=False,vorne=None):
    """Geht er ohne Auftrag zum Gipfel? allein: Möglichkeit, so wie er sie einschätzt. vorne: eng, freund, rivale oder None."""
    T=Z['alleingang']
    if p.energie<T['energie_ab'] or krank>=T['krank_unter'] or allein.wetter not in('gut','wind') or E.verboten(p,allein):return False
    if p.eig&{'teamspieler','treu','verantwortungsbewusst'} and vorne!='eng':return False
    if not vorne and not(enttaeuscht and p.eig&{'ehrgeizig','wetteifernd','egoistisch','unabhaengig'}):return False   # es braucht einen Grund
    return E.grenze(p,ziel)-E.gefahr(p,allein)-E.W['abstand']['normal']-T['ohne_auftrag']-max(0,E.zuschlag(p,[leiter],leiter,True))+T['enttaeuscht']*enttaeuscht+(T['vorne'][vorne] if vorne else 0)>0

# ---------- In der Gruppe einen Weg vorschlagen (P179)
def gemeinsam(gruppe,wissen,finde,schaetze):
    """Jeder bringt ein, was er auf seiner Karte findet (finde(p) -> Liste (Art, Felder)). Er erklärt es den anderen, für sie ist es dann eine Stufe
    unsicherer. Danach schätzt jeder jeden Vorschlag selbst (schaetze(p, art, felder) -> Möglichkeit). Gibt Vorschläge, Möglichkeiten je Name, Wissen je Vorschlag."""
    V=[]
    for p in gruppe:
        for art,fe in finde(p):
            if not any(a==art and (art=='zurück' or len(set(map(int,fe))&set(map(int,g)))>.7*len(fe)) for a,g,_ in V):V.append((art,fe,p))
    for art,fe,von in V:
        for p in gruppe:
            if p is von:continue
            for x,y in((wissen[p.name].s,wissen[von.name].s),(wissen[p.name].g,wissen[von.name].g)):
                for f in fe:x[f]=max(x[f],max(0,int(y[f])-1))
    return V,{p.name:[schaetze(p,a,f) for a,f,_ in V] for p in gruppe}

# ---------- Andere Expeditionen (P180)
def darf_mitbenutzen(gefragt,frager,sympathie,bietet=(),rivalen=False,not_=False):
    if not_:return True
    T=Z['teilen'];return T['grund']+(sympathie-50)/T['sympathie_je']+sum(T[b] for b in bietet)+plus(gefragt,{n:T[n] for n in('gesellig','teamspieler','egoistisch','misstrauisch')})+T['rivalen']*rivalen>=0
def wer_zuerst(teams):
    """teams: (Name, übrige Tage, wartet seit Tagen). Wer am wenigsten Zeit hat, geht zuerst, die anderen je einen Tag später."""
    return [n for n,_,_ in sorted(teams,key=lambda t:(t[1],-t[2]))]
STUFE=KR.STUFE
def erste_verloren(p,gipfel,route,verloren,nur_erste):
    """Ein anderes Team war zuerst oben. verloren: 'gipfel' oder 'route', je nachdem, was davon noch nie geschafft war. Gibt (Gipfel, Route) neu. Es gilt P280, also ein Schritt weniger für alle."""
    n=1 if nur_erste else 0;f=lambda z:STUFE[max(0,STUFE.index(z)-n)]
    return (f(gipfel),route) if verloren=='gipfel' else (gipfel,f(route))

# ---------- Schluss (P181)
def zweites_ziel(leiter,stand,tage_noetig,kosten,genehmigt,leute):
    """leute: (Person, Energie-Obergrenze, will)."""
    T=Z['zweites_ziel'];return genehmigt and kosten<=stand.geld and tage_noetig*(1+KR.reserve(leiter))<=stand.tage and sum(o>=T['energie_grenze_ab'] and w for _,o,w in leute)>=T['mindestens']
def macht_noch_mit(p,leiter):
    T=Z['aussteigen'];v=p.v(leiter);return 'geht heim' if v<T['geht_heim'] else 'bleibt unten' if v<T['bleibt_unten'] else 'nicht mit ihm hoch' if v<T['nicht_mit_ihm_hoch'] else 'macht mit'
def kann_heim(p,gehtage,begleitung,essen_tage,geld,reisekosten,krank=0):
    """Heimgehen hängt am Weg. Gibt (ja, Grund)."""
    T=Z['heimgehen'];allein=T['allein_tage_erfahren'] if p.k['ueberleben']>=T['erfahren_ueberleben'] else T['allein_tage']
    if krank>=24 and not begleitung:return False,'krank nicht allein'
    if gehtage>allein and not begleitung:return False,'zu weit allein'
    if essen_tage<gehtage:return False,'zu wenig Essen'
    if geld<reisekosten:return False,'kein Geld für die Reise'
    return True,''
def abbauen(leiter,lager,tage,leute):
    """lager: von oben nach unten (Name, kg, Wert in M, Gefahr, Tage). Gibt, was geholt wird und was bleibt."""
    T=Z['abbau'];gr=E.grenze(leiter,T['ziel']);fit=[p for p in leute if p.energie>=T['energie_ab']];holt,bleibt=[],[]
    for n,kg,wert,gef,t in lager:
        if fit and gef<=gr and t<=tage:
            tage-=t;m=min(kg,T['kg_je_person']*len(fit));holt.append((n,m));kg-=m
        if kg>0:bleibt.append((n,kg))
    return holt,bleibt

# ---------- Gruppen ohne Chef (P182)
def _gewicht(p,gruppe):
    an=[o for o in gruppe if o is not p];return 10*p.k['fuehrung']+(sum(o.v(p) for o in an)/len(an) if an else 50)
def wer_plant(gruppe,idee,hat_lust=True):
    """Wer die Tour vorgeschlagen hat, macht den Plan. Kann oder will er nicht, der mit der besten Führung."""
    if hat_lust and idee.k['fuehrung']>=Z['ohne_chef']['fuehrung_mindestens'] and 'verantwortungslos' not in idee.eig:return idee
    return max(gruppe,key=lambda p:p.k['fuehrung'])
def anfuehrer(gruppe):
    """Ab vier Leuten, wenn einer deutlich vorne liegt. Er bekommt am Berg die 7 Punkte aus P170."""
    T=Z['ohne_chef']
    if len(gruppe)<T['anfuehrer_ab_leuten']:return None
    r=sorted(gruppe,key=lambda p:-_gewicht(p,gruppe));return r[0] if _gewicht(r[0],gruppe)-_gewicht(r[1],gruppe)>=T['anfuehrer_vorsprung'] else None
def plan_einigen(gruppe,plaene,planer,grenzen):
    """plaene: Name -> Liste von Möglichkeiten, der erste ist der Plan, dahinter Änderungen. Gibt (Nummer, wer mitkommt, wer absagt).
    Anders als am Berg zählt nicht das Schnellste, sondern was am nächsten an der Idee bleibt."""
    def ordnen(l):
        r=[copy.copy(m) for m in l]
        for i,m in enumerate(r):m.stunden=i
        return r
    plaene={n:ordnen(l) for n,l in plaene.items()}
    e=E.gruppe_entscheidet(gruppe,plaene,grenzen,'planen',fuehrer=planer,art='freunde',letztes_wort=False);ab=[p.name for p in gruppe if e['haltung'][p.name] in('weigert sich',)]
    return e['plan'],[p.name for p in gruppe if p.name not in ab],ab
def aufgaben_verteilen(gruppe):
    """Route, Wetter und Packen, jeder was er am besten kann. Zu zweit macht man alles zusammen."""
    if len(gruppe)<=2:return {a:[p.name for p in gruppe] for a in('Route','Wetter','Packen')}
    R={};frei=list(gruppe)
    for a,k in(('Route','orientierung'),('Wetter','risiko'),('Packen','ueberleben')):
        p=max(frei or gruppe,key=lambda p:p.k[k]);R[a]=[p.name];frei=[x for x in frei if x is not p]
    return R

# ---------- Plan ändern, ohne das Ziel zu wechseln (P183)
def aenderungen(gipfel,route,hat_andere_route=True):
    """In welcher Reihenfolge ein Plan geändert wird, der so nicht geht."""
    w=KR.route_wechseln(gipfel,route);r=['andere Route zum selben Gipfel'] if hat_andere_route else []
    gleich=['früher los','mehr Reserve','mehr Leute oder stärkere Partner'];t=['anderer Gipfel'] if gipfel==route=='training' else []
    return gleich+r+t+['verschieben']

# ---------- Rückmarsch (P184)
def rueckmarsch(gehtage,rest_kg,verletzt_getragen=0,verletzt_geht=0,tage_bis_bestellt=0,funk=False):
    """Gibt (Träger, Wartetage auf die Träger samt Packen, Gehtage). tage_bis_bestellt: so viele Tage zu früh ist man fertig."""
    T=Z['rueckmarsch'];tr=math.ceil(rest_kg/T['kg_je_traeger'])+T['traeger_fuer_verletzten']*verletzt_getragen
    bote=(0 if funk else gehtage/2)+gehtage*T['traeger_leer_tempo_mal'];warten=max(T['packen_tage'],min(tage_bis_bestellt,bote)) if tr else T['packen_tage']
    m=T['tempo_mal']*(T['verletzter_getragen_tempo_mal'] if verletzt_getragen else T['verletzter_geht_tempo_mal'] if verletzt_geht else 1);return tr,math.ceil(warten),math.ceil(gehtage*m)

def was_jetzt(p,stand,moeglich,verfassung=70,will_heim=False):
    """Das eigene Ziel geht nicht mehr, aber man ist schon da (P183). moeglich: Liste (Name, wie wichtig es ihm ist, Tage, Gefahr, Genehmigung, Geld),
    dazu optional als siebtes der Schritt aus P286: 1 dasselbe Ziel anders, 2 eigenes Ziel in der Nähe, 3 Ziel eines Freundes oder nur zum Spaß. Erst zählt der Schritt, darin das Wichtigste, das sich ausgeht. Gibt (Name, warum der Rest nicht)."""
    T=Z['was_jetzt'];nein=[]
    if will_heim or verfassung<T['verfassung_unter_will_heim']:return 'heim',[('alles','er will nach Hause')]
    for n,z,tage,gef,erlaubt,geld in (m[:6] for m in sorted(moeglich,key=lambda m:(m[6] if len(m)>6 else 1,-STUFE.index(m[1]),m[2]))):
        if not erlaubt:nein.append((n,'keine Genehmigung'))
        elif tage*(1+KR.reserve(p))>stand.tage:nein.append((n,'zu wenig Tage'))
        elif geld>stand.geld:nein.append((n,'zu wenig Geld'))
        elif gef>E.grenze(p,z):nein.append((n,'das ist es ihm nicht wert'))
        elif z=='training' and verfassung<T['nur_so_zum_spass_ab_verfassung']:nein.append((n,'keine Lust mehr'))
        else:return n,nein
    return 'heim',nein
