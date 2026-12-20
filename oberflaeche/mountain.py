import json,re
from welt import *
D=json.load(open('elcap.json'));M=D['mal']
def schild(t,x,y,f='#F3F1EA',b='#5E6C75'):return f'<div style="position: absolute; left: {x:.0f}px; top: {y:.0f}px; transform: translate(-50%,-100%); padding: 1px 7px; border-radius: 3px; background: rgba(24,29,33,0.72); color: {f}; font-size: 14px; font-weight: 500; white-space: nowrap">{t}</div>'
def seite(t,an=False):return f'<button type="button" aria-pressed="{"true" if an else "false"}" style="height: 40px; padding: 0 14px; border-radius: 4px; font-family: inherit; font-size: 15px; font-weight: 500; {"background: #E6DCC6; border: 1px solid #E6DCC6; color: #1D2327" if an else "background: rgba(24,29,33,0.82); border: 1px solid #5E6C75; color: #F3F1EA"}">{t}</button>'
def route(n,j,m,an=False,f='#C3CBCF'):
    return f'<button type="button" aria-pressed="{"true" if an else "false"}" style="display: flex; align-items: center; gap: 12px; height: 48px; padding: 0 12px; border-radius: 4px; {"background: #35505F; border: 1px solid #7FA0B0" if an else "background: none; border: 1px solid transparent"}; font-family: inherit; font-size: 16px; color: #F3F1EA; text-align: left"><span style="flex: 1"><span style="font-weight: 500">{n}</span><span style="color: {"#C9D6DC" if an else "#A9B4BB"}; font-size: 15px"> · {j}</span></span><span style="font-size: 15px; color: {f}">{m}</span></button>'
TR2='<div style="height: 1px; background: #47535B"></div>'
bt=lambda t,h:f'<button type="button" style="height: 48px; flex: 1; padding: 0 12px; border-radius: 4px; font-family: inherit; font-size: 16px; font-weight: 600; {"background: #2C4756; border: 1px solid #2C4756; color: #F6F3EA" if h else "background: rgba(255,255,255,0.28); border: 1.5px solid #5A5547; color: #2B2A25"}">{t}</button>'

PAL=[(.6,.6,.6),(.25,.66,.3),(.5,.78,.3),(.78,.84,.25),(.96,.82,.2),(.97,.62,.16),(.93,.4,.14),(.83,.2,.14),(.58,.1,.16),(.2,.05,.12),(.06,.02,.05)]
def legende():
    k=''.join(f'<span style="width: 24px; height: 24px; display: grid; place-items: center; font-size: 14px; font-weight: 600; background: rgb({",".join(str(int(c*255)) for c in PAL[i])}); color: {"#1D2327" if i<7 else "#FFFFFF"}">{i}</span>' for i in range(1,11))
    pu='<svg aria-hidden="true" width="24" height="24" viewBox="0 0 24 24"><rect width="24" height="24" fill="#C9C2B4"/><g fill="#23221E"><circle cx="6" cy="6" r="1.7"/><circle cx="12" cy="12" r="1.7"/><circle cx="18" cy="6" r="1.7"/><circle cx="6" cy="18" r="1.7"/><circle cx="18" cy="18" r="1.7"/></g></svg>'
    st='<svg aria-hidden="true" width="24" height="24" viewBox="0 0 24 24"><rect width="24" height="24" fill="#C9C2B4"/><path d="M-2 10 10-2M2 22 22 2M14 26 26 14" stroke="#23221E" stroke-width="2"/></svg>'
    w=lambda x,t:f'<span style="display: inline-flex; align-items: center; gap: 7px">{x}{t}</span>'
    return f'<div style="display: flex; align-items: center; gap: 18px; font-size: 15px; color: #D5DBDE"><span style="display: flex; align-items: center; gap: 8px">Difficulty<span style="display: flex; border-radius: 3px; overflow: hidden">{k}</span></span>{w(pu,"Rockfall")}{w(st,"Avalanches")}</div>'
JACK=[('Thursday, 14 March 1963','Saturday, 11 May 1963'),('Munich, 6 °C, cloudy','Yosemite Valley, 19 °C, clear'),('1,240 M','310 M'),('Toni Berger','Jack Miller'),(B['ich'],B['werner'])]
def rahmen(main,titel):
    h=re.sub(r'<main .*?</main>',lambda m:main,w,flags=re.S).replace('<title>World</title>',f'<title>{titel}</title>')
    for a,c in JACK:
        assert a in h,a
        h=h.replace(a,c)
    return h
