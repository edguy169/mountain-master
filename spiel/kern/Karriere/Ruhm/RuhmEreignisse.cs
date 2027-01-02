using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Was der Spieler von Ruhm, Karriereende und Vermarktung miterlebt, als Ereignis mit Antworten (WM7.3, P196, P254, P280, P285, P289, P292, P294, P296, P299)
public sealed partial class Ruhmthema
{
    /// <summary>Warum jemand kürzertritt, bis es in der Zeitung steht. Und welche Teams sich einen Berg teilen.</summary>
    private readonly SortedDictionary<int, string> _warum = new(); private readonly SortedDictionary<int, int> _geteilt = new();
    /// <summary>Wer gegen die Rechte schon etwas veröffentlicht hat, und ob der Spieler ihm das Geld lässt.</summary>
    private readonly SortedDictionary<string, bool> _gegenRechte = new(StringComparer.Ordinal);

    // Bei der Frage steht, wie ihre Antworten heißen, dahinter etwas Eigenes
    private void FrageMit(string art, TextRef text, string[] antworten, string vorschlag, string ohne, int tage, int von = 0, long zahl = 0, string extra = "")
    {
        var t = K.Beziehungen.Naehe(von) is { Length: > 0 } nah ? new TextRef(text.Schluessel, new Dictionary<string, string>(text.Werte) { ["naehe"] = nah }) : text;
        K.Fragen.Stelle("ruhm/" + art, t, antworten.Select(a => Ruhmtexte.Von("karriere_ruhm.antwort_" + a, text.Werte.Select(w => (w.Key, (object)w.Value)).ToArray())).ToArray(), Array.IndexOf(antworten, vorschlag), Array.IndexOf(antworten, ohne), K.Heute.AddDays(tage), von, zahl, string.Join(',', antworten) + "|" + extra);
    }
    private void BeiWahl(string art, Action<Karrierefrage, string, string> tun) => K.Fragen.BeiAntwort("ruhm/" + art, (f, w) => { int i = f.Angabe.IndexOf('|'); if (i > 0 && K.SpielerLebt) tun(f, f.Angabe[..i].Split(',')[w], f.Angabe[(i + 1)..]); });
    private void Erzaehlt(int wer, string text, params (string, object)[] mehr) => K.Beziehungen.Notiere(wer, Ruhmtexte.Von(text, mehr.Prepend(("wer", NameVon(wer))).ToArray()));
    private bool EngerFreund(int wer) => K.SpielerLebt && wer != K.Spieler && K.Bestand.Lebt(wer) && K.Beziehungen.Kennt(K.Spieler, wer) && Nah(wer) >= _eng;

    private void VerbindeEreignisse()
    {
        BeiWahl("ruhiger", (f, w, _) => FreundWirdRuhiger(f.Von, w));
        BeiWahl("comeback", (f, w, ziel) => FreundWillZurueck(f.Von, w, ziel));
        BeiWahl("lesung", (f, w, x) => { if (w == "lesung_halten") PlantLesungen((int)f.Zahl, x == "film"); else if (w == "lesung_selbst") K.Beziehungen.Notiere(0, Ruhmtexte.Von("karriere_ruhm.lesung_selbst_notiert")); else LesungenVorbei((int)f.Zahl, x == "film", true); });
        BeiWahl("hall_of_fame", (_, w, _) => { if (w == "freuen") K.Leute.Erholt(K.Spieler, 1); else InterviewZurEhrung(); });
        BeiWahl("gratulieren", (f, w, _) => { if (w == "gratulieren" && K.Bestand.Lebt(f.Von)) K.Beziehungen.Redet(f.Von); });
        BeiWahl("beerdigung", (f, w, _) => NimmtAbschied((int)f.Zahl, w));
        BeiWahl("rechte_geld", (f, w, x) => { if (w != "geld_lassen") return; _gegenRechte[Rechteschluessel(f.Von, (int)f.Zahl)] = true; GibGeldZurueck(f.Von, int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); });
        Faellig("ruhm/lesung_steht_an", v => LesungStehtAn((int)v.Zahl, v.Angabe == "film"));
        Auf<Zusammengekommen>(m => { if (m.Partner > m.Wer) PaarInDieNews("karriere_ruhm.news_paar", m.Wer, m.Partner); });
        Auf<Getrennt>(m => { if (m.Partner > m.Wer) PaarInDieNews("karriere_ruhm.news_trennung", m.Wer, m.Partner); });
        Auf<KonkurrenzAmBerg>(m => { if (m.Zusammen) { _geteilt[m.A.Nr] = m.B.Leiter; _geteilt[m.B.Nr] = m.A.Leiter; } });
        Auf<Geehrt>(m => { if (m.Ehrung == "hall_of_fame") InDieHalle(m.Wer); });
        Auf<GegenRechteVeroeffentlicht>(GegenDieRechte);
        // Der eigene Tod steht als Letztes in der Übersicht (P299)
        Auf<Gestorben>(m => { if (m.Wer == K.Spieler) K.Beziehungen.NotiereAm(K.Bestand[m.Wer].Todestag ?? K.Heute, m.Wer, Ruhmtexte.Von("karriere_ruhm.eigener_tod_" + m.Art.ToString().ToLowerInvariant(), ("alter", K.Bestand.Alter(m.Wer)), ("ziel", Bergname(m.Ziel)))); });
    }

