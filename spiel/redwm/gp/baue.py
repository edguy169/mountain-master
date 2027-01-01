"""Baut die Kopie von Prüfer 8 (spiel/redwm/g/baue.py), legt Gp.cs dazu und setzt vier Merkzeilen in Fahrten.cs. Am Spiel selbst wird nichts geändert.
Bauen:  RED_ZIEL=/tmp/gpbau python3 spiel/redwm/gp/baue.py
Laufen: vom Wurzelordner mit MM_KARTEN: dotnet /tmp/gpbau/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll gp <Fall,Fall>
Fälle dieser Abgabe: firma, firma_unterwegs, heim_spaet, arm, rede, lauf3, lauf12 (BIS=2001), richtung:<Berg>:7:alle (LOW=6, ROUTE=<Route>). LESEN=1 druckt alle Sätze."""
import os, subprocess, sys, shutil
hier = os.path.dirname(os.path.abspath(__file__)); wurzel = os.path.abspath(os.path.join(hier, "..", "..", ".."))
ziel = os.environ.get("RED_ZIEL", "/tmp/gpbau")
subprocess.run([sys.executable, os.path.join(wurzel, "spiel", "redwm", "g", "baue.py")], env=dict(os.environ, RED_ZIEL=ziel), check=True)
shutil.copy(os.path.join(hier, "Gp.cs"), ziel + "/spiel/kern.tests/RedWM/Gp.cs")
def ersetze(datei, alt, neu):
    p = f"{ziel}/spiel/{datei}"; s = open(p, encoding="utf-8-sig").read(); assert alt in s, (datei, alt); open(p, "w", encoding="utf-8").write(s.replace(alt, neu, 1))
ersetze("kern.tests/Program.cs", 'case "red":', 'case "gp": return MountainMaster.Tests.RedWM.Red.GpLauf(args);\n        case "red":')
PAARE = [('    public Planergebnis Plane(Fahrtplan p, bool schonDort = false)\n    {', '        if (p.Leute.Contains(_k.Spieler)) RedMarke.Zeig?.Invoke("spur", TextRef.Von("spur.plane_" + string.Join("<", new System.Diagnostics.StackTrace().GetFrames().Skip(1).Take(5).Select(x => x.GetMethod()!.DeclaringType!.Name + "." + x.GetMethod()!.Name)) + "_" + p.Von + "_" + p.Ziel));'), ('        if (!f.LeuteListe.Remove(wer)) return;', '        if (wer == _k.Spieler || f.Leute.Contains(_k.Spieler)) RedMarke.Zeig?.Invoke("spur", TextRef.Von($"spur.heraus_{(wer == _k.Spieler ? "spieler" : "anderer")}_{grund}_{new System.Diagnostics.StackTrace().GetFrame(1)!.GetMethod()!.DeclaringType!.Name}.{new System.Diagnostics.StackTrace().GetFrame(1)!.GetMethod()!.Name}"));'), ('        f.Stand = Fahrtstand.Geplatzt;', '        if (f.Leute.Contains(_k.Spieler) || f.Leiter == _k.Spieler) RedMarke.Zeig?.Invoke("spur", TextRef.Von($"spur.platzt_{grund}_{new System.Diagnostics.StackTrace().GetFrame(1)!.GetMethod()!.Name}_{new System.Diagnostics.StackTrace().GetFrame(2)!.GetMethod()!.DeclaringType!.Name}.{new System.Diagnostics.StackTrace().GetFrame(2)!.GetMethod()!.Name}"));'), ('        f.Stand = Fahrtstand.Rueckreise;', '        RedMarke.Zeig?.Invoke("gipfel", TextRef.Von($"g.{f.Nr}.{ergebnis.Oben.Count}"));')]
for anker, zeile in PAARE:
    ersetze("kern/Karriere/Geruest/Fahrten.cs", anker + "\n", anker + "\n" + zeile + "\n")
sys.exit(subprocess.run(["dotnet", "build", "-c", "Release", ziel + "/spiel/kern.tests"]).returncode)
