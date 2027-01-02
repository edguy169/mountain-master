using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

// Was heute zu tun ist und warum (SPIELTEST-1, Punkt 2). Der Grund kommt vom Planer, hier wird nur ein Satz daraus
public sealed partial class Spielwerte
{
    private static readonly string[] Grundtexte = Enum.GetValues<Tagesgrund>().Select(g => "seite.grund_" + Klein(g.ToString())).ToArray();
    private static string Klein(string name) => string.Concat(name.Select((c, i) => char.IsUpper(c) ? (i > 0 ? "_" : "") + char.ToLowerInvariant(c) : c.ToString()));
    private string Ortsziel(int lager) => lager > Ex!.Letztes ? T("seite.grund_ort_gipfel") : Satzlager(lager);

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
            Tagesgrund.Gipfeltag => T(b.Stunden < 1 ? "seite.grund_gipfeltag_nah" : b.Stunden > 14 ? "seite.grund_gipfeltag_lang" : "seite.grund_gipfeltag", ("stunden", Fmt.Zahl(Math.Round(b.Stunden)))),
            Tagesgrund.SchlechtesWetter => T(schluessel, ("lager", wo), ("was", Wetterursache(Ex!.Lager[Math.Min(b.Lager, Ex.Letztes)].Feld, Tourtag) ?? T("seite.wetter_ursache_oben"))),
            Tagesgrund.Sturm when !Stuermt(Ex!.Lager[Math.Clamp(Mich2(Ex).Wo, 0, Ex.Letztes)].Feld, Tourtag) => T("seite.grund_schlechtes_wetter", ("lager", Ortsziel(Math.Min(Ex.Letztes + 1, Mich2(Ex).Wo + 1))), ("was", T("seite.wetter_ursache_oben"))),
            _ => T(schluessel, ("lager", wo)),
        };
        if (b.Grund is Tagesgrund.Sturm or Tagesgrund.SchlechtesWetter or Tagesgrund.Pause or Tagesgrund.ZuGefaehrlich or Tagesgrund.Muede) text += " " + (b.Bis is { } bis ? T("seite.grund_bis", ("tag", Fmt.TagMonat(bis))) : T("seite.grund_bis_offen")); if (b.Grund == Tagesgrund.ZuGefaehrlich && Ex is { Chef.M.Spieler: false, NochBisSchluss: { } noch }) text += " " + T("seite.grund_gefahr_noch", ("name", Rufname(Ex.Leiter)), ("tage", Tage(noch))); if (b.Grund == Tagesgrund.Gipfelwetter) text += " " + (b.Bis is { } tag ? T("seite.grund_fenster", ("tag", Fmt.TagMonat(tag))) : T("seite.grund_kein_fenster")); return text;
    }

    /// <summary>Vor dem Losgehen ohne Lager: wie das Wetter heute und morgen wird.</summary>
    /// <summary>Gesagt wird, was an einem der Tage oben gegen das Losgehen spricht, für jeden Tag, den die Tour dauert (FIX-13, Fund 96). Ob es zu windig ist, entscheidet der Wind dort, wohin sie wollen.</summary>
    private string Startgrund(Entscheiden.Berggruppe g)
    {
        int ziel = g.Auf.Stellen.Select(st => st.FeldBis).MaxBy(f => _kern.Gelaende!.Z[f]); var w = Aussichten(Math.Max(2, _z.Naechte + 1)); if (w[0] == Welt.Phase.Sturm && Stuermt(ziel, Tourtag)) return T("seite.grund_start_sturm");
        if (Wetterursache(ziel, Tourtag, w[0] == Welt.Phase.Gut) is { } was) return T("seite.grund_start_schlecht", ("was", was)); if (w[0] != Welt.Phase.Gut) return T("seite.grund_start_wolken");
        int kippt = _z.Naechte == 0 ? -1 : w.ToList().FindIndex(p => p != Welt.Phase.Gut); int sturm = kippt < 0 ? -1 : w.ToList().IndexOf(Welt.Phase.Sturm);         // der genannte Tag ist der, an dem der Sturm kommt, und nicht schon der erste wechselhafte (FIX-14, Fund 48)
        return kippt < 0 ? T("seite.grund_start_gut") : T(sturm >= 0 ? "seite.grund_start_kippt_sturm" : "seite.grund_start_kippt", ("tag", Fmt.TagMonat(Tourtag.AddDays(sturm >= 0 ? sturm : kippt))));
    }

    /// <summary>Was an diesem Tag auf diesem Feld gegen das Wetter spricht: Gewitter, Schnee, Regen, Wind oder Nebel, das Schlimmste zuerst. Wolken allein halten niemanden ab, dann null.</summary>
    /// <param name="nurSturm">Der Tag ist sonst gut, dann zählt nur ein Sturmwind.</param>
    private string? Wetterursache(int feld, DateOnly tag, bool nurSturm = false)
    {
        var w = _kern.Welt!; var tags = new[] { 6, 9, 12, 15 }.Select(uhr => w.WetterAn(feld, tag, uhr)).ToArray();
        string? k = tags.Any(x => x.Wind >= Welt.Windstufe.Sturm) && nurSturm ? "sturm" : nurSturm ? null : tags.Any(x => x.Gewitter) ? "gewitter" : tags.Any(x => x.SchneeCm > 0) ? "schnee" : tags.Any(x => x.RegenMm > 0) ? "regen" : tags.Any(x => x.Wind >= Welt.Windstufe.Sturm) ? "sturm" : tags.Any(x => x.Wind >= Welt.Windstufe.Kraeftig) ? "windig" : tags.Any(x => x.Nebel) ? "nebel" : null;
        return k is null ? null : T("seite.wetter_ursache_" + k);
    }

    /// <summary>Steht für die eigene Figur heute nichts an, steht hier, warum. Kommt sie so gar nicht weiter, auch, was sie tun kann.</summary>
    private Ding Wartet(Expedition x)
    {
        var b = x.Warum(_t.Ich, null); var k = new List<(string, Func<string>)>();
        if (b.Grund == Tagesgrund.KeinerKann) { if (b.Haken) k.Add((T("seite.grund_haken_nehmen"), () => { NimmHaken(x); return Seitennamen.Expedition; })); if (KannWechseln) k.Add((T("seite.grund_andere_route"), RouteSuchen)); k.Add((T("seite.spiel_abbrechen"), () => Frage(Aufgeben))); }
        // Als Leiter kann er auch ohne gutes Wetter losgehen
        if (b.Grund == Tagesgrund.Gipfelwetter && x.Leiter == _t.Ich && x.Angriff is null) k.Add((T("seite.grund_trotzdem_los"), () => { Schicke(x, x.Da.Where(l => !l.Hochtraeger && !l.BleibtUnten && !l.WarOben && !x.ZuKrankFuerOben(l.Nummer)).OrderBy(l => l.Nummer == _t.Ich ? 0 : 1).Take(Math.Max(1, x.Plan.Gipfelgruppe)).Select(l => l.Nummer).ToArray()); return Seitennamen.Expedition; }));
        return new(T(b.Grund == Tagesgrund.KeinerKann ? "seite.grund_titel_fest" : "seite.grund_titel_nichts"), k.ToArray()) { Grund = Grundtext(b) };
    }

    /// <summary>Was mit dem anderen Team auf derselben Genehmigung ausgemacht und noch offen ist (P235).</summary>
    private Ding? Ausgemacht(Expedition x)
    {
        if (x.Mitlauf is not { } m || x.Leiter != _t.Ich || x.ZiehtAb || x.Angriff is not null || x.MussWarten is not (not Wortgrund.Keiner and var warum)) { _t.Wortbruch = null; return null; }
        string was = warum == Wortgrund.Hilfe ? T("seite.wort_hilfe", ("lager", Math.Min(m.Was.HilfeBis, x.Letztes))) : T(m.IstTeam ? "seite.wort_vorrang" : "seite.wort_vorrang_wir"); if (_t.Wortbruch is not { } leute) return new(T("seite.wort_titel", ("name", Rufname(m.Andere)))) { Grund = was };
        return new(T("seite.wort_frage"), (T("seite.wort_los"), () => { Schicke(x, leute); _t.Wortbruch = null; return Seitennamen.Expedition; }), (T("seite.wort_warten"), () => { _t.Wortbruch = null; return Seitennamen.Expedition; })) { Grund = was };
    }

    /// <summary>Der Spieler schickt sie los. Geht keiner oder bleibt einer zurück, steht am Abend, warum (RED Prototyp 17).</summary>
    private void Schicke(Expedition x, int[] leute)
    {
        if (x.MussWarten != Wortgrund.Keiner && _t.Wortbruch is null) { _t.Wortbruch = leute; return; }
        leute = leute.Where(n => x.Erreicht(_t.Ich, n)).ToArray(); var warum = Warumsatz(x, leute); bool los = x.SchickeZumGipfel(leute); if (los && leute.All(n => x.Angriff?.Leute.Contains(n) == true)) return; if (warum.Length > 0 || leute.Length == 0) _t.Abend.Insert(0, Fmt.Fest(() => T(los ? "seite.keiner_bleibt" : "seite.keiner_geht", ("gruende", los ? Warumsatz(x, leute.Where(n => x.Angriff?.Leute.Contains(n) != true).ToArray()) : Warumsatz(x, leute.Length > 0 ? leute : null)))));
    }
    /// <summary>Wer warum nicht geht, in einem Satzteil. Leer, wenn es keinen Grund gibt. Ohne Namen sind alle außer dem Leiter gemeint.</summary>
    private string Warumsatz(Expedition x, IEnumerable<int>? wer = null) => string.Join("; ", x.WarumKeiner(wer).Select(g => T("szene.wer_was", ("wer", Aufgezaehlt(g.Wer.Select(x.Von).ToArray())), ("was", T(g.Warum == Keinergrund.OhneFlasche && x.Plan.Flaschen ? "seite.keiner_unmoeglich" : "seite.keiner_" + Klein(g.Warum.ToString()))))));
    /// <summary>Vor dem Aufbruch: Ist es dafür die falsche Zeit im Jahr? Gemessen wird mit dem, womit der Plan selbst rechnet, in den Monaten, in denen sie zum Gipfel wollen (RED Prototyp 65). Leer, wenn die Zeit passt.</summary>
    private string Jahreszeitsatz(Expeditionsplan p, DateOnly beginn)
    {
        if (_kern.Welt is not { } w || _kern.Gelaende is not { } g || p.Hoehen.Length == 0) return ""; double oben = g.Z[_kern.Ansicht.LinieAus(Planlinie).Ziel]; int von = (int)Math.Min(p.Aufbau.Mitte, p.Tage), bis = (int)Math.Ceiling(p.Tage);
        var monate = Enumerable.Range(von, Math.Max(1, bis - von + 1)).Select(t => beginn.AddDays(Math.Min(t, 365)).Month).Distinct().Select(m => w.Wetter.Jahreszeit(w.Zone, oben, m)).ToArray();
        return monate.All(m => m.SturmAuchBeiGut) ? T("seite.jahreszeit_sturm") : monate.All(m => m.Gut < _kern.Expeditionsplaner.Aufbau.GutOben || m.SturmAuchBeiGut) ? T("seite.jahreszeit_nass") : "";
    }

    /// <summary>Ab jetzt darf mit Haken geklettert werden. ANNAHME: Trittleitern und Haken liegen im Basislager, auch wenn sie für das freie Klettern keine eingepackt hatten.</summary>
    private void NimmHaken(Expedition x)
    {
        x.Frei = _z.Frei = false; if (x.Da.Any(l => l.M.Geher.Ausstattung.Hat(Bewegung.Teil.Trittleitern))) return; var neu = Bewegung.Ausstattung.Neueste(_kern.Welt!.Jahr, Bewegung.Teil.Trittleitern, Bewegung.Teil.Felssicherung);
        foreach (string teil in new[] { Bewegung.Teil.Trittleitern, Bewegung.Teil.Felssicherung }) if (neu[teil] is { } g && !Mich2(x).M.Geher.Ausstattung.Hat(teil)) Mich2(x).M.Geher.Ausstattung[teil] = g;
    }

    /// <summary>Über den festen Lagern steht keines, dort schlägt das Gipfelteam sein eigenes Zelt auf. So passen die festen Lager und alle Plätze zusammen (FIX-13, Fund 93).</summary>
    private string Zeltsatz(Expedition x) => x.Fest >= x.Letztes ? "" : " " + T(x.Letztes - x.Fest == 1 ? "seite.lager_zelt_eins" : "seite.lager_zelt", ("zahl", x.Letztes - x.Fest));
    /// <summary>Der ganze Ablauf in vier Zeilen und wo man steht, ohne Lager nichts.</summary>
    private JsonArray Ablaufzeilen()
    {
        if (Ex is not { ZiehtAb: false, Letztes: > 0 } x) return new JsonArray(); var (weg, lager, hinauf, gipfel) = x.Ablauf();
        JsonObject Z(string name, Ablaufteil a, string wert) => new() { ["name"] = T(name), ["wert"] = a.Erledigt ? T("seite.ablauf_fertig") : wert, ["stand"] = a.Erledigt ? "fertig" : a.Dran ? "jetzt" : "" };
        return Liste(new[] { Z("seite.ablauf_weg", weg, T("seite.ablauf_von_lagern", ("nr", weg.Fertig), ("zahl", weg.Von)) + Zeltsatz(x)), Z("seite.ablauf_lager", lager, T("seite.ablauf_prozent", ("zahl", lager.Fertig))), Z("seite.ablauf_hinauf", hinauf, ""), Z("seite.ablauf_gipfel", gipfel, "") });
    }
}
