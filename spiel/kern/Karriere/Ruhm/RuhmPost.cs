using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Was den Spieler persönlich angeht (P194). Wer sich meldet und wie schnell, hängt von der Beziehung ab
public sealed partial class Ruhmthema
{
    private readonly List<Nachricht> _post = new(); private readonly SortedDictionary<long, Nachricht> _unterwegs = new(); private long _naechstePost = 1;
    private double _eng, _bekannt; private int _telegrammBis, _emailAb, _postHoechstens;
    public IReadOnlyList<Nachricht> Post => _post;
    public void Gelesen(long nr) { int i = _post.FindIndex(p => p.Nr == nr); if (i >= 0) _post[i] = _post[i] with { Gelesen = true }; }

    private void VerbindePost()
    {
        var d = R.D.GetProperty("post"); (_eng, _bekannt) = (d.GetProperty("eng_ab").GetDouble(), d.GetProperty("bekannt_ab").GetDouble()); (_telegrammBis, _emailAb, _postHoechstens) = (d.GetProperty("telegramm_bis").GetInt32(), d.GetProperty("email_ab").GetInt32(), d.GetProperty("hoechstens").GetInt32());
        Faellig("ruhm/post", v => { if (_unterwegs.Remove(v.Zahl, out var n)) Bringe(n); });
        Auf<FahrtVorbei>(m => { if (K.Spieler != 0 && m.Fahrt.Leute.Contains(K.Spieler)) { var l = _imKasten.ToArray(); _imKasten.Clear(); foreach (var n in l) Bringe(n); } });
        Auf<Gestorben>(m => { if (MeinPartner(m.Wer) && !WarDabei(m.Wer) && m.Art is not (Todesart.AmBerg or Todesart.Verschollen)) _freundeVon[m.Wer] = K.Beziehungen.Bekannte(K.Spieler).Where(w => w != m.Wer && K.Beziehungen.Kennt(w, m.Wer)).ToArray(); if (MeinPartner(m.Wer) && !WarDabei(m.Wer)) Erfahre(Postart.Gestorben, m.Wer, m.Art is Todesart.AmBerg && m.Ziel.Length > 0 ? "karriere_ruhm.post_tot_berg" : m.Art == Todesart.Verschollen ? "karriere_ruhm.post_verschwunden" : "karriere_ruhm.post_tot", m.Ziel); });
        Auf<Verletzt>(m => { if (m.Schwere >= 3 && K.Bestand.Lebt(m.Wer) && MeinPartner(m.Wer) && !WarDabei(m.Wer)) Erfahre(Postart.Verletzt, m.Wer, "karriere_ruhm.post_verletzt", K.Fahrten.Laufende(m.Wer)?.Ziel ?? ""); });
        Auf<FahrtGeplant>(m => Geruecht(m.Fahrt)); VerbindeGeruecht();
        Auf<Gestorben>(m => MerkeFreunde(m.Wer));
        K.Fragen.BeiAntwort("ruhm/abschied", (f, wahl) => Abschied((int)f.Zahl, wahl));
    }

    private bool WarDabei(int wer) => K.Fahrten.Laufende(wer) is { } f && f.Leute.Contains(K.Spieler);
    /// <summary>Ist er mit dem Spieler schon einmal geklettert oder mögen sie sich? Nur dann geht es ihn persönlich an.</summary>
    private bool MeinPartner(int wer) => K.SpielerLebt && wer != K.Spieler && K.Beziehungen.Kennt(K.Spieler, wer) && (Nah(wer) >= _bekannt || WarenZusammen(wer));
    private bool WarenZusammen(int wer) => TourenIndex(K.Spieler).Any(i => _touren[i].Oben.Contains(wer) || _touren[i].Dabei.Contains(wer));
    private double Nah(int wer) => K.Beziehungen.Sympathie(K.Spieler, wer);

