using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Die festen Summen. Jede Art von Verstoss wird gezaehlt, das erste Beispiel mit Saat und Tag behalten.
public sealed class Pruefer
{
    static readonly SortedDictionary<string, (int Zahl, List<string> Beispiele)> Funde = new();
    static readonly SortedDictionary<string, long> Faelle = new();
    readonly long _saat; Karrierewelt _k;
    readonly Dictionary<int, DateOnly> _tot = new();
    int _konto; List<Buchung> _buch;
    public Pruefer(Karrierewelt k, long saat) { _saat = saat; Neu(k); }
    public void Neu(Karrierewelt k)
    {
        _k = k; _buch = null;
        k.Verteiler.Hoere<Gestorben>("p3", m => _tot[m.Wer] = m.Tag);
    }
    void Fall(string was, long n = 1) => Faelle[was] = Faelle.GetValueOrDefault(was) + n;
    void Fund(string was, string bsp)
    {
        var a = Funde.GetValueOrDefault(was); var l = a.Beispiele ?? new(); if (l.Count < 3 && !l.Any(x => x.StartsWith("saat " + _saat + " "))) l.Add($"saat {_saat} tag {_k.Heute:yyyy-MM-dd}: {bsp}"); Funde[was] = (a.Zahl + 1, l);
    }
    static string F(Fahrt f) => $"Fahrt {f.Nr} {f.Von} {f.Art} {f.Ziel} {f.Stand} ab {f.Abreise:yyyy-MM-dd} berg {f.BergAb:yyyy-MM-dd}..{f.BergBis:yyyy-MM-dd} heim {f.Rueckkehr:yyyy-MM-dd} leiter {f.Leiter} leute [{string.Join(",", f.Leute)}] geblieben [{string.Join(",", f.Geblieben)}]";

    public void Tag()
    {
        var k = _k; var heute = k.Heute;
        var je = new Dictionary<int, List<Fahrt>>(); var nrn = new HashSet<int>();
        foreach (var f in k.Fahrten.Alle)
        {
            Fall("fahrt-tage");
            if (!nrn.Add(f.Nr)) Fund("doppelte Fahrtnummer", F(f));
            if (f.Stand is Fahrtstand.Vorbei or Fahrtstand.Geplatzt) Fund("beendete Fahrt steht noch im Buch", F(f));
            if (f.Leute.Count == 0) Fund("Fahrt ohne Leute", F(f));
            if (f.Leute.Distinct().Count() != f.Leute.Count) Fund("Person doppelt in Fahrt", F(f));
            if (f.Stand == Fahrtstand.Geplant)
            {
                if (f.Abreise < heute) Fund("geplante Fahrt, Abreise vorbei", F(f));
                foreach (var w in f.Leute) if (!k.Bestand.Lebt(w)) Fund("Toter in geplanter Fahrt", F(f) + " tot " + w);
                if (!f.Leute.Contains(f.Leiter)) Fund("Leiter faehrt nicht mit (geplant)", F(f));
            }
            if (f.Stand == Fahrtstand.Hinreise && f.BergAb < heute) Fund("Hinreise, Bergbeginn vorbei", F(f));
            if (f.Stand == Fahrtstand.Rueckreise && f.Rueckkehr < heute) Fund("Rueckreise, Heimkehr vorbei", F(f));
            if (f.Stand == Fahrtstand.AmBerg && heute > f.BergBis.AddDays(90)) Fund("am Berg 90 Tage ueber der Zeit", F(f));
            if (f.Stand != Fahrtstand.Geplant && f.Leute.Where(w => !f.Geblieben.Contains(w)).All(w => !k.Bestand.Lebt(w)) && f.Leute.All(w => _tot.TryGetValue(w, out var t) && heute.DayNumber - t.DayNumber > 120)) Fund("alle tot, Fahrt laeuft 120 Tage weiter", F(f));
            foreach (var w in f.Leute) if (!f.Geblieben.Contains(w)) { if (!je.TryGetValue(w, out var l)) je[w] = l = new(); l.Add(f); }
        }
        foreach (var (w, l) in je)
        {
            if (k.Fahrten.Von(w).Count != l.Count) Fund("Fahrtenliste je Person passt nicht zum Buch", $"wer {w}: Von {k.Fahrten.Von(w).Count}, Buch {l.Count}");
            if (l.Count(f => f.Laeuft) > 1) Fund("auf zwei laufenden Fahrten", $"wer {w}: " + string.Join(" | ", l.Select(F)));
            var sort = l.OrderBy(f => f.Abreise).ToArray();
            for (int i = 1; i < sort.Length; i++) if (sort[i].Abreise < sort[i - 1].Rueckkehr) Fund("zwei Fahrten zur selben Zeit " + sort[i - 1].Stand + "+" + sort[i].Stand, $"wer {w}: {F(sort[i - 1])} | {F(sort[i])}");
        }
        foreach (var q in k.Fragen.Offen)
        {
            Fall("frage-tage");
            if (q.Von > 0 && !k.Bestand.Lebt(q.Von)) Fund("offene Frage von einem Toten " + q.Art, $"von {q.Von} bis {q.Bis}");
            if (q.Bis < heute) Fund("offene Frage, Frist vorbei " + q.Art, $"bis {q.Bis}");
        }
        if (heute.Day == 1) Monat();
        if (k.SpielerLebt) Taeglich(k.Spieler);
    }

