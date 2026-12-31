using MountainMaster.Kern.Bewegung;

// Kleine Anschlüsse an Klassen anderer Pakete, die nur die Seiten brauchen (S6.4). Sie rechnen nichts Neues, sie benutzen, was dort schon steht.

namespace MountainMaster.Kern.Entscheiden
{
    // Den Weg am Berg ändern (P333), auf Wunsch des Spielers und mit einer Linie, die er selbst gezogen hat (S6.4)
    public sealed partial class Bergtour
    {
        /// <summary>Ab jetzt gilt der neue Weg. Dieselben Schritte wie bei einem Umweg, nur dass ihn der Spieler gezogen hat. Eine offene Frage fällt weg, denn sie galt dem alten Weg.</summary>
        /// <summary>Oben am Gipfel nehmen sie doch einen anderen Weg hinunter.</summary>
        internal void WaehleAbstieg(Berggruppe g, Weg ab)
        {
            if (Frage?.Gruppe == g) { Frage = null; _offen = null; } Melde(g, "berg.umweg", new[] { (g.Fuehrer ?? g.Lebende.First()).Nummer }); g.Ab = g.Weg = ab; g.Stelle = 0; g.PlanAuf = g.PlanAb = g.PlanZurueck = null; V.Vergiss(); Plane(g, g.Gut);
            g.Seile.Clear(); g.Technik = Technik.Ueblich; g.GefragtAn = -1; g.NeuEntscheiden = true; g.Anlass = Lagenart.Gipfel;
        }
        internal void PlaneUm(Berggruppe g, Weg auf, Weg ab, int stelle)
        {
            if (Frage?.Gruppe == g) { Frage = null; _offen = null; } Melde(g, "berg.umweg", new[] { (g.Fuehrer ?? g.Lebende.First()).Nummer }); (g.Auf, g.Stelle, g.Ab) = (auf, stelle, ab); g.Weg = g.Auf; g.PlanAuf = g.PlanAb = g.PlanZurueck = null; V.Vergiss(); Plane(g, g.Gut);
            g.Seile.Clear(); g.Technik = Technik.Ueblich; g.GefragtAn = -1; g.NeuEntscheiden = true; g.Anlass = Lagenart.NeueStelle; SetzeUmkehrzeit(g);
        }
    }
}

namespace MountainMaster.Kern.Szenen
{
    public sealed partial class Szenenfolge
    {
        /// <summary>Der Spieler hat umgeplant. Was die offene Szene gefragt hat, ist damit erledigt.</summary>
        internal void Umgeplant() { Offen = null; Hole(); }
    }
}

namespace MountainMaster.Kern.Leiten
{
    public sealed partial class Expedition
    {
        /// <summary>Ein einzelner Tag wie in <see cref="Weiter"/>, nur dass ihn der Aufrufer rechnet, mit eigenen Aufträgen und Notfällen. Gibt, warum man danach anhalten sollte.</summary>
        internal IReadOnlyList<Haltegrund> TagMitGruenden(Action rechne)
        {
            var v = Merke(); rechne(); var r = new List<Haltegrund>(); if (Stand != Expeditionsstand.Laeuft || !Da.Any()) return new[] { Haltegrund.Ende }; var n = Merke();
            if (n.Tote > v.Tote) r.Add(Haltegrund.Todesfall); if (n.LagerDa < v.LagerDa) r.Add(Haltegrund.LagerWeg); if (n.Not.Any(x => !v.Not.Contains(x)) || Notruf?.Invoke(Heute) == true) r.Add(Haltegrund.Notruf); if (n.Krank.Any(x => !v.Krank.Contains(x))) r.Add(Haltegrund.JemandKrank);
            if (n.GutesWetter && !v.GutesWetter) r.Add(Haltegrund.GutesWetter); if (Da.Any(x => x.Wo == 0 && v.Wo[x.Nummer] > 0 && x != Hier) && Hier.Wo == 0) r.Add(Haltegrund.GruppeZurueck); if (n.EssenKnapp && !v.EssenKnapp) r.Add(Haltegrund.EssenKnapp);
            if (Nachgerechnet is { Reicht: false } nr && nr.Tag == TagNr && Hier.Nummer == Leiter) r.Add(Haltegrund.ZeitReichtNicht); return r;
        }
    }
}
