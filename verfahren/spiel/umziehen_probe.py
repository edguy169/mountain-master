"""Probe: was ein Umzug 1963 kostet (P205). Fahrpreise nach P73."""
import json,pathlib
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/umziehen.json').read_text())
def umzug(wohnung,km,leben=1,see=False):
    w=D['wohnung'][wohnung]
    return w['hoechstens'] if see else min(w['hoechstens'],round((w['fest']+w['je_100_km']*km/100)*leben))
bahn=lambda km:8*km/100
flug=lambda km:100+15*min(km,6000)/100+9*max(0,km-6000)/100
if __name__=='__main__':
    for n,w,km,see,fahrt in [('Berlin nach München, allein','klein',655,False,bahn(655)),('München nach Innsbruck, zu viert','gross',130,False,4*bahn(130)),('München nach Chamonix, zu viert','haus',560,False,4*bahn(560)),('München nach Vancouver, allein','klein',0,True,flug(8250))]:
        u=umzug(w,km,see=see);print(n,'| Umzug',u,'| Fahrt',round(fahrt),'| zusammen',round(u+fahrt),'| Hilfsarbeiter spart',round((u+fahrt)/260,1),'Monate')
