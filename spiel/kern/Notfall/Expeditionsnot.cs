using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Notfall
{
    /// <summary>
    /// Wer in den Lagern der eigenen Expedition ist und helfen oder suchen könnte (P178). Eine überfällige Gruppe suchen damit die Leute aus den Lagern.
    /// </summary>
    public sealed class Lagerhelfer : INotfallhelfer
    {
        private readonly Func<Expedition?> _x; private readonly Func<Expeditionskarte?> _karte;
        public Lagerhelfer(Func<Expedition?> expedition, Func<Expeditionskarte?> karte) { _x = expedition; _karte = karte; }
        public bool HatFunk => _x()?.Funk ?? false;
        public Mitglied? Finde(int nummer) => _x()?.Leute.FirstOrDefault(l => l.Nummer == nummer)?.M;

        /// <summary>ANNAHME: Wer müde (unter 45), krank oder mittel verletzt ist, wird nicht gefragt. Sie gehen im Hellen los und höchstens zehn Stunden am Tag.</summary>
        public IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe g, DateTime jetzt)
        {
            if (_x() is not { } x || _karte() is not { } k) yield break; int von = -1; for (int i = 0; i < k.Lager.Length; i++) if (k.Feld(i) == g.Auf.Stellen[0].FeldVon) { von = i; break; } if (von < 0) yield break;
            double anteil = g.Auf.Stellen.Count == 0 ? 0 : g.Abwaerts ? 1 - (double)g.Stelle / g.Weg.Stellen.Count : (double)g.Stelle / g.Auf.Stellen.Count; var tag = DateOnly.FromDateTime(jetzt); var unterwegs = tour.Gruppen.SelectMany(y => y.Leute).Select(m => m.Nummer).ToHashSet(); var (hell, dunkel) = tour.V.Hell(jetzt); var los = jetzt < hell ? hell : jetzt > dunkel.AddHours(-3) ? tour.V.Hell(jetzt.AddDays(1)).Von : jetzt;
            foreach (var lager in x.Da.Where(l => !unterwegs.Contains(l.Nummer) && Taugt(l)).GroupBy(l => l.Wo).OrderBy(l => Math.Abs(l.Key - von)))
            {
                double h = 0; for (int i = lager.Key; i < von; i++) h += k.Etappe(i, tag, false).Stunden; for (int i = von + 1; i < lager.Key; i++) h += k.Etappe(i, tag, false).StundenHinunter; var hier = k.Etappe(von, tag, false); h += lager.Key <= von ? hier.Stunden * anteil : hier.StundenHinunter * (1 - anteil);
                yield return new(lager.Select(l => l.M).ToArray(), los.AddHours(h + 14 * Math.Floor(h / 10)));
            }
        }
        internal static bool Taugt(Expeditionsteilnehmer l) => l.M.Koerper.Energie >= 45 && l.M.Koerper.Gehen.Kann == Kann.Selbst && l.M.Koerper.EntscheidetMit && l.M.Koerper.Hoehenkrankheit < 46 && Koerperregeln.Schlimmste(l.M.Koerper) < Stufe.Mittel;
    }
}

namespace MountainMaster.Kern
{
    public sealed partial class Spielkern
    {
        /// <summary>Wer in einem Lager liegt und nicht mehr gehen kann, und wann der Hubschrauber frühestens kommt.</summary>
        private readonly Dictionary<int, DateOnly> _lagernot = new();
        public IReadOnlyDictionary<int, DateOnly> Lagernot => _lagernot;
        /// <summary>So viele Stunden haben sie ihn schon Richtung nächstes Lager getragen.</summary>
        private readonly Dictionary<int, double> _getragen = new();

