// Mountain Master, die eigenstaendige Seite zum Ansehen und Pruefen der Massive. Die Ansicht selbst steht in berg.js, hier stehen nur die Knoepfe, die Feldkarte, die Routenliste
// und ein einfaches Malen zum Ausprobieren. Hier sieht man die Wahrheit der Karte, im Spiel nur, was der Kletterer weiss.
import * as THREE from 'three';
import {baueBerg,FARBEN} from './berg.js';
import {T} from './texte.js';
const $=i=>document.getElementById(i),Q=new URLSearchParams(location.search),FOTO=Q.has('foto');
const A=baueBerg({leinwand:$('gl'),ebene:$('ebene'),wand:$('wand'),wandbild:$('wc'),schild:$('schild'),basis:'massive/',foto:FOTO,schilder:true,
 lade(n){$('lade').style.display=n?'block':'none';$('lade').textContent=T.laedt+' '+n},
 geladen(K){S.paint=[];$('karte').style.display='none';$('quellen').textContent=(K.hinweise||[]).join(' · ');liste();legende();wandwahl()},
 tipp(i){if(S.zustand===1)malen(i);else{karte(i);if(S.vorn){$('karte').style.display='block';$('karte').style.zIndex=9}}}});
const {S,kam,strg,wert,gefahr}=A;Object.assign(S,{paint:[],plan:0});
function fehler(e){console.error(e);const f=$('fehler');f.style.display='block';f.textContent=T.fehler+' '+(e&&e.message||e)}
// Sonne ueber dem Massiv am 1. Juli, rund um die Uhr. Im Spiel kommt sie vom Kern
function schatten(){const t=+$('zeit').value,b=(S.breite??46.5)*Math.PI/180,d=23.1*Math.PI/180,h=(t-12)*15*Math.PI/180,s=Math.sin(b)*Math.sin(d)+Math.cos(b)*Math.cos(d)*Math.cos(h),az=Math.atan2(-Math.cos(d)*Math.sin(h),Math.sin(d)*Math.cos(b)-Math.cos(d)*Math.cos(h)*Math.sin(b));A.sonne(Math.asin(s)*180/Math.PI,az*180/Math.PI)}
// Was ueber dem Bild liegt: die gewaehlte Route und die gemalte Linie
function linien(){const l=[];if(S.route&&S.zustand===2)l.push({art:'route',route:S.route});if(S.paint.length>1)l.push({art:'weg',felder:S.paint});A.zeig({linien:l})}
function zustTex(){A.zustTex();linien()}
const HW=[0,4,6,8,4];
// ---------- Feldkarte ----------
const GR=['',T.g1,T.g2,T.g3,T.g4,T.g5],HK=['',T.h1,T.h2,T.h3,T.h4],LG=[T.l0,T.l1,T.l2,T.l3],RI=['N','NO','O','SO','S','SW','W','NW'];
function karte(i){const F=S.F,V=S.fj.verzeichnis,gs=h=>h>=2?` <span class="gs">${h===3?T.geschaetzt:T.berechnet}</span>`:'',k=$('karte'),a=F.art[i],z=(a,b)=>`<tr><td>${a}</td><td>${b}</td></tr>`;
 let h=`<b>${T.feld} ${i}</b> · ${V.art[a]}<table>`+z(T.baustein,V.baustein[F.baustein[i]])+z(T.boden,V.boden[F.boden[i]])+z(T.gestein,V.gestein[F.gestein[i]]+', '+V.fest[F.fest[i]])+z(T.hoehe,Math.round(F.zmin[i])+' bis '+Math.round(F.zmax[i])+' m')+z(T.steil,`${F.steil[i]}° (${F.steil_leicht[i]}° bis ${F.steil_schwer[i]}°)`)+z(T.richtung,F.richtung[i]===255?T.flach:RI[Math.round(F.richtung[i]*2/45)%8])+z(T.flaeche,Math.round(F.flaeche[i])+' m²');
 if(a===2){const w=Math.max(F.fels[i],F.eis[i]);let t=''+w;      // nur, was man zum Entscheiden braucht (P128): frei, mit Haken, wie gut die Haken halten
  if(F.fels[i]>=F.eis[i]){t=T.frei+' '+w;if(w>=9)t+=', '+T.unkletterbar;if(F.haken[i])t+=', '+T.mitHaken+' '+HW[F.haken[i]]+', '+HK[F.haken[i]]}
  h+=z(T.schwer,t+gs(Math.max(F.h_fels[i],F.haken[i]?F.h_haken[i]:0)))}
 h+=z(T.lager,LG[F.lager[i]]+gs(F.h_lager[i]))+z(T.stein,F.gefahr_stein[i]?T.stufe+' '+F.gefahr_stein[i]+', '+F.stein[i].toFixed(3)+' '+T.jeh:T.keine)+z(T.lawine,F.gefahr_law[i]?T.stufe+' '+F.gefahr_law[i]:T.keine)+z(T.eisschlag,F.gefahr_serac[i]?T.stufe+' '+F.gefahr_serac[i]:T.keine);
 if(F.grat[i])h+=z(T.grat,T.ja);if(F.routen[i])h+=z(T.routen,F.routen[i]);k.innerHTML=h+'</table>';k.style.display=S.zustand===2?'none':'block'}
