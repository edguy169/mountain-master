using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Seiten.Karriere;

// Der dritte Reiter: bei anderen, was man mit ihnen klären kann, beim Partner dazu das gemeinsame Leben, bei einem selbst Liebe und Aufhören (Anfragen 46, 56 und 78).
// Ob etwas geht, sagt der Kern vorher (Hindernis). Was der andere antwortet, steht danach hier und im Tagebuch
public sealed partial class PersonSeite
{
    private string[] _antwort = Array.Empty<string>();
    private string _sicher = "", _berg = "", _linie = "", _seite = "nord", _wort = ""; private int _tage = 7, _inWochen = 1, _ueber; private bool _mitKindern = true;
    private static readonly string[] Bergseiten = { "nord", "ost", "sued", "west" };
    private const int UrlaubHoechstens = 30, WochenHoechstens = 26;

    private JsonObject Pfeile(string id, string wert, IReadOnlyList<string>? liste = null, int stelle = -1)
    {
        var o = new JsonObject { ["pfeile"] = true, ["id"] = id, ["name"] = T(P + "zeile_" + id), ["wert"] = wert, ["frei"] = liste is null || liste.Count > 1 }; if (liste is { Count: > 2 }) { o["liste"] = Texte(liste); o["stelle"] = stelle; } return o;
    }
    private JsonObject Knopf(string id, string? grund, string hilfe = "", bool fragt = false, params (string, object)[] werte) => new() { ["pfeile"] = false, ["id"] = id, ["name"] = T(P + "tu_" + id, werte), ["hilfe"] = grund ?? hilfe, ["geht"] = grund is null, ["fragt"] = fragt && _sicher == id };
    private static JsonObject Gruppe(string titel, string[] saetze, IEnumerable<JsonObject> dinge) => new() { ["titel"] = titel, ["saetze"] = Texte(saetze), ["dinge"] = Liste(dinge) };
    private string? Grund(TextRef? t) => t is null ? null : Satz(t);

    /// <summary>Berge, über die man reden will: die eigenen Ziele, was geplant ist und was auf der Merkliste steht.</summary>
    private string[] Berge()
    {
        int ich = K.Spieler; return new[] { K.Planung.Lebenstraum(ich) }.Concat(K.Planung.Ziele(ich)).OfType<Vorsatz>().Select(v => v.Berg).Concat(K.Fahrten.Von(ich).Where(f => f.Stand == Fahrtstand.Geplant).Select(f => f.Ziel)).Concat(K.Planung.Merkliste(ich).Select(m => m.Ziel)).Where(b => K.Regeln.Berge.Finde(b) is not null).Distinct().ToArray();
    }
    private (string Id, string Name)[] Linien(string ziel) => K.Planung.Merkliste(K.Spieler).Where(m => m.Ziel == ziel).Select(m => m.Route).Concat(K.Planung.Routen(K.Spieler, ziel)).Concat(K.Fern.Routen(ziel).Select(r => r.Id)).Distinct().Select(r => (r, K.Ruhm.Routenname(ziel, r))).Where(x => x.Item2.Length > 0).ToArray();
    /// <summary>Über wen man mit ihm reden kann: Leute, die beide kennen.</summary>
    private int[] Dritte(int wer) => K.Beziehungen.Bekannte(K.Spieler).Where(w => w != wer && K.Beziehungen.Kennt(wer, w)).ToArray();
    private Fahrt[] Plaetze(int schueler) => K.Fahrten.Von(K.Spieler).Where(f => f.Stand == Fahrtstand.Geplant && f.Leiter != K.Spieler && !f.Leute.Contains(schueler)).ToArray();

