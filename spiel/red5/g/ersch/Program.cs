// Kommentar in Koerperregeln.Nimm: "Vorschlag, noch nicht entschieden, im Standard aus". Laeuft die Regel?
// Aufruf im Ordner des Projekts: dotnet run -c Release --project spiel/red5/g/ersch
using MountainMaster.Kern;

using var kern = new Spielkern(Directory.GetCurrentDirectory(), 7); kern.Starte();
var regeln = kern.Koerperregeln;
var tag = new DateOnly(1963, 5, 22);
var luft = new Umgebung(tag, 3000, 0, 0, false);
int faelle = 0, teurer = 0;
foreach (int ausdauer in new[] { 1, 3, 5, 7, 10 })
foreach (double stunden in new[] { 0.5, 1.0, 2.0 })
{
    Koerper Neu() { var k = new Kletterer { Nummer = 1, Vorname = "A", Nachname = "B", Geburtstag = new DateOnly(1933, 1, 1) }; for (int i = 0; i < 10; i++) k[(Faehigkeit)i] = 5; k[Faehigkeit.Ausdauer] = ausdauer; return new Koerper(k, regeln); }
    double Schritt(Koerper k) { double v = k.Energie; regeln.Arbeite(k, stunden, luft, new Zufall(1)); return v - k.Energie; }

    var a = Neu(); double frisch = Schritt(a);                       // erste Stunde eines ausgeruhten Koerpers
    var b = Neu(); int n = 0; while (b.Energie > 3 && n++ < 200) regeln.Arbeite(b, 1, luft, new Zufall(1));   // einmal richtig erschoepfen
    var st = b.Speichern(); st["energie"] = a.Obergrenze;              // dieselbe volle Energie, nur "war heute erschoepft" bleibt
    var c = Koerper.Laden(st, b.Wer, regeln); double danach = Schritt(c);
    faelle++; if (danach > frisch * 1.05) teurer++;
    Console.WriteLine($"Ausdauer {ausdauer}, {stunden} h gehen: ausgeruht {frisch:0.00}, nach Erschoepfung am selben Tag {danach:0.00}, Faktor {danach / frisch:0.000}");
}
Console.WriteLine($"teurer in {teurer} von {faelle} Faellen");
