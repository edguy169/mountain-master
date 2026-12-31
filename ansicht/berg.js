// Mountain Master, die 3D-Ansicht selbst, einmal fuer alles: die eigenstaendige Seite (app.js) und das Spiel (spiel/oberflaeche/berg3d.js) benutzen dieses eine Programm.
// Es liest Massive nach FORMAT.md, zeichnet Gelaende, Felder, Wand von vorn, Linien, Punkte, Schilder, Tageszeit, Nacht und schlechte Sicht. Texte und Regeln stehen hier keine.
import * as THREE from 'three';
import {OrbitControls} from 'three/addons/controls/OrbitControls.js';
// ---------- Farben ----------
const PAL=[[.6,.6,.6],[.25,.66,.3],[.5,.78,.3],[.78,.84,.25],[.96,.82,.2],[.97,.62,.16],[.93,.4,.14],[.83,.2,.14],[.58,.1,.16],[.2,.05,.12],[.06,.02,.05]];
const PALB=[[.6,.6,.6],[.99,.91,.14],[.74,.87,.15],[.48,.82,.32],[.21,.72,.47],[.12,.62,.53],[.15,.5,.56],[.21,.37,.55],[.27,.22,.5],[.27,.05,.33],[.08,.0,.12]];
const GEF=[[.3,.68,.32],[.93,.85,.25],[.95,.55,.15],[.82,.16,.14]],ARTF=[[.86,.78,.56],[.7,.76,.8],null,[.25,.5,.9]];
const GRAU=[.55,.56,.58],BLASS=[.84,.82,.77],BLASSE=[1,.56,.28,0],HW=[0,4,6,8,4];      // wie im Shader: nie gesehen grau, unsicher sehr blass, ziemlich sicher blass, bekannt volle Farbe (P110)
export const FARBEN={PAL,PALB,GEF};
// Der Himmel in dieser Blickrichtung. Dieselbe Formel nimmt das Gelaende am Rand der Karte an, so verschwindet er im Dunst statt an einer geraden Kante (SPIELTEST-2, Punkt 17)
const HIMMEL='vec3 himmelF(vec3 d,vec3 so,vec3 si,float na,float wa){float h=clamp(d.y,0.,1.);vec3 c=mix(vec3(.72,.8,.9),vec3(.25,.45,.78),pow(h,.55));c+=vec3(1.,.85,.6)*pow(max(dot(d,so),0.),180.)*.9+vec3(.3,.25,.15)*pow(max(dot(d,so),0.),8.)*.35;c=mix(c,mix(vec3(.93,.62,.4),vec3(.3,.42,.66),pow(h,.4)),wa*.7);c=mix(c,mix(vec3(.075,.1,.16),vec3(.02,.03,.065),pow(h,.5)),na);if(si.y>0.)c=mix(vec3(.72,.75,.78),vec3(.03,.036,.047),na);return c;}';
const VS=`out vec2 vUv;out vec3 vWelt;out vec3 vN;out vec3 vNah;out float vSaum;uniform vec3 uKamera;uniform sampler2D uMaske,tNormal;uniform vec2 uMaskeGr,uGr;uniform float uRes,uHatMaske;
// was ueber das Massiv hinausragt, faellt auf den Rand zusammen. So braucht der Shader kein discard, und die Grafikkarte kann Verdecktes vorher aussortieren
void main(){vSaum=0.;vUv=uv;
#ifndef WAND
 vSaum=step(1.5,uv.x);vUv.x-=2.*vSaum;      // die Schuerze am Rand der Kachel, siehe muster()
#endif
 vec4 w=modelMatrix*vec4(position,1.);w.xz=clamp(w.xz,vec2(0.),uGr);vWelt=w.xyz;vNah=w.xyz-uKamera;vN=normal;      // vNah zaehlt ab der Kamera: weit weg vom Nullpunkt (30 km) sind die Zahlen von vWelt zu grob fuer die Neigung der Flaeche, das gab ein Punktmuster
float tief=0.;
#ifndef WAND
 // unter einem Wandnetz (Maske 255) tritt das Gelaende ganz in den Berg zurueck, so gibt es weder Loecher noch doppelte Flaechen. Die Maske wird je Zelle gelesen,
 // nicht verwischt, sonst wich das Gelaende am Rand nur halb zurueck und schaute in Zacken hervor (Schritt 4c, Punkt 8). Am Rand liegt das Gelaende knapp hinter dem Netz (polygonOffset in mat)
 if(uHatMaske>.5){vec2 tg=vec2(textureSize(uMaske,0));float mk=texelFetch(uMaske,ivec2(clamp(floor((w.xz/uRes+.5)/uMaskeGr*tg),vec2(0.),tg-1.)),0).r,m=step(.9,mk);vec3 n=texture(tNormal,vUv).xyz*2.-1.;tief=150.*step(.5,mk)*smoothstep(.2,.08,n.y);w.xz-=normalize(n.xz+vec2(1e-4))*16.*m;w.y-=9.*m;}
#endif
 gl_Position=projectionMatrix*viewMatrix*w;
#ifndef WAND
 // Randzellen eines Wandnetzes (Maske 160) bleiben stehen, damit am Rand keine Luecke entsteht. Am Fuss einer senkrechten Wand sind sie Hunderte Meter hoch und ragten als helle Zacken vor das Netz
 // (El Capitan, Schritt 4d). Fast senkrechte Randzellen behalten ihren Platz im Bild, zaehlen beim Verdecken aber bis 150 m weiter hinten: das Netz gewinnt immer, und wo keins ist, schliesst das Gelaende weiter die Luecke
 if(tief>1.){vec4 h=projectionMatrix*(viewMatrix*w-vec4(0.,0.,tief,0.));gl_Position.z=h.z/h.w*gl_Position.w;}
#endif
}`;
const FS=`precision highp float;precision highp sampler2D;
uniform sampler2D tId,tNormal,tBild,uFeld,uZust,uLage,uMaske,uSchatten,uRand;uniform vec2 uIdGr,uGr,uMaskeGr;uniform vec4 uBildT;uniform vec3 uSonne,uKamera,uMaus,uPal[11],uGef[4];
uniform vec3 uIch,uSicht;uniform float uNacht,uKlar,uWarm,uHover,uZustand,uFarbe,uSchnee,uFeldB,uRes,uHatMaske,uFeldN;uniform vec3 uFels;uniform int uPick;uniform float uFein,uMu,uPx,uHell,uSaum,uMausR;uniform vec4 uEnde;in vec2 vUv;in vec3 vWelt;in vec3 vN;in vec3 vNah;in float vSaum;layout(location=0) out vec4 farbe;
float fid(ivec2 p){p=clamp(p,ivec2(0),ivec2(uIdGr)-1);vec4 c=texelFetch(tId,p,0);return floor(c.r*255.+.5)+floor(c.g*255.+.5)*256.+floor(c.b*255.+.5)*65536.;}
float h1(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
float vn(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h1(i),h1(i+vec2(1,0)),f.x),mix(h1(i+vec2(0,1)),h1(i+vec2(1,1)),f.x),f.y);}
float fbm(vec2 p){return vn(p)*.5+vn(p*2.03)*.3+vn(p*4.1)*.2;}
// steiler Fels bekommt eine eigene Struktur statt des verzogenen Satellitenbilds: Granit mit senkrechten Wasserstreifen und Rissen, fein genug fuer die Naehe.
// Die Grundfarbe uFels kommt aus dem hellen Fels im Bild rund um die Waende. Wandnetz und Gelaende benutzen dieselbe Formel, so passen Farbton und Helligkeit zusammen
vec3 fels(vec3 w,float dist){float q=w.x*.83+w.z*.56;float gross=fbm(vec2(q*.006,w.y*.004)+w.zx*.002);float str=fbm(vec2(q*.11,w.y*.006));float str2=fbm(vec2(q*.45+3.,w.y*.02));
 vec3 c=uFels*(.86+.26*gross);c=mix(c,c*vec3(.7,.69,.7),smoothstep(.56,.8,str)*.75);c*=.93+.14*str2;
 float nah=1.-smoothstep(150.,900.,dist);float riss=1.-smoothstep(0.,.035,abs(vn(vec2(q*.3,w.y*.012))-.5));c=mix(c,c*.62,riss*.55*nah);c*=1.+nah*(fbm(vec2(q*1.7,w.y*1.3))-.5)*.22;return c;}
// zuerst ein Blick auf die verkleinerte Maske: ist weit und breit keine Wand, spart das zwoelf Zugriffe
float anWand(vec2 xz){if(textureLod(uMaske,(xz/uRes+.5)/uMaskeGr,3.).r<=0.)return 0.;float s=0.;for(int k=0;k<12;k++){float a=float(k)*2.618,r=(k<4?8.:(k<8?16.:26.));s+=step(.5,textureLod(uMaske,((xz+r*vec2(cos(a),sin(a)))/uRes+.5)/uMaskeGr,0.).r);}return smoothstep(0.,.55,s/12.);}
${HIMMEL}
// Muster auf den Feldern: 1 in einem Streifen der halben Breite w um d=0, weich um a (so breit ist ein Bildpunkt)
float band(float d,float w,float a){return 1.-smoothstep(w-a,w+a,d);}
void main(){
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
 float schnee=leer?uSchnee:zs.g/255.;
 rand*=mix(1.,1.-smoothstep(500.,1000.,dist),step(7.5,mod(floor(fd.g*255.+.5),16.)));      // weitab grosse Felder zeigen ihre Linien nur aus der Naehe
#ifdef WAND
 vec3 n=normalize(vN);if(dot(n,uKamera-vWelt)<0.)n=-n;
 vec3 alb=fels(vWelt,dist);alb=mix(alb,vec3(.95,.96,.99),schnee*smoothstep(.2,.55,abs(n.y))*.9);
#else
 vec3 n=normalize(texture(tNormal,vUv).xyz*2.-1.);
 vec3 alb=texture(tBild,(vUv*513.-.5)/512.*uBildT.zw+uBildT.xy).rgb;alb=pow(alb,vec3(.92))*1.08;
 float nah=1.-smoothstep(300.,2500.,dist);if(nah>0.)alb*=1.+nah*(fbm(vWelt.xz*.22)-.5)*.35*(1.+step(n.y,.7));
 // steiles Gelaende und der Rand zu einem Wandnetz gehen ueber rund 25 m in die Felsstruktur ueber
 float fs=smoothstep(.74,.56,n.y);if(uHatMaske>.5)fs=max(fs,anWand(vWelt.xz));
 // das Luftbild liegt von oben auf dem Gelaende und zieht sich an steilen Flaechen in die Laenge: entscheidend ist die Flaeche, die wirklich gezeichnet wird
 // (in groben Kacheln ist die Steilheit aus den Hoehen glatter als die Flaeche). Ab rund 55 Grad Felsstruktur statt gestrecktem Bild
 if(uFein<.5){vec3 ng=normalize(cross(dFdx(vNah),dFdy(vNah)));fs=max(fs,smoothstep(.62,.48,abs(ng.y))*step(vSaum,.001));}if(fs>.002)alb=mix(alb,fels(vWelt,dist),fs);
 if(schnee>0.)alb=mix(alb,vec3(.95,.96,.99),schnee*smoothstep(.55,.8,n.y)*(.6+.4*fbm(vWelt.xz*.01)));
#endif
 float sch=texture(uSchatten,vWelt.xz/uGr).r;float dif=max(dot(n,uSonne),0.);
 // Beim Planen ist es die eigene Karte: Schattenwaende sind dann heller, damit man Farben und Formen sieht (uHell)
 vec3 col=alb*(vec3(.36,.42,.52)*(1.+.75*uHell)*(.72+.28*n.y)+mix(vec3(1.08,1.,.88),vec3(1.1,.72,.45),uWarm)*dif*mix(.12+.4*uHell,1.,sch)*(1.-.18*uHell));
 // Felder
 float wertf=floor(fd.r*255.+.5);float fl=floor(fd.g*255.+.5);float art=mod(fl,4.);float gb=floor(fd.b*255.+.5);float ab=floor(fd.a*255.+.5);
 float law=mod(gb,4.),stn=mod(floor(gb/4.),4.),ser=mod(floor(gb/16.),4.),spa=floor(gb/64.),lag=mod(ab,4.),wec=mod(floor(ab/4.),4.),rk=mod(floor(fl/16.),2.),sdir=floor(fl/32.);
 vec3 fc;if(uFarbe<.5){fc=art>1.5&&art<2.5?uPal[int(wertf)]:(art<.5?vec3(.86,.78,.56):(art<1.5?vec3(.7,.76,.8):vec3(.25,.5,.9)));}
 else{float g=uFarbe<1.5?max(law,max(stn,ser)):uFarbe<2.5?law:uFarbe<3.5?stn:uFarbe<4.5?ser:uFarbe<5.5?wec:3.-lag;fc=uGef[int(g)];}
 // Je Feld eine Stufe des Wissens (P110): nie gesehen grau, unsicher sehr blass, ziemlich sicher blass, bekannt volle Farbe. Schwierigkeit und Gefahr haben je ihre eigene
 float st=uFarbe>.5&&uFarbe<5.5?floor(ab/64.):mod(floor(ab/16.),4.);fc=st<.5?vec3(.55,.56,.58):mix(fc,vec3(.84,.82,.77),st<1.5?.56:st<2.5?.28:0.);
 float zeig=uZustand<.5||uZustand>3.5?0.:(uZustand<1.5?1.:step(1.5,zs.r));
 // Zustand 3 beim Malen: Farben nur auf der Linie, rund um ihr Ende und unter der Maus (Punkt 5)
 if(uZustand>2.5&&uZustand<3.5)zeig=max(zeig,max(uEnde.w>0.?1.-smoothstep(.72,1.,length(vWelt-uEnde.xyz)/uEnde.w):0.,1.-smoothstep(.72,1.,length(vWelt-uMaus)/max(uMausR,1.))));
 float gemalt=step(.5,zs.r)*step(zs.r,1.5);
 float deck=zeig*.62;if(gemalt>.5)deck=.8;if(leer)deck=0.;
 vec3 uc=fc;
 if(uFarbe<.5&&zeig>.02){
  // Die Muster liegen auf dem Berg selbst (SPIELTEST-2, Punkt 33): quer zum Hang und den Hang hinauf, nach der Richtung und Steilheit des Felds. So wandern sie beim Drehen nicht mit.
  // uMu ist der Massstab in Metern, er springt nur beim Naeherkommen und bleibt sonst gleich. pf sagt, wie viele Einheiten ein Bildpunkt breit ist: weit weg verschwimmt das Muster zu einer Toenung
  vec4 lg=texelFetch(uLage,fp,0)*255.;float az=lg.r*.7853982,nk=lg.g*.7853982;vec2 r0=vec2(sin(az),-cos(az));
  vec2 q=vec2(dot(vWelt.xz,vec2(-r0.y,r0.x)),dot(vWelt.xz,-r0)*cos(nk)+vWelt.y*sin(nk))/uMu;float pf=length(vNah)*uPx/uMu,mf=1.-smoothstep(2.5,5.,pf);
  if(law>.5){float P=20.-law*4.5;uc=mix(uc,uc*.35,mix(.2,band(abs(fract((q.x+q.y)/P)-.5),.1,.7*pf/P),mf));}
  if(stn>.5){float P=15.-stn*2.5;uc=mix(uc,uc*.45,mix(.06,band(length(fract(q/P)-.5),.13,.7*pf/P),mf));}
  if(ser>.5){float P=20.-ser*4.5;float y=q.y+abs(fract(q.x/9.)-.5)*9.;uc=mix(uc,vec3(.95),mix(.18,band(abs(fract(y/P)-.5),.09,.7*pf/P),mf));}
  // Spalten: kurze gezackte Risse in der Richtung, in der sie laufen
  if(spa>.5){float an=sdir*.3927;vec2 r=vec2(dot(vWelt.xz,vec2(-sin(an),cos(an))),dot(vWelt.xz,vec2(cos(an),sin(an))))/uMu;
   float P=27.-spa*5.5;float row=floor(r.y/P);float lx=r.x+row*13.;float zz=(abs(fract(lx/9.)-.5)-.25)*7.;uc=mix(uc,vec3(.05,.13,.45),mix(.07,band(abs((fract(r.y/P)-.5)*P-zz),1.25,.7*pf)*step(fract(lx/30.),.6),mf));}
  // Randkluft: durchgehende Linie quer zum Hang (alle 20 Hoehenmeter eine)
  if(rk>.5){float hy=vWelt.y/20.;uc=mix(uc,vec3(.62,.1,.6),1.-smoothstep(1.,1.8,abs(fract(hy)-.5)/max(fwidth(hy),1e-5)));}
  // Wechten: Reihen kleiner Boegen
  if(wec>.5){float P=21.-wec*4.;vec2 c=vec2(q.x/13.+floor(q.y/P)*.5,q.y/P);vec2 e=vec2(fract(c.x)-.5,fract(c.y)*P/13.-.15);uc=mix(uc,vec3(.35,.8,.98),mix(.12,band(abs(length(e)-.38),.085,.7*pf/13.)*step(0.,e.y),mf));}}
 col=mix(col,uc*(.72+.28*dot(col,vec3(.33))/max(dot(alb,vec3(.33)),.05)),deck);
 // Zustand 4, am Berg: keine Felder, dafuer Gefahr als zusammenhaengende Zone (Punkt 15). zs.b: 1 Lawinen, 2 Steinschlag, 3 Eis, 4 dazu die angeklickte
 if(uZustand>3.5&&zs.b>.5){float za=mod(zs.b,4.),an=step(3.5,zs.b);vec4 lg=texelFetch(uLage,fp,0)*255.;float az=lg.r*.7853982,nk=lg.g*.7853982;vec2 r0=vec2(sin(az),-cos(az));vec2 q=vec2(dot(vWelt.xz,vec2(-r0.y,r0.x)),dot(vWelt.xz,-r0)*cos(nk)+vWelt.y*sin(nk))/uMu;float pf=length(vNah)*uPx/uMu,mf=1.-smoothstep(2.5,5.,pf);
  vec3 zc=za<1.5?vec3(.32,.5,.95):za<2.5?vec3(.93,.5,.16):vec3(.25,.82,.9);float m=za<1.5?band(abs(fract((q.x+q.y)/14.)-.5),.09,.7*pf/14.):za<2.5?band(length(fract(q/13.)-.5),.16,.7*pf/13.):band(abs(fract((q.y+abs(fract(q.x/9.)-.5)*9.)/14.)-.5),.09,.7*pf/14.);
  col=mix(col,zc*(.6+.4*dot(col,vec3(.333))/.4),.6+.2*an);col=mix(col,zc*.35,mix(.12,m,mf)*.7);}
 float mr=uZustand>3.5?0.:1.-clamp(length(vWelt-uMaus)/520.,0.,1.);float kant=uZustand<.5?mr*mr*.85:(zeig*.75*clamp(1.7-dist/6000.,.25,1.)+ (1.-zeig)*mr*mr*.6);
 col=mix(col,vec3(.05,.06,.08),rand*kant);
 if(abs(id-uHover)<.5&&uZustand<3.5)col=mix(col,vec3(1.,.97,.8),.28+.2*rand);
 if(gemalt>.5)col=mix(col,vec3(1.),rand*.7);
 float dunst=1.-exp(-dist*.000035);col=mix(col,vec3(.66,.75,.88),dunst);
 // Nacht und schlechte Sicht (P303): Nachts zeigt nur die Lampe etwas, dahinter bleibt bei klarem Himmel der Umriss. Bei Nebel, Schneefall und Sturm ist der Berg nach uSicht.x Metern halb und nach uSicht.y ganz weg
 float di=length(vWelt-uIch);if(uNacht>0.){float lampe=uSicht.z>0.?1.-smoothstep(uSicht.z*.3,uSicht.z,di):0.;col=mix(col,vec3(.012,.017,.03)+mix(alb,uc,deck)*vec3(1.,.88,.68)*lampe,uNacht);}
 if(uSicht.y>0.){float si=pow(.5,di/uSicht.x)*(1.-smoothstep(uSicht.y*.6,uSicht.y,di));col=mix(mix(vec3(.72,.75,.78),vec3(.03,.036,.047),uNacht),col,si);}
 // Am Rand der Karte geht alles in den Himmel ueber
 if(uSaum>0.){float e=min(min(min(vWelt.x,uGr.x-vWelt.x),min(vWelt.z,uGr.y-vWelt.z)),texture(uRand,vWelt.xz/uGr).r*255.*uSaum/200.);if(e<uSaum)col=mix(himmelF(normalize(vNah),uSonne,uSicht,uNacht,uWarm),col,smoothstep(0.,uSaum,e));}
 farbe=vec4(col,1.);}`;
