"""Probe zu P244: Passen die guten Monate zu den echten Expeditionen von 1963, und fährt keiner im Monsun nach Nepal?"""
import json, os
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
R=json.load(open(os.path.join(H,'reisezeit.json')));K=R['klima']
X=json.load(open(os.path.join(H,'expeditionen_zum_start.json')))['expeditionen']
NAMEN='Jan Feb Mär Apr Mai Jun Jul Aug Sep Okt Nov Dez'.split()
KLIMA={'Chile':'S_PATAGONIA_WESTERLY','Argentinien':'S_PATAGONIA_WESTERLY','Nepal':'HIMALAYA_MONSOON_CENTRAL','USA':'N_PACIFIC_CONTINENTAL','Peru':'S_TROPICAL_ANDEAN_SUMMER_WET','Pakistan':'KARAKORAM_WESTERLY_HIGH','Sowjetunion':'CENTRAL_ASIA_WESTERLY','Afghanistan':'HIMALAYA_WEST_BIMODAL','China':'TIBET_HIGH_PLATEAU'}
def gut(klima,monat):return monat in K[klima]['gute_monate']
def ankunft(klima,tage,monate_erlaubt=None):
    "Gipfel im besten erlaubten Monat, Ankunft so viele Tage vorher"
    p=K[klima]['prozent_je_monat'];m=max((m for m in range(1,13) if gut(klima,m) and (not monate_erlaubt or m in monate_erlaubt)),key=lambda m:p[m-1]);t=(m-1)*30.4+20-tage
    return m,int(t%365//30.4)+1
if __name__=='__main__':
    for k in('HIMALAYA_MONSOON_CENTRAL','KARAKORAM_WESTERLY_HIGH','HIMALAYA_WEST_BIMODAL','N_ALPINE_SUMMER_WET','S_PATAGONIA_WESTERLY','S_TROPICAL_ANDEAN_SUMMER_WET','N_PACIFIC_CONTINENTAL'):print('%-32s'%k,' '.join(NAMEN[m-1] for m in K[k]['gute_monate']))
    assert not any(gut('HIMALAYA_MONSOON_CENTRAL',m) for m in(6,7,8,12,1,2))
    n=0
    for x in X:
        if x['stand']=='erkundung':continue
        k='HIMALAYA_WEST_BIMODAL' if x['ziele'][0]=='Nanga Parbat' else KLIMA[x['land']];m=int(x['ab'][5:]);ok=gut(k,m) or gut(k,m%12+1);n+=ok
        if not ok:print('passt nicht',x['ziele'][0],x['ab'])
    print('Echte Expeditionen 1963 in guter Zeit:',n,'von',sum(x['stand']!='erkundung' for x in X))
    for wann,e in(('Frühjahr',(3,4,5)),('Herbst',(9,10,11))):
        g,a=ankunft('HIMALAYA_MONSOON_CENTRAL',41,e);print('Everest, Belagerung 41 Tage,',wann,': Gipfel im',NAMEN[g-1],'Ankunft im',NAMEN[a-1])
