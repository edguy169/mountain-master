namespace MountainMaster.Kern.Seiten.Spiel;

public sealed partial class Spielwerte
{
    /// <summary>Von wo man losgeht, für die 3D-Ansicht (SPIELTEST-2, Punkt 6). Vor der Tour ist es der Anfang der geplanten Linie, den kennt die Ansicht selbst.</summary>
    public (int Feld, string Name) Ausgang
    {
        get
        {
            if (_kern.Gelaende is not { } g || g.Ordner != _z.Gebiet) return (-1, "");
            int f = !_t.Laeuft ? -1 : Ex is { } x ? x.Lager[0].Feld : Gruppe is { Auf.Stellen: { Count: > 0 } s } ? s[0].Glieder[0].Feld : -1; return (f, Startort);
        }
    }

    /// <summary>
    /// Was der Bericht zeigt (SPIELTEST-2, Punkt 29): die geplante Route und wie weit sie darauf gekommen sind, dazu der Weg hinunter. Bei einer Expedition zählt auch, wo Lager stehen.
    /// </summary>
    private (Planlinie? Linie, int Glied, int[] Ab) Geklettert()
    {
        if (_t.OhneRoute || _kern.Gelaende is not { } g) return (Tourlinie, 0, Array.Empty<int>()); var plan = Planlinie; var felder = _kern.Ansicht.LinieAus(plan).Felder;
        var meine = _kern.Bergtour is { } t ? t.Verlauf.Stuecke.Where(s => s.Leute.Contains(_t.Ich)).ToArray() : Array.Empty<Leiten.Tourstueck>(); var dort = meine.SelectMany(s => s.Felder).ToHashSet(); if (Ex is { } x) { foreach (var l in x.Lager.Where(l => l.Steht)) dort.Add(l.Feld); dort.Add(x.Hoechstes.Feld); }
        int bis = 0; for (int i = 0; i < felder.Count; i++) if (dort.Contains(felder[i])) bis = i; var ab = new List<int>(); foreach (int f in meine.Where(s => s.Abwaerts).SelectMany(s => s.Felder)) if (ab.Count == 0 || ab[^1] != f) ab.Add(f); return (plan, bis, ab.ToArray());
    }

    // ---- Lager, Lasten und Fixseile in der 3D-Karte (SPIELTEST-2, Teil A) -------------------------------------------------------------------

    public IReadOnlyList<Lagerplatz> Lagerplaetze
    {
        get
        {
            if (!_t.Laeuft || Ex is not { } x || _t.OhneRoute) return Array.Empty<Lagerplatz>(); var lage = x.Lage(_t.Ich); var aus = new List<Lagerplatz>();
            for (int i = 0; i < x.Lager.Count; i++)
            {
                var l = x.Lager[i]; var b = lage.Lager[i]; var leute = x.Da.Where(p => x.Kennt(_t.Ich, p.Nummer).Wo == i && !p.Hochtraeger && !(_t.Unterwegs && Gruppe?.Leute.Any(m => m.Nummer == p.Nummer) == true)).Select(p => Rufname(p.Nummer)).ToArray(); string wer = leute.Length > 3 ? string.Join(", ", leute.Take(3)) + " +" + (leute.Length - 3) : string.Join(", ", leute);
                if (i == 0) { if (wer.Length > 0) aus.Add(new(l.Feld, "", "", wer)); continue; }
                string kg = l.MaterialKg >= 1 ? T("seite.feld_kilo", ("kg", Fmt.Zahl(Math.Round(l.MaterialKg)))) : "", essen = b.EssenTage >= 1 ? T("seite.spiel_essen_fuer", ("tage", Tage((int)b.EssenTage))) : "";
                string art = b.Steht ? "lager" : kg.Length + essen.Length > 0 ? "depot" : "geplant"; aus.Add(new(l.Feld, art, string.Join(", ", new[] { Lagername(i), art == "geplant" ? T("seite.wand_geplant") : "", essen, kg }.Where(s => s.Length > 0)), wer));
            }
            return aus;
        }
    }

    public IReadOnlyList<int> Seilfelder
    {
        get
        {
            if (!_t.Laeuft || Ex is not { } x || _t.OhneRoute) return Array.Empty<int>(); var f = _kern.Ansicht.LinieAus(Planlinie).Felder; int fertig = Naechstes(f, x.Lager[Math.Min(x.NaechstesLager - 1, x.Letztes)].Feld, out _);
            // Der angefangene Weg zum nächsten Lager, wie im Bild der Wand
            if (x.NaechstesLager <= x.Letztes) { int bis = Naechstes(f, x.Lager[x.NaechstesLager].Feld, out _); double teil = x.Lager[x.NaechstesLager].Weg / Math.Max(1e-9, x.P.Aufbau.Wegtage(x.Berg.Etappe(x.NaechstesLager - 1, x.Heute, false))); fertig += (int)Math.Floor((bis - fertig) * Math.Clamp(teil, 0, 1)); }
            return f.Take(fertig + 1).ToArray();
        }
    }
}
