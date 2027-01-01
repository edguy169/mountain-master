/* Die zwei Seiten rund um den Berg in 3D (S6.3): die bekannten Routen und eine eigene Linie. Die Ansicht selbst steht in berg3d.js.
   Jede Funktion bekommt die fertigen Werte vom Kern und gibt Elemente zurück. Klicks gehen nur als Auswahl an den Kern. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;
  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }

  /** Platz für die 3D-Ansicht. Ist das Programm dafür noch nicht da, fragt es selbst nach, sobald es da ist. */
  B.platz3d = function (seite, ecke) { return window.Berg3D ? window.Berg3D.stelle(seite, ecke) : h('div', '.berg3d.berg3d-wartet'); };

  function paar(z) {
    if (!z.wert) return h('div', '.paar', null, h('span', '.art-' + (z.art || 'ohne'), null, z.name));
    return h('div', '.paar', null, [h('span', '.name', null, z.name), h('span', z.art ? '.wert.art-' + z.art : '.wert', null, z.wert)]);
  }
  function kastenkopf(titel, rechts) { return h('div', '.kastenkopf', null, [h('h2', '', null, titel), rechts ? h('span', '.leise', null, rechts) : null]); }
  function tinte(text, bei, art, aus, merk) { return h('button', '.tinte' + (art || ''), { bei: bei, aus: aus, merk: merk || text }, text); }

  /** Rahmen beider Seiten: vor der Tour mit der Kopfzeile, auf Tour mit dem Menü links */
  function rahmen(seite, d, zurueck, titel, hinweis, spalte) {
    var inhalt = h('main', '.bergplan', null, [h('div', '.linkespalte', null, [
      h('div', '.titel', null, [h('button', '.weiter', { bei: s(seite, 'zurueck'), merk: 'zurueck' }, [B.zeichen('zurueck', 17, 1.7), zurueck]), h('h1', '', null, titel), hinweis ? h('span', '.leise', null, hinweis) : null]),
      h('section', '.bergfeld', null, d.kaputt ? h('div', '.kartelaedt', null, t('seite.alle_3d_kaputt')) : B.platz3d(seite))
    ]), h('div', '.rechtespalte', null, spalte)]);
    if (d.leiste.seiten) return B.rahmen(seite, d.leiste, null, inhalt);
    if (d.karriere) return [B.kopf(t('seite.alle_nav_planung'), null, 0, s(seite, 'menue')), inhalt];
    return [B.kopf(t('seite.alle_tour_titel'), [t('seite.alle_tour_1'), t('seite.alle_tour_2'), t('seite.alle_tour_3')], 0, s(seite, 'menue')), inhalt];
  }

  B.seiten.route = function (d) {
    var r = 'route', aufTour = !!d.leiste.seiten;
    return rahmen(r, d, t(aufTour ? 'seite.alle_nav_expedition' : d.karriere ? 'allgemein.zurueck' : 'seite.alle_tour_1'), d.titel, '', [
      h('section', '.kasten.routen', null, [
        kastenkopf(t('seite.route_bekannt'), d.routen.length || ''),
        h('div', '.liste', { id: 'routen' }, d.routen.length || d.laedt ? d.routen.map(function (x) {
          return h('button', '.route', { bei: s(r, 'waehlen', { id: x.id }), an: x.an, merk: x.id }, [h('span', '', null, [h('strong', '', null, x.name), x.jahr ? h('span', '.leise', null, x.jahr) : null]), h('span', '.kann.art-' + (x.art || 'ohne'), null, x.kann)]);
        }) : h('p', '.leise', null, t('seite.route_keine'))),
        d.angaben.length ? h('div', '.angaben', null, d.angaben.map(paar)) : null,
        d.planen ? h('button', '.gross.blau', { bei: s(r, 'planen'), merk: 'planen' }, h('span', '.kurz', { 'data-frei': '' }, d.planen)) : null
      ]),
      h('section', '.papier.neueroute', null, h('div', '.blatt', null, [
        h('h2', '', null, t('seite.route_neu')),
        h('div', '.zweiknoepfe', null, [tinte(t('seite.route_zeichnen'), s(r, 'zeichnen'), '.haupt', false, 'zeichnen'), tinte(t('seite.route_vorschlagen', { name: d.name }), s(r, 'vorschlagen'), '', false, 'vorschlagen')]),
        d.meldung ? h('p', '.hand', { id: 'linie-gemerkt', role: 'status' }, d.meldung) : null,
        d.gemerkt.length ? h('div', '.gemerkt', { id: 'gemerkt' }, d.gemerkt.map(function (g) {
          return h('div', '', null, [h('span', '.hand', null, g.name), tinte(t('seite.route_weiter'), s(r, 'weiter', { nr: g.nr }), '.niedrig', false, 'weiter' + g.nr)]);
        })) : null
      ]))
    ]);
  };

  B.seiten.linie = function (d) {
    var l = 'linie', aufTour = !!d.leiste.seiten, vorschlaege = d.vorschlaege.length > 0;
    var stelle = !!d.stelle.titel, satz = !stelle ? d.meinung : d.stelle.umwege.length ? '' : t('seite.linie_kein_umweg');
    return rahmen(l, d, aufTour ? t('seite.alle_nav_berg') : d.titel, t(d.umplanen ? 'seite.alle_umplanen' : 'seite.linie_titel'), t(d.genau ? 'seite.linie_hilfe' : 'seite.linie_hilfe_berg'), [
      d.zone.titel ? h('section', '.papier.meinung.zone', null, h('div', '.blatt', null, [h('h3', '', null, d.zone.titel), h('p', '', null, d.zone.satz),
        d.zone.wege.length ? null : h('p', '.leise', null, t('seite.linie_zone_kein')),
        d.zone.wege.map(function (w) { return w.nr < 0 ? h('p', '', null, w.text) : h('button', '.moeglich', { bei: s(l, 'seitenweg', { nr: w.nr }), merk: 'seitenweg' + w.nr }, h('span', '.was', null, w.text)); }),
        h('button', '.moeglich', { bei: s(l, 'mitten_durch'), merk: 'mitten_durch' }, h('span', '.was', null, d.zone.durch)),
        tinte(t('seite.linie_zone_zu'), s(l, 'zone_zu'), '.niedrig', false, 'zone_zu')])) : null,
      d.bekannte.length ? h('section', '.kasten.werte', null, [kastenkopf(t('seite.linie_bekannt')), h('div', '.liste', { id: 'bekannte' }, d.bekannte.map(function (x) {
        return h('button', '.route', { bei: s(l, 'bekannte', { id: x.id }), merk: 'bekannte' + x.id }, [h('strong', '', null, x.name)]);
      }))]) : null,
      d.feld.zeilen && d.feld.feld >= 0 && !vorschlaege ? h('section', '.kasten.werte', null, [kastenkopf(t('seite.alle_3d_feld'), d.feld.quelle), d.feld.zeilen.map(paar)]) : null,
      vorschlaege ? h('section', '.kasten.werte', null, [kastenkopf(t('seite.linie_vorschlaege')), h('div', '.liste', { id: 'vorschlaege' }, d.vorschlaege.map(function (v) {
        return h('button', '.route', { bei: s(l, 'vorschlag', { nr: v.nr }), an: v.an, merk: 'vorschlag' + v.nr }, [h('strong', '', null, t('seite.linie_vorschlag_nr', { nr: v.nr + 1 })), h('span', '.kann.art-' + (v.art || 'ohne'), null, v.text)]);
      }))]) : null,
      h('section', '.kasten.werte', null, [
        h('div', '.kastenkopf', null, [h('h2', '', null, t('seite.linie_deine')), h('span', '.leise', null, d.felder),
          h('button', '.klein', { bei: s(l, 'schritt_zurueck'), aus: !d.kann_zurueck, merk: 'undo' }, t('seite.linie_undo')),
          h('button', '.klein', { bei: s(l, 'loeschen'), aus: !d.kann_zurueck, merk: 'loeschen' }, t('seite.linie_loeschen'))]),
        d.felder && !d.umplanen ? h('div', '.linienname', null, B.namensfeld(t('seite.linie_name'), d.name, 'linienname', function (n) { Bruecke.senden(l, 'name_schreiben', { name: n }); })) : null,
        d.zeilen.length ? d.zeilen.map(paar) : h('p', '.leise', null, t('seite.linie_leer')),
        d.wert.length ? h('div', '.angaben', null, d.wert.map(paar)) : null
      ]),
      h('div', '.luft'),
      d.zone.titel ? null : h('section', '.papier.meinung', null, h('div', '.blatt', null, [
        stelle ? h('h3', '', null, d.stelle.titel) : null,
        satz && d.gesicht.farbe ? h('div', '.fragekopf', null, [B.gesicht(d.gesicht, '.rundbild.g42'), h('p', '.hand', null, satz)]) : null,
        stelle ? d.stelle.umwege.map(function (u) { return h('button', '.moeglich', { bei: s(l, 'umweg', { nr: u.nr }), merk: 'umweg' + u.nr }, h('span', '.was', null, u.text)); }) : null,
        d.kann_fertig && !stelle ? tinte(d.fertig, s(l, 'zu_ende'), d.oben ? '' : '.haupt', false, 'fertig') : null,
        d.grund && !stelle ? h('p', '.ende-hier', null, d.grund) : null,
        stelle ? null : h('div', '.zweiknoepfe', null, [
          tinte(t(d.umplanen ? 'seite.linie_nehmen' : 'seite.linie_planen'), s(l, 'planen'), d.oben ? '.haupt' : '', !d.oben, 'planen'),
          d.umplanen ? null : tinte(t('seite.linie_merken'), s(l, 'merken'), '', !d.felder, 'merken')
        ])
      ]))
    ]);
  };
})();
