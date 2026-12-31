"""Deutscher Name eines Lagerplatzes -> englischer Name und in beiden Sprachen die Wendung hinter "Lager 2" (KARTEN-S 6).
    "Unter dem House-Kamin"      -> unter dem House-Kamin | Below the House Chimney | below the House Chimney
    "Terrasse am Südostgrat"     -> auf der Terrasse am Südostgrat | Terrace on the southeast ridge | on the terrace on the southeast ridge
Wörter stehen in lagernamen/woerter.txt und eigenschaften.txt. Wort für Wort, weil die Namen alle gleich gebaut sind. Was es nicht kennt, hält es für einen Eigennamen."""
import os,re
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'lagernamen')
HR='(?:Zentral|Mittel|Haupt|(?:Nord|Süd)(?:nord|süd)?(?:ost|west)?|(?:Ost|West)(?:nord|süd)?(?:ost|west)?)'
RI={'nörd':'north','öst':'east','nord':'north','süd':'south','ost':'east','west':'west','zentral':'central ','mittel':'central ','haupt':'main '}
VOR={'am':'an','an':'an','auf':'auf','im':'in','in':'in','unter':'below','über':'above','hinter':'behind','vor':'in front of','zwischen':'between','neben':'beside','bei':'near','beim':'near','nahe':'near','jenseits':'beyond','oberhalb':'above','unterhalb':'below','zum':'to','zur':'to','von':'of','vom':'from','mit':'with','aus':'from','nach':'after','rechts':'right of','links':'left of'}
ZUSATZ={'knapp':'just','oben':'high','unten':'low','mitten':'in the middle','rechts':'to the right','links':'to the left','direkt':'directly','ganz':'right','halb':'half'}
ART={'der','die','das','dem','den','des'};EIN={'ein','eine','einem','einen','einer','eines'}
def lies():
    W={};E={}
    for z in open(os.path.join(H,'woerter.txt'),encoding='utf8'):
        if z.strip() and z[0]!='#':w,g,e,a,b,c=z.rstrip('\n').split('|');W[w]=(g,e,a,b,c)
    for z in open(os.path.join(H,'eigenschaften.txt'),encoding='utf8'):
        if z.strip() and z[0]!='#':w,e=z.rstrip('\n').split('|');E[w]=e
    N={}
    if os.path.exists(os.path.join(H,'eigennamen.txt')):
        for z in open(os.path.join(H,'eigennamen.txt'),encoding='utf8'):
            if z.strip() and z[0]!='#':q=z.rstrip('\n').split('|');N[q[0]]=q[1:]      # Name | Geschlecht | englisch | auf,in,an,bei | on,at,in,by,near
    return W,E,N
W,E,N=lies()
def himmel(s):
    s=s.lower();o=''
    while s:
        k=next((k for k in RI if s.startswith(k)),None)
        if not k:return o
        o+=('-' if o in('north','south','east','west') and s[len(k):] and RI[k] in('north','south') else '')+RI[k];s=s[len(k):]
    return o.strip()
def himmel_vorn(v):
    m=re.match('^(Nord|Süd|Ost|West)-?(?=[A-Z])',v) or re.match('^(Süd)(?=gasherbrum)',v)
    return himmel(m.group(1)).title()+' '+v[m.end():].title() if m else v
def _wort(w):
    if w in W:return W[w]
    m=re.fullmatch('('+HR+')([a-zäöü]+)',w)
    if m and m.group(2) in W:g,e,a,b,c=W[m.group(2)];return g,himmel(m.group(1))+' '+e,a,b,c
def wort(w):
    """(Geschlecht, englisch, wo, engl. an, engl. in) oder None"""
    r=_wort(w)
    if r:return r
    if w in N and len(N[w])>1:return tuple(N[w])
    for e in ('es','s','e','en','n'):
        if w.endswith(e) and len(w)>len(e)+2 and _wort(w[:-len(e)]):return _wort(w[:-len(e)])
    if '-' in w:                                     # Abruzzi-Gletscher, House-Kamin
        v,h=w.rsplit('-',1);r=wort(h)
        if r:v=N.get(v,[None,None])[-1 if len(N.get(v,[]))==1 else 1] if v in N else himmel(v) if re.fullmatch(HR,v) else re.sub(r'^(Upper|Lower|South|North|East|West|Grand|Santa)-','\\1 ',himmel_vorn(v));e=r[1].lstrip('=');return r[0],v+' '+(' '.join(x[:1].upper()+x[1:] for x in e.split())),r[2],r[3],r[4]
    m=re.fullmatch('([A-ZÄÖÜ][a-zäöü]+?)(gletscher)s?',w)
    if m:return 'm',eigen(m.group(1))+' Glacier','auf','on','on'
