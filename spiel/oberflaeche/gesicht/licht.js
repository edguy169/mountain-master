// Belichten und drucken, alles auf der Grafikkarte. Programme und Puffer bleiben bestehen, damit kein Klick etwas neu anlegt.
import*as T from'../fremd/three.js';import{korn,g as weich}from'./druck.js';
const{sin,cos,abs,sqrt,PI,max}=Math;
const VS=`precision highp float;attribute vec3 ton;attribute float breit;uniform mat4 licht;uniform vec3 auge,farbe;uniform float strich,viele;varying vec3 vP,vN,vC;varying vec4 vL;
void main(){vec3 p=position;if(strich>.5)p+=normalize(cross(normal,auge-p)+vec3(1e-6))*breit;vP=p;vN=normal;vC=viele>.5?ton:farbe;vL=licht*vec4(p,1.);gl_Position=projectionMatrix*viewMatrix*vec4(p,1.);}`;
const FS=`precision highp float;uniform sampler2D tief;uniform vec3 rich,auge,kopf;uniform float staerke,himmel,art,rau,korn,px,alter;varying vec3 vP,vN,vC;varying vec4 vL;
float h3(vec3 p){p=fract(p*.3183099+.1);p*=17.;return fract(p.x*p.y*p.z*(p.x+p.y+p.z));}
float no(vec3 x){vec3 i=floor(x),f=fract(x);f=f*f*(3.-2.*f);return mix(mix(mix(h3(i),h3(i+vec3(1,0,0)),f.x),mix(h3(i+vec3(0,1,0)),h3(i+vec3(1,1,0)),f.x),f.y),mix(mix(h3(i+vec3(0,0,1)),h3(i+vec3(1,0,1)),f.x),mix(h3(i+vec3(0,1,1)),h3(i+vec3(1,1,1)),f.x),f.y),f.z);}
float gl(float d,float b){return exp(-d*d/(b*b));}
// Falten: Stirn, Zornesfalte, Kraehenfuesse, Augenringe, von der Nase zum Mund, vom Mundwinkel nach unten, Hals
float falte(vec3 p){float f=smoothstep(kopf.y+.22,kopf.y-.12,p.y);float x=abs(p.x),z=p.z-kopf.z,ex=kopf.x,s,r=0.;float u=no(p*7.)-.5;
 s=(z+.035*sin(p.x*4.5+1.)+.03*u)/.12;r+=pow(.5+.5*cos(6.2832*s),7.)*smoothstep(.36,.46,z)*smoothstep(.90,.74,z)*smoothstep(.62,.36,x)*smoothstep(.10,.45,alter)*f;
 r+=gl(x-.075-.02*u,.018)*smoothstep(.08,.15,z)*smoothstep(.36,.26,z)*.9*f;
 vec2 q=vec2(x-ex-.21,z+.03);float w=atan(q.y,q.x),l=length(q);r+=pow(.5+.5*cos(w*8.5+.6),7.)*smoothstep(.04,.10,l)*smoothstep(.36,.20,l)*smoothstep(-.02,.04,q.x)*step(-.1,kopf.y+.75-p.y);
 s=x-ex;r+=gl(z+.235-.9*s*s+.02*u,.018)*smoothstep(.24,.12,abs(s))*.9*f;r+=gl(z+.315-.7*s*s-.10*s,.018)*smoothstep(.26,.14,abs(s))*smoothstep(.35,.7,alter)*f;
 s=clamp((-.34-z)/.52,0.,1.);r+=gl(x-(.20+.27*pow(s,.75))-.015*u,.026)*smoothstep(-.30,-.40,z)*smoothstep(-.96,-.84,z)*1.3*f;
 r+=gl(x-.40-.03*u-.05*(-.8-z),.020)*smoothstep(-.80,-.88,z)*smoothstep(-1.16,-1.04,z)*smoothstep(.3,.7,alter)*f;
 r+=gl(x-.60-.06*sin(z*6.)-.03*u,.022)*smoothstep(-.30,-.45,z)*smoothstep(-.95,-.75,z)*smoothstep(.5,.85,alter)*.7*f;
 return r*alter;}
float ber(vec3 p){if(art<1.5)return korn*(.008*no(p*6.)+.0025*no(p*24.))*(1.+alter)-.016*falte(p);if(art>5.5)return .012*sin(p.x*55.+p.y*55.)*korn+.006*no(p*60.);return korn*(.06*no(p*3.)+.012*no(p*14.));}
void main(){if(art>3.5&&art<4.5){gl_FragColor=vec4(vC*(himmel>.5?0.:1.)*staerke,1.);return;}
 vec3 V=normalize(auge-vP),N,C=vC;float d;
 if(art>1.5&&art<2.5){vec3 t=normalize(vN);float s=sqrt(max(0.,1.-pow(dot(t,rich),2.)));vec3 H=normalize(V+rich);float sp=pow(sqrt(max(0.,1.-pow(dot(t,H),2.))),40.);d=s*.45+sp*.012/max(.02,vC.r);}
 else{N=normalize(vN);if(!gl_FrontFacing&&dot(N,V)<0.)N=-N;if(korn>0.&&(art<1.5||art>4.5)){float e=.006;float b=ber(vP);vec3 g=vec3(ber(vP+vec3(e,0,0))-b,ber(vP+vec3(0,e,0))-b,ber(vP+vec3(0,0,e))-b)/e;N=normalize(N-(g-N*dot(g,N))*.9);}
  if(art>.5&&art<1.5&&alter>.01)C*=1.-.62*clamp(falte(vP),0.,1.);
  d=max(0.,dot(N,rich));if(art>.5&&art<1.5)d=max(0.,(dot(N,rich)+.08)/1.08);vec3 H=normalize(V+rich);float m=2./(rau*rau*rau*rau+.001);d+=d*pow(max(0.,dot(N,H)),m)*(m+2.)*.005/max(.05,vC.r);}
 vec3 q=vL.xyz/vL.w*.5+.5;float s=0.;float b=art>1.5&&art<2.5?.0035:.0025+.004*(1.-clamp(d,0.,1.));for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)s+=step(q.z-b,texture2D(tief,q.xy+vec2(i,j)*px).r);s/=9.;
 gl_FragColor=vec4(C*d*s*staerke,1.);}`;
