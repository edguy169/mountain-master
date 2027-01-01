# Liste der Texte, die ergänzt werden müssen (v1)

Stand 31.12.2026. Gilt für den Berg. Geschrieben wird nach `spiel/TEXTREGELN.md`. Zuerst kommen die fehlenden Werte ins Programm, dann die Texte.

| Teil | Was | Anzahl |
|---|---|---|
| A | Ereignisse, die heute immer gleich klingen | 185 |
| B | Ereignisse, die schon aufgeteilt sind, aber noch zu grob | 30 |
| C | Lagen, für die es gar kein Ereignis gibt | 36 |
| D | Texte, die nie kommen | 3 |
| E | Alles übrige am Berg, nur neu formulieren | 113 |

**Was zu tun ist, in der letzten Spalte**

- **nur schreiben** (22): Die Bedingung gibt es schon (Gelände, Wetter, Tageszeit, Höhe, Zahl der Leute, Stelle), es fehlen nur Fassungen.
- **Wert nachreichen** (165): Das Programm rechnet damit oder müsste ihn an dieser Stelle haben, der Text bekommt ihn nicht.
- **erst nachsehen** (28): Der Programmierer klärt, ob es den Wert gibt. Wenn nicht, bleibt es bei weniger Fassungen. Keine neue Regel nur für einen Text.

**Vorrang**

1. Sturz, Treffer, Verletzung, Tod, Rettung. Hier will man wissen, warum.
2. Umkehren, Scheitern, Streit, Absagen. Hier fehlt überall der Grund, das Programm kennt ihn.
3. Was in der Expedition still geschieht (Teil C).
4. Der Rest.

**Nachgesehen im Programm.** Zu jedem Unfall kennt es Ursache, Folge, Fallhöhe, ob das Seil hielt, den Hergang (Haken, Fixseil, Wechte, Pendel), wer Steine losgetreten hat, und bei Lawinen, wie tief jemand liegt und wer ihn ausgrub. Dazu acht Gründe zum Umkehren und 26 Gründe, warum an einem Tag etwas getan oder nicht getan wird. Ob jeder andere Wert mit „nachreichen“ genau an der Stelle bereitliegt, prüft der Programmierer beim Einbauen.

## A. Klingt heute immer gleich

### Sturz, Seil, Haken

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Jemand stürzt und ist danach verletzt | `sturz` | Hergang (Griff bricht, ausgerutscht, Haken gerissen, Fixseil gerissen), Meter, welche Verletzung, mit Seil oder ohne | Wert nachreichen |
| Nichts hält, jemand stürzt in die Tiefe | `absturz` | Hergang, Meter, mit Seil oder ohne, allein oder jemand sieht es | Wert nachreichen |
| Jemand stürzt und das Seil hält | `sturz_gehalten` | Meter, wer hält, Haken oder Fixseil oder Partner, unverletzt oder leicht verletzt | Wert nachreichen |
| Beim Sturz reißen ein oder mehrere Haken aus, der nächste hält | `haken_reisst` | Meter, wie viele Haken, unverletzt oder verletzt | Wert nachreichen |
| Jemand rutscht im Schnee ab und fängt sich noch | `firn_gefangen` | Mit dem Pickel gestoppt oder vom Partner gehalten, wie weit gerutscht | erst nachsehen |
| Ein Griff oder Tritt bricht aus, und man hält sich gerade noch | `griff_bricht` | Griff oder Tritt, Fels oder Eis, mit Seil oder ohne | erst nachsehen |
| Man klettert ohne Seil in Gelände, wo ein Sturz tödlich wäre | `ohne_seil` | Freiwillig ohne Seil (Free solo), kein Seil dabei, oder Gehgelände, das man nicht sichert | Wert nachreichen |
| Ein Fixseil reißt, und der nächste Anker hält den Sturz | `fixseil_reisst` | Alt, vom Stein getroffen, wie weit gefallen | Wert nachreichen |
| Ein Stück Fixseil ist gelegt | `fixseil_liegt` | Wie viele Meter, bis wohin, was noch fehlt | Wert nachreichen |
| Ein schlechtes Stück Fixseil ist ausgebessert | `fixseil_ausgebessert` | Zwischen welchen Lagern, warum schlecht (alt oder beschädigt) | Wert nachreichen |
| Man klettert eine schwere Stelle hinunter | `abklettern` | Fels, Schnee oder Eis, warum man nicht abseilt (kein Seil, kein Haken) | erst nachsehen |
| Das Seil lässt sich nicht abziehen | `seil_klemmt` | In der Wand oder kurz vor dem Boden, wer geht zurück, oder abgeschnitten | Wert nachreichen |
| Man musste das Seil abschneiden und hat nur noch einen Teil davon | `seil_kuerzer` | Wie viele Meter bleiben, warum (geklemmt, vom Stein getroffen) | Wert nachreichen |
| Man gibt das freie Klettern auf und zieht sich an Haken hoch | `umgestellt_auf_haken` | Frei nicht geschafft oder von Anfang an geplant, Fels nass oder zu schwer | Wert nachreichen |
| Man setzt einen Bohrhaken, weil sonst nichts hält | `bohrhaken` | Wie viele, zum Sichern oder zum Weiterkommen | Wert nachreichen |
| Man findet alte, verrostete Haken | `alte_haken` | Rostig oder brauchbar, von wem und aus welchem Jahr, wenn bekannt | erst nachsehen |
| Hier stecken Haken von früher, die gut aussehen | `haken_stecken` | Von wem und aus welchem Jahr, wenn bekannt | erst nachsehen |
| Einer zieht den anderen am Seil über eine Stelle | `ziehen` | Wer zieht wen, warum (zu schwer, müde, verletzt) | Wert nachreichen |
| Ein anderer übernimmt den Vorstieg | `andere_steigt_vor` | Warum gewechselt (müde, gescheitert, abgewechselt, der andere kann es besser) | erst nachsehen |
| Die Linie führt nur mit einem Pendel weiter, drüben liegt tiefer ein Riss oder Absatz | `pendel` | Name der Stelle, wohin es geht | nur schreiben |
| Er pendelt hinüber und hält sich fest | `pendel_klappt` | Beim ersten oder nach mehreren Versuchen | Wert nachreichen |
| Er greift beim Pendeln daneben und schwingt zurück | `pendel_daneben` | Der wievielte Versuch | Wert nachreichen |
| Er verfehlt beim Pendeln das Ziel und schlägt an die Wand | `pendel_angeschlagen` | Welche Verletzung | Wert nachreichen |
| Einer ist drüben, die anderen lassen sich am Seil hinüber | `pendel_hinueber` | Wie viele sind drüben | Wert nachreichen |
| Er schafft den King Swing an der Nose | `king_swing` | Beim wievielten Versuch | Wert nachreichen |

