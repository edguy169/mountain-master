from plan import *
import json,re,sys,time
def bild(k):
    w=k.auf();x=json.dumps(w,ensure_ascii=False);x=re.sub(r'"gesicht": \{[^}]*\}','',x);return x
for st in ['heim','leben_1985','leben_1973']:
    k=lade(st);tot=0;n=0;t=time.time()
    while n<120 and time.time()-t<150:
        if k.seite!='karriere_zuhause':
            k.send('seite',id='karriere_zuhause')
            if k.seite!='karriere_zuhause':break
        a=bild(k);k.send('weiter',seite='karriere_zuhause',tage=7);n+=1
        if k.seite=='karriere_frage':zu_fragen(k);continue
        if k.seite!='karriere_zuhause':continue
        if bild(k)==a:
            tot+=1
            if tot<4:print(st,'Druck',n,'ohne jede Änderung',re.findall(r'"(?:halte|leiste)": [^\]]{0,200}',a)[:2],flush=True)
    print(st,n,'Drücke,',tot,'ohne Änderung',flush=True);k.zu()
