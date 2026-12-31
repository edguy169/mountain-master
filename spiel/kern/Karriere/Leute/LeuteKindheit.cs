using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was aus der Kindheit in die Welt kommt (P188): der Freund, die Mentoren, die ersten Bekannten, und im ersten Frühling die Frage nach der ersten neuen Route.</summary>
public sealed partial class Leutethema
{
    private int _freund, _mentor, _mentor2;

    private bool HatKindheit => K.Spieler != 0 && K.Kern.Kindheit is { Stand: Kindheitsstand.Fertig } k && k.Spieler == K.Spieler;

    /// <summary>Die Mentoren aus der Kindheit, der erste zuerst (P188). Danach führt sie Thema 3.</summary>
    public IReadOnlyList<int> MentorenAmAnfang(int wer) => wer != K.Spieler ? Array.Empty<int>() : new[] { _mentor, _mentor2 }.Where(m => m != 0).ToArray();
    public bool HoertNichtAuf(int wer) => wer != 0 && wer == _freund && K.SpielerLebt && K.Ruhm.Stand(K.Spieler) != Karrierestand.Rente;

    /// <summary>Freund und erster Mentor sind richtige Figuren und gehören von Anfang an zur Welt.</summary>
    private void NimmAusDerKindheit()
    {
        if (!HatKindheit) return;
        var k = K.Kern.Kindheit!;
        _mentor = Nimm(K.Kern.Kartei[k.Mentor], new Person()).Nummer;
        if (k.Freund != 0) _freund = Nimm(K.Kern.Kartei[k.Freund], new Person()).Nummer;
        if (_person.Finde(K.Spieler) is null) _person[K.Spieler] = new Person();
        // Wer weiter zur Schule ging, hat mit 18 das Abitur und fängt ein Studium an (P300)
        _person[K.Spieler].Beruf = k.Beruf.Length == 0 ? Geld.Berufe.Student : k.Beruf;
    }

    private void AusDerKindheit()
    {
        if (!HatKindheit) return;
        var k = K.Kern.Kindheit!; int ich = K.Spieler; var d = K.Regeln.Daten["kindheit"]; var e = R.D.GetProperty("kindheit"); var b = e.GetProperty("beziehung");
        for (int i = 0; i < Begriffe.AnzahlFaehigkeiten; i++) { _lern[ich].Rest[i] = k.Rest(i, false); if (_freund != 0) _lern[_freund].Rest[i] = k.Rest(i, true); }
        Kennen(ich, _mentor, b.GetProperty("mentor_1")[0].GetDouble(), b.GetProperty("mentor_1")[1].GetDouble());
        if (_freund != 0)
        {
            var f = d.GetProperty("freund");
            Kennen(ich, _freund, f.GetProperty("vertrauen").GetDouble(), f.GetProperty("sympathie").GetDouble());
            Kennen(_freund, _mentor, R.Truppe.V, R.Truppe.S);
            // Was der Freund schon am Anfang an Partner bekommen hat, zählt nicht, sein Partner ist der Spieler
            _person[ich].Partner = _freund; _person[_freund].Partner = ich;
            K.Kern.Seilpartner.BeginneFest(ich, _freund);
        }
        if (_alle.FirstOrDefault(w => Wer(w).Name == k.ZweiterMentor) is > 0 and var zweiter)
        {
            double v = b.GetProperty("mentor_2")[0].GetDouble(), s = b.GetProperty("mentor_2")[1].GetDouble(), plus = k.Spektakulaer ? d.GetProperty("mentor_2").GetProperty("bonus").GetProperty("sympathie").GetDouble() : 0;
            if (k.PruefungGeschafft) { _mentor2 = zweiter; Kennen(ich, zweiter, v, s + plus); } else Kennen(ich, zweiter, R.Bekannte.V, R.Bekannte.S);
            if (_freund != 0 && k.FreundGeschafft) Kennen(_freund, zweiter, v, s);
        }
        // Dazu, wen man im Klettergarten getroffen hat
        for (int i = 0, z = 0; i < 40 && z < b.GetProperty("klettergarten").GetInt32(); i++) if (Nachbarn(Wer(ich).Heimat) is { Count: > 0 } nah && Wuerfel.Choice(nah) is var w && w != ich && !K.Beziehungen.Kennt(ich, w)) { Kennen(ich, w, R.Bekannte.V, R.Bekannte.S); z++; }
        _fruehereTouren = k.Touren.ToArray();
        Merke(DateOnly.ParseExact(e.GetProperty("erste_neue_route").GetProperty("fragen_am").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), "leute/neue_route", ich);
        K.Kern.Kindheit = null;
    }
    private IReadOnlyList<FruehereTour> _fruehereTouren = Array.Empty<FruehereTour>();

    // ---- Die erste neue Route (P188) --------------------------------------------------------------------------------------------------------------------------------

    private void VerbindeKindheit()
    {
        Faellig("leute/neue_route", _ => FrageNeueRoute());
        K.Fragen.BeiAntwort("leute/neue_route", (f, wahl) => { if (wahl == 0) GeheNeueRoute((int)f.Zahl, f.Angabe); });
    }

    private int Einladend => _mentor2 != 0 && KannKlettern(_mentor2) ? _mentor2 : _mentor != 0 && KannKlettern(_mentor) ? _mentor : 0;

