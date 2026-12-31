/* Die Seiten der Abenteuer ohne Klettern (S8.2): die Reliefkarte, die Vorräte vor der Tour und unterwegs. Gewählt wird auf der Seite Ort und Zeit.
   Jede Funktion bekommt die fertigen Werte vom Kern und gibt Elemente zurück. Klicks gehen nur als Auswahl an den Kern. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t, svg = B.svg, pfad = B.pfad;
  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }

  // ---- Reliefkarte. Das Gelände malt der Kern, jedes Bild wird nur einmal geholt ----
  var bilder = new Map(), warten = new Map();
  Bruecke.auf('relief', 'bild', function (d) {
    var w = warten.get(d.schluessel) || [];
    warten.delete(d.schluessel);
    if (!d.bild) return;
    if (bilder.size > 40) bilder.delete(bilder.keys().next().value);
    bilder.set(d.schluessel, d);
    w.forEach(function (f) { f(d); });
  });
  function hole(schluessel, ruf) {
    if (bilder.has(schluessel)) return ruf(bilder.get(schluessel));
    if (warten.has(schluessel)) return void warten.get(schluessel).push(ruf);
    warten.set(schluessel, [ruf]);
    Bruecke.senden('relief', 'holen', { schluessel: schluessel });
  }

  /** Karte mit Linie, Orten, eigener Position und Tagesziel. ecke kommt oben rechts hin. */
  B.relief = function (r, ecke) {
    var bild = h('img', '.gelaende', { alt: '', draggable: 'false' });
    hole(r.bild, function (b) {
      bild.src = b.bild;
      if (b.rand) bild.style.webkitMaskImage = bild.style.maskImage = 'url("' + b.rand + '")';      // am Rand läuft das Gelände ins Papier aus
    });
    var e = svg('svg', { viewBox: '0 0 ' + r.breite + ' ' + r.hoehe, 'aria-hidden': 'true', class: 'reliefwege' });
    function dazu(name, eigen) { e.appendChild(svg(name, eigen)); }
    if (r.linie.length) { dazu('path', { d: pfad(r.linie), class: 'saum' }); dazu('path', { d: pfad(r.linie), class: r.gegangen.length || r.hier.length ? 'offen' : 'gegangen' }); }
    if (r.gegangen.length) dazu('path', { d: pfad(r.gegangen), class: 'gegangen' });
    r.orte.forEach(function (o) {
      if (o.art === 'depot') dazu('path', { d: 'M' + (o.x - 7) + ',' + (o.y + 5) + 'L' + o.x + ',' + (o.y - 8) + 'L' + (o.x + 7) + ',' + (o.y + 5) + 'Z', class: 'depot' });
      else dazu('circle', { cx: o.x, cy: o.y, r: o.art === 'punkt' ? 4 : 6, class: 'ort-' + o.art });
    });
    if (r.tagesziel.length) dazu('circle', { cx: r.tagesziel[0], cy: r.tagesziel[1], r: 6.5, class: 'tagesziel' });
    if (r.hier.length) { dazu('circle', { cx: r.hier[0], cy: r.hier[1], r: 13, class: 'hof' }); dazu('circle', { cx: r.hier[0], cy: r.hier[1], r: 7.5, class: 'hier' }); }
    return h('div', '.relief', { stil: { width: r.breite + 'px', height: r.hoehe + 'px' } }, [
      bild, e,
      r.orte.map(function (o) { return o.name ? h('span', '.ortsname.' + o.seite, { stil: { left: o.x + 'px', top: o.y + 'px' } }, o.name) : null; }),
      h('div', '.massstab', { stil: { width: r.massstab.breite + 'px' } }, h('span', '', { 'data-frei': '' }, r.massstab.text)),
      ecke ? h('div', '.ecke', null, ecke) : null
    ]);
  };

  function paar(z) { return h('div', '.paar', null, [h('span', '.name', null, z.name), h('span', z.art ? '.wert.art-' + z.art : '.wert', null, z.wert)]); }
  function kastenkopf(titel, rechts) { return h('div', '.kastenkopf', null, [h('h2', '', null, titel), rechts]); }
  function zeilen(seite, liste) { return liste.map(function (z) { return B.zeile(z, function (id, r) { Bruecke.senden(seite, 'zeile_aendern', { zeile: id, richtung: r }); }); }); }

  // ---- Vor der Tour: Essen, Schlitten, Funk und Nachschub ----
  B.seiten.proviant = function (d) {
    var p = 'proviant';
    return [
      B.kopf(t('seite.alle_abenteuer_titel'), [t('seite.alle_tour_1'), t('seite.alle_tour_2'), t('seite.alle_tour_3')], 2, s(p, 'menue')),
      h('main', '.haupt-links.ziel', null, [
        B.papier('', [B.relief(d.relief), h('div', '.unterschrift.abenteuer', null, [h('h2', '', null, d.titel), h('span', '', null, d.zeit)])]),
        h('section', '.rechts-spalte', null, [
          h('div', '.kasten.vorraete', { id: 'vorraete' }, [
            zeilen(p, d.zeilen),
            d.nachschub.length ? h('div', '.titelzeile', null, t('seite.proviant_nachschub')) : null,
            d.nachschub.length ? h('div', '.wahl', null, d.nachschub.map(function (o) { return h('button', '', { bei: s(p, 'nachschub', { nr: o.nr }), an: o.an, merk: 'ort' + o.nr }, o.name); })) : null,
            h('div', '.luft'),
            h('div', '.folgen', null, d.angaben.map(paar))
          ]),
          B.fuss(B.gross(t('seite.proviant_neu_packen'), s(p, 'neu_packen')), [B.gross(t('allgemein.zurueck'), s(p, 'zurueck')), B.gross(t('seite.proviant_los'), s(p, 'los'), 'haupt')])
        ])
      ])
    ];
  };

  // ---- Unterwegs ----
  B.seiten.abenteuer = function (d) {
    var a = 'abenteuer', r = d.relief;
    function weiter(wie) { return s(a, 'weiter', { wie: wie }); }
    var ecke = r.kann_nah ? h('div', '.umschalter.schmal', { role: 'group' }, ['seite.abenteuer_ganz', 'seite.abenteuer_nah'].map(function (k, i) { return h('button', '', { bei: s(a, 'karte', { nah: i === 1 }), an: r.nah === (i === 1), merk: 'karte' + i }, t(k)); })) : null;
    function moeglich(w, bei, merk) {
      return h('button', '.moeglich', { bei: bei, merk: merk }, [h('span', '.was', null, w.name), w.zeit ? h('span', '.zeit', null, w.zeit) : null, w.meinung ? h('span', w.art ? '.dunkelwarnung' : '.meint', null, [w.art ? B.zeichen('warn', 16, 2) : null, w.meinung]) : null]);
    }
    return B.rahmen(a, d.leiste, !d.kann_weiter ? null : [
      h('button', '.spulen', { bei: weiter('tag'), merk: 'tag' }, t('seite.abenteuer_tag')),
      h('button', '.spulen.haupt', { bei: weiter('ereignis'), merk: 'ereignis' }, [t('seite.abenteuer_ereignis'), B.zeichen('vor', 18, 1.7)])
    ], h('main', '.amberg', null, [
      h('section', '.ansicht', null, B.relief(r, ecke)),
      h('div', '.szenenspalte', { id: 'szene ' + d.leiste.datum + d.titel }, [
        h('section', '.papier.szene', null, h('div', '.blatt', null, [
          d.notfall ? h('div', '.notfall', null, [B.zeichen('warn', 19, 2), t('seite.abenteuer_notfall')]) : null,
          h('div', '.inhalt', null, [
            h('h1', '', null, d.titel),
            d.text.length ? h('p', '', null, d.text.join(' ')) : null,
            d.zitate.map(function (z) { return h('div', '.zitat', null, [B.gesicht(z.gesicht, '.rundbild.g42'), h('p', '.hand', null, z.text)]); }),
            d.frage ? h('h3', '', null, d.frage) : null,
            h('div', '.antworten', null, [
              d.wahl.map(function (w) { return moeglich(w, s(a, 'wahl', { nr: w.nr }), 'wahl' + w.nr); }),
              d.ende ? h('button', '.moeglich', { bei: weiter('ereignis'), merk: 'bericht' }, h('span', '.was', null, t('seite.abenteuer_bericht'))) : null
            ]),
            d.sonst.length ? h('div', '.nebenbei', null, d.sonst.map(function (x) { return h('button', '.tinte.niedrig', { bei: s(a, 'sonst', { id: x.id }), merk: 'sonst_' + x.id }, x.name); })) : null
          ])
        ])),
        h('section', '.kasten.seil', null, [
          kastenkopf(t('seite.abenteuer_gruppe'), h('button', '.weiter', { bei: s(a, 'ganze_tour'), merk: 'ganze_tour' }, [t('seite.abenteuer_tagebuch'), B.zeichen('vor', 16, 1.7)])),
          h('div', '.menschen', null, d.leute.map(function (m) { return h('div', '.mensch', null, [B.gesicht(m.gesicht, '.rundbild.g36'), h('span', '.name', null, m.name), h('span', '.stand.art-' + (m.art || 'ohne'), null, [B.zeichen(m.art === 'ok' ? 'ok' : 'warn', 16, 2), m.text])]); }))
        ]),
        d.wetter.length ? h('section', '.kasten.wetter.unterwegs', null, [h('div', '.tage', null, d.wetter.map(function (w) { return h('div', w.achtung ? '.tag.achtung' : '.tag', null, [h('span', '', null, w.tag), B.zeichen(w.zeichen, 30, 1.6, w.zeichen === 'klar' ? 'sonne' : ''), h('span', '', null, w.wort)]); }))]) : null,
        h('section', '.kasten.vorrat.unterwegs', null, [kastenkopf(t('seite.abenteuer_vorraete')), h('div', '.zweier', null, d.vorraete.map(paar)), d.zeilen.length ? h('div', '.einteilen', null, zeilen(a, d.zeilen)) : null])
      ])
    ]));
  };
})();
