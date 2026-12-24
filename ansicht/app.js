// Mountain Master, gemeinsame 3D-Ansicht. Liest Massive nach FORMAT.md aus massive/.
import * as THREE from 'three';
import {OrbitControls} from 'three/addons/controls/OrbitControls.js';
import {T} from './texte.js';
const BASIS='massive/',$=i=>document.getElementById(i),Q=new URLSearchParams(location.search),FOTO=Q.has('foto');
const S={zustand:0,farbe:0,haken:0,wissen:0,paint:[],route:null,hover:-1,plan:0,lade:0,bytes:0,t0:performance.now()};
let dirty=true;const neu=()=>{dirty=true};
function fehler(e){console.error(e);const f=$('fehler');f.style.display='block';f.textContent=T.fehler+' '+(e&&e.message||e)}
// Im Artifact liegen Binaerdateien verlustfrei als PNG vor (ansicht/packen.py), lokal und auf GitHub im Original
async function ausPng(u){if(S.teile===undefined)S.teile=await fetch('teile.json').then(r=>r.ok?r.json():{}).catch(()=>({}));const nt=S.teile[u];
 if(nt){const p=await Promise.all([...Array(nt).keys()].map(i=>einPng(u+'.'+i))),o=new Uint8Array(p.reduce((s,b)=>s+b.byteLength,0));let q=0;for(const b of p){o.set(new Uint8Array(b),q);q+=b.byteLength}return o.buffer}return einPng(u)}
async function einPng(u){const r=await fetch(u+'.png');if(!r.ok)throw new Error(u+' '+r.status);S.bytes+=+(r.headers.get('content-length')||0);const bm=await createImageBitmap(await r.blob(),{colorSpaceConversion:'none',premultiplyAlpha:'none'}),c=new OffscreenCanvas(bm.width,bm.height),x=c.getContext('2d',{willReadFrequently:true});x.drawImage(bm,0,0);
 const d=x.getImageData(0,0,bm.width,bm.height).data,n=bm.width*bm.height,o=new Uint8Array(n*3);for(let i=0,j=0;i<n;i++){o[j++]=d[4*i];o[j++]=d[4*i+1];o[j++]=d[4*i+2]}const l=o[0]|o[1]<<8|o[2]<<16|o[3]<<24;return o.buffer.slice(4,4+l)}
async function hol(u,art){S.lade++;lade();try{if(art!=='json'){if(S.png)return await ausPng(u);const r=await fetch(u).catch(()=>null);if(!r||!r.ok){const b=await ausPng(u);S.png=true;return b}S.bytes+=+(r.headers.get('content-length')||0);return art==='gz'?await new Response(r.body.pipeThrough(new DecompressionStream('gzip'))).arrayBuffer():await r.arrayBuffer()}
 const r=await fetch(u);if(!r.ok)throw new Error(u+' '+r.status);S.bytes+=+(r.headers.get('content-length')||0);return await r.json()}finally{S.lade--;lade()}}
function lade(){$('lade').style.display=S.lade?'block':'none';$('lade').textContent=T.laedt+' '+S.lade;if(!S.lade)neu()}
// ---------- Farben ----------
const PAL=[[.6,.6,.6],[.25,.66,.3],[.5,.78,.3],[.78,.84,.25],[.96,.82,.2],[.97,.62,.16],[.93,.4,.14],[.83,.2,.14],[.58,.1,.16],[.2,.05,.12],[.06,.02,.05]];
const PALB=[[.6,.6,.6],[.99,.91,.14],[.74,.87,.15],[.48,.82,.32],[.21,.72,.47],[.12,.62,.53],[.15,.5,.56],[.21,.37,.55],[.27,.22,.5],[.27,.05,.33],[.08,.0,.12]];
const GEF=[[.3,.68,.32],[.93,.85,.25],[.95,.55,.15],[.82,.16,.14]],ARTF=[[.86,.78,.56],[.7,.76,.8],null,[.25,.5,.9]];
const pal=()=>$('blind').checked?PALB:PAL,HW=[0,4,6,8,4];
function wert(i){const F=S.F;let w=Math.max(F.fels[i],F.eis[i]);if(S.haken&&F.fels[i]>=6&&F.haken[i])w=Math.max(Math.min(F.fels[i],HW[F.haken[i]]),F.eis[i]);return w}
function gefahr(i){const F=S.F;return Math.max(F.gefahr_law[i],F.gefahr_stein[i],F.gefahr_serac[i])}
function feldfarbe(i){const F=S.F,f=S.farbe;if(f===0){const a=F.art[i];return a===2?pal()[wert(i)]:ARTF[a]}
  const v=f===1?gefahr(i):f===2?F.gefahr_law[i]:f===3?F.gefahr_stein[i]:f===4?F.gefahr_serac[i]:f===5?F.wechte[i]:3-F.lager[i];return GEF[v]}
// ---------- Renderer ----------
const cv=$('gl'),R=new THREE.WebGLRenderer({canvas:cv,antialias:!FOTO,preserveDrawingBuffer:FOTO,powerPreference:'high-performance'});
const mobil=Math.min(innerWidth,innerHeight)<600;R.setPixelRatio(FOTO?1:Math.min(devicePixelRatio,mobil?1.5:2));
const szene=new THREE.Scene(),kam=new THREE.PerspectiveCamera(38,1,8,160000),strg=new OrbitControls(kam,cv);
strg.enableDamping=true;strg.dampingFactor=.09;strg.maxPolarAngle=Math.PI*.497;strg.zoomSpeed=1.1;strg.screenSpacePanning=false;strg.addEventListener('change',neu);
const U={uFeld:{value:null},uZust:{value:null},uMaske:{value:null},uSchatten:{value:null},uFeldB:{value:1024},uGr:{value:new THREE.Vector2(1,1)},uMaskeGr:{value:new THREE.Vector2(1,1)},uRes:{value:4},
 uSonne:{value:new THREE.Vector3(.3,.8,.5)},uKamera:{value:new THREE.Vector3()},uMaus:{value:new THREE.Vector3(1e9,0,0)},uHover:{value:-1},uZustand:{value:0},uFarbe:{value:0},uSchnee:{value:0},uWissen:{value:0},uPick:{value:0},
 uFels:{value:new THREE.Vector3(.78,.74,.68)},uPal:{value:PAL.map(c=>new THREE.Vector3(...c))},uGef:{value:GEF.map(c=>new THREE.Vector3(...c))},uHatMaske:{value:0},uFeldN:{value:1}};
const VS=`out vec2 vUv;out vec3 vWelt;out vec3 vN;uniform sampler2D uMaske,tNormal;uniform vec2 uMaskeGr;uniform float uRes,uHatMaske;
#ifndef WAND
out float vM;out vec2 vHinten;
#endif
void main(){vUv=uv;vec4 w=modelMatrix*vec4(position,1.);vWelt=w.xyz;vN=normal;
#ifndef WAND
 vM=0.;
 // unter einem Wandnetz (Maske 255) tritt das Gelaende ganz in den Berg zurueck, so gibt es weder Loecher noch doppelte Flaechen. Die Maske wird je Zelle gelesen,
 // nicht verwischt, sonst wich das Gelaende am Rand nur halb zurueck und schaute in Zacken hervor (Schritt 4c, Punkt 8). Am Rand liegt das Gelaende knapp hinter dem Netz (polygonOffset in mat)
 if(uHatMaske>.5){vec2 tg=vec2(textureSize(uMaske,0));float m=step(.9,texelFetch(uMaske,ivec2(clamp(floor((w.xz/uRes+.5)/uMaskeGr*tg),vec2(0.),tg-1.)),0).r);vec3 n=texture(tNormal,uv).xyz*2.-1.;w.xz-=normalize(n.xz+vec2(1e-4))*16.*m;w.y-=9.*m;vM=m;}
 vHinten=(projectionMatrix*(viewMatrix*w-vec4(0.,0.,40.,0.))).zw;      // Tiefe eines Punkts 40 m weiter hinten
#endif
 gl_Position=projectionMatrix*viewMatrix*w;}`;
