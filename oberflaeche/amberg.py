"""Am Berg (P303): links der Berg in 3D, rechts die Szene mit der Auswahl, darunter die Gruppe und der Tag."""
import json,re
from expedition import *
T_=json.load(open('amberg.json'))['b'];BR=833;HO=816
LN=[(x/2,y/2,z) for (x,y),(_,_,z) in zip(T_['linie'],[r for r in json.load(open('/home/claude/mountain-master/massive/massiv_09_yosemite/routen.json')) if r['name']=='The Nose'][0]['linie'])]
ORT={n:(x/2,y/2) for n,z,x,y in T_['orte']}
I['tour']='<path d="M4 20 10 8l4 5 2.5-4L21 20"/><circle cx="12" cy="4" r="1.6"/>'
ROT='#E58B78'
pfad=lambda L:'M'+' L'.join(f'{x:.1f} {y:.1f}' for x,y,*_ in L)
def berg3d(bis,namen,nacht=False):
    """bis: so weit ist man, als Nummer auf der Linie"""
    x,y,_=LN[bis];da,vor=pfad(LN[:bis+1]),pfad(LN[bis:])
    dunkel=f'<div style="position: absolute; inset: 0; background: radial-gradient(circle at {x:.0f}px {y:.0f}px, rgba(255,214,140,0.10) 0, rgba(12,16,28,0.30) 48px, rgba(9,12,22,0.86) 84px, rgba(9,12,22,0.90) 100%)"></div>' if nacht else ''
    orte=''.join(f'<div style="position: absolute; left: {ORT[k][0]+dx:.0f}px; top: {ORT[k][1]+dy:.0f}px; padding: 2px 9px; border-radius: 3px; background: rgba(24,29,33,0.80); color: #F3F1EA; font-size: 15px; font-weight: 500; white-space: nowrap">{n}</div>' for k,n,dx,dy in namen)
    return f'''<section aria-label="The mountain in 3D" style="position: relative; width: {BR}px; flex: none; overflow: hidden; background: #181D21; border-right: 1px solid #3A444B"><img alt="El Capitan from the front with the fields of the Nose" src="/_blob/BILDTOUR" style="position: absolute; left: 0; top: 0; width: {BR}px; height: {HO}px">{dunkel}
<svg aria-hidden="true" viewBox="0 0 {BR} {HO}" width="{BR}" height="{HO}" style="position: absolute; inset: 0"><g fill="none" stroke-linejoin="round" stroke-linecap="round"><path d="{da}" stroke="#14181B" stroke-opacity="0.75" stroke-width="8"/><path d="{da}" stroke="#FFFFFF" stroke-width="4.5"/><path d="{vor}" stroke="#14181B" stroke-opacity="0.6" stroke-width="6" stroke-dasharray="9 9"/><path d="{vor}" stroke="#FFFFFF" stroke-width="3" stroke-dasharray="9 9"/></g><circle cx="{x:.0f}" cy="{y:.0f}" r="17" fill="#E8AE5C" fill-opacity="0.35"/><circle cx="{x:.0f}" cy="{y:.0f}" r="9" fill="#E8AE5C" stroke="#14181B" stroke-width="2.5"/></svg>{orte}
<div style="position: absolute; left: 0; right: 0; bottom: 0; height: 60px; box-sizing: border-box; padding: 0 20px; display: flex; align-items: center; background: #181D21; border-top: 1px solid #47535B">{re.sub(r'<span style="display: inline-flex; align-items: center; gap: 7px"><svg(?:(?!</svg>).)*</svg>Avalanches</span>','',legende(),flags=re.S)}<span style="margin-left: auto">{kl_("Change the route",h=40)}</span></div></section>'''
def moegl(t,zeit,warn='',aus=False):
    r=f'<span style="display: inline-flex; align-items: center; gap: 7px; color: #8A4B12; font-weight: 600">{ic(I["warn"],16,"#8A4B12",2)}{warn}</span>' if warn else ''
    st='background: #CFC7B5; border: 1.5px solid #A59C88; color: #5C574B' if aus else 'background: rgba(255,255,255,0.32); border: 1.5px solid #5A5547; color: #23221E'
    return f'<button type="button" {"disabled" if aus else ""} style="display: flex; align-items: center; gap: 16px; min-height: 52px; padding: 6px 18px; border-radius: 4px; font-family: inherit; text-align: left; {st}"><span style="flex: 1; font-size: 17px; font-weight: 600">{t}</span>{r}<span style="font-size: 16px">{zeit}</span></button>'
def szene(titel,text,wahl,zitat='',not_=False):
    band=f'<div style="display: flex; align-items: center; gap: 9px; background: #8E2F24; color: #FBF3EA; padding: 9px 28px; {BC}; font-size: 19px; font-weight: 600; letter-spacing: 0.06em">{ic(I["warn"],19,"#FBF3EA",2)}Emergency</div>' if not_ else ''
    z=f'<div style="display: flex; align-items: center; gap: 13px">{tint(kreisbild(None,"Ray",42))}<p style="margin: 0; font-family: \'Kalam\', cursive; font-size: 20px; line-height: 1.35">{zitat}</p></div>' if zitat else ''
    return f'''<section aria-label="What happens" style="flex: none; filter: drop-shadow(0 4px 7px rgba(0,0,0,0.4))"><div style="background: #E0D7C3 url(/_blob/{B['papier']}); color: #23221E">{band}<div style="padding: 24px 28px 28px; display: flex; flex-direction: column; gap: 16px"><h1 style="margin: 0; {BC}; font-size: 34px; line-height: 1.05; font-weight: 700">{titel}</h1><p style="margin: 0; font-size: 18px; line-height: 1.5">{text}</p>{z}<div style="display: flex; flex-direction: column; gap: 10px; padding-top: 4px">{"".join(moegl(*w_) for w_ in wahl)}</div></div></div></section>'''