    /// <summary>Von einem engen Freund erfährt man es gleich, von einem alten Bekannten erst nach Monaten über andere oder gar nicht.</summary>
    private void Erfahre(Postart art, int wer, string text, string ziel)
    {
        double nah = Nah(wer); bool eng = nah >= _eng; var wartet = R.D.GetProperty("post"); if (!eng && Wuerfel.Random() < wartet.GetProperty("nie").GetDouble() * (nah >= _bekannt ? .5 : 1)) return;
        var tage = wartet.GetProperty(eng ? "eng_tage" : nah >= _bekannt ? "bekannt_tage" : "fern_tage"); int von = eng ? wer : Bote(wer);
        // Ein Toter schreibt nicht mehr, dann meldet sich jemand, der beide kennt
        if (art == Postart.Gestorben || von == wer) von = Bote(wer); Schicke(art, eng ? Eilig() : Postweg.Brief, von, wer, ziel, Ruhmtexte.Von(text + (ziel.Length == 0 && text.EndsWith("verletzt", StringComparison.Ordinal) ? "_daheim" : ""), ("wer", NameVon(wer)), ("ziel", Bergname(ziel))), (int)Wuerfel.RandInt(tage[0].GetInt32(), tage[1].GetInt32()));
    }
    public int Nachrichtentage(int wer) { bool eng = Nah(wer) >= _eng; var tage = R.D.GetProperty("post").GetProperty(eng ? "eng_tage" : Nah(wer) >= _bekannt ? "bekannt_tage" : "fern_tage"); int t = (int)Wuerfel.RandInt(tage[0].GetInt32(), tage[1].GetInt32()); return K.Heute.Year >= _emailAb ? Math.Min(t, 1) : t; }
    private int Bote(int ueber) => K.Beziehungen.Bekannte(K.Spieler).Where(w => w != ueber && K.Bestand.Lebt(w) && K.Beziehungen.Kennt(w, ueber)).OrderByDescending(Nah).ThenBy(w => w).FirstOrDefault();
    private Postweg Eilig() => K.Heute.Year <= _telegrammBis ? Postweg.Telegramm : Postweg.Anruf;

    private void Schicke(Postart art, Postweg weg, int von, int ueber, string ziel, TextRef text, int tage)
    {
        if (!K.SpielerLebt) return; if (weg == Postweg.Brief && K.Heute.Year >= _emailAb) { weg = Postweg.EMail; tage = Math.Min(tage, 1); }
        var n = new Nachricht(_naechstePost++, K.Heute.AddDays(tage), art, weg, von, ueber, ziel, text, false); if (tage <= 0) { Bringe(n); return; } _unterwegs[n.Nr] = n; Merke(n.Tag, "ruhm/post", 0, n.Nr);
    }
    private readonly List<Nachricht> _imKasten = new();
    /// <summary>Am Berg kommt nur an, was das Basislager erreicht: ein Telegramm auf einer Expedition. Alles andere liegt zuhause, bis man zurück ist.</summary>
    private void Bringe(Nachricht n)
    {
        if (!K.SpielerLebt) return; if (K.Lage != Lebenslage.Zuhause && !(n.Weg is Postweg.Telegramm or Postweg.Anruf && K.SpielerAmBerg is { Art: Fahrtart.Expedition })) { _imKasten.Add(n); return; }
        _post.Add(n with { Tag = K.Heute }); if (_post.Count > _postHoechstens) _post.RemoveAt(0); Melde(new PostDa(n.VonWem, n.Nr)); if (n.Art == Postart.Gestorben) K.Halte(Anhaltegrund.Gestorben, n.Ueber, n.Text);      // die Todesnachricht hält das Spiel an (Auftraggeber, 01.01.2027)
        FrageBeerdigung(n);
    }

