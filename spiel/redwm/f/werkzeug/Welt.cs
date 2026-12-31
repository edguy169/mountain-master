using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests;

namespace Redwm;

/// <summary>Seiten, die den Spieler fragen, wie sie später gebaut werden.</summary>
public sealed class FragtSeiten : SeitenPlatzhalter { public static bool Fragt = true, AmBerg = false; public override bool FragtSpieler => Fragt; public override bool SpieltAmBerg => AmBerg; }

/// <summary>Eine Karriere, in der ein Zufallsspieler alles tut, was die Seiten später anbieten.</summary>
public sealed class Welt
{
    public Spielkern Kern; public Random R; public long Saat;
    public Karrierewelt K => Kern.Karrierewelt;
    public int Ich => K.Spieler;
    public static Themenwahl Wahl => Themenwahl.Echt.Statt("seiten", () => new FragtSeiten());
    public readonly SortedDictionary<string, int> Gemacht = new(), Ging = new();
    public readonly SortedDictionary<string, string> Fehler = new();
    public readonly List<string> Spur = new();

    public static Spielkern NeuerKern(long saat) { var k = new Spielkern(Ort.Wurzel(), saat); k.Starte(); return k; }

    public static Welt Neu(long saat, int leute = 300, bool frau = false, int alter = 20)
    {
        var w = new Welt { Saat = saat, R = new Random((int)saat * 7919 + 13), Kern = NeuerKern(saat) };
        var e = NeuerKletterer.Gewuerfelt(w.Kern.Anlage, w.Kern.Kartei, w.Kern.Wuerfel, 1963); if (frau) { e.Frau = true; e.WuerfleAussehen(w.Kern.Wuerfel); e.WuerfleName(w.Kern.Wuerfel); } e.Alter = alter; e.WuerfleTalent(w.Kern.Wuerfel); e.WuerfleCharakter(w.Kern.Wuerfel);
        var ich = e.Fertig(w.Kern.Kartei, w.Kern.Wuerfel);
        w.Kern.BeginneKarriere(new Karriereangaben(leute, ich.Nummer, saat, Wahl));
        return w;
    }

    // ---- Speichern und Laden ----------------------------------------------------------------------------------------------
    static readonly FieldInfo _naechste = typeof(Spielkern).GetField("_naechsteWahl", BindingFlags.NonPublic | BindingFlags.Instance);
    public static Spielkern Geladen(Spielkern kern, long saat)
    {
        string pfad = Path.Combine(Path.GetTempPath(), "redwm_" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            SpielstandDatei.Speichern(pfad, kern.Speicherstand());
            var neu = NeuerKern(saat + 1000);
            _naechste.SetValue(neu, Wahl);
            neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            _naechste.SetValue(neu, null);
            return neu;
        }
        finally { File.Delete(pfad); }
    }

    // ---- Ein Schritt ------------------------------------------------------------------------------------------------------
    public void Versuch(string name, Func<bool> tun)
    {
        Gemacht[name] = Gemacht.GetValueOrDefault(name) + 1;
        try { if (tun()) Ging[name] = Ging.GetValueOrDefault(name) + 1; }
        catch (Exception x) { Melde(name, x); }
    }
    public void Melde(string name, Exception x)
    {
        var i = x; while (i.InnerException is not null) i = i.InnerException;
        var wo = string.Join(" < ", new System.Diagnostics.StackTrace(i, true).GetFrames().Where(f => f.GetFileName()?.Contains("/kern/") == true).Take(5).Select(f => $"{Path.GetFileName(f.GetFileName())}:{f.GetFileLineNumber()}"));
        string s = $"{i.GetType().Name} [{wo}] {Graph.Kurz(i.Message, 160)}";
        if (!Fehler.ContainsKey(i.GetType().Name + wo)) Fehler[i.GetType().Name + wo] = $"bei {name} am {K?.Heute} Saat {Saat}: {s}";
    }

