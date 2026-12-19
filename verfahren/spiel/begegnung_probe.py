"""Probe zu P87: Wer sich in Hütte, Basislager oder auf dem Campingplatz trifft, mag sich danach etwas mehr oder weniger."""
import json,os,random
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','leute_kennenlernen.json')))['gleichzeitig_dort']
def punkt(a,b):
    a={x.lower() for x in a};b={x.lower() for x in b}
    s=sum(x in a and x in b for x in D['passt_gleich'])+sum((x in a and y in b)or(y in a and x in b) for x,y in D['passt_paar'])
    s-=sum((x in a and y in b)or(y in a and x in b) for x,y in D['gegensatz'])+sum(x in a and x in b for x in D['gegensatz_gleich'])
    return 'gegensatz' if s<0 else 'weder_noch' if s==0 else 'passt_einfach' if s==1 else 'passt_mehrfach'
def sympathie(art,abende,start=50):
    p=abende//D['abende_je_punkt'][art];g=D['grenze_sympathie'][art]
    return min(start,max(g,start-p)) if art=='gegensatz' else max(start,min(g,start+p))
if __name__=='__main__':
    r=random.Random(3);L=[P.kletterer(r,'Westeuropa')[1] for _ in range(1500)];n={}
    for _ in range(40000):a=punkt(*r.sample(L,2));n[a]=n.get(a,0)+1
    print({a:round(100*x/40000) for a,x in n.items()})
    for a in D['abende_je_punkt']:print('%-15s'%a,{t:sympathie(a,t) for t in(1,3,7,14,30,60)})
    assert punkt(['Gesellig'],['Gesellig'])=='passt_einfach' and punkt(['Vorsichtig'],['Waghalsig'])=='gegensatz' and punkt(['Stolz'],['Treu'])=='weder_noch'
    assert sympathie('weder_noch',60)==55 and sympathie('gegensatz',90)==40 and sympathie('weder_noch',60,65)==65 and sympathie('gegensatz',9,30)==30
