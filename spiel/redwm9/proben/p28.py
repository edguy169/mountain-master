from plan import *
def lage(k):
    w=k.werte.get('expedition') or {}
    t=[(l['name'],l.get('zustand')) for g in w.get('gruppen',[]) for l in g['leute']]
    return w.get('leiste',{}).get('datum'),json.dumps(w.get('gruppen'),ensure_ascii=False)[:0],t
k=lade('tour')
k.send('knopf',seite='karriere_reise',id='zum_berg');print(k.seite)
k.send('los',seite='packliste');print(k.seite);w=k.auf()
def leute():
    w=k.werte['expedition'];return [l for g in w['gruppen'] for l in g['leute']]
print(json.dumps(leute(),ensure_ascii=False)[:500])
vorher=None
for i in range(70):
    k.log.clear()
    if k.seite=='karriere_frage':
        zu_fragen(k);k.auf();continue
    k.send('vorspulen',seite='expedition',wie='ereignis')
    if k.seite!='expedition':
        if k.seite=='karriere_frage':continue
        print('Seite',k.seite);break
    w=k.auf()
    z=[(l.get('name'),l.get('text')) for l in leute()]
    s=str(z)
    if s!=vorher:
        vorher=s;d=w['leiste']['datum'];print(i,d,z)
        print('   heute:',w['heute'],'| abend:',w['abend'],'| jetzt:',[(j['titel'],j['grund'][:80]) for j in w['jetzt']])
        print('   arten:',[(n['seite'],n['art']) for n in k.log if n['art']!='werte'][:12])
        if 'dead' in s:
            json.dump(w,open('/tmp/r9wm/tot.json','w'),ensure_ascii=False)
            speichern(k,'tour_tot');break