    private JsonArray Reden(Mensch p)
    {
        int w = p.Nummer; var l = new List<JsonObject>(); if (Ich(w)) { l.AddRange(Liebe()); l.Add(Aufhoeren()); return Liste(l); } var v = K.Beziehungen.WieStehen(K.Spieler, w); var b = K.Beziehungen; string? fremd = Grund(b.Hindernis(Bitte.Reden, w));
        if (v.Paar) l.AddRange(Liebe());
        if (p.Art == Personenart.Angehoeriger) { if (!v.Paar) l.Add(Gruppe(T(P + "gruppe_ihr"), Array.Empty<string>(), new[] { Knopf("entschuldigen", Grund(b.Hindernis(Bitte.Entschuldigen, w)), T(P + "hilfe_entschuldigen")) })); return Liste(l); }
        var ihr = new List<JsonObject> { Knopf("naechste_tour", fremd ?? (K.Leute.KannKlettern(w) ? null : T(P + "klettert_gerade_nicht", ("wer", p.Name))), T(P + "hilfe_naechste_tour")), Knopf("entschuldigen", Grund(b.Hindernis(Bitte.Entschuldigen, w)), T(P + "hilfe_entschuldigen")) };
        if (v.Mentor) ihr.Add(Knopf("mentor_ende", null, T(P + "hilfe_mentor_ende"), true)); else if (v.Schuetzling) ihr.Add(Knopf("schueler_ende", null, T(P + "hilfe_schueler_ende"), true)); else ihr.Add(Knopf("mentor", Grund(b.Hindernis(Bitte.Mentor, w)), T(P + "hilfe_mentor")));
        if (v.Schuetzling) { var f = Plaetze(w); if (f.Length > 0) { if (f.All(x => Nr(x.Nr) != _wort)) _wort = Nr(f[0].Nr); ihr.Add(Pfeile("wort", Berg(f.First(x => Nr(x.Nr) == _wort).Ziel), f.Select(x => Berg(x.Ziel)).ToArray(), Array.FindIndex(f, x => Nr(x.Nr) == _wort))); } ihr.Add(Knopf("wort_einlegen", f.Length == 0 ? T(P + "kein_platz") : null, T(P + "hilfe_wort_einlegen"))); }
        if (!v.Paar) ihr.Add(Knopf("treffen", Grund(b.Hindernis(Bitte.Treffen, w)), T(P + "hilfe_treffen"))); l.Add(Gruppe(T(P + "gruppe_ihr"), Array.Empty<string>(), ihr));

        var berge = Berge(); var dinge = new List<JsonObject> { Knopf("plan", fremd, T(P + "hilfe_plan")) }; string? ohne = berge.Length == 0 ? T(P + "kein_berg") : null;
        if (ohne is null)
        {
            if (!berge.Contains(_berg)) (_berg, _linie) = (berge[0], ""); dinge.Add(Pfeile("berg", Berg(_berg), berge.Select(Berg).ToArray(), Array.IndexOf(berge, _berg))); var linien = Linien(_berg);
            if (linien.Length > 0) { if (linien.All(x => x.Id != _linie)) _linie = linien[0].Id; int i = Array.FindIndex(linien, x => x.Id == _linie); dinge.Add(Pfeile("linie", linien[i].Name, linien.Select(x => x.Name).ToArray(), i)); } else _linie = "";
        }
        dinge.Add(Knopf("nach_berg", fremd ?? ohne, T(P + "hilfe_nach_berg"))); if (ohne is null) dinge.Add(Pfeile("seite", T(P + "seite_" + _seite), Bergseiten.Select(s => T(P + "seite_" + s)).ToArray(), Array.IndexOf(Bergseiten, _seite)));
        dinge.Add(Knopf("nach_bild", fremd ?? ohne ?? (K.Geld.HatBild(K.Spieler, _berg, _seite) ? T(P + "hast_bild") : null), T(P + "hilfe_nach_bild"))); l.Add(Gruppe(T(P + "gruppe_berge"), Array.Empty<string>(), dinge));

        var dritte = Dritte(w); if (dritte.Length > 0)
        {
            if (!dritte.Contains(_ueber)) _ueber = dritte[0]; l.Add(Gruppe(T(P + "gruppe_ueber"), Array.Empty<string>(), new[]
            {
                Pfeile("ueber", NameVon(_ueber), dritte.Select(NameVon).ToArray(), Array.IndexOf(dritte, _ueber)), Knopf("wahr", fremd, T(P + "hilfe_wahr")), Knopf("gelogen", fremd ?? (v.Paar ? T(P + "nicht_beim_partner") : null), T(P + "hilfe_gelogen"), true),
            }));
        }
        return Liste(l);
    }