    // ---- Ruhiger werden, Halbrente, Comeback (P289, P296) -------------------------------------------------------------------------------------------------------------------

    private void FreundWirdRuhiger(int wer, string wahl)
    {
        if (!K.Bestand.Lebt(wer) || _name.Finde(wer) is not { } n) return; if (wahl == "verstehen") { K.Beziehungen.Redet(wer); return; }
        // ANNAHME: Wer sich darüber lustig macht, kommt so an wie einer, der ihm den Platz weggenommen hat
        if (wahl == "aufziehen") { K.Beziehungen.NimmtEsUebel(wer, K.Spieler); return; }
        if (!K.Beziehungen.HoertAufDenSpieler(wer) || n.Stand != Karrierestand.Aktiv) { Erzaehlt(wer, "karriere_ruhm.bleibt_dabei"); return; } n.Ruhiger = false; _warum.Remove(wer); K.Planung.PlaneNeu(wer); Erzaehlt(wer, "karriere_ruhm.macht_doch_weiter");
    }

    /// <summary>Ihn hat noch einmal ein Berg gepackt. Einem engen Freund erzählt er es vorher.</summary>
    private void WillZurueck(int wer, string ziel)
    {
        if (!EngerFreund(wer)) { Wechsle(wer, Karrierestand.Aktiv); return; } if (K.Fragen.Offen.Any(f => f.Art == "ruhm/comeback" && f.Von == wer)) return;
        FrageMit("comeback", Ruhmtexte.Von("karriere_ruhm.frage_comeback", ("wer", NameVon(wer)), ("ziel", Bergname(ziel)), ("alter", K.Bestand.Alter(wer))), new[] { "zureden", "abraten", "mitkommen_wollen" }, "zureden", "zureden", 14, wer, 0, ziel);
    }
    private void FreundWillZurueck(int wer, string wahl, string ziel)
    {
        if (!K.Bestand.Lebt(wer) || Stand(wer) != Karrierestand.Halbrente) return; if (wahl == "abraten" && K.Beziehungen.HoertAufDenSpieler(wer)) { Erzaehlt(wer, "karriere_ruhm.laesst_es", ("ziel", Bergname(ziel))); return; }
        Wechsle(wer, Karrierestand.Aktiv); if (wahl == "zureden") K.Beziehungen.Redet(wer); else if (wahl == "abraten") Erzaehlt(wer, "karriere_ruhm.geht_trotzdem", ("ziel", Bergname(ziel))); else { K.Planung.FragtZuerst(wer, K.Spieler); Erzaehlt(wer, "karriere_ruhm.nimmt_dich_mit"); }
    }

    // ---- Paare unter Kletterern (P196) ------------------------------------------------------------------------------------------------------------------------------------------

    private void PaarInDieNews(string text, int a, int b)
    {
        if (K.Spieler == 0 || K.Bestand.Finde(a) is not { } x || K.Bestand.Finde(b) is not { } y || x.Art != Personenart.Kletterer || y.Art != Personenart.Kletterer) return;
        var beide = new[] { a, b }; Melden(Newsart.Privat, Ruhmtexte.Von(text, ("wer", NameVon(a)), ("partner", NameVon(b)), ("kinder", K.Beziehungen.Kinder(a))), "", beide, beide.Max(AnsehenOderEhrung), true);
    }

