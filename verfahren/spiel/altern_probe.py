"""Wann jemand an Altersschwäche stirbt (P299). Rechnet genau, ohne Zufall."""
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/altern.json'),encoding='utf8'));T=sorted((int(a),c) for a,c in D['chance_im_jahr'].items())
def chance(alter,frau=False,krank=(),dauerschaeden=0):
    if alter<40:return D['unter_40']
    a=alter+min(D['dauerschaden_hoechstens_jahre'],D['dauerschaden_macht_aelter_jahre']*dauerschaeden);m=D['frauen_mal'] if frau else 1
    for k in krank:m*=D['vorerkrankung_mal'][k]
    if a>=T[-1][0]:return min(1,T[-1][1]*m)
    for (x,y),(u,v) in zip(T,T[1:]):
        if a<=u:return min(1,(y+(v-y)*(a-x)/(u-x))*m)
def leben(ab,**k):
    s=1.;e=0.;noch={}
    for a in range(ab,121):
        d=s*chance(a,**k);e+=d*(a+.5);s-=d
        if a+1 in(70,80,90,100):noch[a+1]=round(100*s)
    return round(e+s*121,1),noch
if __name__=='__main__':
    W={}
    for n,k in(('Mann, gesund',{}),('Frau, gesund',dict(frau=True)),('Mann, 10 Dauerschäden',dict(dauerschaeden=10)),('Mann nach Herzinfarkt',dict(krank=('Herzinfarkt',))),('Mann nach Herzinfarkt und Schlaganfall',dict(krank=('Herzinfarkt','Schlaganfall')))):
        W[n]=leben(40,**k);print(f'{n:42s} wird im Schnitt {W[n][0]:.0f}, von 100 leben noch mit',W[n][1])
    assert 77<W['Mann, gesund'][0]<81 and W['Frau, gesund'][0]>W['Mann, gesund'][0]+4 and W['Mann nach Herzinfarkt'][0]<W['Mann, gesund'][0]-5
    print('ok')
