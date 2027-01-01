import collections,re,glob
exec(open('/tmp/v/zusammen.py').read())
I=[l.split('\t') for l in open('/tmp/felder.tsv',encoding='utf-8').read().split('\n') if l]
natur={}
for a in ['knopf','expedition','abenteuer','szenen']:
    for l in open(f'/tmp/n/{a}.tsv',encoding='utf-8'):
        p=l.rstrip('\n').split('\t')
        if l.startswith('#') or p[0]=='FEHLER': continue
        k=p[0].split(' ')[0].replace('+Werte','').replace('+Bild','')
        natur[k]=natur.get(k,0)+int(p[1])
def schreiber(p):
    out=[]
    for w in p[4].split(' | '):
        m=re.match(r'(\S+) (\S+)(.*)',w)
        if not m: continue
        meth=m[2].split('.')[-1]
        if meth in('ctor','Laden','Lade','cctor') or '[ctor]' in m[3]: continue
        out.append(w)
    return out
FEST={'Erzaehler._eig':'Zwischenspeicher, wird bei Bedarf aus gespeicherten Dingen neu gebildet (Schreibstelle angesehen)','Erzaehler._luecke':'Zwischenspeicher, wird bei Bedarf aus gespeicherten Dingen neu gebildet (Schreibstelle angesehen)','WeltAmBerg._erdbeben':'Zwischenspeicher, wird bei Bedarf aus gespeicherten Dingen neu gebildet (Schreibstelle angesehen)','Beziehungen._wesen':'Zwischenspeicher, wird bei Bedarf aus gespeicherten Dingen neu gebildet (Schreibstelle angesehen)','Bergtour._karteNr':'Zwischenspeicher, wird bei Bedarf aus gespeicherten Dingen neu gebildet (Schreibstelle angesehen)','Bergtour._tourName':'Zwischenspeicher, wird bei Bedarf aus gespeicherten Dingen neu gebildet (Schreibstelle angesehen)','Expedition.AndereDa':'Anschluss, wird beim Laden neu gesetzt (SpielkernTeams.cs:237)','Expedition.BesucheAndere':'Anschluss, wird beim Laden neu gesetzt (SpielkernTeams.cs:237)','Expedition.Notruf':'Anschluss, wird vor jedem Rechnen neu gesetzt','Expedition.SelbstGewaehlt':'wird vor jedem Rechnen neu gesetzt'}
FUND={'BergtourNotfall.Versorgt1':'Fund 2','Notlage.Versorgt1':'Fund 2','Expedition.Sturmnacht':'Fund 4'}
rows=[];C=collections.Counter()
for p in I:
    name=p[0]
    if name.startswith('Class.'): continue
    s=schreiber(p)
    if not s: erg,gr='gehört nicht zur Liste','nach dem Anlegen oder Laden nie mehr beschrieben'
    else:
        e=F.get(name) or F.get(name+'+Werte')
        nat=natur.get(name,0)
        if name in FEST: erg,gr='stimmt (Zwischenrechnung)',FEST[name]
        elif name in FUND: erg,gr='Fund',FUND[name]
        elif e is None: erg,gr='offen','in keinem Testspiel angetroffen'
        else:
            V,Er,Fe,A,An,WW,LS,SS,NV=e['n']
            gleich=(V and Er and not(A or An or WW or Fe or LS or SS))
            if gleich: erg,gr='stimmt',f'verstellt, gespeichert, geladen: erhalten ({Er} mal)'
            elif V==0: erg,gr='offen','ließ sich nicht verstellen'
            elif LS or SS: erg,gr='offen','mit dem erfundenen Wert scheitert Speichern oder Laden, echter Wert nicht nachgestellt'
            elif nat==0: erg,gr='stimmt (nur echte Werte)',f'erfundener Wert ging verloren, in echten Spielen nach dem Laden nie verschieden ({Fe+A+An+WW} mal verloren beim Verstellen)'
            elif re.match(r'Spielkern\.(_(?!ungespeichert|tourLief)|Gelaende|KannLaden|Massiv)|Expedition\.(WegGeschafft|_abgaenge|_gaenge|_gesehen|_angaben|_angekommen|_eisroute)|Expeditionsteilnehmer\.Unterwegs',name): erg,gr='stimmt (Zwischenrechnung)',f'wird beim nächsten Gebrauch oder am selben Tag neu gebildet ({nat} mal anders); Spiele mit und ohne Laden laufen gleich'
            elif re.match(r'(Abenteuer\._zelt|Abenteuerumfeld|Abenteuerwetter|Aufstellung|Steckend|Verhaeltnisse|Weg\.|Vorausschau|Gefahrenlage|KleineLawinen|Lawinenhaenge|Wechten|Lagerbuch|Expeditionskarte|Lernen|Wetter|Vorhersage|Schnee|Bergbild|Bergansicht|Spielwerte|Zufall|Rekordbuch|Bergangabe|Lazy|Geraetewerte|Route|Linie|Kopfangaben|Unterwegs|Tourwertung|Spuren|EigeneKarte|Gipfelstueck|Spielkern\\._(?!ungespeichert|tourLief)|Spielkern\\.(Gelaende|KannLaden|Massiv)|Expedition\\.(WegGeschafft|_abgaenge|_gaenge|_gesehen|_angaben|_angekommen|_eisroute)|Expeditionsteilnehmer\\.Unterwegs|Gemeinschaft\.(_umwege|Umwegsuchen))',name): erg,gr='stimmt (Zwischenrechnung)',f'wird nach dem Laden neu gerechnet ({nat} mal anders); Spiele mit und ohne Laden laufen gleich'
            else: erg,gr='Verdacht',f'auch in echten Spielen {nat} mal anders nach dem Laden; bei Spielen mit und ohne Laden keine Folge gesehen'
    C[erg]+=1; rows.append((name,p[1],p[3],erg,gr,' | '.join(s)[:200]))
rows=[list(r) for r in rows]
for r in rows:
    if r[0]=='Verhaeltnisse._roh': r[3],r[4]='Fund','Fund 6: gemerktes Wetter wird bei erzähltem Nebel oder Gewitter nicht verworfen, erst das Laden räumt es weg'
    if r[0]=='Verhaeltnisse._wetter': r[3],r[4]='Verdacht','wird aus dem gemerkten Wetter gerechnet, siehe Fund 6'
open('/tmp/erg/speichern.tsv','w').write('Feld\tArt\tStelle\tErgebnis\tGrund\tGeschrieben in\n'+''.join('\t'.join(r)+'\n' for r in rows))
print(C)
print([r[0] for r in rows if r[3]=='Verdacht'][:80])
