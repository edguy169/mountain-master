"""Zählt Auffälligkeiten in den englischen Spieltexten. Nur zum Prüfen, nie als Vorlage beim Schreiben.
python3 spiel/texte_zaehlen.py [Datei ...] [--zeig N]   Ohne Datei alle *.en.json in spiel/texte. --zeig gibt je Art N Beispiele aus.
Ein Treffer ist ein Hinweis zum Ansehen, kein Urteil. Null Treffer heißt nicht, dass ein Text gut ist."""
import collections,json,pathlib,random,re,sys
ORDNER=pathlib.Path(__file__).parent/'texte'
def lies(datei):
    a=[]
    def g(k,v,z):
        if isinstance(v,str): a.append((k,v,z))
        elif isinstance(v,dict):
            if 'text' in v: g(k,v['text'],{x:y for x,y in v.items() if x!='text'})
            else: [g(k,y,z) for y in v.values()]
        elif isinstance(v,list): [g(k,y,z) for y in v]
    for k,v in json.loads(pathlib.Path(datei).read_text(encoding='utf-8-sig')).items():
        if not k.startswith('_'): g(k,v,{})
    return [x for x in a if len(x[1].split())>=6]
def saetze(t): return [s for s in re.split(r'(?<=[.!?])\s+',t.strip()) if s]
def w(s): return len(s.split())
R=lambda m,f=0:(lambda t,s:re.search(m,t,f))
DING=r"(wall|wind|mountain|glacier|ice|snow|rock|rope|cold|storm|sea|river|desert|sky|water|weather|night|stove|tent|crack|legs?|hands?|feet|body|head|knees?|frost|sun|summit|ridge|holds?|stone)"
TUT=r"(wants?|decides?|asks?|answers?|knows?|thinks?|remembers?|forgets?|agrees?|cares?|breathes?|listens?|notices?|noticed|understands?|understood|laughs?|speaks?|lets? go|keeps? its|given? (up|notice)|gives notice|goes on as if|had enough)"
ARTEN={
'01 kurzer Schlusssatz (bis 7 Wörter)':lambda t,s:len(s)>1 and w(s[-1])<=7,
'02 Schlusssatz kommentiert (That/This/It is, And, Now, Nobody ...)':lambda t,s:len(s)>1 and re.match(r"(That|This|It|And|But|Now|Not|Nothing|Nobody|So)\b",s[-1]),
'03 angehängtes ", and ..." am Ende':R(r", and (it|that|you|so|nobody|not|they|he|she|the|now|{wer})\b[^,.]{3,60}[.]$"),
'04 erst verneint, dann behauptet':R(r"\b(not|n't|no longer)\b[^.]{0,60}(, (but|it|you|that|only)\b|\. (It|That|This|You) (is|was|are))"),
'05 Vergleich':R(r"\bas (if|though)\b|\blike (a|an|the|some|two|glass|sand|sugar|paper)\b|\bas \w+ as (a|an|the|your)\b"),
'06 Dreierreihe':R(r"\b[\w' {}]+, [\w' {}]+,? and [\w' {}]+"),
'07 Ding oder Körperteil denkt, will, merkt':R(rf"\b{DING}\b( \w+)? {TUT}\b",re.I),
'08 nobody, somebody, something, nothing':R(r"\b(nobody|somebody|someone|something|nothing|no one)\b",re.I),
'09 Lebensweisheit':lambda t,s:any(re.search(r"\b(always|never|everybody|the (best|worst|hardest) (thing|part|work)|is (cheaper|better|worse|more) than|that is (what|how|why|the (whole|best|worst|only)))\b",x,re.I) for x in s),
'10 Mini-Sätze hintereinander':lambda t,s:any(w(a)<=4 and w(b)<=4 for a,b in zip(s,s[1:])),
'11 Gedankenstrich, Semikolon':R(r"[—–;]"),
}
def bericht(datei,zeig=0):
    a=lies(datei); n=len(a)
    if not n: return
    je=[{k for k,f in ARTEN.items() if f(t,saetze(t))} for _,t,_ in a]; print(f'\n## {pathlib.Path(datei).name}, {n} Texte')
    for k in ARTEN:
        h=[x for x,j in zip(a,je) if k in j]; print(f'{len(h):5} {100*len(h)/n:3.0f} %  {k}')
        for x in random.Random(1).sample(h,min(zeig,len(h))): print('          ',x[0],'|',x[1])
    print(f"      {100*sum(1 for j in je if j)/n:3.0f} %  mindestens ein Treffer"); print(f"      {100*sum(1 for _,t,_ in a if re.search(r'{(?!wer|wen)',t))/n:3.0f} %  nennen etwas, das nur das Spiel weiß (Ort, Uhrzeit, Zahl)")
    print(f"      {100*sum(1 for _,t,_ in a if re.match(r'(You|{wer})',t))/n:3.0f} %  fangen mit You oder dem Namen an"); z=collections.Counter(len(saetze(t)) for _,t,_ in a); print('       Sätze je Text: '+', '.join(f'{k} Satz {100*v/n:.0f} %' for k,v in sorted(z.items())))
if __name__=='__main__':
    arg=sys.argv[1:]; zeig=0
    if '--zeig' in arg: i=arg.index('--zeig'); zeig=int(arg[i+1]); del arg[i:i+2]
    for d in arg or sorted(ORDNER.glob('*.en.json')): bericht(d,zeig)
