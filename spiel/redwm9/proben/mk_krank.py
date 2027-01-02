import json
d=json.load(open('st/leben_1985.json'));d.pop('summe',None);k=d['stand']['karriere'];t=k['heute']
g=k['themen']['leute']['angaben']['gesundheit']
fr=next(x for x in k['fahrten']['liste'] if x[1]=='planung' and 1 in x[6]);wer=[1]+[w for w in fr[6] if w!=1][:2]
for w in wer:
    alt=[x for x in g if x[0]==w]
    e={'bis':t+90,'leiden':[[29,3,t-2,90,1.0]],'dauer':[[16,2]],'herz':0,'kopf':[35.0,t,40.0,t]}
    if alt:alt[0][1].update(e)
    else:g.append([w,e])
g.sort()
json.dump(d,open('st/x_krank.json','w'),ensure_ascii=False);print(t,wer,fr[0])
