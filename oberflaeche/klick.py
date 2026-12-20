"""Baut die Vorschau zum Durchklicken: jedes Bild bekommt unsichtbare Knöpfe genau da, wo im Entwurf Knöpfe sind."""
import json,subprocess,sys
from playwright.sync_api import sync_playwright
S=dict(Main='1_Home.jpg',Question='10_Question.jpg',World='2_World.jpg',Mountain='3_Mountain.jpg',Draw='4_New_route.jpg',Climbers='5_Climbers_you.jpg',Climber='6_Climbers_Werner.jpg',Planning='7_Planning.jpg',Trip='8_Trip.jpg',Expedition='9_Expedition.jpg',Everyone='11_All_climbers.jpg',Matterhorn='12_Matterhorn.jpg',Yours='13_Your_history.jpg',Terral='14_Terral_history.jpg',Mumford='15_Mumford_history.jpg',MumfordP='16_Mumford_profile.jpg',Basecamp='17_Expedition_basecamp.jpg',Tomorrow='18_Tomorrow.jpg',Climb='19_On_the_mountain.jpg',Night='20_Emergency.jpg')
MENU=[('Expedition','Basecamp'),('The climb','Climb'),('Home','Main'),('World','World'),('Climbers','Climbers'),('Planning','Planning')]
Z={'Main':{'Answer':'Question','Plan a trip':'Planning','Ask for leave':'Trip'},
 'Question':{'“Hans':'Main','“A few':'Main','“I don':'Main'},
 'World':{'Open the Matterhorn':'Matterhorn','Everyone':'Everyone','Matterhorn':'Matterhorn','New route':'Draw','Werner':'Climber'},
 'Mountain':{'History':'Matterhorn','Yosemite Valley':'World','Draw a line':'Draw','Continue':'Draw','Plan the Nose':'Climb'},'Climb':{'Climb on':'Night','Change the route':'Draw'},'Night':{'Change the route':'Draw'},
 'Draw':{'El Capitan':'Mountain','World':'World','Yosemite Valley':'World'},
 'Climbers':{'Werner':'Climber','All climbers':'Everyone','History':'Yours'},'Climber':{'Toni Berger':'Climbers','All climbers':'Everyone'},'Everyone':{'Climbers':'Climbers','Toni Berger':'Climbers','Lucien Terral':'Terral'},'Yours':{'Profile':'Climbers','Werner':'Climber','All climbers':'Everyone'},'Terral':{'Toni Berger':'Climbers','Werner':'Climber','All climbers':'Everyone'},'Basecamp':{'Change':'Tomorrow'},'Tomorrow':{'OK':'Basecamp','Cancel':'Basecamp'},'MumfordP':{'History':'Mumford','Toni Berger':'Climbers','Werner':'Climber','All climbers':'Everyone'},'Mumford':{'Profile':'MumfordP','Toni Berger':'Climbers','Werner':'Climber','All climbers':'Everyone'},'Matterhorn':{'Albert Mumford':'MumfordP','Valais Alps':'World','On the mountain':'Mountain','Plan the':'Trip'},'Planning':{},'Trip':{'Planning':'Planning'},'Expedition':{'Planning':'Planning','Until something':'Basecamp'}}
aus={}
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome');s=b.new_page(viewport={'width':1600,'height':900})
    for n,d in S.items():
        subprocess.run([sys.executable,'foto_gross.py',n,'gross/'+d],check=True,stdout=subprocess.DEVNULL)
        s.goto('file:///home/claude/ui/neu/v.html');s.wait_for_timeout(700)
        r=s.evaluate("()=>[...document.querySelectorAll('button,a')].map(e=>{const r=e.getBoundingClientRect();return [e.innerText.replace(/\\s+/g,' ').trim(),Math.round(r.x),Math.round(r.y),Math.round(r.width),Math.round(r.height)]})")
        L=[];offen=0
        for t,x,y,w,h in r:
            if w<6 or h<6:continue
            if n=='Question' and not t.startswith('“'):continue
            if n=='Tomorrow' and not(310<x<1290 and 100<y<790):continue
            z=None
            if x<212:z=next((m for k,m in MENU if t.startswith(k)),None)
            else:
                z=next((m for k,m in Z[n].items() if t.startswith(k)),None)
                if n=='Basecamp' and y>680:z=None
                if n=='Planning' and t=='Open':z=['Trip','Expedition'][offen];offen+=1
            L.append([x,y,w,h,t,z])
        if n not in('Question','Tomorrow'):L.append([16,825,180,62,'Toni Berger','Climbers'])
        aus[n]=dict(bild=d,knoepfe=L);print(n,[(t[:24],z) for *_,t,z in L if z and _[0]>=212])
h=open('klick_vorlage.html',encoding='utf8').read().replace('/*SEITEN*/null',json.dumps(aus,ensure_ascii=False).replace('</','<\\/'))
open('gross/index.html','w',encoding='utf8').write(h)
