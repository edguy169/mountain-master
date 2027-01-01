using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Notfall
{
    /// <summary>Eine Zeile unter „What happened after“. Den Satz dazu hat die Textdatei unter diesem Schlüssel.</summary>
    /// <param name="Tag">Wann es war, null, wenn der Satz für die ganze Zeit gilt.</param>
    /// <param name="Wer">Wer im Satz vorkommt, 0, wenn keiner.</param>
    /// <param name="Feld">Wo, -1 ohne.</param>
    public sealed record Nachzeile(string Schluessel, DateOnly? Tag, int Wer = 0, int Zahl = 0, int Feld = -1, DateOnly? Damals = null);
}

namespace MountainMaster.Kern
{
    // Was nach dem Tod des Spielers geschah, aus der Sicht der anderen (Merkliste 43, RETTUNG Punkt 6)
    public sealed partial class Spielkern
    {
        /// <summary>So lange rechnet es eine Expedition ohne ihn höchstens weiter.</summary>
        private const int NachspielTage = 200;

        /// <summary>
        /// Rechnet die Tour oder die Expedition zu Ende und sagt dann, was die anderen wissen: wer ihn vermisst hat, ob und wo gesucht wurde und was sie glauben. Was nur er selbst wusste, steht nicht darin. Lebt er noch, ist die Liste leer.
        /// Aufgerufen wird es erst, wenn der Spieler aufhört. Wer als neuer Kletterer weiterspielt, erfährt es wie alle anderen.
        /// </summary>
        public IReadOnlyList<Nachzeile> Danach(int wer)
        {
            if (!Koerper(wer).Tot) return Array.Empty<Nachzeile>(); var l = new List<Nachzeile>(); var tour = Bergtour is { } t && t.Gruppen.Any(g => g.Leute.Any(m => m.Nummer == wer)) ? t : null; if (tour is { Fertig: false }) { tour.Spielweise = Spielweise.Ueberspringen; tour.Laufe(); }
            var x = Expedition is { } e && e.Leute.Any(m => m.Nummer == wer) ? e : null; int oben = x?.Oben.Count ?? 0, tote = x?.Leute.Count(m => !m.M.Lebt) ?? 0; var damals = x?.Heute; for (int i = 0; x is { Stand: Expeditionsstand.Laeuft } && i < NachspielTage; i++) RechneTagMitNotfall();
            if (tour is not null) tour.WasDraussenGeschah(wer, l); var toter = Verschollene.Alle.LastOrDefault(v => v.Nummer == wer); bool bekannt = toter?.Bekannt ?? false, da = toter is not null;
            if (x is not null)
            {
                int Wer(Bergereignis y) => y.Beteiligte.FirstOrDefault(nr => nr > 0 && nr != wer); var ich = x.Von(wer); int nichts = 0; DateOnly letzter = default; void Nichts() { if (nichts > 0) l.Add(new(nichts == 1 ? "danach.nichts_1" : "danach.nichts", letzter, 0, nichts)); nichts = 0; }
                foreach (var y in x.Ereignisse) if (y.Beteiligte.Contains(wer)) switch (y.Kennung)
                {
                    case "berg.vermisst": l.Add(new("danach.vermisst_lager", y.Tag)); break;
                    case "berg.suche": if (nichts == 0) l.Add(new("danach.suche_leute", y.Tag, Wer(y))); break;
                    case "berg.suche_nichts": nichts++; letzter = y.Tag; break;
                    case "berg.suche_aufgegeben": Nichts(); l.Add(new("danach.aufgegeben", y.Tag)); break;
                    case "berg.gefunden_tot": Nichts(); bekannt = true; l.Add(new("danach.gefunden_tot", y.Tag, Wer(y))); break;
                    case "berg.gefunden_lebend": Nichts(); bekannt = true; l.Add(new("danach.gefunden_lebend", y.Tag, Wer(y))); break;
                }
                Nichts(); if (!da) bekannt |= ich.TotBekannt && ich.Vermisst is null;
            }
            var am = toter?.Tag ?? damals ?? tour?.Verlauf.Beginn;
            if (l.Count == 0) l.Add(bekannt ? new("danach.dabei", am) : new("danach.niemand", null));
            // Alles der Reihe nach, auch wenn ein Zeuge erst später davon erzählt hat. Geholt wurde er, als man ihn fand oder als die Seinen mit ihm unten ankamen
            var reihe = l.OrderBy(z => z.Tag ?? DateOnly.MinValue).ToList(); l.Clear(); l.AddRange(reihe); DateOnly? geholt = toter is { Geborgen: true } ? new[] { l[^1].Tag, toter.GefundenAm, toter.Tag, tour?.Gruppen.FirstOrDefault(g => g.Geborgen.Contains(wer)) is { } traegt ? DateOnly.FromDateTime(traegt.Jetzt) : null }.Max() : null;
            l.Add(geholt is not null ? new("danach.geborgen", geholt) : bekannt ? new("danach.liegt", null) : l[0].Schluessel == "danach.niemand" ? new("danach.vermisst_bleibt", null) : new("danach.vermisst_bleibt", null, 0, 0, toter?.ZuletztFeld ?? -1, toter?.ZuletztTag)); if (!bekannt && toter is { WieWeitGeklaert: false }) l.Add(new("danach.wie_weit", null));
            if (x is not null)
            {
                int mehr = x.Oben.Count - oben, starben = x.Leute.Count(m => !m.M.Lebt) - tote; if (mehr > 0) l.Add(new(mehr == 1 ? "danach.exp_oben_1" : "danach.exp_oben", null, 0, mehr)); if (starben > 0) l.Add(new(starben == 1 ? "danach.exp_tot_1" : "danach.exp_tot", null, 0, starben)); if (x.Leute.Any(m => m.M.Lebt)) l.Add(new("danach.exp_heim", x.Heute));
            }
            return l;
        }
    }
}

