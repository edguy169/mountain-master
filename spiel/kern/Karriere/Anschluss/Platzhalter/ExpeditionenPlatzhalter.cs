namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 5. Welche Länder wann zu sind, steht in daten/genehmigungen.json (P185). Sonst bekommt jeder jede Genehmigung, und wer eingeladen wird, fährt mit, wenn er kann.</summary>
public class ExpeditionenPlatzhalter : Thema, IExpeditionen
{
    public override string Kennung => "expeditionen";

    private readonly List<(string Land, int Von, int Bis, bool Zu, int Vorlauf)> _regeln = new();
    private static readonly HashSet<string> Sowjetunion = new(StringComparer.Ordinal) { "Russland", "Georgien", "Kasachstan", "Kirgistan", "Kirgisistan", "Tadschikistan", "Usbekistan", "Aserbaidschan", "Armenien", "Ukraine" };

    protected override void Verbinde()
    {
        foreach (var r in K.Regeln.Daten["genehmigungen"].GetProperty("laender").EnumerateArray())
            _regeln.Add((r.GetProperty("land").GetString()!, r.GetProperty("von").GetInt32(), r.GetProperty("bis").GetInt32(), r.GetProperty("art").GetString() == "zu",
                r.TryGetProperty("vorlauf_monate", out var v) && v.ValueKind == System.Text.Json.JsonValueKind.Number ? v.GetInt32() : 0));
        Faellig("expeditionen/entscheid", v => Melde(new GenehmigungEntschieden((int)v.Zahl, true)));
        Faellig("expeditionen/antwort", v => { if (v.Angabe == "ja" && K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f) K.Fahrten.Dazu(f, v.Wer); });
    }

    public virtual Genehmigungsauskunft Genehmigung(string ziel, DateOnly tag, int leute)
    {
        var b = K.Regeln.Berge[ziel];
        Genehmigungsauskunft? beste = null;
        foreach (string l in b.Laender)
        {
            string land = tag.Year < 1990 && Sowjetunion.Contains(l) ? "Sowjetunion" : l == "Kirgisistan" ? "Kirgistan" : l;
            // Steht der Berg auf einer Grenze, geht man von der leichteren Seite
            var a = new Genehmigungsauskunft(Genehmigungsstand.Unnoetig);
            foreach (var r in _regeln) if (r.Land == land && r.Von <= tag.Year && tag.Year <= r.Bis) a = new(r.Zu ? Genehmigungsstand.Gesperrt : Genehmigungsstand.Noetig, r.Vorlauf, 0, land);
            if (beste is null || a.Stand < beste.Stand) beste = a;
        }
        return beste ?? new(Genehmigungsstand.Unnoetig);
    }

    public virtual bool DarfLos(int fahrtNr) => true;
    public virtual string Verein(int wer) => "";
    public virtual bool Organisiert(int wer) => K.Fahrten.Von(wer).Any(f => f.Art == Fahrtart.Expedition && f.Leiter == wer);
    public virtual double Eingelagert(int wer, string ziel) => 0;
    public virtual void Beantrage(int fahrtNr) => Merke(K.Heute.AddDays(30), "expeditionen/entscheid", 0, fahrtNr);

    public virtual void LadeEin(int fahrtNr, int wer)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f || f.Leute.Contains(wer)) return;
        Melde(new Eingeladen(wer, f.Leiter, f.Nr));
        K.Planung.Frage(wer, f.Leiter, f.Ziel, f.Abreise, f.Rueckkehr, "expeditionen/antwort", f.Nr);
    }
}
