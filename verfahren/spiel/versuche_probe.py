"""Mehrere Versuche an einer Linie und wie lange man unten zuschaut (P225)."""
import json,os
H=os.path.dirname(os.path.abspath(__file__));V=json.load(open(os.path.join(H,'../../daten/versuche.json')));GR=json.load(open(os.path.join(H,'../../daten/wissen_und_wege.json')))['grau_hoechstens']
NERVEN=[(2,1.5),(4,1.2),(5,1.),(6,.84),(8,.52),(10,.2)]
def nerven(n):
    import numpy as np
    return float(np.interp(n,[a for a,_ in NERVEN],[b for _,b in NERVEN]))
def noch_ein_versuch(verfassung,energie_obergrenze,verletzt,zu_schwer,tage_uebrig,tage_versuch,tage_heim,ziel='gross',umweg_oder_haken=False):
    """Gibt (ja oder nein, Grund). Keine feste Zahl von Versuchen"""
    if tage_uebrig<V['ruhetage']+tage_versuch+tage_heim:return False,'keine Zeit mehr'
    if verfassung<V['verfassung_ab'].get(ziel,V['verfassung_ab']['sonst']):return False,'will nicht mehr'
    if energie_obergrenze<V['energie_obergrenze_ab'] or verletzt>V['verletzt_hoechstens']:return False,'Körper macht nicht mehr mit'
    if zu_schwer>=V['zu_schwer_ab'] and not umweg_oder_haken:return False,'zu schwer, erst besser werden'
    return True,'noch ein Versuch'
def rueckschlag(ziel,charakter=(),n=5):
    """Verlust an Verfassung, wenn ein Versuch nicht geklappt hat (P54)"""
    m=1+.75*('ehrgeizig' in charakter)+.75*('leicht entmutigt' in charakter)-1*('ohne ehrgeiz' in charakter)-.5*('widerstandsfähig' in charakter)
    return V['rueckschlag'][ziel]*min(2,max(0,m))*nerven(n)
def unten_bleiben(grau_bis_naechstes_lager,gefahr_passt,tage_zugeschaut,charakter='normal'):
    """Nur die Strecke bis zum nächsten Lagerplatz zählt. gefahr_passt: unter seiner Grenze aus P170"""
    if grau_bis_naechstes_lager<=GR[charakter] and gefahr_passt:return 'hochgehen und Lager bauen'
    if tage_zugeschaut>=V['zuschauen_hoechstens_tage']:return 'andere Linie oder kleineres Ziel'
    return 'zuschauen' if grau_bis_naechstes_lager<=GR[charakter] else 'ans Fernglas oder zum Aussichtsplatz'
def faehrt_hin(kosten,erspartes,ziel,charakter=(),plan_b=False,in_der_gegend=False):
    """Wunschlinie, an der noch zu viel unbekannt ist. kosten: nur, was es zusätzlich kostet"""
    if plan_b:return True                             # dann gelten die normalen Regeln fürs Geld
    A=V['ohne_plan_b']['anteil_erspartes'];S=['normal','gross','traum'];i=S.index(ziel)
    if 'vorsichtig' in charakter and not in_der_gegend:return False
    if 'abenteuerlustig' not in charakter:i-=1
    return kosten<=A[S[max(0,i)]]*erspartes
def budget(expedition,erkundung,genug_gewusst):
    """P231: Gibt (Budget für das ganze Ziel, extra erkunden ja oder nein)"""
    if genug_gewusst or erkundung>V['erkunden']['hoechstens_anteil_expedition']*expedition:return expedition,False
    return expedition+erkundung,True
if __name__=='__main__':
    for wer,exp,erk,jahr in(('Institut, große Expedition',127000,10000,60000),('Staat, große Expedition',127000,10000,150000),('Vier Freunde, kleine Expedition',14000,10000,None)):
        b,e=budget(exp,erk,False);print('%-32s Budget %d, %s'%(wer,b,'erst erkunden' if e else 'gleich hin')+('' if not jahr or not e else ', spart %.1f Monate länger'%(12*erk/jahr)))
    assert budget(127000,10000,True)==(127000,False) and budget(14000,10000,False)==(14000,False)
    assert faehrt_hin(20000,50000,'gross',('abenteuerlustig',)) and not faehrt_hin(20000,50000,'gross') and not faehrt_hin(20000,5000,'traum',('abenteuerlustig',))
    assert faehrt_hin(300,5000,'gross',in_der_gegend=True) and not faehrt_hin(300,5000,'gross',('vorsichtig',)) and faehrt_hin(300,5000,'gross',('vorsichtig',),in_der_gegend=True)
    for z in('gross','traum'):print('20.000 M ohne Plan B,',z,'nötiges Erspartes: abenteuerlustig',round(20000/V['ohne_plan_b']['anteil_erspartes'][z]),'sonst',round(20000/V['ohne_plan_b']['anteil_erspartes'][{'gross':'normal','traum':'gross'}[z]]))
    # Ein Versuch an einer schweren Wand: 8 gefährliche Stellen je 1, jedes zweite Mal beinahe abgestürzt (8), danach 4 Ruhetage
    for tage,nm in((21,'3 Wochen Urlaub'),(60,'60 Tage Expedition')):
        for c in((),('leicht entmutigt',),('widerstandsfähig',)):
            for start in(95,65):
                v=start;d=tage;n=0
                while True:
                    n+=1;d-=4;v-=rueckschlag('gross',c)+(8+4)*nerven(5)
                    ok,grund=noch_ein_versuch(v+4*V['ruhetag_plus'],85,0,1,d,4,2)
                    if not ok:break
                    v+=4*V['ruhetag_plus'];d-=4
                print('%-20s %-20s Verfassung am Anfang %d: %d Versuche, dann: %s'%(nm,c[0] if c else 'normal',start,n,grund))
    assert not noch_ein_versuch(80,90,0,3,50,4,2)[0] and noch_ein_versuch(80,90,0,3,50,4,2,umweg_oder_haken=True)[0] and not noch_ein_versuch(50,90,0,1,50,4,2,'training')[0]
    for x in((.1,True,1),(.4,True,1),(.1,False,3),(.1,False,14)):print(x,unten_bleiben(*x))
