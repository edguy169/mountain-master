using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Karriere.Zeit;

namespace MountainMaster.Kern.Karriere.Fern;

// Abenteuer ohne Klettern, wenn der Spieler nicht dabei ist (F31, P46): mit derselben Klasse gerechnet wie seine eigenen, und die Welt erfährt es wie bei jeder fernen Tour erst an dem Tag, an dem es geschieht
public sealed partial class Fernthema
{
    private void RechneAbenteuer(Fahrt f, DateOnly? schluss)
    {
        var x = new Fernfahrt { Nr = f.Nr, Karte = "", Route = "", Ziel = f.Ziel, Leiter = f.Leiter, Leute = f.Leute.Where(K.Bestand.Lebt).ToArray(), Ab = K.Heute, Bis = f.BergBis, Rueckweg = 0, Expedition = false, Schluss = schluss, Krieg = K.Zeit.Sicherheit(f.Ziel, K.Heute) == Unsicherheit.Krieg, Koerper = Koerper(f.Leute), OhneNachschub = f.OhneNachschub };
        x.Aus = Erlebe(x); _fahrten[f.Nr] = x; MerkeNaechstes(x);
    }

    private Fernausgang Erlebe(Fernfahrt x)
    {
        var a = new Fernausgang { Ende = x.Ab }; if (x.Leute.Length == 0) return a; var bez = new Leiten.Beziehungen(K.Kern.Beziehungen.R) { WesenVon = K.Kern.Beziehungen.WesenVon }; var paare = new List<(int Wer, int Zu, double V, double S)>();
        foreach (int p in x.Leute) foreach (int q in x.Leute) if (p != q) { var (v, s) = (K.Beziehungen.Vertrauen(p, q), K.Beziehungen.Sympathie(p, q)); bez.Setze(p, q, v, s); paare.Add((p, q, bez.Vertrauen(p, q), bez.Sympathie(p, q))); }
        int leiter = x.Leute.Contains(x.Leiter) ? x.Leiter : x.Leute.MaxBy(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)); var gewicht = Zielwert.Fuer(K, x.Leute, x.Ziel, "");
        var t = K.Kern.FernesAbenteuer(x.Ziel, x.Ab, x.Leute.Select((w, i) => (K.Bestand[w].Kletterer.Kopie(), x.Koerper.GetValueOrDefault(w), gewicht[i])).ToArray(), leiter, bez, K.Saat, $"{K.Saat}/abenteuer/{x.Nr}", K.Kern.Abenteuerbuch.Von(x.Ziel).Begangen == 0, x.OhneNachschub); t.EssenMehr = t.Gruppen[0].Rationen - x.Leute.Length * (x.Bis.DayNumber - x.Ab.DayNumber + 1);
        var lernt = new Abenteuerlernen(R); lernt.Haenge(t); t.Bezahlt = e => a.Rettung.Add(((int)Math.Round(e.KostenM), e.Fuer.Order().ToArray())); K.Kern.KameleKaufen(t.Gruppen[0].Kamele - K.Kern.Abenteuerplan(x.Ziel, x.Ab.Year, x.Leute.Length).Kamele, x.Leute);
        while (!t.Fertig && (x.Schluss is not { } s || t.Heute < s)) { t.Tag(); foreach (var g in t.Gruppen) a.Hoechster = Math.Max(a.Hoechster, t.Karte.Hoehe(g.Km)); }
        // Der letzte Tag ist schon vorbei, wenn die Uhr auf dem nächsten steht
        a.Ende = t.Heute > x.Ab ? t.Heute.AddDays(-1) : x.Ab; a.Versuche = 1; a.Oben = a.Durch = t.AmZiel.Keys.Order().ToArray(); a.Geschafft = a.Oben.Length > 0; if (a.Geschafft) a.Gipfeltag = t.AmZiel.Values.Min(); a.Stunden = ((a.Gipfeltag ?? a.Ende).DayNumber - x.Ab.DayNumber + 1) * 24; a.Kamele = Spielkern.KameleUebrig(t); a.EssenMehr = Math.Round(t.EssenMehr!.Value, 2);
        var alle = t.Gruppen.SelectMany(g => g.Leute).DistinctBy(l => l.Nummer).ToArray(); bool niemand = alle.All(l => !l.Lebt);      // Kommt keiner zurück, weiß niemand, was geschehen ist (P308)
        foreach (var l in alle) if (!l.Lebt) a.Ereignisse.Add(new(t.Tode.TryGetValue(l.Nummer, out var tod) ? tod.Tag : a.Ende, l.Nummer, niemand ? Fernart.Verschollen : Fernart.Tot, (int)l.Koerper.Ursache)); else foreach (var y in l.Koerper.Leiden) { int tage = (int)Math.Ceiling(y.Heiltage * y.Rest); if (!x.WarSchon(l.Nummer, y) && tage >= 3) a.Ereignisse.Add(new(a.Ende, l.Nummer, Fernart.Verletzt, (int)y.Art * 10 + (int)y.Stufe, tage)); }
        a.Ereignisse.Sort((p, q) => p.Tag != q.Tag ? p.Tag.CompareTo(q.Tag) : p.Wer.CompareTo(q.Wer)); foreach (var (wer, was) in lernt.Fertig()) if (was.Length > 0) a.Gelernt.Add((wer, was));
        foreach (var (wer, zu, v, s) in paare) { double dv = bez.Vertrauen(wer, zu) - v, ds = bez.Sympathie(wer, zu) - s; if (Math.Abs(dv) >= .05 || Math.Abs(ds) >= .05) a.Folgen.Add((wer, zu, Math.Round(dv, 2), Math.Round(ds, 2))); }
        a.Anlaesse.AddRange(Anlaesse(t)); return a;
    }

    /// <summary>Was zwischen ihnen geschah und über das Abenteuer hinaus zählt: Wer geholt wurde und wer wen zurückließ.</summary>
    internal static Berganlass[] Anlaesse(Abenteuer.Abenteuer t) => t.Gruppen.Where(g => g.Stand == Abenteuerstand.Gerettet).SelectMany(g => g.Lebende).Select(l => new Berganlass(l.Nummer, 0, Berganlassart.Gerettet)).Concat(t.Zurueckgelassen.Select(x => new Berganlass(x.Wen, x.Wer, Berganlassart.Zurueckgelassen))).Distinct().ToArray();

}
