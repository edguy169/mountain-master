"""Probe zu P245: Ausrüstung vor Ort einlagern oder mit dem Schiff heim und wieder hin?"""
import json, os
E=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','einlagern.json')))
def miete(kg,monate,land=.5):return kg/E['zimmer_fasst_kg']*E['zimmer_m_im_monat_deutschland']*land*monate
def schiff(kg):return 2*kg*E['schiff_m_je_kg_und_weg']
if __name__=='__main__':
    for n,kg in(('Kleines Team',150),('Belagerung',2000)):
        print(n,kg,'kg: Schiff hin und zurück %d M, Lager in Nepal 1 Jahr %d M, 3 Jahre %d M'%(schiff(kg),miete(kg,12),miete(kg,36)))
    j=schiff(100)/miete(100,12);print('Lohnt sich in Nepal bis %.1f Jahre, in Deutschland bis %.1f'%(j,schiff(100)/miete(100,12,1)));assert j>3
