using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Home: was ansteht, die Woche, Geld, Form und Familie (oberflaeche/home.png, P77, P304).</summary>
public sealed class ZuhauseSeite : Blattseite
{
    internal ZuhauseSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Zuhause, "Home, was ansteht und wie es zuhause läuft (P77, P304)",
        new Angabe("fragen", Typ.Liste, "offene Fragen, je nr, von, text, bis und antworten (Liste fertiger Texte)"),
        new Angabe("woche", Typ.Liste, "This week, sieben Tage ab Montag, je datum, tag (Kürzel), abstand (Tage ab heute), arbeit (ja oder nein), einzeln (ja, wenn nur dieser Tag anders ist), erste und zweite (je was, angabe und name, zweite kann leer sein)"),
        new Angabe("angebot", Typ.Liste, "Kennungen, die man in den Wochenplan legen kann"),
        new Angabe("halte", Typ.Liste, "Bei was das Spiel anhält, je grund, name, an und fest (ja, wenn es sich nicht abschalten lässt)"), new Angabe("halte_titel", Typ.Text, "Überschrift über den Häkchen"))
    {
        Entscheidung("antworten", "Eine Frage beantworten (Antwort werte)", d => { K.Fragen.Beantworte(Zahl(d, "nr"), Zahl(d, "wahl")); return null; }, new Angabe("nr", Typ.Zahl, "Nummer der Frage"), new Angabe("wahl", Typ.Zahl, "Stelle der Antwort ab 0"));
        var tag = new[] { new Angabe("tag", Typ.Zahl, "Abstand in Tagen ab heute"), new Angabe("erste", Typ.Text, "Kennung"), new Angabe("erste_angabe", Typ.Text, "etwa die Fähigkeit, sonst leer"), new Angabe("zweite", Typ.Text, "Kennung, leer für einen ganzen Tag"), new Angabe("zweite_angabe", Typ.Text, "wie bei der ersten") };
        Entscheidung("tag_setzen", "Nur diesen Tag anders belegen (Antwort werte)", d => { if (!Vorbei) K.Kalender.SetzeTag(Datum(d), Plan(d)); return null; }, tag);
        Entscheidung("wochentag_setzen", "Diesen Wochentag von jetzt an so belegen (Antwort werte)", d => { if (!Vorbei) K.Kalender.SetzeWochentag(Datum(d).DayOfWeek, Plan(d)); return null; }, tag);
        Entscheidung("tag_wie_immer", "An diesem Tag gilt wieder der Wochenplan (Antwort werte)", d => { if (!Vorbei) K.Kalender.SetzeTag(Datum(d), null); return null; }, tag[0]);
        Auswahl("halt_setzen", "Bei diesem Grund anhalten oder nicht (Antwort werte)", d =>
        {
            if (Enum.TryParse<Anhaltegrund>(Text(d, "grund"), true, out var g) && !Kalender.Immer.Contains(g)) K.Kalender.SetzeHalt(g, d["an"]!.GetValue<bool>());
            return null;
        }, new Angabe("grund", Typ.Text, "Kennung des Grunds"), new Angabe("an", Typ.Wahrheit, "ja oder nein"));
        Auswahl("rueckblick_gelesen", "Der Rückblick ist gelesen (Antwort werte)", _ => { K.Rueckblick.Gelesen(); return null; });

        DateOnly Datum(JsonObject d) => K.Heute.AddDays(Math.Clamp(Zahl(d, "tag"), 0, 366));
        static Tagesplan Plan(JsonObject d) => new(new Tat(Text(d, "erste"), Text(d, "erste_angabe")), Text(d, "zweite") is { Length: > 0 } z ? new Tat(z, Text(d, "zweite_angabe")) : null);
    }

    private static readonly Faehigkeit[] Rostet = { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer, Faehigkeit.Kraft };
    private const int Hoechstens = 3;
    private Seitenthema? Th => K.Seiten as Seitenthema;

    protected override IEnumerable<Block> Bloecke()
    {
        int ich = K.Spieler; if (!K.SpielerLebt) { yield return EndeBlock; yield break; }
        yield return Jetzt(ich); if (Fuehrung(ich) is { } fuehrung) yield return fuehrung; if (Rueckblick() is { } rueck) yield return rueck;
        // Mitten in einer Fahrt steht hier die laufende, und von ihr aus geht es weiter (WM-FUNDE, O F4 und S F28)
        if (K.Fahrten.Laufende(ich) is { } jetzt) yield return new Block("laeuft", T("karriere_reise.ort_" + jetzt.Stand.ToString().ToLowerInvariant(), ("berg", Bergname(jetzt.Ziel))), "rechts", true, new[] { new Blattzeile(T("karriere_reise.daheim_am"), F.Tag(jetzt.Rueckkehr)), new Blattzeile(T("karriere_fahrt.wer"), jetzt.Leute.Any(w => w != ich && K.Bestand.Lebt(w)) ? Namen(jetzt.Leute.Where(w => w != ich && K.Bestand.Lebt(w)), 4) : T("karriere_fahrt.allein")) }, Zu("zur_reise", T("karriere_zuhause.ansehen"), Karriereseitennamen.Reise) with { Haupt = true }) { Foto = Foto(jetzt.Ziel, jetzt.Route, Th?.Linien.GetValueOrDefault(jetzt.Nr)) };
        var naechste = K.Fahrten.Naechste(ich); if (naechste is not null) yield return new Block("naechste", T("karriere_zuhause.naechste"), "rechts", true, new[] { new Blattzeile(T("karriere_fahrt.wann"), Von(naechste.Abreise, naechste.Rueckkehr)), new Blattzeile(T("karriere_fahrt.wer"), naechste.Leute.Count > 1 ? Namen(naechste.Leute.Where(w => w != ich), 4) : T("karriere_fahrt.allein")) }, Oeffne(naechste.Nr, "fahrt")) { Foto = Foto(naechste.Ziel, naechste.Route, Th?.Linien.GetValueOrDefault(naechste.Nr)) };
        yield return new Block("arbeit", T("karriere_zuhause.arbeit"), "links", false, new[]
        {
            new Blattzeile(T("karriere_zuhause.beruf"), Kern.Texte.Hole(Geldtexte.Beruf(K.Geld.Beruf(ich)))), new Blattzeile(T("karriere_zuhause.lohn"), M(K.Geld.Lohn(ich))),
            new Blattzeile(T("karriere_zuhause.uebrig"), M(K.Geld.Ueberschuss(ich)), K.Geld.Ueberschuss(ich) < 0 ? "achtung" : ""), new Blattzeile(T("karriere_zuhause.urlaub"), Tage(K.Geld.Urlaubsrest(ich, K.Heute.Year))),
        }) { Hin = Zu("zu_arbeit", "", Karriereseitennamen.Arbeit) };
        yield return Gesund(ich);
        var familie = new List<Blattzeile> { new(T("karriere_zuhause.partner", Frau(K.Beziehungen.PartnerNummer(ich))), Partner(ich)) }; if (K.Beziehungen.Kinder(ich) is > 0 and var kinder) familie.Add(new(T("karriere_zuhause.kinder"), F.Zahl(kinder))); yield return new Block("familie", T("karriere_zuhause.familie"), "rechts", false, familie) { Hin = Zu("zu_familie", "", Karriereseitennamen.Familie) };
        // Die übrigen Seiten, die zum Leben zuhause gehören. Sie stehen unter der Woche
        yield return new Block("wege", "", "links", false, Array.Empty<Blattzeile>(), new[] { Karriereseitennamen.Woche, Karriereseitennamen.Kalender, Karriereseitennamen.Post, Karriereseitennamen.Tagebuch, Karriereseitennamen.Ausruestung, Karriereseitennamen.Wohnung }.Select(s => Zu("zu" + s["karriere".Length..], T(s + ".titel"), s)).ToArray());
    }

    private Knopf Oeffne(int nr, string id) => new(id + nr, T("karriere_zuhause.ansehen"), () => { A.Fahrt = nr; return Karriereseitennamen.Fahrt; });

    /// <summary>Höchstens drei Dinge (P304): was zu entscheiden ist, die früheste Frist, was für den nächsten Termin fehlt, was nachlässt. Sonst steht da, was man tun könnte.</summary>
    private Block Jetzt(int ich)
    {
        // Ist die Karriere vorbei, steht hier nicht "nichts geplant", sondern der Weg zum Rückblick (WM-NACHFIX, 5B N7)
        if (Vorbei) return new Block("jetzt", T("karriere_zuhause.jetzt"), "breit", true, new[] { new Blattzeile(T("karriere_zuhause.vorbei"), "", "", new Knopf("rueckschau", T("karriere_zuhause.rueckschau"), () => Karriereseitennamen.Ende, "", true) { NurAnsehen = true }) });
        var l = new List<Blattzeile>(); foreach (var q in K.Fragen.Offen.OrderBy(q => q.Bis)) l.Add(new Blattzeile(Kern.Texte.Hole(q.Text), T("karriere_zuhause.antworte_bis", ("tag", F.TagMonat(q.Bis))), "", new Knopf("frage" + q.Nr, T("karriere_zuhause.antworten"), () => { A.Frage = q.Nr; return Karriereseitennamen.Frage; }, "", true)) { Gesicht = q.Von != 0 && K.Bestand.Finde(q.Von) is not null ? q.Von : 0 });
        if (K.Zeit.ImKrankenhaus(ich) is { } entlassen) l.Insert(0, new Blattzeile(T("karriere_zuhause.krankenhaus"), T("karriere_zuhause.krankenhaus_bis", ("tag", F.TagMonat(entlassen)))));
        else if (K.Zeit.HeimAm(ich) is { } daheim) l.Insert(0, new Blattzeile(T("karriere_zuhause.faehrt_heim", ("berg", Bergname(K.Zeit.WohntBei(ich)))), T("karriere_zuhause.faehrt_heim_bis", ("tag", F.TagMonat(daheim)))));
        else if (K.Zeit.WohntBei(ich) is { Length: > 0 } dort) { var (tage, kosten) = K.Zeit.Heimweg(ich); l.Add(new Blattzeile(T("karriere_zuhause.dort", ("berg", Bergname(dort))), T("karriere_zuhause.heimweg", ("tage", Tage(tage)), ("m", M(kosten))), "", new[] { new Knopf("heim", T("karriere_zuhause.heimfahren"), () => { K.Verteiler.Schritt(() => K.Planung.FahrHeim(ich)); return Zeitlauf.Hin(K, Name); }), Zu("heimweg", T("karriere_anreise.waehlen"), Karriereseitennamen.Anreise, () => A.Anreise = -1) }.Take(K.Zeit.Heimwege().Count < 2 ? 1 : 2).ToArray())); }
        foreach (var f in K.Fahrten.Von(ich).Where(f => f.Stand == Fahrtstand.Geplant)) foreach (var x in K.Expeditionen.Fristen(f.Nr).Where(x => !x.Erledigt).OrderBy(x => x.Bis).Take(1)) l.Add(new Blattzeile(T("karriere_fahrt.frist_" + x.Art.ToString().ToLowerInvariant()), T("karriere_zuhause.frist", ("berg", Bergname(f.Ziel)), ("tag", F.TagMonat(x.Bis))), "", Oeffne(f.Nr, "frist")));
        foreach (var f in Rostet) if (K.Leute.FehltForm(ich, f) >= 1) l.Add(new Blattzeile(T("karriere_zuhause.laesst_nach", ("was", T(Bezeichnungen.Schluessel(f)))), T("karriere_zuhause.form_weg", ("punkte", F.Zahl(K.Leute.FehltForm(ich, f), 1))), "achtung"));
        if (l.Count == 0 && K.Fahrten.Laufende(ich) is { } unterwegs) l.Add(new Blattzeile(T(unterwegs.Stand == Fahrtstand.AmBerg ? "karriere_zuhause.am_berg_weiter" : "karriere_reise.ort_" + unterwegs.Stand.ToString().ToLowerInvariant(), ("berg", Bergname(unterwegs.Ziel))), "", "", Zu("weiter_reise", T("karriere_zuhause.zur_reise"), Karriereseitennamen.Reise) with { Haupt = true }));
        else if (l.Count == 0) l.Add(new Blattzeile(T(K.Fahrten.Naechste(ich) is null ? "karriere_zuhause.nichts" : "karriere_zuhause.ruhig"), "", "", K.Fahrten.Naechste(ich) is null ? new[] { new Knopf("planen", T("karriere_zuhause.tour_planen"), () => { A.Plan = new Tourplan(); return Karriereseitennamen.Tour; }, "", true) } : Array.Empty<Knopf>()));
        return new Block("jetzt", T("karriere_zuhause.jetzt"), "breit", true, l.Take(Hoechstens).ToArray());
    }

    /// <summary>Was man heute führt, und die Einstellung für alle Führungen (P90).</summary>
    private Block? Fuehrung(int ich)
    {
        if (K.Geld.Beruf(ich) != Berufe.Bergfuehrer || Th is not { } th) return null; var z = new List<Blattzeile> { new(T("karriere_zuhause.fuehr_alle"), T(th.FuehrtSelbst ? "karriere_zuhause.fuehr_selbst" : "karriere_zuhause.fuehr_nicht")) { Id = "fuehrt", Pfeile = _ => th.FuehrtSelbst = !th.FuehrtSelbst, Liste = new[] { T("karriere_zuhause.fuehr_nicht"), T("karriere_zuhause.fuehr_selbst") }, Stelle = th.FuehrtSelbst ? 1 : 0 } };
        var knoepfe = Array.Empty<Knopf>(); if (Fuehrungstag.Heute(K) is not { } f) z.Add(new(T("karriere_zuhause.fuehr_heute"), T("karriere_zuhause.fuehr_keine")));
        else
        {
            z.Add(new(T("karriere_zuhause.fuehr_heute"), f.Skikurs ? T("karriere_zuhause.fuehr_ski") : Bergname(f.Ziel))); z.Add(new(T("karriere_zuhause.fuehr_kunden"), string.Join(", ", f.Kunden)));
            if (f.Von != A.Uebersprungen) knoepfe = new[] { new Knopf("fuehren", T("karriere_zuhause.fuehr_los"), () => (Kern.Werte as Spiel.Spielwerte)?.KarriereFuehre(f) ?? null, f.Skikurs ? T("karriere_zuhause.fuehr_kein_berg") : !K.Zeit.HatKarte(f.Ziel) ? T("karriere_reise.ohne_karte") : "", th.FuehrtSelbst), new Knopf("nicht_fuehren", T("karriere_zuhause.fuehr_weg"), () => { A.Uebersprungen = f.Von; return null; }) };
        }
        return new Block("fuehrung", T("karriere_zuhause.fuehrung"), "links", false, z, knoepfe);
    }

    private string Partner(int ich) => !K.Beziehungen.HatPartner(ich) ? T("karriere_zuhause.allein") : K.Beziehungen.PartnerNummer(ich) is > 0 and var p ? NameVon(p) : T(K.Beziehungen.Partner?.Verheiratet is null ? "karriere_zuhause.zusammen" : "karriere_zuhause.verheiratet");

    private Block Gesund(int ich)
    {
        var z = new List<Blattzeile> { K.Leute.KrankBis(ich) is { } bis ? new(T("karriere_zuhause.gesundheit"), T("karriere_zuhause.krank", ("tag", F.TagMonat(bis))), "achtung") : new(T("karriere_zuhause.gesundheit"), T("karriere_zuhause.gesund"), "ok") };
        int gut = z.Count; foreach (var f in Rostet) if (K.Leute.FehltForm(ich, f) is >= .05 and var weg) z.Add(new(T(Bezeichnungen.Schluessel(f)), T("karriere_zuhause.form_weg", ("punkte", F.Zahl(weg, 1))), weg >= 1 ? "achtung" : "")); if (z.Count == gut) z.Add(new(T("karriere_zuhause.kletterform"), T("karriere_zuhause.form_gut")));
        return new Block("form", T("karriere_zuhause.form"), "rechts", false, z);
    }

    private Block? Rueckblick() => K.Rueckblick.Zeilen.Count == 0 ? null : new Block("rueckblick", T("karriere_zuhause.rueckblick"), "links", true, K.Rueckblick.Zeilen.TakeLast(6).Select(z => new Blattzeile(Kern.Texte.Hole(z.Text), F.TagMonat(z.Tag))).ToArray(), new Knopf("gelesen", T("karriere_zuhause.gelesen"), () => { K.Rueckblick.Gelesen(); return null; }));

    protected override void Mehr(JsonObject o)
    {
        int ich = K.Spieler; bool lebt = K.SpielerLebt; var montag = K.Heute.AddDays(-(((int)K.Heute.DayOfWeek + 6) % 7));
        o["fragen"] = Liste(K.Fragen.Offen.Select(f => new JsonObject { ["nr"] = f.Nr, ["von"] = NameVon(f.Von), ["text"] = Kern.Texte.Hole(f.Text), ["bis"] = F.TagMonat(f.Bis), ["antworten"] = Texte(f.Antworten.Select(Kern.Texte.Hole)) }));
        o["woche"] = Liste(Enumerable.Range(0, lebt ? 7 : 0).Select(i =>
        {
            var t = montag.AddDays(i); var b = K.Kalender.Am(t); var f = K.Fahrten.Von(ich).FirstOrDefault(f => f.Abreise <= t && t < f.Rueckkehr); bool fort = f is null && t < K.Heute && (K.Zeit.ImKrankenhaus(ich) ?? K.Zeit.HeimAm(ich)) is not null;      // die Tage davor war er schon nicht zuhause
            string weg = f is not null || t < K.Heute ? "" : t < K.Zeit.ImKrankenhaus(ich) ? T("karriere_zuhause.tag_krankenhaus") : t < K.Zeit.HeimAm(ich) ? T("karriere_zuhause.tag_heimreise") : "";
            JsonObject Als(Tat? x) => x is null ? new JsonObject() : new JsonObject { ["was"] = x.Was, ["angabe"] = x.Angabe, ["name"] = Tatname(x) };
            bool arbeit = K.Geld.Arbeitet(ich, t); return new JsonObject { ["datum"] = F.TagMonat(t), ["tag"] = F.Wochentag(t), ["abstand"] = t.DayNumber - K.Heute.DayNumber, ["arbeit"] = arbeit, ["einzeln"] = K.Kalender.Einzeln(t), ["erste"] = fort ? new JsonObject() : weg.Length > 0 ? new JsonObject { ["was"] = "fahrt", ["angabe"] = "", ["name"] = weg } : f is null ? Als(b.Erste) : new JsonObject { ["was"] = "fahrt", ["angabe"] = "", ["name"] = Bergname(f.Ziel) }, ["zweite"] = f is null && weg.Length == 0 && !fort && !arbeit ? Als(b.Zweite) : new JsonObject() };
        }));
        o["angebot"] = Texte(K.Kalender.Angebot.Order(StringComparer.Ordinal));
        o["halte"] = Liste(Enum.GetValues<Anhaltegrund>().Select(g => new JsonObject { ["grund"] = g.ToString().ToLowerInvariant(), ["name"] = Kalender.Immer.Contains(g) ? "" : T("karriere_zuhause.grund_" + g.ToString().ToLowerInvariant()), ["an"] = K.Kalender.HaeltBei(g), ["fest"] = Kalender.Immer.Contains(g) }));
        o["halte_titel"] = T("karriere_zuhause.anhalten_bei");
    }
    private string Tatname(Tat x)
    {
        int i = Array.IndexOf(Begriffe.FaehigkeitCodes.ToArray(), x.Angabe); if (x.Was == "training" && i >= 0) return T("karriere_zuhause.tat_training_was", ("was", T(Bezeichnungen.Schluessel((Faehigkeit)i))));
        return Kern.Texte.Gibt("karriere_zuhause.tat_" + x.Was) ? T("karriere_zuhause.tat_" + x.Was) : x.Was;
    }
}