    // ---- Anlässe ---------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Nach einer Tour: Glückwünsche nach einem Rekord, ein Gruß von Freunden, die oben waren, und die Familie, wenn es knapp war.</summary>
    private void TourInDiePost(Fahrt f, Toureintrag t, IReadOnlyList<Chronikeintrag> neu)
    {
        if (!K.SpielerLebt) return; int ich = K.Spieler; string ziel = Bergname(t.Ziel);
        if (f.Leute.Contains(ich))
        {
            var freunde = K.Beziehungen.Bekannte(ich).Where(w => !f.Leute.Contains(w) && Nah(w) >= _eng).OrderByDescending(Nah).ThenBy(w => w).Take(2).ToList(); if (K.Beziehungen.Mentor(ich) is { } m && K.Bestand.Lebt(m) && !f.Leute.Contains(m)) { freunde.Remove(m); freunde.Insert(0, m); }
            bool gross = neu.Any(e => e.Wer.Contains(ich) && e.Art != Chronikart.HoechsterPunkt) || t.Oben.Contains(ich) && Leistungen(ich).FirstOrDefault() is { } l && l.FahrtNr == f.Nr;
            if (gross) foreach (int w in freunde.Take(2)) Schicke(Postart.Glueckwunsch, Postweg.Brief, w, ich, t.Ziel, Ruhmtexte.Von(w == K.Beziehungen.Mentor(ich) ? "karriere_ruhm.post_glueckwunsch_mentor" : "karriere_ruhm.post_glueckwunsch", ("ziel", ziel)), (int)Wuerfel.RandInt(8, 25));
            if (t.Drama) { if (K.Beziehungen.HatPartner(ich)) Schicke(Postart.Sorge, Postweg.Brief, 0, ich, t.Ziel, Ruhmtexte.Von("karriere_ruhm.post_familie", ("ziel", ziel)), (int)Wuerfel.RandInt(1, 5)); else if (freunde.Count > 0 && !gross) Schicke(Postart.Sorge, Postweg.Brief, freunde[0], ich, t.Ziel, Ruhmtexte.Von("karriere_ruhm.post_sorge", ("ziel", ziel)), (int)Wuerfel.RandInt(5, 20)); }
            foreach (int w in t.Tote) if (w != ich) FrageAbschied(w, t.Ziel); return;
        }
        if (t.Oben.Count == 0 || !(neu.Count > 0 || t.Wert >= R.D.GetProperty("post").GetProperty("gruss_ab_wert").GetDouble())) return;
        if (t.Oben.Where(w => K.Bestand.Lebt(w) && K.Beziehungen.Kennt(ich, w) && Nah(w) >= _eng).OrderByDescending(Nah).ThenBy(w => w).FirstOrDefault() is > 0 and var freund) Schicke(Postart.VonEinerTour, Postweg.Brief, freund, freund, t.Ziel, Ruhmtexte.Von("karriere_ruhm.post_gruss", ("ziel", ziel), ("route", Routenname(t.Ziel, t.Route))), (int)Wuerfel.RandInt(5, 20));
    }

