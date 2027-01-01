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

  // Geht innen etwas schief, liest der Spieler einen kurzen Satz, den der Kern mitschickt. Der Grund steht nur in der Konsole und im Protokoll (FIX-13, Fund 73).
  auf('bruecke', 'fehler', function (d) {
    console.error('Brücke', d);
    if (!d.text) return;
    var alt = document.getElementById('innen'), p = alt || document.createElement('p'); p.id = 'innen'; p.setAttribute('role', 'alert'); p.textContent = d.text;
    if (!alt) (document.getElementById('buehne') || document.body).appendChild(p);
    clearTimeout(p._weg); p._weg = setTimeout(function () { p.remove(); }, 9000); p.onclick = function () { p.remove(); };
  });

  window.Bruecke = {
    auf: auf,
    senden: senden,
    ankunft: ankunft,
    /** Nur für Tests ohne Fenster: nimmt die Auswahlen entgegen, die sonst an den Kern gehen. */
    setzeErsatz: function (fn) { ersatz = fn; }
  };
})();