    /// <summary>
    /// Eine Linie, die noch niemand gegangen ist: mit dem zweiten Mentor so schwer wie das, was man kann, einzelne Stellen einen Punkt darüber, mit dem ersten leicht und an einem kaum bekannten Berg. Beide bleiben möglichst in der eigenen Gegend.
    /// </summary>
    private (string Ziel, string Route)? NeueLinie(int mentor)
    {
        var ich = Wer(K.Spieler); var d = R.D.GetProperty("kindheit").GetProperty("erste_neue_route"); int kann = Math.Max(ich[Faehigkeit.Fels], ich[Faehigkeit.Eis]);
        if (R.Orte.Lage(ich.Heimat) is not { } hier) return null;
        double weg = R.D.GetProperty("fahrweg_mal").GetDouble(), hoch = d.GetProperty("hoehenmeter_mindestens").GetDouble(); bool schwer = mentor == _mentor2; int wenige = d.GetProperty("kaum_bekannt_bis_routen").GetInt32();
        var ringe = d.GetProperty("umkreis_km").EnumerateArray().Select(x => x.GetDouble()).ToArray();
        var offen = K.Regeln.Berge.Alle.Select(b => (Berg: b, Km: Orte.Luftlinie(hier.Breite, hier.Laenge, b.Breite, b.Laenge) * weg)).Where(x => x.Km <= ringe[^1] && K.Fern.HatBlatt(x.Berg.Id))
            .SelectMany(x => K.Fern.Routen(x.Berg.Id).Where(r => !r.Bekannt && !r.InDerWand).Select(r => (x.Berg, x.Km, Route: r, Stufe: Math.Max(r.Fels, r.Eis)))).ToArray();
        // ANNAHME: Zuerst zählt die eigene Gegend, erst wenn es dort nichts gibt, geht es weiter weg, mit dem Mentor auch über 250 km. Zuerst die passende Schwierigkeit und eine richtige Wand, sonst etwas Kleineres oder Leichteres
        foreach (bool streng in new[] { true, false }) foreach (double km in ringe)
        {
            var nah = offen.Where(x => x.Km <= km && (!streng || x.Route.Hoehenmeter >= hoch) && (schwer ? x.Stufe <= kann + 1 && x.Stufe >= (streng ? kann : Math.Max(3, kann - 1)) : x.Stufe <= 4 && x.Stufe >= 2 && (!streng || x.Berg.Routen <= wenige))).ToArray();
            if (nah.Length == 0) continue;
            // Je Berg die ungefährlichste, und unter den Bergen entscheidet ein fester Wurf, damit nicht alle dieselbe bekommen
            var je = nah.GroupBy(x => x.Berg.Id).Select(g => g.OrderBy(x => x.Route.Gefahr).ThenBy(x => x.Route.Id, StringComparer.Ordinal).First()).OrderBy(x => x.Berg.Id, StringComparer.Ordinal).ToArray();
            int sicher = je.Min(x => x.Route.Gefahr); je = je.Where(x => x.Route.Gefahr == sicher).ToArray(); var l = je[Math.Min(je.Length - 1, (int)(Fest("neue_linie", mentor, Karriereangaben.Beginn) * je.Length))]; return (l.Berg.Id, l.Route.Id);
        }
        return null;
    }

    private void FrageNeueRoute()
    {
        if (!K.SpielerLebt || Einladend is not (> 0 and var m)) return;
        // Gibt es in der Gegend keine solche Linie oder kein Blatt dafür, bleibt es bei einer schönen Idee
        if (NeueLinie(m) is not { } l) return;
        K.Fragen.Stelle("leute/neue_route", TextRef.Von("karriere_leute.frage_neue_route", ("wer", K.Bestand[m].Name), ("ziel", K.Regeln.Berge[l.Ziel].Name)), new[] { TextRef.Von("karriere_leute.antwort_neue_route_1"), TextRef.Von("karriere_leute.antwort_neue_route_2") },
            0, 1, K.Heute.AddDays(30), m, m, l.Ziel + "\t" + l.Route, Anhaltegrund.Einladung);
    }

    private void GeheNeueRoute(int mentor, string angabe)
    {
        var t = angabe.Split('\t', 2); var los = DateOnly.ParseExact(R.D.GetProperty("kindheit").GetProperty("erste_neue_route").GetProperty("los_ab").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        if (los < K.Heute) los = K.Heute.AddDays(14);
        var leute = new List<int> { mentor, K.Spieler }; if (_freund != 0 && KannKlettern(_freund)) leute.Add(_freund);
        // Wer gerade nicht kann, bleibt zuhause. Kann der Mentor nicht, suchen sie einen späteren Tag im Sommer
        for (int i = 0; i < 8; i++, los = los.AddDays(7))
        {
            var g = K.Fahrten.Plane(new Fahrtplan(Kennung, Fahrtart.Tour, t[0], t[1], mentor, leute, los, K.Zeit.Bergtage(t[0], Fahrtart.Tour)));
            if (g.Fahrt is not null) return;
            if (g.Verhindert.Contains(_freund)) { leute.Remove(_freund); i--; los = los.AddDays(-7); }
        }
    }

    private void SchreibeKindheit(JsonObject teil)
    {
        if (_mentor == 0) return;
        teil["kindheit"] = new JsonArray(_freund, _mentor, _mentor2, new JsonArray(_fruehereTouren.Select(t => (JsonNode?)new JsonArray(t.Jahr, t.Stufe)).ToArray()));
    }
    private void LiesKindheit(JsonObject teil)
    {
        if (teil["kindheit"] is not JsonArray a) return;
        (_freund, _mentor, _mentor2) = (a[0]!.GetValue<int>(), a[1]!.GetValue<int>(), a[2]!.GetValue<int>());
        _fruehereTouren = a[3]!.AsArray().Select(t => new FruehereTour(t![0]!.GetValue<int>(), t[1]!.GetValue<int>())).ToArray();
    }
}