// Schatten rechnet die Grafikkarte aus den groben Hoehen, so geht es auch an grossen Massiven ohne Warten
const SFS=`precision highp float;precision highp sampler2D;uniform sampler2D tH;uniform vec2 uN,uS;uniform float uR,uTn;layout(location=0) out vec4 o;
void main(){vec2 q=gl_FragCoord.xy-.5;float h0=texelFetch(tH,ivec2(q),0).r,s=0.,w=0.,st=1.;
 for(int k=0;k<70;k++){q+=uS*st;w+=st*uR;st*=1.045;if(q.x<0.||q.y<0.||q.x>=uN.x-1.||q.y>=uN.y-1.)break;float hh=texelFetch(tH,ivec2(q),0).r,ray=h0+w*uTn+3.;if(hh>ray){s=max(s,min(1.,(hh-ray)/(w*.06+6.)));if(s>=1.)break;}}
 o=vec4(vec3(1.-s),1.);}`;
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
const leereEbene=()=>({linien:[],ringe:[],marken:[],leute:[],frage:-1,ich:null,ende:-1,lager:null,punkte:[]});

/** Baut eine Ansicht. opt: leinwand, ebene (Leinwand fuer Linien, liegt darueber), wand (Kasten) und wandbild (Leinwand) fuer die Wand von vorn, schild (Kasten fuer Ortsnamen), basis (Ordner der Massive),
 *  pixel() (Bildpunkte je Seitenpunkt), foto, schrift, schilder (Ortsnamen aus der Karte zeigen), ohneNachbarn, ohnePng, dazu die Rufe lade(n), geladen(K), tipp(feld), marke(nr), bewegt(), spanne(von,bis). */
