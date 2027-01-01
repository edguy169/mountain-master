# Sortiert die Vergleiche: welche sind überhaupt ein Tor, welche nur Rechnen oder Aufbau. Aufruf vom Wurzelordner.
import re, collections, pathlib
rows = [l.split('\t') for l in open('spiel/redwm/f/liste3/grenzen.tsv').read().splitlines()]
def klasse(r):
    art, datei, zeile, methode, code = r
    c = re.sub(r'"[^"]*"', '""', code.split('//')[0])
    teile = re.findall(r'[^;&|?{}()]*(?:\([^()]*\))?[^;&|?{}]*(?:>=|<=| < | > )[^;&|?{}]*', c)
    if re.search(r'JsonArray|JsonNode|JsonObject|teil\[|\bo\["', code): return 'kein Tor: Speichern und Laden'
    ops = len(re.findall(r'>=|<=| < | > ', re.sub(r'=>', ' ', c)))
    leer = len(re.findall(r'(?:\.Count(?:\(\))?|\.Length|\.Count\([^()]*\)) ?(?:> 0|>= 1|< 1)\b', c))
    index = len(re.findall(r'\b[ijmn] < [\w.]+(?:Count|Length)\b|IndexOf\([^)]*\) ?(?:>= 0|< 0)|\bfor \([^;]*;[^;]*(?:<|>)[^;]*;', c))
    reihe = len(re.findall(r'if \((\w+) (?:is null \|\| )?[\w.]+ (?:<|>) (\w+)[\w.]*\) \w+ = ', c))
    if ops and ops <= leer + index + reihe: return 'kein Tor: leer, Nummer in der Liste oder Größtes suchen'
    return 'Tor'
out = [(klasse(r), *r) for r in rows]
pathlib.Path('spiel/redwm/f/liste3/klassen.tsv').write_text(''.join('\t'.join(o) + '\n' for o in out))
print(collections.Counter((o[0], o[1]) for o in out if o[0] != 'Tor'))
print(collections.Counter(o[0] for o in out))
print(collections.Counter(o[1] for o in out if o[0] == 'Tor'))
