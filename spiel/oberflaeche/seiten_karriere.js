/* Die Seiten des World Mode aus Teil B: Zuhause, eine Frage, Planung, Tour planen, eine Fahrt und die Reise.
   Alle sind aus Kästen mit Zeilen und Knöpfen gebaut, die fertig vom Kern kommen. Klicks gehen nur als Auswahl an den Kern. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;
  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }

  // ---- Rahmen: links das Menü, oben Datum, Ort, Geld und die Zeit ----
  var NAVZEICHEN = { karriere_zuhause: 'haus', karriere_welt: 'tour', karriere_person: 'leute', karriere_vorhaben: 'plan', karriere_reise: 'zelt' };
  /** "To a date": ein Knopf, hinter dem der Kalender des Rechners aufgeht. */
  function datumsfeld(seite, z) {
    var e = h('input', '.datumwahl', { type: 'date', min: z.ab, max: z.hoechstens, tabindex: -1, 'aria-label': z.datum });
    e.addEventListener('change', function () { if (e.value) Bruecke.senden(seite, 'weiter_bis', { datum: e.value }); });
    return h('span', '.bisdatum', null, [h('button', '.klein', { aus: !z.frei, merk: 'bisdatum', bei: function () { if (e.showPicker) e.showPicker(); else e.click(); } }, z.datum), e]);
  }
  /** Bei was das Spiel anhält. Was sich nicht abschalten lässt, steht nicht da. */
  function anhalten(d) {
    var l = (d.halte || []).filter(function (x) { return !x.fest; });
    return l.length ? h('div', '.anhalten', null, [h('span', '.ueber', null, d.halte_titel)].concat(l.map(function (x) {
      return h('button', '.haken', { bei: s('karriere_zuhause', 'halt_setzen', { grund: x.grund, an: !x.an }), role: 'checkbox', 'aria-checked': x.an ? 'true' : 'false', merk: 'halt' + x.grund }, [h('span', '.kaestchen', null, x.an ? B.zeichen('ok', 14, 3) : null), x.name]);
    }))) : null;
  }
  function rahmen(seite, d, inhalt) {
    var k = d.kopf, z = k.zeit;
    return h('div', '.tour.wm', null, [
      h('nav', '.nav', { 'aria-label': t('seite.alle_nav') }, [
        h('img', '.logo', { src: 'bild/logo.png', alt: t('allgemein.logo'), draggable: 'false' }),
        k.seiten.map(function (p) { return h('button', p.an ? '.navknopf.an' : '.navknopf', { bei: s(seite, 'seite', { id: p.id }), merk: 'nav' + p.id, 'aria-current': p.an ? 'page' : null }, [B.zeichen(NAVZEICHEN[p.id], 22, 1.7), p.name]); }),
        h('button', '.ich', { bei: s(seite, 'ich'), merk: 'ich' }, [k.gesicht.farbe ? B.gesicht(k.gesicht, '.rundbild.g52') : null, h('span', '', null, k.name)])
      ]),
      h('div', '.rest', null, [
        h('header', '.leiste', null, [
          h('div', '.datum', null, k.datum), h('div', '.ort', { title: k.ort }, k.ort), h('div', '.geld', null, k.geld), k.zustand.text ? h('div', '.zustand.art-' + k.zustand.art, null, [B.zeichen(k.zustand.art === 'achtung' ? 'warn' : 'ok', 17, 2), k.zustand.text]) : null,
          h('div', '.rechtsoben', { title: z.grund || null }, [
            k.offen ? h('button', '.offen', { bei: s(seite, 'fragen'), merk: 'fragen', beschriftung: k.fragen }, String(k.offen)) : null,
            k.vorbei ? seite === 'karriere_ende' ? null : h('button', '.zeitknopf', { bei: s(seite, 'rueckblick'), merk: 'rueckblick' }, [t('seite.alle_wm_rueckblick'), B.zeichen('vor', 18, 1.8)]) : !z.frei && z.grund ? h('span', '.zeitgrund', null, z.grund) : [h('button', '.klein', { bei: s(seite, 'weiter', { tage: 1 }), aus: !z.frei, merk: 'tag' }, z.tag), h('button', '.klein', { bei: s(seite, 'weiter', { tage: 7 }), aus: !z.frei, merk: 'woche' }, z.woche),
            z.monat ? h('button', '.klein', { bei: s(seite, 'weiter', { tage: z.monat_tage }), aus: !z.frei, merk: 'monat' }, z.monat) : null, z.datum ? datumsfeld(seite, z) : null,
            h('button', '.zeitknopf', { bei: s(seite, 'bis_etwas_passiert'), aus: !z.frei, merk: 'bis' }, [z.bis, B.zeichen('vor', 18, 1.8)])],
            h('button', '.menuezeichen', { bei: s(seite, 'menue'), beschriftung: t('seite.alle_menue'), merk: 'menue' }, B.zeichen('menue', 22, 1.7))
          ])
        ]),
        k.halte.length ? h('div', '.halte', { role: 'status' }, k.halte.map(function (x) { return x.id ? h('button', '', { bei: s(seite, 'person', { id: x.id }), merk: 'halt' + x.id }, x.text) : h('span', '', null, x.text); })) : null,
        inhalt
      ])
    ]);
  }

  /** Für die Seiten in den anderen Dateien. */
  B.karriere = rahmen;

  // ---- Das aufgeklebte Foto ----
  function umriss(f) {
    if (!f.umriss || f.umriss.length < 2) return null;
    var e = B.svg('svg', { viewBox: '0 0 320 200', class: 'umriss', 'aria-hidden': 'true' });
    e.appendChild(B.svg('path', { d: B.pfad(f.umriss.map(function (p) { return [Math.round(20 + p[0] * 280), Math.round(185 - p[1] * 165)]; })) })); return e;
  }
  /** Erst steht der Umriss der Route da, das Foto aus der 3D-Ansicht kommt dazu, sobald es gezeichnet ist. */
  function foto(f, klasse) {
    if (!f) return null;
    var platz = h('div', '.abzug', null, umriss(f)), bild = h('figure', '.foto' + (klasse || ''), { 'data-frei': '' }, [platz, h('figcaption', '.hand', null, f.titel)]);
    function hole() { window.Berg3D.foto(f).then(function (u) { if (u) { platz.textContent = ''; platz.appendChild(h('img', '', { src: u, alt: f.titel, draggable: 'false' })); document.body.setAttribute('data-foto', f.ziel); } }); }
    if (f.ordner) { if (window.Berg3D) hole(); else window.addEventListener('berg3d-da', hole, { once: true }); }
    return bild;
  }

  // ---- Kästen ----
  function knopf(seite, k, papier, still) {
    var e = h('button', (papier ? k.haupt ? '.tinte.haupt' : '.tinte' : k.haupt ? '.klein.wichtig' : '.klein') + (k.an ? '.gilt' : '') + (k.ton ? '.ton-' + k.ton : ''), { 'aria-pressed': k.an ? 'true' : null, bei: s(seite, 'knopf', { id: k.id }), aus: !!k.grund, merk: 'k' + k.id, title: k.grund || null }, k.text);
    return k.grund && k.grund.trim() && !still ? h('span', '.gesperrt', null, [e, h('span', '.grund', null, k.grund)]) : e;
  }
  function wert(z) { return z.wert ? h('span', '.wert' + (z.art ? '.art-' + z.art : ''), null, [z.art === 'achtung' ? B.zeichen('warn', 16, 2) : z.art === 'ok' ? B.zeichen('ok', 16, 2) : null, z.wert]) : null; }
  function zeile(seite, z, papier) {
    if (z.pfeile) return h('div', '.reihe.waehlen', null, [B.zeile({ id: z.id, name: z.name, wert: z.wert, frei: true, anschlag: z.anschlag, liste: z.liste, stelle: z.stelle }, function (id, r) { Bruecke.senden(seite, 'zeile_aendern', { zeile: id, richtung: r }); }, null, function (id, nr) { Bruecke.senden(seite, 'zeile_waehlen', { zeile: id, nr: nr }); }), z.art === 'achtung' ? B.zeichen('warn', 18, 2, 'achtung') : null, z.knoepfe.map(function (k) { return knopf(seite, k, papier); })]);
    if (z.kopf) return h('h3', '.zwischen', null, [z.name, z.wert ? h('small', '', null, z.wert) : null]);
    if (z.balken !== undefined) { for (var b = [], i = 0; i < 10; i++) b.push(h('i', i < z.balken ? '.voll' : '')); return h('div', '.reihe.balken', null, [h('span', '.name', null, z.name), h('span', '.stab', { 'aria-hidden': 'true' }, b), h('span', '.wert', null, z.wert)]); }
    if (z.vorn !== undefined || z.unten !== undefined || z.klick) {
      var innen = [z.vorn !== undefined ? h('span', '.vorn', null, z.vorn) : null, z.gesicht ? B.gesicht(z.gesicht, '.rundbild.g40', true) : null, h('span', '.was', null, [h('span', '.name', null, z.name), z.klick && z.klick.grund ? h('span', '.klein2', null, z.klick.grund) : z.unten ? h('span', '.klein2', null, z.unten) : null]), wert(z)];
      var hin = z.klick ? h('button', '.hin' + (z.klick.an ? '.gilt' : ''), { bei: s(seite, 'knopf', { id: z.klick.id }), aus: !!z.klick.grund, merk: 'k' + z.klick.id, 'aria-pressed': z.klick.an ? 'true' : null }, innen) : null;
      return h('div', (hin ? '.reihe.mitklick' : '.reihe.dick') + (z.art && !z.wert ? '.art-' + z.art : ''), null, (hin ? [hin] : innen).concat(z.knoepfe.map(function (k) { return knopf(seite, k, papier); })));
    }
    return h('div', '.reihe' + (z.wert ? '' : '.satz') + (z.art && !z.wert ? '.art-' + z.art : ''), null, [z.gesicht ? B.gesicht(z.gesicht, '.rundbild.g40', true) : null, h('span', '.name', null, z.name), wert(z), z.knoepfe.map(function (k) { return knopf(seite, k, papier); })]);
  }
  function suchfeld(seite, b) {
    var e = h('input', '.suche', { type: 'text', value: b.suche, maxlength: 60, spellcheck: 'false', placeholder: b.suchwort || b.titel, 'aria-label': b.suchwort || b.titel, merk: 'suche' }), warte = 0;
    e.addEventListener('input', function () { clearTimeout(warte); warte = setTimeout(function () { Bruecke.senden(seite, 'suchen', { text: e.value }); }, 300); }); return e;
  }
  /** Ein Kasten oder ein Blatt Papier. */
  /** Eine Überschrift, die auf die Seite mit mehr dazu führt. */
  function kopfweg(seite, name, k) { return h('button', '.kopfweg', { bei: s(seite, 'knopf', { id: k.id }), merk: 'k' + k.id }, [name, B.zeichen('rechts', 17, 2)]); }
  function kasten(seite, b, mehr) {
    if (!b) return null;
    var innen = [
      b.gesicht && b.gesicht.farbe ? h('div', '.mitkopf', null, [B.gesicht(b.gesicht, '.rundbild.g104'), h('div', '', null, [h('h2', '', null, b.titel), b.text.map(function (x) { return h('p', '', null, x); })]), b.neben ? h('span', '.neben', null, b.neben) : null]) :
      b.titel ? b.papier ? h('div', '.papierkopf', null, [h('h2', '', null, b.titel), b.neben ? h('span', '.neben', null, b.neben) : null]) : h('div', '.kastenkopf', null, [b.hin ? kopfweg(seite, b.titel, b.hin) : h('h2', '', null, b.titel), b.neben ? h('span', '.neben', null, b.neben) : null]) : null,
      b.foto && b.papier ? foto(b.foto) : null,
      b.text.length && !(b.gesicht && b.gesicht.farbe) ? h('div', '.saetze', null, b.text.map(function (x) { return h('p', '', null, x); })) : null,
      b.suche !== undefined ? suchfeld(seite, b) : null, b.zahlen ? h('div', '.zahlen', null, b.zahlen.map(function (z) { return h('div', '', null, [h('span', '', null, z.name), h('strong', z.art ? '.art-' + z.art : '', null, z.wert)]); })) : null,
      b.wahl ? h('div', '.wahlreihen', null, b.wahl.map(function (w) { return h('div', '.wahlreihe', null, [w.name ? h('span', '.name', null, w.name) : null, h('div', '.dinger', null, w.knoepfe.map(function (k) { return knopf(seite, k, b.papier); }))]); })) : null, mehr || null, !b.titel && b.neben ? h('div', '.spaltenkopf', null, b.neben) : null,
      b.zeilen.length ? h('div', '.reihen', { id: 'reihen_' + b.id }, b.zeilen.map(function (z) { return zeile(seite, z, b.papier); })) : null,
      b.schilder ? h('div', '.schilder', null, b.schilder.map(function (x) { return h('span', '', null, x); })) : null,
      b.knoepfe.length ? h('div', '.unten', null, b.knoepfe.map(function (k, i) { var n = b.knoepfe[i + 1]; return knopf(seite, k, b.papier, n && n.grund === k.grund); })) : null
    ];
    return b.papier ? h('section', '.papier.block.b-' + b.id, null, h('div', '.blatt', null, innen)) : h('section', '.kasten.block.b-' + b.id, null, innen);
  }
  function hol(d, id) { return d.bloecke.filter(function (b) { return b.id === id; })[0]; }
  function titel(seite, d) { return d.titel || d.zurueck ? h('div', '.titel', null, [d.zurueck ? h('button', '.weiter', { bei: s(seite, 'zurueck'), merk: 'zurueck' }, [B.zeichen('zurueck', 17, 1.7), d.zurueck]) : null, h('h1', '', null, d.titel)]) : null; }
  /** Die Überschrift mit den Knöpfen daneben (Reiter) und ganz rechts. */
  function titelzeile(seite, d, mitte) { var e = titel(seite, d); if (e && d.reiter.length) e.appendChild(h('div', '.reiterreihe', null, d.reiter.map(function (k) { return knopf(seite, k); }))); if (e && mitte) e.appendChild(mitte); if (e && d.oben.length) e.appendChild(h('div', '.ganzrechts', null, d.oben.map(function (k) { return knopf(seite, k); }))); return e; }
  B.kaesten = { rahmen: rahmen, foto: foto, knopf: knopf, zeile: zeile, kasten: kasten, hol: hol, titel: titelzeile, sende: s };

  /** Links und rechts je eine Spalte, was breit ist, steht darüber. */
  function spalten(seite, d, dazwischen) {
    function seiteVon(ort) { return d.bloecke.filter(function (b) { return b.ort === ort; }).map(function (b) { return kasten(seite, b); }); }
    return h('main', '.karriereseite', { id: 'inhalt_' + seite }, [titel(seite, d), seiteVon('breit'), dazwischen || null, h('div', '.zweispalten', null, [h('div', '.spalte', null, seiteVon('links')), h('div', '.spalte', null, seiteVon('rechts'))])]);
  }

  // ---- Zuhause ----
  function streifen(seite, b, bild) {
    return h('section', '.papier.streifen.jetzt', null, h('div', '.blatt', null, [
      h('h2', '', null, b.titel),
      h('div', '.dinge', null, b.zeilen.map(function (z) { return h('div', '.ding', null, [z.wert ? h('span', '.wann', null, z.wert) : null, h('div', '.was', null, [z.gesicht ? B.gesicht(z.gesicht, '.rundbild.g40') : null, h('strong', '', null, z.name)]), z.knoepfe.length ? h('div', '.unten', null, z.knoepfe.map(function (k) { return knopf(seite, k, true); })) : null]); })),
      bild
    ]));
  }
  function woche(d) {
    return h('section', '.kasten.woche', null, [h('div', '.kastenkopf', null, h('h2', '', null, t('karriere_zuhause.woche'))), h('div', '.tage', null, d.woche.map(function (w) {
      function feld(x, arbeit) { return x && x.was ? h('span', '.tat.t-' + (arbeit ? 'arbeit' : x.was), null, x.name) : null; }
      return h('div', w.abstand === 0 ? '.tag.heute' : '.tag', null, [h('span', '.welcher', null, [w.tag, h('small', '', null, w.datum)]), w.arbeit && w.erste.was !== 'fahrt' ? feld({ was: 'arbeit', name: t('karriere_zuhause.tat_arbeit') }, true) : null, feld(w.erste), feld(w.zweite)]);
    })), h('div', '.unten', null, hol(d, 'wege').knoepfe.map(function (k) { return knopf('karriere_zuhause', k); })), anhalten(d)]);
  }
  B.seiten.karriere_zuhause = function (d) {
    var z = 'karriere_zuhause', j = hol(d, 'jetzt'), n = hol(d, 'laeuft') || hol(d, 'naechste'); if (!j) return rahmen(z, d, spalten(z, d));
    return rahmen(z, d, h('main', '.zuhause', null, [
      streifen(z, j, n && j.zeilen.length < 3 ? foto(n.foto, '.schief') : null),      // bei drei Dingen braucht der Text den Platz (WM-NACHFIX 5I N11)
      h('div', '.mitte', null, [woche(d), kasten(z, n && { id: n.id, titel: n.titel, papier: false, text: [], zeilen: [{ name: n.foto ? n.foto.titel : '', wert: '', art: '', knoepfe: [] }].concat(n.zeilen), knoepfe: n.knoepfe }), kasten(z, hol(d, 'rueckblick'))]),
      h('div', '.dreier', null, ['fuehrung', 'arbeit', 'form', 'familie'].map(function (id) { return kasten(z, hol(d, id)); }))
    ]));
  };

  // ---- Eine Frage ----
  B.seiten.karriere_frage = function (d) {
    var f = 'karriere_frage';
    return h('section', '.papier.dialog.karrierefrage', { role: 'dialog' }, h('div', '.blatt', null, [
      h('div', '.fragekopf', null, [d.gesicht.farbe ? B.gesicht(d.gesicht, '.rundbild.g60') : null, h('div', '', null, [d.name ? h('div', '.wer', null, d.name) : null, d.bis ? h('div', '.wann', null, d.bis) : null])]),
      h('p', '.fragetext', null, d.text),
      h('div', '.antworten', { id: 'antworten' }, d.antworten.map(function (a, i) { return h('button', '.moeglich', { bei: s(f, 'antwort', { nr: i }), merk: 'antwort' + i }, [h('span', '.was', null, a), i === d.vorschlag ? h('span', '.hand', null, d.gedanke) : null]); })),
      d.spaeter || d.mehr ? h('div', '.ende', null, [h('span', '', null, d.mehr), d.spaeter ? h('button', '.tinte.niedrig', { bei: s(f, 'schliessen'), merk: 'schliessen' }, d.spaeter) : null]) : null
    ]));
  };

  // ---- Planung ----
  function strahl(d) {
    var x = d.strahl, zeilen = []; function p(v) { return (v * 100).toFixed(2) + '%'; }
    x.fahrten.forEach(function (f) { var i = 0; while (zeilen[i] !== undefined && zeilen[i] > f.x - .01) i++; zeilen[i] = f.x + Math.max(f.breite, .16); f.zeile = i; });
    return h('section', '.kasten.strahl', null, [h('div', '.kastenkopf', null, h('h2', '', null, x.titel)), h('div', '.bahn', { stil: { height: 34 + 36 * Math.max(1, zeilen.length) + 'px' } }, [
      x.monate.map(function (m) { return h('span', '.monat', { stil: { left: p(m.x) } }, m.name); }),
      x.fahrten.map(function (f) { return h(f.nr ? 'button' : 'span', f.sicher ? '.strich' : '.strich.offen', { bei: f.nr ? s('karriere_vorhaben', 'fahrt', { nr: f.nr }) : null, merk: 'strich' + f.nr, stil: { left: p(f.x), top: 32 + 36 * f.zeile + 'px' } }, [h('i', '', { stil: { width: Math.max(8, f.breite * 1290) + 'px' } }), f.name]); })
    ])]);
  }
  B.seiten.karriere_vorhaben = function (d) {
    var v = 'karriere_vorhaben', m = hol(d, 'traum'); if (!m) return rahmen(v, d, spalten(v, d));
    return rahmen(v, d, h('main', '.vorhaben', null, [
      h('section', '.papier.streifen.traum', null, h('div', '.blatt', null, [m.foto ? foto(m.foto, '.schief') : null, h('div', '.worum', null, [m.text.length ? h('span', '.wann', null, m.titel) : h('h2', '', null, m.titel), m.text.map(function (x) { return h('h2', '', null, x); }), m.suche !== undefined ? suchfeld(v, m) : null, h('div', '.unten', null, m.knoepfe.map(function (k) { return knopf(v, k, true); }))]), h('div', '.reihen', { id: 'reihen_traum' }, m.zeilen.map(function (z) { return zeile(v, z, true); }))])),
      strahl(d), h('div', '.dreier', null, ['geplant', 'ideen', 'ziele'].map(function (id) { return kasten(v, hol(d, id)); }))
    ]));
  };
  B.seiten.karriere_tour = function (d) { return rahmen('karriere_tour', d, spalten('karriere_tour', d)); };
  B.seiten.karriere_fahrt = function (d) { return rahmen('karriere_fahrt', d, spalten('karriere_fahrt', d)); };

  B.seiten.karriere_anreise = function (d) { return rahmen('karriere_anreise', d, spalten('karriere_anreise', d)); };

  // ---- Unterwegs ----
  B.seiten.karriere_reise = function (d) {
    var w = d.weg; return rahmen('karriere_reise', d, spalten('karriere_reise', d, w.von ? h('section', '.marschweg', null, [h('span', '.ende', null, w.von), h('div', '.spur', null, h('div', '.punkt', { 'data-frei': '', stil: { left: (w.anteil * 100).toFixed(1) + '%' } }, h('span', '', null, w.hoehe))), h('span', '.ende', null, w.bis)]) : null));
  };
})();
