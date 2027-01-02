import json
def setze(o,n=[0]):
    if isinstance(o,dict):
        for k in o:
            if k in('karriere_endgueltig','endgueltig','EndgueltigerTod') and isinstance(o[k],bool):o[k]=True;n[0]+=1
            else:setze(o[k],n)
    elif isinstance(o,list):
        for v in o:setze(v,n)
    return n[0]
for st in ['heim','tour_tot']:
    d=json.load(open(f'st/{st}.json'));d.pop('summe',None)
    d['stand']['karriere']['themen']['seiten']['endgueltig']=True
    print(st,setze(d,[0]));json.dump(d,open(f'st/{st}_perma.json','w'),ensure_ascii=False)
