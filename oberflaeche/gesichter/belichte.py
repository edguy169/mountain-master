import sys,math,random;sys.path.insert(0,'/home/claude/kopf')
import numpy as np,bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mhk import kopf
ECKE=7129   # Mundwinkel
B=lambda v:np.stack([v[...,0],-v[...,2],v[...,1]],-1)   # MakeHuman (y oben, z vorn) nach Blender (z oben, -y vorn)
def stoff(name,grau,rau=.6,bump=None,staerke=.3,sss=0):
    m=bpy.data.materials.new(name);m.use_nodes=True;n=m.node_tree;b=next(x for x in n.nodes if x.type=='BSDF_PRINCIPLED')
    b.inputs['Base Color'].default_value=(*grau,1) if isinstance(grau,tuple) else (grau,grau,grau,1);b.inputs['Roughness'].default_value=rau
    if sss:b.inputs['Subsurface Weight'].default_value=sss;b.inputs['Subsurface Radius'].default_value=(.04,.04,.04);b.inputs['Subsurface Scale'].default_value=1
    if bump:
        tc=n.nodes.new('ShaderNodeTexCoord');last=None
        for typ,sk,st in bump:
            t=n.nodes.new('ShaderNodeTexNoise' if typ=='n' else 'ShaderNodeTexWave' if typ in'wh' else 'ShaderNodeTexVoronoi');t.inputs['Scale'].default_value=sk
            if typ=='w':t.bands_direction='X'
            if typ=='h':t.bands_direction='Z'
            if typ=='n':t.inputs['Detail'].default_value=6
            n.links.new(tc.outputs['Object'],t.inputs['Vector']);bp=n.nodes.new('ShaderNodeBump');bp.inputs['Strength'].default_value=st;bp.inputs['Distance'].default_value=.05
            n.links.new(t.outputs[0],bp.inputs['Height'])
            if last:n.links.new(last.outputs[0],bp.inputs['Normal'])
            last=bp
        n.links.new(last.outputs[0],b.inputs['Normal'])
    return m
def netz(name,v,f,mat,sub=2):
    i=np.unique(np.concatenate([np.array(x) for x in f]));q=-np.ones(len(v),int);q[i]=range(len(i))
    me=bpy.data.meshes.new(name);me.from_pydata(v[i].tolist(),[],[[int(q[a]) for a in x] for x in f]);me.update()
    for p in me.polygons:p.use_smooth=True
    o=bpy.data.objects.new(name,me);bpy.context.scene.collection.objects.link(o);me.materials.append(mat)
    if sub:
        s=o.modifiers.new('s','SUBSURF');s.levels=s.render_levels=sub
    return o
def fest(o):
    d=bpy.context.evaluated_depsgraph_get();e=o.evaluated_get(d);m=e.to_mesh();v=np.empty(len(m.vertices)*3,'f');m.vertices.foreach_get('co',v);v=v.reshape(-1,3).copy()
    n=np.empty(len(m.vertices)*3,'f');m.vertices.foreach_get('normal',n);f=[tuple(p.vertices) for p in m.polygons];e.to_mesh_clear();return v,n.reshape(-1,3).copy(),f
def haare(name,P,r,mat):
    if len(P)==0:return None
    """P: (n Haare, k Punkte, 3)"""
    n,k,_=P.shape;c=bpy.data.hair_curves.new(name);c.add_curves([k]*n);c.attributes['position'].data.foreach_set('vector',P.astype('f').ravel())
    ra=c.attributes.get('radius') or c.attributes.new('radius','FLOAT','POINT');t=np.linspace(1,.35,k);ra.data.foreach_set('value',np.tile(r*t,n).astype('f'))
    o=bpy.data.objects.new(name,c);bpy.context.scene.collection.objects.link(o);c.materials.append(mat);return o