def eigen(w):
    if w in N:return N[w][0] if len(N[w])==1 else N[w][1]
    return w
def eigenschaft(w):
    for e in ('en','er','es','em','e',''):
        s=w[:len(w)-len(e)] if e else w
        if w.endswith(e) and s in E:return E[s]
        if w.endswith(e) and s[:1].lower()+s[1:] in E:return E[s[:1].lower()+s[1:]]
    return None
def mehrwort(T,i):
    """längster Eigenname aus mehreren Wörtern ab i"""
    for n in range(min(6,len(T)-i),0,-1):
        q=' '.join(T[i:i+n])
        if q in N:return n,N[q]
    return 0,None
FEHLT=set()
def englisch(de,wendung=True):
    T=re.findall(r'„[^“]*“|,|[^\s,]+',de);aus=[];i=0;prep=None;zuletzt=None      # zuletzt: war gerade ein Hauptwort da?
    kopf=None
    while i<len(T):
        w=T[i];k=w.lower() if i==0 else w
        if w==',':aus.append(',');i+=1;prep=None;continue
        if re.fullmatch(r'[\d.]+',w):aus.append(w);i+=1;continue
        if re.fullmatch(r'\d\.',w):aus.append(w);i+=1;continue
        if k in('und','oder'):
            aus.append({'und':'and','oder':'or'}[k]);i+=1
            if i<len(T) and T[i] in ART|EIN:i=gruppe(T,i,aus,'',False)
            elif i<len(T) and prep and T[i] not in VOR and wort(T[i]):i=gruppe(T,i,aus,'',True)
            continue
        if k in ZUSATZ and i+1<len(T) and T[i+1] in VOR:
            aus.append(ZUSATZ[k]);i+=1;continue
        r=re.fullmatch(r'(nördlich|südlich|östlich|westlich|nordwestlich|nordöstlich|südwestlich|südöstlich)',k)
        if r and i+1<len(T) and (T[i+1] in ART|EIN|{'von','am','unter','vom'}):
            aus.append(himmel(k[:-4])+(' of' if T[i+1] not in('am','unter') else ''));i+=1+(T[i+1]=='von')
            if i<len(T) and T[i] not in ART|EIN|set(VOR):aus.append('')
            prep='von';prepweg=True
            if T[i] in VOR:prep=None
            else:
                i=gruppe(T,i,aus,None,False)
            prep=None;continue
        if k in VOR:
            p=VOR[k];art=k in('am','im','beim','zum','zur','vom');i+=1;i+=i<len(T) and k in('oberhalb','unterhalb','jenseits') and T[i]=='von'
            prep=p;i=gruppe(T,i,aus,p,art);continue
        if k in ART|EIN:                            # Wesfall
            i=gruppe(T,i,aus,'of' if aus else None,False);continue
        i=gruppe(T,i,aus,None,False)
    s=' '.join(x for x in aus if x);s=re.sub(r' ,',',',s);return re.sub(r'\s+',' ',s).strip()
def gruppe(T,i,aus,p,art):
    """Verhältniswort, Artikel, Eigenschaften, Hauptwort"""
    a='the' if art else ''
    if i<len(T) and T[i].lower() in ART|EIN and not(T[i][0].isupper() and i>0 and T[i] in('Das','Der','Die')):a='a' if T[i].lower() in EIN else 'the';i+=1
    eg=[];pl=False
    while i<len(T):
        n,q=mehrwort(T,i)
        if n:break
        if T[i][0].islower() or (T[i]!=T[-1] and eigenschaft(T[i]) and not wort(T[i])):
            e=eigenschaft(T[i])
            if e is None:
                if T[i] in VOR or T[i]==',' or T[i] in('und',):break
                FEHLT.add(T[i]);e=T[i]
            eg.append(e);i+=1
        else:break
    if i>=len(T):aus.append(' '.join(x for x in((p or ''),a,*eg) if x));return i
    n,q=mehrwort(T,i)
    if n and len(q)>1:g,en,wo,ean,ein=q;eig=True;i+=n
    elif n:en=q[0];g=None;ean='at';ein='in';eig=True;i+=n;a=''
    else:
        r=wort(T[i]) if T[i] not in VOR and T[i]!=',' else None
        if r:g,en,wo,ean,ein=r;eig=False;i+=1
        elif T[i] in VOR or T[i]==',' :aus.append(' '.join(x for x in((p or ''),a,*eg) if x));return i
        else:
            L=[]
            while i<len(T) and T[i] not in VOR and T[i] not in ART|EIN and T[i] not in(',','und') and not(L and wort(T[i])):L.append(eigen(T[i]));i+=1
            en=' '.join(L);g=None;ean='at';ein='in';eig=True;a=''
    if en.startswith('the '):en=en[4:];a='the'
    ohne=en[:1]=='=';en=en.lstrip('=')
    if ohne:a=''
    if not a and not ohne and p and g in('m','f','n') and en not in OHNE and not(eg and eg[0]=='half'):a='the' if p in('between','of','from') or aus and aus[-1]=='and' or eig else 'a'
    if g=='-':a=''
    if g=='p' and a=='a':a=''
    v={None:'','an':ean,'in':ein,'auf':'on' if ean!='at' or a!='' and wort_auf(en) else ean}.get(p,p)
    if a=='a' and re.match('[aeiouAEIO]|S-',(eg+[en])[0]):a='an'
    aus.append(' '.join(x for x in(v,a,*eg,en) if x));return i
