"""Was früher Archiv hieß: alle Kletterer, die Geschichte eines Bergs und die eigenen Touren. Jede Liste steht da, wo man sie sucht."""
import json
from planning import *
from climbers import chip as climber_chip
D='/home/claude/mountain-master/daten/' if __import__('os').path.exists('/home/claude/mountain-master/daten/') else '../daten/'
lade=lambda p:json.load(open(D+p,encoding='utf8'))
TH='font-size: 15px; font-weight: 500; color: #B4BEC3'
def kopfzelle(t,an=False,rechts=False):
    return f'<button type="button" style="display: flex; align-items: center; gap: 5px; height: 40px; padding: 0; border: 0; background: none; font-family: inherit; {TH}; {"color: #F3F1EA; font-weight: 600" if an else ""}; {"justify-content: flex-end" if rechts else ""}">{t}{ic(chr(60)+"path d=\"m6 9 6 6 6-6\"/>",15) if an else ""}</button>'
def tabelle(spalten,koepfe,zeilen,hoehe):
    g=f'display: grid; grid-template-columns: {spalten}; column-gap: 20px; align-items: center'
    k=f'<div style="{g}; border-bottom: 1px solid #5E6C75">{"".join(koepfe)}</div>'
    return k+''.join(f'<div style="{g}; min-height: {hoehe}px; border-bottom: 1px solid #3A444B; {stil}">{"".join(z)}</div>' for stil,z in zeilen)
def t(x,f='#D5DBDE',fett=False,rechts=False):return f'<span style="color: {f}; {"font-weight: 600;" if fett else ""} {"text-align: right;" if rechts else ""} white-space: nowrap; overflow: hidden; text-overflow: ellipsis">{x}</span>'
def chip(x,an=False):return f'<button type="button" aria-pressed="{"true" if an else "false"}" style="height: 40px; padding: 0 14px; border-radius: 4px; font-family: inherit; font-size: 16px; font-weight: 500; {"background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327" if an else "background: none; border: 1px solid #6B7880; color: #D5DBDE"}">{x}</button>'
suche=lambda x,b=230:f'<input type="text" aria-label="{x}" placeholder="{x}" style="width: {b}px; height: 40px; box-sizing: border-box; padding: 0 12px; border-radius: 4px; border: 1px solid #5E6C75; background: #1D2327; color: #F3F1EA; font-family: inherit; font-size: 16px">'
STERN=f'<span title="Hall of Fame" style="display: inline-flex; vertical-align: -2px; margin-left: 8px; color: #E6C87A">{ic(stern,16,w=2)}</span>'
def link(x,hof=False):return f'<button type="button" style="min-height: 38px; padding: 0; border: 0; background: none; font-family: inherit; font-size: 17px; font-weight: 600; color: #F3F1EA; text-align: left; white-space: nowrap">{x}{STERN if hof else ""}</button>'
# ---------- Alle Kletterer ----------
LAND={'INDIAN':'India','NEW_ZEALANDER':'New Zealand','FRENCH':'France','ITALIAN':'Italy','AUSTRIAN':'Austria','SWISS':'Switzerland','Italien':'Italy','Österreich':'Austria','Frankreich':'France','Großbritannien':'Great Britain'}
FUER={'Tsering Norbu':'Everest, first ascent 1953','Edward Hilliard':'Everest, first ascent 1953','Maurice Hertaud':'Annapurna, first ascent 1950','Attilio Compagni':'K2, first ascent 1954','Hermann Buchler':'Nanga Parbat, first ascent 1953','Lucien Terral':'Makalu, first ascent 1955','Louis Lachaud':'Annapurna, first ascent 1950','George Bandon':'Kangchenjunga, first ascent 1955','Livio Lacetti':'K2, first ascent 1954','Jean Couzet':'Makalu, first ascent 1955','Vittorio Bernaschi':'Dru, Southwest Pillar 1955','Étienne Roubier':'All six great north faces','Konrad Dürnberger':'Dhaulagiri, first ascent 1960'}
leute_=sorted(lade('startansehen_1963.json')['leute'],key=lambda x:-x['lebenswerk'])[:12]
FI={f['name']:f['modern_origin_id'] for p in('figuren_alt.json','figuren_neu.json') for f in lade(p)['figuren']};PG={x['name']:x['land'] for x in lade('personen_geschichte.json')['leute']}
def was(x):
    if x['gestorben']:return t(f"died {x['gestorben']}",'#9AA5AC')
    return t({'Organisator':'leads expeditions','Kletterer':'climbing'}.get(x['art'],'retired'),GR if x['art']=='Kletterer' else '#D5DBDE')
