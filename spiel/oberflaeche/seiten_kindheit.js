/* Kindheit und Jugend (WM-KIND, P35, P188): wie man anfängt, die Szenen der Geschichte und was der Mentor auf den Seiten einer Tour zeigt. Hier steht kein Text und keine Regel. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;
  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }

  // ---- New career ----
  B.seiten.karriere = function (d) {
    function wahl(art, bild) {
      return h('button', '.papier.anfang', { bei: s('karriere', art), aus: !d.bereit, merk: art }, h('div', '.blatt', null, [zeichnung(bild), h('h2', '', null, t('seite.karriere_' + art)), h('p', '', null, t('seite.karriere_' + art + '_text'))]));
    }
    return [
      B.kopf(t('seite.karriere_titel'), null, 0, s('karriere', 'menue')),
      h('main', '.haupt-ganz.karriere', null, [h('div', '.anfaenge', null, [wahl('kindheit', 'baum'), wahl('erwachsen', 'beruf')]), h('div', '.todwahl', null, [h('span', '', null, t('seite.karriere_tod')), h('div', '.reiter.hell', null, [false, true].map(function (x) { return h('button', '', { an: d.endgueltig === x, bei: s('karriere', 'tod', { endgueltig: x }), merk: x ? 'tod_ja' : 'tod_nein' }, t(x ? 'seite.karriere_tod_endgueltig' : 'seite.karriere_tod_laden')); }))]), B.fuss([], B.gross(t('allgemein.zurueck'), s('karriere', 'zurueck')))])
    ];
  };

  /** Gezeichnete Bilder zu den Szenen, Tusche auf Papier. */
  function zeichnung(name) { return h('img', '.szenenbild', { src: 'bild/kindheit_' + name + '.svg', alt: '', draggable: 'false' }); }

  // ---- Eine Szene der Geschichte ----
  B.seiten.kindheit = function (d) {
    var k = 'kindheit';
    return [
      B.kopf(d.titel, null, 0, s(k, 'menue')),
      h('main', '.haupt-links.kindheit', null, [
        B.papier('', [zeichnung(d.bild), h('div', '.unterschrift', null, h('span', '', null, d.zeit))]),
        h('section', '.rechts-spalte', null, [
          h('div', '.kasten.erzaehlt', { id: 'erzaehlt ' + d.titel }, [
            d.text.map(function (x) { return h('p', '', null, x); }),
            d.plan.length ? h('div', '.wochenplan', null, d.plan.map(function (z) { return B.zeile(z, function (id, r) { Bruecke.senden(k, 'zeile_aendern', { zeile: id, richtung: r }); }); })) : null,
            d.zeilen.map(function (z) { return h('div', '.ergebniszeile', null, [h('span', '.name', null, z.name), h('span', z.art ? '.wert.' + z.art : '.wert', null, z.wert)]); })
          ]),
          d.eigene ? h('button', '.gross.haupt.lang.eigene', { bei: s(k, 'eigene'), merk: 'eigene' }, d.eigene) : null,
          d.grund ? h('p', '.grund', { role: 'status' }, d.grund) : null,
          h('div', '.wege', null, d.antworten.map(function (a, i) {
            return i && d.tour ? h('button', '.klein.auslassen', { bei: s(k, 'antwort', { nr: i }), merk: 'antwort' + i }, a) : h('button', d.antworten.length > 1 && !d.tour ? '.gross.lang' : '.gross.haupt.lang', { bei: s(k, 'antwort', { nr: i }), merk: 'antwort' + i, aus: !d.geht }, a);
          }).concat(d.zum_plan ? [h('button', '.klein.auslassen', { bei: s(k, 'plan'), merk: 'zum_plan' }, d.zum_plan)] : []))
        ])
      ])
    ];
  };

  // ---- Was der Mentor zeigt ----
  var jetzt = null, blatt = h('div', '.lehrblatt'), unten = document.getElementById('seite');
  blatt.hidden = true;
  document.getElementById('buehne').insertBefore(blatt, document.getElementById('ueber'));
  var PLATZ = { ansicht: '#ansicht, .bergplan .bergfeld', weiter: '.ziel .fuss .haupt', spalten: '#spalten', jetzt: '.papier.jetzt', wetter: '.kasten.wetter', seil: '.kasten.seil', antworten: '.szene .antworten' };

  /** Nach jedem Neubau der Seite: was aufleuchtet, was fehlt und was jemand dazu sagt. */
  function zeige() {
    document.body.setAttribute('data-fehlt', jetzt ? jetzt.fehlt.join(' ') : '');
    document.body.setAttribute('data-lehre', !jetzt ? '' : jetzt.text ? 'sagt' : 'still');
    unten.querySelectorAll('.leuchtet').forEach(function (e) { e.classList.remove('leuchtet'); });
    blatt.hidden = !jetzt;
    if (!jetzt) return;
    if (jetzt.zeigt) unten.querySelectorAll(PLATZ[jetzt.zeigt] || '[data-merk="' + jetzt.zeigt + '"]').forEach(function (e) { e.classList.add('leuchtet'); });
    blatt.textContent = '';
    var titel = /^(ziel|packliste|route|linie)$/.test(document.body.getAttribute('data-steht')) && unten.querySelector('.schritte') && unten.querySelector('.kopf h1');
    if (titel) titel.textContent = t('seite.alle_kind_titel');
    blatt.classList.toggle('planung', !!titel);
    if (jetzt.text) blatt.appendChild(h('div', '.papier.sagt', null, h('div', '.blatt', null, [B.gesicht(jetzt.gesicht, '.rundbild.g72'), h('div', '', null, [h('div', '.wer', null, jetzt.name), h('p', '.hand', null, jetzt.text)])])));
    if (jetzt.tabelle.length) blatt.appendChild(h('div', '.papier.vergleich', null, h('div', '.blatt', null, jetzt.tabelle.map(function (z, i) { return h('div', i ? '.vz' : '.vz.oben', null, z.map(function (x) { return h('span', '', null, x); })); }))));
    if (jetzt.ueberspringen) blatt.appendChild(h('button', '.klein.auslassen', { bei: s('lehre', 'ueberspringen'), merk: 'ueberspringen' }, jetzt.ueberspringen));
  }
  Bruecke.auf('lehre', 'zeigt', function (d) { jetzt = d.aktiv ? d : null; zeige(); });
  new MutationObserver(zeige).observe(unten, { childList: true });

  // Die Karte drehen: Erst wenn man sie wirklich ein Stück gezogen hat, geht es weiter. Lässt sie sich nicht laden, reicht ein Klick darauf
  var von = null;
  window.addEventListener('pointerdown', function (e) { von = jetzt && jetzt.wartet && e.target.closest && e.target.closest('#ansicht') ? [e.clientX, e.clientY] : null; }, true);
  window.addEventListener('pointerup', function (e) {
    if (!von || !jetzt || !jetzt.wartet) return;
    var weit = Math.hypot(e.clientX - von[0], e.clientY - von[1]);
    von = null;
    if (weit > 25 || document.querySelector('.kartelaedt:not([hidden])')) Bruecke.senden('lehre', 'gedreht');
  }, true);
  // Die Antwort des Kerns kommt unter dem Namen lehre, gezeigt wird die Seite, die er nennt
  B.seiten.lehre = function () { return h('div'); };
})();
