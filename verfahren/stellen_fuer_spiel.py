#!/usr/bin/env python3
"""Sammelt aus den Karten alle Stellen, deren Name sich im Spiel ändern kann (Merkliste 54, KARTEN-S 7), nach daten/stellen.json.

Aufruf: python3 verfahren/stellen_fuer_spiel.py ORDNER_MIT_DEN_KARTEN
Nach jedem Lauf von menschenstellen.py noch einmal starten. Das Spiel liest nur diese eine Datei, auch für Berge, deren Karte gerade nicht geladen ist.
"""
import glob, json, os, re, sys

KARTEN = sys.argv[1]
ZIEL = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'daten', 'stellen.json')

# Echte Stellen, die schon vor 1963 nach einem Menschen hießen: welcher Teil des Namens der Mensch ist.
# Was ein Ereignis nennt (Umkehrpunkt, Absturzstelle, Vereinigung mit einer Route), hat im World Mode keinen Namen.
MENSCH = re.compile(r"^(Hillary|Norton|House|Rébuffat|Whymper|Bonatti|Burgener|Hinterstoisser|Corti|Biner|Marinelli|Lochmatter|Winkler|Dolt|Salathé|Robbins|Harding|Durrance|Löw|Merkl|Welzenbach|Browne|Cassin|Cook|Washburn|Schmid-Krebs|Oppel|Dülfer|Rossi|Botzong|Schöllhorn|Pallavicini|Pooli|Ampferer|Robinson|Winnie|Lamb|Koven|Schwartz|Mackinder)")
HINTEN = re.compile(r"^(Fissure|Echelle|Canalone) (\S+)$")
# Gipfel und Scharten behalten ihren echten Namen
ECHT = re.compile(r'^(Kraepelin-Spitze|Gillman|Brèche )')
EN = {'Kamin': 'Chimney', 'Riss': 'Crack', 'riss': 'Crack', 'pfeiler': 'Pillar', 'Platte': 'Slab', 'platte': 'Slab', 'Quergang': 'Traverse', 'Biwak': 'Bivouac', 'Turm': 'Tower', 'Eisfeld': 'Icefield', 'Rinne': 'Gully', 'rinne': 'Gully',
      'Schulter': 'Shoulder', 'Verschneidung': 'Dihedral', 'band': 'Ledge', 'Überhang': 'Overhang', 'Spitze': 'Peak', 'Wand': 'Wall', 'Bänder': 'Ledges', 'Couloir': 'Couloir'}


def muster(name):
    """Aus „House-Kamin“ wird („{Name}-Kamin“, „{Name} Chimney“), nichts, wenn kein Mensch darin steht."""
    kurz = re.sub(r'\s*\([^)]*\)', '', name)
    kurz = re.sub(r' auf [\d.]+ Fuß$', '', kurz)
    if m := HINTEN.match(kurz):
        return m.group(1) + ' {Name}', m.group(1) + ' {Name}'
    if not (m := MENSCH.match(kurz)):
        return None
    rest = kurz[m.end():]
    if not rest or ' 1' in rest:
        return None
    wort = rest.lstrip("-s' ")
    if wort in EN and (rest[0] == '-' or rest[0].islower() or rest[0] == ' '):
        # Zusammengeschrieben klingt ein fremder Name schlecht, deshalb immer mit Strich
        return '{Name}-' + wort[0].upper() + wort[1:], '{Name} ' + EN[wort]
    return '{Name}' + rest, '{Name}' + rest


aus, anzahl = {}, 0
for pfad in sorted(glob.glob(os.path.join(KARTEN, 'massiv*', 'orte.json'))):
    d = json.load(open(pfad, encoding='utf-8'))
    orte = d if isinstance(d, list) else d['orte']
    routen = json.load(open(pfad.replace('orte.json', 'routen.json'), encoding='utf-8'))
    routen = routen if isinstance(routen, list) else routen['routen']
    liste = []
    for nr, o in enumerate(orte):
        if 'name_ab' not in o and 'name_art' not in o and 'an_stelle' not in o or ECHT.match(o['name']):
            continue
        x = {'ort': nr, 'name': o['name'], 'feld': o.get('feld', -1)}
        if 'name_ab' in o:
            x['ab'] = o['name_ab']
        for a, b in (('name_lage', 'lage'), ('name_lage_en', 'lage_en')):
            if o.get(a):
                x[b] = o[a]
        art = o.get('name_art')
        if art:
            x['de'], x['en'] = art['de'], art['en']
        elif 'an_stelle' not in o and o.get('name_ab', 9999) < 1963 and (m := muster(o['name'])):
            x['de'], x['en'] = m
        if 'de' in x and (da := [r['id'] for r in routen if x['feld'] in (r.get('felder') or [])]):
            x['routen'] = da
        s = o.get('an_stelle')
        if s and s.get('ort') is not None:
            x['an'] = s['ort']
            for a, b in (('text', 'text'), ('text_en', 'text_en'), ('lage', 'wo'), ('lage_en', 'wo_en'), ('vorher_lage', 'wo_vorher'), ('vorher_lage_en', 'wo_vorher_en')):
                if s.get(a):
                    x[b] = s[a]
        liste.append(x)
    if liste:
        aus[os.path.basename(os.path.dirname(pfad))] = liste
        anzahl += len(liste)
json.dump({'stand': 'aus den Karten, verfahren/stellen_fuer_spiel.py',
           'regel': 'ort und feld sind die Nummern auf der Karte. ab: seit wann die Stelle so heißt. lage: wie sie vorher heißt. de und en: das Muster für einen Namen. routen: die Routen der Karte, die hindurchgehen. an: sie gehört zu dieser Stelle und wechselt den Namen mit.',
           'karten': aus}, open(ZIEL, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print(anzahl, 'Orte auf', len(aus), 'Karten')
