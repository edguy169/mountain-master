namespace MountainMaster.Kern.Karriere.Beziehungen;

// Warum etwas gerade nicht geht, damit es vor dem Drücken dasteht (WM-SEITEN Teil C, Regel 9). Nur Fragen, hier ändert sich nichts.
// Die Bedingungen sind dieselben wie bei FragtMentor, FragtNachTreffen, Entschuldige, Frage und FahrtZusammenWeg, eine Prüfung vergleicht beide
public sealed partial class Beziehungsthema
{
    private static TextRef Weil(string grund, params (string, object)[] werte) => TextRef.Von("karriere_beziehungen.geht_nicht_" + grund, werte);

    public TextRef? Hindernis(Bitte was, int wen)
    {
        int ich = K.Spieler; var wer = ("wer", (object)Name(wen)); if (!K.SpielerLebt) return Weil("vorbei"); if (!Lebt(wen)) return Weil("tot", wer);
        switch (was)
        {
            case Bitte.Mentor:
                if (_probe != 0) return Weil("probetour"); if (IstMentor(wen, ich)) return Weil("ist_mentor", wer); if (Mentoren(ich).Count > 0 && K.Bestand.Alter(ich) >= Beziehungsdaten.MentorBisAlter) return Weil("hat_mentor");
                return !K.Leute.KannKlettern(ich) ? Weil("nicht_gesund") : !Erreicht(ich, wen) ? Weil("fremd", wer) : null;
            case Bitte.Lehren:
                if (IstMentor(ich, wen)) return Weil("ist_schuetzling", wer); if ((FindePaar(ich, wen)?.Touren ?? 0) == 0) return Weil("keine_tour", wer); if (Schuetzlinge(ich).Count >= SchuelerHoechstens(ich)) return Weil("lehrt_schon"); if (!Sucht(wen)) return Weil("sucht_keinen", wer);
                return Wer(wen).Geburtstag.DayNumber - Wer(ich).Geburtstag.DayNumber < D.Mentorpass.Aelter * Jahr ? Weil("nicht_aelter", wer, ("jahre", D.Mentorpass.Aelter)) : !WuerdeMentorOhneTyp(ich, wen) ? Weil("nicht_besser", wer) : null;
            case Bitte.Treffen:
                if (!Ich.Allein) return Weil("vergeben"); if (Z.Schwarm != 0) return Weil("trifft_schon", ("wer", Name(Z.Schwarm))); if (K.Bestand.Alter(wen) < 18 || K.Bestand.Alter(ich) < 18) return Weil("zu_jung"); if (FindePaar(ich, wen) is { Familie: true }) return Weil("familie");
                return Stufe(ich, wen) < Freundschaft.Freund ? Weil("nur_bekannt", wer) : Z.Nein.TryGetValue(wen, out int am) && Tag - am < D.Treffen.NachMonaten * 30.44 ? Weil("schon_nein", wer) : null;
            case Bitte.Entschuldigen:
                return !Kennt(wen, ich) ? Weil("fremd", wer) : _abgelehnt.TryGetValue((ich, wen), out int ab) && Tag - ab < D.Entschuldigung.WiederNach ? Weil("will_nicht_reden", wer, ("tag", Datum(ab + D.Entschuldigung.WiederNach))) : null;
            default: return !Kennt(ich, wen) ? Weil("fremd", wer) : null;
        }
    }

    public TextRef? Hindernis(Privatfrage was)
    {
        if (!K.SpielerLebt) return Weil("vorbei"); if (!HabPartner) return Weil("allein"); int ich = K.Spieler; var l = Ich; var wer = ("wer", (object)Name(Er));
        switch (was)
        {
            case Privatfrage.Zusammenziehen: return l.WohntMit ? Weil("wohnt_schon") : Tag - l.Seit < D.Heirat.MonateZusammen * 30.44 ? Weil("zu_frueh_zusammen", ("monate", (int)D.Heirat.MonateZusammen)) : Z.NeinZusammen > 1 && Tag - Z.NeinZusammen < 365 ? Weil("erst_in_einem_jahr", wer) : null;
            case Privatfrage.Heiraten: return l.Heirat > 0 ? Weil("verheiratet") : null;
            case Privatfrage.WirWollenEinKind: return !KannKinder || D.SchwangerImMonat(K.Bestand.Alter(Mutter)) <= 0 ? Weil("kein_kind") : !l.HatPartner ? Weil("erst_zusammenziehen") : null;
            case Privatfrage.MutterArbeitetWieder or Privatfrage.VaterBleibtZuhause or Privatfrage.MutterBleibtZuhause: return Kinder(ich) == 0 || !KannKinder ? Weil("ohne_kinder") : _leben[Mutter].Pause > Tag ? Weil("babypause", ("tag", Datum(_leben[Mutter].Pause))) : Juengstes(l) >= D.Mutterlohn.VollAb ? Weil("kind_gross") : null;
            default: return null;
        }
    }

    public TextRef? HindernisUrlaub(DateOnly von, int tage, bool mitKindern)
    {
        if (!K.SpielerLebt) return Weil("vorbei"); if (!HabPartner) return Weil("allein"); int ich = K.Spieler; var bis = von.AddDays(tage - 1); if (Z.UrlaubBis > Tag) return Weil("urlaub_geplant"); if (von < K.Heute || tage < 1) return Weil("vorbei");
        if (!K.Fahrten.Frei(ich, von, bis.AddDays(1))) return Weil("du_unterwegs"); if (!K.Fahrten.Frei(Er, von, bis.AddDays(1))) return Weil("er_unterwegs", ("wer", Name(Er))); if (!K.Geld.Urlaub(ich, von, bis).Geht) return Weil("kein_urlaub");
        int kosten = Urlaubskosten(tage, mitKindern); return K.Geld.Konto(ich) < kosten ? Weil("kein_geld", ("betrag", kosten)) : null;
    }
    /// <summary>Ohne einen Berg als Ziel, dort kämen die Kosten der Reise dazu.</summary>
    public int Urlaubskosten(int tage, bool mitKindern) => (int)Math.Round(tage * D.Urlaub.JeTag * (2 + (mitKindern ? Kinder(K.Spieler) : 0) * D.Urlaub.Kind));
}
