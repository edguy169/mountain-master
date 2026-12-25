using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Dieselbe Rechnung wie Kosten(...), nur mit dem, was sich zu Mensch und Höhe nicht jede Stelle ändert, schon nachgeschlagen (WM-E).
public sealed partial class Koerperregeln
{
    /// <summary>Was die Höhe mit dem Verbrauch macht: Zusatz je Stunde, Faktor ohne und mit Flasche.</summary>
    internal (double Zusatz, double Ohne, double Mit, bool Oben) VerbrauchAuf(double hoehe) => (_zusatz[hoehe], _hoeheOhne[hoehe], _hoeheMit[hoehe], hoehe > _gehenObenAb);
    /// <summary>Was das Können mit dem Verbrauch macht: Ausdauer und wie viel die Höhe ihm ausmacht.</summary>
    internal (double Ausdauer, double Hoehe) VerbrauchVon(Koerper k) => (_ausdauer[k.Koennen(Faehigkeit.Ausdauer)] / _klettern, _mehrverbrauch[k.Koennen(Faehigkeit.Hoehe)]);

    internal double KostenSchnell(in (double Zusatz, double Ohne, double Mit, bool Oben) h, in (double Ausdauer, double Hoehe) k, bool flasche, Stueckart art, double stunden, bool gesichert, bool mitHaken, Schneestufe schnee, Untergrund boden, int platz, double last, double gehen = 0)
    {
        double je = art == Stueckart.Klettern ? mitHaken ? _klettern * _hakenMal : Teils(gesichert ? _gesichert : _klettern, h.Oben) : art == Stueckart.Abseilen ? _abseilen : schnee == Schneestufe.Keiner ? _boden[(int)boden] : _spuren[(int)schnee - 1][Math.Clamp(platz, 1, 4) - 1];
        if (h.Oben && art is Stueckart.Gehen or Stueckart.Spuren) je *= h.Oben ? _gehenObenMal : 1;
        double Teils(double klettern, bool oben) => klettern + (Math.Min(klettern, _boden[0] * (oben ? _gehenObenMal : 1)) - klettern) * gehen;
        return (je * k.Ausdauer * (1 + ((flasche ? h.Mit : h.Ohne) - 1) * k.Hoehe) * _last[last] + h.Zusatz) * stunden;
    }
}