const QV='varying vec2 u;void main(){u=uv;gl_Position=vec4(position.xy,0.,1.);}';
let W=null;
function welt(S){const R=new T.WebGLRenderer({antialias:false,alpha:true,preserveDrawingBuffer:true});R.setPixelRatio(1);R.setSize(S,S,false);R.autoClear=false;R.outputColorSpace=T.LinearSRGBColorSpace;
  const SM=1024,N=T.NearestFilter,Li=T.LinearFilter,ziel=(s,o={})=>new T.WebGLRenderTarget(s,s,{type:T.HalfFloatType,minFilter:Li,magFilter:Li,depthBuffer:false,...o});
  const sh=new T.WebGLRenderTarget(SM,SM,{depthTexture:new T.DepthTexture(SM,SM,T.UnsignedIntType),minFilter:N,magFilter:N}),gr=768,ein=ziel(gr,{depthBuffer:true,minFilter:N,magFilter:N}),su=ziel(gr),klein=ziel(64,{type:T.FloatType,minFilter:N,magFilter:N}),A=ziel(S),B=ziel(S),C=ziel(S/4),D=ziel(S/4),E=ziel(S/4),F=ziel(S/4);
  const qs=new T.Scene(),qc=new T.OrthographicCamera(-1,1,1,-1,0,1),qo=new T.Mesh(new T.PlaneGeometry(2,2));qo.frustumCulled=false;qs.add(qo);
  const M=(fs,u,o={})=>new T.ShaderMaterial({vertexShader:QV,fragmentShader:'precision highp float;varying vec2 u;'+fs,uniforms:Object.fromEntries(Object.entries(u).map(([k,v])=>[k,{value:v}])),depthTest:false,depthWrite:false,...o});
  const k3=korn(3,8),k40=korn(40,6),k64=weich(korn(64,7),6),tx=new Uint8ClampedArray(1024*1024*4);for(let i=0;i<k3.length;i++){tx[i*4]=k3[i]*255;tx[i*4+1]=k40[i]*255;tx[i*4+2]=k64[i]*255;tx[i*4+3]=255}const kt=new T.DataTexture(new Uint8Array(tx.buffer),1024,1024);kt.minFilter=kt.magFilter=Li;kt.wrapS=kt.wrapT=T.RepeatWrapping;kt.needsUpdate=true;
  const add=M('uniform sampler2D t;void main(){gl_FragColor=texture2D(t,u);}',{t:null},{blending:T.CustomBlending,blendSrc:T.OneFactor,blendDst:T.OneFactor,blendSrcAlpha:T.OneFactor,blendDstAlpha:T.OneFactor,transparent:true});
  const sr='vec3 sr(vec3 x){return mix(x*12.92,1.055*pow(clamp(x,.0031308,1.),vec3(1./2.4))-.055,step(.0031308,x));}';
  const lies=M('uniform sampler2D t;uniform float n;'+sr+'void main(){vec4 c=vec4(0.);for(int i=0;i<3;i++)for(int j=0;j<3;j++)c+=texture2D(t,u+(vec2(i,j)-1.)/192.);c/=9.;gl_FragColor=vec4(sr(c.rgb/max(c.a,1e-4)),c.a/n);}',{t:null,n:1});
  const ton=M('uniform sampler2D t;uniform float n,lo,hi,ton;'+sr+'void main(){vec4 c=texture2D(t,u);float a=c.a/n;float h=a>.001?sr(c.rgb/c.a).r:0.;gl_FragColor=vec4(pow(clamp((h-lo)/(hi-lo),0.,1.),.8)*ton,a,step(.5,a),1.);}',{t:null,n:1,lo:0,hi:1,ton:1});
  const bl=M('uniform sampler2D t;uniform vec2 d;uniform float s;void main(){vec4 c=vec4(0.);float w=0.;for(int i=-12;i<=12;i++){float x=float(i),g=exp(-x*x/(2.*s*s));if(g<.002)continue;c+=texture2D(t,u+d*x)*g;w+=g;}gl_FragColor=c/w;}',{t:null,d:new T.Vector2(),s:1});
  const vier=M('uniform sampler2D t;uniform float p;void main(){gl_FragColor=(texture2D(t,u+vec2(-p,-p))+texture2D(t,u+vec2(p,-p))+texture2D(t,u+vec2(-p,p))+texture2D(t,u+vec2(p,p)))/4.;}',{t:null,p:1/S});
  const holz=M(`uniform sampler2D t,fern,kant,korn_;uniform vec3 grund;void main(){vec3 c=texture2D(t,u).rgb;float ti=texture2D(fern,u).r,R=texture2D(kant,u).b;vec3 k=texture2D(korn_,u).rgb;vec2 q=vec2(u.x,1.-u.y)*${S}.;
   float ph=(q.y*${cos(.35).toFixed(5)}+q.x*${sin(.35).toFixed(5)}+ti*70.+k.z*26.)*6.28318/9.5,w=.5+.5*sin(ph),s=clamp((c.r-.3)/.4,0.,1.),e=s-w*.96-.02;e=mix(-1.,e,smoothstep(.285,.315,c.r));e=mix(e,1.,smoothstep(.685,.715,c.r));e+=(k.x-.5)*.22;float f=max(fwidth(e)*.75,.02),b=clamp(e/f*.5+.5,0.,1.);
   float A=smoothstep(.2,.8,c.b);if(A>.5&&R<.86)b=min(b,1.-smoothstep(.90,.82,R));vec3 pap=vec3(224.,215.,195.)/255.,tin=vec3(35.,33.,28.)/255.;vec3 h=grund*(1.+(k.x-.5)*.10+(k.y-.5)*.10);gl_FragColor=vec4(mix(h,mix(tin,pap,b),A),1.);}`,{t:null,fern:null,kant:null,korn_:kt,grund:new T.Vector3()});
  const male=(m,z)=>{qo.material=m;R.setRenderTarget(z);R.render(qs,qc)},blur=(von,ueber,nach,s)=>{const p=1/von.width;bl.uniforms.s.value=s;bl.uniforms.t.value=von.texture;bl.uniforms.d.value.set(p,0);male(bl,ueber);bl.uniforms.t.value=ueber.texture;bl.uniforms.d.value.set(0,p);male(bl,nach)};
  const sz=new T.Scene(),cam=new T.PerspectiveCamera(2*Math.atan(18/95)*180/PI,1,4,16),lc=new T.OrthographicCamera(-2.3,2.3,2.3,-2.3,.1,16),pool=[];cam.up.set(0,0,1);
  const platz=i=>{while(pool.length<=i){const u={};for(const k of['tief','rau','korn','art','viele','strich','staerke','himmel','alter'])u[k]={value:0};u.tief.value=null;u.px={value:1/SM};for(const k of['auge','rich','farbe','kopf'])u[k]={value:new T.Vector3()};u.licht={value:new T.Matrix4()};const a=new T.ShaderMaterial({vertexShader:VS,fragmentShader:FS,uniforms:u,side:T.DoubleSide}),t=new T.ShaderMaterial({vertexShader:VS,fragmentShader:'void main(){gl_FragColor=vec4(1.);}',uniforms:u,side:T.DoubleSide,colorWrite:false}),o=new T.Mesh(undefined,a);o.frustumCulled=false;sz.add(o);pool.push({o,a,t,u})}return pool[i]};
  return{R,S,gr,sh,ein,su,klein,A,B,C,D,E,F,add,lies,ton,vier,holz,male,blur,sz,cam,lc,platz,pool}}
