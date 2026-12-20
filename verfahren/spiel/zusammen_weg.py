"""P306: Reise mit Partner oder Familie. Was sie kostet und was sie bringt."""
import json,os
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json'),encoding='utf8'));Z=D['zusammen_weg']
def sympathie(tage):return max([v for k,v in Z['sympathie'].items() if tage>=int(k)],default=0)
def wirkt(stand,tage,schon_in_12_monaten=0):
    """Neue Sympathie. Über 80 geht es damit nicht, wer schon höher steht, verliert nichts."""
    return max(stand,min(Z['bis'],stand+max(0,min(sympathie(tage),Z['hoechstens_in_12_monaten']-schon_in_12_monaten))))
def kosten(tage,kinder=0,fahrt_je_person=0):
    return round(tage*Z['kosten_je_person_und_tag_m']*(2+kinder*Z['kinder_anteil'])+fahrt_je_person*(2+kinder))
GUT=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','lebensstandard.json'),encoding='utf8'))['food_und_lifestyle']['gut']
def verfassung(stand,tage,trauer=0):return max(stand,min(100-trauer,stand+tage*GUT['verfassung_frei']))
