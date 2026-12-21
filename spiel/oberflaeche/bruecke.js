/* Die Brücke zur Oberfläche (P325). Nachrichten haben seite, art und daten, mehr nicht.
   Die Oberfläche schickt nur Auswahlen und zeigt, was der Kern ihr schickt. Sie rechnet nichts und enthält keinen Text. */
(function () {
  'use strict';

  var hoerer = {};
  var webview = window.chrome && window.chrome.webview;
  var ersatz = null;

  /** Meldet fn an, wenn eine Nachricht der Art art für die Seite seite ankommt. */
  function auf(seite, art, fn) {
    var schluessel = seite + '/' + art;
    (hoerer[schluessel] = hoerer[schluessel] || []).push(fn);
  }

  /** Schickt eine Auswahl an den Kern. */
  function senden(seite, art, daten) {
    var nachricht = { seite: seite, art: art, daten: daten || {} };
    if (webview) webview.postMessage(nachricht);
    else if (ersatz) ersatz(nachricht);
  }

  /** Eine Nachricht vom Kern ist angekommen, als Objekt oder als JSON-Text. */
  function ankunft(nachricht) {
    if (typeof nachricht === 'string') {
      try { nachricht = JSON.parse(nachricht); } catch (e) { console.error(e); return; }
    }
    if (!nachricht || typeof nachricht.seite !== 'string' || typeof nachricht.art !== 'string') return;
    var liste = hoerer[nachricht.seite + '/' + nachricht.art] || [];
    for (var i = 0; i < liste.length; i++) liste[i](nachricht.daten || {});
  }

  if (webview) webview.addEventListener('message', function (e) { ankunft(e.data); });

  // Fehler, die die Brücke des Kerns meldet, gehören in die Konsole der Entwickler und nie auf die Seite.
  auf('bruecke', 'fehler', function (d) { console.error('Brücke', d); });

  window.Bruecke = {
    auf: auf,
    senden: senden,
    ankunft: ankunft,
    /** Nur für Tests ohne Fenster: nimmt die Auswahlen entgegen, die sonst an den Kern gehen. */
    setzeErsatz: function (fn) { ersatz = fn; }
  };
})();
