/* Zeigt die Seite, die der Kern nennt, und baut sie aus seinen Werten neu, sobald welche ankommen. Hier steht kein Text und keine Regel (P325, P330). */
(function () {
  'use strict';

  var B = window.Bau, unten = document.getElementById('seite'), oben = document.getElementById('ueber');
  var gezeigt = null, darueber = null, werte = {};

  /** Baut den Inhalt neu. Wo man war (Knopf, verschobene Spalten), bleibt erhalten. */
  function baue(platz, seite) {
    var war = platz.contains(document.activeElement) ? document.activeElement : null;
    var aktiv = war ? war.getAttribute('data-merk') : null;
    var rollen = {};
    platz.querySelectorAll('[id]').forEach(function (e) { rollen[e.id] = [e.scrollLeft, e.scrollTop]; });
    if (platz === unten) window.Koepfe.vergiss();       // unter einem Fenster bleibt die Seite zu sehen, ihre Köpfe werden fertig
    var inhalt = B.seiten[seite](werte[seite]);
    platz.textContent = '';
    (Array.isArray(inhalt) ? inhalt : [inhalt]).forEach(function (e) { platz.appendChild(e); });
    platz.querySelectorAll('[id]').forEach(function (e) { if (rollen[e.id]) { e.scrollLeft = rollen[e.id][0]; e.scrollTop = rollen[e.id][1]; } });
    if (aktiv) {
      var e = Array.prototype.find.call(platz.querySelectorAll('[data-merk]'), function (x) { return x.getAttribute('data-merk') === aktiv; });
      if (e) e.focus({ preventScroll: true });
      if (e && e.tagName === 'INPUT' && war.value !== war.defaultValue) {      // gerade wird geschrieben, das geht nicht verloren
        e.value = war.value;
        e.setSelectionRange(war.selectionStart, war.selectionEnd);
      }
    }
    document.body.setAttribute('data-steht', seite);
  }

  // Ist die Maus gerade gedrückt, wartet das Neubauen bis nach dem Loslassen. Sonst verschwände der Knopf unter der Maus, und der Klick ginge verloren.
  var gedrueckt = false, wartet = null;
  window.addEventListener('pointerdown', function () { gedrueckt = true; }, true);
  function los() {
    gedrueckt = false;
    if (wartet) setTimeout(function () { var w = wartet; wartet = null; if (w) w(); }, 0);
  }
  // blur nur vom Fenster selbst. Verliert beim Drücken nur ein Textfeld den Fokus, ist die Maus noch unten
  ['pointerup', 'pointercancel', 'dragend'].forEach(function (n) { window.addEventListener(n, los, true); });
  window.addEventListener('blur', los);
  function angekommen(seite) {
    if (seite === darueber) { oben.hidden = false; baue(oben, seite); }
    else if (seite === gezeigt) baue(unten, seite);
  }

  function zeige(seite, ueber) {
    B.zuklappen();
    if (ueber) darueber = seite;
    else {
      if (window.Berg3D) window.Berg3D.verlassen();
      if (seite !== gezeigt) unten.textContent = '';
      gezeigt = seite;
      darueber = null;
      oben.hidden = true;
      oben.textContent = '';
    }
    B.vergissPortraet();
    Bruecke.senden(seite, 'start_fragen');
  }

  Object.keys(B.seiten).forEach(function (seite) {
    Bruecke.auf(seite, 'texte', function (d) {
      B.setzeTexte(d.texte);
      document.documentElement.setAttribute('lang', d.sprache);
      document.querySelectorAll('[data-t]').forEach(function (e) { e.textContent = B.t(e.getAttribute('data-t')); });
    });
    Bruecke.auf(seite, 'zeige', function (d) { zeige(d.seite, d.ueber); });
    Bruecke.auf(seite, 'werte', function (d) {
      werte[seite] = d;
      if (gedrueckt && !B.blaettert()) wartet = function () { angekommen(seite); };
      else angekommen(seite);
    });
  });

  // Mit Escape geht zu, was über der Seite liegt
  window.addEventListener('keydown', function (e) { if (e.key === 'Escape' && darueber) Bruecke.senden(darueber, 'schliessen'); });

  function skaliere() {
    var s = Math.min(window.innerWidth / 1600, window.innerHeight / 900);
    document.getElementById('buehne').style.transform = 'translate(-50%, -50%) scale(' + s + ')';
  }
  window.addEventListener('resize', skaliere);
  skaliere();
  zeige('start', false);
})();
