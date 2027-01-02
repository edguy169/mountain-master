using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Was nur beim Spieler steht: wen er gerade trifft, und was zwischen ihm und seinem Partner los ist.</summary>
internal sealed class Zweisam
{
    public Offen Offen; public bool OffenGefragt;
    // Kennenlernen (P198)
    public int Schwarm, Treffen, Zuletzt; public double Angespart; public bool NachDemBeruf;
    /// <summary>Wer Nein gesagt hat und wann.</summary>
    public readonly Dictionary<int, int> Nein = new();
    /// <summary>In welchem Monat es schon gesagt hat, dass es nicht klettern will, je Kind.</summary>
    public readonly SortedDictionary<int, int> KindGefragt = new();
    // Was der Partner aushält (P257, P307)
    public int Ruhig, Gute; public readonly int[] Letzter = new int[5];
    /// <summary>Touren der letzten zwei Jahre: Tag, wie gefährlich sie klangen, wie schwer sie waren.</summary>
    public readonly List<(int Tag, int Stufe, int Schwere)> Touren = new();
    /// <summary>Was er ihm über eine Fahrt gesagt hat.</summary>
    public readonly Dictionary<int, (int Stufe, Gesagt Was)> Gesagt = new();
    /// <summary>Was für ihn im Basislager schon bezahlt ist, solange die Fahrt nicht begonnen hat: Fahrt und Betrag.</summary>
    public readonly SortedDictionary<int, int> Bezahlt = new();
    /// <summary>Touren, von denen er noch nicht die Wahrheit weiß: Tag, Stufe, ob gelogen, Ziel.</summary>
    public readonly List<(int Tag, int Stufe, int Luege, string Ziel)> Unklar = new();
    /// <summary>Ärger der letzten zwölf Monate, weil er zu lange weg war (P255).</summary>
    public readonly List<(int Tag, double Minus)> WegAerger = new();
    public int AlleinSeit;
    // Trennung (P265)
    public bool Gewarnt, Entschuldigt; public int ZuhauseBis;
    // Heiraten, Kinder, Wohnen (P260 bis P264)
    public int WillSeit, Hingehalten, NeinZusammen, NeinUmzug, ReiseBis, WohntSeit, Kaufwunsch; public bool Kinderwunsch, PartnerWill, Angesprochen, VaterZuhause;
    // Gemeinsames Geld (P259)
    public readonly int[] Geld = new int[6]; public int Heimlich;
    // Reisen (P306)
    public readonly List<(int Tag, double Plus)> Reisen = new(); public int UrlaubBis, UrlaubTage; public bool UrlaubKinder;
    // Die Ereignisse zuhause (WM7.3): worüber er sich zuletzt geärgert hat, was versprochen ist, und was für eine Fahrt vom gemeinsamen Geld frei ist
    public string Grund = ""; public int TerminBis, NeinHeirat, Durchhalten, Lohn, Fehlte, UrlaubAb; public bool Geht, Geredet, Verschoben, PolizeiWar; public readonly SortedDictionary<int, int> Nur = new();

    public JsonNode Schreibe() => new JsonObject
    {
        ["n"] = new JsonArray((int)Offen, OffenGefragt ? 1 : 0, Schwarm, Treffen, Zuletzt, NachDemBeruf ? 1 : 0, Ruhig, Gute, AlleinSeit, Gewarnt ? 1 : 0, Entschuldigt ? 1 : 0, ZuhauseBis, WillSeit, Hingehalten, NeinZusammen, NeinUmzug, ReiseBis, WohntSeit, Kaufwunsch, Kinderwunsch ? 1 : 0, PartnerWill ? 1 : 0,
            Angesprochen ? 1 : 0, VaterZuhause ? 1 : 0, Heimlich, UrlaubBis, UrlaubTage, UrlaubKinder ? 1 : 0, TerminBis, NeinHeirat, Durchhalten, Lohn, Fehlte, UrlaubAb, Geht ? 1 : 0, Geredet ? 1 : 0, Verschoben ? 1 : 0, PolizeiWar ? 1 : 0), ["grund"] = Grund, ["nur"] = Liste(Nur.SelectMany(x => new[] { x.Key, x.Value })),
        ["unklar"] = new JsonArray(Unklar.SelectMany(x => new JsonNode?[] { x.Tag, x.Stufe, x.Luege, x.Ziel }).ToArray()), ["frei"] = Angespart, ["letzter"] = Liste(Letzter), ["geld"] = Liste(Geld), ["kind"] = Liste(KindGefragt.SelectMany(x => new[] { x.Key, x.Value })), ["nein"] = Liste(Nein.OrderBy(x => x.Key).SelectMany(x => new[] { x.Key, x.Value })), ["touren"] = Liste(Touren.SelectMany(t => new[] { t.Tag, t.Stufe, t.Schwere })),
        ["gesagt"] = Liste(Gesagt.OrderBy(x => x.Key).SelectMany(x => new[] { x.Key, x.Value.Stufe, (int)x.Value.Was })), ["weg"] = new JsonArray(WegAerger.SelectMany(x => new JsonNode?[] { x.Tag, x.Minus }).ToArray()), ["bezahlt"] = Liste(Bezahlt.SelectMany(x => new[] { x.Key, x.Value })), ["reisen"] = new JsonArray(Reisen.SelectMany(x => new JsonNode?[] { x.Tag, x.Plus }).ToArray()),
    };
    private static JsonArray Liste(IEnumerable<int> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    public static Zweisam Lies(JsonNode j)
    {
        int[] L(string n) => j[n]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); var a = L("n"); bool B(int i) => a[i] != 0;
        var z = new Zweisam { Offen = (Offen)a[0], OffenGefragt = B(1), Schwarm = a[2], Treffen = a[3], Zuletzt = a[4], NachDemBeruf = B(5), Ruhig = a[6], Gute = a[7], AlleinSeit = a[8], Gewarnt = B(9), Entschuldigt = B(10), ZuhauseBis = a[11], WillSeit = a[12], Hingehalten = a[13], NeinZusammen = a[14], NeinUmzug = a[15],
            ReiseBis = a[16], WohntSeit = a[17], Kaufwunsch = a[18], Kinderwunsch = B(19), PartnerWill = B(20), Angesprochen = B(21), VaterZuhause = B(22), Heimlich = a[23], UrlaubBis = a[24], UrlaubTage = a[25], UrlaubKinder = B(26), Angespart = j["frei"]!.GetValue<double>() };
        L("letzter").CopyTo(z.Letzter, 0); L("geld").CopyTo(z.Geld, 0);
        if (j["kind"] is not null) foreach (var x in L("kind").Chunk(2)) z.KindGefragt[x[0]] = x[1];
        foreach (var x in L("nein").Chunk(2)) z.Nein[x[0]] = x[1]; foreach (var x in L("touren").Chunk(3)) z.Touren.Add((x[0], x[1], x[2])); foreach (var x in L("gesagt").Chunk(3)) z.Gesagt[x[0]] = (x[1], (Gesagt)x[2]);
        foreach (var x in j["weg"]!.AsArray().Chunk(2)) z.WegAerger.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<double>())); foreach (var x in j["reisen"]!.AsArray().Chunk(2)) z.Reisen.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<double>()));
        foreach (var x in j["unklar"]!.AsArray().Chunk(4)) z.Unklar.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<int>(), x[2]!.GetValue<int>(), x[3]!.GetValue<string>()));
        if (a.Length > 27) { (z.TerminBis, z.NeinHeirat, z.Durchhalten, z.Lohn, z.Fehlte, z.UrlaubAb) = (a[27], a[28], a[29], a[30], a[31], a[32]); (z.Geht, z.Geredet, z.Verschoben, z.PolizeiWar) = (B(33), B(34), B(35), B(36)); z.Grund = j["grund"]!.GetValue<string>(); foreach (var x in L("nur").Chunk(2)) z.Nur[x[0]] = x[1]; }
        if (j["bezahlt"] is not null) foreach (var x in L("bezahlt").Chunk(2)) z.Bezahlt[x[0]] = x[1];
        return z;
    }
}
/// <summary>Was er dem Partner über eine Tour gesagt hat (P257).</summary>
internal enum Gesagt : byte { Wahrheit, HalbSoWild, Nichts }

// Der Spieler und sein Partner (P198, P201, P255 bis P266, P306, P307)
public sealed partial class Beziehungsthema
{
    private Zweisam Z = new();
    private Leben Ich => _leben[K.Spieler];
    private int Er => Ich.Partner;
    private double ErMag => Sympathie(Er, K.Spieler);