### Weg und Gelände

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Hinter einem liegt ein Stück, über das man kaum wieder zurückkommt | `kein_zurueck` | Warum (nach dem Pendel, überhängend, kein Seil zum Abseilen) | erst nachsehen |
| Man geht um eine Stelle herum | `umweg` | Worum herum (zu schwer, Gefahr, andere Leute), wie viel Zeit | Wert nachreichen |
| Die gedachte Linie geht hier nicht weiter | `sackgasse` | Zu steil, Fels schlecht, Überhang, wie weit zurück | Wert nachreichen |
| Man klettert dort, wo noch niemand war | `neue_linie` | Eigene Linie, erste Begehung, Variante einer bekannten Route | Wert nachreichen |
| Jemand trägt mehr, als ihm guttut | `last_zu_schwer` | Wie viele Kilo, was könnte man dalassen | Wert nachreichen |
| Man geht absichtlich schnell | `schnell` | Warum eilig (Wetter, Dunkelheit, Steinschlag, Wette auf Zeit) | Wert nachreichen |
| Der Weg ist wieder gefunden | `weg_gefunden` | Wie viel Zeit verloren | Wert nachreichen |
| Man hat den Weg gesucht und nicht gefunden | `weg_nicht_gefunden` | Nebel, Dunkelheit, Schneefall, wie lange gesucht | nur schreiben |
| Man hat die leichteste Linie verfehlt und steht an einer schwereren Stelle | `verstiegen` | Wie viel schwerer, zurück oder weiter | Wert nachreichen |
| Vor Ort zeigt sich, dass die Stelle leichter ist, als man dachte | `stelle_leichter_als_gedacht` | Mit Schwierigkeit, wie viel Zeit gewonnen | Wert nachreichen |
| Die Route ist mitten in der Wand zu Ende, einen Gipfel gibt es nicht | `route_zu_ende` | Wer hat die Route wo aufgehört, was nun | nur schreiben |
| Man geht vom Ausgangspunkt zum Fuß des Bergs | `zustieg` | Gletscher, Wald, Geröll, Schnee, Tageszeit | nur schreiben |
| Man geht vom einen Gipfel weiter zum nächsten | `ueberschreitung` | Von welchem Gipfel zu welchem | Wert nachreichen |
| Sie sind viel langsamer als geplant, der Vorrat reicht so nicht mehr (EICHEN-L) | `zu_langsam` | Wie viele Tage Essen, wie viele Tage Weg | Wert nachreichen |

### Schnee, Fels, Wetter

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Man stößt auf eine Spur von anderen | `fremde_spur` | Frisch oder alt, von wem, wenn man es weiß | erst nachsehen |
| Die Spur ist zugeschneit oder verweht | `spur_weg` | Zugeschneit oder verweht, eigene oder fremde Spur | Wert nachreichen |
| Der Schnee trägt nicht mehr ganz, man bricht bei jedem Schritt ein | `bruchharsch` | Bis Knöchel, Knie oder Hüfte | nur schreiben |
| Wo sonst Firn liegt, ist blankes Eis | `blankeis` | Mit oder ohne Steigeisen, auf oder ab | nur schreiben |
| Der Fels ist mit Eis überzogen | `fels_vereist` | Klettern oder gehen, auf oder ab | nur schreiben |
| Das Eis ist sehr kalt und splittert | `eis_hart` | Schrauben halten schlecht oder Pickel prallt ab | nur schreiben |
| Das Eis ist zu warm und hält schlecht | `eis_weich` | Tageszeit, Sonnenseite, Schrauben halten schlecht | nur schreiben |
| Der Fels ist brüchig | `fels_bruechig` | Klettern oder gehen, Leute darunter oder nicht | nur schreiben |
| Der Nebel reißt auf, und man sieht wieder | `sicht_frei` | Was man sieht (Lager, Gipfel, Weg, andere Leute) | erst nachsehen |
| Es fängt an zu regnen | `regen` | In der Wand, im Gehgelände, im Lager | nur schreiben |
| Der Sturm lässt nach | `sturm_vorbei` | Wie lange er dauerte, was er angerichtet hat | Wert nachreichen |
| Auf dem Grat oder Gipfel schlägt der Blitz ganz in der Nähe ein | `blitz_nah` | Grat oder Gipfel, was man wegwirft oder tut | nur schreiben |
| Es ist sehr heiß | `hitze` | Fels, Schnee, Wüste, Wasser da oder nicht | nur schreiben |
| Die Sonne steht auf dem Schnee, und man hat keine Brille | `sonne_auf_schnee` | Brille verloren, kaputt oder nie gehabt | erst nachsehen |
| Man geht oder klettert im Dunkeln weiter | `dunkel_weiter` | Mit Lampe oder ohne, klettern oder gehen, warum | erst nachsehen |
| Das Wetter ist anders, als es vorhergesagt war | `vorhersage_falsch` | Besser oder schlechter als gemeldet | Wert nachreichen |
| Die Vorhersage kündigt schlechtes Wetter an | `vorhersage_schlecht` | In wie vielen Tagen, von wem (Funk, Hütte, Radio) | Wert nachreichen |
| Der Wetterbericht meldet schlechtes Wetter, bevor sie wieder unten wären (EICHEN-L) | `wetter_angesagt` | In wie vielen Tagen, reicht die Zeit oder nicht | Wert nachreichen |

