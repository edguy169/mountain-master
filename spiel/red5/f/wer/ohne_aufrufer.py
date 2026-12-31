import re,glob
files={f:open(f,encoding='utf-8-sig').read() for f in glob.glob('kern/**/*.cs',recursive=True) if '/bin/' not in f and '/obj/' not in f}
# alle public Methoden und Eigenschaften in Spielkern-Teilklassen
namen={}
for f,s in files.items():
    if 'partial class Spielkern' not in s and 'class Spielkern' not in s: continue
    for i,z in enumerate(s.split('\n'),1):
        m=re.match(r'\s{4}public (?:static )?(?:[\w<>\[\]\(\), \?\.]+?) (\w+)(\(|\s*=>|\s*\{)',z)
        if m and m[1]!='Spielkern': namen.setdefault(m[1],f'{f}:{i}')
def kommentarlos(s): return re.sub(r'//[^\n]*','',s)
code={f:kommentarlos(s) for f,s in files.items()}
nie=[]
for n,wo in namen.items():
    zahl=sum(len(re.findall(r'(?<![\w])'+n+r'(?![\w])',s)) for s in code.values())
    if zahl<=1: nie.append((wo,n))
print(len(namen),'Namen,',len(nie),'ohne Aufrufer')
for wo,n in sorted(nie): print(wo,n)
