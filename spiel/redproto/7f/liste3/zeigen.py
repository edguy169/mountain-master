# python3 zeigen.py <Ordner> [<Ordner> ...]  zeigt die zu lesenden Zeilen: nr Datei:Zeile Klasse(kleiner/gleich/größer) Stück
import sys
exec(open('ordnen.py').read())
alt=None
for i in range(n):
    f,z=V[i][0].split(':'); 
    if f.split('/')[0] not in sys.argv[1:] or K[i] not in ('immer gleich','Grenze getroffen','ohne Messung'): continue
    if f!=alt: print('##',f); alt=f
    u=V[i][4]; a=V[i][3]
    p=u.find(a[:60]); s=max(0,p-40) if p>0 else 0
    t=u[s:s+max(100,min(len(a)+50,150))]
    m={'immer gleich':'I','Grenze getroffen':'G','ohne Messung':'O'}[K[i]]
    print(f"{i} :{z} {m}{'' if m=='O' else f'{kl[i]}/{gl[i]}/{gr[i]}'} [{a[:60]}] {u[s:s+70] if m=='O' or len(a)<14 else ''}")
