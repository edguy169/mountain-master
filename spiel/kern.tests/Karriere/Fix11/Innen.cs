using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Bringt eine Welt genau in die Lage, um die es geht. Ruft dafür dieselben Schritte wie das Spiel selbst, nur ohne auf den Zufall zu warten.</summary>
internal static class Innen
{
    private const BindingFlags Alles = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public static object? Rufe(object thema, string name, params object?[] mit)
    {
        var m = thema.GetType().GetMethods(Alles).First(x => x.Name == name && x.GetParameters().Length >= mit.Length && x.GetParameters().Skip(mit.Length).All(p => p.IsOptional) && x.GetParameters().Zip(mit).All(p => p.Second is null || p.First.ParameterType.IsInstanceOfType(p.Second)));
        try { return m.Invoke(thema, mit.Concat(m.GetParameters().Skip(mit.Length).Select(p => p.DefaultValue)).ToArray()); } catch (TargetInvocationException e) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException!).Throw(); throw; }
    }
    public static void Tue(Karrierewelt k, object thema, string name, params object?[] mit) => k.Verteiler.Schritt(() => Rufe(thema, name, mit));
    public static T Feld<T>(object von, string name) { for (var t = von.GetType(); t is not null; t = t.BaseType) { if (t.GetField(name, Alles) is { } f) return (T)f.GetValue(von)!; if (t.GetProperty(name, Alles) is { } p) return (T)p.GetValue(von)!; } throw new PruefungFehlt("kein Feld " + name); }
    public static void Setze(object von, string name, object? wert) => von.GetType().GetField(name, Alles)!.SetValue(von, wert);

    // ---- Privatleben ------------------------------------------------------------------------------------------------------------------
    public static object Leben(this Karrierewelt k, int wer) { var a = Feld<object>(k.Beziehungen, "_leben"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }
    /// <summary>Allein, ohne Vergangenheit und ohne Pläne.</summary>
    public static void Allein(this Karrierewelt k, params int[] leute) { foreach (int w in leute) { var l = k.Leben(w); foreach (var (n, x) in new (string, object)[] { ("Stand", Familienstand.Allein), ("Partner", 0), ("WirdZusammen", 0), ("WirdHeiraten", 0), ("WirdGetrennt", 0), ("WirdNeu", 0), ("WohntMit", false) }) Setze(l, n, x); Feld<List<int>>(l, "Kinder").Clear(); Feld<List<int>>(l, "WirdKind").Clear(); Rufe(k.Beziehungen, "MerkeLeben", w, l); } }
    public static void Paar(this Karrierewelt k, int a, int b) { k.Beziehungen.LerntKennen(a, b, Kennenlernort.Tour); k.Beziehungen.Aendere(a, b, 20, 30); k.Beziehungen.Aendere(b, a, 20, 30); if (a == k.Spieler) Tue(k, k.Beziehungen, "WirdPaar", b); else Tue(k, k.Beziehungen, "WerdenPaar", a, b, false); Setze(k.Leben(a), "WohntMit", true); Setze(k.Leben(b), "WohntMit", true); }
    /// <summary>Heute kommt das Kind, gerufen wird bei der Mutter.</summary>
    public static void Kind(this Karrierewelt k, int mutter) => Tue(k, k.Beziehungen, "BekommtKind", mutter, k.Leben(mutter));
    public static void Schwanger(this Karrierewelt k, int mutter, int tage) { var l = k.Leben(mutter); Feld<List<int>>(l, "WirdKind").Add(k.Heute.DayNumber + tage); Tue(k, k.Beziehungen, "MerkeLeben", mutter, l); }
    public static void Trenne(this Karrierewelt k, int wer) => Tue(k, k.Beziehungen, "Trenne", wer, k.Leben(wer));

    public static Karrierefrage? Offen(this Karrierewelt k, string art) => k.Fragen.Offen.FirstOrDefault(f => f.Art == art);
    /// <summary>Lässt die Tage laufen und beantwortet alles mit dem, was ohne Antwort gilt, außer der einen Frage, auf die gewartet wird.</summary>
    public static Karrierefrage? Bis(this Karrierewelt k, string art, int tage) { for (int i = 0; i <= tage; i++) { if (k.Offen(art) is { } da) return da; if (i == tage) break; k.Weiter(1); foreach (var f in k.Fragen.Offen.Where(f => f.Art != art).ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort); } return null; }
}
