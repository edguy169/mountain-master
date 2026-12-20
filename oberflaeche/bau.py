import json
B={'logo':'2f5cacd473d2b81ba5e43c1c6a25d6e9','berg':'c3c23825199e38343b5eb909a59dd2ae','papier':'4fef0ec727b4915f55f4a48a6a9d1b5f','schiefer':'1891125f4aff0afa29167f96aa397e84','ich':'27d97a31ed53fb1ac2aa6d6d9aa52464','hans':'6655bac3e3e792542f2237527478f741','werner':'c964e9166bd5546f3708bfbc2d539fed'}
BC="font-family: 'Barlow Condensed', sans-serif"
def ic(p,s=20,f='currentColor',w=1.7):return f'<svg aria-hidden="true" width="{s}" height="{s}" viewBox="0 0 24 24" fill="none" stroke="{f}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round" style="flex: none">{p}</svg>'
I=dict(home='<path d="M3 11.5 12 4l9 7.5"/><path d="M5.5 10.5V20h13v-9.5M9.5 20v-6h5v6"/>',welt='<path d="m2 20 7.5-13 3 5 2.5-4 7 12H2Z"/><path d="m7.5 10 2 2 2-2"/>',leute='<circle cx="8" cy="8" r="3"/><circle cx="16.5" cy="9" r="2.5"/><path d="M2.5 20c.5-4.5 2.5-7 5.5-7s5 2.5 5.5 7M13 14c3.8-1.5 7 .8 8 5"/>',plan='<path d="M5 20c0-5 7-4 7-8s7-3 7-8"/><circle cx="5" cy="20" r="1.5"/><circle cx="19" cy="4" r="1.5"/>',buch='<path d="M5 3h12a2 2 0 0 1 2 2v16H7a2 2 0 0 1-2-2z"/><path d="M7 3v18M10 8h6M10 12h6M10 16h4"/>',rad='<circle cx="12" cy="12" r="3"/><path d="M12 2v3M12 19v3M2 12h3M19 12h3M4.9 4.9 7 7M17 17l2.1 2.1M19.1 4.9 17 7M7 17l-2.1 2.1"/>',vor='<path d="M5 12h12M13 7l5 5-5 5"/>',warn='<path d="M12 3 22 20H2L12 3Z"/><path d="M12 9v5M12 17h.01"/>',ok='<path d="m5 12.5 4.5 4.5L19 7.5"/>',wolke='<path d="M7 18h10a4 4 0 0 0 .6-7.95A6 6 0 0 0 6.1 11.1 3.5 3.5 0 0 0 7 18Z"/>')
GR,OC='#A3C093','#E8AE5C'
def stand(t,art):
    f=GR if art=='ok' else OC;return f'<span style="display: inline-flex; align-items: center; gap: 6px; color: {f}; font-weight: 500">{ic(I["ok" if art=="ok" else "warn"],15,f,2)}{t}</span>'
def nav(t,i,an=False,n=None):
    z=f'<span style="margin-left: auto; min-width: 22px; height: 22px; border-radius: 11px; background: #E8AE5C; color: #1D2327; font-size: 13px; font-weight: 600; display: grid; place-items: center">{n}</span>' if n else ''
    s='background: #35505F; border: 1px solid #7FA0B0; color: #F3F1EA' if an else 'background: rgba(44,52,58,0.55); border: 1px solid #3A444B; color: #CDD4D7'
    return f'<button type="button"{" aria-current=page".replace("page",chr(34)+"page"+chr(34)) if an else ""} style="display: flex; align-items: center; gap: 12px; height: 52px; padding: 0 14px; border-radius: 4px; {s}; {BC}; font-size: 19px; font-weight: 500; letter-spacing: 0.06em; text-align: left">{ic(I[i],22)}{t}{z}</button>'
