# Wer wo wann eine Genehmigung braucht, was sie deckt und wie man sie vor Ort umschreiben lässt (P185).
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/genehmigungen.json'),encoding='utf8'))

def zeile(land,jahr):
    return next((z for z in D['laender'] if z['land']==land and z['von']<=jahr<=z['bis']),None)
def noetig(land,jahr,herkunft):
    """herkunft: einheimisch, ostblock oder westen. Gibt keine, zu oder die Art der Genehmigung."""
    z=zeile(land,jahr)
    if not z or z['art']=='keine':return 'keine'
    if z['wer']=='auslaender' and herkunft=='einheimisch':return 'keine'
    if z['wer']=='westen' and herkunft!='westen':return 'keine'
    return z['art']
def klein(b,land):
    k=D['kleine_berge']
    return b['land']==land and not b.get('gesperrt') and b['hoehe']<=k['hoechstens_m'] and b['stunden']<=k['hoechstens_stunden_vom_basislager']
def deckt(g,b,route=None):
    """g: land, jahr, herkunft, berge, gebiet, route. b: name, land, gebiet, hoehe, stunden vom Basislager, gesperrt."""
    if b.get('gesperrt') or b['land']!=g['land']:return False
    a=noetig(g['land'],g['jahr'],g['herkunft'])
    if a=='keine':return True
    if a=='zu':return False
    if a=='gebiet':return b['gebiet']==g['gebiet'] or klein(b,g['land'])
    if b['name'] in g['berge']:return a!='ein_berg_feste_route' or route is None or route==g['route']
    return klein(b,g['land'])
def umschreiben(g,b,platz_frei,preis_alt,preis_neu,funk,anmarsch_tage,route=None):
    """Gibt (geht, Tage Warten, Aufpreis, Grund). Zurück gibt es nichts, und das Enddatum bleibt."""
    u=D['umschreiben'];z=zeile(g['land'],g['jahr'])
    if g['jahr']<u['ab_jahr']:return False,0,0,'gab es noch nicht'
    if not z or z['art'] in('keine','zu','gebiet'):return False,0,0,'hier nicht nötig oder nicht möglich'
    if z['einladung']:return False,0,0,'nur mit neuer Einladung'
    if b['land']!=g['land']:return False,0,0,'anderes Land'
    if b.get('gesperrt'):return False,0,0,'gesperrt'
    if not platz_frei:return False,0,0,'schon vergeben'
    return True,u['amt_tage']+(u['funk_tage'] if funk else anmarsch_tage),max(0,preis_neu-preis_alt),''
def einzelner_berg(name,jahr):
    """Berge mit eigenen Regeln (P185), auch die Trekkingberge in Nepal (P226). Geht immer vor der Regel des Landes. Gibt die Regel oder None."""
    r=next((r for r in D['einzelne_berge'] if name in r['berge'] and r['von']<=jahr<=r['bis']),None)
    return r and dict(vorlauf_monate=r['vorlauf_monate'],preis_je_person=r['preis_je_person'],preis_je_team=r.get('preis_je_team',0),vorlauf_tage=r.get('vorlauf_tage',0),mit_fuehrer=jahr>=r.get('fuehrer_pflicht_ab',99999))
def wer_bekommt_platz(antraege):
    """Zwei wollen denselben Platz (P288). antraege: je name, monat (fortlaufend), wer (staat, verein, privat), ansehen. Gibt den Namen des Siegers."""
    R=D['zwei_wollen_denselben_platz']['selber_monat']
    return min(antraege,key=lambda a:(a['monat'],R.index(a['wer']) if a['wer']=='privat' else 0,-a['ansehen']))['name']
def darf_beantragen(monate_vorher,vorlauf,haelt_schon=0):
    P=D['zwei_wollen_denselben_platz'];return vorlauf<=monate_vorher<=12*P['fruehestens_jahre_vorher'] and haelt_schon<P['plaetze_je_leiter_und_berg']
