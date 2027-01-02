/* Die Seiten des World Mode aus Teil D. Alles kommt fertig vom Kern, gebaut wird aus den Kästen von seiten_karriere.js. Hier steht, was mehr ist als ein Kasten mit Zeilen: Weltkarte, Woche, Jahr, Zeitung, Weg einer Expedition. */
(function () {
  'use strict';

  var B = window.Bau, K = B.kaesten, h = B.h, t = B.t;

  /** Eine Seite aus Kästen. plan sagt, was wo steht: außen untereinander, eine Ebene tiefer nebeneinander, dann wieder untereinander. Eine Zahl am Anfang ist die feste Breite, ein Stern alle Kästen mit diesem Ort. mehr gibt zu einem Kasten etwas dazu. */
  function seite(name, plan, mehr) {
    B.seiten[name] = function (d) {
      var rest = mehr ? mehr(d) : {}, schon = {};
      function einer(b) { var e = K.kasten(name, b, rest[b.id]); schon[b.id] = true; return e; }
      function bau(x, quer) {
        if (typeof x === 'string') { if (x.charAt(0) === '*') return d.bloecke.filter(function (b) { return b.ort === x.slice(1) && !schon[b.id]; }).map(einer); var b = K.hol(d, x); return b ? [einer(b)] : rest[x] ? [rest[x]] : []; }
        var breit = typeof x[0] === 'number' ? x[0] : 0, innen = (breit ? x.slice(1) : x).map(function (y) { return bau(y, !quer); }).reduce(function (a, c) { return a.concat(c); }, []);
        return innen.length ? [h('div', quer ? '.quer' : '.hoch', { stil: breit ? { width: breit + 'px', flex: 'none' } : {} }, innen)] : [];
      }
      var ende = K.hol(d, 'ende');
      var innen = ende ? einer(ende) : bau(plan, false);
      // Ein Kasten, den der Plan nicht nennt, wäre unsichtbar. Die Probe der Oberfläche wird davon rot (WM-NACHFIX, 5B F37)
      if (!ende) d.bloecke.forEach(function (b) { if (!schon[b.id] && JSON.stringify(plan).indexOf('"+' + b.id + '"') < 0) console.error('Kasten ohne Platz: ' + name + ' ' + b.id); });
      return K.rahmen(name, d, h('main', '.lb.s-' + name.slice('karriere_'.length), { id: 'inhalt_' + name }, [K.titel(name, d), innen]));
    };
  }

  /** Die Weltkarte mit Nadeln. Punkte mit Kennung lassen sich anklicken. */
  function weltkarte(punkte, hoch, oben, senden) {
    return h('section', '.papier.weltkarte', null, h('div', '.blatt', { 'data-frei': '', stil: { height: hoch + 'px' } }, h('div', '.welt', { 'data-frei': '', stil: { top: -oben + 'px' } }, [h('img', '', { src: 'bild/welt.png', alt: '', draggable: 'false' })].concat(punkte.map(function (p) {
      var links = p.x > .86;
      return h(p.nr ? 'button' : 'span', '.nadel' + (p.an ? '.gilt' : '') + (p.ton ? '.ton-' + p.ton : '') + (links ? '.links' : ''), { stil: { left: (p.x * 100).toFixed(2) + '%', top: (Math.min(p.y, (hoch + oben - 20) / 484) * 100).toFixed(2) + '%' }, bei: p.nr ? function () { senden(p.nr); } : null, merk: p.nr ? 'ort' + p.nr : null, title: p.name, beschriftung: p.nr ? p.name : null }, [h('i', p.zahl ? '.zahl' : '', null, p.zahl ? String(p.zahl) : null), p.leute ? h('em') : null, p.still ? null : h('b', '', null, p.name)]);
    })))));
  }

  seite('karriere_ausruestung', ['+karte', 'leer', 'reise', ['sachen', [352, 'laden', 'bestellen']], ['*lager']], function (d) { return d.punkte.length ? { '+karte': weltkarte(d.punkte, 300, 60) } : {}; });

  var D = 'karriere_';

  // ---- Deine Woche ----
  seite(D + 'woche', ['woche', ['wahl', [330, 'form'], [380, 'nur']]], function (d) {
    var z = D + 'woche'; K.hol(d, 'woche') && (K.hol(d, 'woche').knoepfe = []);     // das sind die Felder im Raster
    function feld(x, hoch) { return h('button', '.wtat.w-' + x.ton + (hoch ? '.hoch2' : '') + (x.an ? '.gilt' : ''), { bei: K.sende(z, 'knopf', { id: x.id }), merk: 'k' + x.id, 'aria-pressed': x.an ? 'true' : null }, x.name); }
    return { woche: h('div', '.wochenraster', null, d.tage.map(function (w) {
      return h('div', '.wtag', null, [h('strong', '', null, w.tag), w.arbeit ? h('span', '.wtat.w-arbeit.fest', null, w.arbeit) : null, feld(w.erste, !w.arbeit && w.ganz), !w.arbeit && !w.ganz ? feld(w.zweite) : null]);
    })) };
  });

  // ---- Arbeit und Geld, mit den zwei Blättern darüber ----
  seite(D + 'arbeit', [[[430, 'beruf'], 'konto', [440, 'buecher', 'geber', 'verein']]]);
  function blatt(name, breit) {
    B.seiten[name] = function (d) {
      return h('section', '.dialog.weltblatt' + (breit ? '.breit' : ''), { role: 'dialog' }, [h('button', '.kreuz.dunkel', { bei: K.sende(name, 'zurueck'), merk: 'schliessen', beschriftung: d.zurueck }, B.zeichen('kreuz', 20, 1.8)), h('div', breit ? '.quer' : '.hoch', null, breit ? [h('div', '.hoch', null, d.bloecke.filter(function (b) { return b.ort === 'links'; }).map(function (b) { return K.kasten(name, b); })), h('div', '.hoch', null, d.bloecke.filter(function (b) { return b.ort !== 'links'; }).map(function (b) { return K.kasten(name, b); }))] : d.bloecke.map(function (b) { return K.kasten(name, b); }))]);
    };
  }
  blatt(D + 'kredit', false); blatt(D + 'buecher', true);

  seite(D + 'wohnung', [[[440, 'haus', 'leben'], ['kauf', 'umzug']]]);
  seite(D + 'familie', ['partner', 'allein', [['plaene', 'wuensche', 'treffen'], ['weg', '*mitte'], [400, 'tagebuch']]]);
  seite(D + 'tagebuch', ['sammlungen', 'seiten']);

  // ---- Post ----
  seite(D + 'post', [[[500, 'liste'], 'brief']], function (d) { return { brief: h('div', '.brieftext', null, h('p', '', null, d.brief.text)) }; });

  // ---- Kalender ----
  seite(D + 'kalender', [['+jahr', [470, 'kommt']]], function (d) {
    return { '+jahr': h('section', '.kasten.block.jahresblatt', null, [h('div', '.monate', null, d.monate.map(function (m) {
      var tage = []; for (var i = 0; i < m.leer; i++) tage.push(h('span'));
      return h('div', m.vorbei ? '.monatsfeld.vorbei' : '.monatsfeld', null, [h('h3', '', null, m.name), h('div', '.tagefeld', null, d.kuerzel.map(function (k) { return h('i', '', null, k); }).concat(tage, m.tage.map(function (x) { var k = (x.art ? '.k-' + x.art : '') + (x.vorbei ? '.war' : ''); return x.klick ? h('span', k + '.klickbar', { title: x.titel || null, role: 'button', tabindex: '0', merk: 'tag' + x.datum, bei: K.sende(D + 'kalender', 'urlaubstag', { datum: x.datum }) }, String(x.tag)) : h('span', k, { title: x.titel || null }, String(x.tag)); })))]);
    })), h('div', '.legendezeile', null, d.legende.map(function (l) { return h('span', '', null, [h('i', '.k-' + l.art), l.name]); }))]) };
  });

  // ---- Zeitung ----
  seite(D + 'zeitung', [['+blatt', [330, 'ausgaben']]], function (d) {
    var z = D + 'zeitung', b = d.blatt; if (!b.name) return {};
    function satz(teile) { return teile.map(function (x) { return x.wer || x.ziel ? h('a', '.wort' + (x.ich ? '.ich' : ''), { role: 'button', tabindex: '0', bei: x.wer ? K.sende(z, 'leute', { nr: x.wer }) : K.sende(z, 'berg', { ziel: x.ziel }) }, x.text) : x.text; }); }
    return { '+blatt': h('section', '.papier.block.zeitungsblatt', null, h('div', '.blatt', null, [
      h('header', '', null, [h('span', '', null, b.jahr), h('strong', '', null, b.name), h('span', '', null, b.monat)]),
      b.gross.length ? h('div', '.aufmacher', null, [h('div', '', null, [h('h2', '', null, b.gross[0].titel), h('p', '', null, satz(b.gross[0].teile))]), b.gross.length > 1 ? h('div', '', null, b.gross.slice(1, 3).map(function (g) { return h('div', '', null, [h('h3', '', null, g.titel), h('p', '', null, satz(g.teile))]); })) : null]) : null,
      h('div', '.rubriken', null, h('div', '', null, b.rubriken.map(function (r) { return h('section', '', null, [h('h4', '', null, r.titel)].concat(r.zeilen.map(function (x) { return h('div', '.meldung', null, [h('span', '', null, x.tag), h('p', '', null, satz(x.teile))]); }))); })))
    ])) };
  });

  // ---- Genehmigungen, Expedition, Vereine ----
  seite(D + 'genehmigung', [[[360, 'fahrten'], ['berg', 'ohne']]]);
  seite(D + 'leiten', ['+weg', [['angebot', 'leute', 'material'], [440, 'geld']]], function (d) {
    return d.weg.length ? { '+weg': h('section', '.papier.block.expeditionsweg', null, h('div', '.blatt', null, [h('div', '.worum', null, d.worum), h('div', '.stationen', null, d.weg.map(function (w) { return h('div', '.station' + (w.art ? '.' + w.art : ''), null, [h('span', '', null, w.tag), h('i', '', null, w.art === 'fertig' ? B.zeichen('ok', 16, 2.6) : null), h('strong', '', null, w.name)]); }))])) } : {};
  });
  seite(D + 'verein', ['verein', [['andere'], ['letzte', 'stiftungen']]]);
  seite(D + 'halle', [[[640, 'liste'], 'person']]);
  seite(D + 'mentor', [['*mentor', '*schueler']]);

  // ---- Welt ----
  seite(D + 'welt', ['+karte', ['gegend', 'leute', [440, 'zeitung']]], function (d) {
    var z = D + 'welt', k = K.hol(d, 'karte'), karte = weltkarte(d.gegenden.map(function (g) { return { x: g.x, y: g.y, nr: g.nr, name: g.name, an: g.an, ton: g.gute_zeit ? 'gut' : '', zahl: g.zahl, leute: g.leute, still: true }; }), 466, 8, function (nr) { Bruecke.senden(z, 'gegend', { nr: nr }); });
    // Beides in einer Ecke untereinander: Bricht die Legende um, rücken die Knöpfe mit hinauf
    karte.firstChild.appendChild(h('div', '.kartenecke', null, [h('div', '.kartenleiste', null, K.kasten(z, k)), h('div', '.kartenlegende', null, [h('span', '', null, [h('i', '.gut'), d.legende[0]]), h('span', '', null, [h('i'), d.legende[1]]), h('span', '', null, [h('i', '.fahne'), d.legende[2]])])]));
    return { '+karte': karte, zeitung: d.zeitung.name ? h('div', '.kleinezeitung', null, [h('header', '', null, [h('strong', '', null, d.zeitung.name), h('span', '', null, d.zeitung.monat)])].concat(d.zeitung.saetze.map(function (s) { return h('p', '', null, s); }))) : null };
  });
  // ---- Ein Berg ----
  seite(D + 'berg', [[['erste', 'geschichte'], [450, 'routen', 'offen']]]);

  B.welt = { seite: seite, karte: weltkarte };
})();
