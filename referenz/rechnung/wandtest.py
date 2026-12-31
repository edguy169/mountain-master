from wand import *
R={'Everest':{'Normalweg Süd':[(28.0043,86.8573),(27.9855,86.8770),(27.9800,86.9020),(27.9733,86.9297)]},
'K2':{'Abruzzi-Sporn':[(35.857,76.537),(35.8745,76.5205)],'Ostwand':[(35.8815,76.5455),(35.8815,76.527)],'Nordostgrat 1978':[(35.897,76.556),(35.9015,76.5435),(35.9005,76.5335),(35.892,76.5235)]},
'EverestOst':{'Fantasy Ridge':[(27.9995,86.9725),(28.0035,86.9475)],'Ostwand direkt':[(27.9885,86.967),(27.9885,86.945)],'Pfeiler 1983':[(27.9795,86.9635),(27.981,86.953),(27.982,86.940)],'Zum Südsattel 1988':[(27.972,86.962),(27.9735,86.945),(27.9733,86.9305)]}}
BR=14
W={n:stufen('Himalaya Fruehling',1500) for n in R};
def weg2(d,pts,c,mode):
    z=d['zz'];w3=W['K2'];
    nat=sum(d['M'][q,1]*V[1]+d['M'][q,2]*V[2]*.3 for q in range(4))/24;own=np.where((d['s']>=30)&(d['s']<55)&(z>5000),.5,0)
    ext=1+(np.minimum((d['I']*c/24+nat)*3000,80)).reshape(z.shape)+own if mode else None
    o=[];yy,xx=np.indices(z.shape)
    ext=np.ones(z.shape) if ext is None else ext
    for a,b in zip(pts,pts[1:]):
        v=np.array(b)-np.array(a);t_=np.clip(((yy-a[0])*v[0]+(xx-a[1])*v[1])/max((v**2).sum(),1),0,1);ab=np.hypot(yy-a[0]-t_*v[0],xx-a[1]-t_*v[1]);e2=np.where(ab<=BR,ext,ext*500);o+=weg(z,d['s'],d['eis'],a,b,e2)[(1 if o else 0):]
    return o
if __name__=='__main__':
    c=float(sys.argv[1]) if len(sys.argv)>1 else .3;res={}
    for n in R:
        d=alles(n);d['I']=d['IS'][float(sys.argv[2]) if len(sys.argv)>2 else .03];rc=lade_rc(d['b'])[0];z=d['zz'];hoch=(z.ravel()>5200);P=d['I']*c/24*100
        print(n,'Flaeche ueber 5200 m, Eisschlag je Std: <.01 %.0f  .01-.1 %.0f  .1-2 %.0f  >2 %.1f'%tuple(np.bincount(np.digitize(P[hoch],[.01,.1,2]),minlength=4)/hoch.sum()*100))
        for r,pt in R[n].items():
            pts=[rc(*q) for q in pt]+[d['top']];
            for mode in(0,1):
                w=weg2(d,pts,c,mode);a=bewerte(d,w,c,W[n]);res[n,r,mode]=(w,a)
                print('   %-24s %-9s'%(r,('leicht','vorsichtig')[mode]),'Punkte',[round(float(z[p])) for p in pts],'Std %.0f Serac %.2f%% Schnee %.2f%%'%(a['std'],a['serac'],a['schnee']))
    pickle.dump(res,open('wandres.pkl','wb'))
