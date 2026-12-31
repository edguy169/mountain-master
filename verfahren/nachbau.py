"""Nach dem Neubau einer schon fertigen Karte (KARTEN-S, 31.12.2026): was an der alten Karte von Hand berichtigt war, soll an der neuen auch stimmen.
    python3 verfahren/nachbau.py ALTER_ORDNER NEUER_ORDNER [--schreibe]
    python3 verfahren/nachbau.py NEUER_ORDNER --stand        vor routen_nachtragen.py, wenn die Konfig spaeter_nachtragen hat oder Routen pendeln
1. Vergleicht die Routen: fehlende, andere Werte, verlorene Pendel.
2. Umleitungen in karten_eichen_wege.json bekommen die Feldnummern der neuen Karte (nächstes Feld der Route zur alten Stelle), danach karten_eichen.py richte laufen lassen.
3. Hat ein letzter Abschnitt kein Feld bekommen (kurze Gipfelstufe) und ging damit der Wert der Route verloren, gehört das letzte Feld der Route zu ihm und trägt seinen Wert.
4. Hütten, Lager und Orte im Tal, die der neuen Karte fehlen, kommen aus der alten dazu, jeder auf das nächste Feld. Fehlen welche, gehört ihre Recherchedatei in der Konfig unter recherche_dazu."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK
def lauf(alt,neu,schreibe=False):
    import routen_nachtragen as RN
    neu=os.path.abspath(neu)+'/';o=os.path.basename(neu.rstrip('/'));A=PK.felder(alt);RA={r['id']:r for r in json.load(open(os.path.join(alt,'routen.json'),encoding='utf8'))};S=RN.Karte(None,neu,{'K':{}});F=S.F;RB={r['id']:r for r in S.routen};tun=[]
    print(o,'Routen alt',len(RA),'neu',len(RB),'fehlen',sorted(set(RA)-set(RB)),'dazu',sorted(set(RB)-set(RA)))
    for i,r in RB.items():
        a=RA.get(i)
        if a and (a['wert_fels'],a['wert_eis'])!=(r['wert_fels'],r['wert_eis']):print('  Wert anders',i,(a['wert_fels'],a['wert_eis']),'jetzt',(r['wert_fels'],r['wert_eis']))
        if a and bool(a.get('pendel'))!=bool(r.get('pendel')):print('  Pendel',i,'alt',bool(a.get('pendel')),'neu',bool(r.get('pendel')))
        if not r['felder'] or not r['abschnitte']:continue
        z=r['abschnitte'][-1];v=r['abschnitte'][-2] if len(r['abschnitte'])>1 else None;f=r['felder'][-1]
        if z['felder_bis']<z['felder_von'] and v and v['felder_bis']==len(r['felder'])-1 and v['felder_bis']>v['felder_von'] and F['art'][f]==2 and ((z.get('fels') or 0)>(r['wert_fels'] or 0) or (z.get('eis') or 0)>(r['wert_eis'] or 0)):
            z['felder_von']=z['felder_bis']=len(r['felder'])-1;v['felder_bis']-=1
            for k in('fels','eis'):F[k][f]=max(F[k][f],z.get(k) or 0);r['wert_'+k]=max(r['wert_'+k] or 0,z.get(k) or 0)
            if F['fels'][f] and not F['griffe'][f]:F['griffe'][f]=3
            if F['fels'][f] and F['eis'][f]:F['baustein'][f]=19;F['anteil_eis'][f]=40
            for q in S.routen:      # andere Routen über denselben Gipfel
                if q is not r and f in q['felder']:
                    for k in('fels','eis'):q['wert_'+k]=max(q['wert_'+k] or 0,int(F[k][f]))
            tun.append(i);print('  Gipfelstufe',i,'Feld',f,'jetzt Fels',F['fels'][f],'Eis',F['eis'][f])
    oa,ob=(json.load(open(os.path.join(d,'orte.json'),encoding='utf8')) for d in(alt,neu));da={x['name'] for x in ob};dazu=[]
    for x in oa:
        if x['name'] in da or x['art'] not in('lager','huette','ort'):continue
        d=np.sqrt((F['x']-x['x'])**2+(F['y']-x['y'])**2+(F['z']-x['z'])**2)+np.where(F['art']==2,60,0);f=int(d.argmin());x=dict(x,feld=f,hoehe_modell=round(float(F['z'][f])));dazu.append(x);print('  Ort dazu',x['name'],'Feld',f,'Höhe',x['z'],'im Gelände',x['hoehe_modell'])
        if x.get('lager') and x['lager']<=3:F['lager'][f]=max(x['lager'],int(F['lager'][f]) if F['h_lager'][f]==1 else 0);F['h_lager'][f]=1
    wf=os.path.join(H,'karten_eichen_wege.json');U=json.load(open(wf,encoding='utf8'));um=0;um_=[]
    for u in U.get(o,[]):
        r=RB.get(u['route'])
        if u.get('felder') or not r or (u['von'] in r['felder'] and u['bis'] in r['felder']):continue
        K=np.array(r['felder']);P=np.stack([F[k][K] for k in 'xyz'],1);n=[int(K[np.linalg.norm(P-[A[k][u[q]] for k in 'xyz'],axis=1).argmin()]) for q in('von','bis')];print('  Umleitung',u['route'],(u['von'],u['bis']),'jetzt',n);um_.append(((u['von'],u['bis']),tuple(n)));um+=1
    if tun:
        Fe=S.pruefe([],set());print('  geprüft',Fe[:5] or 'JA')
        if Fe:return 1
    if schreibe:
        if tun or dazu:S.schreibe(None)
        if dazu:json.dump(ob+dazu,open(neu+'orte.json','w',encoding='utf8'),ensure_ascii=False,indent=0)
        if um:      # nur die Nummern tauschen, die Schreibweise der Datei bleibt
            t=open(wf,encoding='utf8').read()
            for a_,b_ in um_:t=t.replace('"von": %d, "bis": %d'%a_,'"von": %d, "bis": %d'%b_)
            open(wf,'w',encoding='utf8').write(t)
    return 0
def stand(neu):
    """recherche_stand.json einer frisch gebauten Karte: eingebaut ist, was in der Karte steht. Routen aus spaeter_nachtragen fehlen, Routen mit Pendel gelten als geändert, beides holt danach routen_nachtragen.py"""
    import routen_nachtragen as RN
    neu=os.path.abspath(neu)+'/';J=RN.bau_recherche(os.path.basename(neu.rstrip('/')));ids={r['id'] for r in json.load(open(neu+'routen.json',encoding='utf8'))};st={}
    for D in J['roh']:
        for r in D['routen']:
            if r['id'] in ids:st[r['id']]=RN.kennzahlen(r);r.get('pendel') and st[r['id']].update(linie='')
    json.dump(st,open(neu+'recherche_stand.json','w',encoding='utf8'),ensure_ascii=False,indent=0,sort_keys=True);print('Stand geschrieben',len(st));return 0
if __name__=='__main__' and '--stand' in sys.argv:sys.exit(stand(sys.argv[1]))
if __name__=='__main__':a=[x for x in sys.argv[1:] if not x.startswith('--')];sys.exit(lauf(a[0],a[1],'--schreibe' in sys.argv))