### Treffer und Gefahren

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Ein Stein trifft jemanden | `stein_trifft` | Wo am Körper, wie schwer, Helm oder nicht, von oben oder losgetreten und von wem | Wert nachreichen |
| In Sichtweite geht eine Lawine ab, ohne jemanden zu treffen | `lawine` | Wie groß, wie weit weg, auf dem eigenen Weg oder daneben | erst nachsehen |
| Eine Lawine erfasst einen oder mehrere | `lawine_trifft` | Wer alles, Schneebrett oder große Lawine, selbst ausgelöst oder von oben, wie weit mitgerissen | Wert nachreichen |
| Die Lawine steht, und derjenige liegt obenauf oder schaut noch heraus | `lawine_obenauf` | Ganz oben oder halb verschüttet, verletzt oder nicht | Wert nachreichen |
| Ein Verschütteter wird lebend ausgegraben | `ausgegraben` | Nach wie vielen Minuten, von wem, verletzt oder nicht | Wert nachreichen |
| Ein Serac oder Eis bricht ab und verfehlt einen | `eisschlag` | Wie nah, auf dem eigenen Weg oder daneben | erst nachsehen |
| Eis trifft jemanden | `eis_trifft` | Wo am Körper, wie schwer, Helm oder nicht | Wert nachreichen |
| Es ist gefroren, und wo sonst Steine fallen, ist es still | `rinne_ruhig` | Tageszeit, wie lange es noch hält | nur schreiben |
| Von einer Seilschaft weiter oben kommen Steine | `andere_ueber_ihnen` | Wer ist oben, warten oder weitergehen | erst nachsehen |
| Beobachter sieht eine Gefahr | `warnung_funk` | Wovor (Lawine, Eis, Stein, Wetter) | Wert nachreichen |
| Man geht über eine Schneebrücke | `schneebruecke` | Hält, knackt, einer nach dem anderen, am Seil oder nicht | erst nachsehen |
| Jemand bricht in eine Spalte ein, und die anderen halten ihn | `spalte_gehalten` | Wer hielt, wie tief, verletzt oder nicht | Wert nachreichen |
| Jemand fällt tief in eine Spalte | `in_der_spalte` | Wie tief, verletzt oder nicht, antwortet er | Wert nachreichen |
| Jemand kommt aus der Spalte heraus | `aus_der_spalte` | Selbst herausgeklettert, gezogen, nach wie langer Zeit | Wert nachreichen |
| Ein Versuch, aus der Spalte zu kommen, scheitert | `spalte_fest` | Eingeklemmt, zu wenig Leute, kein Seil | Wert nachreichen |
| Der Partner wird beim Spaltensturz mit hineingerissen | `beide_in_der_spalte` | Wer ist verletzt, wer ist noch oben | Wert nachreichen |
| Man geht über die Randkluft | `randkluft` | Brücke da oder offen, übersprungen, abgeseilt | erst nachsehen |
| Eine Wechte bricht, und jemand stürzt ins Seil oder kann gerade noch zurück | `wechte_bricht` | Auf welcher Seite, ins Seil gefallen oder zurückgesprungen | Wert nachreichen |
| Der Blitz schlägt ein und trifft jemanden | `blitz` | Wie schwer, wer sonst noch | Wert nachreichen |

### Körper und Kopf

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Jemand ist fast am Ende seiner Kraft | `erschoepft` | Nach wie vielen Stunden, auf oder ab, in welcher Höhe | nur schreiben |
| Jemand kann nicht mehr weiter | `leer` | Kann sitzen, muss getragen werden, wie weit bis zum Lager | Wert nachreichen |
| Finger oder Zehen werden taub | `kalt` | Finger oder Zehen, Handschuhe da oder nicht | Wert nachreichen |
| Man sieht nach und findet Erfrierungen | `erfroren` | Finger oder Zehen, wie schwer, eine oder mehrere | Wert nachreichen |
| Einer wärmt dem anderen die Füße oder Hände | `fuesse_waermen` | Füße oder Hände, hilft es oder nicht | Wert nachreichen |
| Jemand kühlt aus | `unterkuehlt` | Wie schwer, nass oder Wind oder Wartezeit | Wert nachreichen |
| Jemand ist völlig durchnässt | `durchnaesst` | Regen, Schnee, Bach, Schweiß, trockene Sachen da oder nicht | Wert nachreichen |
| Es fehlt Essen, und man spürt es | `hunger` | Seit wann, wie viel ist noch da | Wert nachreichen |
| Es gibt nichts mehr zu trinken | `durst` | Kein Wasser, kein Gas zum Schmelzen, seit wann | Wert nachreichen |
| Die Hitze macht jemandem zu schaffen | `hitze_krank` | Wie schwer | Wert nachreichen |
| Jemand ist leicht höhenkrank | `kopfweh` | In welcher Höhe, zum ersten Mal oder wieder | nur schreiben |
| Beim Husten bricht eine Rippe | `rippe_vom_husten` | Kann noch steigen oder nicht | Wert nachreichen |
| Eine offene Wunde hat sich entzündet | `wunde_entzuendet` | Welche Stelle, wie schwer | Wert nachreichen |
| Jemand sieht nach langer Sonne auf dem Schnee fast nichts mehr | `schneeblind` | Wie schwer, sieht gar nichts oder verschwommen | Wert nachreichen |
| Jemand hat sich leicht verletzt | `verletzt_leicht` | Welche Verletzung, wie passiert | Wert nachreichen |
| Jemand bekommt Medizin gegen ein Ödem | `medizin` | Welche, wie viel ist noch da | Wert nachreichen |
| Jemand nimmt Schmerztabletten oder Aufputschmittel | `tabletten` | Gegen Schmerzen oder zum Wachbleiben, wie viel ist noch da | Wert nachreichen |
| Jemand hat zu viele Tabletten genommen | `tabletten_zu_viel` | Wovon, wie schwer | Wert nachreichen |
| Jemandem geht es wieder besser | `besser` | Wovon erholt, nach wie langer Zeit | Wert nachreichen |
| Weiter unten lässt die Höhenkrankheit oder das Ödem nach | `tiefer_besser` | Wie viele Meter tiefer | Wert nachreichen |
| Jemand nimmt die Sauerstoffflasche | `flasche_an` | Die wievielte, Leistung, wie viele bleiben | Wert nachreichen |
| Die Flasche ist leer | `flasche_leer` | Noch eine da oder war es die letzte | Wert nachreichen |
| Das Atemgerät geht nicht mehr | `flasche_kaputt` | Vereist oder gebrochen, Ersatz da oder nicht | Wert nachreichen |
| Jemand kommt mit der Höhe gut zurecht | `angepasst` | In welcher Höhe | nur schreiben |
| Eine Verletzung oder Krankheit wird schlimmer | `wird_schlimmer` | Welche Krankheit oder Verletzung, was er nicht mehr kann | Wert nachreichen |
| Eine alte Verletzung bricht wieder auf | `alte_verletzung` | Welche, von wann | Wert nachreichen |
| Jemand erschrickt und muss sich sammeln | `schreck` | Wovor (Stein, Griff, Sturz, Lawine) | Wert nachreichen |
| Jemand gerät in Panik und klammert sich fest | `panik` | Wovor, wo er hängt oder steht | Wert nachreichen |
| Die Panik ist vorbei | `panik_vorbei` | Von selbst oder jemand hat geholfen | Wert nachreichen |
| Jemand beruhigt einen anderen | `beruhigt` | Wer wen, wovon | nur schreiben |
| Der Kopf ist müde, jemand zögert | `zoegert` | Vor welcher Stelle, was er sagt | Wert nachreichen |
| Die Verfassung ist schlecht, man klettert deshalb schlechter | `kopf_muede` | Woran man es merkt (Knoten falsch, etwas vergessen, langsam) | erst nachsehen |
| Jemand ist mit den Nerven am Ende und will nur noch hinunter | `will_nur_runter` | Warum (Unfall, Angst, Müdigkeit, Tod) | Wert nachreichen |
| Jemand trauert um einen Toten | `trauert` | Um wen, wie nah er stand | Wert nachreichen |
| Jemand macht einem anderen Mut | `mut_gemacht` | Wer wem, wovor | nur schreiben |