def kopf(t,r=''):return f'<div style="display: flex; align-items: baseline; justify-content: space-between; gap: 12px; padding-bottom: 10px; border-bottom: 1px solid #47535B"><h2 style="margin: 0; {BC}; font-size: 20px; font-weight: 600; letter-spacing: 0.06em; color: #E6DCC6">{t}</h2>{r}</div>'
def weiter(t):return f'<button type="button" style="display: flex; align-items: center; gap: 6px; padding: 0; border: 0; background: none; color: #B9CDD7; font-family: inherit; font-size: 15px; font-weight: 500">{t}{ic(I["vor"],16)}</button>'
KASTEN='background: rgba(44,52,58,0.78); border: 1px solid #47535B; border-radius: 5px; padding: 16px 20px; box-sizing: border-box; display: flex; flex-direction: column'
def zeile(a,b,c='#F3F1EA'):return f'<div style="display: flex; justify-content: space-between; gap: 12px"><span style="color: #C3CBCF">{a}</span><span style="color: {c}; font-weight: 500">{b}</span></div>'
def frage(a,b,k):return f'<div style="display: flex; align-items: center; justify-content: space-between; gap: 12px"><div style="min-width: 0"><div style="font-weight: 600">{a}</div><div style="color: #F3F1EA">{b}</div></div><button type="button" style="height: 40px; padding: 0 14px; border-radius: 4px; flex: none; background: none; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 15px; font-weight: 500">{k}</button></div>'
def karte(t,s,k,haupt=False,tag=''):
    kn=''.join(f'<button type="button" style="height: 44px; padding: 0 18px; border-radius: 4px; font-family: inherit; font-size: 16px; font-weight: 600; {"background: #2C4756; border: 1px solid #2C4756; color: #F6F3EA" if i==0 and haupt else "background: rgba(255,255,255,0.28); border: 1.5px solid #5A5547; color: #2B2A25"}">{x}</button>' for i,x in enumerate(k))
    return f'<div style="display: flex; flex-direction: column; gap: 6px; flex: {"1.25" if haupt else "1"} 1 0; min-width: 0"><div style="min-height: 22px; font-size: 14px; font-weight: 600; color: #8A4B12">{tag}</div><h3 style="margin: 0; {BC}; font-size: 25px; line-height: 1.12; font-weight: 600; color: #23221E">{t}</h3><p style="margin: 0; font-size: 16px; line-height: 1.4; color: #45423A">{s}</p><div style="display: flex; gap: 10px; margin-top: auto; padding-top: 10px">{kn}</div></div>'
TR='<div style="width: 1px; align-self: stretch; background: #B9AE97"></div>'
W=[('Mo 11.','Arbeit','Kraft'),('Di 12.','Arbeit','Ausdauer'),('Mi 13.','Arbeit','frei'),('Do 14.','Arbeit','Kraft'),('Fr 15.','Arbeit','frei'),('Sa 16.','Hans fragt',''),('So 17.','Ausdauer','frei')]
def tag(i,d,a,b):
    heute=i==3;weg=i<3
    k=lambda t,h,art:f'<div style="height: {h}px; border-radius: 3px; display: grid; place-items: center; font-size: 15px; {art}">{t}</div>'
    ar='background: #3A444B; color: #D9DEE0';tr='background: #35505F; color: #F3F1EA';fr='border: 1px solid #47535B; box-sizing: border-box; color: #B4BEC3';hf='border: 1.5px dashed #E8AE5C; box-sizing: border-box; color: #F0C27E; font-weight: 500'
    art=lambda t:ar if t=='Arbeit' else fr if t in('frei','Anna') else tr
    innen=k(a,80,hf) if i==5 else k(a,44,art(a))+k(b,30,art(b))
    return f'<div style="display: flex; flex-direction: column; gap: 6px; padding: 8px 6px; border-radius: 4px; {"background: rgba(243,241,234,0.10); outline: 1.5px solid #E6DCC6" if heute else ""}; opacity: {"0.78" if weg else "1"}"><div style="text-align: center; font-size: 15px; font-weight: {600 if heute else 500}; color: {"#F3F1EA" if heute else "#C3CBCF"}">{d}</div>{innen}</div>'
def brief(wer,was,wann,neu,bild=None):
    g=f'<img alt="" src="/_blob/{B[bild]}" style="width: 40px; height: 40px; border-radius: 50%; object-fit: cover; flex: none">' if bild else f'<img alt="" src="bild/{wer.lower()}.webp" style="width: 40px; height: 40px; border-radius: 50%; object-fit: cover; flex: none">' if wer in('Sepp','Anna','Lisl','Kurt') else f'<div aria-hidden="true" style="width: 40px; height: 40px; border-radius: 50%; border: 1px solid #5E6C75; box-sizing: border-box; display: grid; place-items: center; flex: none; {BC}; font-size: 18px; color: #D9DEE0">{wer[0]}</div>'
    return f'<button type="button" style="display: flex; align-items: center; gap: 12px; min-height: 52px; padding: 0; border: 0; background: none; text-align: left; font-family: inherit; color: #F3F1EA">{g}<span style="flex: 1; min-width: 0; display: flex; flex-direction: column"><span style="font-size: 16px; font-weight: {600 if neu else 400}">{wer}</span><span style="font-size: 15px; color: {"#E1E5E6" if neu else "#B4BEC3"}">{was}</span></span><span style="font-size: 14px; color: {OC if neu else "#A9B4BB"}; align-self: flex-start; padding-top: 4px">{wann}</span></button>'