OHNE={'snow','ice','rock','granite','climbing','north','south','east','west','northwest','northeast','southwest','southeast'}
def wort_auf(en):return not re.search(r'(foot|edge|col|Col|saddle|pass|Pass|site|campsite|end|start|summit|spot)s?$',en)
VORAN=re.compile(r'(?i)^(?:(?:knapp|oben|unten|mitten|links|rechts|direkt|ganz) )?(?:am|an|auf|im|in|unter|über|hinter|vor|zwischen|neben|bei|beim|nahe|jenseits|oberhalb|unterhalb|nach|(?:rechts|links) de[sr]|(?:nord|nörd|süd|ost|west|öst)[a-zöü]*lich)\b')
def gross(s):return s[:1].upper()+s[1:]
def klein(s):return s[:1].lower()+s[1:]
def beugen(w):
    """Eigenschaftswort im Wemfall hinter dem Artikel"""
    return re.sub(r'(?:er|es|e)$','en',w)
def wendung_de(name):
    if VORAN.match(name):return klein(name)
    m=re.match(r'^(?:Vorgeschobenes )?Basislager (.*)$',name)
    if m and VORAN.match(m.group(1)):return m.group(1)
    if re.match(r'(Camp|Campamento|Campo|Camping) ',name) or re.search(r' (Camp|Campground)$',name):return 'im '+name
    T=name.split(' ')
    if T[0] in('Vorgeschobenes','Basislager') :
        rest=re.sub('^(Vorgeschobenes )?Basislager ?','',name);return 'im '+('vorgeschobenen ' if T[0][0]=='V' else '')+'Basislager'+(' '+rest if rest else '')
    for n in range(len(T),0,-1):
        q=' '.join(T[:n])
        if q in N and len(N[q])>1:return praep(N[q][0],N[q][2])+name if N[q][0]!='-' else N[q][2]+' '+name
    j=0
    while j<len(T)-1 and eigenschaft(T[j]) and not wort(T[j]):j+=1
    r=wort(T[j].rstrip(','))
    if r:
        t=[beugen(x) for x in T[:j]]
        if t and j and not re.search('-',T[j]):t[0]=klein(t[0])
        return praep(r[0],r[2])+' '.join(t+T[j:])
    return 'bei '+name
def praep(g,wo):
    if wo=='bei' and g in 'mn':return 'beim '
    if wo in('an','in') and g in 'mn':return {'an':'am ','in':'im '}[wo]
    return wo+' '+{'m':'dem ','n':'dem ','f':'der ','p':'den '}[g]
def beides(name):
    """(englischer Name, Wendung deutsch, Wendung englisch)"""
    m=re.match(r'^(.*), ([\d.]+) m$',name);h=''
    if m:name,h=m.groups()
    b=re.match(r'^(Vorgeschobenes )?Basislager(?: (.*))?$',name)
    if b:
        r=b.group(2) or '';vb='Advanced Base Camp' if b.group(1) else 'Base Camp'
        if r and VORAN.match(r):en=vb+' '+englisch(r);we=englisch(r)
        else:e=englisch(r) if r else '';en=(e+' '+vb).strip();we='at '+(en if r else 'the '+en)
    else:
        e=englisch(name);w=wendung_de(name)
        if VORAN.match(name):en=gross(e);we=e
        else:we=englisch(w) if w!='bei '+name else 'at '+e;en=gross(e)
    en=en.replace('=','');we=we.replace('=','')
    wd=wendung_de(name)
    if name.startswith('Das '):wd='auf dem '+name[4:]
    if h:he=h.replace('.',',');en+=', '+he+' m';wd+=' auf '+h+' m';we+=' at '+he+' m'
    return en,wd,we
if __name__=='__main__':
    import sys
    for n in sys.argv[1:]:print(n,'|',' | '.join(beides(n)))
