import json,re
from welt import *
L=json.load(open('linien.json'))
def pfad(n,nur=True,bis=99):
    T=[];cur=[]
    for x,y,s in L[n][:bis]:
        if s:cur.append(f'{x:.0f} {y:.0f}')
        elif len(cur)>1:T.append(cur);cur=[]
        else:cur=[]
    if len(cur)>1:T.append(cur)
    return ' '.join('M'+' L'.join(t) for t in T)
def linie(d,f,w,dash='',rand='#1D2327'):
    x=f' stroke-dasharray="{dash}"' if dash else ''
    return f'<path d="{d}" fill="none" stroke="{rand}" stroke-opacity="0.75" stroke-width="{w+3}" stroke-linecap="round" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="{f}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"{x}/>'
svg=f'<svg role="img" aria-label="Routes on the north and east side" viewBox="0 0 880 640" width="880" height="640" style="position: absolute; left: 0; top: 0">{linie(pfad("schmid"),"#DDE3E6",2.5)}{linie(pfad("idee"),"#E8AE5C",3,"9 8")}{linie(pfad("hoernli"),"#8FD0E8",4.5)}</svg>'
def schild(t,x,y,f='#F3F1EA',b='#5E6C75'):return f'<div style="position: absolute; left: {x}px; top: {y}px; padding: 4px 10px; border-radius: 3px; background: rgba(24,29,33,0.86); border: 1px solid {b}; color: {f}; font-size: 15px; font-weight: 500; white-space: nowrap">{t}</div>'
def seite(t,an=False):return f'<button type="button" aria-pressed="{"true" if an else "false"}" style="height: 40px; padding: 0 14px; border-radius: 4px; font-family: inherit; font-size: 15px; font-weight: 500; {"background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327" if an else "background: rgba(24,29,33,0.82); border: 1px solid #5E6C75; color: #F3F1EA"}">{t}</button>'
def route(n,j,m,an=False,f='#C3CBCF'):
    return f'<button type="button" aria-pressed="{"true" if an else "false"}" style="display: flex; align-items: center; gap: 12px; height: 48px; padding: 0 12px; border-radius: 4px; {"background: #35505F; border: 1px solid #7FA0B0" if an else "background: none; border: 1px solid transparent"}; font-family: inherit; font-size: 16px; color: #F3F1EA; text-align: left"><span style="flex: 1"><span style="font-weight: 500">{n}</span><span style="color: {"#C9D6DC" if an else "#A9B4BB"}; font-size: 15px"> · {j}</span></span><span style="font-size: 15px; color: {f}">{m}</span></button>'
