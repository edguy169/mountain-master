# Bericht FIX-10

25.12.2026. Auftrag `spiel/AUFTRAG_FIX.md`, Abschnitt FIX-10. Konzept v452.

Alle Funde aus RED3-C und RED3-K, die im Auftrag stehen, sind nachgestellt und behoben. Jede neue Prüfung lief auch gegen den Stand vor FIX-10 (`e2378148`) und war dort rot. Sie stehen in `spiel/kern.tests/Karriere/Fix10/`.

## 1. Die zwei schweren Funde

| Fund | Nachgestellt | Behoben | Prüfung |
|---|---|---|---|
| A1 Welt geht nach dem Laden anders weiter | Ja, mit Saat 11 am 4.7.1965 | Ein offenes Blatt wird geschlossen, sobald darauf eine neue Route entsteht | `Ein_offenes_Blatt_kennt_die_neuen_Routen` |
| A2 Am Tag der Rückkehr nicht wieder los | Ja | Wer heute heimkommt, ist erst zuhause und fährt dann los | `Am_Tag_der_Rueckkehr_darf_man_gleich_wieder_los` |
| Zwanzig Welten bis 1970 | | | Zwanzig Welten, 1.100 mal gespeichert und geladen, 432.800 mal nachgeschlagen, keine einzige Abweichung (`Zwanzig_Welten_bleiben_gleich`, nur mit `MM_FIX10=1-20`) |

## 2. RED3-C

| Fund | Behoben | Prüfung |
|---|---|---|
| B1 Eigener Urlaub und Fahrt doppelt | Jeder freie Tag zählt nur einmal | `Eigener_Urlaub_und_Fahrt_zaehlen_jeden_Tag_nur_einmal` |
| B2 Krank mit geplanter Fahrt kostet anders | Gleicher Lohn mit und ohne Fahrt | `Wer_krank_ist_verliert_mit_und_ohne_geplante_Fahrt_denselben_Lohn` |
| B3 Gewählter Beruf fällt zurück | Die wartende Stelle ist dann vergessen | `Der_selbst_gewaehlte_Beruf_bleibt` |
| B4 Fahrt im nächsten Jahr nimmt den alten Beitrag | Es zählt das Jahr der Abreise | `Eine_Fahrt_im_naechsten_Jahr_nimmt_den_Beitrag_des_naechsten_Jahres` |
| B5 Eistraining auf der Südhalbkugel | Um sechs Monate verschoben | `Im_Sueden_lernt_man_Eis_zuhause_im_Juli` |
| B6 Klettergarten wie zuhause (gleich R7) | Dort geht es über 6 hinaus | `Im_Klettergarten_geht_es_ueber_sechs_hinaus` |
| C1 Kredit nach einer Trennung | Beide tragen je die Hälfte | `Nach_einer_Trennung_ist_der_Kredit_noch_ganz_da` |
| C2 Studenten beim Zuspätkommen | Nur Tage vom Nebenjob, mit dem richtigen Tageslohn | `Studenten_verlieren_beim_Zuspaetkommen_nur_Tage_vom_Nebenjob` |
| C3 Alter der Kinder um Schaltjahre | Monat und Tag verglichen | `Kinder_werden_am_richtigen_Tag_aelter` |
| Vermutung 1, Vertragsgeld bei Absage | Stimmte, kommt jetzt zurück | `Bei_einer_Absage_kommt_auch_das_Geld_aus_dem_Vertrag_zurueck` |
| Vermutung 2, Reisetage nach einem neuen Leiter | Stimmte, wird neu gerechnet | `Faellt_der_Leiter_aus_zaehlt_die_Reise_des_neuen` |

## 3. RED3-K