export function baueBerg(opt){
const FOTO=!!opt.foto,BASIS=opt.basis,ruf=(n,...a)=>opt[n]&&opt[n](...a);
const S={zustand:0,farbe:0,haken:0,blind:false,route:null,hover:-1,lade:0,holt:new Map(),hat:0,soll:0,bytes:0,t0:performance.now(),vorn:false,stift:false,still:false,folgt:false,pr:1,tief:0,az:0};
let dirty=true,E=leereEbene(),WV={w:null,z:1,x:0,y:0,bild:null};const neu=()=>{dirty=true};
// Im Artifact liegen Binaerdateien verlustfrei als PNG vor (ansicht/packen.py), lokal und auf GitHub im Original
async function ausPng(u){if(S.teile===undefined)S.teile=await fetch(opt.teile||'teile.json').then(r=>r.ok?r.json():{}).catch(()=>({}));const nt=S.teile[u];
 if(nt){const p=await Promise.all([...Array(nt).keys()].map(i=>einPng(u+'.'+i))),o=new Uint8Array(p.reduce((s,b)=>s+b.byteLength,0));let q=0;for(const b of p){o.set(new Uint8Array(b),q);q+=b.byteLength}return o.buffer}return einPng(u)}
async function einPng(u){const r=await fetch(u+'.png');if(!r.ok)throw new Error(u+' '+r.status);S.bytes+=+(r.headers.get('content-length')||0);const bm=await createImageBitmap(await r.blob(),{colorSpaceConversion:'none',premultiplyAlpha:'none'}),c=new OffscreenCanvas(bm.width,bm.height),x=c.getContext('2d',{willReadFrequently:true});x.drawImage(bm,0,0);
 const d=x.getImageData(0,0,bm.width,bm.height).data,n=bm.width*bm.height,o=new Uint8Array(n*3);for(let i=0,j=0;i<n;i++){o[j++]=d[4*i];o[j++]=d[4*i+1];o[j++]=d[4*i+2]}const l=o[0]|o[1]<<8|o[2]<<16|o[3]<<24;return o.buffer.slice(4,4+l)}
async function hol(u,art){S.lade++;S.holt.set(u,(S.holt.get(u)||0)+1);lade();try{if(art!=='json'){if(S.png)return await ausPng(u);const r=await fetch(u).catch(()=>null);if(!r||!r.ok){if(opt.ohnePng)throw new Error(u+' '+(r&&r.status));const b=await ausPng(u);S.png=true;return b}S.bytes+=+(r.headers.get('content-length')||0);return art==='gz'?await new Response(r.body.pipeThrough(new DecompressionStream('gzip'))).arrayBuffer():await r.arrayBuffer()}
 const r=await fetch(u).catch(()=>null);if(!r||!r.ok)throw new Error(u+' '+(r&&r.status));S.bytes+=+(r.headers.get('content-length')||0);return await r.json()}finally{S.lade--;const m=S.holt.get(u)-1;if(m)S.holt.set(u,m);else S.holt.delete(u);S.hat++;lade()}}
// Wie viel vom ersten Laden schon da ist, 0 bis 1. Wie viele Dateien es werden, steht in massiv.json
function lade(){ruf('lade',S.lade);if(S.soll)ruf('anteil',Math.min(1,S.hat/S.soll));if(!S.lade)neu()}
const pal=()=>S.blind?PALB:PAL;
function wert(i){const F=S.F;let w=Math.max(F.fels[i],F.eis[i]);if(S.haken&&F.fels[i]>=6&&F.haken[i])w=Math.max(Math.min(F.fels[i],HW[F.haken[i]]),F.eis[i]);return w}
function gefahr(i){const F=S.F;return Math.max(F.gefahr_law[i],F.gefahr_stein[i],F.gefahr_serac[i])}
// Farbe eines Felds aus dem, was in der Feldtextur steht (die Wahrheit der Karte oder das Wissen des Kletterers)
function feldfarbe(i){const d=S.feldDat,o=4*i,f=S.farbe,g=d[o+1],h=d[o+2],a=d[o+3],st=f>0&&f<6?a>>6:a>>4&3;if(!st)return GRAU;let c;
 if(f===0){const art=g&3;c=art===2?pal()[d[o]]:ARTF[art]}else c=GEF[f===1?Math.max(h&3,h>>2&3,h>>4&3):f===2?h&3:f===3?h>>2&3:f===4?h>>4&3:f===5?a>>2&3:3-(a&3)];
 const b=BLASSE[st];return b?[c[0]*(1-b)+BLASS[0]*b,c[1]*(1-b)+BLASS[1]*b,c[2]*(1-b)+BLASS[2]*b]:c}
// ---------- Renderer ----------
const cv=opt.leinwand,wc=opt.wandbild,ec=opt.ebene,R=new THREE.WebGLRenderer({canvas:cv,antialias:!FOTO&&!opt.grob,preserveDrawingBuffer:FOTO,powerPreference:'high-performance'});
const pixel=()=>FOTO&&!opt.pixel?1:Math.min((opt.pixel||(()=>devicePixelRatio))(),mobil?1.5:2),mobil=Math.min(innerWidth,innerHeight)<600;
const szene=new THREE.Scene(),kam=new THREE.PerspectiveCamera(38,1,8,160000);
cv.addEventListener('wheel',rad,{passive:false});cv.addEventListener('pointerdown',e=>{griff=[e.button,e.offsetX,e.offsetY,e.ctrlKey||e.metaKey||e.shiftKey];zoomRest=0});cv.addEventListener('pointermove',e=>{if(griff&&e.buttons&&Math.hypot(e.offsetX-griff[1],e.offsetY-griff[2])>3){const g=griff;griff=null;greife(...g)}});      // vor OrbitControls angemeldet, damit das Mausrad hier ankommt
const strg=new OrbitControls(kam,cv);
strg.enableDamping=true;strg.dampingFactor=.09;strg.maxPolarAngle=Math.PI*.78;strg.zoomSpeed=1.1;strg.screenSpacePanning=false;strg.addEventListener('change',neu);
const U={uFeld:{value:null},uZust:{value:null},uLage:{value:null},uRand:{value:null},uMu:{value:1},uHell:{value:0},uSaum:{value:0},uMausR:{value:0},uEnde:{value:new THREE.Vector4(0,0,0,0)},uPx:{value:.001},uMaske:{value:null},uSchatten:{value:null},uFeldB:{value:1024},uGr:{value:new THREE.Vector2(1,1)},uMaskeGr:{value:new THREE.Vector2(1,1)},uRes:{value:4},
 uSonne:{value:new THREE.Vector3(.3,.8,.5)},uKamera:{value:new THREE.Vector3()},uMaus:{value:new THREE.Vector3(1e9,0,0)},uHover:{value:-1},uZustand:{value:0},uFarbe:{value:0},uSchnee:{value:0},uNacht:{value:0},uKlar:{value:1},uWarm:{value:0},uIch:{value:new THREE.Vector3(1e9,0,0)},uSicht:{value:new THREE.Vector3(0,0,0)},uPick:{value:0},
 uFels:{value:new THREE.Vector3(.78,.74,.68)},uPal:{value:PAL.map(c=>new THREE.Vector3(...c))},uGef:{value:GEF.map(c=>new THREE.Vector3(...c))},uHatMaske:{value:0},uFeldN:{value:1},uFein:{value:0}};
function mat(wand,un){return new THREE.ShaderMaterial({glslVersion:THREE.GLSL3,vertexShader:(wand?'#define WAND\n':'')+VS,fragmentShader:(wand?'#define WAND\n':'')+FS,uniforms:Object.assign({},U,un),side:THREE.DoubleSide,polygonOffset:!wand,polygonOffsetFactor:wand?0:4,polygonOffsetUnits:wand?0:8})}      // Gelaende liegt beim Zeichnen knapp hinter den Wandnetzen
// ---------- Himmel ----------
const himmel=new THREE.Mesh(new THREE.SphereGeometry(150000,24,12),new THREE.ShaderMaterial({side:THREE.BackSide,depthWrite:false,uniforms:{uSonne:U.uSonne,uNacht:U.uNacht,uWarm:U.uWarm,uSicht:U.uSicht},vertexShader:'varying vec3 r;void main(){r=position;gl_Position=projectionMatrix*viewMatrix*vec4(position+cameraPosition,1.);}',
 fragmentShader:HIMMEL+'varying vec3 r;uniform vec3 uSonne,uSicht;uniform float uNacht,uWarm;void main(){gl_FragColor=vec4(himmelF(normalize(r),uSonne,uSicht,uNacht,uWarm),1.);}'}));
himmel.frustumCulled=false;himmel.renderOrder=1e9;szene.add(himmel);
const welt=new THREE.Group();szene.add(welt);let kacheln=new Map(),wandnetze=[];
async function ladeMassiv(e){
 for(const k of kacheln.values())k.weg();kacheln=new Map();kq.clear();for(const t of S.bildCache.values())t.then(b=>b.dispose()).catch(()=>{});S.bildCache=new Map();while(welt.children.length)welt.remove(welt.children[0]);wandnetze=[];S.paint=[];S.zonen=[];S.route=null;S.hover=-1;S.W=null;WV.w=null;S.vorn=false;E=leereEbene();
 const O=(e.basis||BASIS)+e.ordner+'/';S.O=O;S.hat=0;S.soll=0;const K=S.K=await hol(O+'massiv.json','json');{const v=K.pyramide.vorhanden,st=K.pyramide.stufen[Math.min(1,K.pyramide.stufen.length-1)].stufe;S.soll=5+v[st].length+(st>0?v[st-1].length:0)+(K.wandnetze_dateien?0:((K.wandnetze||[]).length?1:0)+(K.ansichten_datei?1:0))}lade();const rop=hol(O+'routen.json','json');rop.then(r=>ruf('routen',r)).catch(()=>{});const fjp=hol(O+'felder.json','json'),[fj,fb,nb,ro,or]=await Promise.all([fjp,fjp.then(fj=>fj.datei?hol(O+fj.datei,'gz').then(b=>felderAus(b,fj)):hol(O+'felder.bin')),opt.ohneNachbarn?null:hol(O+'nachbarn.json','json').then(nj=>nj.datei?hol(O+nj.datei,'gz').then(nachbarnAus):hol(O+'nachbarn.bin')),rop,hol(O+'orte.json','json')]);
 S.fj=fj;S.n=fj.n;S.F=spalten(fj,fb);S.routen=ro.map(r=>{if(!r.folgt)return r;const z=ro.find(q=>q.id===r.folgt);return z?{...z,id:r.id,name:r.name,offen:r.offen,quellen:r.quellen,folgt:r.folgt}:r}).filter(r=>r.felder.length||!r.folgt);S.orte=or;S.gipfel=new Map(or.filter(o=>o.art==='gipfel'&&o.feld>=0).map(o=>[o.feld,[o.x,Math.max(o.hoehe_modell||o.z,o.z),o.y]]));
 if(nb)nachbarliste(nb);
 U.uGr.value.set(K.groesse[0],K.groesse[1]);if(K.felsfarbe)U.uFels.value.set(...K.felsfarbe);U.uRes.value=K.raster.res;U.uMaskeGr.value.set(K.raster.nx,K.raster.ny);
 const hh=Math.ceil(S.n/1024);S.feldDat=new Uint8Array(1024*hh*4);S.zustDat=new Uint8Array(1024*hh*4);
 U.uFeld.value=new THREE.DataTexture(S.feldDat,1024,hh,THREE.RGBAFormat);U.uZust.value=new THREE.DataTexture(S.zustDat,1024,hh,THREE.RGBAFormat);feldTex();zustTex();lageTex(hh);
 U.uFeldN.value=S.n;if(K.maske){const t=await new THREE.TextureLoader().loadAsync(O+(K.maske_ansicht||K.maske));t.flipY=false;t.magFilter=THREE.LinearFilter;t.minFilter=THREE.LinearMipmapLinearFilter;t.generateMipmaps=true;t.needsUpdate=true;U.uMaske.value=t;U.uHatMaske.value=1}else U.uHatMaske.value=0;
 // grobe Hoehen fuer Schatten, Kamera und feste Kacheln
 const py=K.pyramide,st=py.stufen[Math.min(1,py.stufen.length-1)];S.gn=[st.nx,st.ny];S.gres=st.res;S.gh=new Float32Array(st.nx*st.ny);
 await Promise.all(py.vorhanden[st.stufe].map(async([X,Y])=>{const k=await holKachel(st.stufe,X,Y);for(let i=0;i<513;i++){const gi=Y*512+i;if(gi>=st.ny)break;for(let j=0;j<513;j++){const gj=X*512+j;if(gj>=st.nx)break;S.gh[gi*st.nx+gj]=k.h[i*513+j]}}}));
 schattenKarte();saum();
 S.fest=[];S.ansichten=[];S.wdat=null;S.adat=null;
 if(K.wandnetze_dateien){      // grosses Stueck: je Einheit eine Datei, geladen wird nur, was in der Naehe liegt
  S.wdat=K.wandnetze_dateien.map(d=>({datei:d,z:'neu',box:[1e9,1e9,-1e9,-1e9],netze:[]}));for(const w of K.wandnetze_liste){const b=S.wdat[w.datei].box;b[0]=Math.min(b[0],w.ort[0]);b[1]=Math.min(b[1],w.ort[1]);b[2]=Math.max(b[2],w.ort[0]);b[3]=Math.max(b[3],w.ort[1])}
  S.adat=(K.ansichten_dateien||[]).map(d=>({datei:d,z:null}))}
 else{if((K.wandnetze||[]).length)for(const w of await ladeWaende(O+(K.wandnetze_datei||'waende/netze.mmw'))){wandnetze.push(w);if(!w.selbst)S.fest.push(w.box)}
  S.ansichten=K.ansichten_datei?await ladeAnsichten(O+K.ansichten_datei):[]}
 const g=K.groesse,ziel0=K.waende&&K.waende[0]?K.waende[0].mitte:[g[0]/2,g[1]/2,(K.zmin+K.zmax)/2];
 steht.gut=false;strg.target.set(ziel0[0],ziel0[2],ziel0[1]);kam.position.set(ziel0[0]-2200,ziel0[2]+900,ziel0[1]+4200);strg.update();if(opt.schilder)schilder(or.filter(o=>o.art==='gipfel'||o.art==='lager'||o.art==='huette').map(o=>({...o,name:o.name+(o.art==='gipfel'?' '+Math.round(o.hoehe_echt||o.z)+' m':''),z:o.art==='gipfel'?Math.max(o.hoehe_modell||o.z,o.z):o.z})));if(opt.geladen)opt.geladen(K);neu();
}
function nachbarliste(nb){const dv=new DataView(nb),m=nb.byteLength/12,grad=new Uint32Array(S.n+1);for(let i=0;i<m;i++){grad[dv.getUint32(i*12,true)+1]++;grad[dv.getUint32(i*12+4,true)+1]++}
 for(let i=0;i<S.n;i++)grad[i+1]+=grad[i];const ziel=new Uint32Array(2*m),lang=new Uint16Array(2*m),dz=new Int16Array(2*m),pos=grad.slice(0,S.n);
 for(let i=0;i<m;i++){const a=dv.getUint32(i*12,true),b=dv.getUint32(i*12+4,true),l=dv.getUint16(i*12+8,true),z=dv.getInt16(i*12+10,true);ziel[pos[a]]=b;lang[pos[a]]=l;dz[pos[a]++]=z;ziel[pos[b]]=a;lang[pos[b]]=l;dz[pos[b]++]=-z}
 S.nb={start:grad,ziel,lang,dz};}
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
// Punkte im Bild und Dreiecke sind bei allen Kacheln gleich, samt der Schuerze am Rand, die Ritzen zudeckt. Sie werden einmal gebaut und geteilt
// Klettergaerten sind klein und haben Felsen von wenigen Metern: ihre feinste Stufe zeigt jeden Punkt, sonst waeren es spitze Dreiecke
const teile={};
function muster(n,fein){const s=mobil?4:fein?1:2;if(teile[s])return teile[s];const g=(n-1)/s+1,uv=new Float32Array((g*g+4*g)*2),ix=[],rand=[];let p=0;for(let i=0;i<g;i++)for(let j=0;j<g;j++){uv[p++]=(j*s+.5)/n;uv[p++]=(i*s+.5)/n}
 for(let i=0;i<g-1;i++)for(let j=0;j<g-1;j++){const a=i*g+j;ix.push(a,a+g,a+1,a+1,a+g,a+g+1)}
 for(let e=0;e<4;e++){const st0=g*g+rand.length;for(let q=0;q<g;q++)rand.push(e===0?q:e===1?(g-1)*g+q:e===2?q*g:q*g+g-1);for(let q=0;q<g-1;q++){const a=rand[e*g+q],b=rand[e*g+q+1],c=st0+q,d=st0+q+1;if(e===0||e===3)ix.push(a,c,b,b,c,d);else ix.push(a,b,c,b,d,c)}}
 for(const a of rand){uv[p++]=uv[2*a]+2;uv[p++]=uv[2*a+1]}      // +2 sagt dem Shader, dass es die Schuerze ist: sie haengt senkrecht, soll aber aussehen wie der Boden daneben und nicht wie Fels
 return teile[s]={s,g,uv:new THREE.BufferAttribute(uv,2),ix:new THREE.BufferAttribute(new Uint32Array(ix),1),rand}}
class Kachel{
 constructor(st,X,Y){this.st=st;this.X=X;this.Y=Y;this.z='neu';const r=S.K.pyramide.stufen[st].res;this.res=r;this.x0=X*512*r;this.y0=Y*512*r;this.gr=512*r}
 async lade(){if(this.z!=='neu')return;this.z='lädt';const O=S.O;try{const k=await holKachel(this.st,this.X,this.Y);if(S.O!==O)return;      // inzwischen eine andere Gegend, deren Kacheln heissen genauso
  const n=513,r=this.res,h=k.h;
  const nd=new Uint8Array(n*n*4),q=1/(2*r);let lo=1e9,hi=-1e9;for(let i=0;i<n;i++){const z=i*n,zo=i?z-n:z,zu=i<n-1?z+n:z;for(let j=0;j<n;j++){const v=h[z+j],nx=(h[j?z+j-1:z]-h[j<n-1?z+j+1:z+j])*q,nz=(h[zo+j]-h[zu+j])*q,l=127.5/Math.sqrt(nx*nx+1+nz*nz),o=4*(z+j);nd[o]=nx*l+127.5;nd[o+1]=l+127.5;nd[o+2]=nz*l+127.5;nd[o+3]=255;if(v<lo)lo=v;if(v>hi)hi=v}}
  const tn=new THREE.DataTexture(nd,n,n,THREE.RGBAFormat);tn.minFilter=tn.magFilter=THREE.LinearFilter;tn.needsUpdate=true;const ti=idTex(k.id,n,n);
  // Bild: eigenes oder Ausschnitt des Vorfahren
  let bs=this.st,bx=this.X,by=this.Y,sk=1,ox=0,oy=0;const bis=S.K.bild?S.K.bild.bis_stufe:-1;while(bs>bis&&bs>0){ox=(ox+(bx&1))/2;oy=(oy+(by&1))/2;sk/=2;bx>>=1;by>>=1;bs--}
  let tb=S.bildCache.get(bs+'_'+bx+'_'+by);if(!tb&&bis>=0){S.lade++;tb=new THREE.TextureLoader().loadAsync(S.O+`gelaende/${bs}_${bx}_${by}.jpg`).then(t=>{t.flipY=false;t.minFilter=THREE.LinearMipmapLinearFilter;t.anisotropy=4;t.needsUpdate=true;return t}).finally(()=>{S.lade--;lade()});S.bildCache.set(bs+'_'+bx+'_'+by,tb)}
  const m=mat(false,{tId:{value:ti},tNormal:{value:tn},tBild:{value:null},uIdGr:{value:new THREE.Vector2(n,n)},uBildT:{value:new THREE.Vector4(ox,oy,sk,sk)},uFein:{value:S.K.art==='Klettergarten'&&this.st===S.K.pyramide.stufen.length-1&&!mobil?1:0}});      // ist jeder Punkt gezeichnet, passt die Steilheit aus den Hoehen genau zur Flaeche
if(tb)tb.then(t=>{m.uniforms.tBild.value=t;neu()}).catch(()=>{});
  const {s,g,uv,ix,rand}=muster(n,S.K.art==='Klettergarten'&&this.st===S.K.pyramide.stufen.length-1),tief=r*6+20,pos=new Float32Array((g*g+4*g)*3);let p=0;
  for(let i=0;i<g;i++)for(let j=0;j<g;j++){pos[p]=this.x0+j*s*r;pos[p+1]=h[i*s*n+j*s];pos[p+2]=this.y0+i*s*r;p+=3}
  for(const a of rand){pos[p]=pos[3*a];pos[p+1]=pos[3*a+1]-tief;pos[p+2]=pos[3*a+2];p+=3}
  const geo=new THREE.BufferGeometry();geo.setAttribute('position',new THREE.BufferAttribute(pos,3));geo.setAttribute('uv',uv);geo.setIndex(ix);
  geo.boundingBox=new THREE.Box3(new THREE.Vector3(this.x0,lo-tief,this.y0),new THREE.Vector3(this.x0+this.gr,hi,this.y0+this.gr));geo.boundingSphere=geo.boundingBox.getBoundingSphere(new THREE.Sphere());
  this.mesh=new THREE.Mesh(geo,m);this.mesh.visible=false;this.lo=lo;this.hi=hi;welt.add(this.mesh);this.z='da';neu()}catch(e){this.z='fehlt';console.warn(e)}}
 weg(){if(this.mesh){welt.remove(this.mesh);this.mesh.geometry.dispose();const u=this.mesh.material.uniforms;u.tId.value.dispose();u.tNormal.value.dispose();this.mesh.material.dispose();this.mesh=null}this.z='neu'}
}
function gibt(st,X,Y){const v=S.K.pyramide.vorhanden[st];return v&&v.some(a=>a[0]===X&&a[1]===Y)}
function kachel(st,X,Y){const k=st+'_'+X+'_'+Y;let o=kacheln.get(k);if(!o){o=new Kachel(st,X,Y);kacheln.set(k,o)}o.zuletzt=performance.now();return o}
const feld6=new THREE.Frustum(),m4=new THREE.Matrix4(),b3=new THREE.Box3();
function lod(){if(!S.K)return;wandNah();const py=S.K.pyramide,max=py.stufen.length-1,c=kam.position,sicht=[];
 kam.updateMatrixWorld();feld6.setFromProjectionMatrix(m4.multiplyMatrices(kam.projectionMatrix,kam.matrixWorldInverse));
 // Fein wird nur, was im Bild liegt oder knapp daneben. Hinter der Kamera genuegt die grobe Stufe, so ist eine Gegend viel schneller da
 const imBild=k=>{const r=k.gr*.12;b3.min.set(k.x0-r,(k.lo??S.K.zmin)-r,k.y0-r);b3.max.set(k.x0+k.gr+r,(k.hi??S.K.zmax)+r,k.y0+k.gr+r);return feld6.intersectsBox(b3)};
 const besuch=(st,X,Y,nur)=>{const k=kachel(st,X,Y);if(k.z==='neu')k.lade();
  const dx=Math.max(k.x0-c.x,0,c.x-k.x0-k.gr),dz=Math.max(k.y0-c.z,0,c.z-k.y0-k.gr),dy=Math.max(c.y-(k.hi??S.K.zmax),0),d=Math.hypot(dx,dz,dy*.7);
  const fest=S.fest&&S.fest.some(b=>k.x0<b[2]&&k.x0+k.gr>b[0]&&k.y0<b[3]&&k.y0+k.gr>b[1]);
  if(st<max&&(d<k.gr*(mobil?1.1:st===max-1?1.2:1.7)||fest)&&imBild(k)){const ki=[];for(let a=0;a<2;a++)for(let b=0;b<2;b++)if(gibt(st+1,2*X+b,2*Y+a))ki.push([2*X+b,2*Y+a]);
   if(ki.length){const ob=ki.map(([x,y])=>kachel(st+1,x,y));ob.forEach(o=>{if(o.z==='neu')o.lade()});if(ob.every(o=>o.z==='da'||o.z==='fehlt')&&(ki.length===4||true)){
     // fehlende Kinder (ausserhalb des Massivs) deckt die Elternkachel nicht mehr ab, dort ist nichts
     ki.forEach(([x,y])=>besuch(st+1,x,y,nur));return}
    ki.forEach(([x,y])=>besuch(st+1,x,y,true))}}      // die feineren gleich mit bestellen, statt Stufe fuer Stufe zu warten
  if(!nur&&k.z==='da'){k.naehe=d;sicht.push(k)}};
 for(const [X,Y] of py.vorhanden[0])besuch(0,X,Y);
 for(const k of kacheln.values())if(k.mesh)k.mesh.visible=false;for(const k of sicht){k.mesh.visible=true;k.mesh.renderOrder=k.naehe}      // von vorn nach hinten, dann rechnet die Grafikkarte Verdecktes nicht aus
 for(const w of wandnetze){const b=w.box;w.mesh.renderOrder=Math.hypot(Math.max(b[0]-c.x,0,c.x-b[2]),Math.max(b[1]-c.z,0,c.z-b[3]))}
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
// Je Feld 4 Byte: Wert | Art, Grat, weitab, Randkluft, Spaltenrichtung | Lawine, Stein, Serac, Spalten | Lager, Wechte, Wissen ueber Schwierigkeit und Gefahr (0 nie gesehen bis 3 bekannt).
// Ohne Kern (S.W leer) steht dort die Wahrheit der Karte, im Spiel schickt der Kern, was der Kletterer weiss (werte)
function feldTex(){const F=S.F,d=S.feldDat,W=S.W,rk=F.randkluft,sr=F.spalten_richtung,wa=F.weitab;
 for(let i=0,o=0;i<S.n;i++,o+=4){const kl=!W||W[o+1]>>2&3;d[o+1]=F.art[i]|F.grat[i]<<2|(wa?wa[i]:0)<<3|(rk&&kl?rk[i]&1:0)<<4|(sr&&sr[i]<180?Math.round(sr[i]/22.5)%8:0)<<5;
  if(W){const a=W[o+1],b=W[o+2];d[o]=W[o];d[o+2]=a>>4|b<<4;d[o+3]=b>>6|(b>>2&12)|(a&15)<<4}
  else{d[o]=wert(i);d[o+2]=F.gefahr_law[i]|F.gefahr_stein[i]<<2|F.gefahr_serac[i]<<4|Math.min(F.spalten[i],3)<<6;d[o+3]=F.lager[i]|F.wechte[i]<<2|240}}
 U.uFeld.value.needsUpdate=true;S.wandAlt=S.wandNeu=true;neu()}
// Wohin ein Feld schaut und wie steil es ist, beides auf 45 Grad gerundet, damit die Muster ueber Nachbarfelder durchlaufen
function lageTex(hh){const F=S.F,d=new Uint8Array(1024*hh*4);for(let i=0;i<S.n;i++){d[4*i]=F.richtung[i]===255?0:Math.round(F.richtung[i]/22.5)%8;d[4*i+1]=Math.min(2,Math.round(F.steil[i]/45))}if(U.uLage.value)U.uLage.value.dispose();U.uLage.value=new THREE.DataTexture(d,1024,hh,THREE.RGBAFormat);U.uLage.value.needsUpdate=true}
/** Was der Kletterer weiss, je Feld 4 Byte: Mitte der Schaetzung (0 nie gesehen) | Wissen Schwierigkeit, Wissen Gefahr, Lawinen, Steinschlag | Eisschlag, Spalten, Wechte, Lager | von und Breite der Spanne */
function werte(w){S.W=w;feldTex()}
let schneeDa=null;
function zustTex(){const d=S.zustDat,s=schneeDa;if(s)for(let i=0;i<S.n;i++){d[4*i]=0;d[4*i+1]=s[i]}else d.fill(0);if(S.route)for(const f of S.route.felder)d[4*f]=2;for(const f of S.paint||[])d[4*f]=1;for(let i=0;i<S.n;i++)d[4*i+2]=0;S.zoneVon=new Map();for(const z of S.zonen||[])for(const f of z.felder){if(!S.zoneVon.has(f)||z.an){S.zoneVon.set(f,z.nr);d[4*f+2]=z.art+1+(z.an?4:0)}}U.uZust.value.needsUpdate=true;S.wandAlt=S.wandNeu=true;neu()}
/** Gefahrenzonen am Berg: nr, art (0 Lawinen, 1 Steinschlag, 2 Eis), felder und an */
function zonen(l){if(!l.length&&!(S.zonen||[]).length)return;S.zonen=l;zustTex()}
/** Neuschnee je Feld, 0 bis 255, oder eine Zahl von 0 bis 1 fuer den ganzen Berg */
function schnee(s){const zahl=typeof s==='number';U.uSchnee.value=zahl?s:0;schneeDa=zahl?(s?new Uint8Array(S.n).fill(s*255):null):s;zustTex()}
/** Diese Felder haben Farbe und Muster (Zustand 2), die einer gezeichneten Linie zusaetzlich einen hellen Rand (rand) */
function felder(liste,rand){S.route=liste&&!rand?{felder:liste}:null;S.paint=rand?liste:[];zustTex()}
// ---------- Sonne, Schatten, Nacht, Sicht ----------
let schattenPass=null;
function schattenKarte(){if(schattenPass){schattenPass.t.dispose();schattenPass.rt.dispose()}const [nx,ny]=S.gn,t=new THREE.DataTexture(S.gh,nx,ny,THREE.RedFormat,THREE.FloatType);t.needsUpdate=true;
 const rt=new THREE.WebGLRenderTarget(nx,ny,{depthBuffer:false,minFilter:THREE.LinearFilter,magFilter:THREE.LinearFilter}),m=new THREE.ShaderMaterial({glslVersion:THREE.GLSL3,depthTest:false,depthWrite:false,vertexShader:'void main(){gl_Position=vec4(position.xy,0.,1.);}',fragmentShader:SFS,
  uniforms:{tH:{value:t},uN:{value:new THREE.Vector2(nx,ny)},uS:{value:new THREE.Vector2()},uR:{value:S.gres},uTn:{value:1}}}),q=new THREE.Mesh(new THREE.PlaneGeometry(2,2),m);q.frustumCulled=false;const s=new THREE.Scene();s.add(q);schattenPass={t,rt,m,s};U.uSchatten.value=rt.texture;schatten()}
/** Sonne: Hoehe ueber dem Horizont und Richtung in Grad (0 Norden, 90 Osten). Ab dunkel Grad darunter ist Nacht (P303) */
function sonne(hoch,richtung,dunkel=6){S.tief=hoch;S.az=richtung;const el=Math.max(1.5,hoch)*Math.PI/180,az=richtung*Math.PI/180;U.uSonne.value.set(Math.cos(el)*Math.sin(az),Math.sin(el),-Math.cos(el)*Math.cos(az));
 U.uNacht.value=Math.min(1,Math.max(0,-hoch/dunkel));U.uWarm.value=Math.min(1,Math.max(0,1-(hoch-1)/11));schatten()}
function schatten(){neu();if(!schattenPass)return;const el=Math.max(1.5,S.tief)*Math.PI/180,az=S.az*Math.PI/180,u=schattenPass.m.uniforms;u.uS.value.set(Math.sin(az),-Math.cos(az));u.uTn.value=Math.tan(el);R.setRenderTarget(schattenPass.rt);R.render(schattenPass.s,kam);R.setRenderTarget(null)}
/** Wie weit man sieht: bei schlechter Sicht nach halb Metern zur Haelfte und nach weg Metern gar nichts mehr, nachts so weit die Lampe reicht. Gemessen wird vom eigenen Ort */
/** Heller fuer die eigene Karte beim Planen, ohne schwarze Schattenwaende */
function hell(ja){U.uHell.value=ja?1:0;neu()}
function sicht(halb,weg,lampe){U.uSicht.value.set(halb||0,weg||0,lampe||0);neu()}
function hoehe(x,z){if(!S.gh)return 0;const [nx,ny]=S.gn,j=Math.min(Math.max(x/S.gres|0,0),nx-1),i=Math.min(Math.max(z/S.gres|0,0),ny-1);return S.gh[i*nx+j]}
// liegt ein Berg zwischen der Kamera und diesem Punkt? Grob, mit den Hoehen der Schatten
function verdeckt(x,y,z){const c=kam.position,dx=x-c.x,dy=y-c.y,dz=z-c.z,d=Math.hypot(dx,dy,dz),bis=1-Math.max(90,S.gres*2.5)/d;for(let k=1;k<=26;k++){const t=bis*k/26;if(t<=0)break;if(hoehe(c.x+dx*t,c.z+dz*t)>c.y+dy*t+S.gres*.35)return true}return false}
// ---------- Schilder ----------
let ortEl=[];
/** Schilder: art gipfel, huette, lager, ort oder depot, dazu name, x, y (in der Karte), z und, wenn bekannt, feld */
function schilder(l){const s=opt.schild;s.textContent='';ortEl=l.map(o=>{const e=document.createElement('div'),g=o.art==='gipfel';e.className='ort '+(g?'g':'l art-'+o.art);e.textContent=o.name;s.appendChild(e);return{o,e,v:new THREE.Vector3(o.x,o.z+(g?6:2),o.y),p:g&&!o.nah?0:1}});neu()}
function orte(){const w=cv.clientWidth,h=cv.clientHeight,frei=[],v=new THREE.Vector3();if(S.F)for(const l of E.leute){const p=feldOrt(l.feld);if(p&&(!p[2]||l.blass)){const b=l.name.length*7+26;frei.push([l.links?p[0]-11-b/2:p[0]+11+b/2,p[1],b])}}      // Namen anderer Leute haben Vorrang
 for(const a of ortEl.slice().sort((a,b)=>(a.o.ziel?-2:a.o.wichtig?-1:a.p)-(b.o.ziel?-2:b.o.wichtig?-1:b.p)||a.v.distanceTo(kam.position)-b.v.distanceTo(kam.position))){let x,y,ok;const bw=a.o.name.length*7+26;
  if(S.vorn){const p=a.o.feld>=0?wandPunkt(a.o.feld):null;ok=!!p;if(p)[x,y]=p}
  else{const d=a.v.distanceTo(kam.position);v.copy(a.v).project(kam);ok=v.z<1&&(a.p===0||d<(a.o.weit||3500))&&!(U.uSicht.value.y>0&&!a.o.wichtig&&a.v.distanceTo(U.uIch.value)>U.uSicht.value.y)&&(a.o.wichtig||!verdeckt(a.v.x,a.v.y+(a.p===0?50:12),a.v.z));x=(v.x*.5+.5)*w;y=(-v.y*.5+.5)*h}
  const mx=a.p?x+14+bw/2:x;ok=ok&&x>4&&y>(a.p?16:44)+(S.obenFrei||0)&&mx+bw/2<w-2&&mx-bw/2>2&&y<h-6;if(ok&&frei.some(f=>Math.abs(f[0]-mx)<(f[2]+bw)/2&&Math.abs(f[1]-y)<24))ok=false;if(ok){frei.push([mx,y,bw]);a.e.style.display='block';a.e.style.left=x+'px';a.e.style.top=y+'px'}else a.e.style.display='none'}}
// ---------- Linien, eigener Punkt, Ringe, Marken, andere Leute: gezeichnet auf einer eigenen Ebene ueber dem Bild ----------
const vk=new THREE.Vector3(),fp=f=>[S.F.x[f],S.F.z[f],S.F.y[f]];
function schirm(p){vk.set(p[0],p[1],p[2]).project(kam);return vk.z>1||vk.z<-1?null:[(vk.x*.5+.5)*cv.clientWidth,(-vk.y*.5+.5)*cv.clientHeight,verdeckt(p[0],p[1],p[2])]}
function wandPunkt(f){const w=WV.w,e=w&&w.mitte.get(f);return e?[(WV.x+(e[0]/e[2]+.5)*WV.z)/S.pr,(WV.y+(w.nv-.5-e[1]/e[2])*WV.z)/S.pr]:null}
const wandOrt=(s,h)=>{const w=WV.w;return[(WV.x+((s-w.s0)/w.ds+.5)*WV.z)/S.pr,(WV.y+(w.nv-.5-(h-w.h0)/w.dh)*WV.z)/S.pr]};
const feldOrt=f=>S.vorn?wandPunkt(f):schirm(fp(f));
const ARTEN={band:['rgba(255,255,255,.34)',17,null,0],weg:['#fff',4.5,null,3.5],rest:['#fff',3,[9,8],3],route:['#fff',2.4,null,2],luecke:['#F2C14E',4,[4,6],3.5],umweg:['#8FC7E8',3.5,[8,6],3],abstieg:['rgba(255,255,255,.42)',2,[3,7],0],fussweg:['#E9D9B0',2.6,[2,7],2.4],seil:['#F4D133',2,null,1],spur:['#A9AEB2',1.8,null,1],irr:['#E58B78',3,[3,6],2.5],nebenan:['rgba(255,255,255,.4)',1.2,null,0]};
function zieh(x,pts,art){const [farbe,breit,muster,rand]=ARTEN[art];x.lineJoin=x.lineCap='round';
 for(const hinten of [true,false]){const wege=[];let l=null;for(let i=0;i<pts.length;i++){const p=pts[i];if(!p){l=null;continue}const v=!!p[2]&&!!(pts[i-1]?pts[i-1][2]:p[2]);if(v!==hinten){l=null;continue}if(!l){l=[];wege.push(l);if(pts[i-1])l.push(pts[i-1])}l.push(p)}
  if(!wege.length)continue;x.globalAlpha=hinten?.22:1;x.beginPath();for(const q of wege)q.forEach((p,i)=>i?x.lineTo(p[0],p[1]):x.moveTo(p[0],p[1]));
  if(rand&&!hinten){x.setLineDash(muster||[]);x.strokeStyle='rgba(20,24,27,.72)';x.lineWidth=breit+rand;x.stroke()}x.setLineDash(muster||[]);x.strokeStyle=farbe;x.lineWidth=breit;x.stroke()}
 x.setLineDash([]);x.globalAlpha=1}
// Bildschirmpunkte einer Linie: aus Feldern, aus einer Route der Karte oder aus Punkten
// Fuehrt eine Linie auf einen Gipfel, geht sie bis ganz hinauf und nicht nur bis zur Mitte des letzten Felds (SPIELTEST-2, Punkt 26)
const gipfelVon=f=>S.gipfel&&S.gipfel.get(f)||null;
function linienPunkte(l){const e=l.route?l.route.felder[l.route.felder.length-1]:l.felder?l.felder[l.felder.length-1]:-1,g=l.art!=='seil'&&l.art!=='spur'?gipfelVon(e):null;if(l.route){const r=l.route;if(!S.vorn){const p=r.linie.map(p=>schirm([p[0],p[2],p[1]]));if(g)p.push(schirm(g));return p}return r.wand===WV.w.kurz?r.linie_wand.map(p=>wandOrt(p[0],p[1])):[]}
 if(l.punkte)return S.vorn?[]:l.punkte.map(schirm);const p=l.felder.map(feldOrt);if(g)p.push(S.vorn?wandSpitze(e):schirm(g));return p}
const wandSpitze=f=>{const w=WV.w,e=w.mitte.get(f),p=wandPunkt(f);return p&&[p[0],(WV.y+(w.nv-1-e[6])*WV.z)/S.pr]};
function kreis(x,p,r,f,s,b){x.beginPath();x.arc(p[0],p[1],r,0,7);if(f){x.fillStyle=f;x.fill()}if(s){x.strokeStyle=s;x.lineWidth=b;x.stroke()}}
function schrift(x,g,dick){x.font=`${dick||600} ${g}px ${opt.schrift||'system-ui'}`}
function tafel(x,p,text,blass){schrift(x,14,500);const w=x.measureText(text).width;x.globalAlpha=blass?.62:1;x.fillStyle='rgba(24,29,33,.86)';x.beginPath();x.roundRect(p[0]+11,p[1]-12,w+16,24,3);x.fill();x.fillStyle='#F3F1EA';x.textAlign='left';x.textBaseline='middle';x.fillText(text,p[0]+19,p[1]+1);x.globalAlpha=1}
let treffer=[];
function ebene(){const w=cv.clientWidth,h=cv.clientHeight,c=ec,W=Math.round(w*S.pr),H=Math.round(h*S.pr);if(c.width!==W||c.height!==H){c.width=W;c.height=H}const x=c.getContext('2d');x.setTransform(S.pr,0,0,S.pr,0,0);x.clearRect(0,0,w,h);treffer=[];if(!S.F)return;
 if(S.vorn&&S.zustand===2)for(const r of S.routen)if(r.wand===WV.w.kurz&&!E.linien.some(l=>l.route===r))zieh(x,r.linie_wand.map(p=>wandOrt(p[0],p[1])),'nebenan');
 for(const l of E.linien)if(l.art!=='seil'){const p=linienPunkte(l);if(S.zustand===4&&l.art==='weg')zieh(x,p,'band');zieh(x,p,l.art)}
 for(const f of E.punkte){const p=feldOrt(f);if(p&&!p[2])kreis(x,p,S.zustand===4?6:4,'#fff','#14181B',2)}
 const eng=E.ende>=0&&E.ringe.length>1&&(()=>{const m=feldOrt(E.ende),q=E.ringe.map(feldOrt).filter(Boolean);return m&&q.length&&q.reduce((s,p)=>s+Math.hypot(p[0]-m[0],p[1]-m[1]),0)/q.length<24})();      // von weitem lägen die Ringe uebereinander
 if(!eng)for(const f of E.ringe){const p=feldOrt(f);if(p&&!p[2])kreis(x,p,9,'rgba(255,255,255,.28)','#fff',2.4)}
 const I=E.ich;if(I){const g=gang(I),a=I.pts,i=Math.floor(g),t=g-i,ort=i>=a.length-1?a[a.length-1]:a[i].map((v,k)=>v+(a[i+1][k]-v)*t);U.uIch.value.set(...ort);
  const flach=S.vorn?I.felder.map(wandPunkt):null,auf=S.vorn?null:schirm(ort),teil=(von,bis)=>S.vorn?flach.slice(von,bis+1):a.slice(von,bis+1).map(schirm);
  const j=S.vorn?Math.min(I.felder.length-1,Math.round(I.glied(g))):0,p=S.vorn?flach[j]:auf;
  if(I.rest!==false)zieh(x,S.vorn?teil(j,I.felder.length-1):[auf,...teil(i+1,a.length-1)],'rest');zieh(x,S.vorn?teil(0,j):[...teil(0,i),auf],'weg');
  for(const l of I.irr||[])zieh(x,l.map(feldOrt),'irr');
  if(E.frage>=0){const q=feldOrt(E.frage);if(q){kreis(x,q,14,'rgba(24,29,33,.9)','#E8AE5C',2.5);schrift(x,19,700);x.fillStyle='#E8AE5C';x.textAlign='center';x.textBaseline='middle';x.fillText('?',q[0],q[1]+1)}}
  else if(p){kreis(x,p,17,'rgba(232,174,92,.35)');kreis(x,p,9,'#E8AE5C','#14181B',2.5)}}
 for(const l of E.linien)if(l.art==='seil')zieh(x,linienPunkte(l),l.art);      // das Seil liegt auf der eigenen Linie
 for(const l of E.linien)if(l.art==='weg'||l.art==='route'){const f=l.route?l.route.felder:l.felder,e=f&&f[f.length-1],g=gipfelVon(e);if(g){const p=S.vorn?wandSpitze(e):schirm(g);if(p&&!p[2]){x.beginPath();x.moveTo(p[0],p[1]-7);x.lineTo(p[0]+8,p[1]+6);x.lineTo(p[0]-8,p[1]+6);x.closePath();x.fillStyle='#fff';x.strokeStyle='#14181B';x.lineWidth=2;x.stroke();x.fill()}}}
 // Eine Menge ohne Namen: je Kopf ein Punkt, ueber die Felder verteilt, auf denen sie sich gerade draengen
 for(const l of E.leute)if(l.menge){const n=Math.min(l.zahl,120),m=l.menge.length;x.fillStyle='#C9D6DC';x.strokeStyle='#14181B';x.lineWidth=1;for(let i=0;i<n;i++){const p=feldOrt(l.menge[Math.floor(i*m/n)]);if(!p||p[2])continue;const k=i%Math.max(1,Math.ceil(n/m)),r=2.6*Math.sqrt(k),w=k*2.4;x.beginPath();x.arc(p[0]+r*Math.cos(w),p[1]+r*Math.sin(w)*.6,2.3,0,7);x.fill();x.stroke()}}
 for(const l of E.leute){const p=feldOrt(l.feld);if(!p||p[2]&&!l.blass)continue;x.globalAlpha=l.blass?.5:1;if(!l.menge)kreis(x,p,7,'#7FA0B0','#14181B',2);x.globalAlpha=1;schrift(x,14,500);tafel(x,l.links?[p[0]-x.measureText(l.name).width-38,p[1]]:l.menge?[p[0],p[1]-26]:p,l.name,l.blass)}
 for(const m of E.marken){const p=feldOrt(m.feld);if(!p||p[2])continue;treffer.push([p[0],p[1],m.nr]);const g=m.an?13:11,f=m.art==='gefahr'?'#E8AE5C':'#E58B78';x.beginPath();x.moveTo(p[0],p[1]-g-3);x.lineTo(p[0]+g,p[1]+g*.72);x.lineTo(p[0]-g,p[1]+g*.72);x.closePath();x.lineJoin='round';x.fillStyle=f;x.strokeStyle=m.an?'#fff':'#14181B';x.lineWidth=m.an?3:2;x.fill();x.stroke();schrift(x,14,700);x.fillStyle='#14181B';x.textAlign='center';x.textBaseline='middle';x.fillText('!',p[0],p[1]+1)}
 for(const a of ortEl)if(a.o.art==='eigen'||a.o.art==='depot'||a.o.art==='geplant'){const p=a.o.feld>=0?feldOrt(a.o.feld):null;if(p&&!p[2])platzzeichen(x,p,a.o.art)}
 lagerzeichen(x,w,h)}
/** Eigene Lager (Zelt), Lasten am Berg (Kiste) und geplante Lager (leerer Kreis) */
function platzzeichen(x,p,art){if(art==='geplant'){kreis(x,p,6,'rgba(24,29,33,.6)','#F3EBD8',2);return}kreis(x,p,10,'#F3EBD8','#14181B',2);x.fillStyle=art==='eigen'?'#B23A2C':'#8A5A2B';x.beginPath();if(art==='eigen'){x.moveTo(p[0],p[1]-5.5);x.lineTo(p[0]+6,p[1]+4.5);x.lineTo(p[0]-6,p[1]+4.5)}else x.rect(p[0]-4.5,p[1]-4,9,8);x.closePath();x.fill()}
/** Basislager oder Ausgangspunkt: immer zu sehen, hinter dem Berg blasser, ausserhalb des Bilds als Pfeil am Rand (Punkt 6) */
function lagerzeichen(x,w,h){const l=E.lager;if(!l||!(l.feld>=0))return;let p,weg=null,oben=(S.obenFrei||0)+34;
 if(S.vorn){p=wandPunkt(l.feld);if(!p){const W=WV.w,o=fp(l.feld),k=W.kurz+'|'+l.feld;if(!l.nah||l.nah[0]!==k){let b=1e18,f=-1;for(const [q] of W.mitte){const a=fp(q),d=(a[0]-o[0])**2+(a[2]-o[2])**2+.2*(a[1]-o[1])**2;if(d<b){b=d;f=q}}l.nah=[k,f]}const n=wandPunkt(l.nah[1]);p=[n[0],h+99];weg=1}}
 else{const v=vk.set(...fp(l.feld)).applyMatrix4(kam.matrixWorldInverse),t=Math.tan(kam.fov*Math.PI/360),hinter=v.z>-1,z=hinter?1:-v.z;p=hinter?[w/2+v.x*1e4,h/2-v.y*1e4]:[(v.x/z/t/kam.aspect*.5+.5)*w,(-v.y/z/t*.5+.5)*h,verdeckt(...fp(l.feld))]}
 const rx=38,drin=p[0]>=rx&&p[0]<=w-rx&&p[1]>=oben&&p[1]<=h-26;
 if(!drin){const cx=w/2,cy=(oben+h-34)/2,dx=p[0]-cx,dy=p[1]-cy,k=Math.min((w/2-rx)/Math.max(1e-6,Math.abs(dx)),((h-34-oben)/2)/Math.max(1e-6,Math.abs(dy)));weg=Math.atan2(dy,dx);p=weg!==null&&S.vorn?[klemm(p[0],rx,w-rx),p[1]>h-26?h-34:oben]:[cx+dx*k,cy+dy*k];if(S.vorn)weg=p[1]>h/2?Math.PI/2:-Math.PI/2}else weg=null;
 x.globalAlpha=p[2]&&weg===null?.7:1;kreis(x,p,15,'#F3EBD8','#14181B',2.5);x.beginPath();x.moveTo(p[0],p[1]-8);x.lineTo(p[0]+9,p[1]+7);x.lineTo(p[0]-9,p[1]+7);x.closePath();x.fillStyle='#B23A2C';x.fill();x.beginPath();x.moveTo(p[0],p[1]-1);x.lineTo(p[0]+3,p[1]+7);x.lineTo(p[0]-3,p[1]+7);x.closePath();x.fillStyle='#F3EBD8';x.fill();
 if(weg!==null){const a=Math.cos(weg),b=Math.sin(weg);x.beginPath();x.moveTo(p[0]+a*30,p[1]+b*30);x.lineTo(p[0]+a*19-b*8,p[1]+b*19+a*8);x.lineTo(p[0]+a*19+b*8,p[1]+b*19-a*8);x.closePath();x.fillStyle='#F3EBD8';x.strokeStyle='#14181B';x.lineWidth=2;x.stroke();x.fill()}
 schrift(x,14,500);const b=x.measureText(l.name).width+27,links=p[0]+b+10>w,q=[links?p[0]-b-15:p[0]+6,p[1]];tafel(x,q,l.name);x.globalAlpha=1}
/** Alles, was ueber dem Bild liegt. linien: art und felder, punkte oder route; ringe: Felder; marken: nr, feld, art, an; leute: name, feld, blass; frage: Feld mit Fragezeichen */
function zeig(d){E=Object.assign(leereEbene(),{ich:E.ich,ende:E.ende},d);neu()}
// ---------- Der eigene Punkt geht mit ----------
function gang(I){if(!I.lauf)return I.steht;const t=Math.min(1,(performance.now()-I.lauf.t0)/I.lauf.ms);if(t>=1){I.steht=I.lauf.nach;I.lauf=null;ruf('angekommen');return I.steht}neu();return I.lauf.von+(I.lauf.nach-I.lauf.von)*(t*t*(3-2*t))}
/** Die eigene Linie und wo man auf ihr ist (glied). weg.route ist eine Route der Karte, dann laeuft die Linie genau darauf. ms: so lange dauert der Weg vom alten Platz, 0 heisst sofort */
function ich(weg,ms){if(!weg){E.ich=null;U.uIch.value.set(1e9,0,0);neu();return}
 const r=weg.route,a=r?r.linie.map(p=>[p[0],p[2],p[1]]):weg.felder.map(fp);let auf=weg.felder.map((_,i)=>i);
 if(r){let k=0;auf=weg.felder.map(f=>{const o=fp(f);let b=1e18,j=k;for(let q=k;q<a.length;q++){const d=(a[q][0]-o[0])**2+(a[q][1]-o[1])**2+(a[q][2]-o[2])**2;if(d<b){b=d;j=q}}return k=j})}
 {const g=gipfelVon(weg.felder[weg.felder.length-1]);if(g){a.push(g);auf[auf.length-1]=a.length-1}}
 const alt=E.ich,nach=auf[weg.glied],I={pts:a,felder:weg.felder,irr:weg.irr,steht:nach,schluessel:weg.schluessel,lauf:null,glied(g){let i=0;while(i<auf.length-1&&auf[i+1]<=g)i++;return i}};
 if(alt&&ms>0&&alt.schluessel===weg.schluessel&&alt.pts.length===a.length){const von=gang(alt);if(Math.abs(von-nach)>.01)I.lauf={von,nach,t0:performance.now(),ms}}
 E.ich=I;U.uIch.value.set(...a[nach]);neu()}
/** Ein Klick ueberspringt den Weg (P303) */
function sofort(){const I=E.ich;if(!I||!I.lauf)return false;I.steht=I.lauf.nach;I.lauf=null;neu();ruf('angekommen');return true}
// ---------- Kamera ----------
/** Zeigt diese Felder, in steilen Waenden von vorn, sonst schraeg von oben. ms 0 heisst sofort */
function blickAuf(l,ms,rand=1.3,lager=-1){const F=S.F;if(!l.length||!F)return;const lo=[1e9,1e9,1e9],hi=[-1e9,-1e9,-1e9];let sx=0,sz=0,st=0;
 for(const f of l){const p=fp(f);for(let k=0;k<3;k++){lo[k]=Math.min(lo[k],p[k]);hi[k]=Math.max(hi[k],p[k])}st+=F.steil[f];if(F.richtung[f]!==255){const a=F.richtung[f]*2*Math.PI/180,g=.2+F.steil[f]/90;sx+=Math.sin(a)*g;sz-=Math.cos(a)*g}}
 st/=l.length;if(Math.hypot(sx,sz)<1e-3){sx=0;sz=1}const n=Math.hypot(sx,sz),dx=sx/n,dz=sz/n,m=[0,1,2].map(k=>(lo[k]+hi[k])/2);
 let el=(st>=60?3:st>=45?16:30)*Math.PI/180;const tan=Math.tan(kam.fov*Math.PI/360),abstand=()=>{const b=Math.abs(hi[0]-lo[0])*Math.abs(dz)+Math.abs(hi[2]-lo[2])*Math.abs(dx),t=Math.abs(hi[0]-lo[0])*Math.abs(dx)+Math.abs(hi[2]-lo[2])*Math.abs(dz),h=(hi[1]-lo[1])*Math.cos(el)+t*Math.sin(el);return Math.max(260,h/(2*tan)*rand,b/(2*tan*kam.aspect)*rand)+t*.4};let d=abstand();
 // Das Basislager kommt mit ins Bild, wenn der Berg dabei nicht zu klein wird (Punkt 6)
 if(lager>=0){const p=fp(lager),a=[lo.slice(),hi.slice()];for(let k=0;k<3;k++){lo[k]=Math.min(lo[k],p[k]);hi[k]=Math.max(hi[k],p[k])}const e=abstand();if(e<=d*1.8){d=e;for(let k=0;k<3;k++)m[k]=(lo[k]+hi[k])/2}else{lo.splice(0,3,...a[0]);hi.splice(0,3,...a[1])}}
 const z=new THREE.Vector3(...m),p=new THREE.Vector3();
 // Liegt die Linie hinter einem Grat, geht der Blick hoeher, bis man sie sieht. Geprueft werden Stellen auf der Linie selbst, die Mitte des Bergs steckt im Fels
 const war=kam.position.clone(),stellen=[...Array(9).keys()].map(k=>fp(l[Math.round(k*(l.length-1)/8)]));let gut=null;
 for(let k=0;k<6;k++,el+=.14){p.set(m[0]+dx*Math.cos(el)*d,m[1]+Math.sin(el)*d,m[2]+dz*Math.cos(el)*d);p.y=Math.max(p.y,boden(p.x,p.z)+40);kam.position.copy(p);const zu=stellen.filter(o=>verdeckt(o[0],o[1]+10,o[2])).length;if(!gut||zu<gut.zu)gut={zu,p:p.clone()};if(zu<=1)break}p.copy(gut.p);kam.position.copy(war);
 steht.gut=false;zoomRest=0;if(ms===0){flugz=null;strg.target.copy(z);kam.position.copy(p);strg.update();neu()}else flug(z,p,ms)}
/** Schiebt den Blick so, dass dieses Feld gut im Bild ist, und laesst Richtung und Abstand, wie sie sind (Punkt 12). Ist es schon gut zu sehen, bleibt alles */
function folge(f){if(f<0||!S.F)return;if(S.vorn){const p=wandPunkt(f),w=wc.clientWidth,h=wc.clientHeight;if(p&&(p[0]<w*.2||p[0]>w*.8||p[1]<h*.32||p[1]>h*.94)){WV.x+=(w*.5-p[0])*S.pr;WV.y+=(h*.6-p[1])*S.pr;wandHalt();S.wandNeu=true;neu()}return}
 const w=cv.clientWidth,h=cv.clientHeight,o=new THREE.Vector3(...fp(f)),p=schirm(fp(f));if(p&&p[0]>w*.2&&p[0]<w*.8&&p[1]>h*.32&&p[1]<h*.94)return;
 const d=strg.target.clone().sub(kam.position).normalize(),tiefe=Math.max(120,p?o.clone().sub(kam.position).dot(d):kam.position.distanceTo(strg.target)),oben=new THREE.Vector3(0,1,0).applyQuaternion(kam.quaternion),soll=o.clone().addScaledVector(d,-tiefe).addScaledVector(oben,tiefe*Math.tan(kam.fov*Math.PI/360)*.2);
 const ziel=soll.clone().addScaledVector(d,tiefe);soll.y=Math.max(soll.y,boden(soll.x,soll.z)+45);flug(ziel,soll,600)}      // liegt dort Boden, schaut man etwas von oben
// ---------- Grenzen der Kamera (Punkt 17): nie weiter weg, als die Karte das Bild fuellt, nie ueber den Rand, immer ueber dem Boden ----------
const steht={p:new THREE.Vector3(),z:new THREE.Vector3(),gut:false},klemm=(v,a,b)=>Math.min(Math.max(v,a),b);
/** Hoehe des Gelaendes, glatt zwischen den Stuetzpunkten */
function boden(x,z){if(!S.gh)return 0;const [nx,ny]=S.gn,u=klemm(x/S.gres,0,nx-1.001),v=klemm(z/S.gres,0,ny-1.001),j=u|0,i=v|0,a=u-j,b=v-i,H=S.gh,o=i*nx+j;return(H[o]*(1-a)+H[o+1]*a)*(1-b)+(H[o+nx]*(1-a)+H[o+nx+1]*a)*b}
// Der Dunst am Rand reicht nie bis zu einer Route oder einem Gipfel
// Viele Karten sind kein volles Rechteck: Wo Kacheln fehlen, hoert das Gelaende mitten in der Karte auf. randFern gibt je Kaestchen, wie weit es bis dorthin ist (SPIELTEST-2 C)
function randFern(){const [W,H]=S.K.groesse,n=192,cx=W/n,cy=H/n,py=S.K.pyramide,max=py.stufen.length-1,da=py.stufen.map(s=>new Set((py.vorhanden[s.stufe]||[]).map(([x,y])=>x+'_'+y))),gr=py.stufen.map(s=>s.res*512);
 const gibts=(x,y)=>{if(!da[0].has((x/gr[0]|0)+'_'+(y/gr[0]|0)))return false;for(let s=0;s<max;s++){const X=x/gr[s]|0,Y=y/gr[s]|0;let kinder=0;for(let a=0;a<2;a++)for(let b=0;b<2;b++)if(da[s+1].has((2*X+b)+'_'+(2*Y+a)))kinder++;if(!kinder)return true;if(!da[s+1].has((x/gr[s+1]|0)+'_'+(y/gr[s+1]|0)))return false}return true};
 const d=new Float32Array(n*n),q=Math.hypot(cx,cy);for(let i=0;i<n;i++)for(let j=0;j<n;j++)d[i*n+j]=gibts((j+.5)*cx,(i+.5)*cy)?1e9:0;
 const weite=d=>{
 const zu=(o,i,j,w)=>{if(i>=0&&j>=0&&i<n&&j<n)d[o]=Math.min(d[o],d[i*n+j]+w)};
 for(let i=0;i<n;i++)for(let j=0;j<n;j++){const o=i*n+j;zu(o,i,j-1,cx);zu(o,i-1,j,cy);zu(o,i-1,j-1,q);zu(o,i-1,j+1,q)}
 for(let i=n-1;i>=0;i--)for(let j=n-1;j>=0;j--){const o=i*n+j;zu(o,i,j+1,cx);zu(o,i+1,j,cy);zu(o,i+1,j+1,q);zu(o,i+1,j-1,q)}};weite(d);
 for(let o=0;o<n*n;o++)d[o]=Math.max(0,d[o]-Math.max(cx,cy)*1.2);return{d,n,cx,cy,weite}}
function saum(){const [W,H]=S.K.groesse,F=S.F,R=randFern(),nah=new Float32Array(R.n*R.n).fill(1e9),stelle=(x,y)=>klemm(y/R.cy|0,0,R.n-1)*R.n+klemm(x/R.cx|0,0,R.n-1);let e=1e9;const n=(x,y)=>{nah[stelle(x,y)]=0;e=Math.min(e,x,y,W-x,H-y,R.d[stelle(x,y)])};for(const r of S.routen)for(const f of r.felder)n(F.x[f],F.y[f]);for(const o of S.orte)if(o.art==='gipfel')n(o.x,o.y);S.saum=klemm(e*.7,3*S.gres,.12*Math.min(W,H));U.uSaum.value=S.saum;R.weite(nah);const t=new Uint8Array(R.n*R.n*4);for(let o=0;o<R.n*R.n;o++)t[4*o]=Math.min(255,R.d[o]/klemm(nah[o]*.8,S.saum,.35*Math.min(W,H))*200);      // weit weg von allen Wegen ist der Dunst breit, an ihnen schmal
 if(U.uRand.value)U.uRand.value.dispose();const x=new THREE.DataTexture(t,R.n,R.n,THREE.RGBAFormat);x.minFilter=x.magFilter=THREE.LinearFilter;x.needsUpdate=true;U.uRand.value=x}
const weitest=()=>.9*Math.min(...S.K.groesse)/(2*Math.tan(kam.fov*Math.PI/360)*Math.max(1,kam.aspect));
function halte(){if(!S.K||!S.gh)return;const c=kam.position,z=strg.target,[W,H]=S.K.groesse,s=S.saum,v=halte.v||(halte.v=new THREE.Vector3());
 // Schieben: vor dem Rand wird es immer zaeher und hoert dann auf
 const zaeh=(neu,alt,a,b)=>{if(steht.gut&&!flugz){const d=neu-alt,w=.15*(b-a),rest=d<0?alt-a:b-alt;if(rest<w)neu=alt+d*klemm(rest/w,0,1)}return klemm(neu,a,b)};
 // Der Drehpunkt bleibt am Berg, sonst schaute man irgendwann nur noch in den Himmel
 const um=Math.max(40,.05*c.distanceTo(z));let kuppe=boden(z.x,z.z);for(const [a,b] of [[um,0],[-um,0],[0,um],[0,-um]])kuppe=Math.max(kuppe,boden(z.x+a,z.z+b));
 v.set(zaeh(z.x,steht.z.x,s,W-s),klemm(z.y,S.K.zmin,kuppe+um*.5),zaeh(z.z,steht.z.z,s,H-s)).sub(z);z.add(v);c.add(v);
 let d=c.distanceTo(z);const m=weitest();let t=d>m?m/d:1;const r=s;
 v.copy(c).sub(z);if(z.x+v.x*t<r)t=(r-z.x)/v.x;if(z.x+v.x*t>W-r)t=(W-r-z.x)/v.x;if(z.z+v.z*t<r)t=(r-z.z)/v.z;if(z.z+v.z*t>H-r)t=(H-r-z.z)/v.z;if(t<1){c.copy(z).addScaledVector(v,t);d*=t}
 // Boden: ein wenig hebt er die Kamera an, vor einer Wand bleibt sie stehen
 let hoch=boden(c.x,c.z);for(const [a,b] of [[18,0],[-18,0],[0,18],[0,-18]])hoch=Math.max(hoch,boden(c.x+a,c.z+b));hoch+=22;
 if(c.y<hoch){if(hoch-c.y<=.3*d||!steht.gut||flugz)c.y=hoch;else{c.copy(steht.p);z.copy(steht.z)}}
 steht.p.copy(c);steht.z.copy(z);steht.gut=true;kam.lookAt(z)}
// ---------- Mausrad und Greifen ----------
var zoomRest=0,anker=null,ankerWo=null,griff=null;
/** Das Mausrad geht auf die Stelle unter der Maus zu, nicht auf die Bildmitte (Punkt 12) */
function rad(e){e.preventDefault();e.stopImmediatePropagation();if(!S.K)return;strg.dispatchEvent({type:'start'});if(!anker||Math.hypot(e.offsetX-ankerWo[0],e.offsetY-ankerWo[1])>8||Math.abs(zoomRest)<1e-3){const t=tippe(e.offsetX,e.offsetY);anker=t?t.punkt:strg.target.clone();ankerWo=[e.offsetX,e.offsetY]}zoomRest=klemm(zoomRest+(e.deltaMode===1?e.deltaY*30:e.deltaY)*.0014,-1.6,1.6);neu()}
function zoome(){if(Math.abs(zoomRest)<1e-3){zoomRest=0;return}const q=zoomRest*.28;zoomRest-=q;const c=kam.position,z=strg.target,d=z.clone().sub(c),l=d.length();d.divideScalar(l);let f=Math.exp(q);const nah=c.distanceTo(anker),m=weitest();if(f<1)f=Math.max(f,Math.min(1,70/nah));else f=1+(f-1)*klemm((m-l)/(.3*m),0,1);
 c.sub(anker).multiplyScalar(f).add(anker);const tiefe=Math.max(60,anker.clone().sub(c).dot(d));z.copy(c).addScaledVector(d,tiefe);neu()}
/** Erst wenn die Maus sich wirklich bewegt, ein Klick laesst die Kamera stehen. Drehen geht um die Stelle in der Bildmitte, Schieben nimmt die Stelle unter der Maus mit. An einer steilen Wand geht es dabei auch hinauf und hinunter */
function greife(taste,mx,my,mit){if(!S.K||!S.F)return;const links=taste===0&&!mit,c=kam.position,d=strg.target.clone().sub(c).normalize(),t=links?tippe(cv.clientWidth/2,cv.clientHeight/2):tippe(mx,my);
 if(!links)strg.screenSpacePanning=t?S.F.steil[t.id]>=55||Math.abs(d.y)<.3:Math.abs(d.y)<.3;if(!t)return;const tiefe=t.punkt.sub(c).dot(d);if(tiefe>40)strg.target.copy(c).addScaledVector(d,tiefe)}
// ---------- Zeichnen und Antippen ----------
const prt=new THREE.WebGLRenderTarget(1,1),pb=new Uint8Array(4);
function groesse(){const pr=pixel();if(pr!==S.pr||R.getPixelRatio()!==pr){S.pr=pr;R.setPixelRatio(pr);if(S.vorn&&WV.a)S.wandGross=true}const w=cv.clientWidth,h=cv.clientHeight;if(cv.width!==Math.floor(w*R.getPixelRatio())||cv.height!==Math.floor(h*R.getPixelRatio())){R.setSize(w,h,false);kam.aspect=w/h;kam.updateProjectionMatrix();neu()}}
// Massstab der Muster: rund ein Punkt des Bildschirms am Drehpunkt. Er springt erst, wenn es deutlich nicht mehr passt, und bleibt beim Drehen gleich
function massstab(){const t=2*Math.tan(kam.fov*Math.PI/360),m=1.5*kam.position.distanceTo(strg.target)*t/cv.clientHeight,v=m/U.uMu.value;U.uPx.value=t/cv.height;if(v>1.8||v<.55)U.uMu.value=2**Math.round(Math.log2(m))}
function zeichne(){if(!cv.clientWidth)return;groesse();zoome();strg.update();halte();const c=kam.position;U.uKamera.value.copy(c);massstab();lod();R.setRenderTarget(null);if(!S.vorn)R.render(szene,kam);ebene();orte()}
function tippe(px,py){const w=cv.clientWidth,h=cv.clientHeight,pr=R.getPixelRatio();himmel.visible=false;kam.setViewOffset(w*pr,h*pr,px*pr,py*pr,1,1);R.setRenderTarget(prt);R.setClearColor(0xffffff,1);
 const lies=m=>{U.uPick.value=m;R.clear();R.render(szene,kam);R.readRenderTargetPixels(prt,0,0,1,1,pb);return pb[0]+pb[1]*256+pb[2]*65536};const id=lies(1),d=lies(2)/128;
 U.uPick.value=0;kam.clearViewOffset();R.setRenderTarget(null);himmel.visible=true;if(id>=S.n)return null;
 const v=new THREE.Vector3(px/w*2-1,-(py/h)*2+1,.5).unproject(kam).sub(kam.position).normalize();return{id,punkt:kam.position.clone().addScaledVector(v,d)}}
/** Beim Malen setzt ein kurzer Klick den naechsten Punkt. Drehen, schieben und naeher gehen wie immer (Punkt 5) */
function stift(an){S.stift=an;cv.style.cursor=wc.style.cursor=an?'crosshair':''}
// Am Berg trifft ein Klick in der Naehe eines Lagers, Sattels oder Gipfels genau diesen Platz
const ortBei=(x,y,nah)=>{let b=nah,f=-1;for(const a of ortEl)if(a.o.feld>=0&&a.o.art!=='zone'){const p=feldOrt(a.o.feld);if(p&&!p[2]){const d=Math.hypot(p[0]-x,p[1]-y);if(d<b){b=d;f=a.o.feld}}}if(E.lager){const p=feldOrt(E.lager.feld);if(p&&!p[2]&&Math.hypot(p[0]-x,p[1]-y)<b)f=E.lager.feld}return f};
const markeBei=e=>{const t=treffer.find(t=>Math.hypot(t[0]-e.offsetX,t[1]-e.offsetY)<15);if(!t)return false;ruf('marke',t[2]);return true};
strg.addEventListener('start',()=>{if(S.folgt){S.folgt=false;ruf('bewegt')}flugz=null});
let mausAlt=0,unten=null;
const los=()=>{if(S.hover<0)return;U.uHover.value=S.hover=-1;U.uMaus.value.set(1e9,0,0);neu()};
function schwebe(t){if(!t){los();return}U.uMaus.value.copy(t.punkt);U.uMausR.value=umkreis(t.id);U.uHover.value=S.hover=t.id;neu()}
cv.addEventListener('pointermove',e=>{if(unten||S.still||!S.K||performance.now()-mausAlt<45)return;mausAlt=performance.now();schwebe(tippe(e.offsetX,e.offsetY))});
cv.addEventListener('pointerleave',los);
cv.addEventListener('pointerdown',e=>{if(!S.K)return;if(sofort())return;unten=[e.offsetX,e.offsetY,e.button]});
cv.addEventListener('pointerup',e=>{const u=unten;unten=null;if(!u||u[2]!==0||!S.K||Math.hypot(e.offsetX-u[0],e.offsetY-u[1])>6||markeBei(e))return;const t=tippe(e.offsetX,e.offsetY);if(t){if(!S.still)schwebe(t);if(S.stift&&S.zustand===4){const z=S.zoneVon&&S.zoneVon.get(t.id),o=ortBei(e.offsetX,e.offsetY,z!==undefined?10:24);if(o>=0)ruf('tipp',o);else if(z!==undefined)ruf('zone',z,t.id);else ruf('tipp',t.id)}else ruf('tipp',t.id)}neu()});
cv.addEventListener('pointercancel',()=>{unten=null});
cv.addEventListener('dblclick',e=>{if(S.stift||!S.K)return;const t=tippe(e.offsetX,e.offsetY);if(t){strg.dispatchEvent({type:'start'});flug(t.punkt,kam.position.clone().sub(strg.target).multiplyScalar(.45).add(t.punkt))}});
let flugz=null;function flug(ziel,ort,ms=700){flugz={z0:strg.target.clone(),z1:ziel.clone(),p0:kam.position.clone(),p1:ort.clone(),t0:performance.now(),ms};neu()}
let laeuft=0;
function rahmen(){if(!laeuft)return;if(flugz){const f=flugz,t=Math.min(1,(performance.now()-f.t0)/f.ms),k=t*t*(3-2*t);strg.target.lerpVectors(f.z0,f.z1,k);kam.position.lerpVectors(f.p0,f.p1,k);if(t>=1)flugz=null;dirty=true}
 if(cv.clientWidth&&(cv.clientWidth!==S.cw||cv.clientHeight!==S.ch||pixel()!==S.pr)){S.cw=cv.clientWidth;S.ch=cv.clientHeight;dirty=true;if(S.vorn)S.wandGross=true}
 if(S.wandGross){S.wandGross=false;wandGroesse()}if(dirty||S.wandNeu&&S.vorn){dirty=false;zeichne();if(S.vorn&&S.wandNeu){S.wandNeu=false;wandZeichne();ebene()}}else strg.update();laeuft=requestAnimationFrame(rahmen)}
/** Schaltet das Zeichnen an und aus, zum Beispiel wenn eine andere Seite zu sehen ist */
function an(ja){if(ja&&!laeuft){laeuft=1;neu();rahmen()}else if(!ja&&laeuft){cancelAnimationFrame(laeuft);laeuft=0}}
// ---------- Wand von vorn (abgewickelt, dieselben Felder) ----------
async function wandAuf(i,ganz){const a=S.K.waende[i];if(!a)return;let w=await wandHol(a.wand);if(!w)return;const b=a.bild!=null&&S.ansichten?await ansichtHol(a.bild):null;if(b){if(!b.mitte)b.mitte=mitten(b);w=b}WV.w=w;WV.a=a;WV.ganz=ganz;WV.weit=true;S.vorn=true;opt.wand.style.display='block';wandGroesse();S.wandAlt=true}
function wandGroesse(){const a=WV.a,w=WV.w,c=wc;if(!w)return;c.width=c.clientWidth*S.pr;c.height=c.clientHeight*S.pr;let u0=Math.max(0,(a.s[0]-w.s0)/w.ds),u1=Math.min(w.nu,(a.s[1]-w.s0)/w.ds),v0=0,v1=w.nv,oben=0;
 // ganz: die ganze Wand, so weit wirklich Fels ist, unter den Knoepfen
 if(WV.ganz){if(!w.voll){const b=[w.nu,0,w.nv,0];for(let i=0;i<w.nu*w.nv;i++)if(w.g[i]){const u=i%w.nu,v=i/w.nu|0;b[0]=Math.min(b[0],u);b[1]=Math.max(b[1],u+1);b[2]=Math.min(b[2],v);b[3]=Math.max(b[3],v+1)}w.voll=b}[u0,u1,v0,v1]=w.voll;oben=(S.obenFrei||0)*S.pr}
 WV.z=Math.min(c.width/((u1-u0)*1.04),(c.height-oben)/((v1-v0)*1.15));WV.x=-u0*WV.z+(c.width-(u1-u0)*WV.z)/2;WV.y=oben+(c.height-oben-(v1-v0)*WV.z)/2-(w.nv-v1)*WV.z;S.wandNeu=true;neu()}
// Der Fels fuellt das Bild, so weit er reicht: ueber dem Gipfel und neben der Wand bleibt nichts Leeres stehen
function wandHalt(){const w=WV.w,v=w&&w.voll;if(!v)return;const W=wc.width,H=wc.height,oben=((S.obenFrei||0)+34)*S.pr,x0=v[0]*WV.z,x1=v[1]*WV.z,y0=(w.nv-v[3])*WV.z,y1=(w.nv-v[2])*WV.z,eng=(p,a,b,von,bis)=>b-a<=bis-von?(von+bis-a-b)/2:klemm(p,bis-b,von-a);WV.x=eng(WV.x,x0,x1,0,W);WV.y=eng(WV.y,y0,y1,oben,H)}
function wandZu(){S.vorn=false;opt.wand.style.display='none';neu()}
/** Welche Wand der Karte (Nummer in waende) die meisten dieser Felder zeigt, -1 wenn sie in keiner liegen. kurz ist die Kennung des Wandnetzes */
async function wandFuer(l,kurz){const w=await wandHol(kurz);if(!w)return-1;let s=0,n=0;for(const f of l){const e=w.mitte.get(f);if(e){s+=w.s0+e[0]/e[2]*w.ds;n++}}if(!n)return-1;s/=n;let best=-1,d=1e9;(S.K.waende||[]).forEach((a,i)=>{if(a.wand!==kurz)return;const q=Math.max(a.s[0]-s,0,s-a.s[1]);if(q<d){d=q;best=i}});return best}
function wandBild(grau){const w=WV.w,{nu,nv}=w,m=3,W=nu*m,H=nv*m,wo=grau?'grau':'bild',c=WV[wo]||(WV[wo]=document.createElement('canvas'));c.width=W;c.height=H;const x=c.getContext('2d'),im=x.createImageData(W,H),d=im.data,F=S.F,n=S.n,zust=S.zustDat,gz=S.zustand;
 const idv=(u,v)=>{u=Math.min(Math.max(u,0),nu-1);v=Math.min(Math.max(v,0),nv-1);const i=v*nu+u;return w.g[i]?w.feld[i]:-1};
 for(let py=0;py<H;py++){const fv=(H-1-py+.5)/m-.5,v0=Math.floor(fv),ty=fv-v0;for(let px=0;px<W;px++){const fu=(px+.5)/m-.5,u0=Math.floor(fu),tx=fu-u0,a=idv(u0,v0),b=idv(u0+1,v0),cc=idv(u0,v0+1),dd=idv(u0+1,v0+1);
   const wa=(1-tx)*(1-ty),wb=tx*(1-ty),wc=(1-tx)*ty,wd=tx*ty,sa=wa+(b===a?wb:0)+(cc===a?wc:0)+(dd===a?wd:0),sb=wb+(a===b?wa:0)+(cc===b?wc:0)+(dd===b?wd:0),sc=wc+(a===cc?wa:0)+(b===cc?wb:0)+(dd===cc?wd:0),sd=wd+(a===dd?wa:0)+(b===dd?wb:0)+(cc===dd?wc:0);
   let id=a,be=sa;if(sb>be){be=sb;id=b}if(sc>be){be=sc;id=cc}if(sd>be){be=sd;id=dd}let zw=0;if(a!==id)zw=Math.max(zw,sa);if(b!==id)zw=Math.max(zw,sb);if(cc!==id)zw=Math.max(zw,sc);if(dd!==id)zw=Math.max(zw,sd);
   const o=4*(py*W+px);if(id<0){d[o]=20;d[o+1]=26;d[o+2]=34;d[o+3]=255;continue}
   const st=w.steil[Math.min(Math.max(Math.round(fv),0),nv-1)*nu+Math.min(Math.max(Math.round(fu),0),nu-1)],hell=.72+.28*Math.min(1,Math.max(0,(st-45)/45));let f=feldfarbe(id);const zz=zust[4*id];let deck=grau?(zz===2?.8:.1):gz===2?(zz===2?.95:.25):.9;
   let [r,g,bb]=f;r=(r*deck+.62*(1-deck))*hell;g=(g*deck+.6*(1-deck))*hell;bb=(bb*deck+.56*(1-deck))*hell;
   const rd=be-zw<.38?(grau?.8:.5):1;d[o]=Math.min(255,r*255*rd);d[o+1]=Math.min(255,g*255*rd);d[o+2]=Math.min(255,bb*255*rd);d[o+3]=255}}
 x.putImageData(im,0,0)}
function wandZeichne(){const w=WV.w;if(!w)return;const nurNah=S.zustand===3;if(S.wandAlt){wandBild();if(nurNah)wandBild(true);S.wandAlt=false}const c=wc,x=c.getContext('2d'),z=WV.z,m=3,F=S.F;x.fillStyle='#141a22';x.fillRect(0,0,c.width,c.height);x.imageSmoothingEnabled=z<m;x.drawImage(nurNah?WV.grau:WV.bild,WV.x,WV.y,w.nu*z,w.nv*z);
 // Beim Malen stehen Farben und Zahlen nur um das Ende der Linie und unter der Maus
 const kreise=nurNah?[E.ende,S.hover].filter(f=>f>=0&&w.mitte.has(f)).map(f=>{const e=w.mitte.get(f);return[WV.x+(e[0]/e[2]+.5)*z,WV.y+(w.nv-.5-e[1]/e[2])*z,umkreis(f)/w.ds*z]}):null;
 if(kreise&&kreise.length){x.save();x.beginPath();for(const [a,b,k] of kreise){x.moveTo(a+k,b);x.arc(a,b,k,0,7)}x.clip();x.drawImage(WV.bild,WV.x,WV.y,w.nu*z,w.nv*z);x.restore()}
 x.textAlign='center';x.textBaseline='middle';for(const [f,e] of w.mitte){const bw=(e[4]-e[3]+1)*z,bh=(e[6]-e[5]+1)*z;if(Math.min(bw,bh)<30*S.pr)continue;const st=S.feldDat[4*f+3]>>4&3;if(!st)continue;const p=[WV.x+(e[0]/e[2]+.5)*z,WV.y+(w.nv-.5-e[1]/e[2])*z];if(p[0]<0||p[1]<0||p[0]>c.width||p[1]>c.height||kreise&&!kreise.some(k=>Math.hypot(k[0]-p[0],k[1]-p[1])<k[2]*.95))continue;const g=Math.min(20*S.pr,Math.min(bw,bh)*.36);
  const W=S.W,klettert=F.art[f]===2,dunkel=st===3&&S.feldDat[4*f]>7&&S.farbe===0,t=S.farbe===0?(!klettert?'':!W?''+wert(f):W[4*f+3]>>4?opt.spanne(W[4*f+3]&15,(W[4*f+3]&15)+(W[4*f+3]>>4)):''+(W[4*f+3]&15)):W?'':''+[0,gefahr(f),F.gefahr_law[f],F.gefahr_stein[f],F.gefahr_serac[f],F.wechte[f],F.lager[f]][S.farbe];
  x.fillStyle=dunkel?'#fffd':'#000c';schrift(x,g*(t.length>2?.8:1),700);if(t)x.fillText(t,p[0],p[1]-g*.28);schrift(x,g*.6,500);x.fillText(F.steil[f]+'°',p[0],p[1]+(t?g*.55:0))}}
{const c=wc;let zi=null,weit=null;const zeiger=new Map();
 const feldBei=(ox,oy)=>{const w=WV.w,dp=S.pr,u=Math.floor((ox*dp-WV.x)/WV.z),v=w.nv-1-Math.floor((oy*dp-WV.y)/WV.z);if(u<0||v<0||u>=w.nu||v>=w.nv)return-1;const i=v*w.nu+u;return w.g[i]?w.feld[i]:-1};
 c.addEventListener('contextmenu',e=>e.preventDefault());
 c.addEventListener('pointerdown',e=>{if(!WV.w)return;c.setPointerCapture(e.pointerId);zeiger.set(e.pointerId,[e.offsetX,e.offsetY]);zi=[e.offsetX,e.offsetY,WV.x,WV.y,0];weit=null});
 c.addEventListener('pointermove',e=>{if(!zeiger.has(e.pointerId)){if(S.stift&&WV.w){const f=feldBei(e.offsetX,e.offsetY);if(f!==S.hover){S.hover=f;S.wandNeu=true}}return}zeiger.set(e.pointerId,[e.offsetX,e.offsetY]);const dp=S.pr;if(zeiger.size===2){const [a,b]=[...zeiger.values()],d=Math.hypot(a[0]-b[0],a[1]-b[1]);if(weit){const f=d/weit,mx=(a[0]+b[0])/2*dp,my=(a[1]+b[1])/2*dp;WV.x=mx-(mx-WV.x)*f;WV.y=my-(my-WV.y)*f;WV.z*=f}weit=d;zi[4]=9}else if(zi){WV.x=zi[2]+(e.offsetX-zi[0])*dp;WV.y=zi[3]+(e.offsetY-zi[1])*dp;zi[4]=Math.max(zi[4],Math.hypot(e.offsetX-zi[0],e.offsetY-zi[1]))}S.wandNeu=true});
 c.addEventListener('pointercancel',e=>{zeiger.delete(e.pointerId);zi=weit=null});c.addEventListener('pointerleave',()=>{S.hover=-1;S.wandNeu=true});
 c.addEventListener('pointerup',e=>{zeiger.delete(e.pointerId);if(zi&&zi[4]<6&&!markeBei(e)){const f=feldBei(e.offsetX,e.offsetY);if(f>=0)ruf('tipp',f)}zi=null;weit=null;S.wandNeu=true});
 c.addEventListener('wheel',e=>{e.preventDefault();const f=Math.exp(-e.deltaY*.0015),dp=S.pr,mx=e.offsetX*dp,my=e.offsetY*dp;WV.x=mx-(mx-WV.x)*f;WV.y=my-(my-WV.y)*f;WV.z*=f;S.wandNeu=true},{passive:false})}
// ---------- Was von aussen geht ----------
/** So weit um ein Feld herum sind beim Malen Farben zu sehen: ein paar Felder in jede Richtung */
function umkreis(f){return f>=0&&S.F?klemm(4.5*Math.sqrt(S.F.flaeche[f]),110,1600):0}
/** Wo die Linie gerade aufhoert, -1 wenn nirgends */
function ende(f){E.ende=f;if(f>=0&&S.F)U.uEnde.value.set(...fp(f),umkreis(f));else U.uEnde.value.set(0,0,0,0);S.wandNeu=true;neu()}
function zustand(z){if(z===S.zustand)return;S.zustand=z;U.uZustand.value=z;S.wandAlt=S.wandNeu=true;neu()}
function farbe(f){S.farbe=f;U.uFarbe.value=f;S.wandAlt=S.wandNeu=true;neu()}
function blind(ja){S.blind=ja;U.uPal.value=pal().map(c=>new THREE.Vector3(...c));S.wandAlt=S.wandNeu=true;neu()}
/** Zeichnet, bis alles geladen ist. Fuer Fotos und Pruefungen */
async function fertig(hoechstens=400){for(let k=0;k<hoechstens;k++){zeichne();await new Promise(r=>setTimeout(r,FOTO?60:20));if(!S.lade&&[...kacheln.values()].every(k=>k.z!=='lädt'))break}zeichne();if(S.vorn){wandZeichne();ebene()}return{ms:Math.round(performance.now()-S.t0),mb:+(S.bytes/1e6).toFixed(1),kacheln:kacheln.size}}
sonne(45,200);
return{S,U,R,get E(){return E},kam,strg,kacheln:()=>kacheln,treffer:()=>treffer,hol,ladeMassiv,wert,gefahr,pal,feldTex,zustTex,werte,schnee,felder,sonne,hell,sicht,schilder,zeig,ich,sofort,blickAuf,folge,ende,ort:feldOrt,flug,tippe,umkreis,halte,boden,weitest,zonen,stift,an,neu,wandAuf,wandZu,wandFuer,zustand,farbe,blind,fertig,zeichne,hoehe,
 blick(x,y,z,tx,ty,tz){flugz=null;steht.gut=false;kam.position.set(x,y,z);strg.target.set(tx,ty,tz);strg.update();neu()}}}