def oben(zurueck,t,u,r=''):return f'<div style="display: flex; align-items: center; gap: 18px; height: 46px; flex: none"><a href="World.dc.html" style="display: flex; align-items: center; gap: 7px; height: 44px; color: #B9CDD7; text-decoration: none; font-weight: 500">{ic('<path d="M19 12H7M11 7l-5 5 5 5"/>',18)}{zurueck}</a><h1 style="margin: 0; {BC}; font-size: 36px; font-weight: 700; line-height: 1">{t}</h1><span style="color: #C3CBCF">{u}</span><span style="margin-left: auto; display: inline-flex; gap: 6px; align-items: center; color: #E6DCC6">{r}</span></div>'
NUR={'Sickle Ledge','Dolt Tower','El Cap Tower','Camp IV','Camp VI','The Alcove'}
orte=''.join(schild(n,x/2+(72 if n not in('The Alcove',) else 0),y/2+10) for n,x,y,c in D['nose'] if n in NUR)
MA='<main style="flex: 1; min-height: 0; padding: 18px 28px 26px; display: flex; flex-direction: column; gap: 16px">'
berg=f'''{MA}
{oben('Yosemite Valley','El Capitan','2,307 m, California',ic(stern,17)+'Your dream')}
<div style="flex: 1; min-height: 0; display: flex; gap: 18px">
<section aria-label="The mountain in 3D" style="position: relative; width: 880px; flex: none; border-radius: 5px; overflow: hidden; background: #181D21">
<img alt="El Capitan from the south with the fields of the Nose" src="/_blob/BILDROUTE" style="position: absolute; left: 0; top: 0; width: 880px; height: 644px">{orte}
<div style="position: absolute; left: 16px; top: 16px; display: flex; gap: 8px">{seite('On the mountain',True)}{seite('Wall from the front')}{seite('History')}</div>
<div style="position: absolute; left: 0; right: 0; bottom: 0; height: 64px; box-sizing: border-box; padding: 0 16px; display: flex; align-items: center; background: #181D21; border-top: 1px solid #47535B">{legende()}<button type="button" style="margin-left: auto; height: 40px; padding: 0 14px; border-radius: 4px; background: #2C343A; border: 1px solid #7FA0B0; color: #F3F1EA; font-family: inherit; font-size: 16px; font-weight: 500">Get pictures</button></div></section>
<div style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 18px">
<section style="{KASTEN}; gap: 4px; padding: 16px">{kopf('Known routes','<span style="color: #A9B4BB; font-size: 15px">4 so far</span>')}
<div style="height: 4px"></div>{route('East Buttress','1953','you can do it',False,GR)}{route('The Nose','1958','hard for you',True,'#F0C27E')}{route('Salvard Wall','1961','hard for you',False,OC)}{route('Dihedral Wall','1962','too hard for now')}
<div style="display: flex; flex-direction: column; gap: 3px; margin-top: 8px; padding: 10px 12px 0; border-top: 1px solid #47535B">{zeile('First climbed','Warren Hardwick, 1958')}{zeile('Length','1,036 m')}{zeile('Hardest spot','8, with pitons 4')}{zeile('Nights in the wall','several')}</div>
<button type="button" style="{ZK}; height: 48px; margin-top: 10px; background: #35505F; border: 1px solid #7FA0B0; color: #F3F1EA; font-weight: 600">Plan the Nose</button></section>
<section aria-label="New route" style="position: relative; flex: 1; filter: drop-shadow(0 4px 7px rgba(0,0,0,0.4))"><div style="height: 100%; box-sizing: border-box; padding: 18px 22px; background: #E0D7C3 url(/_blob/{B['papier']}) right bottom; color: #23221E; display: flex; flex-direction: column; gap: 7px">
<h2 style="margin: 0; {BC}; font-size: 27px; line-height: 1.1; font-weight: 700">New route</h2>
<p style="margin: 0; line-height: 1.4; color: #45423A">Draw your own line field by field, or let Jack look for one. He only knows what you know.</p>
<div style="display: flex; gap: 10px; padding-top: 4px">{bt('Draw a line',True)}{bt('Let Jack suggest',False)}</div>
<div style="margin-top: auto; border-top: 1px solid #B9AE97; padding-top: 9px; display: flex; align-items: center; gap: 12px"><div style="flex: 1"><div style="font-family: 'Kalam', cursive; font-size: 19px; line-height: 1.25">Left of the Salvard Wall</div><div style="font-size: 15px; color: #45423A">Your line, half done.</div></div><button type="button" style="height: 44px; padding: 0 14px; border-radius: 4px; background: rgba(255,255,255,0.28); border: 1.5px solid #5A5547; color: #2B2A25; font-family: inherit; font-size: 16px; font-weight: 600">Continue</button></div></div></section>
</div></div></main>'''
def spanne(i,v):
    z=((i*2654435761)&0xffffffff)%100/100;lo=max(1,int(v-z+.5));return f'{lo} to {min(10,lo+1)}'