| Fund | Behoben | Prüfung |
|---|---|---|
| R2 Wohnen und Essen | Wirken auf Kräfte und Verfassung. Beim Spieler zählt jeder Tag, wie er ihn verbracht hat | `Wohnen_und_Essen_entscheiden_wie_schnell_man_sich_erholt` |
| R3 Lernen bei der Arbeit | Alle Berufe aus der Tabelle, auch Lehramt. Passende Arbeit hält die Form | `Bei_der_Arbeit_lernt_man`, `Schwere_Arbeit_haelt_den_Spieler_in_Form` |
| R6 Flasche ab 7.000 m | Halbe Punkte, Schwere 0,5 weniger | `Mit_Flasche_lernt_man_ab_7000_Metern_halb_so_viel` |
| R8 Rückblick am Monatsende | Geld, Arbeit, Training, Gesundheit und Reisen, in Worten und kurz | `Der_Rueckblick_zeigt_Geld_Arbeit_Training_Gesundheit_und_Reisen` |
| R9 Hilfe und Notlagen | Hilfe für andere bringt 60 Punkte, auf Expeditionen zählen Notlage, Nacht draußen und Führen in der Not | `Wer_scheitert_...`, `Auch_auf_einer_Expedition_lernt_man_aus_Notlagen` |
| R10 Hausberge | 90 % der Felder bekannter Routen bis 250 km, nach einem Umzug erst nach zwölf Monaten | `Seine_Hausberge_kennt_man_fast_ganz` |
| R11 Gescheiterte Seillänge | Ein Viertel | `Wer_scheitert_lernt_ein_Viertel_und_wer_hilft_lernt_fuers_Ueberleben` |
| R12 Genau 6 und 10 Stunden | Zählen zur leichteren Stufe | `Genau_sechs_und_genau_zehn_Stunden_zaehlen_zur_leichteren_Stufe` |
| R13 Geburtstag statt 1. Januar | Nichts geändert, so entschieden (P343) | |
| R14 Lebensart ab dem nächsten Monat | Ja | `Eine_neue_Lebensart_gilt_ab_dem_naechsten_Monat` |
| R15 Zwölf Monate Schulden | Eine Stufe tiefer, Auto nur mit offenen Raten | `Nach_einem_Jahr_Schulden_geht_es_nur_eine_Stufe_tiefer` |
| R16 Alpenverein doppelt | Im Beitrittsjahr einmal | `Der_Alpenverein_kostet_im_ersten_Jahr_nur_einmal` |
| R17 Zelt mit arbeitendem Partner | Geht nicht mehr | `Ins_Zelt_geht_es_nicht_wenn_der_Partner_voll_arbeitet` |
| R18 Stiftung ohne Route | Beim Spieler abgelehnt, siehe Frage 1 | `Eine_Stiftung_will_die_Route_wissen` |
| R19 Kameramann beim Film | 50 M am Tag | `Beim_Film_bekommt_der_Kameramann_seinen_Tageslohn` |
| R20 Erspartes am Anfang | Hängt an Alter und Land | `Erspartes_haengt_an_Alter_und_Land` |
| R21 Baltoro Kangri | Schon bezahlt wie die anderen 19 | `Auch_der_Baltoro_Kangri_ist_schon_bezahlt` |
| R22 Ein Freund zu wenig | Abgezogen wird nur, wer wirklich einen festen Partner hat | `Wer_keinen_festen_Partner_hat_hat_nicht_weniger_Freunde` |
| R25 Yosemite | Alle acht Ziele im Tal haben jetzt das Wetter und die guten Monate vom Yosemite. Die anderen elf Gegenden der Liste hatten schon Ziele | `Im_Yosemite_klettert_man_im_Fruehjahr_und_Herbst` |

## 4. Herrenlose Anfragen

| Anfrage | Stand | Prüfung |
|---|---|---|
| 25 Kartenliste | Acht Ziele nachgetragen, sechs bewusste Ausnahmen mit Grund, Probe grün | `verfahren/spiel/karten_probe.py` |
| 30 Körper, Fahrpreis | Erledigt | `Vom_Berg_kommt_alles_mit_nach_Hause`, `Fuer_den_Umzug_gibt_es_einen_Fahrpreis` |
| 35 Gäste und Legenden, drei Teams schon am Berg | Erledigt | `Gaeste_und_Legenden_sind_keine_Organisatoren` |
| 36 Ausrüstung am Berg | Kern erledigt, das Packen gehört den Seiten | `Vom_Berg_kommt_alles_mit_nach_Hause` |
| 37 Rettung, entschuldigt, eigenes Auto, Bergführer | Erledigt | `Vom_Berg_...`, `Das_eigene_Auto_faehrt_mit_und_man_teilt_sich_das_Benzin`, `Bergfuehrer_der_Gegend_sind_in_der_Naehe` |

## 5. Stellen, die keine Prüfung bemerkt hat

Jede wurde noch einmal verdreht. Alle zwölf werden jetzt bemerkt.

