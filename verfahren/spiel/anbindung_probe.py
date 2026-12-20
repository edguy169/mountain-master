"""Probe zu P297: Hat jede der 50 Eigenschaften vom Charakter eine Wirkung in den Regeln? Und die neuen Werte einzeln."""
import json,os,re,glob
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
W=json.load(open(os.path.join(H,'eigenschaften_wirkung.json')));C=[c.lower() for c in json.load(open(os.path.join(H,'eigenschaften_verteilung.json')))['grundgewicht']['Charakter']]
KEINE={'eigenschaften_verteilung','eigenschaften_aenderungen','figuren_neu','figuren_aenderungen','hall_of_fame_lebende','lebenstraum_1963','personen_geschichte','routen','ereignisliste','organisatoren_und_gaeste'}
IM_KONZEPT={'ruhig unter druck':'P54, P72 bis P74 Schock und Panik','optimistisch':'P170, 15 % milder','pessimistisch':'P170, 15 % schlimmer'}
def fremder_start(e,ruf=50):return ruf+10*('vertrauensvoll' in e)-10*('misstrauisch' in e)
def bricht_wort(e,sympathie,groesser,grund=False):
    """groesser: was er dafür bekommt, gross oder traum"""
    if grund:return False
    if 'treu' in e and sympathie>=W['treu']['bricht_sein_wort_freund_ab_sympathie']:return False
    return groesser=='traum' or not {'treu','verantwortungsbewusst'}&e
def entschuldigt_sich(e,sympathie):return True if 'bescheiden' in e else sympathie>=68 if 'stolz' in e else None
def ziel_mal(e,schnee_oder_eis,bigwall):return (W['nur fels']['ziele_mit_schnee_oder_eis_mal'] if 'nur fels' in e and schnee_oder_eis else 1)*(2 if {'felskletterer','nur fels'}&e and bigwall else 1)
if __name__=='__main__':
    T={os.path.basename(f)[:-5]:open(f).read().lower() for f in glob.glob(os.path.join(H,'*.json')) if os.path.basename(f)[:-5] not in KEINE};n={}
    for c in C:n[c]=[k for k,t in T.items() if re.search(r'(?<![a-zäöüß])'+re.escape(c),t)]
    leer=[c for c in C if not n[c] and c not in IM_KONZEPT];print('50 Eigenschaften, ohne Wirkung:',leer or 'keine','| am wenigsten:',sorted((len(v),c) for c,v in n.items())[:8]);assert len(C)==50 and not leer
    assert fremder_start({'vertrauensvoll'})==60 and fremder_start({'misstrauisch'})==40 and not bricht_wort({'treu'},60,'traum') and bricht_wort({'treu'},50,'traum') and not bricht_wort({'treu'},50,'gross') and bricht_wort(set(),70,'gross')
    assert ziel_mal({'nur fels'},True,False)==.25 and ziel_mal({'felskletterer'},False,True)==2 and entschuldigt_sich({'stolz'},60) is False and entschuldigt_sich({'bescheiden'},20)