const FS=`precision highp float;precision highp sampler2D;
uniform sampler2D tId,tNormal,tBild,uFeld,uZust,uMaske,uSchatten;uniform vec2 uIdGr,uGr,uMaskeGr;uniform vec4 uBildT;uniform vec3 uSonne,uKamera,uMaus,uPal[11],uGef[4];
uniform float uHover,uZustand,uFarbe,uSchnee,uWissen,uFeldB,uRes,uHatMaske,uFeldN;uniform vec3 uFels;uniform int uPick;in vec2 vUv;in vec3 vWelt;in vec3 vN;layout(location=0) out vec4 farbe;
#ifndef WAND
in float vM;in vec2 vHinten;
// Dreiecke, die von der letzten freien Zelle am Wandfuss bis zu einer Zelle unter dem Wandnetz reichen, sind Hunderte Meter hoch und liegen mal vor, mal hinter dem Netz (helle Zacken am El Capitan,
// Schritt 4d). Ab ein paar Metern neben der freien Zelle rueckt das Gelaende beim Zeichnen 40 m nach hinten: das Netz gewinnt immer, und wo es kein Netz gibt, schliesst das Gelaende weiter die Luecke
float hinten(){vec3 px=dFdx(vWelt),py=dFdy(vWelt);float mx=dFdx(vM),my=dFdy(vM),a=dot(px,px),b=dot(px,py),c=dot(py,py),g=(c*mx*mx-2.*b*mx*my+a*my*my)/max(a*c-b*b,1e-9);return vM<=0.?0.:smoothstep(2.,8.,vM/sqrt(max(g,1e-9)));}
#endif
float fid(ivec2 p){p=clamp(p,ivec2(0),ivec2(uIdGr)-1);vec4 c=texelFetch(tId,p,0);return floor(c.r*255.+.5)+floor(c.g*255.+.5)*256.+floor(c.b*255.+.5)*65536.;}
float h1(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
float vn(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h1(i),h1(i+vec2(1,0)),f.x),mix(h1(i+vec2(0,1)),h1(i+vec2(1,1)),f.x),f.y);}
float fbm(vec2 p){return vn(p)*.5+vn(p*2.03)*.3+vn(p*4.1)*.2;}
// steiler Fels bekommt eine eigene Struktur statt des verzogenen Satellitenbilds: Granit mit senkrechten Wasserstreifen und Rissen, fein genug fuer die Naehe.
// Die Grundfarbe uFels kommt aus dem hellen Fels im Bild rund um die Waende. Wandnetz und Gelaende benutzen dieselbe Formel, so passen Farbton und Helligkeit zusammen
vec3 fels(vec3 w,float dist){float q=w.x*.83+w.z*.56;float gross=fbm(vec2(q*.006,w.y*.004)+w.zx*.002);float str=fbm(vec2(q*.11,w.y*.006));float str2=fbm(vec2(q*.45+3.,w.y*.02));
 vec3 c=uFels*(.86+.26*gross);c=mix(c,c*vec3(.7,.69,.7),smoothstep(.56,.8,str)*.75);c*=.93+.14*str2;
 float nah=1.-smoothstep(150.,900.,dist);float riss=1.-smoothstep(0.,.035,abs(vn(vec2(q*.3,w.y*.012))-.5));c=mix(c,c*.62,riss*.55*nah);c*=1.+nah*(fbm(vec2(q*1.7,w.y*1.3))-.5)*.22;return c;}
float anWand(vec2 xz){float s=0.;for(int k=0;k<12;k++){float a=float(k)*2.618,r=(k<4?8.:(k<8?16.:26.));s+=step(.5,texture(uMaske,((xz+r*vec2(cos(a),sin(a)))/uRes+.5)/uMaskeGr).r);}return smoothstep(0.,.55,s/12.);}
void main(){
 if(vWelt.x<0.||vWelt.z<0.||vWelt.x>uGr.x||vWelt.z>uGr.y)discard;
#ifndef WAND
 gl_FragDepth=mix(gl_FragCoord.z,vHinten.x/vHinten.y*.5+.5,hinten());
#endif
 vec2 p=vUv*uIdGr-.5;ivec2 i0=ivec2(floor(p));vec2 f=fract(p);
 float a=fid(i0),b=fid(i0+ivec2(1,0)),c=fid(i0+ivec2(0,1)),d=fid(i0+ivec2(1,1));
 float wa=(1.-f.x)*(1.-f.y),wb=f.x*(1.-f.y),wc=(1.-f.x)*f.y,wd=f.x*f.y;
 float sa=wa+(b==a?wb:0.)+(c==a?wc:0.)+(d==a?wd:0.),sb=wb+(a==b?wa:0.)+(c==b?wc:0.)+(d==b?wd:0.),sc=wc+(a==c?wa:0.)+(b==c?wb:0.)+(d==c?wd:0.),sd=wd+(a==d?wa:0.)+(b==d?wb:0.)+(c==d?wc:0.);
 float id=a,best=sa;if(sb>best){best=sb;id=b;}if(sc>best){best=sc;id=c;}if(sd>best){best=sd;id=d;}
 float zw=0.;if(a!=id)zw=max(zw,sa);if(b!=id)zw=max(zw,sb);if(c!=id)zw=max(zw,sc);if(d!=id)zw=max(zw,sd);
 float dist=length(vWelt-uKamera);
 if(uPick==1){farbe=vec4(mod(id,256.)/255.,mod(floor(id/256.),256.)/255.,floor(id/65536.)/255.,1.);return;}
 if(uPick==2){float q=min(dist,131071.)*128.;farbe=vec4(mod(q,256.)/255.,mod(floor(q/256.),256.)/255.,floor(q/65536.)/255.,1.);return;}
 float rand=1.-smoothstep(0.,length(fwidth(p))*1.3+.02,best-zw);
 bool leer=id>=uFeldN;      // ausserhalb des Stuecks (Streifen der Nachbarn) gibt es Gelaende, aber keine Felder
 ivec2 fp=leer?ivec2(0):ivec2(int(mod(id,uFeldB)),int(floor(id/uFeldB)));vec4 fd=texelFetch(uFeld,fp,0);vec4 zs=texelFetch(uZust,fp,0)*255.;
 if(leer){rand=0.;fd=vec4(0.);zs=vec4(0.);}
 rand*=mix(1.,1.-smoothstep(500.,1000.,dist),step(7.5,mod(floor(fd.g*255.+.5),16.)));      // weitab grosse Felder zeigen ihre Linien nur aus der Naehe
#ifdef WAND
 vec3 n=normalize(vN);if(dot(n,uKamera-vWelt)<0.)n=-n;
 vec3 alb=fels(vWelt,dist);
#else
 vec3 n=normalize(texture(tNormal,vUv).xyz*2.-1.);
 vec3 alb=texture(tBild,(vUv*513.-.5)/512.*uBildT.zw+uBildT.xy).rgb;alb=pow(alb,vec3(.92))*1.08;
 float nah=1.-smoothstep(300.,2500.,dist);alb*=1.+nah*(fbm(vWelt.xz*.22)-.5)*.35*(1.+step(n.y,.7));
 // steiles Gelaende und der Rand zu einem Wandnetz gehen ueber rund 25 m in die Felsstruktur ueber
 float fs=smoothstep(.74,.56,n.y);if(uHatMaske>.5)fs=max(fs,anWand(vWelt.xz));
 // das Luftbild liegt von oben auf dem Gelaende und zieht sich an steilen Flaechen in die Laenge: entscheidend ist die Flaeche, die wirklich gezeichnet wird
 // (in groben Kacheln ist die Steilheit aus den Hoehen glatter als die Flaeche). Ab rund 55 Grad Felsstruktur statt gestrecktem Bild
 vec3 ng=normalize(cross(dFdx(vWelt),dFdy(vWelt)));fs=max(fs,smoothstep(.62,.48,abs(ng.y)));alb=mix(alb,fels(vWelt,dist),fs);
 alb=mix(alb,vec3(.95,.96,.99),uSchnee*smoothstep(.55,.8,n.y)*(.6+.4*fbm(vWelt.xz*.01)));
#endif
 float sch=texture(uSchatten,vWelt.xz/uGr).r;float dif=max(dot(n,uSonne),0.);
 vec3 col=alb*(vec3(.36,.42,.52)*(.72+.28*n.y)+vec3(1.08,1.,.88)*dif*mix(.12,1.,sch));
 // Felder
 float wertf=floor(fd.r*255.+.5);float fl=floor(fd.g*255.+.5);float art=mod(fl,4.);float gb=floor(fd.b*255.+.5);float ab=floor(fd.a*255.+.5);
 float law=mod(gb,4.),stn=mod(floor(gb/4.),4.),ser=mod(floor(gb/16.),4.),spa=floor(gb/64.),lag=mod(ab,4.),wec=mod(floor(ab/4.),4.),rk=mod(floor(fl/16.),2.),sdir=floor(fl/32.);
 vec3 fc;if(uFarbe<.5){fc=art>1.5&&art<2.5?uPal[int(wertf)]:(art<.5?vec3(.86,.78,.56):(art<1.5?vec3(.7,.76,.8):vec3(.25,.5,.9)));}
 else{float g=uFarbe<1.5?max(law,max(stn,ser)):uFarbe<2.5?law:uFarbe<3.5?stn:uFarbe<4.5?ser:uFarbe<5.5?wec:3.-lag;fc=uGef[int(g)];}
 fc=mix(fc,vec3(.55),uWissen>2.5?1.:uWissen*.3);
 float zeig=uZustand<.5?0.:(uZustand<1.5?1.:step(1.5,zs.r));float gemalt=step(.5,zs.r)*step(zs.r,1.5);
 float deck=zeig*.62;if(gemalt>.5)deck=.8;if(leer)deck=0.;
 vec3 uc=fc;
 if(uFarbe<.5&&zeig>.5&&uWissen<2.5){vec2 q=gl_FragCoord.xy;
  if(law>.5){float P=20.-law*4.5;uc=mix(uc,uc*.35,step(abs(fract((q.x+q.y)/P)-.5),.1));}
  if(stn>.5){float P=15.-stn*2.5;uc=mix(uc,uc*.45,step(length(fract(q/P)-.5),.13));}
  if(ser>.5){float P=20.-ser*4.5;float y=q.y+abs(fract(q.x/9.)-.5)*9.;uc=mix(uc,vec3(.95),step(abs(fract(y/P)-.5),.09));}
  // Spalten: kurze gezackte Risse in der Richtung, in der sie laufen. Die Richtung der Welt wird auf den Bildschirm gebracht und auf 16tel gerundet, damit die Striche ueber Felder durchlaufen
  if(spa>.5){float an=sdir*.3927;float u=dot(vWelt.xz,vec2(cos(an),sin(an)));vec2 g=vec2(dFdx(u),dFdy(u));float sa=floor(atan(g.x,-g.y)/.3927+.5)*.3927;vec2 r=vec2(q.x*cos(sa)+q.y*sin(sa),q.y*cos(sa)-q.x*sin(sa));
   float P=27.-spa*5.5;float row=floor(r.y/P);float lx=r.x+row*13.;float zz=(abs(fract(lx/9.)-.5)-.25)*7.;uc=mix(uc,vec3(.05,.13,.45),step(abs((fract(r.y/P)-.5)*P-zz),1.25)*step(fract(lx/30.),.6));}
  // Randkluft: durchgehende Linie quer zum Hang (alle 20 Hoehenmeter eine)
  if(rk>.5){float hy=vWelt.y/20.;uc=mix(uc,vec3(.62,.1,.6),1.-smoothstep(1.,1.8,abs(fract(hy)-.5)/max(fwidth(hy),1e-5)));}
  // Wechten: Reihen kleiner Boegen
  if(wec>.5){float P=21.-wec*4.;vec2 c=vec2(q.x/13.+floor(q.y/P)*.5,q.y/P);vec2 e=vec2(fract(c.x)-.5,fract(c.y)*P/13.-.15);uc=mix(uc,vec3(.35,.8,.98),step(abs(length(e)-.38),.085)*step(.15,e.y+.15)*step(0.,e.y));}}
 col=mix(col,uc*(.55+.45*dot(col,vec3(.33))/max(dot(alb,vec3(.33)),.05)),deck);
 float mr=1.-clamp(length(vWelt-uMaus)/520.,0.,1.);float kant=uZustand<.5?mr*mr*.85:(zeig*.75*clamp(1.7-dist/6000.,.25,1.)+ (1.-zeig)*mr*mr*.6);
 col=mix(col,vec3(.05,.06,.08),rand*kant);
 if(abs(id-uHover)<.5)col=mix(col,vec3(1.,.97,.8),.28+.2*rand);
 if(gemalt>.5)col=mix(col,vec3(1.),rand*.7);
 float dunst=1.-exp(-dist*.000035);col=mix(col,vec3(.66,.75,.88),dunst);
 farbe=vec4(col,1.);}`;