    private IEnumerable<JsonObject> Liebe()
    {
        var b = K.Beziehungen; if (b.Partner is not { } x) { var offen = Enum.GetValues<Offen>(); yield return Gruppe(T(P + "gruppe_liebe"), new[] { T(P + "kein_partner") }, new[] { Pfeile("offen", Offenwort(b.OffenFuer), offen.Select(Offenwort).ToArray(), Array.IndexOf(offen, b.OffenFuer)) }); yield break; }
        string name = NameVon(x.Nummer); var s = new List<string> { T(P + (x.Verheiratet is not null ? "verheiratet_seit" : x.WohntMit ? "zusammen_wohnen" : "zusammen_seit"), ("wer", name), ("tag", F.TagMonatJahr(x.Verheiratet ?? x.Seit))) }; s.AddRange(x.Wuensche.Select(Satz)); if (x.KindErwartet is { } k) s.Add(T(P + "kind_kommt", ("tag", F.MonatJahr(k.Month, k.Year)))); int kinder = b.Kinder(K.Spieler); if (kinder > 0) s.Add(T(P + "kinder_daheim", ("zahl", kinder)));
        JsonObject Frage(Privatfrage q, bool fragt = false) => Knopf("frage_" + q.ToString().ToLowerInvariant(), Grund(b.Hindernis(q)), T(P + "hilfe_" + q.ToString().ToLowerInvariant()), fragt); var d = new List<JsonObject>();
        if (!x.WohntMit) d.Add(Frage(Privatfrage.Zusammenziehen)); if (x.Verheiratet is null) d.Add(Frage(Privatfrage.Heiraten)); d.Add(Frage(x.WillKind ? Privatfrage.DochKeinKind : Privatfrage.WirWollenEinKind));
        if (kinder > 0) { bool daheim = b.BleibtZuhause(K.Spieler) || b.BleibtZuhause(x.Nummer); if (daheim) d.Add(Frage(Privatfrage.MutterArbeitetWieder)); else d.Add(Frage(Privatfrage.MutterBleibtZuhause)); d.Add(Frage(Privatfrage.VaterBleibtZuhause)); } d.Add(Frage(Privatfrage.Trennen, true)); yield return Gruppe(T(P + "gruppe_partner", ("wer", name)), s.ToArray(), d);
        var von = K.Heute.AddDays(_inWochen * 7); bool mit = _mitKindern && kinder > 0; var u = new List<JsonObject> { Pfeile("ab", F.TagMonat(von)), Pfeile("tage", T(P + "tage", ("zahl", _tage))) }; if (kinder > 0) u.Add(Pfeile("kinder", T(P + (_mitKindern ? "mit_kindern" : "ohne_kinder"))));
        var frei = K.Geld.Urlaub(K.Spieler, von, von.AddDays(_tage - 1)); string hilfe = T(P + "hilfe_wegfahren", ("betrag", F.Zahl(b.Urlaubskosten(_tage, mit)))); if (frei.Kuendigung) hilfe += " " + T(P + "kostet_stelle"); else if (frei.VerlorenerLohn > 0) hilfe += " " + T(P + "kostet_lohn", ("betrag", F.Zahl(frei.VerlorenerLohn)));
        u.Add(Knopf("wegfahren", Grund(b.HindernisUrlaub(von, _tage, mit)), hilfe)); yield return Gruppe(T(P + "gruppe_wegfahren"), Array.Empty<string>(), u);
    }
    private string Offenwort(Offen o) => T("karriere_beziehungen.antwort_offen_" + o.ToString().ToLowerInvariant());
    private JsonObject Aufhoeren() => Gruppe(T(P + "gruppe_karriere"), Array.Empty<string>(), new[] { Knopf("aufhoeren", K.Fahrten.Laufende(K.Spieler) is not null ? T(P + "erst_heim") : null, T(P + "hilfe_aufhoeren"), true) });

    private void RedenZeile(string zeile, int richtung)
    {
        int Nach(int jetzt, int zahl) => zahl == 0 ? 0 : richtung >= SeitenHilfe.Stelle ? Math.Min(richtung - SeitenHilfe.Stelle, zahl - 1) : ((jetzt + Math.Sign(richtung)) % zahl + zahl) % zahl; var (p, _) = Finde(_a.Wer); int w = p?.Nummer ?? 0; (_antwort, _sicher) = (Array.Empty<string>(), ""); if (!K.SpielerLebt) return;
        switch (zeile)
        {
            case "offen": K.Beziehungen.OffenFuer = (Offen)Nach((int)K.Beziehungen.OffenFuer, Enum.GetValues<Offen>().Length); break;
            case "berg": var b = Berge(); if (b.Length > 0) (_berg, _linie) = (b[Nach(Array.IndexOf(b, _berg), b.Length)], ""); break;
            case "linie": var l = Linien(_berg); if (l.Length > 0) _linie = l[Nach(Array.FindIndex(l, x => x.Id == _linie), l.Length)].Id; break;
            case "seite": _seite = Bergseiten[Nach(Array.IndexOf(Bergseiten, _seite), Bergseiten.Length)]; break;
            case "ueber": var d = Dritte(w); if (d.Length > 0) _ueber = d[Nach(Array.IndexOf(d, _ueber), d.Length)]; break;
            case "wort": var f = Plaetze(w); if (f.Length > 0) _wort = Nr(f[Nach(Array.FindIndex(f, x => Nr(x.Nr) == _wort), f.Length)].Nr); break;
            case "ab": _inWochen = Math.Clamp(_inWochen + Math.Sign(richtung), 0, WochenHoechstens); break; case "tage": _tage = Math.Clamp(_tage + Math.Sign(richtung), 1, UrlaubHoechstens); break; case "kinder": _mitKindern = !_mitKindern; break;
        }
    }

