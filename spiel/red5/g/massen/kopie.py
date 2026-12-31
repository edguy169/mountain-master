#!/usr/bin/env python3
"""Baut den Massenlauf. Er braucht drei Mitschreibstellen im Programm. Die kommen nur in eine Kopie, das Spiel selbst bleibt unberührt.
Es wird nur mitgeschrieben, nichts am Verhalten geändert. Aufruf (im Ordner des Spiels): python3 spiel/red5/g/massen/kopie.py /tmp/kopie
Danach: dotnet build -c Release /tmp/kopie/spiel/red5/g/massen -o /tmp/massen
        cd /tmp/kopie/spiel && dotnet /tmp/massen/massen.dll <tour|expedition|abenteuer|absage> <von> <bis> <Ausgabe.tsv>"""
import sys,os,shutil
ziel=sys.argv[1]
shutil.copytree('.',ziel,ignore=shutil.ignore_patterns('.git','bin','obj'))
open(f'{ziel}/spiel/kern/Prueflog.cs','w').write('''#nullable disable
namespace MountainMaster.Kern;
public static class Prueflog
{
    public static System.Action<Entscheiden.Bergereignis> E;   // jedes Geschehnis, bevor es abgeholt wird
    public static System.Action<Entscheiden.Bergereignis> D;   // vom Spieler selbst miterlebt (Expedition)
    public static System.Action<string> N;                     // Satz gesucht, keiner gefunden
    public static void Alle(System.Collections.Generic.IEnumerable<Entscheiden.Bergereignis> l) { if (E != null) foreach (var x in l) E(x); }
}
''')
def setze(datei,alt,neu):
    p=f'{ziel}/spiel/kern/{datei}'; s=open(p,encoding='utf-8').read(); assert alt in s,(datei,alt); open(p,'w',encoding='utf-8').write(s.replace(alt,neu,1))
setze('Szenen/Beobachter.cs','_t.Ereignisse.Clear(); var meldungen','Prueflog.Alle(_t.Ereignisse); _t.Ereignisse.Clear(); var meldungen')
setze('Szenen/Lagerszenen.cs','_x.Ereignisse.Clear();','Prueflog.Alle(_x.Ereignisse); _x.Ereignisse.Clear();')
setze('Szenen/Lagerszenen.cs','var da = alle.Where(e => mit.War(Erzaehler.Spieler, e)).ToArray();','var da = alle.Where(e => mit.War(Erzaehler.Spieler, e)).ToArray(); if (Prueflog.D != null) foreach (var q in da) Prueflog.D(q);')
setze('Szenen/Erzaehler.cs','if (alle.Count == 0) return null;','if (alle.Count == 0) { Prueflog.N?.Invoke(e.Kennung + "\\tkein Satz passt\\tperson=" + lage.Person); return null; }')
print('Kopie in',ziel)
# G_FREI=1: die Probetouren beginnen mit eingeschaltetem Schalter "Frei", wie ihn der Spieler beim Planen setzen kann (nur im Prüfaufbau)
p=f'{ziel}/spiel/kern.tests/Szenen/Szenentouren.cs'; s=open(p,encoding='utf-8').read(); alt='Nachziehen = t.Wand };'; assert alt in s
open(p,'w',encoding='utf-8').write(s.replace(alt,'Nachziehen = t.Wand, Frei = Environment.GetEnvironmentVariable("G_FREI") == "1" };',1))
