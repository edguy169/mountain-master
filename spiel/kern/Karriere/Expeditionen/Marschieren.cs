using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Expeditionen
{
    // Anmarsch und Rückmarsch der Expedition des Spielers (P74, P171, P184)
    public sealed partial class Expeditionsthema
    {
        private void VerbindeMarsch() => Auf<FerneTourVorbei>(m => { if (m.HochtraegerTot > 0) FuerDieFamilien(m.Fahrt, m.HochtraegerTot); });

        /// <summary>Der Weg zum Basislager in der Form, die der Marsch braucht. Nichts, wenn der Berg an der Straße liegt.</summary>
        internal Marschweg? Marschweg(string ziel) { var a = K.Zeit.Anmarsch(ziel, K.Heute.Year); return a.Gehtage < 1 ? null : new Marschweg(a.Basislager, a.Start, a.StartHoehe, a.Hoehe, a.Gehtage * AnmarschMal(ziel, K.Heute), K.Zeit.Sicherheit(ziel, K.Heute) >= Unsicherheit.Unsicher, a.Tier); }
        /// <summary>So viele Leute essen auf dem Anmarsch und lassen ihr Gepäck tragen.</summary>
        internal int Koepfe(Fahrt f) => f.Leute.Count(K.Bestand.Lebt) + (_exp.TryGetValue(f.Nr, out var x) ? x.Unten.Count(u => u.Wer != f.Leiter) + x.Plan.HochtraegerZahl : 0);

        /// <summary>Der Marsch ist vorbei. Wer den Trägern unterwegs mehr zahlen musste als geplant, legt es zusammen.</summary>
        internal void MarschVorbei(Fahrt f, Marsch m, double geplant)
        {
            int mehr = (int)Math.Round(m.DoppelterLohn * (m.Lohn / Math.Max(1, m.TagNr + m.DoppelterLohn))); if (mehr <= 0) return; var da = f.Leute.Where(K.Bestand.Lebt).ToArray(); if (da.Length == 0) return; foreach (int w in da) K.Geld.Muss(w, (int)Math.Ceiling(mehr / (double)da.Length), Zahlgrund.Traeger); if (da.Contains(K.Spieler)) Sage(Text("traeger_mehr", ("m", mehr)), 0);
        }

        /// <summary>
        /// Stirbt ein Hochträger, bekommt seine Familie Geld, das ist Pflicht (§ 61.5.5d). ANNAHME: Von einer fernen Tour weiß man nur, wie viele es waren. Gezahlt wird deshalb der Schnitt der Stufen, die dabei waren. Zahlt ein Geber die Expedition, zahlt er auch das, sonst legen alle zusammen, die überlebt haben.
        /// </summary>
        private void FuerDieFamilien(Fahrt f, int tote)
        {
            var h = Von(f.Nr)?.Hochtraeger; double je = h is null || h.Sum() == 0 ? K.Kern.Hochtraegerregeln.FuerDieFamilie(Hochtraegerstufe.Solide) : h.Select((n, i) => n * K.Kern.Hochtraegerregeln.FuerDieFamilie((Hochtraegerstufe)i)).Sum() / h.Sum(); ZahltFamilien(f, (int)Math.Round(je * tote), tote);
        }
        internal void ZahltFamilien(Fahrt f, int m, int tote)
        {
            if (m <= 0) return; if (_exp.TryGetValue(f.Nr, out var x) && x.Geber.Length > 0) { if (K.Geld.GeberGibt(x.Geber, m)) return; } var da = f.Leute.Where(w => K.Bestand.Lebt(w) && Abgemacht(f.Nr, w)?.Geld is not (Beitragsart.Eingeladen or Beitragsart.Pro)).ToArray(); if (da.Length == 0) da = f.Leute.Where(K.Bestand.Lebt).ToArray(); foreach (int w in da) K.Geld.Muss(w, (int)Math.Ceiling(m / (double)da.Length), Zahlgrund.Traeger); if (da.Contains(K.Spieler)) Sage(Text(tote == 1 ? "familie_eins" : "familien", ("tote", tote), ("m", (int)Math.Ceiling(m / (double)da.Length))), 0);
        }

        private void SchreibeMarsch(JsonObject teil) { }
        private void LiesMarsch(JsonObject teil) { }
    }
}

