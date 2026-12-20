"""Was früher Archiv hieß: alle Kletterer, die Geschichte eines Bergs und die eigenen Touren. Jede Liste steht da, wo man sie sucht."""
import json
from planning import *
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
namen=lambda L:', '.join(f'<span style="color: #F3F1EA; font-weight: 600; text-decoration: underline; text-decoration-color: #7FA0B0; text-underline-offset: 4px">{n}</span>' if p else n for n,p in L)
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
# ---------- Eigene Touren ----------
TO=[('9 March 1963','Crag near Kochel','Hans','done'),('19 August 1962','Watzmann, East Face','Hans','done'),('4 August 1962','Ortler, North Face','Hans','turned back, storm'),('8 July 1962','Schüsselkar, South Face','Hans, Werner','done'),('17 June 1962','Fleischbank, East Face','Lisl','done'),('22 September 1961','Zugspitze, Jubilee Ridge','Sepp','done'),('13 August 1961','Totenkirchl','Kurt','done'),('11 June 1961','Höllentorkopf','alone','done')]
TZ=[('',[t(d),link(x),t(m),t(a,GR if a=='done' else OC),f'<button type="button" style="justify-self: end; height: 38px; padding: 0 14px; border-radius: 4px; background: none; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 15px; font-weight: 500">Read</button>']) for d,x,m,a in TO]
eigen=f'''{MA}{oben("Climbers","Your climbs","",suche("Find a climb")).replace("World.dc.html","Climbers.dc.html")}
<div style="display: flex; gap: 8px; flex: none">{chip("All",True)}{chip("Summits")}{chip("New routes")}{chip("Turned back")}{chip("With Hans")}</div>
<section style="{KASTEN}; padding: 4px 20px 6px; gap: 0">{tabelle("180px minmax(0,1.2fr) 200px 220px 90px",[kopfzelle("Date",True),kopfzelle("Climb"),kopfzelle("With"),kopfzelle("How it went"),t("")],TZ,52)}</section></main>'''
if __name__=='__main__':
    for d,m,n,ti in(('Everyone',alle,'Climbers','All climbers'),('Matterhorn',gesch,'World','Matterhorn'),('Yours',eigen,'Climbers','Your climbs')):
        h=re.sub(r'<main .*?</main>',lambda _:m,w,flags=re.S).replace('<title>World</title>',f'<title>{ti}</title>')
        if n=='Climbers':h=h.replace(nav('World','welt',True),nav('World','welt')).replace(nav('Climbers','leute'),nav('Climbers','leute',True))
        open(f'project/{d}.dc.html','w',encoding='utf8').write(h)
