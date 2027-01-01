using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 4: jede Liste im Programm wird mit Toten, Rentnern, Weggezogenen, Getrennten und Abgesagtem gefüttert und dann abgelesen.
    static readonly HashSet<int> LTot = new(), LRente = new(), LWeg = new(), LFahrtAb = new();
    static readonly HashSet<(int, int)> LGetrennt = new();

    public static void Listen(int saat)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich;
        void Lauf(DateOnly bis) { for (int i = 0; i < 2000 && k.Heute < bis && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); } }
        Lauf(new DateOnly(1970, 1, 10));
        var ruhm = Thema(k, "Ruhm"); var gehe = ruhm.GetType().GetMethod("GehtInRente", F)!;
        var bez = Thema(k, "Beziehungen"); var leben = Feld(bez, "_leben")!;
        var finde = leben.GetType().GetMethods().First(m => m.Name == "Finde");
        var trenne = bez.GetType().GetMethods(F).First(m => m.Name == "Trenne" && m.GetParameters().Length == 3);
        // zuerst die aus dem Umfeld des Spielers und die Paare, dann der Rest
        var umfeld = k.Beziehungen.Bekannte(ich).Concat(k.Bestand.Lebende.Select(p => p.Nummer)).Where(x => x != ich && k.Bestand.Lebt(x)).Distinct().ToList();
        int paare = 0;
        foreach (var a in umfeld.ToArray())
        {
            if (paare >= 20) break; int b = k.Beziehungen.PartnerNummer(a);
            if (b == 0 || b == ich || !k.Bestand.Lebt(b) || LGetrennt.Any(p => p.Item1 == a) || finde.Invoke(leben, new object[] { a }) is not { } l) continue;
            k.Verteiler.Schritt(() => trenne.Invoke(bez, new object?[] { a, l, null })); LGetrennt.Add((a, b)); LGetrennt.Add((b, a)); paare++;
        }
        var frei = umfeld.Where(x => !LGetrennt.Any(p => p.Item1 == x)).ToList();
        foreach (var x in frei.Where((_, i) => i % 5 == 0).Take(25)) { k.Verteiler.Schritt(() => k.Leute.Stirbt(x, Todesart.Krankheit)); if (!k.Bestand.Lebt(x)) LTot.Add(x); }
        foreach (var x in frei.Where((_, i) => i % 5 == 1).Where(x => k.Bestand.Lebt(x) && k.Ruhm.Stand(x) == Karrierestand.Aktiv).Take(20))
        {
            foreach (var f in k.Fahrten.Von(x).ToArray()) if (f.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.Heraus(f, x, Ausfallgrund.Abgesagt));
            k.Verteiler.Schritt(() => gehe.Invoke(ruhm, new object[] { x })); if (k.Ruhm.Stand(x) == Karrierestand.Rente) LRente.Add(x);
        }
        var orte = k.Bestand.Lebende.Select(p => p.Kletterer.Heimat).Distinct().ToList();
        foreach (var x in frei.Where((_, i) => i % 5 == 2).Where(x => k.Bestand.Lebt(x)).Take(20))
        {
            var alt = k.Bestand[x].Kletterer.Heimat; var neu = orte.FirstOrDefault(o => !Equals(o, alt));
            var zieh = k.Leute.GetType().GetMethod("ZiehtUm")!; k.Verteiler.Schritt(() => zieh.Invoke(k.Leute, new object?[] { x, neu })); LWeg.Add(x);
        }
        foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && !f.Leute.Contains(ich)).Where((_, i) => i % 3 == 0).Take(25).ToArray()) { k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Wetter)); LFahrtAb.Add(f.Nr); }
        Console.WriteLine($"info\tSaat {saat}, Stand {k.Heute:yyyy-MM-dd}: {LTot.Count} tot, {LRente.Count} Rente, {LWeg.Count} umgezogen, {paare} Paare getrennt, {LFahrtAb.Count} Fahrten abgesagt");
        ListenLesen(k, ich, "sofort");
        Lauf(k.Heute.AddDays(90));
        ListenLesen(k, ich, "nach 90 Tagen");
    }

    // Aus einem Element die Personen- und Fahrtnummern holen
    static void Nummern(object? o, string name, int tiefe, List<(string, int)> raus)
    {
        if (o is null || tiefe > 3) return;
        switch (o)
        {
            case int i: raus.Add((name, i)); return;
            case string or bool or double or DateOnly or Enum or byte or long or Delegate: return;
            case Mensch m: raus.Add(("Mensch", m.Nummer)); return;
            case Fahrt f: raus.Add(("Fahrt.Nr", f.Nr)); foreach (var x in f.Leute) raus.Add(("Fahrt.Leute:" + f.Stand, x)); return;
        }
        var t = o.GetType();
        if (o is IEnumerable e) { int n = 0; foreach (var x in e) { Nummern(x, name, tiefe + 1, raus); if (++n > 3000) break; } return; }
        if (t.Name.StartsWith("ValueTuple")) { int i = 1; foreach (var f in t.GetFields()) Nummern(f.GetValue(o), name + ".Item" + i++, tiefe + 1, raus); return; }
        if (t.Name.StartsWith("KeyValuePair")) { Nummern(t.GetProperty("Key")!.GetValue(o), name + ".Key", tiefe + 1, raus); Nummern(t.GetProperty("Value")!.GetValue(o), name + ".Value", tiefe + 1, raus); return; }
        if (t.Namespace?.Contains("Karriere") != true) return;
        foreach (var p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (p.GetIndexParameters().Length > 0 || !Personenfeld.Contains(p.Name)) continue; object? v; try { v = p.GetValue(o); } catch { continue; } Nummern(v, t.Name + "." + p.Name, tiefe + 1, raus);
        }
        foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) if (Personenfeld.Contains(f.Name)) Nummern(f.GetValue(o), t.Name + "." + f.Name, tiefe + 1, raus);
    }
    static readonly HashSet<string> Personenfeld = new() { "Wer", "Leiter", "Leute", "Person", "Partner", "Von", "Mit", "Retter", "Gerettet", "Oben", "Tote", "Vermisste", "FahrtNr", "Fahrt", "Orga", "Teilnehmer", "Mitglieder", "Nummer", "Zweiter", "Fuer", "Dabei", "Gipfelteam", "VonWem", "Er", "Sie" };

    static object? Wert(Func<object?> f) { try { return f(); } catch { return null; } }

    static void ListenLesen(Karrierewelt k, int ich, string wann)
    {
        const BindingFlags A = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var gesehen = new HashSet<object>(ReferenceEqualityComparer.Instance); var je = new Dictionary<Type, List<object>>(); var q = new Queue<object>(); q.Enqueue(k);
        bool Unser(Type t) => t.Namespace?.Contains("Karriere") == true && !t.IsEnum && !t.IsValueType;
        void Rein(object? v, int tiefe)
        {
            if (v is null || v is string || v is Delegate) return;
            if (Unser(v.GetType())) { q.Enqueue(v); return; }
            if (tiefe < 3 && v is IEnumerable e) { int n = 0; foreach (var x in e) { Rein(x, tiefe + 1); if (++n > 500) break; } return; }
            if (v.GetType().Name.StartsWith("KeyValuePair")) Rein(v.GetType().GetProperty("Value")!.GetValue(v), tiefe);
        }
        while (q.Count > 0)
        {
            var o = q.Dequeue(); if (!gesehen.Add(o)) continue; var t = o.GetType();
            if (!je.TryGetValue(t, out var l)) je[t] = l = new(); if (l.Count < 40) l.Add(o);
            for (var c = t; c != null && c != typeof(object); c = c.BaseType) foreach (var f in c.GetFields(A)) Rein(Wert(() => f.GetValue(o)), 0);
        }
        var lebende = k.Bestand.Lebende.Select(p => p.Nummer).ToList();
        var ints = new[] { ich }.Concat(LTot.Take(6)).Concat(LRente.Take(6)).Concat(LWeg.Take(6)).Concat(LGetrennt.Select(p => p.Item1).Take(8)).Concat(lebende.Take(10)).Distinct().ToList();
        var texte = k.Fahrten.Alle.Select(f => f.Ziel).Distinct().Take(6).Concat(lebende.Select(x => k.Bestand[x].Kletterer.Heimat.ToString()!).Distinct().Take(4)).Concat(new[] { "Deutschland", "Österreich", "Italien", "Nepal" }).Distinct().ToList();
        var fahrten = k.Fahrten.Alle.Where(f => LFahrtAb.Contains(f.Nr)).Take(4).Concat(k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant).Take(6)).ToList();
        string[] wirkt = { "Sammle", "Hebe", "Verschiebe", "Speichern", "Nimm", "Verteile", "Neue", "Kaufe" };
        object?[]? Werte(Type p) => p == typeof(int) ? ints.Cast<object?>().ToArray() : p == typeof(string) ? texte.Cast<object?>().ToArray() : p == typeof(DateOnly) ? new object?[] { k.Heute }
            : p == typeof(Fahrt) ? fahrten.Cast<object?>().ToArray() : p.IsEnum ? Enum.GetValues(p).Cast<object?>().Take(6).ToArray() : p == typeof(bool) ? new object?[] { false, true }
            : p == typeof(Mensch) ? ints.Where(x => k.Bestand.Finde(x) is not null).Select(x => (object?)k.Bestand.Finde(x)).ToArray() : je.TryGetValue(p, out var l) ? l.Take(8).Cast<object?>().ToArray() : null;
        foreach (var (t, objekte) in je.OrderBy(p => p.Key.Name))
        {
            var glieder = new List<(string Art, string Name, Func<object, IEnumerable<(object?[] Args, Func<object?> Lies)>>? Rufe)>();
            foreach (var f in t.GetFields(A)) if (!f.IsStatic && IstListe(f.FieldType)) glieder.Add(("Speicher", f.Name, o => new[] { (Array.Empty<object?>(), (Func<object?>)(() => f.GetValue(o))) }));
            foreach (var p in t.GetProperties(A)) if (IstListe(p.PropertyType) && p.GetIndexParameters().Length == 0 && !p.Name.Contains('.')) glieder.Add(("Eigenschaft", p.Name, o => new[] { (Array.Empty<object?>(), (Func<object?>)(() => p.GetValue(o))) }));
            foreach (var m in t.GetMethods(A))
            {
                if (m.IsSpecialName || m.Name.Contains('<') || !IstListe(m.ReturnType) || m.IsGenericMethod) continue;
                var ps = m.GetParameters(); var werte = ps.Select(p => Werte(p.ParameterType)).ToArray();
                if (wirkt.Any(x => m.Name.StartsWith(x)) || werte.Any(x => x is null || x.Length == 0)) { glieder.Add(("Methode", $"{m.Name}({string.Join(",", ps.Select(p => Kurz(p.ParameterType)))})", null)); continue; }
                glieder.Add(("Methode", $"{m.Name}({string.Join(",", ps.Select(p => Kurz(p.ParameterType)))})", o =>
                {
                    IEnumerable<object?[]> kombi = new[] { Array.Empty<object?>() };
                    foreach (var w in werte) kombi = kombi.SelectMany(a => w!.Select(v => a.Append(v).ToArray()));
                    return kombi.Take(300).Select(a => (a, (Func<object?>)(() => m.Invoke(m.IsStatic ? null : o, a))));
                }));
            }
            foreach (var g in glieder)
            {
                if (g.Rufe is null) { Console.WriteLine($"zeile\t{t.Name}\t{g.Art}\t{g.Name}\t{wann}\tnicht aufgerufen"); continue; }
                int rufe = 0, elemente = 0, fehler = 0, glied = 0; string ersterFehler = ""; var hat = new Dictionary<string, HashSet<string>>();
                void Treffer(string art, string was) { if (!hat.TryGetValue(art, out var h)) hat[art] = h = new(); if (h.Count < 40) h.Add(was); }
                foreach (var o in objekte.Take(t.Name == "Fahrt" || objekte.Count > 5 ? 40 : 5))
                    foreach (var (args, lies) in g.Rufe(o))
                    {
                        var raus = new List<(string, int)>();
                        try { var v = lies(); rufe++; if (v is IEnumerable en and not string) { foreach (var _ in en) if (++glied > 100000) break; } Nummern(v, g.Name, 0, raus); }
                        catch (Exception e) { fehler++; if (ersterFehler == "") ersterFehler = (e.InnerException ?? e).GetType().Name; continue; }
                        elemente += raus.Count;
                        var arg = args.Length > 0 && args[0] is int ai ? ai : -1;
                        foreach (var (name, n) in raus)
                        {
                            bool fahrt = name.Contains("Fahrt") && !name.Contains("Leute");
                            if (fahrt) { if (LFahrtAb.Contains(n)) Treffer("fahrtab", $"{name}={n}"); continue; }
                            if (LTot.Contains(n)) Treffer("tot", $"{name}={n}{(arg >= 0 ? "@" + arg : "")}");
                            if (LRente.Contains(n)) Treffer("rente", $"{name}={n}{(arg >= 0 ? "@" + arg : "")}");
                            if (arg >= 0 && LGetrennt.Contains((arg, n))) Treffer("getrennt", $"{name}={n}@{arg}");
                        }
                    }
                var tr = string.Join("; ", hat.Select(h => $"{h.Key}:{h.Value.Count}[{string.Join(",", h.Value.Take(3))}]"));
                Console.WriteLine($"zeile\t{t.Name}\t{g.Art}\t{g.Name}\t{wann}\t{(glied == 0 ? "leer" : elemente == 0 ? "keine Person drin" : "gelesen")}\t{rufe}\t{elemente}\t{fehler} {ersterFehler}\t{tr}");
            }
        }
    }
}
