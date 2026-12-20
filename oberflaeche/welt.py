import bau as b,karte,json,re
from bau import *
import karte as KA
EN=[('lang="de"','lang="en"'),('Donnerstag, 14. März 1963','Thursday, 14 March 1963'),('München, 6 Grad, bewölkt','Munich, 6 °C, cloudy'),('>Geld <','>Money <'),('1.240 M','1,240 M'),('gesund, ausgeruht','healthy, rested'),('>1 Tag<','>1 day<'),('>1 Woche<','>1 week<'),('Bis etwas passiert','Until something happens'),('aria-label="Einstellungen"','aria-label="Settings"'),('aria-label="Hauptseiten"','aria-label="Main pages"'),('Zuhause','Home'),('>Welt<','>World<'),('Kletterer<','Climbers<'),('Planung<','Planning<'),('Archiv<','Archive<'),('24, Schreiner',''),
('Was jetzt?','What now?'),('Antwort bis morgen','Answer by tomorrow'),('Hans will am Samstag in den Klettergarten','Hans wants to go to the crag on Saturday'),('Er bringt das Seil mit und holt dich um 7 Uhr ab.',''),('>Zusagen<','>Say yes<'),('>Absagen<','>Say no<'),('Dein Eis rostet ein','Your ice is getting rusty'),('Du warst seit Januar nicht mehr im Eis. Noch liegt genug Schnee.',''),('Tour planen','Plan a trip'),('Urlaub für Zermatt fehlt','No leave for Zermatt yet'),('Im August geht es los, eingetragen ist noch nichts.',''),('Urlaub eintragen','Ask for leave'),('Zeichnung vom Matterhorn','Drawing of the Matterhorn'),('Hörnligrat<br>im August!','Hörnli Ridge<br>in August!'),
('Diese Woche','This week'),('Wochenplan ändern','Change weekly plan'),('Mo 11.','Mon 11'),('Di 12.','Tue 12'),('Mi 13.','Wed 13'),('Do 14.','Thu 14'),('Fr 15.','Fri 15'),('Sa 16.','Sat 16'),('So 17.','Sun 17'),('>Arbeit<','>Work<'),('>Kraft<','>Strength<'),('>Ausdauer<','>Endurance<'),('>frei<','>free<'),('Hans fragt','Hans asks'),('22. März','22 March'),('Vortrag im Alpenverein','Talk at the Alpine Club'),('14. April','14 April'),('Ostern bei den Eltern','Easter with your parents'),('1. April','1 April'),('>Lohn<','>Payday<'),('10. Aug.','10 Aug'),('Zermatt, zwei Wochen','Zermatt, two weeks'),('Urlaub fehlt','no leave yet'),
('>Post<','>Mail<'),('Alle Briefe','All letters'),('Samstag, Klettergarten?','Saturday at the crag?'),('>heute<','>today<'),('>Mutter<','>Mother<'),('Kommst du an Ostern?','Are you coming for Easter?'),('Eine Karte aus Chamonix','A postcard from Chamonix'),('9. März','9 March'),
('Arbeit und Geld','Work and money'),('>Öffnen<','>Open<'),('Lohn als Schreiner','Wage as a joiner'),('Miete, kleine Wohnung','Rent, small flat'),('Essen und Leben, normal','Food and lifestyle, normal'),('Bleibt im Monat','Left each month'),('Urlaub übrig','Leave left'),('17 Tage','17 days'),('Form und Gesundheit','Shape and health'),('Training ändern','Change training'),('>Fels<','>Rock<'),('>Eis<','>Ice<'),('in Form','in shape'),('rostet ein','getting rusty'),('Verletzungen','Injuries'),('>keine<','>none<'),('Daheim','Life at home'),('„Was machst du im August?“','“What are you doing in August?”'),('>Antworten<','>Answer<'),('Genehmigung für den Noshaq','Permit for Noshaq'),('Team für den Noshaq','Team for Noshaq'),('>1. Nov.<','>1 Nov<'),('>1. Dez.<','>1 Dec<'),('Im Mai auf den Watzmann?','Watzmann in May?'),('Deine Bilder vom Eiger','The Eiger photos you asked for'),('>Neu kaufen<','>Buy new<'),('Ausrüstung','Gear'),('Riemen am Steigeisen gerissen','Crampon strap is torn')]
def englisch(h):
    for a,c in EN:
        if a not in h and a!='':fehlt.append(a)
        h=h.replace(a,c)
    h=h.replace('Öffnen','Open');return h