function mat(wand,un){return new THREE.ShaderMaterial({glslVersion:THREE.GLSL3,vertexShader:(wand?'#define WAND\n':'')+VS,fragmentShader:(wand?'#define WAND\n':'')+FS,uniforms:Object.assign({},U,un),side:THREE.DoubleSide,polygonOffset:!wand,polygonOffsetFactor:wand?0:4,polygonOffsetUnits:wand?0:8})}      // Gelaende liegt beim Zeichnen knapp hinter den Wandnetzen
// ---------- Himmel ----------
const himmel=new THREE.Mesh(new THREE.SphereGeometry(150000,24,12),new THREE.ShaderMaterial({side:THREE.BackSide,depthWrite:false,uniforms:{uSonne:U.uSonne},vertexShader:'varying vec3 r;void main(){r=position;gl_Position=projectionMatrix*viewMatrix*vec4(position+cameraPosition,1.);}',
 fragmentShader:'varying vec3 r;uniform vec3 uSonne;void main(){vec3 d=normalize(r);float h=clamp(d.y,0.,1.);vec3 c=mix(vec3(.72,.8,.9),vec3(.25,.45,.78),pow(h,.55));c+=vec3(1.,.85,.6)*pow(max(dot(d,uSonne),0.),180.)*.9+vec3(.3,.25,.15)*pow(max(dot(d,uSonne),0.),8.)*.35;gl_FragColor=vec4(c,1.);}'}));
himmel.frustumCulled=false;szene.add(himmel);
// ---------- Massiv laden ----------
const welt=new THREE.Group();szene.add(welt);let kacheln=new Map(),wandnetze=[],linieRoute=null,liniePaint=null;
// ---------- gepackte Dateien (Schritt 4c, FORMAT.md am Ende): Byteebenen, Differenzen, Gelaende in Stufen ----------
function ausEbenen(b,o,n,k){const u=new Uint8Array(b,o,n*k),r=new Uint8Array(n*k);for(let e=0;e<k;e++){const q=e*n;for(let i=0;i<n;i++)r[i*k+e]=u[q+i]}return r}
const uz=v=>((v>>>1)^-(v&1));
function felderAus(b,fj){const n=new DataView(b).getUint32(4,true),T={f4:4,u1:1,u2:2,u4:4,i2:2};let o=8,tot=0;for(const c of fj.spalten)tot=Math.max(tot,c.von+n*T[c.typ]);const out=new Uint8Array(tot);for(const c of fj.spalten){const k=T[c.typ];out.set(ausEbenen(b,o,n,k),c.von);o+=n*k}return out.buffer}
function nachbarnAus(b){const m=new DataView(b).getUint32(4,true),da=new Uint32Array(ausEbenen(b,8,m,4).buffer),db=new Uint32Array(ausEbenen(b,8+4*m,m,4).buffer),l=new Uint16Array(ausEbenen(b,8+8*m,m,2).buffer),dz=new Uint16Array(ausEbenen(b,8+10*m,m,2).buffer),out=new ArrayBuffer(12*m),ov=new DataView(out);let a=0;
 for(let i=0;i<m;i++){a+=da[i];ov.setUint32(12*i,a,true);ov.setUint32(12*i+4,a+db[i],true);ov.setUint16(12*i+8,l[i],true);ov.setInt16(12*i+10,uz(dz[i]),true)}return out}
function mmw2(b){const dv=new DataView(b);if(dv.getUint8(3)!==0x33)return b;const l=dv.getUint32(4,true),K=JSON.parse(new TextDecoder().decode(new Uint8Array(b,8,l)));let n=0;for(const k of K)n+=k.nu*k.nv;let o=8+l;
 const X=new Uint32Array(ausEbenen(b,o,n,4).buffer);o+=4*n;const Y=new Uint32Array(ausEbenen(b,o,n,4).buffer);o+=4*n;const G=new Uint8Array(b,o,n);o+=n;const FE=new Uint32Array(ausEbenen(b,o,n,4).buffer);o+=4*n;const ST=new Uint8Array(b,o,n);
 const out=new Uint8Array(8+l+14*n);out.set(new Uint8Array(b,0,8+l));out[3]=0x32;let p=0,q=8+l;
 for(const k of K){const nu=k.nu,nv=k.nv,m=nu*nv,xa=new Uint32Array(m),ya=new Uint32Array(m),fe=new Uint32Array(m);
  for(const [A,D] of [[xa,X],[ya,Y]]){let s=0;for(let u=0;u<nu;u++){s=(s+uz(D[p+u]))>>>0;A[u]=s}for(let i=nu;i<m;i++)A[i]=(A[i-nu]+uz(D[p+i]))>>>0}
  for(let v=0;v<nv;v++){let s=0;for(let u=0;u<nu;u++){const i=v*nu+u;s=(s+uz(FE[p+i]))>>>0;fe[i]=s}}
  out.set(new Uint8Array(xa.buffer),q);out.set(new Uint8Array(ya.buffer),q+4*m);out.set(G.subarray(p,p+m),q+8*m);out.set(new Uint8Array(fe.buffer),q+9*m);out.set(ST.subarray(p,p+m),q+13*m);q+=14*m;p+=m}
 return out.buffer}
function hoch(e,X,Y){const n=513,h0=(X&1)*256,v0=(Y&1)*256,U=new Int32Array(n*n);      // wie packung.hoch: ganzzahlig bilinear aus der Elternkachel
 for(let i=0;i<n;i++){const a0=(v0+(i>>1))*n,a1=a0+n,oi=i&1;for(let j=0;j<n;j++){const c=h0+(j>>1),oj=j&1,a=e[a0+c];U[i*n+j]=!oi?(!oj?a:(a+e[a0+c+1]+1)>>1):(!oj?(a+e[a1+c]+1)>>1:(a+e[a0+c+1]+e[a1+c]+e[a1+c+1]+2)>>2)}}return U}
function spalten(fj,buf){const F={},typ={f4:Float32Array,u1:Uint8Array,u2:Uint16Array,u4:Uint32Array,i2:Int16Array};for(const c of fj.spalten){const Ty=typ[c.typ];F[c.name]=new Ty(buf.slice(c.von,c.von+fj.n*Ty.BYTES_PER_ELEMENT))}return F}
async function ladeMassiv(e){
 for(const k of kacheln.values())k.weg();kacheln=new Map();kq.clear();while(welt.children.length)welt.remove(welt.children[0]);wandnetze=[];S.paint=[];S.route=null;S.hover=-1;$('karte').style.display='none';
 const O=BASIS+e.ordner+'/';S.O=O;const K=S.K=await hol(O+'massiv.json','json');const [fj,fb,nb,ro,or]=await Promise.all([hol(O+'felder.json','json'),hol(O+'felder.json','json').then(fj=>fj.datei?hol(O+fj.datei,'gz').then(b=>felderAus(b,fj)):hol(O+'felder.bin')),hol(O+'nachbarn.json','json').then(nj=>nj.datei?hol(O+nj.datei,'gz').then(nachbarnAus):hol(O+'nachbarn.bin')),hol(O+'routen.json','json'),hol(O+'orte.json','json')]);
 S.fj=fj;S.n=fj.n;S.F=spalten(fj,fb);S.routen=ro.map(r=>{if(!r.folgt)return r;const z=ro.find(q=>q.id===r.folgt);return z?{...z,id:r.id,name:r.name,offen:r.offen,quellen:r.quellen,folgt:r.folgt}:r}).filter(r=>r.felder.length||!r.folgt);S.orte=or;
 const dv=new DataView(nb),m=nb.byteLength/12,grad=new Uint32Array(S.n+1);for(let i=0;i<m;i++){grad[dv.getUint32(i*12,true)+1]++;grad[dv.getUint32(i*12+4,true)+1]++}
 for(let i=0;i<S.n;i++)grad[i+1]+=grad[i];const ziel=new Uint32Array(2*m),lang=new Uint16Array(2*m),dz=new Int16Array(2*m),pos=grad.slice(0,S.n);
 for(let i=0;i<m;i++){const a=dv.getUint32(i*12,true),b=dv.getUint32(i*12+4,true),l=dv.getUint16(i*12+8,true),z=dv.getInt16(i*12+10,true);ziel[pos[a]]=b;lang[pos[a]]=l;dz[pos[a]++]=z;ziel[pos[b]]=a;lang[pos[b]]=l;dz[pos[b]++]=-z}
 S.nb={start:grad,ziel,lang,dz};
 U.uGr.value.set(K.groesse[0],K.groesse[1]);if(K.felsfarbe)U.uFels.value.set(...K.felsfarbe);U.uRes.value=K.raster.res;U.uMaskeGr.value.set(K.raster.nx,K.raster.ny);
 const hh=Math.ceil(S.n/1024);S.feldDat=new Uint8Array(1024*hh*4);S.zustDat=new Uint8Array(1024*hh*4);
 U.uFeld.value=new THREE.DataTexture(S.feldDat,1024,hh,THREE.RGBAFormat);U.uZust.value=new THREE.DataTexture(S.zustDat,1024,hh,THREE.RGBAFormat);feldTex();zustTex();
 U.uFeldN.value=S.n;if(K.maske){const t=await new THREE.TextureLoader().loadAsync(O+(K.maske_ansicht||K.maske));t.flipY=false;t.minFilter=t.magFilter=THREE.LinearFilter;t.generateMipmaps=false;t.needsUpdate=true;U.uMaske.value=t;U.uHatMaske.value=1}else U.uHatMaske.value=0;
 // grobe Hoehen fuer Schatten, Kamera und feste Kacheln
 const py=K.pyramide,st=py.stufen[Math.min(1,py.stufen.length-1)];S.gn=[st.nx,st.ny];S.gres=st.res;S.gh=new Float32Array(st.nx*st.ny);
 await Promise.all(py.vorhanden[st.stufe].map(async([X,Y])=>{const k=await holKachel(st.stufe,X,Y);for(let i=0;i<513;i++){const gi=Y*512+i;if(gi>=st.ny)break;for(let j=0;j<513;j++){const gj=X*512+j;if(gj>=st.nx)break;S.gh[gi*st.nx+gj]=k.h[i*513+j]}}}));
 schatten();
 S.fest=[];S.ansichten=[];S.wdat=null;S.adat=null;
 if(K.wandnetze_dateien){      // grosses Stueck: je Einheit eine Datei, geladen wird nur, was in der Naehe liegt
  S.wdat=K.wandnetze_dateien.map(d=>({datei:d,z:'neu',box:[1e9,1e9,-1e9,-1e9],netze:[]}));for(const w of K.wandnetze_liste){const b=S.wdat[w.datei].box;b[0]=Math.min(b[0],w.ort[0]);b[1]=Math.min(b[1],w.ort[1]);b[2]=Math.max(b[2],w.ort[0]);b[3]=Math.max(b[3],w.ort[1])}
  S.adat=(K.ansichten_dateien||[]).map(d=>({datei:d,z:null}))}
 else{if((K.wandnetze||[]).length)for(const w of await ladeWaende(O+(K.wandnetze_datei||'waende/netze.mmw'))){wandnetze.push(w);if(!w.selbst)S.fest.push(w.box)}
  S.ansichten=K.ansichten_datei?await ladeAnsichten(O+K.ansichten_datei):[]}
 $('quellen').textContent=(K.hinweise||[]).join(' · ');liste();legende();wandwahl();
 const g=K.groesse,ziel0=K.waende&&K.waende[0]?K.waende[0].mitte:[g[0]/2,g[1]/2,(K.zmin+K.zmax)/2];
 strg.target.set(ziel0[0],ziel0[2],ziel0[1]);kam.position.set(ziel0[0]-2200,ziel0[2]+900,ziel0[1]+4200);strg.update();orteBauen();neu();
}
// Wandnetze einer Einheit laden und wieder freigeben
function wandDatei(i){const e=S.wdat[i];if(!e.p)e.p=(async()=>{e.z='lädt';const O=S.O;try{const l=await ladeWaende(O+e.datei);if(S.O!==O){l.forEach(w=>{welt.remove(w.mesh)});return}e.netze=l;wandnetze.push(...l);e.z='da';S.wandAlt=true;neu()}catch(x){e.z='fehlt';console.warn(x)}})();e.zuletzt=performance.now();return e.p}
function wandWeg(i){const e=S.wdat[i];for(const w of e.netze){welt.remove(w.mesh);w.mesh.geometry.dispose();w.mesh.material.uniforms.tId.value.dispose();w.mesh.material.dispose()}wandnetze=wandnetze.filter(w=>!e.netze.includes(w));e.netze=[];e.z='neu';e.p=null}
function wandNah(){if(!S.wdat)return;const c=strg.target,ab=b=>Math.hypot(Math.max(b[0]-c.x,0,c.x-b[2]),Math.max(b[1]-c.z,0,c.z-b[3]));const h=kam.position.distanceTo(c);
 S.wdat.forEach((e,i)=>{const d=ab(e.box);if(d<3000+Math.min(h,9000)*.6){if(e.z==='neu')wandDatei(i);else e.zuletzt=performance.now()}});
 const da=S.wdat.map((e,i)=>[e,i]).filter(([e])=>e.z==='da').sort((a,b)=>a[0].zuletzt-b[0].zuletzt);for(const [e,i] of da.slice(0,Math.max(0,da.length-(mobil?3:6))))if(ab(e.box)>12000)wandWeg(i)}
