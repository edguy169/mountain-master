"""Entwürfe für den Prototyp (P323, P325): Start, Single climb, Team, New climber (Home, Look, Talent, Character), Packing, Report.
Gleiche Bausteine wie neu_kletterer.py. Jede Seite wird zu project/P_<Name>.dc.html, foto.py macht daraus v_P_<Name>.png."""
import re,json
from bau import B,BC,ic,I,KASTEN,GR,OC
kl_=lambda x,haupt=False,h=38:f'<button type="button" style="height: {h}px; padding: 0 13px; border-radius: 4px; flex: none; {"background: #35505F" if haupt else "background: none"}; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 15px; font-weight: 500">{x}</button>'
D='/home/claude/mountain-master/daten/'
K=json.load(open(D+'kuerzel.json',encoding='utf8'))
pf=lambda d:ic('<path d="M15 5l-7 7 7 7"/>' if d<0 else '<path d="M9 5l7 7-7 7"/>',22,'currentColor',2)
WU='<rect x="4" y="4" width="16" height="16" rx="2.5"/><path d="M8.5 8.5h.01M15.5 8.5h.01M12 12h.01M8.5 15.5h.01M15.5 15.5h.01" stroke-width="2.6"/>'
feld='height: 52px; box-sizing: border-box; padding: 0 16px; border-radius: 4px; border: 1px solid #55626B; background: #1D2327; color: #F3F1EA; font-family: inherit; font-size: 19px; font-weight: 500'
def gross(t,h=False,i='',aus=False):
    s="background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327" if h else "background: #2C343A; border: 1px solid #7FA0B0; color: #F3F1EA"
    if aus:s="background: #252C31; border: 1px solid #3A444B; color: #78848B"
    return f'<button type="button"{" disabled" if aus else ""} style="height: 54px; padding: 0 26px; border-radius: 4px; font-family: inherit; font-size: 18px; font-weight: 600; display: inline-flex; align-items: center; justify-content: center; gap: 10px; white-space: nowrap; {s}">{i}{t}</button>'
def zeile_(n,w_,breite=150):
    b=lambda d:f'<button type="button" aria-label="{"Previous" if d<0 else "Next"} {n.lower()}" style="width: 52px; height: 48px; border-radius: 4px; border: 1px solid #55626B; background: #2C343A; color: #F3F1EA; display: grid; place-items: center; padding: 0; flex: none">{pf(d)}</button>'
    return f'<div style="display: flex; align-items: center; gap: 10px"><span style="width: {breite}px; flex: none; color: #C3CBCF">{n}</span>{b(-1)}<span style="flex: 1; height: 48px; border-radius: 4px; background: #20262B; display: grid; place-items: center; font-size: 18px; font-weight: 600">{w_}</span>{b(1)}</div>'
def schritte(L,an):
    return ''.join(f'<span style="display: inline-flex; align-items: center; gap: 10px; {"color: #F3F1EA; font-weight: 600" if i==an else "color: #A9B4BB"}"><span style="width: 30px; height: 30px; border-radius: 50%; display: grid; place-items: center; font-size: 15px; font-weight: 600; {"background: #E6DCC6; color: #1D2327" if i==an else "border: 1px solid #55626B"}">{ic(I["ok"],16,"#A3C093",2.4) if i<an else i+1}</span>{t}</span>' for i,t in enumerate(L))
def kopfzeile(titel,L=None,an=0):
    r=f'<div style="margin-left: auto; display: flex; gap: 34px; font-size: 17px">{schritte(L,an)}</div>' if L else ''
    return f'<header style="height: 96px; flex: none; box-sizing: border-box; padding: 0 56px; display: flex; align-items: center; gap: 44px; border-bottom: 1px solid #3A444B; background: rgba(18,22,25,0.45)"><h1 style="margin: 0; {BC}; font-size: 34px; font-weight: 700">{titel}</h1>{r}</header>'