        /// <summary>
        /// Ein Tag der Expedition mit allem, was zum Notfall gehört: wer aus den Lagern half, hat heute keine andere Arbeit, wer geholt wurde, ist nicht mehr da, und wer in einem Lager nicht mehr gehen kann, wird hinuntergetragen oder geholt (P72, P178).
        /// Sonst dasselbe wie <see cref="RechneTag"/>.
        /// </summary>
        public void RechneTagMitNotfall(IReadOnlyList<Tagesauftrag>? auftraege = null)
        {
            var x = Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"); Lernbuch?.Morgens(x); var liste = (auftraege ?? x.Vorschlag()).ToList(); var geholt = new List<int>();
            if (_etappe is { Fertig: true } t && _etappenauftrag is { } mein)
            {
                geholt.AddRange(t.Gruppen.Where(g => g.Stand == Gruppenstand.Gerettet).SelectMany(g => g.Lebende).Select(m => m.Nummer)); foreach (int nr in t.Gruppen.SelectMany(g => g.Leute).Select(m => m.Nummer))
                { int i = liste.FindIndex(a => a.Wer == nr); if (i >= 0 && !(liste[i].Was == mein.Was && liste[i].Von == mein.Von && liste[i].Nach == mein.Nach && liste[i].Gruppe == mein.Gruppe)) liste[i] = liste[i] with { Was = Tagwerk.Ruhen, Nach = liste[i].Von, Gruppe = 0 }; }
            }
            BringeAusDenLagern(x, liste, geholt); var vorher = x.Da.Select(l => l.Nummer).ToHashSet(); RechneTag(liste); Lernbuch?.Abends(x);
            foreach (int nr in geholt) if (x.Leute.FirstOrDefault(l => l.Nummer == nr) is { M.Lebt: true } l) l.Heim = true; if (geholt.Count > 0) x.NachAbholung();
            // Wer liegt und im Basislager ankam, wird von dort geholt, wo ein Hubschrauber hinkommt (P151, Beispiel Everest 1980)
            var d = Rettungsdienst; foreach (var l in x.Leute) if (vorher.Contains(l.Nummer) && l.Heim && l.M.Lebt && !geholt.Contains(l.Nummer) && l.M.Koerper.Gehen.Kann != Kann.Selbst && d.Hubschrauber && x.Lager[0].Hoehe <= d.HubschrauberBisM) Einsaetze.Add(new(x.Heute, d.Region, d.Stufe, 1, d.Kosten(1), new[] { l.Nummer }, true, 0));
            foreach (int nr in _lagernot.Keys.ToArray()) if (x.Leute.FirstOrDefault(l => l.Nummer == nr) is not { Da: true, Wo: > 0 } l || l.M.Koerper.Gehen.Kann == Kann.Selbst) _lagernot.Remove(nr); foreach (int nr in _getragen.Keys.ToArray()) if (x.Leute.FirstOrDefault(l => l.Nummer == nr) is not { Da: true, Wo: > 0 }) _getragen.Remove(nr);
        }

        /// <summary>Wie viele es braucht, jemanden von diesem Lager ins nächste darunter zu bringen, und wie lange es dauert.</summary>
        public Transport? BisInsLagerDarunter(int lager, bool hilftMit)
        {
            var k = _expeditionskarte ?? throw new InvalidOperationException("Es läuft keine Expedition"); int n = k.Hinunter.Stellen.Count, helfer = 0; double h = 0; var tag = Expedition!.Heute;
            for (int i = n - k.Lager[lager]; i < n - k.Lager[lager - 1]; i++) { var st = k.Hinunter.Stellen[i]; if (Notfallregeln.Bringe(Notfallregeln.Gelaendeart(Unterwegs, st, tag), Gelaende!.Z[st.FeldVon], st.Hoehenmeter, st.Minuten / 60, hilftMit) is not { } t) return null; helfer = Math.Max(helfer, t.Helfer); h += t.Stunden; }
            return new(helfer, h);
        }