async function wandHol(kurz){let w=wandnetze.find(x=>x.kurz===kurz);if(w||!S.wdat)return w;const l=S.K.wandnetze_liste.find(x=>x.kurz===kurz);if(!l)return null;await wandDatei(l.datei);return wandnetze.find(x=>x.kurz===kurz)}
async function ansichtHol(nr){if(!S.adat||S.ansichten[nr])return S.ansichten[nr];const v=S.K.ansichten_von;let f=0;while(f+1<v.length&&v[f+1]<=nr)f++;const l=await ladeAnsichten(S.O+S.adat[f].datei);l.forEach((k,q)=>{S.ansichten[v[f]+q]=k});return S.ansichten[nr]}
const kq=new Map();      // ganzzahlige Hoehen der Kacheln, die Eltern einer feineren sein koennen (MMK2)
function holQ(st,X,Y){const key=st+'_'+X+'_'+Y;if(kq.has(key))return kq.get(key);const p=(async()=>{const b=await hol(S.O+`gelaende/${st}_${X}_${Y}.mmk`,'gz');const dv=new DataView(b),n=dv.getUint16(4,true),art=dv.getUint16(6,true),z0=dv.getFloat32(8,true),zs=dv.getFloat32(12,true),k2=dv.getUint8(3)===0x32;let q;
 if(!k2||art===0){q=k2?new Uint16Array(ausEbenen(b,16,n*n,2).buffer):new Uint16Array(b.slice(16,16+2*n*n));for(let i=1;i<n;i++)q[i*n]=q[i*n]+q[(i-1)*n];for(let i=0;i<n;i++)for(let j=1;j<n;j++)q[i*n+j]=q[i*n+j]+q[i*n+j-1]}
 else{const e=(await holQ(st-1,X>>1,Y>>1)).q,r=new Uint16Array(ausEbenen(b,16,n*n,2).buffer),u=hoch(e,X,Y);q=new Uint16Array(n*n);for(let i=0;i<n*n;i++)q[i]=u[i]+uz(r[i])}
 return{q,z0,zs,id:new Uint32Array(b.slice(16+2*n*n,16+6*n*n)),n}})();if(st<S.K.pyramide.stufen.length-1)kq.set(key,p);return p}
async function holKachel(st,X,Y){const k=await holQ(st,X,Y),n=k.n,h=new Float32Array(n*n);for(let i=0;i<n*n;i++)h[i]=k.z0+k.q[i]*k.zs;return{h,id:k.id,n}}
function idTex(id,w,h){const d=new Uint8Array(w*h*4);for(let i=0;i<w*h;i++){const v=id[i];d[4*i]=v&255;d[4*i+1]=(v>>8)&255;d[4*i+2]=(v>>16)&255;d[4*i+3]=255}const t=new THREE.DataTexture(d,w,h,THREE.RGBAFormat);t.needsUpdate=true;return t}
// ---------- Kacheln (Pyramide) ----------
class Kachel{
 constructor(st,X,Y){this.st=st;this.X=X;this.Y=Y;this.z='neu';const r=S.K.pyramide.stufen[st].res;this.res=r;this.x0=X*512*r;this.y0=Y*512*r;this.gr=512*r}
 async lade(){if(this.z!=='neu')return;this.z='lädt';try{const k=await holKachel(this.st,this.X,this.Y),n=513,r=this.res,h=k.h;
  const nd=new Uint8Array(n*n*4);let lo=1e9,hi=-1e9;for(let i=0;i<n;i++)for(let j=0;j<n;j++){const a=h[i*n+Math.max(j-1,0)],b=h[i*n+Math.min(j+1,n-1)],c=h[Math.max(i-1,0)*n+j],d=h[Math.min(i+1,n-1)*n+j];let nx=(a-b)/(2*r),nz=(c-d)/(2*r),l=1/Math.hypot(nx,1,nz);const o=4*(i*n+j);nd[o]=(nx*l*.5+.5)*255;nd[o+1]=(l*.5+.5)*255;nd[o+2]=(nz*l*.5+.5)*255;nd[o+3]=255;const v=h[i*n+j];if(v<lo)lo=v;if(v>hi)hi=v}
  const tn=new THREE.DataTexture(nd,n,n,THREE.RGBAFormat);tn.minFilter=tn.magFilter=THREE.LinearFilter;tn.needsUpdate=true;const ti=idTex(k.id,n,n);
  // Bild: eigenes oder Ausschnitt des Vorfahren
  let bs=this.st,bx=this.X,by=this.Y,sk=1,ox=0,oy=0;const bis=S.K.bild?S.K.bild.bis_stufe:-1;while(bs>bis&&bs>0){ox=(ox+(bx&1))/2;oy=(oy+(by&1))/2;sk/=2;bx>>=1;by>>=1;bs--}
  let tb=S.bildCache.get(bs+'_'+bx+'_'+by);if(!tb&&bis>=0){S.lade++;tb=new THREE.TextureLoader().loadAsync(S.O+`gelaende/${bs}_${bx}_${by}.jpg`).then(t=>{t.flipY=false;t.minFilter=THREE.LinearMipmapLinearFilter;t.anisotropy=4;t.needsUpdate=true;return t}).finally(()=>{S.lade--;lade()});S.bildCache.set(bs+'_'+bx+'_'+by,tb)}
  const m=mat(false,{tId:{value:ti},tNormal:{value:tn},tBild:{value:null},uIdGr:{value:new THREE.Vector2(n,n)},uBildT:{value:new THREE.Vector4(ox,oy,sk,sk)}});if(tb)tb.then(t=>{m.uniforms.tBild.value=t;neu()}).catch(()=>{});
  const s=mobil?4:2,g=(n-1)/s+1,pos=new Float32Array((g*g+4*g)*3),uv=new Float32Array((g*g+4*g)*2);let p=0;
  for(let i=0;i<g;i++)for(let j=0;j<g;j++){pos[3*p]=this.x0+j*s*r;pos[3*p+1]=h[i*s*n+j*s];pos[3*p+2]=this.y0+i*s*r;uv[2*p]=(j*s+.5)/n;uv[2*p+1]=(i*s+.5)/n;p++}
  const ix=[];for(let i=0;i<g-1;i++)for(let j=0;j<g-1;j++){const a=i*g+j;ix.push(a,a+g,a+1,a+1,a+g,a+g+1)}
  const tief=r*6+20,rand=[[...Array(g).keys()],[...Array(g).keys()].map(j=>(g-1)*g+j),[...Array(g).keys()].map(i=>i*g),[...Array(g).keys()].map(i=>i*g+g-1)];
  for(let e=0;e<4;e++){const st0=p;for(const a of rand[e]){pos[3*p]=pos[3*a];pos[3*p+1]=pos[3*a+1]-tief;pos[3*p+2]=pos[3*a+2];uv[2*p]=uv[2*a];uv[2*p+1]=uv[2*a+1];p++}
   for(let q=0;q<g-1;q++){const a=rand[e][q],b=rand[e][q+1],c=st0+q,d=st0+q+1;if(e===0||e===3)ix.push(a,c,b,b,c,d);else ix.push(a,b,c,b,d,c)}}
  const geo=new THREE.BufferGeometry();geo.setAttribute('position',new THREE.BufferAttribute(pos,3));geo.setAttribute('uv',new THREE.BufferAttribute(uv,2));geo.setIndex(new THREE.BufferAttribute(new Uint32Array(ix),1));
  geo.boundingBox=new THREE.Box3(new THREE.Vector3(this.x0,lo-tief,this.y0),new THREE.Vector3(this.x0+this.gr,hi,this.y0+this.gr));geo.boundingSphere=geo.boundingBox.getBoundingSphere(new THREE.Sphere());
  this.mesh=new THREE.Mesh(geo,m);this.mesh.visible=false;this.lo=lo;this.hi=hi;welt.add(this.mesh);this.z='da';neu()}catch(e){this.z='fehlt';console.warn(e)}}
 weg(){if(this.mesh){welt.remove(this.mesh);this.mesh.geometry.dispose();const u=this.mesh.material.uniforms;u.tId.value.dispose();u.tNormal.value.dispose();this.mesh.material.dispose();this.mesh=null}this.z='neu'}
}
function gibt(st,X,Y){const v=S.K.pyramide.vorhanden[st];return v&&v.some(a=>a[0]===X&&a[1]===Y)}
function kachel(st,X,Y){const k=st+'_'+X+'_'+Y;let o=kacheln.get(k);if(!o){o=new Kachel(st,X,Y);kacheln.set(k,o)}o.zuletzt=performance.now();return o}
function lod(){if(!S.K)return;wandNah();const py=S.K.pyramide,max=py.stufen.length-1,c=kam.position,sicht=[];
 const besuch=(st,X,Y)=>{const k=kachel(st,X,Y);if(k.z==='neu')k.lade();
  const dx=Math.max(k.x0-c.x,0,c.x-k.x0-k.gr),dz=Math.max(k.y0-c.z,0,c.z-k.y0-k.gr),dy=Math.max(c.y-(k.hi??S.K.zmax),0),d=Math.hypot(dx,dz,dy*.7);
  const fest=S.fest&&S.fest.some(b=>k.x0<b[2]&&k.x0+k.gr>b[0]&&k.y0<b[3]&&k.y0+k.gr>b[1]);
  if(st<max&&(d<k.gr*(mobil?1.1:1.7)||fest)){const ki=[];for(let a=0;a<2;a++)for(let b=0;b<2;b++)if(gibt(st+1,2*X+b,2*Y+a))ki.push([2*X+b,2*Y+a]);
   if(ki.length){const ob=ki.map(([x,y])=>kachel(st+1,x,y));ob.forEach(o=>{if(o.z==='neu')o.lade()});if(ob.every(o=>o.z==='da'||o.z==='fehlt')&&(ki.length===4||true)){
     // fehlende Kinder (ausserhalb des Massivs) deckt die Elternkachel nicht mehr ab, dort ist nichts
     ki.forEach(([x,y])=>besuch(st+1,x,y));return}}}
  if(k.z==='da')sicht.push(k)};
 for(const [X,Y] of py.vorhanden[0])besuch(0,X,Y);
 for(const k of kacheln.values())if(k.mesh)k.mesh.visible=false;for(const k of sicht)k.mesh.visible=true;
 if(kacheln.size>(mobil?40:90)){const jetzt=performance.now(),alt=[...kacheln.values()].filter(k=>k.z==='da'&&!k.mesh.visible&&k.st>1&&jetzt-k.zuletzt>4000).sort((a,b)=>a.zuletzt-b.zuletzt);for(const k of alt.slice(0,kacheln.size-(mobil?40:90))){k.weg();kacheln.delete(k.st+'_'+k.X+'_'+k.Y)}}}