FLUSS=['Where and when','Team','Packing']
NEU=['Home','Look','Talent','Character']
H0=open('project/Main.dc.html',encoding='utf8').read()
def speichern(name,titel,inhalt):
    h=H0;i=h.index('</helmet>')+len('</helmet>');j=h.index('</x-dc>');rumpf=h[i:j];auf=re.match(r'\s*<div[^>]*>',rumpf).group(0)
    h=h[:i]+auf+f'<div style="position: absolute; inset: 0; display: flex; flex-direction: column">{inhalt}</div>'+'</div>'+h[j:]
    h=re.sub(r'<title>.*?</title>',f'<title>{titel}</title>',h)
    open(f'project/P_{name}.dc.html','w',encoding='utf8').write(h)
fuss=lambda l,r:f'<div style="display: flex; justify-content: space-between; align-items: center; gap: 12px; flex: none">{l}<span style="display: flex; gap: 12px">{r}</span></div>'
papier=lambda inner,st='':f'<section style="filter: drop-shadow(0 6px 12px rgba(0,0,0,0.45)); {st}"><div style="height: 100%; box-sizing: border-box; background: #E0D7C3 url(/_blob/{B["papier"]}); padding: 22px; color: #23221E; display: flex; flex-direction: column">{inner}</div></section>'
def portrait(name='Toni Berger',r='20, from Munich'):
    return papier(f'<img alt="Portrait as a woodcut" src="bild/neu_000.jpg" style="width: 436px; height: 436px; display: block"><div style="flex: 1; display: flex; align-items: center; justify-content: space-between"><span style="{BC}; font-size: 34px; font-weight: 700">{name}</span><span style="font-size: 17px">{r}</span></div>','width: 480px; flex: none')

# ---------- 1 Start ----------
start=f'''<div style="flex: 1; display: flex; align-items: stretch">
<div style="width: 560px; flex: none; box-sizing: border-box; padding: 70px 0 60px 90px; display: flex; flex-direction: column; gap: 16px">
<img alt="Mountain Master" src="/_blob/{B['logo']}" style="width: 190px; height: 196px; margin-bottom: 26px">
{''.join(f'<div style="display: flex; width: 340px">{gross(t,i==0)}</div>'.replace('display: inline-flex','display: flex; flex: 1') for i,t in enumerate(['Single climb','Load','Settings','Quit']))}
<div style="margin-top: auto; color: #A9B4BB; font-size: 15px">Prototype</div></div>
<div style="flex: 1; position: relative; overflow: hidden"><img alt="El Capitan in 3D" src="bild/elcap_route.jpg" style="position: absolute; right: 0; top: 0; height: 100%; width: 100%; object-fit: cover; opacity: 0.9; -webkit-mask-image: linear-gradient(90deg, transparent 0, #000 22%)"></div></div>'''
speichern('Start','Mountain Master',start)

# ---------- 2 Single climb, Where and when ----------
WAS=[('Area','Yosemite Valley'),('Mountain','El Capitan'),('Start from','Camp 4'),('Year','1975'),('Month','May'),('Route','The Nose'),('Style','Big wall, two people')]
wo=f'''{kopfzeile("Single climb",FLUSS,0)}
<main style="flex: 1; min-height: 0; padding: 32px 56px 34px; display: flex; gap: 56px">
{papier('<img alt="El Capitan with the Nose" src="bild/elcap_route.jpg" style="width: 596px; height: 600px; object-fit: cover; display: block"><div style="flex: 1; display: flex; align-items: center; justify-content: space-between"><span style="'+BC+'; font-size: 34px; font-weight: 700">El Capitan, The Nose</span><span style="font-size: 17px">May 1975</span></div>','width: 640px; flex: none')}
<section aria-label="Choose your climb" style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 14px">
<div style="{KASTEN}; flex: 1; justify-content: space-between; gap: 8px; padding: 22px 24px">{"".join(zeile_(*z) for z in WAS)}</div>
{fuss(gross("Random climb",False,ic(WU,24,"currentColor",1.8)),gross("Back")+gross("Next",True))}
</section></main>'''
speichern('Climb','Single climb',wo)