### Entscheiden und Team

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Nach verschiedenen Meinungen ist man sich einig | `einig` | Worauf man sich geeinigt hat (weiter, umkehren, warten) | Wert nachreichen |
| Der Führer lässt sich umstimmen | `fuehrer_umgestimmt` | Von wem, wozu | Wert nachreichen |
| Jemand geht trotz der ausgemachten Uhrzeit weiter | `umkehrzeit_gebrochen` | Wie viel zu spät, wie weit noch | Wert nachreichen |
| Man macht Treffpunkt und Uhrzeit aus | `treffpunkt` | Wo und wann | Wert nachreichen |
| Jemand entschuldigt sich, und der andere nimmt es nicht an | `entschuldigung_abgelehnt` | Wofür entschuldigt | Wert nachreichen |
| Einer nimmt dem anderen Last ab | `last_abgenommen` | Was, wie viele Kilo | Wert nachreichen |
| Man merkt, dass man angelogen wurde | `luege_gemerkt` | Wer hat was behauptet | erst nachsehen |
| Man darf Seile, Spur oder Lager einer anderen Gruppe benutzen | `teilen_erlaubt` | Seile, Spur oder Lager, von wem | Wert nachreichen |
| Eine andere Gruppe erlaubt nicht, dass man ihre Seile oder ihr Lager benutzt | `teilen_abgelehnt` | Seile oder Lager, von wem, warum | Wert nachreichen |
| Etwas ist anders, als es ausgemacht war, etwa steht das Lager woanders | `anders_als_abgemacht` | Was ist anders | erst nachsehen |

### Lager und Vorrat

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Die Hütte ist voll, man schläft auf dem Boden | `huette_voll` | Wie viele Leute, im Sommer oder am Wochenende | erst nachsehen |
| Die Schneehöhle ist fertig | `schneehoehle` | Wie lange gegraben, für wie viele | Wert nachreichen |
| Die Schneehöhle ist misslungen | `schneehoehle_misslingt` | Schnee zu hart, zu weich, zu wenig, keine Kraft | erst nachsehen |
| Man baut eine Mauer aus Schnee gegen den Wind | `windmauer` | Am Zelt oder im Freien | nur schreiben |
| Die Hütte ist zu, nur der Winterraum ist offen | `winterraum` | Holz und Decken da oder nicht, schon jemand drin | erst nachsehen |
| Das Lager liegt unter Schnee | `lager_verschneit` | Wie tief, wie lange gegraben | Wert nachreichen |
| Man legt die Zelte flach, bevor man das Lager verlässt oder ein Sturm kommt | `zelte_flachgelegt` | Vor dem Sturm oder vor dem Weggehen | Wert nachreichen |
| Es ist nichts mehr zu essen da | `vorrat_leer` | Essen, Gas oder beides, wie viele Tage bis unten | Wert nachreichen |
| Ab jetzt gibt es halbe Rationen | `halbe_rationen` | Wie viele Tage das reicht | Wert nachreichen |
| Man legt die Last ab und lässt sie dort | `depot` | Was liegt dort, wo, warum abgelegt (müde, dunkel, Wetter) | Wert nachreichen |
| Man findet das Depot wieder | `depot_gefunden` | Was war drin, wie lange gegraben | Wert nachreichen |
| Das Depot ist nicht zu finden oder weggeweht | `depot_weg` | Verschneit, verweht, was fehlt jetzt | Wert nachreichen |
| Im Lager wird Ausrüstung geflickt | `ausruestung_geflickt` | Welches Teil | Wert nachreichen |
| Etwas Kaputtes ist geflickt | `teil_geflickt` | Welches Teil, womit | Wert nachreichen |
| Das Flicken klappt nicht | `flicken_misslingt` | Welches Teil, was nun | Wert nachreichen |