// ---------- Route malen ----------
function nachbar(a,b){const N=S.nb;for(let k=N.start[a];k<N.start[a+1];k++)if(N.ziel[k]===b)return k;return-1}
function malen(i){const P=S.paint;if(S.plan===1){S.planStart=i;S.plan=2;summe();return}if(S.plan===2){S.plan=0;S.paint=weg(S.planStart,i);zustTex();summe();return}
 if(!P.length||nachbar(P[P.length-1],i)>=0){if(P[P.length-1]!==i)P.push(i)}else{S.hinweis=T.keinNachbar;summe();return}S.hinweis='';zustTex();summe()}
function summe(){const P=S.paint,F=S.F,e=$('summe');e.style.display=S.zustand===1?'block':'none';let l=0,hm=0,mx=0,gf=0;for(let k=0;k<P.length;k++){mx=Math.max(mx,wert(P[k]));gf=Math.max(gf,gefahr(P[k]));if(k){const q=nachbar(P[k-1],P[k]);l+=S.nb.lang[q];hm+=Math.max(0,S.nb.dz[q])}}
 e.innerHTML=`<b>${T.meine}</b><div class="klein">${S.plan===1?T.planStart:S.plan===2?T.planZiel:(S.hinweis||T.malHilfe)}</div><table style="width:100%;font-size:13px"><tr><td>${T.felder}</td><td>${P.length}</td></tr><tr><td>${T.laenge}</td><td>${l} m</td></tr><tr><td>${T.hm}</td><td>${hm} m</td></tr><tr><td>${T.schwerste}</td><td>${P.length?mx:''}</td></tr><tr><td>${T.schlimmste}</td><td>${[T.keine,T.s1,T.s2,T.s3][gf]}</td></tr></table><div class="reihe"><button id="b_z">${T.zurueck}</button><button id="b_l">${T.loeschen}</button></div><div class="reihe"><button id="b_p">${T.planen}</button></div>`;
 $('b_z').onclick=()=>{S.paint.pop();zustTex();summe()};$('b_l').onclick=()=>{S.paint=[];S.plan=0;zustTex();summe()};$('b_p').onclick=()=>{S.plan=1;summe()}}
function weg(a,b){const N=S.nb,n=S.n,dist=new Float32Array(n).fill(1e30),vor=new Int32Array(n).fill(-1),H=[[0,a]];dist[a]=0;
 const rein=(e)=>{H.push(e);let i=H.length-1;while(i>0){const p=(i-1)>>1;if(H[p][0]<=H[i][0])break;[H[p],H[i]]=[H[i],H[p]];i=p}},raus=()=>{const t=H[0],l=H.pop();if(H.length){H[0]=l;let i=0;for(;;){let m=i,c=2*i+1;if(c<H.length&&H[c][0]<H[m][0])m=c;if(c+1<H.length&&H[c+1][0]<H[m][0])m=c+1;if(m===i)break;[H[m],H[i]]=[H[i],H[m]];i=m}}return t};
 while(H.length){const [d,u]=raus();if(u===b)break;if(d>dist[u])continue;for(let k=N.start[u];k<N.start[u+1];k++){const v=N.ziel[k],w=wert(v),g=gefahr(v),c=N.lang[k]*(1+w*w*w/40+g*g*.8)+Math.max(0,N.dz[k])*.5;if(d+c<dist[v]){dist[v]=d+c;vor[v]=u;rein([d+c,v])}}}
 const p=[b];while(vor[p[p.length-1]]>=0)p.push(vor[p[p.length-1]]);return p.reverse()}
// ---------- Routenliste ----------
function liste(){const e=$('liste'),r=S.routen.slice().sort((a,b)=>(a.wichtig||'C').localeCompare(b.wichtig||'C')||a.name.localeCompare(b.name));e.innerHTML=`<b>${T.routenIn} ${S.K.name}</b> <span class="klein">(${r.length})</span>`+(r.length?'':`<div class="klein">${T.keineRouten}</div>`);
 for(const x of r){const d=document.createElement('div');d.className='route'+(S.route===x?' an':'');d.innerHTML=`<b>${x.name} <span class="stufe s${x.stufe}">${x.stufe}</span></b><span class="klein">${x.jahr||''} · ${x.grad_original||''}<br>${x.erstbegeher||''} · ${x.laenge_m} m, ${x.hoehenmeter} Hm${(x.abschnitte||[]).some(a=>a.abseilen)?', Abseilen '+x.abschnitte.filter(a=>a.abseilen).map(a=>a.hoehe_m+' m').join(' und '):''}</span><br>`+(x.quellen||[]).slice(0,3).map((q,i)=>`<a href="${q}" target="_blank" rel="noopener">${T.quelle} ${i+1}</a>`).join('');
  d.onclick=ev=>{if(ev.target.tagName==='A')return;S.route=S.route===x?null:x;zustTex();liste();if(S.route){const p=x.linie[x.linie.length>>1];const z=new THREE.Vector3(p[0],p[2],p[1]);A.flug(z,kam.position.clone().sub(strg.target).normalize().multiplyScalar(2600).add(z))}};e.appendChild(d)}
 e.insertAdjacentHTML('beforeend',`<div class="klein" style="margin-top:6px">${T.stufen}</div>`)}