def termin(d,t,r=''):return f'<div style="display: flex; gap: 14px; align-items: center; font-size: 15px"><span style="width: 66px; flex: none; color: #A9B4BB">{d}</span><span style="color: #F3F1EA">{t}</span><span style="margin-left: auto">{r}</span></div>'
ZK='height: 44px; border-radius: 4px; font-family: inherit; font-size: 16px; font-weight: 500'
kante=open('kante.txt').read().strip()
root=f'''<div style="width: 1600px; height: 900px; box-sizing: border-box; display: flex; overflow: hidden; background: #1D2327 url(/_blob/{B['schiefer']}); font-family: 'Barlow', sans-serif; color: #F3F1EA; font-size: 16px; line-height: 1.35">
<nav aria-label="Hauptseiten" style="width: 212px; flex: none; box-sizing: border-box; padding: 20px 16px; display: flex; flex-direction: column; gap: 10px; background: rgba(18,22,25,0.6); border-right: 1px solid #3A444B">
<img alt="Mountain Master" src="/_blob/{B['logo']}" style="width: 136px; height: 140px; align-self: center; margin-bottom: 16px">
{nav('Zuhause','home',True)}{nav('Welt','welt')}{nav('Kletterer','leute')}{nav('Planung','plan',n=1)}
<div style="margin-top: auto; display: flex; align-items: center; gap: 12px; padding-top: 16px; border-top: 1px solid #3A444B"><img alt="" src="/_blob/{B['ich']}" style="width: 52px; height: 52px; border-radius: 50%; object-fit: cover"><div><div style="{BC}; font-size: 20px; font-weight: 600">Toni Berger</div><div style="font-size: 15px; color: #B4BEC3">24, Schreiner</div></div></div>
</nav>
<div style="flex: 1; min-width: 0; display: flex; flex-direction: column">
<header style="height: 84px; flex: none; box-sizing: border-box; padding: 0 28px; display: flex; align-items: center; gap: 30px; border-bottom: 1px solid #3A444B; background: rgba(18,22,25,0.45)">
<div style="{BC}; font-size: 28px; font-weight: 600; white-space: nowrap">Donnerstag, 14. März 1963</div>
<div style="display: flex; align-items: center; gap: 9px; color: #D5DBDE; white-space: nowrap">{ic(I['wolke'],22)}München, 6 Grad, bewölkt</div>
<div style="white-space: nowrap; color: #D5DBDE">Geld <strong style="font-weight: 600; color: #F3F1EA">1.240 M</strong></div>
<div style="white-space: nowrap">{stand('gesund, ausgeruht','ok')}</div>
<div style="margin-left: auto; display: flex; gap: 8px"><button type="button" style="{ZK}; padding: 0 14px; background: #2C343A; border: 1px solid #55626B; color: #F3F1EA">1 Tag</button><button type="button" style="{ZK}; padding: 0 14px; background: #2C343A; border: 1px solid #55626B; color: #F3F1EA">1 Woche</button><button type="button" style="{ZK}; padding: 0 18px; background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327; font-weight: 600; display: flex; align-items: center; gap: 8px; white-space: nowrap">Bis etwas passiert{ic(I['vor'],18)}</button><button type="button" aria-label="Einstellungen" style="{ZK}; width: 44px; background: none; border: 0; color: #C3CBCF; display: grid; place-items: center; padding: 0">{ic(I['rad'],22)}</button></div>
</header>
<main style="flex: 1; min-height: 0; padding: 22px 28px 26px; display: flex; flex-direction: column; gap: 18px">
<section aria-label="Was jetzt?" style="position: relative; flex: none; filter: drop-shadow(0 5px 9px rgba(0,0,0,0.45))">
<div style="background: #E0D7C3 url(/_blob/{B['papier']}); clip-path: polygon({kante}); display: flex; gap: 26px; padding: 20px 0 20px 78px; height: 206px; box-sizing: border-box; overflow: hidden">
<div style="width: 118px; flex: none"><h1 style="margin: 0; {BC}; font-size: 36px; line-height: 1; font-weight: 700; color: #23221E">Was jetzt?</h1></div>
{karte('Hans will am Samstag in den Klettergarten','Er bringt das Seil mit und holt dich um 7 Uhr ab.',['Zusagen','Absagen'],True,'Antwort bis morgen')}{TR}
{karte('Dein Eis rostet ein','Du warst seit Januar nicht mehr im Eis. Noch liegt genug Schnee.',['Tour planen'])}{TR}
{karte('Urlaub für Zermatt fehlt','Im August geht es los, eingetragen ist noch nichts.',['Urlaub eintragen'])}
<div style="position: relative; width: 318px; flex: none; margin-left: -10px"><img alt="Zeichnung vom Matterhorn" src="/_blob/{B['berg']}" style="position: absolute; left: -44px; top: -38px; width: 440px; height: 213px; mix-blend-mode: multiply; opacity: 0.86"><div style="position: absolute; left: 6px; bottom: -4px; text-align: left; font-family: 'Kalam', cursive; font-size: 19px; line-height: 1.2; color: #3B372E; transform: rotate(-2deg)">Hörnligrat<br>im August!</div></div>
</div>
<svg aria-hidden="true" width="34" height="84" viewBox="0 0 34 84" fill="none" style="position: absolute; left: 24px; top: -12px; transform: rotate(-7deg)"><path d="M10 26v36a8 8 0 0 0 16 0V16a11 11 0 0 0-22 0v48" stroke="#77726a" stroke-width="3.4" stroke-linecap="round"/><path d="M10 26v36a8 8 0 0 0 16 0V16a11 11 0 0 0-22 0v48" stroke="#c9c6bf" stroke-width="1.3" stroke-linecap="round"/></svg>
</section>
<div style="flex: none; display: grid; grid-template-columns: minmax(0, 1.95fr) minmax(0, 1fr); gap: 18px">
<section style="{KASTEN}; gap: 10px">{kopf('Diese Woche',weiter('Wochenplan ändern'))}
<div style="display: grid; grid-template-columns: repeat(7, minmax(0, 1fr)); gap: 6px">{''.join(tag(i,*w) for i,w in enumerate(W))}</div>
<div style="display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); column-gap: 36px; row-gap: 6px; padding-top: 4px">{termin('1. April','Lohn')}{termin('1. Nov.','Genehmigung für den Noshaq')}{termin('10. Aug.','Zermatt, zwei Wochen',stand('Urlaub fehlt','w'))}{termin('1. Dez.','Team für den Noshaq')}</div></section>
<section style="{KASTEN}; gap: 6px">{kopf('Post',weiter('Alle Briefe'))}
{brief('Hans','Samstag, Klettergarten?','heute',True,'hans')}{brief('Sepp','Im Mai auf den Watzmann?','heute',True)}{brief('Werner','Deine Bilder vom Eiger','9. März',False,'werner')}</section>
</div>
<div style="flex: 1; min-height: 0; display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 18px">
<section style="{KASTEN}; gap: 10px">{kopf('Arbeit und Geld',weiter('Öffnen'))}<div style="display: flex; flex-direction: column; gap: 5px">{zeile('Lohn als Schreiner','700 M')}{zeile('Miete, kleine Wohnung','60 M')}{zeile('Essen und Leben, normal','280 M')}<div style="border-top: 1px solid #47535B; padding-top: 6px; margin-top: 2px">{zeile('Bleibt im Monat','360 M',GR)}</div>{zeile('Urlaub übrig','17 Tage')}</div></section>
<section style="{KASTEN}; gap: 10px">{kopf('Form und Gesundheit',weiter('Training ändern'))}<div style="display: flex; flex-direction: column; gap: 5px">{zeile('Fels',stand('in Form','ok'))}{zeile('Eis',stand('rostet ein','w'))}{zeile('Ausdauer',stand('in Form','ok'))}{zeile('Kraft',stand('in Form','ok'))}{zeile('Verletzungen','keine')}</div></section>
<section style="{KASTEN}; gap: 10px">{kopf('Daheim',weiter('Öffnen'))}<div style="display: flex; flex-direction: column; gap: 10px">{frage('Anna','„Was machst du im August?“','Antworten')}<div style="border-top: 1px solid #47535B; padding-top: 10px">{frage('Ausrüstung',stand('Riemen am Steigeisen gerissen','w'),'Neu kaufen')}</div></div></section>
</div>
</main>
</div>
</div>'''.replace('Seid Oktober','Seit Oktober')
html=f'''<!doctype html>
<html lang="de">
<head>
<meta charset="utf-8">
<title>Zuhause</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Barlow:wght@400;500;600&amp;family=Barlow+Condensed:wght@500;600;700&amp;family=Kalam:wght@400&amp;display=swap">
<style>
body{{margin:0}}
a{{color:#B9CDD7}}a:hover{{color:#F3F1EA}}
button{{cursor:pointer}}
</style>
</helmet>
{root}
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{{"$preview":{{"width":1600,"height":900}}}}'>
class Component extends DCLogic {{
renderVals() {{ return {{}}; }}
}}
</script>
</body>
</html>
'''
if __name__=='__main__':print(len(html))
