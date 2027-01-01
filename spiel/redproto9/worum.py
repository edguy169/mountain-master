"""Prüfer 9: Bild zum Pfeil nach links bei „What matters to you“."""
import sys,os,asyncio,subprocess
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
from PIL import Image,ImageDraw
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr);await K.herstellen(fe,'ziel',None,'1');teile=[]
        for i,(wie,m) in enumerate([('vorher',None),('nach Pfeil rechts','worum1'),('dann Pfeil links','worum-1')]):
            if m:await fe.g.locator(f'[data-merk="{m}"]').first.click();await fe.ruhe();await fe.g.wait_for_timeout(200)
            z=fe.g.locator('[data-merk="worum1"]').first;await z.scroll_into_view_if_needed();r=await z.evaluate('e=>{const r=e.closest(".zeile").getBoundingClientRect();return [r.left,r.top,r.width,r.height]}')
            f=f'/tmp/r9/worum{i}.png';await fe.g.screenshot(path=f,clip=dict(x=r[0],y=r[1]-4,width=r[2],height=r[3]+8));teile.append((wie,Image.open(f)))
        w=max(t.width for _,t in teile);bild=Image.new('RGB',(w,sum(t.height+22 for _,t in teile)),'white');d=ImageDraw.Draw(bild);y=0
        for wie,t in teile:d.text((6,y+5),wie,fill='black');bild.paste(t,(0,y+20));y+=t.height+22
        bild.save(HIER+'/bilder/F52_pfeil_links.jpg',quality=90);await fe.zu();await b.close()
asyncio.run(main())