    /// <summary>Jemand plant etwas, das der Spieler auch will. Wer beide kennt, erzählt es ihm, solange noch Zeit ist, selbst schneller zu sein, mitzumachen oder abzuwarten.</summary>
    private void Geruecht(Fahrt f)
    {
        if (!K.SpielerLebt || f.Leute.Contains(K.Spieler) || f.Ziel.Length == 0) return; var ich = K.Spieler; if (!K.Planung.Ziele(ich).Append(K.Planung.Lebenstraum(ich)).OfType<Vorsatz>().Any(v => v.Berg == f.Ziel)) return;
        if (NochOffen(f.Ziel, f.Route).Count == 0) return; var d = R.D.GetProperty("post"); double chance = d.GetProperty(f.Leute.Any(w => K.Beziehungen.Kennt(ich, w)) ? "geruecht_bekannt" : "geruecht_fremd").GetDouble(); if (Fest("geruecht", f.Nr) >= chance) return;
        int tage = 5 + (int)(Fest("geruecht_tage", f.Nr) * 25); if (K.Heute.AddDays(tage) >= f.Abreise) tage = Math.Max(0, f.Abreise.DayNumber - K.Heute.DayNumber - 1); int bote = Bote(f.Leiter);
        Schicke(Postart.Geruecht, Postweg.Brief, bote, f.Leiter, f.Ziel, Ruhmtexte.Von("karriere_ruhm.post_geruecht", ("wer", NameVon(f.Leiter)), ("ziel", Bergname(f.Ziel)), ("monat", Ruhmtexte.Schluessel("karriere_ruhm.monat_" + f.Abreise.Month))), tage);
        // Auf eine Bergtour kann er gleich antworten (P194). Bei einer Expedition schreibt man den Leiter an, sobald er die Genehmigung hat (P235)
        if (f.Art == Fahrtart.Tour) Merke(K.Heute.AddDays(tage), "ruhm/geruecht", ich, f.Nr);
    }
    private void VerbindeGeruecht()
    {
        Faellig("ruhm/geruecht", v =>
        {
            if (!K.SpielerLebt || v.Wer != K.Spieler || K.Fahrten.Finde((int)v.Zahl) is not { Stand: Fahrtstand.Geplant } f || f.Leute.Contains(K.Spieler) || !K.Fahrten.Frei(K.Spieler, f.Abreise, f.Rueckkehr) || !K.Beziehungen.DarfFragen(K.Spieler, f.Leiter)) return;
            K.Fragen.Stelle("ruhm/geruecht", Ruhmtexte.Von("karriere_ruhm.frage_geruecht", ("wer", NameVon(f.Leiter)), ("ziel", Bergname(f.Ziel)), ("monat", Ruhmtexte.Schluessel("karriere_ruhm.monat_" + f.Abreise.Month))), new[] { Ruhmtexte.Von("karriere_ruhm.geruecht_mitfragen"), Ruhmtexte.Von("karriere_ruhm.geruecht_schneller"), Ruhmtexte.Von("karriere_ruhm.geruecht_abwarten") }, 0, 2, f.Abreise.AddDays(-1) is var t && t < K.Heute.AddDays(14) ? t : K.Heute.AddDays(14), f.Leiter, f.Nr);
        });
        K.Fragen.BeiAntwort("ruhm/geruecht", (q, w) =>
        {
            if (K.Fahrten.Finde((int)q.Zahl) is not { Stand: Fahrtstand.Geplant } f) return; if (w == 1) { K.Planung.MerkeLinie(K.Spieler, f.Ziel, f.Route); return; } if (w != 0) return;
            bool ja = K.Planung.FragtObErMitkann(f.Nr); K.Beziehungen.VerraetPlan(f.Leiter, K.Spieler, f.Ziel); K.Beziehungen.Notiere(f.Leiter, Ruhmtexte.Von(ja ? "karriere_ruhm.geruecht_ja" : "karriere_ruhm.geruecht_nein", ("wer", NameVon(f.Leiter)), ("ziel", Bergname(f.Ziel))));
        });
    }

    // ---- Ein Toter auf der eigenen Tour (P52, P194) ---------------------------------------------------------------------------------------------------------------

