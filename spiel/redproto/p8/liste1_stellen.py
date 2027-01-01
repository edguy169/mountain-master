#!/usr/bin/env python3
"""Liste 1, Teil A: jede Stelle im Programm, die eine Zahl zum Anzeigen baut (ohne Karriere und Kindheit).
Aufruf: liste1_stellen.py [Wurzel]  ->  TSV: kennung, datei, zeile, aufruf, argumente, umgebung"""
import re,sys,os,glob,collections
ROOT=sys.argv[1] if len(sys.argv)>1 else '.'
KERN=os.path.join(ROOT,'spiel/kern')
RAUS=('Karriere','Kindheit','SpielwerteEigene','SpielwerteSchluss','/obj/','/bin/','Seiten/Formate.cs')
AUFRUF=re.compile(r'''(?<![A-Za-z_])(
   (?:Fmt|F|f|_fmt|fmt|Formate)\.(?:Meter|Strecke|Temperatur|Grad|Gewicht|Zahl|Uhr|Km|TagMonatJahr|TagMonat|MonatJahr|Monat|VonBis|Wochentag|Tag)
 | Erzaehler\.Uhr | Uhr | Tage | Dauer | Schrittdauer | Spanne
 )\(''',re.X)
NUMTEXT=re.compile(r'(?:T|HoleIn|Hole|TextRef\.Von)\((?:[a-z]+, )?(?:[^()]*?\?[^()]*?:\s*)?"[^"]+"[^;{}]{0,40}?,\s*\("(zahl|km|kg|tage|tag|stunden|uhr|hoehe|strecke|laenge|ganz|gewicht|braucht|kann|von|bis|frei|haken|nr|grad|betrag|zeit|jahr|alter|naechte|wert|name)",')
ROH=re.compile(r'\.ToString\((?:Fest|System\.Globalization[^)]*|CultureInfo\.InvariantCulture)?\)|\$"\{')
def klammer(s,i):
    n=0
    for j in range(i,len(s)):
        if s[j]=='(':n+=1
        elif s[j]==')':
            n-=1
            if n==0:return s[i+1:j]
    return s[i+1:]
def stellen():
    out=[]
    for p in sorted(glob.glob(KERN+'/**/*.cs',recursive=True)):
        rel=os.path.relpath(p,KERN)
        if any(x in '/'+rel for x in RAUS): continue
        anzeige=rel.startswith(('Seiten','Szenen')) or rel.endswith(('erzaehler.cs','texte.cs','Tourbericht.cs'))
        for nr,z in enumerate(open(p,encoding='utf-8'),1):
            if z.lstrip().startswith('//'): continue
            ko=collections.Counter()
            treffer=[]
            for m in AUFRUF.finditer(z):
                name=m.group(1)
                # Rechenfunktionen, die zufällig so heißen, und Definitionen
                if name in('Dauer','Schrittdauer','Uhr','Tage','Spanne') and (not anzeige or re.search(r'(string|TextRef\??|int|double)\s*$',z[:m.start()])): continue
                treffer.append((m.start(),name,klammer(z,m.end()-1),m.start()))
            if anzeige:
                for m in NUMTEXT.finditer(z):
                    treffer.append((m.start(),'Text mit '+m.group(1),klammer(z,z.index('(',m.start())),m.start()))
                for m in ROH.finditer(z):
                    if rel.startswith('Seiten'):
                        treffer.append((m.start(),'Zahl ohne Format',z[max(0,m.start()-60):m.end()],m.start()))
            for pos,name,arg,_ in sorted(treffer):
                ko[name]+=1
                out.append((f'{rel}:{nr}:{name}#{ko[name]}',rel,nr,name,arg.strip().replace('\t',' ')[:160],z[max(0,pos-90):pos].strip().replace('\t',' ')))
    return out
if __name__=='__main__':
    r=stellen()
    for x in r: print('\t'.join(map(str,x)))
    print(len(r),file=sys.stderr)
