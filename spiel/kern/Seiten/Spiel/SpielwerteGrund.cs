using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

// Was heute zu tun ist und warum (SPIELTEST-1, Punkt 2). Der Grund kommt vom Planer, hier wird nur ein Satz daraus
public sealed partial class Spielwerte
{
    private static readonly string[] Grundtexte = Enum.GetValues<Tagesgrund>().Select(g => "seite.grund_" + Klein(g.ToString())).ToArray();
    private static string Klein(string name) => string.Concat(name.Select((c, i) => char.IsUpper(c) ? (i > 0 ? "_" : "") + char.ToLowerInvariant(c) : c.ToString()));
    private string Ortsziel(int lager) => lager > Ex!.Letztes ? T("seite.grund_ort_gipfel") : Lagername(lager);

    /// <summary>Ein oder zwei Sätze, warum das heute dran ist oder warum heute nichts dran ist.</summary>
    private string Grundtext(Heuteblick b)
    {
        string wo = Ortsziel(b.Lager), schluessel = Grundtexte[(int)b.Grund]; int kg = (int)Math.Round(b.Material);
        string text = b.Grund switch
        {
            Tagesgrund.LagerFehlt or Tagesgrund.Ruhetag when b.Lager > 0 => T(kg > 0 && b.Essenstage > 0 ? "seite.grund_fehlt_beides" : kg > 0 ? "seite.grund_fehlt_material" : b.Essenstage > 0 ? "seite.grund_fehlt_essen" : "seite.grund_fehlt_rest", ("lager", wo), ("kg", Fmt.Zahl(kg)), ("tage", Tage(b.Essenstage))) + " " + T(b.Mal == 1 ? "seite.grund_eine_last" : "seite.grund_lasten", ("zahl", b.Mal)),
            Tagesgrund.WegFehlt or Tagesgrund.WeiterHinauf => T(schluessel, ("lager", wo)) + " " + T("seite.grund_dauer", ("tage", Tage(b.Mal))),
            Tagesgrund.KeinerKann when b.Lager > Ex!.Letztes => T(b.Eis ? "seite.grund_keiner_kann_gipfel_eis" : "seite.grund_keiner_kann_gipfel", ("braucht", Fmt.Zahl(b.Braucht)), ("kann", Fmt.Zahl(Math.Floor(b.Kann)))) + (b.Haken ? " " + T("seite.grund_mit_haken") : ""),
            Tagesgrund.KeinerKann => T(b.Eis ? "seite.grund_keiner_kann_eis" : "seite.grund_keiner_kann", ("lager", wo), ("braucht", Fmt.Zahl(b.Braucht)), ("kann", Fmt.Zahl(Math.Floor(b.Kann)))) + (b.Haken ? " " + T("seite.grund_mit_haken") : ""),
            Tagesgrund.Gipfeltag => T(b.Stunden > 14 ? "seite.grund_gipfeltag_lang" : "seite.grund_gipfeltag", ("stunden", Fmt.Zahl(Math.Round(b.Stunden)))),
            _ => T(schluessel, ("lager", wo)),
        };
        if (b.Grund is Tagesgrund.Sturm or Tagesgrund.SchlechtesWetter or Tagesgrund.Pause or Tagesgrund.ZuGefaehrlich or Tagesgrund.Muede) text += " " + (b.Bis is { } bis ? T("seite.grund_bis", ("tag", Fmt.TagMonat(bis))) : T("seite.grund_bis_offen")); if (b.Grund == Tagesgrund.Gipfelwetter) text += " " + (b.Bis is { } tag ? T("seite.grund_fenster", ("tag", Fmt.TagMonat(tag))) : T("seite.grund_kein_fenster")); return text;
    }

    /// <summary>Vor dem Losgehen ohne Lager: wie das Wetter heute und morgen wird.</summary>
    private string Startgrund(Entscheiden.Berggruppe g) { var w = Aussichten(2); return T(w[0] == Welt.Phase.Sturm ? "seite.grund_start_sturm" : w[0] == Welt.Phase.Schlecht ? "seite.grund_start_schlecht" : _z.Naechte > 0 && w[1] != Welt.Phase.Gut ? "seite.grund_start_kippt" : "seite.grund_start_gut"); }

    /// <summary>Steht für die eigene Figur heute nichts an, steht hier, warum. Kommt sie so gar nicht weiter, auch, was sie tun kann.</summary>
    private Ding Wartet(Expedition x)
    {
        var b = x.Warum(_t.Ich, null); var k = new List<(string, Func<string>)>();
        if (b.Grund == Tagesgrund.KeinerKann) { if (b.Haken) k.Add((T("seite.grund_haken_nehmen"), () => { NimmHaken(x); return Seitennamen.Expedition; })); if (KannWechseln) k.Add((T("seite.grund_andere_route"), RouteSuchen)); k.Add((T("seite.spiel_abbrechen"), () => Frage(Aufgeben))); }
        // Als Leiter kann er auch ohne gutes Wetter losgehen
        if (b.Grund == Tagesgrund.Gipfelwetter && x.Leiter == _t.Ich && x.Angriff is null) k.Add((T("seite.grund_trotzdem_los"), () => { x.SchickeZumGipfel(x.Da.Where(l => !l.Hochtraeger && !l.BleibtUnten && !l.WarOben).OrderBy(l => l.Nummer == _t.Ich ? 0 : 1).Take(Math.Max(1, x.Plan.Gipfelgruppe)).Select(l => l.Nummer).ToArray()); return Seitennamen.Expedition; }));
        return new(T(b.Grund == Tagesgrund.KeinerKann ? "seite.grund_titel_fest" : "seite.grund_titel_nichts"), k.ToArray()) { Grund = Grundtext(b) };
    }

    /// <summary>Ab jetzt darf mit Haken geklettert werden. ANNAHME: Trittleitern und Haken liegen im Basislager, auch wenn sie für das freie Klettern keine eingepackt hatten.</summary>
    private void NimmHaken(Expedition x)
    {
        x.Frei = _z.Frei = false; if (x.Da.Any(l => l.M.Geher.Ausstattung.Hat(Bewegung.Teil.Trittleitern))) return; var neu = Bewegung.Ausstattung.Neueste(_kern.Welt!.Jahr, Bewegung.Teil.Trittleitern, Bewegung.Teil.Felssicherung);
        foreach (string teil in new[] { Bewegung.Teil.Trittleitern, Bewegung.Teil.Felssicherung }) if (neu[teil] is { } g && !Mich2(x).M.Geher.Ausstattung.Hat(teil)) Mich2(x).M.Geher.Ausstattung[teil] = g;
    }

    /// <summary>Der ganze Ablauf in vier Zeilen und wo man steht, ohne Lager nichts.</summary>
    private JsonArray Ablaufzeilen()
    {
        if (Ex is not { ZiehtAb: false, Letztes: > 0 } x) return new JsonArray(); var (weg, lager, hinauf, gipfel) = x.Ablauf();
        JsonObject Z(string name, Ablaufteil a, string wert) => new() { ["name"] = T(name), ["wert"] = a.Erledigt ? T("seite.ablauf_fertig") : wert, ["stand"] = a.Erledigt ? "fertig" : a.Dran ? "jetzt" : "" };
        return Liste(new[] { Z("seite.ablauf_weg", weg, T("seite.ablauf_von_lagern", ("nr", weg.Fertig), ("zahl", weg.Von))), Z("seite.ablauf_lager", lager, T("seite.ablauf_prozent", ("zahl", lager.Fertig))), Z("seite.ablauf_hinauf", hinauf, ""), Z("seite.ablauf_gipfel", gipfel, "") });
    }
}
