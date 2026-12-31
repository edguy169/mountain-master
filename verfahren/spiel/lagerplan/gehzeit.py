import math
S={1:1,2:1,3:1,4:1,5:.92,6:.85,7:.75,8:.65,9:.55,10:.45}
OH=[(0,1),(3000,1),(4000,1.1),(5000,1.3),(6000,1.6),(7000,2.2),(8000,3.7),(8500,4.9),(8850,5.5)]
MIT=[(0,1),(3000,1),(4000,1.1),(5000,1.3),(6000,1.5),(7000,1.7),(8000,2.6),(8500,3.3),(8850,3.7)]
def ip(T,x):
    for (a,b),(c,d) in zip(T,T[1:]):
        if a<=x<=c:return b+(d-b)*(x-a)/(c-a)
def gehen(v,von,bis,km,gang='n',o2=0,boden=1,last=1):
    auf=bis>von;n=200;t=0
    hm=(150+50*v)*(1 if auf else 5/3);kmh=3.25+.25*v
    for i in range(n):
        h=von+(bis-von)*(i+.5)/n
        a=abs(bis-von)/n/hm;b=km/n/kmh
        t+=(max(a,b)+min(a,b)/2)*ip(MIT if o2 else OH,h)
    return t*boden*last*(S[v] if gang=='s' else 1)
print('1.200 Hm, 5 km Weg', {v:(round(gehen(v,1800,3000,5),1),round(gehen(v,1800,3000,5,'s'),1),round(gehen(v,3000,1800,5),1)) for v in(1,3,5,7,9,10)})
print('Jornet Mont Blanc auf, echt 3,55:',round(gehen(10,1035,4808,8,'s',boden=1.1),2))
for v in(5,6,9):print('Suedsattel-Gipfel',v,'ohne',round(gehen(v,7900,8850,1.7),1),'mit',round(gehen(v,7900,8850,1.7,o2=1),1))
R={7:.7,5:.8,4:.85,3:.9,2:.95,1:1,0:1.1,-1:1.2,-2:1.45}
E=21.5;M=13
print('Eiger normal heute, 1 besser',E,'; 1963 x1,3',E*1.3)
print('1950 echt 18: ',round(E*R[2]*(2/3+1/3*.5)*S[8]*1.3,1))
print('1974 echt 10: ',round(E*R[3]*(1/3+2/3*.5)*S[9]*1.15,1))
print('2015 Seil echt 3,77:',round(E*R[7]*.5*S[10],2),'allein echt 2,37:',round(E*R[7]*.4*S[10],2))
print('Matterhorn-Nordwand allein echt 1,77:',round(M*R[7]*.4*S[10],2))
