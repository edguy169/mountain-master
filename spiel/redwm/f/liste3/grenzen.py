# Liste 3: jeder Vergleich in der Karriere, der etwas erlaubt, verbietet oder auslöst. Aufruf vom Wurzelordner.
import re, pathlib, collections
W = pathlib.Path('spiel/kern/Karriere')
kopf = re.compile(r'^    (?:(public|private|internal|protected)[^=(]*?\s)?([A-Za-zÄÖÜäöü_]+)\s*(?:<[^>]*>)?\(')
typ = re.compile(r'^\s*public\s+(bool|[A-Z]\w*(?:nein|antwort|grund|Nein|Antwort)\??)\s+\w+\(')
vergleich = re.compile(r'(>=|<=| < | > )')
geld = re.compile(r'Konto\(|\.Stand\b|Preis|Betrag|Urlaubsrest|Kredit|Zahle\(|Kosten|Schulden|\.Rest\b|Miete')
leute = re.compile(r'Leute\.Count|\.Count(\(\))? ?(<|>|>=|<=)|Alter\(|Posten|Gaeste|Kletterer')
frist = re.compile(r'Heute|Abreise|Rueckkehr|AddDays|AddMonths|AddYears|DayNumber')
rows = []
for f in sorted(W.rglob('*.cs')):
    methode, tor = '', False
    for nr, z in enumerate(f.read_text().splitlines(), 1):
        s = z.strip()
        m = kopf.match(z)
        if m: methode, tor = m.group(2), bool(typ.match(z))
        if s.startswith('//') or s.startswith('///'): continue
        code = re.sub(r'"[^"]*"', '""', s.split('//')[0])
        code = re.sub(r'=>|<[A-Za-z?\[\], ]+>', ' ', code)
        if not vergleich.search(code): continue
        if re.match(r'for \(', code) and len(vergleich.findall(code)) == 1: continue
        art = 'Geld' if geld.search(code) else 'Tor' if tor else 'Leute' if leute.search(code) else 'Frist' if frist.search(code) else 'Rest'
        rows.append((art, str(f.relative_to(W)), str(nr), methode, s.replace("\t", " ")))
(pathlib.Path('spiel/redwm/f/liste3/grenzen.tsv')).write_text(''.join('\t'.join(r) + '\n' for r in rows))
print(len(rows), dict(collections.Counter(r[0] for r in rows)))
