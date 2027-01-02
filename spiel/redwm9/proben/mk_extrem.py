import json,copy
d=json.load(open('st/leben_2005.json'));d.pop('summe',None)
def sp(x,n): json.dump(x,open(f'st/{n}.json','w'),ensure_ascii=False)
x=copy.deepcopy(d);l=x['stand']['kletterer']['liste']
for p in l:
    p['vor']=p['vor']+'-Maximiliane';p['nach']=p['nach']+'-Wolkensteiner-Hohenfels'
t=json.dumps(x,ensure_ascii=False).replace('"name": "Toni Berger"','"name": "Toni-Maximiliane Berger-Wolkensteiner-Hohenfels"')
sp(json.loads(t),'x_lang')
for name,betrag in [('x_schulden',-9876543),('x_reich',987654321)]:
    x=copy.deepcopy(d);st=x['stand']['karriere']['themen']['geld']['angaben']
    def geh(o):
        if isinstance(o,dict):
            if 'stand' in o and isinstance(o['stand'],list):
                for e in o['stand']:
                    if e[0]==1:print('vorher',e[1]['k'][:4]);e[1]['k'][0]=betrag;return True
            return any(geh(v) for v in o.values())
        if isinstance(o,list):return any(geh(v) for v in o)
        return False
    print(geh(st));sp(x,name)
