using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Partner, Mentor, Ruf, Bekannte, Beben, Familie, Anreise, Gefahren
    public static void Grenze38(int saat)
    {
        var p = new Pr(saat); var k = p.K; var g = new G(p); int ich = p.Ich;
        var bez = p.T("Beziehungen"); var D = Pr.E(bez, "D")!; var ruhm = p.T("Ruhm"); var fragen = k.Fragen; var zeit = p.T("Zeit");
        var leben = Pr.E(bez, "_leben")!; object Leben(int n) => leben.GetType().GetProperty("Item")!.GetValue(leben, new object[] { n })!;
        object Z() => Pr.E(bez, "Z")!; var Z0 = Z().GetType();
        void FrischesZ() { Pr.S(bez, "Z", Activator.CreateInstance(Z0, true)); Pr.S(Z(), "OffenGefragt", true); }
        void Leeren() { ((IDictionary)Pr.E(fragen, "_offen")!).Clear(); }
        void Mag(int a, int b, double s) { p.Schritt(() => Pr.M(bez, "Trage", a, b)); var c = Pr.M(bez, "Suche", a, b)!; Pr.S(c, "Sympathie", s); Pr.S(c, "Am", p.Tag); }
        void Allein(int n) { var l = Leben(n); Pr.S(l, "Partner", 0); Pr.S(l, "Stand", Enum.ToObject(Pr.E(l, "Stand")!.GetType(), 0)); Pr.S(l, "Heirat", 0); Pr.S(l, "WohntMit", false); ((IList)Pr.E(l, "Kinder")!).Clear(); ((IList)Pr.E(l, "WirdKind")!).Clear(); Pr.S(l, "Pause", 0); }
        var zahl = new SortedDictionary<string, int>(); void Zz(string s) { zahl[s] = zahl.GetValueOrDefault(s) + 1; }
        var tagebuch = (IList)Pr.E(bez, "_tagebuch")!;
        bool ichFrau = k.Bestand[ich].Kletterer.Frau;
        var paare = p.Alle.Where(x => k.Bestand[x].Kletterer.Frau != ichFrau && k.Bestand.Alter(x) is > 22 and < 40 && !k.Beziehungen.HatPartner(x)).ToList();
        int er = paare[0];
        void Paar(int wer) { Leeren(); Allein(ich); Allein(wer); FrischesZ(); p.Schritt(() => Pr.M(bez, "WirdPaar", wer)); Pr.S(Leben(ich), "WohntMit", true); Pr.S(Leben(wer), "WohntMit", true); Leeren(); }
        var ichGeb = p.GebVon(ich); FragtSeiten.Fragt = true;
        var berge = g.Berge.Where(b => g.Ex(b) && g.Route(g.Id(b)).Length > 0).Select(g.Id).ToList();
        Fahrt Plane(int leiter, string ziel, DateOnly ab, params int[] team) => k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, g.Route(ziel), leiter, team, ab, 40)).Fahrt!;
        void AllesAb() { foreach (var f in k.Fahrten.Von(ich).Where(f => f.Stand == Fahrtstand.Geplant).ToArray()) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); }

        p.Versuch("Gemeinsames Geld für den Berg", () =>
        {
            AllesAb(); Paar(er); var f = Plane(ich, berge[0], k.Heute.AddDays(200), ich);
            int von = 0;
            foreach (var s in new[] { 0.0, 20, 40, 49, 50, 60, 79, 80, 100 }) foreach (var traum in new[] { false, true }) foreach (int kind in new[] { 0, 1 })
            foreach (int konto in new[] { -100, -1, 0, 1, 2, 7, 1001 }) foreach (int stufe in new[] { 1, 2, 3, 4, 5 })
            {
                Leeren(); FrischesZ(); Mag(er, ich, s); var l = (IList)Pr.E(Leben(ich), "Kinder")!; l.Clear(); if (kind == 1) l.Add(p.Tag - 900); g.Konto(ich, konto);
                int gr = (int)Pr.M(bez, "GeldGrenze", ich, traum)!;
                p.Schritt(() => Pr.M(bez, "WillGemeinsamesGeld", f.Nr, 500, Enum.ToObject(bez.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Geldstufe") ?? bez.GetType().Assembly.GetTypes().First(t => t.Name == "Geldstufe"), stufe), traum));
                var frage = fragen.Offen.FirstOrDefault(q => q.Art.EndsWith("/geld_berg"));
                if (stufe <= gr) { p.P("Zuhause 133 keine Frage, solange die Stufe im Rahmen ist", $"Stufe {stufe}, Grenze {gr}", true, frage is null); continue; }
                int kk = k.Geld.Konto(ich); int soll = gr <= 0 ? 0 : gr == 1 ? Math.Max(0, kk) / 2 : Math.Max(0, kk);
                string ist = frage is null ? "keine Frage" : frage.Angabe[(frage.Angabe.IndexOf('|') + 1)..];
                p.P("Zuhause 133 erlaubt ist nichts, die Hälfte oder alles", $"Sympathie {s}, Traum {traum}, Kind {kind}, Grenze {gr}, Konto {kk}, Stufe {stufe}", $"{stufe};{soll};{(traum ? 1 : 0)}", ist); Zz($"133 Grenze {Math.Min(gr, 2)} Konto {Math.Sign(kk)}"); von++;
            }
            ((IList)Pr.E(Leben(ich), "Kinder")!).Clear(); AllesAb(); Leeren();
        });

        p.Versuch("Großes oder kleines Fest", () =>
        {
            var urlaub = Pr.E(D, "Urlaub")!; double je = Convert.ToDouble(Pr.E(urlaub, "Item3"));
            var bekannte = p.Alle.Where(x => x != er).Take(12).ToList();
            foreach (int n in new[] { -1, 0, 1, 3, 7 })
            {
                Paar(er);
                if (n >= 0)
                {
                    var b = Pr.M(Pr.E(bez, "_kennt")!, "Finde", ich); if (b is not null) ((IList)Pr.E(b, "Leute")!).Clear();
                    foreach (int x in bekannte.Take(n)) { p.Schritt(() => Pr.M(bez, "Trage", ich, x)); var paar = Pr.M(bez, "NimmPaar", ich, x)!; Pr.S(paar, "Stufe", Freundschaft.Freund); }
                }
                int gaeste = k.Beziehungen.Freunde(ich).Count, geld = (int)Math.Round((gaeste + 2) * je);
                foreach (int konto in new[] { -5, 0, geld - 1, geld, geld + 1, geld * 3 })
                {
                    Leeren(); tagebuch.Clear(); g.Konto(ich, konto); int kk = k.Geld.Konto(ich);
                    p.Schritt(() => Pr.M(bez, "FragtNachFest"));
                    var frage = fragen.Offen.FirstOrDefault(q => q.Art.EndsWith("/hochzeit"));
                    var wesen = Pr.M(bez, "Wesen", ich)!; bool verschlossen = (Convert.ToInt64(wesen) & Convert.ToInt64(Enum.Parse(wesen.GetType(), "Verschlossen"))) != 0;
                    string soll = gaeste == 0 || kk < geld ? "gleich klein" : "Frage, Vorschlag " + (kk > geld && !verschlossen ? "gross_feiern" : "klein_feiern");
                    string ist = frage is null ? (tagebuch.Cast<object>().Any(z => ((TextRef)Pr.E(z, "Text")!).Schluessel.EndsWith("hochzeit_klein")) ? "gleich klein" : "nichts") : "Frage, Vorschlag " + frage.Angabe.Split('|')[0].Split(',')[frage.Vorschlag];
                    p.P("Zuhause 167 großes Fest nur mit Freunden und Geld", $"{gaeste} Freunde, Fest {geld}, Konto {kk}", soll, ist); Zz($"167 Freunde {Math.Sign(gaeste)} Konto {Math.Sign(kk - geld)}");
                }
            }
        });

        p.Versuch("Nächste Heimkehr", () =>
        {
            AllesAb(); Paar(er);
            DateOnly? Ist() => (DateOnly?)Pr.E(bez, "NaechsteHeimkehr");
            p.P("Zuhause 197 ohne geplante Fahrt keine Heimkehr", "keine Fahrt", null, Ist());
            var a = Plane(ich, berge[0], k.Heute.AddDays(10), ich); var b = Plane(ich, berge[1], k.Heute.AddDays(200), ich);
            p.P("Zuhause 197 die späteste geplante Heimkehr zählt", "zwei Fahrten", (DateOnly?)(a.Rueckkehr > b.Rueckkehr ? a.Rueckkehr : b.Rueckkehr), Ist());
            k.Fahrten.SageAb(b, Platzgrund.KeinGeld);
            p.P("Zuhause 197 abgesagte Fahrten zählen nicht", "eine von zwei abgesagt", (DateOnly?)a.Rueckkehr, Ist());
        });
        p.Versuch("Nächste Heimkehr an der Grenze", () =>
        {
            AllesAb(); Paar(er);
            DateOnly? Ist() => (DateOnly?)Pr.E(bez, "NaechsteHeimkehr");
            var a = Plane(ich, berge[0], k.Heute.AddDays(3), ich);
            var uhr = k.Heute; var ende = a.Rueckkehr;
            foreach (int d in new[] { -1, 0, 1 })
            {
                Pr.S(k, "Heute", ende.AddDays(-d));
                p.P("Zuhause 197 nur Heimkehr nach heute", $"Rückkehr heute{d:+0;-0;+0} Tage", d > 0 ? (DateOnly?)ende : null, Ist()); Zz($"197 {d}");
            }
            Pr.S(k, "Heute", uhr); AllesAb();
        });

        p.Versuch("Mit ins Zelt", () =>
        {
            AllesAb(); Paar(er);
            int solo = p.Alle.First(x => x != er && !k.Beziehungen.HatPartner(x)); p.P("Zuhause 279 ohne Partner kommt jeder ins Zelt", $"Person {solo}", true, Pr.M(bez, "KommtInsZelt", solo));
            for (int s = 0; s <= 100; s++)
            {
                Mag(er, ich, s); var namen = Pr.M(bez, "Zugnamen", er)!; bool soll = (bool)Pr.M(k.Geld, "ZeltPunkte", namen, Convert.ToDouble(Pr.E(bez, "ErMag")))!;
                p.P("Zuhause 279 beim Spieler zählen die Punkte des Partners", $"Sympathie {s}", soll, Pr.M(bez, "KommtInsZelt", ich)); Zz($"279 ich {soll}");
            }
            foreach (int a in p.Alle.Where(x => x != er && !k.Beziehungen.HatPartner(x)).Skip(1).Take(150))
            {
                int b = p.Alle.First(x => k.Bestand[x].Kletterer.Frau != k.Bestand[a].Kletterer.Frau && x != a && x != er);
                Pr.S(Leben(a), "Partner", b); Pr.S(Leben(a), "Stand", Enum.Parse(Pr.E(Leben(a), "Stand")!.GetType(), "Zusammen")); Pr.S(Leben(a), "WohntMit", false); Mag(b, a, 0); p.P("Zuhause 279 ohne gemeinsame Wohnung zählt der Partner nicht", $"Person {a}", true, Pr.M(bez, "KommtInsZelt", a)); Pr.S(Leben(a), "WohntMit", true);
                for (int s = 0; s <= 100; s += 10)
                {
                    Mag(b, a, s); bool soll = (bool)Pr.M(k.Geld, "ZeltPunkte", Pr.M(bez, "Zugnamen", b)!, Convert.ToDouble(s))!;
                    var ist = (bool)Pr.M(bez, "KommtInsZelt", a)!; p.P("Zuhause 279 bei anderen zählt, wie sehr ihr Partner sie mag", $"Person {a}, Sympathie {s}", soll, ist); Zz($"279 andere {soll}");
                }
                Allein(a);
            }
        });

        p.Versuch("Die versprochene Reise geht nicht", () =>
        {
            AllesAb(); Paar(er); var urlaub = Pr.E(D, "Urlaub")!; double je = Convert.ToDouble(Pr.E(urlaub, "Item3")); int v = Convert.ToInt32(Pr.E(urlaub, "Item5")); double thr = je * v * 2;
            foreach (int konto in new[] { 0, (int)Math.Ceiling(thr) - 2, (int)Math.Ceiling(thr) - 1, (int)Math.Ceiling(thr), (int)Math.Ceiling(thr) + 1, (int)thr * 3 })
            {
                Pr.S(Z(), "ReiseBis", p.Tag + v); tagebuch.Clear(); g.Konto(ich, konto); int kk = k.Geld.Konto(ich);
                p.Schritt(() => Pr.M(bez, "VersprocheneReise", "reise_fahren"));
                var z = tagebuch.Cast<object>().Select(x => (TextRef)Pr.E(x, "Text")!).FirstOrDefault(t => t.Schluessel.EndsWith("reise_geht_nicht"));
                p.P("Zuhause 297 Grund Geld oder Zeit", $"Konto {kk}, Schwelle {thr}", kk < thr ? "geld" : "zeit", z?.Werte["grund"]); Zz($"297 {Math.Sign(kk - thr)}");
            }
        });

        // ---- Mentor ----
        var bis = Convert.ToInt32(Pr.E(bez.GetType().Assembly.GetTypes().First(t => t.Name == "Beziehungsdaten"), "MentorBisAlter"));
        var mentor = Pr.E(bez, "_mentor")!; object Lehrer(int n) { if (Pr.M(mentor, "Finde", n) is { } da) return da; var neu = Activator.CreateInstance(mentor.GetType().GetGenericArguments()[0], true)!; mentor.GetType().GetProperty("Item")!.SetValue(mentor, neu, new object[] { n }); return neu; }
        var mp = Pr.E(D, "Mentorpass")!;
        string Frag(int wen) { Leeren(); string r = Pr.M(bez, "FragtMentor", wen)!.ToString()!; return r; }
        p.Versuch("Nach einem Mentor fragen", () =>
        {
            AllesAb(); Allein(ich); FrischesZ();
            var wen = p.Alle.Where(w => k.Leute.KannKlettern(w) && !(bool)Pr.M(bez, "WuerdeMentor", w, ich)!).Take(8).ToList();
            var meine = (IList)Pr.E(Lehrer(ich), "Mentoren")!; var altM = meine.Cast<int>().ToList();
            foreach (int w in wen)
            {
                p.Schritt(() => Pr.M(bez, "Trage", ich, w)); meine.Clear(); Pr.S(bez, "_probe", 0);
                p.P("Mentor 130 Grundfall wird angehört", $"Person {w}", "Nein", Frag(w));
                Pr.S(bez, "_probe", 5); p.P("Mentor 130 während einer Probetour nicht", $"Person {w}", "GehtNicht", Frag(w)); Pr.S(bez, "_probe", 0);
                foreach (var (alter, anzahl, soll) in new[] { (bis - 1, 1, "Nein"), (bis, 1, "GehtNicht"), (bis + 1, 1, "GehtNicht"), (bis, 0, "Nein"), (bis + 30, 0, "Nein") })
                {
                    meine.Clear(); if (anzahl == 1) meine.Add(wen.First(x => x != w)); p.Geb(ich, k.Heute.AddYears(-alter).AddDays(-2));
                    p.P("Mentor 130 mit Mentor nur bis zum Höchstalter", $"{alter} Jahre, {anzahl} Mentoren", soll, Frag(w)); Zz($"130 alter {Math.Sign(alter - bis)} {anzahl}"); p.Geb(ich, ichGeb);
                }
                meine.Clear();
                var b = Pr.M(Pr.E(bez, "_kennt")!, "Finde", ich)!; var leute = (IList)Pr.E(b, "Leute")!; var sicher = leute.Cast<object>().ToList(); leute.Clear();
                bool erreicht = (bool)Pr.M(bez, "Erreicht", ich, w)!;
                p.P("Mentor 130 wen man nicht erreicht, den kann man nicht fragen", $"Person {w} ohne Bekannte, erreicht {erreicht}", erreicht ? "Nein" : "GehtNicht", Frag(w)); Zz($"130 erreicht {erreicht}");
                foreach (var x in sicher) leute.Add(x);
                var art = k.Bestand[w].Kletterer;
            }
            int tot = wen[^1]; k.Leute.Stirbt(tot, Todesart.Unfall); p.P("Mentor 130 Tote fragt man nicht", $"Person {tot}", "GehtNicht", Frag(tot));
            meine.Clear(); foreach (int x in altM) meine.Add(x);
        });
        var jahr = 365.25; var jf = bez.GetType().Assembly.GetTypes().First(t => t.Name == "Beziehungsdaten");
        p.Versuch("Warum der Mentor nein sagt", () =>
        {
            AllesAb(); Allein(ich); FrischesZ(); Pr.S(bez, "_probe", 0);
            var schueler = (IDictionary)Pr.E(bez, "_schueler")!; var meine = (IList)Pr.E(Lehrer(ich), "Mentoren")!; meine.Clear();
            double besser0 = Convert.ToDouble(Pr.E(mp, "Item1")); int aelter0 = Convert.ToInt32(Pr.E(mp, "Item2"));
            void Setze(double b, int a) { var t = Pr.E(D, "Mentorpass")!; t.GetType().GetField("Item1")!.SetValue(t, b); t.GetType().GetField("Item2")!.SetValue(t, a); Pr.S(D, "Mentorpass", t); }
            foreach (int w in p.Alle.Where(w => k.Leute.KannKlettern(w) && k.Bestand.Alter(w) >= 30).Take(60))
            {
                p.Schritt(() => Pr.M(bez, "Trage", ich, w));
                int max = Convert.ToInt32(Pr.M(bez, "SchuelerHoechstens", w));
                foreach (double db in new[] { -1.0, 0, 1 }) foreach (int da in new[] { -1, 0, 1 }) foreach (int ds in new[] { -1, 0 })
                {
                    p.Geb(ich, p.GebVon(w).AddDays(1461 + da)); double vor = Convert.ToDouble(Pr.M(bez, "Vorsprung", w, ich)); int diff = p.GebVon(ich).DayNumber - p.GebVon(w).DayNumber;
                    double besser = vor - db; int aelter = 4; Setze(besser, aelter);
                    int n = Math.Max(0, max + ds); var set = new SortedSet<int>(p.Alle.Where(x => x != w).Skip(100).Take(n)); schueler[w] = set;
                    if ((bool)Pr.M(bez, "WuerdeMentor", w, ich)!) continue;
                    int sn = ((IEnumerable)Pr.M(bez, "Schuetzlinge", w)!).Cast<object>().Count();
                    string soll = vor < besser ? "nicht_besser" : diff < aelter * jahr ? "zu_jung" : sn >= max ? "voll" : "will_nicht";
                    tagebuch.Clear(); var r = Frag(w); var t = tagebuch.Cast<object>().Select(x => ((TextRef)Pr.E(x, "Text")!).Schluessel).FirstOrDefault(x => x.Contains("mentor_nein_"));
                    p.P("Mentor 131 Grund der Absage", $"Person {w}, Vorsprung {vor - besser:0.##}, Altersabstand {diff - aelter * jahr:0.#} Tage, Schützlinge {sn} von {max}", "Nein " + soll, r + " " + t?[(t.IndexOf("mentor_nein_") + 12)..]);
                    Zz($"131 {soll} vor{Math.Sign(vor - besser)} alt{Math.Sign(diff - aelter * jahr)} voll{Math.Sign(sn - max)}");
                }
                Setze(besser0, aelter0); schueler.Remove(w); p.Geb(ich, ichGeb);
            }
        });

        p.Versuch("Ein Wort einlegen", () =>
        {
            AllesAb(); var fs = Pr.E(D, "Fuersprache")!; double vertraut = Convert.ToDouble(Pr.E(fs, "Item1")), kontroll = Convert.ToDouble(Pr.E(fs, "Item2"));
            int geprueft = 0; var kandidaten = p.Alle.Where(w => k.Leute.KannKlettern(w)).ToList();
            bool Kontr(int x) { var wx = Pr.M(bez, "Wesen", x)!; return (Convert.ToInt64(wx) & Convert.ToInt64(Enum.Parse(wx.GetType(), "Kontrollierend"))) != 0; }
            var chefs = kandidaten.Where(Kontr).Take(40).Concat(kandidaten.Where(x => !Kontr(x)).Take(20)).ToList();
            for (int i = 0; i < chefs.Count; i++)
            {
                int L = chefs[i]; var rest = kandidaten.Where(x => x != L).Skip(2 * i).Take(2).ToArray(); int M = rest[0], S = rest[1];
                Fahrt? Neu(int x) => Plane(L, berge[i % berge.Count], k.Heute.AddDays(300 + i + x * 60), L);
                var f = Neu(0); if (f is null) continue;
                p.Schritt(() => { Pr.M(bez, "Nimm", M, S, false); });
                var wL = Pr.M(bez, "Wesen", L)!; bool ko = (Convert.ToInt64(wL) & Convert.ToInt64(Enum.Parse(wL.GetType(), "Kontrollierend"))) != 0;
                double grenze = ko ? kontroll : vertraut;
                void Vertr(double v) { p.Schritt(() => Pr.M(bez, "Trage", L, M)); var c = Pr.M(bez, "Suche", L, M)!; Pr.S(c, "Vertrauen", v); }
                Vertr(100); bool oben = (bool)Pr.M(bez, "LegtWortEin", M, S, f.Nr)!;
                if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                if (oben)
                {
                    geprueft++; int x = 1;
                    foreach (double d in new[] { -1.0, -0.01, 0, 0.01 })
                    {
                        var f2 = Neu(0); if (f2 is null) continue; x++;
                        Vertr(grenze + d); bool r = (bool)Pr.M(bez, "LegtWortEin", M, S, f2.Nr)!;
                        p.P("Mentor 237 sein Wort zählt erst ab genug Vertrauen", $"Leiter {L}, Mentor {M}, Schüler {S}, Grenze {grenze} (kontrollierend {ko}), Vertrauen {k.Beziehungen.Vertrauen(L, M)}", d >= 0, r); Zz($"237 {ko} {Math.Sign(d)}");
                        if (f2.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f2, Platzgrund.KeinGeld);
                    }
                }
            }
            p.Info($"237 brauchbare Dreiergruppen {geprueft}");
        });

        p.Versuch("Wer den Ruf kennt", () =>
        {
            var ruf = Pr.E(D, "Ruf")!; double ab = Convert.ToDouble(Pr.E(ruf, "Item2"));
            var namen = Pr.E(ruhm, "_name")!; object Name(int n) => namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { n })!;
            var kennt = Pr.E(bez, "_kennt")!;
            for (int i = 0; i < 20; i++)
            {
                int wer = p.Alle[i * 3], ueber = p.Alle[i * 3 + 1], freund = p.Alle[i * 3 + 2];
                void Leer(int n) { var b = Pr.M(kennt, "Finde", n); if (b is not null) ((IList)Pr.E(b, "Leute")!).Clear(); }
                void Touren(int a, int b, int n) { var paar = Pr.M(bez, "NimmPaar", a, b)!; Pr.S(paar, "Touren", n); }
                foreach (var (direkt, umweg, bekannt) in new[] { (0, 0, true), (1, 0, false), (2, 0, false), (0, 0, false), (0, 1, true), (0, 0, true) })
                foreach (double d in new[] { -1.0, -0.001, 0, 0.001 })
                {
                    Leer(wer); var n = Name(ueber); Pr.S(n, "Ansehen", ab + d);
                    if (bekannt) p.Schritt(() => Pr.M(bez, "Trage", wer, freund));
                    Touren(wer, ueber, direkt); Touren(freund, ueber, umweg);
                    double a = k.Ruhm.Ansehen(ueber);
                    bool hatBekannten = (bool)Pr.M(bez, "Kennt", wer, freund)!;
                    bool soll = direkt > 0 || a >= ab || hatBekannten && umweg > 0;
                    p.P("NachDerTour 124 und 126 Ruf kennt man durch Touren, Ansehen oder Bekannte", $"{wer} über {ueber}: Touren {direkt}, über Bekannte {umweg}, bekannt {hatBekannten}, Ansehen {a} von {ab}", soll, k.Beziehungen.GetType().GetMethod("KenntRuf") is { } m ? m.Invoke(bez, new object[] { wer, ueber }) : Pr.M(bez, "KenntRuf", wer, ueber));
                    Zz($"124 direkt{direkt} umweg{umweg} bekannt{hatBekannten} ansehen{Math.Sign(a - ab)}");
                }
            }
        });

        p.Versuch("Bekannte ohne Geld", () =>
        {
            AllesAb(); Allein(ich);
            var geldFehlt = bez.GetType().Assembly.GetTypes().First(t => t.Name == "GeldFehlt");
            int n = 0;
            foreach (int w in p.Alle.Skip(20).Take(30))
            {
                foreach (var (stufe, tour, dabei, kinder) in new[] { (Freundschaft.Freund, false, false, false), (Freundschaft.EngerFreund, false, false, true), (Freundschaft.Bekannter, false, false, false), (Freundschaft.Freund, true, false, false), (Freundschaft.Freund, false, true, false) })
                {
                    p.Schritt(() => Pr.M(bez, "Trage", ich, w)); Pr.S(Pr.M(bez, "NimmPaar", ich, w)!, "Stufe", stufe);
                    var kl = (IList)Pr.E(Leben(w), "Kinder")!; var alt = kl.Cast<int>().ToList(); kl.Clear(); if (kinder) kl.Add(p.Tag - 900);
                    var team = dabei ? new[] { w, ich } : new[] { w };
                    var plan = new Fahrtplan(tour ? "fern" : "expeditionen", tour ? Fahrtart.Tour : Fahrtart.Expedition, berge[n % berge.Count], g.Route(berge[n % berge.Count]), w, team, k.Heute.AddDays(400 + n++ % 50), 20);
                    var f = k.Fahrten.Plane(plan).Fahrt; if (f is null) { kl.Clear(); foreach (int x in alt) kl.Add(x); continue; }
                    tagebuch.Clear(); var m = (Meldung)Activator.CreateInstance(geldFehlt, w, f, 500)!;
                    p.Schritt(() => k.Verteiler.Melde(m));
                    var t = tagebuch.Cast<object>().Select(x => ((TextRef)Pr.E(x, "Text")!).Schluessel).FirstOrDefault(x => x.Contains("bekannte_geld"));
                    bool befreundet = stufe >= Freundschaft.Freund;
                    string soll = !tour && befreundet && !dabei ? (kinder ? "bekannte_geld_kinder" : "bekannte_geld_fehlt") : "nichts";
                    p.P("Bekannte 29 nur Freunde auf Expedition ohne den Spieler", $"Person {w}, {stufe}, Tour {tour}, Spieler dabei {dabei}, Kinder {kinder}", soll, t is null ? "nichts" : t[(t.LastIndexOf('.') + 1)..]); Zz($"29 {soll}");
                    k.Fahrten.SageAb(f, Platzgrund.KeinGeld); kl.Clear(); foreach (int x in alt) kl.Add(x);
                }
            }
        });

        p.Versuch("Das Haus nach dem Beben", () =>
        {
            AllesAb(); Allein(ich);
            var folgen = Pr.E(bez, "Beben")!; double hw = Convert.ToDouble(Pr.E(folgen, "HausWeg"));
            var bt = bez.GetType().Assembly.GetTypes().First(t => t.Name == "Bebentag");
            double grund = Convert.ToDouble(Pr.E(Pr.E(D, "Berg")!, "Grundwert"));
            var traeger = p.Alle.Where(w => k.Bestand.Lebt(w) && ((string)Pr.M(bez, "Dorfberg", w)!).Length > 0).Take(25).ToList();
            p.Info($"63 Leute mit Touren {traeger.Count}");
            foreach (int w in traeger)
            {
                var person = k.Bestand[w]; var art = person.Art; Pr.S(person, "Art", Personenart.Hochtraeger);
                var ziel = (string)Pr.M(bez, "Dorfberg", w)!; var lage = k.Zeit.Wetterlage(ziel);
                p.Schritt(() => Pr.M(bez, "Trage", ich, w));
                foreach (double d in new[] { -1.0, -0.001, 0, 0.001, 1 })
                {
                    var c = Pr.M(bez, "Suche", ich, w)!; Pr.S(c, "Sympathie", grund + d); Pr.S(c, "Am", p.Tag); Leeren();
                    double symp = k.Beziehungen.Sympathie(ich, w);
                    var tag = Activator.CreateInstance(bt, lage, k.Heute, true)!; Pr.S(folgen, "HausWeg", 1.01);
                    p.Schritt(() => Pr.M(bez, "HausWeg", tag));
                    var frage = fragen.Offen.LastOrDefault(q => q.Art.EndsWith("/beben_haus") && q.Angabe.Length >= 0 && q.Von == 0 || q.Art.EndsWith("/beben_haus"));
                    var fr = fragen.Offen.Where(q => q.Art.EndsWith("/beben_haus")).ToList();
                    frage = fr.FirstOrDefault(q => q.Text.Werte["wer"] == Pr.M(bez, "Name", w)!.ToString()) ?? (fr.Count == 1 ? fr[0] : null);
                    string soll = symp >= grund ? "geld_schicken" : "nichts_tun"; if (frage is null) p.Info($"63x {w} Fragen {fr.Count} lebt {k.Bestand.Lebt(w)} imtal {Pr.M(bez, "WohntImTal", w, lage)} bekannt {k.Beziehungen.Bekannte(ich).Contains(w)} lage {lage} name {Pr.M(bez, "Name", w)} {string.Join(",", fr.Select(q => q.Text.Werte["wer"]))}");
                    p.P("Beben 63 wen man mag, dem schickt man Geld", $"Person {w}, Sympathie {symp} von {grund}", soll, frage is null ? "keine Frage" : frage.Angabe.Split('|')[0].Split(',')[frage.Vorschlag]); Zz($"63 {Math.Sign(symp - grund)}");
                }
                var c2 = Pr.M(bez, "Suche", ich, w)!; Pr.S(c2, "Sympathie", 0.0);
                ((IList)Pr.E(Pr.M(Pr.E(bez, "_kennt")!, "Finde", ich)!, "Leute")!).Remove(c2);
                Pr.S(person, "Art", art);
            }
            Pr.S(folgen, "HausWeg", hw); Leeren();
        });

        p.Versuch("Verheiratet von Anfang an", () =>
        {
            var wl = D.GetType().GetMethod("WuerfleLeben", Pr.F)!; var zuege = jf.GetMethods(Pr.F).First(m => m.Name == "Zuege" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType.Name == "Kletterer");
            int n = 0;
            foreach (int w in p.Alle.Skip(50).Take(40))
            {
                var person = k.Bestand[w]; var kl = person.Kletterer; var geb = kl.Geburtstag; var altLeben = Leben(w);
                for (long seed = 1; seed <= 40; seed++)
                {
                    Pr.S(kl, "Geburtstag", geb);
                    object Wuerfle() => wl.Invoke(D, new object?[] { new Zufall(seed), kl.Geburtstag.Year, kl.Frau, zuege.Invoke(null, new object[] { kl }), kl.Talent, person.Art == Personenart.Kletterer })!;
                    var x = Wuerfle(); double heirat = Convert.ToDouble(Pr.E(x, "Heirat"));
                    foreach (int d in new[] { -1, 0, 1 })
                    {
                        if (heirat > 0) { var neu = DateOnly.FromDayNumber(p.Tag - (int)Math.Round(heirat * jahr) + d); if (neu.Year != geb.Year) Pr.S(kl, "Geburtstag", neu); else Pr.S(kl, "Geburtstag", neu); x = Wuerfle(); heirat = Convert.ToDouble(Pr.E(x, "Heirat")); if (heirat <= 0) break; Pr.S(kl, "Geburtstag", DateOnly.FromDayNumber(p.Tag - (int)Math.Round(heirat * jahr) + d)); x = Wuerfle(); }
                        int born = kl.Geburtstag.DayNumber; int Am(string f) { double a = Convert.ToDouble(Pr.E(x, f)); return a <= 0 ? 0 : born + (int)Math.Round(a * jahr); }
                        int zus = Am("Zusammen"), hei = Am("Heirat"), tr = Am("Getrennt");
                        Pr.S(bez, "_wuerfel", new Zufall(seed)); p.Schritt(() => Pr.M(bez, "KommtFamilie", person));
                        var l = Leben(w); string stand = Pr.E(l, "Stand")!.ToString()!; int heiratTag = (int)Pr.E(l, "Heirat")!;
                        bool soll = zus != 0 && zus <= p.Tag && hei > 0 && hei <= p.Tag; bool getrennt = soll && tr > 0 && tr <= p.Tag;
                        if (!getrennt) { p.P("Familie 83 verheiratet nur, wenn der Hochzeitstag erreicht ist", $"Person {w}, Saat {seed}, Hochzeit in {(hei == 0 ? "nie" : (hei - p.Tag).ToString())} Tagen", soll, stand == "Verheiratet"); n++; Zz($"83 {(hei == 0 ? "nie" : Math.Sign(hei - p.Tag).ToString())} {soll}"); }
                        if (heirat <= 0) break;
                    }
                }
                Pr.S(kl, "Geburtstag", geb); leben.GetType().GetProperty("Item")!.SetValue(leben, altLeben, new object[] { w });
            }
            p.Info($"83 Fälle {n}");
        });

        p.Versuch("Was hast du vor", () =>
        {
            AllesAb(); Allein(ich);
            var bekannte = p.Alle.Where(w => k.Leute.KannKlettern(w) && k.Planung.Ziele(w).Any(z => g.Route(z.Berg).Length > 0)).Take(60).ToList();
            p.Info($"217 mit Ziel {bekannte.Count}"); int n = 0;
            foreach (int w in bekannte)
            {
                var ziel = k.Planung.Ziele(w).Select(z => z.Berg).First(z => g.Route(z).Length > 0);
                var bergart = g.Berge.FirstOrDefault(b => g.Id(b) == ziel); if (bergart is null) continue;
                var f = n % 2 == 0 ? k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, g.Route(ziel), ich, new[] { ich }, k.Heute.AddDays(500 + n++), 20)).Fahrt : g.Fahrt(ziel, k.Heute.AddDays(500 + n++), ich, ich).F; if (f is null) continue;
                p.Schritt(() => Pr.M(bez, "Trage", ich, w));
                foreach (int d in new[] { -1, 0, 1 }) foreach (var alter in new[] { 17, 18, 19, 30 })
                {
                    Leeren(); p.Geb(ich, k.Heute.AddYears(-alter).AddDays(-2)); Pr.S(bez, "_fragtWieder", p.Tag + d);
                    var st = k.Expeditionen.Genehmigung(f.Ziel, f.Abreise, f.Leute.Count).Stand; bool los = st == Genehmigungsstand.Noetig && k.Expeditionen.DarfLos(f.Nr);
                    var wer = k.Beziehungen.Bekannte(ich).Where(x => !f.Leute.Contains(x) && (bool)Pr.M(bez, "WillEs", x, f.Ziel)!).Any();
                    bool soll = d <= 0 && k.Bestand.Alter(ich) >= 18 && !los && wer;
                    p.Schritt(() => Pr.M(bez, "WasHastDuVor", f));
                    p.P("Tricks 217 wann jemand nach dem Plan fragt", $"Ziel {ziel}, nächste Frage in {d} Tagen, Alter {k.Bestand.Alter(ich)}, Erlaubnis {st} {los}", soll, fragen.Offen.Any(q => q.Art.EndsWith("/was_vor"))); Zz($"217 d{d} alter{Math.Sign(k.Bestand.Alter(ich) - 18)} {st} {los}");
                }
                p.Geb(ich, ichGeb); k.Fahrten.SageAb(f, Platzgrund.KeinGeld); Leeren();
            }
        });

        p.Versuch("Was hast du vor, Erlaubnis noch offen", () =>
        {
            AllesAb(); Allein(ich); int n = 0, gefunden = 0;
            var alle = g.Berge.Where(x => g.Route(g.Id(x)).Length > 0).Select(g.Id).ToList();
            foreach (var ziel in alle)
            {
                if (gefunden >= 12) break;
                int w = p.Alle.FirstOrDefault(x => k.Bestand.Lebt(x) && k.Planung.Ziele(x).Any(z => z.Berg == ziel)); var ab = k.Heute.AddDays(900 + n++ % 300);
                if (k.Expeditionen.Genehmigung(ziel, ab, 1).Stand != Genehmigungsstand.Noetig) continue;
                if (w == 0) { w = p.Alle.First(x => k.Bestand.Lebt(x) && k.Planung.Ziele(x).Any()); }
                foreach (int chef in new[] { ich }.Concat(p.Alle.Where(x => x != w && k.Bestand.Lebt(x) && k.Leute.KannKlettern(x)).Take(30)))
                {
                    var f = g.Fahrt(ziel, ab, chef, chef).F; if (f is null) continue;
                    if (k.Expeditionen.Genehmigung(f.Ziel, f.Abreise, f.Leute.Count).Stand != Genehmigungsstand.Noetig || k.Expeditionen.DarfLos(f.Nr)) { g.Weg(f); continue; }
                    p.Schritt(() => Pr.M(bez, "Trage", ich, w)); Leeren(); Pr.S(bez, "_fragtWieder", p.Tag);
                    var wer = k.Beziehungen.Bekannte(ich).Any(x => !f.Leute.Contains(x) && (bool)Pr.M(bez, "WillEs", x, f.Ziel)!);
                    if (k.Bestand.Alter(ich) >= 18 && wer)
                    {
                        p.Schritt(() => Pr.M(bez, "WasHastDuVor", f)); gefunden++;
                        p.P("Tricks 217 solange die Erlaubnis fehlt, wird gefragt", $"Ziel {ziel}, Leiter {chef}", true, fragen.Offen.Any(q => q.Art.EndsWith("/was_vor"))); Zz("217x Noetig nicht erteilt");
                    }
                    g.Weg(f); break;
                }
            }
        });

        // ---- Anreise und Gefahren ----
        var reisen = Pr.E(Pr.E(zeit, "Z")!, "Reisen")!; double tagMin = Convert.ToDouble(Pr.E(reisen, "TagMindestensWert"));
        List<object> Arten(int wer, string ziel, DateOnly tag) => ((IEnumerable)Pr.M(zeit, "Reisearten", wer, ziel, tag, Enum.ToObject(bez.GetType().Assembly.GetTypes().First(t => t.Name == "Fahrzeug"), 0), 1)!).Cast<object>().ToList();
        string Art(object a) => Pr.E(a, "Art")!.ToString()!; int Preis(object a) => Convert.ToInt32(Pr.E(a, "Preis"));
        object PlanVon(int wer, string ziel, DateOnly tag) => Pr.M(zeit, "Plan", wer, ziel, tag)!;
        p.Versuch("Womit er fährt", () =>
        {
            var tag = k.Heute.AddDays(100); int n = 0;
            foreach (var ziel in berge) foreach (int w in p.Alle.Skip(ziel.Length % 7 * 11).Take(6))
            {
                g.Konto(w, 10_000_000); var arten = Arten(w, ziel, tag); if (arten.Count == 0) continue;
                var r = PlanVon(w, ziel, tag); var womit = Pr.E(r, "Item1")!; if (Convert.ToInt32(Pr.E(r, "Item4")) != 2 * Preis(womit)) continue;   // mit Bergflug hängt der Flug selbst am Konto
                double wert = Math.Max(tagMin, k.Geld.Lohn(w) / 30.0);
                foreach (var a in arten.Where(a => Art(a) != "Trampen")) foreach (int konto in new[] { 0, 2 * Preis(a) - 1, 2 * Preis(a), 2 * Preis(a) + 1 })
                {
                    g.Konto(w, konto); int kk = k.Geld.Konto(w); var r2 = PlanVon(w, ziel, tag); if (Convert.ToInt32(Pr.E(r2, "Item4")) != 2 * Preis(Pr.E(r2, "Item1")!)) continue;
                    var soll = arten.Where(x => Art(x) != "Trampen" && 2 * Preis(x) <= kk).OrderBy(x => 2 * (Preis(x) + Convert.ToDouble(Pr.E(x, "Tage")) * wert)).FirstOrDefault() ?? arten[0];
                    p.P("ZeitthemaReisen 85 das Günstigste, das er hin und zurück zahlen kann", $"Person {w}, {ziel}, Konto {kk}, Schwelle {2 * Preis(a)}", Art(soll), Art(Pr.E(r2, "Item1")!)); Zz($"85 {Math.Sign(kk - 2 * Preis(a))}"); n++;
                }
            }
        });

        p.Versuch("Fahrgemeinschaft und Bezahlen", () =>
        {
            AllesAb(); var ft = bez.GetType().Assembly.GetTypes().First(t => t.Name == "Fahrzeug"); var auto = Enum.Parse(ft, "KleinesAuto");
            bool HatKonto(int w) { try { k.Geld.Konto(w); g.Konto(w, 100); return true; } catch { return false; } }
            var nach = p.Alle.Where(w => k.Leute.KannKlettern(w) && k.Fahrten.Laufende(w) is null && HatKonto(w)).GroupBy(w => k.Bestand[w].Kletterer.Heimat).Where(x => x.Count() >= 4).Select(x => x.Take(5).ToArray()).Take(25).ToList();
            p.Info($"102 Gruppen {nach.Count}"); int n = 0;
            foreach (var gruppe in nach) foreach (var ziel in berge.Skip(n % 5).Where((_, i) => i % 3 == 0).Take(8))
            {
                var ab = k.Heute.AddDays(600 + n++ % 200); var f = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, g.Route(ziel), gruppe[0], gruppe, ab, 30)).Fahrt; if (f is null) continue;
                var h = Pr.M(p.T("Geld"), "Haushalt", gruppe[0])!;
                foreach (int reich in new[] { 0, 1 })
                {
                    var hh = k.Geld.Haushalt(gruppe[0]); var fz0 = hh.Fahrzeug; Pr.S(Befehle.Stand(k, gruppe[0]), "Fahrzeug", auto);
                    foreach (int w in gruppe) g.Konto(w, reich == 1 ? 10_000_000 : 300 + w % 700);
                    var preis = gruppe.ToDictionary(w => w, w => (Womit: Pr.E(PlanVon(w, ziel, f.Abreise), "Item1")!, M: k.Zeit.Reise(w, ziel, f.Abreise).Kosten));
                    var sitzt = new HashSet<int>(); var soll = preis.ToDictionary(x => x.Key, x => x.Value.M); var teile = new List<string>();
                    foreach (int fahrer in gruppe)
                    {
                        var eigen = k.Geld.Haushalt(fahrer).Fahrzeug; if (eigen.ToString() is "Keins" or "Motorrad" || sitzt.Contains(fahrer) || Art(preis[fahrer].Womit) == "Trampen") continue;
                        var a = Arten(fahrer, ziel, f.Abreise).FirstOrDefault(x => Art(x) == "Auto"); if (a is null || (int)Math.Ceiling(Convert.ToDouble(Pr.E(a, "Tage")) - .5) > f.BergAb.DayNumber - f.Abreise.DayNumber) continue;
                        var fzg = (IDictionary)Pr.E(reisen, "Fahrzeuge")!; int plaetze = Convert.ToInt32(Pr.E(fzg[eigen]!, "Item3"));
                        var mit = gruppe.Where(w => w != fahrer && !sitzt.Contains(w) && Art(preis[w].Womit) != "Trampen" && (bool)Pr.M(zeit, "WohnenNah", w, fahrer)!).Take(plaetze - 1).Prepend(fahrer).ToArray();
                        int teil = (int)Math.Round(2.0 * Preis(a) / mit.Length);
                        bool keins = mit.Length < 2 || mit.Any(w => 2 * Preis(preis[w].Womit) < teil); teile.Add($"{mit.Length} im Auto, Teil {teil}, billigste eigene {mit.Min(w => 2 * Preis(preis[w].Womit))}"); Zz($"102 leute{Math.Min(mit.Length, 2)} {(mit.Length < 2 ? "" : Math.Sign(mit.Min(w => 2 * Preis(preis[w].Womit)) - teil).ToString())}");
                        if (keins) continue;
                        foreach (int w in mit) { sitzt.Add(w); soll[w] = soll[w] - 2 * Preis(preis[w].Womit) + teil; }
                    }
                    var vorher = gruppe.ToDictionary(w => w, w => k.Geld.Konto(w));
                    p.Schritt(() => Pr.M(zeit, "ReiseBeginnt", f)); 
                    foreach (int w in gruppe)
                    {
                        int gezahlt = vorher[w] - k.Geld.Konto(w); bool frei = k.Geld.ReiseFrei(f.Nr, w);
                        int erwartet = soll[w] > 0 && !frei && soll[w] <= (reich == 1 ? 10_000_000 : 300 + w % 700) ? soll[w] : 0;
                        p.P("ZeitthemaReisen 102 und 105 Benzin teilen und selbst zahlen", $"Person {w}, {ziel}, eigen {soll[w]}, frei {frei}, Konto reicht {soll[w] <= (reich == 1 ? 10_000_000 : 300 + w % 700)}; {string.Join(" / ", teile)}", erwartet, gezahlt); Zz($"105 M{Math.Sign(soll[w])} frei{frei}");
                    }
                    Pr.S(Befehle.Stand(k, gruppe[0]), "Fahrzeug", fz0);
                }
                k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });

        p.Versuch("Allein im Auto, genau gleich teuer, eingeladen", () =>
        {
            AllesAb(); var ft = bez.GetType().Assembly.GetTypes().First(t => t.Name == "Fahrzeug"); var auto = Enum.Parse(ft, "KleinesAuto");
            bool Taugt(int w) { try { if (!k.Leute.KannKlettern(w) || k.Fahrten.Laufende(w) is not null) return false; g.Konto(w, 10_000_000); return true; } catch { return false; } }
            var leute = p.Alle.Where(Taugt).ToList();
            var geldT = p.T("Geld"); var kassen = (IDictionary)Pr.E(geldT, "_kassen")!; var kt = geldT.GetType().Assembly.GetTypes().First(t => t.Name == "Fahrtkasse"); var ba = kt.Assembly.GetTypes().First(t => t.Name == "Beitragsart");
            int frei = 0, allein = 0, gleich = 0; var tag = k.Heute.AddDays(650);
            // genau gleich: eigene Fahrt hin und zurück so teuer wie die halbe Autofahrt
            var treffer = new List<(int[] T, string Ziel)>(); var alleZiele = g.Berge.Where(x => g.Route(g.Id(x)).Length > 0).Select(g.Id).ToList();
            foreach (var ziel in alleZiele)
            {
                foreach (var ort in leute.GroupBy(w => k.Bestand[w].Kletterer.Heimat).Where(x => x.Count() >= 2))
                {
                    var eins = ort.First(); var a = Arten(eins, ziel, tag).FirstOrDefault(x => Art(x) == "Auto"); if (a is null) continue;
                    var eigene = 2 * Preis(Pr.E(PlanVon(eins, ziel, tag), "Item1")!);
                    for (int m = 2; m <= Math.Min(5, ort.Count()); m++) if (treffer.Count < 8 && (int)Math.Round(2.0 * Preis(a) / m) == eigene) { treffer.Add((ort.Take(m).ToArray(), ziel)); break; }
                }
                if (treffer.Count >= 8) break;
            }
            p.Info($"102 genau gleich teuer gefunden {treffer.Count}");
            var faelle = treffer.Select(t => (t.T, t.Ziel, "gleich")).ToList();
            var orte = leute.GroupBy(w => k.Bestand[w].Kletterer.Heimat).Select(x => x.First()).Take(40).ToList();
            for (int i = 0; i + 1 < orte.Count; i += 2) faelle.Add((new[] { orte[i], orte[i + 1] }, berge[i % berge.Count], "allein"));
            foreach (var (team, ziel, wie) in faelle)
            {
                var f = Plane(team[0], ziel, tag, team); if (f is null) continue;
                foreach (int w in team) g.Konto(w, 10_000_000);
                var h = Befehle.Stand(k, team[0]); var fz0 = k.Geld.Haushalt(team[0]).Fahrzeug; Pr.S(h, "Fahrzeug", auto);
                foreach (bool eingeladen in new[] { false, true })
                {
                    kassen.Remove(f.Nr);
                    if (eingeladen) { var ka = Activator.CreateInstance(kt, true)!; var b = (IDictionary)Pr.E(ka, "Beitrag")!; b[team[1]] = (ValueTuple<Beitragsart, int>)(Beitragsart.Eingeladen, 0); kassen[f.Nr] = ka; }
                    var preis = team.ToDictionary(w => w, w => (Womit: Pr.E(PlanVon(w, ziel, f.Abreise), "Item1")!, M: k.Zeit.Reise(w, ziel, f.Abreise).Kosten));
                    var soll = preis.ToDictionary(x => x.Key, x => x.Value.M); string lage = "kein Auto";
                    var eigen = k.Geld.Haushalt(team[0]).Fahrzeug; var a = Arten(team[0], ziel, f.Abreise).FirstOrDefault(x => Art(x) == "Auto");
                    if (eigen.ToString() is not ("Keins" or "Motorrad") && Art(preis[team[0]].Womit) != "Trampen" && a is not null && (int)Math.Ceiling(Convert.ToDouble(Pr.E(a, "Tage")) - .5) <= f.BergAb.DayNumber - f.Abreise.DayNumber)
                    {
                        var mit = team.Skip(1).Where(w => Art(preis[w].Womit) != "Trampen" && (bool)Pr.M(zeit, "WohnenNah", w, team[0])!).Prepend(team[0]).ToArray();
                        int teil = (int)Math.Round(2.0 * Preis(a) / mit.Length); int billig = mit.Min(w => 2 * Preis(preis[w].Womit));
                        lage = mit.Length < 2 ? "allein" : $"{Math.Sign(billig - teil)}";
                        if (mit.Length >= 2 && billig >= teil) foreach (int w in mit) soll[w] = soll[w] - 2 * Preis(preis[w].Womit) + teil;
                    }
                    Zz($"102x {lage}");
                    var vor = team.ToDictionary(w => w, w => k.Geld.Konto(w));
                    p.Schritt(() => Pr.M(zeit, "ReiseBeginnt", f));
                    foreach (int w in team) { bool fr = k.Geld.ReiseFrei(f.Nr, w); p.P("ZeitthemaReisen 102 und 105 allein, genau gleich, eingeladen", $"Person {w}, {ziel}, {lage}, eingeladen {fr}, eigen {soll[w]}", soll[w] > 0 && !fr ? soll[w] : 0, vor[w] - k.Geld.Konto(w)); Zz($"105x frei{fr}"); }
                }
                kassen.Remove(f.Nr); Pr.S(h, "Fahrzeug", fz0); k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });

        p.Versuch("Schutzgeld und Raub", () =>
        {
            AllesAb(); var am = bez.GetType().Assembly.GetTypes().First(t => t.Name == "AmBergAngekommen"); var zt = bez.GetType().Assembly.GetTypes().First(t => t.Name == "Zwischenfallart");
            int schutz = Convert.ToInt32(Pr.E(Pr.E(Pr.E(zeit, "Z")!, "Gefahren")!, "Schutzgeld"));
            var uhr = k.Heute; var alle = g.Berge.Where(x => g.Route(g.Id(x)).Length > 0).Select(g.Id).ToList();
            var ziele = new List<(string b, string s, DateOnly d)>();
            for (int j = 1950; j <= 2030; j++) foreach (var x in alle) { var d = new DateOnly(j, 7, 1); var s2 = Pr.M(zeit, "Sicherheit", x, d)!.ToString()!; if (ziele.Count(z => z.s == s2) < 4 && !ziele.Any(z => z.b == x && z.s == s2)) ziele.Add((x, s2, d)); }
            p.Info($"24 Schutzgeld {schutz}, Lagen {string.Join(",", ziele.Select(z => z.s).Distinct())}"); int n = 0;
            bool HatKonto(int w) { try { k.Geld.Konto(w); g.Konto(w, 100); return true; } catch { return false; } }
            foreach (var (ziel, s, datum) in ziele)
            {
                Pr.S(k, "Heute", uhr); var team = p.Alle.Where(w => k.Leute.KannKlettern(w) && HatKonto(w)).Skip(20 + 4 * n).Take(3).ToArray(); var f = Plane(team[0], ziel, k.Heute.AddDays(700 + n++), team); if (f is null) continue; Pr.S(k, "Heute", datum);
                foreach (int konto in new[] { -5, 0, 1, schutz - 1, schutz, schutz + 1, 199, 200, 201, 5000 })
                {
                    foreach (int w in team) g.Konto(w, konto);
                    var vor = team.ToDictionary(w => w, w => k.Geld.Konto(w));
                    p.Schritt(() => k.Verteiler.Melde((Meldung)Activator.CreateInstance(am, f)!));
                    foreach (int w in team) { int soll = s == "Schutzgeld" && k.Bestand.Lebt(w) && vor[w] >= schutz ? schutz : 0; p.P("ZeitthemaGefahr 24 Schutzgeld zahlt jeder Lebende am unsicheren Berg", $"{ziel} ({s}), Person {w}, Konto {vor[w]}", soll, vor[w] - k.Geld.Konto(w)); Zz($"24 {s == "Schutzgeld"} {Math.Sign(vor[w] - schutz)}"); }
                    foreach (int w in team) g.Konto(w, konto);
                    p.Schritt(() => Pr.M(zeit, "Trifft", f, Enum.Parse(zt, "Raub")));
                    foreach (int w in team) { int soll = k.Bestand.Lebt(w) ? Math.Max(0, Math.Min(200, vor[w])) : 0; p.P("ZeitthemaGefahr 62 beim Raub höchstens 200 und nie mehr als man hat", $"Person {w}, Konto {vor[w]}, lebt {k.Bestand.Lebt(w)}", soll, vor[w] - k.Geld.Konto(w)); Zz($"62 {Math.Sign(vor[w])} {Math.Sign(vor[w] - 200)} {k.Bestand.Lebt(w)}"); }
                }
                k.Leute.Stirbt(team[2], Todesart.Unfall);
                foreach (int w in team) if (k.Bestand.Lebt(w)) g.Konto(w, 5000);
                p.Schritt(() => Pr.M(zeit, "Trifft", f, Enum.Parse(zt, "Raub")));
                foreach (int w in team) if (k.Bestand.Lebt(w)) p.P("ZeitthemaGefahr 62 mit einem Toten in der Gruppe zahlen nur die Lebenden", $"{ziel}, Person {w}, toter Begleiter {team[2]}", 200, 5000 - k.Geld.Konto(w)); Zz("62 tot");
                Pr.S(k, "Heute", uhr); if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });
        p.Versuch("Verletzt fragt man keinen Mentor", () =>
        {
            AllesAb(); Allein(ich); Pr.S(bez, "_probe", 0); var meine = (IList)Pr.E(Lehrer(ich), "Mentoren")!; meine.Clear();
            var w0 = p.Alle.First(w => k.Leute.KannKlettern(w) && !(bool)Pr.M(bez, "WuerdeMentor", w, ich)!); p.Schritt(() => Pr.M(bez, "Trage", ich, w0));
            p.P("Mentor 130 wer klettern kann, wird angehört", $"Person {w0}", "Nein", Frag(w0));
            p.Schritt(() => Pr.M(p.T("Leute"), "Verletze", ich, k.Heute.AddDays(60), 2));
            p.P("Mentor 130 wer nicht klettern kann, fragt nicht", $"kann klettern {k.Leute.KannKlettern(ich)}", "GehtNicht", Frag(w0)); Zz($"130 kannklettern {k.Leute.KannKlettern(ich)}");
        });
        foreach (var x in zahl) p.Info($"{x.Key}: {x.Value}");
        p.Ende();
    }
}