    private static readonly HashSet<string> Nachfragen = new(StringComparer.Ordinal) { "aufhoeren", "frage_trennen", "mentor_ende", "schueler_ende", "gelogen" };

    private string? Tu(string id)
    {
        _antwort = Array.Empty<string>(); var (p, _) = Finde(_a.Wer); if (p is null || Vorbei) return null;
        // Nur was dasteht und geht, auch wenn die Nachricht von woanders kommt
        if (!Reden(p).SelectMany(g => g!["dinge"]!.AsArray()).Any(d => !d!["pfeile"]!.GetValue<bool>() && d["id"]!.GetValue<string>() == id && d["geht"]!.GetValue<bool>())) return null;
        if (Nachfragen.Contains(id) && _sicher != id) { _sicher = id; return null; } _sicher = "";
        int ich = K.Spieler, w = p.Nummer; string name = p.Name; var vorher = new HashSet<Tagebuchzeile>(K.Beziehungen.Tagebuch, ReferenceEqualityComparer.Instance); var sagt = new List<string>(); var b = K.Beziehungen; void Sagt(string was, params (string, object)[] mehr) => sagt.Add(T(P + was, mehr.Append(("wer", (object)name)).ToArray()));
        K.Verteiler.Schritt(() =>
        {
            switch (id)
            {
                case "naechste_tour": K.Planung.FragtZuerst(ich, w); Sagt("dann_naechste_tour"); break;
                case "entschuldigen": if (!b.Entschuldige(ich, w)) Sagt("will_nichts_hoeren"); break;
                case "mentor": if (b.FragtMentor(w) == Privatantwort.GehtNicht) Sagt("keine_probetour"); break;
                case "mentor_ende": b.BeendeMentor(w, ich); break; case "schueler_ende": b.BeendeMentor(ich, w); break;
                case "wort_einlegen": if (!b.LegtWortEin(ich, w, int.Parse(_wort, System.Globalization.CultureInfo.InvariantCulture))) Sagt("nimmt_ihn_nicht_mit"); else Sagt("nimmt_ihn_mit"); break;
                case "treffen": Sagt("treffen_" + (b.FragtNachTreffen(w) == Privatantwort.Ja ? "ja" : "nein")); break;
                case "plan": var a = b.FragtNachPlan(ich, w); if (a.SagtEtwas) Sagt("plan_sagt", ("ziel", Berg(a.Ziel))); else Sagt("plan_weicht_aus"); break;
                case "nach_berg": b.FragtNachBerg(ich, w, _berg, _linie); break;
                case "nach_bild": sagt.Add(Kern.Texte.Hole(Geldtexte.Von(K.Geld.BitteUmBild(ich, w, _berg, _seite)))); break;
                case "wahr": b.ErzaehltUeber(ich, w, _ueber, true); Sagt("hat_zugehoert"); break; case "gelogen": b.ErzaehltUeber(ich, w, _ueber, false); Sagt("hat_zugehoert"); break;
                case "wegfahren": Sagt(b.FahrtZusammenWeg(K.Heute.AddDays(_inWochen * 7), _tage, _mitKindern) ? "fahrt_steht" : "fahrt_geht_nicht"); break;
                case "aufhoeren": K.Ruhm.HoereAuf(); break;
                default: if (Enum.TryParse<Privatfrage>(id["frage_".Length..], true, out var q)) { var ja = b.Frage(q); if (ja == Privatantwort.Ja && q is Privatfrage.WirWollenEinKind or Privatfrage.DochKeinKind or Privatfrage.MutterArbeitetWieder or Privatfrage.VaterBleibtZuhause or Privatfrage.MutterBleibtZuhause) Sagt("einig"); } break;
            }
        });
        if (Vorbei) return Karriereseitennamen.Ende;
        _antwort = b.Tagebuch.Where(z => !vorher.Contains(z)).Select(z => Satz(z.Text)).Concat(sagt).Distinct().ToArray(); return null;
    }
}
