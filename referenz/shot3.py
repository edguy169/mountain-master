from playwright.sync_api import sync_playwright as P
with P() as p:
    b=p.chromium.launch(args=['--use-gl=swiftshader','--enable-webgl','--ignore-gpu-blocklist','--enable-unsafe-swiftshader','--allow-file-access-from-files']); g=b.new_page(viewport=dict(width=900,height=1150)); er=[]; g.on('pageerror',lambda e:er.append(str(e)+str(e.stack)[:300])); g.on('console',lambda c:er.append(c.text[:200]) if c.type=='error' else 0)
    g.route('**/three.min.js',lambda r:r.fulfill(path='/tmp/three.min.js',content_type='text/javascript'))
    g.goto('file:///home/claude/seite3/index.html'); g.wait_for_timeout(5000); t=lambda:g.inner_text('.out').replace('\n',' | '); w=g.wait_for_timeout; sh=lambda n:g.screenshot(path=f'/tmp/v{n}.png',timeout=120000)
    print(t())
    for z in('0','1','2'): g.select_option('#ziel',z); print(t())
    g.select_option('#ziel','0'); g.click('#schnee'); print('SCHNEE',t()); g.click('[data-w="1"]'); print('sicher',t()); w(3000); sh(1); g.click('#schnee'); print('ohne',t())
    g.click('[data-w="3"]'); print(t()); g.mouse.click(700,420); w(1500); print('punkt',t()); g.mouse.click(560,480); w(2500); print('punkt',t()); sh(2); g.click('#zurueck'); print('weg',t()); g.click('[data-w="0"]')
    g.click('#ziele button:nth-child(2)'); w(9000); print('EVEREST',t()); sh(3)
    for i in range(12): g.select_option('#ziel',str(i)); print(i,t())
    g.select_option('#ziel','0'); n=0
    while n<60:
        g.click('#los'); n+=1; x=t(); print(n,x[:170])
        if 'Gipfel,' in x: break
        if n==8: w(6000); sh(4)
    g.select_option('#ziel','4'); g.click('#schnee'); w(6000); print(t()); sh(5); g.click('#ziele button:nth-child(3)'); w(3000); sh(6); g.set_viewport_size(dict(width=390,height=800)); g.click('#ziele button:nth-child(2)'); w(5000); sh(7); print(g.evaluate('document.documentElement.scrollWidth'),er[:5])
