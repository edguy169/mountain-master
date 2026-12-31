import glob,collections,csv,re
exec(open('ordnen.py').read())
def ist(x,*s): return x['stelle'] in s
V_GROESSE=['Leiten/Expedition.cs:228','Leiten/Expedition.cs:345','Leiten/Expedition.cs:369','Leiten/Expedition.cs:379','Leiten/ExpeditionZelt.cs:14','Leiten/ExpeditionRollen.cs:19','Leiten/ExpeditionGrund.cs:76']
def urteil(x):
    s=x['stelle']; f,z=s.rsplit(':',1); z=int(z)
    if f in('Leiten/Marsch.cs',) or f=='Leiten/SpielkernExpedition.cs' and 68<=z<=100: return 'Fund','F13: wird vom Spiel nie gestartet'
    if f=='Leiten/Gruppenplan.cs': return 'Fund','F17: wird vom Spiel nie gestartet'
    if s=='Leiten/SpielkernExpedition.cs:48': return 'Fund','F18: wird vom Spiel nie aufgerufen'
    if s=='Szenen/Beobachter.cs:163': return 'Verdacht','V1: Filter auf Lebende ist mit "|| true" ausgeschaltet'
    if s in V_GROESSE and 'Leute' in x['quelle']: return 'Verdacht','V2: Tote und Heimgegangene zählen zur Teamgröße'
    if s in('Entscheiden/SpielkernEntscheiden.cs:63','Notfall/BergtourSuche.cs:68'): return 'Verdacht','V3: Sachen der Toten zählen für die Lebenden mit'
    if s in('Leiten/SpielkernExpedition.cs:138','Leiten/SpielkernExpedition.cs:139'): return 'Verdacht','V4: ein Toter kann als Anführer gelten'
    k=x['klasse']
    if k=='nicht messbar': return 'Verdacht','nicht messbar'
    if k=='nie ausgeführt': return 'Verdacht','in keinem Lauf erreicht'
    if k in('LESEN','gefiltert, mit Toten/Fernen erreicht'): return 'stimmt','mit Toten oder Entfernten gelaufen und gelesen'
    if x['filter']=='Quelle schon gefiltert': return 'stimmt','Quelle lässt Tote weg, so auch im Lauf'
    if k=='nur leer erreicht': return 'Verdacht','nur leer gefüttert, nie mit Toten'
    return 'Verdacht','gelaufen, aber nie mit Toten, Entfernten oder Leeren'
C=collections.Counter(); G=collections.Counter()
with open('ergebnis.tsv','w') as o:
    o.write('nr\tstelle\tsorte\tquelle\twie\taufrufe\tleer\ttot\tfort\tergebnis\tgrund\ttext\n')
    for x in L:
        u,g=urteil(x); C[u]+=1; G[(u,g)]+=1
        o.write('\t'.join(map(str,[x['nr'],x['stelle'],x['sorte'],x['quelle'],x['wie'],x['aufrufe'],x['leer'],x['tot'],x['fort'],u,g,x['text']]))+'\n')
print(len(L),C)
for k,v in sorted(G.items()): print(v,k)
