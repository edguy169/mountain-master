"""Ohne Rückreise planen, dort bleiben, von dort weiterziehen (P226)."""
import json,math,os
H=os.path.dirname(os.path.abspath(__file__));L=lambda n:json.load(open(os.path.join(H,'../../daten',n)));W=L('weiterziehen.json');LL=L('lohn_und_leben.json')
def luftlinie(a,b):
    p=math.pi/180;h=math.sin((b[0]-a[0])*p/2)**2+math.cos(a[0]*p)*math.cos(b[0]*p)*math.sin((b[1]-a[1])*p/2)**2;return 12742*math.asin(math.sqrt(h))
def bus_arm(km):return round(km*1.3*.03),km*1.3/300          # P73
def ueberlandbus(km):return round(km*1.3*.10),km*1.3/250
def bleiben(land,monate,jahr=1963):
    """Zimmer, Essen und Leben im Monat, alles sparsam, mal Lebenskosten"""
    i=max(k for k,j in enumerate(LL['jahre']) if j<=jahr);st=LL['laender'].get(land,['arm']*6)[i]
    return monate*(W['zimmer_m_im_monat']+W['essen_sparsam']+W['lifestyle_sparsam'])*LL['stufen'][st]['leben']
def heim_oder_weiter(zeit_tage,geld,verfassung,muss_heim,kosten_weiter,tage_weiter):
    if muss_heim:return 'heim'
    if verfassung<W['geht_heim_bei_verfassung_unter']:return 'heim'
    return 'weiter' if geld>=kosten_weiter and zeit_tage>=tage_weiter else 'heim'
if __name__=='__main__':
    M,K,B=(48.14,11.58),(27.72,85.32),(34.53,69.17)
    hin=ueberlandbus(luftlinie(M,K));w=bus_arm(luftlinie(K,B));mb=ueberlandbus(luftlinie(M,B))
    print('München nach Kathmandu',hin,'| Kathmandu nach Kabul',w,'| Kabul nach München',mb)
    print('über München statt direkt nach Kabul: %d M und %.0f Tage, direkt %d M und %.0f Tage'%(hin[0]+mb[0],hin[1]+mb[1],w[0],w[1]))
    print('Zimmer, Essen und Leben in Nepal im Monat',bleiben('Nepal',1),'in Deutschland',bleiben('Deutschland',1))
    assert bleiben('Nepal',1)==80 and w[0]<(hin[0]+mb[0])/10 and heim_oder_weiter(200,2000,70,False,500,60)=='weiter' and heim_oder_weiter(200,2000,30,False,500,60)=='heim' and heim_oder_weiter(200,100,70,False,500,60)=='heim'