| Verdreht | Prüfung |
|---|---|
| Verletzte fahren trotzdem los | `Verletzte_fahren_nicht_mit` |
| Geld aus dem Topf wird unterwegs nie benutzt | `Was_im_Topf_liegt_zahlt_unterwegs_zuerst` |
| Eingeladene zahlen mit | `Eingeladene_zahlen_nichts_in_die_Kasse` |
| Krank kostet keinen Lohn | `Wer_krank_ist_bekommt_keinen_Lohn` |
| Niemand stirbt im Alter | `Alte_Leute_sterben` |
| China nimmt immer auf | `China_nimmt_in_der_Kulturrevolution_niemanden_auf` |
| Raub nimmt kein Geld, kein Schutzgeld | `Raeuber_nehmen_Geld_und_in_Nepal_kostet_es_Schutzgeld` |
| Speichern vergisst, was von einer fernen Fahrt schon bekannt ist, und ferne Verletzungen ohne Ausfall | `Ferne_Verletzungen_legen_einen_flach_und_nach_dem_Laden_passiert_nichts_doppelt` |
| Speichern vergisst das Buchungsbuch | `Das_Buchungsbuch_ueberlebt_das_Laden` |
| Bergführer sterben nie beim Führen | `Fuehren_ist_nicht_ungefaehrlich` |

## 6. Expeditionen ab 4.850 m

Berge ab 4.850 m ohne Hütte sind jetzt überall Expeditionen, in Planung, Geld und bei den fernen Touren (`IstExpedition`). Denali, Logan und Vinson gehen mit Lagern. Mit Hütte bleiben Kilimandscharo, Mount Kenya, Elbrus und ein paar mehr normale Touren. Prüfung `Ab_4850_Metern_ohne_Huette_geht_es_mit_Lagern`.

## Drei Welten bis Ende 1985

Drei Welten mit 1.000 Leuten, die dritte mit Spieler, gezählt wie in RED3-K. Die Prüfung dazu heißt `DreiWelten` und läuft nur auf Wunsch (`MM_DREIWELTEN=1`, `2` oder `3`).

| Kam vor | RED3-K | Jetzt |
|---|---|---|
| Kündigungen | 13, 9, 1 | 4, 2, 0 |
| Verträge mit Förderern | 468, 471, 455 | 399, 417, 422 |
| Verträge mit Firmen | 131, 131, 136 | 136, 123, 133 |
| Verlagsverträge | in allen drei | 745, 752, 754 |
| Zusagen von Stiftungen | in allen drei | 109, 102, 100 |
| Tote am Berg | in allen drei | 277, 258, 269 |
| Tote im Alter | nicht genannt | 68, 63, 83 |
| Herzinfarkt | 4, 4, 5 | 2, 1, 6 |
| Schlaganfall | nicht genannt | 4, 3, 0 |
| Raub | 3, 2, 2 | 5, 7, 5 |
| Entführung | 1, 2, 1 | 2, 1, 2 |
| Film | nie | 2, 1, 1 |

Nie kamen Umzug, Kinder, Ehrungen und Verträge mit Verein oder Staat vor, aus denselben Gründen wie in RED3-K. Bei den Kündigungen hat RED3-K offenbar anders gezählt, derselbe Lauf vor FIX-10 ergab in Welt 1 auch 4. Niemand war auf zwei Fahrten gleichzeitig.

Was sich gegen denselben Lauf vor FIX-10 geändert hat (Welt 1): Führung liegt am Ende im Schnitt bei 3,9 statt 3,5, Ausdauer bei 6,1 statt 5,7, Kraft bei 5,8 statt 5,4, weil man bei der Arbeit lernt. 1.857 statt 954 von rund 30.000 Fahrten platzen, denn es fehlt öfter das Geld (11.376 statt 7.990 Absagen deswegen). Der Grund ist vermutlich, dass junge Leute mit weniger Erspartem anfangen (R20) und Berge ab 4.850 m jetzt Expeditionen sind. Die echte Planung sollte vorher auf das Geld schauen (`KannBezahlen`), der Platzhalter tut es nicht.

## Prüfläufe