    void Taeglich(int ich)
    {
        var k = _k; Fall("spieler-tage");
        int p = k.Beziehungen.PartnerNummer(ich);
        if (p > 0 && !k.Bestand.Lebt(p) && _tot.TryGetValue(p, out var t) && t < k.Heute) Fund("Spieler hat toten Partner", $"partner {p} tot {t}");
        if (p > 0 && k.Bestand.Lebt(p) && k.Beziehungen.PartnerNummer(p) != ich) Fund("Partner des Spielers kennt ihn nicht als Partner", $"ich {ich} partner {p} dessen {k.Beziehungen.PartnerNummer(p)}");
        var buch = k.Geld.Buchungen(ich).ToList(); int konto = k.Geld.Konto(ich);
        if (_buch is not null)
        {
            var neu = new List<Buchung>(buch); foreach (var b in _buch) neu.Remove(b);
            if (konto - _konto != neu.Sum(b => b.Betrag)) Fund("Konto und Buchungen gehen nicht auf", $"vorher {_konto} nachher {konto} buchungen {string.Join(";", neu.Select(b => b.Was + " " + b.Betrag))}");
            Fall("geld-tage");
        }
        (_konto, _buch) = (konto, buch);
        if (konto < 0) Fund("Konto unter null", konto.ToString());
    }

