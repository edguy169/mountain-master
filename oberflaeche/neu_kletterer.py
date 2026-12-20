"""New climber, Schritt Look: ein Baukasten zum Durchklicken (P310)."""
import re,json
from expedition import *
WAS=[('Looks','European',None),('Face','1 of 30','g'),('Hair','Side parting','f'),('Hair colour','Dark brown',None),('Beard','Clean shaven','b'),('Glasses','None',None),('Headwear','None',None)]
SCHR=['Start','Home','Look','Talent','Character']
pf=lambda d:ic('<path d="M15 5l-7 7 7 7"/>' if d<0 else '<path d="M9 5l7 7-7 7"/>',22,'currentColor',2)
def zeile_(n,w_,k):
    b=lambda d:f'<button type="button" aria-label="{"Previous" if d<0 else "Next"} {n.lower()}" data-k="{k or ""}" data-d="{d}" style="width: 52px; height: 48px; border-radius: 4px; border: 1px solid #55626B; background: #2C343A; color: #F3F1EA; display: grid; place-items: center; padding: 0; flex: none">{pf(d)}</button>'
    return f'<div style="display: flex; align-items: center; gap: 10px"><span style="width: 128px; flex: none; color: #C3CBCF">{n}</span>{b(-1)}<span data-w="{k or ""}" style="flex: 1; height: 48px; border-radius: 4px; background: #20262B; display: grid; place-items: center; font-size: 18px; font-weight: 600">{w_}</span>{b(1)}</div>'
feld='height: 52px; box-sizing: border-box; padding: 0 16px; border-radius: 4px; border: 1px solid #55626B; background: #1D2327; color: #F3F1EA; font-family: inherit; font-size: 19px; font-weight: 500'
WU='<rect x="4" y="4" width="16" height="16" rx="2.5"/><path d="M8.5 8.5h.01M15.5 8.5h.01M12 12h.01M8.5 15.5h.01M15.5 15.5h.01" stroke-width="2.6"/>'
gross=lambda t,h=False,i='':f'<button type="button" style="height: 54px; padding: 0 26px; border-radius: 4px; font-family: inherit; font-size: 18px; font-weight: 600; display: inline-flex; align-items: center; gap: 10px; white-space: nowrap; {"background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327" if h else "background: #2C343A; border: 1px solid #7FA0B0; color: #F3F1EA"}">{i}{t}</button>'
schritte=''.join(f'<span style="display: inline-flex; align-items: center; gap: 10px; {"color: #F3F1EA; font-weight: 600" if i==2 else "color: #A9B4BB"}"><span style="width: 30px; height: 30px; border-radius: 50%; display: grid; place-items: center; font-size: 15px; font-weight: 600; {"background: #E6DCC6; color: #1D2327" if i==2 else "border: 1px solid #55626B"}">{I_}</span>{t}</span>' for i,t in enumerate(SCHR) for I_ in [ic(I["ok"],16,"#A3C093",2.4) if i<2 else i+1])
mw=''.join(f'<button type="button" aria-pressed="{"true" if i==0 else "false"}" style="height: 52px; padding: 0 22px; border: 0; {"border-left: 1px solid #55626B;" if i else ""} font-family: inherit; font-size: 17px; {"background: #E6DCC6; color: #1D2327; font-weight: 600" if i==0 else "background: #2C343A; color: #F3F1EA; font-weight: 500"}">{t}</button>' for i,t in enumerate(('Man','Woman')))
h=open('project/Main.dc.html',encoding='utf8').read()
inhalt=f'''<div style="position: absolute; inset: 0; display: flex; flex-direction: column">
<header style="height: 96px; flex: none; box-sizing: border-box; padding: 0 56px; display: flex; align-items: center; gap: 44px; border-bottom: 1px solid #3A444B; background: rgba(18,22,25,0.45)"><h1 style="margin: 0; {BC}; font-size: 34px; font-weight: 700">New climber</h1><div style="margin-left: auto; display: flex; gap: 34px; font-size: 17px">{schritte}</div></header>
<main style="flex: 1; min-height: 0; padding: 32px 56px 34px; display: flex; gap: 56px">
<section aria-label="Your climber" style="width: 640px; flex: none; filter: drop-shadow(0 6px 12px rgba(0,0,0,0.45))"><div style="height: 100%; box-sizing: border-box; background: #E0D7C3 url(/_blob/{B['papier']}); padding: 22px; color: #23221E; display: flex; flex-direction: column"><img alt="Portrait as a woodcut" src="bild/neu_000.jpg" style="width: 596px; height: 596px; display: block"><div style="flex: 1; display: flex; align-items: center; justify-content: space-between"><span style="{BC}; font-size: 38px; font-weight: 700">Toni Berger</span><span style="font-size: 18px">20, from Munich</span></div></div></section>
<section aria-label="Choose how you look" style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 14px">
<div style="display: flex; gap: 12px"><div role="group" aria-label="Man or woman" style="display: flex; border: 1px solid #55626B; border-radius: 4px; overflow: hidden; flex: none">{mw}</div><input type="text" aria-label="First name" value="Toni" style="{feld}; flex: 1; min-width: 0"><input type="text" aria-label="Last name" value="Berger" style="{feld}; flex: 1.2; min-width: 0"><button type="button" aria-label="Random name" style="width: 52px; height: 52px; border-radius: 4px; border: 1px solid #7FA0B0; background: #2C343A; color: #F3F1EA; display: grid; place-items: center; padding: 0; flex: none">{ic(WU,26,"currentColor",1.8)}</button></div>
<div style="{KASTEN}; flex: 1; justify-content: space-between; gap: 8px; padding: 22px 24px">{"".join(zeile_(*z) for z in WAS)}</div>
<div style="display: flex; justify-content: space-between; align-items: center; gap: 12px">{gross("Random look",False,ic(WU,24,"currentColor",1.8))}<span style="display: flex; gap: 12px">{gross("Back")}{gross("Next",True)}</span></div>
</section></main></div>'''
i=h.index('</helmet>')+len('</helmet>');j=h.index('</x-dc>');rumpf=h[i:j];auf=re.match(r'\s*<div[^>]*>',rumpf).group(0)
h=h[:i]+auf+inhalt+'</div>'+h[j:]
h=re.sub(r'<title>.*?</title>','<title>New climber</title>',h)
open('project/New.dc.html','w',encoding='utf8').write(h);print(auf[:300])
