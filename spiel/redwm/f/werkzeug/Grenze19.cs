using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: was dem Spieler etwas erlaubt oder verbietet
    public static void Grenze19(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        var bez = Thema(k, "Beziehungen"); var bt = bez.GetType(); var D = Feld(bez, "D");
        var geld = Thema(k, "Geld"); var leu = Thema(k, "Leute"); var ruhm = Thema(k, "Ruhm"); var pl = Thema(k, "Planung"); var zeit = Thema(k, "Zeit");
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        var alle = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).ToList();
        object Kontakt(int a, int b) { Schritt(() => M(bez, "Trage", a, b)); var c = M(bez, "Suche", a, b)!; Setze(c, "Am", k.Heute.DayNumber); return c; }

        Versuch("Viele Tote, weltberühmt, ohne Hochzeit", () =>
        {
            int ab = Convert.ToInt32(Feld(D, "_toteAb"));
            foreach (var (n, soll) in new[] { (ab - 1, false), (ab, true), (ab + 1, true) }) P("Privatdaten 220 ab wann ein Berg viele Tote hat", $"{n} Tote, Grenze {ab}", soll, (bool)M(D, "VieleTote", "kein_berg", n)!);
            int wb = Convert.ToInt32(Feld(D, "_weltberuehmt")); var werte = (IDictionary)Feld(D, "_bergwert");
            foreach (var (n, soll) in new[] { (wb - 1, false), (wb, true) }) { werte["pruefberg"] = Convert.ChangeType(n, werte.GetType().GetGenericArguments()[1]); P("Privatdaten 221 weltberühmt ab Bergwert", $"Wert {n}, Grenze {wb}", soll, (bool)M(D, "Weltberuehmt", "pruefberg")!); }
            werte.Remove("pruefberg");
            var zuege = k.Bestand.Lebende.Select(p => (UInt128)M(bez, "Zuege", p.Nummer)!).Distinct().GroupBy(z => (int)M(D, "EigenerKopf", z)!).ToDictionary(g => g.Key, g => g.First());
            foreach (var jahr in new[] { 1999, 2000 }) foreach (var e in new[] { 0, 1, 2 }) if (zuege.TryGetValue(e, out var z)) P("Privatdaten 232 keine Hochzeit nötig", $"eigener Kopf {e}, Jahr {jahr}", e >= (jahr >= 2000 ? 1 : 2), (bool)M(D, "BrauchtKeineHochzeit", z, jahr)!);
        });

        Versuch("Foto fragen und Rat vom Spieler", () =>
        {
            var bild = geld.GetType().GetProperty("Bild", F)!.GetValue(geld)!;
            double Wert(string n) => Convert.ToDouble(bild.GetType().GetProperty(n, F)?.GetValue(bild) ?? bild.GetType().GetField(n, F)!.GetValue(bild));
            double eng = Wert("Eng"), min = Wert("Mindestens");
            int paare = 0; var gesehenB = new HashSet<string>();
            foreach (var g in alle)
            {
                var ch = k.Ruhm.ChronikVon(g).ToList(); if (ch.Count == 0) continue; var ziel = ch[0].Ziel; int wer = alle.First(x => x != g);
                var ck = Kontakt(g, wer); Setze(ck, "Sympathie", 100.0);
                if (k.Geld.FragtNachBild(wer, g, ziel, "").ToString() != "Ja") continue;
                var kl = k.Bestand[g].Kletterer; var geldR = Feld(geld, "R"); var hat = geldR.GetType().GetMethods(F).First(m => m.Name == "Hat" && m.GetParameters().Length == 2);
                bool nurEnge = (bool)hat.Invoke(geldR, new object[] { kl, "wetteifernd" })! || (bool)hat.Invoke(geldR, new object[] { kl, "egoistisch" })!;
                double grenze = nurEnge ? eng : min; if (!gesehenB.Add(nurEnge.ToString())) continue;
                foreach (var (sy, soll) in new[] { (grenze - .01, "MagNicht"), (grenze, "Ja") }) { Setze(ck, "Sympathie", sy); P("GeldAusruestung 289 Foto nur wenn er ihn mag", $"nur enge {nurEnge}, Sympathie {sy}", soll, k.Geld.FragtNachBild(wer, g, ziel, "").ToString()); }
                if (++paare == 2) break;
            }
            int a = alle[0];
            if (k.SpielerLebt)
            {
                var wesen = bt.GetMethods(F).First(m => m.Name == "Wesen" && m.GetParameters().Length == 1);
                var f = Feld(D, "Fuersprache"); var ty = f.GetType(); double W(string n, int i) => Convert.ToDouble(ty.GetProperty(n, F)?.GetValue(f) ?? ty.GetField(n, F)?.GetValue(f) ?? ty.GetField("Item" + i, F)!.GetValue(f));
                var c2 = Kontakt(a, ich); var stur = Enum.Parse(wesen.ReturnType, "Stur"); bool istStur = (Convert.ToUInt64(wesen.Invoke(bez, new object[] { a })) & Convert.ToUInt64(stur)) != 0;
                foreach (var v in new[] { W("Vertraut", 1), W("Kontrollierend", 2) }) { double g = istStur ? W("Kontrollierend", 2) : W("Vertraut", 1); foreach (var t in new[] { v - .01, v }) { Setze(c2, "Vertrauen", t); P("Bekannte 81 hört auf den Spieler", $"Vertrauen {t}, Grenze {g}, stur {istStur}", t >= g, (bool)M(bez, "HoertAufDenSpieler", a)!); } }
            }
        });

        Versuch("Frau mitnehmen", () =>
        {
            var R = Feld(leu, "R"); double eng = Convert.ToDouble(R.GetType().GetProperty("EngAb", F)?.GetValue(R) ?? R.GetType().GetField("EngAb", F)!.GetValue(R));
            var nf = leu.GetType().GetMethods(F).First(m => m.Name == "NimmtFrauMit"); int geprueft = 0; var gesehen = new HashSet<string>();
            var frauen = alle.Where(x => k.Bestand[x].Kletterer.Frau).Take(3).ToList();
            foreach (var l in alle.Where(x => !k.Bestand[x].Kletterer.Frau).Take(200))
            {
                var fr = frauen[0]; var lw = k.Bestand[l].Kletterer;
                var latte = leu.GetType().GetMethod("Latte", F)!;
                foreach (bool gross in new[] { false, true })
                {
                    var br = latte.Invoke(leu, new object[] { k.Heute.Year, gross }) as int?; if (br is null) continue;
                    var fp = leu.GetType().GetMethod("Frauenpunkte", F)!; int basis = (int)fp.Invoke(leu, new object[] { lw })!;
                    var c = Kontakt(l, fr);
                    foreach (var (s, plus) in new[] { (eng - .01, 0), (eng, 1) }) foreach (bool fem in new[] { false, true })
                    {
                        Setze(c, "Sympathie", s); int punkte = basis + plus + (fem ? 1 : 0); string soll = punkte >= br ? "Ja" : punkte == br - 1 && gross ? "NurBasislager" : "Nein";
                        var staat = (string)k.Bestand[l].Kletterer.Land; var ist = nf.Invoke(leu, new object[] { l, fr, gross, fem })!.ToString()!;
                        if (ist == "Ja" && soll != "Ja" && staat is "Sowjetunion" or "DDR" or "Polen" or "Tschechoslowakei" or "China") continue;
                        var key = $"{punkte - br},{gross},{soll}"; if (ist == soll && !gesehen.Add(key)) continue;
                        P("LeuteFrauen 26 wann eine Frau mitdarf", $"Punkte {punkte} von {br}, große Expedition {gross}, Leiter {l}", soll, ist); geprueft++;
                    }
                }
                if (gesehen.Count >= 8 || geprueft > 20) break;
            }
        });

        Versuch("Förderziele Talente und Frauen", () =>
        {
            var R = Feld(geld, "R"); var pa = R.GetType().GetMethods(F).First(m => m.Name == "Passt" && m.GetParameters().Length == 6); var fz = pa.GetParameters()[1].ParameterType;
            var D2 = (System.Text.Json.JsonElement)Feld(R, "D"); int schluss = D2.GetProperty("foerderer").GetProperty("talente_schluss").GetInt32();
            var frau = k.Bestand[alle.First(x => k.Bestand[x].Kletterer.Frau)].Kletterer; var mann = k.Bestand[alle.First(x => !k.Bestand[x].Kletterer.Frau)].Kletterer;
            bool Pa(object kl, string z, int alter, int jahr) => (bool)pa.Invoke(R, new object[] { kl, Enum.Parse(fz, z), alter, jahr, Enum.ToObject(fz, 0), false })!;
            foreach (var (a, soll) in new[] { (schluss - 2, true), (schluss - 1, false), (schluss, false) }) P("GeldregelnGeber 121 neue Talentförderung bis ein Jahr vor Schluss", $"{a} Jahre, Schluss {schluss}", soll, Pa(mann, "Talente", a, 1990));
            foreach (var (j, soll) in new[] { (1979, false), (1980, true) }) P("GeldregelnGeber 122 Frauenförderung ab 1980", $"Frau, {j}", soll, Pa(frau, "Frauen", 25, j));
            P("GeldregelnGeber 122 Frauenförderung ab 1980", "Mann, 1990", false, Pa(mann, "Frauen", 25, 1990));
        });

        Versuch("Winterbegehung", () =>
        {
            var j = k.Regeln.Jahreszeiten; var winter = (IDictionary?)null; var wf = Feld(j, "_winter");
            var teil = j.GetType().GetMethod("Teil", F)!;
            foreach (var breite in new[] { 46.0, -33.0, 0.0, 28.0, 63.0 })
            {
                var i = teil.Invoke(teil.IsStatic ? null : j, new object[] { breite })!; object? e = wf is IDictionary d ? d[i] : ((Array)wf).GetValue(Convert.ToInt32(i));
                if (e is null) { P("Jahreszeiten 47 Winterbegehung", $"Breite {breite} ohne Winter", false, j.Winterbegehung(breite, new DateOnly(1990, 1, 15))); continue; }
                var t = e.GetType(); int von = Convert.ToInt32(t.GetField("Item1")!.GetValue(e)), bis = Convert.ToInt32(t.GetField("Item2")!.GetValue(e));
                DateOnly Am(int md) => new(1990, md / 100, md % 100);
                foreach (var (tag, soll, was) in new[] { (Am(von).AddDays(-1), false, "Tag vor Beginn"), (Am(von), true, "erster Tag"), (Am(bis), true, "letzter Tag"), (Am(bis).AddDays(1), false, "Tag danach") })
                    P("Jahreszeiten 47 Winterbegehung", $"Breite {breite} ({von} bis {bis}), {was}", soll, j.Winterbegehung(breite, tag));
            }
        });

        Versuch("Nichts mehr zu vermerken", () =>
        {
            var t = typeof(Fahrtart).Assembly.GetTypes().First(x => x.Name == "Gesundheit"); var leer = t.GetMethod("Leer", F)!;
            bool L(Action<object> a) { var g = Activator.CreateInstance(t, true)!; a(g); return (bool)leer.Invoke(g, new object[] { 1000 })!; }
            P("Angaben 92 gesund ohne Nachwirkung", "alles unberührt", true, L(g => { }));
            P("Angaben 92 gesund ohne Nachwirkung", "krank bis gestern", true, L(g => Setze(g, "KrankBis", 999)));
            P("Angaben 92 gesund ohne Nachwirkung", "krank bis heute", false, L(g => Setze(g, "KrankBis", 1000)));
            P("Angaben 92 gesund ohne Nachwirkung", "Verfassung 99,9", false, L(g => Setze(g, "Kopf", 99.9)));
            P("Angaben 92 gesund ohne Nachwirkung", "Trauer 0,1", false, L(g => Setze(g, "Trauer", 0.1)));
            P("Angaben 92 gesund ohne Nachwirkung", "Energie 99,9", false, L(g => Setze(g, "Zehrt", 99.9)));
        });

        Versuch("Eigenes Team ein halbes Jahr vorher", () =>
        {
            var ne = pl.GetType().GetMethods(F).First(m => m.Name == "NimmtEigenesTeam"); var pa = ne.GetParameters();
            foreach (var f in k.Fahrten.Alle.Where(x => x.Stand == Fahrtstand.Geplant && x.Art == Fahrtart.Expedition).Take(40))
            {
                var alt = f.Abreise;
                bool N() { var a = pa.Select(p => p.ParameterType == typeof(bool) ? (object)false : p.Name!.ToLower().Contains("fahrt") ? f.Nr : alle[0]).ToArray(); return (bool)ne.Invoke(pl, a)!; }
                Setze(f, "Abreise", k.Heute.AddDays(181)); bool spaet = N();
                if (!spaet) { Setze(f, "Abreise", alt); continue; }
                foreach (var (t, soll) in new[] { (179, false), (180, true) }) { Setze(f, "Abreise", k.Heute.AddDays(t)); P("PlanungMitkommen 170 eigenes Team nur mit einem halben Jahr Vorlauf", $"Abreise in {t} Tagen", soll, N()); }
                Setze(f, "Abreise", alt); return;
            }
            Console.WriteLine("info\tkeine passende Expedition für das eigene Team");
        });

        Versuch("Fährt er ohne Ausweichplan hin", () =>
        {
            var R = Feld(pl, "R"); var fh = R.GetType().GetMethod("FaehrtHin", F)!; var zt = fh.GetParameters()[2].ParameterType; var anteile = (double[])Feld(R, "_ohnePlanB");
            foreach (var zn in Enum.GetNames(zt))
            {
                var z = Enum.Parse(zt, zn); int i = Math.Max(0, Math.Max(0, Convert.ToInt32(z) - 1) - 1); double grenze = anteile[i] * 10000;
                foreach (var (kosten, soll) in new[] { (grenze - .01, true), (grenze, true), (grenze + .01, false) })
                    P("PlanungsregelnZahlen 78 ohne Ausweichplan nur, wenn es nicht zu teuer ist", $"{zn}, Kosten {kosten:0.##} bei Grenze {grenze:0.##}", soll, (bool)fh.Invoke(R, new object[] { kosten, 10000.0, z, (UInt128)0, false, true })!);
            }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
