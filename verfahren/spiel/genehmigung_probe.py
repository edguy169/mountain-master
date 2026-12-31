import genehmigung as G
def b(n,land,h,geb='Baltoro',std=99,zu=False):return dict(name=n,land=land,hoehe=h,gebiet=geb,stunden=std,gesperrt=zu)
# jedes Land hat lückenlose Jahre
for l in {z['land'] for z in G.D['laender']}:
    zs=sorted((z for z in G.D['laender'] if z['land']==l),key=lambda z:z['von'])
    for x,y in zip(zs,zs[1:]):assert x['bis']+1==y['von'],(l,x['bis'],y['von'])
k2=dict(land='Pakistan',jahr=1975,herkunft='westen',berge=['K2'],gebiet='Baltoro',route=None)
bp=b('Broad Peak','Pakistan',8051)
assert G.deckt(k2,b('K2','Pakistan',8611)) and not G.deckt(k2,bp)
assert G.deckt(k2,b('Kleiner Gipfel','Pakistan',5800,std=5))
assert not G.deckt(k2,b('Kleiner Gipfel','Pakistan',5800,std=5,zu=True))
assert not G.deckt(k2,b('Kleiner Gipfel','China',5800,std=5))
assert not G.deckt(k2,b('Sechstausender','Pakistan',6300,std=5))
assert not G.umschreiben(k2,bp,True,4000,3000,True,12)[0]
k85=dict(k2,jahr=1985)
assert G.umschreiben(k85,bp,True,4000,3000,True,12)==(True,4,0,'')
assert G.umschreiben(k85,bp,True,4000,3000,False,12)==(True,15,0,'')
assert not G.umschreiben(k85,bp,False,4000,3000,True,12)[0]
n=dict(land='Nepal',jahr=2005,herkunft='westen',berge=['Everest'],gebiet='Khumbu',route='Südsattel')
e=b('Everest','Nepal',8849)
assert G.deckt(n,e,'Südsattel') and not G.deckt(n,e,'Südwestwand')
assert G.noetig('Österreich',1963,'westen')=='keine' and G.noetig('Nepal',1966,'westen')=='zu'
assert G.noetig('Tschechoslowakei',1965,'westen')=='zu' and G.noetig('Tschechoslowakei',1965,'ostblock')=='keine'
assert G.noetig('Indien',1975,'einheimisch')=='keine' and G.noetig('Indien',1965,'einheimisch')=='mehrere'
assert G.noetig('Indonesien',1971,'westen')=='gebiet' and G.noetig('Indonesien',1975,'westen')=='zu' and G.noetig('Indonesien',1975,'einheimisch')=='keine'
assert G.einzelner_berg('Denali',1970) is None and G.einzelner_berg('Denali',1985)['preis_je_person']==0 and G.einzelner_berg('Denali',1996)['vorlauf_monate']==2
assert not G.einzelner_berg('Kilimandscharo',1980)['mit_fuehrer'] and G.einzelner_berg('Kilimandscharo',1991)['mit_fuehrer']
assert G.einzelner_berg('Mera Peak',1977) is None and G.einzelner_berg('Mera Peak',1978)['vorlauf_tage']==3
a=lambda n,m,w,x:dict(name=n,monat=m,wer=w,ansehen=x)
assert G.wer_bekommt_platz([a('A',5,'privat',9000),a('B',4,'privat',100)])=='B' and G.wer_bekommt_platz([a('A',5,'privat',9000),a('V',5,'verein',500)])=='V' and G.wer_bekommt_platz([a('A',5,'privat',900),a('C',5,'privat',1200)])=='C' and G.wer_bekommt_platz([a('S',5,'staat',100),a('V',5,'verein',500)])=='V'
assert G.darf_beantragen(36,12) and not G.darf_beantragen(37,12) and not G.darf_beantragen(11,12) and not G.darf_beantragen(20,12,1)
print('alles in Ordnung,',len(G.D['laender']),'Zeilen')
