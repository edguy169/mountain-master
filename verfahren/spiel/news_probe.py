"""Probe zu den News (P194): was kommt auf die Zeitungsseite eines Spielers in Bayern?"""
GRENZE={'region':25,'land':100,'welt':500}; TOTE={'region':100,'land':300,'welt':3000}
def kommt_rein(wo,wert=0,ansehen_toter=0,eigenes_ziel=False,bekannter=False,rekord=True):
    """Wiederholungen ohne Rekord sind keine News, außer bei Bekannten oder eigenen Zielen."""
    return eigenes_ziel or bekannter or (rekord and wert>=GRENZE[wo]) or (ansehen_toter>0 and ansehen_toter>=TOTE[wo])
def seite(liste):
    """liste aus dict(name,wo,wert,...). Zuerst eigene Ziele, dann Bekannte, dann der Wert, höchstens fünf."""
    gut=[e for e in liste if kommt_rein(**{k:v for k,v in e.items() if k!='name'})]
    return [e['name'] for e in sorted(gut,key=lambda e:(not e.get('eigenes_ziel',False),not e.get('bekannter',False),-max(e.get('wert',0),e.get('ansehen_toter',0))))[:5]]
F=[dict(name='Neue Route an der Watzmann-Ostwand durch Österreicher',wo='land',wert=150),
   dict(name='Neue Route im Wetterstein, Stufe 6, regionaler Berg',wo='region',wert=30),
   dict(name='Dieselbe Route in Patagonien',wo='welt',wert=30),
   dict(name='Wiederholung der Eiger-Nordwand durch Deutsche',wo='land',wert=300,rekord=False),
   dict(name='Wiederholung der Eiger-Nordwand durch Japaner',wo='welt',wert=300,rekord=False),
   dict(name='Neue Route in der Eiger-Nordwand durch Japaner',wo='welt',wert=900),
   dict(name='Erstbesteigung des Cerro Torre',wo='welt',wert=750),
   dict(name='Kaum bekannter 6.000er, Erstbesteigung durch Italiener',wo='welt',wert=25),
   dict(name='Bekannter Japaner mit Ansehen 800 stirbt',wo='welt',ansehen_toter=800),
   dict(name='Dein Seilpartner mit Ansehen 50 stirbt',wo='region',ansehen_toter=50,bekannter=True)]
if __name__=='__main__':
    for e in F:print('%-58s %s'%(e['name'],'ja' if kommt_rein(**{k:v for k,v in e.items() if k!='name'}) else 'nein'))
    print(seite(F));assert len(seite(F))==5 and seite(F)[0].startswith('Dein Seilpartner')
