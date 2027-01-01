using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Karriere;

namespace MountainMaster.Tests.Seiten;

/// <summary>Der Grund hinter den Porträts zeigt den Zustand (Merkliste 56), auf der einzelnen Tour und im World Mode gleich.</summary>
public static class PortraetfarbenTests
{
    private static void Energie(Koerper k, double e) => typeof(Koerper).GetProperty("Energie")!.SetValue(k, e);
    private static Leiden Leid(Zustandsart a, Stufe s) { var l = (Leiden)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Leiden)); foreach (var (n, w) in new (string, object)[] { ("Art", a), ("Stufe", s) }) typeof(Leiden).GetField($"<{n}>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(l, w); return l; }
    private static void Dazu(Koerper k, Zustandsart a, Stufe s) => ((IList)typeof(Koerper).GetField("_leiden", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(k)!).Add(Leid(a, s));

    [Pruefung]
    public static void Jeder_Zustand_hat_seine_Farbe()
    {
        using var kern = KletterHilfe.Neu(1); var wer = Weltprobe.Spieler(kern); Koerper Neu(Action<Koerper>? tun = null) { var k = new Koerper(wer, kern.Koerperregeln); tun?.Invoke(k); return k; }
        void F(Zustandsfarbe soll, string was, Action<Koerper>? tun = null) => Ist.Gleich(soll, Zustandsbild.Farbe(Neu(tun)), was);
        Ist.Gleich(Zustandsfarbe.Gruen, Zustandsbild.Farbe(null), "ohne Angaben fehlt ihm nichts"); Ist.Gleich(Zustandsfarbe.Grau, Zustandsbild.Farbe(Neu(), true), "vermisst");
        F(Zustandsfarbe.Gruen, "frisch"); F(Zustandsfarbe.Gruen, "noch gut", k => Energie(k, 60)); F(Zustandsfarbe.Gelb, "müde", k => Energie(k, 59)); F(Zustandsfarbe.Rot, "erschöpft", k => Energie(k, 29)); F(Zustandsfarbe.Gelb, "niedergeschlagen", k => k.Verfassung = 39);
        F(Zustandsfarbe.Gelb, "leicht verletzt", k => Dazu(k, Zustandsart.Knoechel, Stufe.Leicht)); F(Zustandsfarbe.Rot, "schwer verletzt", k => Dazu(k, Zustandsart.Beinbruch, Stufe.Schwer)); F(Zustandsfarbe.Rot, "Ödem", k => Dazu(k, Zustandsart.Lungenoedem, Stufe.Leicht)); F(Zustandsfarbe.Gruen, "etwas Hunger", k => Dazu(k, Zustandsart.Hunger, Stufe.Leicht));
    }

    [Pruefung]
    public static void Auf_der_einzelnen_Tour_steht_sie_hinter_jedem_Kopf()
    {
        using var s = new SeitenTests.Spieler(); s.Sende("start", "neue_tour"); var w = s.Werte("team"); string t = w.ToJsonString(); Ist.Wahr(t.Contains("\"farbe\":\"moos\"", StringComparison.Ordinal), "vor der Tour sind alle ausgeruht"); foreach (string f in new[] { "blau", "ocker", "rost", "grau" }) Ist.Wahr(!t.Contains($"\"farbe\":\"{f}\"", StringComparison.Ordinal), f + " kommt nicht vor");
    }

    [Pruefung]
    public static void Im_World_Mode_gilt_dieselbe()
    {
        var k = Weltprobe.Neu(20, 3, null, true); int ich = k.Spieler; string Farbe() { System.Text.Json.Nodes.JsonObject? o = null; void Hoer(string t) { if (System.Text.Json.Nodes.JsonNode.Parse(t)!.AsObject() is var n && n["art"]!.GetValue<string>() == "werte") o = n["daten"]!.AsObject(); } k.Kern.Bruecke.AnOberflaeche += Hoer; k.Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht("karriere_zuhause", "start_fragen", new())); k.Kern.Bruecke.AnOberflaeche -= Hoer; return o!["kopf"]!["gesicht"]!["farbe"]!.GetValue<string>() + " " + o["kopf"]!["zustand"]!["text"]!.GetValue<string>(); }
        k.Kern.Texte.WaehleSprache("en"); Ist.Gleich("moos rested", Farbe(), "gesund"); k.Verteiler.Schritt(() => k.Leute.Erkrankt(ich, Zustandsart.Lungenentzuendung, Stufe.Schwer)); string krank = Farbe(); Ist.Wahr(krank.StartsWith("rost ", StringComparison.Ordinal) && !krank.EndsWith("rested", StringComparison.Ordinal), "schwer krank, " + krank);
        k.Verteiler.Schritt(() => k.Leute.Stirbt(ich, Todesart.Krankheit)); Ist.Wahr(Farbe().StartsWith("grau ", StringComparison.Ordinal), "tot");
    }
}
