using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Notfall
{
    /// <summary>Wo jemand nach einer Tour, einer Rettung, einem Abbruch oder einem Unglück ist, und ob er wieder mitgehen kann.</summary>
    public enum Verbleib : byte
    {
        /// <summary>Wieder am Ausgangspunkt, und er kann gehen.</summary>
        Bereit,
        /// <summary>Wieder unten, aber so verletzt oder krank, dass er nicht mitgeht.</summary>
        Verletzt,
        /// <summary>Retter haben ihn geholt, er ist im Krankenhaus.</summary>
        Geholt,
        /// <summary>Er lebt und ist noch am Berg.</summary>
        NochOben,
        /// <summary>Niemand weiß, was aus ihm geworden ist.</summary>
        Vermisst,
        Tot,
        /// <summary>Er hat die Expedition verlassen.</summary>
        Heim,
    }

    /// <summary>
    /// Die einzige Stelle, die entscheidet, wer zurück ist und gehen kann (FIX-14, Punkte 1 bis 3). Alle Seiten und jeder neue Aufbruch fragen nur sie.
    /// </summary>
    public static class Rueckkehr
    {
        /// <summary>Wer so krank oder verletzt ist, arbeitet und klettert nicht, bis es besser ist. Dasselbe gilt in jeder Expedition.</summary>
        public static bool Schont(Koerper k) => k.Wie(Zustandsart.Unterkuehlung) >= Stufe.Mittel || k.Leiden.Any(l => l.Stufe >= Stufe.Mittel && l.Art is not (Zustandsart.Hoehenkrankheit or Zustandsart.Panik or Zustandsart.Hunger or Zustandsart.Durst));
        /// <summary>Kommt er nicht einmal allein vom Fleck? Dann geht auch die eigene Figur nicht los.</summary>
        public static bool KannNichtGehen(Koerper k) => k.Tot || k.Gehen.Kann != Kann.Selbst;
        /// <summary>Nur nach dem Körper, für alle, die unten stehen.</summary>
        public static Verbleib Von(Koerper k) => k.Tot ? Verbleib.Tot : KannNichtGehen(k) || Schont(k) ? Verbleib.Verletzt : Verbleib.Bereit;
        /// <summary>Das Schlimmste, was ihm fehlt.</summary>
        public static Zustandsart? Leidet(Koerper k) => k.Leiden.Where(l => l.Stufe >= Stufe.Mittel).OrderByDescending(l => l.Stufe).Select(l => (Zustandsart?)l.Art).FirstOrDefault();
    }
}

namespace MountainMaster.Kern
{
    public sealed partial class Spielkern
    {
        /// <summary>Wo er ist und ob er gehen kann, nach der letzten Tour und der laufenden Expedition.</summary>
        public Verbleib WoIst(int nummer)
        {
            var k = Koerper(nummer); if (k.Tot) return Verschollene.Alle.LastOrDefault(t => t.Nummer == nummer) is { Bekannt: false } ? Verbleib.Vermisst : Verbleib.Tot;
            if (Expedition?.Leute.FirstOrDefault(l => l.Nummer == nummer) is { } x) { if (x.Vermisst is not null) return Verbleib.Vermisst; if (x.Heim) return Verbleib.Heim; if (x.KommtAm is not null || x.Wo > 0) return Verbleib.NochOben; }
            if (Bergtour is { } t && t.Verlauf.Stuecke.Count > 0 && t.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Nummer == nummer)) is { } g) { if (g.Stand == Gruppenstand.Gerettet) return Verbleib.Geholt; if (g.Stand is not (Gruppenstand.Unten or Gruppenstand.AmZiel)) return Verbleib.NochOben; }
            return Rueckkehr.Von(k);
        }
        /// <summary>Was draußen noch läuft, wird zu Ende gerechnet, damit von jedem feststeht, was aus ihm geworden ist.</summary>
        internal void RechneTourZuEnde() { if (Bergtour is { Fertig: false } t) { var vorher = t.Spielweise; t.Spielweise = Spielweise.Ueberspringen; t.Laufe(); t.Spielweise = vorher; } }
    }
}