def streu(v,n,f,maske,zahl,rnd):
    """zufällige Punkte auf den Flächen, gewichtet nach Fläche und Maske"""
    T=[];
    for q in f:
        T.append(q[:3])
        if len(q)==4:T.append((q[0],q[2],q[3]))
    T=np.array(T);c=v[T].mean(1);m=maske(c);A=np.linalg.norm(np.cross(v[T[:,1]]-v[T[:,0]],v[T[:,2]]-v[T[:,0]]),axis=1)*m
    if A.sum()<=0:return np.zeros((0,3)),np.zeros((0,3))
    i=rnd.choice(len(T),zahl,p=A/A.sum());u=rnd.random((zahl,2));s=u.sum(1)>1;u[s]=1-u[s];w=np.stack([1-u.sum(1),u[:,0],u[:,1]],1)[...,None]
    p=(v[T[i]]*w).sum(1);no=(n[T[i]]*w).sum(1);return p,no/np.linalg.norm(no,axis=1,keepdims=True)
def wachse(p,n,kamm,laenge,schwere,bvh,rnd,k=7,wirr=.12,ab=.015,steh=.6,kraus=False):
    L=(laenge*(1+(.08 if kraus else .25)*rnd.standard_normal(len(p)))).reshape(-1,1)/(k-1);W=rnd.standard_normal(p.shape)*wirr;P=[p-n*.01];x=p.copy()
    z=np.floor(p*8).astype(int);h=(z@np.array([73856093,19349663,83492791]))%4096;S=rnd.standard_normal((4096,3))*wirr*1.8;W=W*.45+S[h]
    d=n*steh+kamm(p);d/=np.linalg.norm(d,axis=1,keepdims=True);hub=ab*(.4+1.6*rnd.random(len(p)))
    for a in range(k-1):
        if kraus:W=rnd.standard_normal(p.shape)*wirr*.45+S[h]*np.cos(a*1.9)*.35
        d=d*.8+kamm(x)*.35+W*.4+np.array([0,0,-schwere]);d/=np.linalg.norm(d,axis=1,keepdims=True);x=x+d*L
        for i in range(len(x)):
            q,no,_,di=bvh.find_nearest(Vector(x[i]),.5)
            if q is None:continue
            t=(Vector(x[i])-q).dot(no);o=hub[i]*(1+a)
            if t<o:x[i]=np.array(q+no*o)
            elif not kraus and t>o*2.2 and di<.3:x[i]+=np.array(no)*(o*2.2-t)*.5
        P.append(x.copy())
    return np.stack(P,1)
def rohr(name,bvh,m,z0,neig,ab,dick,mat,flach=1,seg=120,wellig=0,rnd=None,zu=None):
    """Band rund um den Kopf, das am Kopf anliegt. m: Mitte (x,y), neig: wie viel es nach hinten abfällt"""
    L=[]
    for a in np.linspace(0,2*math.pi,seg,endpoint=False):
        di=np.array([math.sin(a),-math.cos(a),0]);z=z0-neig*(-di[1]*-1+1)/2
        h=bvh.ray_cast(Vector((m[0]+di[0]*4,m[1]+di[1]*4,z)),Vector(-di))[0];r_=np.linalg.norm(np.array([h.x-m[0],h.y-m[1]])) if h else .8
        L.append([a,r_,z])
    L=np.array(L);R_=L[:,1].copy()
    for _ in range(6):R_=np.maximum(L[:,1],(np.roll(R_,1)+R_+np.roll(R_,-1))/3)
    for _ in range(3):R_=(np.roll(R_,1)+R_+np.roll(R_,-1))/3
    V_=[];F_=[];K_=16
    for i,(a,_,z) in enumerate(L):
        di=np.array([math.sin(a),-math.cos(a),0]);w_=wellig*(math.sin(a*3+name.__hash__()%7)+.6*math.sin(a*7+1)) if wellig else 0
        for k_ in range(K_):
            t=2*math.pi*k_/K_;V_.append([*(np.array([m[0],m[1],z+w_*.5])+di*(R_[i]+ab+dick+w_+math.cos(t)*dick)+np.array([0,0,math.sin(t)*dick*flach]))]);F_.append([i*K_+k_,i*K_+(k_+1)%K_,((i+1)%seg)*K_+(k_+1)%K_,((i+1)%seg)*K_+k_])
    return netz(name,np.array(V_),F_,mat,1)
