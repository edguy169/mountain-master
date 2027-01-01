/* Verbindet die 3D-Ansicht (ansicht/berg.js, dasselbe Programm wie auf der eigenständigen Seite) mit der Brücke und den Seiten.
   Es gibt sie nur einmal, sie wandert von Seite zu Seite, damit eine Gegend nur einmal geladen wird. Hier steht kein Text und keine Regel. */
import { baueBerg, FARBEN } from '../../ansicht/berg.js';

const B = window.Bau, h = B.h, t = B.t, KANAL = 'berg3d';
const gl = h('canvas', '.gl'), ebene = h('canvas', '.ebene'), wandbild = h('canvas'), wand = h('div', '.wand', null, wandbild), schild = h('div', '.schilder', { 'data-frei': '' });
const oben = h('div', '.steuer'), karte = h('div', '.feldkarte'), laden = h('div', '.kartelaedt'), unten = h('div', '.legende'), uhr = h('div', '.zeituhr', { role: 'timer' });
const kasten = h('div', '.berg3d', null, [h('div', '.bild', null, [gl, wand, ebene, schild, oben, karte, uhr, laden]), unten]);
uhr.hidden = true;
/** Bei einer Tour auf Zeit läuft die Uhr sichtbar mit (Codingplan S7.4). Gerechnet hat sie der Kern. */
function zeituhr(u) {
  uhr.hidden = !u || !u.zeit; if (uhr.hidden) return; uhr.textContent = '';
  uhr.append(h('strong', u.steht ? '.steht' : '', null, u.zeit), h('span', '', null, t('seite.alle_3d_beste') + ' ' + u.best)); if (u.stand) uhr.append(h('span', u.art ? '.art-' + u.art : '', null, u.stand));
}
karte.hidden = laden.hidden = true;
wand.style.display = 'none';

let seite = null, rechts = null, ordner = '', stand = '', wissen = null, schnee = null, bild = null, geladen = false, blickNr = null, vorn = false, farbe = 0, t0 = 0, nummer = 0, erste = true, alle = false, ende = -1, malte = false;
let teil = 0, umriss = null, ziel0 = '', route0 = '', spaet = 0, kaputt = '';

// Nur für Proben ohne Grafikkarte: ?bildpunkte=0.3 zeichnet gröber und dafür schneller
const PROBE = parseFloat(new URLSearchParams(location.search).get('bildpunkte')) || 0;
function pixel() { const r = gl.getBoundingClientRect(); return PROBE || (gl.clientWidth ? r.width / gl.clientWidth : 1) * window.devicePixelRatio; }
let A;
try { A = baueBerg({
  leinwand: gl, ebene, wand, wandbild, schild, basis: '../../massive/', pixel, schrift: 'Barlow', ohnePng: true, ohneNachbarn: true,
  spanne: (von, bis) => t('seite.alle_3d_spanne', { von, bis }),
  tipp: f => Bruecke.senden(KANAL, 'feld', { seite, feld: f }),
  zone: (nr, f) => Bruecke.senden(KANAL, 'zone', { seite, nr, feld: f }),
  marke: nr => Bruecke.senden(KANAL, 'marke', { seite, nr }),
  bewegt: steuere, grob: PROBE > 0, anteil: a => { teil = a; melde(); }, routen: r => { umriss = r; melde(); }
}); } catch (e) {
  // Ohne WebGL geht die Ansicht gar nicht. Die Seiten gehen trotzdem, dort steht, woran es liegt
  window.Berg3D = { foto: () => Promise.resolve(null), stelle: () => h('div', '.kartelaedt', null, [h('strong', '', null, t('seite.alle_3d_kaputt')), h('p', '', null, t('seite.alle_3d_grund_grafik'))]), verlassen() { }, ansicht: null };
  if (document.querySelector('.berg3d-wartet')) Bruecke.senden(document.body.getAttribute('data-steht'), 'start_fragen');
window.dispatchEvent(new Event('berg3d-da'));
  throw e;
}