### Leiter und Funk

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Der Funk bleibt stumm | `funk_stumm` | Batterie, zu weit, niemand antwortet, wie lange schon | erst nachsehen |
| Man erfährt über Funk oder von anderen, dass am Berg etwas passiert ist | `unfall_gehoert` | Wem, was, wo am Berg | Wert nachreichen |
| Der Leiter ändert den Plan | `plan_geaendert` | Was ist neu, warum (Wetter, Krankheit, Essen, Zeit) | Wert nachreichen |
| Der Leiter gibt jemandem einen Auftrag | `auftrag` | Welche Arbeit genau, wohin, mit wem | Wert nachreichen |
| Eine Aufgabe ist gut erledigt | `auftrag_erledigt` | Welche Arbeit | Wert nachreichen |
| Gipfelteam wird bestimmt | `nicht_im_gipfelteam` | Warum (müde, krank, andere sind stärker), Reserve oder nicht | Wert nachreichen |
| Versprechen auf den Gipfelplatz wird gebrochen | `versprechen_gebrochen` | Von wem, warum | Wert nachreichen |
| Posten fällt aus | `posten_frei` | Welcher Posten, warum | Wert nachreichen |
| Der Leiter sagt Ja, wenn man sich für eine Gruppe oder den Gipfel meldet | `melden_ja` | Wofür, mit wem | Wert nachreichen |
| Der Leiter lehnt ab, wenn man sich meldet, und sagt warum | `melden_nein` | Warum (müde, nicht angepasst, andere sind dran) | Wert nachreichen |
| Die Hochträger gehen heute nicht | `hochtraeger_weigern_sich` | Warum (Wetter, Gefahr, Tod, Lohn, Last) | erst nachsehen |
| Einer der Hochträger bleibt unten, die anderen gehen | `ein_hochtraeger_bleibt` | Warum (krank, Angst, müde) | erst nachsehen |
| Man fragt über Funk, und der Leiter ist einverstanden | `leiter_sagt_ja` | Worauf er antwortet | Wert nachreichen |
| Der Arzt sagt, dass jemand hinunter muss | `arzt_rat` | Wer muss hinunter, weshalb | Wert nachreichen |
| Man hat den Berg lange mit dem Fernglas angesehen | `fernglas` | Was er gesehen hat (Weg, Gefahr, Leute) | Wert nachreichen |
| Eine Erkundung ist zurück und weiß mehr über den Weg | `erkundung_zurueck` | Was sie wissen (Weg geht, Weg geht nicht, Gefahr) | Wert nachreichen |
| Die Lasten sind im oberen Lager | `lasten_oben` | In welchem Lager, was noch fehlt | Wert nachreichen |
| Nach einem Todesfall ist ein paar Tage Pause | `pause_nach_tod` | Um wen, wie viele Tage | Wert nachreichen |
| Nach einem Todesfall wird jeder gefragt, ob er weitermacht | `wer_macht_weiter` | Wer bleibt, wer geht | Wert nachreichen |
| Jemand verlässt die Tour und geht heim | `heimgehen` | Warum (verletzt, Streit, Trauer, Urlaub vorbei) | Wert nachreichen |
| Der Leiter bricht ab | `abbruch` | Warum (Zeit, Essen, Tote, Wetter, zu wenig Leute) | Wert nachreichen |
| Das Ziel geht nicht mehr, und jeder überlegt, was er jetzt macht | `anderes_ziel` | Welches | Wert nachreichen |
| Einer aus der Seilschaft fällt aus | `partner_faellt_aus` | Warum, was nun | Wert nachreichen |

### Andere Teams

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Man trifft eine andere Gruppe | `andere_gruppe` | Wer, wie viele, hinauf oder hinunter | Wert nachreichen |
| Eine Gruppe kommt von oben und erzählt, wie es dort ist | `andere_kommen_herunter` | Oben gewesen oder umgekehrt, was sie berichten | Wert nachreichen |
| Jede Gruppe geht für sich | `getrennt_weiter` | Wer trennt sich, warum | Wert nachreichen |
| Man geht an einer langsameren Gruppe vorbei | `ueberholt` | Wen | Wert nachreichen |
| An einer Engstelle muss man auf eine andere Gruppe warten | `engstelle` | Wo, wie viele warten, wie lange | Wert nachreichen |
| Eine andere Gruppe war zuerst oben | `andere_waren_zuerst` | Wer, wann | Wert nachreichen |

### Not und Rettung

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Man findet jemanden, der vor Jahren verschwunden ist | `toter_gefunden` | Wer, wenn man es erkennt, seit wann | erst nachsehen |
| Einer bringt einen anderen hinunter | `wird_begleitet` | Wohin, warum | Wert nachreichen |
| Sie rufen die Bergrettung selbst an, ab 1998 mit dem eigenen Telefon, vorher von einer bewirtschafteten Hütte | `ruft_an` | Vom Handy oder von der Hütte, wer kommt | nur schreiben |
| Von außen kann oder wird niemand kommen | `keine_hilfe` | Warum (zu hoch, zu weit, niemand da, Wetter) | Wert nachreichen |
| Der Hubschrauber kann bei diesem Wetter oder bei Nacht nicht fliegen | `hubschrauber_wartet` | Wetter oder Nacht, bis wann | Wert nachreichen |
| Die Rettung zu Fuß ist da | `rettung_da` | Zu Fuß oder Hubschrauber, wie viele, nach wie vielen Stunden | Wert nachreichen |
| Man konnte jemandem nicht mehr helfen | `rettung_gescheitert` | Zu spät, zu gefährlich, nicht hinuntergebracht | Wert nachreichen |
| Die Suche hat nichts gebracht | `suche_nichts` | Wo gesucht, wie lange, gehen sie wieder | Wert nachreichen |
| Jemand lässt einen anderen zurück | `zurueckgelassen` | Lebend mit Hoffnung, ohne Hoffnung, oder tot | Wert nachreichen |
| Ein Verletzter oder Kranker hält noch durch | `haelt_durch` | Wie lange schon, wie lange noch geschätzt | Wert nachreichen |
| Man kommt allein zurück, und die anderen sind schon fort | `leeres_lager` | Seit wann fort, was haben sie dagelassen | erst nachsehen |
| Man kommt nach langem Fehlen zurück, und die anderen sind noch da | `noch_jemand_da` | Wer hat gewartet, wie lange war man weg | Wert nachreichen |
| Jemand, den alle für tot hielten, kommt zurück | `todgeglaubter_zurueck` | Wie viele Tage fort, in welchem Zustand | Wert nachreichen |
| Eine ganze Seilschaft kommt nicht zurück oder stirbt zusammen | `seilschaft_tot` | Woran, wo, wie viele | Wert nachreichen |

