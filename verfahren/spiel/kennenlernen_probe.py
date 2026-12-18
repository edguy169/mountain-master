"""Probe zum Kennenlernen des Spielers (P198): wie viele Treffen, wie oft wird etwas daraus."""
import json,random,pathlib,statistics as st
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/kennenlernen.json').read_text())
def treffen(passung,gefaellt,r):
    p=min(.95,max(.05,D['treffen_gut'][passung]+(D['unternehmung_gefaellt'] if gefaellt>0 else D['unternehmung_gefaellt_nicht'] if gefaellt<0 else 0)))
    if r.random()<p:return D['sympathie']['gut']
    return D['sympathie']['schlecht' if r.random()<D['rest_geht_schief'] else 'geht_so']
def geschichte(passung,gefaellt,r,start=50):
    s=start
    for n in range(1,D['hoechstens_treffen']+1):
        s+=treffen(passung,gefaellt,r)
        if s>=D['paar_ab_sympathie']:return True,n
        if s<D['vorbei_unter_sympathie']:return False,n
    return False,D['hoechstens_treffen']
if __name__=='__main__':
    r=random.Random(2)
    for wer,start in(('von außerhalb',50),('befreundeter Kletterer',60)):
        for p in('passt','weder_noch','gegensatz'):
            for g in(1,0,-1):
                e=[geschichte(p,g,r,start) for _ in range(20000)]
                ja=[n for o,n in e if o]
                print(wer,p,{1:'mag es',0:'egal',-1:'mag es nicht'}[g],'| wird etwas',round(100*len(ja)/len(e)),'% | Treffen',st.median(ja))
    for w in(45,30,15):print(w,'Wochen zuhause:',round(w*D['begegnung_je_woche_zuhause'],1),'Begegnungen im Jahr')
