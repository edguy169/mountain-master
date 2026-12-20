"""Was man über andere weiß (P305). Die Würfel hängen fest an Paar und Fähigkeit, gespeichert werden nur die gemeinsamen Touren."""
import json,os,random
K=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/kennen.json'),encoding='utf8'))
def spanne(wert,touren,paar='',charakter=(),jahre=0):
    """(von, bis) für eine Fähigkeit. touren: gemeinsame Touren, auf denen sie vorkam."""
    b=K['spanne_nach_touren'][str(min(3,touren))]
    if touren and jahre>K['nach_jahren_ohne_tour_wieder_spanne_1']:b=max(b,1)
    r=random.Random(f'{paar}');k=r.randrange(4);m=0 if k==0 else 1 if k==3 else r.randrange(2)   # die engere Spanne liegt immer in der weiten
    lo=wert-(k if b==3 else m if b==1 else 0)
    if not touren:lo+=K['stolz_verschiebt']*('stolz' in charakter)+K['bescheiden_verschiebt']*('bescheiden' in charakter)
    return max(1,min(10-b,lo)),max(1,min(10-b,lo))+b
def zaehlt(was,wert,schwere,ohne_seil=False,in_den_news=False):
    """Sagt eine bekannte Tat etwas über sein Können? Nur, wenn sie ihn gefordert hat."""
    if schwere<K['bekannte_taten']['ueberall_bekannt_ab_schwere'] and not in_den_news:return False
    if was=='Nerven' and ohne_seil:schwere+=K['bekannte_taten']['nerven_ohne_seil_plus']
    return schwere>=wert-1 or schwere>=K['hoechste_schwere'].get(was,10)
def kennt(was,wert,taten,gemeinsam=0,**k):return spanne(wert,gemeinsam+sum(zaehlt(was,wert,*t) for t in taten),**k)
def schaetzung(*a,**k):return sum(spanne(*a,**k))/2
if __name__=='__main__':
    r=random.Random(5);N=40000;print('Touren  Spanne trifft  mittlerer Fehler')
    for t in(0,1,3):
        X=[(w,spanne(w,t,i)) for i in range(N) for w in[r.randint(2,9)]];print('%-7d %11.0f%% %17.2f'%(t,100*sum(a<=w<=b for w,(a,b) in X)/N,sum(abs(w-(a+b)/2) for w,(a,b) in X)/N))
    for c in('stolz','bescheiden'):
        X=[(w,spanne(w,0,i,(c,))) for i in range(N) for w in[r.randint(3,8)]];print('%-10s trifft %.0f %%, im Schnitt %+.1f'%(c,100*sum(a<=w<=b for w,(a,b) in X)/N,sum((a+b)/2-w for w,(a,b) in X)/N))
    # Ein Leiter braucht vier Leute mit Fels 6 und hat 15 Bewerber
    for name,t in(('nur Fremde',0),('alle einmal dabei',1),('alle gut bekannt',3)):
        zu=ges=0
        for q in range(4000):
            B=[min(9,max(3,round(r.gauss(5.8,1.2)))) for _ in range(15)];S=sorted(range(15),key=lambda i:-schaetzung(B[i],t,f'{q}|{i}'))[:4];zu+=sum(B[i]<6 for i in S);ges+=sum(B[i] for i in S)
        print('%-18s im Schnitt Fels %.1f, zu schwach %.0f %%'%(name,ges/16000,100*zu/16000))
    print('Bekannte Taten, nie zusammen geklettert')
    for n,was,w,T in(('Weltstar ohne Seil','Fels',10,[(9,True),(9,False),(9,False)]),('Weltstar ohne Seil','Nerven',10,[(9,True),(8,True),(9,True)]),('Weltstar ohne Seil','Eis',4,[]),('Achttausender-Star','Höhe',10,[(8,),(8,),(8,)]),('Eine große Wand','Fels',8,[(8,)]),('Nur Normalwege bekannt','Fels',8,[(4,),(5,),(4,)])):print('  %-24s %-7s %2d, man glaubt %s'%(n,was,w,'%d bis %d'%kennt(was,w,T,paar=n+was)))
    for n,T in(('keine',[]),('eine',[(7,)]),('drei',[(7,),(8,),(7,)])):print('  Unbekannter mit Fels 8, %s schwere Tour bekannt: man glaubt %d bis %d'%(n,*kennt('Fels',8,T,paar='u2')))
    assert kennt('Fels',10,[(9,),(9,),(9,)])==(10,10) and kennt('Fels',8,[(4,)]*9)[1]-kennt('Fels',8,[(4,)]*9)[0]==3
    assert all(spanne(w,1,p)[0]>=spanne(w,0,p)[0] and spanne(w,1,p)[1]<=spanne(w,0,p)[1] for w in range(1,11) for p in range(300)) and spanne(6,3)==(6,6) and spanne(6,9,jahre=6)[1]-spanne(6,9,jahre=6)[0]==1
    print('ok')