fehlt=[];home=englisch(b.html);print('nicht gefunden',fehlt);print('deutsch übrig',re.findall(r'>[^<]*[äöüß][^<]*<',home))
home=home.replace('Ausdauer<','Endurance<').replace('Kraft<','Strength<')
open('project/Main.dc.html','w',encoding='utf8').write(home)
# Welt
KA.bild();C=KA.punkte();K='<!--k-->'
INK='#2B3230'
def punkt(c):
    r=9 if c['n']<8 else 12 if c['n']<25 else 15 if c['n']<80 else 19;gutm=c['g']/c['n']>.5
    if c['y']>476 or c['y']<8:return ''
    return f'<button type="button" aria-label="{c["en"]}, {c["n"]} mountains" style="position: absolute; left: {c["x"]-r:.0f}px; top: {c["y"]-r:.0f}px; width: {2*r}px; height: {2*r}px; padding: 0; border-radius: 50%; border: 1.5px solid {"#2F4A2C" if gutm else "#5A5A50"}; background: {"#6F9163" if gutm else "#EDE6D6"}; color: {"#FFFFFF" if gutm else "#3A3A33"}; font-family: inherit; font-size: {14 if r>12 else 12}px; font-weight: 600; line-height: 1">{c["n"]}</button>'
for c in C:c['en']=c['name'][0].replace('mit','with').replace('Kanadische','Canadian').replace('Neuseeländische Alpen','Southern Alps')
ANT=sum(c['n'] for c in C if c['y']>500);P=''.join(punkt(c) for c in C)
def ort(n):
    return next(c for c in C if any(n in x for x in c['name']))
def name(t,n,dx,dy):
    o=ort(n);return f'<div style="position: absolute; left: {o["x"]+dx:.0f}px; top: {o["y"]+dy:.0f}px; white-space: nowrap; {BC}; font-size: 17px; font-weight: 600; letter-spacing: 0.04em; color: {INK}; text-shadow: 0 0 3px #E6DDCA, 0 0 3px #E6DDCA, 0 0 5px #E6DDCA">{t}</div>'
def fahne(n,dx=0,dy=0):
    o=ort(n);return f'<svg aria-hidden="true" width="26" height="34" viewBox="0 0 26 34" style="position: absolute; left: {o["x"]+dx:.0f}px; top: {o["y"]+dy-34:.0f}px"><path d="M4 33V3" stroke="#2B2A25" stroke-width="2" stroke-linecap="round"/><path d="M4 4l18 5.5L4 15Z" fill="#A33E32" stroke="#6E231B" stroke-width="1"/></svg>'
