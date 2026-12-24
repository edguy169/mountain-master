/* Verbindet den Zeichner (gesicht/, Kopie aus oberflaeche/gesichter/live) mit den Seiten. Er zeichnet auf der Grafikkarte, das fertige Bild ist 640 mal 640. */
import * as Kopf from './gesicht/kopf.js';
import { zeichne } from './gesicht/licht.js';

const GROESSE = 640, GRENZE_MS = 400, SCHNELL_MS = 70;
const bauzeiten = [];
let stufe = { sonne: 3, himmel: 9 };
const klein = document.createElement('canvas');
klein.width = klein.height = GROESSE;

function male(g) {
  const a = performance.now();
  const netze = Kopf.baue(g.angaben);
  bauzeiten.push(Math.round(performance.now() - a));
  const bild = zeichne(netze, { sonne: stufe.sonne, himmel: stufe.himmel, ton: g.ton, farbe: g.farbe });
  klein.getContext('2d').drawImage(bild, 40, 0, 984, 984, 0, 0, GROESSE, GROESSE);
  const url = klein.toDataURL('image/jpeg', 0.9);
  return [url, performance.now() - a];
}

const zeiten = [];
window.kopfzeiten = zeiten;        // für die Probe, ganz und nur das Zusammensetzen
window.kopfbauzeiten = bauzeiten;
await Kopf.lade(new URL('./gesicht/kopf.bin.gz', import.meta.url).href);

// Einmal vorwärmen, solange man noch auf der Startseite ist: die Grafikkarte richtet sich ein, und der erste echte Kopf ist schon schnell.
// Ohne Grafikkarte (nur beim Prüfen) dauert das zu lange, dann nicht.
function mitGrafikkarte() {
  const c = document.createElement('canvas').getContext('webgl2'), e = c && c.getExtension('WEBGL_debug_renderer_info');
  const name = e ? c.getParameter(e.UNMASKED_RENDERER_WEBGL) : '';
  if (c && c.getExtension('WEBGL_lose_context')) c.getExtension('WEBGL_lose_context').loseContext();
  return !/SwiftShader|Basic|llvmpipe/.test(name);
}
if (mitGrafikkarte()) {
  const probe = { form: {}, frau: false, haut: [0.55, 0.33, 0.23], haarton: [0.04, 0.03, 0.02], bartton: [0.04, 0.03, 0.02], haar: 0.4, seiten: 0.3, bart: 0.1, dichte: 15000, dreh: 17, licht: { himmel: 0.24, sonne: 7, von: [-36, 38] }, kragen: 'roll', jacke: [0.2, 0.2, 0.2], pulli: [0.1, 0.1, 0.1], furchen: 0 };
  try { male({ angaben: probe, ton: 1, farbe: 'blau' }); } catch (e) { console.error(e); }
  bauzeiten.length = 0;
}
window.Koepfe.setzeZeichner(function (g) {
  return new Promise(function (gut, schlecht) {
    // erst die Seite zeigen, dann zeichnen
    requestAnimationFrame(function () {
      setTimeout(function () {
        try {
          const [url, ms] = male(g);
          // Ist die Grafikkarte langsam, wird das Licht einfacher, damit ein Kopf unter 0,5 s bleibt.
          stufe = ms > GRENZE_MS ? { sonne: 1, himmel: 5 } : ms < SCHNELL_MS ? { sonne: 6, himmel: 18 } : stufe;
          zeiten.push(Math.round(ms));
          gut({ bild: url, ms: Math.round(ms) });
        } catch (e) { schlecht(e); }
      }, 0);
    });
  });
});
