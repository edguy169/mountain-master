/* Die Seiten auf Tour (S6.2): Expedition, Wer macht morgen was, Planung, eine Frage, Am Berg mit Notfall, ein Blatt zum Nachlesen und der Bericht.
   Jede Funktion bekommt die fertigen Werte vom Kern und gibt Elemente zurück. Klicks gehen nur als Auswahl an den Kern. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;

  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }

  // ---- Rahmen: links das Menü, oben die Leiste ----
  var NAVZEICHEN = { berg: 'tour', expedition: 'zelt', planung: 'plan' };
  function rahmen(seite, l, rechts, inhalt) {
    return h('div', '.tour', null, [
      h('nav', '.nav', { 'aria-label': t('seite.alle_nav') }, [
        h('img', '.logo', { src: 'bild/logo.png', alt: t('allgemein.logo'), draggable: 'false' }),
        l.seiten.map(function (p) {
          return h('button', p.an ? '.navknopf.an' : '.navknopf', { bei: s(seite, 'seite', { id: p.id }), merk: 'nav' + p.id, 'aria-current': p.an ? 'page' : null }, [B.zeichen(NAVZEICHEN[p.id], 22, 1.7), p.name]);
        }),
        h('button', '.ich', { bei: s(seite, 'ich'), merk: 'ich' }, [B.gesicht(l.gesicht, '.rundbild.g52'), h('span', '', null, l.name)])
      ]),
      h('div', '.rest', null, [
        h('header', '.leiste', null, [
          h('div', '.datum', null, [l.datum, l.uhr ? h('span', '.uhr', null, l.uhr) : null]),
          h('div', '.ort', null, l.ort),
          h('div', '.himmel', null, [B.zeichen(l.zeichen, 19, 1.7), l.wetter]),
          l.zustand.text ? stand(l.zustand) : null,
          h('div', '.rechtsoben', null, [rechts, h('button', '.menuezeichen', { bei: s(seite, 'menue'), beschriftung: t('seite.alle_menue'), merk: 'menue' }, B.zeichen('menue', 22, 1.7))])
        ]),
        inhalt
      ])
    ]);
  }

  B.rahmen = rahmen;

  /** Zustand immer mit Zeichen und Wort, nie nur Farbe. */
  function stand(z) { return h('span', '.stand.art-' + (z.art || 'ohne'), null, [B.zeichen(z.art === 'ok' ? 'ok' : 'warn', 16, 2), z.text]); }
  function kastenkopf(titel, rechts) { return h('div', '.kastenkopf', null, [h('h2', '', null, titel), rechts]); }
  function weiter(text, bei) { return h('button', '.weiter', { bei: bei, merk: text }, [text, B.zeichen('vor', 16, 1.7)]); }
  function paar(name, wert, art) { return h('div', '.paar', null, [h('span', '.name', null, name), h('span', art === 'ok' ? '.wert.gut' : '.wert', null, wert)]); }
  function mensch(m) { return h('div', '.mensch', null, [B.gesicht(m.gesicht, '.rundbild.g36'), h('span', '.name', null, m.name), stand(m)]); }
  function tinte(text, bei, haupt, merk) { return h('button', haupt ? '.tinte.haupt' : '.tinte', { bei: bei, merk: merk || text }, text); }

  function svg(name, eigen) {
    var e = document.createElementNS('http://www.w3.org/2000/svg', name);
    for (var k in eigen) e.setAttribute(k, eigen[k]);
    return e;
  }
  function pfad(punkte) { return punkte.map(function (p, i) { return (i ? 'L' : 'M') + p[0] + ',' + p[1]; }).join(''); }
  function flaeche(breite, hoehe, teile) {
    var e = svg('svg', { viewBox: '0 0 ' + breite + ' ' + hoehe, width: breite, height: hoehe, 'aria-hidden': 'true', class: 'linien' });
    teile.forEach(function (x) { e.appendChild(x); });
    return e;
  }
  function px(x, y) { return { left: x + 'px', top: y + 'px' }; }

  // ---- Expedition ----
  function bergzeichnung(b) {
    var teile = [
      svg('path', { d: pfad(b.offen), fill: 'none', stroke: '#B23A2C', 'stroke-width': 3, 'stroke-dasharray': '7,7' }),
      svg('path', { d: pfad(b.begangen), fill: 'none', stroke: '#B23A2C', 'stroke-width': 4 })
    ];
    b.lager.forEach(function (l) {
      var z = { d: 'M' + (l.x - 10) + ',' + l.y + 'L' + l.x + ',' + (l.y - 17) + 'L' + (l.x + 10) + ',' + l.y + 'Z', fill: l.steht ? '#B23A2C' : '#E0D7C3', stroke: '#23221E', 'stroke-width': 1.6 };
      if (!l.steht) z['stroke-dasharray'] = '3,2.5';
      teile.push(svg('path', z));
    });
    var hier = b.hier.name ? b.hier : null;
    if (hier) teile.push(svg('circle', { cx: hier.x, cy: hier.y, r: 7, fill: '#E8AE5C', stroke: '#23221E', 'stroke-width': 2 }));
    function schild(o) {
      return h('div', '.lagerschild', { stil: px(o.x + o.dx, o.y + o.dy) }, [
        h('div', '', null, [h('strong', '', null, o.name), ' ' + o.hoehe]),
        o.vorrat ? h('div', '', null, o.vorrat) : null,
        o.leute && o.leute.length ? h('div', o.x < 100 ? '.koepfe.darunter' : '.koepfe', null, o.leute.map(function (g) { return B.gesicht(g, '.rundbild.g30'); })) : null
      ]);
    }
    return h('section', '.papier.bergkarte', null, h('div', '.blatt', null, [
      h('div', '.oben', null, [
        h('h2', '', null, b.titel),
        h('span', '.spaeter', null, [b.karte ? null : t('seite.expedition_noch_nicht'), h('button', '.tinte.niedrig', { bei: s('expedition', 'in_3d'), aus: !b.karte, merk: 'in_3d' }, t('seite.alle_in_3d'))])
      ]),
      h('div', '.zeichnungsflaeche', null, [
        h('img', '', { src: 'bild/' + b.bild, alt: '', draggable: 'false' }),
        flaeche(716, 372, teile),
        b.lager.map(schild), schild(b.gipfel),
        hier ? h('div', '.lagerschild.hier', { stil: px(hier.x + 16, hier.y - 11) }, [h('div', '', null, [h('strong', '', null, hier.name), ' ' + hier.hoehe]), h('div', '.koepfe.darunter', null, hier.leute.map(function (g) { return B.gesicht(g, '.rundbild.g30'); }))]) : null
      ])
    ]));
  }

  B.seiten.expedition = function (d) {
    var e = 'expedition';
    function vor(wie) { return s(e, 'vorspulen', { wie: wie }); }
    var jetzt = d.jetzt.length ? d.jetzt.map(function (j, i) {
      return h('div', '.ding', null, [
        h('h3', '', null, j.titel),
        h('div', '.knoepfe', null, j.knoepfe.map(function (k, n) { return tinte(k, s(e, 'jetzt', { nr: j.nr, knopf: n }), i === 0 && n === 0, 'jetzt' + j.nr + '_' + n); }))
      ]);
    }) : h('div', '.ding', null, h('h3', '', null, t('seite.expedition_nichts')));
    return rahmen(e, d.leiste, !d.kann_vorspulen ? null : [
      h('button', '.spulen', { bei: vor('tag'), merk: 'tag' }, t('seite.expedition_tag')),
      h('button', '.spulen', { bei: vor('woche'), merk: 'woche' }, t('seite.expedition_woche')),
      h('button', '.spulen.haupt', { bei: vor('ereignis'), merk: 'ereignis' }, [t('seite.expedition_ereignis'), B.zeichen('vor', 18, 1.7)])
    ], h('main', '.expedition', null, [
      h('section', '.papier.jetzt', null, h('div', '.streifen', null, [h('h2', '', null, t('seite.expedition_jetzt')), jetzt])),
      h('div', '.mitte', null, [
        bergzeichnung(d.berg),
        h('section', '.kasten.team', null, [
          kastenkopf(t('seite.expedition_team')),
          h('div', '.gruppen' + (d.gruppen.length > 2 ? '.viele' : ''), { id: 'gruppen' }, d.gruppen.map(function (g) {
            return h('div', '.gruppe', null, [
              h('div', '.ort', null, g.ort),
              h('div', '.menschen', null, g.leute.map(mensch)),
              !g.morgen ? null : h('div', '.morgen', null, [
                h('span', '', null, [h('span', '.leise', null, t('seite.expedition_morgen')), h('strong', '', null, g.morgen)]),
                B.klein(t('seite.expedition_aendern'), s(e, 'aendern', { gruppe: g.nr }), 'gruppe' + g.nr)
              ])
            ]);
          }))
        ])
      ]),
      h('div', '.unten', null, [
        h('section', '.kasten.wetter', null, [
          kastenkopf(t('seite.expedition_wetter'), h('span', '.leise', null, d.wetterquelle)),
          h('div', '.tage', null, d.wetter.map(function (w) {
            return h('div', w.achtung ? '.tag.achtung' : '.tag', null, [h('span', '', null, w.tag), B.zeichen(w.zeichen, 30, 1.6, w.zeichen === 'klar' ? 'sonne' : ''), h('strong', '', null, w.grad), h('span', '', null, w.wort)]);
          }))
        ]),
        h('section', '.kasten.vorrat', null, [kastenkopf(t('seite.expedition_vorraete'), weiter(t('seite.expedition_alle'), s(e, 'vorraete'))), d.vorraete.map(function (v) { return paar(v.name, v.wert, v.art); })]),
        h('section', '.kasten.vorrat', null, [kastenkopf(t('seite.expedition_plan'), weiter(t('seite.expedition_aendern'), s(e, 'plan'))), d.plan.map(function (v) { return paar(v.name, v.wert); })])
      ])
    ]));
  };

  // ---- Wer macht morgen was ----
  B.seiten.morgen = function (d) {
    var m = 'morgen';
    function aufgaben(liste) {
      return liste.map(function (a) {
        return h('button', '.aufgabe', { bei: s(m, 'aufgabe', { id: a.id }), an: a.an, merk: a.id }, [
          h('span', '.was', null, a.name),
          a.warnung ? h('span', '.dunkelwarnung', null, [B.zeichen('warn', 16, 2), a.warnung]) : null,
          a.zeit ? h('span', '', null, a.zeit) : null
        ]);
      });
    }
    return h('section', '.papier.dialog.breit', { role: 'dialog' }, h('div', '.blatt', null, [
      h('h2', '', null, t('seite.morgen_titel')),
      h('div', '.wer', null, d.leute.map(function (p) {
        return h('button', '.person', { bei: s(m, 'person', { id: p.id }), an: p.an, merk: p.id }, [B.gesicht(p.gesicht, '.rundbild.g38'), p.name, p.zustand ? h('span', '', null, p.zustand) : null]);
      })),
      h('div', '.zwei', null, [
        h('div', '', null, [h('h3', '', null, t('seite.morgen_am_berg')), aufgaben(d.am_berg)]),
        h('div', '', null, [h('h3', '', null, d.lager), aufgaben(d.im_lager)])
      ]),
      h('div', '.ende', null, [
        h('button', '.haken', { bei: s(m, 'ruhig'), role: 'checkbox', 'aria-checked': d.ruhig ? 'true' : 'false', merk: 'ruhig' }, [h('span', '.kaestchen', null, d.ruhig ? B.zeichen('ok', 16, 3) : null), t('seite.morgen_ruhig')]),
        h('span', '.knoepfe', null, [tinte(t('seite.morgen_abbrechen'), s(m, 'schliessen')), tinte(t('seite.morgen_fertig'), s(m, 'fertig'), true)])
      ])
    ]));
  };

  // ---- Planung ----
  B.seiten.planung = function (d) {
    var p = 'planung';
    return rahmen(p, d.leiste, null, h('main', '.planung', null, [
      h('div', '.titel', null, [
        h('button', '.weiter', { bei: s(p, 'zurueck'), merk: 'zurueck' }, [B.zeichen('zurueck', 17, 1.7), d.zurueck]),
        h('h1', '', null, d.titel),
        h('button', '.absagen', { bei: s(p, 'absagen'), merk: 'absagen' }, t('seite.planung_absagen'))
      ]),
      h('div', '.spaltenpaar', null, [
        h('section', '.kasten.plan', null, d.zeilen.map(function (z) {
          return h('div', '.planzeile', null, [
            h('span', '.name', null, z.name),
            z.gesichter.length ? h('span', '.koepfe', null, z.gesichter.map(function (g) { return B.gesicht(g, '.rundbild.g40'); })) : null,
            h('span', '.wert', null, z.wert),
            z.aendern ? h('button', '.klein.fest', { bei: s(p, 'aendern', { id: z.id }), merk: z.id }, t('seite.planung_aendern')) : null
          ]);
        })),
        h('section', '.kasten.vorrat.termine', null, [kastenkopf(t('seite.planung_termine')), d.termine.map(function (v) { return paar(v.name, v.wert); })])
      ])
    ]));
  };

  // ---- Eine Frage: ein Blatt mit höchstens drei Antworten ----
  B.seiten.frage = function (d) {
    return h('section', '.papier.dialog', { role: 'dialog' }, h('div', '.blatt', null, [
      h('div', '.fragekopf', null, [
        d.name ? B.gesicht(d.gesicht, '.rundbild.g60') : null,
        h('div', '', null, [d.name ? h('div', '', null, d.name) : null, h('h2', '', null, d.titel)]),
        h('button', '.kreuz.dunkel', { bei: s('frage', 'schliessen'), beschriftung: t('seite.alle_schliessen') }, B.zeichen('kreuz', 20))
      ]),
      d.gedanke ? h('p', '.hand', null, d.gedanke) : null,
      h('div', '.antworten', null, d.antworten.map(function (a, i) { return h('button', '.moeglich', { bei: s('frage', 'antwort', { nr: i }), merk: 'antwort' + i }, h('span', '.was', null, a)); }))
    ]));
  };

  // ---- Am Berg ----
  var FARBEN = ['3FA84C', '7FC64C', 'C6D63F', 'F4D133', 'F79E28', 'ED6623', 'D33323', '931928', '330C1E', '0F050C'];
  function ansicht(d) {
    if (d.karte) return h('section', '.ansicht', { id: 'ansicht' }, B.platz3d('berg', h('button', '.klein', { bei: s('berg', 'umplanen'), merk: 'umplanen' }, t('seite.alle_umplanen'))));
    var punkt = d.begangen[d.begangen.length - 1], weg = { fill: 'none', 'stroke-linejoin': 'round', 'stroke-linecap': 'round' };
    function strich(punkte, farbe, breite, deckt, stueck) {
      var a = { d: pfad(punkte), stroke: farbe, 'stroke-width': breite, 'stroke-opacity': deckt };
      for (var k in weg) a[k] = weg[k];
      if (stueck) a['stroke-dasharray'] = '9,9';
      return svg('path', a);
    }
    var nacht = d.nacht ? h('div', '.nacht', { stil: { '--x': punkt[0] + 'px', '--y': punkt[1] + 'px' } }) : null;
    // Gibt es von diesem Berg noch keine Karte, steht ein Standbild da
    return h('section', '.ansicht', { id: 'ansicht' }, [
      h('img', '', { src: 'bild/' + d.bild, alt: '', draggable: 'false' }),
      nacht,
      flaeche(833, 816, [
        strich(d.begangen, '#14181B', 8, 0.75), strich(d.begangen, '#FFFFFF', 4.5, 1), strich(d.offen, '#14181B', 6, 0.6, true), strich(d.offen, '#FFFFFF', 3, 1, true),
        svg('circle', { cx: punkt[0], cy: punkt[1], r: 17, fill: '#E8AE5C', 'fill-opacity': 0.35 }),
        svg('circle', { cx: punkt[0], cy: punkt[1], r: 9, fill: '#E8AE5C', stroke: '#14181B', 'stroke-width': 2.5 })
      ]),
      d.schilder.map(function (o) { return h('div', '.ortsschild', { stil: px(o.x, o.y) }, o.name); }),
      h('div', '.legende', null, [
        d.felder ? [
          t('seite.alle_schwierigkeit'),
          h('span', '.farben', null, FARBEN.map(function (f, i) { return h('span', i > 5 ? '.hell' : '', { stil: { background: '#' + f } }, i + 1); })),
          h('span', '.muster', null), t('seite.berg_steinschlag')
        ] : null,
        h('span', '.spaeter', null, [t('seite.berg_noch_nicht'), h('button', '.klein', { aus: true }, t('seite.alle_umplanen'))])
      ])
    ]);
  }

  B.seiten.berg = function (d) {
    var b = 'berg';
    var arten = ['seite.berg_alles', 'seite.berg_gefahr', 'seite.berg_ende'];
    return rahmen(b, d.leiste, h('div', '.umschalter.schmal', { role: 'group' }, arten.map(function (k, i) {
      return h('button', '', { bei: s(b, 'spielweise', { nr: i }), an: i === d.spielweise, merk: 'spiel' + i }, t(k));
    })), h('main', '.amberg', null, [
      ansicht(d),
      h('div', '.szenenspalte', null, [
        h('section', '.papier.szene', null, h('div', '.blatt', null, [
          d.notfall ? h('div', '.notfall', null, [B.zeichen('warn', 19, 2), t('seite.berg_notfall')]) : null,
          h('div', '.inhalt', null, [
            h('h1', '', null, d.titel),
            h('p', '', null, d.text),
            d.zitat.text ? h('div', '.zitat', null, [B.gesicht(d.zitat.gesicht, '.rundbild.g42'), h('p', '.hand', null, d.zitat.text)]) : null,
            h('div', '.antworten', null, d.wahl.map(function (w) {
              return h('button', '.moeglich', { bei: s(b, 'wahl', { nr: w.nr }), aus: !w.geht, merk: 'wahl' + w.nr }, [
                h('span', '.was', null, w.name),
                w.warnung ? h('span', '.dunkelwarnung', null, [B.zeichen('warn', 16, 2), w.warnung]) : null,
                h('span', '', null, w.zeit)
              ]);
            }))
          ])
        ])),
        h('section', '.kasten.seil', null, [
          kastenkopf(t('seite.berg_seilschaft'), weiter(t('seite.berg_rucksaecke'), s(b, 'rucksaecke'))),
          h('div', '.menschen', null, d.leute.map(mensch)),
          paar(t('seite.berg_essen'), d.essen)
        ]),
        h('section', '.kasten.heute', null, [
          kastenkopf(t('seite.berg_heute'), weiter(t('seite.berg_ganze_tour'), s(b, 'ganze_tour'))),
          h('div', '.dinge', null, d.heute.map(function (z) { return h('div', '', null, [h('span', '.uhr', null, z.uhr), h('span', '', null, z.text)]); }))
        ])
      ])
    ]));
  };

  // ---- Ein Blatt zum Nachlesen ----
  B.seiten.blatt = function (d) {
    return h('section', '.papier.dialog.lesen', { role: 'dialog' }, h('div', '.blatt', null, [
      h('div', '.fragekopf', null, [h('div', '', null, h('h2', '', null, d.titel)), h('button', '.kreuz.dunkel', { bei: s('blatt', 'schliessen'), beschriftung: t('seite.alle_schliessen') }, B.zeichen('kreuz', 20))]),
      h('div', '.teile.von-' + d.art, { id: 'blattteile' }, d.teile.map(function (x) {
        return h('div', '.lesestueck', null, [h('h3', '', null, x.titel), x.zeilen.map(function (z) { return h('div', '.lesezeile', null, [h('span', '', null, z.links), h('span', '', null, z.rechts)]); })]);
      }))
    ]));
  };

  // ---- Bericht ----
  B.seiten.bericht = function (d) {
    return [
      B.kopf(t('seite.bericht_titel'), null, 0, s('bericht', 'menue')),
      h('main', '.haupt-links.bericht', null, [
        B.papier('', [d.karte ? h('div', '.bergbild', null, B.platz3d('bericht')) : B.bergbild(d.bild, d.titel), h('div', '.unterschrift', null, [h('h2', '', null, d.titel), h('span', '', null, d.zeit)])]),
        h('section', '.rechts-spalte', null, [
          h('div', d.zeilen.length > 8 ? '.kasten.ergebnis.eng' : '.kasten.ergebnis', null, d.zeilen.map(function (z) {
            return h('div', '.ergebniszeile', null, [h('span', '.name', null, z.name), z.art ? h('span', '.wert', null, stand({ art: z.art, text: z.wert })) : h('span', '.wert', null, z.wert)]);
          })),
          B.fuss(B.gross(t('seite.bericht_nachlesen'), s('bericht', 'nachlesen')), B.gross(t('seite.bericht_neue_tour'), s('bericht', 'neue_tour'), 'haupt'))
        ])
      ])
    ];
  };
})();