S.bildCache=new Map();
// ---------- Wandnetz ----------
// Mittelpunkte der Felder in einem Wandbild
function mitten(k){const {nu,nv}=k,cu=new Map();for(let v=0;v<nv;v++)for(let u2=0;u2<nu;u2++){const i=v*nu+u2;if(!k.g[i])continue;let e=cu.get(k.feld[i]);if(!e){e=[0,0,0,u2,u2,v,v];cu.set(k.feld[i],e)}e[0]+=u2;e[1]+=v;e[2]++;e[3]=Math.min(e[3],u2);e[4]=Math.max(e[4],u2);e[5]=Math.min(e[5],v);e[6]=Math.max(e[6],v)}return cu}
// Bilder von vorn fuer selbst gefundene Waende (MMA1): das eigene Netz, dazu die Nachbarnetze und das Gelaende aus derselben Richtung
async function ladeAnsichten(u){const b=await hol(u,'gz'),dv=new DataView(b),l=dv.getUint32(4,true),liste=JSON.parse(new TextDecoder().decode(new Uint8Array(b,8,l)));
 for(const k of liste){const n=k.nu*k.nv,o=8+l+k.von;k.kurz=k.wand;k.feld=new Uint32Array(b.slice(o,o+4*n));k.steil=new Uint8Array(b.slice(o+4*n,o+5*n));k.g=new Uint8Array(n);for(let i=0;i<n;i++)k.g[i]=k.feld[i]<S.n?1:0}return liste}
// alle Wandnetze eines Massivs stehen in einer Datei (MMW2), es koennen Hunderte sein
async function ladeWaende(u){const b=mmw2(await hol(u,'gz')),dv=new DataView(b),l=dv.getUint32(4,true),liste=JSON.parse(new TextDecoder().decode(new Uint8Array(b,8,l))),aus=[];
 for(const k of liste){const n=k.nu*k.nv,o=8+l+k.von;
 k.X=new Float32Array(b.slice(o,o+4*n));k.Y=new Float32Array(b.slice(o+4*n,o+8*n));k.g=new Uint8Array(b.slice(o+8*n,o+9*n));k.feld=new Uint32Array(b.slice(o+9*n,o+13*n));k.steil=new Uint8Array(b.slice(o+13*n,o+14*n));
 const {nu,nv}=k,pos=new Float32Array(n*3),uv=new Float32Array(n*2),ix=[];let x0=1e9,x1=-1e9,y0=1e9,y1=-1e9;
 for(let v=0;v<nv;v++)for(let u2=0;u2<nu;u2++){const i=v*nu+u2;pos[3*i]=k.X[i];pos[3*i+1]=k.h0+v*k.dh;pos[3*i+2]=k.Y[i];uv[2*i]=(u2+.5)/nu;uv[2*i+1]=(v+.5)/nv;if(k.g[i]){x0=Math.min(x0,k.X[i]);x1=Math.max(x1,k.X[i]);y0=Math.min(y0,k.Y[i]);y1=Math.max(y1,k.Y[i])}}
 for(let v=0;v<nv-1;v++)for(let u2=0;u2<nu-1;u2++){const a=v*nu+u2,b2=a+1,c=a+nu,d=c+1;if(k.g[a]&&k.g[b2]&&k.g[c]&&k.g[d])ix.push(a,b2,c,b2,d,c)}
 // Feldnummern fuer die Textur: Luecken mit dem Nachbarn fuellen, damit der Rand sauber bleibt
 const idf=k.feld.slice();for(let r=0;r<3;r++)for(let v=0;v<nv;v++)for(let u2=0;u2<nu;u2++){const i=v*nu+u2;if(idf[i]<S.n)continue;for(const j of [i-1,i+1,i-nu,i+nu])if(j>=0&&j<n&&idf[j]<S.n){idf[i]=idf[j];break}}
 const geo=new THREE.BufferGeometry();geo.setAttribute('position',new THREE.BufferAttribute(pos,3));geo.setAttribute('uv',new THREE.BufferAttribute(uv,2));geo.setIndex(new THREE.BufferAttribute(new Uint32Array(ix),1));geo.computeVertexNormals();
 k.box=[x0-8,y0-8,x1+8,y1+8];geo.boundingBox=new THREE.Box3(new THREE.Vector3(x0,k.h0,y0),new THREE.Vector3(x1,k.h0+nv*k.dh,y1));geo.boundingSphere=geo.boundingBox.getBoundingSphere(new THREE.Sphere());
 k.mesh=new THREE.Mesh(geo,mat(true,{tId:{value:idTex(idf,nu,nv)},tNormal:{value:null},tBild:{value:null},uIdGr:{value:new THREE.Vector2(nu,nv)},uBildT:{value:new THREE.Vector4(0,0,1,1)}}));welt.add(k.mesh);
 // Mittelpunkte der Felder im Wandbild
 const cu=new Map();for(let v=0;v<nv;v++)for(let u2=0;u2<nu;u2++){const i=v*nu+u2;if(!k.g[i])continue;let e=cu.get(k.feld[i]);if(!e){e=[0,0,0,u2,u2,v,v];cu.set(k.feld[i],e)}e[0]+=u2;e[1]+=v;e[2]++;e[3]=Math.min(e[3],u2);e[4]=Math.max(e[4],u2);e[5]=Math.min(e[5],v);e[6]=Math.max(e[6],v)}
 k.mitte=cu;k.mesh.material.polygonOffset=true;k.mesh.material.polygonOffsetFactor=-2;k.mesh.material.polygonOffsetUnits=-2;aus.push(k)}return aus}
