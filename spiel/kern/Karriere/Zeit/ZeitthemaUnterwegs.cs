using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

// Was auf einer Reise passiert: Verspätung, Flugwetter und die kleine Szene dazu (P73, P158)
public sealed partial class Zeitthema
{
    /// <summary>So viele Tage hat eine Gruppe schon auf Flugwetter gewartet. Gespeichert, solange sie hinfährt.</summary>
    private readonly SortedDictionary<int, int> _wartet = new();
    private Vorhersage? _himmel;
    private bool FliegtHeute(string ziel, DateOnly tag) => (_himmel ??= new Vorhersage(Wetter.Aus(K.Regeln.Daten, K.Saat), K.Regeln.Daten["werte_nach_jahr"])).Tagesphase(Z.Zone(ziel), tag) == Phase.Gut;

    private void VerbindeUnterwegs()
    {
        VerbindeKrankenhaus();
        Auf<FahrtBeginnt>(m => Hinweg(m.Fahrt)); Auf<VomBergZurueck>(m => Rueckweg(m.Fahrt)); Faellig("zeit/flugwetter", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Hinreise } f) Flugwetter(f); }); Auf<VomBergZurueck>(m => _wartet.Remove(m.Fahrt.Nr)); Auf<FahrtVorbei>(m => _wartet.Remove(m.Fahrt.Nr));
    }
    private bool Verspaetet(Fahrt f, bool hin) => Fest(hin ? "verspaetung" : "verspaetung_heim", f.Nr, hin ? f.Abreise : f.BergBis) < Z.Reisen.VerspaetungChance;
    /// <summary>Ein halber Tag mehr. Ankommen kann man noch am selben Tag, wenn der letzte nur halb war, sonst ist es ein Tag später.</summary>
    private bool EinTagSpaeter(Fahrt f, bool hin) { double t = f.Leiter == K.Spieler && K.SpielerLebt ? Rechne(Aus(f)) is var g ? (hin ? g.Hin : g.Zurueck).A.Tage : 0 : Plan(f.Leiter, f.Ziel, f.Abreise).Womit.Tage; return t > 0 && Ganze(t + .5) > Ganze(t); }

    private void Hinweg(Fahrt f)
    {
        if (f.Stand != Fahrtstand.Hinreise || f.BergAb <= K.Heute) return; if (Verspaetet(f, true) && EinTagSpaeter(f, true)) KommtSpaeterAn(f); if (FliegtZumBerg(f)) Flugwetter(f);
    }
    /// <summary>Am Tag vor dem Flug zum Berg: Ist morgen kein Flugwetter, warten sie einen Tag. Die Zeit am Berg wird kürzer, und zwei Tage bleiben immer.</summary>
    private void Flugwetter(Fahrt f)
    {
        if (f.BergAb.AddDays(-1) > K.Heute) { Merke(f.BergAb.AddDays(-1), "zeit/flugwetter", 0, f.Nr); return; } if (FliegtHeute(f.Ziel, f.BergAb) || !KommtSpaeterAn(f)) return; _wartet[f.Nr] = _wartet.GetValueOrDefault(f.Nr) + 1; Merke(K.Heute.AddDays(1), "zeit/flugwetter", 0, f.Nr);
    }
    private bool KommtSpaeterAn(Fahrt f) { if (f.BergBis.DayNumber - f.BergAb.DayNumber < 2) return false; f.BergAb = f.BergAb.AddDays(1); K.Vormerkliste.Streiche(f.Vormerkung); f.Vormerkung = K.Vormerkliste.Merke(f.BergAb, Fahrten.WeiterArt, 0, f.Nr); return true; }

    /// <summary>Auf dem Heimweg dasselbe, wenn danach niemand etwas vorhat.</summary>
    private void Rueckweg(Fahrt f)
    {
        if (f.Stand != Fahrtstand.Rueckreise || f.Rueckkehr <= K.Heute) return; int mehr = Verspaetet(f, false) && EinTagSpaeter(f, false) ? 1 : 0; if (FliegtZumBerg(f)) for (int i = 0; i < 7 && !FliegtHeute(f.Ziel, K.Heute.AddDays(i)); i++) mehr++; if (mehr == 0) return; var alt = f.Rueckkehr; var neu = alt.AddDays(mehr); if (f.Leute.Any(w => K.Bestand.Lebt(w) && !K.Fahrten.Frei(w, alt, neu, f))) return;
        f.Rueckkehr = neu; K.Vormerkliste.Streiche(f.Vormerkung); f.Vormerkung = K.Vormerkliste.Merke(neu, Fahrten.WeiterArt, 0, f.Nr); foreach (int w in f.Leute) if (K.Bestand.Lebt(w) && !f.Geblieben.Contains(w)) K.Geld.NimmFrei(w, alt, neu.AddDays(-1));
    }

    public int? HeimUebersMeer(string ziel) => K.SpielerLebt && Heimangebote(ziel) is { Count: > 0 } l && l.All(a => a.Art != Reiseart.Trampen) ? l.Min(a => a.Preis) : null;

    // ---- Die Szene ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>So viele Sätze gibt es mit diesem Anfang, gezählt in den Texten (TEXTE 2). Zum Reisemittel gibt es mehr als drei, sonst liest man bald dieselben.</summary>
    private int Fassungen(string was) { int n = 1; while (K.Kern.Texte.Gibt(was + (n + 1))) n++; return n; }
    public IReadOnlyList<TextRef> Reiseszene(Fahrt f)
    {
        bool hin = f.Stand == Fahrtstand.Hinreise; if (!K.SpielerLebt || !f.Leute.Contains(K.Spieler) || !hin && f.Stand != Fahrtstand.Rueckreise) return Array.Empty<TextRef>(); var g = Rechne(Aus(f)); var w = hin ? g.Hin : g.Zurueck; string art = w.Fahrer > 0 ? "mitfahren" : Kennwort(w.A.Art); var s = new List<TextRef>();
        TextRef Satz(string was, string anlass) => TextRef.Von($"{was}{1 + (int)(Fest("szene/" + anlass, f.Nr, f.Abreise) * Fassungen(was))}"); int tage = Math.Max(1, Ganze(w.A.Tage)); s.Add(TextRef.Von("karriere_reise.womit_" + art, ("tage", tage), ("name", w.Fahrer > 0 ? K.Bestand[w.Fahrer].Name : ""))); s.Add(Satz("karriere_reise.szene_" + art + "_", (hin ? "hin" : "heim") + art));
        if (hin) s.Add(Satz("karriere_reise.gegend_" + Gegend(Strasse(f.Ziel, f.Abreise.Year)) + "_", "gegend")); else s.Add(Satz("karriere_reise.heimwaerts_", "heimwaerts"));
        if (_wartet.TryGetValue(f.Nr, out int n) && hin) s.Add(TextRef.Von("karriere_reise.kein_flugwetter", ("tage", n))); if (Verspaetet(f, hin)) s.Add(Satz("karriere_reise.verspaetet_", hin ? "spaet" : "spaet_heim")); return s;
    }
    private string Gegend(Reisepunkt p) => Z.Reisen.Europa(p) ? "europa" : Z.Reisen.Landmasse(p) switch { "Eurasien" => "asien", "Nordamerika" or "Alaska" => "nordamerika", "Südamerika" => "suedamerika", "Afrika" or "Nordafrika" => "afrika", "Arktis" or "Antarktis" or "Ellesmere" or "Baffin" or "Grönland" or "Island" or "Lofoten" => "eis", _ => "insel" };

    private void SchreibeUnterwegs(JsonObject teil) { SchreibeKrankenhaus(teil); if (_wartet.Count > 0) teil["wartet"] = new JsonArray(_wartet.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value)).ToArray()); }
    private void LiesUnterwegs(JsonObject teil) { LiesKrankenhaus(teil); _wartet.Clear(); foreach (var n in teil["wartet"]?.AsArray() ?? new JsonArray()) _wartet[n![0]!.GetValue<int>()] = n[1]!.GetValue<int>(); }
}
