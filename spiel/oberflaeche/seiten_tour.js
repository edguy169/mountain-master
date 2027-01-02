/* Die Seiten auf Tour (S6.2): Expedition, Wer macht morgen was, Planung, eine Frage, Am Berg mit Notfall, ein Blatt zum Nachlesen und der Bericht.
   Jede Funktion bekommt die fertigen Werte vom Kern und gibt Elemente zurück. Klicks gehen nur als Auswahl an den Kern. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;

  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }

  // ---- Rahmen: links das Menü, oben die Leiste ----
  var NAVZEICHEN = { abenteuer: 'plan', berg: 'tour', expedition: 'zelt', planung: 'plan' };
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
  function mensch(m) { return h('div', '.mensch', null, [B.gesicht(m.gesicht, '.rundbild.g36'), h('div', '.wort', null, [h('span', '.name', null, m.name), stand(m)])]); }
  B.mensch = mensch;
  function tinte(text, bei, haupt, merk) { return h('button', haupt ? '.tinte.haupt' : '.tinte', { bei: bei, merk: merk || text }, text); }

  var svg = B.svg, pfad = B.pfad;
  function px(x, y) { return { left: x + 'px', top: y + 'px' }; }

  // ---- Expedition ----
  /** Ist das Blatt niedriger als die Zeichnung, wird sie kleiner, statt oben abgeschnitten zu sein. */
  function passt(karte) {
    var blatt = karte.querySelector('.blatt'), z = karte.querySelector('.zeichnungsflaeche');
    var kopf = karte.querySelector('.oben');
    // Über der Zeichnung bleibt Platz für die Überschrift, sonst stünde der Gipfel mitten darin (FIX-14, Punkt 104)
    function messe() { var m = Math.min(1, (blatt.clientHeight - kopf.offsetHeight - 22) / 372); z.style.transform = m < 1 ? 'scale(' + Math.max(.1, m) + ')' : ''; }
    var o = new ResizeObserver(messe); o.observe(blatt); o.observe(kopf);
    return karte;
  }
  /** Die Wand von vorn: Licht und Schatten aus der Karte, die Linie hinauf, Bänder und Schlafplätze mit Namen. */
  function wandzeichnung(b) {
    var w = b.wand, zeilen = w.toene.length / w.spalten, bild = document.createElement('canvas'); bild.width = w.spalten; bild.height = zeilen; bild.className = 'relief';
    var z = bild.getContext('2d'), daten = z.createImageData(w.spalten, zeilen);
    for (var i = 0; i < w.toene.length; i++) { var n = +w.toene[i] / 9; daten.data[4 * i] = 146 + n * 72; daten.data[4 * i + 1] = 134 + n * 70; daten.data[4 * i + 2] = 112 + n * 66; daten.data[4 * i + 3] = 255; }
    z.putImageData(daten, 0, 0);
    bild.style.clipPath = 'polygon(' + [[0, 372]].concat([[0, w.umriss[0][1]]], w.umriss, [[716, w.umriss[w.umriss.length - 1][1]], [716, 372]]).map(function (p) { return (p[0] / 7.16).toFixed(2) + '% ' + (p[1] / 3.72).toFixed(2) + '%'; }).join(',') + ')';
    function feld(breite, hoehe, teile, k) { var e = svg('svg', { viewBox: '0 0 ' + breite + ' ' + hoehe, 'aria-hidden': 'true', class: k }); teile.forEach(function (x) { e.appendChild(x); }); return e; }
    var teile = [svg('path', { d: pfad(w.umriss), class: 'wandkante' })], hier = w.hier.hoehe ? w.hier : null;
    if (w.seile.length > 1) teile.push(svg('path', { d: pfad(w.seile), class: 'wandseil' }));
    if (w.seile_neu && w.seile_neu.length > 1) teile.push(svg('path', { d: pfad(w.seile_neu), class: 'wandseilneu' }));
    if (w.offen.length > 1) teile.push(svg('path', { d: pfad(w.offen), class: 'berglinie-offen' }));
    if (w.fertig.length > 1) teile.push(svg('path', { d: pfad(w.fertig), class: 'berglinie' }));
    w.plaetze.forEach(function (p) {
      if (p.art !== 'ziel') teile.push(svg('path', { d: 'M' + (p.x - 11) + ',' + p.y + 'h22', class: 'wandband ' + p.art }));
      teile.push(svg('path', { d: 'M' + (p.x - 16) + ',' + p.y + 'L' + (p.x - 34) + ',' + p.schild + 'H252', class: 'wandstrich' }));
    });
    if (hier) teile.push(svg('circle', { cx: hier.x, cy: hier.y, r: 7, class: 'hier' }));
    function koepfe(l) { return l.length ? h('span', '.koepfe', null, l.map(function (g) { return B.gesicht(g, '.rundbild.g30'); })) : null; }
    return passt(h('section', '.papier.bergkarte.wand', null, h('div', '.blatt', null, [
      h('div', '.oben', null, [h('h2', '', null, b.titel), h('span', '.spaeter', null, h('button', '.tinte.niedrig', { bei: s('expedition', 'in_3d'), aus: !b.karte, merk: 'in_3d' }, t('seite.alle_in_3d')))]),
      h('div', '.zeichnungsflaeche', null, [
        bild, feld(716, 372, teile, 'linien'),
        w.plaetze.map(function (p) { return h(p.feld > 0 ? 'button' : 'div', '.wandschild.' + p.art + (p.feld > 0 ? '.waehlbar' : ''), { bei: p.feld > 0 ? s('expedition', 'lagerplatz', { feld: p.feld }) : null, stil: { right: '468px', top: p.schild + 'px' } }, [koepfe(p.leute), h('span', '', null, [h('strong', '', null, p.name), ' ' + p.hoehe, p.stand ? h('span', '.vorrat', null, p.stand) : null])]); }),
        hier ? h('div', '.lagerschild.hier', { stil: { left: (hier.x + 16) + 'px', top: Math.min(hier.y - 10, 332) + 'px' } }, [koepfe(hier.leute), h('span', '', null, h('strong', '', null, hier.hoehe))]) : null,
        w.seile.length > 1 ? h('div', '.wandzeichen', null, [feld(34, 10, [svg('path', { d: 'M4,5H30', class: 'wandseil' }), svg('path', { d: 'M4,5H30', class: 'berglinie' })], 'probe'), w.seil_ende && w.seil_ende.text ? w.seil_ende.text : t('seite.expedition_seile')]) : null
      ])
    ])));
  }
  function bergzeichnung(b) {
    if (b.wand) return wandzeichnung(b);
    var teile = [svg('path', { d: pfad(b.offen), class: 'berglinie-offen' }), svg('path', { d: pfad(b.begangen), class: 'berglinie' })];
    b.lager.forEach(function (l) { if (l.frei) { teile.push(svg('circle', { cx: l.x, cy: l.y, r: 5, class: 'zelt-geplant' })); return; } teile.push(svg('path', { d: 'M' + (l.x - 10) + ',' + l.y + 'L' + l.x + ',' + (l.y - 17) + 'L' + (l.x + 10) + ',' + l.y + 'Z', class: l.steht ? 'zelt' : 'zelt-geplant' })); });
    var hier = b.hier.hoehe ? b.hier : null;
    if (hier) teile.push(svg('circle', { cx: hier.x, cy: hier.y, r: 7, class: 'hier' }));
    // Schilder stehen links über der Linie, dort ist Himmel
    function schild(o) {
      return h(o.feld > 0 ? 'button' : 'div', '.lagerschild' + (o.feld > 0 ? '.waehlbar' : '') + (o.frei ? '.frei' : ''), { bei: o.feld > 0 ? s('expedition', 'lagerplatz', { feld: o.feld }) : null, stil: { right: (716 - o.rand) + 'px', maxWidth: Math.max(150, o.rand + 20) + 'px', top: (o.schild - 6) + 'px', transform: 'translateY(-50%)' } }, [
        o.leute && o.leute.length ? h('span', '.koepfe', null, o.leute.map(function (g) { return B.gesicht(g, '.rundbild.g30'); })) : null,
        h('span', '', null, [h('strong', '', null, o.name), ' ' + o.hoehe, o.vorrat ? h('span', '.vorrat', null, o.vorrat) : null])
      ]);
    }
    return passt(h('section', '.papier.bergkarte', null, h('div', '.blatt', null, [
      h('div', '.oben', null, [h('h2', '', null, b.titel), h('span', '.spaeter', null, h('button', '.tinte.niedrig', { bei: s('expedition', 'in_3d'), aus: !b.karte, merk: 'in_3d' }, t('seite.alle_in_3d')))]),
      h('div', '.zeichnungsflaeche', null, [
        B.umriss(b.begangen.concat(b.offen.slice(1)), 716, 372, teile), b.lager.map(schild), schild(b.gipfel),
        hier ? h('div', '.lagerschild.hier', { stil: hier.x > 500 ? { right: (716 - hier.x + 16) + 'px', top: Math.min(hier.y + 6, 332) + 'px' } : { left: (hier.x + 16) + 'px', top: Math.min(hier.y + 6, 332) + 'px' } }, [h('span', '.koepfe', null, hier.leute.map(function (g) { return B.gesicht(g, '.rundbild.g30'); })), h('span', '', null, h('strong', '', null, hier.hoehe))]) : null
      ])
    ])));
  }

  // Schmerztablette und Aufputschmittel, am Berg und im Lager (FIX-15, F01)
  function tabletten(seite, d) {
    return d.tabletten && d.tabletten.length ? h('div', '.antworten.tabletten', null, d.tabletten.map(function (m) {
      return h('button', '.moeglich', { bei: s(seite, 'tablette', { id: m.id }), merk: 'tablette_' + m.id }, [h('span', '.was', null, m.name), m.warnung ? h('span', '.dunkelwarnung', null, [B.zeichen('warn', 16, 2), m.warnung]) : null]);
    })) : null;
  }

  B.seiten.expedition = function (d) {
    var e = 'expedition', eine = d.gruppen.length === 1 && d.gruppen[0].morgen && d.gruppen[0].aendern !== false ? d.gruppen[0] : null;      // gibt es nur eine Gruppe, steht ihr Knopf oben, unten wäre er oft abgeschnitten (FIX-14, Punkt 101)
    function vor(wie) { return s(e, 'vorspulen', { wie: wie }); }
    var jetzt = d.jetzt.length ? d.jetzt.map(function (j, i) {
      return h('div', '.ding', null, [
        h('h3', '', null, j.titel),
        j.grund ? h('p', '.grund', null, j.grund) : null,
        h('div', '.knoepfe', null, j.knoepfe.map(function (k, n) { return tinte(k, s(e, 'jetzt', { nr: j.nr, knopf: n }), i === 0 && n === 0, 'jetzt' + j.nr + '_' + n); }))
      ]);
    }) : null;
    return rahmen(e, d.leiste, !d.kann_vorspulen ? null : d.abstieg ? h('button', '.spulen.haupt', { bei: vor('ereignis'), merk: 'ereignis' }, [t('seite.expedition_hinunter'), B.zeichen('vor', 18, 1.7)]) : [
      h('button', '.spulen', { bei: vor('tag'), merk: 'tag' }, t('seite.expedition_tag')),
      h('button', '.spulen', { bei: vor('woche'), merk: 'woche' }, t('seite.expedition_woche')),
      h('button', '.spulen.haupt', { bei: vor('ereignis'), merk: 'ereignis' }, [t('seite.expedition_ereignis'), B.zeichen('vor', 18, 1.7)])
    ], h('main', '.expedition', null, [
      h('section', '.papier.jetzt', null, h('div', '.streifen', null, [h('h2', '', null, t('seite.expedition_jetzt')), jetzt, !(d.abend && d.abend.length) && !d.heute ? null : h('div', '.seitlich', { id: 'seitlich' }, [
        d.abend && d.abend.length ? h('div', '.abend', null, [h('h3', '', null, t('seite.expedition_abend'))].concat(d.abend.map(function (z) { return h('p', '', null, z); }))) : null,
        d.heute ? h('p', '.hand', null, d.heute) : null])])),
      h('div', '.mitte', null, [
        bergzeichnung(d.berg),
        h('section', '.kasten.team', null, [
          kastenkopf(t('seite.expedition_team'), h('span', '.knoepfe', null, [
            d.einteilen.length ? h('div', '.umschalter.schmal.winzig', { role: 'group' }, d.einteilen.map(function (x, i) { return h('button', '', { bei: x.an ? null : s(e, 'einteilen'), an: x.an, merk: 'einteilen' + i }, x.name); })) : null,
            eine ? B.klein(t('seite.expedition_aendern'), s(e, 'aendern', { gruppe: eine.nr }), 'gruppe' + eine.nr) : null])),
          h('div', '.gruppen' + (d.gruppen.length > 2 || d.gruppen.reduce(function (n, g) { return n + g.leute.length; }, 0) > 6 ? '.viele' : ''), { id: 'gruppen' }, d.gruppen.map(function (g) {
            return h('div', '.gruppe', null, [
              h('div', '.ort', null, g.ort),
              h('div', '.menschen', null, g.leute.map(mensch)),
              g.traeger ? h('div', '.leise', null, g.traeger) : null,
              !g.morgen ? null : h('div', '.morgen', null, [
                h('span', '', null, [h('span', '.leise', null, t('seite.expedition_morgen')), h('strong', '', null, g.morgen)]),
                g.aendern === false || eine ? null : B.klein(t('seite.expedition_aendern'), s(e, 'aendern', { gruppe: g.nr }), 'gruppe' + g.nr)
              ])
            ]);
          })),
          d.andere.length ? h('div', '.andere', null, d.andere.map(function (a) { return paar(a.name, a.wert); })) : null
        ])
      ]),
      h('div', '.unten', null, [
        h('section', '.kasten.wetter', null, [
          kastenkopf(t('seite.expedition_wetter'), h('span', '.leise', null, d.wetterquelle)),
          h('div', '.tage', null, d.wetter.map(function (w) {
            return h('div', w.achtung ? '.tag.achtung' : '.tag', null, [h('span', '', null, w.tag), B.zeichen(w.zeichen, 30, 1.6, w.zeichen === 'klar' ? 'sonne' : ''), h('span', '', null, w.wort)]);
          }))
        ]),
        h('section', '.kasten.vorrat', null, [kastenkopf(t('seite.expedition_vorraete'), weiter(t('seite.expedition_alle'), s(e, 'vorraete'))), d.vorraete.map(function (v) { return paar(v.name, v.wert, v.art); }), tabletten(e, d)]),
        h('section', '.kasten.vorrat', null, [kastenkopf(t('seite.expedition_plan'), weiter(t('seite.expedition_aendern'), s(e, 'plan'))), d.ablauf.map(function (v) { return h('div', '.ablauf' + (v.stand ? '.' + v.stand : ''), null, [h('i'), h('span', '', null, v.name), h('strong', '', null, v.wert)]); }), d.ablauf.length && d.plan.length === 2 ? paar(d.plan[0].name + ' ' + d.plan[0].wert, d.plan[1].name + ' ' + d.plan[1].wert) : d.plan.map(function (v) { return paar(v.name, v.wert); })])
      ])
    ]));
  };

  // ---- Wer macht morgen was ----
  B.seiten.morgen = function (d) {
    var m = 'morgen';
    function aufgaben(liste) {
      return liste.map(function (a) {
        return h('button', '.aufgabe', { bei: s(m, 'aufgabe', { id: a.id }), an: a.an, merk: a.id, aus: !!a.grund }, [
          h('span', '.was', null, a.name),
          a.warnung ? h('span', '.dunkelwarnung', null, [B.zeichen('warn', 16, 2), a.warnung]) : null,
          a.zeit ? h('span', '', null, a.zeit) : null,
          a.grund ? h('span', '', null, a.grund) : null
        ]);
      });
    }
    return h('section', '.papier.dialog.breit', { role: 'dialog' }, h('div', '.blatt', null, [
      h('h2', '', null, t('seite.morgen_titel')),
      h('div', '.wer', { id: 'morgenwer' }, d.leute.map(function (p) {
        return h('button', '.person', { bei: s(m, 'person', { id: p.id }), an: p.an, merk: p.id }, [B.gesicht(p.gesicht, '.rundbild.g38'), p.name, p.zustand ? h('span', '', null, p.zustand) : null]);
      })),
      h('div', '.zwei', { id: 'morgenwas' }, [
        h('div', '', null, [h('h3', '', null, t('seite.morgen_am_berg')), d.am_berg.length ? aufgaben(d.am_berg) : h('p', '', null, t('seite.morgen_am_berg_leer'))]),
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
        d.kann_absagen ? h('button', '.absagen', { bei: s(p, 'absagen'), merk: 'absagen' }, t('seite.planung_absagen')) : null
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

  // ---- Rollen im Team ----
  B.seiten.rollen = function (d) {
    var r = 'rollen';
    return h('section', '.papier.dialog.rollen', { role: 'dialog' }, h('div', '.blatt', null, [
      h('div', '.fragekopf', null, [h('h2', '', null, t('seite.rollen_titel')), h('button', '.kreuz.dunkel', { bei: s(r, 'schliessen'), beschriftung: t('seite.alle_schliessen') }, B.zeichen('kreuz', 20))]),
      d.zeilen.map(function (z) {
        function pfeil(richtung) { return B.pfeil(richtung, z.name, function (n) { Bruecke.senden(r, 'zeile_aendern', { zeile: z.id, richtung: n }); }, z.id, !z.frei); }
        return h('div', '.zeile', null, [h('span', '.name', null, z.name), pfeil(-1), h('span', '.wert', null, [B.gesicht(z.gesicht, '.rundbild.g36'), z.wert]), pfeil(1)]);
      }),
      h('div', '.ende', null, [d.kann_aendern ? tinte(t('seite.rollen_vorschlagen'), s(r, 'vorschlagen'), false, 'vorschlagen') : h('span'), tinte(t('seite.rollen_fertig'), s(r, 'schliessen'), true, 'fertig')])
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
      d.gruende.length ? h('div', '.gruende', { id: 'gruende' }, d.gruende.map(function (g) { return h('p', '', null, g); })) : null,
      h('div', '.antworten', null, d.antworten.map(function (a, i) { return h('button', '.moeglich', { bei: s('frage', 'antwort', { nr: i }), merk: 'antwort' + i }, h('span', '.was', null, a)); }))
    ]));
  };

  // ---- Am Berg ----
  B.seiten.berg = function (d) {
    var b = 'berg';
    var arten = ['seite.berg_alles', 'seite.berg_gefahr', 'seite.berg_ende'];
    return rahmen(b, d.leiste, h('div', '.umschalter.schmal', { role: 'group' }, arten.map(function (k, i) {
      return h('button', '', { bei: s(b, 'spielweise', { nr: i }), an: i === d.spielweise, merk: 'spiel' + i }, t(k));
    })), h('main', '.amberg', null, [
      h('section', '.ansicht', { id: 'ansicht' }, B.platz3d('berg', d.umplanen || d.hinunter ? h('button', '.klein', { bei: s('berg', 'umplanen'), merk: 'umplanen' }, t(d.hinunter ? 'seite.berg_hinunter' : 'seite.alle_umplanen')) : h('span'))),
      h('div', '.szenenspalte', { id: 'szene ' + d.leiste.datum + d.leiste.uhr + d.titel }, [
        h('section', '.papier.szene', null, h('div', '.blatt', null, [
          d.notfall ? h('div', '.notfall', null, [B.zeichen('warn', 19, 2), t('seite.berg_notfall')]) : null,
          d.ziel ? h('div', '.einsatzziel', null, [h('span', '', null, d.ziel), d.abbrechen ? h('button', '.klein', { bei: s(b, 'einsatz_abbrechen'), merk: 'einsatz_abbrechen' }, t('seite.berg_abbrechen')) : null]) : null,
          h('div', '.inhalt', null, [
            h('h1', '', null, d.titel),
            h('p', '', null, d.text),
            d.zitate.map(function (z) { return h('div', '.zitat', null, [B.gesicht(z.gesicht, '.rundbild.g42'), h('p', '.hand', null, z.text)]); }),
            d.auftrag ? h('p', '.bisziel', null, d.auftrag) : null,
            d.bis_ziel ? h('p', '.bisziel', null, d.bis_ziel) : null,
            (d.hinweise || []).map(function (x) { return h('p', '.bisziel', null, x); }),
            d.vorn && d.vorn.length ? h('div', '.abstandwahl', null, [h('span', '', null, t('seite.berg_vorn')), h('div', '.umschalter.schmal.papierwahl', { role: 'group' }, d.vorn.map(function (a, i) {
              return h('button', '', { bei: a.geht ? s(b, 'vorn', { nr: i }) : null, an: a.an, aus: !a.geht, merk: 'vorn' + i }, a.name);
            })), d.vorn.filter(function (a) { return a.nicht; }).map(function (a) { return h('p', '.bisziel', null, a.nicht); })]) : null,
            d.sicherung && d.sicherung.length ? h('div', '.abstandwahl', null, [h('span', '', null, t('seite.berg_seil')), h('div', '.umschalter.schmal.papierwahl', { role: 'group' }, d.sicherung.map(function (a, i) {
              return h('button', '', { bei: a.geht ? s(b, 'sicherung', { nr: i }) : null, an: a.an, aus: !a.geht, merk: 'sicherung' + i }, a.name);
            }))]) : null,
            d.tempo && d.tempo.length ? h('div', '.abstandwahl', null, [h('span', '', null, t('seite.plan_tempo')), h('div', '.umschalter.schmal.papierwahl', { role: 'group' }, d.tempo.map(function (a) {
              return h('button', '', { bei: s(b, 'tempo', { nr: a.nr }), an: a.an, merk: 'tempo' + a.nr }, a.name);
            }))]) : null,
            d.abstand && d.abstand.length ? h('div', '.abstandwahl', null, [h('span', '', null, t('seite.berg_abstand')), h('div', '.umschalter.schmal.papierwahl', { role: 'group' }, d.abstand.map(function (a, i) {
              return h('button', '', { bei: s(b, 'abstand', { nr: i }), an: a.an, merk: 'abstand' + i }, a.name);
            }))]) : null,
            h('div', '.antworten', null, d.wahl.map(function (w) {
              return h('button', '.moeglich', { bei: s(b, 'wahl', { nr: w.nr }), aus: !w.geht, merk: 'wahl' + w.nr }, [
                h('span', '.was', null, w.name),
                w.zeit ? h('span', '.zeit', null, w.zeit) : null,
                w.meinung ? h('span', w.art ? '.dunkelwarnung' : '.meint', null, [w.art ? B.zeichen('warn', 16, 2) : null, w.meinung]) : null
              ]);
            })),
            tabletten('berg', d)
          ])
        ])),
        h('section', '.kasten.seil', null, [
          kastenkopf(t('seite.berg_seilschaft'), weiter(t('seite.berg_rucksaecke'), s(b, 'rucksaecke'))),
          h('div', '.menschen', null, d.leute.map(mensch)),
          d.essen ? paar(t('seite.berg_essen'), d.essen) : null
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
      h('div', '.teile.von-' + d.art, { id: 'blattteile' }, !d.teile.length ? h('p', '', null, t('seite.blatt_leer')) : d.teile.map(function (x) {
        return h('div', '.lesestueck', null, [h('h3', '', null, x.titel), x.zeilen.map(function (z) { return h('div', '.lesezeile', null, [h('span', '', null, z.links), h('span', '', null, z.rechts)]); })]);
      }))
    ]));
  };

  // ---- Bericht ----
  B.seiten.bericht = function (d) {
    // Mehrere Ziele: oben steht je Ziel eine Zeile, ein Druck darauf springt hin (FIX-14, Punkt 95)
    var ziele = []; d.zeilen.forEach(function (z, i) { if (z.art === 'ziel') ziele.push({ nr: z.name, wo: z.wert, wie: (d.zeilen[i + 1] || {}).wert, merk: 'ziel' + i }); });
    function springe(merk) { return function () { var l = document.getElementById('ergebnis'), e = l.querySelector('[data-merk="' + merk + '"]'); l.scrollTop = e.offsetTop - l.offsetTop - 12; }; }
    return [
      B.kopf(t('seite.bericht_titel'), null, 0, s('bericht', 'menue')),
      h('main', '.haupt-links.bericht', null, [
        B.papier('', [d.abenteuer ? B.relief(d.relief) : h('div', '.bergbild', null, B.platz3d('bericht')), h('div', '.unterschrift', null, [h('h2', '', null, d.titel), h('span', '', null, d.zeit)])]),
        h('section', '.rechts-spalte', null, [
          d.danach && d.danach.offen ? h('div', '.kasten.danach', { id: 'danach' }, [h('h2', '', null, t('seite.bericht_danach'))].concat(d.danach.zeilen.map(function (z) { return h('div', '.danachzeile', null, [h('span', '.name', null, z.name), h('span', '.wert', null, z.wert)]); })))
          : [ziele.length > 1 ? h('div', '.kasten.ziele', null, ziele.map(function (z) { return h('button', '.route', { bei: springe(z.merk), merk: 'zu_' + z.merk }, [h('span', '', null, [h('strong', '', null, z.nr), h('span', '.leise', null, z.wo)]), h('span', '.kann', null, z.wie)]); })) : null, h('div', d.zeilen.length > 8 ? '.kasten.ergebnis.eng' : '.kasten.ergebnis', { id: 'ergebnis' }, d.zeilen.map(function (z, i) {
            if (z.art === 'ziel') return h('div', '.zieltitel', { merk: 'ziel' + i }, [h('strong', '', null, z.name), h('span', '', null, z.wert)]);
            return h('div', '.ergebniszeile', null, [h('span', '.name', null, i && d.zeilen[i - 1].name === z.name ? '' : z.name), z.art ? h('span', '.wert', null, stand({ art: z.art, text: z.wert })) : h('span', '.wert', null, z.wert)]);
          }))],
          d.taufe && d.taufe.frage ? h('div', '.kasten.taufe', null, [h('h2', '', null, d.taufe.frage),
            h('div', '.taufnamen', null, [d.taufe.vorschlaege.map(function (n, i) { return h('button', '.klein', { bei: s('bericht', 'name_schreiben', { name: n }), an: n === d.taufe.name, merk: 'taufe' + i }, n); }), h('button', '.wuerfelknopf', { bei: s('bericht', 'name_wuerfeln'), beschriftung: t('seite.alle_wuerfel'), merk: 'taufwuerfel' }, B.zeichen('wuerfel', 26))]),
            B.namensfeld(t('seite.bericht_name'), d.taufe.name, 'taufname', function (n) { Bruecke.senden('bericht', 'name_schreiben', { name: n }); }),
            d.taufe.hinweis ? h('p', '.grund', null, d.taufe.hinweis) : null]) : null,
          d.nochmal && d.nochmal.length ? h('div', '.kasten.nochmal', null, [h('h2', '', null, t('seite.bericht_nochmal'))].concat(d.nochmal.map(function (x) { return h('button', '.klein', { bei: s('bericht', 'nochmal', { nr: x.nr }), merk: 'nochmal' + x.nr }, x.name); }))) : null,
          d.danach && d.danach.geht ? B.gross(t(d.danach.offen ? 'seite.bericht_ergebnis' : 'seite.bericht_danach'), s('bericht', 'danach'), 'breit') : null,
          B.fuss(B.gross(t('seite.bericht_nachlesen'), s('bericht', 'nachlesen')), B.gross(t(d.geschichte ? 'seite.alle_weiter' : d.abenteuer ? 'seite.bericht_neues_abenteuer' : 'seite.bericht_neue_tour'), s('bericht', 'neue_tour'), 'haupt'))
        ])
      ])
    ];
  };
})();