### Gipfel und Ende

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Vor einem war noch nie jemand hier | `erste_oben` | Gipfel oder neue Route | Wert nachreichen |
| Oben findet man Zeichen, dass schon andere hier waren | `andere_waren_hier` | Steinmann, Fahne, Dose, von wem, wenn bekannt | erst nachsehen |
| Es ist nur der Vorgipfel, oder die Kraft reicht nicht weiter | `vorgipfel` | Wie weit ist es noch, was hält sie auf | Wert nachreichen |
| Man nimmt einen anderen Weg hinunter als geplant | `anderer_abstieg` | Welcher, warum | Wert nachreichen |
| Man kommt zurück, und nicht alle sind dabei | `zurueck_ohne` | Wer fehlt, tot oder vermisst | Wert nachreichen |
| Die Tour ist vorbei | `tour_zu_ende` | Oben gewesen oder nicht, alle gesund oder nicht | Wert nachreichen |

## B. Aufgeteilt, aber zu grob

### Schon aufgeteilt, aber noch zu grob

| Ereignis | Kennung | Aufteilen nach | Zu tun |
|---|---|---|---|
| Jemand ist tot | `tot` | Woran er starb (ist da), dazu wo, wie tief gefallen, wer ihn fand, gleich oder später | Wert nachreichen |
| Einer reißt die ganze Seilschaft mit | `absturz_seilschaft` | Wer zuerst fiel, warum der Stand nicht hielt, wie viele | Wert nachreichen |
| Etwas ist gerade noch gut gegangen | `beinahe` | Was fast geschah (Stein, Sturz, Lawine) | Wert nachreichen |
| Jemand kommt an einer Stelle nicht hoch und muss zurück oder rasten | `gescheitert` | Zu schwer, Griff gebrochen, keine Kraft, keine Haken, nass, beim wievielten Versuch | Wert nachreichen |
| Die Gruppe kehrt um | `umkehr` | Einer von acht Gründen, die das Programm schon führt (Wetter, Verhältnisse, Kraft, Krankheit, Unfall, Vorräte, zu spät, gerufen) | Wert nachreichen |
| Jemand will umkehren | `will_umkehren` | Derselbe Grund, gesagt vom Kletterer | Wert nachreichen |
| Jemand will weitergehen | `will_weiter` | Womit er es begründet (Wetter hält, nicht mehr weit, Zeit reicht) | Wert nachreichen |
| Jemand geht mit, ist aber nicht einverstanden | `murrt` | Worüber | Wert nachreichen |
| Jemand weigert sich mitzugehen | `weigert_sich` | Warum (zu gefährlich, zu müde, kein Vertrauen) | Wert nachreichen |
| Es kracht zwischen zweien | `streit` | Worum es geht | Wert nachreichen |
| Jemand hat sich ernsthaft verletzt | `verletzt_schwer` | Welche Verletzung (ist da), dazu wie passiert, kann er gehen oder nicht | Wert nachreichen |
| Jemand wird versorgt, verbunden, geschient oder gewärmt | `versorgt` | Was gemacht wurde (ist da), dazu ob es reicht | Wert nachreichen |
| Jemand ist krank | `krank` | Welche Krankheit (ist da), dazu wie schwer | Wert nachreichen |
| Das Lager ist weg, von einer Lawine, vom Eis oder vom Wind | `lager_weg` | Lawine, Eis oder Wind, was ist verloren | Wert nachreichen |
| Der Sturm hat ein Zelt zerstört | `zelt_kaputt` | Wind, Schneelast oder Stein, Ersatz da oder nicht | Wert nachreichen |
| Essen oder Gas reicht nicht mehr lange | `vorrat_knapp` | Essen oder Gas, für wie viele Tage | Wert nachreichen |
| Ein Lager ist aufgebaut | `lager_steht` | Welches Lager, wie hoch, wie viele Plätze | Wert nachreichen |
| Die Funkmeldung zur festen Zeit klappt | `funk_meldung` | Was gemeldet wird (alles gut, Wetter, krank, Ankunft) | Wert nachreichen |
| Der Leiter sagt, wie es weitergeht | `plan_steht` | Was morgen ansteht, wer was macht | Wert nachreichen |
| Das Gipfelteam wird bestimmt, und derjenige ist dabei | `gipfelteam` | Wer noch dabei ist, wann es losgeht | Wert nachreichen |
| Hilfe ist gerufen | `hilfe_gerufen` | Funk oder Bote (ist da), dazu wer kommt und wann | Wert nachreichen |
| Man sucht jemanden | `suche` | Wo sie suchen, wie viele, seit wann er fehlt | Wert nachreichen |
| Ein Gesuchter wird lebend gefunden | `gefunden_lebend` | In welchem Zustand, nach wie langer Zeit | Wert nachreichen |
| Ein Gesuchter wird tot gefunden | `gefunden_tot` | Woran, wo | Wert nachreichen |
| Jemand kommt nicht mehr allein hinunter | `braucht_hilfe` | Was er noch kann (gestützt gehen, gar nicht), wie weit hinunter | Wert nachreichen |
| Man steht oben | `gipfel` | Wie spät (ist da), dazu das Wetter, zu wievielt, Reserve bis zur Umkehrzeit | Wert nachreichen |
| Man steht am Fuß der Kletterei | `einstieg` | Tageszeit, Zustand der Wand, andere schon drin | nur schreiben |
| Man seilt ab | `abseilen` | Wie viele Seillängen noch, neu eingerichtet oder vorhandene Haken | Wert nachreichen |
| Es wird schwerer, und jemand muss vorsteigen oder man geht ohne Seil | `neue_stelle` | Wie schwer, wie lang, wer steigt vor | Wert nachreichen |
| Eine schwere Stelle ist geschafft | `stelle_geschafft` | Beim wievielten Versuch, wie lange gedauert | Wert nachreichen |