function legende(){const e=$('legende'),p=A.pal();if(S.farbe===0)e.innerHTML=[1,2,3,4,5,6,7,8,9].map(i=>`<i style="background:rgb(${p[i].map(c=>c*255|0)})">${i}</i>`).join('')+` <i style="background:rgb(219,199,143);width:auto;padding:0 3px">${T.weg}</i><i style="background:rgb(178,194,204);width:auto;padding:0 3px">${T.gehen}</i><div style="width:100%">${T.muster}</div>`;
 else e.innerHTML=FARBEN.GEF.map((c,i)=>`<i style="background:rgb(${c.map(v=>v*255|0)})">${S.farbe===6?3-i:i}</i>`).join('')+' '+(S.farbe===6?T.legLager:T.legGefahr)}
function wandwahl(){const s=$('wwahl');s.innerHTML='';(S.K.waende||[]).forEach((w,i)=>{const o=document.createElement('option');o.value=i;o.textContent=w.name;s.appendChild(o)});$('vorn').style.display=(S.K.waende||[]).length?'':'none'}
async function wandAuf(i){$('wwahl').value=i;$('winfo').textContent=T.wandHilfe;document.body.classList.add('vorn');await A.wandAuf(i)}
// ---------- Bedienung ----------
function zustand(z){A.zustand(z);[0,1,2].forEach(i=>$('z'+i).classList.toggle('an',i===z));$('liste').style.display=z===2?'block':'none';if(z!==0)$('karte').style.display='none';summe();zustTex()}
[0,1,2].forEach(i=>$('z'+i).onclick=()=>zustand(i));
$('farbe').onchange=e=>{A.farbe(+e.target.value);legende()};
$('haken').onchange=e=>{S.haken=+e.target.value;A.feldTex();summe()};
$('blind').onchange=e=>{A.blind(e.target.checked);legende()};
$('zeit').oninput=schatten;$('schnee').oninput=e=>A.schnee(+e.target.value);
$('mehr').onclick=()=>document.querySelector('.klapp').classList.toggle('auf');$('vorn').onclick=()=>wandAuf(+$('wwahl').value||0);$('wwahl').onchange=e=>wandAuf(+e.target.value);$('wzu').onclick=()=>{A.wandZu();document.body.classList.remove('vorn');$('karte').style.zIndex=5};
$('hin').onclick=()=>{const i=S.hover>=0?S.hover:(S.paint[S.paint.length-1]??-1);if(i<0){S.hinweis=T.erstFeld;return}const F=S.F,az=F.richtung[i]===255?180:F.richtung[i]*2,r=az*Math.PI/180,z=new THREE.Vector3(F.x[i],F.z[i],F.y[i]);A.flug(z,new THREE.Vector3(F.x[i]+Math.sin(r)*1500,F.z[i]+60,F.y[i]-Math.cos(r)*1500))};
// ---------- Start ----------
(async()=>{try{if(!('DecompressionStream' in self))throw new Error(T.alt);const I=(await A.hol('massive/index.json','json')).filter(e=>e.art!=='Abenteuer');S.index=I;const s=$('massiv');for(const e of I){const o=document.createElement('option');o.value=e.nr;o.textContent=`${e.name} (${e.felder.toLocaleString('de')} ${T.felder}, ${e.routen} ${T.routen})`;s.appendChild(o)}
 const lade=e=>A.ladeMassiv(e).then(()=>{zustand(S.zustand);schatten()});s.onchange=()=>lade(I.find(e=>e.nr==s.value)).catch(fehler);const nr=Q.get('massiv');if(nr)s.value=nr;await lade(I.find(e=>e.nr==s.value)||I[0]);S.bereit=true;if(!FOTO)A.an(true)}catch(e){fehler(e)}})();
// Fuer Bildschirmfotos und Pruefung
window.MM={S,U:A.U,kam,strg,A,zustand,wandAuf,zustTex,feldTex:A.feldTex,tippe:A.tippe,bild:()=>A.fertig(),
 blick:A.blick,setz(id,v){const e=$(id);if(e.type==='checkbox')e.checked=!!v;else e.value=v;e.dispatchEvent(new Event(e.tagName==='SELECT'||e.type==='checkbox'?'change':'input'))},route(n){S.route=S.routen.find(r=>r.name.includes(n))||null;zustTex()},mal(f){S.paint=f;zustTex();summe()},weg};