    /// <summary>Einmal gibt es dann eine Szene. ANNAHME: zur Beerdigung gehen, die nächste Tour für ihn machen oder allein sein wollen.</summary>
    private void FrageAbschied(int wer, string ziel) => K.Fragen.Stelle("ruhm/abschied", Ruhmtexte.Von("karriere_ruhm.abschied_frage", ("wer", NameVon(wer)), ("ziel", Bergname(ziel))), new[] { Ruhmtexte.Von("karriere_ruhm.abschied_beerdigung", ("wer", NameVon(wer))), Ruhmtexte.Von("karriere_ruhm.abschied_tour", ("wer", NameVon(wer))), Ruhmtexte.Von("karriere_ruhm.abschied_allein") }, 0, 2, K.Heute.AddDays(14), 0, wer);
    private void Abschied(int wer, int wahl)
    {
        if (!K.SpielerLebt) return; var d = R.D.GetProperty("post").GetProperty("abschied");
        // Wer hingeht, steht den anderen Freunden des Toten danach näher
        if (wahl == 0) foreach (int w in _freundeVon.GetValueOrDefault(wer, Array.Empty<int>())) if (K.Bestand.Lebt(w) && K.Beziehungen.Kennt(w, K.Spieler)) { K.Beziehungen.Aendere(w, K.Spieler, d[0].GetDouble(), d[1].GetDouble()); K.Beziehungen.Aendere(K.Spieler, w, d[0].GetDouble(), d[1].GetDouble()); }
        if (wahl == 1) _fuer = wer;
        _freundeVon.Remove(wer);
    }
    /// <summary>
    /// Wer den Toten kannte und den Spieler kennt. Festgehalten wird es am Todestag, denn am Tag danach vergessen ihn alle, und gefragt wird erst nach der Tour.
    /// </summary>
    private readonly SortedDictionary<int, int[]> _freundeVon = new();
    private void MerkeFreunde(int wer)
    {
        if (!K.SpielerLebt || K.Fahrten.Laufende(K.Spieler) is not { } f || !f.Leute.Contains(wer)) return;
        foreach (int alt in _freundeVon.Keys.Where(t => K.Bestand[t].Todestag is not { } am || am < K.Heute.AddYears(-1)).ToArray()) _freundeVon.Remove(alt);
        _freundeVon[wer] = K.Beziehungen.Bekannte(K.Spieler).Where(w => K.Beziehungen.Kennt(w, wer)).ToArray();
    }
    /// <summary>Für wen der Spieler seine nächste Tour macht. Kommt er oben an, steht es in seinem Rückblick.</summary>
    private int _fuer;
    private void FuerEinenToten(Toureintrag t) { if (_fuer == 0 || !t.Oben.Contains(K.Spieler)) return; K.Rueckblick.Trage(Rueckblickteil.Reisen, Ruhmtexte.Von("karriere_ruhm.tour_fuer", ("wer", NameVon(_fuer)), ("ziel", Bergname(t.Ziel)))); _fuer = 0; }

    private static JsonArray Briefe(IEnumerable<Nachricht> l) => new(l.Select(n => (JsonNode?)new JsonArray(n.Nr, n.Tag.DayNumber, (int)n.Art, (int)n.Weg, n.VonWem, n.Ueber, n.Ziel, Textstand.Schreibe(n.Text), n.Gelesen)).ToArray());
    private static IEnumerable<Nachricht> Briefe(JsonNode? l) => l!.AsArray().Select(n => new Nachricht(n![0]!.GetValue<long>(), DateOnly.FromDayNumber(n[1]!.GetValue<int>()), (Postart)n[2]!.GetValue<int>(), (Postweg)n[3]!.GetValue<int>(), n[4]!.GetValue<int>(), n[5]!.GetValue<int>(), n[6]!.GetValue<string>(), Textstand.Lies(n[7]!.AsArray()), n[8]!.GetValue<bool>()));
    private void SchreibePost(JsonObject teil) { teil["post"] = Briefe(_post); teil["postweg"] = Briefe(_unterwegs.Values); teil["kasten"] = Briefe(_imKasten); teil["postnr"] = _naechstePost; teil["fuer"] = _fuer; if (_freundeVon.Count > 0) teil["freunde_von"] = new JsonArray(_freundeVon.Select(x => (JsonNode?)new JsonArray(x.Key, new JsonArray(x.Value.Select(w => (JsonNode?)w).ToArray()))).ToArray()); }
    private void LiesPost(JsonObject teil) { _post.AddRange(Briefe(teil["post"])); foreach (var n in Briefe(teil["postweg"])) _unterwegs[n.Nr] = n; _imKasten.AddRange(Briefe(teil["kasten"])); _naechstePost = teil["postnr"]!.GetValue<long>(); _fuer = teil["fuer"]!.GetValue<int>(); foreach (var n in teil["freunde_von"]?.AsArray() ?? new JsonArray()) _freundeVon[n![0]!.GetValue<int>()] = n[1]!.AsArray().Select(w => w!.GetValue<int>()).ToArray(); }
}