    void Monat()
    {
        var k = _k; var heute = k.Heute;
        bool Tot(int w) => !k.Bestand.Lebt(w) && (!_tot.TryGetValue(w, out var t) || t < heute.AddDays(-2));
        foreach (var m in k.Bestand.Lebende.ToArray())
        {
            int a = m.Nummer; Fall("person-monate");
            int p = k.Beziehungen.PartnerNummer(a);
            if (p > 0) { if (Tot(p)) Fund("toter Partner", $"{a} -> {p} tot {_tot.GetValueOrDefault(p)}"); else if (k.Bestand.Lebt(p) && k.Beziehungen.PartnerNummer(p) != a) Fund("Partner nur einseitig", $"{a} -> {p} -> {k.Beziehungen.PartnerNummer(p)}"); }
            if (k.Beziehungen.Mentor(a) is { } me && me > 0 && Tot(me)) Fund("toter Mentor", $"{a} -> {me} tot {_tot.GetValueOrDefault(me)}");
            foreach (var x in k.Beziehungen.Mentoren(a)) if (Tot(x)) Fund("toter in Mentorenliste", $"{a} -> {x}");
            foreach (var x in k.Beziehungen.Schuetzlinge(a)) if (Tot(x)) Fund("toter Schuetzling", $"{a} -> {x} tot {_tot.GetValueOrDefault(x)}");
            foreach (var x in k.Beziehungen.Freunde(a)) if (Tot(x)) { Fund("toter Freund in Freundesliste", $"{a} -> {x} tot {_tot.GetValueOrDefault(x)}"); break; }
            foreach (var x in k.Beziehungen.Rivalen(a)) if (Tot(x)) { Fund("toter Rivale", $"{a} -> {x} tot {_tot.GetValueOrDefault(x)}"); break; }
        }
        foreach (var v in k.Expeditionen.Vereine) { Fall("verein-monate"); if (v.Organisator > 0 && Tot(v.Organisator)) Fund("Vereinsleiter tot", $"{v.Kennung} {v.Organisator}"); }
        if (k.SpielerLebt)
        {
            int ich = k.Spieler;
            foreach (var x in k.Beziehungen.Bekannte(ich)) if (Tot(x)) { Fund("Toter in Bekannte des Spielers", $"{x} tot {_tot.GetValueOrDefault(x)}"); break; }
            foreach (var v in k.Planung.Vorschlaege(ich, 3)) foreach (var x in v.Mit) if (Tot(x)) Fund("Tourvorschlag mit Totem", $"{x}");
            foreach (var v in k.Planung.Jahresplan(ich)) if (v.FahrtNr > 0 && k.Fahrten.Finde(v.FahrtNr) is null) Fund("Jahresplan mit verschwundener Fahrt", $"{v.Art} {v.Ziel} fahrt {v.FahrtNr}");
        }
        foreach (var f in k.Fahrten.Alle)
        {
            foreach (var (w, _) in k.Expeditionen.ImBasislager(f.Nr)) { Fall("basislager"); if (Tot(w)) Fund("Toter im Basislager", $"{w} {F(f)}"); if (f.Leute.Contains(w) == false) Fund("im Basislager, faehrt aber nicht mit", $"{w} {F(f)}"); }
            int org = k.Expeditionen.Organisator(f.Nr); if (org > 0 && Tot(org) && f.Stand == Fahrtstand.Geplant) Fund("toter Organisator einer geplanten Fahrt", $"{org} {F(f)}");
        }
        var nr = new HashSet<int>(); foreach (var x in k.Kern.Kartei.Alle.Select(c => c.Nummer)) { if (!nr.Add(x)) Fund("doppelte Nummer in Kartei", x.ToString()); }
        if (k.SpielerLebt)
        {
            var post = k.Ruhm.Post; if (post.Select(x => x.Nr).Distinct().Count() != post.Count) Fund("doppelte Postnummer", "");
            var vt = k.Geld.Vertraege(k.Spieler); if (vt.Select(x => x.Nr).Distinct().Count() != vt.Count) Fund("doppelte Vertragsnummer", "");
            var ma = k.Ruhm.Vermarktungsarbeiten(k.Spieler); if (ma.Select(x => x.Nr).Distinct().Count() != ma.Count) Fund("doppelte Arbeitsnummer", "");
        }
    }

    // ---- Spielerwechsel --------------------------------------------------------------------------------------------------------
    public void VorWechsel() { }
    public void NachWechsel(int alt, string wie)
    {
        var k = _k; int ich = k.Spieler; Fall("wechsel");
        if (ich == alt) Fund("nach Wechsel derselbe Spieler", "");
        if (k.Fragen.Offen.Count > 0) Fund("nach Wechsel alte Fragen offen", string.Join(",", k.Fragen.Offen.Select(q => q.Art)));
        if (k.Ruhm.Post.Count > 0) Fund("nach Wechsel alte Post da", $"{k.Ruhm.Post.Count}");
        int p = k.Beziehungen.PartnerNummer(ich); if (p > 0 && k.Bestand.Lebt(p) && k.Beziehungen.PartnerNummer(p) != ich) Fund("neuer Spieler: Partner einseitig", $"{ich}->{p}");
        _buch = null;
    }

    public static void Ausgabe()
    {
        Console.WriteLine("FAELLE " + string.Join(", ", Faelle.Select(x => x.Key + "=" + x.Value)));
        foreach (var f in Funde) { Console.WriteLine($"FUND {f.Value.Zahl}x {f.Key}"); foreach (var b in f.Value.Beispiele) Console.WriteLine("     " + b); }
    }
}
