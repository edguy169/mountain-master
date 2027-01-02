namespace MountainMaster.Kern.Karriere.Planung;

// Was sich an einer Fahrt des Spielers ändert, erfährt er, egal, welcher Teil des Spiels es geändert hat. Was er selbst Woche für Woche schiebt, steht nicht jedes Mal da (REDWM 17, 18, 22, 27)
public sealed partial class Planungsthema
{
    private void VerbindeMeldungen()
    {
        // Wer mitfahren wollte oder selbst leitet, erfährt, dass es an einem anderen Tag losgeht (P247)
        Auf<FahrtVerschoben>(m => { if (Betrifft(m.Fahrt) && (m.Fahrt.Leiter != K.Spieler || Math.Abs(Tag(m.Fahrt.Abreise) - Tag(m.Alt)) > 31)) K.Beziehungen.Notiere(Mitspieler(m.Fahrt.Leiter), Planungstexte.Von(m, K.Regeln.Berge[m.Fahrt.Ziel].Name)); });
        Auf<FahrtGeplatzt>(m =>
        {
            var f = m.Fahrt; K.Fragen.FahrtWeg(f.Nr); if (!Betrifft(f) || f.Leiter == K.Spieler && m.Grund == Platzgrund.Abgesagt) return;
            bool ich = f.Leiter == K.Spieler; string? was = m.Grund switch { Platzgrund.ZuWenigLeute or Platzgrund.NiemandDa => "leute", Platzgrund.KeineGenehmigung => "genehmigung", Platzgrund.KeinGeld => ich ? "geld_ich" : "geld", Platzgrund.Abgesagt => "abgesagt", Platzgrund.KeinPlan => "kein_plan", _ => null };
            if (was is not null) Wichtig(f.Leiter, "karriere_planung.platzt_" + was, f);      // nach einem Beben sagen es die Expeditionen selbst
        });
        Auf<NichtDabei>(m =>
        {
            var f = m.Fahrt; if (m.Wer == K.Spieler) { K.Fragen.FahrtWeg(f.Nr); if (K.SpielerLebt && Wort(m.Grund) is { } ich && m.Grund != Ausfallgrund.Abgesagt) Wichtig(f.Leiter, (f.Leute.Count == 0 ? "karriere_planung.allein_nicht_" : "karriere_planung.ohne_dich_") + ich, f); return; }
            if (Betrifft(f) && Wort(m.Grund) is { } w) K.Beziehungen.Notiere(m.Wer, Satz("karriere_planung.faellt_aus_" + w, f, ("wer", K.Bestand[m.Wer].Name)));
        });
        // Ohne Bergführer darf man hier nicht los, also nehmen sie einen vor Ort, und das kostet (REDWM 49)
        Auf<FahrtGeplant>(m => { if (Betrifft(m.Fahrt) && K.Expeditionen.FuehrerFehlt(m.Fahrt.Ziel, m.Fahrt.Abreise, m.Fahrt.Leute)) K.Beziehungen.Notiere(0, Satz("karriere_planung.nur_mit_fuehrer", m.Fahrt, ("m", K.Geld.FuehrerVorOrt(m.Fahrt.Ziel, m.Fahrt.Abreise, Tag(m.Fahrt.BergBis) - Tag(m.Fahrt.BergAb) + 1)))); });
        Auf<LeiterWechsel>(m => { if (!Betrifft(m.Fahrt)) return; if (m.Fahrt.Leiter == K.Spieler) Wichtig(m.Alt, "karriere_planung.leiter_du", m.Fahrt, ("wer", K.Bestand[m.Alt].Name)); else Wichtig(m.Fahrt.Leiter, "karriere_planung.leiter_neu", m.Fahrt, ("wer", K.Bestand[m.Alt].Name), ("neu", K.Bestand[m.Fahrt.Leiter].Name)); });
        // In einer unsicheren Gegend (P76, P131)
        Auf<Zwischenfall>(m => { if (!Betrifft(m.Fahrt)) return; if (m.Art == Zwischenfallart.Festgehalten) return; string was = "karriere_planung.zwischenfall_" + m.Art.ToString().ToLowerInvariant(); if (K.Seiten.SpieltAmBerg) K.Beziehungen.Notiere(0, Satz(was, m.Fahrt)); else Wichtig(0, was, m.Fahrt); });      // am Berg zeigt es dort schon die Seite
        Auf<Freigekommen>(m => { if (Betrifft(m.Fahrt)) Wichtig(0, "karriere_planung.wieder_frei", m.Fahrt); });
        Auf<ZielErreicht>(m => { if (m.Wer == K.Spieler && K.SpielerLebt) K.Beziehungen.Notiere(0, TextRef.Von("karriere_planung.ziel_erreicht", ("ziel", T(Zielname(m.Ziel))))); });
    }

    private bool Betrifft(Fahrt f) => K.SpielerLebt && f.Leute.Contains(K.Spieler);
    private int Mitspieler(int wer) => wer == K.Spieler ? 0 : wer;
    /// <summary>Von einem Toten steht die Nachricht schon woanders.</summary>
    private static string? Wort(Ausfallgrund g) => g switch { Ausfallgrund.Verletzt => "gesund", Ausfallgrund.NochUnterwegs => "unterwegs", Ausfallgrund.KeinGeld => "geld", Ausfallgrund.DarfNicht => "darf_nicht", Ausfallgrund.Abgesagt => "abgesagt", _ => null };
    private TextRef Satz(string was, Fahrt f, params (string, object)[] dazu) => TextRef.Von(was, dazu.Concat(new (string, object)[] { ("ziel", K.Regeln.Berge[f.Ziel].Name), ("leiter", K.Bestand[f.Leiter].Name) }).ToArray());
    /// <summary>Steht im Tagebuch, und das Spiel hält an.</summary>
    private void Wichtig(int wer, string was, Fahrt f, params (string, object)[] dazu) { var t = Satz(was, f, dazu); K.Beziehungen.Notiere(Mitspieler(wer), t); K.Halte(Anhaltegrund.Termin, Mitspieler(wer), t); }

    /// <summary>Der Spieler hat jemanden gefragt und hört die Antwort, auch bei einer kleinen Tour (REDWM 22).</summary>
    private void SagtObErMitkommt(int leiter, int wer, string ziel, Mitkommer m)
    {
        if (!SelbstDran(leiter) || !K.SpielerLebt) return; string name = K.Bestand[wer].Name;
        K.Beziehungen.Notiere(wer, m.Ja ? TextRef.Von("karriere_expeditionen.kommt_mit", ("wer", name), ("ziel", K.Regeln.Berge[ziel].Name)) : TextRef.Von("karriere_expeditionen.kommt_nicht", ("wer", name), ("grund", T(Planungstexte.Nein(m.Nein)))));
    }
}