def ring(name,c,r1,r2,dick,mat,neig=(0,0,0),seg=96,flach=1):
    bpy.ops.mesh.primitive_torus_add(location=c,rotation=neig,major_radius=1,minor_radius=dick,major_segments=seg,minor_segments=20);o=bpy.context.object;o.scale=(r1,r2,flach);bpy.ops.object.shade_smooth();o.data.materials.append(mat);return o
def kurv(name,P,r,mat):
    c=bpy.data.curves.new(name,'CURVE');c.dimensions='3D';c.bevel_depth=r;c.resolution_u=12;q=c.splines.new('NURBS');q.points.add(len(P)-1);q.use_endpoint_u=True;q.order_u=3
    for a,b in zip(q.points,P):a.co=(*b,1)
    o=bpy.data.objects.new(name,c);bpy.context.scene.collection.objects.link(o);c.materials.append(mat)
def welt(licht,samples=48,gr=512):
    bpy.ops.wm.read_factory_settings(use_empty=True);s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=samples;s.cycles.use_denoising=True;s.cycles.device='CPU';s.render.resolution_x=s.render.resolution_y=gr
    s.view_settings.view_transform='Standard';s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA';s.render.film_transparent=True;s.cycles.max_bounces=4
    w=bpy.data.worlds.new('w');s.world=w;w.use_nodes=True;w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1);w.node_tree.nodes['Background'].inputs[1].default_value=licht['himmel']*1.7
    l=bpy.data.lights.new('sonne','SUN');l.energy=licht['sonne'];l.angle=math.radians(licht.get('weich',9));o=bpy.data.objects.new('sonne',l);s.collection.objects.link(o);a,h=map(math.radians,licht['von']);o.rotation_euler=Vector((math.sin(a)*math.cos(h),-math.cos(a)*math.cos(h),math.sin(h))).to_track_quat('Z','Y').to_euler()
    return s