- `WeltTests` grün. Zwei Wochen mit 1.000 Leuten dauern 0,3 bis 0,5 Sekunden, nach 50 Jahren 0,3 (vorher bis 0,6). Einmal war die Prüfung nach 50 Jahren knapp rot, beim zweiten Mal allein auf dem Rechner grün. Die Messung schwankt.
- Die längste einzelne Woche in 23 Jahren dauert 1,7 Sekunden, erlaubt sind 2. Die ganzen 23 Jahre dauern rund ein Zehntel länger als vor FIX-10, weil es mehr Expeditionen gibt.
- Der Gesamtlauf am Ende brach nach etwa zwei Dritteln ab, weil der Speicher nicht reichte. Die fehlenden Prüfungen liefen danach einzeln, es ist also alles einmal gelaufen. Alles aus der Karriere ist grün.
- Die Prüfung der Wetterzonen erwartete für das Yosemite noch die alte Zone, sie ist angepasst.

Diese Prüfungen sind rot und gehören nicht zu FIX-10.

| Prüfung | Woher |
|---|---|
| `Fix6Tests.Fund_7_Zu_Ende_ist_es_erst_unten`, `Fix6Tests.Andere_Teams_mit_Lagern_kennen_Rivalen_und_Zuschauer` | Seit EICHEN-C (`282920f9`). **Am Berg geht es nach dem Laden anders weiter.** Vor diesem Stand grün |
| `Fix5bTests` (3), `Fix6Tests.Fund_2_Weniger_Lager_teilt_neu_ein` | Vor EICHEN-C grün, am Berg wird noch geeicht. Nach dem letzten Zwischenstand nicht noch einmal gelaufen |
| `SpaehenTests.Alle_zwei_Wochen_nachrechnen` | Schon vor FIX-10 rot, Regeln am Berg |
| `MengenTests.Speicher_Spielstand_und_Zeit_wachsen_nur_mit_der_Zahl` | Braucht 5,1 statt 5 Sekunden, schon vor FIX-10 zu langsam |

## Fragen, jeweils mit Vorschlag

1. **Stiftung ohne Route.** Die anderen Kletterer nennen bis zur Planung nie eine Route. Würden sie deshalb abgelehnt, bekäme niemand mehr Geld von einer Stiftung. Vorschlag: Bis dahin gilt die Regel nur für den Spieler, mit WM-PLANUNG für alle. So ist es gebaut.
2. **Klettergarten.** Wie viel ein Tag dort bringt, steht nicht im Konzept. Vorschlag: so viel wie ein Trainingstag, nur ohne die Grenze bei 6. So ist es gebaut. Stürzen kann man dort noch nicht, das fehlt weiter und sollte in ein Paket.
3. **Wohnen und Verfassung.** Die Tabelle nennt für die Wohnung nur Prozente. Vorschlag: Sie zählen als Aufschlag auf die Punkte vom Essen, im Haus mit gutem Essen also 4,6 statt 4 am freien Tag. So ist es gebaut.
4. **Hütten.** In unserer Hüttenliste fehlen Elbrus, Kasbek, Popocatépetl, Iztaccíhuatl und Pico de Orizaba. Sie stehen als Berge mit Hütte in `daten/fern.json`, aus dem Kopf und nicht nachgeschlagen. In Ecuador und Kolumbien gelten die Vulkane vorerst als Expedition. Vorschlag: Beim nächsten Mal an der Hüttenliste nachtragen.
5. **Notlage auf einer Expedition.** Wer zählt als dabei? Vorschlag: der Betroffene und alle höchstens ein Lager entfernt, jeder einmal je Fahrt. So ist es gebaut.
6. **Mitfahren im Auto.** Vorschlag: Wer in der Nähe wohnt, fährt mit, wenn es für jeden billiger ist und sie rechtzeitig ankommen. So ist es gebaut.
7. **Getrennte Karten.** Batura und Hispar, die beiden in der Cordillera Darwin und die beiden im Hindukusch liegen unter 30 km auseinander und gehörten nach der Regel zusammen. Sie sind schon einzeln gebaut. Vorschlag: so lassen.
8. **Expeditionen des Spielers.** Beim Nachsehen aufgefallen, kein Fund aus RED 3: Von einer selbst gespielten Expedition bringt der Spieler noch keine Lernpunkte mit nach Hause, nur von Touren. Vorschlag: in FIX-9 (Welt und Berg verbinden) aufnehmen.


## Abnahme durch den Betreuer (26.12.2026)

Die Prüfungen zu FIX-10 liefen hier alle grün (49), auch gleiche Welt nach dem Laden. Angenommen, alle acht Fragen wie vorgeschlagen. Frage 1 macht das Thema Planung, Frage 8 FIX-9. Stürzen im Klettergarten zuhause gehört zum Thema Seiten. Die roten Prüfungen am Berg sind mit EICHEN-C behoben.
