namespace MountainMaster.Kern;

// Was andere vom Körper wissen wollen, vor allem die Bewegung (S3a). Fragen ändert nie etwas.
public sealed partial class Koerper
{
    /// <summary>
    /// So viele Punkte ist er bei dieser Fähigkeit gerade schlechter, durch Verletzung, Krankheit, Kälte, Hunger, Durst und bleibende Schäden.
    /// Immer 0 oder größer. <paramref name="feldwert"/> ist die Schwierigkeit der Stelle, denn Dauerschäden bei Fels und Eis zählen erst ab 5 (P121).
    /// </summary>
    public double Abzug(Faehigkeit f, double feldwert = 10) => Regeln.Abzug(this, f, feldwert);

    /// <summary>Was von der Fähigkeit gerade übrig ist, nie unter 0. Damit wird gerechnet, für Chance und Tempo.</summary>
    public double Koennen(Faehigkeit f, double feldwert) => Math.Max(0, Wer[f] - Abzug(f, feldwert));

    /// <summary>Dasselbe ohne bestimmte Stelle. Bei Fels und Eis gilt dann, was er dort kann, wo er gerade noch klettert.</summary>
    public double Koennen(Faehigkeit f) => Koennen(f, f is Faehigkeit.Fels or Faehigkeit.Eis ? Wer[f] : 10);

    /// <summary>
    /// So viele Punkte gehen beim Klettern zusätzlich von der Summe ab, aus Energie, Höhe, fehlender Anpassung und Verfassung.
    /// Immer 0 oder größer. Nicht dabei ist, was in <see cref="Abzug"/> steckt, und nicht dabei sind Wetter, Dunkelheit, Last und klamme Finger.
    /// </summary>
    public double Stellenabzug(double hoehe) => Regeln.Stellenabzug(this, hoehe, Flasche);

    /// <summary>
    /// Kann er gehen, und wievielmal so lang braucht er durch Verletzung und Verfassung (P322)? Höhe, Last und das Doppelte beim Stützen sind nicht dabei.
    /// </summary>
    public Fortkommen Gehen => Regeln.Fortkommen(this, false);

    /// <summary>Dasselbe beim Klettern ab Wert 3.</summary>
    public Fortkommen Klettern => Regeln.Fortkommen(this, true);

    /// <summary>Abseilen geht auch mit kaputtem Bein, aber nicht mit kaputter Hand oder benommen (P322).</summary>
    public bool KannAbseilen => Regeln.KannAbseilen(this);

    /// <summary>Alles, was ihm gerade fehlt, mit der Stufe von jetzt. Auch Kälte, Höhenkrankheit, Hunger, Durst und Hitze.</summary>
    public Stufe Wie(Zustandsart z) => Regeln.StufeVon(this, z);

    /// <summary>Benommene brauchen eine Stütze, klettern nicht und entscheiden nicht mit.</summary>
    public bool Benommen => Regeln.Benommen(this);
    /// <summary>Kaum Ansprechbare gehen gar nicht mehr. Dazu gehört, wer keine Energie mehr hat und dabei auskühlt.</summary>
    public bool KaumAnsprechbar => Regeln.KaumAnsprechbar(this);
    /// <summary>Zählt seine Stimme bei Entscheidungen?</summary>
    public bool EntscheidetMit => !Tot && !Benommen && !KaumAnsprechbar;
    /// <summary>Jeder mit Ödem, schwerer Unterkühlung oder einer Verletzung ab schwer will sofort hinunter (P322).</summary>
    public bool WillSofortHinunter => Regeln.WillHinunter(this);
    /// <summary>
    /// Wievielmal so oft er nachts eine Gefahr merkt, zum Beispiel einen Hang, der abgeht, oder ein Zelt, das nachgibt. Leichter Schlaf 1,2-mal, tiefer 0,78-mal (P15).
    /// Am Tag zählt es nicht.
    /// </summary>
    public double MerktNachtsGefahrMal => Merkmale.MerktGefahr;
    /// <summary>Chance, dass er nachts rechtzeitig aufwacht, wenn ein Hang abgeht oder das Zelt nachgibt: 50 %, mit leichtem Schlaf 60 %, mit tiefem 39 %.</summary>
    public double WachtRechtzeitigAuf => Math.Min(1, Regeln.RechtzeitigWach * MerktNachtsGefahrMal);
    /// <summary>So schwer verletzt, dass es wehtut, und er muss noch selbst gehen (P121).</summary>
    public bool BrauchtSchmerztablette(Stufe ab) { if (Gehen.Kann != Kann.Selbst) return false; foreach (var l in _leiden) if (l.Stufe >= ab && Koerperregeln.IstVerletzung(l.Art)) return true; return false; }
    /// <summary>Hände oder Füße taub. Dann fällt nach einem Fehlversuch öfter etwas herunter.</summary>
    public bool TaubeHaende => FrostHaende >= Regeln.TaubAb;
    public bool TaubeFuesse => FrostFuesse >= Regeln.TaubAb;
}