// ---------- Feld- und Zustandstextur ----------
function feldTex(){const F=S.F,d=S.feldDat;for(let i=0;i<S.n;i++){d[4*i]=wert(i);d[4*i+1]=F.art[i]|(F.grat[i]<<2)|((F.weitab?F.weitab[i]:0)<<3)|((F.randkluft?F.randkluft[i]&1:0)<<4)|((F.spalten_richtung&&F.spalten_richtung[i]<180?Math.round(F.spalten_richtung[i]/22.5)%8:0)<<5);d[4*i+2]=F.gefahr_law[i]|(F.gefahr_stein[i]<<2)|(F.gefahr_serac[i]<<4)|(Math.min(F.spalten[i],3)<<6);d[4*i+3]=F.lager[i]|(F.wechte[i]<<2)}U.uFeld.value.needsUpdate=true;S.wandAlt=true;neu()}
function zustTex(){const d=S.zustDat;d.fill(0);if(S.route)for(const f of S.route.felder)d[4*f]=2;for(const f of S.paint)d[4*f]=1;U.uZust.value.needsUpdate=true;S.wandAlt=true;linien();neu()}
function linie(p,farbe){const g=new THREE.BufferGeometry().setFromPoints(p);const l=new THREE.Line(g,new THREE.LineBasicMaterial({color:farbe,depthTest:false,transparent:true,opacity:.95}));l.renderOrder=9;l.frustumCulled=false;return l}
function linien(){for(const l of [linieRoute,liniePaint])if(l){szene.remove(l);l.geometry.dispose()}linieRoute=liniePaint=null;const F=S.F;
 if(S.route&&S.zustand===2){linieRoute=linie(S.route.linie.map(p=>new THREE.Vector3(p[0],p[2],p[1])),0xffffff);szene.add(linieRoute)}
 if(S.paint.length>1){liniePaint=linie(S.paint.map(f=>new THREE.Vector3(F.x[f],F.z[f],F.y[f])),0xfff2c0);szene.add(liniePaint)}}
// ---------- Sonne und Schatten ----------
function schatten(){const t=+$('zeit').value,el=Math.max(4,66*Math.sin(Math.PI*(t-5.2)/14.6))*Math.PI/180,az=(85+(t-6)/13*190)*Math.PI/180;U.uSonne.value.set(Math.cos(el)*Math.sin(az),Math.sin(el),-Math.cos(el)*Math.cos(az));
 if(!S.gh)return;const [nx,ny]=S.gn,r=S.gres,d=new Uint8Array(nx*ny*4),sx=Math.sin(az),sy=-Math.cos(az),tn=Math.tan(el);
 for(let i=0;i<ny;i++)for(let j=0;j<nx;j++){const h0=S.gh[i*nx+j];let s=0,x=j,y=i,w=0,st=1;for(let k=0;k<70;k++){x+=sx*st;y+=sy*st;w+=st*r;st*=1.045;if(x<0||y<0||x>=nx-1||y>=ny-1)break;const hh=S.gh[(y|0)*nx+(x|0)],ray=h0+w*tn+3;if(hh>ray){s=Math.max(s,Math.min(1,(hh-ray)/(w*.06+6)));if(s>=1)break}}const o=4*(i*nx+j);d[o]=d[o+1]=d[o+2]=255*(1-s);d[o+3]=255}
 const tex=new THREE.DataTexture(d,nx,ny,THREE.RGBAFormat);tex.minFilter=tex.magFilter=THREE.LinearFilter;tex.needsUpdate=true;if(U.uSchatten.value)U.uSchatten.value.dispose();U.uSchatten.value=tex;neu()}
function hoehe(x,z){if(!S.gh)return 0;const [nx,ny]=S.gn,j=Math.min(Math.max(x/S.gres|0,0),nx-1),i=Math.min(Math.max(z/S.gres|0,0),ny-1);return S.gh[i*nx+j]}
// ---------- Schilder ----------
let ortEl=[];function orteBauen(){const s=$('schild');s.innerHTML='';ortEl=S.orte.filter(o=>o.art==='gipfel'||o.art==='lager'||o.art==='huette').map(o=>{const e=document.createElement('div');e.className='ort '+(o.art==='gipfel'?'g':'l');e.textContent=o.name+(o.art==='gipfel'?' '+Math.round(o.hoehe_echt||o.z)+' m':'');s.appendChild(e);return{o,e,v:new THREE.Vector3(o.x,(o.art==='gipfel'?Math.max(o.hoehe_modell||o.z,o.z):o.z)+6,o.y),p:o.art==='gipfel'?0:1}})}
function orte(){const w=cv.clientWidth,h=cv.clientHeight,frei=[],v=new THREE.Vector3();for(const a of ortEl.slice().sort((a,b)=>a.p-b.p||a.v.distanceTo(kam.position)-b.v.distanceTo(kam.position))){v.copy(a.v).project(kam);const d=a.v.distanceTo(kam.position);let ok=v.z<1&&Math.abs(v.x)<1&&Math.abs(v.y)<1&&(a.p===0||d<3500)&&$('wand').style.display!=='block';
  const x=(v.x*.5+.5)*w,y=(-v.y*.5+.5)*h,bw=a.o.name.length*6.5+50;if(ok&&frei.some(f=>Math.abs(f[0]-x)<(f[2]+bw)/2&&Math.abs(f[1]-y)<20))ok=false;if(ok){frei.push([x,y,bw]);a.e.style.display='block';a.e.style.left=x+'px';a.e.style.top=y+'px'}else a.e.style.display='none'}}
// ---------- Zeichnen und Antippen ----------
const prt=new THREE.WebGLRenderTarget(1,1),pb=new Uint8Array(4);
function groesse(){const w=cv.clientWidth,h=cv.clientHeight;if(cv.width!==Math.round(w*R.getPixelRatio())||cv.height!==Math.round(h*R.getPixelRatio())){R.setSize(w,h,false);kam.aspect=w/h;kam.updateProjectionMatrix();neu()}}
function zeichne(){groesse();strg.update();const c=kam.position,b=hoehe(c.x,c.z)+25;if(c.y<b)c.y=b;U.uKamera.value.copy(c);lod();R.setRenderTarget(null);R.render(szene,kam);orte()}
function tippe(px,py){const w=cv.clientWidth,h=cv.clientHeight,pr=R.getPixelRatio();himmel.visible=false;const ls=[linieRoute,liniePaint].filter(Boolean);ls.forEach(l=>l.visible=false);kam.setViewOffset(w*pr,h*pr,px*pr,py*pr,1,1);R.setRenderTarget(prt);R.setClearColor(0xffffff,1);
 const lies=m=>{U.uPick.value=m;R.clear();R.render(szene,kam);R.readRenderTargetPixels(prt,0,0,1,1,pb);return pb[0]+pb[1]*256+pb[2]*65536};const id=lies(1),d=lies(2)/128;
 U.uPick.value=0;kam.clearViewOffset();R.setRenderTarget(null);himmel.visible=true;ls.forEach(l=>l.visible=true);if(id>=S.n)return null;
 const v=new THREE.Vector3(px/w*2-1,-(py/h)*2+1,.5).unproject(kam).sub(kam.position).normalize();return{id,punkt:kam.position.clone().addScaledVector(v,d)}}
let mausAlt=0,unten=null;
cv.addEventListener('pointermove',e=>{if(unten||!S.K||performance.now()-mausAlt<45)return;mausAlt=performance.now();const t=tippe(e.offsetX,e.offsetY);if(t){U.uMaus.value.copy(t.punkt);U.uHover.value=S.hover=t.id}else{U.uHover.value=S.hover=-1;U.uMaus.value.set(1e9,0,0)}neu()});
cv.addEventListener('pointerdown',e=>{unten=[e.offsetX,e.offsetY]});
cv.addEventListener('pointerup',e=>{const u=unten;unten=null;if(!u||!S.K||Math.hypot(e.offsetX-u[0],e.offsetY-u[1])>6)return;const t=tippe(e.offsetX,e.offsetY);if(t){U.uMaus.value.copy(t.punkt);U.uHover.value=S.hover=t.id;feldTipp(t.id)}neu()});
cv.addEventListener('dblclick',e=>{const t=tippe(e.offsetX,e.offsetY);if(t)flug(t.punkt,kam.position.clone().sub(strg.target).multiplyScalar(.45).add(t.punkt))});
let flugz=null;function flug(ziel,ort){flugz={z0:strg.target.clone(),z1:ziel.clone(),p0:kam.position.clone(),p1:ort.clone(),t:0};neu()}
function rahmen(){if(flugz){flugz.t=Math.min(1,flugz.t+.035);const k=flugz.t*flugz.t*(3-2*flugz.t);strg.target.lerpVectors(flugz.z0,flugz.z1,k);kam.position.lerpVectors(flugz.p0,flugz.p1,k);if(flugz.t>=1)flugz=null;dirty=true}
 if(dirty||strg.enableDamping&&false){dirty=false;zeichne()}else strg.update();if($('wand').style.display==='block'&&S.wandNeu){S.wandNeu=false;wandZeichne()}requestAnimationFrame(rahmen)}
// ---------- Feldkarte ----------
const GR=['',T.g1,T.g2,T.g3,T.g4,T.g5],HK=['',T.h1,T.h2,T.h3,T.h4],LG=[T.l0,T.l1,T.l2,T.l3],RI=['N','NO','O','SO','S','SW','W','NW'];
function spanne(i,w){if(S.wissen===0)return''+w;if(S.wissen===3)return T.unbekannt;const z=(i*2654435761>>>0)%100/100,b=S.wissen===1?1:3,lo=Math.max(1,Math.round(w-b*z)),hi=Math.min(10,lo+b);return lo+' bis '+hi}
function feldTipp(i){if(S.zustand===1){malen(i);return}karte(i)}
function karte(i){const F=S.F,V=S.fj.verzeichnis,gs=h=>h>=2?` <span class="gs">${h===3?T.geschaetzt:T.berechnet}</span>`:'',k=$('karte'),a=F.art[i],z=(a,b)=>`<tr><td>${a}</td><td>${b}</td></tr>`;
 let h=`<b>${T.feld} ${i}</b> · ${V.art[a]}<table>`+z(T.baustein,V.baustein[F.baustein[i]])+z(T.boden,V.boden[F.boden[i]])+z(T.gestein,V.gestein[F.gestein[i]]+', '+V.fest[F.fest[i]])+z(T.hoehe,Math.round(F.zmin[i])+' bis '+Math.round(F.zmax[i])+' m')+z(T.steil,`${F.steil[i]}° (${F.steil_leicht[i]}° bis ${F.steil_schwer[i]}°)`)+z(T.richtung,F.richtung[i]===255?T.flach:RI[Math.round(F.richtung[i]*2/45)%8])+z(T.flaeche,Math.round(F.flaeche[i])+' m²');
 if(a===2){const w=Math.max(F.fels[i],F.eis[i]),sp=spanne(i,w);let t=sp;      // nur, was man zum Entscheiden braucht (P128): frei, mit Haken, wie gut die Haken halten
  if(S.wissen!==3&&F.fels[i]>=F.eis[i]){t=T.frei+' '+sp;if(w>=9)t+=', '+T.unkletterbar;if(F.haken[i])t+=', '+T.mitHaken+' '+HW[F.haken[i]]+', '+HK[F.haken[i]]}
  h+=z(T.schwer,t+gs(Math.max(F.h_fels[i],F.haken[i]?F.h_haken[i]:0)))}
 h+=z(T.lager,LG[F.lager[i]]+gs(F.h_lager[i]))+z(T.stein,F.gefahr_stein[i]?T.stufe+' '+F.gefahr_stein[i]+', '+F.stein[i].toFixed(3)+' '+T.jeh:T.keine)+z(T.lawine,F.gefahr_law[i]?T.stufe+' '+F.gefahr_law[i]:T.keine)+z(T.eisschlag,F.gefahr_serac[i]?T.stufe+' '+F.gefahr_serac[i]:T.keine);
 if(F.grat[i])h+=z(T.grat,T.ja);if(F.routen[i])h+=z(T.routen,F.routen[i]);k.innerHTML=h+'</table>';k.style.display=S.zustand===2?'none':'block'}