# ---------- 3 Team ----------
def mitglied(bild,name,wer,stufe,werte,ich=False):
    w=''.join(f'<div style="display: flex; justify-content: space-between"><span style="color: #C3CBCF">{a}</span><span style="font-weight: 600">{b}</span></div>' for a,b in werte)
    return f'''<div style="{KASTEN}; flex: 1; min-width: 0; gap: 12px; padding: 20px; {"border-color: #7FA0B0" if ich else ""}">
<div style="display: flex; gap: 14px; align-items: center"><img alt="" src="{bild}" style="width: 72px; height: 72px; border-radius: 50%; object-fit: cover"><div><div style="{BC}; font-size: 26px; font-weight: 600">{name}</div><div style="color: #C3CBCF">{wer}</div></div></div>
<div style="color: #E6DCC6; font-weight: 600">{stufe}</div>{w}
<div style="display: flex; gap: 10px; margin-top: auto">{kl_("Profile")}{kl_("Remove") if not ich else ""}</div></div>'''
leer=f'''<div style="flex: 1; min-width: 0; box-sizing: border-box; border: 1.5px dashed #55626B; border-radius: 5px; padding: 20px; display: flex; flex-direction: column; gap: 12px; justify-content: center">
<div style="{BC}; font-size: 24px; font-weight: 600; color: #E6DCC6; margin-bottom: 6px">Add a climber</div>
{gross("Create new")}{gross("Random",False,ic(WU,22,"currentColor",1.8))}{zeile_("From template","Very good",0).replace('<span style="width: 0px; flex: none; color: #C3CBCF">From template</span>','')}</div>'''
F=[('Rock',5),('Ice',3),('Endurance',4),('Strength',4),('Altitude',2),('Survival',3),('Navigation',2),('Risk',3),('Nerve',3),('Leadership',1)]
F2=[(n,6 if n in('Rock','Strength') else 4) for n,_ in F]
team=f'''{kopfzeile("Single climb",FLUSS,1)}
<main style="flex: 1; min-height: 0; padding: 32px 56px 34px; display: flex; flex-direction: column; gap: 22px">
<div style="flex: 1; display: flex; gap: 24px; min-height: 0">{mitglied("bild/neu_000.jpg","Toni Berger","You, 20, Munich","Created by you",F,True)}{mitglied("bild/jack.webp","Jack Reilly","27, Fresno","Template, very good",F2)}{leer}</div>
{fuss(gross("Random team",False,ic(WU,24,"currentColor",1.8)),gross("Back")+gross("Next",True))}
</main>'''
speichern('Team','Team',team)