    private void VerbindePrivatleben()
    {
        VerbindeFamilie();
        // Für den Partner gibt es keine Zeit im Wochenplan (P306), ein Tag mit der Familie ist ein freier Tag zuhause
        K.Kalender.Biete("familie", t => ZeitZusammen(t.Wer, t.Anteil));
        K.Kalender.Biete("freunde", t => { ZeitZusammen(t.Wer, t.Anteil); TrifftFreund(t.Wer, t.Anteil); });
        K.Kalender.Biete("treffen", t => Trifft(t.Angabe, t.Anteil));
        BeiWahl("kind_will_nicht", (f, w, _) => { if (w == "kind_zwingen" && K.Leute.KindMitnehmen(K.Spieler, (int)f.Zahl, true)) Schreibe(0, TextRef.Von("karriere_beziehungen.kind_gezwungen")); });
        K.Kalender.Biete("kind", t => MitDemKind(t.Angabe, t.Anteil));
        Frage("offen", (f, w) => { Z.Offen = (Offen)w; });
        Frage("wiedersehen", (f, w) => { if (w == 0 && Lebt(f.Von)) Beginne(f.Von); });
        Frage("will_treffen", (f, w) => { if (w == 0 && Lebt(f.Von)) Beginne(f.Von); });
        Frage("verabredung", Ausgemacht);
        Faellig("beziehungen/treffen", v => { if (!K.SpielerLebt || Z.Schwarm != v.Wer || !Lebt(v.Wer)) return; if (K.SpielerAmBerg is null && K.Lage == Lebenslage.Zuhause) Verabredet(v.Angabe); else Schreibe(v.Wer, TextRef.Von("karriere_beziehungen.treffen_ausgefallen", ("wer", Name(v.Wer)))); });
        Frage("was_machst_du", (f, w) => Erzaehle((Gesagt)w));
        Frage("paar", (f, w) => { if (w == 0) WirdPaar(f.Von); else Schluss(); });
        Frage("gefahr", (f, w) => SagtZurTour((int)f.Zahl, (Gesagt)w));
        BeiWahl("mitkommen", (f, w, _) => NimmtPartnerMit((int)f.Zahl, w)); VerbindeZuhause();
        Frage("aussprache", (f, w) => Aussprache(w));
        Frage("zusammenziehen", (f, w) => { if (HabPartner && f.Von == Er && w != 1) Frage(w == 0 ? Privatfrage.Zusammenziehen : Privatfrage.Heiraten); });
        Frage("kinderwunsch", (f, w) => { if (w == 0) Z.Kinderwunsch = true; });
        Auf<MonatVorbei>(_ => { if (K.SpielerLebt) MonatMitPartner(); });
        Auf<FahrtGeplant>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler)) ErfaehrtPlan(m.Fahrt); });
        Auf<KommtDazu>(m => { if (IstSpieler(m.Wer) && K.SpielerLebt) ErfaehrtPlan(m.Fahrt); });
        Auf<FahrtBeginnt>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler)) FaehrtLos(m.Fahrt); });
        Auf<FahrtVorbei>(m => WiederZuhause(m.Fahrt)); Auf<BleibtDort>(m => ZogDortEin(m.Fahrt, m.Wer)); Auf<WiederDaheim>(m => { int seit = _dort.GetValueOrDefault(m.Wer), tage = K.SpielerLebt && IstSpieler(m.Wer) && seit > 0 ? Tag - seit : 0; bool allein = tage > 0 && !WohntAuchDort(Ich.Partner, m.Wer); ZogDortAus(m.Wer); if (allein) KommtHeim("", tage); }); Auf<Gestorben>(m => _dort.Remove(m.Wer)); Auf<Umgezogen>(m => ZogDortAus(m.Wer));
        Auf<FahrtGeplatzt>(m => { Z.Gesagt.Remove(m.Fahrt.Nr); Z.Nur.Remove(m.Fahrt.Nr); PartnerBleibtDoch(m.Fahrt); });
        Auf<NichtDabei>(m => { if (IstSpieler(m.Wer)) { Z.Gesagt.Remove(m.Fahrt.Nr); Z.Nur.Remove(m.Fahrt.Nr); PartnerBleibtDoch(m.Fahrt); } });
        Auf<Umgezogen>(m => ZiehenUm(m.Wer, m.Nach));
        Auf<Geheiratet>(m => { if (IstSpieler(m.Wer)) { Z.WohntSeit = Z.WohntSeit == 0 ? Tag : Z.WohntSeit; Schreibe(m.Partner, TextRef.Von("karriere_beziehungen.geheiratet", ("wer", Name(m.Partner)))); if (Z.TerminBis > 0) { Z.TerminBis = 0; HaeltWort(K.Spieler, m.Partner, true); } if (HabPartner) FragtNachFest(); } });
        Auf<KindGeboren>(m => { if (IstSpieler(m.Elternteil)) { Z.Kinderwunsch = false; KindIstDa(m.Nummer); } });
        Faellig("beziehungen/urlaub", _ => UrlaubVorbei()); Faellig("beziehungen/zeltplatz", _ => { if (K.SpielerLebt) KommtDiePolizei(); });
        Faellig("beziehungen/versprochen", v => { if (K.SpielerLebt && HabPartner && Z.ReiseBis == (int)v.Zahl) { Z.ReiseBis = 0; BrichtVersprechen("karriere_beziehungen.reise_vergessen"); } });
        Faellig("beziehungen/daheim", v => { if (K.SpielerLebt && HabPartner && Z.ZuhauseBis == (int)v.Zahl) { Z.ZuhauseBis = 0; HaeltWort(K.Spieler, Er, true); } });
        Auf<ZeitungDa>(_ => LiestZeitung());
        VerbindeGlaube();
    }

    private bool HabPartner => K.SpielerLebt && !Ich.Allein && Ich.Partner != 0;
    private void Frage(string art, Action<Karrierefrage, int> tun) => K.Fragen.BeiAntwort("beziehungen/" + art, tun);
    private void Stelle(string art, TextRef text, string[] antworten, int vorschlag, int ohne, int tage, int von = 0, long zahl = 0) =>
        Fragt(art, text, antworten.Select(a => new TextRef("karriere_beziehungen.antwort_" + a, text.Werte)).ToArray(), vorschlag, ohne, K.Heute.AddDays(tage), von, zahl);

    private void KommtPrivat(Mensch p) => KommtFamilie(p);
    private void JahrPrivat(int wer) { PruefeKletterpaar(wer); WillDenSpielerTreffen(wer); JahrMentor(wer); }
    private void VergissPrivat(int wer) { _leben.Entferne(wer); VergissMentor(wer); if (Z.Schwarm == wer) Z.Schwarm = 0; Z.Nein.Remove(wer); }

    private void SchreibePrivat(JsonObject teil)
    {
        teil["zweisam"] = Z.Schreibe();
        if (_begleiter.Count > 0) teil["begleiter"] = new JsonArray(_begleiter.OrderBy(x => x.Key).SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
        if (_dort.Count > 0) teil["dort"] = new JsonArray(_dort.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
        SchreibeGlaube(teil); SchreibeMentor(teil); SchreibeTricks(teil);
    }
    private void LiesPrivat(JsonObject teil)
    {
        if (teil["zweisam"] is { } z) Z = Zweisam.Lies(z);
        foreach (var x in (teil["begleiter"]?.AsArray() ?? new JsonArray()).Chunk(2)) _begleiter[x[0]!.GetValue<int>()] = x[1]!.GetValue<int>();
        foreach (var x in (teil["dort"]?.AsArray() ?? new JsonArray()).Chunk(2)) _dort[x[0]!.GetValue<int>()] = x[1]!.GetValue<int>();
        LiesGlaube(teil); LiesMentor(teil); LiesTricks(teil);
        if (K.Spieler != 0 && _leben.Finde(K.Spieler) is { } ich && !ich.Allein && ich.Partner != 0) StattTreffen(new Tat("familie"));      // ältere Spielstände haben es noch im Wochenplan (WM-NACHFIX, 5B F33)
    }

    // ---- Kennenlernen (P198) ------------------------------------------------------------------------------------------------------------------------------------

    public Offen OffenFuer { get => Z.Offen; set { Z.Offen = value; Z.OffenGefragt = true; } }
    private bool OffenFuerGeschlecht(bool frau) => Z.Offen == Offen.Beide || Z.Offen == (frau ? Offen.Frauen : Offen.Maenner);

    private void TagPrivat(int ich)
    {
        if (K.Bestand.Alter(ich) < D.Treffen.AbAlter) return;
        // Einmal am Anfang gefragt, danach ist es ein Schalter
        if (!Z.OffenGefragt) { Z.OffenGefragt = true; Stelle("offen", TextRef.Von("karriere_beziehungen.frage_offen"), new[] { "offen_niemand", "offen_frauen", "offen_maenner", "offen_beide" }, Wer(ich).Frau ? 2 : 1, 0, 30); }
        if (Z.Schwarm != 0) { if (!Lebt(Z.Schwarm)) Z.Schwarm = 0; else if (Tag - Z.Zuletzt > D.Treffen.Wochen * 7) { Schreibe(Z.Schwarm, TextRef.Von("karriere_beziehungen.eingeschlafen", ("wer", Name(Z.Schwarm)))); Schluss(); } else if (!K.Seiten.FragtSpieler && (Tag - Z.Zuletzt) % 14 == 13) Verabredet("wandern"); return; }
        if (!Ich.Allein || Z.Offen == Offen.Niemand || Wuerfel.Random() >= D.Treffen.Begegnung / 7) return;
        bool frau = Z.Offen == Offen.Beide ? Wuerfel.Random() < .5 : Z.Offen == Offen.Frauen;
        int wer = Erfinde(ich, frau);
        LerntKennen(ich, wer, Wuerfel.Choice(new[] { Kennenlernort.Beruf, Kennenlernort.UeberFreunde }));
        Stelle("wiedersehen", TextRef.Von("karriere_beziehungen.frage_wiedersehen", ("wer", Name(wer)), ("alter", K.Bestand.Alter(wer))), new[] { "wiedersehen", "nicht_wiedersehen" }, 0, 1, 14, wer);
    }

    private void Beginne(int wer) { if (!Ich.Allein) return; (Z.Schwarm, Z.Treffen, Z.Zuletzt, Z.Angespart, Z.NachDemBeruf) = (wer, 0, Tag, 0, false); if (!Kennt(K.Spieler, wer)) LerntKennen(K.Spieler, wer, Kennenlernort.UeberFreunde); if (K.Seiten.FragtSpieler) FragtWasUnternehmen(wer); }

    /// <summary>Nach dem Ja wird gleich etwas ausgemacht, sonst passiert nichts und es schläft ein (WM-FUNDE S F6). Vorgeschlagen ist der Sonntag.</summary>
    private void FragtWasUnternehmen(int wer)
    {
        int tage = (7 - (int)K.Heute.DayOfWeek) % 7; if (tage == 0) tage = 7; var tag = K.Heute.AddDays(tage);
        var was = D.Unternehmungen.Append("selbst").ToArray();
        Fragt("verabredung", TextRef.Von("karriere_beziehungen.frage_verabredung", ("wer", Name(wer)), ("tag", tag.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))), was.Select(a => new TextRef("karriere_beziehungen.antwort_treffen_" + a, new Dictionary<string, string>())).ToArray(), Math.Max(0, Array.IndexOf(was, "wandern")), Math.Max(0, Array.IndexOf(was, "wandern")), K.Heute.AddDays(Math.Max(0, tage - 1)), wer);
    }
    private void Ausgemacht(Karrierefrage f, int w)
    {
        var was = D.Unternehmungen.ToArray(); if (w < 0 || w >= was.Length || Z.Schwarm != f.Von || !Lebt(f.Von)) return;
        int tage = (7 - (int)f.Bis.DayOfWeek) % 7; Merke(f.Bis.AddDays(tage == 0 ? 7 : tage), "beziehungen/treffen", f.Von, 0, was[w]);
    }
    private void Schluss() { (Z.Schwarm, Z.Treffen, Z.Angespart, Z.NachDemBeruf) = (0, 0, 0, false); StattTreffen(null); }
    /// <summary>Wer keinen mehr trifft, hat auch nichts davon im Wochenplan stehen. Beim Paar wird daraus Zeit zuhause (WM-FUNDE S F33).</summary>
    private void StattTreffen(Tat? neu)
    {
        var woche = K.Kalender.Woche; for (int i = 0; i < woche.Count; i++)
        {
            var p = woche[i]; if (p.Erste.Was != "treffen" && p.Zweite?.Was != "treffen") continue;
            var l = new[] { p.Erste, p.Zweite }.Where(t => t is not null).Select(t => t!.Was == "treffen" ? neu : t).Where(t => t is not null).Distinct().ToArray();
            K.Kalender.SetzeWochentag((DayOfWeek)((i + 1) % 7), l.Length == 0 ? new Tagesplan(new Tat("erholung")) : new Tagesplan(l[0]!, l.Length > 1 ? l[1] : null));
        }
    }

    /// <summary>Jedes Treffen kostet einen freien Tag, zwei halbe gehen auch.</summary>
    private void Trifft(string was, double anteil) { if (_leben.Finde(K.Spieler) is { Allein: false, Partner: not 0 }) { StattTreffen(new Tat("familie")); return; } if (Z.Schwarm == 0) return; Z.Angespart += anteil; if (Z.Angespart < .999) return; Z.Angespart = 0; Verabredet(D.Unternehmungen.Contains(was) ? was : "wandern"); }

    private void Verabredet(string was)
    {
        int ich = K.Spieler, wer = Z.Schwarm; Z.Zuletzt = Tag; Z.Treffen++;
        double plus = Wuerfel.Random() < D.Trefferchance(Zuege(ich), Zuege(wer), was) ? D.Treffen.Gut : Wuerfel.Random() < D.Treffen.Schief ? D.Treffen.Schlecht : D.Treffen.Mittel;
        Wirkt(wer, ich, 0, plus); Wirkt(ich, wer, 0, Math.Max(0, plus));
        Schreibe(wer, TextRef.Von(plus >= D.Treffen.Gut ? "karriere_beziehungen.treffen_gut" : plus > 0 ? "karriere_beziehungen.treffen_mittel" : "karriere_beziehungen.treffen_schlecht", ("wer", Name(wer))));
        WieWeiter();
    }

    private void WieWeiter()
    {
        int ich = K.Spieler, wer = Z.Schwarm; double s = Sympathie(wer, ich);
        if (s < D.Treffen.Vorbei) { Schreibe(wer, TextRef.Von("karriere_beziehungen.nichts_draus", ("wer", Name(wer)))); Schluss(); return; }
        if (s >= D.Treffen.Paar)
        {
            int bekannt = BekanntAls(); int kann = D.RuhigBis(Zuege(wer));
            bool weissEs = K.Bestand[wer].Art == Personenart.Kletterer || K.Ruhm.Ruhm(ich) >= D.Gefahr.Ruhm;
            if (!Z.NachDemBeruf && bekannt > kann)
            {
                // Wer selbst klettert oder wen das ganze Land kennt, der muss nichts erzählen (P307)
                if (weissEs) Erzaehle(Gesagt.Wahrheit); else Stelle("was_machst_du", TextRef.Von("karriere_beziehungen.frage_was_machst_du", ("wer", Name(wer))), new[] { "sagt_wahrheit_" + WasEsAusmacht(), "halb_so_wild", "ausweichen" }, 0, 2, 14, wer);
                return;
            }
            if (!Z.NachDemBeruf) Z.Ruhig = 1;
            Stelle("paar", TextRef.Von("karriere_beziehungen.frage_paar", ("wer", Name(wer))), new[] { "paar_ja", "paar_nein" }, 0, 1, 14, wer);
            return;
        }
        if (Z.Treffen >= D.Treffen.Treffen) { Schreibe(wer, TextRef.Von("karriere_beziehungen.nichts_draus", ("wer", Name(wer)))); Schluss(); }
    }

    /// <summary>„Was machst du da oben eigentlich?“ (P307)</summary>
    private void Erzaehle(Gesagt was)
    {
        int ich = K.Spieler, wer = Z.Schwarm; if (wer == 0 || !Lebt(wer)) return;
        int stufe = BekanntAls(), kann = D.RuhigBis(Zuege(wer)), weiss = was == Gesagt.Wahrheit ? stufe : was == Gesagt.HalbSoWild ? stufe - 1 : 1;
        (Z.NachDemBeruf, Z.Ruhig) = (true, weiss); if (was == Gesagt.HalbSoWild) Z.Gesagt[0] = (stufe, was);
        Wirkt(wer, ich, 0, -D.ZuGefaehrlich(weiss - kann)); Z.Treffen = 0;
        WieWeiter();
    }

    /// <summary>Wofür man bekannt ist: die höchste Stufe, die man in den letzten zwei Jahren mindestens dreimal gemacht hat, oder einmal so schwer, dass es jeder kennt.</summary>
    private int BekanntAls()
    {
        int ab = K.Heute.AddYears(-D.Gefahr.BekanntJahre).DayNumber; Z.Touren.RemoveAll(t => t.Tag < ab);
        for (int s = 4; s > 1; s--) if (Z.Touren.Count(t => t.Stufe >= s) >= D.Gefahr.BekanntTouren || Z.Touren.Any(t => t.Stufe >= s && t.Schwere >= D.Taten.Ueberall)) return s;
        return 1;
    }
    /// <summary>Die Antwort nennt, was es ausmacht. ANNAHME: gesagt wird nur, wie arg es ist, Einzelheiten gibt es, sobald der Berg sie liefert.</summary>
    private string WasEsAusmacht() => BekanntAls() switch { 4 => "wahnsinn", 3 => "gefaehrlich", _ => "gross" };

    private void WirdPaar(int wer)
    {
        if (!Ich.Allein || !Lebt(wer)) return;
        var (a, b) = (Ich, _leben[wer]); int ich = K.Spieler;
        foreach (var (l, andere) in new[] { (a, wer), (b, ich) }) { (l.Stand, l.Partner, l.PartnerFrau, l.Seit, l.Heirat, l.WohntMit, l.WirdZusammen, l.WirdHeiraten, l.WirdGetrennt, l.WirdNeu) = (Familienstand.Zusammen, andere, Wer(andere).Frau, Tag, 0, false, 0, 0, 0, 0); if (l.KindVon == 0) l.WirdKind.Clear(); }
        MerkeLeben(wer, b);
        var gesagt = Z.Gesagt; int bekannt = Math.Max(1, Z.Ruhig); var alt = Z; Z = new Zweisam { Offen = alt.Offen, OffenGefragt = true }; Z.Touren.AddRange(alt.Touren); foreach (var (k, v) in alt.Nein) Z.Nein[k] = v; if (gesagt.TryGetValue(0, out var luege)) Z.Gesagt[0] = luege;
        Z.Ruhig = Math.Max(D.RuhigBis(Zuege(wer)), Math.Min(bekannt, D.RuhigHoechstens(Zuege(wer))));
        Z.PartnerWill = Wuerfel.Random() < D.WillKind(K.Heute.Year);
        StattTreffen(new Tat("familie"));
        Schreibe(wer, TextRef.Von("karriere_beziehungen.jetzt_paar", ("wer", Name(wer))));
        Melde(new Zusammengekommen(ich, wer));
    }

    /// <summary>Ein befreundeter Kletterer (P198). Die Hälfte sieht einen nur als Freund.</summary>
    public Privatantwort FragtNachTreffen(int wen)
    {
        int ich = K.Spieler;
        if (!K.SpielerLebt || !Ich.Allein || Z.Schwarm != 0 || !Lebt(wen) || K.Bestand.Alter(wen) < 18 || K.Bestand.Alter(ich) < 18 || Stufe(ich, wen) < Freundschaft.Freund || FindePaar(ich, wen) is { Familie: true } || Z.Nein.TryGetValue(wen, out int am) && Tag - am < D.Treffen.NachMonaten * 30.44) return Privatantwort.GehtNicht;
        if (_leben.Finde(wen) is not { Allein: true }) return Privatantwort.Nein;
        if (!StehtAuf(wen, Wer(ich).Frau) || Fest("nur_freund", wen, DateOnly.FromDayNumber(1 + K.Heute.Year)) < D.Treffen.NurFreund) { Z.Nein[wen] = Tag; return Privatantwort.Nein; }
        Beginne(wen); return Privatantwort.Ja;
    }
    /// <summary>Andere Kletterer fragen den Spieler genauso, wenn der Schalter passt.</summary>
    private void WillDenSpielerTreffen(int wer)
    {
        if (!K.SpielerLebt || Z.Schwarm != 0 || !Ich.Allein || K.Bestand.Alter(K.Spieler) < 18 || K.Bestand.Alter(wer) < 18 || !OffenFuerGeschlecht(Wer(wer).Frau) || Stufe(wer, K.Spieler) < Freundschaft.Freund || FindePaar(wer, K.Spieler) is { Familie: true } || _leben.Finde(wer) is not { Allein: true } || !StehtAuf(wer, Wer(K.Spieler).Frau)) return;
        if (Math.Abs(Wer(wer).Geburtstag.DayNumber - Wer(K.Spieler).Geburtstag.DayNumber) > D.Kletterpaar.Alter * Jahr || Sympathie(wer, K.Spieler) < D.Stufen[0].Sympathie || Fest("nur_freund", wer, DateOnly.FromDayNumber(1 + K.Heute.Year)) < D.Treffen.NurFreund) return;
        Stelle("will_treffen", TextRef.Von("karriere_beziehungen.frage_will_treffen", ("wer", Name(wer))), new[] { "wiedersehen", "nicht_wiedersehen" }, 0, 1, 14, wer);
    }

    // ---- Jeden Monat (P255, P259, P261, P263, P264) ---------------------------------------------------------------------------------------------------------------

    /// <summary>So viele Tage war er in den letzten zwölf Monaten ohne den Partner weg, auch wenn er gerade unterwegs ist oder allein wohnt.</summary>
    private int WegTage(int wer, Leben l)
    {
        int ab = Tag - 365, n = WegSeit(wer, l, ab);
        if (IstSpieler(wer) && Z.AlleinSeit > 0) n = Math.Max(n, Tag - Math.Max(ab, Z.AlleinSeit));
        return n;
    }
    /// <summary>
    /// Tage ohne den Partner seit diesem Tag: Fahrten und die Zeit, die er nach einer Tour dort wohnen blieb (P226). Fährt er von dort aus gleich wieder los, zählt jeder Tag nur einmal.
    /// </summary>
    private int WegSeit(int wer, Leben l, int ab)
    {
        int n = 0, bis = Tag, dort = _dort.TryGetValue(wer, out int seit) && !WohntAuchDort(l.Partner, wer) ? Math.Min(Math.Max(ab, seit), bis) : bis; void Zaehle(int von, int nach) => n += Math.Max(0, Math.Min(nach, dort) - Math.Max(ab, von));
        for (int i = 0; i + 1 < l.Weg.Count; i += 2) Zaehle(l.Weg[i] - l.Weg[i + 1], l.Weg[i]); if (K.Fahrten.Laufende(wer) is { } f && !IstDabei(f, l.Partner)) Zaehle(f.Abreise.DayNumber, bis); return n + bis - dort;
    }
    /// <summary>Wer nach einer Tour dort wohnt, und seit wann.</summary>
    private readonly SortedDictionary<int, int> _dort = new();
    private bool WohntAuchDort(int partner, int wer) => partner > 0 && _dort.ContainsKey(partner) && K.Zeit.WohntBei(partner) == K.Zeit.WohntBei(wer);
    private void ZogDortEin(Fahrt f, int wer)
    {
        // Fuhr er schon von dort los, ist die Fahrt in der Zeit davor mit drin
        if (_dort.ContainsKey(wer)) ZogDortAus(wer); else if (_leben.Finde(wer) is { Allein: false } l && !IstDabei(f, l.Partner)) { l.Weg.Add(Tag); l.Weg.Add(Tag - f.Abreise.DayNumber); }
        _dort[wer] = Tag; if (!IstSpieler(wer) || !HabPartner || WohntAuchDort(Er, wer)) return;
        // Hat er versprochen, zuhause zu bleiben, bricht er das auch, wenn er nur nicht heimkommt
        if (Z.ZuhauseBis > Tag) { Z.ZuhauseBis = 0; BrichtVersprechen("karriere_beziehungen.doch_gefahren"); } else Schreibe(Er, TextRef.Von("karriere_beziehungen.bleibt_dort", ("wer", Name(Er)), ("ziel", K.Regeln.Berge[f.Ziel].Name)));
    }
    private void ZogDortAus(int wer)
    {
        if (!_dort.TryGetValue(wer, out int seit)) return; if (_leben.Finde(wer) is not { Allein: false } l || WohntAuchDort(l.Partner, wer)) { _dort.Remove(wer); return; }
        // Fahrten, die er von dort aus gemacht hat, stecken in dieser Zeit schon drin
        _dort.Remove(wer); for (int i = l.Weg.Count - 2; i >= 0; i -= 2) if (l.Weg[i] > seit) { if (l.Weg[i] - l.Weg[i + 1] < seit) l.Weg[i + 1] -= l.Weg[i] - seit; else { l.Weg.RemoveRange(i, 2); continue; } l.Weg[i] = seit; } l.Weg.Add(Tag); l.Weg.Add(Tag - seit);
    }
    private bool IstDabei(Fahrt f, int partner) => partner != 0 && (f.Leute.Contains(partner) || _begleiter.GetValueOrDefault(f.Nr) == partner);
    private bool KleinesKind(Leben l) => Juengstes(l) < 6;

    private void MonatMitPartner()
    {
        if (!HabPartner || Z.Geht) return;
        int ich = K.Spieler, er = Er; var l = Ich; var z = Zuege(er);
        // Zuhause wird es von allein besser, bis 80. Unterwegs nicht
        double weg = MonatsAnteilWeg();
        if (ErMag < D.ZuhauseBis) Wirkt(er, ich, 0, Math.Min(1 - weg, D.ZuhauseBis - ErMag));
        double ueber = WegTage(ich, l) / 30.44 - D.Wegbleiben(z, ErMag, KleinesKind(l));
        Z.WegAerger.RemoveAll(x => x.Tag <= Tag - 365);
        double schuldig = Math.Round(Beziehungsdaten.ZuLangeWeg(ueber) - Z.WegAerger.Sum(x => x.Minus), 2);
        if (schuldig > .01) { bool neu = Z.WegAerger.Count == 0; Z.WegAerger.Add((Tag, schuldig)); if (!Anlass(schuldig, "zu_lange_weg", neu ? new[] { "zuhoeren", "kuerzer_fahren", "so_lassen" } : null, "zuhoeren", ("tage", WegTage(ich, l)))) return; }
        if (!GemeinsamesGeld()) return;
        if (l.HatPartner && Z.WohntSeit > 0 && Tag - Z.WohntSeit is >= 183 and var da && da / 183 > (da - 30) / 183)
        {
            int fehlt = K.Geld.FehltAmLeben(ich, Zugnamen(er), ErMag, Z.Kaufwunsch > 0);
            if (fehlt > 0 && Z.Durchhalten == 0)
            {
                if (PartnerFragt) { if (!Anlass(5 * fehlt, "zu_wenig_leben", null, "", ("stufen", fehlt))) return; }
                else { FrageMit("zu_wenig_leben", TextRef.Von("karriere_beziehungen.frage_zu_wenig_leben", Wer2, ("stufen", fehlt), ("haeuslich", LebtLieber(z) ? 0 : 1)), NaechsteHeimkehr is null ? new[] { "mehr_goennen", "abwinken" } : new[] { "mehr_goennen", "durchhalten", "abwinken" }, K.Geld.Ueberschuss(ich) > 0 ? "mehr_goennen" : "abwinken", "abwinken", 30, er, fehlt); if (!HabPartner) return; }
            }
        }
        if (l.HatPartner) (Z.Lohn, Z.Fehlte) = (K.Geld.Lohn(ich), K.Geld.FehltAmLeben(ich, Zugnamen(er), ErMag, Z.Kaufwunsch > 0));
        if (l.HatPartner && (Z.Kaufwunsch == 0 || Tag - Z.Kaufwunsch >= 365 && !K.Geld.Haushalt(ich).Eigen) && !LebtLieber(z) && !PartnerFragt && K.Geld.KannKaufen(ich) is { } haus) FragtNachKauf(haus);
        if (!HeiratenWollen()) return;
        KinderWollen();
        if (l.Heirat == 0 && !l.WohntMit && Z.NeinZusammen == 0 && Tag - l.Seit > D.Heirat.MonateZusammen * 30.44 && KopfReicht(er)) { Z.NeinZusammen = 1; Stelle("zusammenziehen", TextRef.Von("karriere_beziehungen.frage_zusammenziehen", ("wer", Name(er))), new[] { "zusammenziehen_ja", "zusammenziehen_spaeter", "erst_heiraten" }, 0, 1, 30, er); if (!HabPartner) return; }
        PruefeTrennung(false);
    }
    private double MonatsAnteilWeg()
    {
        int n = WegSeit(K.Spieler, Ich, Tag - 30);
        return Z.AlleinSeit > 0 ? 1 : Math.Min(1, n / 30.0);
    }
    private string[] Zugnamen(int wer) => Wer(wer).Eigenschaften.Select(e => K.Kern.Eigenschaften[e].NameInDaten.ToLowerInvariant()).ToArray();
    private bool LebtLieber(UInt128 z) => (z & D.LebtLieber) != 0;
    private bool KopfReicht(int er) => D.EigenerKopf(Zuege(er)) + (ErMag >= 80 ? 1 : 0) >= D.Latte(Wohnland(er), K.Heute.Year);
    private string Wohnland(int wer) => K.Leute.Wohnland(wer) is { Length: > 0 } c ? K.Regeln.LandDeutsch(c) : K.Regeln.LandDeutsch(Wer(wer).Land);

    /// <summary>Etwas macht Ärger. Gibt nein, wenn er deshalb gegangen ist.</summary>
    /// <param name="antworten">Darauf kann der Spieler antworten, wenn der Partner nicht gerade über etwas anderes reden will. Sonst steht es nur im Tagebuch.</param>
    private bool Anlass(double minus, string warum, string[]? antworten = null, string vorschlag = "", params (string, object)[] werte)
    {
        if (minus <= 0 || !HabPartner) return HabPartner;
        Wirkt(Er, K.Spieler, 0, -minus); Z.Grund = warum; var w = werte.Prepend(Wer2).ToArray();
        void Zeile() => Schreibe(Er, TextRef.Von("karriere_beziehungen.aerger_" + warum, w.Append(("tag", K.Heute.DayNumber)).ToArray()));
        bool fragen = antworten is not null && !PartnerFragt && !Z.Geht; if (!fragen) Zeile();
        if (!PruefeTrennung(true)) return false; if (!fragen) return true; if (PartnerFragt || Z.Geht) { Zeile(); return true; }
        FrageMit(warum, TextRef.Von("karriere_beziehungen.frage_" + warum, w), antworten!, vorschlag, antworten![^1], 14, Er); return HabPartner;
    }

    /// <summary>Unter seinem Punkt denkt er ans Gehen (P265). Beim ersten Mal gibt es immer erst eine Aussprache.</summary>
    private bool PruefeTrennung(bool anlass)
    {
        if (!HabPartner) return false;
        int er = Er; double punkt = D.Punkt(Zuege(er), Ich.Heirat > 0 ? DateOnly.FromDayNumber(Ich.Heirat).Year : null, KinderDaheim(Ich) > 0), unter = punkt - ErMag;
        if (Z.Geht) return true;
        if (unter <= -D.WiederGut) { if (Z.Gewarnt) Schreibe(er, TextRef.Von("karriere_beziehungen.wieder_gut", ("wer", Name(er)))); Z.Gewarnt = Z.Entschuldigt = Z.Geredet = false; }
        if (unter <= 0) return true;
        if (!Z.Gewarnt)
        {
            Z.Gewarnt = true;
            Stelle("aussprache", TextRef.Von("karriere_beziehungen.frage_aussprache", ("wer", Name(er)), ("grund", Z.Grund)), new[] { "tut_mir_leid", "bleibe_zuhause", "nichts_aendern" }, 0, 2, 14, er);
            return HabPartner;
        }
        if (Wuerfel.Random() >= D.Geht(unter, anlass)) return true;
        return WillGehen();
    }

    private void Aussprache(int wahl)
    {
        if (!HabPartner) return;
        if (wahl == 0 && !Z.Entschuldigt)
        {
            Z.Entschuldigt = true;
            if (Vertrauen(Er, K.Spieler) >= D.Entschuldigung.Ab) { var (v, s, _) = D.Berg.Werte(Folgeart.StreitGeklaert); Wirkt(Er, K.Spieler, v, s); }
        }
        // ANNAHME: „Diesmal bleibe ich zuhause“ gilt ein halbes Jahr für alles, was länger als eine Woche dauert
        else if (wahl == 1) VersprichtZuhause();
    }

    private void BrichtVersprechen(string text) { int er = Er; Schreibe(er, TextRef.Von(text, ("wer", Name(er)))); HaeltWort(K.Spieler, er, false); PruefeTrennung(true); }

    private void TrenneSpieler()
    {
        // Kinder bleiben bei dem, der in den letzten zwölf Monaten mehr zuhause war (P202)
        int ich = K.Spieler, er = Er; bool beiMir = WegTage(ich, Ich) < WegTage(er, _leben[er]); int kinder = KinderDaheim(Ich); bool haushalt = Ich.HatPartner;
        foreach (var f in K.Fragen.Offen.Where(f => f.Von == er && f.Art.StartsWith("beziehungen/", StringComparison.Ordinal)).ToArray()) K.Fragen.NimmZurueck(f.Nr);
        Trenne(ich, Ich, beiMir);
        if (haushalt || kinder > 0) Schreibe(er, TextRef.Von(kinder == 0 ? "karriere_beziehungen.danach_konto" : beiMir ? "karriere_beziehungen.danach_kinder_bei_dir" : "karriere_beziehungen.danach_kinder_weg", ("wer", Name(er)), ("kinder", kinder)));
        var alt = Z; Z = new Zweisam { Offen = alt.Offen, OffenGefragt = true }; Z.Touren.AddRange(alt.Touren);
    }
    private void SpielerIstWitwer(int wer) { Schreibe(wer, TextRef.Von("karriere_beziehungen.partner_tot", ("wer", Name(wer)))); var alt = Z; Z = new Zweisam { Offen = alt.Offen, OffenGefragt = true }; Z.Touren.AddRange(alt.Touren); }

    // ---- Heiraten und Kinder -------------------------------------------------------------------------------------------------------------------------------------------

    private bool HeiratenWollen()
    {
        var l = Ich; int er = Er; var z = Zuege(er); int jahr = K.Heute.Year;
        if (l.Heirat > 0 || D.BrauchtKeineHochzeit(z, jahr)) { (Z.WillSeit, Z.Hingehalten) = (0, 0); return true; }
        if (Z.WillSeit == 0)
        {
            if ((Tag - l.Seit) / Jahr < D.HeiratetNach(z, jahr) || ErMag < D.Heirat.Sympathie || Z.NeinHeirat > 0 && Tag - Z.NeinHeirat < 365 || PartnerFragt) return true;
            Z.WillSeit = Tag; var seit = ("jahre", (object)(int)((Tag - l.Seit) / Jahr));
            if (D.FragtSelbst(z, Wer(er).Frau, jahr)) FrageMit("antrag", TextRef.Von("karriere_beziehungen.frage_antrag", ("wer", Name(er)), seit), new[] { "heiraten_ja", "heiraten_nein", "heiraten_spaeter" }, "heiraten_ja", "heiraten_spaeter", 30, er);
            else FrageMit("andeutung", TextRef.Von("karriere_beziehungen.frage_andeutung", ("wer", Name(er)), seit), new[] { "darauf_eingehen", "ueberhoeren" }, "darauf_eingehen", "ueberhoeren", 30, er);
            return HabPartner;
        }
        int jahre = (int)((Tag - Z.WillSeit) / Jahr);
        if (jahre <= Z.Hingehalten) return true;
        Z.Hingehalten = jahre;
        if (PartnerFragt) return Anlass(D.Hinhalten(z, jahre), "hingehalten", null, "", ("jahre", jahre));
        FrageMit("hingehalten", TextRef.Von("karriere_beziehungen.frage_hingehalten", ("wer", Name(er)), ("jahre", jahre)), new[] { "termin_versprechen", "ehrlich_sein", "ausweichen_heirat" }, "ehrlich_sein", "ausweichen_heirat", 30, er, jahre);
        return HabPartner;
    }

    private bool KannKinder => HabPartner && Wer(K.Spieler).Frau != Wer(Er).Frau;
    private int Mutter => Wer(K.Spieler).Frau ? K.Spieler : Er;

    private void KinderWollen()
    {
        if (!KannKinder) return;
        var l = Ich; int er = Er;
        // Will er eins und man selbst nicht, spricht er es einmal an, mehr passiert nicht (P263)
        if (Z.PartnerWill && !Z.Kinderwunsch && !Z.Angesprochen && l.Heirat > 0 && l.Kinder.Count == 0 && (Tag - l.Heirat) / Jahr >= D.Heirat.KindAnsprechen)
        {
            Z.Angesprochen = true;
            Stelle("kinderwunsch", TextRef.Von("karriere_beziehungen.frage_kinderwunsch", ("wer", Name(er))), new[] { "kind_ja", "kind_spaeter" }, 1, 1, 30, er);
        }
        if (!Z.Kinderwunsch || !l.HatPartner || ErMag < D.Heirat.KindSympathie || _leben[Mutter] is not { WirdKind.Count: 0 } m || m.Pause > Tag) return;
        if (Wuerfel.Random() >= D.SchwangerImMonat(K.Bestand.Alter(Mutter))) return;
        m.WirdKind.Add(K.Heute.AddMonths(D.Geburt.Monate).DayNumber); MerkeLeben(Mutter, m);
        Schreibe(er, TextRef.Von(Mutter == er ? "karriere_beziehungen.partner_schwanger" : "karriere_beziehungen.du_schwanger", ("wer", Name(er)), ("wann", Datum(K.Heute.AddMonths(D.Geburt.Monate).DayNumber))));
    }

    public Partnerlage? Partner
    {
        get
        {
            if (!HabPartner) return null;
            var l = Ich; var w = new List<TextRef>(); string n = Name(Er);
            if (Z.WillSeit > 0) w.Add(TextRef.Von("karriere_beziehungen.will_heiraten", ("wer", n))); if (Z.Kaufwunsch > 0 && !K.Geld.Haushalt(K.Spieler).Eigen) w.Add(TextRef.Von("karriere_beziehungen.will_kaufen", ("wer", n))); if (Z.PartnerWill && Z.Angesprochen && l.Kinder.Count == 0) w.Add(TextRef.Von("karriere_beziehungen.will_kind", ("wer", n))); if (Z.ReiseBis > 0) w.Add(TextRef.Von("karriere_beziehungen.will_reise", ("wer", n)));
            w.Add(TextRef.Von("karriere_beziehungen.partner_" + (ErMag >= 80 ? "4" : ErMag >= 65 ? "3" : D.Punkt(Zuege(Er), l.Heirat > 0 ? DateOnly.FromDayNumber(l.Heirat).Year : null, KinderDaheim(l) > 0) is var p && ErMag >= p + D.WiederGut ? "2" : ErMag >= p ? "1" : "0"), ("wer", n)));
            int kommt = _leben[Mutter].WirdKind.Where(t => t > Tag).DefaultIfEmpty(0).Min();
            return new(Er, DateOnly.FromDayNumber(l.Seit), l.WohntMit && Z.AlleinSeit == 0, l.Heirat > 0 ? DateOnly.FromDayNumber(l.Heirat) : null, Z.Kinderwunsch, kommt > 0 && kommt - Tag < 245 ? DateOnly.FromDayNumber(kommt) : null, l.Kinder.Select(DateOnly.FromDayNumber).ToArray(), Z.Gewarnt, w);
        }
    }

    public Privatantwort Frage(Privatfrage was)
    {
        if (!HabPartner) return Privatantwort.GehtNicht;
        int ich = K.Spieler, er = Er; var l = Ich; var z = Zuege(er);
        switch (was)
        {
            case Privatfrage.Zusammenziehen:
                if (l.WohntMit || (Tag - l.Seit) < D.Heirat.MonateZusammen * 30.44 || Z.NeinZusammen > 1 && Tag - Z.NeinZusammen < 365) return Privatantwort.GehtNicht;
                if (!KopfReicht(er)) { Z.NeinZusammen = Tag; Schreibe(er, TextRef.Von("karriere_beziehungen.zusammen_nein", ("wer", Name(er)), ("grund", "trauschein"))); return Privatantwort.Nein; }
                l.WohntMit = _leben[er].WohntMit = true; Z.WohntSeit = Tag; if (Wer(er).Heimat != Wer(ich).Heimat) K.Leute.ZiehtUm(er, Wer(ich).Heimat);
                Schreibe(er, TextRef.Von("karriere_beziehungen.zusammen_ja", ("wer", Name(er)))); Melde(new Zusammengezogen(ich, er)); return Privatantwort.Ja;
            case Privatfrage.Heiraten:
                if (l.Heirat > 0) return Privatantwort.GehtNicht;
                if (ErMag < D.Heirat.Sympathie || !D.BrauchtKeineHochzeit(z, K.Heute.Year) && (Tag - l.Seit) / Jahr < D.SagtJaNach(z, K.Heute.Year)) { Schreibe(er, TextRef.Von(ErMag < D.Heirat.Sympathie ? "karriere_beziehungen.antrag_nein_gefuehl" : "karriere_beziehungen.antrag_nein_frueh", ("wer", Name(er)))); return Privatantwort.Nein; }
                Heirate(ich, l); if (Wer(er).Heimat != Wer(ich).Heimat) K.Leute.ZiehtUm(er, Wer(ich).Heimat); return Privatantwort.Ja;
            case Privatfrage.WirWollenEinKind:
                if (!KannKinder || !l.HatPartner || D.SchwangerImMonat(K.Bestand.Alter(Mutter)) <= 0) return Privatantwort.GehtNicht;
                if (ErMag < D.Heirat.KindSympathie || !Z.PartnerWill) { Schreibe(er, TextRef.Von(Z.PartnerWill ? "karriere_beziehungen.kind_nein_jetzt" : "karriere_beziehungen.kind_nein", ("wer", Name(er)))); return Privatantwort.Nein; }
                Z.Kinderwunsch = true; return Privatantwort.Ja;
            case Privatfrage.DochKeinKind: Z.Kinderwunsch = false; return Privatantwort.Ja;
            case Privatfrage.MutterArbeitetWieder or Privatfrage.VaterBleibtZuhause:
                if (Kinder(ich) == 0 || !KannKinder || _leben[Mutter].Pause > Tag || Juengstes(l) >= D.Mutterlohn.VollAb) return Privatantwort.GehtNicht;
                l.ArbeitetWieder = true; Z.VaterZuhause = was == Privatfrage.VaterBleibtZuhause; Melde(new HaushaltGeaendert(ich)); return Privatantwort.Ja;
            case Privatfrage.MutterBleibtZuhause: if (Hindernis(was) is not null) return Privatantwort.GehtNicht; l.ArbeitetWieder = false; Z.VaterZuhause = false; Melde(new HaushaltGeaendert(ich)); return Privatantwort.Ja;
            default: Schreibe(er, TextRef.Von("karriere_beziehungen.du_trennst_dich", ("wer", Name(er)))); TrenneSpieler(); return Privatantwort.Ja;
        }
    }

    /// <summary>Wer bei den Kindern bleibt, bekommt keinen Lohn (P263): zuerst die Mutter, bis man es umstellt.</summary>
    public bool BleibtZuhause(int wer)
    {
        if (Babypause(wer) is not null) return true;
        if (!K.SpielerLebt || !IstSpieler(wer) && !IstSpieler(PartnerNummer(wer)) || Kinder(wer) == 0 || !Ich.HatPartner || Juengstes(Ich) >= D.Mutterlohn.VollAb) return false;
        return Wer(wer).Frau ? !Ich.ArbeitetWieder : Z.VaterZuhause;
    }
    private Partnerarbeit SpielerPartnerarbeit(Leben l) => K.Bestand[l.Partner].Art != Personenart.Angehoeriger ? new("", 0) : new(K.Geld.Beruf(l.Partner), BleibtZuhause(l.Partner) || Z.AlleinSeit > 0 ? 0 : 1);
    public int KontoBei(int wer) => K.Bestand.Finde(wer) is { Art: Personenart.Angehoeriger } && _leben.Finde(wer) is { HatPartner: true, Partner: > 0 } l ? l.Partner : 0;

    /// <summary>Mit dem eigenen Kind los (P200). Mehrere gehen auch, ihre Nummern stehen mit Komma dahinter. Wie viele man allein schafft, hängt davon ab, was ihr macht.</summary>
    private void MitDemKind(string angabe, double anteil)
    {
        if (anteil < .999) return;
        var alle = angabe.Split(',').Where(t => int.TryParse(t, out _)).Select(t => int.Parse(t, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        foreach (int nr in alle.Take(K.Leute.KinderJeErwachsenem(K.Spieler, alle))) if (K.Leute.Kind(K.Spieler, nr) is { } kind) if (!kind.Will && (kind.Stufen > 0 || kind.Alter >= kind.NaechsteStufeAb)) KindWillNicht(nr, kind); else if (K.Leute.KindMitnehmen(K.Spieler, nr)) Schreibe(0, TextRef.Von(kind.HatSpass ? "karriere_beziehungen.kind_spass" : "karriere_beziehungen.kind_naja"));
    }
    /// <summary>Das Kind sagt, wenn es nicht will (P200). Der Spieler lässt es oder nimmt es trotzdem mit. Gefragt wird höchstens einmal im Monat, so lange hat es dieselbe Laune.</summary>
    private void KindWillNicht(int nr, Kindauskunft kind)
    {
        int monat = K.Heute.Year * 12 + K.Heute.Month; if (Z.KindGefragt.GetValueOrDefault(nr) == monat) return; Z.KindGefragt[nr] = monat;
        FrageMit("kind_will_nicht", kind.Name.Length > 0 ? TextRef.Von("karriere_beziehungen.frage_kind_will_nicht", ("name", kind.Name)) : TextRef.Von("karriere_beziehungen.frage_kind_will_nicht_ohne", ("tochter", kind.Tochter ? 1 : 0)), new[] { "kind_lassen", "kind_zwingen" }, "kind_lassen", "kind_lassen", 1, 0, nr);
    }
    private void TrifftFreund(int wer, double anteil)
    {
        var nah = Freunde(wer).Where(w => K.Zeit.WohnenNah(wer, w) && K.Fahrten.Lage(w) == Lebenslage.Zuhause).ToArray();
        if (nah.Length > 0) Abends(wer, Wuerfel.Choice(nah), anteil / D.Abende.NahMal, Kennenlernort.UeberFreunde);
    }

    // ---- Gemeinsames Geld (P259) ---------------------------------------------------------------------------------------------------------------------------------------------

    public int GeldGrenze(int wer, bool lebenstraum)
    {
        if (_leben.Finde(wer) is not { HatPartner: true } l) return 5;
        return l.Partner == 0 ? D.GeldBis(0, 80, lebenstraum, Kinder(wer) > 0) : D.GeldBis(Zuege(l.Partner), Sympathie(l.Partner, wer), lebenstraum, Kinder(wer) > 0);
    }

    public bool NimmtGemeinsamesGeld(int wer, Geldstufe stufe, bool lebenstraum, bool heimlich = false)
    {
        int ueber = (int)stufe - GeldGrenze(wer, lebenstraum);
        if (ueber <= 0) return true;
        if (stufe == Geldstufe.KreditAufsHaus) { if (IstSpieler(wer) && HabPartner) Schreibe(Er, TextRef.Von("karriere_beziehungen.haus_nein", Wer2, ("traum", lebenstraum ? 1 : 0))); return false; }       // das Haus geht nie heimlich
        if (!IstSpieler(wer)) return false;     // ANNAHME: Die anderen lassen es, wenn der Partner nicht mitmacht
        if (heimlich && stufe != Geldstufe.GeldFuersHaus) { Z.Heimlich = Math.Max(Z.Heimlich, ueber); Z.Geld[(int)stufe] = Tag; return true; }
        Z.Geld[(int)stufe] = Tag; Anlass(D.ZuTeuer(ueber), "zu_teuer");
        return true;
    }

    private static readonly HashSet<string> Bergkosten = new(StringComparer.Ordinal) { nameof(Zahlgrund.Reise), nameof(Zahlgrund.Nachschub), nameof(Zahlgrund.Ausruestung), nameof(Zahlgrund.Genehmigung), nameof(Zahlgrund.Traeger) };
    /// <summary>Am Monatsende sieht der Partner auf dem gemeinsamen Konto, was in den Berg gegangen ist. ANNAHME: Dieselbe Stufe ärgert ihn höchstens einmal in zwölf Monaten, wie bei der Gefahr.</summary>
    private bool GemeinsamesGeld()
    {
        int ich = K.Spieler; if (!Ich.HatPartner) return true;
        if (Z.Heimlich > 0) { int ueber = Z.Heimlich; Z.Heimlich = 0; FrageMit("heimlich", TextRef.Von("karriere_beziehungen.frage_heimlich", Wer2, ("stufen", ueber)), new[] { "gibt_zu", "streitet_ab" }, WuerdeVerheimlichen(Er) ? "streitet_ab" : "gibt_zu", "gibt_zu", 14, Er, ueber); if (!HabPartner) return false; }
        var ab = K.Heute.AddMonths(-12); int berg = 0; bool kredit = false;
        foreach (var b in K.Geld.Buchungen(ich)) if (b.Tag > ab) { if (Bergkosten.Contains(b.Was)) berg -= b.Betrag; else if (b.Was == nameof(Einnahme.Kredit)) kredit = true; }
        if (berg <= 0) return true;
        int hatte = Math.Max(0, K.Geld.Konto(ich)) + berg;
        int stufe = kredit && !K.Geld.Haushalt(ich).Eigen ? 4 : Z.Kaufwunsch > 0 && K.Geld.KannKaufen(ich) is null && (berg * 2 > hatte || K.Geld.KannKaufen(ich, berg) is not null) ? 3 : berg * 2 <= hatte ? 1 : 2;
        bool traum = K.Planung.Lebenstraum(ich) is { Berg.Length: > 0 } t && K.Fahrten.Von(ich).Any(f => f.Ziel == t.Berg);
        int mehr = stufe - GeldGrenze(ich, traum);
        for (int s = stufe; s <= 5; s++) if (Z.Geld[s] > Tag - 365) return true;
        if (mehr <= 0) return true;
        Z.Geld[stufe] = Tag; return Anlass(D.ZuTeuer(mehr), "zu_teuer");
    }

    // ---- Umziehen (P266) ------------------------------------------------------------------------------------------------------------------------------------------------------------

    public bool ZiehtMit(int wer, string ort)
    {
        if (_leben.Finde(wer) is not { HatPartner: true } l || Wer(wer).Heimat == ort) return true;
        double km = Leuteregeln.Orte.Km(Wer(wer).Heimat, ort); if (km <= 50) return true;
        var h = K.Geld.Haushalt(wer); if (h.Wohnung == Wohnung.Camping) return true;       // wer zusammen im Zelt lebt, kommt überall mit
        var z = l.Partner != 0 ? Zuege(l.Partner) : 0; double s = l.Partner != 0 ? Sympathie(l.Partner, wer) : 80;
        bool schulkind = l.Kinder.Any(t => !l.Fort.Contains(t) && (Tag - t) / Jahr is >= 6 and < 18);
        string hier = Wohnland(wer), dort = LandVon(ort, Wer(wer).Land); bool sprache = hier == dort || D.SelbeSprache(hier, dort);
        // Der Partner eines NPCs zieht mit um, mit Schulkind nur dorthin, wo man dieselbe Sprache spricht (P196)
        if (l.Partner == 0) return !schulkind || sprache;
        int p = D.Umzugspunkte(z) + (s >= 80 ? 1 : 0) - (schulkind ? 1 : 0) - (h.Eigen && !LebtLieber(z) ? 1 : 0);
        return p >= (hier == dort ? D.Umzug.SelbesLand : sprache ? D.Umzug.Sprache : D.Umzug.Fremd);
    }
    private string LandVon(string ort, string sonst) => K.Regeln.LandDeutsch(K.Kern.Anlage.Laender.FirstOrDefault(l => K.Kern.Anlage.Namen.GibtOrt(l, ort)) ?? sonst);

    private bool _ziehenGerade;
    private void ZiehenUm(int wer, string nach)
    {
        if (_ziehenGerade || _leben.Finde(wer) is not { HatPartner: true, Partner: > 0 and var p } || !Lebt(p)) return;
        if (Wer(p).Heimat == nach) { if (IstSpieler(wer) || IstSpieler(p)) Z.AlleinSeit = 0; return; }       // wieder am selben Ort, dann leben sie auch wieder zusammen
        _ziehenGerade = true;
        bool mit = !IstSpieler(wer) && !IstSpieler(p) || Mitgezogen(wer, p, nach);
        if (mit) { K.Leute.ZiehtUm(p, nach); if (IstSpieler(wer) || IstSpieler(p)) Z.AlleinSeit = 0; if (IstSpieler(wer) && K.Geld.Haushalt(wer).Wohnung == Wohnung.Camping) Schreibe(p, TextRef.Von("karriere_beziehungen.zelt_weiter", ("wer", Name(p)), ("ort", Ortsnamen.ImSatz(K.Kern, nach)))); }
        else { Z.AlleinSeit = Tag; Schreibe(IstSpieler(wer) ? p : wer, TextRef.Von("karriere_beziehungen.bleibt_hier", ("wer", Name(IstSpieler(wer) ? p : wer)))); }
        _ziehenGerade = false;
    }
    /// <summary>Gefragt wird von dort, wo er noch wohnt.</summary>
    private bool Mitgezogen(int wer, int p, string nach) { var k = Wer(wer); string neu = k.Heimat; k.Heimat = Wer(p).Heimat; bool ja = ZiehtMit(wer, nach); k.Heimat = neu; return ja; }

    // ---- Zusammen wegfahren (P306) ----------------------------------------------------------------------------------------------------------------------------------------------------

    public bool FahrtZusammenWeg(DateOnly von, int tage, bool mitKindern = true, string ziel = "")
    {
        if (!HabPartner || tage < 1 || von < K.Heute || Z.UrlaubBis > Tag) return false;
        int ich = K.Spieler, kinder = mitKindern ? Kinder(ich) : 0; var bis = von.AddDays(tage - 1);
        if (!K.Fahrten.Frei(ich, von, bis.AddDays(1)) || !K.Fahrten.Frei(Er, von, bis.AddDays(1)) || !K.Geld.Urlaub(ich, von, bis).Geht) return false;
        double koepfe = 2 + kinder * D.Urlaub.Kind; int kosten = (int)Math.Round((tage * D.Urlaub.JeTag + (ziel.Length > 0 && K.Regeln.Berge.Finde(ziel) is not null ? K.Zeit.Reise(ich, ziel, von).Kosten : 0)) * koepfe);
        if (!K.Geld.Zahle(ich, kosten, Zahlgrund.Familie)) return false;
        K.Geld.NimmFrei(ich, von, bis);
        for (int i = 0; i < tage; i++) K.Kalender.SetzeTag(von.AddDays(i), new Tagesplan(new Tat("familie")));
        (Z.UrlaubBis, Z.UrlaubTage, Z.UrlaubKinder, Z.UrlaubAb) = (bis.AddDays(1).DayNumber, tage, mitKindern, von.DayNumber); if (tage > 1) Merke(von.AddDays(1), "beziehungen/zeltplatz", ich);
        Merke(bis.AddDays(1), "beziehungen/urlaub", ich);
        return true;
    }
    private void UrlaubVorbei()
    {
        int tage = Z.UrlaubTage; (Z.UrlaubBis, Z.UrlaubTage) = (0, 0); if (!HabPartner || tage == 0) return;
        // Jeder Tag zählt wie ein freier Tag auf der Stufe Gut, egal wie man zuhause lebt
        var h = K.Geld.Haushalt(K.Spieler); K.Leute.Erholt(K.Spieler, tage * Math.Max(0, D.FreiGut / Math.Max(1.0, h.VerfassungFrei) - 1));
        GemeinsameZeit(tage); foreach (int w in new[] { K.Spieler, Er }) if (w > 0) K.Leute.UrlaubZuZweit(w);
        if (Z.ReiseBis > 0 && tage >= D.Urlaub.Versprochen) { Z.ReiseBis = 0; Z.Verschoben = false; HaeltWort(K.Spieler, Er, true); }
        Schreibe(Er, TextRef.Von("karriere_beziehungen.schoener_urlaub", ("wer", Name(Er)), ("tage", tage), ("kinder", Z.UrlaubKinder ? KinderDaheim(Ich) : 0)));
    }
    private void GemeinsameZeit(int tage)
    {
        Z.Reisen.RemoveAll(r => r.Tag <= Tag - 365);
        double plus = Math.Min(D.Reise(tage), D.Urlaub.ImJahr - Z.Reisen.Sum(r => r.Plus)), s = ErMag; plus = Math.Min(plus, D.Urlaub.Bis - s);
        if (plus <= 0) return; Z.Reisen.Add((Tag, plus)); Wirkt(Er, K.Spieler, 0, plus);
    }

    // ---- Der Partner und die Tour (P256, P257, P307) -----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie gefährlich eine Fahrt klingt. ANNAHME: Eine große Wand über mehrere Tage ist eine Route in der Wand ab 20 Stunden.
    /// ANNAHME: Ein Kriegsgebiet klingt so gefährlich wie ein Berg mit vielen Toten (REDWM 52).</summary>
    private int Klingt(Fahrt f) => Klingt(f.Ziel, f.Route, f.BergAb, f.Rueckkehr, f.Leute.Count, f.Stil == Kletterstil.OhneSeil);
    private int Klingt(string ziel, string route, DateOnly ab, DateOnly bis, int leute, bool ohneSeil = false)
    {
        var b = K.Regeln.Berge[ziel]; var r = route.Length > 0 ? K.Fern.Routen(ziel).FirstOrDefault(x => x.Id == route) : null;
        return D.Klingt(b.Hoehe, (bis.DayNumber - ab.DayNumber) / 7.0, r is { InDerWand: true, Stunden: >= 20 }, D.VieleTote(ziel, K.Ruhm.ToteAm(ziel)) || K.Zeit.Sicherheit(ziel, ab) == Unsicherheit.Krieg, K.Regeln.Jahreszeiten.Winterbegehung(b.Breite, ab), leute == 1, ohneSeil, r is { InDerWand: true } ? r.Hoehenmeter : 0, r?.Fels ?? 0);
    }
    private int RuhigBis(Leben l) => (l.Partner == 0 ? D.RuhigBis(0) : IstSpieler(_leben[l.Partner].Partner) ? Z.Ruhig : D.RuhigBis(Zuege(l.Partner))) - (KleinesKind(l) ? D.Gefahr.KindMinus : 0);

    public Familienantwort WasSagtDieFamilie(int wer, string ziel, DateOnly von, DateOnly bis)
    {
        if (_leben.Finde(wer) is not { } l || l.Allein || !IstSpieler(wer) && !l.HatPartner) return Familienantwort.KeinPartner;
        double s = l.Partner != 0 ? Sympathie(l.Partner, wer) : 80, weg = (WegTage(wer, l) + bis.DayNumber - von.DayNumber) / 30.44, vorher = WegTage(wer, l) / 30.44, darf = D.Wegbleiben(l.Partner != 0 ? Zuege(l.Partner) : 0, s, KleinesKind(l));
        double minus = Beziehungsdaten.ZuLangeWeg(weg - darf) - Beziehungsdaten.ZuLangeWeg(vorher - darf) + (ziel.Length == 0 ? 0 : D.ZuGefaehrlich(Klingt(ziel, "", von, bis, 2) - RuhigBis(l)));
        // ANNAHME: Bis 10 Punkte ist er nicht begeistert, darüber kracht es
        return minus <= 0 ? Familienantwort.Einverstanden : minus <= 10 ? Familienantwort.Ungern : Familienantwort.Streit;
    }

    private void ErfaehrtPlan(Fahrt f)
    {
        if (!HabPartner || IstDabei(f, Er)) return;
        WillMitkommen(f);
        if (HabPartner && !IstDabei(f, Er) && K.Zeit.Sicherheit(f.Ziel, f.Abreise) == Unsicherheit.Krieg) Schreibe(Er, TextRef.Von("karriere_beziehungen.krieg_bleib_hier", ("wer", Name(Er)), ("ziel", K.Regeln.Berge[f.Ziel].Name)));
        if (!HabPartner || IstDabei(f, Er) || Z.Gesagt.ContainsKey(f.Nr)) return;
        int stufe = Klingt(f);
        if (stufe <= RuhigBis(Ich) || SchonDurch(stufe)) { Z.Gesagt[f.Nr] = (stufe, Gesagt.Wahrheit); return; }
        // Wer selbst klettert oder wen das ganze Land kennt, dem braucht man nichts zu erzählen
        if (K.Bestand[Er].Art == Personenart.Kletterer || K.Ruhm.Ruhm(K.Spieler) >= D.Gefahr.Ruhm) { SagtZurTour(f.Nr, Gesagt.Wahrheit); return; }
        Z.Gesagt[f.Nr] = (stufe, Gesagt.Nichts);
        Stelle("gefahr", TextRef.Von("karriere_beziehungen.frage_gefahr", ("wer", Name(Er)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("stufe", stufe), ("wochen", (f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / 7)), new[] { "sagt_wahrheit_" + (stufe == 4 ? "wahnsinn" : stufe == 3 ? "gefaehrlich" : "gross"), "halb_so_wild", "sagt_nichts" }, 0, 2, Math.Max(0, Math.Min(14, f.Abreise.DayNumber - Tag - 1)), Er, f.Nr);
    }
    private bool SchonDurch(int stufe) { for (int s = stufe; s <= 4; s++) if (Z.Letzter[s] > 0 && K.Heute < DateOnly.FromDayNumber(Z.Letzter[s]).AddMonths(D.Gefahr.EinmalInMonaten)) return true; return false; }

    private void SagtZurTour(int nr, Gesagt was)
    {
        if (!HabPartner || K.Fahrten.Finde(nr) is not { } f) return;
        int stufe = Klingt(f), klingt = stufe;
        if (was == Gesagt.HalbSoWild) { if (D.Weltberuehmt(f.Ziel) || Vertrauen(Er, K.Spieler) < D.Berg.Grundwert) { was = Gesagt.Wahrheit; var (v, s, _) = D.Berg.Werte(Folgeart.Verschwiegen); Wirkt(Er, K.Spieler, v, s); } else klingt--; }      // glaubt er es nicht, hat man es auch noch versucht
        Z.Gesagt[nr] = (stufe, was);
        if (was != Gesagt.Nichts) Sorge(klingt);
    }
    private bool Sorge(int stufe) { int d = stufe - RuhigBis(Ich); if (d <= 0 || SchonDurch(stufe)) return true; Z.Letzter[stufe] = Tag; return Anlass(D.ZuGefaehrlich(d), "zu_gefaehrlich", null, "", ("stufe", stufe)); }

    /// <summary>Ist man länger als vier Wochen weg, fragt mancher, ob er mitkann (P256).</summary>
    private void WillMitkommen(Fahrt f)
    {
        int er = Er; var w = Wesen(er); if ((f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / 7.0 <= D.Mitkommen.Wochen || (w & Entscheiden.Wesen.Aengstlich) != 0) return;
        bool klettert = K.Leute.KannKlettern(er);
        if ((w & (Entscheiden.Wesen.Abenteuerlustig | Entscheiden.Wesen.Gesellig)) == 0 && !klettert) return;
        // Kein Ärger, wenn es wirklich nicht geht: Er bestimmt nicht, wer mitdarf, oder niemand kann auf die Kinder aufpassen
        // Als Teilnehmer darf man nur jemanden mitbringen, der gut genug klettert, und der Leiter muss einem trauen. Oder im Basislager ist ein Posten frei, der zu ihm passt
        bool passt = klettert && K.Planung.KaemeMit(er, f.Leiter, f.Ziel, f.Abreise, f.Rueckkehr).Ja;
        bool posten = K.Expeditionen.PostenFuer(f.Nr, er) is not null;
        if (klettert && !passt && !posten && (w & (Entscheiden.Wesen.Abenteuerlustig | Entscheiden.Wesen.Gesellig)) == 0 || f.Leiter != K.Spieler && (!passt && !posten || Vertrauen(f.Leiter, K.Spieler) < D.Fuersprache.Vertraut)) return;
        if (Kinder(K.Spieler) > 0 || Babypause(er) is not null || !K.Fahrten.Frei(er, f.Abreise, f.Rueckkehr)) return;
        var wohin = new List<string>(); if (klettert && passt) wohin.Add("auf_den_berg"); if (f.Leiter == K.Spieler || posten) wohin.Add("ins_basislager"); wohin.Add("andere_reise"); wohin.Add("nein_bleib");
        string endung = Karriereregeln.IstAbenteuer(f.Ziel) ? "_abenteuer" : "";      // ein Abenteuer hat weder Berg noch Basislager (WM-NACHFIX 2)
        FrageMit("mitkommen", TextRef.Von((wohin.Contains("auf_den_berg") ? "karriere_beziehungen.frage_mitkommen_berg" : "karriere_beziehungen.frage_mitkommen_lager") + endung, ("wer", Name(er)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("wochen", (f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / 7), ("grund", (w & Entscheiden.Wesen.Abenteuerlustig) != 0 ? "abenteuer" : klettert ? "klettert" : "allein")), wohin.ToArray(), wohin[0], "nein_bleib", Math.Min(14, f.Abreise.DayNumber - Tag - 1), er, f.Nr, endung: endung);
    }
    private void NimmtPartnerMit(int nr, string wahl)
    {
        if (!HabPartner || K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.Geplant } f) return;
        int er = Er, ich = K.Spieler;
        if (wahl is "auf_den_berg" or "ins_basislager")
        {
            // Auf den Berg geht er mit dem Team, im Basislager hilft er und kostet die Selbstkosten und die Reise
            bool team = wahl == "auf_den_berg" && K.Leute.KannKlettern(er) && K.Planung.KaemeMit(er, f.Leiter, f.Ziel, f.Abreise, f.Rueckkehr).Ja && K.Fahrten.Dazu(f, er);
            // Mit einem Posten im Basislager gehört er zur Expedition, und die Kasse zahlt für ihn mit (P243, P256)
            if (!team && K.Expeditionen.PostenFuer(f.Nr, er) is { } posten && K.Expeditionen.GibPosten(f.Nr, er)) { _begleiter[f.Nr] = er; Schreibe(er, TextRef.Von("karriere_beziehungen.posten_" + (int)posten, ("wer", Name(er)), ("ziel", K.Regeln.Berge[f.Ziel].Name))); Wirkt(er, ich, 0, D.Mitkommen.Ja); return; }
            if (!team && f.Leiter != ich) return;
            if (!team)
            {
                int kosten = K.Geld.Kosten(ich, f.Ziel, f.Art, f.Leute.Count + 1, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1).Selbstkosten + K.Zeit.Reise(ich, f.Ziel, f.Abreise).Kosten;
                if (!K.Geld.Zahle(ich, kosten, Zahlgrund.Reise)) { Schreibe(er, TextRef.Von("karriere_beziehungen.geld_reicht_nicht_mit", ("wer", Name(er)))); return; }
                _begleiter[f.Nr] = er; Z.Bezahlt[f.Nr] = kosten;
            }
            Wirkt(er, ich, 0, D.Mitkommen.Ja); return;
        }
        if (wahl == "andere_reise") { VersprichtReise(f.Rueckkehr.AddMonths(12)); return; }
        Anlass(-D.Mitkommen.Nein, "nicht_mitgenommen");
    }

    /// <summary>Bis zur Abreise lässt sich alles zurückholen, auch was für den Partner im Basislager schon bezahlt war.</summary>
    private void PartnerBleibtDoch(Fahrt f) { if (!K.SpielerLebt || Er == 0 || _begleiter.GetValueOrDefault(f.Nr) != Er) return; _begleiter.Remove(f.Nr); if (Z.Bezahlt.Remove(f.Nr, out int geld)) K.Geld.Bekomme(K.Spieler, geld, Einnahme.Zurueck); }

    private void FaehrtLos(Fahrt f)
    {
        Z.Bezahlt.Remove(f.Nr); Z.Nur.Remove(f.Nr);
        if (!HabPartner || IstDabei(f, Er)) return;
        if (Z.ZuhauseBis > Tag && f.Rueckkehr.DayNumber - f.Abreise.DayNumber > 7) { Z.ZuhauseBis = 0; BrichtVersprechen("karriere_beziehungen.doch_gefahren"); }
    }

    /// <summary>Alle, die weg waren, und was der Partner danach weiß.</summary>
    private void WiederZuhause(Fahrt f)
    {
        int tage = Tag - f.Abreise.DayNumber;
        foreach (int w in f.Leute)
        {
            if (_leben.Finde(w) is not { } l || l.Allein || IstDabei(f, l.Partner) || f.Geblieben.Contains(w)) continue;
            while (l.Weg.Count > 1 && l.Weg[0] <= Tag - 365) l.Weg.RemoveRange(0, 2);
            l.Weg.Add(Tag); l.Weg.Add(tage);
        }
        BegleiterZurueck(f, f.Leute.Where(Lebt).ToArray()); if (K.SpielerLebt && f.Leute.Contains(K.Spieler) && !f.Geblieben.Contains(K.Spieler) && !IstDabei(f, Ich.Partner)) KommtHeim(K.Regeln.Berge[f.Ziel].Name, tage);
    }

    /// <summary>Gleich nach dem Berg: Kletterpaare, die zusammen waren, und beim Spieler, was der Partner jetzt weiß (P257, P307).</summary>
    private void NachTourPrivat(Fahrt f, Bergergebnis e, int[] da)
    {
        foreach (int w in da) if (_leben.Finde(w) is { Partner: > 0 } l && da.Contains(l.Partner)) PruefeKletterpaar(w);
        NachTourGlaube(f, e, da); NachTourMentor(f, e, da); NachTourTricks(f, da);
        if (!K.SpielerLebt || !f.Leute.Contains(K.Spieler)) return;
        int ich = K.Spieler; bool tot = f.Leute.Any(w => !Lebt(w)), schwer = K.Leute.KrankBis(ich) is { } bis && bis.DayNumber - Tag >= 28;
        double hart = _gelernt.TryGetValue(ich, out var g) ? g.Where(x => x.Faehigkeit is Faehigkeit.Fels or Faehigkeit.Eis or Faehigkeit.Hoehe).Select(x => x.Schwere).DefaultIfEmpty(0).Max() : 0; var wert = e.Wertung?.Von(ich)?.Leistungen.FirstOrDefault(); if (wert is not null) hart = wert.Stufe;
        int stufe = Klingt(f); if (wert is { Rang: 6 }) stufe = Math.Min(4, stufe + 1);
        Z.Touren.Add((Tag, stufe, (int)hart));
        bool inDenNews = hart >= D.Taten.Ueberall && e.Oben.Contains(ich);
        if (!HabPartner) return;
        if (IstDabei(f, Er)) { if (f.Art == Fahrtart.Tour) GemeinsameZeit(Tag - f.Abreise.DayNumber); return; }
        var (_, was) = Z.Gesagt.GetValueOrDefault(f.Nr, (stufe, Gesagt.Nichts)); Z.Gesagt.Remove(f.Nr);
        bool flog = was != Gesagt.Wahrheit && (schwer || tot || inDenNews);
        // Hat er am Anfang heruntergespielt, was er so macht, fliegt auch das jetzt auf
        bool alteLuege = Z.Gesagt.ContainsKey(0) && (schwer || tot || inDenNews) && stufe > Z.Ruhig; if (alteLuege) Z.Gesagt.Remove(0);
        // Steht es erst später in der Zeitung, erfährt er es dann (P257)
        if (was != Gesagt.Wahrheit && !flog) Z.Unklar.Add((Tag, stufe, was == Gesagt.HalbSoWild ? 1 : 0, f.Ziel));
        int vorher = RuhigBis(Ich), start = D.RuhigBis(Zuege(Er));
        if (flog && was == Gesagt.HalbSoWild || alteLuege) { LuegeFliegtAuf(stufe, tot ? "tot" : schwer ? "verletzt" : "news", f.Ziel); return; }
        if (flog && !Sorge(stufe)) return;
        if (flog || alteLuege || schwer || tot) { (Z.Ruhig, Z.Gute) = (start, 0); return; }
        if (was != Gesagt.Wahrheit || stufe <= vorher) return;
        if (++Z.Gute < D.Gefahr.Touren || Z.Ruhig >= D.RuhigHoechstens(Zuege(Er))) return;
        (Z.Ruhig, Z.Gute) = (Z.Ruhig + D.Gefahr.Mehr, 0); Schreibe(Er, TextRef.Von("karriere_beziehungen.traut_dir_mehr_zu", ("wer", Name(Er))));
    }

    /// <summary>Der Partner liest auch Zeitung. Was man ihm verschwiegen oder heruntergespielt hat, fliegt damit auf.</summary>
    private void LiestZeitung()
    {
        if (!HabPartner) { Z.Unklar.Clear(); return; }
        foreach (var x in Z.Unklar.ToArray())
        {
            if (x.Tag < Tag - 120) { Z.Unklar.Remove(x); continue; }
            if (!K.Ruhm.NewsUeber(x.Ziel).Any(n => n.Wer.Contains(K.Spieler) && n.Tag.DayNumber >= x.Tag - 60)) continue;
            Z.Unklar.Remove(x);
            if (x.Luege != 0) { LuegeFliegtAuf(x.Stufe, "news", x.Ziel); if (!HabPartner) return; continue; }
            if (!Sorge(x.Stufe)) return;
        }
    }

    /// <summary>Bei Bekannten erfährt man von Hochzeit, Geburt und Trennung (P196).</summary>
    private void SchreibePaar(int wer, int partner, string text)
    {
        if (!K.SpielerLebt || IstSpieler(wer) || IstSpieler(partner) || text == "getrennt" && FreundTrenntSich(wer, partner) || !Kennt(K.Spieler, wer)) return;
        if (partner != 0 && Lebt(partner)) Schreibe(wer, TextRef.Von("karriere_beziehungen.bekannte_" + text + "_mit", ("wer", Name(wer)), ("partner", Name(partner)))); else Schreibe(wer, TextRef.Von("karriere_beziehungen.bekannte_" + text, ("wer", Name(wer))));
    }

    /// <summary>Freunde und wer gebunden ist, fallen nie aus dem Gedächtnis.</summary>
    private bool Gebunden(int a, int b) => Liiert(a, b) || IstMentor(a, b) || IstMentor(b, a) || K.SpielerLebt && Z.Schwarm != 0 && (a == Z.Schwarm && IstSpieler(b) || b == Z.Schwarm && IstSpieler(a));
}
