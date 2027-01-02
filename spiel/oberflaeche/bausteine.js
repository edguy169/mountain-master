/* Bausteine für alle Seiten: Elemente, Zeichen, Knöpfe, Zeilen mit Pfeilen, Köpfe. Hier steht kein Text und keine Regel.
   Klassen werden als .eins.zwei geschrieben, Texte als Schlüssel über t(). */
(function () {
  'use strict';

  var texte = {};

  /** Text zu einem Schlüssel, aus {nr} wird werte.nr. */
  function t(schluessel, werte) {
    var s = texte[schluessel];
    if (s === undefined) return '';
    return s.replace(/\{([a-z_0-9]+)\}/g, function (all, name) {
      return werte && werte[name] !== undefined ? String(werte[name]) : all;
    });
  }

  /** Element bauen. klassen '.a.b', eigen sind Eigenschaften (bei: Klick, an: aria-pressed, beschriftung: Name für Vorleser und Maus), kinder Texte oder Elemente. */
  function h(name, klassen, eigen, kinder) {
    var e = document.createElement(name), k;
    if (klassen) e.className = klassen.split('.').filter(Boolean).join(' ');
    if (name === 'button') e.type = 'button';
    eigen = eigen || {};
    for (k in eigen) {
      if (eigen[k] === undefined || eigen[k] === null) continue;
      if (k === 'bei') e.addEventListener('click', eigen[k]);
      else if (k === 'merk') e.setAttribute('data-merk', eigen[k]);
      else if (k === 'an') e.setAttribute('aria-pressed', eigen[k] ? 'true' : 'false');
      else if (k === 'aus') e.disabled = !!eigen[k];
      else if (k === 'beschriftung') { e.setAttribute('aria-label', eigen[k]); e.title = eigen[k]; }
      else if (k === 'stil') for (var s in eigen[k]) if (s.charAt(0) === '-') e.style.setProperty(s, eigen[k][s]); else e.style[s] = eigen[k][s];
      else e.setAttribute(k, eigen[k]);
    }
    rein(e, kinder);
    return e;
  }

  function rein(e, kinder) {
    if (kinder === undefined || kinder === null || kinder === false) return;
    if (Array.isArray(kinder)) kinder.forEach(function (k) { rein(e, k); });
    else e.appendChild(kinder instanceof Node ? kinder : document.createTextNode(String(kinder)));
  }

  var SVG = 'http://www.w3.org/2000/svg';
  function zeichen(name, groesse, staerke, klasse) {
    var s = document.createElementNS(SVG, 'svg'), u = document.createElementNS(SVG, 'use');
    s.setAttribute('width', groesse); s.setAttribute('height', groesse);
    s.setAttribute('class', 'zeichnung' + (klasse ? ' ' + klasse : ''));
    s.setAttribute('stroke-width', staerke || 1.8);
    s.setAttribute('aria-hidden', 'true');
    u.setAttribute('href', '#z-' + name);
    s.appendChild(u);
    return s;
  }

  /** Großer Knopf. art ist haupt, aus oder leer. */
  function gross(text, bei, art, bild, merk) {
    return h('button', '.gross' + (art === 'haupt' ? '.haupt' : ''), { bei: bei, aus: art === 'aus', merk: merk || text }, [bild ? zeichen(bild, 24) : null, h('span', '', null, text)]);
  }

  function klein(text, bei, merk) { return h('button', '.klein', { bei: bei, merk: merk || text }, text); }

  /** Knopf mit Pfeil. Wer ihn gedrückt hält, blättert weiter. */
  function pfeil(richtung, name, senden, merk, aus) {
    var b = h('button', '.pfeil', { beschriftung: t(richtung < 0 ? 'seite.alle_vorher' : 'seite.alle_naechstes', { name: name }), merk: merk + richtung, aus: aus }, zeichen(richtung < 0 ? 'links' : 'rechts', 22, 2));
    halten(b, function () { senden(richtung); });
    return b;
  }

  var laeuft = null, blaettert = false;
  function stopp() { clearTimeout(laeuft); laeuft = null; blaettert = false; }
  // Das Halten endet auch, wenn der Finger wischt, das Fenster den Fokus verliert oder verschwindet
  ['pointerup', 'pointercancel', 'blur', 'dragend'].forEach(function (n) { window.addEventListener(n, stopp); });
  document.addEventListener('visibilitychange', stopp);
  function halten(knopf, tun) {
    knopf.addEventListener('click', tun);
    knopf.addEventListener('pointerdown', function () {
      stopp();
      laeuft = setTimeout(function weiter() { blaettert = true; tun(); laeuft = setTimeout(weiter, 90); }, 450);
    });
  }

  /** Für die Suche: klein und ohne Striche und Punkte über den Buchstaben. */
  function glatt(text) { return text.normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/ß/g, 'ss').toLowerCase(); }

  /** Ein Feld für einen Namen. Er geht an den Kern, sobald man kurz nicht tippt oder das Feld verlässt. */
  function namensfeld(name, wert, merk, senden) {
    var e = h('input', '', { type: 'text', value: wert, maxlength: 60, spellcheck: 'false', placeholder: name, 'aria-label': name, merk: merk }), warte = 0, zuletzt = wert;
    function schicke() { clearTimeout(warte); if (e.value !== zuletzt) { zuletzt = e.value; senden(e.value); } }
    e.addEventListener('change', schicke); e.addEventListener('input', function () { clearTimeout(warte); warte = setTimeout(schicke, 400); }); e.addEventListener('keydown', function (x) { x.stopPropagation(); if (x.key === 'Enter') e.blur(); });
    return e;
  }

  // ---- Die Liste zu einer Zeile: klappt unter dem Wert auf, Buchstaben suchen darin, ein Klick wählt ----
  var klappe = null;
  function zuklappen() { if (klappe) { klappe.remove(); klappe = null; } }
  function aufklappen(knopf, z, waehle) {
    if (klappe && klappe.fuer === z.id) { zuklappen(); return; }
    zuklappen();
    var buehne = document.getElementById('buehne'), b = buehne.getBoundingClientRect(), k = knopf.getBoundingClientRect(), mal = b.width / 1600, unten = (k.bottom - b.top) / mal, oben = (k.top - b.top) / mal, nachOben = 900 - unten < 300 && oben > 900 - unten;
    var suche = z.liste.length > 12 ? h('input', '', { type: 'text', maxlength: 40, spellcheck: 'false', placeholder: t('seite.alle_suchen'), 'aria-label': t('seite.alle_suchen'), merk: 'klappsuche' }) : null, liste = h('div', '.eintraege');
    var platz = Math.min(430, (nachOben ? oben : 900 - unten) - 16), stil = { left: (k.left - b.left) / mal + 'px', width: k.width / mal + 'px', maxHeight: platz + 'px' }; if (nachOben) stil.bottom = 900 - oben + 4 + 'px'; else stil.top = unten + 4 + 'px';
    klappe = h('div', '.klappliste', { stil: stil, role: 'listbox', 'aria-label': z.name }, [suche, liste]); klappe.fuer = z.id;
    var eintraege = z.liste.map(function (text, i) { return h('button', i === z.stelle ? '.eintrag.gewaehlt' : '.eintrag', { bei: function () { zuklappen(); if (i !== z.stelle) waehle(z.id, i); }, merk: 'eintrag' + i, role: 'option' }, text); });
    function male() { var wort = suche ? glatt(suche.value.trim()) : ''; liste.textContent = ''; eintraege.forEach(function (e) { if (glatt(e.textContent).split(/[^a-z0-9]+/).some(function (w) { return w.indexOf(wort) === 0; }) || glatt(e.textContent).indexOf(wort) === 0) liste.appendChild(e); }); }
    if (suche) suche.addEventListener('input', male);
    klappe.addEventListener('keydown', function (x) {
      var da = Array.prototype.slice.call(liste.children), i = da.indexOf(document.activeElement);
      if (x.key === 'Escape') { x.stopPropagation(); zuklappen(); knopf.focus(); }
      else if (x.key === 'Enter' && x.target === suche && da[0]) { x.preventDefault(); da[0].click(); }
      else if (x.key === 'ArrowDown' && da.length) { x.preventDefault(); da[Math.min(i + 1, da.length - 1)].focus(); }
      else if (x.key === 'ArrowUp' && da.length) { x.preventDefault(); (i > 0 ? da[i - 1] : suche || da[0]).focus(); }
    });
    male(); buehne.appendChild(klappe);
    var jetzt = eintraege[z.stelle]; if (jetzt) liste.scrollTop = jetzt.offsetTop - liste.clientHeight / 2;
    (suche || jetzt || eintraege[0]).focus({ preventScroll: true });
  }
  window.addEventListener('pointerdown', function (e) { if (klappe && !klappe.contains(e.target) && !(e.target.closest && e.target.closest('[data-merk="' + klappe.fuer + '_liste"]'))) zuklappen(); }, true);

  /** Zeile mit Name, Pfeil, Wert, Pfeil. senden bekommt id und Richtung. Mit oeffne ist der Wert selbst ein Knopf. */
  function zeile(z, senden, oeffne, waehle) {
    if (!oeffne && waehle && z.liste) oeffne = function (e) { aufklappen(e.currentTarget, z, waehle); };
    return h('div', '.zeile', null, [
      h('span', '.name', null, z.name),
      pfeil(-1, z.name, function (r) { senden(z.id, r); }, z.id, !z.frei || z.anschlag === -1),
      oeffne ? h('button', '.wert.liste', { bei: oeffne, merk: z.id + '_liste' }, [z.wert, zeichen('unten', 18, 2)]) : h('span', '.wert', null, z.wert),
      pfeil(1, z.name, function (r) { senden(z.id, r); }, z.id, !z.frei)
    ]);
  }

  /** Kopfzeile mit Titel, Schritten und dem Zeichen für das Menü. */
  function kopf(titel, schritte, jetzt, menue) {
    return h('header', '.kopf', null, [
      h('h1', '', null, titel),
      schritte ? h('div', '.schritte', null, schritte.map(function (s, i) {
        return h('span', i === jetzt ? '.schritt.jetzt' : '.schritt', null, [h('span', '.rund', null, i < jetzt ? zeichen('ok', 16, 2.4, 'gut') : String(i + 1)), s]);
      })) : null,
      menue ? h('button', '.menueknopf', { bei: menue, beschriftung: t('seite.alle_menue'), merk: 'menue' }, zeichen('menue', 24)) : null
    ]);
  }

  /** Unterste Reihe: links ein oder zwei Knöpfe, rechts Zurück und Weiter. */
  function fuss(links, rechts) { return h('div', '.fuss', null, [h('span', '.knoepfe', null, links), h('span', '.knoepfe', null, rechts)]); }

  function papier(klasse, kinder) { return h('section', '.papier' + klasse, null, h('div', '.blatt', null, kinder)); }

  var portraet = null, sieht = new IntersectionObserver(function (l) { l.forEach(function (x) { if (x.isIntersecting) { sieht.unobserve(x.target); x.target.zeichne(); } }); });
  /** Der Kopf einer Person. Bis er gezeichnet ist, steht ein leerer Rahmen da. */
  function gesicht(g, klasse, spaeter) {
    if (spaeter) {      // in langen Listen wird ein Kopf erst gezeichnet, wenn er zu sehen ist
      var leer = h('span', '.gesicht.wartet' + klasse + '.grund-' + g.farbe); sieht.observe(leer);
      leer.zeichne = function () { leer.classList.remove('wartet'); window.Koepfe.hole(g, function (bild) { leer.textContent = ''; leer.appendChild(h('img', '', { src: bild, alt: '', draggable: 'false' })); }); };
      return leer;
    }
    var r = h('span', '.gesicht' + klasse + '.grund-' + g.farbe);
    function zeig(bild) {
      r.textContent = '';
      r.appendChild(h('img', '', { src: bild, alt: '', draggable: 'false' }));
    }
    if (klasse === '.portraet' && portraet) zeig(portraet);     // beim Durchklicken bleibt das alte Bild stehen, bis das neue fertig ist
    window.Koepfe.hole(g, function (bild) { if (klasse === '.portraet') portraet = bild; zeig(bild); });
    return r;
  }

  /** Bild eines Bergs. Gibt es keins, steht das da. */
  /** Ein Foto des Bergs, sonst der Umriss der Route von der Seite. */
  function bergbild(datei, titel, profil) {
    if (datei) return h('img', '.bergbild', { src: 'bild/' + datei, alt: titel, draggable: 'false' });
    if (!profil.length) return h('div', '.bergbild.ohne');
    return h('div', '.bergbild.ohne', null, umriss(profil.map(function (p) { return [90 + p[0] * 820, 520 - p[1] * 430]; }), 1000, 600));
  }
  function svg(name, eigen) { var e = document.createElementNS('http://www.w3.org/2000/svg', name); for (var k in eigen) e.setAttribute(k, eigen[k]); return e; }
  function pfad(punkte) { return punkte.map(function (p, i) { return (i ? 'L' : 'M') + p[0] + ',' + p[1]; }).join(''); }
  /** Zeichnet einen Berg aus seiner Linie: links herauf, oben vorbei, rechts hinunter. */
  function umriss(punkte, breite, hoehe, mehr) {
    var a = punkte[0], z = punkte[punkte.length - 1], e = svg('svg', { viewBox: '0 0 ' + breite + ' ' + hoehe, 'aria-hidden': 'true', class: 'linien' });
    var fuss = pfad([[0, a[1] + 14]].concat(punkte, [[(z[0] + breite) / 2, z[1] + (hoehe - z[1]) * .45], [breite, z[1] + (hoehe - z[1]) * .72], [breite, hoehe], [0, hoehe]])) + 'Z';
    [svg('path', { d: fuss, class: 'berggrund' })].concat(mehr || [svg('path', { d: pfad(punkte), class: 'berglinie' })]).forEach(function (x) { e.appendChild(x); });
    return e;
  }

  window.Bau = {
    h: h, t: t, glatt: glatt, namensfeld: namensfeld, zuklappen: zuklappen, aufklappen: aufklappen, zeichen: zeichen, gross: gross, klein: klein, pfeil: pfeil, halten: halten, zeile: zeile, kopf: kopf, fuss: fuss, papier: papier, gesicht: gesicht, bergbild: bergbild, umriss: umriss, svg: svg, pfad: pfad,
    /** Ein Fenster bringt nur seine eigenen Wörter mit. Die der Seite darunter bleiben, sonst stünden ihre Knöpfe nach dem Neubauen leer da (FIX-14, Prüfer 9 Fund 57). */
    setzeTexte: function (neu, andereSprache) { if (andereSprache) texte = {}; for (var k in neu) texte[k] = neu[k]; },
    blaettert: function () { return blaettert; },
    seiten: {},
    vergissPortraet: function () { portraet = null; }
  };

  // Köpfe: erst schauen, ob der Kopf schon da ist, dann den Kern fragen, erst dann zeichnen. Ein gezeichneter Kopf wird nie noch einmal gezeichnet.
  var fertig = new Map(), warten = new Map(), reihe = [], zeichner = null, arbeitet = false;
  var HOECHSTENS = 300;
  function melde(schluessel, bild) {
    if (fertig.size > HOECHSTENS) fertig.delete(fertig.keys().next().value);
    fertig.set(schluessel, bild);
    var w = warten.get(schluessel) || { rufe: [] };
    warten.delete(schluessel);
    w.rufe.forEach(function (f) { f(bild); });
  }
  function naechster() {
    if (arbeitet || !zeichner || !reihe.length) return;
    var s = reihe.pop(), w = warten.get(s);      // der zuletzt verlangte zuerst, den sieht man gerade
    if (!w) return naechster();
    arbeitet = true;
    zeichner(w.kopf).then(function (e) {
      arbeitet = false;
      melde(s, e.bild);
      Bruecke.senden('gesicht', 'gezeichnet', { schluessel: s, bild: e.bild, ms: e.ms });
      naechster();
    }, function (fehler) { arbeitet = false; warten.delete(s); console.error(fehler); naechster(); });
  }
  Bruecke.auf('gesicht', 'bild', function (d) {
    if (d.bild) melde(d.schluessel, d.bild);
    else if (warten.has(d.schluessel)) { reihe.push(d.schluessel); naechster(); }
  });
  window.Koepfe = {
    hole: function (g, ruf) {
      if (fertig.has(g.schluessel)) { ruf(fertig.get(g.schluessel)); return; }
      var w = warten.get(g.schluessel);
      if (w) { w.rufe.push(ruf); return; }
      warten.set(g.schluessel, { kopf: g, rufe: [ruf] });
      Bruecke.senden('gesicht', 'holen', { schluessel: g.schluessel });
    },
    /** Eine neue Seite steht. Köpfe, die niemand mehr sieht und die noch nicht angefangen sind, fallen weg. */
    vergiss: function () { reihe = []; warten.clear(); },
    setzeZeichner: function (f) { zeichner = f; naechster(); }
  };
})();