# ---------- 4 to 7 New climber ----------
def neu(an,rechts,unten_l):
    return f'''{kopfzeile("New climber",NEU,an)}
<main style="flex: 1; min-height: 0; padding: 32px 56px 34px; display: flex; gap: 56px">{portrait()}
<section style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 14px">{rechts}<div style="flex: 1 1 0"></div>
{fuss(unten_l,gross("Back")+gross("Next" if an<3 else "Done",True))}</section></main>'''
heim=f'<div style="{KASTEN}; justify-content: flex-start; gap: 18px; padding: 22px 24px">{"".join(zeile_(*z) for z in [("Country","West Germany"),("Home","Munich"),("Age","20")])}</div>'
speichern('Home','New climber',neu(0,heim,gross("Random home",False,ic(WU,24,"currentColor",1.8))))
mw=''.join(f'<button type="button" aria-pressed="{"true" if i==0 else "false"}" style="height: 52px; padding: 0 22px; border: 0; {"border-left: 1px solid #55626B;" if i else ""} font-family: inherit; font-size: 17px; {"background: #E6DCC6; color: #1D2327; font-weight: 600" if i==0 else "background: #2C343A; color: #F3F1EA; font-weight: 500"}">{t}</button>' for i,t in enumerate(('Man','Woman')))
LOOK=[('Looks','European'),('Face','1 of 30'),('Hair','Side parting'),('Hair colour','Dark brown'),('Beard','Clean shaven'),('Glasses','None'),('Headwear','None')]
aussehen=f'''<div style="display: flex; gap: 12px"><div role="group" aria-label="Man or woman" style="display: flex; border: 1px solid #55626B; border-radius: 4px; overflow: hidden; flex: none">{mw}</div><input type="text" aria-label="First name" value="Toni" style="{feld}; flex: 1; min-width: 0"><input type="text" aria-label="Last name" value="Berger" style="{feld}; flex: 1.2; min-width: 0"><button type="button" aria-label="Random name" style="width: 52px; height: 52px; border-radius: 4px; border: 1px solid #7FA0B0; background: #2C343A; color: #F3F1EA; display: grid; place-items: center; padding: 0; flex: none">{ic(WU,26,"currentColor",1.8)}</button></div>
<div style="{KASTEN}; flex: 1; justify-content: space-between; gap: 8px; padding: 22px 24px">{"".join(zeile_(*z) for z in LOOK)}</div>'''
speichern('Look','New climber',neu(1,aussehen,gross("Random look",False,ic(WU,24,"currentColor",1.8))))
# Talent: Punkte nach P186, Kosten nach der Tabelle bei den Punkten (1,2,3,4,5,6,8,10,13,16)
KO=[0,1,2,3,4,5,6,8,10,13,16]
WERTE=[('Rock',5),('Ice',3),('Endurance',4),('Strength',4),('Altitude',2),('Survival',3),('Navigation',2),('Risk',3),('Nerve',3),('Leadership',1)]
frei=30-sum(KO[w] for _,w in WERTE)
def fz(n,w):
    b=lambda s,d:f'<button type="button" aria-label="{"Less" if d<0 else "More"} {n.lower()}" style="width: 44px; height: 44px; border-radius: 4px; border: 1px solid #55626B; background: #2C343A; color: #F3F1EA; font-size: 22px; font-weight: 600; padding: 0; flex: none">{s}</button>'
    return f'<div style="display: flex; align-items: center; gap: 10px"><span style="flex: 1; color: #C3CBCF">{n}</span>{b("−",-1)}<span style="width: 44px; text-align: center; font-size: 20px; font-weight: 600">{w}</span>{b("+",1)}</div>'
talent=f'''<div style="{KASTEN}; gap: 10px; padding: 20px 24px">{"".join(zeile_(*z) for z in [("Talent","Good"),("Focus","Rock and big wall"),("Skill points","30")])}</div>
<div style="{KASTEN}; flex: 1; padding: 18px 24px; gap: 10px"><div style="display: flex; justify-content: space-between; {BC}; font-size: 22px; font-weight: 600; color: #E6DCC6"><span>Skills</span><span>{frei} points left</span></div>
<div style="display: grid; grid-template-columns: 1fr 1fr; column-gap: 40px; row-gap: 6px">{"".join(fz(*x) for x in WERTE)}</div></div>'''
speichern('Talent','New climber',neu(2,talent,gross("Random talent",False,ic(WU,24,"currentColor",1.8))))
EIG=list(K['eigenschaften'].items());KOERPER=EIG[:16];CHAR=EIG[16:]
en=lambda c:c.replace('_',' ').capitalize()
GEW={'CALM_UNDER_PRESSURE','STUBBORN','AMBITIOUS','ADVENTUROUS'};GEWK={'FAST_RECOVERY'}
GEGEN={'PANIC_PRONE','UNAMBITIOUS','NERVOUS'};GEGENK={'SLOW_RECOVERY'}
def ch(c,an,aus):
    s="background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327; font-weight: 600" if an else "background: #252C31; border: 1px solid #3A444B; color: #66727A" if aus else "background: #2C343A; border: 1px solid #55626B; color: #F3F1EA"
    return f'<button type="button" aria-pressed="{"true" if an else "false"}"{" disabled" if aus else ""} style="height: 40px; padding: 0 12px; border-radius: 4px; font-family: inherit; font-size: 15px; {s}">{en(c)}</button>'
