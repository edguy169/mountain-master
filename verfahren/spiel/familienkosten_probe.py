"""Probe: was die Familie im Monat kostet (P202)."""
MIETE={'klein':60,'gross':120,'haus':250};ESSEN={'sparsam':40,'normal':80,'gut':160};LEBEN={'sparsam':60,'normal':200,'gut':400}
def uebrig(lohn,stufe,erwachsene=1,kinder=0,selbst_weg=False):
    koepfe=erwachsene-selbst_weg+kinder/2
    wohnung='klein' if kinder==0 else 'gross' if kinder<=2 else 'haus'
    return lohn-MIETE[wohnung]-koepfe*(ESSEN[stufe]+LEBEN[stufe])
if __name__=='__main__':
    for name,a in(('allein',(600,1,0)),('beide arbeiten',(1200,2,0)),('Partner zuhause, zwei Kinder',(600,2,2)),('beide arbeiten, zwei Kinder',(1200,2,2))):
        print(name,[uebrig(a[0],s,a[1],a[2]) for s in('normal','sparsam')])
    assert uebrig(600,'normal')==260
    print('Kind auf Normal',(ESSEN['normal']+LEBEN['normal'])/2)
