using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>Was das Spiel selbst fragt. Es geht dabei immer um den einen Spielstand.</summary>
public enum Rueckfragenart { Beenden, BeendenOhneSpeichern, NichtGespeichert, LosgehenErsetzt, SpeichernErsetzt, LadenVerwirft }

public enum Rueckfragenantwort { SpeichernUndBeenden, OhneSpeichernBeenden, NochEinmal, Ersetzen, Weiterspielen, Zurueck }

/// <summary>Eine offene Frage mit ihren höchstens drei Antworten.</summary>
public sealed class Rueckfrage
{
    public Rueckfragenart Art { get; }
    public IReadOnlyList<Rueckfragenantwort> Antworten { get; }
    /// <summary>Die Oberfläche hat sie gezeigt.</summary>
    public bool Gesehen { get; internal set; }

    public Rueckfrage(Rueckfragenart art)
    {
        Art = art;
        Antworten = art switch
        {
            Rueckfragenart.Beenden or Rueckfragenart.BeendenOhneSpeichern => new[] { Rueckfragenantwort.SpeichernUndBeenden, Rueckfragenantwort.OhneSpeichernBeenden, Rueckfragenantwort.Zurueck },
            Rueckfragenart.NichtGespeichert => new[] { Rueckfragenantwort.NochEinmal, Rueckfragenantwort.Weiterspielen },
            _ => new[] { Rueckfragenantwort.Ersetzen, Rueckfragenantwort.Zurueck },
        };
    }
}

/// <summary>Zeigt die offene Frage über der Seite, auf der man gerade ist.</summary>
public sealed class RueckfrageSeite : WerteSeite
{
    public RueckfrageSeite(Spielkern kern) : base(kern, Seitennamen.Rueckfrage, "Das Spiel fragt selbst, beim Beenden, wenn das Speichern nicht geht oder wenn eine andere gespeicherte Tour verloren ginge",
        new Angabe("titel", Typ.Text, "die Frage"),
        new Angabe("text", Typ.Text, "was man dazu wissen muss, sonst leer"),
        new Angabe("antworten", Typ.Liste, "Texte der Antworten"))
    {
        Auswahl("antwort", "Eine Antwort (Antwort zeige, beim Beenden keine)", d => kern.BeantworteRueckfrage(kern.Rueckfrage?.Antworten.ElementAtOrDefault(Zahl(d, "nr")) ?? Rueckfragenantwort.Zurueck), new Angabe("nr", Typ.Zahl, "Nummer der Antwort"));
        Auswahl("schliessen", "Das Kreuz, zählt wie Zurück (Antwort zeige)", _ => kern.BeantworteRueckfrage(kern.Rueckfrage?.Antworten[^1] ?? Rueckfragenantwort.Zurueck));
    }

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        base.BeiAuswahl(art, daten, bruecke);
        Kern.NachRueckfrage();
    }

    protected override JsonObject Werte()
    {
        var f = Kern.Rueckfrage;
        string T(string schluessel) => Kern.Texte.Hole(schluessel);
        if (f is null) return new JsonObject { ["titel"] = "", ["text"] = "", ["antworten"] = new JsonArray() };
        f.Gesehen = true;
        string text = f.Art switch
        {
            Rueckfragenart.LosgehenErsetzt or Rueckfragenart.SpeichernErsetzt => T("seite.rueckfrage_ersetzt"),
            Rueckfragenart.LadenVerwirft => T("seite.rueckfrage_laden_text"),
            Rueckfragenart.Beenden => Kern.AndereTourGespeichert ? T("seite.rueckfrage_ersetzt") : "",
            _ => Kern.SpielstandProblem is TextRef p ? Kern.Texte.Hole(p) : "",
        };
        return new JsonObject
        {
            ["titel"] = f.Art switch
            {
                Rueckfragenart.Beenden => T("seite.rueckfrage_beenden"),
                Rueckfragenart.BeendenOhneSpeichern or Rueckfragenart.NichtGespeichert => T("seite.rueckfrage_nicht_gespeichert"),
                Rueckfragenart.LadenVerwirft => T("seite.rueckfrage_laden"),
                _ => T("seite.rueckfrage_andere_tour"),
            },
            ["text"] = text,
            ["antworten"] = new JsonArray(f.Antworten.Select(a => (JsonNode?)JsonValue.Create(a switch
            {
                Rueckfragenantwort.SpeichernUndBeenden => T(f.Art == Rueckfragenart.Beenden ? "seite.rueckfrage_speichern_beenden" : "seite.rueckfrage_noch_einmal"),
                Rueckfragenantwort.OhneSpeichernBeenden => T("seite.rueckfrage_ohne_speichern"),
                Rueckfragenantwort.NochEinmal => T("seite.rueckfrage_noch_einmal"),
                Rueckfragenantwort.Ersetzen => T(f.Art == Rueckfragenart.LadenVerwirft ? "seite.menue_laden" : f.Art == Rueckfragenart.LosgehenErsetzt ? "seite.packliste_los" : "seite.rueckfrage_trotzdem"),
                Rueckfragenantwort.Weiterspielen => T("seite.rueckfrage_weiterspielen"),
                _ => T("allgemein.zurueck"),
            })).ToArray()),
        };
    }
}
