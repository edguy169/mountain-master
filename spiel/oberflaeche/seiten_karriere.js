/* Der World Mode: der gemeinsame Rahmen für alle seine Seiten und die Seiten zu den Leuten (WM-SEITEN Teil C): Climbers, All climbers und das Karriereende.
   Hier steht kein Text und keine Regel. Jede Seite im World Mode baut sich mit B.karriere(name, werte, inhalt) in diesen Rahmen. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;
  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }
  var NAV = { karriere_zuhause: 'haus', karriere_welt: 'berge', karriere_person: 'leute', karriere_vorhaben: 'plan' };

  /** Menü links, Leiste oben mit Datum, Geld und den drei Knöpfen zum Vorspulen, darunter der Inhalt. */
  B.karriere = function (seite, d, inhalt) {
    var k = d.kopf, zuhause = k.lage === 'zuhause';
    function vor(text, art, daten, haupt) { return h('button', haupt ? '.spulen.haupt' : '.spulen', { bei: s(seite, art, daten), aus: !zuhause, merk: 'vor_' + text }, haupt ? [t('seite.alle_wm_' + text), B.zeichen('vor', 18, 1.9)] : t('seite.alle_wm_' + text)); }
    return h('div', '.tour.wm', null, [
      h('nav', '.nav', { 'aria-label': t('seite.alle_nav') }, [
        h('img', '.logo', { src: 'bild/logo.png', alt: t('allgemein.logo'), draggable: 'false' }),
        k.seiten.map(function (p) { return h('button', p.an ? '.navknopf.an' : '.navknopf', { bei: s(seite, 'seite', { id: p.id }), merk: 'nav' + p.id, 'aria-current': p.an ? 'page' : null }, [B.zeichen(NAV[p.id], 22, 1.7), p.name, p.offen ? h('span', '.offenezahl', null, String(p.offen)) : null]); }),
        h('button', '.ich', { bei: s(seite, 'ich'), merk: 'ich' }, [k.gesicht.schluessel ? B.gesicht(k.gesicht, '.rundbild.g52') : null, h('span', '', null, k.name)])
      ]),
      h('div', '.rest', null, [
        h('header', '.leiste', null, [
          h('div', '.datum', null, k.datum), h('div', '.ort', null, k.ort),
          k.geld ? h('div', '.geld', null, [t('seite.alle_wm_geld') + ' ', h('strong', '', null, t('seite.alle_wm_betrag', { betrag: k.geld }))]) : null,
          k.vorbei ? null : h('span', '.stand.art-' + (k.gesund ? 'ok' : 'achtung'), null, [B.zeichen(k.gesund ? 'ok' : 'warn', 16, 2), t(k.gesund ? 'seite.alle_wm_gesund' : 'seite.alle_wm_krank')]),
          h('div', '.rechtsoben', null, [
            k.vorbei ? seite === 'karriere_ende' ? null : h('button', '.spulen.haupt', { bei: s(seite, 'rueckblick'), merk: 'rueckblick' }, [t('seite.alle_wm_rueckblick'), B.zeichen('vor', 18, 1.9)]) : [vor('tag', 'weiter', { tage: 1 }), vor('woche', 'weiter', { tage: 7 }), vor('bis', 'bis_etwas_passiert', {}, true)],
            h('button', '.menuezeichen', { bei: s(seite, 'menue'), beschriftung: t('seite.alle_menue'), merk: 'menue' }, B.zeichen('menue', 22, 1.7))
          ])
        ]),
        k.halte.length || !zuhause && !k.vorbei ? h('div', '.angehalten', null, [B.zeichen('warn', 17, 1.9), h('span', '', null, !zuhause ? t('seite.alle_wm_' + (k.lage === 'berg' ? 'berg' : 'unterwegs')) : k.halte.map(function (x) { return x.text; }).join(' '))]) : null,
        inhalt
      ])
    ]);
  };

  function kasten(titel, rechts, kinder, klasse) { return h('section', '.kasten' + (klasse || ''), null, [h('div', '.kastenkopf', null, [h('h2', '', null, titel), rechts]), kinder]); }
  function weiter(text, bei, merk) { return h('button', '.weiter', { bei: bei, merk: merk }, [text, B.zeichen('vor', 16, 1.7)]); }
  function wert(z) { return h('span', '.wert' + (z.art && z.art !== 'links' ? '.art-' + z.art : ''), null, z.wert); }
  function suchfeld(seite, text, wer) { return B.namensfeld(text, wer, 'suche', function (x) { Bruecke.senden(seite, 'suchen', { text: x }); }); }

  // ---- Solange eine Seite noch nicht gebaut ist, steht wenigstens da, was auf eine Antwort wartet. Wer sie baut, setzt seine eigene darüber ----
  ['karriere_zuhause', 'karriere_welt', 'karriere_vorhaben'].forEach(function (n) {
    B.seiten[n] = function (d) {
      return B.karriere(n, d, h('main', '.wmseite', { id: 'wm_' + n }, (d.fragen || []).map(function (f) {
        return h('section', '.kasten.wmfrage', null, [h('p', '', null, f.text), h('div', '.knoepfe', null, f.antworten.map(function (a, i) { return h('button', '.klein', { bei: s(n, 'antworten', { nr: f.nr, wahl: i }), merk: 'frage' + f.nr + '_' + i }, a); }))]);
      })));
    };
  });

  // ---- Climbers ----
  var P = 'karriere_person';
  function links(d) {
    return h('section', '.kasten.leuteliste', null, [
      suchfeld(P, t('karriere_person.suchen'), d.suche),
      h('div', '.leute', { id: 'leute' }, d.gruppen.map(function (g) {
        return [g.titel ? h('div', '.gruppentitel', null, g.titel) : null, g.leute.map(function (l) {
          return h('button', l.an ? '.einer.an' : '.einer', { bei: s(P, 'person', { id: l.id }), merk: 'einer' + l.id }, [
            l.gesicht ? B.gesicht(l.gesicht, '.rundbild.g36', true) : h('span', '.rundbild.g36.buchstabe', null, l.name.charAt(0)),
            h('span', '', null, [h('strong', '', null, l.name), l.was || l.neu ? h('span', '.was', null, [l.was, l.was && l.neu ? ', ' : '', l.neu ? h('span', '.art-achtung', null, l.neu) : null]) : null])
          ]);
        })];
      })),
      h('div', '.leutefuss', null, weiter(t('karriere_person.alle'), s(P, 'alle'), 'alle'))
    ]);
  }
  function oben(p) {
    return B.papier('.werkopf', [
      p.gesicht.schluessel ? B.gesicht(p.gesicht, '.rundbild.g104') : h('span', '.rundbild.g104.buchstabe', null, p.anfang),
      h('div', '.wertext', null, [
        h('h1', '', null, [p.name, p.stern ? B.zeichen('stern', 24, 1.6) : null]), h('p', '', null, p.unter),
        h('div', '.werwerte', null, p.werte.map(function (w) { return h('div', '', null, [h('span', '', null, w.name), h('strong', '', null, w.wert)]); }))
      ])
    ]);
  }
  function koennen(f) {
    return kasten(t('karriere_person.koennen'), f.kann_erklaeren ? weiter(t(f.erklaert ? 'karriere_person.zahlen_zu' : 'karriere_person.zahlen'), s(P, 'zahlen'), 'zahlen') : h('span', '.leise', null, f.hinweis), [
      h('div', '.koennen' + (f.erklaert ? '.erklaert' : ''), null, f.zeilen.map(function (z) {
        var balken = []; for (var i = 0; i < 10; i++) balken.push(h('i', i < z.balken ? '.voll' : ''));
        return h('div', '.kann', null, [h('span', '.name', null, z.name), z.balken >= 0 ? h('span', '.balken', { 'aria-hidden': 'true' }, balken) : null, h('span', '.wert' + (z.achtung ? '.art-achtung' : ''), null, z.wert)]);
      })),
      f.warnungen.length ? h('div', '.rostet', null, f.warnungen.map(function (w) { return h('div', '.art-achtung', null, [B.zeichen('warn', 16, 1.9), w]); })) : null
    ], '.faehigkasten');
  }
  function rechterKasten(k) {
    return kasten(k.titel, null, [
      k.marken.length ? h('div', '.marken.rund', null, k.marken.map(function (m) { return h('span', m.offen ? '.offen' : '', null, m.text); })) : null,
      k.zeilen.map(function (z) { return h('div', z.art === 'links' ? '.paar.nachlinks' : '.paar', null, [h('span', '.name', null, z.name), wert(z)]); }),
      k.saetze.map(function (x) { return h('p', '', null, x); }),
      k.touren.map(function (x) { return h('div', '.tourzeile', null, [h('span', '.leise', null, x.jahr), h('span', '', null, x.was), h('span', '.leise', null, x.mit ? t('karriere_person.mit', { wer: x.mit }) : '')]); })
    ], '.eng');
  }
  function geschichte(g) {
    var mit = g.zeilen.some(function (z) { return z.mit || z.wie; });
    return h('section', '.kasten.geschichte', null, [
      h('div', '.gzeilen', { id: 'geschichte' }, [h('div', '.gz.oben', null, [h('button', '.sortiert', { bei: s(P, 'umdrehen'), merk: 'umdrehen' }, [t('karriere_person.wann'), B.zeichen(g.auf ? 'oben' : 'unten', 15, 2)]), h('span', '', null, t('karriere_person.was')), h('span', '', null, mit ? t('karriere_person.mit_wem') : ''), h('span', '', null, mit ? t('karriere_person.wie') : ''), h('span')]),
        g.leer ? h('p', '.leise', null, g.leer) : g.zeilen.map(function (z) {
        return h('div', '.gz.' + z.art + (z.mit || z.wie ? '' : '.breit'), null, [h('span', '', null, z.wann), h('span', '.was', null, z.was), z.mit || z.wie ? [h('span', '', null, z.mit), h('span', z.farbe ? '.art-' + z.farbe : '', null, z.wie)] : null, z.nr >= 0 ? h('button', '.klein', { bei: s(P, 'lesen', { nr: z.nr }), merk: 'lesen' + z.nr }, t('karriere_person.lesen')) : h('span')]);
      })])
    ]);
  }
  function tourblatt(x) {
    return B.papier('.tourblatt', [
      h('div', '.tourkopf', null, [h('h2', '', null, x.titel), h('span', '', null, x.zeit), h('button', '.tinte', { bei: s(P, 'lesen', { nr: -1 }), merk: 'zu' }, t('karriere_person.zu'))]),
      h('div', '.tourinhalt', { id: 'tourblatt' }, [
        h('div', '', null, x.zeilen.map(function (z) { return h('div', '.paar', null, [h('span', '', null, z.name), h('strong', '', null, z.wert)]); })),
        h('div', '', null, [h('h3', '', null, t('karriere_person.im_team')), x.leute.map(function (l) { return h('div', '.paar', null, [h('button', '.tintenname', { bei: s(P, 'person', { id: l.id }), merk: 'im_team' + l.id }, l.name), h('span', '', null, l.was)]); })])
      ])
    ]);
  }
  function reden(d) {
    function ding(x) {
      if (x.pfeile) return B.zeile(x, function (id, r) { Bruecke.senden(P, 'zeile_aendern', { zeile: id, richtung: r }); }, null, function (id, nr) { Bruecke.senden(P, 'zeile_waehlen', { zeile: id, nr: nr }); });
      return h('div', '.bitte', null, [
        h('button', '.klein', { bei: s(P, 'tun', { id: x.id }), aus: !x.geht || x.fragt, merk: 'tu_' + x.id }, x.name),
        x.fragt ? h('span', '.nachfrage', null, [h('span', '.art-achtung', null, t('karriere_person.sicher')), h('button', '.klein', { bei: s(P, 'tun', { id: x.id }), merk: 'ja' }, t('karriere_person.ja')), h('button', '.klein', { bei: s(P, 'doch_nicht'), merk: 'nein' }, t('karriere_person.nein'))]) : h('span', x.geht ? '.leise' : '.art-achtung', null, x.hilfe)
      ]);
    }
    return h('div', '.reden', { id: 'reden' }, [
      d.antwort.length ? B.papier('.antwort', d.antwort.map(function (x) { return h('p', '', null, x); })) : null,
      d.reden.map(function (g) { return kasten(g.titel, null, [g.saetze.map(function (x) { return h('p', '', null, x); }), g.dinge.map(ding)], '.eng'); })
    ]);
  }
  B.seiten[P] = function (d) {
    var p = d.person, offen = p.reiter.filter(function (r) { return r.an; })[0].id;
    return B.karriere(P, d, h('main', '.wmseite.climbers', null, [links(d), h('div', '.werseite', null, [
      oben(p),
      h('div', '.reiterzeile', null, [
        h('div', '.reiter.hell', null, p.reiter.map(function (r) { return h('button', '', { an: r.an, bei: s(P, 'reiter', { id: r.id }), merk: 'reiter_' + r.id }, r.name); })),
        offen === 'geschichte' ? h('div', '.reiter.hell', null, d.geschichte.filter.map(function (f) { return h('button', '', { an: f.id === d.geschichte.nur, bei: s(P, 'filtern', { nur: f.id }), merk: 'nur_' + f.id }, f.name); })) : null
      ]),
      offen === 'profil' ? h('div', '.profilspalten' + (d.faehig.zeilen ? '' : '.einspaltig'), null, [d.faehig.zeilen ? koennen(d.faehig) : null, h('div', '.kaesten', { id: 'kaesten' }, d.kaesten.map(rechterKasten))])
        : offen === 'geschichte' ? (d.tour.titel ? tourblatt(d.tour) : geschichte(d.geschichte)) : reden(d)
    ])]));
  };

  // ---- All climbers ----
  var A = 'karriere_alle';
  B.seiten[A] = function (d) {
    function zeile(z) {
      return h('button', z.ich ? '.az.ich' : '.az', { bei: s(A, 'person', { id: z.id }), merk: 'zeile' + z.id }, [h('span', '.leise', null, z.platz), h('span', '.wer', null, [z.name, z.stern ? B.zeichen('stern', 16, 1.8) : null]), h('span', '', null, z.geboren), h('span', '', null, z.land), h('span', '', null, z.bekannt_fuer), h('span', z.farbe === 'ok' ? '.art-ok' : z.farbe ? '.' + z.farbe : '', null, z.jetzt), h('span', '.zahl', null, z.lebenswerk)]);
    }
    var land = d.land;
    return B.karriere(A, d, h('main', '.wmseite.allekletterer', null, [
      h('div', '.alletitel', null, [h('button', '.weiter', { bei: s(A, 'zurueck'), merk: 'zurueck' }, [B.zeichen('zurueck', 18, 1.8), t('karriere_alle.zurueck')]), h('h1', '', null, t('karriere_alle.titel')), suchfeld(A, t('karriere_alle.suchen'), d.suche)]),
      h('div', '.reiterzeile', null, [
        h('div', '.reiter.hell', null, d.filter.map(function (f) { return h('button', '', { an: f.an, bei: s(A, 'filtern', { nur: f.id }), merk: 'nur_' + f.id }, f.name); })),
        h('button', '.klein.landwahl', { bei: function (e) { B.aufklappen(e.currentTarget, land, function (id, nr) { Bruecke.senden(A, 'zeile_waehlen', { zeile: id, nr: nr }); }); }, merk: land.id + '_liste' }, [land.wert, B.zeichen('unten', 16, 2)])
      ]),
      h('section', '.kasten.alletabelle', null, [
        h('div', '.azeilen', { id: 'alle' }, [h('div', '.az.oben', null, [h('span')].concat(d.spalten.map(function (x) { return h('button', x.an ? '.sortiert' : '', { bei: s(A, 'sortieren', { nach: x.id }), merk: 'nach_' + x.id, 'aria-sort': x.an ? (x.auf ? 'ascending' : 'descending') : null }, [x.name, x.an ? B.zeichen(x.auf ? 'oben' : 'unten', 15, 2) : null]); }))),
          d.leute.map(zeile)]),
        d.ich.id ? h('div', '.azunten', null, zeile(d.ich)) : null,
        d.zahl ? h('div', '.blaettern', null, [h('span', '.leise', null, d.zahl), d.vorher || d.nachher ? [h('button', '.klein', { bei: s(A, 'blaettern', { richtung: -1 }), aus: !d.vorher, merk: 'vorige' }, t('karriere_alle.vorige')), h('button', '.klein', { bei: s(A, 'blaettern', { richtung: 1 }), aus: !d.nachher, merk: 'naechste' }, t('karriere_alle.naechste'))] : null]) : null
      ])
    ]));
  };

  // ---- Das Ende einer Karriere ----
  var E = 'karriere_ende';
  B.seiten[E] = function (d) {
    var w = d.wer, x = d.weiter;
    function zeile(z) { return h('div', '.rueckzeile', null, [z.links ? h('span', '.leise', null, z.links) : null, z.id ? h('button', '.weiter', { bei: s(E, 'person', { id: z.id }), merk: 'wer' + z.id }, z.text) : h('span', '.was', null, z.text), z.rechts ? h('span', '.leise.rechts', null, z.rechts) : null]); }
    return B.karriere(E, d, h('main', '.wmseite.karriereende', null, [
      B.papier('.werkopf', [B.gesicht(w.gesicht, '.rundbild.g104'), h('div', '.wertext', null, [h('h1', '', null, [w.name, w.stern ? B.zeichen('stern', 24, 1.6) : null]), h('p', '', null, w.unter), h('p', '.schluss', null, w.schluss)])]),
      d.danach.offen ? kasten(t('karriere_ende.danach'), null, h('div', '.danachzeilen', { id: 'danach' }, d.danach.zeilen.map(function (z) { return h('div', '.rueckzeile', null, [h('span', '.leise', null, z.tag), h('span', '.was', null, z.text)]); })), '.danach')
        : h('div', '.rueckblick', { id: 'rueckblick' }, [
          d.zahlen.length ? h('section', '.kasten.endzahlen', null, d.zahlen.map(function (z) { return h('div', '', null, [h('span', '', null, z.name), h('strong', '', null, z.wert)]); })) : null,
          h('div', '.endkaesten', null, d.kaesten.map(function (k) { return kasten(k.titel, null, k.zeilen.map(zeile), '.eng'); }))
        ]),
      h('div', '.endwahl', null, x.beendet ? [
        d.danach.geht ? B.gross(t(d.danach.offen ? 'karriere_ende.danach_zu' : 'karriere_ende.danach'), s(E, 'danach'), '', null, 'danach') : null, B.gross(t('karriere_ende.start'), s(E, 'start'), 'haupt', null, 'start')
      ] : x.fragt ? [h('span', '.grund', null, t('karriere_ende.fragt')), B.gross(t('karriere_ende.nein'), s(E, 'doch_nicht'), '', null, 'nein'), B.gross(t('karriere_ende.ja'), s(E, 'beenden'), '', null, 'ja')] : [
        B.gross(t('karriere_ende.beenden'), s(E, 'beenden'), '', null, 'beenden'), x.kinder.map(function (k) { return B.gross(k.name, s(E, 'kind', { nr: k.nr }), '', null, 'kind' + k.nr); }), B.gross(t('karriere_ende.neu'), s(E, 'neu'), 'haupt', null, 'neu')
      ])
    ]));
  };
})();