tint=lambda h:h.replace('#D9DEE0','#23221E').replace('1px solid #5E6C75','1.5px solid #5B564A')
def leute(L,vorrat_):return f'<section style="{KASTEN}; flex: none; gap: 8px">{kopf("Rope team",weiter("Backpacks"))}<div style="display: grid; grid-template-columns: 1fr 1fr; column-gap: 34px">{"".join(mensch_(*m) for m in L)}</div>{zeile("Food",vorrat_)}</section>'
def mensch_(b,n,zu,art):return f'<div style="display: flex; align-items: center; gap: 12px; min-height: 42px">{kreisbild(b,n,36)}<span style="flex: 1; font-weight: 600">{n}</span>{f"""<span style="display: inline-flex; align-items: center; gap: 7px; color: {ROT}; font-weight: 600">{ic(I["warn"],16,ROT,2)}{zu}</span>""" if art=="rot" else stand(zu,art)}</div>'
def tag_(L):return f'<section style="{KASTEN}; flex: 1; min-height: 0; gap: 10px">{kopf("Today",weiter("Whole trip"))}<div style="display: flex; flex-direction: column; gap: 7px">{"".join(f"""<div style="display: flex; gap: 16px"><span style="width: 52px; flex: none; color: #A9B4BB">{a}</span><span>{b}</span></div>""" for a,b in L)}</div></section>'
def spiel(an):return '<div role="group" aria-label="How to play this trip" style="display: flex; border: 1px solid #55626B; border-radius: 4px; overflow: hidden">'+''.join(f'<button type="button" aria-pressed="{"true" if i==an else "false"}" style="height: 42px; padding: 0 15px; border: 0; {"border-left: 1px solid #55626B;" if i else ""} font-family: inherit; font-size: 16px; white-space: nowrap; {"background: #E6DCC6; color: #1D2327; font-weight: 600" if i==an else "background: #2C343A; color: #F3F1EA; font-weight: 500"}">{t}</button>' for i,t in enumerate(("Play it all","Only danger","Skip to the end")))+'</div>'
def bau_(datei,titel,uhr,wo,wetter_,wi,links,rechts):
    h=open('project/Mountain.dc.html',encoding='utf8').read()
    h=re.sub(r'<main .*?</main>',lambda _:f'<main style="flex: 1; min-height: 0; display: flex">{links}<div style="flex: 1; min-width: 0; box-sizing: border-box; padding: 20px 26px 22px; display: flex; flex-direction: column; gap: 16px">{rechts}</div></main>',h,flags=re.S).replace('<title>Mountain</title>',f'<title>{titel}</title>')
    zahnrad=re.search(r'<button type="button" aria-label="Settings".*?</button>',h,re.S).group(0);k=re.search(r'<header[^>]*>',h).group(0)
    f=lambda x:f'<div style="white-space: nowrap; color: #D5DBDE">{x}</div>'
    h=re.sub(r'<header.*?</header>',lambda _:f'''{k}<div style="{BC}; font-size: 28px; font-weight: 600; white-space: nowrap">Wednesday, 15 May 1963<span style="color: #E6DCC6">&ensp;{uhr}</span></div>{f(wo)}<div style="display: flex; align-items: center; gap: 9px; color: #D5DBDE; white-space: nowrap">{ic(WI[wi],19)}{wetter_}</div><div style="margin-left: auto; display: flex; gap: 8px">{spiel(0)}{zahnrad}</div></header>''',h,flags=re.S)
    for a,c in((nav('World','welt',True),nav('World','welt')),(nav('Home','home'),nav('The climb','tour',True))):
        assert a in h,a[:50];h=h.replace(a,c)
    open(f'project/{datei}.dc.html','w',encoding='utf8').write(h)
i1=next(i for i,p in enumerate(LN) if p[2]>=1744);i2=next(i for i,p in enumerate(LN) if p[2]>=1852)
N1=[('El Cap Tower','El Cap Tower',26,-13),('Camp IV','Camp IV',24,-30),('Dolt Tower','Dolt Tower',24,-12)]
bau_('Climb','On the mountain','about 4 pm','El Cap Tower, 1,750 m','18 °C, clouds coming in','wolken',berg3d(i1,N1),
 szene('El Cap Tower','You pull yourselves onto the ledge. It is flat and wide enough to lie down. High clouds are coming in from the west.',[('Climb on to Camp IV','about 5 hours','dark at 7'),('Sleep here','until morning'),('Go down','about 4 hours')],'“If we go on now, we save half a day.”')
 +leute([('werner','Jack','fine','ok'),(None,'Ray','tired','w')],'4 days')+tag_([('6 am','Left Dolt Tower'),('11 am','Two pitons would not come out again'),('3 pm','Ray led the last chimney')]))
bau_('Night','Emergency','about 8 pm','Below Camp IV, 1,850 m','6 °C, windy, dark','wolken',berg3d(i2,[('El Cap Tower','El Cap Tower',26,-13),('Camp IV','Camp IV',24,-30)],True),
 szene('Ray has fallen','A piton came out and he dropped ten metres onto a ledge. His leg is broken, but he is awake. You shout down into the valley and nobody answers.',[('Splint his leg and stay with him','until daylight'),('Go and get help','about 5 hours','alone, dark'),('Lower him down','takes three people','',True)],'',True)
 +leute([('werner','Jack','tired','w'),(None,'Ray','broken leg','rot')],'4 days')+tag_([('3 pm','Ray led the last chimney'),('4 pm','Climbed on from El Cap Tower'),('7 pm','Darkness, the first lamp')]))
