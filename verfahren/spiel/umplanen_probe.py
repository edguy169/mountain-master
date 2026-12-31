"""Besseres Angebot trotz festem Plan (P227) und Beruf wechseln für den Traum (P228)."""
import json,os
H=os.path.dirname(os.path.abspath(__file__));D=json.load(open(os.path.join(H,'../../daten/umplanen.json')));A=D['angebot'];B=D['beruf'];ST=['training','normal','gross','traum']
def angebot(alt,neu,beides_geht,verlust,erspartes,kosten_neu,darf_ausgeben,zugesagt=False,eig=()):
    """kosten_neu: was er selbst zahlen muss. darf_ausgeben: nach den normalen Regeln fürs Geld, nach Abzug des Verlusts"""
    if beides_geht:return 'beides, das Kleinere wird verschoben'
    if ST.index(neu)-ST.index(alt)<A['stufen_groesser']:return 'bleibt beim alten Plan'
    if verlust>A['verlust_hoechstens'].get(neu,0)*erspartes or kosten_neu>darf_ausgeben:return 'bleibt, zu teuer'
    if zugesagt and set(eig)&set(A['wort_brechen_nur_fuer_traum']) and neu!='traum':return 'bleibt, hat sein Wort gegeben'
    return 'wechselt'
def beruf(fehlt,schafft_es_in_jahren,alter,bergfuehrer_faehig=False,skigebiet=False,alt='Hilfsarbeit',studium_geht=False):
    """fehlt: zeit oder geld. Gibt den neuen Beruf oder None"""
    if schafft_es_in_jahren<=B['blick_voraus_jahre']:return None
    if fehlt=='zeit':
        if bergfuehrer_faehig and alter>=B['alter_bergfuehrer']:return 'Bergführer'
        return 'Skigebiet' if skigebiet else 'Teilzeit'
    if skigebiet and B['lohn']['Skigebiet']>B['lohn'].get(alt,0):return 'Skigebiet'
    if B['lohn']['Bau']>B['lohn'].get(alt,0):return 'Bau'
    return 'Ingenieur, erst Studium' if studium_geht else None
if __name__=='__main__':
    f=lambda v,**k:angebot('gross','traum',False,v,5000,0,4000,**k)
    print('500 M weg',f(500),'| 2.000 M weg',f(2000));assert f(500)=='wechselt' and f(1000)=='wechselt' and f(2000)=='bleibt, zu teuer'
    assert angebot('gross','gross',False,0,5000,0,4000)=='bleibt beim alten Plan' and angebot('normal','gross',False,400,5000,0,4000,True,('treu',))=='bleibt, hat sein Wort gegeben' and f(500,zugesagt=True,eig=('treu',))=='wechselt'
    assert beruf('zeit',2,30) is None and beruf('zeit',6,30,True)=='Bergführer' and beruf('zeit',6,19,True)=='Teilzeit' and beruf('geld',6,25,skigebiet=True)=='Skigebiet' and beruf('geld',6,25)=='Bau'
    T=json.load(open(os.path.join(H,'../../daten/lebenstraum_1963.json')))['leute'];Z={z['nr']:z for z in json.load(open(os.path.join(H,'../../daten/ziele.json')))['ziele']}
    assert len(T)==139 and all(Z[t['nr']]['ziel']==t['ziel'] for t in T);print('Lebensträume',len(T),'davon von Hand',sum(t['woher']=='Von Hand' for t in T))