namespace MountainMaster.Kern
{
    public sealed partial class Spielkern
    {
        private Expeditionsthemazugang? Zugang => Karrierewelt is { SpielerAmBerg: { Art: Fahrtart.Expedition } f } k && k.Expeditionen is Karriere.Expeditionen.Expeditionsthema t ? new(k, f, t) : null;
        private sealed record Expeditionsthemazugang(Karrierewelt K, Fahrt F, Karriere.Expeditionen.Expeditionsthema T);

        /// <summary>
        /// Nach <see cref="KarriereBetrittBerg"/>: Die Expedition des Spielers geht los, so aufgestellt, wie es geplant ist, mit Trägern, Tieren und Essen für alle. Danach <see cref="KarriereMarschTag"/>, bis sie da sind, und dann
        /// <see cref="BeginneNachAnmarsch"/>. null, wenn man bis ans Basislager fahren kann.
        /// </summary>
        public Marsch? KarriereAnmarsch(double? basishoehe = null)
        {
            if (Zugang is not { } z || z.T.Marschweg(z.F.Ziel) is not { } weg) return null;
            // Das Basislager ist dort, wo auf der Karte die Route beginnt. Sonst stand am Ende des Anmarschs eine andere Höhe als im Lager (WM-FUNDE, S F43)
            weg = weg with { Hoehe = basishoehe ?? weg.Hoehe }; var leute = z.F.Leute.Where(z.K.Bestand.Lebt).Select(w => Mitmarschierer(z.K, w)).ToArray(); int leiter = z.K.Bestand.Lebt(z.F.Leiter) ? z.F.Leiter : leute[0].Nummer, koepfe = z.T.Koepfe(z.F); var plan = z.T.Von(z.F.Nr); var kolonne = Marschregeln.Kolonne(Marschregeln.KgJeKopf * koepfe, weg.Tier, plan?.Tiere);
            return BeginneAnmarsch(weg, leute, leiter, z.K.Heute, kolonne.Traeger, koepfe * (z.F.BergBis.DayNumber - z.F.BergAb.DayNumber + 1), plan?.Ruhetage, kolonne.Tiere);
        }
        private Mitglied Mitmarschierer(Karrierewelt k, int wer)
        {
            var m = Mitglied(wer, AusstattungAusDerWelt(wer) ?? Bewegung.Ausstattung.Neueste(Welt!.Jahr), 6); return wer == k.Spieler ? new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Gemuet = m.Gemuet, Spieler = true } : m;
        }
        /// <summary>Ein Tag auf dem Anmarsch oder Rückmarsch. Die Welt geht mit, und was unterwegs passiert, steht in <see cref="Marsch"/>.</summary>
        public void KarriereMarschTag(Marschtag? wahl = null) { MarschTag(wahl); KarriereFolgtDemBerg(); }
        /// <summary>Alle sind unten: Es geht zurück zur Straße. Danach <see cref="KarriereMarschTag"/>, bis sie da sind, und dann <see cref="KarriereVomRueckmarsch"/>. null ohne Rückmarsch, auch wenn der Spieler allein heimfährt und die anderen noch am Berg sind.</summary>
        public Marsch? KarriereRueckmarsch() => Zugang is { } z && Expedition is { Stand: not Leiten.Expeditionsstand.Laeuft } x && x.Da.All(l => l.Wo == 0) && x.Leute.Any(l => l.M.Spieler && (l.Da || l.M.Lebt && !l.Heim && l.Vermisst is null && l.KommtAm is not null)) && z.T.Marschweg(z.F.Ziel) is { } weg ? BeginneRueckmarsch(weg with { Hoehe = x.Lager[0].Hoehe }) : null;
        /// <summary>Sie sind wieder an der Straße, die Expedition ist zu Ende.</summary>
        public void KarriereVomRueckmarsch(Bergergebnis ergebnis) { if (Zugang is { } z && Marsch is { } m) z.K.Verteiler.Schritt(() => z.T.MarschVorbei(z.F, m, 0)); BeendeMarsch(); KarriereVomBerg(ergebnis); }
        /// <summary>Sie sind im Basislager. Was die Träger unterwegs mehr bekommen haben, wird jetzt bezahlt. Rufen, bevor <see cref="BeginneNachAnmarsch"/> den Marsch abräumt.</summary>
        public void KarriereImBasislager() { if (Zugang is { } z && Marsch is { Angekommen: true } m) z.K.Verteiler.Schritt(() => z.T.MarschVorbei(z.F, m, 0)); }
    }
}
