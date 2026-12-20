P_=__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'..','..','daten','')
import json
from openpyxl import Workbook
from openpyxl.styles import Font,PatternFill,Alignment,Border,Side
from openpyxl.utils import get_column_letter as B
K=json.load(open(P_+'karten.json'));D=json.load(open(P_+'massivliste.json'));X={z['id']:(x,z) for x in D for z in x['ziele']}
w=Workbook();F='Arial';dk=PatternFill('solid',fgColor='1F3A4D');hl=PatternFill('solid',fgColor='EEF3F6')
def blatt(t,kopf,br,zeilen,fm={}):
    s=w.create_sheet(t);s.append(kopf)
    for c in s[1]:c.font=Font(name=F,bold=True,color='FFFFFF',size=10);c.fill=dk;c.alignment=Alignment(wrap_text=True,vertical='center')
    for z in zeilen:s.append(z)
    for i,b in enumerate(br,1):s.column_dimensions[B(i)].width=b
    for r in s.iter_rows(min_row=2):
        for c in r:
            c.font=Font(name=F,size=10);c.alignment=Alignment(wrap_text=True,vertical='top')
            if c.column in fm:c.number_format=fm[c.column]
    s.freeze_panes='C2';s.auto_filter.ref=s.dimensions;s.row_dimensions[1].height=30;return s
u=w.active;u.title='Übersicht'
S=[(a,s) for a in K['gebiete'] for s in a['stuecke']];nS=len(S)+1
g=[[a['nr'],a['name'],a['welle'],f"=COUNTIF(Stücke!$A$2:$A${nS},A{i})",f"=SUMIF(Stücke!$A$2:$A${nS},A{i},Stücke!$I$2:$I${nS})",f"=SUMIF(Stücke!$A$2:$A${nS},A{i},Stücke!$H$2:$H${nS})",', '.join(sorted({l.replace(' disputed','').strip() for s in a['stuecke'] for z in s['ziele'] for l in X[z][0]['land'].split(';')}))] for i,a in enumerate(K['gebiete'],2)]
blatt('Gebiete',['Nr.','Gebiet','Welle','Stücke','Ziele','Gelände in km² (geschätzt)','Land'],[7,42,8,9,8,16,44],g,{6:'#,##0'})
st=[[a['nr'],s['nr'],s['name'],a['name'],s['art'],s['welle'],'steht' if s['stand']=='gebaut' else 'offen',s['km2'],len(s['ziele']),', '.join(X[z][1]['name'] for z in s['ziele']),', '.join(b['stueck'] for b in s['nachbarn']),', '.join(f"{b['stueck']} auf {b['uebergang_m']:,} m".replace(',','.') for b in s['nachbarn'] if b['uebergang_m']),*[round(v,3) for v in s['grenzen']],', '.join(map(str,s['massivliste']))] for a,s in S]
blatt('Stücke',['Gebiet Nr.','Stück','Name','Gebiet','Art','Welle','Stand','Gelände in km² (geschätzt)','Ziele','Berge und Felsen','Nachbarn','Höchster Übergang zum Nachbarn (rund)','Süd','West','Nord','Ost','Nr. in der alten Massivliste'],[9,9,38,32,14,8,9,14,8,70,18,30,9,9,9,9,16],st,{8:'#,##0',2:'@'})
zi=[[s['nr'],s['name'],X[z][1]['name'],X[z][1]['hoehe'] or None,X[z][1]['wichtig'],X[z][1]['routen'],X[z][1]['lat'],X[z][1]['lon'],'ungefähr' if X[z][1]['koord']!='gut' else 'sicher',None] for a,s in S for z in s['ziele']]
N={z['id']:s for a,s in S for z in [{'id':q} for q in s['ziele']]}
for x in D:
    for z in x['ziele']:
        if z.get('doppelt_von'):q=N[z['doppelt_von']];zi.append([q['nr'],q['name'],z['name'],z['hoehe'],z['wichtig'],z['routen'],z['lat'],z['lon'],'sicher','doppelt, ist derselbe Berg wie '+X[z['doppelt_von']][1]['name']])
        elif x['art']=='Durchquerung':zi.append(['keins',x['gebiet'],z['name'],None,z['wichtig'],z['routen'],None,None,None,'lange Durchquerung, keine Bergkarte'])
nZ=len(zi)+1
blatt('Ziele',['Stück','Name des Stücks','Berg oder Fels','Höhe in m','Alte Wichtigkeit','Routen im alten Stand','Breite','Länge','Lage','Bemerkung'],[9,38,38,10,11,12,10,11,11,46],zi,{4:'#,##0',1:'@'})
nG=len(g)+1
Z=[('Mountain Master, Kartenliste v1',None),(None,None),('Gebiete (alles darin hängt zusammen)',f'=COUNTA(Gebiete!$B$2:$B${nG})'),('Stücke, die einzeln gebaut werden',f'=COUNTA(Stücke!$B$2:$B${nS})'),('davon Bergstücke',f'=COUNTIF(Stücke!$E$2:$E${nS},"Massiv")'),('davon Klettergärten',f'=COUNTIF(Stücke!$E$2:$E${nS},"Klettergarten")'),('große Stücke über 500 km²',f'=COUNTIF(Stücke!$H$2:$H${nS},">500")'),('kleine Bergstücke bis 150 km²',f'=COUNTIF(Stücke!$H$2:$H${nS},"<=150")'),('Gebiete mit nur einem Stück',f'=COUNTIF(Gebiete!$D$2:$D${nG},1)'),('Gelände zusammen in km² (geschätzt)',f'=SUM(Stücke!$H$2:$H${nS})'),('Ziele auf den Karten',f'=SUM(Stücke!$I$2:$I${nS})'),('Ziele, deren Lage nur ungefähr bekannt ist',f'=COUNTIF(Ziele!$I$2:$I${nZ},"ungefähr")'),('Doppelte Einträge, zusammengelegt',f'=COUNTIF(Ziele!$J$2:$J${nZ},"doppelt*")'),('Lange Durchquerungen, nicht auf Bergkarten',f'=COUNTIF(Ziele!$A$2:$A${nZ},"keins")'),(None,None),('Welle','Stücke')]+[(i,f'=COUNTIF(Stücke!$F$2:$F${nS},A{16+i})') for i in(1,2,3,4)]+[(None,None),('Regeln',None),('Ziele bis 30 km Luftlinie auseinander gehören zu einem Gebiet.',None),('Ein Stück hat höchstens so viel Gelände wie 40 mal 40 km, also 1.600 km².',None),('Die Grenzen zwischen Stücken liegen in den Tälern. Genau gezogen werden sie beim Bauen.',None),('Im Spiel gibt es diese Grenzen nicht. Geladen werden immer das eigene Stück und alle Nachbarn.',None),('Nebengipfel, die beim Bauen dazukommen, stehen hier noch nicht.',None)]
for z in Z:u.append(list(z))
for r in u.iter_rows():
    for c in r:c.font=Font(name=F,size=11)
u['A1'].font=Font(name=F,size=15,bold=True)
for c in('A16','B16','A22'):u[c].font=Font(name=F,bold=True)
u.column_dimensions['A'].width=48;u.column_dimensions['B'].width=14
for r in range(3,21):u.cell(r,2).number_format='#,##0';u.cell(r,2).alignment=Alignment(horizontal='right');u.cell(r,1).alignment=Alignment(horizontal='left')
w.save(P_+'Mountain_Master_Kartenliste_v1.xlsx')