/// <summary>
/// Ein Blatt über der Seite, auf der man gerade ist (oberflaeche/question.png): eine Frage aus der Welt, oder was am Berg dazwischenkam (Anfragen 19 und 77). Man darf sie liegen lassen, bis die Frist da ist.
/// </summary>
public sealed class FragenSeite : Karriereseite
{
    internal FragenSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Frage, "Eine Frage an den Spieler, sie liegt über der Seite darunter",
        new Angabe("name", Typ.Text, "wer fragt, leer wenn niemand"), new Angabe("gesicht", Typ.Objekt, "sein Kopf, sonst leer"), new Angabe("text", Typ.Text, "die Frage"), new Angabe("bis", Typ.Text, "bis wann man antworten kann, leer ohne Frist"), new Angabe("vorschlag", Typ.Zahl, "Stelle der Antwort, die die eigene Figur nähme, sonst -1"), new Angabe("gedanke", Typ.Text, "die Worte dazu, leer ohne"),
        new Angabe("antworten", Typ.Liste, "fertige Texte"), new Angabe("spaeter", Typ.Text, "Beschriftung zum Liegenlassen, leer, wenn man jetzt antworten muss"), new Angabe("mehr", Typ.Text, "wie viele Fragen danach noch kommen, leer ohne"))
    {
        Entscheidung("antwort", "Eine Antwort (Antwort zeige)", d => Antworte(Zahl(d, "nr")), new Angabe("nr", Typ.Zahl, "Stelle der Antwort ab 0"));
        Auswahl("schliessen", "Später oder das Kreuz (Antwort zeige mit der Seite darunter)", _ => Spaeter());
    }
    private Seitenthema? Th => K.Seiten as Seitenthema;
    private Karrierefrage? Jetzt => K.Fragen.Finde(A.Frage) ?? K.Fragen.Offen.Where(f => Th?.Gezeigt.Contains(f.Nr) != true).OrderBy(f => f.Bis).FirstOrDefault() ?? K.Fragen.Offen.OrderBy(f => f.Bis).FirstOrDefault();
    private IEnumerable<Karrierefrage> Neue(long ausser) => K.Fragen.Offen.Where(f => f.Nr != ausser && Th?.Gezeigt.Contains(f.Nr) != true);

    protected override void Fuelle(JsonObject o)
    {
        if (Th?.Vorfall is { } v)
        {
            o["vorschlag"] = -1; var f = K.Fahrten.Finde(v.Fahrt); string art = v.Erwischt ? "erwischt" : v.Art.ToString().ToLowerInvariant(); (o["name"], o["gesicht"], o["bis"], o["gedanke"], o["spaeter"], o["mehr"]) = ("", new JsonObject(), "", "", "", "");
            o["text"] = T("karriere_frage.vorfall_" + art, ("berg", f is null ? "" : Bergname(f.Ziel))) + (v.Tote > 0 ? " " + T(v.Tote == 1 ? "karriere_frage.vorfall_tot" : "karriere_frage.vorfall_tote", ("zahl", v.Tote)) : ""); o["antworten"] = Texte(new[] { T(v.Art == Zwischenfallart.Raub ? "karriere_frage.weiter" : "karriere_frage.heim") }); return;
        }
        var q = Jetzt; o["name"] = q is null ? "" : NameVon(q.Von); o["gesicht"] = q is not null && K.Bestand.Finde(q.Von) is not null ? Gesicht(q.Von) : new JsonObject(); o["text"] = q is null ? T("karriere_frage.nichts") : Kern.Texte.Hole(q.Text); o["bis"] = q is null ? "" : T("karriere_zuhause.antworte_bis", ("tag", F.TagMonat(q.Bis)));
        o["gedanke"] = q is null ? "" : T("karriere_frage.gedanke", ("name", K.Bestand.Finde(K.Spieler)?.Kletterer.Vorname ?? "")); o["vorschlag"] = q?.Vorschlag ?? -1; o["antworten"] = Texte(q?.Antworten.Select(Kern.Texte.Hole) ?? Array.Empty<string>()); o["spaeter"] = q is null ? T("karriere_frage.schliessen") : q.Bis <= K.Heute ? "" : T("karriere_frage.spaeter");
        int mehr = q is null ? 0 : Neue(q.Nr).Count(); o["mehr"] = mehr == 0 ? "" : T(mehr == 1 ? "karriere_frage.noch_eine" : "karriere_frage.noch", ("zahl", mehr));
    }

    private string? Antworte(int nr)
    {
        if (Th?.Vorfall is not null) return (Kern.Werte as Spiel.Spielwerte)?.KarriereVorfallVorbei() ?? Darunter(); if (Jetzt is not { } q || nr < 0 || nr >= q.Antworten.Count) return null; bool selbst = q.Art == "planung/tour" && q.Antworten[nr].Schluessel == "karriere_planung.selbst_planen";
        K.Fragen.Beantworte(q.Nr, nr); A.Frage = 0; if (selbst && K.Lage == Lebenslage.Zuhause) { A.Plan = new Tourplan(); return Karriereseitennamen.Tour; } return Neue(0).Any() ? null : Darunter();
    }
    private string? Spaeter()
    {
        if (Th?.Vorfall is not null) return null; if (Jetzt is { } q) { if (q.Bis <= K.Heute) return null; Th?.Gezeigt.Add(q.Nr); } A.Frage = 0; return Neue(0).Any() ? null : Darunter();
    }
    /// <summary>Die Seite darunter, oder die richtige, wenn man durch die Antwort jetzt woanders ist.</summary>
    private string Darunter() { var w = Kern.Werte as Spiel.Spielwerte; if (w is { Karrierefahrt: > 0 } || W.TourLaeuft) return w?.KarriereSchritt() ?? w!.TourSeiteKarriere; return Zeitlauf.Hin(K, Kern.Ablauf.Seite) ?? Kern.Ablauf.Seite; }
}
