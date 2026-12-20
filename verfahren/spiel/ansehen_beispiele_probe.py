"""Beispiele zu 'Ab wann Fremde zuhören' (P84, P86, P317). Wert einer Tour = Ansehen des Bergs in der Szene mal Stufe mal Rekord.
Bekannter Berg 40, große Nordwand (Eiger, Matterhorn, Grandes Jorasses) 70 auf Stufe 8, neue Route dort mal 3 (wie in der News-Probe)."""
MAL={5:.5,6:1,7:2,8:3,9:5,10:7}
def summe(l):return sum(x*.95**i for i,x in enumerate(sorted(l,reverse=True)))
def lauf(jahre):
    alle=[];a=0
    for j,touren in enumerate(jahre):
        if j:                                            # 1. Januar
            lw=summe(alle);g=lw/2 if lw>=300 else 0
            a=g+(a-g)*.9 if lw>=300 else (0 if a*.8<10 else a*.8)
        alle+=touren;lw=summe(alle);a=min(lw,a+sum(touren))
    return round(a),round(summe(alle))
leicht=[20*MAL[5]]*8                              # regionale Berge (20)
fleissig=[40*MAL[7]]*3+[40*MAL[6]]*4+[40*MAL[5]]*3
wand=70*MAL[8]
B={'fünf Jahre je 8 leichte Touren an regionalen Bergen':lauf([leicht]*5),
   'drei Jahre je 10 Touren bis Stufe 7':lauf([fleissig]*3),
   'fünf Jahre so, dazu drei große Nordwände':lauf([fleissig,fleissig,fleissig+[wand],fleissig+[wand],fleissig+[wand]]),
   'zehn Jahre so, dazu je Jahr zwei große Wände, jedes zweite Jahr eine davon als neue Route':lauf([fleissig+[wand,wand*3 if j%2 else wand] for j in range(10)])}
for k,v in B.items():print(f'{k:90} Ansehen {v[0]:6}  Lebenswerk {v[1]}')