Z=[('',[t(i,G),link(x['name'],x['ehrung_1963']=='Hall of Fame'),t(x['geboren']),t(LAND[FI.get(x['name']) or PG[x['name']]]),t(FUER[x['name']]),was(x),t(f"{round(x['lebenswerk'],-2):,}",'#F3F1EA',True,True)]) for i,x in enumerate(leute_,1)]
Z.append(('background: #35505F; margin: 8px -20px 0; padding: 0 20px; border: 0; border-radius: 0 0 4px 4px',[t(''),link('Toni Berger'),t(1938),t('Germany'),t('Watzmann, East Face 1962'),t('climbing',GR),t('40','#F3F1EA',True,True)]))
alle=f'''{MA}{oben("Climbers","All climbers","",suche("Find a climber")).replace("World.dc.html","Climbers.dc.html")}
<div style="display: flex; gap: 8px; flex: none">{chip("Everyone",True)}{chip("Climbing")}{chip("Retired")}{chip("Dead")}{chip("Hall of Fame")}{chip("People I know")}<span style="margin-left: auto">{chip("Any country")}</span></div>
<section style="{KASTEN}; flex: 1; min-height: 0; padding: 4px 20px 0; gap: 0; overflow: hidden">{tabelle("28px 250px 60px 140px minmax(0,1fr) 170px 90px",[t(""),kopfzelle("Name"),kopfzelle("Born"),kopfzelle("Country"),kopfzelle("Known for"),kopfzelle("Now"),kopfzelle("Legacy",True,True)],Z,40)}</section></main>'''
# ---------- Geschichte eines Bergs ----------
offen=lambda a,b:f'<div style="display: flex; justify-content: space-between; align-items: center; gap: 12px"><span><strong style="font-weight: 600">{a}</strong>, {b}</span><button type="button" style="height: 40px; padding: 0 14px; border-radius: 4px; background: none; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 15px; font-weight: 500">Remember</button></div>'
mh=lade('routen.json')['OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN']
NM={'North Face – Schmid Route':'North Face','Furggen Ridge – Complete Route (1941)':'Furggen Ridge'}
E_=[(x['erste']['jahr'],NM.get(x['name'],x['name']),'new route',[(w_['name'],w_['profil']) for w_ in x['erste']['wer']]) for x in mh if x.get('route_status_1963')=='EXISTING_BY_1963']
E_=[(j,n,'first ascent' if n=='Hörnli Ridge' else a,w_) for j,n,a,w_ in E_]+[(1954,'Lion Ridge','first in winter, alone',[('Carlo Mestrani','Figur')]),(1959,'North Face','first alone',[('an Austrian',None)]),(1962,'North Face','first in winter',[('two Swiss climbers',None)])]
E_.sort(key=lambda x:(x[0],x[2]!='first ascent'))
namen=lambda L:', '.join(f'<button type="button" style="padding: 0; border: 0; background: none; font-family: inherit; font-size: 16px; color: #F3F1EA; font-weight: 600; text-decoration: underline; text-decoration-color: #7FA0B0; text-underline-offset: 4px">{n}</button>' if p else n for n,p in L)
HZ=[('',[t(j,'#F3F1EA',True),t(n,'#F3F1EA'),t(a),f'<span style="color: #C3CBCF">{namen(L)}</span>']) for j,n,a,L in E_]
sei=lambda x,an=False:seite(x,an).replace('position: absolute','')
gesch=f'''{MA}{oben("Valais Alps","Matterhorn","4,478 m, Switzerland and Italy",ic(stern,17)+"Your goal")}
<div style="flex: 1; min-height: 0; display: flex; gap: 18px"><div style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 14px">
<div style="display: flex; gap: 8px">{sei("On the mountain")}{sei("Wall from the front")}{sei("History",True)}</div>
<section aria-label="First ascent" style="flex: none; filter: drop-shadow(0 4px 7px rgba(0,0,0,0.4))"><div style="clip-path: polygon({kante}); position: relative; height: 186px; box-sizing: border-box; padding: 30px 36px; background: #E0D7C3 url(/_blob/{B['papier']}); color: #23221E; overflow: hidden"><img alt="" src="/_blob/{B['berg']}" style="position: absolute; right: -10px; bottom: -24px; height: 214px; mix-blend-mode: multiply; opacity: .9"><div style="position: relative; width: 500px"><div style="font-size: 16px; color: #45423A">First climbed in 1865</div><h2 style="margin: 2px 0 8px; {BC}; font-size: 33px; line-height: 1.1; font-weight: 700">By the Hörnli Ridge</h2><div style="font-size: 17px; line-height: 1.4">Edward Whymark, Michel Crozet and Charles Hodson</div></div></div></section>
<section style="{KASTEN}; flex: 1; min-height: 0; padding: 4px 20px; gap: 0">{tabelle("60px 170px 200px minmax(0,1fr)",[kopfzelle("Year",True),kopfzelle("Route"),kopfzelle("What"),kopfzelle("Who")],HZ,44)}</section></div>
<div style="width: 434px; flex: none; display: flex; flex-direction: column; gap: 18px"><section style="{KASTEN}; gap: 4px; padding: 16px">{kopf("Known routes",'<span style="color: #A9B4BB; font-size: 15px">5 so far</span>')}<div style="height: 4px"></div>{route("Hörnli Ridge","1865","you can do it",True,GR)}{route("Lion Ridge","1865","you can do it",False,GR)}{route("Zmutt Ridge","1879","hard for you",False,OC)}{route("Furggen Ridge","1941","too hard for now")}{route("North Face","1931","too hard for now")}
<button type="button" style="{ZK}; height: 48px; margin-top: 10px; background: #35505F; border: 1px solid #7FA0B0; color: #F3F1EA; font-weight: 600">Plan the Hörnli Ridge</button></section>
<section style="{KASTEN}; gap: 9px">{kopf("Nobody has done this yet")}{offen("North Face","alone in winter")}{offen("North Face","a direct line")}</section></div></div></main>'''
# ---------- Lebenslauf im Profil, beim Spieler und bei jedem anderen ----------
LESEN='<button type="button" style="justify-self: end; height: 34px; padding: 0 12px; border-radius: 4px; background: none; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 15px; font-weight: 500">Read</button>'
def lebenslauf(wer,kopfteil,zeilen,chips_,rechts='',hoehe=40):
    Z=[('',[t(d),(t(x,'#E6C87A') if leben else link(x).replace('min-height: 38px','min-height: 30px').replace('font-size: 17px','font-size: 16px')),t(m,'#F3F1EA'),t(a,OC if 'turned' in a or 'off' in a or 'never' in a else GR if a in('done','summit') else '#D5DBDE'),LESEN if lesen else t('')]) for d,x,m,a,leben,lesen in zeilen]
    k=f'<section style="{KASTEN}; flex: 1; min-height: 0; padding: 2px 20px 0; gap: 0; overflow: hidden">{tabelle("126px minmax(0,1.5fr) minmax(0,1.1fr) 170px 64px",[kopfzelle("When",True),kopfzelle("What"),kopfzelle("With"),kopfzelle("How it went"),t("")],Z,hoehe)}</section>'
    return f'{MA.replace("flex-direction: column; gap: 16px","gap: 18px")}{liste(wer)}<div style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 16px">{kopfteil}{reiter(1,rechts or chips_) }{k}</div></main>'
