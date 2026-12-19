"""Probe zu P87: Wer sich in Hütte, Basislager oder auf dem Campingplatz trifft, mag sich danach etwas mehr oder weniger."""
import json,os,random
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','leute_kennenlernen.json')))['gleichzeitig_dort']
def punkt(a,b):
    a={x.lower() for x in a};b={x.lower() for x in b}
    s=sum(x in a and x in b for x in D['passt_gleich'])+sum((x in a and y in b)or(y in a and x in b) for x,y in D['passt_paar'])
    s-=sum((x in a and y in b)or(y in a and x in b) for x,y in D['gegensatz'])+sum(x in a and x in b for x in D['gegensatz_gleich'])
    return (s>0)-(s<0)
if __name__=='__main__':
    r=random.Random(3);L=[P.kletterer(r,'Westeuropa')[1] for _ in range(1500)];n=[0,0,0]
    for _ in range(40000):n[punkt(*r.sample(L,2))+1]+=1
    print('einen Punkt weniger, nichts, einen mehr in %:',[round(100*x/40000) for x in n])
    assert punkt(['Gesellig'],['Gesellig'])==1 and punkt(['Vorsichtig'],['Waghalsig'])==-1 and punkt(['Stolz'],['Treu'])==0
