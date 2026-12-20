import asyncio,json,sys
from playwright.async_api import async_playwright
aus="document.querySelectorAll('.leiste,#karte,#liste,#summe,#quellen,#lade,#schild').forEach(e=>e.style.setProperty('display','none','important'));"
orte="()=>[...document.querySelectorAll('.ort')].filter(e=>e.style.display!=='none'&&e.offsetParent!==undefined).map(e=>[e.textContent,parseFloat(e.style.left),parseFloat(e.style.top),e.className])"
async def seite(b,w,h):
    pg=await b.new_page(viewport=dict(width=w,height=h));await pg.goto('http://127.0.0.1:8765/index.html?foto=1&massiv=9');await pg.wait_for_function('window.MM&&MM.S.bereit',timeout=180000);return pg
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        out={}
        pg=await seite(b,1760,1288);await pg.evaluate("MM.zustand(2);MM.route('The Nose');MM.blick(2560,2120,7350,3290,1835,5480);");await pg.evaluate('MM.bild()');out['nose']=await pg.evaluate(orte);await pg.evaluate(aus);await pg.screenshot(path='/tmp/fotos/nose.png')
        pg=await seite(b,1840,1400);await pg.evaluate("MM.zustand(1);MM.blick(2680,1900,6790,3190,1800,5530);");await pg.evaluate('MM.bild()')
        r=await pg.evaluate("""(Q)=>{const S=MM.S,ids=Q.map(q=>(MM.tippe(q[0],q[1])||{}).id);let P=[ids[0]];for(let k=1;k<ids.length;k++)P=P.concat(MM.weg(P[P.length-1],ids[k]).slice(1));const aus=[];for(const f of P){const j=aus.indexOf(f);if(j>=0)aus.length=j;aus.push(f)}MM.mal(aus);const pr=i=>{const F=S.F,k=MM.kam;k.updateMatrixWorld();const m=k.matrixWorldInverse.elements,q=k.projectionMatrix.elements,v=[F.x[i],F.z[i],F.y[i],1],u=[0,1,2,3].map(r=>m[r]*v[0]+m[r+4]*v[1]+m[r+8]*v[2]+m[r+12]),w=[0,1,2,3].map(r=>q[r]*u[0]+q[r+4]*u[1]+q[r+8]*u[2]+q[r+12]*u[3]);return [Math.round((w[0]/w[3]+1)/2*1840),Math.round((1-w[1]/w[3])/2*1400)]};const l=aus[aus.length-1],NB=[];for(let k=S.nb.start[l];k<S.nb.start[l+1];k++){const v=S.nb.ziel[k];if(aus.includes(v))continue;const c=pr(v),t=MM.tippe(c[0],c[1]);if(t&&t.id===v)NB.push(c)}const LI=aus.map(pr);const F=S.F,V=S.fj.verzeichnis,s=aus[aus.length-1];const t=document.getElementById('summe').innerText;
          return {NB,LI,ids,n:aus.length,felder:aus,werte:aus.map(i=>[F.art[i],F.fels[i],F.haken[i],F.gefahr_stein[i],F.lager[i],F.steil[i],Math.round(F.zmin[i])]),summe:t,letztes:{i:s,bau:V.baustein[F.baustein[s]],gest:V.gestein[F.gestein[s]],steil:F.steil[s],fels:F.fels[s],haken:F.haken[s],stein:F.gefahr_stein[s],lager:F.lager[s],z:[F.zmin[s],F.zmax[s]]}}}""",json.loads(sys.argv[1]));out['mal']=r
        await pg.evaluate("MM.setz('wissen',1)");await pg.evaluate('MM.bild()');out['orte']=await pg.evaluate(orte);await pg.evaluate(aus);await pg.screenshot(path='/tmp/fotos/mal.png')
        json.dump(out,open('/tmp/fotos/daten.json','w'));print(json.dumps(out,ensure_ascii=False)[:3800]);await b.close()
asyncio.run(main())