wahl=f'<span style="display: flex; gap: 8px">{chip("Everything",True)}{chip("Climbs")}{chip("Life")}</span>'
T_=[('9 Mar 1963','Crag near Kochel','Hans','done',0,1),('October 1962','You and Anna became a couple','','',1,0),('19 Aug 1962','Watzmann, East Face','Hans','done',0,1),('4 Aug 1962','Ortler, North Face','Hans','turned back, storm',0,1),('8 July 1962','Schüsselkar, South Face','Hans, Werner','done',0,1),('17 June 1962','Fleischbank, East Face','Lisl','done',0,1),('February 1962','Broken finger','','six weeks off',1,0),('22 Sep 1961','Zugspitze, Jubilee Ridge','Sepp','done',0,1),('13 Aug 1961','Totenkirchl','Kurt','done',0,1),('11 June 1961','Höllentorkopf','alone','done',0,1),('1957','Joiner, apprenticeship finished','','',1,0),('1955','Sepp became your mentor','','',1,0)]
kopf_ich=kopfpapier('ich','Toni Berger','24, joiner from Munich. Talented on rock.',[('In the scene','known around Munich'),('In public','nobody knows you'),('As a partner','reliable')])
eigen=lebenslauf('Toni',kopf_ich,T_,wahl)
# Lucien Terral aus den echten Daten, Partner sind die, die im selben Jahr am selben Berg stehen
ALLE={x['name']:x for x in lade('startansehen_1963.json')['leute']};LT=ALLE['Lucien Terral'];berg_=lambda x:re.split(r'[ ,]',x['tour'].replace('Annapurna I','Annapurna'))[0]
def mit(x):
    if x['art']=='Weitere Tour' and x['jahr'] not in(1959,):return ''
    L=[n for n,y in ALLE.items() if n!='Lucien Terral' and any(z['jahr']==x['jahr'] and berg_(z)==berg_(x) for z in y['touren'])];return ', '.join(L) if len(L)<3 else f'{L[0]} and {len(L)-1} more'