def person(p,raus,gr=900,samples=48):
    rnd=np.random.default_rng(p['seed']);s=welt(p['licht'],samples,gr)
    V,F=kopf(p['form']);V=B(V);aug=[V[np.unique(np.concatenate([np.array(x) for x in F[f'helper-{k}-eye']]))] for k in'lr'];ac=[a.mean(0) for a in aug];am=(ac[0]+ac[1])/2;hz=am[2]
    koerper=[f for f in F['body'] if V[f][:,2].mean()>hz-2.6 and abs(V[f][:,0]).max()<3.2];haut=stoff('haut',p.get('haut',.42),.5,[('n',3,.09*p.get('falten',.5)),('n',16,.10*p.get('falten',.5)),('n',70,.06)],sss=.12)
    K=netz('kopf',V,koerper,haut);kc=np.array([x.co for x in K.data.vertices]);mu=V[np.unique(np.concatenate([np.array(x) for x in F['helper-upper-teeth']]))];mz=mu[:,2].min()+.05
    xa,dz=abs(kc[:,0]),kc[:,2]-hz;vo=kc[:,1]<am[1]+.05;weich=lambda d:np.clip(1.5-d,0,1);nasenfuss,rot_oben,spalt,rot_unten=[V[k_][2] for k_ in(343,455,523,491)];ecke=V[ECKE];mbr=abs(ecke[0])
    lz=spalt+(ecke[2]-spalt)*np.clip(xa/mbr,0,1)**2;lh=np.where(kc[:,2]>lz,rot_oben-spalt,spalt-rot_unten);lip=np.clip(2.4-2*np.hypot(kc[:,0]/mbr,(kc[:,2]-lz)/(lh*.92)),0,1)*vo;aug_=weich(np.hypot((xa-abs(ac[0][0]))/.22,dz/.13)*1.0)*vo;bk=weich(np.hypot((xa-.48)/.24,(dz+.38)/.20))*vo
    hf=np.array(p['haut'] if isinstance(p.get('haut',.42),tuple) else (p.get('haut',.42),)*3);lf=hf*(np.array([.82,.42,.40]) if p.get('frau') else np.array([.80,.62,.58])) if isinstance(p.get('haut'),tuple) else hf*(.50 if p.get('frau') else .72)
    C=hf[None]*(1-(.16 if p.get('frau') else .14)*aug_[:,None])*(1-(.16 if p.get('frau') else .05)*bk[:,None]*np.array([0.2,1,1]));C=C*(1-lip[:,None])+lf*lip[:,None]*1.0
    at=K.data.color_attributes.new('ton','FLOAT_COLOR','POINT');at.data.foreach_set('color',np.concatenate([C,np.ones((len(C),1))],1).astype('f').ravel());nt=haut.node_tree;an_=nt.nodes.new('ShaderNodeAttribute');an_.attribute_name='ton';nt.links.new(an_.outputs['Color'],next(x for x in nt.nodes if x.type=='BSDF_PRINCIPLED').inputs['Base Color'])
    v,n,f=fest(K);bvh=BVHTree.FromPolygons([Vector(a) for a in v],f)
    weiss=stoff('weiss',.62,.35);iris=stoff('iris',p.get('iris',.10),.4);rand=stoff('irisrand',.015,.4);pup=stoff('pupille',.002,.3);hell=bpy.data.materials.new('hell');hell.use_nodes=True;hb=next(x for x in hell.node_tree.nodes if x.type=='BSDF_PRINCIPLED');hb.inputs['Emission Color'].default_value=(1,1,1,1);hb.inputs['Emission Strength'].default_value=1.2
    for l_ in 'lr':
        fr=p.get('frau')
        for k_ in ('12' if fr else '2'):   # Männer nur ein dunkler Lidrand, Frauen Wimpern
            i_=np.unique(np.concatenate([np.array(x) for x in F[f'helper-{l_}-eyelashes-{k_}']]));V3=V.copy();ku=.25 if fr and k_=='2' else .72 if k_=='2' else .80
            for q in i_:
                h=bvh.find_nearest(Vector(V[q]))[0];V3[q]=V[q]*(1-ku)+np.array(h)*ku+np.array([0,-.004,0])
            netz('wimper'+l_+k_,V3,F[f'helper-{l_}-eyelashes-{k_}'],rand,1)
    netz('zahno',V,F['helper-upper-teeth'],stoff('zahn',.75,.3),1);netz('zahnu',V,F['helper-lower-teeth'],bpy.data.materials['zahn'],1)
    w0=math.radians(p.get('dreh',20));kam=np.array([math.sin(w0),-math.cos(w0),0])
    for c,a in zip(ac,aug):
        r=(a.max(0)-a.min(0))[0]/2*.985;bpy.ops.mesh.primitive_uv_sphere_add(radius=r,location=c,segments=160,ring_count=100);o=bpy.context.object;bpy.ops.object.shade_smooth();[o.data.materials.append(x) for x in(weiss,iris,rand,pup)]
        bl=kam*p.get('kontakt',.8)+np.array([0,-1,0])*(1-p.get('kontakt',.8))+np.array([p.get('blick',0),0,p.get('blickhoch',0)]);bl/=np.linalg.norm(bl);me=o.data;pc=np.empty(len(me.polygons)*3);me.polygons.foreach_get('center',pc);pc=pc.reshape(-1,3);co=pc@bl/np.linalg.norm(pc,axis=1);me.polygons.foreach_set('material_index',np.select([co>.978,co>.905,co>.878],[3,1,2],0).astype('i'))
        gl_=bl+np.array([-.16 if p['licht']['von'][0]<0 else .16,0,.20]);gl_/=np.linalg.norm(gl_);bpy.ops.mesh.primitive_uv_sphere_add(radius=.020,location=c+gl_*(r+.004));bpy.context.object.data.materials.append(hell)
    haarm=stoff('haar',p.get('haarton',.03),.45);oben=v[:,2].max();vorn=v[(abs(v[:,0])<.1)&(v[:,2]>hz+.3)][:,1].min();mitte=am[1]+.75
    # Ansatz: vorn hoch, über dem Ohr tief, im Nacken am tiefsten
    an=p.get('ansatz',0)
    def skalp(c):
        w=np.arctan2(abs(c[:,0]),-(c[:,1]-mitte))   # 0 vorn, pi hinten
        grenze=np.interp(w,[0,.45,.8,1.15,1.35,1.75,2.1,math.pi],[hz+.68+an,hz+.70+an*1.6,hz+.62+an*1.4,hz+.30,hz-.02,hz+.18,hz-.35,hz-.55]);return 1/(1+np.exp(-(c[:,2]-grenze)*40))
    skalp0=skalp;kg=p.get('kahl',0)
    def skalp(c):
        m=skalp0(c)
        if kg>.05:
            vorne=-(c[:,1]-mitte);o_=c[:,2]-hz;frei=np.clip((o_-(.95-.55*kg))*9,0,1)*np.clip((vorne+.2+1.1*kg)*4,0,1);m=m*(1-frei*min(1,.5+kg))
        return m
    sch0=p.get('scheitel',.25)
    def kamm(x):
        if p.get('kraus'):
            d=x-np.array([0,mitte,hz+.25]);d[:,2]+=.1;return d/np.linalg.norm(d,axis=1,keepdims=True)
        sch=sch0+.05*np.sin(x[:,1]*31)+.04*np.sin(x[:,1]*77+1)
        if p.get('zurueck'):
            d=np.stack([.15*x[:,0],1.0+0*x[:,0],np.where(x[:,1]>mitte,-.9,.05)],1);return d/np.linalg.norm(d,axis=1,keepdims=True)
        s_=np.sign(x[:,0]-sch);d=np.stack([s_*.8,np.where(x[:,1]<mitte,p.get('nachvorn',-.2),.5),-.35*np.ones(len(x))],1);return d/np.linalg.norm(d,axis=1,keepdims=True)
    muetze=p.get('kopfbedeckung')
    if p.get('haar',0)>0:
        N=p.get('dichte',42000);q,no=streu(v,n,f,(lambda c:skalp(c)*(c[:,2]<hz+.42)) if muetze in('muetze','hut') else skalp,N if not muetze else N//2,rnd);haare('haare',wachse(q,no,kamm,p['haar']*(1 if p.get('kraus') else np.interp(q[:,2],[hz-.2,hz+.45,hz+.95],[p.get('seiten',.35),p.get('seiten',.35)*.5+.45,1]))*(.8+.4*rnd.random(len(q))),(0 if p.get('kraus') else p.get('schwere',.18)),bvh,rnd,wirr=p.get('wirr',.12) if not p.get('kraus') else 1.5,kraus=bool(p.get('kraus')),k=7 if not p.get('kraus') else 10),.0030 if not p.get('kraus') else .0048,haarm)
    # Augenbrauen
    def brau(c):
        x=abs(c[:,0]);m=hz+.165+p.get('braue',0)+.05*np.sin(np.clip((x-.1)/.42,0,1)*2.4)*1;return ((x>.10)&(x<.54)&(abs(c[:,2]-m)<.032*(1.25-np.clip((x-.1)/.5,0,1)*.8))&(c[:,1]<am[1])).astype(float)
    q,no=streu(v,n,f,brau,p.get('brauen',420 if p.get('frau') else 900),rnd);haare('brauen',wachse(q,no,lambda x:np.stack([np.sign(x[:,0]),0*x[:,0],.25*np.ones(len(x))],1),.085*np.ones(len(q)),.02,bvh,rnd,k=4,wirr=.1,ab=.006),.0030,haarm)
    if p.get('bart',0)>0:
        art=p.get('bartart')
        def bartm(c):
            x=abs(c[:,0]);w_=np.clip(x/mbr,0,1.4);rand_=rot_oben+(ecke[2]-rot_oben)*w_**1.6;vorn_=c[:,1]<am[1]
            if art:   # nur auf der Oberlippe, zwischen Nase und Rot
                br=dict(schnauz=1.05,fett=1.12,normal=.92,schmal=.85)[art]*mbr;o_=rand_+.032 if art=='schmal' else nasenfuss-.012-.30*x
                return ((x<br)&(c[:,2]>rand_+.004)&(c[:,2]<np.maximum(o_,rand_+.022))&vorn_)*1.0
            hoch=np.interp(x,[0,.14,.25,.45,.62,.75],[nasenfuss-.02,nasenfuss-.02,nasenfuss-.06,hz-.50,hz-.25,hz+.02]);tief=hz-1.45
            m=1/(1+np.exp(-(hoch-c[:,2])*28))*(c[:,2]>tief)*(c[:,1]<mitte+.05);mi=np.where(c[:,2]>spalt,rot_oben-spalt,spalt-rot_unten)+.012;lip=((x/(mbr*1.02))**2+((c[:,2]-spalt)/mi)**2<1)&vorn_;return m*~lip
        q,no=streu(v,n,f,bartm,p.get('bartdichte',26000),rnd);ba=lambda x:np.stack([np.sign(x[:,0])*(.3 if not art else .55 if art=='fett' else 1.1),-.1+0*x[:,0],-1+0*x[:,0]],1)
        haare('bart',wachse(q,no,ba,p['bart']*(.6+.8*rnd.random(len(q))),.2,bvh,rnd,k=5,wirr=.10,ab=.010),.0032 if p['bart']>.06 else .0026,stoff('bart',p.get('bartton',p.get('haarton',.03)),.5))
    # Kleidung
    woll=stoff('wolle',p.get('pulli',.12),.95,[('w',6,.9),('n',30,.5)])
    nk=v[(v[:,2]<hz-1.35)&(v[:,2]>hz-1.6)&(abs(v[:,0])<.9)];hc=np.array([0,(nk[:,1].min()+nk[:,1].max())/2,hz-1.5]);ra=(nk[:,0].max()+.03,(nk[:,1].max()-nk[:,1].min())/2+.03)
    hi=np.unique(np.concatenate([np.array(x) for x in koerper]));me=bpy.data.meshes.new('k')
    klf=[x for x in koerper if V[x][:,2].mean()<hz-1.5];kl=netz('kleid',V,klf,stoff('jacke',p.get('jacke',.2),.8,[('n',1.6,.6),('n',8,.25)]));so=kl.modifiers.new('d','DISPLACE');so.strength=.2;so.mid_level=0
    hm=(0,hc[1]);kr=p.get('kragen','roll')
    if kr=='roll':
        for i in range(4):rohr('kragen'+str(i),bvh,hm,hz-1.62+i*.11,-.12,.05-.01*i,.085,woll,wellig=.012)
    else:
        for i in range(2):rohr('hemd'+str(i),bvh,hm,hz-1.60+i*.1,-.1,.03,.07,woll,wellig=.01)
        for i in range(3):rohr('kap'+str(i),bvh,hm,hz-1.78+i*.13,-.35,.12+.05*i,.15,bpy.data.materials['jacke'],flach=1.2,wellig=.05)
    if muetze=='muetze':
        mf=[x for x in koerper if V[x][:,2].min()>hz+np.interp(-(V[x][:,1].mean()-mitte),[-.9,0,.9],[-.12,.12,.36])];o=netz('muetze',V,mf,stoff('strick',p.get('hutton',.09),.95,[('w',9,1),('n',40,.5)]),3);d=o.modifiers.new('d','DISPLACE');d.strength=.13;d.mid_level=0
        so=o.modifiers.new('so','SOLIDIFY');so.thickness=.07;so.offset=1
        for i in range(4):rohr('rand',bvh,(0,mitte),hz+.36+.085*i,.42,.05,.065,bpy.data.materials['strick'],wellig=.006)
    if muetze=='stirnband':
        for i in range(2):rohr('stb'+str(i),bvh,(0,mitte),hz+.50+.11*i,.40,.03,.06,stoff('sb',p.get('hutton',.5),.9,[('n',30,.5)]),flach=1.4,wellig=.006)
    if muetze=='hut':
        fi=stoff('filz',p.get('hutton',.06),.95,[('n',20,.3)]);mf=[x for x in koerper if V[x][:,2].min()>hz+.42];V2=V.copy();zt=hz+.42;hoch=V2[:,2]>zt;V2[hoch,2]=zt+(V2[hoch,2]-zt)*1.28;V2[hoch,2]-=.34*np.exp(-(V2[hoch,0]/.22)**2)*np.clip((V2[hoch,2]-zt-.55)/.3,0,1);o=netz('hutk',V2,mf,fi,3);d=o.modifiers.new('d','DISPLACE');d.strength=.11;d.mid_level=0
        rohr('hutb',bvh,(0,mitte),hz+.56,.20,.05,.05,stoff('hb',.02,.6),flach=1.6)
        for i in range(5):rohr('kr'+str(i),bvh,(0,mitte),hz+.46+.014*i*i-.05*i,.20,.04+.085*i,.065,fi,flach=.35,wellig=.025)
    if p.get('brille')=='duenn':
        dr=stoff('draht',.02,.4)
        for c in ac:
            q_=bvh.ray_cast(Vector((c[0],-5,c[2]-.16)),Vector((0,1,0)))[0];y=min(q_.y,c[1]-.2)-.05;ring('rund',(c[0]*1.03,y,c[2]-.02),.235,.215,.075,dr,(math.radians(88),0,math.radians(6 if c[0]>0 else -6)))
            sx=1 if c[0]>0 else -1;kurv('buegel',[(c[0]*1.03+sx*.23,y+.02,c[2]+.03),(sx*.80,y+.25,c[2]+.05),(sx*.86,mitte-.05,c[2]+.03)],.014,dr)
        kurv('steg',[(ac[0][0]*.32,y-.02,ac[0][2]+.02),(0,y-.05,ac[0][2]+.06),(-ac[0][0]*.32,y-.02,ac[0][2]+.02)],.015,dr)
    elif p.get('brille'):
        hebt=.55 if p['brille']=='stirn' else 0;gl=stoff('glas',.01,.08);le=stoff('leder',.05,.6)
        for c in ac:
            zz=c[2]+hebt;hit=bvh.ray_cast(Vector((c[0],-5,zz)),Vector((0,1,0)))[0];y=min((hit.y if hit else c[1]-.2),c[1]-.16)-.07
            ring('fassung',(c[0],y,zz),.235,.235,.12,le,(math.radians(90-(18 if hebt else 4)),0,math.radians(10 if c[0]>0 else -10)),flach=.6)
            bpy.ops.mesh.primitive_cylinder_add(radius=.225,depth=.03,location=(c[0],y,zz),rotation=(math.radians(90-(18 if hebt else 4)),0,math.radians(10 if c[0]>0 else -10)),vertices=64);bpy.context.object.data.materials.append(gl)
        rohr('band',bvh,(0,mitte),hz+hebt+.03,.12,.01,.02,le,flach=2.4)
    cam=bpy.data.cameras.new('c');cam.lens=95;cam.sensor_width=36;o=bpy.data.objects.new('c',cam);s.collection.objects.link(o);s.camera=o
    w=math.radians(p.get('dreh',20));ho=math.radians(p.get('hoehe',0));zi=Vector((0,mitte-.25,hz-.18+p.get('rauf',0)));D=p.get('weite',8.9);o.location=zi+Vector((math.sin(w)*math.cos(ho)*D,-math.cos(w)*math.cos(ho)*D,math.sin(ho)*D));o.rotation_euler=(zi-o.location).to_track_quat('-Z','Y').to_euler();o.rotation_euler.rotate_axis('Z',math.radians(p.get('kipp',0)))
    s.render.filepath=raus;bpy.ops.render.render(write_still=True)
