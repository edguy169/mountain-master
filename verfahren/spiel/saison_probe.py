"""Saisonplanung (P217). Wie nah ist jemand an seinem Lebenstraum, und was nimmt er sich fürs Jahr vor."""
from ziele_probe import schritte
MUT={'waghalsig':3,'vorsichtig':1}
ORGA=('geld','zeit','leute','genehmigung')
def traut_sich(charakter):return next((MUT[c] for c in charakter if c in MUT),2)
def jahresziel(fehlt_schritte,orga,charakter=(),fit=True):
    """orga: was schon da ist. Gibt (Art, was fehlt) zurück"""
    kann=fehlt_schritte<=traut_sich(charakter);luecke=[o for o in ORGA if not orga.get(o)]
    if not fit:return 'auskurieren',[]
    if kann and not luecke:return 'lebenstraum',[]
    if kann:return 'organisieren',luecke
    return ('grosses projekt' if not luecke else 'grosses projekt und sparen'),luecke
def jahr_fuellen(freie_tage,vorgabe,tage_je_tour=1.5,pause=2.5,wetter=.65):
    """Was neben dem Jahresziel übrig bleibt. Jede Tour braucht Tage, Pause und brauchbares Wetter"""
    return max(0,int((freie_tage-vorgabe)/(tage_je_tour/wetter+pause)))
if __name__=='__main__':
    da=dict(geld=1,zeit=1,leute=1,genehmigung=1)
    F=[('Hat den Eiger, nie über 4.800 m, kein Geld',schritte(8,4800,8,8126,1),dict(zeit=1),(),'grosses projekt und sparen'),
       ('War auf einem 7.000er, kein Geld, kein Team',schritte(8,7050,8,8126,0),dict(zeit=1),(),'organisieren'),
       ('Dasselbe, der Verein lädt ihn ein',schritte(8,7050,8,8126,0),da,(),'lebenstraum'),
       ('2 Schritte fehlen, alles da, normal',2,da,(),'lebenstraum'),('2 Schritte fehlen, alles da, vorsichtig',2,da,('vorsichtig',),'grosses projekt'),
       ('3 Schritte fehlen, alles da, waghalsig',3,da,('waghalsig',),'lebenstraum')]
    for n,s,o,c,soll in F:
        z,l=jahresziel(s,o,c);print('%-48s %d Schritte | %s%s'%(n,s,z,' | fehlt: '+', '.join(l) if l else ''));assert z==soll
    for n,t,v in(('Profi, ganzer Sommer frei (120 Tage)',120,0),('Profi, 60 Tage davon Expedition',120,60),('Angestellter, 23 Tage Urlaub',23,0)):print('%-40s rund %d schwere Touren'%(n,jahr_fuellen(t,v)))
    assert 20<=jahr_fuellen(120,0)<=28
    # Besser werden (P55, P56). Stunden im Fels von 8 auf 9 für ein Elite-Talent im Hauptfeld, je nachdem, wie schwer er klettert
    from jugend_probe import passung
    def stunden(kann,schwere,noetig,talent=1.46,feld=1.18,je_stunde=.8):
        p=passung(schwere-kann)
        return None if p==0 else noetig/(je_stunde*p*talent*feld*(1-.045*max(0,kann-4)))
    for s in(5,6,7,8,9):
        h=stunden(8,s,700);print('Fels 8 auf 9 mit Stellen der Schwere',s,'|','lernt nichts' if h is None else 'rund %d Stunden, also %d Touren mit je 8 Stunden'%(h,h/8))
    assert stunden(8,5,700) is None and 600<stunden(8,9,700)<640 and stunden(8,6,700)>6000
    # Der Job (P218). Lohn, der auf einer Tour verloren geht. Monate 1 bis 12, 21,7 Arbeitstage im Monat
    def verlust(beruf,lohn,ab,monate,urlaub=0):
        if beruf in('Lehrer','Student'):                      # zurück erst am 1. September, außer die Tour liegt ganz in den Ferien
            if ab in(7,8) and ab+monate<=9:return 0
            zurueck=9 if ab<9 and ab+monate<=9 else 21
            return round(lohn*(zurueck-ab))
        return round(max(0,monate*21.7-urlaub)*lohn/21.7)
    for n,ab,m in(('Alpen im Juli, drei Wochen',7,.7),('Karakorum, Juni bis August',6,3),('Nepal, März bis Mai',3,3),('Nepal, September bis November',9,3)):
        print('%-32s Hilfsarbeiter %5d M | Lehrer %5d M'%(n,verlust('Hilfsarbeiter',600,ab,m,17),verlust('Lehrer',900,ab,m)))
    assert verlust('Lehrer',900,6,3)==2700 and verlust('Lehrer',900,3,3)==5400 and verlust('Lehrer',900,9,3)==10800
