import re,sys
from playwright.sync_api import sync_playwright
from bau import B
import os
N={'logo':'logo.png','berg':'matterhorn.png','papier':'papier.jpg','schiefer':'schiefer.jpg','ich':'eu_01.webp','hans':'eu_02.webp','werner':'eu_03.webp'}
h=open(f'project/{sys.argv[1]}.dc.html',encoding='utf8').read()
h=h.replace('/_blob/WELTBILD','bild/welt.png')
if os.path.exists('weltbild.txt'):h=h.replace(open('weltbild.txt').read().strip(),'x').replace('/_blob/x','bild/welt.png')
h=h.replace('/_blob/EIGERBILD','bild/eiger.png')
h=h.replace('/_blob/BILDROUTE','bild/elcap_route.jpg').replace('/_blob/BILDMALEN','bild/elcap_malen.jpg')
h=h.replace('/_blob/BILDTOUR','bild/nose_tour.jpg');h=h.replace('/_blob/BERGBILD','bild/berg3d.jpg')
if os.path.exists('bergbild.txt'):h=h.replace('/_blob/'+open('bergbild.txt').read().strip(),'bild/berg3d.jpg')
for k,v in B.items():h=h.replace('/_blob/'+v,'bild/'+N[k])
st=re.search(r'<style>.*?</style>',h,re.S).group(0);k=re.search(r'</helmet>(.*)</x-dc>',h,re.S).group(1)
g='/usr/share/fonts/truetype/google-fonts'
open('v.html','w',encoding='utf8').write('<!doctype html><meta charset=utf8><link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Barlow:wght@400;500;600&family=Barlow+Condensed:wght@500;600;700&family=Kalam&family=Old+Standard+TT:wght@400;700&display=swap">'+st+k)
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome');s=b.new_page(viewport={'width':1600,'height':900},device_scale_factor=2);s.goto('file:///home/claude/ui/neu/v.html');s.wait_for_timeout(1200);s.wait_for_function('[...document.images].every(img=>img.complete&&img.naturalWidth)');s.screenshot(path=sys.argv[2],type='jpeg',quality=88)
    print(s.evaluate("""()=>[...document.querySelectorAll('section,section div,header,header div,main,nav')].filter(e=>e.scrollWidth>e.clientWidth+1||e.scrollHeight>e.clientHeight+1).map(e=>[e.tagName,e.scrollWidth-e.clientWidth,e.scrollHeight-e.clientHeight,e.innerText.slice(0,40)])"""));print(s.evaluate("document.fonts.check('16px Barlow')+' '+[...document.fonts].filter(f=>f.status=='loaded').length"))