        private void BringeAusDenLagern(Expedition x, List<Tagesauftrag> liste, List<int> geholt)
        {
            var d = Rettungsdienst; int gruppe = 7000; var vergeben = new HashSet<int>(); void Setze(Expeditionsteilnehmer l, Tagwerk was, int nach, int gr) { liste.RemoveAll(a => a.Wer == l.Nummer); liste.Add(new(l.Nummer, was, l.Wo, nach, gr)); vergeben.Add(l.Nummer); } var imWeg = _etappe?.Gruppen.SelectMany(g => g.Leute).Select(m => m.Nummer).ToHashSet() ?? new();
            foreach (var l in x.Da.Where(l => l.Wo > 0 && !imWeg.Contains(l.Nummer) && (l.M.Hilflos || l.M.Koerper.Gehen.Kann == Kann.GehtNicht)).OrderByDescending(l => l.Wo).ToArray())
            {
                double hoehe = x.Lager[l.Wo].Hoehe; bool mit = l.M.Koerper.EntscheidetMit && Koerperregeln.Schlimmste(l.M.Koerper) < Stufe.SehrSchwer; var t = BisInsLagerDarunter(l.Wo, mit); gruppe++;
                // Ein Hubschrauber, der bis hierher kommt, fliegt nur bei gutem Wetter
                if (_lagernot.TryGetValue(l.Nummer, out var ab) && x.Heute >= ab && x.Berg.Wetter(x.Heute) == Phase.Gut && Notfallregeln.KannHolen(d, hoehe, Gelaende!.Steil[x.Lager[l.Wo].Feld]))
                { x.Ereignisse.Add(Bergereignis.Neu("berg.rettung_da", x.Heute, 10, x.Lager[l.Wo].Feld).Mit(("womit", "hubschrauber"))); x.Ereignisse.Add(Bergereignis.Neu("berg.gerettet", x.Heute, 10.5, x.Lager[l.Wo].Feld, new[] { l.Nummer }).Mit(("womit", "hubschrauber"))); geholt.Add(l.Nummer); Setze(l, Tagwerk.Ruhen, l.Wo, 0); Einsaetze.Add(new(x.Heute, d.Region, d.Stufe, 1, d.Kosten(1), new[] { l.Nummer }, true, 0)); continue; }
                var b = x.Berg.Etappe(l.Wo - 1, x.Heute, false); var wetter = x.Berg.Wetter(x.Heute) switch { Phase.Gut => Bergwetter.Gut, Phase.Schlecht => Bergwetter.Schnee, _ => Bergwetter.Sturm }; double haelt = Koerperregeln.HaeltNochTage(l.M.Koerper, hoehe, Kaelteort.Zelt, x.Lager[l.Wo].Rationen / Math.Max(1, x.Da.Count(o => o.Wo == l.Wo))), tage = t is { } tr ? tr.Stunden / Notfallregeln.StundenAmTag : 99; var aussicht = Entscheidung.Aussicht(haelt, tage);
                bool Traut(Expeditionsteilnehmer o) { var p = x.Jetzt(o); return Entscheidung.Gefahr(p, new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Chance = b.Chance, Wetter = wetter, Rueckweg = 2 }) <= Entscheidung.GrenzeRettung(p, o.M.Naehe(l.Nummer), o.M.Ziel, aussicht == HilfeAussicht.Keine ? HilfeAussicht.Gering : aussicht); }
                var hier = x.Da.Where(o => o != l && o.Wo == l.Wo && !vergeben.Contains(o.Nummer) && !imWeg.Contains(o.Nummer) && o.M.Koerper.Energie >= Notfallregeln.HelferEnergieAb && o.M.Koerper.Gehen.Kann == Kann.Selbst && !(o.M.Spieler)).Where(Traut).OrderByDescending(o => o.M.Naehe(l.Nummer)).ThenByDescending(o => o.M.Koerper.Energie).ToList();
                if (t is { } tra && hier.Count >= tra.Helfer && x.Berg.Wetter(x.Heute) != Phase.Sturm) {
                    // Dauert es länger als einen Tag, sind sie so lange damit beschäftigt und kommen erst am letzten an. ANNAHME: Dazwischen zählen sie noch zum oberen Lager
                    var mitgehen = hier.Take(tra.Helfer).ToArray(); double schon = _getragen.GetValueOrDefault(l.Nummer) + Notfallregeln.StundenAmTag; bool da = schon >= tra.Stunden - 1e-9; if (da) _getragen.Remove(l.Nummer); else _getragen[l.Nummer] = schon;
                    Setze(l, da ? Tagwerk.Hinunter : Tagwerk.Ruhen, da ? l.Wo - 1 : l.Wo, da ? gruppe : 0); foreach (var o in mitgehen) Setze(o, da ? Tagwerk.Hinunter : Tagwerk.Ruhen, da ? l.Wo - 1 : l.Wo, da ? gruppe : 0); if (schon > Notfallregeln.StundenAmTag + 1e-9) continue; x.Ereignisse.Add(Bergereignis.Neu("berg.wird_getragen", x.Heute, 8, x.Lager[l.Wo].Feld, new[] { l.Nummer }).Mit(("zu_lager", da ? l.Wo - 1 : l.Wo), ("leute", mitgehen.Count()))); continue; }
                // Es sind zu wenige: Aus dem Lager darunter kommen welche herauf, und Hilfe wird gerufen
                Setze(l, Tagwerk.Ruhen, l.Wo, 0); foreach (var o in hier) Setze(o, Tagwerk.Ruhen, o.Wo, 0); int fehlt = (t?.Helfer ?? 0) - hier.Count; if (t is not null && fehlt > 0 && x.Berg.Wetter(x.Heute) != Phase.Sturm && aussicht != HilfeAussicht.Keine)
                { var unten = x.Da.Where(o => o.Wo == l.Wo - 1 && !vergeben.Contains(o.Nummer) && !imWeg.Contains(o.Nummer) && Lagerhelfer.Taugt(o) && !o.M.Spieler).Where(Traut).OrderByDescending(o => o.M.Koerper.Energie).Take(fehlt).ToArray(); if (unten.Length >= 2) { gruppe++; foreach (var o in unten) Setze(o, Tagwerk.ZumLager, l.Wo, gruppe); } }
                if (!_lagernot.ContainsKey(l.Nummer) && d.Hubschrauber) { double melden = Leiterregeln.Krise.MeldungTage(x.Funk || Notfallregeln.Telefon(d), Notfallregeln.Telefon(d) ? 0 : x.Gehtage) + (d.Stufe == Rettungsstufe.Selten ? Wuerfel.Uniform(Notfallregeln.SeltenTage.Von, Notfallregeln.SeltenTage.Bis) : 0); _lagernot[l.Nummer] = DateOnly.FromDateTime(Unterwegs.HubschrauberFrei(x.Heute.AddDays((int)Math.Ceiling(melden)).ToDateTime(TimeOnly.MinValue), x.Heute.ToDateTime(new TimeOnly(9, 0)), Wuerfel).AddHours(23.9)); x.Ereignisse.Add(Bergereignis.Neu("berg.hilfe_gerufen", x.Heute, 9, x.Lager[l.Wo].Feld, new[] { x.Leiter }).Mit(("womit", x.Funk ? "funk" : Notfallregeln.Telefon(d) ? "telefon" : "bote"), ("wer_kommt", "hubschrauber"), ("fuer", l.Nummer))); }
            }
        }

        private JsonNode SpeichereLagernot() => new JsonArray(new JsonArray(_lagernot.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value.DayNumber)).ToArray()), new JsonArray(_getragen.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value)).ToArray()));
        private void LadeLagernot(JsonArray? a) { if (a is not { Count: 2 }) return; foreach (var x in a[0]!.AsArray()) _lagernot[x![0]!.GetValue<int>()] = DateOnly.FromDayNumber(x[1]!.GetValue<int>()); foreach (var x in a[1]!.AsArray()) _getragen[x![0]!.GetValue<int>()] = x[1]!.GetValue<double>(); }
    }
}
