# Liste 4: Kommentare im World Mode, die behaupten, was gilt oder aus ist. Aus dem Stammordner laufen lassen.
import re, glob
stark = re.compile(r'\b(nie|niemals|niemand|immer|nur|höchstens|mindestens|abgeschaltet|noch nicht|nicht mehr|gibt es nicht|gilt|jeder|jede|keiner|kein)\b', re.I)
aus = re.compile(r'abgeschaltet|ausgeschaltet|noch nicht|gibt es (heute |noch )?nicht|fehlt noch|vorläufig|solange|bis dahin|nicht gebaut|heute noch', re.I)
zeilen = []
for f in sorted(glob.glob('spiel/kern/Karriere/**/*.cs', recursive=True)):
    for i, z in enumerate(open(f, encoding='utf-8'), 1):
        m = re.search(r'//[/]?(.*)$', z)
        if not m: continue
        t = re.sub(r'<[^>]+>', ' ', m.group(1)).strip()
        if stark.search(t) or aus.search(t):
            zeilen.append((f.replace('spiel/kern/Karriere/', ''), i, 'aus' if aus.search(t) else 'gilt', t))
with open('spiel/redwm/g/liste4_kommentare.tsv', 'w', encoding='utf-8') as o:
    for z in zeilen: o.write('\t'.join(map(str, z)) + '\n')
print(len(zeilen), sum(1 for z in zeilen if z[2] == 'aus'))