namespace MountainMaster.Kern.Entscheiden
{
    public sealed partial class Bergtour
    {
        private static bool Trupp(string s) => s is "danach.trupp_steigt_auf" or "danach.trupp_kommt_nicht_hin" or "danach.trupp_verunglueckt";
        /// <summary>Was die anderen von der Gruppe dieses Menschen erfuhren, der Reihe nach. Ein Satz je Schritt der Suche, die Tage ohne Ergebnis zusammengezählt.</summary>
        internal void WasDraussenGeschah(int wer, List<Nachzeile> l)
        {
            var g = Gruppen.First(x => x.Leute.Any(m => m.Nummer == wer)); bool Meine(Draussen d) => d.Wer.Any(nr => g.Leute.Any(m => m.Nummer == nr)); DateTime Um(Draussen d) => d.Tag.ToDateTime(TimeOnly.MinValue).AddHours(d.Uhr);
            var zeuge = g.Lebende.FirstOrDefault() ?? Gruppen.Where(x => g.Not is { } n && n.Boten.Contains(x.Nr)).SelectMany(x => x.Lebende).FirstOrDefault(); int nichts = 0, letztes = 0; DateOnly tag = default; var schon = new HashSet<string>(StringComparer.Ordinal); void Nichts() { if (nichts > 0) l.Add(new(nichts == 1 ? "danach.nichts_1" : "danach.nichts", tag, 0, nichts)); nichts = 0; }
            foreach (var d in Verlauf.Draussen.Where(Meine).OrderBy(Um))
            {
                int fremd = d.Wer.Length > 1 && d.Wer[0] > 0 && d.Wer[0] != wer ? d.Wer[0] : d.Wer.FirstOrDefault(nr => nr > 0 && g.Leute.All(m => m.Nummer != nr)); string? was = d.Kennung switch
                {
                    "berg.vermisst" => null, "berg.suche" => "danach.suche_leute", "notfall.rettung_sucht" => "danach.suche_retter", "berg.suche_nichts" => null, "berg.suche_aufgegeben" => "danach.aufgegeben", "notfall.fuer_tot_gehalten" => "danach.fuer_tot", "berg.gefunden_tot" => "danach.gefunden_tot", "notfall.rettung_findet_tot" => "danach.retter_tot", "berg.gefunden_lebend" => "danach.gefunden_lebend", "notfall.rettung_findet_lebend" => "danach.retter_lebend",
                    "wo:gesehen_heute" => "danach.wo_gesehen", "wo:plan_bekannt" => "danach.wo_plan", "wo:nur_richtung" => "danach.wo_richtung",
                    "notfall.hubschrauber_kommt" => "danach.hubschrauber_kommt", "notfall.hubschrauber_nicht_bis_hier" => "danach.hubschrauber_nicht_bis_hier", "notfall.trupp_steigt_auf" => "danach.trupp_steigt_auf", "notfall.trupp_kommt_nicht_hin" => "danach.trupp_kommt_nicht_hin", "notfall.trupp_verunglueckt" => "danach.trupp_verunglueckt", "notfall.helfer_verunglueckt" => "danach.helfer_verunglueckt", "notfall.helfer_brechen_auf" => "danach.helfer_brechen_auf", "notfall.freiwillige_kommen" => "danach.freiwillige_kommen", "notfall.bergrettung_kommt" => "danach.bergrettung_kommt", _ => null,
                };
                if (d.Kennung == "berg.vermisst") { var o = Wartende(g).FirstOrDefault(m => !g.Leute.Contains(m)); l.Add(o is not null ? new("danach.vermisst_partner", d.Tag, o.Nummer) : new(g.Bescheid != false ? "danach.vermisst_angesagt" : "danach.vermisst_zuhause", d.Tag)); continue; }
                if (d.Kennung == "berg.suche_nichts") { if (d.Tag != tag || nichts == 0) nichts++; tag = d.Tag; continue; }
                if (was is null || Trupp(was) && !schon.Add(was + d.Tag.DayNumber) || !Trupp(was) && !schon.Add(was)) continue; Nichts(); letztes = l.Count; l.Add(new(was, d.Tag, fremd));
            }
            Nichts(); if (zeuge is not null) { var v = Verlauf.Vorfaelle.LastOrDefault(x => x.Kletterer == wer && x.Art == Vorfallart.Tot); l.Insert(0, new("danach.zeuge", v?.Tag ?? DateOnly.FromDateTime(g.Jetzt), zeuge.Nummer)); } else if (g.Not is { Gemeldet: { } wann }) l.Insert(0, new("danach.gemeldet", DateOnly.FromDateTime(wann)));
        }
    }
}