    // ---- Lesungen (P254) ----------------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Einen Monat vor Schluss meldet sich der Verlag, wenn noch welche fehlen. So lange vorher steht der Termin auch im Kalender.</summary>
    private void LesungStehtAn(int fahrt, bool film)
    {
        if (!K.SpielerLebt || _lesungen.FirstOrDefault(l => l.Fahrt == fahrt && l.Film == film && l.Wer == K.Spieler) is not { } l || l.Soll - (int)l.Gemacht is not (> 0 and var fehlen) || K.Leute.KrankBis(l.Wer) is { } krank && krank >= l.Bis) return;
        FrageMit("lesung", Ruhmtexte.Von(film ? "karriere_ruhm.frage_lesung_film" : "karriere_ruhm.frage_lesung_buch", ("zahl", fehlen), ("ziel", Bergname(_touren[_stoff[fahrt]].Ziel)), ("bis", l.Bis.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), ("urlaub", Lesetage(l, fehlen).Count(x => x.AuchArbeit))), new[] { "lesung_halten", "lesung_selbst", "lesung_ausfallen" }, "lesung_halten", "lesung_ausfallen", 14, 0, fahrt, film ? "film" : "buch");
    }
    private void PlantLesungen(int fahrt, bool film)
    {
        int ich = K.Spieler; if (_lesungen.FirstOrDefault(l => l.Fahrt == fahrt && l.Film == film && l.Wer == ich) is not { } l) return;
        foreach (var (t, auchArbeit) in Lesetage(l, l.Soll - (int)l.Gemacht)) if (!auchArbeit || K.Geld.NimmFrei(ich, t, t)) K.Kalender.SetzeTag(t, new Tagesplan(new Karriere.Tat("lesung")));
    }
    /// <summary>Diese Tage nimmt das Spiel für die Lesungen: zuerst freie, dann auch welche, an denen er sonst arbeitet und dafür Urlaub braucht. Ändert nichts.</summary>
    private List<(DateOnly Tag, bool AuchArbeit)> Lesetage(Lesereise l, int n)
    {
        int ich = K.Spieler; var tage = new List<(DateOnly, bool)>();
        foreach (bool auchArbeit in new[] { false, true }) for (var t = K.Heute.AddDays(1); tage.Count < n && t < l.Bis; t = t.AddDays(1)) if (!K.Kalender.Einzeln(t) && K.Geld.Arbeitet(ich, t) == auchArbeit && K.Fahrten.Frei(ich, t, t.AddDays(1))) tage.Add((t, auchArbeit));
        return tage;
    }

    // ---- Hall of Fame (P292) --------------------------------------------------------------------------------------------------------------------------------------------------------

    private void InDieHalle(int wer)
    {
        if (!K.SpielerLebt) return; if (wer == K.Spieler) { FrageMit("hall_of_fame", Ruhmtexte.Von("karriere_ruhm.frage_hall_of_fame", ("alter", K.Bestand.Alter(wer)), ("touren", TourenVon(wer).Count)), new[] { "freuen", "interview_geben" }, "freuen", "freuen", 14); return; }
        if (K.Bestand.Lebt(wer) && K.Beziehungen.Kennt(K.Spieler, wer)) FrageMit("gratulieren", Ruhmtexte.Von("karriere_ruhm.frage_gratulieren", ("wer", NameVon(wer))), new[] { "gratulieren", "weiterblaettern" }, "gratulieren", "weiterblaettern", 14, wer);
    }
    /// <summary>Bezahlt wie jedes Interview, erzählt wird von der besten Tour.</summary>
    private void InterviewZurEhrung()
    {
        int ich = K.Spieler, fahrt = Leistungen(ich).FirstOrDefault(l => l.FahrtNr > 0 && _stoff.ContainsKey(l.FahrtNr))?.FahrtNr ?? 0; int geld = Ganz(V.G.Interviewgeld(fahrt > 0 ? Erzaehlwert(ich, fahrt) : V.G.WertDerTour(Ruhm(ich), 0))); if (geld > 0) K.Geld.Bekomme(ich, geld, Einnahme.Presse);
        if (fahrt > 0) Mehr(ich, fahrt, Vermarktung.Interviews, V.Interviews);
    }

    // ---- Gegen die Rechte (P294) -----------------------------------------------------------------------------------------------------------------------------------------------------

