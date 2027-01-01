using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Einladen und Staat
    public static void Grenze32(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "2400"), 700); var g = new G(p); var k = g.k; var th = g.th; var R = g.R; int ich = k.Spieler;
        var antw = new Dictionary<string, int>(); void Z(string s) => antw[s] = antw.GetValueOrDefault(s) + 1;
        int Zur(int w) => k.Planung.Zurueckgelegt(w);
        int Mit(int leiter, int wer, string ziel, DateOnly ab, DateOnly bis) { var r = k.Zeit.Reise(wer, ziel, ab); return k.Geld.Kosten(leiter, ziel, Fahrtart.Expedition, 1, ab, Math.Max(1, bis.DayNumber - ab.DayNumber - r.TageHin - r.TageZurueck)).Selbstkosten + r.Kosten; }
        var ziele = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Select(g.Id).ToList();
        var ab = new DateOnly(k.Heute.Year + 1, 4, 10); var bis = ab.AddDays(60);
        var leute = g.frei.ToList();

        p.Versuch("Besseres Angebot", () =>
        {
            int paare = 0;
            for (int i = 0; i < leute.Count - 1 && paare < 160; i++)
            {
                int leiter = i % 20 == 0 && ich != 0 ? ich : leute[i], wer = leute[i + 1]; var ziel = ziele[i % ziele.Count]; var route = g.Route(ziel); paare++;
                foreach (bool ohne in new[] { false, true })
                {
                    bool unb = k.Beziehungen.Mentor(wer) == leiter || k.Beziehungen.Sympathie(leiter, wer) >= (double)Convert.ToDouble(Pr.E(R, "FreundAb")) && k.Beziehungen.Sympathie(wer, leiter) >= Convert.ToDouble(Pr.E(R, "FreundAb"));
                    int mit = Mit(leiter, wer, ziel, ab, bis), z = Zur(leiter);
                    foreach (int stand in new[] { z + mit - 1, z + mit, z + mit + 1, 0 })
                    {
                        g.Konto(leiter, stand); bool ja = k.Planung.WasSagtEr(wer, leiter, ziel, route, ab, bis, 0).Ja;
                        string soll = !ohne && !unb ? "nichts" : k.Geld.Konto(leiter) - Zur(leiter) < mit ? "nichts" : ja ? "Eingeladen" : "nichts";
                        var ist = k.Expeditionen.BesseresAngebot(leiter, wer, ziel, route, ab, bis, Neingrund.KeinGeld, ohne);
                        p.P("Einladen 54 umsonst mit nur, wen er braucht und bezahlen kann", $"{leiter} {wer} {ziel}, Konto {stand}, braucht {mit}, ohne ihn {ohne}", soll, ist is null ? "nichts" : ist.Geld.ToString()); Z("54 " + soll);
                    }
                }
                if (k.Planung.VerlangtAlsPro(wer, ziel, route, ab, bis) is not { } will) continue;
                int m2 = Mit(leiter, wer, ziel, ab, bis), z2 = Zur(leiter); int hoechst = Convert.ToInt32(Pr.E(R, "ProHoechstens"));
                foreach (int grenze in new[] { hoechst, will - 1, will, will + 1 })
                {
                    Pr.S(R, "ProHoechstens", grenze);
                    foreach (int stand in new[] { z2 + will + m2 - 1, z2 + will + m2, z2 + will + m2 + 1, 0 })
                    {
                        g.Konto(leiter, stand); string soll = will > grenze || k.Geld.Konto(leiter) - Zur(leiter) < will + m2 ? "nichts" : $"Pro {will}";
                        var ist = k.Expeditionen.BesseresAngebot(leiter, wer, ziel, route, ab, bis, Neingrund.KeineLust, true);
                        p.P("Einladen 58 einen Pro nur mit Geld und nicht über der Grenze", $"{leiter} {wer} {ziel}, Konto {stand}, will {will}, mit {m2}, Grenze {grenze}", soll, ist is null ? "nichts" : $"{ist.Geld} {ist.Betrag}"); Z("58 " + soll.Split(' ')[0]);
                    }
                }
                Pr.S(R, "ProHoechstens", hoechst);
            }
        });

        p.Versuch("Lohn verlangen und Gegenangebot", () =>
        {
            FragtSeiten.Fragt = true;
            var wt = th.GetType().GetNestedType("Wunsch", BindingFlags.NonPublic)!;
            string Erste(string art, int fahrt) { var q = k.Fragen.Offen.LastOrDefault(q => q.Art == art && q.Zahl == fahrt); return q is null ? "keine Frage" : q.Angabe.Split('\n')[0]; }
            void Leer() { foreach (var q in k.Fragen.Offen.Where(q => q.Art.StartsWith("expeditionen/")).ToList()) k.Fragen.NimmZurueck(q.Nr); }
            int n = 0;
            for (int i = 0; i < 60 && n < 30; i++)
            {
                var ziel = ziele[(i * 3) % ziele.Count]; var team = g.Team(2); int leiter = team[0];
                var (f, x) = g.Fahrt(ziel, ab.AddDays(i), leiter, team); if (f is null) continue; n++;
                int hoechst = Convert.ToInt32(Pr.E(R, "ProHoechstens"));
                int m = (int)g.M("Forderung", f)!; int mit = (int)g.M("Mitnehmen", leiter, ich, ziel, f.Abreise, f.Rueckkehr)!; int z = Zur(leiter);
                bool braucht = f.Leute.Count < ((Aufstellung)Pr.E(x!, "Plan")!).Gebraucht || (bool)g.M("BesterFuerDieStelle", f, ich)!;
                foreach (int grenze in new[] { hoechst, m - 1, m, m + 1 })
                {
                    Pr.S(R, "ProHoechstens", grenze);
                    foreach (int stand in new[] { z + m + mit - 1, z + m + mit, z + m + mit + 1, 0 })
                    {
                        Leer(); g.Konto(leiter, stand); var a = new Absprache(Beitragsart.Geteilt);
                        bool gibt = braucht && m <= grenze && k.Geld.Konto(leiter) - Zur(leiter) >= m + mit;
                        var soll = (string)g.M("Schreibe", gibt ? a with { Geld = Beitragsart.Pro, Betrag = m } : a)!;
                        p.Schritt(() => g.M("Reagiere", f, x, a, Enum.ToObject(wt, 2), false));
                        p.P("Einladen 101 Lohn nur, wenn gebraucht, nicht zu teuer und bezahlbar", $"{ziel}, Leiter {leiter}, Konto {stand}, Lohn {m}, mit {mit}, Grenze {grenze}, gebraucht {braucht}", soll, Erste("expeditionen/einladung", f.Nr)); Z("101 " + gibt);
                    }
                }
                Pr.S(R, "ProHoechstens", hoechst); g.Konto(leiter, 500000);
                // 147 Bluff
                int wer = g.Team(1)[0]; int? echt = k.Planung.EchterPreis(wer, ziel, f.Route, f.Abreise, f.Rueckkehr); int e = echt ?? 5000; double sym = k.Beziehungen.Sympathie(leiter, wer); double gr = Convert.ToDouble(Pr.E(R, "GrundAbSympathie"));
                foreach (double schw in new[] { gr, sym - 1, sym, sym + 1 })
                {
                    Pr.S(R, "GrundAbSympathie", schw);
                    foreach (int betrag in new[] { e - 1, e, e + 1 })
                    {
                        Leer(); var a = new Absprache(Beitragsart.Pro, betrag); p.Schritt(() => g.M("FrageGegenangebot", f, x, wer, a));
                        var q = k.Fragen.Offen.LastOrDefault(q => q.Art == "expeditionen/gegenangebot"); var soll = sym >= schw && echt < betrag ? "will_geld_blufft" : "will_geld";
                        p.P("Einladen 147 Bluff nur ab genug Sympathie und wenn er billiger käme", $"{leiter} {wer} {ziel}, Sympathie {sym}, Schwelle {schw}, echt {e}, verlangt {betrag}", soll, q?.Text.Schluessel.Split('.')[^1]); Z("147 " + soll);
                    }
                }
                Pr.S(R, "GrundAbSympathie", gr); Leer(); g.Weg(f);
            }
            // 155 Gegenangebot beantworten
            int n2 = 0;
            for (int i = 0; i < 200 && n2 < 60; i++)
            {
                var team = g.Team(2); int leiter = team[0]; int wer = g.Team(1)[0];
                var traum = k.Planung.Lebenstraum(wer)?.Berg; var ziel = i % 2 == 0 && traum is not null && ziele.Contains(traum) ? traum : ziele[(i * 7) % ziele.Count];
                                foreach (int fall in new[] { 0, 1, 2, 3, 4, 5, 6 })
                {
                    var (f, x) = g.Fahrt(ziel, ab.AddDays(i + fall * 90), leiter, team); if (f is null) continue;
                    int? echt = k.Planung.EchterPreis(wer, ziel, f.Route, f.Abreise, f.Rueckkehr); int ep = echt ?? 5000; bool pro = fall < 6;
                    var a = pro ? new Absprache(Beitragsart.Pro, new[] { 2 * ep - 2, 2 * ep - 1, 2 * ep, 2 * ep + 1, 2 * ep + 2, 0 }[fall]) : new Absprache(Beitragsart.Eingeladen) with { Hoehe = Hoehengrenze.Gipfelteam };
                    bool soll = pro ? echt <= a.Betrag / 2 : k.Planung.Lebenstraum(wer)?.Berg != ziel;
                    bool kann = k.Fahrten.Frei(wer, f.Abreise, f.Rueckkehr);
                    Leer(); p.Schritt(() => g.M("NachGegenangebot", f, x, wer, a, 1, 3));
                    if (kann) { p.P("Einladen 155 unter seinem Preis nein, ohne Platz nur, wenn es nicht sein Traum ist", $"{wer} {ziel}, echt {ep}, Angebot {a.Betrag / 2}, Art {a.Geld}", soll, f.Leute.Contains(wer)); Z("155 " + (pro ? "Pro " : "Platz ") + soll); }
                    Leer(); g.Weg(f);
                }
                n2++;
            }
            FragtSeiten.Fragt = false;
        });

        p.Versuch("Staat und Verein", () =>
        {
            var vereine = (IDictionary)Pr.E(th, "_vereine")!; int staatlich = 0;
            foreach (var w in p.Alle.ToList())
            {
                var mensch = k.Bestand.Finde(w); if (mensch is null) continue; string id = (string)g.M("Verein", w)!; var geber = id.Length > 0 ? g.M("Geber", id) : null;
                var v = id.Length > 0 && vereine.Contains(id) ? vereine[id] : null; bool kader = Startregeln.Staatskader(mensch.Kletterer.Land, k.Heute.Year);
                if (!(geber is not null && (Geberart)Pr.E(geber, "Art")! == Geberart.Staat && v is not null)) { if (staatlich + w % 7 == staatlich) p.P("Staat 15 ohne staatlichen Verein plant der Staat nicht", $"Person {w}", false, k.Expeditionen.StaatPlant(w)); continue; }
                if (staatlich >= 60) continue; staatlich++; int chef = (int)Pr.E(v, "Chef")!; bool ruht = (bool)Pr.E(v, "Ruht")!;
                foreach (var (c, r) in new[] { (0, false), (1, false), (chef, false), (chef, true), (1, true) })
                { Pr.S(v, "Chef", c); Pr.S(v, "Ruht", r); p.P("Staat 15 Kader, Verein ruht nicht und hat einen Leiter", $"Person {w}, Kader {kader}, Leiter {c}, ruht {r}", kader && !r && c > 0, k.Expeditionen.StaatPlant(w)); Z("15 " + (kader && !r && c > 0)); }
                Pr.S(v, "Chef", chef); Pr.S(v, "Ruht", ruht);
            }
            p.Info($"15 mit staatlichem Verein {staatlich}");
        });

        p.Versuch("Startfahrt mit Verein", () =>
        {
            var start = (IDictionary)Pr.E(g.leu, "_startfahrten")!; var st = start.GetType().GetGenericArguments()[1];
            var orgas = p.Alle.Where(w => k.Bestand.Lebt(w) && k.Leute.Rolle(w) == Leuterolle.Organisator).ToList();
            var chefs = orgas.Where(w => !k.Leute.KannKlettern(w)).Take(6).Concat(orgas.Where(k.Leute.KannKlettern).Take(4)).Concat(g.frei.Where(w => k.Leute.Rolle(w) != Leuterolle.Organisator).Take(4)).ToList();
            p.Info($"29 Organisatoren {orgas.Count}, davon ohne Klettern {orgas.Count(w => !k.Leute.KannKlettern(w))}");
            int i = 0;
            foreach (int chef in chefs)
                foreach (int anzahl in new[] { 1, 2, 3 })
                {
                    var team = new[] { chef }.Concat(g.Team(anzahl - 1)).ToArray(); var (f, x) = g.Fahrt(ziele[i % ziele.Count], ab.AddDays(200 + 120 * i++), chef, team); if (f is null) { Z("29 nicht planbar " + k.Leute.KannKlettern(chef)); continue; }
                    var ctor = st.GetConstructors().First(c => c.GetParameters().Length >= 6); var ps = ctor.GetParameters();
                    var args = ps.Select((q, j) => q.HasDefaultValue ? q.DefaultValue : q.ParameterType == typeof(string) ? (object)"X" : Activator.CreateInstance(q.ParameterType)).ToArray(); args[0] = f.Nr; args[2] = "antrag_laeuft";
                    start[f.Nr] = ctor.Invoke(args); int vorher = f.Leute.Count;
                    bool soll = f.Stand == Fahrtstand.Geplant && !k.Leute.KannKlettern(chef) && k.Leute.Rolle(chef) == Leuterolle.Organisator && vorher > 1;
                    p.Schritt(() => g.M("StartfahrtHatVerein", f));
                    p.P("Staat 29 der Leiter bleibt unten, wenn er nicht klettern kann und noch jemand mitgeht", $"Leiter {chef}, {vorher} Leute, klettert {k.Leute.KannKlettern(chef)}, {k.Leute.Rolle(chef)}", soll, !f.Leute.Contains(chef)); Z($"29 {soll}");
                    start.Remove(f.Nr); g.Weg(f);
                }
        });

        p.Versuch("Pass", () =>
        {
            var staat = (System.Text.Json.JsonElement)Pr.E(R, "Staat")!; var pass = staat.GetProperty("pass"); int pbis = pass.GetProperty("bis").GetInt32(); var jahre = pass.GetProperty("jahre").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            var selbst = (IEnumerable<int>)Pr.E(th, "_pass")!;
            var ost = p.Alle.Where(w => (string)g.M("Herkunft", w)! is "Polen" or "Tschechoslowakei" or "DDR").Take(14).ToList(); var west = p.Alle.Where(w => (string)g.M("Herkunft", w)! is not ("Polen" or "Tschechoslowakei" or "DDR")).Take(4).ToList();
            var probeziele = ziele.Where((z, i) => i % 4 == 0).Concat(g.Berge.Where(b => !g.Ex(b) && !g.Abt(b)).Select(g.Id).Take(4)).ToList();
            var jahrfolge = jahre.SelectMany(j => new[] { j - 1, j, j + 1 }).Concat(new[] { pbis - 1, pbis, pbis + 1 }).Concat(Enumerable.Range(1960, 12)).Distinct().ToList();
            foreach (int wer in ost.Concat(west))
            {
                string land = (string)g.M("Herkunft", wer)!;
                foreach (var ziel in probeziele)
                    foreach (int j in jahrfolge)
                    {
                        var von = new DateOnly(j, 6, 1); bool ostziel = (bool)g.M("ImOstblock", ziel)!; int idx = Math.Max(0, Array.FindLastIndex(jahre, q => q <= j));
                        foreach (int fragt in new[] { wer, ost.First(o => o != wer), west[0] })
                        {
                            bool soll;
                            if (j > pbis) soll = true; else if (land is not ("Polen" or "Tschechoslowakei" or "DDR") || ostziel) soll = true; else if (land == "DDR") soll = false;
                            else if (wer != fragt && (string)g.M("Herkunft", fragt)! == land) soll = true;
                            else if (wer != fragt) soll = (double)g.M("Fest", "pass", wer, von)! < pass.GetProperty(land).GetProperty(selbst.Contains(wer) ? "beste" : "andere")[idx].GetDouble();
                            else if (!(bool)Pr.E(g.Berg(ziel), "Expedition")!) soll = false;
                            else { double imJahr = staat.GetProperty("westen_im_jahr").GetProperty(land)[idx].GetDouble(); int alle = imJahr >= 1 ? 1 : (int)Math.Round(1 / imJahr); int da = 0; foreach (int nr in ((IDictionary)Pr.E(th, "_exp")!).Keys) if (k.Fahrten.Finde(nr) is { } f0 && f0.Abreise.Year == j && f0.Leiter != wer && f0.Art == Fahrtart.Expedition && !(bool)g.M("ImOstblock", f0.Ziel)! && (string)g.M("Herkunft", f0.Leiter)! == land) da++; soll = j % alle == 0 && da < Math.Max(1, (int)imJahr); }
                            p.P(wer == fragt ? "Staat 129 selbst hinaus nur in den erlaubten Jahren" : "Staat 128 Pass bei Einladung", $"Person {wer} {land}, fragt {fragt}, {ziel}, {j}", soll, k.Expeditionen.PassKlappt(wer, fragt, ziel, von)); Z("Pass " + land + " " + soll);
                        }
                    }
            }
            // Anzahl schon ausgereister Gruppen an der Grenze
            foreach (var land in new[] { "Polen", "Tschechoslowakei" })
            {
                var landsleute = g.frei.Where(w => (string)g.M("Herkunft", w)! == land).Concat(p.Alle.Where(w => k.Bestand.Lebt(w) && !g.frei.Contains(w) && (string)g.M("Herkunft", w)! == land)).ToList(); if (landsleute.Count < 4) { p.Info($"129 zu wenig freie Leute aus {land}: {landsleute.Count}"); continue; }
                foreach (int j in new[] { 1975, 1978, 1980, 1983, 1986 })
                {
                    int wer = landsleute[0]; var ziel = ziele.First(z => !(bool)g.M("ImOstblock", z)!); int idx = Math.Max(0, Array.FindLastIndex(jahre, q => q <= j)); double imJahr = staat.GetProperty("westen_im_jahr").GetProperty(land)[idx].GetDouble(); int alle = imJahr >= 1 ? 1 : (int)Math.Round(1 / imJahr), max = Math.Max(1, (int)imJahr); int jahr = j - j % alle;
                    if (jahr <= k.Heute.Year) jahr += alle * ((k.Heute.Year - jahr) / alle + 1);
                    idx = Math.Max(0, Array.FindLastIndex(jahre, q => q <= jahr)); imJahr = staat.GetProperty("westen_im_jahr").GetProperty(land)[idx].GetDouble(); alle = imJahr >= 1 ? 1 : (int)Math.Round(1 / imJahr); max = Math.Max(1, (int)imJahr); if (jahr % alle != 0 || jahr > pbis) continue;
                    var gebaut = new List<Fahrt>(); int da = 0; foreach (int nr in ((IDictionary)Pr.E(th, "_exp")!).Keys) if (k.Fahrten.Finde(nr) is { } f0 && f0.Abreise.Year == jahr && f0.Leiter != wer && f0.Art == Fahrtart.Expedition && !(bool)g.M("ImOstblock", f0.Ziel)! && (string)g.M("Herkunft", f0.Leiter)! == land) da++;
                    p.Info($"129 {land} {jahr}: erlaubt {max}, schon {da}, Leute {landsleute.Count}"); for (int n = 0; n <= max + 1; n++)
                    {
                        p.P("Staat 129 nicht mehr Gruppen im Jahr als erlaubt", $"{land} {jahr}, erlaubt {max}, schon {da + gebaut.Count}", da + gebaut.Count < max, k.Expeditionen.PassKlappt(wer, wer, ziel, new DateOnly(jahr, 6, 1))); Z("129 Anzahl " + (da + gebaut.Count < max));
                        for (int i = 1; i < landsleute.Count; i++) { if (gebaut.Any(q => q.Leiter == landsleute[i])) continue; var (f, x) = g.Fahrt(ziel, new DateOnly(jahr, 3, 1), landsleute[i], landsleute[i]); if (f is not null) { gebaut.Add(f); break; } }
                    }
                    foreach (var f in gebaut) g.Weg(f);
                }
            }
        });
        foreach (var e in antw.OrderBy(e => e.Key)) p.Info($"{e.Key}: {e.Value}");
        p.Ende();
    }
}
