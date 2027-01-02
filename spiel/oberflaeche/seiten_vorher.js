/* Die Seiten vor der Tour (S6.1): Start, Single climb, Team, New climber, Packliste, dazu Menü, Profil und Einstellungen.
   Jede Funktion bekommt die fertigen Werte vom Kern und gibt Elemente zurück. Klicks gehen nur als Auswahl an den Kern. */
(function () {
  'use strict';

  var B = window.Bau, h = B.h, t = B.t;

  /** Schickt eine Auswahl der Seite, als Funktion für einen Knopf. */
  function s(seite, art, daten) { return function () { Bruecke.senden(seite, art, daten); }; }
  function zeilen(seite, liste, oeffnet) {
    return liste.map(function (z) { return B.zeile(z, function (id, r) { Bruecke.senden(seite, 'zeile_aendern', { zeile: id, richtung: r }); }, oeffnet === z.id ? s(seite, z.id === 'gebiet' ? 'gegend' : z.id) : null, function (id, nr) { Bruecke.senden(seite, 'zeile_waehlen', { zeile: id, nr: nr }); }); });
  }
  function texte(schluessel) { return schluessel.map(function (k) { return t(k); }); }
  function tourkopf(seite, nr, abenteuer) { return B.kopf(t(abenteuer ? 'seite.alle_abenteuer_titel' : 'seite.alle_tour_titel'), texte(['seite.alle_tour_1', 'seite.alle_tour_2', 'seite.alle_tour_3']), nr, s(seite, 'menue')); }
  function kreuz(seite) { return h('button', '.kreuz', { bei: s(seite, 'schliessen'), beschriftung: t('seite.alle_schliessen') }, B.zeichen('kreuz', 22)); }

  B.seiten.start = function (d) {
    return h('div', '.start', null, [
      h('div', '.links', null, [
        h('img', '.logo', { src: 'bild/logo.png', alt: t('allgemein.logo'), draggable: 'false' }),
        d.karriere ? B.gross(t('seite.start_karriere'), s('start', 'karriere'), 'haupt', null, 'karriere') : null,
        B.gross(t('seite.start_tour'), s('start', 'neue_tour'), d.karriere ? '' : 'haupt', null, 'neue_tour'),
        B.gross(t('seite.start_kindheit'), s('start', 'kindheit'), '', null, 'kindheit'),
        h('button', '.gross', { bei: s('start', 'laden'), aus: !d.kann_laden, merk: 'laden' }, d.kann_laden ? t('seite.start_laden') : t('seite.start_kein_spielstand')),
        B.gross(t('seite.start_einstellungen'), s('start', 'einstellungen'), '', null, 'einstellungen'),
        B.gross(t('seite.start_beenden'), s('start', 'beenden')),
        d.meldungen.length ? h('div', '.meldungen', null, d.meldungen.map(function (m) { return h('p', '', null, m); })) : null,
        h('div', '.leise', null, t('seite.start_prototyp'))
      ]),
      h('div', '.rechts', null, h('img', '', { src: 'bild/elcap_route.jpg', alt: '', draggable: 'false' }))
    ]);
  };

  B.seiten.ziel = function (d) {
    return [
      tourkopf('ziel', 0, d.abenteuer),
      h('main', '.haupt-links.ziel', null, [
        B.papier('', [d.abenteuer ? B.relief(d.relief) : B.bergbild(d.bild, d.titel, d.profil), h('div', d.abenteuer ? '.unterschrift.abenteuer' : '.unterschrift', null, [h('h2', '', null, d.titel), h('span', '', null, d.zeit)]), d.karte ? h('button', '.tinte.in3d', { bei: s('ziel', 'in_3d'), merk: 'in_3d' }, t('seite.alle_in_3d')) : null]),
        h('section', '.rechts-spalte', null, [
          h('div', '.kasten', null, [zeilen('ziel', d.zeilen, 'gebiet'), d.hinweis ? h('p', '.zielhinweis', { role: 'status' }, [B.zeichen('warn', 20, 2), h('span', '', null, d.hinweis)]) : null]),
          B.fuss(B.gross(t(d.abenteuer ? 'seite.ziel_abenteuer_wuerfeln' : 'seite.ziel_wuerfeln'), s('ziel', 'wuerfeln'), '', 'wuerfel'),
            [B.gross(t('allgemein.zurueck'), s('ziel', 'zurueck')), B.gross(t('seite.alle_weiter'), s('ziel', 'weiter'), 'haupt')])
        ])
      ])
    ];
  };

  var glatt = B.glatt;

  // ---- Alle Gegenden: links die Teile der Welt, rechts was es dort gibt. Wer oben etwas eintippt, sucht in allen ----
  B.seiten.gegend = function (d) {
    var offen = d.region, liste = h('div', '.gegenden'), links = h('div', '.regionen'), suche = h('input', '', { type: 'text', maxlength: 40, spellcheck: 'false', placeholder: d.suche, 'aria-label': d.suche, merk: 'suche' });
    function nimm(g, b) { return s('gegend', 'nehmen', { gegend: g.id, berg: b ? b.id : '' }); }
    function knopf(g, b) { return h('button', g.id === d.gewaehlt && !b ? '.gegend.gewaehlt' : '.gegend', { bei: nimm(g, b), merk: b ? 'berg_' + b.id : g.id }, [h('span', '', null, !b ? g.name : g.name.indexOf(b.name) >= 0 ? b.name : b.name + ' (' + g.name + ')'), g.ab ? h('span', '.ab', null, g.ab) : null]); }
    function genau(k, roh) { return k.textContent.toLowerCase().indexOf(roh) >= 0; }      // wer den Mönch mit ö sucht, findet ihn vor dem Mont Blanc
    function male() {
      var wort = glatt(suche.value).replace(/[^a-z0-9]+/g, ' ').trim(), treffer = [];
      function passt(x) { return (' ' + glatt(x.name).replace(/[^a-z0-9]+/g, ' ')).indexOf(' ' + wort) >= 0; }      // nur am Anfang eines Worts
      if (wort) { d.gegenden.filter(passt).forEach(function (g) { treffer.push(knopf(g)); }); d.gegenden.forEach(function (g) { g.berge.filter(passt).forEach(function (b) { if (b !== g.berge[0] || !passt(g))  treffer.push(knopf(g, b)); }); }); var roh = suche.value.trim().toLowerCase(); treffer = treffer.filter(function (k) { return genau(k, roh); }).concat(treffer.filter(function (k) { return !genau(k, roh); })); }
      else d.gegenden.forEach(function (g) { if (g.region === offen) treffer.push(knopf(g)); });
      liste.textContent = ''; links.textContent = ''; liste.scrollTop = 0;
      (treffer.length ? treffer.slice(0, 60) : [h('p', '', null, t('seite.gegend_nichts'))]).forEach(function (k) { liste.appendChild(k); });
      d.regionen.forEach(function (r) { links.appendChild(h('button', r.id === offen && !wort ? '.region.gewaehlt' : '.region', { bei: function () { offen = r.id; suche.value = ''; male(); }, merk: 'region_' + r.id }, r.name)); });
    }
    suche.addEventListener('input', male);
    suche.addEventListener('keydown', function (x) { var erster = liste.querySelector('button'); if (x.key === 'Enter' && suche.value.trim() && erster) erster.click(); });
    d.gegenden.sort(function (a, b) { return glatt(a.name) < glatt(b.name) ? -1 : 1; });
    male();
    return h('section', '.papier.dialog.weltliste', { role: 'dialog' }, h('div', '.blatt', null, [
      h('div', '.fragekopf', null, [h('h2', '', null, d.titel), suche, h('button', '.kreuz.dunkel', { bei: s('gegend', 'schliessen'), beschriftung: t('seite.alle_schliessen') }, B.zeichen('kreuz', 20))]),
      h('div', '.welt', null, [links, liste])
    ]));
  };

  function paare(liste) {
    return liste.map(function (w) { return h('div', '.paar', null, [h('span', '.name', null, w.name), h('span', '.zahl', null, w.wert)]); });
  }

  B.seiten.team = function (d) {
    function mitglied(p) {
      return h('section', p.ich ? '.kasten.mitglied.ich' : '.kasten.mitglied', null, [
        h('div', '.oben', null, [B.gesicht(p.gesicht, '.rundbild.g72'), h('div', '', null, [h('h2', '', null, p.name), h('div', '.wer', null, p.wer)])]),
        h('div', '.woher', null, p.woher),
        paare(p.werte),
        h('div', '.unten', null, [
          B.klein(t('seite.team_profil'), s('team', 'profil', { nr: p.nr }), 'profil' + p.nr),
          p.kann_leiten ? B.klein(t('seite.team_soll_leiten'), s('team', 'leiter', { nr: p.nr }), 'leiter' + p.nr) : null,
          p.leitet ? h('strong', '.leitet', null, t('seite.team_leitet')) : null,
          p.ich ? null : B.klein(t('seite.team_weg'), s('team', 'weg', { nr: p.nr }), 'weg' + p.nr)
        ])
      ]);
    }
    function vorlage(r) { Bruecke.senden('team', 'vorlage_aendern', { richtung: r }); }
    var name = t('seite.team_vorlage');
    var dazu = h('section', '.dazu', null, [
      h('h2', '', null, t('seite.team_dazu')),
      B.gross(t('seite.team_neu'), s('team', 'neu')),
      B.gross(t('seite.team_gewuerfelt'), s('team', 'gewuerfelt'), '', 'wuerfel'),
      h('div', '.reihe', null, [
        B.pfeil(-1, name, vorlage, 'vorlage'),
        h('button', '.gross', { bei: s('team', 'aus_vorlage'), merk: 'aus_vorlage' }, [B.zeichen('plus', 20, 2), d.vorlage]),
        B.pfeil(1, name, vorlage, 'vorlage')
      ]),
      B.klein(d.stufenwahl, s('team', 'stufe_fest'), 'stufe_fest')
    ]);
    return [
      tourkopf('team', 1, d.abenteuer),
      h('main', '.haupt-ganz', null, [
        d.teams.length ? h('div', '.reiter', null, d.teams.map(function (n, i) { return h('button', '', { bei: s('team', 'team_zeigen', { team: i }), an: i === d.gezeigt, merk: 'team' + i }, n); })) : null,
        h('div', '.spalten', { id: 'spalten' }, [
          d.ziel.length ? h('section', '.kasten.wohin', null, [h('div', '.titelzeile', null, t('seite.team_wohin')), zeilen('team', d.ziel), h('div', '.luft'), h('div', '', null, B.klein(t('seite.team_anderes_weg'), s('team', 'team_weg')))]) : null,
          d.leute.map(mitglied),
          dazu
        ]),
        B.fuss([B.gross(t('seite.team_wuerfeln'), s('team', 'team_wuerfeln'), '', 'wuerfel'), d.abenteuer ? null : B.gross(t('seite.team_anderes'), s('team', 'team_dazu'), '', 'plus')],
          [d.grund ? h('span', '.grund', null, d.grund) : null, B.gross(t('allgemein.zurueck'), s('team', 'zurueck')), B.gross(t('seite.alle_weiter'), s('team', 'weiter'), d.kann_weiter ? 'haupt' : 'aus')])
      ])
    ];
  };

  // ---- New climber: links das Bild, rechts die Zeilen ----
  function neu(seite, nr, d, zufall, inhalt) {
    var geht = d.kann_weiter !== false;
    return [
      B.kopf(t('seite.alle_neu_titel'), texte(['seite.alle_neu_1', 'seite.alle_neu_2', 'seite.alle_neu_3', 'seite.alle_neu_4']), nr, s(seite, 'menue')),
      h('main', '.haupt-links.neu', null, [
        B.papier('', [B.gesicht(d.gesicht, '.portraet'), h('div', '.unterschrift', null, [h('h2', '', null, d.name), h('span', '', null, d.wer)])]),
        h('section', '.rechts-spalte', null, [
          inhalt,
          h('div', '.luft'),
          B.fuss(B.gross(t(zufall), s(seite, 'wuerfeln'), '', 'wuerfel'), [
            d.grund ? h('span', '.grund', null, d.grund) : null,
            B.gross(t('allgemein.zurueck'), s(seite, 'zurueck')),
            B.gross(t(nr === 3 ? 'seite.alle_fertig' : 'seite.alle_weiter'), s(seite, 'weiter'), geht ? 'haupt' : 'aus')
          ])
        ])
      ])
    ];
  }

  var warte = 0;
  B.seiten.heimat = function (d) {
    function feld(schluessel, wert, merk) {
      var e = h('input', '', { type: 'text', value: wert, maxlength: 30, spellcheck: 'false', 'aria-label': t(schluessel), merk: merk });
      function schicke() { clearTimeout(warte); Bruecke.senden('heimat', 'name_schreiben', { vorname: vor.value, nachname: nach.value }); }
      e.addEventListener('change', schicke);
      e.addEventListener('input', function () { clearTimeout(warte); warte = setTimeout(schicke, 250); });      // sonst bliebe Weiter grau, bis man woanders hinklickt
      e.addEventListener('keydown', function (x) { if (x.key === 'Enter') e.blur(); });
      return e;
    }
    var vor = feld('seite.heimat_vorname', d.vorname, 'vorname'), nach = feld('seite.heimat_nachname', d.nachname, 'nachname');
    return neu('heimat', 0, d, 'seite.heimat_wuerfeln', [
      h('div', '.namen', null, [
        d.fest ? null : h('div', '.umschalter', { role: 'group' }, [
          h('button', '', { bei: s('heimat', 'geschlecht', { frau: false }), an: !d.frau, merk: 'mann' }, t('seite.heimat_mann')),
          h('button', '', { bei: s('heimat', 'geschlecht', { frau: true }), an: d.frau, merk: 'frau' }, t('seite.heimat_frau'))
        ]),
        vor, nach,
        h('button', '.wuerfelknopf', { bei: s('heimat', 'name_wuerfeln'), beschriftung: t('seite.alle_wuerfel'), merk: 'name' }, B.zeichen('wuerfel', 26))
      ]),
      h('div', '.kasten.zeilen-weit', null, zeilen('heimat', d.zeilen))
    ]);
  };

  B.seiten.aussehen = function (d) { return neu('aussehen', 1, d, 'seite.aussehen_wuerfeln', h('div', '.kasten.zeilen-eng', null, zeilen('aussehen', d.zeilen))); };

  B.seiten.talent = function (d) {
    function knopf(f, r) {
      var b = h('button', '.plus', { beschriftung: t(r > 0 ? 'seite.talent_mehr' : 'seite.talent_weniger', { name: f.name }), aus: r > 0 ? !f.mehr : !f.weniger, merk: f.id + r }, B.zeichen(r > 0 ? 'plus' : 'minus', 20, 2.4));
      B.halten(b, function () { Bruecke.senden('talent', 'faehigkeit_aendern', { id: f.id, richtung: r }); });
      return b;
    }
    return neu('talent', 2, d, 'seite.talent_wuerfeln', [
      h('div', '.kasten.zeilen-mittel', null, zeilen('talent', d.zeilen)),
      d.erklaerung ? h('p', '.bisziel', null, d.erklaerung) : null,
      d.hinweis ? h('p', '.bisziel', null, d.hinweis) : null,
      !d.faehigkeiten.length ? null : h('div', '.kasten.faehigkeiten', null, [
        h('div', '.titelzeile', null, [h('span', '', null, t('seite.talent_faehigkeiten')), h('span', '', null, d.uebrig)]),
        h('div', '.punkteraster', null, d.faehigkeiten.map(function (f) {
          return h('div', '.punkt', null, [h('span', '.name', null, f.name), knopf(f, -1), h('span', '.zahl', null, f.wert), knopf(f, 1)]);
        }))
      ])
    ]);
  };

  B.seiten.charakter = function (d) {
    return neu('charakter', 3, d, 'seite.charakter_wuerfeln', h('div', '.kasten.eigenschaften', { id: 'eigenschaften' }, d.gruppen.map(function (g) {
      return [
        h('div', '.titelzeile', null, [h('span', '', null, g.name), h('span', '', null, g.stand)]),
        h('div', '.wahl', null, g.eigenschaften.map(function (e) {
          return h('button', '', { bei: s('charakter', 'eigenschaft', { id: e.id }), an: e.an, aus: !e.frei, merk: e.id, title: e.grund || null }, e.name);
        }))
      ];
    }).concat([h('p', '.leise', null, t('seite.charakter_grau'))])));
  };

  // ---- Packliste: Teile ziehen, oder ein Teil anklicken und dann die Spalte ----
  var genommen = null;
  B.seiten.packliste = function (d) {
    genommen = null;
    function ablegen(nach) {
      if (genommen && genommen.von !== nach) Bruecke.senden('packliste', 'verschieben', { von: genommen.von, teil: genommen.teil, nach: nach });
      genommen = null;
    }
    // Zeigt man auf ein Teil, steht oben, wofür es auf dieser Route gut ist
    var satz = h('p', '.packsatz', { id: 'packsatz' }, d.gepackt);
    function erklaere(teil) { satz.textContent = ''; satz.appendChild(h('strong', '', null, teil.name)); satz.appendChild(document.createTextNode(' ' + teil.wofuer)); }
    function spalte(sp, i) {
      var k = h('section', '.kasten.pack', null, [
        h('div', '.oben', null, [
          sp.gesicht ? B.gesicht(sp.gesicht, '.rundbild.g52') : null,
          h('h2', '', null, sp.name),
          sp.zu_viel ? h('span', '.warnung', null, [B.zeichen('warn', 18, 2), t('seite.packliste_schwer')]) : null,
          h('span', sp.zu_viel ? '.gewicht.viel' : '.gewicht', null, sp.gewicht)
        ]),
        h('div', '.liste', { id: 'pack' + i }, sp.teile.map(function (teil, j) {
          var e = h('div', '.teil', { draggable: 'true', tabindex: 0, role: 'button', merk: 'teil' + i + '_' + j }, [h('span', '', null, teil.name), h('span', '', null, teil.gewicht)]);
          e.addEventListener('mouseenter', function () { erklaere(teil); }); e.addEventListener('focus', function () { if (e.matches(':focus-visible')) erklaere(teil); });
          function nimm() {
            document.querySelectorAll('.teil.genommen').forEach(function (x) { x.classList.remove('genommen'); });
            genommen = { von: i, teil: j };
            e.classList.add('genommen'); erklaere(teil);
          }
          e.addEventListener('dragstart', function (x) { x.dataTransfer.setData('text/plain', teil.name); x.dataTransfer.effectAllowed = 'move'; nimm(); });
          e.addEventListener('dragend', function () { genommen = null; e.classList.remove('genommen'); });
          e.addEventListener('click', function (x) { if (!genommen || genommen.von === i) { x.stopPropagation(); nimm(); } });
          e.addEventListener('keydown', function (x) { if (x.key === 'Enter') nimm(); });
          return e;
        })),
        i === d.spalten.length - 1 && d.lager.length ? h('div', '.packlager', null, [h('h3', '', null, t('seite.packliste_lager')), d.lager.map(function (l) { return h('div', '.zeile2', null, [h('strong', '', null, l.name), h('span', '', null, l.was)]); })]) : null
      ]);
      k.addEventListener('dragover', function (x) { x.preventDefault(); k.classList.add('hier'); });
      k.addEventListener('dragleave', function (x) { if (!k.contains(x.relatedTarget)) k.classList.remove('hier'); });
      k.addEventListener('drop', function (x) { x.preventDefault(); k.classList.remove('hier'); ablegen(i); });
      k.addEventListener('click', function () { if (genommen) ablegen(i); });
      return k;
    }
    return [
      d.auf_tour ? B.kopf(t('seite.packliste_rucksaecke'), null, 0, s('packliste', 'menue')) : d.berg ? B.kopf(d.berg, null, 0, s('packliste', 'menue')) : tourkopf('packliste', 2),
      h('main', '.haupt-ganz.packen', null, [
        satz,
        d.fehlt.length ? h('section', '.packfehlt', { role: 'status' }, [h('h3', '', null, [B.zeichen('warn', 20, 2), t('seite.packliste_fehlt')]), d.fehlt.map(function (f) { return h('p', '', null, [h('strong', '', null, f.name), ' ' + f.grund]); })]) : null,
        h('div', '.spalten', { id: 'spalten' }, d.spalten.map(spalte)),
        d.zeilen.length ? h('div', '.kasten.packzeilen', null, zeilen('packliste', d.zeilen)) : null,
        (d.tragtiere || []).map(function (x) { return h('section', '.kasten.tragtiere', { id: 'tragtiere' }, [
          B.zeichen(x.art, 46, 1.5),
          h('h2', '', null, t('seite.packliste_anmarsch')),
          B.pfeil(-1, x.name, function (r) { Bruecke.senden('packliste', 'tragtiere_aendern', { richtung: r }); }, 'tier', !x.weniger),
          h('span', '.zahl', null, x.name),
          B.pfeil(1, x.name, function (r) { Bruecke.senden('packliste', 'tragtiere_aendern', { richtung: r }); }, 'tier', !x.mehr),
          h('span', '', null, x.traeger),
          x.kosten ? h('span', '.kosten', null, x.kosten) : null
        ]); }),
        B.fuss(d.auf_tour ? null : B.gross(t('seite.packliste_neu_packen'), s('packliste', 'neu_packen')),
          d.auf_tour ? B.gross(t('allgemein.zurueck'), s('packliste', 'zurueck'), 'haupt') : [B.gross(t('allgemein.zurueck'), s('packliste', 'zurueck')), d.grund ? h('span', '.grund', null, d.grund) : null, B.gross(t('seite.packliste_los'), s('packliste', 'los'), d.grund ? 'aus' : 'haupt')])
      ])
    ];
  };

  // ---- Menü, Profil, Einstellungen ----
  B.seiten.menue = function (d) {
    return h('section', '.kasten.menue', { role: 'dialog' }, [
      h('div', '.oben', null, [h('h2', '', null, t('seite.menue_titel')), kreuz('menue')]),
      d.von_selbst ? h('button', '.gross', { aus: true, merk: 'speichern' }, t('seite.menue_von_selbst')) : [
      h('button', '.gross.haupt', { bei: s('menue', 'speichern'), aus: !d.kann_speichern, merk: 'speichern' }, d.gespeichert ? [B.zeichen('ok', 22, 2.2), t('seite.menue_gespeichert')] : t('seite.menue_speichern')),
      h('button', '.gross', { bei: s('menue', 'laden'), aus: !d.kann_laden }, d.kann_laden ? t('seite.menue_laden') : t('seite.menue_kein_spielstand'))],
      h('button', '.gross', { bei: s('menue', 'ordner'), merk: 'ordner' }, t('seite.menue_ordner')),
      B.gross(t('seite.menue_einstellungen'), s('menue', 'einstellungen')),
      B.gross(t('seite.menue_beenden'), s('menue', 'beenden')),
      d.meldung ? h('p', '', null, d.meldung) : null
    ]);
  };

  /** Alle Spielstände, Touren und Karrieren nebeneinander. */
  B.seiten.staende = function (d) {
    return h('section', '.kasten.menue.staende', { role: 'dialog' }, [
      h('div', '.oben', null, [h('h2', '', null, t('seite.staende_titel')), kreuz('staende')]),
      d.meldung ? h('p', '', null, d.meldung) : null,
      h('div', '.standliste', { id: 'standliste' }, d.staende.map(function (x) {
        return h('div', x.jetzt ? '.spielstand.jetzt' : '.spielstand', null, [
          h('div', '.wer', null, [h('strong', '', null, x.name), h('span', '', null, x.art)]), h('div', '.wo', null, [h('span', '', null, x.wo), h('span', '.leise', null, x.wann), x.grund ? h('span', '.grund', null, x.grund) : null]),
          x.kopie ? h('button', '.klein', { bei: s('staende', 'kopieren', { id: x.id }), merk: 'kopieren' + x.id }, t('seite.staende_kopieren')) : null,
          h('button', '.klein.wichtig', { bei: s('staende', 'laden', { id: x.id }), aus: !x.geht, merk: 'stand' + x.id }, t('seite.staende_laden'))
        ]);
      }))
    ]);
  };

  /** Das Spiel fragt selbst, zum Beispiel vor dem Beenden. */
  B.seiten.rueckfrage = function (d) {
    return h('section', '.kasten.menue.rueckfrage', { role: 'dialog' }, [
      h('div', '.oben', null, [h('h2', '', null, d.titel), kreuz('rueckfrage')]),
      d.text ? h('p', '', null, d.text) : null,
      d.antworten.map(function (a, i) { return h('button', i ? '.gross' : '.gross.haupt', { bei: s('rueckfrage', 'antwort', { nr: i }), merk: 'antwort' + i }, a); })
    ]);
  };

  B.seiten.profil = function (d) {
    return h('section', '.kasten.profil', { role: 'dialog' }, [
      h('div', '.oben', null, [h('div', '', null, [h('h2', '', null, d.name), h('div', '', null, d.wer)]), kreuz('profil')]),
      h('div', '.inhalt', null, [
        B.gesicht(d.gesicht, ''),
        h('div', '.mitte', null, [
          paare(d.angaben),
          h('div', '.titelzeile', null, t('seite.profil_faehigkeiten')),
          h('div', '.raster', null, paare(d.werte)),
          d.gruppen.map(function (g) {
            return g.eigenschaften.length ? [h('div', '.titelzeile', null, g.name), h('div', '.marken', null, g.eigenschaften.map(function (e) { return h('span', '', null, e); }))] : null;
          })
        ])
      ]),
      d.kann_aendern ? B.fuss(null, B.gross(t('seite.profil_aendern'), s('profil', 'aendern'))) : null
    ]);
  };

  B.seiten.einstellungen = function (d) {
    return [
      B.kopf(t('einstellungen.titel'), null, 0, s('einstellungen', 'menue')),
      h('main', '.haupt-ganz.einstellungen', null, [
        h('div', '.kasten', null, zeilen('einstellungen', d.zeilen)),
        d.meldung ? h('p', '.warnung', null, d.meldung) : null,
        h('div', '.luft'),
        B.fuss(null, B.gross(t('allgemein.zurueck'), s('einstellungen', 'zurueck'), 'haupt'))
      ])
    ];
  };
})();
