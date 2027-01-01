"""Prüfer 9: liest aus dem Programm, welche Seiten und welche Auswahlen es gibt (Grundlage der Listen)."""
import re,glob,os,json
SPIEL=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def namen():
    t=open(SPIEL+'/kern/Seiten/SeitenHilfe.cs').read()
    return dict(re.findall(r'(\w+) = "([a-z0-9_]+)"',t.split('Ueber')[0]+t.split('class SeitenHilfe')[0]))
def seiten():
    t=open(SPIEL+'/kern/Seiten/Seitenliste.cs').read();return re.findall(r'new (\w+)Seite\(k\)',t)
def auswahlen():
    N=namen();aus={};mitmenue=set()
    for f in glob.glob(SPIEL+'/kern/**/*.cs',recursive=True):
        t=open(f).read()
        teile=re.split(r'(?=class \w+Seite\b)',t)
        for teil in teile:
            m=re.match(r'class (\w+)Seite\b',teil)
            if not m:continue
            seite=None
            b=re.search(r'Seitennamen\.(\w+)',teil)
            if b:seite=N.get(b.group(1),b.group(1).lower())
            else:seite=m.group(1).lower()
            a=aus.setdefault(seite,{})
            for art,name,text in re.findall(r'(Auswahl|Entscheidung)\("([a-z_0-9]+)",\s*"((?:[^"\\]|\\.)*)"',teil):a[name]=(art,text,os.path.basename(f))
            if 'MitMenue()' in teil:a['menue']=('Auswahl','Zeichen oben rechts',os.path.basename(f))
    return aus
if __name__=='__main__':
    s=seiten();a=auswahlen();print(len(s),s);print(len(a),sum(len(v) for v in a.values()))
    for k,v in a.items():print(k,list(v))