    T Aus<T>(IReadOnlyList<T> l) => l.Count == 0 ? default : l[R.Next(l.Count)];
    public int Wer()
    {
        var b = K.Beziehungen.Bekannte(Ich);
        if (b.Count > 0 && R.NextDouble() < .8) return Aus(b);
        var alle = K.Bestand.Lebende.Select(p => p.Nummer).ToArray();
        return alle.Length == 0 ? Ich : Aus(alle);
    }
    public Fahrt Meine(Func<Fahrt, bool> f = null) => Aus(K.Fahrten.Von(Ich).Where(x => f?.Invoke(x) ?? true).ToArray());
    Tourvorschlag Vorschlag() => Aus(K.Planung.Vorschlaege(Ich, 6));
    string Ziel() => R.NextDouble() < .5 && Vorschlag() is { } v ? v.Ziel : Meine()?.Ziel ?? Aus(K.Planung.Traumberge(Ich)) ?? Vorschlag()?.Ziel ?? "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
    DateOnly Bald(int bis = 400) => K.Heute.AddDays(R.Next(1, bis));
    static readonly T2[] _ = null;
    struct T2 { }

    public static readonly List<(string Name, Func<Welt, bool> Tun)> Aktionen = new()
    {
        ("plane_vorschlag", w => w.Vorschlag() is { } v && w.K.Planung.Plane(w.Ich, v) is not null),
        ("plane_vorschlag_mit", w => { if (w.Vorschlag() is not { } v) return false; var mit = w.K.Planung.WenFragen(w.Ich, v.Ziel, v.Route, v.Ab, v.Ab.AddDays(v.Tage)).Take(w.R.Next(1, 6)).ToArray(); return w.K.Planung.Plane(w.Ich, v with { Mit = mit }) is not null; }),
        ("sage_ab", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant); if (f is null) return false; if (f.Leiter == w.Ich) w.K.Fahrten.SageAb(f, Platzgrund.Abgesagt); else w.K.Fahrten.Heraus(f, w.Ich, Ausfallgrund.Abgesagt); return true; }),
        ("wirf_raus", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant && x.Leiter == w.Ich && x.Leute.Count > 1); if (f is null) return false; var m = f.Leute.Where(x => x != w.Ich).ToArray(); w.K.Fahrten.Heraus(f, w.Aus(m), Ausfallgrund.Abgesagt); return true; }),
        ("dazu", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant && x.Leiter == w.Ich); return f is not null && w.K.Fahrten.Dazu(f, w.Wer()); }),
        ("verschiebe_jahr", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant); return f is not null && w.K.Planung.VerschiebeUmEinJahr(f.Nr); }),
        ("plane_neu", w => { w.K.Planung.PlaneNeu(w.Ich); return true; }),
        ("kleiner", w => w.Meine() is { } f && w.K.Expeditionen.MachKleiner(f.Nr)),
        ("posten", w => w.Meine() is { } f && w.K.Expeditionen.GibPosten(f.Nr, w.Aus(f.Leute) is var x && x > 0 ? x : w.Wer())),
        ("beantrage", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant && x.Leiter == w.Ich); if (f is null) return false; w.K.Expeditionen.Beantrage(f.Nr); return true; }),
        ("schreibe_um", w => w.Meine(x => x.Stand != Fahrtstand.Vorbei) is { } f && w.K.Expeditionen.SchreibeUm(f.Nr, w.Ziel())),
        ("lade_ein", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant && x.Leiter == w.Ich); if (f is null) return false; w.K.Expeditionen.LadeEin(f.Nr, w.Wer()); return true; }),
        ("kaufe", w => { var m = w.K.Geld.Markt(w.Ich); return m.Count > 0 && w.K.Geld.Kaufe(w.Ich, w.Aus(m), w.R.Next(2) == 0); }),
        ("bestelle", w => { var m = w.K.Geld.Bestellbar(w.Ich, w.R.Next(2) == 0); return m.Count > 0 && w.K.Geld.Kaufe(w.Ich, w.Aus(m)); }),
        ("kaufe_fehlendes", w => { if (w.Vorschlag() is not { } v) return false; var b = w.K.Geld.Braucht(w.Ich, v.Ziel, v.Route, Fahrtart.Tour); return w.K.Geld.KaufeFehlendes(w.Ich, b).Count > 0; }),
        ("verkaufe", w => { var a = w.K.Geld.Ausruestung(w.Ich); return a.Count > 0 && w.K.Geld.Verkaufe(w.Ich, w.Aus(a).Teil); }),
        ("flicke", w => { var a = w.K.Geld.Ausruestung(w.Ich); return a.Count > 0 && w.K.Geld.Flicke(w.Ich, w.Aus(a).Teil); }),
        ("miete", w => w.K.Geld.MieteWohnung(w.Ich, (Wohnung)w.R.Next(4))),
        ("kaufe_wohnung", w => { var wo = (Wohnung)w.R.Next(4); return w.K.Geld.KaufeWohnung(w.Ich, wo, w.R.Next(3) == 0 ? 0 : w.K.Geld.Kaufkredit(w.Ich, wo)); }),
        ("verkaufe_wohnung", w => w.K.Geld.VerkaufeWohnung(w.Ich)),
        ("kaufe_fahrzeug", w => w.K.Geld.KaufeFahrzeug(w.Ich, (Fahrzeug)w.R.Next(1, 4))),
        ("verkaufe_fahrzeug", w => w.K.Geld.VerkaufeFahrzeug(w.Ich)),
        ("kredit", w => w.K.Geld.NimmKredit(w.Ich, w.R.Next(1, 40) * 500, w.R.Next(1, 8))),
        ("frage_bank", w => w.K.Geld.FragtBank(w.R.Next(1, 40) * 500, w.R.Next(1, 8))),
        ("versichere", w => w.Meine() is { } f && w.K.Geld.Versichere(w.Ich, f.Nr, w.R.Next(1, 12), w.R.Next(2) == 0, w.R.Next(2) == 0)),
        ("beruf", w => w.K.Geld.WechsleBeruf(w.Ich, w.Aus(w.Berufe_))),
        ("urlaub", w => { var ab = w.Bald(); return w.K.Geld.NimmFrei(w.Ich, ab, ab.AddDays(w.R.Next(1, 60))); }),
        ("antrag", w => { var f = w.Meine(x => x.Stand == Fahrtstand.Geplant); var g = w.K.Geld.AlleGeber(w.K.Heute.Year); return f is not null && g.Count > 0 && w.K.Geld.StelleAntrag(f.Nr, w.Aus(g).Kennung) == Stiftungsnein.Keins; }),
        ("vorab", w => w.Meine(x => x.Stand == Fahrtstand.Geplant) is { } f && w.K.Geld.VerkaufeVorab(w.Ich, f.Nr, (Medium)w.R.Next(3)) > 0),
        ("danach", w => w.Meine(x => x.Stand == Fahrtstand.Vorbei) is { } f && w.K.Geld.VerkaufeDanach(w.Ich, f.Nr, w.R.NextDouble() * 10, (Medium)w.R.Next(3)) > 0),
        ("aufschub", w => { var v = w.K.Geld.Vertraege(w.Ich); return v.Count > 0 && w.K.Geld.BitteUmAufschub(w.Aus(v).Nr); }),
        ("bestelle_bild", w => w.K.Geld.BestelleBild(w.Ich, w.Ziel(), "nord")),
        ("bestelle_buch", w => w.K.Geld.BestelleBuch(w.Ich, w.Ziel())),
        ("bitte_bild", w => w.K.Geld.BitteUmBild(w.Ich, w.Wer(), w.Ziel(), "nord") == Bildantwort.Ja),
        ("vermarkte", w => { var v = w.K.Ruhm.Vermarktungswege(w.Ich); if (v.Count == 0) return false; var x = w.Aus(v); return w.K.Ruhm.BeginneVermarktung(x.FahrtNr, x.Was, w.R.Next(4) == 0); }),
        ("nenne_route", w => w.Meine() is { } f && w.K.Ruhm.NenneRoute(f.Ziel, f.Route, "Mein Weg")),
        ("entschuldige", w => w.K.Beziehungen.Entschuldige(w.Ich, w.Wer())),
        ("treffen", w => w.K.Beziehungen.FragtNachTreffen(w.Wer()) != Privatantwort.GehtNicht),
        ("privat", w => { w.K.Beziehungen.Frage((Privatfrage)w.R.Next(8)); return true; }),
        ("zeit_zusammen", w => { w.K.Beziehungen.ZeitZusammen(w.Wer(), 1); return true; }),
        ("zusammen_weg", w => w.K.Beziehungen.FahrtZusammenWeg(w.Bald(), w.R.Next(2, 30), w.R.Next(2) == 0, w.R.Next(2) == 0 ? "" : w.Ziel())),
        ("frage_mentor", w => { w.K.Beziehungen.FragtMentor(w.Wer()); return true; }),
        ("wort_einlegen", w => w.Meine(x => x.Stand == Fahrtstand.Geplant) is { } f && w.K.Beziehungen.LegtWortEin(w.K.Beziehungen.Mentor(w.Ich) ?? w.Wer(), w.Ich, f.Nr)),
        ("frage_berg", w => { w.K.Beziehungen.FragtNachBerg(w.Ich, w.Wer(), w.Ziel(), "", w.R.Next(2) == 0); return true; }),
        ("umzug", w => w.K.Leute.Wohnorte.Count > 0 && w.K.Leute.PlaneUmzug(w.Ich, w.Aus(w.K.Leute.Wohnorte))),
        ("kind_mit", w => w.K.Beziehungen.Kinder(w.Ich) > 0 && w.K.Leute.KindMitnehmen(w.Ich, w.R.Next(w.K.Beziehungen.Kinder(w.Ich)), w.R.Next(2) == 0)),
        ("wochentag", w => { w.K.Kalender.SetzeWochentag((DayOfWeek)w.R.Next(7), w.Plan()); return true; }),
        ("tag", w => { w.K.Kalender.SetzeTag(w.Bald(20), w.Plan()); return true; }),
        ("termin", w => { w.K.Kalender.Trage(w.Bald(), "test/x", TextRef.Von("karriere_zuhause.x")); return true; }),
    };

    static readonly string[] _berufe = typeof(Berufe).GetFields().Where(f => f.IsLiteral && f.FieldType == typeof(string)).Select(f => (string)f.GetRawConstantValue()).ToArray();
    public string[] Berufe_ => _berufe;
    Tagesplan Plan()
    {
        string[] was = { "arbeit", "training", "klettergarten", "familie", "freunde", "erholung" };
        var eins = Aus(was); var zwei = Aus(was); return new Tagesplan(new Tat(eins), R.Next(2) == 0 || eins == zwei ? null : new Tat(zwei));
    }

    public void Antworte(double p = .85)
    {
        foreach (var f in K.Fragen.Offen.ToArray())
            if (R.NextDouble() < p) Versuch("antwort " + f.Art, () => K.Fragen.Beantworte(f.Nr, R.Next(3) == 0 ? f.Vorschlag : R.Next(f.Antworten.Count)));
    }

    public void Schritt()
    {
        if (K.SpielerLebt)
        {
            Antworte(.6);
            for (int i = R.Next(4); i > 0 && K.SpielerLebt; i--) { var a = Aus(Aktionen); Versuch(a.Name, () => a.Tun(this)); }
        }
        try
        {
            if (K.SpielerAmBerg is { } f && FragtSeiten.AmBerg) AmBerg(f);
            else if (R.Next(3) == 0) K.BisEtwasPassiert(R.Next(1, 90)); else K.Weiter(R.Next(1, 30));
        }
        catch (Exception x) { Melde("zeit", x); throw; }
    }

    public void AmBerg(Fahrt f)
    {
        K.FolgeDemBerg(K.Heute.AddDays(R.Next(1, Math.Max(2, f.BergBis.DayNumber - f.BergAb.DayNumber))));
        if (K.SpielerAmBerg is null) return;
        var oben = R.Next(2) == 0 ? f.Leute.Where(x => K.Bestand.Lebt(x)).ToArray() : Array.Empty<int>();
        Kern.KarriereVomBerg(oben.Length > 0 ? new Bergergebnis(oben, K.Heute, f.Route) : Bergergebnis.Umgekehrt);
    }

    public void Bis(DateOnly ziel, int hoechstensSchritte = 100000)
    {
        int n = 0;
        while (K.Heute < ziel && n++ < hoechstensSchritte)
        {
            if (!K.SpielerLebt) { if (!Weiterspielen()) { while (K.Heute < ziel) K.BisZu(ziel); return; } }
            Schritt();
        }
    }

    static readonly MethodInfo _wechsel = typeof(Spielkern).GetMethod("SpielerWechselt", BindingFlags.NonPublic | BindingFlags.Instance);
    public bool Weiterspielen(int? neu = null)
    {
        var n = neu ?? (K.Ruhm.Nachfolger.Count > 0 && R.Next(2) == 0 ? Aus(K.Ruhm.Nachfolger).Nummer : Aus(K.Bestand.Lebende.Select(p => p.Nummer).ToArray()));
        if (n == 0) return false;
        _naechste.SetValue(Kern, Wahl);
        try { _wechsel.Invoke(Kern, new object[] { n }); Spur.Add($"wechsel zu {n} am {K.Heute}"); return true; }
        catch (Exception x) { Melde("wechsel", x); return false; }
        finally { _naechste.SetValue(Kern, null); }
    }
}
