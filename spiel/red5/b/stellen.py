# In einer KOPIE des Kerns jede Stelle "x.Spieler" (Frage an die Figur) durch __S.P(x.Spieler, Nr) ersetzen,
# damit man sie einzeln abschalten (Umgebung AUS=Nr,Nr) und zählen (gereicht) kann. Aufruf: python3 -I stellen.py <Ordner der Kopie> <Liste.tsv>
import os,re,sys
ziel, liste = sys.argv[1], sys.argv[2]
muster = re.compile(r'(?<![\w.])((?:[A-Za-z_]\w*[?!]?\.)+)Spieler\b(?!\s*=(?!=)|[?.])')
nr=0; aus=[]
for root,_,fs in sorted(os.walk(ziel)):
    if any(s in root for s in ('/obj','/bin','Karriere','Seiten','Szenen','Spielstand','Daten')): continue
    for f in sorted(fs):
        if not f.endswith('.cs') or 'Kindheit' in f: continue
        p=os.path.join(root,f); L=open(p,encoding='utf-8-sig').read().split('\n')
        for i,l in enumerate(L):
            s=l.lstrip()
            if s.startswith('//'): continue
            def ers(m):
                global nr
                if m.group(1) in ('Seitennamen.','Teamart.','Ablage.','Wunschart.','Gemeinschaft.') or '?.' in m.group(1): return m.group(0)
                nr+=1; aus.append((nr,os.path.relpath(p,ziel),i+1,l.strip()[max(0,m.start()-len(l)+len(l.strip())-60):][:170]))
                return f'MountainMaster.Kern.__S.P({m.group(1)}Spieler, {nr})'
            code=l.split(' //')
            code[0]=muster.sub(ers,code[0])
            L[i]=' //'.join(code)
        open(p,'w',encoding='utf-8').write('\n'.join(L))
open(os.path.join(ziel,'__S.cs'),'w').write('''namespace MountainMaster.Kern;
public static class __S { public static readonly System.Collections.Generic.HashSet<int> Aus = new(); public static readonly long[] Wahr = new long[2000];
  public static bool P(bool w, int nr) { if (!w) return false; System.Threading.Interlocked.Increment(ref Wahr[nr]); return !Aus.Contains(nr); } }
''')
open(liste,'w').write('\n'.join('\t'.join(map(str,a)) for a in aus)+'\n')
print(nr)