function richtungen(l,nS,nH){const[a,h]=l.von.map(x=>x*PI/180),so=new T.Vector3(sin(a)*cos(h),-cos(a)*cos(h),sin(h)),r=[],t1=new T.Vector3().crossVectors(so,new T.Vector3(0,0,1)).normalize(),t2=new T.Vector3().crossVectors(so,t1),we=4.5*PI/180,S=[],H=[];
  for(let i=0;i<nS;i++){const q=sqrt((i+.5)/nS)*we,w=i*2.39996;S.push([so.clone().addScaledVector(t1,cos(w)*q).addScaledVector(t2,sin(w)*q).normalize(),l.sonne/PI/nS,0])}for(let i=0;i<nH;i++){const z=1-2*(i+.5)/nH,w=i*2.39996+.7,q=sqrt(1-z*z);H.push([new T.Vector3(q*cos(w),q*sin(w),z),l.himmel*1.7*4/nH,1])}return[...S,...H]}
export const FARBE={blau:[111,133,142],ocker:[196,150,84],rost:[176,102,76],moos:[132,140,104],sand:[205,192,163],grau:[126,128,126]};
export function zeichne(m,{sonne=3,himmel=9,ton=1,farbe='blau'}={}){const w=W||=welt(1024),{R,sz,cam,lc,pool}=w,Z=richtungen(m.licht,sonne,himmel),n=Z.length,mi=new T.Vector3(...m.mitte);
  cam.position.set(...m.kamera.von);cam.up.set(0,0,1);cam.lookAt(...m.kamera.nach);cam.rotateZ(m.kamera.kipp);cam.updateMatrixWorld();
  m.netze.forEach((q,i)=>{const p=w.platz(i),u=p.u;p.q=q;p.o.geometry=q.g;u.art.value=q.art;u.rau.value=q.rau;u.korn.value=q.korn;u.viele.value=+q.viele;u.strich.value=q.art==2?1:0;u.farbe.value.set(...q.farbe);u.alter.value=m.alter;u.kopf.value.set(...m.kopf)});for(let i=m.netze.length;i<pool.length;i++){pool[i].q=null;pool[i].o.visible=false}
  const da=pool.filter(p=>p.q);R.setClearColor(0,0);R.setRenderTarget(w.su);R.clear();
  Z.forEach(([d,st,hi],i)=>{lc.position.copy(mi).addScaledVector(d,8);const st_=abs(d.z)>.95;lc.up.set(st_?1:0,0,st_?0:1);lc.lookAt(mi);lc.updateMatrixWorld();lc.updateProjectionMatrix();const M=new T.Matrix4().multiplyMatrices(lc.projectionMatrix,lc.matrixWorldInverse),fern=mi.clone().addScaledVector(d,1e3);
    for(const p of da){p.o.material=p.t;p.u.auge.value.copy(fern);p.u.tief.value=null;p.o.visible=p.q.art!=4}R.setRenderTarget(w.sh);R.clear();R.render(sz,lc);
    cam.setViewOffset(w.gr,w.gr,((i*.754877)%1)-.5,((i*.569840)%1)-.5,w.gr,w.gr);for(const p of da){p.o.material=p.a;p.o.visible=true;p.u.auge.value.copy(cam.position);p.u.licht.value.copy(M);p.u.rich.value.copy(d);p.u.tief.value=w.sh.depthTexture;p.u.staerke.value=st;p.u.himmel.value=hi}R.setRenderTarget(w.ein);R.clear();R.render(sz,cam);w.add.uniforms.t.value=w.ein.texture;w.male(w.add,w.su)});
  w.lies.uniforms.t.value=w.su.texture;w.lies.uniforms.n.value=n;w.male(w.lies,w.klein);const b=new Float32Array(64*64*4);R.readRenderTargetPixels(w.klein,0,0,64,64,b);const h=[];for(let y=22;y<44;y++)for(let x=18;x<46;x++){const i=(y*64+x)*4;if(b[i+3]>.5)h.push(b[i])}h.sort((x,y)=>x-y);const hi=max(.02,(h[h.length*.93|0]||1)*1.02),lo=hi*.16;window.grenz=[lo,hi,h[h.length*.02|0]];
  const u=w.ton.uniforms;u.t.value=w.su.texture;u.n.value=n;u.lo.value=lo;u.hi.value=hi;u.ton.value=ton;w.male(w.ton,w.A);w.blur(w.A,w.B,w.A,1.6);w.vier.uniforms.t.value=w.A.texture;w.male(w.vier,w.C);w.blur(w.C,w.D,w.E,1);w.blur(w.C,w.D,w.F,3.5);
  const v=w.holz.uniforms;v.t.value=w.A.texture;v.kant.value=w.E.texture;v.fern.value=w.F.texture;v.grund.value.set(...FARBE[farbe].map(x=>x/255));w.male(w.holz,null);return R.domElement}
