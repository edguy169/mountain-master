using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
namespace Pruef;

// Ein Spieler, der alles anklickt, was der Kern anbietet. Entscheidet nur aus eigener Saat und dem Stand.
public static class Affe
{
    public static readonly SortedDictionary<string, int> Getan = new();
    public static readonly SortedDictionary<string, (int Zahl, string Erstes)> Abstuerze = new();
    static void Zaehle(string s) => Getan[s] = Getan.GetValueOrDefault(s) + 1;
    public static void Fehler(string wo, Exception e)
    {
        var x = e is System.Reflection.TargetInvocationException t ? t.InnerException! : e;
        string k = wo + ": " + x.GetType().Name + " " + x.Message + " @ " + (x.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern"))?.Trim() ?? "");
        k = System.Text.RegularExpressions.Regex.Replace(k, @"\d+", "#");
        var a = Abstuerze.GetValueOrDefault(k); Abstuerze[k] = (a.Zahl + 1, a.Erstes ?? (x.Message + "\n" + x.StackTrace));
    }

    static T Aus<T>(Random r, IReadOnlyList<T> l) => l[r.Next(l.Count)];
    static void Tu(string name, Action a) { try { a(); Zaehle(name); } catch (Exception e) { Fehler(name, e); } }

    public static void Woche(Karrierewelt k, Random r, string leben)
    {
        int ich = k.Spieler; if (!k.SpielerLebt) return;
        foreach (var f in k.Fragen.Offen.ToArray()) if (r.Next(3) > 0) Tu("antwort " + f.Art, () => k.Fragen.Beantworte(f.Nr, r.Next(2) == 0 ? f.Vorschlag : r.Next(f.Antworten.Count)));
        if (!k.SpielerLebt) return;
        bool daheim = k.Lage == Lebenslage.Zuhause;
        var bekannte = k.Beziehungen.Bekannte(ich).Where(k.Bestand.Lebt).ToArray();
        int partner = k.Beziehungen.PartnerNummer(ich);
        // Fahrten
        if (r.Next(100) < 40) Tu("planen", () =>
        {
            var v = k.Planung.Vorschlaege(ich, 3);
            if (v.Count == 0) return;
            var t = Aus(r, v);
            if (r.Next(2) == 0 && bekannte.Length > 0) t = t with { Mit = bekannte.OrderBy(_ => r.Next()).Take(r.Next(1, 4)).ToArray() };
            if (k.Planung.Plane(ich, t, r.Next(8) == 0) is not null) Zaehle("geplant");
        });
        foreach (var f in k.Fahrten.Von(ich).ToArray())
        {
            if (f.Stand != Fahrtstand.Geplant) continue;
            int w = r.Next(100);
            if (w < 3) Tu("absagen", () => k.Fahrten.SageAb(f, Platzgrund.Abgesagt));
            else if (w < 6) Tu("aussteigen", () => k.Fahrten.Heraus(f, ich, Ausfallgrund.Abgesagt));
            else if (w < 9) Tu("verschieben", () => k.Fahrten.Verschiebe(f, (Start.Opt("--nur-spaeter") != null ? f.Abreise : k.Heute).AddDays(r.Next(1, 200))));
            else if (w < 11) Tu("einjahr", () => k.Planung.VerschiebeUmEinJahr(f.Nr));
            else if (w < 14 && bekannte.Length > 0) Tu("dazu", () => k.Fahrten.Dazu(f, Aus(r, bekannte)));
            else if (w < 17 && f.Leute.Count > 1) Tu("heraus", () => k.Fahrten.Heraus(f, Aus(r, f.Leute.Where(x => x != ich).ToArray()), Ausfallgrund.Abgesagt));
            else if (w < 22 && f.Art == Fahrtart.Expedition && bekannte.Length > 0) Tu("einladen", () => k.Expeditionen.LadeEin(f.Nr, Aus(r, bekannte)));
            else if (w < 24) Tu("beantrage", () => k.Expeditionen.Beantrage(f.Nr));
            else if (w < 26 && partner > 0) Tu("posten", () => k.Expeditionen.GibPosten(f.Nr, partner));
            else if (w < 27) Tu("umschreiben", () => { var z = Aus(r, new[] { "Everest", "Eiger", "Matterhorn", "Mont Blanc", "Lhotse", "Annapurna" }); var b = k.Regeln.Berge.Alle.FirstOrDefault(x => x.Name.Contains(z)); if (b is not null) k.Expeditionen.SchreibeUm(f.Nr, b.Id); });
        }
        if (!k.SpielerLebt) return;
        if (bekannte.Length > 0 && r.Next(100) < 20) Tu("treffen", () => k.Beziehungen.FragtNachTreffen(Aus(r, bekannte)));
        if (r.Next(100) < 25) Tu("privat", () =>
        {
            var was = Aus(r, Enum.GetValues<Privatfrage>());
            if (was == Privatfrage.Trennen && r.Next(6) != 0) return;
            Bau.Schritt(k, () => { if (k.Beziehungen.Frage(was) == Privatantwort.Ja) Zaehle("privat ja " + was); });
        });
        if (bekannte.Length > 0 && r.Next(100) < 10) Tu("mentor", () => k.Beziehungen.FragtMentor(Aus(r, bekannte)));
        if (bekannte.Length > 0 && r.Next(100) < 10) Tu("fragtplan", () => k.Beziehungen.FragtNachPlan(ich, Aus(r, bekannte)));
        if (r.Next(100) < 6) Tu("urlaubzuzweit", () => k.Beziehungen.FahrtZusammenWeg(k.Heute.AddDays(r.Next(1, 40)), r.Next(2, 20), r.Next(2) == 0));
        if (r.Next(100) < 4) Tu("umzug", () => { var o = k.Leute.Wohnorte; if (o.Count > 0) k.Leute.PlaneUmzug(ich, Aus(r, o)); });
        if (r.Next(100) < 2) Tu("umzugab", () => k.Leute.SageUmzugAb(ich));
        if (r.Next(100) < 4) Tu("beruf", () => k.Geld.WechsleBeruf(ich, leben == "profi" ? Berufe.Profi : Aus(r, new[] { Berufe.Profi, Berufe.Buero, Berufe.Bergfuehrer, Berufe.Teilzeit5, Berufe.Arbeitslos, Berufe.Student, Berufe.Fabrik })));
        if (r.Next(100) < 5) Tu("wohnung", () => { int w = r.Next(4); var wo = Aus(r, Enum.GetValues<Wohnung>()); if (w == 0) k.Geld.MieteWohnung(ich, wo); else if (w == 1) k.Geld.KaufeWohnung(ich, wo, k.Geld.Kaufkredit(ich, wo)); else if (w == 2) k.Geld.VerkaufeWohnung(ich); else k.Geld.NimmKredit(ich, r.Next(1, 20) * 100, r.Next(1, 10)); });
        if (r.Next(100) < 4) Tu("fahrzeug", () => { if (r.Next(2) == 0) k.Geld.KaufeFahrzeug(ich, Aus(r, Enum.GetValues<Fahrzeug>())); else k.Geld.VerkaufeFahrzeug(ich); });
        if (r.Next(100) < 10) Tu("laden", () => { var m = k.Geld.Markt(ich); if (m.Count > 0) k.Geld.Kaufe(ich, Aus(r, m), r.Next(2) == 0); var a = k.Geld.Ausruestung(ich); });
        if (r.Next(100) < 8) Tu("vermarkten", () => { foreach (var f in k.Ruhm.Vermarktungswege(ich).OrderBy(_ => r.Next()).Take(1)) k.Ruhm.BeginneVermarktung(f.FahrtNr, f.Was, r.Next(8) == 0); });
        if (r.Next(100) < 5) Tu("aufschub", () => { var v = k.Geld.Medienvertraege(ich); if (v.Count > 0) k.Geld.BitteUmAufschub(Aus(r, v).Nr); });
        if (r.Next(2000) < 1) Tu("aufhoeren", () => k.Ruhm.HoereAuf());
    }
}
