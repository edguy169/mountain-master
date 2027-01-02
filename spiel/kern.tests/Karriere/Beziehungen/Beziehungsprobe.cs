using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Tests.Karriere.Beziehungen;

/// <summary>Was die Prüfungen von Thema 3 brauchen: eine ruhige Welt, in der niemand von selbst losfährt, und Leute mit genau diesem Charakter.</summary>
internal static class Beziehungsprobe
{
    /// <summary>Niemand plant etwas, bis man es selbst sagt. Bedeutung, Traum und Ziele setzt die Prüfung.</summary>
    internal sealed class Ruhig : Thema, IPlanung
    { public bool FragtSeilpartner(int x) => true;
        public override string Kennung => "planung";
        public readonly Dictionary<int, Bedeutung> Wichtig = new();
        public readonly Dictionary<int, string> Traum = new(), Plan = new();
        public Bedeutung Bedeutung(int wer) => Wichtig.TryGetValue(wer, out var b) ? b : Fest("bedeutung", wer) is var x && x < .11 ? Kern.Karriere.Bedeutung.Lebensinhalt : x < .7 ? Kern.Karriere.Bedeutung.SehrWichtig : Kern.Karriere.Bedeutung.Hobby;
        public Vorsatz? Lebenstraum(int wer) => Traum.TryGetValue(wer, out var t) ? new Vorsatz(1, t) : null;
        public IReadOnlyList<Vorsatz> Ziele(int wer) => Plan.TryGetValue(wer, out var z) ? new[] { new Vorsatz(2, z) } : Array.Empty<Vorsatz>();
        public Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis) => new(true, Neingrund.Keiner);
        public void Frage(int wer, int fragt, string ziel, DateOnly von, DateOnly bis, string antwort, long zahl) { }
        public void PlaneNeu(int wer) { }
        public int? FaehrtTrotzdem(Fahrt f, int ausgefallen) => f.Leute.Contains(f.Leiter) ? f.Leiter : f.Leute.FirstOrDefault() is var x and > 0 ? x : null;
    }

    /// <summary>Am Berg geht immer alles gut, alle kommen hinauf. Was dort geschieht, sagt die Prüfung.</summary>
    internal sealed class Heil : FernPlatzhalter
    {
        protected override void Verbinde() => Faellig("fern/heil", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) K.Zeit.BeendeBerg(f, new Bergergebnis(f.Leute.Where(K.Bestand.Lebt).ToArray(), K.Heute)); });
        public override void Rechne(Fahrt f) => Merke(f.BergBis > K.Heute ? f.BergBis : K.Heute, "fern/heil", 0, f.Nr);
    }

    /// <summary>Die Seite fragt den Spieler wirklich, sonst gilt sofort der Vorschlag.</summary>
    internal sealed class Fragend : Kern.Seiten.Karriere.Seitenthema { public override bool FragtSpieler => true; }

    public const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";

    public static (Karrierewelt K, Ruhig Plan) Welt(int leute = 240, long saat = 3, bool spieler = false, bool fragt = false)
    {
        var plan = new Ruhig();
        var t = Themenwahl.Nur("beziehungen", "leute", "geld").Statt("planung", () => plan).Statt("fern", () => new Heil());
        if (fragt) t = t.Statt("seiten", () => new Fragend());
        return (Weltprobe.Neu(leute, saat, t, spieler), plan);
    }

    public static Karrierewelt Geladen(this Karrierewelt k, bool fragt = false)
    {
        var t = Themenwahl.Nur("beziehungen", "leute", "geld").Statt("planung", () => new Ruhig()).Statt("fern", () => new Heil()); if (fragt) t = t.Statt("seiten", () => new Fragend());
        return Weltprobe.NeuGeladen(k, t);
    }
    /// <summary>Der eigene Teil im Spielstand.</summary>
    public static string Teil(this Karrierewelt k) => k.Speichern()["themen"]!["beziehungen"]!.ToJsonString();

    /// <summary>Gibt ihm genau diese Eigenschaften und sonst keine, bei ihren Kennungen.</summary>
    public static int Mit(this Karrierewelt k, int wer, params string[] zuege) { k.Bestand[wer].Kletterer.Eigenschaften = zuege.Select(z => k.Kern.Eigenschaften.Finde(z)!.Nr).ToList(); return wer; }

    /// <summary>Kletterer, die sich noch nicht kennen und zusammen passen in Alter und Block, damit nichts anderes dazwischenkommt.</summary>
    public static int[] Fremde(this Karrierewelt k, int zahl, Func<Kletterer, bool>? wie = null)
    {
        var l = new List<int>();
        foreach (var p in k.Bestand.Lebende)
            if (p.Nummer != k.Spieler && (wie is not null || !p.Kletterer.Frau) && p.Art == Personenart.Kletterer && k.Fahrten.Von(p.Nummer).Count == 0 && k.Leute.KannKlettern(p.Nummer) && !k.Regeln.Figuren.ContainsKey(p.Name) && (wie is null || wie(p.Kletterer)) && l.All(x => !k.Beziehungen.Kennt(x, p.Nummer)))
            { l.Add(p.Nummer); if (l.Count == zahl) return l.ToArray(); }
        throw new PruefungFehlt("nicht genug Fremde");
    }

    public static void Setze(this Karrierewelt k, int wer, int zu, double v, double s) { k.Beziehungen.LerntKennen(wer, zu, Kennenlernort.Tour); k.Beziehungen.Aendere(wer, zu, 0, s - k.Beziehungen.Sympathie(wer, zu)); k.Beziehungen.Aendere(wer, zu, v - k.Beziehungen.Vertrauen(wer, zu), 0); }
    public static void Beide(this Karrierewelt k, int a, int b, double v, double s) { k.Setze(a, b, v, s); k.Setze(b, a, v, s); }

    /// <summary>Eine Fahrt vom Losgehen bis nach Hause. Was am Berg geschieht, sagt die Prüfung.</summary>
    public static Fahrt Tour(this Karrierewelt k, int[] leute, Action<Fahrt>? amBerg = null, string ziel = Eiger, Fahrtart art = Fahrtart.Tour, int tage = 3)
    {
        Fahrt? f = null; bool da = false;
        for (int i = 0; i < 700 && !leute.All(k.Leute.KannKlettern); i++) k.Weiter();      // wer sich verletzt hat, kommt erst wieder mit, wenn er gesund ist
        foreach (int w in leute) k.Geld.Bekomme(w, 20000, Einnahme.Sonstiges);
        f = k.Fahrten.Plane(new Fahrtplan("pruefung", art, ziel, "", leute[0], leute, k.Heute.AddDays(2), tage)).Fahrt ?? throw new PruefungFehlt("die Fahrt ging nicht");
        for (int i = 0; i < 400 && f.Stand is not (Fahrtstand.Rueckreise or Fahrtstand.Vorbei); i++)
        {
            if (f.Stand == Fahrtstand.Geplatzt) throw new PruefungFehlt("die Fahrt ist geplatzt");
            if (f.Stand == Fahrtstand.AmBerg && !da) { da = true; amBerg?.Invoke(f); }
            k.Weiter();
        }
        if (!leute.All(f.Leute.Contains)) throw new PruefungFehlt("einer kam nicht mit");
        for (int i = 0; i < 60 && f.Stand != Fahrtstand.Vorbei; i++) k.Weiter();
        return f;
    }
}