def gruppe(t,z,L,an,aus):return f'<div style="display: flex; justify-content: space-between; {BC}; font-size: 22px; font-weight: 600; color: #E6DCC6"><span>{t}</span><span>{z}</span></div><div style="display: flex; flex-wrap: wrap; gap: 8px">{"".join(ch(v["kuerzel"],v["kuerzel"] in an,v["kuerzel"] in aus) for _,v in L)}</div>'
charakter=f'<div style="{KASTEN}; flex: 1; gap: 12px; padding: 18px 22px">{gruppe("Character","4 of 3 to 6",CHAR,GEW,GEGEN)}<div style="height: 6px"></div>{gruppe("Body","1 of up to 2",KOERPER,GEWK,GEGENK)}</div>'
speichern('Character','New climber',neu(3,charakter,gross("Random character",False,ic(WU,24,"currentColor",1.8))))

# ---------- 8 Packing ----------
T1=[('Rope',3.5),('Helmet',0.4),('Jumars',0.7),('Bivouac sack',0.7),('Sleeping bag',1.3),('Hammock',1.0),('Nuts',3.0),('Food and gas, 4 days',4.0)]
T2=[('Rope',3.5),('Helmet',0.4),('Jumars',0.7),('Bivouac sack',0.7),('Sleeping bag',1.3),('Hammock',1.0),('Etriers and pitons',6.0),('Hauling gear',2.0),('Food and gas, 4 days',4.0)]
T3=[('Crampons',0.9),('Ice axe',0.5),('Ice tools',1.4)]
fmt=lambda x:f'{x:.1f}'.replace('.0','') if x==int(x) else f'{x:.1f}'
def spalte(kopf,L,bild=None,zu_viel=False):
    s=sum(k for _,k in L)
    g=f'<img alt="" src="{bild}" style="width: 52px; height: 52px; border-radius: 50%; object-fit: cover">' if bild else ''
    teile=''.join(f'<div draggable="true" style="display: flex; justify-content: space-between; align-items: center; height: 44px; padding: 0 14px; border-radius: 4px; background: #20262B; border: 1px solid #3A444B; cursor: grab"><span>{n}</span><span style="color: #C3CBCF">{fmt(k)} kg</span></div>' for n,k in L)
    return f'''<div style="{KASTEN}; flex: 1; min-width: 0; gap: 8px; padding: 18px">
<div style="display: flex; align-items: center; gap: 12px; padding-bottom: 10px; border-bottom: 1px solid #47535B">{g}<span style="{BC}; font-size: 24px; font-weight: 600">{kopf}</span><span style="margin-left: auto; font-size: 22px; font-weight: 600; color: {OC if zu_viel else "#F3F1EA"}">{fmt(s)} kg</span></div>{teile}</div>'''
pack=f'''{kopfzeile("Single climb",FLUSS,2)}
<main style="flex: 1; min-height: 0; padding: 28px 56px 34px; display: flex; flex-direction: column; gap: 20px">
<div style="flex: 1; min-height: 0; display: flex; gap: 22px">{spalte("Toni Berger",T1,"bild/neu_000.jpg")}{spalte("Jack Reilly",T2,"bild/jack.webp",True)}{spalte("Stays at Camp 4",T3)}</div>
{fuss(gross("Pack again"),gross("Back")+gross("Start climb",True))}
</main>'''
speichern('Packing','Packing',pack)