TR2='<div style="height: 1px; background: #47535B"></div>'
bt=lambda t,h:f'<button type="button" style="height: 48px; flex: 1; padding: 0 12px; border-radius: 4px; font-family: inherit; font-size: 16px; font-weight: 600; {"background: #2C4756; border: 1px solid #2C4756; color: #F6F3EA" if h else "background: rgba(255,255,255,0.28); border: 1.5px solid #5A5547; color: #2B2A25"}">{t}</button>'
main2=f'''<main style="flex: 1; min-height: 0; padding: 18px 28px 26px; display: flex; flex-direction: column; gap: 16px">
<div style="display: flex; align-items: center; gap: 18px; height: 46px; flex: none"><a href="World.dc.html" style="display: flex; align-items: center; gap: 7px; height: 44px; color: #B9CDD7; text-decoration: none; font-weight: 500">{ic('<path d="M19 12H7M11 7l-5 5 5 5"/>',18)}Valais Alps</a><h1 style="margin: 0; {BC}; font-size: 36px; font-weight: 700; line-height: 1">Matterhorn</h1><span style="color: #C3CBCF">4,478 m, Switzerland and Italy</span><span style="margin-left: auto; display: inline-flex; gap: 6px; align-items: center; color: #E6DCC6">{ic(stern,17)}Your goal for August</span></div>
<div style="flex: 1; min-height: 0; display: flex; gap: 18px">
<section aria-label="The mountain in 3D" style="position: relative; width: 880px; flex: none; border-radius: 5px; overflow: hidden; border: 1px solid #47535B; box-sizing: border-box; background: #181D21">
<img alt="The Matterhorn from the north-east" src="/_blob/BERGBILD" style="position: absolute; left: 0; top: 0; width: 880px; height: 644px">{svg}
{schild('Hörnli Ridge',150,330,'#BFE6F4','#8FD0E8')}{schild('Schmidinger Route',602,396)}{schild('Your idea',384,424,'#F0C27E','#E8AE5C')}
<div style="position: absolute; left: 16px; top: 16px; display: flex; gap: 8px">{seite('North and east',True)}{seite('South')}{seite('West')}</div>
<div style="position: absolute; left: 0; right: 0; bottom: 0; padding: 12px 16px; display: flex; align-items: center; gap: 14px; background: rgba(24,29,33,0.86); border-top: 1px solid #47535B"><span style="color: #D5DBDE">You know this side from photos and one climb nearby.</span><button type="button" style="margin-left: auto; height: 40px; padding: 0 16px; border-radius: 4px; background: #2C343A; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 16px; font-weight: 500">Get better pictures</button></div></section>
<div style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 18px">
<section style="{KASTEN}; gap: 4px; padding: 16px 16px 16px">{kopf('Known routes','<span style="color: #A9B4BB; font-size: 15px">5 so far</span>')}
<div style="height: 4px"></div>{route('Hörnli Ridge','1865','you can do it',True,GR)}{route('Lion Ridge','1865','you can do it',False,GR)}{route('Zmutt Ridge','1879','hard for you',False,OC)}{route('Schmidinger Route','1931','too hard for now')}{route('Furggen Ridge','1941','too hard for now')}
<button type="button" style="{ZK}; height: 48px; margin-top: 8px; background: #35505F; border: 1px solid #7FA0B0; color: #F3F1EA; font-weight: 600">Plan the Hörnli Ridge</button></section>
<section aria-label="New route" style="position: relative; flex: 1; filter: drop-shadow(0 4px 7px rgba(0,0,0,0.4))"><div style="height: 100%; box-sizing: border-box; padding: 20px 22px; background: #E0D7C3 url(/_blob/{B['papier']}) right bottom; color: #23221E; display: flex; flex-direction: column; gap: 8px">
<h2 style="margin: 0; {BC}; font-size: 27px; line-height: 1.1; font-weight: 700">New route</h2>
<p style="margin: 0; line-height: 1.4; color: #45423A">Draw your own line field by field, or let Toni look for one. He only knows what you know.</p>
<div style="display: flex; gap: 10px; padding-top: 4px">{bt('Draw a line',True)}{bt('Let Toni suggest',False)}</div>
<div style="margin-top: auto; border-top: 1px solid #B9AE97; padding-top: 10px; display: flex; align-items: center; gap: 12px"><div style="flex: 1"><div style="font-family: 'Kalam', cursive; font-size: 20px; line-height: 1.2">North Face, left line</div><div style="font-size: 15px; color: #45423A">Your idea. Much of it is still unknown.</div></div><button type="button" style="height: 44px; padding: 0 14px; border-radius: 4px; background: rgba(255,255,255,0.28); border: 1.5px solid #5A5547; color: #2B2A25; font-family: inherit; font-size: 16px; font-weight: 600">Continue</button></div></div></section>
</div></div></main>'''
h=re.sub(r'<main .*?</main>',lambda m:main2,w,flags=re.S).replace('<title>World</title>','<title>Mountain</title>')
try:h=h.replace('BERGBILD',open('bergbild.txt').read().strip())
except FileNotFoundError:pass
open('project/Mountain.dc.html','w',encoding='utf8').write(h);print(len(h))
def verbinde(h):
    for t,i,z in(('Home','home','Main'),('World','welt','World')):
        for an in(True,False):
            n=nav(t,i,an);h=h.replace(n,n.replace('<button type="button"',f'<a href="{z}.dc.html"').replace('</button>','</a>').replace('style="','style="text-decoration: none; '))
    a='<button type="button" style="{}; flex: 1.5; background'.format(ZK);i=h.find(a)
    if i>0:
        e=h.index('</button>',i);b=h[i:e].replace('<button type="button" style="','<a href="Mountain.dc.html" style="display: grid; place-items: center; box-sizing: border-box; text-decoration: none; ');h=h[:i]+b+'</a>'+h[e+9:]
    return h
for s in('Main','World','Mountain'):
    p=f'project/{s}.dc.html';x=open(p,encoding='utf8').read();open(p,'w',encoding='utf8').write(verbinde(x))
c={"v":3,"attachments":{},"boards":{n+".dc.html":{"x":1680*i,"y":0,"w":1600,"h":900,"title":t,"is_interactive":True} for i,(n,t) in enumerate((('Main','Home'),('World','World'),('Mountain','Mountain')))},"createdOnFiles":{"at":"2026-12-20T09:40:00Z","v":1},"designSystems":[],"launch":{"view":"canvas"},"notes":{},"order":["Main.dc.html","World.dc.html","Mountain.dc.html"],"pages":[{"id":"page-1","name":"Page 1"},{"id":"page-fbms2q","name":"Page 2"}],"title":"Mountain Master Oberfläche"}
json.dump(c,open('project/canvas.json','w',encoding='utf8'),ensure_ascii=False)