al=ort('Mont Blanc')
ring=f'<div aria-hidden="true" style="position: absolute; left: {al["x"]-26:.0f}px; top: {al["y"]-26:.0f}px; width: 52px; height: 52px; box-sizing: border-box; border-radius: 50%; border: 3px solid #2C4756"></div>'
stern='<path d="m12 3 2.7 5.8 6.3.8-4.6 4.4 1.2 6.3L12 17.2 6.4 20.3l1.2-6.3L3 9.6l6.3-.8L12 3Z"/>'
namen=name('Alps','Mont Blanc',-82,-12)+name('Karakoram','Baltoro',-102,-12)+name('Himalaya','Khumbu',-34,20)+name('Patagonia','Chalt',22,-10)+name('Alaska','Alaska Range',-58,-10)+name('Rockies','Kanadische',18,-24)+name('Cordillera Blanca','Cordillera Blanca',22,-11)+name('Caucasus','Kaukasus',-4,-36)+name('New Zealand','Neuseel',-102,-2)+name('Japan','Hida',18,-10)+name('Norway','Jotun',-60,-34)
# jeder Filter ein Knopf
def filt(t,an=False):return f'<button type="button" aria-pressed="{"true" if an else "false"}" style="height: 40px; padding: 0 15px; border-radius: 4px; font-family: inherit; font-size: 16px; font-weight: 600; {"background: #2C4756; border: 1px solid #2C4756; color: #F6F3EA" if an else "background: rgba(240,233,218,0.85); border: 1.5px solid #5A5547; color: #2B2A25"}">{t}</button>'
def leg(sym,t):return f'<span style="display: inline-flex; align-items: center; gap: 8px">{sym}{t}</span>'
def kreis(f,r):return f'<span aria-hidden="true" style="width: 14px; height: 14px; box-sizing: border-box; border-radius: 50%; background: {f}; border: 1.5px solid {r}"></span>'
karteteil=f'''<section aria-label="World map" style="position: relative; flex: none; filter: drop-shadow(0 5px 9px rgba(0,0,0,0.45))">
<div style="position: relative; height: 484px; overflow: hidden; background: #E0D7C3 url(/_blob/{B['papier']}); clip-path: polygon({kante})">
<img alt="" src="/_blob/WELTBILD" style="position: absolute; left: 0; top: 0; width: 1332px; height: 484px; mix-blend-mode: multiply">
{P}{ring}{namen}{fahne('Khumbu',8,-8)}{fahne('Chalt',-34,4)}
<div style="position: absolute; left: 24px; bottom: 20px; display: flex; flex-direction: column; gap: 7px; padding: 12px 16px; background: rgba(236,228,211,0.9); border: 1px solid #A99F88; border-radius: 4px; font-size: 15px; color: #2B2A25">{leg(kreis('#6F9163','#2F4A2C'),'Good month right now')}{leg(kreis('#EDE6D6','#5A5A50'),'Not the season')}{leg('<svg aria-hidden="true" width="14" height="16" viewBox="0 0 26 34"><path d="M4 33V3" stroke="#2B2A25" stroke-width="3"/><path d="M4 4l18 5.5L4 15Z" fill="#A33E32"/></svg>','Expedition you know of')}<span style="color: #57534A">The number counts the mountains</span></div>
<button type="button" style="position: absolute; left: 640px; bottom: 18px; height: 32px; padding: 0 12px; border-radius: 16px; border: 1.5px solid #5A5A50; background: #EDE6D6; color: #3A3A33; font-family: inherit; font-size: 15px; font-weight: 600">Antarctica {ANT}</button>
<div style="position: absolute; right: 22px; top: 11px; display: flex; gap: 8px"><label style="position: relative; display: block"><span style="position: absolute; width: 1px; height: 1px; overflow: hidden; clip-path: inset(50%)">Find a mountain</span><input type="text" placeholder="Find a mountain or route" style="height: 40px; width: 212px; box-sizing: border-box; padding: 0 14px; border-radius: 4px; border: 1.5px solid #5A5547; background: rgba(240,233,218,0.95); font-family: inherit; font-size: 16px; color: #2B2A25"></label>{filt('All',True)}{filt('My goals')}{filt('In season')}{filt('Friends')}</div>
</div></section>'''
def berg(n,h,r,t=''):return f'<button type="button" style="display: flex; align-items: baseline; gap: 10px; min-height: 27px; padding: 0; border: 0; background: none; font-family: inherit; font-size: 16px; color: #F3F1EA; text-align: left"><span style="font-weight: 500">{n}</span><span style="color: #A9B4BB; font-size: 15px">{h} m</span>{t}<span style="margin-left: auto; color: #C3CBCF">{r} routes</span></button>'
ziel=f'<span style="color: #E6DCC6; font-size: 15px; display: inline-flex; gap: 5px; align-items: center">{ic(stern,14)}your goal</span>'
region=f'''<section style="{KASTEN}; gap: 9px">{kopf('Valais Alps',weiter('All 51 mountains'))}
<div style="display: flex; gap: 22px; font-size: 15px; color: #C3CBCF"><span>Best in <span style="color: #F3F1EA; font-weight: 500">GUTEMONATE</span></span><span>No permit needed</span></div>
<div style="display: flex; flex-direction: column; gap: 3px">{berg('Matterhorn','4,478',5,ziel)}{berg('Dent Blanche','4,357',6)}{berg('Weisshorn','4,505',7)}{berg('Breithorn','4,160',6)}</div>
<div style="display: flex; gap: 8px; margin-top: auto"><button type="button" style="{ZK}; flex: 1.5; background: #35505F; border: 1px solid #7FA0B0; color: #F3F1EA">Open the Matterhorn</button><button type="button" style="{ZK}; flex: 1; background: none; border: 1px solid #7FA0B0; color: #F3F1EA">New route</button></div></section>'''
def wer(n,w,s):return f'<button type="button" style="display: flex; justify-content: space-between; gap: 12px; min-height: 44px; padding: 0; border: 0; background: none; font-family: inherit; text-align: left; color: #F3F1EA"><span><span style="display: block; font-size: 16px; font-weight: 500">{n}</span><span style="display: block; font-size: 15px; color: #B4BEC3">{w}</span></span><span style="font-size: 15px; color: #A9B4BB; white-space: nowrap">{s}</span></button>'
leute=f'''<section style="{KASTEN}; gap: 9px">{kopf('Who is where',weiter('Everyone'))}{wer('Werner','Chamonix','9 March')}{wer('Norman Dyer','Leading 20 climbers to Everest','leaves in March')}{wer('A British and an Italian team','Both at the Central Tower of Paine','since December')}</section>'''
zeitung=f'''<section aria-label="News" style="position: relative; filter: drop-shadow(0 4px 7px rgba(0,0,0,0.4)); transform: rotate(0.5deg)"><div style="height: 100%; box-sizing: border-box; padding: 16px 22px; background: #E0D7C3 url(/_blob/{B['papier']}) right bottom; color: #23221E; display: flex; flex-direction: column; gap: 7px">
<div style="display: flex; justify-content: space-between; align-items: baseline; border-bottom: 3px double #4A463C; padding-bottom: 6px"><h2 style="margin: 0; font-family: 'Old Standard TT', serif; font-size: 23px; font-weight: 700; line-height: 1">Mountain News</h2><span style="font-size: 15px; color: #45423A">February 1963</span></div>
<h3 style="margin: 2px 0 0; font-family: 'Old Standard TT', serif; font-size: 20px; line-height: 1.15; font-weight: 700">Two teams, one tower</h3>
<p style="margin: 0; font-family: 'Old Standard TT', serif; font-size: 16px; line-height: 1.35">British and Italian climbers camp below the same peak in Patagonia. Nobody has climbed it yet.</p>
<div style="border-top: 1px solid #8C836E; padding-top: 7px; display: flex; flex-direction: column; gap: 4px; font-family: 'Old Standard TT', serif; font-size: 16px; line-height: 1.25"><span>Hellerkamm to scout the Rupal Face in June</span><span>Dyer plans two routes on Everest</span></div>
<button type="button" style="display: flex; align-items: center; gap: 6px; margin-top: auto; padding: 0; border: 0; background: none; color: #2C4756; font-family: inherit; font-size: 15px; font-weight: 600">Read the whole page{ic(I['vor'],16)}</button></div></section>'''
MO=['January','February','March','April','May','June','July','August','September','October','November','December'];g=KA.gut()['PENNINE_ALPS_VALAIS_ALPS'];region=region.replace('GUTEMONATE',f'{MO[g[0]-1]} to {MO[g[-1]-1]}');print(g)
main=f'''<main style="flex: 1; min-height: 0; padding: 22px 28px 26px; display: flex; flex-direction: column; gap: 18px">
{karteteil}
<div style="flex: 1; min-height: 0; display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 18px">{region}{leute}{zeitung}</div>
</main>'''
w=re.sub(r'<main .*?</main>',lambda m:main,home,flags=re.S)
w=w.replace(nav('Home','home',True),nav('Home','home')).replace(nav('World','welt'),nav('World','welt',True)).replace('<title>Home</title>','<title>World</title>').replace('family=Kalam:wght@400','family=Kalam:wght@400&amp;family=Old+Standard+TT:wght@400;700')
try:w=w.replace('WELTBILD',open('weltbild.txt').read().strip())
except FileNotFoundError:pass
open('project/World.dc.html','w',encoding='utf8').write(w);print(len(w))