LI=[(x/2,y/2) for x,y in M['LI']];l=M['letztes'];pf='M'+' L'.join(f'{x:.0f} {y:.0f}' for x,y in LI)
strich=f'<path d="{pf}" fill="none" stroke="#1D2327" stroke-opacity="0.7" stroke-width="7" stroke-linejoin="round" stroke-linecap="round"/><path d="{pf}" fill="none" stroke="#FFFFFF" stroke-width="3.5" stroke-linejoin="round" stroke-linecap="round"/>'
punkte=''.join(f'<circle cx="{x/2:.0f}" cy="{y/2:.0f}" r="8" fill="#FFFFFF" fill-opacity="0.25" stroke="#FFFFFF" stroke-width="2.5"/>' for x,y in M['NB'])
ex,ey=LI[-1]
su=dict(z.split('\t') for z in M['summe'].split('\n') if '\t' in z);print(su,spanne(M['felder'][0],8),spanne(l['i'],l['fels']),l)
sg='font-family: inherit; height: 44px; border-radius: 4px; font-size: 16px; font-weight: 500'
kl=lambda t:f'<button type="button" style="{sg}; flex: 1; background: none; border: 1px solid #7FA0B0; color: #F3F1EA">{t}</button>'
malen=f'''{MA}
{oben('El Capitan','New route','Tap the next field. Only neighbours work.')}
<div style="flex: 1; min-height: 0; display: flex; gap: 18px">
<section aria-label="Draw a line" style="position: relative; width: 920px; flex: none; border-radius: 5px; overflow: hidden; background: #181D21">
<img alt="El Capitan covered in coloured fields with a half finished line" src="/_blob/BILDMALEN" style="position: absolute; left: 0; top: -20px; width: 920px; height: 700px"><svg aria-hidden="true" viewBox="0 0 920 700" width="920" height="700" style="position: absolute; left: 0; top: -20px">{strich}{punkte}<circle cx="{ex:.0f}" cy="{ey:.0f}" r="7" fill="#1D2327" stroke="#FFFFFF" stroke-width="3"/></svg>
<div style="position: absolute; left: 16px; top: 16px; display: flex; gap: 8px">{seite('On the mountain',True)}{seite('Wall from the front')}</div>
<div style="position: absolute; right: 16px; top: 16px; display: flex; gap: 8px">{seite('Difficulty',True)}{seite('Danger')}{seite('Places to sleep')}</div>
<div style="position: absolute; left: 0; right: 0; bottom: 0; height: 56px; box-sizing: border-box; padding: 0 16px; display: flex; align-items: center; background: #181D21; border-top: 1px solid #47535B">{legende()}<span style="margin-left: auto; font-size: 15px; color: #C3CBCF">Pale means not sure</span></div></section>
<div style="flex: 1; min-width: 0; display: flex; flex-direction: column; gap: 14px">
<section style="{KASTEN}; gap: 8px; padding: 13px 18px">{kopf('This field','<span style="color: #A9B4BB; font-size: 15px">seen with binoculars</span>')}<div style="display: flex; flex-direction: column; gap: 5px">{zeile('Terrain',f"corner in granite, {l['steil']}°")}{zeile('Free',spanne(l['i'],l['fels']))}{zeile('With pitons','4, good cracks')}{zeile('Rockfall','none seen')}{zeile('Place to sleep','only sitting')}</div></section>
<section style="{KASTEN}; gap: 8px; padding: 13px 18px">{kopf('Your line',f'<span style="color: #A9B4BB; font-size: 15px">{su["Felder"]} fields</span>')}<div style="display: flex; flex-direction: column; gap: 5px">{zeile('Height gained',su['Höhenmeter'])}{zeile('Hardest spot',spanne(M['felder'][0],8))}{zeile('Worst danger','some rockfall',OC)}{zeile('Places to sleep','none yet',OC)}</div><div style="display: flex; gap: 8px; padding-top: 4px">{kl('Undo')}{kl('Clear')}</div></section>
<section aria-label="Jack's opinion" style="flex: 1; filter: drop-shadow(0 4px 7px rgba(0,0,0,0.4))"><div style="height: 100%; box-sizing: border-box; padding: 13px 20px; background: #E0D7C3 url(/_blob/{B['papier']}) right bottom; color: #23221E; display: flex; flex-direction: column; gap: 6px"><div style="display: flex; gap: 12px"><img alt="" src="/_blob/{B['ich']}" style="width: 44px; height: 44px; border-radius: 50%; object-fit: cover; flex: none"><p style="margin: 0; font-family: 'Kalam', cursive; font-size: 18px; line-height: 1.35">The corner looks good. But where do we sleep?</p></div>
<div style="display: flex; flex-direction: column; gap: 7px; margin-top: auto"><div style="display: flex">{bt('Let Jack finish the line',True).replace('48px','44px')}</div><div style="display: flex">{bt('Save for later',False).replace('48px','44px')}</div><div style="display: flex; align-items: center; gap: 10px"><button type="button" disabled style="{sg}; flex: none; padding: 0 16px; background: #CFC7B5; border: 1.5px solid #A59C88; color: #655F52">Plan this route</button><span style="font-size: 15px; line-height: 1.3; color: #45423A">Not at the top yet.</span></div></div></div></section>
</div></div></main>'''
for datei,m,t in(('Mountain',berg,'Mountain'),('Draw',malen,'New route')):
    h=rahmen(m,t)
    for k,f in(('BILDROUTE','route_id.txt'),('BILDMALEN','malen_id.txt')):
        try:h=h.replace(k,open(f).read().strip())
        except FileNotFoundError:pass
    open(f'project/{datei}.dc.html','w',encoding='utf8').write(h)
