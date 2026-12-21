/* Die Seiten leer und einstellungen. Alle Texte kommen als Schlüssel aus den Sprachdateien über die Brücke (P330). */
(function () {
  'use strict';

  var texte = {};
  var bereit = null;      // letzte Meldung kern_bereit
  var wurf = null;        // letzter Wurf
  var einstellungen = null;
  var aktuell = 'leer';

  function el(id) { return document.getElementById(id); }

  /** Setzt die Werte in die Lücken eines Textes, aus {nr} wird d.nr. */
  function fuelle(schluessel, werte) {
    var t = texte[schluessel];
    if (t === undefined) return '';
    return t.replace(/\{([a-z_0-9]+)\}/g, function (all, name) {
      return werte && werte[name] !== undefined ? String(werte[name]) : all;
    });
  }

  function zeichneTexte() {
    var i, n;
    n = document.querySelectorAll('[data-t]');
    for (i = 0; i < n.length; i++) n[i].textContent = fuelle(n[i].getAttribute('data-t'));
    n = document.querySelectorAll('[data-t-alt]');
    for (i = 0; i < n.length; i++) n[i].setAttribute('alt', fuelle(n[i].getAttribute('data-t-alt')));
    n = document.querySelectorAll('[data-t-label]');
    for (i = 0; i < n.length; i++) {
      var t = fuelle(n[i].getAttribute('data-t-label'));
      n[i].setAttribute('aria-label', t);
      n[i].setAttribute('title', t);
    }
    document.documentElement.setAttribute('lang', Bruecke.sprache || 'en');
    zeichneLeer();
    zeichneEinstellungen();
  }

  function zeichneLeer() {
    var zeile = el('bereit'), liste = el('meldungen'), i;
    if (bereit) {
      zeile.textContent = fuelle('leer.bereit', bereit) + ' ' + fuelle(bereit.daten_ok ? 'leer.daten_ok' : 'leer.daten_fehler');
      liste.textContent = '';
      for (i = 0; i < bereit.meldungen.length; i++) {
        var li = document.createElement('li');
        li.textContent = bereit.meldungen[i];
        liste.appendChild(li);
      }
    }
    el('wurf').textContent = wurf ? fuelle('leer.wurf', wurf) : '';
  }

  function zeichneEinstellungen() {
    if (einstellungen) el('sprache-name').textContent = einstellungen.sprache_name;
  }

  function zeige(seite) {
    aktuell = seite;
    var alle = document.querySelectorAll('.seite');
    for (var i = 0; i < alle.length; i++) alle[i].hidden = alle[i].getAttribute('data-seite') !== seite;
    Bruecke.senden(seite, 'start_fragen');
  }

  function texteAngekommen(d) {
    texte = d.texte || {};
    Bruecke.sprache = d.sprache;
    zeichneTexte();
  }

  function skaliere() {
    var s = Math.min(window.innerWidth / 1600, window.innerHeight / 900);
    var b = el('buehne');
    b.style.transform = 'translate(-50%, -50%) scale(' + s + ')';
  }

  // Der Kern schickt, die Seite zeigt.
  ['leer', 'einstellungen'].forEach(function (seite) {
    Bruecke.auf(seite, 'texte', texteAngekommen);
    Bruecke.auf(seite, 'zeige', function (d) { zeige(d.seite); });
  });
  Bruecke.auf('leer', 'kern_bereit', function (d) { bereit = d; zeichneLeer(); });
  Bruecke.auf('leer', 'wurf', function (d) { wurf = d; zeichneLeer(); });
  Bruecke.auf('einstellungen', 'einstellungen', function (d) { einstellungen = d; zeichneEinstellungen(); });

  // Klicks gehen nur als Auswahl an den Kern.
  el('wuerfeln').addEventListener('click', function () { Bruecke.senden('leer', 'wuerfeln'); });
  el('zeichen-leer').addEventListener('click', function () { Bruecke.senden('leer', 'einstellungen_oeffnen'); });
  el('sprache-vorher').addEventListener('click', function () { Bruecke.senden('einstellungen', 'sprache_vorher'); });
  el('sprache-naechste').addEventListener('click', function () { Bruecke.senden('einstellungen', 'sprache_naechste'); });
  el('zurueck').addEventListener('click', function () { Bruecke.senden('einstellungen', 'zurueck'); });

  window.addEventListener('resize', skaliere);
  skaliere();
  zeige('leer');
})();
