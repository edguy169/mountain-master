"""Kurzausgabe je Szene aus den Nachrichten des Kerns, wird mit exec in treiber.py geladen."""
def letzte(seite=None):
    l=open(G['verz']+'/kern.jsonl').read().splitlines()
    for z in reversed(l):
        m=json.loads(z)
        if m['art'] in('werte',) and (seite is None or m['seite']==seite):return m
def kurz():
    """Die letzte Werte-Nachricht in wenigen Zeilen."""
    m=letzte();d=m['daten'];s=m['seite']
    if s=='berg':
        L=d['leiste'];print(f"[berg] {L['datum']} {L['uhr']} | {L['ort']} | {L['wetter']} | {L.get('zustand',{}).get('text')}"+(' | NOTFALL' if d['notfall'] else ''))
        print(' #',d['titel'],'|',d['text'])
        for q in d['zitate']:print('  >',q['text'])
        if d['bis_ziel']:print('  Ziel:',d['bis_ziel'])
        for w in d['wahl']:print(f"  [{w['nr']}] {w['name']} | {w['zeit']} | {w['meinung']}"+(' (!)' if w.get('art')=='achtung' else '')+('' if w['geht'] else ' (geht nicht)'))
        print('  Leute:',', '.join(f"{p['name']}={p['text']}" for p in d['leute']),'| Essen:',d['essen'])
        print('  Heute:',' / '.join(f"{h['uhr']} {h['text']}" for h in d['heute']))
    elif s=='expedition':
        L=d['leiste'];print(f"[exp] {L['datum']} {L['uhr']} | {L['ort']} | {L['wetter']} | {L.get('zustand',{}).get('text')}"+(' | ABSTIEG' if d['abstieg'] else ''))
        if d['heute']:print('  Heute:',d['heute'])
        for j in d['jetzt']:print(f"  J{j['nr']}: {j['titel']} | {j['grund']} | {j['knoepfe']}")
        for gr in d['gruppen']:print('  Gruppe',gr['nr'],gr['ort'],[f"{p['name']}:{p['text']}" for p in gr['leute']],gr['traeger'],'->',gr['morgen'])
        print('  Lager:',[(l_['name'],l_['hoehe'],l_['stand'] if 'stand' in l_ else ('steht' if l_.get('steht') else ''),l_.get('vorrat'),l_.get('leute') and len(l_['leute'])) for l_ in d['berg'].get('lager',d['berg'].get('wand',{}).get('plaetze',[]))] if d['berg'] else '')
        print('  Vorrat:',[(v['name'],v['wert']) for v in d['vorraete']],'| Plan:',[(v['name'],v['wert']) for v in d['plan']])
        if d['ablauf']:print('  Ablauf:',[(a['name'],a['wert'],a['stand']) for a in d['ablauf']])
        if d['andere']:print('  Andere:',d['andere'])
    else:
        print('[',s,']',json.dumps(d,ensure_ascii=False)[:3000])
async def wahl_(nr=0,zeig=True):
    """Wahl nr in der laufenden Szene (Berg, Abenteuer)."""
    ok=await c(f'wahl{nr}')
    if zeig:await stand()
    return ok
async def stand():
    await ruhe();g=G['g'];x=await g.evaluate(LAGE)
    if x['seite'] in('berg','expedition','abenteuer') and not x['ueber']:kurz()
    else:await sieh()
    if G['s'].fehler:print('FEHLER DER SEITE:',G['s'].fehler[:5]);G['s'].fehler.clear()
    l=re.search(r'.{0,30}(\{[a-z_]+\}|\[[a-z0-9]+\.[a-z_0-9.]+\]|undefined|NaN).{0,30}',x['text'])
    if l:print('LÜCKE IM TEXT:',l.group(0))
G.update(letzte=letzte,kurz=kurz,wahl=wahl_,stand=stand)
async def lauf(n=10,wahl=0,halt_bei=None,kurzform=True):
    """n mal dieselbe Wahl. Hält an, wenn die Seite wechselt, andere Wahlen kommen oder halt_bei im Text steht."""
    vorher=None
    for i in range(n):
        x=await G['g'].evaluate(LAGE)
        if x['seite'] not in('berg','abenteuer') or x['ueber']:print('-- Seite',x['seite']);break
        m=letzte(x['seite']);namen=[a['name'] for a in m['daten']['wahl']]
        if vorher and namen!=vorher:print('-- andere Wahlen nach',i);break
        vorher=namen
        if not namen:break
        await c(f'wahl{wahl}')
        x=await G['g'].evaluate(LAGE)
        if x['seite']!='berg' or x['ueber']:print('-- Seite',x['seite']);break
        d=letzte('berg')['daten'];L=d['leiste']
        print(f"{i+1:2} {L['datum'][:3]} {L['uhr']:>11} {L['ort'].split(',')[-1]:>8} {L['wetter']:14} | {d['titel']} | {d['text']}"+''.join(' >'+q['text'] for q in d['zitate']))
        print('     ',d['bis_ziel'],'| Essen',d['essen'],'|',', '.join(p['text'] for p in d['leute']),'|',' / '.join(f"{a['name']} {a['zeit']}" for a in d['wahl']),('NOTFALL' if d['notfall'] else ''))
        if halt_bei and re.search(halt_bei,json.dumps(d)):break
G.update(lauf=lauf)

async def suche(wort,massiv,berg=None):
    """Auf Ort und Zeit: Gegend über die Suche wählen, dann mit den Pfeilen zum Berg."""
    await c("gebiet_liste")
    await G["g"].evaluate("w=>{const e=document.querySelector('[data-merk=suche]');e.value=w;e.dispatchEvent(new Event('input'))}",wort)
    await ruhe();await c(massiv)
    for i in range(30):
        t=await unterschrift()
        if berg is None or t.startswith(berg):break
        await c("berg1")
    print(t)
async def unterschrift():
    return await G["g"].evaluate("document.querySelector(\"#seite .unterschrift\").innerText.replace(/\\n/g,\" \")")
async def zeile(z,wert,pfeil='1'):
    """Pfeil z so lange, bis in der Unterschrift oder in der Zeile wert steht."""
    for i in range(80):
        t=await G["g"].evaluate("m=>document.querySelector('[data-merk=\"'+m+'\"]').closest('.zeile').querySelector('.wert').innerText.trim()",z+'1')
        if t.startswith(wert):return True
        await c(z+pfeil)
    print('nicht gefunden',z,wert)
G.update(suche=suche,unterschrift=unterschrift,zeile=zeile)