## C. Fehlt ganz

Die Kennungen sind Vorschläge. Wo „Regel bauen“ steht, kann es im Spiel noch nicht passieren.

### Rettung in Schritten (Merkliste 40)

| Lage | Kennung | Grundlage |
|---|---|---|
| Was man über den Notfall weiß: wer, wo zuletzt, was ihm fehlt, wie lange er noch hat | `rettung_lage` | Punkt 40 |
| Wer geht mit, was wird mitgenommen | `rettung_trupp` | Punkt 40 |
| Zwischenstand auf dem Weg hin, Zeit gegen Gefahr | `rettung_unterwegs` | Punkt 40 |
| Man findet etwas von ihm: Spur, Handschuh, Seil, Rufen | `rettung_spur` | Punkt 40 |
| Man ist bei ihm: ansprechbar, bewusstlos, tot | `rettung_erreicht` | Punkt 40 |
| Ein Stück hinunter ist geschafft, wie weit noch | `rettung_ablassen` | Punkt 40 |
| Lager, Straße oder Hubschrauber erreicht | `rettung_uebergabe` | Punkt 40 |
| Zu gefährlich, Nacht, Wetter, eigener Unfall | `rettung_abgebrochen` | Punkt 40 |
| Man ist selbst das Opfer und hört, wartet, gibt Zeichen | `selbst_opfer_warten` | Punkt 40 |
| Einem Helfer passiert etwas (steht heute nur als kurze Meldung in en.json) | `retter_verunglueckt` | vorhanden, ausbauen |
| Ohne Seil festgesessen: weder hinauf noch hinunter, wie gut man steht | `ohne_seil_fest` | Punkt 42 |
| Man ruft, und jemand antwortet oder niemand | `hat_mich_wer_gehoert` | Punkt 42 |

### Kleine Fehler (Merkliste 38)

| Lage | Kennung | Grundlage |
|---|---|---|
| Ein Fuß rutscht weg, man hält sich | `fuss_rutscht` | Punkt 38 |
| Man greift daneben und kommt zurück in die Stellung | `griff_verfehlt` | Punkt 38 |
| Die Kraft in den Armen geht aus, man muss ruhen | `unterarme_zu` | Punkt 38 |

### Was in der Expedition heute still geschieht

| Lage | Kennung | Grundlage |
|---|---|---|
| Heute wurden Meter Fixseil verlegt, bis wohin, wer | `arbeit_am_weg` | Merkliste 14 |
| Wer trägt was wohin (heute nur, wenn das Lager voll ist) | `lasten_unterwegs` | Merkliste 14 |
| Ein Zelt kommt in ein anderes Lager, hinauf (heute nur „Lager steht“) oder mit hinunter | `zelt_versetzt` | hinunter meldet das Programm nichts |
| Jemand lässt volle Flaschen im Lager | `flaschen_abgelegt` | Programm meldet nichts |
| Wer jetzt führt und warum | `neuer_leiter` | kein eigenes Ereignis |
| Gipfelversuch fällt aus oder wird verschoben, warum | `gipfelgang_abgesagt` | Programm kennt den Grund |
| Tag vergeht im Lager, weil es nicht passt, mit Grund | `wartet_auf_wetter` | Programm kennt 26 Gründe für einen Tag |
| Ein Vermisster schafft es selbst ins Lager zurück (heute kommt „Lager erreicht“) | `kommt_wieder_allein` | Programm meldet das Falsche |
| Jemand ist im Basislager wieder gesund und steigt auf | `genesen` | prüfen |

### Wand

| Lage | Kennung | Grundlage |
|---|---|---|
| Man erreicht ein Band und richtet sich ein, Platz für wie viele | `bivy_band` | mit den Bändern |
| Der Nachziehsack hängt fest, kostet Zeit | `sack_haengt` | entschieden 31.12.2026, Regel bauen |
| Der Stand ist schlecht, man baut ihn um | `stand_schlecht` | prüfen |
| Man geht bewusst ohne Seil los, die Route ist eingeübt oder nicht | `free_solo_los` | Merkliste 20 und 28 |
| Mitten in der Wand ohne Seil, ruhig oder unsicher | `free_solo_mitte` | Merkliste 20 |
| Jemand kommt mit einem Seil zu einem, der ohne Seil festsitzt | `seil_wird_gebracht` | Teil der Rettung, Regel steht im Konzept (P71) |

### Zeit und Wetter

| Lage | Kennung | Grundlage |
|---|---|---|
| Der neue Schnee ist fest genug, oder noch nicht | `schnee_setzt_sich` | ZAHLEN_OFFEN, Schnee |
| Die Sonne kommt in die Wand, erste Steine und Wasser | `schmelze_beginnt` | Programm rechnet es seit EICHEN-K |
| Man liegt Stunden hinter dem Plan, was heißt das | `zeit_verloren` | Programm rechnet es |
| Früh fertig, was macht man mit dem Rest des Tages | `tag_uebrig` | Merkliste 34 |

### Rückmeldung auf eigene Entscheidungen

| Lage | Kennung | Grundlage |
|---|---|---|
| Man ging trotz Warnung, es ging gut oder nicht | `warnung_uebergangen` | prüfen |
| Später zeigt sich, dass Umkehren richtig war, oder unnötig | `umkehr_war_richtig` | prüfen |

## D. Texte, die nie kommen

| Kennung | Lage | Was tun |
|---|---|---|
| `recht_behalten` | Es zeigt sich, dass jemand mit seiner Meinung recht hatte | Auslösen. Gehört zu „Rückmeldung auf eigene Entscheidungen“ in Teil C |
| `anders_als_abgemacht` | Etwas ist anders als ausgemacht | Auslösen oder streichen |
| `luege_gemerkt` | Man merkt, dass man angelogen wurde | Klären, ob es ausgelöst wird, sonst streichen |

## E. Andere Bereiche

