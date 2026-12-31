using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace Redwm;
public static partial class Befehle
{
    private static void Zeile(string name, string a, string b) => Console.WriteLine($"{name}\t{(a == b ? "gleich" : "VERSCHIEDEN")}\t{Graph.Kurz(a, 120)}\t{Graph.Kurz(b, 120)}");

    /// <summary>Kinder, bedingt Gespeichertes und ferne Ausgänge von Hand.</summary>
    public static void Hand2(int saat)
    {
        var w = Welt.Neu(saat, 300);
        for (int i = 0; i < 80 && w.K.Heute.Year < 1967; i++) w.K.Weiter(30);
        var k = w.K; var ich = w.Ich; var heute = k.Heute;
        var lesen = new List<(string Name, Func<Karrierewelt, string> Lesen)>();

        // Kinder des Spielers
        var thema = Thema(k, "Leute"); var liste = (IList)Feld(thema, "_kinder"); var art = liste.GetType().GetGenericArguments()[0];
        var kind = Activator.CreateInstance(art, true);
        foreach (var (f, v) in new (string, object)[] { ("Mutter", 7), ("Eltern", 2), ("Nummer", 1), ("Geboren", heute.DayNumber - 2000), ("Stufen", 3), ("Weitere", 1), ("Gezwungen", 1), ("Sympathie", 41.5), ("Tochter", true), ("Name", "Mia"), ("Talent", (Talentstufe)3), ("Feld", (Schwerpunkt)2), ("Eigenschaften", new List<byte> { 1, 4 }) }) Setze(kind, f, v);
        liste.Add(kind);
        foreach (var f in new[] { "Mutter", "Eltern", "Nummer", "Geboren", "Stufen", "Weitere", "Gezwungen", "Sympathie", "Tochter", "Name", "Talent", "Feld", "Eigenschaften" })
            lesen.Add(("Kindstand." + f, x => { var l = (IList)Feld(Thema(x, "Leute"), "_kinder"); return l.Count == 0 ? "kein Kind" : Wert(Feld(l[l.Count - 1], f)); }));

        // Geld: Lehre, Unterhalt, Raten, Verein, Urlaub mit Krankheit
        object Geld(Karrierewelt x) => Eintrag(Feld(Thema(x, "Geld"), "_geld"), x.Spieler);
        var g = Geld(k);
        Setze(g, "LerntBis", heute.AddDays(100)); Setze(g, "UnterhaltBis", heute.AddDays(200)); Setze(g, "RatenOffen", 5); Setze(g, "RatenSeit", heute.AddDays(-40)); Setze(g, "Alpenverein", true); Setze(g, "AlpenvereinJahr", heute.Year);
        foreach (var f in new[] { "LerntBis", "UnterhaltBis", "RatenOffen", "RatenSeit", "Alpenverein", "AlpenvereinJahr", "Sachen" }) lesen.Add(("Geldstand." + f, x => f == "Sachen" ? string.Join(";", ((IEnumerable)Feld(Geld(x), f)).Cast<object>().Select(s => ((JsonNode)null) is null ? Graph.Zeichen(s, 3) : "")) : Wert(Feld(Geld(x), f))));
        var frei = (IList)Feld(g, "Frei");
        var fr = Activator.CreateInstance(frei.GetType().GetGenericArguments()[0], true);
        Setze(fr, "Von", heute.AddDays(3)); Setze(fr, "Plan", heute.AddDays(9)); Setze(fr, "Bis", heute.AddDays(10)); Setze(fr, "KrankAb", (DateOnly?)heute.AddDays(4)); Setze(fr, "KrankBis", (DateOnly?)heute.AddDays(6)); Setze(fr, "Entschuldigt", true);
        frei.Add(fr);
        foreach (var f in new[] { "Von", "Plan", "Bis", "KrankAb", "KrankBis", "Entschuldigt" }) lesen.Add(("Freizeit." + f, x => { var l = (IList)Feld(Geld(x), "Frei"); var y = l.Cast<object>().FirstOrDefault(o => Wert(Feld(o, "Von")) == Wert(heute.AddDays(3))); return y is null ? "kein Urlaub" : Wert(Feld(y, f)); }));

        // Zehrung der Höhe
        object Krank(Karrierewelt x) => Eintrag(Feld(Thema(x, "Leute"), "_krank"), x.Spieler);
        var ang = Feld(Thema(k, "Leute"), "_krank"); var idx = ang.GetType().GetProperties(Alles).First(p => p.GetIndexParameters().Length == 1);
        if (Ruf(ang, "Finde", ich) is null) idx.SetValue(ang, Activator.CreateInstance(idx.PropertyType, true), new object[] { ich });
        Setze(Krank(k), "Zehrt", 61.0); Setze(Krank(k), "ZehrtAm", heute.DayNumber - 3);
        lesen.Add(("Gesundheit.Zehrt", x => Wert(Feld(Krank(x), "Zehrt")))); lesen.Add(("Gesundheit.ZehrtAm", x => Wert(Feld(Krank(x), "ZehrtAm"))));

        // Vortragsabende dieses Jahres
        var abende = (IDictionary)Feld(Thema(k, "Ruhm"), "_abende");
        abende[ich] = (heute.Year, 9, heute.Year * 12 + heute.Month - 1, 4);
        lesen.Add(("Ruhmthema._abende", x => Wert(Feld(Thema(x, "Ruhm"), "_abende"))));
        Setze(Thema(k, "Ruhm"), "_fuerWen", ich); lesen.Add(("Ruhmthema._fuerWen", x => Wert(Feld(Thema(x, "Ruhm"), "_fuerWen"))));
        ((ISet<int>)Feld(Thema(k, "Ruhm"), "_halbrente")).Add(ich); lesen.Add(("Ruhmthema._halbrente", x => Wert(Feld(Thema(x, "Ruhm"), "_halbrente"))));
        lesen.Add(("Ruhmthema._id", x => Wert(Feld(Thema(x, "Ruhm"), "_id"))));

        var vorher = lesen.Select(p => p.Lesen(k)).ToList();
        var neu = Welt.Geladen(w.Kern, saat).Karrierewelt;
        for (int i = 0; i < lesen.Count; i++) { string n; try { n = lesen[i].Lesen(neu); } catch (Exception e) { n = "Fehler " + (e.InnerException ?? e).Message; } Zeile(lesen[i].Name, vorher[i], n); }

        // Ausgang einer fernen Tour mit allem, auch Haken und Seilen
        var fa = Art("Fernausgang"); var aus = Activator.CreateInstance(fa, true);
        var json = (JsonObject)Ruf(aus, "Speichern"); Console.WriteLine("Fernausgang leer: " + Graph.Kurz(json.ToJsonString(), 200));
        Console.WriteLine("Fernausgang-Felder: " + string.Join(", ", fa.GetProperties(Alles).Select(p => p.Name + ":" + p.PropertyType.Name).Concat(fa.GetFields(Alles).Where(f => !f.Name.StartsWith("<")).Select(f => f.Name + ":" + f.FieldType.Name))));
    }