NE={'Jannu, French First-Ascent Route / South Ridge':'Jannu, first ascent','Chacraraju, East Peak, Northeast Ridge / First-Ascent Route':'Chacraraju East, first ascent','Jannu, Versuch':'Jannu','Taulliraju, Terray Route, North Face to Northeast Ridge (First-Ascent Route)':'Taulliraju, first ascent','Chacraraju, West Peak, Northeast Face / First-Ascent Route':'Chacraraju West, first ascent','Nevado Soray und Veronica, Erstbesteigungen':'Soray and Veronica, first ascents','Makalu, North Face via Makalu La / Northeast Ridge, French Normal Route':'Makalu, first ascent','Matterhorn, Nordwand':'Matterhorn, North Face','Kangchungtse, Northwest Ridge / Makalu La Route':'Kangchungtse, first ascent','Chomo Lonzo':'Chomo Lonzo, first ascent','Fitz Roy, Francesa / French Route':'Fitz Roy, first ascent','Huantsán':'Huantsán, first ascent','Aconcagua':'Aconcagua','Annapurna I, North / Northwest Face, 1950 French Route':'Annapurna, first ascent','Piz Badile, Northeast Face, Cassin Route':'Piz Badile, Northeast Face','Eiger, North Face, Heckmair Route (1938 Route)':'Eiger, North Face, second ascent','Grandes Jorasses, North Face, Walker Spur (Cassin)':'Grandes Jorasses, Walker Spur'}
def ausgang(x):return 'turned back' if 'Versuch' in x['tour'] else {'Leiter und oben':'led it, summit','Im Team, nicht oben':'helped, not on top'}.get(x['rolle'],'summit')
TT=[(str(x['jahr']),NE[x['tour']],mit(x),ausgang(x),0,0) for x in sorted(LT['touren'],key=lambda x:(-x['jahr'],-x['ansehen'])) if x['tour'] in NE][:12]
terral=lebenslauf('Niemand',kopfpapier(None,'Lucien Terral','41, mountain guide from the Mont Blanc area.',[('In the scene','one of the best in the world'),('In public','known all over France'),('Legacy',f"{round(LT['lebenswerk'],-2):,}")]).replace('border: 1px solid #5E6C75','border: 2px solid #5B564A').replace('color: #D9DEE0','color: #23221E'),TT,wahl)
# Albert Mumford, seit 1895 verschollen: kein Profil mehr, nur die Geschichte
AM=[('1895','Nanga Parbat, first attempt','','never came back',0,0),('1893','Requin and Plan','','summit',0,0),('1892','Grépon, without a guide','','summit',0,0),('1888','Dychtau, first ascent','','summit',0,0),('1881','Grépon, first ascent','','summit',0,0),('1881','Aiguille Verte, Charpoua side','','summit',0,0),('1879','Matterhorn, Zmutt Ridge, new route','','summit',0,0)]
MU=next(x for x in lade('hall_of_fame_tote.json')['leute'] if x['name']=='Albert Mumford')
tinte=lambda h:h.replace('border: 1px solid #5E6C75; box-sizing: border-box; display: grid; place-items: center; flex: none; font-family: \'Barlow Condensed\', sans-serif; font-size: 44px; color: #D9DEE0','border: 2px solid #5B564A; box-sizing: border-box; display: grid; place-items: center; flex: none; font-family: \'Barlow Condensed\', sans-serif; font-size: 44px; color: #23221E')
kopf_mu=tinte(kopfpapier(None,'Albert Mumford'+STERN.replace('#E6C87A','#8A6A12'),'1855 to 1895, merchant from Kent, Great Britain',[('Hall of Fame','one of the greatest of his time'),('Legacy',f"{round(ALLE['Albert Mumford']['lebenswerk'],-1):,}"),('Death','disappeared on Nanga Parbat, 1895')]))
mumford=lebenslauf('Niemand',kopf_mu,AM,wahl)
EN_={'Fels':'Rock','Eis':'Ice','Ausdauer':'Endurance','Kraft':'Strength','Höhe':'Altitude','Überleben':'Survival','Orientierung':'Navigation','Einschätzung':'Judgement','Nerven':'Nerves','Führung':'Leadership'}
mum_p=seite3('Niemand',kopf_mu,
 f'<section style="{ST(492)}">{kopf("Skills",f"<span style=\'color: {G}; font-size: 15px\'>in his best years</span>")}<div style="height: 4px"></div>{"".join(balken(EN_[k],v) for k,v in MU["werte"].items())}</section>',
 f'<section style="{KASTEN}; gap: 10px">{kopf("Character")}{chips(*[climber_chip(x) for x in ("visionary","adventurous","fearless","independent")])}<div style="display: grid; grid-template-columns: 74px minmax(0,1fr); gap: 5px 10px; padding-top: 2px"><span style="color: {G}">Loved</span><span>light climbing, new routes, first ascents</span></div></section>'+
 f'<section style="{KASTEN}; gap: 9px">{kopf("Last seen")}<div>On his way over a high pass on Nanga Parbat, with two companions</div></section>'+
 f'<section style="{KASTEN}; flex: 1; gap: 9px">{kopf("Best climbs")}<div style="display: flex; flex-direction: column; gap: 6px">{tour(1888,"Dychtau, first ascent")}{tour(1881,"Grépon, first ascent")}{tour(1879,"Matterhorn, Zmutt Ridge, new route")}</div></section>')
if __name__=='__main__':
    for d,m,n,ti in(('Everyone',alle,'Climbers','All climbers'),('Matterhorn',gesch,'World','Matterhorn'),('Yours',eigen,'Climbers','Your history'),('Terral',terral,'Climbers','Lucien Terral'),('Mumford',mumford,'Climbers','Albert Mumford'),('MumfordP',mum_p,'Climbers','Albert Mumford')):
        h=re.sub(r'<main .*?</main>',lambda _:m,w,flags=re.S).replace('<title>World</title>',f'<title>{ti}</title>')
        if n=='Climbers':h=h.replace(nav('World','welt',True),nav('World','welt')).replace(nav('Climbers','leute'),nav('Climbers','leute',True))
        open(f'project/{d}.dc.html','w',encoding='utf8').write(h)
