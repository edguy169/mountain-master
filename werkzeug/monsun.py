"""Monsun in Nepal (FIX-7, W2) und Bhutan (FIX-8, Punkt 3). Schreibt je Zone 'monsun' in daten/wetter.json.

Im Juli gab es im Spiel an 63 % der Tage Niederschlag, in Kathmandu gemessen sind es 96 (NOAA GSOD, spiel/BERICHT_FIX_W.md). Die Menge stimmte.
Neu schneit es im Monsun auch in guten Phasen fast jeden Nachmittag oder Abend zwei bis drei Stunden leicht. Alles andere wird um genau so viel weniger, die Menge im Monat bleibt.
Gemessen ist nur der Juli. Bhutan bekommt dasselbe Verfahren wie Nepal (Auftraggeber, 25.12.2026), eigene Messungen gibt es nicht. Die anderen Monate folgen geschaetzt dem Niederschlagswert der Zone: unter 0,5 nichts, ab 1 so oft wie im Juli, und nur Juni bis September.

python3 werkzeug/monsun.py --schreiben    danach verfahren/spiel/wetter.py laufen lassen
"""
import json,os,re,sys
import numpy as np
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../daten/wetter.json');T=open(D,encoding='utf8').read();W=json.loads(T);Z=W['zonen'];N=W['niederschlag'];P=W['phasen']
NEPAL=['ANNAPURNA_HIMAL','DHAULAGIRI_HIMAL','GANESH_HIMAL','MANASLU_HIMAL','SRINGI_HIMAL','JUGAL_HIMAL','KHUMBU_MAHALANGUR_HIMAL','LANGTANG_HIMAL','ROLWALING_HIMAL','JANAK_HIMAL','KANGCHENJUNGA_HIMAL','GURANS_HIMAL','BHUTAN_HIMALAYA']
HOECHSTENS=.68
def werte(k):
    z=Z[k];L=[Z[i] for i in Z if Z[i]['grosswetterlage']==z['grosswetterlage']];c=[];mal=[]
    for m in range(12):
        n=z['niederschlag'][m];S=np.mean([x['sturm'][m] for x in L]);p=P['anteil_schlecht']['grund']+P['anteil_schlecht']['niederschlag']*np.mean([x['niederschlag'][m] for x in L])+P['anteil_schlecht']['sturm']*S;f=P['sturmphase_anteil_mal']*S
        a=round(float(HOECHSTENS*np.clip((n-.5)/.5,0,1)**2),2) if 5<=m<=8 else 0.0;q=N['chance_je_schritt'];b=p*((1-f)*(q['grund']+q['niederschlag']*n)*np.mean(N['cm_schnee']['normal'])+f*N['in_der_sturmphase']*np.mean(N['cm_schnee']['sturm']))*(.3+.8*n)*3
        c.append(a);mal.append(round(float(1-(1-p)*2*a*N['monsun_leicht']/b),3))
    return c,mal
if __name__=='__main__':
    for k in NEPAL:
        c,mal=werte(k);print(k,c,mal)
        i=T.index(f'"{k}": {{');T=T[:i]+re.sub(r',\n   "monsun": \{.*?\n   \}','',T[i:],count=1,flags=re.S) if '"monsun"' in T[i:T.index('"messung"',i)] else T
        i=T.index(f'"{k}": {{');j=T.index('   "messung"',i);T=T[:j]+'   "monsun": {\n    "chance": %s,\n    "menge_mal": %s\n   },\n'%(json.dumps(c),json.dumps(mal))+T[j:]
    if '--schreiben' in sys.argv:json.loads(T);open(D,'w',encoding='utf8').write(T)