# ---------- Jemand fragt etwas: ein Blatt Papier mit höchstens drei Antworten ----------
def blatt(wer,frage_,antworten,gedanke=''):
    k=''.join(f'<button type="button" style="min-height: 52px; padding: 10px 18px; border-radius: 4px; background: rgba(255,255,255,0.28); border: 1px solid #5B564A; color: #23221E; font-family: inherit; font-size: 18px; font-weight: 500; text-align: left">{a}</button>' for a in antworten)
    g=f'<div style="font-family: Kalam, cursive; font-size: 20px; line-height: 1.3; color: #3B372E; transform: rotate(-1deg)">{gedanke}</div>' if gedanke else ''
    return f'''<div style="position: absolute; inset: 0; background: rgba(14,18,21,0.66); display: grid; place-items: center; z-index: 5"><section role="dialog" aria-label="{wer} asks" style="width: 640px; filter: drop-shadow(0 10px 22px rgba(0,0,0,0.55))"><div style="background: #E0D7C3 url(/_blob/{B['papier']}); color: #23221E; padding: 32px 38px 34px; display: flex; flex-direction: column; gap: 20px"><div style="display: flex; align-items: center; gap: 16px"><span aria-hidden="true" style="width: 60px; height: 60px; border-radius: 50%; border: 1.5px solid #5B564A; box-sizing: border-box; display: grid; place-items: center; flex: none; {BC}; font-size: 27px">{wer[0]}</span><div><div style="font-size: 16px; color: #45423A">{wer}</div><h2 style="margin: 0; {BC}; font-size: 31px; line-height: 1.1; font-weight: 700">{frage_}</h2></div></div>{g}<div style="display: flex; flex-direction: column; gap: 10px">{k}</div></div></section></div>'''
fr_=blatt('Anna','What are you doing in August?',['“Hans and I are climbing the Matterhorn.”','“A few easy days in Zermatt.”','“I don’t know yet.”'],'She has heard of the Matterhorn. Playing it down won’t work.')
q=home.replace('</main>',fr_+'</main>',1).replace('<title>Home</title>','<title>Anna asks</title>')
open('project/Question.dc.html','w',encoding='utf8').write(q)