    private static string Rechteschluessel(int wer, int fahrt) => wer + "," + fahrt;
    private void GegenDieRechte(GegenRechteVeroeffentlicht m)
    {
        if (K.Spieler == 0) return; string key = Rechteschluessel(m.Wer, m.FahrtNr); if (_gegenRechte.TryGetValue(key, out bool laesst)) { if (laesst && m.Leiter == K.Spieler) GibGeldZurueck(m.Wer, m.Betrag); return; } _gegenRechte[key] = false;
        string ziel = K.Fahrten.Finde(m.FahrtNr)?.Ziel ?? (_stoff.TryGetValue(m.FahrtNr, out int i) ? _touren[i].Ziel : ""); var beide = new[] { m.Wer, m.Leiter }; Melden(Newsart.Streit, Ruhmtexte.Von("karriere_ruhm.news_gegen_rechte", ("wer", NameVon(m.Wer)), ("leiter", NameVon(m.Leiter)), ("ziel", Bergname(ziel))), "", beide, beide.Max(AnsehenOderEhrung), true);
        if (m.Leiter == K.Spieler && K.SpielerLebt && m.Betrag > 0 && K.Bestand.Lebt(m.Wer)) FrageMit("rechte_geld", Ruhmtexte.Von("karriere_ruhm.frage_rechte_geld", ("wer", NameVon(m.Wer)), ("ziel", Bergname(ziel)), ("betrag", m.Betrag)), new[] { "geld_verlangen", "geld_lassen" }, "geld_verlangen", "geld_verlangen", 14, m.Wer, m.FahrtNr, m.Betrag.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
    private void GibGeldZurueck(int wer, int betrag) { if (betrag <= 0 || !K.SpielerLebt || !K.Bestand.Lebt(wer)) return; K.Geld.Muss(K.Spieler, betrag, Zahlgrund.Sonstiges); K.Geld.Bekomme(wer, betrag, Einnahme.Sonstiges); }

    // ---- Ein alter Bekannter ist gestorben, nicht am Berg (P299) -----------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer den Toten und den Spieler kannte, wird am Todestag festgehalten. Kommt die Nachricht nach mehr als zwei Wochen, ist die Beerdigung vorbei.</summary>
    private void FrageBeerdigung(Nachricht n)
    {
        if (n.Art != Postart.Gestorben || n.Ziel.Length > 0 || !_freundeVon.ContainsKey(n.Ueber) || K.Bestand.Finde(n.Ueber)?.Todestag is not { } am) return; bool noch = K.Heute.DayNumber - am.DayNumber <= 14 && K.Lage == Lebenslage.Zuhause;
        FrageMit("beerdigung", Ruhmtexte.Von(noch ? "karriere_ruhm.frage_beerdigung" : "karriere_ruhm.frage_beerdigung_vorbei", ("wer", NameVon(n.Ueber)), ("alter", K.Bestand.Alter(n.Ueber)), ("tage", K.Heute.DayNumber - am.DayNumber)), noch ? new[] { "hingehen", "schreiben", "nichts_tun" } : new[] { "schreiben", "nichts_tun" }, noch ? "hingehen" : "schreiben", "nichts_tun", 7, 0, n.Ueber);
    }
    private void NimmtAbschied(int wer, string wahl)
    {
        if (wahl == "hingehen") { K.Geld.NimmFrei(K.Spieler, K.Heute.AddDays(1), K.Heute.AddDays(1)); Abschied(wer, 0); return; }
        // Ein Brief geht an den, der dem Spieler von den Freunden des Toten am nächsten steht
        if (wahl == "schreiben" && _freundeVon.GetValueOrDefault(wer, Array.Empty<int>()).Where(w => K.Bestand.Lebt(w) && K.Beziehungen.Kennt(w, K.Spieler)).OrderByDescending(Nah).ThenBy(w => w).FirstOrDefault() is > 0 and var einer) K.Beziehungen.Redet(einer); _freundeVon.Remove(wer);
    }

    private void SchreibeEreignisse(JsonObject teil)
    {
        if (_warum.Count > 0) teil["warum"] = new JsonArray(_warum.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray()); if (_geteilt.Count > 0) teil["geteilt"] = Zahlen(_geteilt.SelectMany(x => new[] { x.Key, x.Value }));
        if (_gegenRechte.Count > 0) teil["gegen_rechte"] = new JsonArray(_gegenRechte.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
    }
    private void LiesEreignisse(JsonObject teil)
    {
        foreach (var x in (teil["warum"]?.AsArray() ?? new JsonArray()).Chunk(2)) _warum[x[0]!.GetValue<int>()] = x[1]!.GetValue<string>(); foreach (var x in (teil["geteilt"]?.AsArray() ?? new JsonArray()).Chunk(2)) _geteilt[x[0]!.GetValue<int>()] = x[1]!.GetValue<int>();
        foreach (var x in (teil["gegen_rechte"]?.AsArray() ?? new JsonArray()).Chunk(2)) _gegenRechte[x[0]!.GetValue<string>()] = x[1]!.GetValue<bool>();
    }
}