| Bereich | Stand |
|---|---|
| Abenteuer | 70 Ereignisse, 122 Lagen. Dieselbe Durchsicht danach, mit den Erfahrungen vom Berg. |
| Kindheit, Leute, Beziehungen, Geld, Ruhm, Planung | Erst wenn FIX-11 und die offenen World Mode Themen fertig sind |
| Zuhause, Post, News | In der Ereignisliste stehen 136 Lagen, die nicht am Berg spielen. Sie gehören zu den World Mode Themen |

Findet der Programmierer beim Durchgehen eine weitere Lage, in der sich für den Spieler etwas ändert und nichts gesagt wird, kommt sie in Teil C dazu.

## F. Nachgesehen und mitgegeben (Chat S4c, 01.01.2027)

Alle Werte stehen je Ereignis in `spiel/TEXTWERTE.md`, das Programm zählt sie aus. Hier steht nur, was anders ist, als die Listen oben annehmen.

### Erst nachsehen (28)

| Kennung | Ergebnis |
|---|---|
| `firn_gefangen` | Meter und gehalten sind da. Ob es der Pickel war, rechnet das Spiel nicht |
| `griff_bricht` | Mit Seil oder ohne, Fels oder Eis (`boden`). Griff oder Tritt gibt es nicht |
| `abklettern` | `boden`, `wert`, und warum nicht abgeseilt wird |
| `alte_haken`, `haken_stecken` | Das Jahr der Route, wenn die Karte es kennt. Wer sie geschlagen hat, gibt es nicht |
| `andere_steigt_vor` | Warum gewechselt wurde und wer vorher vorstieg |
| `kein_zurueck` | Der Grund ist da |
| `fremde_spur` | Ob die Spur frisch ist oder von wem, gibt es nicht |
| `sicht_frei` | Was man sieht, gibt es nur als Gipfel gegenüber (`gegenueber`) |
| `sonne_auf_schnee` | Das Spiel meldet es nur, wenn die Brille verloren ist. Nie gehabt gibt es nicht |
| `dunkel_weiter` | Klettern oder gehen ist da. Eine Lampe gibt es im Spiel nicht |
| `lawine` | Auf dem eigenen Weg oder daneben. Wie groß, wird nur bei der gerechnet, die jemanden trifft |
| `eisschlag` | Gemeldet wird nur, was auf dem eigenen Weg niedergeht. Wie nah, gibt es nicht |
| `andere_ueber_ihnen` | Wer oben ist und wie viele |
| `schneebruecke` | Am Seil oder nicht. Knacken und Reihenfolge gibt es nicht |
| `randkluft` | Nichts davon gibt es |
| `kopf_muede` | Warum und vor welcher Stelle. Woran man es merkt, gibt es nicht |
| `luege_gemerkt`, `anders_als_abgemacht` | Gibt es am Berg nicht, beide gestrichen (Teil D) |
| `huette_voll` | Sommer und Wochenende |
| `schneehoehle_misslingt` | Wie lange gegraben. Warum sie misslingt, ist ein Wurf ohne Grund |
| `winterraum` | Nichts davon gibt es |
| `funk_stumm` | Wem der Ruf galt und der Grund |
| `hochtraeger_weigern_sich`, `ein_hochtraeger_bleibt` | Der Grund ist da |
| `toter_gefunden` | Wer und vor wie vielen Jahren |
| `leeres_lager` | Seit wie vielen Tagen. Was sie dagelassen haben, gibt es nicht |
| `andere_waren_hier` | Ob wenigstens die Route neu ist. Steinmann, Fahne oder Dose gibt es nicht |

### Wert nachreichen, aber es gibt ihn nicht

| Kennung | Was fehlt |
|---|---|
| `haken_reisst` | Wie viele Haken ausrissen |
| `treffpunkt` | Ort und Uhrzeit. Das Spiel trennt die Gruppe, ohne etwas auszumachen |
| `zoegert` | Was er sagt, ist Sache des Textes |
| `flasche_an` | Die Leistung. Wie viele noch da sind, steht in `flaschen` |
| `durchnaesst` | Ob trockene Sachen da sind |
| `wechte_bricht` | Auf welcher Seite |
| `sturm_vorbei` | Was er angerichtet hat. Wie lange er dauerte, ist da |

### Fehlt ganz (Teil C)

| Lage | Stand |
|---|---|
| `arbeit_am_weg`, `zelt_versetzt`, `flaschen_abgelegt`, `neuer_leiter`, `gipfelgang_abgesagt`, `wartet_auf_wetter`, `kommt_wieder_allein` | Neu gemeldet, mit Werten. Der Text fehlt noch, bis dahin bleibt es still. Bei `kommt_wieder_allein` gilt so lange der Satz zu `lager_erreicht` |
| `schmelze_beginnt`, `warnung_uebergangen`, `umkehr_war_richtig` | Neu gemeldet, Text fehlt noch |
| `recht_behalten` (Teil D) | Wird jetzt ausgelöst: Jemand wollte nicht weiter, man ging doch, und später kehren sie um |
| Rettung in Schritten | Gibt es seit RETTUNG unter anderen Kennungen: `einsatz_beginnt`, `bei_ihm`, `wird_getragen`, `gerettet`, `einsatz_abgebrochen`, `sitzt_fest` (mit `seil` ohne), `rufen_gehoert`, `rufen_ohne_antwort` |
| `fuss_rutscht` | Gibt es schon |
| `lasten_unterwegs` | Steht in `auftrag`: `arbeit` ist `lasten_tragen`, dazu `zu_lager` und `mit` |
| `bivy_band` | `platz_erreicht` und `biwak` |
| `free_solo_los`, `free_solo_mitte` | `einstieg` und `neue_stelle` mit `seil` nein, `ohne_seil` mit `grund` freiwillig oder kein_seil |
| `schnee_setzt_sich` | `will_warten` mit `grund` schnee |
| `zeit_verloren` | `bis_umkehrzeit` bei jedem Ereignis, dazu `zu_langsam` |
| `genesen` | `besser` mit `verletzung` |
| `seil_wird_gebracht` | `bei_ihm`, ob ein Seil dabei ist, fehlt noch |
| `sack_haengt`, `stand_schlecht`, `griff_verfehlt`, `unterarme_zu`, `tag_uebrig` | Dafür braucht es erst eine Regel, nicht gebaut |