async function auspacken(text) {
  if (!text) return null;
  const roh = Uint8Array.from(atob(text), c => c.charCodeAt(0));
  return new Uint8Array(await new Response(new Blob([roh]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}

/** Was gerade noch fehlt, für den, der schon lange wartet. */
function fehltNoch() {
  if (geladen) return 'seite.alle_3d_grund_kern';
  const u = [...A.S.holt.keys()].join(' ');
  return !u ? 'seite.alle_3d_grund_rechnet' : /waende|ansicht/.test(u) ? 'seite.alle_3d_grund_waende' : /massiv\.json|felder|routen|orte/.test(u) ? 'seite.alle_3d_grund_karte' : 'seite.alle_3d_grund_hoehen';
}
/** Die Route von der Seite, solange der Berg noch lädt. Sie steht in einer der ersten Dateien. */
function skizze() {
  const r = umriss && !geladen && (umriss.find(x => x.id === route0) || umriss.find(x => x.ziel === ziel0 && x.linie && x.linie.length > 1)); if (!r || !r.linie || r.linie.length < 2) return null;
  const l = r.linie, a = l[0], z = l[l.length - 1], dx = z[0] - a[0], dy = z[1] - a[1], n = Math.hypot(dx, dy) || 1, q = l.map(p => [((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / n, p[2]]), xs = q.map(p => p[0]), ys = q.map(p => p[1]);
  const x0 = Math.min(...xs), x1 = Math.max(...xs), y0 = Math.min(...ys), y1 = Math.max(...ys), m = Math.min(300 / Math.max(1, x1 - x0), 170 / Math.max(1, y1 - y0)), e = B.svg('svg', { viewBox: '0 0 320 190', class: 'skizze', 'aria-hidden': 'true' });
  e.append(B.svg('path', { d: B.pfad(q.map(p => [Math.round(160 + (p[0] - (x0 + x1) / 2) * m), Math.round(180 - (p[1] - y0) * m)])) })); return e;
}
function melde() {
  const da = geladen && wissen && bild;
  laden.hidden = !!da;
  laden.classList.toggle('klein', geladen);
  if (da) { clearTimeout(spaet); return; }
  laden.textContent = '';
  if (kaputt) { laden.append(h('strong', '', null, t('seite.alle_3d_kaputt')), h('p', '', null, kaputt)); return; }
  const p = Math.round(teil * 100), linie = skizze(); if (linie) laden.append(linie);
  laden.append(h('span', '', null, geladen || !teil ? t('seite.alle_3d_laedt') : t('seite.alle_3d_laedt_anteil', { zahl: p })));
  if (!geladen) laden.append(h('div', '.ladebalken', null, h('i', '', { stil: { width: p + '%' } })));
  if (t0 && performance.now() - t0 > 20000) laden.append(h('p', '', null, t(fehltNoch())));
}

/** Solange der Kern noch rechnet, zeigt die Ansicht schon den nackten Berg und lädt sein Gelände. Farben und Linien kommen mit dem Wissen. */
function vorschau(ziel, route, felder) {
  const r = A.S.routen, l = r.filter(x => x.id === route), alle = l.length ? l : r.filter(x => x.ziel === ziel && x.wand), eigen = !l.length && felder && felder.length > 1;
  A.S.still = true;
  A.stift(false);
  A.zustand(0);
  A.sicht(0, 0, 0);
  A.hell(true);
  A.sonne(50, 200, 6);
  A.schilder([]);
  A.zeig(l.length ? { linien: [{ art: 'weg', route: l[0] }] } : eigen ? { linien: [{ art: 'weg', felder }] } : {});      // die Linie ist schon da, bevor alles fein geladen ist
  A.ich(null);
  A.blickAuf(eigen ? felder : (alle.length ? alle : r.filter(x => x.ziel === ziel)).flatMap(x => x.felder), 0);
  A.an(true);
}

/** Karten liegen in massive/ oder im Kartenprojekt daneben. Das Fenster und die Probe reichen es unter karten/ durch. */
const NEBENAN = location.pathname.replace(/spiel\/oberflaeche\/.*$/, 'karten/');

async function lade(neu, ziel, route, nebenan) {
  A.an(false);
  A.wandZu();
  erste = true;
  ordner = neu; geladen = false; wissen = schnee = bild = null; stand = ''; blickNr = null; vorn = false; teil = 0; umriss = null; kaputt = ''; ziel0 = ziel; route0 = route; melde();
  const n = ++nummer; clearTimeout(spaet); spaet = setTimeout(function nochmal() { if (n === nummer) { melde(); spaet = setTimeout(nochmal, 3000); } }, 20100);
  try {
    await A.ladeMassiv({ ordner: neu, basis: nebenan ? NEBENAN : '../../massive/' });
    if (n !== nummer) return;
    geladen = true;
    if (wissen && bild) anwenden(true); else { vorschau(ziel, route); melde(); }
  } catch (e) { 
    if (n !== nummer) return;
    console.error(e); clearTimeout(spaet);
    const m = /([^/ ]+) (\d+|null)$/.exec(e && e.message || '');
    kaputt = !m ? t('seite.alle_3d_grund_sonst', { text: String(e && e.message || e) }) : t(m[2] === '404' ? 'seite.alle_3d_grund_fehlt' : 'seite.alle_3d_grund_lesen', { datei: m[1] });
    melde();
  }
}

/** Gibt der Ansicht, was der Kern geschickt hat. Alles auf einmal, wenn die Karte neu ist, sonst nur, was sich geändert hat. */
function anwenden(alles) {
  melde();
  if (!geladen || !wissen || !bild) return;
  alles = alles || erste;
  erste = false;
  if (alles || wissen.neu) { A.S.W = wissen.daten; A.feldTex(); wissen.neu = false; }
  if (alles || schnee && schnee.neu) { A.schnee(schnee && schnee.daten || 0); if (schnee) schnee.neu = false; }
  zeichne();
  A.an(true);        // erst jetzt, sonst lüde die Ansicht Gelände für einen Blick, den niemand sieht
  if (t0) { const seit = t0; t0 = 0; A.fertig(200).then(() => { document.body.setAttribute('data-berg', seite || ''); Bruecke.senden(KANAL, 'da', { ms: Math.round(performance.now() - seit) }); }); }
  else document.body.setAttribute('data-berg', seite || '');
}

function zeichne() {
  const d = bild, tour = d.modus === 'tour', malen = d.modus === 'linie', L = d.licht;
  A.S.still = tour;
  A.S.obenFrei = tour ? 0 : 60;
  A.stift(malen);
  A.farbe(farbe);
  A.felder(d.zeigt);
  A.ende(malen ? d.ende : -1);
  A.zonen(d.zonen);
  A.zustand(malen ? alle ? 1 : d.genau ? 3 : 4 : d.zeigt.length ? 2 : 0);
  zeituhr(d.uhr);
  A.hell(!tour);
  A.sonne(L.hoch, L.richtung, L.dunkel);
  A.sicht(L.halb, L.weg, L.lampe);
  // Am Berg sind Lager und Sättel die Wegpunkte, man sieht sie auch von weitem
  A.schilder((d.genau ? d.schilder : d.schilder.map(x => Object.assign({ weit: 60000 }, x))).concat(d.zonen.slice(0, 14).map(z => { const F = A.S.F; return { name: z.name, art: 'zone', feld: z.feld, x: F.x[z.feld], y: F.y[z.feld], z: F.z[z.feld], weit: 60000 }; })));
  const route = id => A.S.routen.find(r => r.id === id);
  A.zeig({
    linien: d.linien.map(l => l.route ? { art: l.art, route: route(l.route) } : l).filter(l => l.route !== undefined || l.felder),
    ringe: d.ringe, marken: d.marken, leute: d.leute, frage: d.frage, lager: d.lager.name ? d.lager : null, punkte: d.punkte
  });
  if (d.ich.felder) A.ich({ schluessel: d.ich.schluessel, route: d.ich.route ? route(d.ich.route) : null, felder: d.ich.felder, glied: d.ich.glied, irr: d.ich.irr }, d.ich.sekunden * 1000);
  else A.ich(null);
  if (d.blick.nr !== blickNr) {
    const flug = blickNr !== null && blickNr.split('|')[0] === d.blick.nr.split('|')[0];
    blickNr = d.blick.nr;
    A.S.folgt = tour;
    A.blickAuf(d.blick.felder, flug ? Math.max(700, d.ich.sekunden * 1000 || 0) : 0, 1.3, d.lager.name && !tour ? d.lager.feld : -1);
    if (vorn && !d.blick.wand) zeigeWand(false);;
    ende = d.ende;
  } else if (malen && d.ende !== ende) { ende = d.ende; A.folge(ende); }
  if (malen && !malte && d.blick.wand && !vorn) zeigeWand(true);      // in einer Wand malt man gleich in der Wand von vorn (Punkt 12)
  malte = malen;
  steuere();
}

async function zeigeWand(ja) {
  vorn = ja && !!bild.blick.wand;
  karte.hidden = true;
  steuere();
  if (!vorn) { A.wandZu(); return; }
  const wo = nummer, n = await A.wandFuer(bild.blick.wandfelder, bild.blick.wand);
  if (wo !== nummer || !bild) return;      // inzwischen ist eine andere Gegend dran
  if (vorn && n >= 0) await A.wandAuf(n, bild.modus === 'linie');
}
function faerbe(f) { farbe = f; A.farbe(f); steuere(); }

/** Knöpfe über dem Bild und die Legende darunter */
function steuere() {
  if (!seite || !bild) return;
  const tour = bild.modus === 'tour', knopf = (text, an, bei, aus) => h('button', '.wahlknopf', { bei, an, aus, merk: text }, text);
  oben.textContent = '';
  if (tour) { if (!A.S.folgt && seite === 'berg') oben.append(h('span'), knopf(t('seite.alle_3d_zurueck'), false, () => { A.S.folgt = true; A.blickAuf(bild.blick.felder, 700); steuere(); })); }
  else {
    oben.append(
      h('span', '.knopfreihe', null, [knopf(t('seite.alle_3d_berg'), !vorn, () => zeigeWand(false)), bild.blick.wand ? knopf(t('seite.alle_3d_vorn'), vorn, () => zeigeWand(true)) : null,
        bild.lager.name && !vorn ? knopf(bild.lager.name, false, () => A.blickAuf([bild.lager.feld], 700, 6)) : null]),
      h('span', '.knopfreihe', null, [bild.modus === 'linie' ? knopf(t('seite.alle_3d_felder'), alle, () => { alle = !alle; A.zustand(alle ? 1 : bild.genau ? 3 : 4); steuere(); }) : null, knopf(t('seite.alle_3d_schwierigkeit'), farbe === 0, () => faerbe(0)), knopf(t('seite.alle_3d_gefahr'), farbe > 0 && farbe < 6, () => faerbe(1)), knopf(t('seite.alle_3d_schlaf'), farbe === 6, () => faerbe(6))]));
    if (farbe > 0 && farbe < 6) oben.append(h('span', '.knopfreihe.zweite', null, ['seite.alle_3d_g_alle', 'seite.alle_3d_g_lawinen', 'seite.alle_3d_g_stein', 'seite.alle_3d_g_eis', 'seite.alle_3d_g_wechten'].map((k, i) => knopf(t(k), farbe === i + 1, () => faerbe(i + 1)))));
  }
  legende();
}

/** Unter dem Bild: was die Farben und Zeichen heißen */
function legende() {
  const rgb = c => 'rgb(' + c.map(v => Math.round(v * 255)).join() + ')', feld = (c, inhalt, klasse) => h('span', klasse || '', { stil: { background: rgb(c) } }, inhalt);
  unten.textContent = '';
  const links = [];
  if (farbe === 0) links.push(t('seite.alle_3d_schwierigkeit'), h('span', '.farben', null, FARBEN.PAL.slice(1).map((c, i) => feld(c, i + 1, i > 5 ? '.hell' : ''))),
    h('span', '.muster'), t('seite.alle_3d_g_stein'), h('span', '.muster.striche'), t('seite.alle_3d_g_lawinen'));
  else if (farbe === 6) links.push(t('seite.alle_3d_gut'), h('span', '.farben', null, FARBEN.GEF.map(c => feld(c, ''))), t('seite.alle_3d_schlecht'));
  else links.push(t('seite.alle_3d_nichts'), h('span', '.farben', null, FARBEN.GEF.map(c => feld(c, ''))), t('seite.alle_3d_viel'));
  if (bild && bild.linien.some(l => l.art === 'seil')) links.push(h('span', '.seilmuster'), t('seite.alle_3d_seile'));
  unten.append(...links, h('span', '.spaeter', null, rechts || t('seite.alle_3d_blass')));
}

Bruecke.auf(KANAL, 'gegend', d => { t0 = performance.now(); lade(d.ordner, d.ziel, d.route, d.nebenan); });
Bruecke.auf(KANAL, 'wissen', async d => { const n = nummer, daten = await auspacken(d.daten); if (n !== nummer) return; stand = d.stand; wissen = { daten, neu: true }; anwenden(); });
Bruecke.auf(KANAL, 'schnee', async d => { const n = nummer, daten = await auspacken(d.daten); if (n !== nummer || !daten && !(schnee && schnee.daten)) return; schnee = { daten, neu: true }; anwenden(); });
Bruecke.auf(KANAL, 'bild', d => { if (d.seite !== seite) return; bild = d; karte.hidden = true; anwenden(); });
Bruecke.auf(KANAL, 'feld', d => {
  karte.hidden = d.feld < 0;
  karte.textContent = '';
  karte.append(h('div', '.kopfzeile', null, [h('strong', '', null, t('seite.alle_3d_feld')), h('span', '', null, d.quelle)]), ...d.zeilen.map(z => h('div', '.paar', null, [h('span', '.name', null, z.name), h('span', z.art ? '.wert.art-' + z.art : '.wert', null, z.wert)])));
});

/* Das aufgeklebte Foto (Merkliste 55): dieselbe Ansicht, einmal still für sich gezeichnet, nur der Berg und die Linie. Jedes Bild gibt es einmal, solange das Spiel offen ist. */
const fotos = new Map(), kammer = h('div', '.fotokammer', { 'aria-hidden': 'true' });
let reihe = Promise.resolve();
async function knipse(f) {
  if (seite) return null;                       // gerade sieht sich jemand den Berg an, dann beim nächsten Mal
  document.body.append(kammer); kammer.append(kasten);
  if (ordner !== f.ordner || !geladen) await lade(f.ordner, f.ziel, f.route, f.nebenan); else vorschau(f.ziel, f.route, f.felder);
  if (!geladen || seite || ordner !== f.ordner) return null;
  vorschau(f.ziel, f.route, f.felder); await A.fertig(200);
  if (seite || ordner !== f.ordner) return null;
  const c = document.createElement('canvas'); c.width = gl.width; c.height = gl.height; const x = c.getContext('2d'); x.drawImage(gl, 0, 0); x.drawImage(ebene, 0, 0, c.width, c.height);
  A.an(false); return c.toDataURL('image/jpeg', .88);
}
/** Verspricht das Foto zu dieser Route als Bildadresse, null, wenn es keins gibt. */
function foto(f) {
  if (!f.ordner) return Promise.resolve(null);
  const k = [f.ordner, f.ziel, f.route, f.felder.join()].join('|');
  if (!fotos.has(k)) fotos.set(k, reihe = reihe.then(() => knipse(f)).catch(e => { console.error(e); return null; }).then(u => { if (!u) fotos.delete(k); return u; }));
  return fotos.get(k);
}

window.Berg3D = {
  foto,
  /** Stellt die Ansicht auf diese Seite. ecke ist, was rechts in der Legende steht. */
  stelle(name, ecke) {
    rechts = ecke;
    if (name !== seite) {
      seite = name;
      document.body.removeAttribute('data-berg');
      if (bild && bild.seite !== name) { bild = null; karte.hidden = true; }
      if (name !== 'linie' && name !== 'route') farbe = 0;
      if (name !== 'linie') { vorn = false; A.wandZu(); }
      oben.textContent = '';
      melde();
      queueMicrotask(() => { Bruecke.senden(KANAL, 'offen', { seite: name, ordner, stand }); });
    }
    steuere();
    legende();
    return kasten;
  },
  /** Eine andere Seite kommt, oder dieselbe mit neuem Inhalt */
  verlassen() { seite = null; A.an(false); },
  ansicht: A
};
if (document.querySelector('.berg3d-wartet')) Bruecke.senden(document.body.getAttribute('data-steht'), 'start_fragen');
window.dispatchEvent(new Event('berg3d-da'));