# ---------- 9 Report ----------
R=[('Outcome','Summit, both back at Camp 4'),('Time','4 days, 7 hours'),('Summits','El Capitan'),('Injuries','Jack Reilly, bruised knee'),('Frostbite','None'),('New','Your first big wall')]
bericht=f'''{kopfzeile("Report")}
<main style="flex: 1; min-height: 0; padding: 32px 56px 34px; display: flex; gap: 48px">
{papier('<img alt="The line you climbed" src="bild/elcap_route.jpg" style="width: 716px; height: 640px; object-fit: cover; display: block"><div style="flex: 1; display: flex; align-items: center; justify-content: space-between"><span style="'+BC+'; font-size: 34px; font-weight: 700">El Capitan, The Nose</span><span style="font-size: 17px">May 1975</span></div>','width: 760px; flex: none')}
<section style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 14px">
<div style="{KASTEN}; flex: 1; gap: 0; padding: 10px 26px">{"".join(f'<div style="display: flex; justify-content: space-between; gap: 16px; padding: 18px 0; border-bottom: 1px solid #3A444B; font-size: 18px"><span style="color: #C3CBCF">{a}</span><span style="font-weight: 600; text-align: right; color: {GR if a=="Outcome" else "#F3F1EA"}">{b}</span></div>' for a,b in R)}</div>
{fuss(gross("Read again"),gross("New climb",True))}
</section></main>'''
speichern('Report','Report',bericht)
print('ok')

# ---------- 10 Menü (Zeichen oben rechts, P325) ----------
RAD='<circle cx="12" cy="12" r="3"/><path d="M12 2v3M12 19v3M2 12h3M19 12h3M4.9 4.9 7 7M17 17l2.1 2.1M19.1 4.9 17 7M7 17l-2.1 2.1"/>'
def mit_zeichen(kopf_html):
    return kopf_html.replace('</header>',f'<button type="button" aria-label="Menu" style="margin-left: {"34px" if "margin-left: auto" in kopf_html else "auto"}; width: 48px; height: 48px; border-radius: 4px; border: 1px solid #55626B; background: #2C343A; color: #F3F1EA; display: grid; place-items: center; padding: 0">{ic(RAD,24)}</button></header>',1)
X='<path d="M6 6l12 12M18 6 6 18"/>'
menue=wo.replace(kopfzeile("Single climb",FLUSS,0),mit_zeichen(kopfzeile("Single climb",FLUSS,0)))+f'''<div style="position: absolute; inset: 0; background: rgba(10,13,15,0.66); display: grid; place-items: center">
<div style="{KASTEN}; width: 420px; gap: 14px; padding: 26px 28px; background: #252C31">
<div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 6px"><span style="{BC}; font-size: 30px; font-weight: 700">Menu</span><button type="button" aria-label="Close" style="width: 44px; height: 44px; border-radius: 4px; border: 1px solid #55626B; background: none; color: #F3F1EA; display: grid; place-items: center; padding: 0">{ic(X,22)}</button></div>
{"".join(f'<div style="display: flex">{gross(t,i==0)}</div>'.replace("display: inline-flex","display: flex; flex: 1") for i,t in enumerate(["Save","Load","Settings","Quit"]))}
</div></div>'''
speichern('Menu','Menu',menue)

# ---------- 11 Einstellungen (P324, P330) ----------
einst=f'''{mit_zeichen(kopfzeile("Settings"))}
<main style="flex: 1; min-height: 0; padding: 32px 56px 34px; display: flex; flex-direction: column; gap: 14px">
<div style="{KASTEN}; width: 900px; gap: 18px; padding: 24px 26px">{"".join(zeile_(*z) for z in [("Language","English"),("Units","Metres and Celsius"),("Display","Full screen")])}</div>
<div style="flex: 1"></div>
{fuss("<span></span>",gross("Back",True))}
</main>'''
speichern('Settings','Settings',einst)
print('ok2')
