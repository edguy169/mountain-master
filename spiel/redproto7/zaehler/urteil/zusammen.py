import collections,json
F={}
for art in ['knopf','expedition','abenteuer','szenen','kindheit','marsch']:
    import os
    rows=open(f'/tmp/v/{art}.tsv',encoding='utf-8').read().split('\n')+(open(f'/tmp/v/x_{art}.tsv',encoding='utf-8').read().split('\n')[1:] if os.path.exists(f'/tmp/v/x_{art}.tsv') else [])
    for z in rows[1:]:
        p=z.split('\t')
        if len(p)<12: continue
        e=F.setdefault(p[0],{'n':[0]*9,'wo':'','bsp':'','arten':set(),'err':''})
        v=[int(x or 0) for x in p[1:10]]
        e['n']=[a+b for a,b in zip(e['n'],v)]
        if not e['wo'] or (v[3]+v[4]+v[2]>0 and not e['bsp']): e['wo'],e['bsp']=p[10],p[11]
        if len(p)>12 and p[12] and not e['err']: e['err']=p[12]
        if v[0]>0: e['arten'].add(art)
