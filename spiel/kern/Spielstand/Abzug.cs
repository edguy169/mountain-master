using System.Collections;
using System.Reflection;

namespace MountainMaster.Kern;

/// <summary>
/// Merkt sich vor dem Laden, was ein Objekt gerade hält, und stellt es genau so wieder her, wenn das Laden nicht geht. Gemerkt werden die Verweise, nichts wird kopiert,
/// deshalb kostet es fast nichts. Es nimmt jedes Feld mit, auch solche, die ein späteres Paket dazulegt, niemand muss sich hier eintragen.
/// Einzige Bedingung: Wer lädt, ersetzt seine Dinge durch neue und ändert die alten nicht. Listen und Nachschlagewerke dürfen geleert und neu gefüllt werden.
/// </summary>
internal sealed class Abzug
{
    private const BindingFlags Felder = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    private readonly List<Action> _zurueck = new();

    public static Abzug Von(params object[] alle)
    {
        var a = new Abzug();
        var schon = new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach (var o in alle) a.Nimm(o, schon);
        return a;
    }

    public void Zurueck()
    {
        foreach (var z in _zurueck) z();
    }

    private void Nimm(object o, HashSet<object> schon)
    {
        if (!schon.Add(o)) return;
        for (var t = o.GetType(); t is not null && t != typeof(object); t = t.BaseType)
            foreach (var f in t.GetFields(Felder))
            {
                object? wert = f.GetValue(o);
                if (!f.IsInitOnly) _zurueck.Add(() => f.SetValue(o, wert));
                if (wert is null || wert is Array) continue;
                if (Inhalt(wert) is { } zurueck) _zurueck.Add(zurueck);
                // Was fest eingebaut ist (die Kartei, der Ablauf), wird beim Laden an Ort und Stelle geändert, also auch dessen Felder merken
                else if (f.IsInitOnly && wert.GetType() is { IsClass: true } w && w.Assembly == typeof(Abzug).Assembly) Nimm(wert, schon);
            }
    }

    /// <summary>Wie man den Inhalt einer Liste, einer Menge oder eines Nachschlagewerks wiederherstellt, sonst nichts.</summary>
    private static Action? Inhalt(object wert)
    {
        if (wert is IDictionary { IsReadOnly: false } d)
        {
            var alt = d.Keys.Cast<object>().Select(k => (Schluessel: k, Wert: d[k])).ToList();
            return () => { d.Clear(); foreach (var (k, w) in alt) d.Add(k, w); };
        }
        if (wert is IList { IsReadOnly: false, IsFixedSize: false } l)
        {
            var alt = l.Cast<object?>().ToList();
            return () => { l.Clear(); foreach (var e in alt) l.Add(e); };
        }
        var typ = wert.GetType();
        if (!typ.IsGenericType || typ.GetGenericTypeDefinition() != typeof(HashSet<>)) return null;
        var inhalt = ((IEnumerable)wert).Cast<object?>().ToList();
        MethodInfo leere = typ.GetMethod("Clear")!, dazu = typ.GetMethod("Add")!;
        return () => { leere.Invoke(wert, null); foreach (var e in inhalt) dazu.Invoke(wert, new[] { e }); };
    }
}