// ---------- Route malen ----------
function nachbar(a,b){const N=S.nb;for(let k=N.start[a];k<N.start[a+1];k++)if(N.ziel[k]===b)return k;return-1}
function malen(i){const P=S.paint;if(S.plan===1){S.planStart=i;S.plan=2;summe();return}if(S.plan===2){S.plan=0;S.paint=weg(S.planStart,i);zustTex();summe();return}
 if(!P.length||nachbar(P[P.length-1],i)>=0){if(P[P.length-1]!==i)P.push(i)}else{S.hinweis=T.keinNachbar;summe();return}S.hinweis='';zustTex();summe()}
function summe(){const P=S.paint,F=S.F,e=$('summe');e.style.display=S.zustand===1?'block':'none';let l=0,hm=0,mx=0,gf=0;for(let k=0;k<P.length;k++){mx=Math.max(mx,wert(P[k]));gf=Math.max(gf,gefahr(P[k]));if(k){const q=nachbar(P[k-1],P[k]);l+=S.nb.lang[q];hm+=Math.max(0,S.nb.dz[q])}}
 e.innerHTML=`<b>${T.meine}</b><div class="klein">${S.plan===1?T.planStart:S.plan===2?T.planZiel:(S.hinweis||T.malHilfe)}</div><table style="width:100%;font-size:13px"><tr><td>${T.felder}</td><td>${P.length}</td></tr><tr><td>${T.laenge}</td><td>${l} m</td></tr><tr><td>${T.hm}</td><td>${hm} m</td></tr><tr><td>${T.schwerste}</td><td>${P.length?spanne(P[0],mx):''}</td></tr><tr><td>${T.schlimmste}</td><td>${[T.keine,T.s1,T.s2,T.s3][gf]}</td></tr></table><div class="reihe"><button id="b_z">${T.zurueck}</button><button id="b_l">${T.loeschen}</button></div><div class="reihe"><button id="b_p">${T.planen}</button></div>`;
 $('b_z').onclick=()=>{S.paint.pop();zustTex();summe()};$('b_l').onclick=()=>{S.paint=[];S.plan=0;zustTex();summe()};$('b_p').onclick=()=>{S.plan=1;summe()};S.wandNeu=true}
function weg(a,b){const N=S.nb,n=S.n,dist=new Float32Array(n).fill(1e30),vor=new Int32Array(n).fill(-1),H=[[0,a]];dist[a]=0;
 const rein=(e)=>{H.push(e);let i=H.length-1;while(i>0){const p=(i-1)>>1;if(H[p][0]<=H[i][0])break;[H[p],H[i]]=[H[i],H[p]];i=p}},raus=()=>{const t=H[0],l=H.pop();if(H.length){H[0]=l;let i=0;for(;;){let m=i,c=2*i+1;if(c<H.length&&H[c][0]<H[m][0])m=c;if(c+1<H.length&&H[c+1][0]<H[m][0])m=c+1;if(m===i)break;[H[m],H[i]]=[H[i],H[m]];i=m}}return t};
 while(H.length){const [d,u]=raus();if(u===b)break;if(d>dist[u])continue;for(let k=N.start[u];k<N.start[u+1];k++){const v=N.ziel[k],w=wert(v),g=gefahr(v),c=N.lang[k]*(1+w*w*w/40+g*g*.8)+Math.max(0,N.dz[k])*.5;if(d+c<dist[v]){dist[v]=d+c;vor[v]=u;rein([d+c,v])}}}
 const p=[b];while(vor[p[p.length-1]]>=0)p.push(vor[p[p.length-1]]);return p.reverse()}
// ---------- Routenliste ----------
function liste(){const e=$('liste'),r=S.routen.slice().sort((a,b)=>(a.wichtig||'C').localeCompare(b.wichtig||'C')||a.name.localeCompare(b.name));e.innerHTML=`<b>${T.routenIn} ${S.K.name}</b> <span class="klein">(${r.length})</span>`+(r.length?'':`<div class="klein">${T.keineRouten}</div>`);
 for(const x of r){const d=document.createElement('div');d.className='route'+(S.route===x?' an':'');d.innerHTML=`<b>${x.name} <span class="stufe s${x.stufe}">${x.stufe}</span></b><span class="klein">${x.jahr||''} · ${x.grad_original||''}<br>${x.erstbegeher||''} · ${x.laenge_m} m, ${x.hoehenmeter} Hm${(x.abschnitte||[]).some(a=>a.abseilen)?', Abseilen '+x.abschnitte.filter(a=>a.abseilen).map(a=>a.hoehe_m+' m').join(' und '):''}</span><br>`+(x.quellen||[]).slice(0,3).map((q,i)=>`<a href="${q}" target="_blank" rel="noopener">${T.quelle} ${i+1}</a>`).join('');
  d.onclick=ev=>{if(ev.target.tagName==='A')return;S.route=S.route===x?null:x;zustTex();liste();if(S.route){const p=x.linie[x.linie.length>>1];const z=new THREE.Vector3(p[0],p[2],p[1]);flug(z,kam.position.clone().sub(strg.target).normalize().multiplyScalar(2600).add(z))}};e.appendChild(d)}
 e.insertAdjacentHTML('beforeend',`<div class="klein" style="margin-top:6px">${T.stufen}</div>`)}
function legende(){const e=$('legende'),p=pal();if(S.farbe===0)e.innerHTML=[1,2,3,4,5,6,7,8,9].map(i=>`<i style="background:rgb(${p[i].map(c=>c*255|0)})">${i}</i>`).join('')+` <i style="background:rgb(219,199,143);width:auto;padding:0 3px">${T.weg}</i><i style="background:rgb(178,194,204);width:auto;padding:0 3px">${T.gehen}</i><div style="width:100%">${T.muster}</div>`;
 else e.innerHTML=GEF.map((c,i)=>`<i style="background:rgb(${c.map(v=>v*255|0)})">${S.farbe===6?3-i:i}</i>`).join('')+' '+(S.farbe===6?T.legLager:T.legGefahr)}
// ---------- Wand von vorn (abgewickelt, dieselben Felder) ----------
let WV={w:null,z:1,x:0,y:0,bild:null};
function wandwahl(){const s=$('wwahl');s.innerHTML='';(S.K.waende||[]).forEach((w,i)=>{const o=document.createElement('option');o.value=i;o.textContent=w.name;s.appendChild(o)});$('vorn').style.display=(S.K.waende||[]).length?'':'none'}
async function wandAuf(i){$('wwahl').value=i;const a=S.K.waende[i];let w=await wandHol(a.wand);if(!w)return;const b=a.bild!=null&&S.ansichten?await ansichtHol(a.bild):null;if(b){if(!b.mitte)b.mitte=mitten(b);w=b}WV.w=w;WV.a=a;$('wand').style.display='block';const c=$('wc');c.width=c.clientWidth*devicePixelRatio;c.height=c.clientHeight*devicePixelRatio;
 const u0=Math.max(0,(a.s[0]-w.s0)/w.ds),u1=Math.min(w.nu,(a.s[1]-w.s0)/w.ds);WV.z=Math.min(c.width/((u1-u0)*1.04),c.height/(w.nv*1.15));WV.x=-u0*WV.z+(c.width-(u1-u0)*WV.z)/2;WV.y=c.height*.1;S.wandAlt=true;S.wandNeu=true;orte()}
function wandBild(){const w=WV.w,{nu,nv}=w,m=3,W=nu*m,H=nv*m,c=WV.bild||(WV.bild=document.createElement('canvas'));c.width=W;c.height=H;const x=c.getContext('2d'),im=x.createImageData(W,H),d=im.data,F=S.F,n=S.n,zust=S.zustDat,gz=S.zustand;
 const idv=(u,v)=>{u=Math.min(Math.max(u,0),nu-1);v=Math.min(Math.max(v,0),nv-1);const i=v*nu+u;return w.g[i]?w.feld[i]:-1};
 for(let py=0;py<H;py++){const fv=(H-1-py+.5)/m-.5,v0=Math.floor(fv),ty=fv-v0;for(let px=0;px<W;px++){const fu=(px+.5)/m-.5,u0=Math.floor(fu),tx=fu-u0,a=idv(u0,v0),b=idv(u0+1,v0),cc=idv(u0,v0+1),dd=idv(u0+1,v0+1);
   const wa=(1-tx)*(1-ty),wb=tx*(1-ty),wc=(1-tx)*ty,wd=tx*ty,sa=wa+(b===a?wb:0)+(cc===a?wc:0)+(dd===a?wd:0),sb=wb+(a===b?wa:0)+(cc===b?wc:0)+(dd===b?wd:0),sc=wc+(a===cc?wa:0)+(b===cc?wb:0)+(dd===cc?wd:0),sd=wd+(a===dd?wa:0)+(b===dd?wb:0)+(cc===dd?wc:0);
   let id=a,be=sa;if(sb>be){be=sb;id=b}if(sc>be){be=sc;id=cc}if(sd>be){be=sd;id=dd}let zw=0;if(a!==id)zw=Math.max(zw,sa);if(b!==id)zw=Math.max(zw,sb);if(cc!==id)zw=Math.max(zw,sc);if(dd!==id)zw=Math.max(zw,sd);
   const o=4*(py*W+px);if(id<0){d[o]=20;d[o+1]=26;d[o+2]=34;d[o+3]=255;continue}
   const st=w.steil[Math.min(Math.max(Math.round(fv),0),nv-1)*nu+Math.min(Math.max(Math.round(fu),0),nu-1)],hell=.72+.28*Math.min(1,Math.max(0,(st-45)/45));let f=feldfarbe(id),k=S.wissen===3?1:S.wissen*.3;const zz=zust[4*id];let deck=gz===2?(zz===2?.95:.25):(zz===1?1:.9);
   let r=(f[0]*(1-k)+.55*k),g=(f[1]*(1-k)+.55*k),bb=(f[2]*(1-k)+.55*k);r=(r*deck+.62*(1-deck))*hell;g=(g*deck+.6*(1-deck))*hell;bb=(bb*deck+.56*(1-deck))*hell;
   const rd=be-zw<.38?(zz===1?1.6:.5):1;d[o]=Math.min(255,r*255*rd);d[o+1]=Math.min(255,g*255*rd);d[o+2]=Math.min(255,bb*255*rd);d[o+3]=255}}
 x.putImageData(im,0,0)}
