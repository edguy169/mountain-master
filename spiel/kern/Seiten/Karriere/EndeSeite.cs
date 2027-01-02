using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>
/// Das Ende einer Karriere, durch den Tod oder weil man aufhört (P22, P199, P280): der Rückblick und wie es weitergeht, mit jemand Neuem, mit dem eigenen Kind oder gar nicht.
/// „What happened after“ gibt es erst, wenn der Spieler das Beenden gewählt hat. Wer weiterspielt, liest es in der Zeitung (Anfrage 98).
/// </summary>
public sealed class EndeSeite : Karriereseite
{
    private const string P = "karriere_ende.";
    private bool _danach, _sicher; private int _kind;
    protected override void Vergiss() => _sicher = false;

    internal EndeSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Ende, "Das Karriereende mit Rückblick und Weiterspielen (P22, P199)",
        new Angabe("wer", Typ.Objekt, "id, name, gesicht, unter (fertiger Text), schluss (wie es zu Ende ging, ein Satz) und stern (Hall of Fame)"),
        new Angabe("zahlen", Typ.Liste, "je name und wert"),
        new Angabe("kaesten", Typ.Liste, "je titel und zeilen mit links, text, rechts und id (wer sich anklicken lässt, sonst leer)"),
        new Angabe("weiter", Typ.Objekt, "beendet (ja oder nein), fragt (ja, wenn das Beenden noch ein Ja braucht), kind (nr und satz, wenn vor dem Weiterspielen mit ihm noch ein Ja nötig ist, sonst leer) und kinder (je nr und name, mit denen man weiterspielen kann)"),
        new Angabe("danach", Typ.Objekt, "What happened after: geht (nein, solange nicht beendet ist oder es nichts zu erzählen gibt), offen und zeilen (je tag und text)"))
    {
        Auswahl("neu", "Mit einem neuen Kletterer in derselben Welt weiter (Antwort zeige)", _ => Darf ? Kern.Werte.KarriereBeginnen(true) : null);
        Entscheidung("kind", "Mit dem Sohn oder der Tochter weiter. Beginnt dessen Privatleben dabei neu, sagt die Seite das vorher und fragt (Antwort zeige oder werte)", d =>
        {
            int nr = Zahl(d, "nr"); if (!Darf || K.Ruhm.Nachfolger.All(n => n.Nummer != nr)) return null; if (_kind != nr && BeginntNeu(nr)) { _kind = nr; return null; } _kind = 0; Weiterspielen.MitKind(Kern, nr); return Karriereseitennamen.Zuhause;
        }, new Angabe("nr", Typ.Zahl, "das wievielte Kind"));
        Entscheidung("beenden", "Hier ist Schluss. Beim ersten Mal fragt die Seite nach (Antwort werte)", _ => { if (!Darf) return null; if (!_sicher) { _sicher = true; return null; } _sicher = false; Lebenslauf?.Beende(); return null; });
        Auswahl("doch_nicht", "Auf die Nachfrage Nein sagen (Antwort werte)", _ => { (_sicher, _kind) = (false, 0); return null; });
        Auswahl("danach", "What happened after auf und zu (Antwort werte)", _ => { _danach = !_danach && Erzaehlt; return null; });
        Auswahl("start", "Zurück zum Hauptmenü (Antwort zeige)", _ => Seitennamen.Start);
    }

    private bool BeginntNeu(int nr) => K.Ruhm.Nachfolger.FirstOrDefault(n => n.Nummer == nr) is { Wer: > 0 } n && K.Beziehungen.FaengtPrivatNeuAn(n.Wer);
    private bool Beendet => Lebenslauf is { Beendet: true };
    private bool Darf => Vorbei && !Beendet && Weiterspielen.Geht(Kern);
    private bool Erzaehlt => Beendet && Lebenslauf!.Nachspiel.Count > 0;
    protected override void VonVorn() => (_danach, _sicher, _kind) = (false, false, 0);
    protected override string Menuepunkt => "";
    
    private static JsonObject Zeile(string links, string text, string rechts = "", string id = "") => new() { ["links"] = links, ["text"] = text, ["rechts"] = rechts, ["id"] = id };
    private static string Jahr(int j) => j.ToString(CultureInfo.InvariantCulture);

    protected override void Fuelle(JsonObject o)
    {
        int ich = K.Spieler; var p = K.Bestand[ich]; var namen = new Tournamen(K); var r = K.Ruhm.Rueckblick(ich); var leben = Lebenslauf?.Leben(ich) ?? Array.Empty<Lebensereignis>(); var chronik = K.Ruhm.ChronikVon(ich); if (!Darf) (_sicher, _kind) = (false, 0); if (!Erzaehlt) _danach = false;
        var todestext = K.Beziehungen.Tagebuch.LastOrDefault(z => z.Text.Schluessel.StartsWith("karriere_ruhm.eigener_tod_", StringComparison.Ordinal)); int alter = K.Bestand.Alter(ich);
        o["wer"] = new JsonObject
        {
            ["id"] = Nr(ich), ["name"] = p.Name, ["gesicht"] = Gesicht(ich), ["stern"] = K.Ruhm.Ehrung(ich) == Ehrenart.HallOfFame, ["unter"] = T(P + (p.Lebt ? "unter_aufgehoert" : "unter"), ("von", Jahr((p.Lebt ? r?.Von ?? p.Seit : p.Kletterer.Geburtstag).Year)), ("bis", Jahr((p.Todestag ?? K.Heute).Year)), ("ort", Ort(p.Kletterer.Heimat))),
            ["schluss"] = p.Lebt ? T(P + (K.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_expeditionen.staat_raus") ? "rausgeflogen" : "aufgehoert"), ("alter", alter)) : todestext is not null ? Satz(todestext.Text) : T(P + "gestorben", ("tag", F.TagMonatJahr(p.Todestag!.Value)), ("alter", alter)),
        };
        JsonObject Zahl(string name, string wert) => new() { ["name"] = T(P + "zahl_" + name), ["wert"] = wert }; var zahlen = new List<JsonObject>(); var kaesten = new List<JsonObject>();
        void Kasten(string titel, IEnumerable<JsonObject> zeilen) { var l = zeilen.ToArray(); if (l.Length > 0) kaesten.Add(new JsonObject { ["titel"] = T(P + titel), ["zeilen"] = Liste(l) }); }
        if (r is not null)
        {
            zahlen.AddRange(new[] { Zahl("touren", F.Zahl(r.Touren)), Zahl("gipfel", F.Zahl(r.Gipfel)), Zahl("szene", T(Ruhmtexte.Name(K.Ruhm.InDerSzene(ich)).Schluessel)), Zahl("ruhm", T(Ruhmtexte.Name(K.Ruhm.Bekannt(ich)).Schluessel)), Zahl("lebenswerk", F.Zahl(r.Lebenswerk)), Zahl("platz", F.Zahl(r.Platz)) });
            Kasten("groesste", r.Groesste.Where(l => l.Art is Leistungsart.Tour or Leistungsart.Frueher or Leistungsart.Sammelziel && namen.Leistung(l, chronik).Length > 0).Take(8).Select(l => Zeile(Jahr(l.Jahr), namen.Leistung(l, chronik))));
            Kasten("erste", r.Rekorde.OrderBy(e => e.Art).ThenBy(e => e.Tag).Take(8).Select(e => Zeile(Jahr(e.Tag.Year), e.Art == Chronikart.Sammelziel ? T(Ruhmtexte.Liste(e.Route).Schluessel) : namen.Tour(e.Ziel, e.Art == Chronikart.Erstbesteigung ? "" : e.Route) + ", " + namen.Als(e.Art))));
            Kasten("menschen", r.Partner.Select(x => Zeile("", NameVon(x.Wer), T(P + "touren_zusammen", ("zahl", x.Touren)), Nr(x.Wer))).Concat(r.Mentoren.Select(w => Zeile("", NameVon(w), T(P + "mentor", Frau(w)), Nr(w)))).Concat(r.Rivalen.Select(w => Zeile("", NameVon(w), T(P + "rivale", Frau(w)), Nr(w)))));
            var rest = new List<JsonObject>(); if (r.Gerettet > 0) rest.Add(Zeile("", T(P + "gerettet", ("zahl", r.Gerettet)))); if (r.Geholfen > 0) rest.Add(Zeile("", T(P + "geholfen", ("zahl", r.Geholfen)))); if (r.SchwerVerletzt > 0) rest.Add(Zeile("", T(P + "schwer_verletzt", ("zahl", r.SchwerVerletzt))));
            int kinder = leben.Count(e => e.Art == Momentart.Kind); if (kinder > 0) rest.Add(Zeile("", T(P + "kinder", ("zahl", kinder)))); if (leben.LastOrDefault(e => e.Art == Momentart.Traum) is { } traum) rest.Add(Zeile("", T(P + "traum", ("was", Kern.Texte.Hole(MountainMaster.Kern.Karriere.Planung.Planungstexte.Ziel(traum.Zahl))))));
            if (r.Ehrung != Ehrenart.Keine) rest.Add(Zeile("", T(Ruhmtexte.Name(r.Ehrung).Schluessel))); rest.AddRange(r.Routennamen.Select(n => Zeile("", T(P + "route", ("name", n))))); rest.AddRange(r.NachIhm.Select(b => Zeile("", T(P + "benannt_" + b.ToString().ToLowerInvariant(), ("wer", p.Kletterer.Nachname.Length > 0 ? p.Kletterer.Nachname : p.Name))))); Kasten("bleibt", rest);
        }
        o["zahlen"] = Liste(zahlen); o["kaesten"] = Liste(kaesten);
        o["weiter"] = new JsonObject { ["beendet"] = Beendet, ["fragt"] = _sicher, ["kind"] = _kind == 0 ? null : new JsonObject { ["nr"] = _kind, ["satz"] = T(P + "kind_neu", ("name", NameVon(K.Ruhm.Nachfolger.First(n => n.Nummer == _kind).Wer))) }, ["kinder"] = Liste((Darf ? K.Ruhm.Nachfolger : Array.Empty<Nachfolger>()).Select(n => new JsonObject { ["nr"] = n.Nummer, ["name"] = T(P + (n.Tochter ? "tochter" : "sohn"), ("name", n.Wer > 0 ? NameVon(n.Wer) : K.Leute.Kind(ich, n.Nummer)?.Name ?? ""), ("alter", n.Alter)) })) };
        o["danach"] = new JsonObject { ["geht"] = Erzaehlt, ["offen"] = _danach, ["zeilen"] = Liste(_danach ? Lebenslauf!.Nachspiel.Select(z => new JsonObject { ["tag"] = z.Tag is { } t ? F.TagMonat(t) : "", ["text"] = Satz(z.Text) }) : Array.Empty<JsonObject>()) };
    }
}
