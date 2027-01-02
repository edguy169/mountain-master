using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Tests.Abenteuer;

namespace MountainMaster.Tests.Lesezeug;

/// <summary>Druckt eine ganze Expedition oder ein ganzes Abenteuer mit allen Sätzen, zum Lesen am Stück (TEXTE 2). Aufruf: lesen --nur everest oder --nur mit dem Namen eines Abenteuers, dazu --saat und --sprache.</summary>
public static class Lesen
{
    public static void Lauf(string nur, int saat, string sprache, TextWriter aus)
    {
        var mal = new Dictionary<string, (int Zahl, string Text)>(StringComparer.Ordinal); void Zaehle(string k, string t) => mal[k] = (mal.GetValueOrDefault(k).Zahl + 1, t);
        if (nur == "karriere") { LesenKarriere.Lauf(saat, sprache, aus); return; }
        if (nur == "everest")
        {
            if (Leiten.EverestKarte.Kern() is not { } k) { aus.WriteLine("Die Karte liegt hier nicht"); return; }
            using (k)
            {
                k.Texte.WaehleSprache(sprache); var (x, _, _) = Leiten.EverestKarte.Beginne(k, saat, 12, 20, 8, spieler: true); var ich = x.Leute.First(l => l.M.Spieler); var z = k.BeginneLagerszenen(ich.Nummer);
                for (int tag = 0; x.Stand == Kern.Leiten.Expeditionsstand.Laeuft && tag < 90; tag++) { k.RechneTag(); if (z.Tag() is not { } s) { aus.WriteLine($"{tag} -"); continue; } aus.WriteLine($"{tag} Lager {ich.Wo}{(s.Notfall ? " NOT" : "")}: " + string.Join(" / ", s.Saetze.Select(y => { string t = z.Erzaehler.Text(y); Zaehle(y.Schluessel, t); return t; }))); }
                aus.WriteLine($"Ende: {x.Stand}");
            }
        }
        else
        {
            using var k = KletterHilfe.Neu(7); Abenteuerlauf.BrauchtKarten(k); k.Texte.WaehleSprache(sprache); var a = k.Abenteuerregeln.Alle.First(a => a.Kurz.Contains(nur) || a.Ziel.Contains(nur)); var t = Abenteuerlauf.Starte(k, a.Ziel, 7, saat); var sagt = new Abenteuererzaehler(k, t, t.Gruppen[0].Leute[0].Nummer); aus.WriteLine($"# {t.Karte.Name}");
            while (!t.Fertig) { int tag = t.TagNr; if (t.Frage is { } f) t.Antworte(f.Rat); else t.Tag(); aus.WriteLine($"{tag}: " + string.Join(" / ", t.Ereignisse.Select(e => { if (sagt.Waehle(e) is not { } s) return "-" + e.Kennung; string text = Abenteuererzaehler.Lies(k, t.Karte, s); Zaehle(s.Schluessel, text); return text; }))); t.Ereignisse.Clear(); }
        }
        aus.WriteLine("===== am häufigsten"); foreach (var (k, v) in mal.OrderByDescending(x => x.Value.Zahl).Take(45)) aus.WriteLine($"{v.Zahl} {k} {v.Text}");
    }
}