function wandZeichne(){const w=WV.w;if(!w)return;if(S.wandAlt){wandBild();S.wandAlt=false}const c=$('wc'),x=c.getContext('2d'),z=WV.z,m=3,F=S.F;x.fillStyle='#0d1116';x.fillRect(0,0,c.width,c.height);x.imageSmoothingEnabled=z<m;x.drawImage(WV.bild,WV.x,WV.y,w.nu*z,w.nv*z);
 const P=(s,h)=>[WV.x+((s-w.s0)/w.ds+.5)*z,WV.y+(w.nv-.5-(h-w.h0)/w.dh)*z],lw=Math.max(2,devicePixelRatio*1.6);
 const zieh=(pts,f,b)=>{x.beginPath();pts.forEach((p,i)=>i?x.lineTo(p[0],p[1]):x.moveTo(p[0],p[1]));x.strokeStyle='#000a';x.lineWidth=b+2;x.stroke();x.strokeStyle=f;x.lineWidth=b;x.stroke()};
 if(S.zustand===2){for(const r of S.routen)if(r.wand===w.kurz&&r!==S.route)zieh(r.linie_wand.map(p=>P(p[0],p[1])),'#ffffff55',1);if(S.route&&S.route.wand===w.kurz)zieh(S.route.linie_wand.map(p=>P(p[0],p[1])),'#fff',lw)}
 const mp=f=>{const e=w.mitte.get(f);return e?[WV.x+(e[0]/e[2]+.5)*z,WV.y+(w.nv-.5-e[1]/e[2])*z]:null};
 if(S.paint.length>1)zieh(S.paint.map(mp).filter(Boolean),'#fff2c0',lw);
 x.textAlign='center';x.textBaseline='middle';for(const [f,e] of w.mitte){const bw=(e[4]-e[3]+1)*z,bh=(e[6]-e[5]+1)*z;if(Math.min(bw,bh)<30*devicePixelRatio||S.wissen===3)continue;const p=mp(f);if(p[0]<0||p[1]<0||p[0]>c.width||p[1]>c.height)continue;const g=Math.min(22*devicePixelRatio,Math.min(bw,bh)*.36);
  x.font=`700 ${g}px system-ui`;x.fillStyle='#000c';x.fillText(S.farbe===0?spanne(f,wert(f)):''+[gefahr(f),gefahr(f),F.gefahr_law[f],F.gefahr_stein[f],F.gefahr_serac[f],F.wechte[f],F.lager[f]][S.farbe],p[0],p[1]-g*.28);x.font=`${g*.55}px system-ui`;x.fillText(F.steil[f]+'°',p[0],p[1]+g*.55)}
 $('winfo').textContent=T.wandHilfe}
{const c=$('wc');let zi=null,weit=null;const zeiger=new Map();
 const feldBei=(ox,oy)=>{const w=WV.w,dp=devicePixelRatio,u=Math.floor((ox*dp-WV.x)/WV.z),v=w.nv-1-Math.floor((oy*dp-WV.y)/WV.z);if(u<0||v<0||u>=w.nu||v>=w.nv)return-1;const i=v*w.nu+u;return w.g[i]?w.feld[i]:-1};
 c.addEventListener('pointerdown',e=>{c.setPointerCapture(e.pointerId);zeiger.set(e.pointerId,[e.offsetX,e.offsetY]);zi=[e.offsetX,e.offsetY,WV.x,WV.y,0];weit=null});
 c.addEventListener('pointermove',e=>{if(!zeiger.has(e.pointerId))return;zeiger.set(e.pointerId,[e.offsetX,e.offsetY]);const dp=devicePixelRatio;if(zeiger.size===2){const [a,b]=[...zeiger.values()],d=Math.hypot(a[0]-b[0],a[1]-b[1]);if(weit){const f=d/weit,mx=(a[0]+b[0])/2*dp,my=(a[1]+b[1])/2*dp;WV.x=mx-(mx-WV.x)*f;WV.y=my-(my-WV.y)*f;WV.z*=f}weit=d;zi[4]=9}else if(zi){WV.x=zi[2]+(e.offsetX-zi[0])*dp;WV.y=zi[3]+(e.offsetY-zi[1])*dp;zi[4]=Math.max(zi[4],Math.hypot(e.offsetX-zi[0],e.offsetY-zi[1]))}S.wandNeu=true});
 c.addEventListener('pointerup',e=>{zeiger.delete(e.pointerId);if(zi&&zi[4]<6){const f=feldBei(e.offsetX,e.offsetY);if(f>=0){if(S.zustand===1)malen(f);else{karte(f);$('karte').style.display='block';$('karte').style.zIndex=8}}}zi=null;weit=null;S.wandNeu=true});
 c.addEventListener('wheel',e=>{e.preventDefault();const f=Math.exp(-e.deltaY*.0015),dp=devicePixelRatio,mx=e.offsetX*dp,my=e.offsetY*dp;WV.x=mx-(mx-WV.x)*f;WV.y=my-(my-WV.y)*f;WV.z*=f;S.wandNeu=true},{passive:false})}
// ---------- Bedienung ----------
function zustand(z){S.zustand=z;U.uZustand.value=z;[0,1,2].forEach(i=>$('z'+i).classList.toggle('an',i===z));$('liste').style.display=z===2?'block':'none';if(z!==0)$('karte').style.display='none';summe();zustTex()}
[0,1,2].forEach(i=>$('z'+i).onclick=()=>zustand(i));
$('farbe').onchange=e=>{S.farbe=+e.target.value;U.uFarbe.value=S.farbe;legende();S.wandAlt=S.wandNeu=true;neu()};
$('haken').onchange=e=>{S.haken=+e.target.value;feldTex();summe();S.wandNeu=true};
$('wissen').onchange=e=>{S.wissen=+e.target.value;U.uWissen.value=S.wissen;S.wandAlt=S.wandNeu=true;summe();neu()};
$('blind').onchange=()=>{U.uPal.value=pal().map(c=>new THREE.Vector3(...c));legende();S.wandAlt=S.wandNeu=true;neu()};
$('zeit').oninput=()=>schatten();$('schnee').oninput=e=>{U.uSchnee.value=+e.target.value;neu()};
$('mehr').onclick=()=>document.querySelector('.klapp').classList.toggle('auf');$('vorn').onclick=()=>wandAuf(+$('wwahl').value||0);$('wwahl').onchange=e=>wandAuf(+e.target.value);$('wzu').onclick=()=>{$('wand').style.display='none';$('karte').style.zIndex=5;neu()};
$('hin').onclick=()=>{const i=S.hover>=0?S.hover:(S.paint[S.paint.length-1]??-1);if(i<0){S.hinweis=T.erstFeld;return}const F=S.F,az=F.richtung[i]===255?180:F.richtung[i]*2,r=az*Math.PI/180,z=new THREE.Vector3(F.x[i],F.z[i],F.y[i]);flug(z,new THREE.Vector3(F.x[i]+Math.sin(r)*1500,F.z[i]+60,F.y[i]-Math.cos(r)*1500))};
addEventListener('resize',()=>{neu();if($('wand').style.display==='block'){const c=$('wc');c.width=c.clientWidth*devicePixelRatio;c.height=c.clientHeight*devicePixelRatio;S.wandNeu=true}});
// ---------- Start ----------
(async()=>{try{if(!('DecompressionStream' in self))throw new Error(T.alt);const I=await hol(BASIS+'index.json','json');S.index=I;const s=$('massiv');for(const e of I){const o=document.createElement('option');o.value=e.nr;o.textContent=`${e.name} (${e.felder.toLocaleString('de')} ${T.felder}, ${e.routen} ${T.routen})`;s.appendChild(o)}
 s.onchange=()=>ladeMassiv(I.find(e=>e.nr==s.value)).catch(fehler);const nr=Q.get('massiv');if(nr)s.value=nr;await ladeMassiv(I.find(e=>e.nr==s.value)||I[0]);zustand(0);S.bereit=true;if(!FOTO)rahmen()}catch(e){fehler(e)}})();
// Fuer Bildschirmfotos und Pruefung
window.MM={S,U,kam,strg,zustand,wandAuf,zustTex,feldTex,tippe,async bild(){for(let k=0;k<400;k++){zeichne();await new Promise(r=>setTimeout(r,60));if(!S.lade&&[...kacheln.values()].every(k=>k.z!=='lädt'))break}zeichne();if($('wand').style.display==='block')wandZeichne();return{ms:Math.round(performance.now()-S.t0),mb:+(S.bytes/1e6).toFixed(1),kacheln:kacheln.size}},
 blick(x,y,z,tx,ty,tz){kam.position.set(x,y,z);strg.target.set(tx,ty,tz);strg.update()},setz(id,v){const e=$(id);if(e.type==='checkbox')e.checked=!!v;else e.value=v;e.dispatchEvent(new Event(e.tagName==='SELECT'||e.type==='checkbox'?'change':'input'))},route(n){S.route=S.routen.find(r=>r.name.includes(n))||null;zustTex()},mal(f){S.paint=f;zustTex();summe()},weg};