    /// <summary>Speichern, während der Spieler am Berg ist und andere Teams auf derselben Karte sind.</summary>
    public static void Bergstand(int ab, int wieviele)
    {
        int gezeigt = 0; var felder = new[] { "Nr", "Route", "Ab", "Bis", "Rueckweg", "Gross", "VonFern", "Versuche", "TeamNr", "Koerper" };
        for (int s = ab; s < ab + 80 && gezeigt < wieviele; s++)
        {
            var w = Welt.Neu(s, 300); var k = w.K; FragtSeiten.AmBerg = true;
            var regal = Feld(Thema(k, "Fern"), "_regal"); var ziele = ((IDictionary)Feld(regal, "_karteVon")).Keys.Cast<string>().Where(z => z.StartsWith("OBJ_ALPS", StringComparison.Ordinal)).OrderBy(z => z, StringComparer.Ordinal).ToArray();
            var ziel = ziele[s % ziele.Length];
            var meine = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", w.Ich, new[] { w.Ich }, k.Heute.AddDays(1), 60)).Fahrt; if (meine is null) continue;
            var andere = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != w.Ich && k.Leute.KannKlettern(n) && k.Fahrten.Laufende(n) is null).Take(60).ToArray();
            int teams = 0; for (int i = 0; i + 1 < andere.Length && teams < 3; i += 2) if (k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", andere[i], new[] { andere[i], andere[i + 1] }, k.Heute.AddDays(8 + teams * 3), 30)).Fahrt is not null) teams++;
            for (int i = 0; i < 60 && k.SpielerAmBerg is null && meine.Stand != Fahrtstand.Geplatzt; i++) k.Weiter(1);
            if (k.SpielerAmBerg is null || !w.Kern.KarriereBetrittBerg()) continue;
            var zeit = Thema(k, "Zeit"); var nahe = (IDictionary)Feld(zeit, "_nahe");
            for (int i = 0; i < 25 && nahe.Count < 2 && k.SpielerAmBerg is not null; i++) k.FolgeDemBerg(k.Heute.AddDays(1));
            for (int i = 0; i < 3 && k.SpielerAmBerg is not null; i++) k.FolgeDemBerg(k.Heute.AddDays(1));
            if (nahe.Count == 0 || k.SpielerAmBerg is null) continue;
            gezeigt++;
            var geladen = Welt.Geladen(w.Kern, s); var x = geladen.Karrierewelt; var nahe2 = (IDictionary)Feld(Thema(x, "Zeit"), "_nahe");
            Console.WriteLine($"Saat {s} {ziel} {k.Heute:yyyy-MM-dd}: Teams in der Nähe {nahe.Count}, nach dem Laden {nahe2.Count}");
            foreach (var nr in nahe.Keys)
            {
                var a = nahe[nr]; var b = nahe2.Contains(nr) ? nahe2[nr] : null;
                if (b is null) { Console.WriteLine($"   Team {nr} fehlt nach dem Laden"); continue; }
                var teile = felder.Select(f => (f, A: f == "Koerper" ? Wert(((IDictionary)Feld(a, f)).Keys) : Wert(Feld(a, f)), B: f == "Koerper" ? Wert(((IDictionary)Feld(b, f)).Keys) : Wert(Feld(b, f)))).ToList();
                string art(object n) => (Feld(n, "Tour") is not null ? "Tour läuft" : Feld(n, "Team") is not null ? "Expedition läuft" : Feld(n, "Aus") is not null ? "fertig, auf dem Heimweg" : "wartet");
                Console.WriteLine($"   Team {nr} vorher {art(a)}, nachher {art(b)}; abweichend: {string.Join(", ", teile.Where(t => t.A != t.B).Select(t => $"{t.f} {t.A}/{t.B}"))}");
            }
            string Ohne(string j) { var o = (JsonObject)JsonNode.Parse(j); o.Remove("seite"); return o.ToJsonString(); }
            string j1 = Ohne(Json(w.Kern)), j2 = Ohne(Json(geladen)); Console.WriteLine($"   Spielstand direkt nach dem Laden gleich (ohne Seitenname): {j1 == j2}");
            foreach (var u in JsonUnterschiede(JsonNode.Parse(j1), JsonNode.Parse(j2)).Take(8)) Console.WriteLine("      " + Graph.Kurz(u, 220));
            int tage = 0; for (; tage < 20 && k.SpielerAmBerg is not null && x.SpielerAmBerg is not null; tage++) { k.FolgeDemBerg(k.Heute.AddDays(1)); x.FolgeDemBerg(x.Heute.AddDays(1)); }
            string e1 = Ohne(Json(w.Kern)), e2 = Ohne(Json(geladen));
            var unter = JsonUnterschiede(JsonNode.Parse(e1), JsonNode.Parse(e2));
            Console.WriteLine($"   nach {tage} Tagen am Berg gleich: {e1 == e2}"); foreach (var u in unter.Take(8)) Console.WriteLine("      " + Graph.Kurz(u, 220));
        }
        Console.WriteLine($"Fälle gezeigt: {gezeigt}");
    }
}
