// Probe der Oberfläche mit dem echten Kern, ohne Windows: jsdom statt WebView2, der Kern läuft über stdin und stdout.
// Einmal vorbereiten: in einem leeren Ordner  npm i jsdom  und mit NODE_PATH=<Ordner>/node_modules aufrufen.
// Aufruf vom Hauptordner aus:  dotnet build spiel/kern.tests -c Release  und dann  node spiel/probe_oberflaeche.js
// Prüft: Seite lädt, Meldung bereit, Würfeln, Einstellungen öffnen, Sprache umschalten, zurück, alles ohne Fehler.
const { JSDOM } = require('jsdom');
const { spawn } = require('child_process');
const path = require('path');
const os = require('os');
const readline = require('readline');
const repo = path.resolve(__dirname, '..');
const einst = path.join(os.tmpdir(), 'mm_probe_einstellungen');
const kern = spawn('dotnet', [repo + '/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll', 'bruecke-stdio', '--repo', repo, '--einstellungen', einst], { cwd: repo });
const zeilen = readline.createInterface({ input: kern.stdout });
let hoerer = [];
const fehler = [];
zeilen.on('line', l => { const n = JSON.parse(l); setTimeout(() => hoerer.forEach(h => h({ data: n })), 0); });
kern.stderr.on('data', d => fehler.push(String(d)));
const warte = (ms) => new Promise(r => setTimeout(r, ms));
(async () => {
  require('fs').rmSync(einst, { recursive: true, force: true });
  const dom = await JSDOM.fromFile(repo + '/spiel/oberflaeche/index.html', {
    runScripts: 'dangerously', resources: 'usable', pretendToBeVisual: true,
    beforeParse(w) {
      w.chrome = { webview: { postMessage: n => kern.stdin.write(JSON.stringify(n) + '\n'), addEventListener: (t, h) => { if (t === 'message') hoerer.push(h); } } };
      w.console.error = (...a) => fehler.push(a.join(' '));
    }
  });
  const d = dom.window.document;
  const t = id => d.getElementById(id).textContent;
  const sichtbar = id => !d.getElementById(id).hidden;
  const ok = (b, text) => { if (!b) { console.log('ROT', text); process.exitCode = 1; } else console.log('ok ', text); };
  await warte(2500);
  ok(sichtbar('seite-leer') && !sichtbar('seite-einstellungen'), 'leere Seite ist da');
  ok(/^Game ready\. .*Yosemite.* 69056 fields from \d+ files in [\d.]+ s\. All data is in order\.$/.test(t('bereit')), 'Meldung bereit auf Englisch: ' + t('bereit'));
  ok(t('wuerfeln') === 'Roll the die' && d.title === 'Mountain Master', 'Knopf und Titel auf Englisch');
  d.getElementById('wuerfeln').click(); await warte(500);
  ok(/^Roll 1 gave [1-6] \(value 0\.\d+\)\.$/.test(t('wurf')), 'Wurf angezeigt: ' + t('wurf'));
  d.getElementById('zeichen-leer').click(); await warte(500);
  ok(sichtbar('seite-einstellungen') && !sichtbar('seite-leer'), 'Einstellungen sind offen');
  ok(t('sprache-name') === 'English' && d.querySelector('#seite-einstellungen h1').textContent === 'Settings', 'Englisch eingestellt');
  d.getElementById('sprache-naechste').click(); await warte(500);
  ok(t('sprache-name') === 'Deutsch' && d.querySelector('#seite-einstellungen h1').textContent === 'Einstellungen' && t('zurueck') === 'Zurück', 'Deutsch nach Klick auf den Pfeil');
  ok(d.getElementById('sprache-naechste').getAttribute('aria-label') === 'Nächste Sprache', 'Beschriftung des Pfeils auf Deutsch');
  d.getElementById('zurueck').click(); await warte(800);
  ok(sichtbar('seite-leer') && t('wuerfeln') === 'Würfeln', 'zurück auf der leeren Seite, jetzt Deutsch');
  ok(/^Spiel bereit\./.test(t('bereit')), 'Meldung auf Deutsch: ' + t('bereit'));
  d.getElementById('wuerfeln').click(); await warte(500);
  ok(/^Wurf 2 ergab/.test(t('wurf')), 'zweiter Wurf auf Deutsch: ' + t('wurf'));
  ok(fehler.length === 0, 'keine Fehler: ' + fehler.join(' | '));
  kern.stdin.end(); dom.window.close();
})().catch(e => { console.log('FEHLER', e); process.exit(2); });
